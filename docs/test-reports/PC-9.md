# PC-9 · Dorffamilien im Flusstal

30.12.2026 · [Regeln und Testwerte](../decisions/021-PC9-Familien.md) · [Einstieg](../../README.md#pc-9-ausprobieren)

## Reproduktion

PowerShell im Projektverzeichnis, Unity-Editor geschlossen. Der zweite Befehl erzeugt den Windows-Build. Die letzte Zeile prüft ihn mit einer virtuellen Tastatur. Beide Spieltests verwenden Speicher im Arbeitsspeicher. Für die zusätzliche Simulation ist das .NET-10-SDK erforderlich.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity
& 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe' -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverCrossingTests.RunAndBuild -logFile "$PWD\Logs\PC9-Households.log" | Out-Null
dotnet run --project tools/PC6Routes.csproj --artifacts-path Logs/PC6Domain
& .\Builds\Windows-PC9\LUMEN.exe -batchmode -force-d3d11 -screen-width 1280 -screen-height 720 -lumenVillageCheck -logFile "$PWD\Logs\PC9-Final-Player.log" | Out-Null
```

## Nachtest der zufälligen Zeitpunkte

Im ersten PC-9-Build starteten neue Partien mit derselben Zufallsfolge. Der korrigierte Windows-Build erzeugt beim Anlegen einer neuen Flusstal-Partie einen eigenen Startwert. Der Unity-Lauf in `Logs/PC9-Timing.log` endete mit Code 0. Die Tests verglichen zwei unterschiedliche Startwerte, die Wiederholung mit gleichem Startwert und das Laden vor dem ersten Termin. Die gespeicherten Termine und der Simulationszustand nach der Vergabe stimmten mit der jeweils fortgesetzten Partie überein. Auch der separate .NET-Lauf bestand.

Zwei Starts mit `-lumenVillageCheck` protokollierten die geplanten Termine für den ersten freien Platz bei zehn Simulationsschritten pro Sekunde.

| Protokoll im Ordner Logs | Eigenes Dorf | Gegner |
|---|---:|---:|
| PC9-ZeitA-Player.log | 41,2 s | 30,9 s |
| PC9-ZeitB-Player.log | 16,7 s | 15,8 s |

Beide Windows-Tests beendeten die Prüfung von N, L und N mit Code 0. Das neue Archiv `Builds/LUMEN-PC9-Zufall.zip` umfasst 43.914.873 Byte. Alle 191 Einträge ließen sich vollständig auslesen. Die alte ZIP-Datei blieb erhalten.

## Geprüfte Ergebnisse des ersten PC-9-Builds

| Bereich | Ergebnis |
|---|---|
| Wohnraum | Drei Erwachsene und vier Erwachsenenplätze je Dorf. Vier weitere Hütten im Wachstumstest schufen acht zusätzliche Plätze ohne sofortigen Zuzug. Mit erhöhtem Startvorrat und regulärer Wegsuche wuchsen zeitweise sechs Kinder gleichzeitig auf. Nach fünf Dorftagen arbeiteten zwölf Erwachsene. |
| Begegnungen | 32 von 64 kontrollierten Zufallszuständen führten bei derselben Begegnung zu einer Beziehung. Gemeinsames Stehen erzeugte keine Paarbildung. Eine zuvor angesprochene Bezugsperson blieb auch nach dem Laden für die Führung reserviert. |
| Nachwuchs | Im vorbereiteten Begegnungstest entstanden ein Kind im eigenen Dorf und ein Zuzug im Dorf ohne Paar. Das Kind belegte einen Kinderplatz und reservierte einen Erwachsenenplatz in einer anderen Hütte. Vor der Reife wurde der Arbeitsbefehl abgelehnt. Nach genau 1.800 Ticks wechselte dieselbe Person in die reservierte Hütte und konnte arbeiten. |
| Speichern | Speichern und Laden vor und nach der Geburt führten zu denselben Zustandswerten nach der Fortsetzung. Überbelegung, fremde Wohnorte, zyklische Abstammung, doppelte Belegung und unbekannte Haushaltsversionen wurden verworfen. |
| PC-8 | Ein nach dem früheren Schema aufgebauter Teststand behielt seine Personen, die Zuordnung zur alten Hütte sowie den laufenden Auftrag und die Lieferreservierungen. Ein belegter Spielerstandort blieb frei. Die Tests für Mittagstreffen, Ruhe, Arbeitsvorrang, Lieferung und Heimweg bestanden. |
| Eroberung und Expedition | Nach der Eroberung floh auch das Kind. Die betroffenen Hütten wechselten den Besitzer ohne neue Bewohner zu erzeugen. Bei der Weiterreise eines Erwachsenen blieben zwei Arbeitskräfte in der Abrechnung der Altsiedlung. Die Partnerschaft blieb bei der Ankunft vermerkt. Es entstand kein Erbe der Führung. |
| Rückwirkungsprüfung | Unity 6000.7.1f1 beendete den letzten Lauf mit Code 0. Die Prüfungen für PC-2, PC-4 bis PC-8 sowie M2, M5 und M6 bestanden. In der separaten Simulation erreichte die gegnerische KI das Südufer. Zwei der vier simulierten Spielerprofile gewannen die Zone. |
| Sichtprüfung | In der Szene `RiverCrossingPC6.unity` zeigten die Aufnahmen aus Augenhöhe zwei Herzen über den Partnern und anschließend das Kind am Lager. Die Herzen verschwanden nach drei Sekunden. Dateien unter `Logs/PC9-hearts.png` und `Logs/PC9-child.png`. |
| Windows | Der eigenständige Player öffnete mit N die Dorfübersicht, wechselte mit L auf Englisch und kehrte mit N ins Spiel zurück. Die Uhr lief von Tick 4 bis Tick 12. Der Speichervorgang und der Prozess endeten ohne Fehler. Alle 191 Einträge in `Builds/LUMEN-PC9.zip` ließen sich auslesen und stimmten in Pfad und Dateigröße mit den ausgewählten Laufzeitdateien überein. Das Archiv hat 43.914.679 Byte. |

## Anpassungen im Test

Der erste Lauf mit Familien scheiterte bei der Prüfung des Zuwachsens eines Weges. Der ursprüngliche Messpunkt auf der Nordroute war für Bewohner erreichbar. Der Test legt nun einen separaten Seitenweg an und prüft dort den Rückgang der Spur sowie weiterhin den dauerhaften Erdweg. Die Straßenmechanik blieb unverändert. Im ersten Bild verdeckte ein Erwachsener das Kind. Die zweite Aufnahme zeigt die Szene einige Schritte später.

## Offene Abnahme

Die freie Bedienung mit echter Maus und Tastatur, die Lesbarkeit beider Sprachen auf mehreren Listenseiten und die Leistung auf dem Gaming-PC stehen aus. Die Speicherübernahme wurde mit Testdaten geprüft. Persönliche Speicherdateien wurden nicht geöffnet. Das Intervall von 15 bis 45 Spielsekunden je neuem Platz ist ein Testwert. Im freien Spiel prüfen, wie gut Begegnungen erkennbar sind und ob genügend Zeit für die eigene Partnerwahl bleibt.
