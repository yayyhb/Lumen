# LUMEN – Technisches Architekturkonzept und Entwicklungsfahrplan

Version 0.2 · 30.12.2026

Zielarchitektur für den Wechsel auf Windows und durchgehende Ego-Steuerung. Die Spielregeln stehen im [GDD](LUMEN_Game_Design_Document.md), die Abgrenzung zum Bestand in [ADR 010](docs/decisions/010-PC-Ego.md). M6 ist abgenommen, M7 ruht. [PC-1](docs/test-reports/PC-1.md) erprobt die erste Holzlieferung. Die übrigen Etappen beschreiben den geplanten Umbau.

## 1. Technologie und Vorprüfung

- Bestehendes Projekt weiterverwenden. Unity 6000.7.1f1, C#, URP 17.7.0 und Input System 6.7.0 gemäß Projektdateien. Ein erstes lokales Testziel ist Windows x64 mit Mono, Maus und Tastatur. Keine Festlegung auf ein Release-Backend. Vor Paketwechseln offizielle Dokumentation und Projektverträglichkeit prüfen.
- Vorprüfung über `powershell.exe -NoProfile -File .\tools\Check-M0.ps1 -RequireUnity`. Zusätzlich vor der ersten PC-Abnahme das aktive Buildziel, die Qualitätsstufe PC samt Renderer und die tatsächlich gestartete Anwendung prüfen. Android und iOS bleiben optionale spätere Ziele.
- Lokale C#-Domänenlogik möglichst ohne UnityEngine-Abhängigkeit, Unity als Rendering-, UI-, Input-, Audio- und Plattformadapter. IL2CPP/AOT-kompatible Serialisierung und Linker/Stripping testen; keine Runtime-Codegenerierung voraussetzen.
- Git, Textdatei-Serialisierung der Assets, sichtbare .meta-Dateien, Unity-gerechtes .gitignore; Library/Temp/Logs/Builds/Secrets nicht im Repo. Assets und Videos ggf. Git LFS nach Zustimmung, keine ungeprüften Asset-Pakete herunterladen/kaufen.
- Keine kostenpflichtigen Onlinedienste/Accounts/SDKs ungefragt einrichten. In Prototypen lokale Fakes. Erst nach Feature-Spike Kosten, Lizenz, Datenschutz und Gerätekompatibilität abklären.
- Die Windows-Mindesthardware bleibt offen. Messergebnisse im Editor und in der ausführbaren Anwendung getrennt ausweisen.

## 2. Bestehende Module und geplanter Umbau

| Bestand in [Assets/Lumen](Assets/Lumen) | Verwendung im Windows-Entwurf |
|---|---|
| Simulation, AI | Produktionsketten, Reservierungen, Gebiet, Kampf, KI und Sicht weiterverwenden. Die Führungsperson als eigenen Akteur mit Position, Reichweite, Auftrag und Ladung anbinden. |
| ZonePrototype, ZoneView, CoopPanel | Die bisherige Kamera und das mobile HUD bleiben Referenz für alte Tests. Eingabe, Blick, Interaktionshinweise und Auftragsanzeige für die Ego-Szene trennen. |
| Campaign, Progression | Pflichtsiege, Forschung, Expedition und Vermächtnis übernehmen. Nachfolge ergänzen. Flux aus der regulären Regelverarbeitung lösen. |
| Persistence | Sicheres Schreiben und Backups weiterverwenden. Profile, Personen, Abstammung und Zonenstart nachvollziehbar versionieren. |
| Networking | Host-Prüfungen, getrennte Sitze und Wiederbeitritt ausbauen. Kein Vertrauen in vom Client gemeldete Treffer, Bestände oder Erben. |
| Resources, Editor | Historische Szenarien und zulässige Kombinationen als validierte Daten mit Übersetzungen. Tests des Altstands getrennt erhalten. |
| Space | Isolierter M7-Versuch. Später Bewegung, Cockpit, Rohstoffbilanzen und Routen neu bewerten. Keine Übernahme der Strategiekamera. |

Angestrebte Abhängigkeitsrichtung für neue Bausteine Core <- Simulation/AI/Campaign/Progression <- Application/Adapters <- Presentation/UI. Persistence/Network verwenden versionierte DTOs; keine gegenseitigen zirkulären Abhängigkeiten. Keine All-in-one-MonoBehaviour/GameManager-Klasse. Domain mit Interfaces für Clock, RNG, Storage und Transport; UI bindet ReadModel/Events, mutiert keinen Spielzustand. Editor-Tools nicht in Runtime-Build. Inhalt über ScriptableObjects/JSON o. Ä. mit stabilen IDs und Validierung; Authoring-Daten in Runtime-Records kompilieren, keine Unity-Objektreferenzen als Save-IDs.

## 3. Simulationsmodell

