# Backlog

## M0 · Projektbasis

- [x] Bestand prüfen, Git lokal auf main initialisieren und Originaldokumente erhalten.
- [x] Architekturentscheidungen und Prüffälle festhalten.
- [x] Android als erstes Ziel festlegen. Die Prüfung von iOS ist für M0 optional.
- [x] Unity 6000.7.1f1 und die leere Universal-3D-Vorlage mit URP 17.7.0 einrichten.
- [x] Skripte kompilieren und Zuordnung der mobilen Renderpipeline für Android prüfen.
- [x] Bei ausreichendem Speicher Android Build Support, SDK, NDK und OpenJDK installieren. Danach muss die Prüfung mit `-RequireUnity` bestehen.
- [ ] Auf Android als aktives Ziel wechseln, Editorprüfung wiederholen und Querformat auf einem Android-Gerät testen (lokale APK im AVD `Small_Phone` mit `-gpu host` gestartet; physisches Gerät noch offen). Ergebnisse im [Bericht](test-reports/M0.md) festhalten.
- [ ] Risiken und Umfang vor M1 bestätigen. Schwerpunkt sind korrekte Warenbuchungen und die Kosten für Wegfindung und Darstellung auf Mobilgeräten.

## M1 · Steinzeit-Test im Editor

- [x] Szene, feste Simulationstakte, vier Waren, Transport, Bau und Testrezepte umsetzen.
- [x] Baukosten und Bestände über 4.000 Takte prüfen. Auswahl, Augenhöhe und Platzierung im Playmode prüfen. Siehe [Prüfbericht](test-reports/M1.md).
- [x] Konkurrierende Reservierungen, Bevölkerungsgrenze, zwei parallele Simulationsinstanzen, virtuelle Gesten, Sprachwechsel und Bauhinweise in drei Querformaten prüfen.
- [ ] Transportabbruch vor und nach Abholung prüfen, sobald Abbrechen unterstützt wird.
- [ ] D02 und D07 anhand des Testmodells bewerten und Spielregeln vor endgültiger Festlegung bestätigen.
- [ ] DE/EN-Anzeige, Kameragesten, Bauauswahl und Lesbarkeit auf Telefon und Tablet prüfen.
- [x] M0 und M1 vom Auftraggeber bestätigt (29.12.2026); D03 in [ADR 005](decisions/005-Combat-Territory.md) festgelegt.

## M2 · KI-Gegner, Kampf, Formationen, Territorium & Forschung

- [x] Reiner C#-Simulationskern (`ZoneRules`, `ResearchGraph`, `ZoneSimulation`) mit 6-Sektor-Karte, Fog of War, 1s-Kampfkadenz, 4 Formationen, Zivilistenschutz und D03-Eroberung/Flucht/Übernahme.
- [x] Faire KI (`ZoneAiController`) mit 4 Schwierigkeitsgraden (vor Zone wählbar, im Lauf unveränderlich) und 4 Persönlichkeiten ohne Maphack, Gratisressourcen oder Diplomatie.
- [x] Datengetriebener, azyklischer Steinzeit-Forschungsgraph mit Zyklenprüfung, Schlüsseltechnologien und praktischen Entdeckungsbeiträgen (`StoneAgeM2.json`, DE/EN).
- [x] 3D-Ansicht (`ZoneView`), DE/EN-HUD (`ZonePrototype`), Unity-Szene (`StoneAgeZoneM2.unity`) und automatisierte Domänen- & Playmode-Tests ([M2-Prüfbericht](test-reports/M2.md)).
- [x] M2-Szene als Android-APK (`Builds/Android/LUMEN-M2.apk`) gebaut und im Android-Studio-AVD (`Small_Phone`, API 36, `-gpu host`) gestartet (Lobby, DE/EN-Touch, Zonenstart, 3D-Insel, `Bauen`/`Militär`/`Forschung`-Tabs verifiziert).
- [ ] M2-Spieltest (inkl. physischer Telefon-/Tablet-Hardware) auswerten und vor M3 (Persistenz & Flux, Entscheidung D01) Freigabe einholen.

| Fall | Eingabe | Erwartung |
|---|---|---|
| Bau | Ungültiges Feld oder zu wenig Material | Grund in DE/EN sichtbar, Bestand unverändert |
| Logistik | Zwei Aufträge konkurrieren um die letzte Einheit | Genau eine Reservierung, keine negative Menge |
| Transport | Vor und nach Abholung abbrechen | Ware bleibt genau einmal nachweisbar |
| Produktion | Lager voll oder Zutat fehlt, dann Engpass lösen | Keine Verluste, anschließend genau eine Rezeptbuchung je Durchlauf |
| Testkarte | Holz, Stein, Nahrung und Werkzeuge | Mindestens eine sichtbare Kette vom Abbau über Lager bis Werkstatt und Verbrauch |
| Wohnen | Gebäude fertigstellen, erneut prüfen | Begrenzter Zuwachs gemäß D02, keine doppelte Vergabe, autonome Arbeit |
| Bedienung | Figur antippen, Kamera drehen, zoomen und Perspektive wechseln | Aufgabe sichtbar, keine Fehlplatzierung, Simulation läuft weiter |
| Anzeige | Telefon und Tablet im Querformat, DE/EN | Lesbare Bedienelemente in sicheren Bildschirmrändern, keine Pause oder Tempowahl |

D09 vor Gerätebewertung und D13 vor Hintergrundwechsel entscheiden.

## Später

Sobald Apple-Hardware bereitsteht, iOS Build Support für die Projektversion ergänzen, lokale Xcode-Toolchain und Signierung auf einem Mac prüfen und die Gerätefälle für iOS nachholen. Bis dahin Plattformzugriffe von der gemeinsamen C#-Simulation trennen. Die ersten Geräteprüfungen erfolgen auf Android.

M2 benötigt D03 zur Eroberung, M3 D01 zu Neustart und Zeitreise. Für M4 unter D04 Übergabezeitpunkt, Lagerreserven und Exporte über Zeitlinien klären. Vor M5 D06 zum Koop-Verhalten entscheiden. Alle weiteren Entscheidungen stehen im [GDD, Abschnitt 18](../LUMEN_Game_Design_Document.md).
