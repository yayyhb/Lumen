# 014 · PC-4 und die Reise ins Niltal

30.12.2026 · Aufbau auf [PC-3](013-PC3-Flusstal.md), [Wirtschaftlichem Vermächtnis](007-Legacy-Campaign.md) und [Niltal](009-Niltal.md).

## Kampagnenweg

Die [PC-4-Szene](../../Assets/Scenes/RiverDynastyPC4.unity) verwendet die drei Zonen aus dem bestehenden [Katalog](../../Assets/Lumen/Resources/CampaignM4.json). Der Steinzeitversuch beginnt im Flusstal und führt ins Hochland. Die Führung bleibt beim ersten Aufbruch erhalten. Eine bestehende Ehe reist mit. Der Ehepartner belegt einen der zwei Bewohnerplätze. Bereits abgeschlossene Forschung steht im Hochland zur Verfügung.

Für die Bronzezeit müssen beide Pflichtzonen gewonnen, Feuer und Steinwerkzeuge erforscht und ein Erbe vorhanden sein. Das Erreichen der Ziele löst keinen automatischen Aufbruch aus. Bei Bestätigung rückt der Erbe an die Spitze. Die vorherige Zuordnung als Erbe endet. Eine Chronik verzeichnet Zeitpunkt, Namen und Art der Übergabe.

## Familie · D17

Nach der gegenseitigen Zustimmung zur Ehe öffnet **J** die Familienentscheidung. Der Beschluss über mehrere Kinder ersetzt die bisherige Begrenzung auf ein Kind. Jedes Kind erhält eine eigene Kennung, beide Eltern, Namen, Aussehen, Geburtszeitpunkt und einen Standort im Dorf. Jede Geburt erfordert eine neue gemeinsame Entscheidung. Sie verbraucht keinen Bewohnerplatz und erzeugt keine Arbeitskraft.

**K** öffnet den Stammbaum der Partie. Eltern und Kinder sind durch Linien verbunden. Je drei Kinder werden zusammen angezeigt. Die Pfeile blättern durch weitere Geschwister. Über „Eltern“ und „Nachfolge“ kann man zurück und wieder vorwärts durch die Generationen gehen. „Heute“ führt direkt zur amtierenden Führung. Bei einer Übergabe bleibt die gesamte Geschwistergruppe im Stammbaum erhalten. Weitere Generationen setzen die Linie der neuen Führung fort.

Eine frühe Übergabe überspringt nur die restliche Kindheit der nachfolgenden Person in der Erzählung. Wirtschaft, Forschung, Kämpfe und Lieferungen erhalten dadurch keine zusätzlichen Takte. Das gilt auch beim Wechsel in die Bronzezeit. Die Chronik markiert frühe Übergaben. Die bisherigen Eltern und Geschwister stehen nicht als Partner zur Verfügung.

**Festgelegte Nachfolge** · Beim Tod der Führung und beim Epochenwechsel übernimmt immer das älteste Kind. Entscheidend ist die gespeicherte Geburtsreihenfolge. Auch bei zwei Geburten im selben Simulationstakt bleibt die Reihenfolge der Familienentscheidungen erhalten. Ein goldener Ring kennzeichnet das älteste Kind im Dorf.

**Entwurf für den Spieltest** · Die Kindheit dauert pro Kind drei Minuten aktive Spielzeit, auch über Speichern und Zonenwechsel hinweg. Zwei Größenstufen zeigen die Kindheit und das Erwachsenenalter. Der Name lässt sich eintippen oder aus Vorschlägen übernehmen. Unterschiedliche Rufnamen helfen, Geschwister auseinanderzuhalten. Die Kinder der amtierenden Führung ziehen beim ersten Aufbruch ins Hochland mit. Nach einer Übergabe bleiben Geschwister in der bisherigen Siedlung. Sie gründen im Versuch keine eigenen Familien.

Die bisherige Führung reist mit eigener Identität und bisherigem Aussehen als Familienmitglied ins Niltal. Sie steht dort mit einem türkisfarbenen Ring am Lager und bleibt bei weiteren Übergaben erhalten. Sie belegt keinen Arbeiterplatz, liefert keine zusätzliche Arbeitskraft und ist von der Partnerwahl ausgeschlossen. Im Prototyp gibt es keinen natürlichen Alterstod.

