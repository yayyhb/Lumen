# PC-7 · Landschaft und Vegetation

30.12.2026 · Erste Solo-Zone · [Entscheidung 019](../decisions/019-PC7-Landschaft.md)

## Reproduktion

Die folgenden Befehle im Projektverzeichnis in PowerShell bei geschlossenem Unity-Editor ausführen. Für die zusätzliche Wegprüfung wird das .NET-10-SDK benötigt.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity
& 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe' -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverCrossingTests.RunAndBuild -logFile "$PWD\Logs\PC7-Valley.log" | Out-Null
dotnet run --project tools/PC6Routes.csproj --artifacts-path Logs/PC6Domain
```

Der Lauf verwendet die bestehende Szene `Assets/Scenes/RiverCrossingPC6.unity`. Die Tests legen ihre Spielstände nur im Arbeitsspeicher ab. Die Windows-Anwendung nutzt die lokalen Speicherplätze von PC-6.

## Windows und PlayMode

Unity 6000.7.1f1 mit URP 17.7.0 und Input System 6.7.0. Vorprüfung und `git diff --check` bestanden. Der Unity-Lauf in `Logs/PC7-Valley.log` endete mit Code 0. Der Windows-x64-Build liegt unter `Builds/Windows-PC7/`. Das Paket `Builds/LUMEN-PC7.zip` umfasst 43.901.005 Byte. Alle 191 Einträge ließen sich vollständig auslesen. Dateinamen und Größen stimmen mit den ausgewählten Laufzeitdateien überein.

Im PlayMode war eine Kamera aktiv. Der Shader wurde unterstützt, die Texturen für Schatten und Wege waren zugewiesen. Am Start waren 9 der 30 Wiesenabschnitte aktiv, am Ufer 15. Beim Schließen des Editors erschienen zwei bereits aus PC-6 bekannte Warnungen zu `JobTempAlloc`. Ihre Ursache ist offen.

## Simulation

Die Prüfung erreichte alle 591 Knoten des Wegenetzes und alle drei Brücken. Beide Ufer, die Baugrenzen, das Laden auf einer Brücke, die Zustandsgleichheit beim Weiterspielen und die getrennten PC-4-Speicherplätze bestanden den Test. Die diagonale Spur stieg nach dem Rückweg von 19 auf 38 Punkte. Stillstand, Abzweigungen, Arbeiter, Sichtgrenzen, Straßenbau, Materialkosten, Bewuchs, die Übernahme älterer Wegdaten und die Weiterreise ins Hochland wurden ebenfalls erfolgreich geprüft.

Die zusätzliche Wegprüfung endete mit Code 0. Die bevorzugte Diagonale, der Schutz vor Informationen aus verdeckten Gebieten, die Bewegungsdauer und die Flussquerung der KI bestanden den Test. Die vier automatisch gesteuerten Partien wiederholten die Ergebnisse aus PC-6 mit zwei Siegen und zwei Niederlagen zu denselben Zeitpunkten.

## Sichtprüfung

Die folgenden Aufnahmen entstanden im Unity-PlayMode mit 1280 × 720 Pixeln aus Augenhöhe.

| Dateien unter `Logs/` | Beobachtung |
|---|---|
| `PC7-village.png`, `PC7-grove.png` | Das Lager und die Holzstapel sind erkennbar. Beim Start überschneiden sich einige Bewohner am Lagereingang. |
| `PC7-hills.png`, `PC7-worn.png` | Die Spur durch die Wiese wird nach zwölf Durchgängen deutlich sichtbar. |
| `PC7-road.png` | Der befestigte Erdweg ist heller als die seitlichen Naturpfade. |
| `PC7-crossing.png`, `PC7-bank.png`, `PC7-river.png` | Die Westbrücke, der Träger auf dem Steg und die nächste Brücke bleiben trotz des Uferbewuchses erkennbar. |

Für den manuellen Vergleich vom Start aus nach Norden gehen und auf die Bäume am Holzvorkommen achten. Mehrmals denselben Wiesenabschnitt durchqueren. Die Spur soll trotz bewegter Gräser erkennbar bleiben. Auf der Westbrücke nach Osten schauen. Die Personen auf dem Steg und die nächste Brücke sollen vor dem Ufer sichtbar sein.

Offen sind der manuelle Windows-Spieltest, die Beurteilung der Bewegung von Blättern und Wasser im laufenden Spiel und Messungen von Bildrate und Speicherverbrauch auf dem Gaming-PC.
