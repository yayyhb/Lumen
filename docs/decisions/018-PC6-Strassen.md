# 018 · PC-6 · Vom Trampelpfad zum Erdweg

30.12.2026 · Ergänzt [017](017-PC6-Flusstal.md) für das erste Flusstal im Solospiel. Der Versuch mit dauerhaften Naturpfaden und unveränderter Wegwahl endet hier.

## Freigegebene Regeln

Wiese, niedergetretenes Gras und Trampelpfad gehen durch Nutzung ineinander über. Bleibt die Nutzung aus, kehrt das Gras langsam zurück. Bewohner ziehen für einen kleinen Umweg einen vorhandenen Weg vor.

Ein Bauauftrag befestigt drei Meter eines deutlichen Trampelpfads im eigenen Gebiet. Dafür sind die Steinwerkzeuge und je eine freie Einheit Holz und Stein nötig. Die gebaute Straße bleibt bestehen. Schotter, Pflaster und Asphalt folgen in späteren Epochen. Die genauen Anforderungen dieser Ausbaustufen stehen noch aus.

## Erster Spielversuch

- Die Blickrichtung bestimmt den Verlauf des nächsten Abschnitts ab der Position der Führungsperson. Kleine Überlappungen an Anschlüssen und Kreuzungen sind zulässig. Der Auftrag prüft dreizehn Punkte entlang der Strecke. Bei einem Fehler bleiben Vorrat und Gelände unverändert.
- Die vorläufige Schwelle für den Ausbau beträgt 54 von 254 möglichen Nutzungspunkten. Der Wert 255 kennzeichnet gebaute Erdwege. Alle 30 Sekunden Spielzeit verlieren unbenutzte Stellen acht Punkte. Ein Intervall mit Verkehr schützt die berührten Stellen. Dadurch hängt der Bewuchs ausschließlich von der Simulation ab.
- Die Wegsuche berücksichtigt acht Richtungen im vorhandenen Wegenetz. Diagonalen sind nur bei sichtbarer, freier Ecke an Land möglich. Ihre längere Strecke erhöht die Bewegungsdauer. Ein sichtbarer Trampelpfad senkt die Bewertung der Weglänge um bis zu zwölf Prozent, ein Erdweg um bis zu zwanzig Prozent. Diese Werte betreffen nur die Wahl der Route. Alle Fraktionen nutzen dieselbe Regel mit eigener Sicht.
- Das Feld `trailGrid` hat ab dieser Fassung die Kennung `2:`. Es enthält den tatsächlichen und den zuletzt sichtbaren Zustand sowie die im laufenden Intervall benutzten Stellen. Ältere PC-6-Spielstände ohne Kennung werden beim Laden gelesen. Voll ausgetretenes Gras der ersten Fassung wird auf 254 begrenzt. Es entsteht dadurch keine kostenlose Straße.
- Die Erhebungen im Flusstal sind Teil der Darstellung. Bauflächen bleiben eben, die Brücken bleiben auf Uferhöhe. Für den Ressourcenabbau richten sich die Modelle nach dem verbliebenen Anteil des jeweiligen Vorrats.

[Prüfbericht](../test-reports/PC-6.md)
