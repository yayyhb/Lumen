using System.Collections.Generic;
using UnityEngine;
using Lumen.Simulation;

namespace Lumen
{
    // Pure presentation adapter: reads ZoneSimulation state and never mutates it.
    internal sealed class ZoneView
    {
        readonly Transform root;
        readonly Material template = Resources.Load<Material>("StoneAgeLit");
        readonly Shader fallbackShader = Shader.Find("Universal Render Pipeline/Lit");
        readonly Dictionary<string, Material> palette = new Dictionary<string, Material>();
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        readonly Mesh cubeMesh;
        readonly Mesh sphereMesh;

        readonly Dictionary<int, Transform> buildingRoots = new Dictionary<int, Transform>();
        readonly Dictionary<int, FactionId> buildingOwners = new Dictionary<int, FactionId>();
        readonly Dictionary<int, Transform> civilianRoots = new Dictionary<int, Transform>();
        readonly Dictionary<int, Transform> civilianCargo = new Dictionary<int, Transform>();
        readonly Dictionary<int, Transform> fighterRoots = new Dictionary<int, Transform>();
        readonly Dictionary<int, Transform> depositRoots = new Dictionary<int, Transform>();
        readonly List<Transform> sectorTiles = new List<Transform>();
        readonly List<int> plotCells = new List<int>();
        readonly List<Transform> plotPads = new List<Transform>();
        readonly string[] resourceColors = { "A7532E", "89919B", "DF4958", "FACE62" };

        public static Vector3 Point(int cell) =>
            new Vector3(ZoneSimulation.CellX(cell) - ZoneSimulation.Width * 0.5f + 0.5f, 0f,
                        ZoneSimulation.CellZ(cell) - ZoneSimulation.Height * 0.5f + 0.5f);

        public ZoneView(Transform parent, ZoneSimulation sim)
        {
            root = parent;
            cubeMesh = ExtractPrimitiveMesh(PrimitiveType.Cube);
            sphereMesh = ExtractPrimitiveMesh(PrimitiveType.Sphere);

            // Water & Island Base
            Box(root, 0, -0.48f, 0, 95, 0.15f, 75, "489DA6");
            Box(root, 0, -0.28f, 0, ZoneSimulation.Width + 0.8f, 0.45f, ZoneSimulation.Height + 0.8f, "BB905E");
            Box(root, 0, -0.07f, 0, ZoneSimulation.Width + 0.3f, 0.15f, ZoneSimulation.Height + 0.3f, "96BC6B");

            // Walkable road lanes (even columns and even rows)
            for (int z = 0; z < ZoneSimulation.Height; z += 2)
                Box(root, 0, 0.004f, z - ZoneSimulation.Height * 0.5f + 0.5f, ZoneSimulation.Width, 0.004f, 0.36f, "D5B475");
            for (int x = 0; x < ZoneSimulation.Width; x += 2)
                Box(root, x - ZoneSimulation.Width * 0.5f + 0.5f, 0.005f, 0, 0.36f, 0.004f, ZoneSimulation.Height, "D5B475");

            // Sector territory base overlays
            foreach (var sec in sim.Sectors)
            {
                float cx = (sec.MinX + sec.MaxX) * 0.5f - ZoneSimulation.Width * 0.5f + 0.5f;
                float cz = (sec.MinZ + sec.MaxZ) * 0.5f - ZoneSimulation.Height * 0.5f + 0.5f;
                float w = sec.MaxX - sec.MinX + 0.9f;
                float d = sec.MaxZ - sec.MinZ + 0.9f;
                sectorTiles.Add(Box(root, cx, 0.001f, cz, w, 0.003f, d, SectorColor(sec.Owner, false)));
            }

            // Static rocks & build plot highlights
            foreach (int rockCell in sim.Rocks)
            {
                var p = Anchor(Point(rockCell), "Rock");
                for (int n = -1; n <= 1; n++)
                    Ball(p, n * 0.24f, 0.14f, n * 0.15f, 0.55f, 0.78f - 0.35f * Mathf.Abs(n), "9E9B84");
            }

            foreach (var dep in sim.Deposits)
            {
                var p = Anchor(Point(dep.Cell), "Deposit_" + dep.Cell);
                BuildDepositVisual(p, dep.ResourceIndex);
                depositRoots[dep.Cell] = p;
            }

            for (int c = 0; c < ZoneSimulation.CellCount; c++)
            {
                if (!ZoneSimulation.Plot(c)) continue;
                plotCells.Add(c);
                var pt = Point(c);
                var pad = Box(root, pt.x, 0.012f, pt.z, 0.9f, 0.014f, 0.9f, "F5D17D");
                pad.gameObject.SetActive(false);
                plotPads.Add(pad);
            }
        }

