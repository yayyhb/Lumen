# PC-3 · Menschen im Flusstal

30.12.2026 · Unity 6000.7.1f1, Windows x64, URP 17.7.0 und Input System 6.7.0. [Szene](../../Assets/Scenes/RiverPeoplePC3.unity) · [Testcode](../../Assets/Lumen/Editor/RiverPeopleTests.cs) · [Entscheidungen und Quellen](../decisions/013-PC3-Flusstal.md)

## Automatisierte Ergebnisse

| Prüfung | Beobachtung |
|---|---|
| Profil und Figur | Die Testfigur behielt nach Laden Namen, Geschlecht, Gesichts- und Körperwerte, Kleidung und Herkunft. Änderungen an der Eingabekopie hatten keine Wirkung auf die gespeicherte Figur. Ungültige Frisur abgewiesen. |
| Szenario | Alle vier Paarungen von Pfyn und Cortaillod erlaubt. Falsche Szenariokennung, unbekannte Kultur und Horgen abgewiesen. Beim Entnehmen von Holz aus dem eigenen Lager blieb der Bestand der anderen Fraktion gleicher Herkunft unverändert. |
| Begegnung | Zu großer Abstand und eine Person der gegnerischen Seite wurden abgelehnt. Kontakt zu einer zugewanderten Person möglich. Nach Ablehnung Kontakt zu einer anderen erwachsenen Person eigener Herkunft möglich. |
| Lieferung und Bau | Spielstand mit Holz in der Hand wieder geladen. Übergabe an eine andere Person blockiert. Doppelte Übergabe und doppelter Bau abgewiesen. Genau ein Holz und ein Stein abgebucht. |
| Zustimmung | Bestätigung vor Aufgabenabschluss und vor der Zustimmung des Gegenübers abgewiesen. Nach dessen Zusage geladen, geheiratet und die Bindung erneut geladen. Zweite Bestätigung abgewiesen. |
| Friedliche Siedlung | Für diesen Simulationstest den Ergebniszustand Sieg im Schnappschuss gesetzt. Lieferung, Bau, Antrag und Heirat mit einer zugewanderten Person erfolgreich. Der separate PC-2-Test spielt den militärischen Sieg mit echten Befehlen aus. |
| Sicherung | Simulierter Ersetzungsfehler behielt die Zusage. Beschädigte letzte Generation fiel auf die vorherige zurück. Ein markierter PC-2-Spielstand blieb unverändert. Fremde Person, Selbstverweis und fehlendes Lager im Schnappschuss abgelehnt. |
| Neuer Versuch | Testzustand mit null Lebenspunkten geladen. Erneuter Versuch mit gleicher Erscheinung, neuer Versuchsnummer und ohne Beziehung. Eine separate neue Partie übernimmt keine Ehe. |
| PlayMode | Eine Kamera. Auswahl per Enter, Namenseingabe über den Textempfänger der virtuellen Tastatur, Tab zur Porträtansicht und Rückkehr in die Ego-Sicht auf 1,63 m. F öffnete das Dorf, L wechselte die Sprache. Die Uhr lief weiter. Der Fokuswechsel sicherte die vollständigen Personendaten. |
| Regression | PC-1, PC-2 und M2 bis M7 liefen als Simulationstests erfolgreich. Die PC-2-Szene wurde zusätzlich im PlayMode geprüft. |
| Windows | Unity meldete einen erfolgreichen Build. Die Anwendung lief 16 Sekunden im Hintergrund mit Direct3D 11 auf Intel UHD Graphics 620 ohne protokollierten Startfehler. Der Batchmodus nutzt flüchtigen Testspeicher. Im geprüften Altspielstandverzeichnis wurden keine Vergleichsdateien gefunden. |

Der letzte Testlauf und der Build endeten jeweils mit Code 0. Unity meldete unter anderem UAL0010 und UAL0013 zu statischen Feldern im Editor-Testcode.

Beim ersten erweiterten Eingabetest kam der über die Ereigniswarteschlange simulierte Name nicht wie erwartet an. Der korrigierte Test löst den Textempfänger der virtuellen Tastatur direkt aus und prüft den gespeicherten Namen. Er prüft keine physische Tastatur. Die Kameraaufnahmen von Ganzkörper, Porträt und Spielansicht wurden gesichtet. Die separat gezeichneten Bedienelemente sind nicht auf diesen Bildern zu sehen.

## Wiederholen

Unity für das Projekt schließen. Den Test aus dem Projektordner in PowerShell starten und den Abschluss des Editors abwarten.

```powershell
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $editor -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverPeopleTests.RunAll -logFile "$PWD\Logs\PC3-Tests.log"
```

Der PlayMode-Test beendet den Editor selbst. Für den separaten Build **LUMEN → Build PC-3 Windows x64** auswählen oder anschließend den folgenden Befehl ausführen.

```powershell
& $editor -batchmode -quit -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverPeopleTests.BuildWindows -logFile "$PWD\Logs\PC3-Build.log"
```

## Manuelle Abnahme offen

Im normalen Fenster Namen und Aussehen ändern, die Figur von allen Seiten prüfen und eine Partie starten. Eine Person im Dorf ansprechen, ein Holz übergeben und eine Bank bauen. Nach der Zusage regulär beenden, erneut starten und die Ehe bestätigen. Zusätzlich eine Person anderer Herkunft wählen und die Ablehnung testen. Lesbarkeit, Bedienung mit echter Maus und Tastatur, Speichern auf der Festplatte und Spieltempo sind manuell zu prüfen. [Steuerung](../../README.md)
