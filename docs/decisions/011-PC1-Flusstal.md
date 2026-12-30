# 011 · Eigene und delegierte Holzlieferung

PC-1 ist ein abgegrenzter Windows-Versuch im Flusstal. Er konkretisiert [010](010-PC-Ego.md). Eine Führungsperson und ein autonomer Bewohner verwenden denselben Holzplatz und dasselbe Lager. Der Einstieg erfolgt direkt auf Augenhöhe. Aufträge sind im Dialog und per Tastatur möglich, die Welt läuft dabei weiter.

## Waren und Bewegung

Die bisherige Simulation und der Versuch verwenden gemeinsam `ResourceDeposit`, `CivilianEntity`, `FactionState` und die Buchungen in [ResourceTransfer](../../Assets/Lumen/Simulation/ResourceTransfer.cs). Die Führungsperson hat die ID 1, der Bewohner die ID 2. Die Eingabe wählt das anvisierte Objekt. Die Simulation prüft Entfernung, Zustand, Eigentümer, Reservierung und Platz. Das Lager wird von der Eingangsseite aus bedient.

1. Beim Reservieren bleiben die Stämme am Holzplatz. Genau eine Person erhält das Zugriffsrecht. Ein Platz im Lager wird als eingehend markiert.
2. Nach der Sammeldauer wechselt eine Einheit vom Holzplatz in die Tasche der Person. Damit wird der Holzplatz wieder frei. Der Platz im Lager bleibt reserviert.
3. Bei Übergabe wechselt die Einheit aus der Tasche in den Bestand und die Eingangsreservierung endet. Ohne Ladung gibt es keine weitere Gutschrift.
4. Ein Abbruch vor Abholung gibt beide Reservierungen frei. Nach Abholung trägt der Bewohner weiter seine Ladung und wartet auf einen neuen Auftrag. Der Spieler kann seine eigene Ladung jederzeit zum Lager tragen.

Für die ganze Runde gilt Anfangsvorrat = Rest am Holzplatz + Ladung beider Personen + Lager. Eingehende Reservierungen zählen dabei nicht als zusätzliche Ware.

Die Testdaten in [RiverPC1.json](../../Assets/Lumen/Resources/RiverPC1.json) setzen sechs Einheiten, sechs Plätze, 20 Takte pro Sekunde und 24 Takte Sammelzeit. Der Bewohner nutzt eine freie feste Strecke zwischen den beiden Stellen. Die Führungsperson bewegt sich in Zentimetern innerhalb des Testgeländes. Gebäude und Holzstapel haben vereinfachte Grenzen. Die äußere Landschaft dient als Kulisse. Spieler und Bewohner können sich kreuzen. Komplexe Wegfindung, weitere Berufe und die Kampagne sind außerhalb dieser Etappe.

## Laden und Wiederanlauf

Eigene Dateien mit Präfix `lumen_pc1`, Schema 1 und Inhaltsversion `valley-1`. Gesichert werden Welt, Aufträge, Fortschritt, Blickwinkel und Sprache. Die neueste gültige Generation bestimmt den Einstieg. Beim Laden werden Reservierungen aus den laufenden Aufträgen rekonstruiert und Bilanzen geprüft. Unlesbare oder inkompatible Daten werden vor Überschreiben geschützt.

Die Spieluhr hält im technischen Hintergrund an. Fokus und Unterbrechung müssen beide aufgehoben sein. Die erste Rückkehr-Eingabe wird verworfen. Ein bestätigter Rundenneustart schreibt eine neue Generation nur für diesen Versuch. Der Versuch enthält keine Zeitreise, keine alternative Kamera und keine verdeckte Kampagnenanbindung.
