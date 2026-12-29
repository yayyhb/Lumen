# Backlog

## M0 · Projektbasis

- [x] Bestand prüfen, Git lokal auf main initialisieren und Originaldokumente erhalten.
- [x] Architekturentscheidungen und Prüffälle festhalten.
- [ ] Unity 6.3 LTS und mobile Module nachweisen. Leere Universal-3D-Vorlage ins Repository übernehmen. Exakte Editor- und Paketversionen protokollieren.
- [ ] Ohne Compilerfehler öffnen, URP und beide mobilen Plattformen prüfen. Ergebnisse im [Bericht](test-reports/M0.md) festhalten.
- [ ] Risiken und Umfang vor M1 bestätigen. Schwerpunkt sind korrekte Warenbuchungen und die Kosten für Wegfindung und Darstellung auf Mobilgeräten.

## M1 · Geplante Abnahme nach Freigabe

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

Vor Wohnbau D02 und vor Beobachtersteuerung D07 klären. D09 vor Gerätebewertung und D13 vor Hintergrundwechsel entscheiden. Diese Punkte blockieren die Einrichtung von M0 nicht.

## Später

M2 benötigt D03 zur Eroberung, M3 D01 zu Neustart und Zeitreise. Für M4 unter D04 Übergabezeitpunkt, Lagerreserven und Exporte über Zeitlinien klären. Vor M5 D06 zum Koop-Verhalten entscheiden. Alle weiteren Entscheidungen stehen im [GDD, Abschnitt 18](../LUMEN_Game_Design_Document.md).