### 3.1 Autoritativer Zustand
- Fixe logische Tick-Rate (ENTWURF für Spike: 10–20 Hz, getrennt von Darstellung). Keine Spieler-Pause oder variabler Tempo-Multiplikator. Render-Frames/Animationen interpolieren zwischen Zuständen. Datenänderungen ausschließlich über validierte Befehle; Sieg, Tod, Nachfolge und Inventar bleiben logisch und transaktional.
- SimTime als Tick, nicht Systemzeit; keine Zeitsprünge durch Änderung der Geräteeinstellung. Reproduzierbar definierte Reihenfolge von Systemen und Iterationen (sortierte stabile IDs), explizit gespeicherter deterministischer RNG mit Seed und State.
- Floats in Rendering erlaubt; für autoritative Werte Quantisierung/Festkomma/Integer und geprüfte reproduzierbare Rechenpfade erwägen. Unity-Physik/NavMesh nicht als plattformübergreifend deterministisch voraussetzen. Für Bewegung: deterministische Grid/Graph-Navigation mit stabiler Tie-Break-Reihenfolge oder autoritative Positionskorrekturen/Snapshots. Teste Gleichheit von Zustandshashes nach Replay und Plattformwechsel, bevor Determinismus behauptet wird.
- Entkopple Logikobjekte von GameObjects: EntityId, Komponentendaten/Arrays, räumlicher Index. Unity DOTS/ECS oder Jobs/Burst nur nach Spike und mit sauberer Abhängigkeit; nicht vorab erzwingen. Pooling, Sichtbarkeits-/LOD-Stufen, begrenzte Updates für visuelle NPCs.
- Einheiten-/Zellbelegung, Inventarreservierung, Produktionsjobs und Kampf werden in voneinander getrennten, testbaren Systemen verarbeitet. Ereignisse für Audio/UI/Animationen sind nicht neuerliche Commands.
- Beispielbefehle für die neue Szene sind `MoveLeader`, `ReserveGathering`, `DeliverCargo`, `AssignWorker` und `PlaceBuilding`. Der Client liefert eine Absicht mit Ziel-ID. Die Simulation prüft Sitz, aktive Person, Reichweite, Sicht, Zustand, Kosten, Arbeitsplatz und Verfügbarkeit. Rückmeldungen sind lokalisierbare Ergebniscodes.
- Tick-Reihenfolge als Entwurf. Eingaben validieren, Bewegung und Reichweite prüfen, Waren reservieren und verarbeiten, Kampf auflösen, Tod und Fraktionsstatus ermitteln, höchstens einen Übergang festschreiben, anschließend Ereignisse und Zustandsprüfsumme erzeugen. Die Reihenfolge konkurrierender Endereignisse vor Umsetzung klären.

### 3.2 Wirtschaft und Logistik
Bestand pro Lager/Container mit ItemId, Menge, reserviert, verfügbar; Jobs reservieren Input/Outputplatz, tragen eindeutig markierte Güter; Transaktionen debit/credit oder Rückgabe bei Abbruch. Produktion startet nur bei erfüllten Bedingungen, schreibt Output genau einmal. Kein negatives Inventar; Inventarsummen und Rohstoff-Sinks (z. B. Bauen/Kauf/Ausbildung) in Testbuchhaltung prüfen. Navigation cached und invalidierbar, Transportwege übernehmen keinen unmöglichen Zustand. Einheit/Rohstoff im Save identifizierbar. Gebäudeübernahme wechselt Besitzer atomar; Arbeitszuweisung und Aufgaben bei Übergang bereinigen; kein unautorisiertes Gebäude löschen.

### 3.3 Legacy/Transport zwischen Zonen
Trenne ActiveZoneState (volle Simulation) vom LegacySettlementState (komprimiert, Bestände, Produktionsgraph, Kapazität, Personal, Zeitmarke, verfügbare Vorkommen, exportfähige Menge). Vereinfachter Modellschritt pro Intervall, gleiche Ressourcenbilanzen. Formeln: available = Bestand + zulässiger Output − Eigenbedarf − Reservierungen; export = max(0, min(available, Netz-/Transport-/Lagerkapazität)). Defizit stoppt Export ohne Pflichtbesuch. Bei Reaktivierung Materialisierung aus kanonischem Legacy-State; keine zweite parallel laufende Sim. Versand/Ankunft mit eindeutiger TransactionId und Pending/Delivered/Cancelled. Globales Kampagnenjournal und Zonentransaktionen mit EpochId/ZoneId/TimelineId koppeln. Zonen-Neustarts müssen bereits versandte und eingetroffene Lieferungen abgleichen. Eine Sendung darf nie zugleich im Quelllager, als Fracht und am Ziel liegen. Summen vor und nach jedem Übergang mit Tests belegen. Vermächtnisse laufen ausschließlich in aktiver Kampagnenzeit.

### 3.4 Eigene Arbeit und Delegation
Die Spielerfigur nutzt dieselbe Warenbuchhaltung wie autonome Arbeiter. Der Blickstrahl markiert ein Ziel für die Oberfläche. Über die Entnahme entscheidet die Simulation, auch bei Sicht durch einen Zaun oder einer inzwischen leeren Quelle. Für den ersten Versuch eine vorhandene Holzquelle, einen Träger und ein Lager verwenden. Die Figur bezieht Güter nie direkt aus dem HUD.

| Zustand beim Abbruch | Erwartete Buchung |
|---|---|
| Vor Abholung | Reservierung freigeben, Vorkommen unverändert |
| Nach Abholung | Ladung bleibt bei genau einem Träger, bis Übergabe oder Rückgabe gebucht ist |
| Während der Übergabe | Trägerwechsel und Auftrag zusammen übernehmen oder beides verwerfen |
| Nach Ablieferung | Erneute Bestätigung derselben Lieferung bleibt ohne Wirkung |

Der bestehende `ReservedByWorkerId` muss auch die vom Spieler geführte Person eindeutig identifizieren. Für PC-1 prüfen, ob der vorhandene Arbeiterpfad ausreicht. Keinen parallelen Bestand nur für die Ego-Szene anlegen.

## 4. Spielstände, Nachfolge und Schutz des Bestands

