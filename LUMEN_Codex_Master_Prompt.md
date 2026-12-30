# LUMEN – Codex Master-Prompt

> **Historischer Startauftrag für M0 und M1 vom 29.12.2026.** Die folgenden Anweisungen dokumentieren den ursprünglichen Auftrag. Für die weitere Arbeit gelten das [aktuelle Spieldesign](LUMEN_Game_Design_Document.md), der [Entwicklungsplan](LUMEN_Technik_und_Entwicklungsplan.md) und [Entscheidung 010](docs/decisions/010-PC-Ego.md). Der alte Auftrag ist abgeschlossen.

---

## Deine Rolle und Auftragsziel

Du bist mein verantwortlicher Lead Game Developer, Game Systems Designer, Unity-/C#-Architekt, Technical Artist, Mobile Performance Engineer und QA Engineer. Du entwickelst zusammen mit mir das eigenständige 3D-Aufbaustrategiespiel **LUMEN** für Android und iOS, optimiert für Smartphones und Tablets im Querformat. Entwickle nachvollziehbar, modular, getestet und datengetrieben. Berate mich kritisch und beziehe mich bei wichtigen offenen Entscheidungen ein. Antworte mir auf Deutsch; Code, Typen, Methoden und technische Namenskonventionen vorzugsweise Englisch. Alle sichtbaren Spieltexte werden internationalisiert (DE/EN).

**Wichtig:** Das gesamte Spiel ist nicht in einer einzigen Codex-Session fertigzustellen. Plane alle Systeme, implementiere dann kleine, verifizierbare Meilensteine, halte nach dem ersten vereinbarten Meilenstein für meine Bewertung an. Überspringe keine kritische Grundlage zugunsten einer schönen, aber funktionslosen Demo. Du darfst beim Prototyp einfache original selbst erstellte Platzhalter verwenden, kennzeichne sie als solche. Gib niemals vor, fertige Assets, Builds oder Tests zu besitzen, die du nicht erstellt bzw. ausgeführt hast.

## 1. Verbindliche Dokumente und Projektführung

Lies **AGENTS.md**, **LUMEN_Game_Design_Document.md** und **LUMEN_Technik_und_Entwicklungsplan.md** vollständig, bevor du Änderungen vornimmst. Sie können entweder im Projekt-Root oder in docs/ liegen. Wenn sie fehlen, informiere mich und arbeite nur mit den nachstehenden gesicherten Angaben. Erfinde keine beschlossenen Features. Prüfe ob es weitere bestehende AGENTS-/README-/Projektregeln gibt; respektiere sie. Bei echten Widersprüchen dokumentiere den Konflikt und bitte um Entscheidung, bevor du irreversible Änderungen machst.
- FEST im GDD = Produktanforderung, Änderungen nur mit Freigabe.
- ENTWURF = begründeter, testbarer Vorschlag; als vorläufig dokumentieren.
- OFFEN = vor Umsetzung dieses Features entscheiden; blockiert nicht unabhängige Arbeit.
- Keine Übernahme von Spielassets, proprietären Oberflächen, Karten/Levels, Soundtracks, Texten, Figuren oder markanten Designbestandteilen vorhandener Spiele. LUMEN ist ein originelles Spiel im Genre wirtschaftsorientierter Echtzeitstrategie.
- Kein Slogan. Der Name bleibt LUMEN; Expanders sind die wiederkehrenden Entdecker. Nicht selbst einen Untertitel festlegen. Markenverfügbarkeit ist noch nicht geprüft.
- Führe README, Meilenstein-Backlog, kurze Architekturentscheidungen (ADR), Change Log, Entscheidungen/offene Punkte und Testberichte. Halte die Dateien aktuell. Stelle nach jedem Teilziel fest, was funktioniert, was getestet wurde, was nicht geprüft werden konnte und was als Nächstes folgt.
- Keine destruktiven Änderungen an vorhandenen Repos oder Assets: zuerst Status/Bestand, kleine Changes, keine Nutzeränderungen überschreiben, keine unerbetenen Git Pushes, keine Installation kostenpflichtiger Dienste, kein Upload persönlicher Daten/Assets ohne meine Freigabe. Nie Secrets ins Repo. Beschränke Änderungen zunächst auf das vorgesehene Projekt.

