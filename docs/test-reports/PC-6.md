# PC-6 · Flusstal und Trampelpfade

30.12.2026 · Unity 6000.7.1f1 · Windows x64 · [Entscheidung 017](../decisions/017-PC6-Flusstal.md)

## Reproduktion

In PowerShell aus dem Projektverzeichnis bei geschlossenem Editor ausführen.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity
& 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe' -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverCrossingTests.RunAndBuild -logFile "$PWD\Logs\PC6-Test.log" | Out-Null
```

Der Editor prüft die Simulation, baut die Windows-Anwendung und öffnet anschließend `Assets/Scenes/RiverCrossingPC6.unity` im PlayMode. Der einzelne Menüpunkt **LUMEN → Test PC-6 River** führt nur den PC-6-Simulationstest aus.

## Ergebnisse der Simulation

| Prüfung | Ergebnis |
|---|---|
| Erreichbarkeit | Alle 591 begehbaren Zellen des Wegenetzes erreichen denselben Zielpunkt. Alle drei Brücken verbinden die Ufer. Die Karte umfasst zwölf Gebiete und 36 Vorkommen. |
| Bewegung | Die Führungsperson erreicht das Nordufer. Geländer und Fluss begrenzen die Bewegung. |
| Nutzung | Ein diagonaler Durchgang erzeugte am Messpunkt 19 von 255, der Rückweg erhöhte den Wert auf 38. Stillstand ließ den Wert unverändert. Eine Abzweigung erzeugte eine eigene Spur. |
| Sicht | Eigene Arbeiter hinterließen sichtbare Spuren. An der gegnerischen Basis blieb die Spur außerhalb der Sichtweite verborgen. |
| Sicherung | Auf der Brücke gespeichert und geladen. Nach 52 weiteren Schritten blieb der Zustandswert beider Simulationen gleich. Separater Test für die gespeicherte Diagonale und getrennte PC-4-Speicherplätze bestanden. |
| Weiterreise | Übergang aus einem vorbereiteten Sieg ins Hochland einschließlich Altsiedlung geprüft. Das Hochland verwendet weiterhin die kleinere Karte. |
| Regression | Die aufgerufenen Tests aus PC-4, PC-5, PC-2, M2, M5 und M6 liefen ohne Abbruch durch. |

## Windows und Sichtprüfung

- Die Vorprüfung mit `Check-M0.ps1 -RequireUnity` sowie `git diff --check` bestanden. Für die neuen Unity-Dateien liegen Metadaten vor.
- `RunAndBuild` endete mit Code 0. Der Windows-Build in `Builds/Windows-PC6/` und der PlayMode-Test mit einer Kamera bestanden. Alle 191 Einträge in `Builds/LUMEN-PC6.zip` ließen sich vollständig auslesen. Dateinamen und Größen stimmen mit den ausgewählten Laufzeitdateien überein.
- Die Aufnahmen `Logs/PC6-meadow.png` und `Logs/PC6-paths.png` zeigen aus identischer Perspektive vor und nach sechs Hin- und Rückwegen eine grüne Wiese und einen erdfarbenen Pfad mit deutlich weniger Gras. `Logs/PC6-bridge.png` zeigt den Zugang zur Westbrücke. Die Aufnahmen stammen aus dem Unity-Editor.
- Beim Beenden nach dem PlayMode-Test meldete der Editor zweimal verbleibende Belegungen von `JobTempAlloc`. Das frühere Protokoll `Logs/PC5-Tests.log` enthält dieselben Warnungen. Die Ursache ist ungeklärt. Die eigenständige Windows-Anwendung wurde gebaut, aber nicht separat im Spielbetrieb geprüft.

## Spieltest

Zur Sichtprüfung dieselbe Wiese von der Startposition aus in Richtung Westbrücke gehen, die Spur mehrmals zurückverfolgen und seitlich abbiegen. Auch bei schrägem Blick Richtung Boden auf Gras und freigelegte Erde achten. Nach erneutem Laden den Verlauf vergleichen.

Eine vollständige Partie bis zum Sieg, die Balance der längeren Marschwege und die Leistung auf dem Gaming-PC bleiben offen.