### 4.1 Geplante Identitäten
- `ProfileId` ordnet lokale Einstellungen und Spielstände zu. Eine Kampagne besitzt ihren eigenen Zustand. Das Profil speichert keine für mehrere Kampagnen gemeinsame Erbfolge.
- `CultureId` benennt ein Volk, `FactionId` den Eigentümer von Gebiet, Personen und Beständen. Eine gemeinsame Kultur ist kein Besitznachweis.
- Jede Person hat eine stabile `PersonId`. Führungsrolle und Nachfolger verweisen auf vorhandene Personen. Familienbeziehungen, Queststatus, Aufenthaltsort, Tätigkeit und Ladung gehören in den Weltzustand. Beim Laden fehlende Referenzen, Selbstverweise, Zyklen in der Abstammung und doppelte aktive Führung pro Sitz ablehnen.
- Speichern umfasst Schema, Inhaltsversion, Build, Kampagne, Zone, Versuchs-ID, Tick, RNG, Forschung, Akteure, Reservierungen, Lieferungen, KI und laufende Aufträge. Sprache und Eingabe separat halten. Neue Kennungen sind Entwürfe. Der bestehende Code enthält noch keine Dynastie.

### 4.2 Übergänge als eine Transaktion
1. Zustandsversion und aktuelle Führungsrolle prüfen. Doppelte Ereignisse anhand von Kampagne, Zone, Versuch, Sitz und Ereignis-ID erkennen. Eine Nachfolge darf pro Ereignis nur einmal stattfinden.
2. **Tod mit Erben** · Kontrolle auf die bestehende Person übertragen. Den bisherigen Auftrag des Erben und die Ladung beider Personen konsistent übernehmen oder abschließen. Keine Kopie von Personen, Gebäuden oder Gütern erzeugen.
3. **Tod ohne Erben** · Nur die aktive Zone neu starten. Als Entwurf bei ihrem Eintritt einen geprüften Anfangszustand nach Verbuchung der Expedition sichern. Für einen neuen Versuch die Expedition nicht erneut abbuchen. Lieferjournal und offene Fracht mit den erhaltenen Altsiedlungen abgleichen. Vor Umsetzung klären, wie bereits verbrauchte Importe behandelt werden. Niemals den bisherigen Epochen-Reset als Ersatz verwenden.
4. **Epochenwechsel** · Pflichtsiege, Technologien und Nachfolger gemeinsam prüfen. Neue Führung, Epochenkennung, Chronik und Expedition genau einmal festschreiben. Der bisherige Erbe darf nicht sein eigener Nachfolger bleiben.
5. Kandidatenzustand prüfen, in eine temporäre Datei schreiben, zurücklesen und mit letzter gültiger Generation sichern. Erst nach erfolgreichem Ersetzen übernehmen. Schreibfehler lassen den bisherigen Zustand aktiv. Nach einem Absturz darf genau eine vollständige Generation gelten.

### 4.3 Kompatibilität und Flux
Die alte Kampagne und der Koop-Host verwenden Flux bereits für Siege, Abstimmungen und Wiederherstellung. Für den PC-Versuch einen eigenen Speicherbereich und eindeutig versionierte Regeln verwenden. In regulären Partien Belohnungen, Upgrades, Rücksprungbefehle und Abstimmungen im Kern deaktivieren und aus der Oberfläche entfernen. Negative Tests müssen auch direkte Befehle und alte Netzpakete abdecken. Im PvP bleiben Zeitreisen ausgeschlossen.

Alte Spielstände unverändert lesbar im bisherigen Prototyp erhalten. Keine Personen oder Familien bei einer stillen Migration erfinden. Eine spätere Übernahme braucht eine Kopie, ein geprüftes Zuordnungsverfahren, Wiederherstellungstests und eine Entscheidung für fehlende Charakterdaten. Die M3-Tests für Buchungen und Rücksprünge bleiben technische Referenz für D19. Keine Endgame-Freischaltung vor Freigabe.

### 4.4 Technische Unterbrechungen
Im Offline-Solo bei Fokusverlust oder Beenden sichern und anhalten. Nach Rückkehr genau einmal am gespeicherten Tick fortsetzen. Mehrfache Fokusmeldungen, Schreibfehler und Prozessabbruch testen. Keine nachgeholte Echtzeit. Menü, Dialog und Inventar pausieren die Simulation nicht. In einer Netzpartie entscheidet weiterhin der Host über die Uhr.

## 5. KI
Hierarchischer Entscheidungsplaner mit Beobachtung nur legitimer Sicht und denselben Commands/Kosten. Profilgewichte für Wirtschaft/Expansion/Verteidigung/Angriff/Forschung. Budget/Cadence je AI, z. B. Planungsintervalle, Gruppenpläne und hysteresis; kein versteckter Ressourcenbonus. Tests: AI hält Kosten/Visibility-Regeln, kann einen Ressourcenpfad bauen, Gegner greift vorbereitet an, weicht nicht per Cheat aus. Schwierigkeit pro Zone (fester Seed/Profile), Tests reproduzieren Replays. KI darf in Tests skriptbare Situationen erhalten, aber keine produktiven Cheat-APIs. Keine KI-Diplomatie.

