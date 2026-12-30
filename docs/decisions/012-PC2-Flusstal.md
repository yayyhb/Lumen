# 012 · PC-2 im Flusstal

30.12.2026 · Für den Windows-Versuch vom Auftraggeber entschieden. Ergänzt [010](010-PC-Ego.md) und [011](011-PC1-Flusstal.md).

## Entscheidungen

| Kennung | Regel und Umsetzung |
|---|---|
| D01 | Bei militärischer Niederlage mit lebendem Anführer zur Zonenauswahl zurückkehren. Die Zahl der Niederlagen sowie Zeitpunkt in Spieltakten, Schwierigkeit und Persönlichkeit der letzten Niederlage im Flusstal bleiben über weitere Partien hinweg gespeichert. |
| D02 | Beide Seiten starten mit drei Bewohnern. Jede neu gebaute Hütte bringt zwei hinzu, maximal zehn insgesamt. Kein kostenloser Ersatz. Bei neun aktiven Bewohnern fehlt Platz für das nächste Paar. Ein erobertes Haus erzeugt keine eigenen Bewohner. |
| D14 | Der Anführer kann selbst im Nahkampf zuschlagen und Truppen befehligen. Zehn Takte bei zehn Takten pro Sekunde ergeben zunächst eine Sekunde zwischen Schlägen. |

## Verhalten im Versuch

- Das Flusstal ist eine isolierte Einzelspielerzone mit sechs Sektoren. Die bisherigen [Steinzeitdaten](../../Assets/Lumen/Resources/StoneAgeM2.json) liefern beiden Seiten dieselben Rohstoffe, Baukosten, Ausbildungswerte und Forschungseffekte. Die KI plant über die bestehende gefilterte Beobachtung.
- [FrontRun](../../Assets/Lumen/Simulation/FrontRun.cs) ergänzt den Standort des Anführers, seine Ladung und sein Sichtfeld. Bewohner und Anführer reservieren und liefern über dieselben Bestände. Die Werkstatt benötigt einen Bewohner, Holz und Stein. Der Spieler kann selbst sammeln und liefern oder Prioritäten setzen.
- Testwerte für den Anführer stammen aus dem Nahkämpferdatensatz. Reichweite drei Meter, freie Hände und freier Weg zum sichtbaren Ziel. Für Gegner gelten die Reichweite ihrer Waffe, die eigene Sicht und die verbleibende Zeit bis zum nächsten Angriff. Bereits gegen andere Truppen eingesetzte Angriffe stehen im gleichen Takt nicht nochmals zur Verfügung.
- Für die Eroberung zählen weiterhin Truppen und Militärposten. Der Anführer allein erobert keinen Sektor. Die Simulation wertet die militärische Lage nach den Truppenbewegungen aus. In einer entschiedenen Schlacht kommen keine weiteren Treffer hinzu. Ein Tod ohne Erben startet nach Bestätigung nur die aktuelle Zone mit derselben KI und Schwierigkeit. Die Nachfolge bleibt PC-4 vorbehalten.
- Nach dem Sieg laufen die friedliche Wirtschaft, Bau und Forschung weiter. Die Rückkehr zur Auswahl ist freiwillig. Es gibt keine Flux-Belohnung und keinen Epochenübergang.
- [FrontSave](../../Assets/Lumen/Persistence/FrontSave.cs) schreibt zwei wechselnde Generationen mit Schema, Inhaltskennung und Prüfsumme. Eine defekte neuere Kopie lässt sich durch die vorherige ersetzen. Bei zwei unlesbaren Kopien oder unbekannter Version bleiben die Dateien unangetastet. PC-1 und die früheren Kampagnen haben eigene Speicherorte.

## Abgrenzung

Dies ist ein PC-2-Test mit einer Zone. Es gibt bisher keine Auswahl weiterer Regionen, keine Liste sämtlicher früheren Partien, keine Charaktererstellung, keine Erben und keinen Steam-Dienst. Die Steuerung und das Balancing benötigen einen persönlichen Spieltest. [Prüfbericht](../test-reports/PC-2.md)