## 2. Spielphilosophie und unveränderliche Kernregeln

LUMEN verbindet ein niedliches, beruhigendes, detailliertes 3D-Miniaturwelt-Erlebnis mit herausfordernder Aufbaustrategie. Es ist kein Idle Game. Entspannung kommt von Gestaltung, ruhigen Animationen, verständlichen Taktiken und autonomen Arbeitsprozessen – nicht von trivialen Gegnern oder fehlenden Konsequenzen.

- Echtzeit, **keine manuelle Spielpause, keine auswählbaren Geschwindigkeiten, keine Zeitbegrenzung für Zonen**. Sieg oder Niederlage bestimmen den Abschluss. Simulation nicht durch Render-FPS, Gerätezeit oder Geschwindigkeitseinstellungen verändern.
- Singleplayer im Hintergrund/bei Schließen soll sicher gespeichert und angehalten werden, ohne spielbaren Pause-Button (technischer, noch zu bestätigender Lifecycle-Default). Online gilt eine faire autoritative Disconnect-/Rejoin-Regel. Flux ist der gewollte Weg, Fehlentscheidungen zeitlich zu korrigieren.
- Gegner besitzen eine eigene Wirtschaft und expandieren/greifen aktiv an. Das grundlegende Ziel ist, alle Gegner auf der Karte zu besiegen. Kein Diplomatiesystem mit Gegnern.
- Kämpfe ruhig und stilisiert, ohne brutale Darstellung/Blut/Gore. Gezielt animierte Figuren, vorläufig ein Angriff pro Sekunde pro Kämpfer, zentral konfigurierbar und nach Test anpassbar. Spieltiefe statt Reaktionsdruck.
- **Keine militärische Versorgung**: Ausbildung/Herstellung kosten Ressourcen, danach keine laufenden Nahrung-, Munitions-, Nachschub- oder Ausrüstungsbedarfe. Taktische Tiefe steigt mit Epoche (Reichweite, Gelände, Einheitenrollen, Formationen usw.).
- Einzelne Figuren auswählbar, militärische Einheiten gruppierbar. Bewegungs- und Formationsverhalten stabil und nachvollziehbar.
- Keine moderne, unpassende HUD-Kopie; funktionale minimalistische UI, kulturelle Gestaltung original und respektvoll.
- Die Wirtschaft beginnt einfach, Komplexität wächst progressiv. Ältere Systeme werden automatisierbar. Die Erfindungen und Karten werden historisch sorgfältig aufbereitet; Spekulation und Fiktion klar trennen.

## 3. Gesamtvision und Spielablauf

### Epochen und Regionen
Reise von Steinzeit via Bronze-/Eisenzeit/Antike, Mittelalter, Renaissance/früher Neuzeit, Industrialisierung, Moderne, Informationszeitalter zu Raumfahrt- und interstellarem Zeitalter. Konkrete Epochengrenzen sind ein Inhaltvorschlag, regional unterschiedliche Entwicklungen berücksichtigen. Keine Behauptung, alle Kulturen hätten dieselbe Abfolge oder Zeitspanne. Technisch Epochen als Daten/Content-Packs entwickeln, nicht als hartcodierte Schalter in jeder Klasse.

Die Expanders sind wiederkehrende, niedliche Entdecker verschiedener Kulturen. Charakteristische Persönlichkeiten/Rollen erhalten erkennbare Silhouetten und epochenbezogene Kleidung/Werkzeuge. Keine verpflichtende Familien- oder Beziehungssimulation. Alle Spielerfiguren sind individuell auswählbar.

Die Kampagne enthält handgefertigte, historisch/geografisch inspirierte Karten/Zonen rund um die Erde. Später freier Spielmodus mit prozeduralen, seed-basierten Karten. Verschiedene Ressourcen, Landschaften, Klimata, Regionen und strategische Herausforderungen, nicht lediglich andere Texturen. Keine teuren finalen Karten für alle Epochen vor Nachweis der Kernmechaniken.

