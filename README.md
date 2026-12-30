# LUMEN

**Entwicklungsziel** · Windows-PC mit Maus und Tastatur. Der Spieler erlebt die Geschichte seiner Zivilisation aus den Augen ihrer Anführer und ihrer tatsächlichen Erben. Er kann selbst arbeiten oder delegieren. Steam ist das angestrebte Vertriebsziel. Android und iOS sind zurückgestellt.

**Stand am 30.12.2026** · M6 ist abgenommen. Der isolierte Raumfahrtversuch M7 ruht. Der aktuelle Unity-Code zeigt noch die frühere Kameraführung und regulären Flux. Die neue Ego-Kampagne mit Dynastie ist geplant. Die unten beschriebenen alten Szenen bleiben zum Ausprobieren und für Vergleichstests erhalten.

- [Spielregeln](LUMEN_Game_Design_Document.md) · [Technik und Etappen](LUMEN_Technik_und_Entwicklungsplan.md) · [Entscheidung 010](docs/decisions/010-PC-Ego.md)
- [PC-1 und Backlog](docs/Backlog.md) · [Prüfbericht zum Plattformwechsel](docs/test-reports/PC-Plan.md) · [Unity-Vorlage](docs/Unity-Template-License.md)

## Windows vorbereiten

Das vorhandene Projekt mit Unity 6000.7.1f1 öffnen. Für die Vorprüfung im Projektordner genügt PowerShell.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity
```

Der Standardlauf ohne Schalter prüft Projektdateien, Git-Regeln, lokale README-Links, URP, Input System und die Zuordnung des PC-Renderers. `-RequireUnity` prüft zusätzlich die passende Editorversion und lokale Windows-x64-Dateien für Mono. Bei abweichendem Installationsort `-EditorPath 'D:\Unity\Editor\Unity.exe'` ergänzen. `-IncludeAndroid` und `-IncludeIOS` ergänzen jeweils optionale Modulprüfungen. Der Test startet keinen Editor und baut keine Anwendung.

**Vorschlag für PC-1** · Im Flusstal Holz selbst ins Lager tragen und denselben Auftrag einem Bewohner geben. Das erste Ziel ist eine offline startende Windows-Anwendung mit identischen Warenregeln für beide Wege.

## Bisherige Prototypen

In Unity die jeweilige Szene öffnen und Play drücken. Android-Bauanleitungen und Flux-Verhalten beziehen sich auf den jeweiligen früheren Stand. M7 ist im bisherigen Lobby-Prototyp über **Raumfahrt · M7** erreichbar. Der dortige Kamerawechsel gehört nur zum alten Versuch.

## M6.1 · Bronzezeit im Niltal

Die erste spielbare Bronzezeit-Zone ist Teil der Kampagne in [StoneAgeZoneM2](Assets/Scenes/StoneAgeZoneM2.unity). Zum Freischalten im Flusstal und Hochland siegen, **Feuer** und **Steinwerkzeuge** erforschen und beide Siedlungen über **Abreisen → Vermächtnis** übergeben. Dann **Epochenwechsel → Bronzezeit** wählen. Nach der zweisprachigen Texttafel ist **Niltal · Ägypten** ausgewählt.

Im Niltal eine Werkstatt bauen und zuerst **Kupferarbeit**, dann **Zinnbronze** erforschen. Die Werkstatt verarbeitet die begrenzte Metallladung automatisch und nutzt danach wieder Holz und Stein. Kornspeicher und Bogenbau sind weitere Forschungswege. Frühere Siedlungen liefern Überschüsse.

**LUMEN → Test M6 Nile Valley** prüft die Domäne im Editor. **LUMEN → Build M6 Android APK** erzeugt `Builds/Android/LUMEN-M6.apk`. [Entscheidung und Quellen](docs/decisions/009-Niltal.md) · [M6-Prüfbericht](docs/test-reports/M6.md)

## M5/M6 · Koop im lokalen Netz testen

In [StoneAgeZoneM2](Assets/Scenes/StoneAgeZoneM2.unity) in der Lobby **Koop LAN** öffnen. Alle Teilnehmer brauchen denselben M6-Stand. Nur in einem vertrauenswürdigen Netz verwenden. Die Übertragung über UDP 43752 ist unverschlüsselt.

1. Der Host wählt zwei bis vier Spieler, ein bis vier Gegner, Schwierigkeit und einen freien Speicherplatz. **Host starten** öffnet die Sitzung. Bei einem belegten Platz lädt **Host fortsetzen** die gespeicherte Partie mit ihren bisherigen Einstellungen.
2. Der Host kopiert für jeden Gast dessen eigene Einladung und teilt ihm zusätzlich seine lokale IPv4-Adresse mit. Gäste tragen beides ein und wählen **Beitreten**. Die Zone startet, sobald alle verbunden sind.
3. Oben eine Ware auswählen, den Empfänger mit **→ P…** wechseln und eine Einheit senden. Die Bauknöpfe nutzen den ersten freien Bauplatz. Die Gebietstasten schicken die eigene Armee in einen der acht Sektoren.
4. Nach Gastverlust dieselbe Einladung erneut verwenden. Nach einem Neustart des Hosts den bisherigen Speicherplatz laden und neue Einladungen verteilen. Solo-Spielstände bleiben getrennt.

Nach einem gemeinsamen Sieg wählt jeder seine eigene Ladung. Antippen erhöht die Menge bis zur verfügbaren Grenze und setzt sie danach auf null zurück. Sobald alle die Abreise bestätigt haben, wechselt die Gruppe zur nächsten Zone. Vor der Bronzezeit muss jede Zivilisation beide Schlüsseltechnologien erforscht haben. Koop verwendet weiterhin die Sektoransicht. [Entscheidung D06](docs/decisions/008-Coop.md) · [M5-Prüfbericht](docs/test-reports/M5.md)

## M2/M3/M4 spielen (KI, Kampf, Flux, zweite Zone, Vermächtnis & Epochenwechsel)

Im Unity-Projekt [StoneAgeZoneM2](Assets/Scenes/StoneAgeZoneM2.unity) im Querformat starten. Vor Zonenbeginn lassen sich ein vorhandener Spielstand fortsetzen, die Zone (`stone_zone_1` Flusstal / nach Sieg `stone_zone_2` Hochland inkl. freiwilligem Rückbesuch in Vermächtnis-Siedlungen) sowie Schwierigkeit und KI-Persönlichkeit wählen (während der Zone unveränderlich). Nach einem Zonensieg übergibt **Abreise → Vermächtnis** die Siedlung ans Hintergrundmodell (D04a/D04b); sind beide Pflichtzonen gewonnen und die Schlüsseltechnologien erforscht, öffnet **Epochenwechsel** den Übergangsfilm-Platzhalter (überspringbar und über die **Chronik** erneut abrufbar). Unten wechseln **Bauen**, **Militär**, **Forschung** und **Flux** (Reichweiten-Upgrade und Zeitreise inkl. D04c-Lieferungs-Rollback); beim App-Wechsel in den Hintergrund wird automatisch crashsicher gespeichert (D13). Keine Pause, kein Tempowechsel, keine KI-Diplomatie. [M2-Prüfbericht](docs/test-reports/M2.md) · [M3-Prüfbericht](docs/test-reports/M3.md) · [M4-Prüfbericht](docs/test-reports/M4.md)

## M1 · Steinzeit-Wirtschaftsdemo

Im Unity-Projekt [StoneAgePrototype](Assets/Scenes/StoneAgePrototype.unity) doppelklicken, die Game-Ansicht im Querformat einstellen und Play drücken. Beim Start entstehen Karte und Figuren. Ein neuer Play-Lauf beginnt von vorn.

1. Wähle **Werkstatt** und tippe ein gelbes Feld an. Erneutes Tippen auf die Schaltfläche beendet die Bauauswahl. Der Bau kostet drei Holz und zwei Stein.
2. Beobachte die Träger. Oben steht die verfügbare Menge je Ware im Verhältnis zur Kapazität. Eine Werkstatt verarbeitet je ein Holz und einen Stein zu einem Werkzeug. Tippe auf die Werkstatt oder die Vorkommen für Details.
3. Baue eine **Hütte**, sobald zwei Holz, ein Stein, eine Nahrung und ein Werkzeug verfügbar sind. Der Wohnbau verwendet vorläufige Testwerte aus [StoneAge.json](Assets/Lumen/Resources/StoneAge.json).
4. Wähle eine Figur und dann **Augenhöhe**. **Zurück** stellt die vorige Ansicht wieder her. **Übersicht** setzt die Kamera zurück.
5. Ziehen verschiebt die Karte. Mausrad oder zwei Finger zoomen, rechte Maustaste mit Ziehen oder eine Zweifingerdrehung rotieren. Die Schaltfläche oben rechts wechselt zwischen Deutsch und Englisch.

Die Zone ist eine endliche Wirtschaftsdemo. Verbrauchte Vorkommen wachsen im Test nicht nach. [M1-Prüfbericht](docs/test-reports/M1.md)

- [Spielregeln](LUMEN_Game_Design_Document.md) · [Technik](LUMEN_Technik_und_Entwicklungsplan.md) · [Projektregeln](AGENTS.md)
- [Backlog und Abnahme](docs/Backlog.md) · [Prüfbericht](docs/test-reports/M0.md)
- Entscheidungen zu [Simulation](docs/decisions/001-Simulation.md), [Speicherung](docs/decisions/002-Persistence.md), [Netzwerk](docs/decisions/003-Network.md), [Spieldaten](docs/decisions/004-Content.md), [Kampf/Territorium (D03)](docs/decisions/005-Combat-Territory.md), [Flux/Lebenszyklus (D01, D13)](docs/decisions/006-Flux-Lifecycle.md) und [Vermächtnis/Kampagne (D04)](docs/decisions/007-Legacy-Campaign.md)

Die [M1-Testanleitung](docs/test-reports/M1.md) beschreibt die früheren Prüfungen mit virtuellem Touchscreen. Für frühere Android-Modulprüfungen heute `-RequireUnity -IncludeAndroid` verwenden. Die Android-Einstellungen und Test-APKs sind weiterhin über das Unity-Menü **LUMEN** erreichbar.