Die Spielreise überbrückt Regionen und lange Zeiträume als Fiktion. Sie rekonstruiert keine Wanderung historischer Völker und keine realen Handelswege. Beide lokalen Fraktionen im Niltal sind ägyptisch. Der konkrete Spieler, die Reisenden und deren Biografien gehören zur erfundenen Geschichte der Expanders. Die zweisprachigen Übergangstafeln und ihre Belege stammen aus [Entscheidung 009](009-Niltal.md). Der Abschlussfilm bleibt eine Textfassung.

## Zonen-Neustart · D01 und D04

Beim Tod ohne Erben entscheidet der Spieler im Flusstal und Hochland erneut zwischen Pfyn und Cortaillod. Im Niltal ist bisher nur Ägypten verfügbar. Die Schwierigkeit und das gegnerische Profil bleiben beim Tod fest. Fällt die Fraktion im selben Takt, hat das militärische Ergebnis Vorrang. Die Zonenauswahl zeigt die Niederlage an und erlaubt die erneute Wahl der Spielstärke und Persönlichkeit.

Der Eintrittszustand enthält die Expedition bereits. Bei einem neuen Versuch zahlt die Herkunftssiedlung kein zweites Mal. Importe, die nach dem Eintritt eingetroffen sind, verfallen mit dem Versuch. Altsiedlungen, laufende Sendungen und Kampagnenuhr bleiben auf ihrem aktuellen Stand. Die Übernahme beim Epochenwechsel gehört zum Eintritt ins Niltal und wird beim Neustart nicht erneut ausgelöst.

## Bestand und Waren

- [DynastyRoad](../../Assets/Lumen/Campaign/DynastyRoad.cs) führt die Kampagnenzeit und getrennte Altsiedlungen. Eine Zone hat entweder volle Simulation oder reduzierte Wirtschaft. Vor dem Wechsel schließen die Bewohner die Materialabrechnung ihrer Aufträge ab. Ausgewählte Truppen und Arbeiter verlassen den alten Bestand.
- Eine Expedition umfasst nach den bisherigen Testdaten höchstens 16 Waren, zwei Bewohner und zwei Kämpfer. Mindestens eine Arbeitskraft bleibt zurück. Nur ungebundene Bestände und verfügbare Truppen sind wählbar. Am Ziel zählen auch die vorhandenen Startvorräte gegen die Kapazität.
- Die alte Siedlung arbeitet alle 50 aktiven Takte. Sie exportiert nur Überschüsse nach Eigenbedarf und 25 Prozent Reserve. Der Transport dauert 60 Takte. Pro Quelle bleibt höchstens eine Sendung unterwegs. Ist das Ziellager voll, wartet der verbleibende Anteil. Eine abgeschaltete Route beendet keine bereits laufende Lieferung.
- Ein Todesfall mit Erben wechselt die Kontrolle an den tatsächlichen Standort des Erben. Eine noch offene Sammelreservierung wird freigegeben. Getragene Waren bleiben am Todesort zur Abholung liegen. Am Ende der Zone gehen verbliebene Pakete in die örtliche Abrechnung ein.
- [DynastySave](../../Assets/Lumen/Persistence/DynastySave.cs) speichert die aktive Simulation, den Eintrittszustand, Identitäten, Vorgeschichte, frühere Siedlungen und Sendungen gemeinsam. Zwei wechselnde Generationen werden vor dem Ersetzen eingelesen und validiert. Der Aufbruch wird auf einer separaten Kopie vorbereitet und erst nach erfolgreicher Speicherung angezeigt. PC-2 und PC-3 behalten eigene Dateien.

## Bestehende Spielstände

PC-4 schreibt das Sicherungsformat 2. Beim Laden von Format 1 wird die frühere Ein-Kind-Linie sowohl für die aktive Zone als auch für den Eintrittszustand aus der Übergabehistorie aufgebaut. Fehlende frühere Partnernamen erscheinen als unbekannt. Das Laden allein ändert keine Datei. Beim nächsten Speichern wird zuerst der jeweils andere Speicherplatz beschrieben.

## Abgrenzung

Die städtische Verwaltung bietet eine Übersicht über Bestände und Exportfreigaben. Ein frei begehbarer Rückbesuch in Altsiedlungen ist noch nicht integriert. Der Versuch enthält keine Flux-Belohnung und keine Zeitreise. Koop folgt in einem gesonderten Schritt. [Prüfbericht](../test-reports/PC-4.md)