## 6. Mehrspieler
- Architektur ab Anfang network-ready, aber kein Netzwerkcode vor stabilem lokalen Command/Replay-Kern. Separate Transport-Schnittstelle, lokaler Host/Serveradapter und später autoritativer Host/Dedicated Server. Entscheidung nach Latenz-, Kosten-, Hosting-, Cheating- und Reconnect-Spike. Nicht auf reinen Lockstep ohne Determinismus-Beleg vertrauen.
- Server/Host simuliert kanonisch, validiert Ownership, Tick-Zuordnung, Sequenz, Commands; Clients zeigen interpoliert, senden Inputs, empfangen Snapshots/Deltas. LAN-/Loopback-Tests, Paketverlust, Latenz, Reihenfolge, Wiederverbindung, Version/ContentHash, Zustandschecks. Keine vertrauenswürdigen Entscheidungen auf dem Client (PvP insbesondere). Rejoin Snapshot + nachfolgende Command-Events; keine doppelten Belohnungen.
- Koop gemäß ADR 008 mit zwei bis vier Menschen einschließlich Host, maximal drei Verbündeten pro Person und bis zu vier Gegnern. Getrennte Wirtschaft, Forschung und Streitkräfte, gemeinsamer Sieg und Aufbruch, individuelle Ladungen. Bei Gastverlust arbeitet die Siedlung weiter, bei Hostverlust gemeinsamer Neustart am letzten sicheren Stand. Kein regulärer Flux.
- Jeder Sitz steuert nur seine aktive Person. Bei einer Nachfolge alte Befehle mit der früheren Personen-ID ablehnen. Beim Wiederbeitritt nur die aktuellen Rechte und zulässigen Sichtdaten liefern. Bei Tod ohne Erben gemeinsam die aktuelle Zone aus den Eintrittszuständen aller Plätze neu beginnen. Frühere Siedlungen bleiben erhalten. [PC-5 und D06](docs/decisions/015-PC5-Koop.md)
- Offline-Progress und Online-Rangliste getrennt vertrauensbewerten; Offline-Save darf nicht beliebig kompetitive Vorteile autorisieren. Artefakt-Fairness oder Impuls-Energie noch offen. Für Online-Account/Crossplay Provider nach Prüfung und Einwilligung wählen; Serverbetrieb/Hostingkosten kalkulieren.

## 7. Windows, Ego-Kamera und Bedienung
- Eine Kamera an der aktiven Person. Blickrichtung lokal flüssig führen, Bewegung aus dem autoritativen Zustand interpolieren. Körperkollision, Stufen, Gebäudezugänge, Blick durch Wände und Aufstehen an Hindernissen testen. Beim Einstieg ins Schiff bleibt die Kamera im Cockpit. Keine freie Weltkamera über Karten, Menüs oder Tastenkürzel.
- Eingabekontexte für Gehen, Interagieren, Bauvorschau, Bedienfelder und später Cockpit. Entwurf für Belegung in GDD 15. Beim Wechsel in Dialoge und bei Fokusverlust Mauszeiger freigeben, gehaltene Eingaben leeren und Rückkehrklick abfangen. UI-Klicks verbrauchen die Eingabe vor der Weltinteraktion.
- Zuerst eine sichtbare Produktionskette mit verständlichem Zielhinweis, Bestandsänderung und Rückmeldung bei Ablehnung. Später Gruppen und Formationen über legitime Sichtdaten. Skalierbare Schrift, Kontrast, Beschriftungen in DE/EN, Empfindlichkeit und reduzierte Kamerabewegung prüfen.
- Eigene 3D-Vorschau nur im Charaktereditor. Gesichts- und Körperparameter versionieren und beim Laden auf gültige Werte prüfen. Keine laufende optische Alterung voraussetzen.
- URP-Profil PC, abgestufte Detailmodelle, gemeinsame Materialien, begrenzte Schatten und wiederverwendete Objekte. Nahe Figuren, Fassaden, Werkzeuge und Außenarbeitsplätze priorisieren. Die Gebäude sind nicht begehbar. Die Sichtbarkeit einer Figur entscheidet nicht über ihre wirtschaftliche Aktivität.
- Messreihe als Entwurf für 1280 × 720, 1920 × 1080 und ein breites Bildschirmformat. Je Messung CPU, GPU, RAM, Auflösung, Qualitätsstufe, Bewohnerzahl, Bildzeiten, Speicherverbrauch, Speicher- und Ladezeiten protokollieren. Mindesthardware, Bildrate und maximaler Siedlungsumfang bleiben offen.

## 8. Content-Pipeline, Audio, Historie, Lokalisierung
- Building/Resource/Recipe/Unit/Formation/Tech/Epoch/Map/AIPersonality/AudioCue als stabile Records, optionale ArtifactDefinition erst nach Entscheidung. Validierung: IDs einzigartig, Referenzen, Voraussetzungen azyklisch, nicht-negative Kosten, plausible Waypoint-/Spawn-Routen, DE/EN-Texte vorhanden. ContentCatalog Hash für Save/Net.
- Neue Kampagnen kombinieren einen vorgegebenen regionalen Handlungsverlauf mit prozeduralen, einzeln geladenen Gebieten. Für die spätere Umsetzung sind eine stabile Regionskennung, versionierte Kartendaten und getrennte Zufallsfolgen für Gelände, Spielablauf und Dekoration vorgesehen. Der Generator prüft Startplätze, Wege, Rohstoffe, Übergänge, Fluchtrouten und Siegpfad für jede Seite. Alte Partien behalten ihre bisherige Karte.
- AudioDirector reagiert auf seltene Start-/Neuerungsereignisse, cooldown, Musik -> Ruhe -> Wiederholung bei Inaktivität. Ambient ortsabhängig und getrennte Mixer. Glatte Fades. Keine Wechsel pro Kampfattacke. Stummmodus/Untertitel/DE+EN. Nur original/lizenziert.
- Historische Filme separater Content (Storyboard, Faktenblatt/Quellen, Lizenz, Übersetzung, Voiceover, Captions). VideoPlayer/Timeline/5.1 o. ä. nur nach Kompatibilitätstest; empfehle Stereo für den ersten Windows-Test. Offline Fallback: lokaler Text/Chronik, Video optional Download; redaktionell geprüft. Niemals erfundene Fakten oder Lizenzstatus als bestätigt ausgeben.