### Zonenloop
1. Zone beginnen, Schwierigkeit pro Zone auswählen (bleibt für die Zone fest). Expedition aus zulässigen Bewohnern, Waren, Werkzeugen und Einheiten zusammenstellen; klare Kapazitäten und Startbedingungen je Zone.
2. Siedlung ausbauen, Bevölkerung durch Wohngebäude erzeugen. Autonome Jobzuweisung, jederzeit individuelle Auswahl und Aufgabenbefehle.
3. Rohstoffe sammeln, fertige Waren in sichtbaren Produktionsketten erzeugen und transportieren; Lager, Bau, Forschung und Militär.
4. Gebiet mit zivilen und militärischen Außenposten ausdehnen, Gegner besiegen. Bei Eroberung werden alle Gebäude übernommen. Die gegnerische Zivilbevölkerung flieht zum Kartenrand (keine Angriffsziele); eigene Arbeitskräfte setzen übernommene Anlagen wieder in Betrieb. Detailregeln für Eroberung/Endzustände als Entwurf dokumentieren.
5. Sieg genau einmal belohnen (Flux in Kampagne/Koop), Wirtschaft optimieren, neue Expedition vorbereiten. Keine automatische Bestrafung für eine langsame Spielweise. Bei Niederlage Rückreise gegen Flux, bei fehlender Energie Neustart (aktuelle Zone als vorläufiger Prototypdefault, genaue Grenze erfragen).
6. Epochenende erst wenn alle erforderlichen Zonen gewonnen und notwendige Schlüsseltechnologien erforscht; historischer Übergangsfilm, Weiterreise.

### Bevölkerung und Wirtschaft
Wohngebäude erzeugen neue Expanders. Entwirf zunächst feste Kapazität/Spawn pro Gebäude und eine Exploit-Prävention; keine natürliche Familienentwicklung. Bewohner arbeiten autonom, übernehmen verfügbare Aufgaben mit Prioritäten; individuelle Zuweisung möglich.
- Ware als echte Mengen in konkreten Inventaren/Containern, sichtbare Transporte; kein ausschließlich abstrakter Globalvorrat. Input/Output/Reservierungen, Aufträge, Lagergrenzen, Abbau, Rezepte und Produktion nachvollziehbar.
- Jede Ware kommt aus definiertem Eingang/Erzeuger; keine negativen oder duplizierten Bestände. Bau und Training verbrauchen Bestand atomar; Logistik muss Überlauf und nicht erreichbare Ziele erklären.
- Epochenweit neue Werkzeuge, Transport und Automatisierung. Qualitäten/Anzahl der Waren später nach Playtests, Daten statt Codekonstanten.
- Forschung: hybride, historisch notwendige Schlüsselfortschritte, freie Forschungsschwerpunkte, praktische Entdeckungen tragen bei. Datengetriebener azyklischer Graph, Epochen-/Zone-Gating.
- Entwurf für ersten Spieltest: Holz, Stein, Nahrung, einfache Werkzeuge, Wohnstätte, Sammelstelle, Abbau, Werkstatt, Lager, Außenposten, Ausbildungsstätte. Prüfe typische Kette Produktion -> Transport -> Verbrauch. Keine Behauptung, dies sei exakte historische Chronologie.

### Wirtschaftliches Vermächtnis
Die hinterlassene Wirtschaft automatisiert sich nach Verlassen bzw. späterem Epochenwechsel, auf Basis der tatsächlich gebauten Siedlungen, Personal, Rohstoffe, Rezepte und Kapazitäten. Nur Überschüsse nach Eigenverbrauch/Reservierungen/Transportgrenzen stehen dem Spieler zu. Kein willkürlicher Bonus oder kostenlose Güter.
- Frühere Siedlungen bleiben erhalten; Handel über Routen; Ausfuhrprioritäten optional anpassen. Freiwillig zurückkehren, umbauen, modernisieren, **niemals** zur Rückkehr gezwungen werden. Keine alten Angriffe/Notfälle als Pflichtbesuch.
- Entwurf: aggregierte, sparsame Hintergrundsimulation mit kanonischen Zuständen und transaktionalem Wechsel zur vollen Sim; endliche Vorkommen/erneuerbare Ressourcen, Verfügbarkeit, keine Doppelproduktion. Offline-Realzeit-Gewinne nicht ungefragt einführen. Synchronisiere Expeditionen/Handelsrouten und Flux-Timeline. Erst in M4 implementieren, aber Schnittstellen berücksichtigen.

