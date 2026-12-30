using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using Lumen.Simulation;
using Lumen.AI;
using Lumen.Progression;
using Lumen.Persistence;
using Lumen.Campaign;

namespace Lumen
{
    public sealed partial class ZonePrototype : MonoBehaviour
    {
        public CampaignSession Campaign { get; private set; }
        public TimelineSession Session { get; private set; }
        public ZoneSimulation Sim => Session?.Sim;
        public ISaveStorage StorageOverride { get; set; }
        ZoneView view;
        ZoneRules rules;
        FluxRules fluxRules;
        CampaignCatalog campaignCatalog;
        SaveManager saveManager;
        ISaveStorage storage;
        string savePath;
        string settingsPath;
        SaveLoadResult initialLoad;
        UserSettingsDto userSettings = new UserSettingsDto();
        string selectedZoneId = "stone_zone_1";
        TransitionFilmPlaceholder activeFilmModal;
        Camera cam;

        [Serializable]
        internal sealed class UiLabels
        {
            public string startZone = "", difficulty = "", personality = "", people = "", army = "", sectors = "";
            public string build = "", military = "", research = "", eye = "", back = "", overview = "";
            public string selectAllArmy = "", defend = "", retreat = "", trainMelee = "", trainRanged = "";
            public string victory = "", defeat = "", restart = "", keyTech = "", done = "", active = "";
            public string enemySpotted = "", hintDefault = "", hintBuild = "", hintArmy = "";
            public string flux = "", continueSave = "", recoveredBackup = "", corruptedSave = "";
            public string rewind = "", confirmRewind = "", cancel = "", upgradeRange = "", maxRange = "";
            public string noRewindPoints = "", insufficientFlux = "", restartEpoch = "", fluxPreview = "";
            public string departLegacy = "", revisitLegacy = "", epochAdvance = "", skipFilm = "", chronicle = "";
            public string zoneLocked = "", legacyActive = "";
        }

        [Serializable]
        internal sealed class LocaleData
        {
            public string languageButton = "", title = "";
            public string[] resources = Array.Empty<string>();
            public string[] buildings = Array.Empty<string>();
            public string[] units = Array.Empty<string>();
            public string[] formations = Array.Empty<string>();
            public string[] difficulties = Array.Empty<string>();
            public string[] personalities = Array.Empty<string>();
            public string[] techNames = Array.Empty<string>();
            public string[] techIds = Array.Empty<string>();
            public string[] errors = Array.Empty<string>();
            public UiLabels ui = new UiLabels();
        }

        LocaleData de, en;
        LocaleData L => english ? en : de;

        public bool ZoneStarted { get; private set; }
        public DifficultyLevel SelectedDifficulty { get; set; } = DifficultyLevel.Normal;
        public AiPersonality SelectedPersonality { get; set; } = AiPersonality.Tactician;
        bool english;
        int activeTab; // 0=Build, 1=Military, 2=Research, 3=Flux
        int pendingRewindTick = -1;
        BuildingKind plannedBuild = BuildingKind.None;
        int selectedCivilianId = -1;
        readonly HashSet<int> selectedFighters = new HashSet<int>();
        bool eyeMode;
        bool drag, moved, multi;
        Vector2 startPos, lastPos, spread;
        Vector3 focus = new Vector3(-5f, 0f, -2f);
        float yaw, distance = 16f, elapsed, noticeEnd;
        string noticeText = "";
        Quaternion eyeFacing = Quaternion.identity;
        GUIStyle style;
        GameObject viewRoot;

        float Scale => Mathf.Min(Screen.safeArea.width / 960f, Screen.safeArea.height / 540f);
        float W => Screen.safeArea.width / Scale;
        float H => Screen.safeArea.height / Scale;

        void Start()
        {
            de = JsonUtility.FromJson<LocaleData>(Resources.Load<TextAsset>("StoneAgeM2-de").text);
            en = JsonUtility.FromJson<LocaleData>(Resources.Load<TextAsset>("StoneAgeM2-en").text);
            ValidateLocale(de);
            ValidateLocale(en);
            rules = JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text);
            rules.Validate();
            fluxRules = JsonUtility.FromJson<FluxRules>(Resources.Load<TextAsset>("FluxRules").text);
            fluxRules.Validate();
            campaignCatalog = new CampaignCatalog(JsonUtility.FromJson<CampaignCatalogDto>(Resources.Load<TextAsset>("CampaignM4").text));

            saveManager = new SaveManager(new UnityJsonSerializer(), RulesForSave);
            storage = StorageOverride ?? (Application.isBatchMode ? (ISaveStorage)new InMemorySaveStorage() : new FileSaveStorage());
            savePath = Path.Combine(Application.persistentDataPath, "lumen_save.json");
            settingsPath = Path.Combine(Application.persistentDataPath, "lumen_settings.json");

            userSettings = saveManager.LoadUserSettings(storage, settingsPath);
            english = userSettings.english;
            initialLoad = saveManager.Load(storage, savePath, rules);

            MetaLedger loadedMeta = initialLoad != null && initialLoad.Envelope != null
                ? MetaLedger.Restore(initialLoad.Envelope.meta)
                : new MetaLedger();
            Campaign = new CampaignSession(campaignCatalog, rules, fluxRules, saveManager, storage, savePath, loadedMeta);