### 8.1 Völker und Szenarien
Region, Zeitfenster, erlaubte Kulturen und belegte Kontaktmöglichkeiten je Szenario kuratieren. Dieselbe Auswahlliste für Spieler, Verbündete und Gegner verwenden. Bei gleichen Kulturen unterschiedliche Fraktions-IDs zulassen. Fehlende Quellen, nicht belegte Besetzungen und unmögliche Wege in der Inhaltsprüfung melden. Keine pauschalen Kulturboni oder KI-Persönlichkeiten ableiten. Unabhängig von der Besetzung muss der Familienweg im eigenen Volk erreichbar bleiben.

## 9. Plattform und Vertrieb
Windows-Start und Offline-Spiel ohne Store-Verbindung prüfen. Steam ist das angestrebte Ziel. Preis, Kaufmodell, Early Access und externe Dienste bleiben offen. Kein Vertrieb, Konto-, Werbe-, Zahlungs- oder Cloud-SDK im ersten Versuch. Für spätere Synchronisierung Versionskonflikte mit gesicherten Kopien und ausdrücklicher Auswahl behandeln. Keine Geheimnisse im Repository.

## 10. Entwicklungsfahrplan

Die früheren Schritte M0 bis M6 bleiben im [Backlog](docs/Backlog.md) nachvollziehbar. M6 wurde abgenommen. M7 ist ein angehaltener Raumfahrtversuch mit eigener Speicherdatei. [PC-2](docs/decisions/012-PC2-Flusstal.md) ist abgenommen. [PC-3](docs/decisions/013-PC3-Flusstal.md) verwendet die Flusstal-Simulation mit einer eigenen Szene und getrennten Spielständen. [PC-4](docs/decisions/014-PC4-Dynastie.md) führt aktive Zone, Eintrittszustand, Familie, Altsiedlungen und offene Lieferungen in einem gemeinsamen Spielstand. Der Wechsel wird auf einer Kopie berechnet und vor dem Szenenwechsel als eine Generation gespeichert. Bei einem neuen Versuch ersetzt nur der Eintrittszustand die aktive Simulation und ihre Familie. Format 2 speichert Geschwister in Geburtsreihenfolge und die vollständige Kinderliste zu jeder Übergabe. Personenkennungen bleiben über Zonenwechsel hinweg stabil. Das Laden von Format 1 rekonstruiert die frühere Ein-Kind-Linie. Die nachfolgenden Schritte beginnen jeweils erst nach Freigabe.