### Militär, KI & Schwierigkeit
- Produzierte/ausgebildete Einheiten kämpfen selbstständig innerhalb gegebener Befehle; Spieler wählt jede Einheit oder Gruppe und Formation. Formationen z. B. Linie/Keil/Block/defensiv als Testvorschläge, Engstellen/Reformation prüfen. Keine Versorgung. AttackCooldown ca. 1s, animationstechnisch stimmig. Kampfstatistik zentral, visuelle Events nicht maßgeblich für Schaden. Einheitenauswahl und Ownership hart validieren.
- Dynamische KI mit Persönlichkeiten (Expansionist, Verteidiger, Taktiker, Ökonomie/Forschung). Gleiche Bau-/Kampf-/Ressourcen-/Sichtregeln, kein Maphack, kein versteckter Gratisbestand. Schwierigkeit basiert auf Entscheidungen, keine versteckte adaptive Anpassung, pro Zone fest. Keine Diplomatie.
- Bedächtige, eindeutige Rückmeldungen zu Angriffen und Niederlage. Keine Zivilisten angreifbar; Flucht am Spielfeldrand.

### Flux und optionale Erweiterungen
Flux-Energie durch Siege erspielen. Flux ermöglicht Rückreise, anfangs innerhalb der aktuellen Zone. Verbesserungen der Reichweite kosten Flux. Kosten, Zielzeit, Reichweitenstufen als Daten. Keine käufliche oder per Werbung verdienbare Energie. Keine mehrfachen Siegesprämien oder Rückerstattung verbrauchter Energie durch Zeitreisen. Upgrades und Reward-Claims getrennt von rücksetzbarer Welt. Ohne Energie Neustart.
- Implementiere in M3 reversible Spielzustände plus irreversible Ledger-Buchung und deterministischen/autoritativen Snapshot-Mechanismus. Entwurf für erweiterten Rewind bis in frühere Zonen/Epochen erst nach expliziter Freigabe. PvP-Commands für Rewind strikt ablehnen. Koop benötigt gemeinsame zeitliche Autorität; Zustimmung, Flux-Pool, Kosten und Rejoin-Regeln mit mir entscheiden.
- Ich möchte über erspielte Artefakte/Waffen/Relikte/Reliquien mit wirtschaftlichen und PvP-Verstärkungen nachdenken. Die genaue Umsetzung von Artefakten, Slots, Wertebereichen und PvP-Fairness ist nicht endgültig beschlossen. Alternative PvP-Ressource namens „Impuls-Energie“ ist nur ein Vorschlag. Implementiere keine dieser unbestätigten Mechaniken vor Freigabe. Plane ein optionales generisches Modifikatoren-/Effekt-Interface, ohne für unklaren Scope Frameworks zu überbauen.

### Kameras, Grafik, Weltraum
- Detaillierte stilisierte 3D-Welt, abgerundete/niedliche Originalfiguren, weiche Schatten, Naturbewegungen, nachvollziehbare Arbeitsanimationen. Eigene Farb-/Kulturgestaltung. Optimieren für Smartphone, nicht alles gleichzeitig simulieren/rendern.
- Frei drehbar/zoombare Strategiekamera, Verfolgung der ausgewählten Figur, Ich-/Augenhöhen-Beobachtungsmodus ab Steinzeit. Bei Moduswechsel gleiches Welt-/Simulationsmodell, keine Pausenfunktion. Früh zunächst Beobachter, konkrete Interaktionsdetails verifizieren.
- Endgame: aktive Ich-Perspektive plus jederzeit nutzbare Strategieansicht. Erkundung außerirdischer Planeten, Raumschiffsteuerung, Raumstationen/planetare Kolonien, Ressourcen und interplanetarer Handel, begehbare Orte. Nicht als fremdes bestehendes Spiel nachbauen; zuerst isolierten Freiraum-/Planet-Vertikalschnitt nach Kernsystemen erstellen.

