# 019 · Landschaft und Vegetation im Flusstal

30.12.2026 · Erste Umsetzung für PC-7

Die erste Solo-Zone bleibt auf der Karte `river-pc6-1`. Die Darstellung verwendet die vorhandenen Geländehöhen, Zellen, Sichtgrenzen und Wegdaten. Es gibt keine neuen Spielstandsfelder. Beide Fassungen nutzen die Speicherplätze `lumen_pc6`. Ein vorhandenes Spiel wird beim Weiterspielen fortgeschrieben.

## Orientierung im Gelände

Die drei Brücken bleiben an ihren bekannten Positionen. Niederhängende Weiden und Schilf kennzeichnen die Ufer. Waldgruppen und mehrere hintereinanderliegende Bergrücken rahmen die offene Talfläche ein. Die festen Baumgruppen liegen außerhalb der begehbaren Fläche oder am Wasser. Im Dorf markieren Laubbäume mit Holzstapeln die tatsächlichen Holzvorkommen. Der Abbau hinterlässt Stümpfe. Der sichtbare Bestand bestimmt die Darstellung der Schatten.

## Umsetzung

Die Geometrie entsteht lokal aus festen Startwerten. Das Drehen und Bewegen der Kamera verbraucht keinen Zufall aus der Simulation. Der Shader bewegt Blätter, Gräser und die Wasseroberfläche. Diese Effekte ändern weder Laufwege noch Erträge oder Sichtweiten.

Die Wiese ist in 30 Abschnitte aufgeteilt. Gräser werden zwischen 19 und 28 Metern abgesenkt, weit entfernte Abschnitte werden ausgeblendet. Der Boden mit den beobachteten Wegen bleibt bestehen. Die Schatten unter Bäumen und Gebäuden sind angenähert. Es gibt noch keinen Tages- oder Wetterwechsel.

Für den ersten Versuch bleiben Hochland, Niltal und Koop unverändert. [Prüfbericht](../test-reports/PC-7.md)