| Schritt | Umfang | Überprüfbare Abnahme |
|---|---|---|
| PC-1 | Lokaler Windows-x64-Test im Flusstal mit einer vorläufigen Führungsperson, einem Arbeiter und einer Holzlieferung | Ausführbare Anwendung startet offline. Gehen, Blick, Aufnehmen, Abliefern und Delegieren funktionieren aus Augenhöhe. Zwei konkurrierende Entnahmen erzeugen genau eine Ladung. Kein Kamerawechsel, regulärer Flux oder Eingriff in alte Spielstände. |
| PC-2 | Steinzeitsiedlung, Bauvorschau, Produktion, Forschung, eigene Kampfbeteiligung und Befehle | Werkstatt aus echten Beständen errichten und betreiben. KI, Formationen, Sieg und militärischen Verlust in Ego-Sicht prüfen. |
| PC-3 | Lokales Profil, 3D-Charaktereditor, Völkerwahl und Partneraufgaben | Individuelle Figur nach Neustart identisch. Gleiches Volk mit getrennten Beständen möglich. Unplausible Besetzung abgewiesen. Partner im eigenen Volk erreichbar. |
| PC-4 | Familie, Nachfolge, Zonen-Neustart, Vermächtnis und Übergang ins Niltal | Mehrere Kinder und Generationen im Stammbaum, Tod mit und ohne Erben, Epochenwechsel mit Nachfolger, Absturz bei Übergabe und unveränderte Altzonen prüfen. |
| PC-5 | Koop und Ausbau der historischen Kampagne | Getrennte Führung und Eigentumsrechte für zwei bis vier Sitze, Handel, Wechsel, Verbindungsabbruch und Wiedereinstieg mit richtigen Personen. |
| M6 auf Windows | Bronzezeit in der Solo- und Koop-Kampagne ausbauen | Kupfer und Zinn wiederholt selbst oder durch Bewohner beschaffen. Abholung, Lager, Werkstatt und Transporte über Speichergrenzen hinweg bilanzieren. Chronik je Person erneut öffnen. |
| PC-6 | Größeres Flusstal im Solospiel, Trampelpfade und Straßenbau | Erreichbarkeit beider Ufer, diagonale Wegwahl, Bewuchs, Baukosten, Sichtgrenzen und Migration gespeicherter Spuren prüfen. |
| PC-7 | Landschaft und Vegetation der ersten Solo-Zone | Wald, Wiese, Ressourcenabbau, Flussufer und Gewässer aus Augenhöhe prüfen. Sichtbarkeit der Wege und der Personen sowie Grenzen der Darstellung auf dem PC prüfen. |
| PC-8 | Dorfleben und Tagesabläufe im Flusstal | Freie Treffen, Ruhe und Heimwege aus der Spieluhr ableiten. Arbeitsvorrang, laufende Aufträge, sichtbare Ladung und Fortsetzung nach dem Laden prüfen. |
| PC-9 | [Familien der Dorfbewohner](docs/decisions/021-PC9-Familien.md) | Begegnungen und Platzvergabe im festen Simulationstakt. Personen, Hütte und reservierten Erwachsenenplatz getrennt speichern. Arbeitsbeginn, Flucht, Übernahme von PC-8 und Abgrenzung zur Nachfolge prüfen. |
| PC-10 | [Hüttenbau im Flusstal](docs/decisions/022-PC10-Huettenbau.md) | Reservierung, Ladung und Baufortschritt im Spielstand erhalten. Mitarbeit je Simulationsschritt prüfen. Wohnplätze erst nach Fertigstellung freigeben. Besitzerwechsel in jeder Lieferphase testen. |
| PC-11 | [Werkstatt und Kaserne](docs/decisions/023-PC11-Werkstatt-Kaserne.md) | Bauzustand für drei Gebäudetypen gemeinsam führen. Material je Auftrag reservieren und transportieren. Produktion, Ausbildung und Werkstattzählung der Altsiedlung erst nach Fertigstellung zulassen. |
| PC-12 | [Zivile und militärische Außenposten](docs/decisions/024-PC12-Aussenposten.md) | Reservierung aus dem Bauauftrag ableiten. Rohstoffe, Bauflächen und Anschluss erst im letzten Bauschritt freigeben. Konkurrenz, Übernahme, Laden und militärisches Ausscheiden testen. |
| PC-13 | [Persönlicher Rohstoffabbau](docs/decisions/025-PC13-Rohstoffabbau.md) | Werkzeugschläge aus der laufenden Sammelzeit ableiten. Reservierung, Abbruch, Laden während der Arbeit, Abbaustufen und einmalige Lagerbuchung prüfen. |
| PC-14 | [Beeren, Fisch und Fleisch](docs/decisions/026-PC14-Nahrung.md) | Nahrungsarten getrennt führen. Gemeinsame Kapazität, Verbrauch, Reservierung, Ladung bei Nachfolge, Erholung und Übernahme älterer Bestände prüfen. Tierbewegung an Simulationszeit und Nähe koppeln. Die Eingabe bindet an die Quelle. Die Übersicht unter I berücksichtigt die Sicht des Spielers. |
| PC-15 | [Wald, Ufer und Dorf](docs/test-reports/PC-15.md) mit umschaltbaren Naturdetails | Identische Standorte in beiden Stufen aufnehmen. Zustandsvergleich, Baumgruppen auf gesperrten Flächen, Hinweg, Fang und Rückweg zur Ablieferung prüfen. |
| PC-16 | [Erzeugtes Solo-Flusstal](docs/test-reports/PC-16.md), Generatorversion 1. Kartenwert für die Landschaft, zusätzlicher Versuchszähler für Siedlungen und Quellen. | Karte mit gleichem Wert reproduzieren, Spielstände laden, Niederlage und Tod ohne Erben getrennt testen. Altkarten bleiben auf 33 Zeilen. |
| PC-17 | [Grenzsteine und Pioniere](docs/test-reports/PC-17.md) mit versioniertem Besitz pro Feld, separaten Aufträgen und Transport | Bau, Abbau, Straßen, KI, Sicht und Spielstände mit der Besitzprüfung abgleichen. Alte Karten behalten Sektoren. |
| PC-18 | [Einzelübernahme](docs/test-reports/PC-18.md) im Solo-Flusstal mit Grenzversion 2. Fortschritt und Übernahme je Gebäude, militärischer Erfolg separat. | Gegenwehr, Abzug, Baustellen, Flucht, militärische Niederlage, Laden und einmaliger Zonensieg. |
| M7, spätere Wiederaufnahme | Begehbare Kolonien, Cockpit, Orbitalstation, Herstellung und Warenrouten | Aus eigener Sicht starten, fliegen, landen und bauen. Wirtschaft läuft durch, Fracht bleibt beim Speichern im Flug erhalten. Kein Wechsel in die Übersicht. |
| M8 | Windows-Veröffentlichung vorbereiten | Leistungsprofil, Rechte, Offline-Betrieb, Barrierefreiheit, Installation und Aktualisierung prüfen. Vertrieb nur nach separater Freigabe. |
| M9 | PvP | Autorität, Wiederbeitritt, Fairness, kein Rücksprung. Artefakte und Impuls nur nach Entscheidung. |
| M10 | Freies Spiel und Sandbox | Reproduzierbare Karten, erreichbare Ressourcen, getrennte Regeln und gemessene Leistung. |

### Planung nach PC-14