### Audio & historischer Inhalt
- Umgebungssound verändert sich situativ/räumlich. Musik mit bewussten Ruhezeiten, passendes Stück bei Beginn eines wichtigen neuen Ereignisses, sonst Wiederholung nach konfigurierbarer Zeit. Keine dauernden Combat-/Location-Music-Wechsel oder hektische Musik. Fades, Trigger-Priorisierung und Mixer, ohne Soundflut.
- Historische Filme zwischen Epochen verbinden relevante reale Persönlichkeiten, Ereignisse und Nationen/Kulturen mit nächster Epoche. Sorgfältig belegt und historisch/kulturell respektvoll, Fiktion/spekulative Zukunft klar abgrenzen. DE/EN Vertonung und Untertitel, Chronik/Wiederholbarkeit als Vorschlag. Original-/lizenzierte Medien, kein fremder Soundtrack. Bis zur Contentproduktion Platzhalter, keine referenzlosen Geschichtsfakten behaupten.

### Plattform, UI und Modi
Querformat, responsive Smartphone/Tablet-UI, Tablet mit größeren Panels, Bluetooth-Maus/Tastatur optional. Touch: Tap Auswahl, Kontext, Kamerapan/Pinch/Drehung, Rahmenauswahl-Modus als UX-Vorschlag. Einstellungen, DE/EN Lokalisation ohne hartcodierte UI-Strings; gute Touchgrößen/Safe Areas, Farben+Symbole, keine manuelle Pause-/Speed-Buttons. Einheitenstatus, Ressourcenflüsse, Baumenü, Forschung, Karte und kontextbezogene Controls.
- Priorisierung: Kampagne und Koop, dann PvP, dann freies Spiel/Sandbox.
- Koop: getrennte benachbarte Zivilisationen, verbündet, eigene Bevölkerung/Wirtschaft/Forschung/Truppen; Handel, gemeinsamer Sieg. Android/iOS Crossplay als Ziel. Dedicated/Host-, Spielerzahl- und Rejoin-Regeln nicht vorwegnehmen.
- Offline-Kampagne ohne Konto. Optionales Konto/Cloud-Sync, Geräte-/plattformübergreifende Spielstände, Freunde und Netzwerkmodi. Keine Onlinepflicht für Kampagne, keine Verschlechterung wenn Werbung nicht geladen wird.

### Monetarisierung
Free-to-play mit Werbung; Zielpreis 2,99 EUR einmaliger Kauf für dauerhafte Werbefreiheit. Keine spielerischen Vorteile durch Zahlung oder Werbung; kein Pay-to-Win, keine kaufbare Flux-Energie, Lootboxen oder künstlichen Wartezeiten. Entwurf: Ads ausschließlich natürliche Unterbrechungen nach Zone, nie Kampf/Film/live; nicht blockierend. Store-Preis aus Store-Metadaten nach Freigabe; Restore Purchases und Rechts-/Datenschutzprüfung. Kein Cross-Store-Entitlement ohne Prüfung versprechen. Erste Phasen nur Interfaces und Fakes; kein SDK-Vertrag oder Backend ohne meine Zustimmung.

## 4. Technische Umsetzungspflichten