            cam = Camera.main;
            if (cam != null)
            {
                cam.nearClipPlane = 0.05f;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.65f, 0.85f, 0.91f);
            }
        }

        static void ValidateLocale(LocaleData loc)
        {
            if (loc == null || loc.resources.Length != 4 || loc.buildings.Length != 7 || loc.units.Length != 2 ||
                loc.formations.Length != 4 || loc.difficulties.Length != 4 || loc.personalities.Length != 4 ||
                loc.techNames.Length != 4 || loc.errors.Length != 12 || string.IsNullOrEmpty(loc.ui.startZone) ||
                string.IsNullOrEmpty(loc.ui.flux) || string.IsNullOrEmpty(loc.ui.restartEpoch))
                throw new InvalidOperationException("Incomplete StoneAgeM2/M3 locale data.");
        }

        public void StartZone(DifficultyLevel difficulty, AiPersonality personality, ulong seed = 42UL)
        {
            SelectedDifficulty = difficulty;
            SelectedPersonality = personality;

            if (Campaign != null && Campaign.ActiveSession != null)
            {
                if (!Campaign.DepartActiveZoneToLegacy())
                {
                    Campaign = new CampaignSession(campaignCatalog, rules, fluxRules, saveManager, storage, savePath, Campaign.Meta);
                }
            }

            string zoneToStart = Campaign != null && Campaign.IsZoneUnlocked(selectedZoneId) ? selectedZoneId : "stone_zone_1";
            if (Campaign != null && Campaign.StartZoneWithExpedition(zoneToStart, difficulty, personality, null, seed) == ExpeditionResult.Ok)
            {
                Session = Campaign.ActiveSession;
                Session.SaveNow();
                RebuildViewFromSession();
                return;
            }

            MetaLedger carriedMeta = Session != null ? Session.Meta : Campaign?.Meta;
            Session = new TimelineSession(
                rules, fluxRules, saveManager, storage, savePath,
                difficulty, personality, seed, GameMode.Campaign, TimelineSession.EpochFirstZoneId, carriedMeta);
            Session.SaveNow();
            RebuildViewFromSession();
        }

        ZoneRules RulesForSave(string id)
        {
            foreach(var z in campaignCatalog.Zones)
                if(z.id==id) return CampaignSession.BuildRulesForZone(rules,z);
            return null;
        }

        string TechName(MetalworkProfile profile,int index) => profile==null ? L.techNames[index]
            : (english ? profile.namesEn : profile.namesDe)[index];

        public void DepartToCampaignLobby()
        {
            if (Campaign == null || Campaign.ActiveSession == null) return;
            if (Campaign.DepartActiveZoneToLegacy())
            {
                Session = null;
                initialLoad=null;
                foreach(var z in campaignCatalog.Zones)
                    if(Campaign.IsZoneUnlocked(z.id) && !Campaign.IsZoneWon(z.id)) {selectedZoneId=z.id; break;}
                ZoneStarted = false;
                CleanupView();
            }
        }

        public bool ContinueSavedZone()
        {
            if (initialLoad == null || initialLoad.Envelope == null) return false;
            Session = TimelineSession.RestoreFromEnvelope(
                initialLoad.Envelope, RulesForSave(initialLoad.Envelope.zoneId), fluxRules, saveManager, storage, savePath);
            Campaign.ResumeZone(Session);
            selectedZoneId=Session.ZoneId;
            SelectedDifficulty = Session.Sim.Difficulty;
            SelectedPersonality = Session.Sim.EnemyPersonality;
            RebuildViewFromSession();
            return true;
        }

        public bool AdvanceCampaignEpoch()
        {
            if(ZoneStarted || !Campaign.TryAdvanceEpoch(out var film)) return false;
            activeFilmModal=film;
            selectedZoneId=campaignCatalog.GetEpoch(Campaign.CurrentEpochId).requiredZoneIds[0];
            return true;
        }

        public void CloseChronicle()
        {
            Campaign.CompleteOrSkipPendingFilm();
            activeFilmModal=null;
        }

        void RebuildViewFromSession()
        {
            CleanupView();
            viewRoot = new GameObject("ZoneWorld");
            viewRoot.transform.SetParent(transform, false);
            view = new ZoneView(viewRoot.transform, Sim);

            ZoneStarted = true;
            plannedBuild = BuildingKind.None;
            pendingRewindTick = -1;
            selectedCivilianId = -1;
            selectedFighters.Clear();
            eyeMode = false;
            focus = new Vector3(-6f, 0f, -2f);
            yaw = 0f;
            distance = 16f;
            elapsed = 0f;
            noticeEnd = 0f;

            view.Sync(Sim, 0f, selectedCivilianId, selectedFighters);
            UpdateCamera();
        }

        public void ToggleLanguage()
        {
            english = !english;
            userSettings.english = english;
            saveManager?.SaveUserSettings(storage, settingsPath, userSettings);
        }

        void CleanupView()
        {
            if (view != null) { view.Dispose(); view = null; }
            if (viewRoot != null) { Destroy(viewRoot); viewRoot = null; }
        }

        // D13: Automatic offline save + simulation halt on background/quit; no playable pause button.
        void OnApplicationPause(bool paused)
        {
            orbitPaused = paused;
            if (paused) SaveOrbit();
            if (paused) SaveCoop();
            if (Session == null || !ZoneStarted) return;
            if (paused) Session.OnAppBackground();
            else Session.OnAppResume();
        }

        void OnApplicationFocus(bool hasFocus)
        {
            orbitUnfocused = !hasFocus;
            if (!hasFocus) SaveOrbit();
            if (!hasFocus) SaveCoop();
            if (Session == null || !ZoneStarted) return;
            if (!hasFocus) Session.OnAppBackground();
            else Session.OnAppResume();
        }

        void OnApplicationQuit()
        {
            SaveOrbit();
            SaveCoop();
            if (Session != null && ZoneStarted) Session.OnAppBackground();
        }

        void OnDestroy() { orbitView?.Dispose(); CloseCoop(); CleanupView(); }

        void Update()
        {
            if (Orbit != null) { UpdateOrbit(); return; }
            if (coopMenu) { UpdateCoop(); return; }
            if (!ZoneStarted || Session == null || Sim == null) return;
            if (Session.LifecycleHalted) return;

            // Fixed-tick simulation independent of render FPS; NO pause or speed multiplier!
            elapsed += Mathf.Min(Time.deltaTime, 0.25f);
            int prevEvents = Sim.Events.Count;
            while (elapsed >= rules.TickDuration)
            {
                if (Campaign != null && Campaign.ActiveSession == Session) Campaign.AdvanceCampaignTick();
                else Session.AdvanceTick();
                elapsed -= rules.TickDuration;
            }
            for (int i = prevEvents; i < Sim.Events.Count; i++)
            {
                if (Sim.Events[i].Kind == "EnemySpotted")
                    ShowNotice(L.ui.enemySpotted, 3.5f);
            }

            view.Sync(Sim, elapsed / rules.TickDuration, selectedCivilianId, selectedFighters);
            HandleInput();
            UpdateCamera();
        }

        void ShowNotice(string text, float seconds = 2.5f)
        {
            noticeText = text;
            noticeEnd = Time.time + seconds;
        }

        void ShowResult(ZoneResult res)
        {
            if (res == ZoneResult.Ok) ShowNotice(L.errors[0], 1.5f);
            else ShowNotice(L.errors[Mathf.Clamp((int)res, 0, L.errors.Length - 1)], 2.5f);
        }

        void UpdateCamera()
        {
            if (cam == null) return;
            cam.fieldOfView = eyeMode ? 68f : 53f;
            if (eyeMode)
            {
                Vector3 pos = Vector3.zero;
                bool valid = false;
                if (selectedCivilianId > 0)
                {
                    var c = Sim.CivilianById(selectedCivilianId);
                    if (c != null && c.IsActive)
                    {
                        pos = view.PositionOfCivilian(c.Id);
                        if (c.Cell != c.From) eyeFacing = Quaternion.LookRotation(ZoneView.Point(c.Cell) - ZoneView.Point(c.From));
                        valid = true;
                    }
                }
                else if (selectedFighters.Count > 0)
                {
                    foreach (int id in selectedFighters)
                    {
                        var f = Sim.FighterById(id);
                        if (f != null && f.State == UnitState.Active)
                        {
                            pos = view.PositionOfFighter(f.Id);
                            if (f.Cell != f.From) eyeFacing = Quaternion.LookRotation(ZoneView.Point(f.Cell) - ZoneView.Point(f.From));
                            valid = true;
                            break;
                        }
                    }
                }
                if (valid)
                {
                    cam.transform.SetPositionAndRotation(pos + Vector3.up * 0.42f + eyeFacing * Vector3.forward * 0.16f,
                                                         eyeFacing * Quaternion.Euler(7f, 0f, 0f));
                    return;
                }
                eyeMode = false;
            }

            Quaternion rot = Quaternion.Euler(55f, yaw, 0f);
            cam.transform.SetPositionAndRotation(focus - rot * Vector3.forward * distance, rot);
        }

        Vector2 Local(Vector2 screenPos) =>
            new Vector2(screenPos.x - Screen.safeArea.xMin, Screen.safeArea.yMax - screenPos.y) / Scale;

        void HandleInput()
        {
            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.isPressed)
            {
                var p = touch.primaryTouch.position.ReadValue();
                foreach (var t in touch.touches)
                {
                    if (!t.press.isPressed || t.touchId.ReadValue() == touch.primaryTouch.touchId.ReadValue()) continue;
                    Vector2 v = t.position.ReadValue() - p;
                    if (multi && !eyeMode)
                    {
                        distance = Mathf.Clamp(distance + (spread.magnitude - v.magnitude) / Scale * 0.025f, 5f, 28f);
                        yaw -= Vector2.SignedAngle(spread, v);
                    }
                    spread = v;
                    multi = true;
                    drag = false;
                    return;
                }
                if (!multi) HandlePointer(p, true);
                return;
            }
            if (multi) { multi = false; drag = false; return; }

            var mouse = Mouse.current;
            if (mouse != null && !eyeMode)
            {
                distance = Mathf.Clamp(distance - mouse.scroll.ReadValue().y * 0.008f, 5f, 28f);
                if (mouse.rightButton.isPressed)
                {
                    yaw += mouse.delta.ReadValue().x * 0.25f;
                    drag = false;
                    return;
                }
            }
            HandlePointer(mouse == null ? lastPos : mouse.position.ReadValue(), mouse != null && mouse.leftButton.isPressed);
        }

        void HandlePointer(Vector2 p, bool down)
        {
            if (!down)
            {
                if (drag && !moved) HandleWorldTap(startPos);
                drag = false;
                return;
            }
            if (!drag) { drag = true; startPos = lastPos = p; moved = false; return; }
            if ((p - startPos).magnitude > 7f * Scale) moved = true;
            if (moved && !eyeMode)
            {
                var q = Local(startPos);
                if (q.y > 58f && q.y < H - 108f)
                {
                    var d = (p - lastPos) / Screen.height * distance;
                    focus -= Quaternion.Euler(0, yaw, 0) * new Vector3(d.x, 0, d.y * 1.25f);
                    focus.x = Mathf.Clamp(focus.x, -12f, 12f);
                    focus.z = Mathf.Clamp(focus.z, -7f, 7f);
                }
            }
            lastPos = p;
        }

        void HandleWorldTap(Vector2 screenPos)
        {
            if (cam == null || eyeMode) return;
            var q = Local(screenPos);
            if (q.y < 58f || q.y > H - 108f || !Screen.safeArea.Contains(screenPos)) return;

            // 1. Check build placement
            if (plannedBuild != BuildingKind.None)
            {
                if (TryRaycastCell(screenPos, out int cell))
                {
                    var res = Session.ExecutePlayerCommand(new ZoneCommand
                    {
                        Actor = FactionId.Player,
                        Kind = ZoneCommandKind.Build,
                        BuildingKind = plannedBuild,
                        Cell = cell
                    });
                    ShowResult(res);
                    if (res == ZoneResult.Ok) SetPlannedBuild(BuildingKind.None);
                }
                return;
            }

            // 2. If combat units selected, check enemy fighter or enemy civilian (to confirm CivilianProtected!) or move target
            if (selectedFighters.Count > 0)
            {
                int hitEnemyFighter = FindFighterNearScreen(screenPos, FactionId.Enemy);
                if (hitEnemyFighter > 0)
                {
                    var res = Session.ExecutePlayerCommand(new ZoneCommand
                    {
                        Actor = FactionId.Player,
                        Kind = ZoneCommandKind.AttackUnit,
                        UnitIds = SelectedFighterArray(),
                        EntityId = hitEnemyFighter
                    });
                    ShowResult(res);
                    return;
                }
                int hitEnemyCiv = FindCivilianNearScreen(screenPos, FactionId.Enemy);
                if (hitEnemyCiv > 0)
                {
                    var res = Session.ExecutePlayerCommand(new ZoneCommand
                    {
                        Actor = FactionId.Player,
                        Kind = ZoneCommandKind.AttackUnit,
                        UnitIds = SelectedFighterArray(),
                        EntityId = hitEnemyCiv
                    });
                    ShowResult(res);
                    return;
                }
                if (TryRaycastCell(screenPos, out int moveCell))
                {
                    var res = Session.ExecutePlayerCommand(new ZoneCommand
                    {
                        Actor = FactionId.Player,
                        Kind = ZoneCommandKind.MoveUnits,
                        UnitIds = SelectedFighterArray(),
                        Cell = moveCell
                    });
                    ShowResult(res);
                    return;
                }
            }

            // 3. Select own fighter or civilian
            int ownFighter = FindFighterNearScreen(screenPos, FactionId.Player);
            if (ownFighter > 0)
            {
                selectedCivilianId = -1;
                selectedFighters.Clear();
                selectedFighters.Add(ownFighter);
                return;
            }
            int ownCiv = FindCivilianNearScreen(screenPos, FactionId.Player);
            if (ownCiv > 0)
            {
                selectedFighters.Clear();
                selectedCivilianId = ownCiv;
                return;
            }
            selectedCivilianId = -1;
            selectedFighters.Clear();
        }

        int FindFighterNearScreen(Vector2 p, FactionId owner)
        {
            float best = 30f * Scale;
            int hit = -1;
            for (int i = 0; i < Sim.Fighters.Count; i++)
            {
                var u = Sim.Fighters[i];
                if (u.Owner != owner || u.State != UnitState.Active) continue;
                if (owner != FactionId.Player && Sim.VisibilityAt(FactionId.Player, u.Cell) != VisibilityState.Visible) continue;
                Vector3 sp = cam.WorldToScreenPoint(view.PositionOfFighter(u.Id) + Vector3.up * 0.25f);
                float d = Vector2.Distance(sp, p);
                if (sp.z > 0 && d < best) { best = d; hit = u.Id; }
            }
            return hit;
        }

        int FindCivilianNearScreen(Vector2 p, FactionId owner)
        {
            float best = 28f * Scale;
            int hit = -1;
            for (int i = 0; i < Sim.Civilians.Count; i++)
            {
                var c = Sim.Civilians[i];
                if (c.Owner != owner || c.Task == CivilianJob.Exited) continue;
                if (owner != FactionId.Player && Sim.VisibilityAt(FactionId.Player, c.Cell) != VisibilityState.Visible) continue;
                Vector3 sp = cam.WorldToScreenPoint(view.PositionOfCivilian(c.Id) + Vector3.up * 0.2f);
                float d = Vector2.Distance(sp, p);
                if (sp.z > 0 && d < best) { best = d; hit = c.Id; }
            }
            return hit;
        }

        bool TryRaycastCell(Vector2 screenPos, out int cell)
        {
            cell = -1;
            var ray = cam.ScreenPointToRay(screenPos);
            if (!new Plane(Vector3.up, 0).Raycast(ray, out float enter)) return false;
            var pt = ray.GetPoint(enter);
            int x = Mathf.RoundToInt(pt.x + ZoneSimulation.Width * 0.5f - 0.5f);
            int z = Mathf.RoundToInt(pt.z + ZoneSimulation.Height * 0.5f - 0.5f);
            if (!ZoneSimulation.InBounds(x, z)) return false;
            cell = ZoneSimulation.Id(x, z);
            return true;
        }

        void SetPlannedBuild(BuildingKind kind)
        {
            plannedBuild = plannedBuild == kind ? BuildingKind.None : kind;
            if (plannedBuild != BuildingKind.None) { selectedFighters.Clear(); selectedCivilianId = -1; }
            view?.HighlightBuildPlots(Sim, plannedBuild);
        }

        int[] SelectedFighterArray()
        {
            var list = new List<int>(selectedFighters.Count);
            foreach (int id in selectedFighters)
            {
                var u = Sim.FighterById(id);
                if (u != null && u.State == UnitState.Active) list.Add(id);
            }
            return list.ToArray();
        }

        void SelectAllOwnFighters()
        {
            selectedCivilianId = -1;
            selectedFighters.Clear();
            SetPlannedBuild(BuildingKind.None);
            for (int i = 0; i < Sim.Fighters.Count; i++)
                if (Sim.Fighters[i].Owner == FactionId.Player && Sim.Fighters[i].State == UnitState.Active)
                    selectedFighters.Add(Sim.Fighters[i].Id);
        }

        void TrainUnitFromFirstBarracks(UnitKind kind)
        {
            for (int i = 0; i < Sim.Buildings.Count; i++)
            {
                var b = Sim.Buildings[i];
                if (b.Owner == FactionId.Player && b.Kind == BuildingKind.Barracks && !b.IsTraining)
                {
                    var res = Session.ExecutePlayerCommand(new ZoneCommand
                    {
                        Actor = FactionId.Player,
                        Kind = ZoneCommandKind.TrainUnit,
                        UnitKind = kind,
                        EntityId = b.Id
                    });
                    ShowResult(res);
                    return;
                }
            }
            ShowResult(ZoneResult.Invalid);
        }

        bool DrawButton(Rect r, string text, bool active = false, int size = 14)
        {
            GUI.color = active ? new Color(0.97f, 0.76f, 0.38f) : new Color(0.07f, 0.19f, 0.19f, 0.95f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
            style.normal.textColor = active ? new Color(0.1f, 0.2f, 0.17f) : Color.white;
            style.fontSize = size;
            return GUI.Button(r, text, style);
        }

        void DrawPanel(Rect r, string text, bool highlight = false, int size = 14)
        {
            GUI.color = highlight ? new Color(0.97f, 0.76f, 0.38f) : new Color(0.07f, 0.19f, 0.19f, 0.95f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
            style.normal.textColor = highlight ? new Color(0.1f, 0.2f, 0.17f) : Color.white;
            style.fontSize = size;
            GUI.Label(r, text, style);
        }

        void OnGUI()
        {
            if (de == null || en == null) return;
            if (style == null)
                style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = true };

            var safe = Screen.safeArea;
            var oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.x, Screen.height - safe.yMax, 0), Quaternion.identity, Vector3.one * Scale);

            if (Orbit != null) DrawOrbit();
            else if (coopMenu) DrawCoop();
            else if (!ZoneStarted) DrawPreZoneLobby();
            else DrawZoneHud();

            GUI.matrix = oldMatrix;
        }

        void DrawPreZoneLobby()
        {
            if (activeFilmModal != null)
            {
                DrawFilmPlaceholderModal();
                return;
            }

            var epoch=campaignCatalog.GetEpoch(Campaign.CurrentEpochId);
            DrawPanel(new Rect(8, 8, 220, 42), "LUMEN · "+(english?epoch.nameEn:epoch.nameDe), true, 18);
            if (DrawButton(new Rect(W - 409, 8, 166, 42), orbitError ? TextFor("Ladefehler · M7","Load error · M7") : TextFor("Raumfahrt · M7","Spaceflight · M7"))) { StartOrbit(); return; }
            if (DrawButton(new Rect(W - 235, 8, 153, 42), english ? "Co-op LAN" : "Koop LAN")) coopMenu=true;
            int lobbyFlux = Campaign != null ? Campaign.Meta.Balance
                : (initialLoad != null && initialLoad.Envelope != null ? initialLoad.Envelope.meta.fluxBalance : 0);
            DrawPanel(new Rect(236, 8, 120, 42), $"{L.ui.flux}: {lobbyFlux}", false, 15);
            if (Campaign != null && Campaign.WatchedFilmIds.Count > 0 &&
                DrawButton(new Rect(364, 8, 120, 42), L.ui.chronicle, false, 14))
            {
                if (Campaign.ReplayFilmFromChronicle("film_stone_to_bronze", out var replay))
                    activeFilmModal = replay;
            }
            if (DrawButton(new Rect(W - 74, 8, 66, 42), L.languageButton, false, 16)) ToggleLanguage();

            float cx = W * 0.5f;
            if (initialLoad != null)
            {
                if (initialLoad.Status == LoadStatus.RecoveredFromBackup)
                    DrawPanel(new Rect(cx - 260, 56, 520, 26), L.ui.recoveredBackup, true, 13);
                else if (initialLoad.Status == LoadStatus.CorruptedNoBackup || initialLoad.Status == LoadStatus.UnsupportedVersion)
                    DrawPanel(new Rect(cx - 260, 56, 520, 26), L.ui.corruptedSave, true, 13);
            }

            // Current campaign and previously settled regions.
            if (campaignCatalog != null && Campaign != null)
            {
                for (int i = 0; i < campaignCatalog.Zones.Count; i++)
                {
                    var z = campaignCatalog.Zones[i];
                    bool unlocked = Campaign.IsZoneUnlocked(z.id);
                    bool legacy = Campaign.HasLegacy(z.id);
                    string zName = (english ? z.nameEn : z.nameDe) + (legacy ? $" ({L.ui.legacyActive})" : (!unlocked ? $" ({L.ui.zoneLocked})" : ""));
                    if (DrawButton(new Rect(cx - 405 + i * 270, 88, 264, 40), zName, selectedZoneId == z.id && unlocked, 13) && unlocked)
                    {
                        if (legacy && Campaign.RevisitLegacyZone(z.id))
                        {
                            Session = Campaign.ActiveSession;
                            RebuildViewFromSession();
                            return;
                        }
                        selectedZoneId = z.id;
                    }
                }
            }

            DrawPanel(new Rect(cx - 260, 136, 520, 32), L.ui.difficulty, false, 14);
            for (int i = 0; i < 4; i++)
            {
                var r = new Rect(cx - 260 + i * 132, 174, 124, 42);
                if (DrawButton(r, L.difficulties[i], (int)SelectedDifficulty == i, 13))
                    SelectedDifficulty = (DifficultyLevel)i;
            }

            DrawPanel(new Rect(cx - 260, 224, 520, 32), L.ui.personality, false, 14);
            for (int i = 0; i < 4; i++)
            {
                var r = new Rect(cx - 260 + i * 132, 262, 124, 42);
                if (DrawButton(r, L.personalities[i], (int)SelectedPersonality == i, 13))
                    SelectedPersonality = (AiPersonality)i;
            }

            bool hasSaved = initialLoad != null && initialLoad.Envelope != null;
            if (hasSaved)
            {
                if (DrawButton(new Rect(cx - 260, 326, 250, 52), L.ui.continueSave, true, 16))
                    ContinueSavedZone();
                if (DrawButton(new Rect(cx + 10, 326, 250, 52), L.ui.startZone, false, 16))
                    StartZone(SelectedDifficulty, SelectedPersonality,(ulong)campaignCatalog.GetZone(selectedZoneId).defaultSeed);
            }
            else
            {
                if (DrawButton(new Rect(cx - 140, 326, 280, 52), L.ui.startZone, true, 17))
                    StartZone(SelectedDifficulty, SelectedPersonality,(ulong)campaignCatalog.GetZone(selectedZoneId).defaultSeed);
            }

            // Epoch transition gate (requires BOTH zone wins AND key techs!)
            if (Campaign != null && Campaign.CheckEpochTransitionGate() == EpochGateStatus.Ready)
            {
                if (DrawButton(new Rect(cx - 180, 392, 360, 48), L.ui.epochAdvance, true, 16))
                {
                    AdvanceCampaignEpoch();
                }
            }
        }

        void DrawFilmPlaceholderModal()
        {
            float cx = W * 0.5f;
            DrawPanel(new Rect(cx - 380, 40, 760, 46), english ? activeFilmModal.titleEn : activeFilmModal.titleDe, true, 17);
            DrawPanel(new Rect(cx - 380, 96, 760, 120), english ? activeFilmModal.historicalFactsEn : activeFilmModal.historicalFactsDe, false, 14);
            DrawPanel(new Rect(cx - 380, 226, 760, 96), english ? activeFilmModal.expandersFictionEn : activeFilmModal.expandersFictionDe, false, 14);
            DrawPanel(new Rect(cx - 380, 332, 760, 62), english ? activeFilmModal.editorialNoteEn : activeFilmModal.editorialNoteDe, false, 12);
            if (DrawButton(new Rect(cx - 140, 410, 280, 50), L.ui.skipFilm, true, 16))
            {
                CloseChronicle();
            }
        }

        void DrawZoneHud()
        {
            var pf = Sim.Faction(FactionId.Player);
            int cap = Sim.CapacityOf(FactionId.Player);
            int ownedSectors = 0;
            for (int i = 0; i < Sim.Sectors.Count; i++)
                if (Sim.Sectors[i].Owner == FactionId.Player) ownedSectors++;

            // Top bar (no pause / speed buttons!)
            DrawPanel(new Rect(8, 8, 84, 40), "LUMEN", true, 17);
            for (int i = 0; i < 4; i++)
                DrawPanel(new Rect(98 + i * 112, 8, 106, 40), $"{L.resources[i]} {pf.Free(i)}/{cap}", false, 12);
            DrawPanel(new Rect(548, 8, 102, 40), $"{L.ui.people} {Sim.ActiveCivilianCount(FactionId.Player)}/{rules.populationLimit}", false, 12);
            DrawPanel(new Rect(656, 8, 88, 40), $"{L.ui.army} {Sim.ActiveFighterCount(FactionId.Player)}/{rules.fighterLimit}", false, 12);
            DrawPanel(new Rect(750, 8, 68, 40), $"{L.ui.sectors} {ownedSectors}/6", false, 12);
            DrawPanel(new Rect(824, 8, 56, 40), $"{L.ui.flux} {Session.Meta.Balance}", true, 12);
            if (DrawButton(new Rect(W - 74, 8, 66, 40), L.languageButton, false, 15)) ToggleLanguage();
            if(Sim.Rules.Metalwork!=null)
                DrawPanel(new Rect(8,54,212,38),TextFor("Kupfer ","Copper ")+pf.Free(4)+
                    TextFor(" · Zinn "," · Tin ")+pf.Free(5),true,14);
            if(Sim.Rules.Metalwork!=null && activeTab==2 && Sim.Outcome==ZoneOutcome.Ongoing)
                DrawPanel(new Rect(228,54,652,38),english?Sim.Rules.Metalwork.hintEn:Sim.Rules.Metalwork.hintDe,false,13);

            // Victory / Defeat banner with D01 Flux Rewind or Epoch Restart
            if (Sim.Outcome != ZoneOutcome.Ongoing)
            {
                string msg = Sim.Outcome == ZoneOutcome.Victory
                    ? $"{L.ui.victory} (+{fluxRules.victoryRewardFlux} {L.ui.flux})"
                    : (Session.CanAffordAnyRewind() ? L.ui.defeat : L.ui.insufficientFlux);
                DrawPanel(new Rect(W * 0.5f - 250, 74, 500, 52), msg, true, 17);
                if (Sim.Outcome == ZoneOutcome.Defeat && Session.CanAffordAnyRewind())
                {
                    if (DrawButton(new Rect(W * 0.5f - 240, 134, 230, 46), L.ui.rewind, true, 15))
                        activeTab = 3;
                    if (DrawButton(new Rect(W * 0.5f + 10, 134, 230, 46), L.ui.restartEpoch, false, 15))
                    {
                        if(!Campaign.RestartCurrentEpoch(SelectedDifficulty, SelectedPersonality, Sim.Seed + 1)) return;
                        selectedZoneId=Campaign.ActiveZoneId;
                        RebuildViewFromSession();
                    }
                }
                else if (Sim.Outcome == ZoneOutcome.Victory && Campaign != null && Campaign.ActiveSession == Session)
                {
                    if (DrawButton(new Rect(W * 0.5f - 140, 134, 280, 46), L.ui.departLegacy, true, 16))
                        DepartToCampaignLobby();
                }
                else if (DrawButton(new Rect(W * 0.5f - 130, 134, 260, 46),
                    Sim.Outcome == ZoneOutcome.Defeat ? L.ui.restartEpoch : L.ui.restart, false, 16))
                {
                    if (Sim.Outcome == ZoneOutcome.Defeat)
                    {
                        if(!Campaign.RestartCurrentEpoch(SelectedDifficulty, SelectedPersonality, Sim.Seed + 1)) return;
                        selectedZoneId=Campaign.ActiveZoneId;
                        RebuildViewFromSession();
                    }
                    else StartZone(SelectedDifficulty, SelectedPersonality, Sim.Seed + 1);
                }
            }

            // Tab selector & camera controls
            float row1Y = H - 102f;
            if (DrawButton(new Rect(8, row1Y, 88, 40), L.ui.build, activeTab == 0, 13)) { activeTab = 0; pendingRewindTick = -1; }
            if (DrawButton(new Rect(102, row1Y, 88, 40), L.ui.military, activeTab == 1, 13)) { activeTab = 1; pendingRewindTick = -1; SetPlannedBuild(BuildingKind.None); }
            if (DrawButton(new Rect(196, row1Y, 96, 40), L.ui.research, activeTab == 2, 13)) { activeTab = 2; pendingRewindTick = -1; SetPlannedBuild(BuildingKind.None); }
            if (DrawButton(new Rect(298, row1Y, 84, 40), L.ui.flux, activeTab == 3, 13)) { activeTab = 3; SetPlannedBuild(BuildingKind.None); }

            bool canEye = selectedCivilianId > 0 || selectedFighters.Count > 0;
            if (DrawButton(new Rect(388, row1Y, 96, 40), eyeMode ? L.ui.back : L.ui.eye, canEye, 13) && canEye)
                eyeMode = !eyeMode;
            if (DrawButton(new Rect(490, row1Y, 92, 40), L.ui.overview, false, 13))
            {
                eyeMode = false;
                focus = new Vector3(-6f, 0f, -2f);
                yaw = 0f;
                distance = 16f;
                SetPlannedBuild(BuildingKind.None);
            }

            string status = Time.time < noticeEnd ? noticeText
                : plannedBuild != BuildingKind.None ? $"{L.ui.hintBuild} {L.buildings[(int)plannedBuild]}"
                : selectedFighters.Count > 0 ? L.ui.hintArmy
                : L.ui.hintDefault;
            DrawPanel(new Rect(588, row1Y, W - 596, 40), status, false, 12);

            // Context row (row 2)
            float row2Y = H - 54f;
            if (activeTab == 0)
            {
                var kinds = new[] { BuildingKind.Workshop, BuildingKind.Home, BuildingKind.CivilOutpost, BuildingKind.MilitaryOutpost, BuildingKind.Barracks };
                for (int i = 0; i < kinds.Length; i++)
                {
                    if (DrawButton(new Rect(8 + i * 144, row2Y, 138, 44), L.buildings[(int)kinds[i]], plannedBuild == kinds[i], 13))
                        SetPlannedBuild(kinds[i]);
                }
            }
            else if (activeTab == 1)
            {
                if (DrawButton(new Rect(8, row2Y, 106, 44), L.ui.selectAllArmy, selectedFighters.Count > 0, 12)) SelectAllOwnFighters();
                if (DrawButton(new Rect(120, row2Y, 106, 44), L.ui.trainMelee, false, 12)) TrainUnitFromFirstBarracks(UnitKind.Melee);
                if (DrawButton(new Rect(232, row2Y, 114, 44), L.ui.trainRanged, pf.Research.IsRangedUnlocked(), 12)) TrainUnitFromFirstBarracks(UnitKind.Ranged);
                for (int f = 0; f < 4; f++)
                {
                    if (DrawButton(new Rect(354 + f * 92, row2Y, 86, 44), L.formations[f], false, 12) && selectedFighters.Count > 0)
                    {
                        ShowResult(Session.ExecutePlayerCommand(new ZoneCommand
                        {
                            Actor = FactionId.Player,
                            Kind = ZoneCommandKind.SetFormation,
                            UnitIds = SelectedFighterArray(),
                            Formation = (FormationType)f
                        }));
                    }
                }
                if (DrawButton(new Rect(726, row2Y, 106, 44), L.ui.defend, false, 12) && selectedFighters.Count > 0)
                {
                    var u = Sim.FighterById(SelectedFighterArray()[0]);
                    if (u != null)
                        ShowResult(Session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.DefendPosition, UnitIds = SelectedFighterArray(), Cell = u.Cell }));
                }
                if (DrawButton(new Rect(838, row2Y, 106, 44), L.ui.retreat, false, 12) && selectedFighters.Count > 0)
                    ShowResult(Session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.RetreatUnits, UnitIds = SelectedFighterArray() }));
            }
            else if (activeTab == 2)
            {
                for (int i = 0; i < Sim.Rules.techs.Length; i++)
                {
                    string tid = Sim.Rules.techs[i].id;
                    bool done = pf.Research.IsCompleted(tid);
                    bool act = pf.Research.ActiveTechId == tid;
                    string suffix = done ? $" ({L.ui.done})" : act ? $" ({pf.Research.ActiveProgressTicks}/{pf.Research.ActiveRequiredTicks})" : "";
                    if (DrawButton(new Rect(8 + i * 228, row2Y, 220, 44), TechName(Sim.Rules.Metalwork,i) + suffix, done || act, 13))
                    {
                        if (!done && !act)
                            ShowResult(Sim.Outcome==ZoneOutcome.Victory ? Campaign.RequestSettlementResearch(tid) :
                                Session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = tid }));
                    }
                }
            }
            else
            {
                DrawFluxTab(row2Y);
            }
        }

        void DrawFluxTab(float row2Y)
        {
            var nextTier = fluxRules.NextUpgradeTier(Session.Meta.RangeUpgradeTier);
            int maxSec = Session.CurrentMaxRewindTicks / rules.tickHz;
            string upgLabel = nextTier != null
                ? $"{L.ui.upgradeRange} ({nextTier.maxRewindTicks / rules.tickHz}s · {nextTier.upgradeCost} {L.ui.flux})"
                : $"{L.ui.maxRange} ({maxSec}s)";

            if (DrawButton(new Rect(8, row2Y, 226, 44), upgLabel, nextTier != null && Session.Meta.Balance >= nextTier.upgradeCost, 12))
            {
                if (nextTier != null && Session.TryBuyRangeUpgrade())
                    ShowNotice($"{L.ui.upgradeRange} -> {Session.CurrentMaxRewindTicks / rules.tickHz}s", 2.5f);
                else
                    ShowNotice(L.ui.insufficientFlux, 2.5f);
            }

            if (pendingRewindTick >= 0)
            {
                var preview = Session.PreviewRewind(pendingRewindTick);
                DrawPanel(new Rect(242, row2Y, 340, 44),
                    $"{L.ui.fluxPreview} {pendingRewindTick} (-{(Sim.Tick - pendingRewindTick) / rules.tickHz}s · {preview.FluxCost} {L.ui.flux})",
                    false, 12);
                if (DrawButton(new Rect(590, row2Y, 180, 44), L.ui.confirmRewind, preview.Result == RewindResult.Ok, 13))
                {
                    var res = (Campaign != null && Campaign.ActiveSession == Session)
                        ? Campaign.RewindActiveZone(pendingRewindTick)
                        : Session.CommitRewind(pendingRewindTick);
                    pendingRewindTick = -1;
                    if (res == RewindResult.Ok) RebuildViewFromSession();
                    else ShowNotice(res.ToString(), 2.5f);
                }
                if (DrawButton(new Rect(778, row2Y, 130, 44), L.ui.cancel, false, 13))
                    pendingRewindTick = -1;
                return;
            }

            var ticks = Session.GetSelectableRewindTicks();
            if (ticks.Count == 0)
            {
                DrawPanel(new Rect(242, row2Y, 440, 44), L.ui.noRewindPoints, false, 13);
                return;
            }

            int shown = Math.Min(4, ticks.Count);
            for (int i = 0; i < shown; i++)
            {
                int t = ticks[ticks.Count - 1 - i];
                var pv = Session.PreviewRewind(t);
                int secBack = Math.Max(1, (Sim.Tick - t) / rules.tickHz);
                if (DrawButton(new Rect(242 + i * 172, row2Y, 164, 44),
                    $"-{secBack}s ({pv.FluxCost} {L.ui.flux})", pv.Result == RewindResult.Ok, 12))
                {
                    if (pv.Result == RewindResult.Ok) pendingRewindTick = t;
                    else ShowNotice(L.ui.insufficientFlux, 2.5f);
                }
            }
        }
    }
}
