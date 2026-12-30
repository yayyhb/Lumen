# PC-4 · Familie und Aufbruch ins Niltal

30.12.2026 · Unity 6000.7.1f1 · Windows x64 · [Entscheidung 014](../decisions/014-PC4-Dynastie.md) · [Testcode](../../Assets/Lumen/Editor/RiverDynastyTests.cs)

## Automatisch geprüft

| Bereich | Ergebnis |
|---|---|
| Kampagne | Die Simulation gewinnt Flusstal und Hochland mit normalen Bau-, Ausbildungs-, Bewegungs- und Kampfbefehlen gegen die KI. Feuer und Steinwerkzeuge wurden nach dem ersten Sieg erforscht. Der erste Aufbruch wartet auf zwei freie Holz. Der zweite bleibt ohne Erben gesperrt. |
| Familie | Heirat über die Dorfaufgaben. Ohne Ehe, mit falscher Führungs-ID und bei identischem Geschwisternamen abgewiesen. Spielstand kurz vor dem Ende der Kindheit geladen. Reguläre und frühe Übergabe, erneute Partnerwahl, Ausschluss des Elternteils und drei Generationen im Flusstal bestanden. |
| Stammbaum | Fünf Kinder mit getrennten Kennungen und Standorten gespeichert und geladen. Keine zusätzlichen Arbeitskräfte. Alle fünf erreichen das Hochland. Das älteste Kind übernimmt die Führung. Nach dem Aufbruch ins Niltal und erneutem Laden sind beide Eltern und sämtliche Kinder im Stammbaum erhalten. Kennungen von Geschwistern werden in der nächsten Generation nicht erneut vergeben. |
| Ältere Spielstände | Einen Datensatz im ersten Sicherungsformat ohne Geschwisterlisten und frühere Partnernamen im Testspeicher erzeugt. Die Übernahme ins zweite Format rekonstruiert die Linie und den Eintrittszustand. Beim ersten Schreiben blieb der ursprüngliche Speicherplatz unverändert. Doppelte Kinderkennungen abgewiesen. |
| Tödlicher Treffer | Ein vorbereiteter Angreifer trifft eine Führung mit einem Lebenspunkt. Kontrolle geht am Standort des Erben weiter. Takt, Gebäude, Bestand und Forschungsfortschritt bleiben erhalten. Zurückgelassene Ladung lässt sich nur am Todesort und nur einmal aufnehmen. |
| Neustart | Tod ohne Erben im Hochland erlaubt einen Wechsel zu Cortaillod. Im Niltal ist Pfyn gesperrt. Zwei Altsiedlungen und die vorherige Epochenübergabe bleiben erhalten. Die militärische Niederlage gegen die KI bleibt nach neuer Schwierigkeitswahl gespeichert. |
| Transporte | Beim Neustart bleibt der gespeicherte Zustand der Altsiedlung samt Sendung identisch. Nur das einmalige Expeditionsgut liegt wieder am Ziel. Bereits zugestellte Importe verfallen. Bei vollem Lager wartet die Fracht und kommt nach dem Laden einmal an. |
| Speichern | Unterbrochenes Ersetzen beim Aufbruch und beim Tod mit Erben in einem Testspeicher simuliert. Wiederanlauf ohne doppelte Abbuchung oder Nachfolge. Beschädigter letzter Stand fiel auf die frühere Generation zurück. Markierte PC-3-Datei blieb erhalten. 300 Takte nach dem Laden identischer Kampagnenzustand. |
| Unity-Spielmodus | Figureneditor und Ego-Sicht, Sprache, Familie mit J, Stammbaum mit K, vier Kinder im Spielstand, freie Namenseingabe „Julika“ ohne Auslösen der Kürzel J, K oder L, laufende Uhr und Fokuswechsel. Erbe im Dorf sichtbar. Nachfolge, Neustart, mitgereiste frühere Führung, Niltal und gespeicherter Abschluss der Übergangstafeln geprüft. |
| Regression | Simulationstests PC-1 bis PC-3 und M2 bis M7 bestanden. PC-3 zusätzlich im Unity-Spielmodus geprüft. |

Die Kampfserie und die Übergabetests sind getrennte Durchläufe. Für gezielte Grenzfälle wurden unter anderem Siege, Positionen, Lebenspunkte und Lagerfüllstände vorbereitet. Die Familiengründung verwendet die regulären Spielbefehle. Die Spielmodusprüfung lädt vorbereitete Kampagnenabschnitte über die Übergabefunktion. Sie klickt nicht jede Schaltfläche durch. Das gleichzeitige Ausscheiden im Kampf wurde nicht als separater Doppeltreffer inszeniert. Die Simulation wertet die militärische Niederlage vor einem Gegenangriff auf die Führung aus.

## Windows-Build

Unity meldete für `Builds/Windows-PC4/LUMEN.exe` einen erfolgreichen Build. Windows-x64-Kennung, einzelne Szene, Datenordner und Mono-Bibliotheken geprüft. Die Anwendung lief 16 Sekunden im Hintergrund mit Direct3D 11 auf Intel UHD Graphics 620 ohne protokollierten Startfehler. Der Batchmodus verwendet flüchtigen Testspeicher. Im geprüften Altspielstandverzeichnis lagen keine echten Vergleichsdateien vor. Die Prüfung zur Dateitrennung beruht auf den markierten Testdateien.

Die Protokolle liegen lokal in `Logs/PC4-Tests.log`, `Logs/PC4-Build.log` und `Logs/Windows-PC4-tree-start.log`. Die Kamerabilder unter `Logs/PC4-*.png` zeigen die 3D-Ansicht ohne Bedienoberfläche.

## Wiederholen

Im Projektordner bei geschlossenem Editor ausführen. Die Spielmodusprüfung benötigt Grafik.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $unity -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverDynastyTests.RunAll -logFile "$PWD\Logs\PC4-Tests.log" | Out-Null
& $unity -batchmode -buildTarget Win64 -projectPath $PWD.Path -quit -executeMethod Lumen.Editor.RiverDynastyTests.BuildWindows -logFile "$PWD\Logs\PC4-Build.log" | Out-Null
```

Unity meldete beim Kompilieren unter anderem UAL0010 und UAL0013 zu statischen Feldern in den Editorprüfungen. Die abschließende Spielmodusprüfung lief ohne gemeldeten Szenenfehler.

## Persönliche Abnahme

PC-4 wurde vom Auftraggeber abgenommen. Die folgenden Schritte dienen als Wiederholungsprüfung.

1. Im Flusstal Figur und Herkunft wählen. Mit **F** eine Person kennenlernen, Holz liefern, eine Bank bauen und beiderseitig zustimmen.
2. Mit **J** mehrere Kinder benennen, über **K** die Geschwister durchblättern. Den goldenen Ring am Lager finden und nach einem Neustart kontrollieren, dass die Familie erhalten ist.
3. In getrennten Versuchen die Nachfolge nach einem Treffer und die Kulturwahl beim Tod ohne Erben prüfen.
4. Über das Hochland ins Niltal reisen. Die frühere Führung am türkisfarbenen Ring erkennen. Über die Chronik die Übergangstafeln erneut ansehen und die Exporte der beiden Altsiedlungen prüfen.

Eine durchgehende manuelle Partie und eine Leistungsmessung auf Zielhardware sind in diesem Prüfbericht nicht dokumentiert. Die Altsiedlungen lassen sich verwalten. Ein begehbarer Rückbesuch gehört bisher nur zum früheren Versuchsstand.
