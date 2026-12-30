# 017 · PC-6 · Flusstal und Trampelpfade

30.12.2026 · Die Nutzung bestimmt die Sichtbarkeit eines Pfads. Der Verlauf folgt der Bewegung in beliebiger Richtung. Die Ausgestaltung ist ein erster Versuch in der Solo-Startzone.

## Spiel

Die Führungsperson geht frei über die Wiese. Wiederholte Durchgänge drücken Gras nieder und legen Erde frei. Kreuzungen, Kurven und Abzweigungen ergeben sich aus der Strecke. Bewohner und Truppen tragen mit ihren tatsächlichen Schritten bei. Ihre Wegsuche nutzt weiterhin begehbare Gassen zwischen Bauflächen. Der Fluss ist an drei Brücken passierbar. Auf dem Holz entstehen keine Erdspuren.

Die Spuren sind zunächst rein sichtbar. Laufgeschwindigkeit, Kosten und Wegwahl bleiben unverändert. Im Versuch bleiben sie bis zum Neustart der Zone bestehen. Ob ungenutzte Wege zuwachsen sollen, ist offen.

## Umsetzung

Die PC-6-Szene lädt das Flusstal mit 25 × 33 Zellen und zwölf Gebieten. Die Simulation zeichnet je Schritt die Strecke zwischen alter und neuer Position mit acht Abtastpunkten pro drei Meter in jeder Achse auf. Pro Punkt ist die Abnutzung auf 255 begrenzt. Stillstand trägt nichts bei. Die Darstellung liest nur den zuletzt beobachteten Zustand, damit Bewegungen im Verborgenen keine Informationen verraten.

Der PC-6-Spielstand sichert tatsächliche und zuletzt beobachtete Abnutzung getrennt. Beide gehen in die Zustandsprüfung ein. Die Kartenversion `river-pc6-1` und eigene Speicherplätze trennen den Versuch von bestehenden Partien. Hochland, Niltal und Koop behalten ihre Karten.

[Prüfbericht](../test-reports/PC-6.md)
