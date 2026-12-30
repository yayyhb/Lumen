# 023 · Werkstatt und Kaserne im Flusstal

31.12.2026 · Erste Solo-Zone · Erweitert [022](022-PC10-Huettenbau.md)

## Festgelegt

Für beide Seiten durchlaufen neue Werkstätten und Kasernen denselben Ablauf wie Hütten. Das Lager reserviert die vollständige Lieferung. Ein erwachsener Bewohner holt sie ab, bringt sie zur Baustelle und errichtet das Gebäude. Die Führungsperson kann vor Ort mit **E** mitarbeiten. Für Eroberung, Flucht und fehlende Waren gelten die Regeln aus Entscheidung 022.

| Gebäude | Reservierung pro Bauplatz | Nutzung nach Fertigstellung |
|---|---|---|
| Werkstatt | 3 Holz, 2 Stein | Freie Erwachsene mit automatischem Auftrag können bei Bedarf Werkzeuge herstellen. Jede Herstellung verbraucht separat Holz und Stein. |
| Hütte | 2 Holz, 1 Stein, 1 Nahrung, 1 Werkzeug | Zwei Erwachsenenplätze. Die zufällige Vergabe beginnt. |
| Kaserne | 4 Holz, 3 Stein, 1 Werkzeug | Ausbildung auf Befehl, sofern die Kosten der Einheit verfügbar sind. |

Die KI berücksichtigt den erteilten Bauauftrag beim Planen. Die fertigen Gebäude werden einzeln freigegeben. Eine zweite Baustelle blockiert den Betrieb der ersten fertigen Werkstatt oder Kaserne nicht. Eine Werkstatt im Bau trägt auch in einer Altsiedlung nichts zur Werkzeugproduktion bei.

## Testwerte und Grenzen

Alle drei Gebäude übernehmen vorerst die drei Phasen zu je vier Sekunden nach Lieferung. Durchgehende Mithilfe halbiert die Bauzeit. Außenposten, andere Karten und der Koop-Prototyp behalten ihren bisherigen Ablauf.

Die Flusstal-Simulation schreibt Bauversion 2. Die Feldnamen `hutState` und `hutWork` und die Nummern der Tätigkeiten bleiben für alte Spielstände erhalten. Version 0 enthält fertige Gebäude, Version 1 erlaubt Baustellen für Hütten. Bereits bestehende Werkstätten und Kasernen bleiben einsatzbereit. Beim Laden prüft die Simulation Materialmenge, Zuordnung der Arbeitskraft und möglichen Betrieb gegen den jeweiligen Gebäudetyp und Bauzustand.

[Prüfbericht](../test-reports/PC-11.md)
