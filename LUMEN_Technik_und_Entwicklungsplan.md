# LUMEN – Technisches Architekturkonzept und Entwicklungsfahrplan

Version 0.1 · 29.12.2026
Ergänzung zu LUMEN_Game_Design_Document.md. Diese Architektur ist eine begründete Empfehlung; verbindliche Spielregeln stehen im GDD. Nicht ausgeführt oder mit Unity verifiziert.

## 1. Technologie und Vorprüfung

- Unity, C#, Universal Render Pipeline (URP); Android und iOS, Smartphone/Tablet im Querformat, optional Maus/Tastatur. Keine Festlegung auf eine unüberprüfte Versionsnummer: zuerst installierte Unity-Versionen, Hub, LTS-Support, Plattformmodule und Package-Kompatibilität feststellen. Bei neuem Projekt eine stabile, aktuell unterstützte LTS-Konfiguration wählen und in ProjectVersion.txt/manifest.json/packages-lock.json dokumentieren. Neue Abhängigkeiten über offizielle Dokumentation prüfen.
- Lokale C#-Domänenlogik möglichst ohne UnityEngine-Abhängigkeit, Unity als Rendering-, UI-, Input-, Audio- und Plattformadapter. IL2CPP/AOT-kompatible Serialisierung und Linker/Stripping testen; keine Runtime-Codegenerierung voraussetzen.
- Unity auf Mac mit geeignetem Apple-Toolchain/Signing für finale iOS-Builds verifizieren; PC allein ersetzt nicht den realen Gerätebuild. Keine angeblich erfolgreich erstellten iOS-Binaries ohne Nachweis. Android-SDK/NDK/JDK und Buildmodule über geprüfte Unity-Konfiguration.
- Git, Textdatei-Serialisierung der Assets, sichtbare .meta-Dateien, Unity-gerechtes .gitignore; Library/Temp/Logs/Builds/Secrets nicht im Repo. Assets und Videos ggf. Git LFS nach Zustimmung, keine ungeprüften Asset-Pakete herunterladen/kaufen.
- Keine kostenpflichtigen Onlinedienste/Accounts/SDKs ungefragt einrichten. In Prototypen lokale Fakes. Erst nach Feature-Spike Kosten, Lizenz, Datenschutz und Gerätekompatibilität abklären.
- Mobile Zielhardware ist noch offen; reale Messwerte vor Perf-Freigabe. Kein ausgedachter Benchmark.

## 2. Schichten und Modulverantwortung

Empfohlene Struktur für neues Projekt (an vorhandenes Repo anpassen, keine parallele ungenutzte Struktur):

```text
LUMEN/
  AGENTS.md
  README.md
  docs/
    LUMEN_Game_Design_Document.md
    LUMEN_Technik_und_Entwicklungsplan.md
    LUMEN_Codex_Master_Prompt.md
    decisions/
    test-reports/
  Assets/
    Lumen/
      Core/             # IDs, numerische Typen, Tick, RNG, Commands, Events
      Simulation/       # World, Occupancy, Population, Economy, Combat
      AI/               # Planer/Strategieprofile, Befehlsausgabe
      Campaign/         # Zone/Epoch, Victory, Expedition, Legacy
      Progression/      # Forschung, Flux, Artefakt-Erweiterung
      Persistence/      # Save schema, snapshots, journals, upgrades
      Networking/       # transport adapter, authority, sync, rejoin
      Content/          # data definitions / catalog, validation
      Presentation/     # 3D views, Animator, VFX, camera, audio
      UI/               # HUD, Panels, Input, Localization, Tutorial
      Platform/         # lifecycle, account/ads/IAP adapters (fakes first)
      Editor/           # map tools, content validation, debug inspector
      Tests/
        EditMode/
        PlayMode/
      Scenes/
      Art/              # original placeholders / licensed assets
      Audio/
  Packages/
  ProjectSettings/
```

Assembly definitions, klare Richtung: Core <- Simulation/AI/Campaign/Progression <- Application/Adapters <- Presentation/UI. Persistence/Network verwenden versionierte DTOs; keine gegenseitigen zirkulären Abhängigkeiten. Keine All-in-one-MonoBehaviour/GameManager-Klasse. Domain mit Interfaces für Clock, RNG, Storage und Transport; UI bindet ReadModel/Events, mutiert keinen Spielzustand. Editor-Tools nicht in Runtime-Build. Inhalt über ScriptableObjects/JSON o. Ä. mit stabilen IDs und Validierung; Authoring-Daten in Runtime-Records kompilieren, keine Unity-Objektreferenzen als Save-IDs.

