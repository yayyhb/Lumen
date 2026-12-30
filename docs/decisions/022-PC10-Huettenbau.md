# 022 · Hüttenbau aus der Ego-Perspektive

30.12.2026 · Erste Solo-Zone · Ergänzt D02 und D03 sowie [021](021-PC9-Familien.md)

## Festgelegt

Der Ablauf gilt für zusätzlich errichtete Hütten im Flusstal für Spieler und KI. Vorhandene Hütten und Starthütten sind fertig. Andere Gebäudetypen, Karten und der Koop-Prototyp behalten den bisherigen Ablauf.

1. Das Setzen belegt den Bauplatz und reserviert 2 Holz, 1 Stein, 1 Nahrung und 1 Werkzeug im eigenen Lager. Bereits reservierte Waren sind für andere Aufträge gesperrt.
2. Ein erwachsener Bewohner übernimmt die Arbeit automatisch. Er schließt einen laufenden Auftrag ab, geht zum Lager und trägt die gesamte Lieferung zum Eingang der Baustelle. Beim Abholen wechseln die Waren aus dem Bestand in die Ladung. Erst die Ankunft verbucht sie als verbraucht.
3. Der Bewohner baut selbstständig weiter. Wer die eigene Baustelle aus der Nähe anvisiert, kann mit gedrücktem **E** mitarbeiten. Nach dem Loslassen setzt der Bewohner die Arbeit fort.
4. Erst mit der Fertigstellung stehen zwei zusätzliche Erwachsenenplätze zur Verfügung. Dann beginnt die zufällige Wartezeit für den ersten neuen Platz gemäß [021](021-PC9-Familien.md).

## Eroberung

| Stand bei Übernahme | Material und Fortsetzung |
|---|---|
| Material noch im Lager | Die bisherige Seite erhält ihre Reservierung zurück. Die neue Seite muss das Material selbst bereitstellen. |
| Lieferung unterwegs | Der bisherige Träger flieht mit seiner Ladung. Sie wird als mitgenommene Ware verbucht. Die neue Seite muss selbst liefern. |
| Material angeliefert | Material und Baufortschritt bleiben am Ort. Eine eigene erwachsene Person muss den Bauplatz erreichen, bevor die Arbeit weitergeht. |

Fehlendes Material führt zu einer wartenden Baustelle. Die neue Seite nutzt den regulären Bestand und erhält keine kostenlosen Rohstoffe. Kinder können keine Bauaufträge übernehmen.

## Testwerte und Technik

Der erste Versuch teilt die Arbeit in Fundament, Holzgerüst sowie Wände und Dach. Jede Phase braucht allein vier Spielsekunden. Mitarbeit verdoppelt das Bautempo. Die Reichweite von 3,8 Metern entspricht dem persönlichen Sammeln. Die Hände müssen frei sein. Während einer laufenden Sammelaktion oder der Erholungszeit eines Schlags ist keine Mithilfe möglich.

Die Simulation prüft Mitarbeit in jedem Schritt. Die Eingabe wird beim Laden nicht fortgesetzt. Die Baustelle speichert Lieferstatus, Fortschritt und Arbeitskraft. Die bestehenden Datensätze für Inventar und Personen enthalten Reservierung und Ladung. Beim Laden werden diese Angaben gegeneinander geprüft. Ältere Spielstände ohne Bauversion behandeln vorhandene Hütten als fertig.

Die Übergabe an eine Altsiedlung schließt laufende Transportaufträge wie bisher ab. Material auf dem Transportweg geht zurück in den örtlichen Bestand. Angeliefertes Material und geleistete Arbeit bleiben im Zonenschnappschuss. Eine unfertige Hütte zählt im vereinfachten Betrieb nicht zum Wohnraum.

[Prüfbericht](../test-reports/PC-10.md)
