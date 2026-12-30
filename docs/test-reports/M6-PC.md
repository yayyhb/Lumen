# M6 · Kupfer und Zinn auf Windows

30.12.2026 · [Beschluss und Testwerte](../decisions/016-M6-Niltal-PC.md) · [PC-4](PC-4.md) · [PC-5](PC-5.md)

## Wiederholung

Bei geschlossenem Editor im Projektverzeichnis ausführen. Für die Spielszene wird eine Grafikausgabe benötigt. Der kombinierte Lauf erstellt die separaten Verzeichnisse `Builds/Windows-M6-Solo` und `Builds/Windows-M6-Koop`. Die ZIP-Dateien sind separat erstellte lokale Kopien der Laufzeitdateien.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $unity -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverDynastyTests.RunNileAndBuild -logFile "$PWD\Logs\M6-Nile.log" | Out-Null
if ($LASTEXITCODE) { throw 'Unity-Prüfung fehlgeschlagen' }
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Test-PC5-Windows.ps1 -Players 4 -NileBuild -RestartHost
```

## Simulation

Die [Metalltests](../../Assets/Lumen/Editor/NileSourceTests.cs) verwenden für die Ankunft vorbereitete Siege in den beiden ersten Zonen. Der Abbau läuft über die regulären Befehle und festen Simulationstakte. Für die KI-Prüfung wird gezielt ein Defizit im Vorrat erzeugt. Die [Koop-Prüfung](../../Assets/Lumen/Editor/RiverAllianceTests.cs) verwendet zwei getrennte Familien und Zonenbestände.

| Fall | Beobachtung |
|---|---|
| Älterer Niltalzustand | Nachgebildeter Stand ohne Quellen und mit vier Zählern geladen. Die belegte Position der Figur blieb frei. Vier Quellen vorhanden, keine zusätzliche Gutschrift. |
| Handarbeit | Reservierung vor der Entnahme abgebrochen. Dreimal an derselben Stelle Kupfer geholt. Jeweils während des Abbaus und mit Ladung neu geladen. Nur die erste Abgabe je Ladung war möglich. |
| Delegation | Kupfer und Zinn als Auftrag angenommen, Werkzeug als Abbauziel abgelehnt. Nach 220 Takten hatten beide Seiten wiederholt Metall gewonnen. Ein volles Kupferlager verhinderte eine weitere Reservierung. |
| Werkstatt | Nach dem Sieg beide Schlüsseltechnologien erforscht und eine Werkstatt gebaut. Während des Gusses neu geladen. Über 1.800 Takte stimmten je Metall Anfangsvorrat plus Abbau mit Lager, Gepäck und Verbrauch überein. Zehn Güsse bei sechs Einheiten Startzinn. |
| Koop | Zwei Kupfer und ein Zinn in entgegengesetzte Richtungen geschickt. Duplikat und ungültige Ware abgewiesen. Nach neun Takten gesichert, nach weiteren elf Takten genau einmal zugestellt. Gastansicht wieder eingelesen. |
| Chronik | Das Schließen durch den Gast behielt die erste Anzeige beim Host bei. Wiederholte Bestätigung abgewiesen. Nach dem Laden blieb die Chronik für den Gast abrufbar. |
| Regression | Die Domänentests von PC-1 bis PC-5 und die früheren Tests von M2 bis M7 liefen erfolgreich. Die Prüfung des älteren M7-Codes ändert den Projektstatus nicht. |

## Spielbetrieb

Unity 6000.7.1f1 erstellte beide Windows-x64-Builds. Der Solo-Spielmodus erreichte das Niltal mit der neuen Führung, öffnete und schloss den Textübergang und prüfte den erneuten Aufruf der Chronik mit einer Kamera. Der Test erzeugte die Szenenansicht `Logs/PC4-nile.png` mit sichtbarer Zinnquelle. Das Protokoll `Logs/M6-Nile.log` enthält auch die bekannten Hinweise UAL0010 und UAL0013 zu statischen Testfeldern. Der Lauf endete mit Exitcode 0.

Im neuen Koop-Build bestanden vier lokale Windows-Prozesse den Verbindungs-, Handels- und Wiederanlauftest. Der Ersatzhost las den gespeicherten Takt 33. Die unterbrochene Holzlieferung traf einmal ein. Dieser Prozesslauf fand im Flusstal statt. Der Metallhandel im Niltal wurde separat in der Simulation getestet.

## Grenzen

Die Testkarte bildet eine Spielregel ab. Die endgültige historische Filmfassung und die redaktionelle Freigabe bleiben offen. Ein kompletter Durchlauf von der Steinzeit bis zur Bronzezeit auf zwei physischen PCs, die Langzeitbalance aller KI-Profile und eine Leistungsmessung auf Zielhardware stehen aus.
