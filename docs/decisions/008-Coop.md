# 008 · Koop und gemeinsame Zeitreise

D06 ist für den M5-Prototyp entschieden. Diese Entscheidung ergänzt [003 · Netzwerk](003-Network.md).

## Freigegebene Regeln

- D06a. Zwei bis vier Menschen einschließlich Host spielen nebeneinander, mit höchstens drei Verbündeten pro Person und bis zu vier KI-Gegnern. Jede Zivilisation hat eigene Bestände, Arbeiter, Forschung und Streitkräfte.
- D06b. Ein Sieg gilt für die ganze Gruppe. Jede Zivilisation bereitet ihre Expedition selbst vor. Die Gruppe bricht gemeinsam auf.
- D06c. Ein gemeinsames Flux-Konto erhält die Belohnung einmal pro Zonensieg. Alle müssen demselben Ziel und Preis zustimmen. Der Host bucht die Kosten einmal ab.
- D06d. Bei Gastverlust läuft die Simulation mit autonomer Arbeit weiter. Der Gast darf wieder einsteigen. Ohne vollständige Gruppe gibt es keine Zeitreise. Nach Hostverlust setzt die Gruppe gemeinsam am letzten sicheren Stand fort.
- D06e. Ein Spieler hostet. Zuerst wird lokal getestet, anschließend im LAN. Solo bleibt offline.

## Technische Ausführung im ersten Versuch

Der Host verarbeitet Befehle zwischen festen Ticks. Einladung und Sitz bestimmen die erlaubte Zivilisation. Die Kombination aus Sitz, Zeitlinie und fortlaufender Nummer identifiziert einen Auftrag. Der Host verwirft veraltete Zeitlinien, zukünftige Ticks, Nachrichten mit mehr als zwei Sekunden Simulationsverzug und falsche Sequenzen. Gäste fragen ihren eigenen Status viermal pro Sekunde ab. Nach vier Sekunden ohne Nachricht gilt der Sitz als getrennt. Diese Werte sind vorläufig.

Ein Warentransfer zieht freie Ware ab und reserviert Lagerplatz am Ziel. Die Sendung ist zwei Simulationssekunden unterwegs. Beim Zonenende werden offene Lieferungen abgerechnet. Bewegte Händler und Gegenangebote sind noch offen.

Zwei abwechselnd beschriebene Dateien pro Koop-Speicherplatz enthalten Simulation, KI, Sendungen, Befehlsnummern, Rücksprungpunkte und Flux-Buchungen. Der Host schreibt die neue Zeitlinie samt Kosten vor der Übernahme in die laufende Partie. Abstimmungen und Einladungscodes werden beim Wiederladen verworfen. Ein neuer Hostprozess braucht die lokalen Dateien und verteilt neue Einladungen.

UDP mit Einladungscodes dient dem Test in einem vertrauenswürdigen Netz. Der Transport ist unverschlüsselt. Wer einen Code kennt, kann den zugehörigen Platz nutzen. Es gibt weder Internetvermittlung noch automatische Hostmigration. Die Übertragung in die M4-Kampagne mit individuellen Expeditionen ist noch offen.
