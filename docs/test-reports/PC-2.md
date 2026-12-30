# PC-2 · Siedlung im Flusstal

30.12.2026 · Unity 6000.7.1f1, Windows x64, URP 17.7.0 und Input System 6.7.0. [Szene](../../Assets/Scenes/ValleyFrontPC2.unity) · [Testcode](../../Assets/Lumen/Editor/ValleyFrontTests.cs) · [Spielregeln](../decisions/012-PC2-Flusstal.md)

## Automatisierte Ergebnisse

| Prüfung | Beobachtung |
|---|---|
| Bauen und Produktion | Falscher Besitzer, verborgener oder zu ferner Bauplatz sowie Doppelbelegung abgewiesen. Baukosten einmal abgezogen. Nach 130 Takten waren Werkzeuge gefertigt und im Lager angekommen. Feuer erforscht. |
| Arbeit | Bewohner auf Stein angesetzt, selbst Nahrung reserviert und abgebrochen, erneut gesammelt, während des Sammelns und mit Ladung neu geladen. Genau eine Lieferung verbucht. |
| Wohnen | Start mit drei Bewohnern und Zuwachs auf fünf nach einer Hütte. Konfiguration mit zwei je Haus und Obergrenze zehn geprüft. |
| Sieg | Mit normalen Startbeständen Werkstatt und Kaserne gebaut. Ausbildung ohne freie Materialien blockiert. Zwei Kämpfer ausgebildet, vier Formationen gesetzt. Marsch vor Erkundung abgelehnt und nach Erkundung erlaubt. Gebäude gingen bei Sieg über. Nach weiteren 30 Takten und Laden blieb der Sieg einmalig. |
| Niederlage | KI versorgte die Werkstatt und eroberte die unverteidigte Siedlung. Niederlage blieb beim Wechsel der Einstellungen und beim Neuladen erhalten. |
| Eigener Kampf | Für die gezielte Begegnung einen ausgebildeten Gegner im Testschnappschuss versetzt. Zivilisten, verborgene und zu weit entfernte Gegner geschützt. Treffer und Gegentreffer geprüft. Nach Laden blieb vor dem zehnten Takt jeder weitere Schlag gesperrt. |
| Tod | Mit einem verbliebenen Lebenspunkt getroffen. Tod ohne militärischen Verlust vermerkt. Nach Laden Neustart nur derselben Zone mit gleicher Schwierigkeit und Persönlichkeit. |
| Speichern | Nach 120 weiteren Takten stimmten die serialisierten Zustände mit und ohne Ladezyklus überein. Simulierter Ersetzungsfehler und defekte neueste Generation ließen die vorherige Kopie nutzbar. Markierte PC-1-Datei im Testspeicher unverändert. |
| Unity PlayMode | Eine Kamera auf 1,63 m. Start per Enter, Bauvorschau per B und 1, Bau per virtueller Maus. Sprachwechsel und Bewegungssperre bei laufender Zeit im Dialog. Fokusverlust sicherte die Partie. Nach militärischem Verlust neue Wahl per Enter, gespeicherte Niederlage blieb bestehen. |
| Regression | Die Simulationstests von PC-1 und M2 bis M7 liefen im selben Durchgang erfolgreich. |
| Windows | Build mit einer Szene erfolgreich. Hintergrundstart mit Direct3D 11 auf Intel UHD Graphics 620 über 16 Sekunden bis zur Beendigung durch den Test ohne protokollierten Startfehler. Der Batchmodus verwendet einen flüchtigen Testspeicher. Im geprüften Altspielstandverzeichnis wurden keine Vergleichsdateien gefunden. |

Beim ersten PlayMode-Lauf lehnte das Input System die direkte Änderung des einzelnen Maustastenbits ab. Der Test sendet seither den vollständigen Mauszustand. Der abschließende Durchlauf endete mit Code 0. Unity meldete unter anderem UAL0010 und UAL0013 für statische Testfelder. Die Kamerabilder zeigen Startansicht, grüne Vorschau und fertige Werkstatt. Die separat gezeichnete Bedienoberfläche ist in diesen Bildern nicht enthalten.

## Wiederholen

Unity für das Projekt schließen. In PowerShell im Projektordner ausführen.

```powershell
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $editor -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.ValleyFrontTests.RunAll -logFile "$PWD\Logs\PC2-Tests.log"
```

Der PlayMode-Test beendet den Editor selbst. Vor dem Bauen den Abschluss abwarten. Im Editor **LUMEN → Build PC-2 Windows x64** auswählen oder separat ausführen.

```powershell
& $editor -batchmode -quit -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.ValleyFrontTests.BuildWindows -logFile "$PWD\Logs\PC2-Build.log"
```

## Abnahme

Der Auftraggeber hat PC-2 abgenommen und die Fortsetzung freigegeben. Die folgenden Punkte bleiben als Anleitung für erneute Spieltests erhalten.

[Steuerung](../../README.md) mit echter Maus und Tastatur im normalen Fenster prüfen. Zwei Durchläufe mit unterschiedlicher Aufgabenteilung spielen. Lesbarkeit der Bauvorschau, Trefferdistanz, Führung einer Gruppe im Gefecht, Spieltempo und Übergang in den friedlichen Betrieb bewerten. Den Spielstand auf der Festplatte durch reguläres Beenden und Wiederöffnen prüfen. Die automatisierten Tests decken keine vollständige manuelle Partie, Langzeitstabilität, Leistungswerte oder sämtliche Kombinationen aus Schwierigkeit und Persönlichkeit ab.
