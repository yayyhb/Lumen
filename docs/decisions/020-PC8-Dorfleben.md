# 020 · Dorfleben im Flusstal

30.12.2026 · Aktualisiert D02 für den Ausbau nach PC-8.

## PC-8 · Freigegeben und umgesetzt

Freie Bewohner dürfen sich treffen, ausruhen oder heimgehen. Verfügbare Arbeit hat sofort Vorrang. Produktion, KI und die übrige Simulation laufen auch bei geöffneter Dorfübersicht. Für beide Seiten gelten dieselben Regeln.

Die Simulation prüft für freie Personen zuerst, ob eine Aufgabe reserviert werden kann. Nur wenn das nicht gelingt, wählt sie einen Aufenthaltsort im eigenen Gebiet. Bei einem neuen Arbeitsauftrag wird ein bereits begonnener Schritt zu Ende gegangen. Reservierte Aufträge und begonnene Lieferungen bleiben bestehen. Die Wege zum Treffpunkt und nach Hause nutzen dieselbe Wegsuche wie die Arbeit und tragen zur Abnutzung des Bodens bei.

Die erste Fassung verwendet vier Abschnitte von je 15 Sekunden Spielzeit. Die Länge ist ein Testwert. Die Tagesabschnitte setzen keine Frist für die Zone und ändern weder Wetter noch Licht.

| Abschnitt | Verhalten ohne Arbeit |
|---|---|
| Morgen | Am Lager aufhalten |
| Mittag | Zum Treffpunkt gehen. Ein Gespräch beginnt, wenn mindestens zwei freie Personen dort sind. |
| Nachmittag | Zu einem Ruheplatz gehen und sich setzen |
| Abend | Zur Hütte gehen. Die ersten Bewohner kehren zum Lager zurück. |

Die Anzeige wird aus Tick, Tätigkeit, Position und Ziel abgeleitet. Das bestehende Speicherformat enthält diese Werte bereits. In der bisherigen Startzone werden die beiden Bewohner einer neuen Hütte unmittelbar nach dem Gebäude angelegt. Ihre fortlaufenden IDs erlauben eine Zuordnung zur eigenen Hütte in dieser Fassung. Der Familienausbau benötigt explizite Verweise zwischen Personen, Haushalt und Wohnraum.

## Verbindlicher Plan für den nächsten Ausbau

Die aktuelle Steinzeitregel gilt bis einschließlich PC-8. Die Partie beginnt mit drei Bewohnern und pro Hütte kommen zwei Erwachsene hinzu. Die Obergrenze beträgt zehn. Die folgenden Änderungen sind für die nächste Ausbaustufe vorgesehen.

1. Dorfbewohner können eigene Familien gründen. Die Familie der Führungsperson und die Nachfolge des ältesten Kindes bleiben getrennt.
2. Eine neue Hütte schafft zwei Wohnplätze. Zuerst werden heranwachsende Kinder aus der eigenen Siedlung berücksichtigt. Erst die danach freien Plätze können Zugewanderte belegen.
3. Die Kinderzahl je Paar hat keine feste Obergrenze. Das Wachstum hängt vom verfügbaren Wohnraum ab.

Vor der Umsetzung sind die Zeitpunkte für Paarbildung, Wohnplatzvergabe, Zuzug und Arbeitsbeginn sowie das Verhältnis zur bisherigen Obergrenze zu entscheiden. Bestehende Spielstände müssen alle Personen und laufenden Lieferungen behalten. Bei der Übernahme dürfen keine Verwandtschaften erfunden werden.

Die Abnahme soll getrennte Fälle für zwei, einen und keinen verbleibenden Zuzugsplatz prüfen. Die gleiche Person darf niemals zwei Plätze oder zwei Arbeitseinsätze belegen. Laden während der Platzvergabe, Gebäudeübernahme, Flucht und Nachfolge gehören in die Tests.

[Prüfbericht](../test-reports/PC-8.md)