        static Mesh ExtractPrimitiveMesh(PrimitiveType type)
        {
            var temp = GameObject.CreatePrimitive(type);
            var mesh = temp.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(temp);
            return mesh;
        }

        Material Paint(string code)
        {
            if (palette.TryGetValue(code, out var m)) return m;
            ColorUtility.TryParseHtmlString("#" + code, out var c);
            m = template != null ? new Material(template) { name = code } : new Material(fallbackShader) { name = code };
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", 0.08f);
            palette.Add(code, m);
            return m;
        }

        void Tint(Renderer renderer, string code)
        {
            var material = Paint(code);
            renderer.sharedMaterial = material;
            block.SetColor("_BaseColor", material.GetColor("_BaseColor"));
            renderer.SetPropertyBlock(block);
        }

        Transform Shape(Transform parent, Mesh mesh, Vector3 pos, Vector3 size, string color)
        {
            var go = new GameObject("Part");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            Tint(renderer, color);
            return go.transform;
        }

        Transform Box(Transform p, float x, float y, float z, float w, float h, float d, string color) =>
            Shape(p, cubeMesh, new Vector3(x, y, z), new Vector3(w, h, d), color);

        Transform Ball(Transform p, float x, float y, float z, float w, float h, string color) =>
            Shape(p, sphereMesh, new Vector3(x, y, z), new Vector3(w, h, w), color);

        Transform Anchor(Vector3 pos, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(root, false);
            t.localPosition = pos;
            return t;
        }

        static string SectorColor(FactionId owner, bool dimmed)
        {
            if (dimmed) return "4E5B59";
            if (owner == FactionId.Player) return "88B874";
            if (owner == FactionId.Enemy) return "B4796B";
            return "9BB676";
        }

        void BuildDepositVisual(Transform p, int resourceIndex)
        {
            if (resourceIndex == 0) // Wood
            {
                for (int n = -1; n <= 1; n++)
                {
                    float x = n * 0.28f, z = Mathf.Abs(n) * 0.22f;
                    Box(p, x, 0.34f, z, 0.13f, 0.68f, 0.13f, "77482E");
                    Ball(p, x, 0.82f + n * 0.08f, z, 0.64f, 0.92f, n == 0 ? "317359" : "468957");
                }
            }
            else if (resourceIndex == 1) // Stone
            {
                for (int n = -1; n <= 1; n++)
                    Ball(p, n * 0.24f, 0.14f, n * 0.16f, 0.56f, 0.86f - 0.4f * Mathf.Abs(n), "85909D");
                Box(p, 0, 0.5f, -0.18f, 0.16f, 0.24f, 0.16f, "DDE7EE").localRotation = Quaternion.Euler(12, 0, 26);
            }
            else // Food
            {
                Ball(p, 0, 0.2f, 0, 0.92f, 0.6f, "487D40");
                for (int n = 0; n < 8; n++)
                    Ball(p, 0.34f * Mathf.Sin(n * 2.1f), 0.38f, 0.34f * Mathf.Cos(n * 2.1f), 0.12f, 0.13f, "CB354A");
            }
        }

        void BuildBuildingVisual(Transform p, BuildingKind kind, FactionId owner)
        {
            string roof = owner == FactionId.Player
                ? (kind == BuildingKind.Home ? "E8AE50" : kind == BuildingKind.Barracks ? "2B6F8E" : kind == BuildingKind.MilitaryOutpost ? "3A8C86" : "427C80")
                : (kind == BuildingKind.Home ? "C46A4D" : kind == BuildingKind.Barracks ? "8C2F39" : "A63A46");
            string wall = owner == FactionId.Player ? "EAC591" : "D6B5A3";

            if (kind == BuildingKind.CivilOutpost || kind == BuildingKind.MilitaryOutpost)
            {
                Box(p, 0, 0.45f, 0, 0.56f, 0.9f, 0.56f, kind == BuildingKind.MilitaryOutpost ? "7D848D" : wall);
                Box(p, 0, 0.96f, 0, 0.72f, 0.16f, 0.72f, roof);
                Box(p, 0.26f, 1.25f, 0, 0.06f, 0.5f, 0.06f, "6E472B");
                Box(p, 0.44f, 1.38f, 0, 0.34f, 0.2f, 0.04f, owner == FactionId.Player ? "3AA6A6" : "C94141");
                return;
            }

            Box(p, 0, 0.25f, 0, 0.86f, 0.5f, 0.76f, wall);
            Box(p, 0, 0.17f, -0.39f, 0.24f, 0.34f, 0.04f, "59372D");
            for (int n = -1; n <= 1; n += 2)
                Box(p, n * 0.24f, 0.6f, 0, 0.68f, 0.13f, 1.02f, roof).localRotation = Quaternion.Euler(0, 0, -n * 34);

            if (kind == BuildingKind.Workshop)
            {
                Box(p, 0.3f, 0.68f, 0.2f, 0.18f, 0.58f, 0.18f, "67686C");
            }
            else if (kind == BuildingKind.Barracks)
            {
                Box(p, -0.34f, 0.32f, -0.45f, 0.16f, 0.52f, 0.08f, "895330");
                Box(p, 0.34f, 0.32f, -0.45f, 0.16f, 0.52f, 0.08f, "895330");
                Box(p, 0, 1.05f, 0, 0.08f, 0.5f, 0.08f, "6E472B");
                Box(p, 0.18f, 1.18f, 0, 0.34f, 0.2f, 0.04f, owner == FactionId.Player ? "2A9D8F" : "C94141");
            }
            else if (kind == BuildingKind.Store)
            {
                for (int n = 0; n < 3; n++)
                    Box(p, -0.35f, 0.09f + n * 0.14f, -0.52f, 0.3f, 0.13f, 0.2f, "B87940");
            }
        }

