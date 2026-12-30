# 014 · PC-4 und die Reise ins Niltal

30.12.2026 · Aufbau auf [PC-3](013-PC3-Flusstal.md), [Wirtschaftlichem Vermächtnis](007-Legacy-Campaign.md) und [Niltal](009-Niltal.md).

## Kampagnenweg

Die [PC-4-Szene](../../Assets/Scenes/RiverDynastyPC4.unity) verwendet die drei Zonen aus dem bestehenden [Katalog](../../Assets/Lumen/Resources/CampaignM4.json). Der Steinzeitversuch beginnt im Flusstal und führt ins Hochland. Die Führung bleibt beim ersten Aufbruch erhalten. Eine bestehende Ehe reist mit. Der Ehepartner belegt einen der zwei Bewohnerplätze. Bereits abgeschlossene Forschung steht im Hochland zur Verfügung.

Für die Bronzezeit müssen beide Pflichtzonen gewonnen, Feuer und Steinwerkzeuge erforscht und ein Erbe vorhanden sein. Das Erreichen der Ziele löst keinen automatischen Aufbruch aus. Bei Bestätigung rückt der Erbe an die Spitze. Die vorherige Zuordnung als Erbe endet. Eine Chronik verzeichnet Zeitpunkt, Namen und Art der Übergabe.

Die Spielreise überbrückt Regionen und lange Zeiträume als Fiktion. Sie rekonstruiert keine Wanderung historischer Völker und keine realen Handelswege. Beide lokalen Fraktionen im Niltal sind ägyptisch. Der konkrete Spieler, die Reisenden und deren Biografien gehören zur erfundenen Geschichte der Expanders. Die zweisprachigen Übergangstafeln und ihre Belege stammen aus [Entscheidung 009](009-Niltal.md). Der Abschlussfilm bleibt eine Textfassung.

## Bestand und Waren

- [DynastyRoad](../../Assets/Lumen/Campaign/DynastyRoad.cs) führt die Kampagnenzeit und getrennte Altsiedlungen. Eine Zone hat entweder volle Simulation oder reduzierte Wirtschaft. Vor dem Wechsel schließen die Bewohner die Materialabrechnung ihrer Aufträge ab. Ausgewählte Truppen und Arbeiter verlassen den alten Bestand.
- Eine Expedition umfasst nach den bisherigen Testdaten höchstens 16 Waren, zwei Bewohner und zwei Kämpfer. Mindestens eine Arbeitskraft bleibt zurück. Nur ungebundene Bestände und verfügbare Truppen sind wählbar. Am Ziel zählen auch die vorhandenen Startvorräte gegen die Kapazität.
- Die alte Siedlung arbeitet alle 50 aktiven Takte. Sie exportiert nur Überschüsse nach Eigenbedarf und 25 Prozent Reserve. Der Transport dauert 60 Takte. Pro Quelle bleibt höchstens eine Sendung unterwegs. Ist das Ziellager voll, wartet der verbleibende Anteil. Eine abgeschaltete Route beendet keine bereits laufende Lieferung.
- Ein Todesfall mit Erben wechselt die Kontrolle an den tatsächlichen Standort des Erben. Eine noch offene Sammelreservierung wird freigegeben. Getragene Waren bleiben am Todesort zur Abholung liegen. Am Ende der Zone gehen verbliebene Pakete in die örtliche Abrechnung ein.
- [DynastySave](../../Assets/Lumen/Persistence/DynastySave.cs) speichert die aktive Simulation, den Eintrittszustand, Identitäten, Vorgeschichte, frühere Siedlungen und Sendungen gemeinsam. Zwei wechselnde Generationen werden vor dem Ersetzen eingelesen und validiert. Der Aufbruch wird auf einer separaten Kopie vorbereitet und erst nach erfolgreicher Speicherung angezeigt. PC-2 und PC-3 behalten eigene Dateien.

## Abgrenzung

Die städtische Verwaltung bietet eine Übersicht über Bestände und Exportfreigaben. Ein frei begehbarer Rückbesuch in Altsiedlungen ist noch nicht integriert. Der Versuch enthält keine Flux-Belohnung und keine Zeitreise. Koop folgt in einem gesonderten Schritt. [Prüfbericht](../test-reports/PC-4.md)
