# PC-5 · Gemeinsam im Flusstal

30.12.2026 · Unity 6000.7.1f1 · Windows x64 · [PC-5-Szene](../../Assets/Scenes/RiverAlliancePC5.unity) · [D06](../decisions/015-PC5-Koop.md) · [Prüfcode](../../Assets/Lumen/Editor/RiverAllianceTests.cs)

## Aufbau

Der erste Versuch führt pro Platz eine Siedlung mit eigener Führung und einem KI-Gegner. Der Host führt die Simulation aller Plätze aus. Die Tests setzen für gezielte Übergaben, Treffer und Siege vorbereitete Kampagnenabschnitte ein. Für Transport, Forschung, Nachfolge und Neustart verwenden sie die regulären Spielbefehle. Die Netzprüfung verwendet TCP über die lokale Adresse 127.0.0.1. Die Testsicherung verwendet einen flüchtigen Datenspeicher.

## Wiederholung

Bei geschlossenem Editor im Projektverzeichnis ausführen. Für den Spielmodus wird die Grafikausgabe benötigt.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $unity -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverDynastyTests.RunAll -logFile "$PWD\Logs\PC5-Regression.log" | Out-Null
& $unity -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverAllianceTests.RunAndBuild -logFile "$PWD\Logs\PC5-Tests.log" | Out-Null
```

## Ergebnisse

- Die Vorprüfung fand den passenden Editor, URP 17.7.0, Input System 6.7.0 und Windows-x64-Unterstützung mit Mono.
- Die getrennte Regression der Simulationen PC-1 bis PC-4 und M2 bis M7 sowie der PC-4-Spielmodus wurden erfolgreich ausgeführt.

| Automatisierter Test | Ergebnis |
|---|---|
| Vier Plätze mit gleicher Kultur | Unterschiedliche Bewegung und Forschung. Fremder Platz und fremde Fraktion abgewiesen. Aufruf des alten Rücksprungs blieb wirkungslos. |
| Versand | Eine doppelte Nachricht löste nur eine Lieferung aus. Zu große und veraltete Aufträge abgewiesen. Nach 19 Takten war die Ware unterwegs, nach 20 Takten einmal am Ziel. |
| Host-Wiederherstellung | Geladene und durchlaufende Simulation nach Freigabe der Bewegungstasten und 20 Takten im JSON-Vergleich identisch. Bei beschädigter letzter Datei war der vorige Stand lesbar. Eine markierte PC-4-Testdatei blieb unangetastet. |
| Nachfolge | Nach tödlichem Treffer übernahm Eno. Die andere Führung blieb unverändert. Verspätete Eingabe der früheren Führung abgelehnt. |
| Tod ohne Erben | Im Hochland mussten beide Plätze neu beginnen. Schreibfehler vor dem Ersetzen simuliert. Kein halber Neustart. Nach erfolgreicher Wiederholung beide Plätze im zweiten Versuch. Der Zustand der ersten Altsiedlung blieb identisch. |
| Aufbruch | Die erste Zusage reichte nicht. Nach beiden Zusagen erreichten unterschiedliche Ladungen das jeweilige Ziel. Der Übergang ins Niltal und die Übernahme der neuen Führung blieben nach dem Laden erhalten. |
| Gastansicht | Der erste Durchlauf scheiterte beim Einlesen der Bronzezeit, weil der gefilterte Gegnerbestand nur vier Plätze hatte. Nach Anpassung an die jeweilige Epoche bestanden Hochland mit vier und Niltal mit sechs Warenarten. Die gegnerischen Bestände blieben ausgeblendet. |
| TCP lokal | Ungültige Einladung abgewiesen. Ein Gast sandte Stein, trennte sich und kehrte nach 30 Takten als Tala mit derselben Befehlsfolge zurück. Die Lieferung traf während des Verbindungsabbruchs ein. |

## Spielmodus und Windows

Der Unity-Spieltest bestand mit einer Lobby, einem Host, einem lokalen TCP-Gast und einer Ego-Kamera. Nach simuliertem Fokusverlust auf der Hostseite kam die Sendung des Gastes an. Beim Laden war der Gast unter seiner eigenen Identität vorhanden. Unity meldete unter anderem UAL0013 zu statischen Feldern in den Editorprüfungen. Der kombinierte Test- und Buildlauf endete erfolgreich.

Der Windows-x64-Build enthält ausschließlich die PC-5-Szene. Beim ersten Start lief nach 20 Sekunden noch der Ladevorgang. Der zweite Start mit Direct3D 11 auf Intel UHD Graphics 620 erreichte den Protokolleintrag `UnloadTime` und lief anschließend neun weitere Sekunden ohne gemeldeten Startfehler. Beide Läufe erfolgten im Hintergrund. Protokolle liegen unter `Logs/Windows-PC5-start.log` und `Logs/Windows-PC5-load.log`.

Das lokale Archiv `Builds/LUMEN-PC5-Windows.zip` enthält 191 Laufzeitdateien. Alle Einträge wurden auf Vorhandensein und entpackte Länge geprüft und vollständig ausgelesen. Der Buildordner und das Archiv gehören nicht zum Git-Repository.

## Ausstehende Abnahme

1. Zwei PCs im selben privaten LAN mit demselben Build starten. Die [Anleitung](../../README.md) beschreibt die Einladungen und den Wiedereinstieg.
2. Gleiche Kultur wählen. Verschiedene Aufträge vergeben, mit **V** Holz schicken und am Ziel den Eingang kontrollieren. Danach den Gast trennen und über die Einladung wieder einsteigen.
3. Host über **V** sichern und schließen, die Gruppe erneut laden und neue Einladungen verwenden. Personen, Lieferungen, Familien und Forschungsstand kontrollieren.
4. Die beiden Erbfälle, einen militärischen Verlust und den Aufbruch mit unterschiedlichen Ladungen in einer echten Partie nachspielen.

Vier gleichzeitig bediente PCs, physische LAN-Strecken, absichtlich gestörter Netzwerkverkehr und Messungen auf Zielhardware sind nicht Gegenstand der lokalen Automatisierung.