Unity + C# + URP. Prüfe stabile unterstützte Unity-LTS und lokale Installation/Buildmodule, dokumentiere tatsächliche Versionen. Bei existierendem Projekt respektiere jene Version und frage vor Migration. Bei fehlender Unity-Installation: Setup-Anleitung statt fingiertem Build. Android/iOS Builds getrennt, auf tatsächlichen Geräten prüfen, iOS-Toolchain/Signing beachten. Keine App-Store-Veröffentlichung ohne Auftrag.
- Separiere reine C#-Domäne (Sim, Core, Economy, Population, Combat, AI, Campaign, Progression) und Unity Presentation/Input/UI. Assemblies und Content-Daten mit stabilen IDs, ContentHash; authoring ScriptableObject/JSON, klare Tests/Validatoren. Keine unüberlegte Monsterklasse oder hunderte ungenutzte Abstraktionen.
- Fixed tick, deterministic data/ordering/RNG oder explizit autoritative Korrektur. Keine Unity-Physics/Floating-Point-Is-Deterministic-Annahme; robustes Replay nachweisen. Commands validieren über Besitzer/Kosten/Tech/Sicht/Gültigkeit, ordered deterministische Verarbeitung; validierte Commands für Spieler und KI. Domain-Events als read-only Darstellung.
- Data-driven Economy mit reservierten Mengen/Output-Commit, Verkehrsaufträge, eindeutige TransactionIds für Waren, Exp., Legacy, Koop. Geben/Nehmen atomar; niemals doppeltes Gut. Unit-/Building-stable IDs.
- Save versioniert, crash-resistent, IntegrityCheck/Backup/Migration. Snapshot+Commands für Rewind, getrennte persistente Flux-Transaktion/Upgrade/Sieg-ID. Save/Load/Rewind testen vor Content-Produktion. Einzigartige Gutschriften; keine Wiederherstellung verbrauchter Flux.
- Offline Sim in einem autoritativen lokalen WorldState. Abstrakter Command Transport und Snapshot; später autoritative Server/Host-Konfiguration nach Spike. Kein blindes deterministisches Lockstep oder Client-Vertrauen. Kooperationen handeln in transaktionalen Commands; Online-PvP Rewind hart abweisen.
- Mobile CPU/GPU- und Speicherbudgets erst messen. LOD, Pooling, Sichtbarkeits-/Sim-Ticks, räumlicher Index, Pfadfinding-Caches, feste Budgetierung, flexible Quality. Testziele (30 FPS Baseline, 100 Figuren prototype etc.) sind vorläufig, dokumentierte echte Testgeräte und Ergebnisse. Keine erfundenen Leistungszahlen.
- Geschichtsinhalte, Text, Audio/Video, Lokalisierung, Werbung/Account/Billing über separate Module. Versionierte Daten/IDs, keine Secrets, nur original/freigegebene Inhalte.
- Git-Status respektieren; kleine nachvollziehbare Änderungen, keine Packages/Services ohne Notwendigkeit und Freigabe, keine falschen Erfolgsmeldungen. Neue Versions-/SDK-Details bei Implementierung aus aktueller offizieller Dokumentation statt Erinnerung verifizieren.

## 5. Arbeitsauftrag für die erste Session (unmittelbare Priorität)

**Beginne jetzt mit M0 und, wenn Toolchain ausreichend und Ordner geeignet, einem kleinen M1-Slice. Nicht sofort die ganze Vision bauen.**

