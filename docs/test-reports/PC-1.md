# PC-1 · Erste Holzlieferung im Flusstal

30.12.2026 · Unity 6000.7.1f1, Windows x64, URP 17.7.0 und Input System 6.7.0. [Testszene](../../Assets/Scenes/RiverCampPC1.unity) · [Spielregeln im Versuch](../decisions/011-PC1-Flusstal.md) · [Testcode](../../Assets/Lumen/Editor/RiverCampTests.cs)

## Automatisierte Ergebnisse

| Prüfung | Beobachtung |
|---|---|
| Eigener Transport | Außer Reichweite abgelehnt. Nach Aufnahme eine Einheit beim Spieler. Am Eingang nach Ablieferung fünf am Holzplatz, keine in der Hand, eine im Lager. Zweite Abgabe abgelehnt. |
| Delegation | Derselbe Endbestand aus identischem Anfangszustand. Die Zähler für eigene und beauftragte Lieferungen unterscheiden die beiden Wege. |
| Konkurrenz und Platz | Eine Reservierung bei der letzten Einheit. Volles Lager und durch bereits zugesagte Lieferung belegter letzter Platz verweigern weitere Aufträge. |
| Abbruch | Vor Abholung gibt die Person die Reservierung frei. Weggehen unterbricht das Sammeln. Der beladene Bewohner wartet, behält die Ladung und liefert nach erneutem Auftrag. |
| Speichern | Identischer serialisierter Zustand nach weiteren 130 Takten mit und ohne Ladezyklus. Schreibfehler und defekte neueste Generation lassen den vorherigen Stand wiederherstellen. Falsche Mengenbilanz abgelehnt. Ein markierter älterer Kampagnenspielstand im Testspeicher blieb unverändert. |
| PlayMode | Eine Kamera auf 1,63 m. Virtuelle Maus dreht den Blick. Virtuelle Tasten bewegen die Figur zum Stapel und zum Lager. E verarbeitet die persönliche Lieferung, F die delegierte. Tab und L mit gleichzeitigem F lösen im Fenster keinen neuen Auftrag aus. |
| Technische Unterbrechung | Die Simulation läuft im Dialog weiter. Fokusverlust mit beladenem Bewohner speichert Takt, Sprache und Ladung. Gleichzeitige Unterbrechung verhindert einen verfrühten Start. Nach Rückkehr kommt eine Lieferung an. |
| Regression | Die Domänentests M2, M3, M4, M5, M6 und M7 liefen mit der gemeinsamen Warenbuchhaltung erfolgreich durch. |
| Szenenbild | Die Kamerabilder im lokalen Logs-Ordner zeigen das Flusstal, Holz vor der Kamera und den beladenen Bewohner. Die Aufnahmen enthalten keine Menüebene. |

Der erste PlayMode-Versuch schlug beim simulierten Menüwechsel und beim Abbau der Szene fehl. Nachfolgende Versuche zeigten auch fehlende Maus- und Tastaturereignisse im Hintergrund. Der Test setzt jetzt die Zustände der virtuellen Geräte explizit und die Steuerung verarbeitet neu gedrückte Tasten sowie kurze Eingaben. Beim Abbau wird die Existenz der Kameraobjekte geprüft. Der abschließende Lauf von `RunAll` endete mit Code 0. Die Editor-Warnungen UAL0010 und UAL0013 zu statischen Testfeldern bleiben bestehen.

## Windows-Build

Unity hat `Builds/Windows-PC1/LUMEN.exe` mit der einzigen Szene `RiverCampPC1` erstellt. Build-Exitcode 0. Die PE-Kennung für AMD64, Unity-Laufzeit, Mono, Spielassembly und genau ein Szenendatensatz sind geprüft. Beide früheren Szenen und die Liste der bisherigen Buildszenen blieben unverändert.

Der Prozess lief 16 Sekunden im Batchmodus mit DirectX 11. Das Startprotokoll enthielt keine Fehler oder Ausnahmen. Der Testprozess wurde anschließend beendet. Im geprüften Windows-Profil gab es weder vor noch nach diesem Test ältere LUMEN-Spielstände. Der Nachweis, dass eine vorhandene Datei unverändert bleibt, stammt aus dem Test mit markierter Datei im In-Memory-Speicher. Ein direkter Vergleich mit echten Altständen war nicht möglich.

Die Vorprüfung für Windows, 86 eindeutige Asset-Kennungen und die 63 Sprachpaare sind bestanden. Die Bezeichner der Texte werden wie in der Anwendung mit beachteter Groß- und Kleinschreibung verglichen. Die Protokolle stehen lokal unter `Logs/PC1-Tests.log`, `Logs/PC1-Build.log` und `Logs/Windows-PC1-start.log`.

## Reproduktion mit geschlossenem Unity-Editor

```powershell
$editor = "$env:ProgramFiles\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe"
$project = $PWD.Path
& $editor -batchmode -buildTarget Win64 -projectPath $project -executeMethod Lumen.Editor.RiverCampTests.RunAll -logFile "$project\Logs\PC1-Tests.log" | Out-Host
if ($LASTEXITCODE) { throw 'Tests fehlgeschlagen' }
& $editor -batchmode -quit -buildTarget Win64 -projectPath $project -executeMethod Lumen.Editor.RiverCampTests.BuildWindows -logFile "$project\Logs\PC1-Build.log" | Out-Host
```

## Manuelle Abnahme

1. Im Flusstal nach links zum Holz, E drücken und nach der Aufnahme zum offenen Eingang rechts gehen. Dort E drücken. Das Lager sollte eine Einheit enthalten.
2. F drücken und Tab öffnen. Der Bewohner soll ohne weitere Eingabe weiterarbeiten. Nach seiner Ankunft zeigt die Bilanz eine eigene und eine beauftragte Lieferung.
3. Den Bewohner erneut beauftragen. Sobald er Holz trägt, C drücken. Mit F fortsetzen, einmal zu einem anderen Fenster wechseln und zurückkehren. Die Ladung darf nur einmal ankommen.
4. Über Tab speichern und beenden. Nach dem erneuten Start den Stand prüfen. Im Auftragsfenster eine neue Runde bestätigen und mit L die Sprache wechseln.

Offen bleiben ein interaktiver Spieltest außerhalb des Editors, ein physischer Fensterwechsel, ein Test bei tatsächlich getrennter Netzwerkverbindung und die Messung der Leistung auf verschiedenen PCs. Dieser Versuch deckt keine komplette Ego-Kampagne ab.