        public void HighlightBuildPlots(ZoneSimulation sim, BuildingKind plan)
        {
            for (int i = 0; i < plotCells.Count; i++)
            {
                bool valid = plan != BuildingKind.None && sim.ValidateBuild(FactionId.Player, plan, plotCells[i]) == ZoneResult.Ok;
                plotPads[i].gameObject.SetActive(valid);
            }
        }

        public Vector3 PositionOfCivilian(int id) => civilianRoots.TryGetValue(id, out var t) ? t.position : Vector3.zero;
        public Vector3 PositionOfFighter(int id) => fighterRoots.TryGetValue(id, out var t) ? t.position : Vector3.zero;

        public void Sync(ZoneSimulation sim, float fraction, int selectedCivilianId, HashSet<int> selectedFighterIds)
        {
            // 1. Sectors & Fog of War
            for (int i = 0; i < sim.Sectors.Count; i++)
            {
                var sec = sim.Sectors[i];
                bool unexplored = sim.VisibilityAt(FactionId.Player, sec.CenterCell) == VisibilityState.Unexplored;
                Tint(sectorTiles[i].GetComponent<Renderer>(), SectorColor(sec.Owner, unexplored));
            }

            // 2. Deposits visibility/remaining
            foreach (var dep in sim.Deposits)
            {
                if (!depositRoots.TryGetValue(dep.Cell, out var t)) continue;
                bool seen = sim.VisibilityAt(FactionId.Player, dep.Cell) != VisibilityState.Unexplored;
                t.gameObject.SetActive(seen && dep.Remaining > 0);
            }

            // 3. Buildings (rebuild visual on ownership transfer so captured roofs flip atomically!)
            for (int i = 0; i < sim.Buildings.Count; i++)
            {
                var b = sim.Buildings[i];
                bool created = !buildingRoots.TryGetValue(b.Id, out var t);
                bool ownerChanged = !created && buildingOwners[b.Id] != b.Owner;
                if (ownerChanged)
                {
                    Object.Destroy(t.gameObject);
                    buildingRoots.Remove(b.Id);
                    created = true;
                }
                if (created)
                {
                    t = Anchor(Point(b.Cell), $"{b.Owner}_{b.Kind}_{b.Id}");
                    BuildBuildingVisual(t, b.Kind, b.Owner);
                    buildingRoots[b.Id] = t;
                    buildingOwners[b.Id] = b.Owner;
                }
                bool visible = b.Owner == FactionId.Player || sim.VisibilityAt(FactionId.Player, b.Cell) != VisibilityState.Unexplored;
                t.gameObject.SetActive(visible);
            }

            // 4. Civilians
            for (int i = 0; i < sim.Civilians.Count; i++)
            {
                var c = sim.Civilians[i];
                if (!civilianRoots.TryGetValue(c.Id, out var t))
                {
                    t = Anchor(Point(c.Cell), $"Civilian_{c.Id}");
                    Ball(t, 0, 0.015f, 0, 0.5f, 0.025f, "FFE674"); // selection ring
                    Ball(t, 0, 0.17f, 0, 0.22f, 0.26f, c.Owner == FactionId.Player ? "207E89" : "A65446");
                    Ball(t, 0, 0.35f, 0, 0.22f, 0.21f, i % 2 == 0 ? "D49364" : "A56443");
                    Ball(t, 0, 0.41f, -0.015f, 0.24f, 0.14f, "4B332B");
                    var bag = Box(t, 0, 0.2f, -0.14f, 0.16f, 0.16f, 0.14f, "A7532E");
                    civilianRoots[c.Id] = t;
                    civilianCargo[c.Id] = bag;
                }

                bool show = c.Task != CivilianJob.Exited &&
                            (c.Owner == FactionId.Player || sim.VisibilityAt(FactionId.Player, c.Cell) == VisibilityState.Visible);
                t.gameObject.SetActive(show);
                if (!show) continue;

                float u = (sim.Tick % sim.Rules.workerStepTicks + fraction) / sim.Rules.workerStepTicks;
                Vector3 dir = Point(c.Cell) - Point(c.From);
                t.position = Point(c.From) + dir * u;
                if (dir.sqrMagnitude > 0.0001f) t.forward = dir;
                t.GetChild(0).gameObject.SetActive(selectedCivilianId == c.Id);
                t.GetChild(1).localPosition = Vector3.up * (0.17f + dir.sqrMagnitude * 0.024f * Mathf.Sin(u * Mathf.PI));

                bool carries = c.Cargo(0) + c.Cargo(1) + c.Cargo(2) + c.Cargo(3) > 0;
                var cargoTransform = civilianCargo[c.Id];
                cargoTransform.gameObject.SetActive(carries);
                if (carries) Tint(cargoTransform.GetComponent<Renderer>(), c.Item < 0 ? "E7BC85" : resourceColors[c.Item]);
            }

            // 5. Combat Units
            for (int i = 0; i < sim.Fighters.Count; i++)
            {
                var u = sim.Fighters[i];
                if (!fighterRoots.TryGetValue(u.Id, out var t))
                {
                    t = Anchor(Point(u.Cell), $"Fighter_{u.Owner}_{u.Kind}_{u.Id}");
                    Ball(t, 0, 0.02f, 0, 0.65f, 0.03f, "FFE674"); // selection ring
                    string tunic = u.Owner == FactionId.Player
                        ? (u.Kind == UnitKind.Melee ? "1F6F8B" : "3B9A9C")
                        : (u.Kind == UnitKind.Melee ? "A83232" : "C75B39");
                    Ball(t, 0, 0.22f, 0, 0.28f, 0.34f, tunic);
                    Ball(t, 0, 0.44f, 0, 0.24f, 0.23f, "D49364");
                    Ball(t, 0, 0.52f, 0, 0.26f, 0.14f, u.Owner == FactionId.Player ? "2A475E" : "5C2424"); // helmet
                    // Weapon/shield silhouette (calm, stylized)
                    if (u.Kind == UnitKind.Melee)
                    {
                        Box(t, 0.18f, 0.28f, 0.14f, 0.06f, 0.56f, 0.06f, "7A4F2A"); // spear
                        Box(t, -0.18f, 0.24f, 0.1f, 0.14f, 0.28f, 0.06f, "B58D55"); // shield
                    }
                    else
                    {
                        Box(t, 0.18f, 0.32f, 0.14f, 0.05f, 0.38f, 0.16f, "8C5A32"); // sling/bow
                    }
                    fighterRoots[u.Id] = t;
                }

                bool show = u.State != UnitState.Withdrawn &&
                            (u.Owner == FactionId.Player || sim.VisibilityAt(FactionId.Player, u.Cell) == VisibilityState.Visible);
                t.gameObject.SetActive(show);
                if (!show) continue;

                var cfg = sim.Rules.UnitFor(u.Kind);
                float step = Mathf.Clamp01(1f - (u.MoveTimer - fraction) / Mathf.Max(1, cfg.moveStepTicks));
                Vector3 dir = Point(u.Cell) - Point(u.From);
                t.position = Point(u.From) + dir * (dir.sqrMagnitude > 0.0001f ? step : 1f);
                if (dir.sqrMagnitude > 0.0001f) t.forward = dir;

                // Calm non-gory attack windup tilt
                float pitch = u.Phase == CombatPhase.Windup ? -12f : (u.Phase == CombatPhase.Recovery ? 12f : 0f);
                t.GetChild(1).localRotation = Quaternion.Euler(pitch, 0, 0);
                t.GetChild(0).gameObject.SetActive(selectedFighterIds.Contains(u.Id));
            }
        }

        public void Dispose()
        {
            foreach (var m in palette.Values) Object.Destroy(m);
            palette.Clear();
            foreach (var t in buildingRoots.Values) if (t != null) Object.Destroy(t.gameObject);
            foreach (var t in civilianRoots.Values) if (t != null) Object.Destroy(t.gameObject);
            foreach (var t in fighterRoots.Values) if (t != null) Object.Destroy(t.gameObject);
            foreach (var t in depositRoots.Values) if (t != null) Object.Destroy(t.gameObject);
        }
    }
}