## 3. Simulationsmodell

### 3.1 Autoritativer Zustand
- Fixe logische Tick-Rate (ENTWURF für Spike: 10–20 Hz, getrennt von Darstellung). Keine Spieler-Pause oder variabler Tempo-Multiplikator. Render-Frames/Animationen interpolieren zwischen Zuständen. Datenänderungen ausschließlich über validierte Befehle; Defeat/Win, Flux, Inventar bleiben logisch und transaktional.
- SimTime als Tick, nicht Systemzeit; keine Zeitsprünge durch Änderung der Geräteeinstellung. Reproduzierbar definierte Reihenfolge von Systemen und Iterationen (sortierte stabile IDs), explizit gespeicherter deterministischer RNG mit Seed und State.
- Floats in Rendering erlaubt; für autoritative Werte Quantisierung/Festkomma/Integer und geprüfte reproduzierbare Rechenpfade erwägen. Unity-Physik/NavMesh nicht als plattformübergreifend deterministisch voraussetzen. Für Bewegung: deterministische Grid/Graph-Navigation mit stabiler Tie-Break-Reihenfolge oder autoritative Positionskorrekturen/Snapshots. Teste Gleichheit von Zustandshashes nach Replay und Plattformwechsel, bevor Determinismus behauptet wird.
- Entkopple Logikobjekte von GameObjects: EntityId, Komponentendaten/Arrays, räumlicher Index. Unity DOTS/ECS oder Jobs/Burst nur nach Spike und mit sauberer Abhängigkeit; nicht vorab erzwingen. Pooling, Sichtbarkeits-/LOD-Stufen, begrenzte Updates für visuelle NPCs.
- Einheiten-/Zellbelegung, Inventarreservierung, Produktionsjobs und Kampf werden in voneinander getrennten, testbaren Systemen verarbeitet. Ereignisse für Audio/UI/Animationen sind nicht neuerliche Commands.
- Kommandobeispiele: PlaceBuilding, SetPriority, AssignWorker, StartResearch, SelectFormation/MoveGroup/AttackTarget, DispatchExpedition, ExportGoods, ConfirmZoneCompletion, RequestRewind. Auswahl/Kamera ist lokal und kein simrelevanter Command, Formation/Aufgabenänderung schon. ValidateOwnership, Tech, Cost, Range, State, Cooldown; saubere Ablehnungsgründe.
- Tick-Reihenfolge explizit: Eingaben validieren -> Reservierung/Transport -> Bau/Produktion/Forschung -> Bewegung/Kampf -> Kontrolle/Sieg -> Economy/Legacy-Transaktionen -> Events/StateHash. Implementation kann Reihenfolge durch ADR anpassen, Tests belegen Invarianten.

### 3.2 Economy/Logistik
Bestand pro Lager/Container mit ItemId, Menge, reserviert, verfügbar; Jobs reservieren Input/Outputplatz, tragen eindeutig markierte Güter; Transaktionen debit/credit oder Rückgabe bei Abbruch. Produktion startet nur bei erfüllten Bedingungen, schreibt Output genau einmal. Kein negatives Inventar; Inventarsummen und Rohstoff-Sinks (z. B. Bauen/Kauf/Ausbildung) in Testbuchhaltung prüfen. Navigation cached und invalidierbar, Transportwege übernehmen keinen unmöglichen Zustand. Einheit/Rohstoff im Save identifizierbar. Gebäudeübernahme wechselt Besitzer atomar; Arbeitszuweisung und Aufgaben bei Übergang bereinigen; kein unautorisiertes Gebäude löschen.