[Welt und Epochen](docs/decisions/027-Welt-und-Epochen.md) und [Etappen im Backlog](docs/Backlog.md#anschließende-etappen) konkretisieren die nächsten Schritte vor der gesonderten Wiederaufnahme von M7.

- Vor der ersten größeren Karte feste Annahmen in `RiverMap`, `ZoneSimulation`, `FrontRun`, Wegsuche, Sicht und Darstellungsgrenzen erfassen. Die alte Karte zuerst über die neuen Kartendaten reproduzieren. Erst dann variable Formen und Größen prüfen. Speicher und Rechenzeit für Wegspuren bei zunehmender Fläche messen.
- Bei rund 600 Metern Kantenlänge die tatsächliche Querungszeit und die Kosten von Wegsuche und Sicht messen. Kartenwert und Generatorversion von Profil und Speicherstand trennen. Bei einem neuen Versuch dieselben Geländedaten laden.
- PC-17 trennt die Gebietsgrenze von der Unterstützung durch Zivilposten. Nur Pioniere und Militärtürme ändern die Grenzlinie. Die Anzeige folgt den sichtbaren Besitzdaten.
- PC-18 führt je Gebäude den gültigen Angreifer, den Fortschritt und die vom Gebäudetyp abhängige Dauer in Simulationsschritten. Anführer und Soldaten als Akteure prüfen. Gegenwehr hält nur den jeweiligen Fortschritt an. Den Wechsel von Gebäude und Grundfläche zusammen mit Reservierungen und Transportfolgen buchen. Nachbarflächen bleiben unverändert.
- PC-19 ergänzt den Kartenwert um das Hochlandmerkmal. Der Rückbesuch zeigt die gespeicherte Siedlung mit der Wirtschaft der Altsiedlung. Nur DynastyRoad verarbeitet deren Exporte. Die Position im Besuch wird mit der aktiven Hochlandpartie gesichert. Ein Regionswechsel wird erst nach erfolgreichem Schreiben sichtbar.
- Militärische Niederlage eines Gegners und Zonensieg separat prüfen. Der erste Zustand darf weder die Zone beenden noch die übrigen Gebäude automatisch übertragen. Nach den Übernahmen im selben Schritt prüfen, ob alle Gegner militärisch besiegt und alle gegnerischen Gebäude eingenommen sind. Den Zonensieg einmal verbuchen. In Solo und Koop Laden mit einer ausstehenden Einnahme prüfen.
- Vor zusätzlichen Waren die bisherigen festen Lager- und Kostenfelder auf dauerhafte Warenkennungen abbilden. Spielstände, Expeditionen, Exportreserve, Koop-Nachrichten und Rezepte gemeinsam versionieren. Die alten Nahrungsbestände und Metalle als Vergleichsfälle erhalten.
- PC-20a speichert Erfahrung und Level je Führungsperson und bekannte Technologien je Volk innerhalb der jeweiligen Fraktion. Gleichartige Kulturen teilen dadurch keine Forschung. Nur erfolgreich selbst verrichtete Arbeit der aktiven Führungsperson vergibt Erfahrung. Auftraggeber, Träger und ausführende Person unterscheiden. Bei delegierter Arbeit und automatischem Transport werden keine Erfahrungspunkte gutgeschrieben.
- Bei jedem Aufstieg genau einen Wissenschaftspunkt buchen. Beim Kauf Voraussetzungen, vorhandene Punkte und bereits bekannte Technologien prüfen. Einen Punkt abbuchen und die Technologie im selben Schritt ohne Forschungstimer freischalten. Die frühere Zeitgutschrift aus praktischen Entdeckungen darf keine Punkte erzeugen. Im Koop validiert der Host je Spieler. Erfahrungsleiste und freie Punkte in DE/EN anzeigen.
- Bei Nachfolge das Wissen der Fraktion erhalten und zum persönlichen Erfahrungsstand des Erben wechseln. Bei einem neuen Versuch den Eintrittsstand für Erfahrung, Level, freie Punkte und Technologien zusammen wiederherstellen. Keine zusätzliche Erstattung verbrauchter Punkte. Wiederbeitritt, Laden und Wiederholung desselben Befehls dürfen keine doppelte Gutschrift erzeugen.
- PC-20b/c prüft die automatische Feldanlage in der Umgebung eines Bauernhofs. Erreichbarkeit, zulässigen Boden, Gebiet und bereits beanspruchte Flächen prüfen. Mehrere Ernten ohne Saatgut als Ware ermöglichen. Expanders transportieren die Ernte automatisch.
- PC-21 macht den Bauernhof ab Beginn der Bronzezeit im Niltal verfügbar. Ein Kochauftrag verbraucht eine Einheit Getreide und eine Einheit Wasser für eine Portion Brei. Weder zusätzliches Holz noch Mehl oder Windmühle sind nötig. Expanders wählen die besser erreichbare Wasserquelle zwischen Ufer und Brunnen. Als Prüfstrecke einen kurzen Luftweg mit langem Umweg über eine Brücke verwenden. Bei einer Sperre vor der Abholung neu planen. Nach der Abholung bleibt die Ladung beim Träger. Speichern und Laden darf keine zweite Wasserlieferung auslösen.
- PC-25 schaltet die vollständige Brotkette im Mittelalter frei. Pro Mahlvorgang ein Getreide in ein Mehl umwandeln. Für jeden Backauftrag je eine Einheit Mehl, Wasser und Holz reservieren. Ein Expander schöpft das Wasser am Brunnen und trägt es zur Bäckerei. Holz mit den Bauaufträgen aus demselben Bestand reservieren. Erst nach vollständiger Lieferung verarbeiten und genau ein Brot erzeugen. Bei einer Unterbrechung unterwegs bleiben bereits abgeholte Zutaten nachvollziehbar.
- PC-20b bereitet ein eigenes Bestandskonto pro Lebensmittel vor. PC-21 ergänzt Brei, PC-25 Brot. Tatsächliche Portionen, Reservierungen und angekündigte Lieferungen getrennt von der Sättigung ausweisen. Alte Bestände und laufende Aufträge bei der Übernahme erhalten. Die Oberfläche, Spielerbefehle und KI benötigen dieselbe Verbrauchsregel. Für ausdrücklich verlangtes Brot bleibt eine freie Portion Brot erforderlich. Die Ausgestaltung der Kapazitäten und der Sättigung ist noch offen.
- PC-20d bindet Sättigung, Durst, Wärme und Gesundheit an die jeweilige Person. Für die Zufriedenheit die Umgebungsästhetik aus der Simulation beziehen. Die Berechnung lautet `(20 × Sättigung + 20 × (100 − Durst) + 30 × Wärme + 30 × Umgebungsästhetik) / 100`. Werte auf 0 bis 100 begrenzen. Für die Anzeige erst am Ende runden.
- Entwurf für den Soldatenverbrauch · Den Verlust an Sättigung und den Anstieg von Durst bei erhöhter Belastung jeweils mit 133/100 multiplizieren. Bruchteile zwischen Simulationsschritten und beim Speichern erhalten. Die Zeitsteuerung ist unabhängig von der Bildrate.
- Akuten Mangel je Bedürfnis prüfen. Für Bewohner hat das Stillen des Mangels Vorrang vor Arbeit. Offene Reservierungen und getragene Waren beim Wechsel der Aufgabe eindeutig zuordnen. Die Führungsperson erhält Warnungen. Grenzwerte und Regeln für die Wiederaufnahme bleiben offen.
- Gesundheit von Zufriedenheit getrennt führen. Lebensbalken bei Mouseover oder Auswahl per Mausklick anzeigen. Wird ein sichtbarer verbündeter Soldat getroffen, erscheint sein Lebensbalken automatisch. Trefferanzeige pro Figur unabhängig von der Auswahl führen und bei Sichtverlust beenden. Sichtregeln und Zivilistenschutz beachten. Die Anzeige allein löst keinen Spielbefehl aus. Tierdarstellungen in PC-14 gehören bisher zu einer gemeinsamen Quelle. Vor individuellen Lebensbalken klären, wie die Identität einzelner Tiere beim Ausblenden, Wiederkehren und Laden erhalten bleibt. Im Koop validiert der Host die Zustände.
- Für PC-23 bis PC-25 mehrere zulässige Folgeziele einer Region vorsehen. Bei jeder Reise nur die gewählte Route aktivieren. Historische Zulässigkeit, Erreichbarkeit, Pflichtziele und eigene Epochenübergänge für Eisenzeit, Antike und Mittelalter prüfen.
- Sowohl sichtbare Region als auch Spielstand und Koop-Host referenzieren denselben geprüften Kartenstand. Nach einem Versionswechsel bei Bedarf die gespeicherte Karte laden. Bei unbekannter Version die vorhandene Sicherung unangetastet lassen.

## 11. Teststrategie

| Ebene | Mindestfälle |
|---|---|
| Domäne | Gleiche Befehle bei unterschiedlicher Bildrate, gleicher Endzustand. Letzte Ware, Lager voll, Abbruch, Auftragstausch, abgelehnte Ferninteraktion, Sichtregeln und Schutz fliehender Zivilisten. |
| Spielstand | Gleiche Prüfsumme nach Laden, beschädigte Generation, Schreibfehler während Nachfolge und neuer Zonenversuch ohne doppelte Expedition. Alte Dateien vorher und nachher vergleichen. |
| Spielbetrieb | Tastatur und Maus, Fensterwechsel, Start ohne Netz, DE/EN, kein Durchklicken, keine freie Kamera, kein manuelles Anhalten. Im Dialog läuft die Wirtschaft weiter. |
| Kampagne | Alle Kombinationen aus Pflichtsiegen, Schlüsseltechnologien und verfügbarem Erben. Nur bei drei erfüllten Bedingungen fortsetzen. Zweiter Aufruf erzeugt keinen weiteren Übergang. |
| Netzwerk | Zwei und vier Sitze, gleiche Kultur mit getrenntem Besitz, verspätete Befehle des Vorgängers, doppelte Lieferung, Verlust eines Gastes, Wiederbeitritt und Host-Wiederherstellung. |
| Regression | M1 bis M6 mit bisherigen Regeln getrennt prüfen. Ein bestandener alter Flux- oder Kameratest ist kein Nachweis für die PC-Abnahme. |

Je Test den Build, das Ziel, die konkrete Eingabe, Soll und Ist sowie fehlgeschlagene oder ausgelassene Fälle dokumentieren. Eine Modulprüfung ersetzt weder den Windows-Build noch einen Spieltest.

## 12. Risiken und Grenzen
- Ein vollständiges Leben über viele Epochen ist ein langfristiges Ziel. Die erste Abnahme begrenzt sich auf eine einzelne nachvollziehbare Warenkette.
- Nachfolge, Neuanfang und Handel greifen auf dieselben Daten zu. Vor der Kampagnenmigration die Übergänge mit unterbrochenen Schreibvorgängen prüfen.
- Die Gestaltung des Auftragswesens entscheidet über die Bedienbarkeit großer Siedlungen aus der Ego-Perspektive. Frühe Tests mit unterschiedlichen Wegen zum gleichen Ergebnis einplanen.
- Historische Redaktion, regionale Zuordnung, Rechte und Namensprüfung bleiben gesonderte Aufgaben. Kein Slogan und keine Veröffentlichung ohne Entscheidung.