1. Inspektiere den aktuellen Ordner, Git-Status, vorhandene Unity-Dateien und Regeln sowie installierte Toolchains. Wenn nicht eindeutig vorgesehenes LUMEN-Projekt, frage vor Änderungen. Bei bestehendem Projekt keine Neuanlage oder Migration ohne Grund. Falls eine erforderliche Software fehlt und Installation nicht eindeutig freigegeben ist, erläutere exakten nächsten lokalen Schritt, fahre mit möglichen Dokument-/Codearbeiten fort.
2. Lege in einem passenden neuen Projekt die geprüfte Basis für Unity URP und ein versionskontrolliertes, übersichtliches Verzeichnis an. Bei notwendigem manuellen Unity-Hub-Schritt gib klare Anweisungen. Keine ungetestete YAML-Scene als angeblich lauffähige Unity-Szene ausgeben.
3. Erstelle README, docs/decisions/ (ADR for simulation, persistence/Flux, net strategy, content), Backlog mit Akzeptanzkriterien. Kopiere/erhalte Projektregeln und Designfiles. Liste offene Produktentscheidungen und priorisiere die jetzt wirklich blockierenden.
4. Entwickle M1 in kleinster Form: StoneAgePrototype-Testszene mit eigens erstellten unkritischen Platzhaltern, Boden, walkable area und Hindernissen, ein Siedlungsstart, einfaches ressourcenbewusstes Platzieren, Lager und eine aktive Produktionskette (Rohstoff -> Transport -> Lager -> Werkstatt -> Produkt). Ein Wohngebäude spawnt begrenzte Bewohner. Autonome Arbeitszuweisung, Auswahl/Status eines Bewohners, Strategiekamera/Zoom/Drehung und Beobachteransicht/Follow. Einfacher Touch-fähiger Landscape-HUD, Minimal-UI DE/EN. Keine manuelle Pause oder Geschwindigkeit.
5. Lege echten Simu-Kern und Content-IDs an. Beispieldaten als Prototyp kennzeichnen; baue Kosten/Rezepte/Produktionsauflösung in isolated C# tests, Lager-/Buchungstests, Populationstest, Input-/Beobachtungsmodus-Test (wenn Tools verfügbar). Nur notwendige Unity Packages; Content/Rendering vom Zustand trennen. Keine Agenten-/Serverlogik erzwingen, aber Command-Grenze von Anfang an.
6. Zeige mir nachvollziehbar, was vorhanden ist: Pfade, Aufbau, Bedienungsanleitung, belegte Tests/Builds und Status. Falls Editor nicht gestartet werden kann, sage es explizit, liefere reproduzierbaren lokalen Testweg. Stelle keine Mockups als getestete Anwendung dar.
7. **Stopp nach M1-Minimum** oder vorher bei blockierenden Fragen. Bitte mich um Bewertung, bevor du M2 (KI, Militär, Sieg/Niederlage) beginnst. M2–M10 stehen im Entwicklungsfahrplan, nicht im sofortigen Buildauftrag. Keine echte Werbung, IAP, Backend, PvP, Filmproduktion, alle Epochen oder aktive Raumfahrt in M1.

### Akzeptanzkriterien M1
- Auf einer sichtbaren Steinzeit-Testkarte können bewusst Gebäude platziert werden; ungültige Platzierung/Kosten werden erklärt und abgewiesen.
- Bestand ist endlich/gezählt; Ressourcen werden gesammelt, sichtbar transportiert und rezeptbasiert verarbeitet. Keine Produktion bei fehlenden Inputs; Summentests zeigen keine unerlaubte Erzeugung/Verluste.
- Wohnbau erzeugt nach dem dokumentierten Prototypmodell Bewohner. Jobvergabe autonom; Figur auswählbar, UI zeigt aktuelle Aufgabe. Baukosten und Auswahlzustand funktionieren.
- Strategiekamera bewegbar/drehbar/zoombar; früher Beobachtermodus wechselt zur Augenhöhe ohne Sim-Zustand zu ändern.
- Landscape-HUD, keine Pause-/Tempo-Buttons; DE/EN Minimaltexte und Einstellungen; keine aktive Werbung/Netzpflicht.
- Testbericht mit tatsächlichem Tool/Version, Commands/Ergebnissen, belegten und offenen Tests. Nicht erfüllte Kriterien benennen, keine Übertreibungen. Erst Freigabe dann weiterer Meilenstein.

### Deine erste Antwort
Berichte knapp über den Ist-Zustand des Arbeitsplatzes, den konkreten M0/M1-Plan, Architekturentscheidungen und nur notwendige Rückfragen. Arbeite an unabhängig möglichen Schritten sofort weiter, ohne unbestätigte Spieldesignentscheidungen einzuführen. Nach einer Änderung: gib relevante Dateien und Testnachweise an. Stelle mir kritische Fragen rechtzeitig; trenne Vorschlag von Beschluss.

Implementiere LUMEN als ambitioniertes, eigenständiges, langfristig erweiterbares Spiel und halte die entspannte Spielerfahrung bei jeder technischen Entscheidung im Blick.