### 3.3 Legacy/Transport zwischen Zonen
Trenne ActiveZoneState (volle Simulation) vom LegacySettlementState (komprimiert, Bestände, Produktionsgraph, Kapazität, Personal, Zeitmarke, verfügbare Vorkommen, exportfähige Menge). Vereinfachter Modellschritt pro Intervall, gleiche Ressourcenbilanzen. Formeln: available = Bestand + zulässiger Output − Eigenbedarf − Reservierungen; export = max(0, min(available, Netz-/Transport-/Lagerkapazität)). Defizit stoppt Export ohne Pflichtbesuch. Bei Reaktivierung Materialisierung aus kanonischem Legacy-State; keine zweite parallel laufende Sim. Versand/Ankunft mit eindeutiger TransactionId und Pending/Delivered/Cancelled. Globales Kampagnenjournal und Zonentransaktionen mit EpochId/ZoneId/TimelineId koppeln. Save-Rewind darf Lieferungen nicht doppelt auslösen; prototyp initial nur Transfers an klaren Grenzen committen oder gesamte relevante Transaktionssicht im Snapshot rücksetzen. Zustandsübergabe und Abgleich per Conservation-Tests. Kein Offline-Realzeit-Farming als empfohlener Default.

## 4. Persistenz, Flux, Zeitreise
### 4.1 Persistenz
- Kanonische Save-DTOs, SchemaVersion, ContentVersion, GameBuild, CampaignId, ZoneId, TimelineId, Tick, stable IDs, RNG, world, player/AI state, progression/quests, pending jobs and transactions. MetaLedger separat logisch, aber zusammen atomar speichern (journal/transactional commit); ungeprüfte Clientdaten nicht als Serverwahrheit.
- Strategischer Save (Campaign/Zone/Legacy), Metadaten (Flux/Upgrades/RewardClaims), UserSettings (Audio/Language/Input). Trenne reversible Daten und nicht rücksetzbare Buchungen. Settings nicht rewind.
- Crashsicher: temp write + IntegrityCheck + atomarer Replace soweit Plattform unterstützt, letztes gültiges Backup, Versionsmigration, Testload. Falsche Versions-/Hash- oder kaputte Daten nicht heimlich überschreiben, Recovery anbieten. Keine Kundendaten in Logs.
- Snapshot-Ring plus zeitlich erweiterte Snapshots/Command log. Turnback rekonstruieren aus Snapshot <= target tick und replay bis Ziel. Zeitfenster/Kosten/Upgrades in Content; Speicherbudget und Checkpoint-Intervall messen. Alte Timeline explizit deaktivieren und nicht als zweite aktive Linie laufen lassen.
- Rewind erst prüfen (Modus, Reichweite, Kosten, Meta-Flux), dann Restore vorbereiten, dann atomar Kosten + neue Timeline committen; bei Fehler kein Verbrauch und kein halber Zustand. UI Preview und Bestätigung; Einstiegs-Prototyp nur Zone. Persistent RewardClaimId verhindert Mehrfachsieg-Buchungen. Rollback-Kosten nicht rücksetzbar.
- Detaillierte Eventtransaktionen/Revisionen für spätere erweiterte Reichweite. Zonen-/Epochenübergreifenden Rewind bis Entscheidung D01 sperren. In PvP hart abweisen, nicht nur UI ausblenden. Coop erst nach Consent-Entscheidung.
- Offline save-on-background (empfohlener Lifecycle-Schutz), sicherer Wiederanlauf. Kein manuelles Load-System zum freien Zurückspulen: normaler Weiter-Spielstand und Recovery-Backup unterscheiden, weil Flux das absichtliche Zurückreisen regelt. Debug-/Test-Tools außerhalb Release.

## 5. KI
Hierarchischer Entscheidungsplaner mit Beobachtung nur legitimer Sicht und denselben Commands/Kosten. Profilgewichte für Wirtschaft/Expansion/Verteidigung/Angriff/Forschung. Budget/Cadence je AI, z. B. Planungsintervalle, Gruppenpläne und hysteresis; kein versteckter Ressourcenbonus. Tests: AI hält Kosten/Visibility-Regeln, kann einen Ressourcenpfad bauen, Gegner greift vorbereitet an, weicht nicht per Cheat aus. Schwierigkeit pro Zone (fester Seed/Profile), Tests reproduzieren Replays. KI darf in Tests skriptbare Situationen erhalten, aber keine produktiven Cheat-APIs. Keine KI-Diplomatie.

