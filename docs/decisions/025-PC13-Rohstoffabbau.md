# 025 · Persönlicher Holz- und Steinabbau

31.12.2026 · Erste Solo-Zone · Ergänzt [011](011-PC1-Flusstal.md) und [019](019-PC7-Landschaft.md)

## Bedienung

Das Vorkommen im eigenen Gebiet anvisieren und in höchstens 3,8 Metern Entfernung einmal **E** drücken. Die Anzeige nennt bei einem belegten Vorkommen den zuständigen eigenen Bewohner. Während der Arbeit zeigt sie Werkzeug, Tätigkeit und Fortschritt. Der zweite Druck auf **E** vor der Aufnahme gibt die Reservierung frei. Außer Reichweite oder nach Verlust des Gebiets bricht die Simulation den laufenden Abbau ab.

## Testwerte

Die Führungsperson führt eine Steinaxt oder einen Steinpickel. Zwei Schläge stellen einen Arbeitsgang von derzeit zwölf Simulationsschritten dar. Bei zehn Schritten je Sekunde dauert er 1,2 Sekunden. Die Darstellung kostet keine zusätzlichen Waren und setzt keine neue Forschung voraus. Verschleiß und Ausrüstungsplätze sind nicht Teil dieses Versuchs.

Bei Treffern fliegen Holzspäne oder Steinsplitter. Die bisherige Einteilung des Vorkommens in drei Stufen bestimmt, wann ein Baum fällt oder der Steinbruch kleiner wird. Persönliche Arbeit und Arbeit der Bewohner verändern dieselbe Restmenge. Fällt ein Baum außerhalb des Sichtbereichs, zeigt die nächste Sichtung nur den aktuellen Bestand. Ein fallender Baum verändert weder Wegfindung noch Kampf.

## Bestand und Spielstände

Die Prüfung im HUD und der Sammelbefehl verwenden dieselbe Abfrage der Simulation. Die bisherige Reservierung und die Lieferung über `ResourceTransfer` bleiben maßgeblich. Eine Einheit wird erst am Ende der Arbeitszeit aufgenommen. Erst das Abliefern am Lager macht sie verfügbar. Die Animation liest die gespeicherte Restzeit und interpoliert zwischen Simulationsschritten. Treffer und Splitter buchen keine Waren. Das Speicherformat bleibt unverändert.

Die Neuerungen betreffen die erste Solo-Zone. Nahrung, Hochland, Niltal und Koop behalten den bisherigen Ablauf.

[Prüfbericht](../test-reports/PC-13.md)
