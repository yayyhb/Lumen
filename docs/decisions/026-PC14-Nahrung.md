# 026 · Beeren, Fisch und Fleisch

31.12.2026 · Erste Solo-Zone · ergänzt [025](025-PC13-Rohstoffabbau.md)

## Vorgaben

- Beeren im Startgebiet beider Seiten, Fisch am Fluss und Wild in den anderen Landsektoren. Beide Seiten nutzen die gleichen Regeln. Die Quellen sind an die Sektoren gebunden. Ein unfertiger Außenposten reicht zum Sammeln noch nicht.
- Einmal **E** zum Pflücken, Fischen mit dem Fischspeer oder Jagen mit dem Bogen. Erneutes **E** oder Verlassen der Reichweite bricht den Auftrag vor der Aufnahme ab. Bewohner arbeiten über ihre bisherige Priorität Nahrung.
- Jede Lieferung umfasst genau eine Einheit einer Sorte. Alle drei haben eigene verfügbare Bestände und teilen sich das bisherige Lagerlimit für Nahrung. Eingehende Ladungen blockieren Platz und sind erst nach Ablieferung verfügbar.
- Jede Nahrungseinheit für Bau, Ausbildung oder Forschung stammt aus dem größten freien Bestand. Bei Gleichstand haben Beeren Vorrang vor Fisch und Fisch vor Fleisch. Bereits reservierte Mengen stehen für andere Aufträge nicht zur Verfügung.
- Nach einem ungenutzten Dorftag erholt sich die Quelle vollständig. Derzeit entspricht ein Tag 600 Simulationsschritten oder 60 Sekunden. Maßgeblich ist die letzte Entnahme durch die Führungsperson oder einen Bewohner. Ein abgebrochener Versuch setzt die Frist nicht zurück. Auch nach dem Sieg läuft die Erholung in der weitergespielten Zone.

## Umsetzung im Versuch

Die Flusskarte behält die bisherigen Vorkommen mit jeweils 24 Einheiten. Ein Fischgrund hat eine Sammelstelle mit Netz an Land und einen Fangbereich im Wasser. Beide nutzen dieselbe Reservierung. Tiere stellen Bestandsstufen dar. Sie sind keine angreifbaren Kampfeinheiten. Die Arbeit dauert wie in PC-13 zwölf Schritte. Die gezeigten Werkzeuge und der Pfeil verbrauchen keine Lagergüter.

Der Nahrungswert unter `Stock[2]` bleibt die Summe. Fisch und Fleisch sind darin enthalten, der Rest sind Beeren. So werden die vier Startvorräte und unsortierte ältere Bestände als Beeren übernommen. Ein reservierter Bauauftrag merkt sich die konkrete Sorte. Die Bestände bleiben auch beim Laden und bei einer Nachfolge getrennt. Das Zonenformat führt dafür `foodVersion=1`. Teilweise geleerte Quellen aus PC-13 bekommen ab dem Laden einen vollen Dorftag Erholungszeit.

Die Aufteilung gilt für das aktive Flusstal. Mit dem Aufbruch ins Hochland zählen Expedition und Altsiedlung weiter die Gesamtnahrung. Hochland, Niltal und Koop erhalten keine neuen Nahrungsarten.

## Verhalten der Tiere

Hirsche grasen, schauen auf und weichen bei Annäherung ein Stück aus. Fische ziehen gemeinsam am Ufer entlang. Die Tierbewegungen sind an die Simulationszeit gekoppelt. **E** reserviert weiterhin die Quelle, sodass die Bewegung eines Tiers den Auftrag nicht unterbricht. Die Grundregeln für Abbruch, Weggehen und Gebietsverlust gelten weiter.

## Orientierung im Flusstal

**I** öffnet die Nahrungsübersicht. „Eingehend“ enthält reservierte Abholungen, Lieferungen an das Lager und noch zu bergende Nahrung der Vorgänger. Baustoffe auf dem Weg zu einem Haus sind bereits aus dem Lager abgebucht. Die angezeigte nächste Entnahme nutzt dieselbe Auswahl wie die Aufträge.

Die Übersicht bietet pro Sorte einen bekannten Fundort an. Freie eigene Quellen im Sichtfeld haben Vorrang. Außer Sicht bleiben die Restmenge und der aktuelle Besitzer verborgen. Die Peilung zeigt die Luftlinie. Mit aufgenommener Nahrung ist das nächste eigene Lager das Ziel, danach wieder die gewählte Quelle. Die Auswahl ist lokal und wird nicht gespeichert.

[Prüfbericht](../test-reports/PC-14.md)