## 6. Mehrspieler
- Architektur ab Anfang network-ready, aber kein Netzwerkcode vor stabilem lokalen Command/Replay-Kern. Separate Transport-Schnittstelle, lokaler Host/Serveradapter und später autoritativer Host/Dedicated Server. Entscheidung nach Latenz-, Kosten-, Hosting-, Cheating- und Reconnect-Spike. Nicht auf reinen Lockstep ohne Determinismus-Beleg vertrauen.
- Server/Host simuliert kanonisch, validiert Ownership, Tick-Zuordnung, Sequenz, Commands; Clients zeigen interpoliert, senden Inputs, empfangen Snapshots/Deltas. LAN-/Loopback-Tests, Paketverlust, Latenz, Reihenfolge, Wiederverbindung, Version/ContentHash, Zustandschecks. Keine vertrauenswürdigen Entscheidungen auf dem Client (PvP insbesondere). Rejoin Snapshot + nachfolgende Command-Events; keine doppelten Belohnungen.
- Koop: zwei getrennte benachbarte Zivilisationen als Testannahme; Partien gemeinsam mit Gegnern, eigene Wirtschaft/Forschung/Truppen. Warenhandel transaktional mit Bestandsprüfungen. Anzahl, Kampagnen- und Fortschrittssynchronisierung final mit Auftraggeber entscheiden. Kein manuelles Pausieren. Abbruch/Reconnect/Hostmigration Policy festlegen, nicht im Hintergrund verschwinden lassen.
- Zeitreise nur gemeinsam konsistent, mit autoritativem Ziel-Tick, kontrollierter Zustimmung und Meta-Buchung; PvP niemals. Ledger/RewardClaimId vor Wiederholung sichern. Temporäre Unterbrechung für technische Resynchronisierung ist kein zugänglicher Spielpause-Button.
- Offline-Progress und Online-Rangliste getrennt vertrauensbewerten; Offline-Save darf nicht beliebig kompetitive Vorteile autorisieren. Artefakt-Fairness oder Impuls-Energie noch offen. Für Online-Account/Crossplay Provider nach Prüfung und Einwilligung wählen; Serverbetrieb/Hostingkosten kalkulieren.

## 7. Darstellung, Mobile Performance und Eingaben
- URP: mobile Qualitätsprofile, LODs, baked/effiziente Beleuchtung, instancing/batching, Texturkompression pro Ziel, Schatten-/VFX-Limits, ObjectPools, Animation-Culling. Sichtbare NPCs aus Simstate interpolieren; Fernfiguren vereinfachen, UI nicht für jedes Entity live erzeugen. Karten-Chunking und Streaming prüfen.
- Kameramodus über ICamera/CameraState; Strategiekamera und Beobachterkamera teilen dieselbe Szene/Sim. Projektion/Zoom, Raycasts, Layer, Near-Camera LOD, stabile Übergabe. Frühes Spielfeld in 3D so gebaut, dass Close-up nicht in leere Gebäude-/Gitteransicht kippt. First-Person aktive Steuerung/Interaktionen erst Endgame-Meilenstein, gleiche Commands.
- Touch/Input: action maps für Strategy, Select, Pan/Zoom/Rotate, Observe, später FirstPerson. UI bekommt beim Touch über UI Priorität; Gesten verhindern Fehlbefehle. Maus, Keyboard optional, Rebind als späteres UX-Feature. Input package Version prüfen.
- Phone landscape/tablet layout: adaptive Flex/LayoutGroups/UIToolkit oder Canvas (Spikes), klare Safe Areas, Größen, Textlokalisierung, Kontrast. Keine Pause/Tempoelemente. Mouse input nicht für Touch erzwingen.
- Messwerte: Gerätematrix + reale FPS/frame time (CPU/GPU), GC allocation, resident memory, Ladezeit/Snapshot latency, Akku/Temperatur über definierte Sessions. ENTWURF für Ziel: stabile 30 FPS auf vereinbartem Baseline-Gerät; 60 optional. Prototyp-Budget z. B. 100 aktive Sim-Figuren, höhere Laststufen 200/500 nur als Test, keine Produktzusage. Zielgeräte und finaler Maximalumfang offen. Benchmarks nicht als erfüllt markieren ohne Messdaten.

