# PC-6 · Flusstal und Trampelpfade

30.12.2026 · Unity 6000.7.1f1 · Windows x64 · [Flusstal](../decisions/017-PC6-Flusstal.md) · [Straßenbau](../decisions/018-PC6-Strassen.md)

## Reproduktion

In PowerShell aus dem Projektverzeichnis bei geschlossenem Editor ausführen.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity
& 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe' -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverCrossingTests.RunAndBuild -logFile "$PWD\Logs\PC6-Roads.log" | Out-Null
dotnet run --project tools/PC6Routes.csproj --artifacts-path Logs/PC6Domain
```

Der Editor prüft die Simulation, baut die Windows-Anwendung und öffnet anschließend `Assets/Scenes/RiverCrossingPC6.unity` im PlayMode. Der einzelne Menüpunkt **LUMEN → Test PC-6 River** führt nur den PC-6-Simulationstest aus.

## Ausbau mit Straßenbau

Das lokale Windows-Paket `Builds/LUMEN-PC6-Strassen.zip` umfasst 43.893.172 Byte. Alle 191 Einträge ließen sich vollständig auslesen. Ihre Namen und Größen stimmen mit den ausgewählten Laufzeitdateien überein.

Der Unity-Lauf in `Logs/PC6-Roads.log` endete mit Code 0. Die bestehenden Prüfungen liefen mit der neuen Wegsuche erneut durch. Die zusätzlichen Tests prüfen die Forschungssperre, unberührte Wiesen, eine ungültige Länge, die Vorschau, die Abbuchung von je einer Einheit Holz und Stein, einen doppelten Auftrag, Speichern und Laden sowie die Umwandlung eines alten, gesättigten Trampelpfads. Nach 600 weiteren Ticks hatte die natürliche Spur an Stärke verloren und der befestigte Abschnitt war noch vorhanden.

Die separate Wegprüfung in `tools/PC6Routes.cs` liest die von Unity kompilierte Spielsimulation. Dafür ist das .NET-10-SDK nötig. Der Lauf endete mit Code 0. Bei gleicher Entfernung folgte die eigene Seite nach mehreren Durchgängen der stärker genutzten Diagonale. Die andere Seite konnte die verdeckte Spur nicht für die Wegwahl nutzen. Ein diagonaler Schritt benötigte sechs statt vier Ticks. Die KI überquerte den Fluss. Eine untätige Startseite verlor auf der niedrigsten Schwierigkeit nach 699 Ticks.

| Automatisch gesteuerte Startseite | Ende nach Ticks | Ergebnis |
|---|---:|---|
| Expansionist | 1182 | Niederlage |
| Defensive | 1255 | Sieg |
| Economic | 1179 | Sieg |
| Tactician | 1870 | Niederlage |

Die Gegenpartei verwendete jeweils das Profil Expansionist. Diese Einzelversuche zeigen, dass beide Seiten die Zone gewinnen können. Sie ersetzen keine Balanceprüfung mit menschlicher Steuerung.

Die Aufnahmen aus dem PlayMode zeigen in `Logs/PC6-trail.png` und `Logs/PC6-road.png` dieselbe Strecke vor und nach drei Bauaufträgen. Der befestigte Mittelteil hebt sich vom natürlichen Pfad ab. `Logs/PC6-hills.png`, `Logs/PC6-worn.png` und `Logs/PC6-crossing.png` zeigen Wiese, Trampelpfad und Westbrücke. Beim Beenden erschienen erneut Warnungen zu `JobTempAlloc`. Die Tests steuerten die Simulation direkt. Die Eingabe mit P und Mausklick in der eigenständigen Windows-Anwendung sowie eine manuelle Partie stehen noch aus.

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

## Windows und Sichtprüfung der ersten Fassung ohne Straßenbau

- Die Vorprüfung mit `Check-M0.ps1 -RequireUnity` sowie `git diff --check` bestanden. Für die neuen Unity-Dateien liegen Metadaten vor.
- `RunAndBuild` endete mit Code 0. Der Windows-Build in `Builds/Windows-PC6/` und der PlayMode-Test mit einer Kamera bestanden. Alle 191 Einträge in `Builds/LUMEN-PC6.zip` ließen sich vollständig auslesen. Dateinamen und Größen stimmen mit den ausgewählten Laufzeitdateien überein.
- Die Aufnahmen `Logs/PC6-meadow.png` und `Logs/PC6-paths.png` zeigen aus identischer Perspektive vor und nach sechs Hin- und Rückwegen eine grüne Wiese und einen erdfarbenen Pfad mit deutlich weniger Gras. `Logs/PC6-bridge.png` zeigt den Zugang zur Westbrücke. Die Aufnahmen stammen aus dem Unity-Editor.
- Beim Beenden nach dem PlayMode-Test meldete der Editor zweimal verbleibende Belegungen von `JobTempAlloc`. Das frühere Protokoll `Logs/PC5-Tests.log` enthält dieselben Warnungen. Die Ursache ist ungeklärt. Die eigenständige Windows-Anwendung wurde gebaut, aber nicht separat im Spielbetrieb geprüft.

## Spieltest

Zur Sichtprüfung dieselbe Wiese von der Startposition aus in Richtung Westbrücke gehen, die Spur mehrmals zurückverfolgen und seitlich abbiegen. Auch bei schrägem Blick Richtung Boden auf Gras und freigelegte Erde achten. Nach erneutem Laden den Verlauf vergleichen.

Für die zweite Fassung anschließend Feuer und Steinwerkzeuge erforschen. Im eigenen Gebiet mit P die Vorschau aktivieren und mit der linken Maustaste bauen. Die Kosten, die Lesbarkeit der Vorschau, die Balance der längeren Marschwege und die Leistung auf dem Gaming-PC im freien Spiel beurteilen.
