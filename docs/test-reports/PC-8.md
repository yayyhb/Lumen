# PC-8 · Dorfleben und Tagesabläufe

Nachtrag zu [PC-9](PC-9.md) · Die automatische Bedienung der Dorfübersicht mit N und der Wechsel auf Englisch mit L wurden inzwischen im Windows-Player geprüft. PC-9 gibt auch den drei Startbewohnern eigene Hütten. Die nachfolgenden Wohnregeln und Aufnahmebeispiele beschreiben den früheren PC-8-Stand.

30.12.2026 · Erste Solo-Zone · [Entscheidung 020](../decisions/020-PC8-Dorfleben.md)

## Reproduktion

Im Projektverzeichnis in PowerShell mit geschlossenem Unity-Editor starten.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity
& 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe' -batchmode -buildTarget Win64 -projectPath $PWD.Path -executeMethod Lumen.Editor.RiverCrossingTests.RunAndBuild -logFile "$PWD\Logs\PC8-Seated.log" | Out-Null
dotnet run --project tools/PC6Routes.csproj --artifacts-path Logs/PC6Domain
```

Die letzte Zeile erfordert das .NET-10-SDK. Der Unity-Lauf verwendet die Szene `Assets/Scenes/RiverCrossingPC6.unity` mit einem Spielstand im Arbeitsspeicher. Für die Dorfprüfung wird nach dem Bau einer Hütte der Holzbestand in den Testdaten auf die Lagerkapazität gesetzt. Alle fünf Personen erhalten Holz als Priorität. So bleibt die Arbeitsvergabe aktiv, obwohl es gerade keine Holzaufträge gibt.

## Simulation

| Prüfung | Beobachtung |
|---|---|
| Treffen und Laden | Fünf Bewohner hatten mittags einen Gesprächspartner. Nach dem Speichern auf dem Weg zum Treffpunkt und 32 weiteren Schritten stimmten die Zustandswerte des Originals und der geladenen Partie überein. |
| Ruhe | Am Nachmittag ruhten alle fünf. Sie hielten weder Rohstoffe noch Reservierungen. |
| Arbeitsvorrang | Eine ruhende Person übernahm den Steinauftrag im nächsten Simulationsschritt. Ein anschließender Prioritätswechsel führte zu genau einem gelieferten Stein und keiner offenen Lieferreservierung. |
| Heimweg | Die beiden beim Hüttenbau zugezogenen Bewohner erreichten die Hütte. Die ersten drei erreichten das Lager. Die gegnerische KI erteilte weiterhin Befehle. |
| Frühere Regeln | Wege, Brücken, Abnutzung, Straßenkosten, ältere Wegdaten, Rückkehr nach dem Laden und Weiterreise ins Hochland bestanden die Prüfungen. |

Der separate Test in `tools/PC6Routes.cs` endete mit Code 0. Er durchlief mit normalen Startvorräten und je einer neu gebauten Hütte einen ganzen Tag für beide Seiten. Beide Dörfer zeigten Gespräche, Ruhe und Heimwege. Der Holzbestand einschließlich Ladung und Verbrauch stimmte auf beiden Seiten mit Startvorrat und Abbau überein. Am nächsten Morgen stimmten die Zustandswerte nach einer Wiederherstellung am Mittag überein.

Die Wegprüfung und die Flussquerung der gegnerischen KI bestanden. Die untätige Startseite verlor nach 699 Ticks. Zwei von vier automatisch gesteuerten Partien endeten mit einem Sieg der Startseite. Das Profil Tactician verlor nach 2475 Ticks, im PC-7-Lauf nach 1870. Die anderen drei Endzeitpunkte blieben gleich. Aus den vier Läufen allein lässt sich keine Aussage über die Balance ableiten.

## Windows und Sichtprüfung

Der erste Unity-Lauf in `Logs/PC8-Village.log` endete mit Code 0. Die Sichtprüfung zeigte eine zu hohe Ruhepose. Die Darstellung der Hüfte, Beine und Arme sowie die zum Anwählen verwendete Höhe wurden daraufhin für sitzende Personen angepasst.

Der zweite Lauf in `Logs/PC8-Seated.log` endete ebenfalls mit Code 0. Die Vorprüfung und `git diff --check` bestanden. Unity 6000.7.1f1 erstellte den Windows-x64-Build in `Builds/Windows-PC8/`. Alle 191 Einträge in `Builds/LUMEN-PC8.zip` ließen sich vollständig auslesen. Dateinamen und Größen stimmen mit den ausgewählten Laufzeitdateien überein. Das Archiv hat 43.907.722 Byte.

Im PlayMode standen die drei Personen vor dem Lager jeweils mehr als 80 cm voneinander entfernt. Die Prüfung der korrigierten Sitzhöhe bestand. Die Aufnahmen aus Augenhöhe zeigen die drei Personen am Lager (`Logs/PC8-village.png`), ein Gespräch während der Holzarbeit (`Logs/PC8-meeting-208.png`) und die sitzende Person neben dem Weg (`Logs/PC8-rest.png`). Am Start waren neun Wiesenabschnitte aktiv und am Ufer fünfzehn.

Die Simulation und die Bilder wurden im Editor geprüft. Die Bedienung mit Tastatur und Maus in der eigenständigen Windows-Anwendung, der visuelle Sprachwechsel und die Leistung auf dem Gaming-PC stehen noch aus.

## Manuelle Abnahme

Mit **N** die Dorfübersicht öffnen. Sprache mit **L** wechseln. Mehreren Personen dasselbe Vorkommen als Priorität geben. Namen, Ladung und laufende Tätigkeit mit der Darstellung am Lager vergleichen. Während der Mittags- oder Nachmittagsphase eine freie Person auf eine verfügbare Ressource umstellen. Unterwegs speichern, laden und die Ankunft der Ladung beobachten. Die Dorfübersicht darf die Spielzeit nicht anhalten.

Für den Abend eine Hütte errichten und die beiden neuen Bewohner beobachten. Sie können bei freier Zeit dorthin zurückkehren. Die ersten drei Bewohner nutzen das Lager. Die geplante Umstellung auf freie Wohnplätze ist kein Bestandteil dieses Tests.