## 8. Content-Pipeline, Audio, Historie, Lokalisierung
- Building/Resource/Recipe/Unit/Formation/Tech/Epoch/Map/AIPersonality/AudioCue als stabile Records, optionale ArtifactDefinition erst nach Entscheidung. Validierung: IDs einzigartig, Referenzen, Voraussetzungen azyklisch, nicht-negative Kosten, plausible Waypoint-/Spawn-Routen, DE/EN-Texte vorhanden. ContentCatalog Hash für Save/Net.
- Kampagnenkarten kuratiert und versioniert; Generator später mit Seed/Constraints/Biome/Balance-Prüfung. Keine zufällige Karte ohne erreichbare Rohstoffe und funktionierenden Siegpfad. Editor-Validierung und Seed-Regressionstests.
- AudioDirector reagiert auf seltene Start-/Neuerungsereignisse, cooldown, Musik -> Ruhe -> Wiederholung bei Inaktivität. Ambient ortsabhängig und getrennte Mixer. Glatte Fades. Keine Wechsel pro Kampfattacke. Stummmodus/Untertitel/DE+EN. Nur original/lizenziert.
- Historische Filme separater Content (Storyboard, Faktenblatt/Quellen, Lizenz, Übersetzung, Voiceover, Captions). VideoPlayer/Timeline/5.1 o. ä. nur nach Kompatibilitätstest; empfehle Stereo für mobile Baseline. Offline Fallback: lokaler Text/Chronik, Video optional Download; redaktionell geprüft. Niemals erfundene Fakten oder Lizenzstatus als bestätigt ausgeben.

## 9. Monetarisierung/Accounts/Plattform
IAds, IEntitlements, IUserAccount, ICloudSave als Plattforminterfaces; no-op/fake im Prototyp. Ads nur an definierten Safe Points, nie blockierend ohne Internet; Ad-Free-Entitlement dauerhaft wiederherstellbar nach Store-Regeln. Preisziel 2,99 EUR, lokaler Preis aus Store, keine hardcodierte Preiswerbung vor Einrichtung. Kein Vorteil per Ads/IAP. Keine Test- oder Produktions-Keys ins Repo; Store-Billing, Datenschutz/Alter/Consent/Abos und mögliche Cross-Store-Zuordnung anhand aktueller Primärquellen prüfen und Freigabe einholen. Auth optional im Singleplayer; Cloud conflict: compare revision/device/local/save time, Nutzerwahl/Backup statt Überschreiben. Keine Client-Replays als alleinige vertrauenswürdige PvP-Belohnung.

## 10. Entwicklungsmeilensteine

| M | Ziel / Inhalt | Abnahmetor |
|---|---|---|
| 0 | Repo-/Toolchain-Prüfung; Daten/Regeln, ADRs, Unity-Kompatibilität, Testfallsammlung | Toolchain belegt; vorhandenes Projekt unverändert oder sichere Initialisierung; Backlog und Risiken bestätigt |
| 1 | Steinzeit-Vertikalschnitt: handgefertigte Testzone, Gebäude/Platzierung, autonome Arbeit, Lager/physische Transporte, 4 Testressourcen, Wohnen, Kameras, DE/EN-Minimaltexte | Bauen, Produktion, Transport und Engpässe interaktiv; neue Bewohner; Bestandstests; Smartphone/Tablet-Layout; Alt/Playmode Tests |
| 2 | KI-Gegner, Kampf/1s-Richtwert, Formationen, Territorien, Flucht/Übernahme, Forschung, Sieges-/Verlustpfad | Zone komplett gewinn- und verlierbar; kein ziviles Targeting, alle Gebäude übernommen; faire KI; keine Diplomatie/Versorgung/Pause/Tempo |
| 3 | Persistenz/Flux: Save/Load, Rang/Meta-Ledger, Sichtbarkeit/Replay, Zeitreise innerhalb Zone | Restart/Restore und Replay; Kosten irreversibel, kein doppelter Reward, korrupte Save sicher wiederherstellen, kein Rewind im PvP; D01 bestätigen |
| 4 | Zweite Testzone/Epochenwechsel, Expedition, wirtschaftliches Vermächtnis, Übergangsfilm-Platzhalter | echte Überschüsse, keine Duplikation; freiwilliger Besuch; Schlüsseltechnologien + Siege nötig, kein Pflichtalarm aus Altzonen |
| 5 | Netzwerk-Spike und Koop-Vertikalschnitt | getrennte benachbarte Zivilisationen, Handel, autoritative Commands, Sieg/Sync/Rejoin Tests, geklärte gemeinsam gültige Zeitreisen |
| 6 | Kampagnen-/Koop-Produktion in bewusst priorisierten Epochen | Epochen je eigener Content/Spieltest, regionale Geschichten geprüft, DE/EN Filme und UI; keine Freigabe ohne Leistung und Rechte |
| 7 | Raumfahrt/First-Person- und Interplanetar-Vertikalschnitt | Strategie/Ich nahtlos, gemeinsame Sim, Planet/Raumstation, Bau/Handel, keine uneingelösten Welt- oder Speicherversprechen |
| 8 | Release-Härtung der Kampagne/Koop | Android/iOS echte Geräte, Offline/Online-Saves, Ads/Entitlement/Konto nach Freigabe, Compliance, Accessibility, Store-Builds |
| 9 | PvP | faire Autorität, keine Rewinds, Artefakte/Impuls nur nach Entscheidung, Wettbewerb/Matchmaking/Reconnect/Sicherheit |
| 10 | Freies Spiel/Sandbox | Seeded Generator validiert Spielbarkeit, freies/kreatives Bauen, getrennte Regeln, mobile Leistung |

