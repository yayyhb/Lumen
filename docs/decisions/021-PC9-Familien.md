# 021 · Familien der Dorfbewohner

30.12.2026 · Erste Solo-Zone im Flusstal · D02 · Fortsetzung von [020](020-PC8-Dorfleben.md)

## Festgelegt

Für das eigene und das gegnerische Dorf gelten dieselben Regeln. Drei Erwachsene leben in zwei fertigen Hütten. Ein Erwachsenenplatz ist zu Beginn frei. Jede weitere Hütte bietet zwei Plätze. Die frühere Obergrenze von zehn Personen entfällt in dieser Zone.

Zwei ungebundene Erwachsene können sich unterwegs kennenlernen. Die gemeinsame Entscheidung für eine Beziehung hat eine Wahrscheinlichkeit von 50 %. Bei Erfolg erscheinen Herzen über beiden Köpfen. Verwandte und die Bezugsperson der Führung sind ausgeschlossen. Die Nachfolge der Führung bleibt unabhängig.

Nachwuchs und Zuzug erfolgen zu zufälligen Zeitpunkten. Nachwuchs aus dem Dorf hat Vorrang. Die Kinderzahl eines Paars ist über die gesamte Partie unbegrenzt. In einer Hütte dürfen gleichzeitig höchstens so viele Kinder wie Erwachsene wohnen. Bei der Geburt ist ein freier Erwachsenenplatz im Dorf notwendig. Dieser wird sofort reserviert. Kinder erscheinen separat in der Statistik. Sie arbeiten nicht und reisen nicht als Arbeitskräfte mit. Nach drei Dorftagen beziehen sie ihren reservierten Platz und können Aufträge übernehmen.

## Umsetzung und Testwerte

Beim Start einer neuen Flusstal-Partie über die Figurenerstellung wird der Zufallsstartwert einmalig ausgelost. Die Simulation verwendet diesen Wert für Begegnungen, Platzvergabe und Auswahl berechtigter Paare. Spielstände und der Einstiegspunkt der Zone bewahren die jeweilige Zufallsfolge. Die drei Dorftage bis zur Mitarbeit gelten unabhängig vom Geburtszeitpunkt.

Die Simulation erfasst die Ankunft auf derselben Wegzelle aus unterschiedlichen Richtungen und das Passieren auf einer gemeinsamen Strecke. Zusammenstehen erzeugt keine weiteren Versuche. Bei mehreren zeitgleichen Begegnungen entscheidet die stabile Personenreihenfolge. Für die Verwandtschaftsprüfung werden die Vorfahren beider Personen berücksichtigt.

Eine Hütte vergibt ihre neuen Plätze einzeln. Der nächste Termin liegt versuchsweise 15 bis 45 Spielsekunden in der Zukunft. Die Herzen bleiben drei Sekunden sichtbar. Bei mehreren berechtigten Paaren entscheidet der Zufall. Ein Kind wächst in der Hütte eines Elternteils auf. Die reservierte Hütte darf eine andere sein. Wenn kein Paar einen Kinderplatz hat, zieht ein Erwachsener zu. Die Vergabe erfolgt in einem Simulationsschritt. Ein frei gewordener Platz durch Flucht löst keinen neuen Zuzug aus. Die noch ausstehenden Vergaben einer eroberten Hütte enden beim Besitzerwechsel.

Die bestehende Spielstandreihe bleibt erhalten. Der Zonenstand enthält eine eigene Versionsnummer für Haushalte. Personen-IDs, Wohnorte, Paarbildung, Eltern, Geburt, Reservierungen, ausstehende Plätze, Termine und Zufallszustand gehen in Speicherung und Zustandsvergleich ein. Alte Hütten behalten ihre bisherigen Bewohner. Für die drei Startbewohner sucht die Übernahme freie Bauflächen unter Aussparung von Straßen, Gebäuden und aktueller Spielerposition. Fehlt auf einer voll bebauten alten Karte eine Fläche, bleibt das Lager für die betroffenen Bewohner der bisherige Rückzugsort. Es werden keine Familien oder zusätzlichen Personen beim Laden erzeugt.

Diese Simulation ist auf das aktive Flusstal begrenzt. Die Abrechnung einer früheren Siedlung berücksichtigt bei der Abreise ausschließlich die dort verbleibenden Arbeitskräfte. Hochland, Niltal und Koop erhalten keine eigenen neuen Familienabläufe.

[Prüfbericht](../test-reports/PC-9.md)