M1–M5 ist eine iterierbare pre-alpha, nicht die Behauptung, ein ganzes Studio-Spiel in einem Prompt fertigzustellen. M6–M8 können in Teilmeilensteine nach Epochen geteilt werden; erste externe Veröffentlichung erst nach abgestimmtem Contentumfang. Keine künstliche Kalenderfrist. Nach jedem Meilenstein Spieltest und Freigabe, dann nächster. Content/Mehrspieler sind kostspielige Risiken; zuerst die Kernmechaniken nachweisen. Kritische Architektur vorab testen, keine irreversible Servicebindung.

## 11. Mindest-Testmatrix
- EditMode/Unit: Baukosten, Wohnungsszenario, Input-/Outputreservierungen, Lagerengpässe, Transportabbruch, Tech-Prerequisites, AI-Nebel/kein Cheat, Formation Slots, Angriffsintervall 1s bei unterschiedlichen Render-FPS, Flucht/Übernahme, Sieg einmalig.
- Persistenz: Save->Load identischer StateHash, beschädigter Save/Recovery, Versionsmigration, deterministisches Replay, Rewind auf älteren Tick, zu wenig Flux abgelehnt, Kosten und Upgrades persistent, idempotenter Sieg, Rückreise-/Legacy-Transfer-Ressourcensumme, PvP-Rewind hard reject.
- PlayMode: Kampagnen-Aufgabe vom Siedlungsbeginn bis Sieg, Gegenfall Niederlage, Gegner greift, alle Gebäude gewechselt, Kamera/Touch/Tablet, Locale DE/EN, Audioereignisse + Ruhe, Open/Close Legacy ohne Pflicht, Profil verändert keine Geschwindigkeit.
- Netzwerk: 2 Clients getrennte Besitzer, invalid commands abgelehnt, Handel nur einmal, Latenz/Drop/Rejoin, identische server state, Koop Sieg, Flux-Ablehnung ohne Mutation; PvP verboten.
- Device/UX: Android Build/Start auf tatsächlichem Gerät, iOS mit Mac/Device, Unterbrechung/Hintergrund, keine Online-Abhängigkeit, Ads/Entitlement Fakes und dann Sandbox Store, fehlende Ad verhindert nichts, Safe Areas, mobile Performance-Messung, Temperatur/Batterie.
- Qualitätsbericht trennt ausgeführt/pass, ausgeführt/fail, nicht ausgeführt mit Grund. Bei fehlender Unity-Installation: nur tatsächlich ausgeführte Code-/Datei-/statische Tests melden; reproduzierbare Anleitung liefern, nicht „alles grün“ erfinden.

## 12. Projektrisiken / explizite Grenzen
1. Umfang: Zahl Epochen, Filme, Karten und aktive Ich-Perspektive entsprechen einem mehrstufigen Studio-Projekt; zuerst M1–M4.
2. Determinismus, Timeline/Legacy, Multiplayer: Architekturspikes statt blindem Lockstep. Keine zustandslosen Effekte im Rewind verlieren.
3. Mobile 3D + viele NPCs: echte Messung und sichtbare Sim-/Rendertrennung.
4. Koop+PvP+Cloud Geld/Datenschutz: Kosten und rechtliche Prüfung erforderlich; Preis 2,99 nicht als dauerhaft tragfähig voraussetzen.
5. Historische Fakten und Rechte: redaktionelle Freigabe und Quellen, kein Ableiten fiktiver Geschichtsdarstellung als Fakt.
6. Markenname LUMEN nicht geprüft. Slogan offen. Eigenständiges Design sicherstellen.
