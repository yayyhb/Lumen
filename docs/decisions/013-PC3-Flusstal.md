# 013 · Menschen im Flusstal

30.12.2026 · Ergänzung zu [012](012-PC2-Flusstal.md). Der Auftraggeber hat PC-2 abgenommen und PC-3 freigegeben.

## Festgelegter Umfang

| Entscheidung | Regel |
|---|---|
| D16 | Ein lokales Profil mit Name und Sprache. Eine eigene Figur je Partie. Fähigkeiten folgen später. |
| D17 | Im eigenen Dorf eine erwachsene Person ansprechen. Zugewanderte anderer Herkunft sind wählbar. Auf eine gemeinsame Lieferung und eine Bauaufgabe folgt die Möglichkeit, bei beiderseitigem Einverständnis zu heiraten. |
| D18 | Ein mitteleuropäisches Flusstal mit belegten jungsteinzeitlichen Nachbarkulturen. |

## Ortswahl und Belege

Für den Versuch liegt das erfundene Tal im Schweizer Mittelland um 3800 v. Chr. Das Historische Lexikon der Schweiz beschreibt das [zentralschweizerische Cortaillod](https://hls-dhs-dss.ch/de/articles/007344/2025-10-21/) und Befunde aus Zürich. Der Artikel zur [Pfyner Kultur](https://hls-dhs-dss.ch/de/articles/012498/2026-05-26/) beschreibt die Ausbreitung der Keramikformen von Nordosten bis zum Zürichsee und regionale Überschneidungen. Beide Artikel stammen von Werner E. Stöckli und Regine Stapfer.

Die Bezeichnungen beziehen sich auf archäologische Fundgruppen. Aus Keramik lässt sich keine politische oder ethnische Identität der Spielfiguren ableiten. Das konkrete Tal, die Zuwanderung einzelner Personen, Namen, Kleidung, Eheaufgaben und Konflikte sind Fiktion. Der Spielversuch trifft keine Aussage über damaliges Eherecht oder Kriege. Auch der aus PC-2 übernommene Technologiebaum ist ein Spielmodell.

[RiverScenario](../../Assets/Lumen/Simulation/RiverPeople.cs) lässt für beide Seiten dieselben beiden Kennungen zu. Alle vier Paarungen sind möglich. Eine andere Region, Zeitstellung oder unbekannte Kultur wird abgewiesen. Die jeweilige Fraktion besitzt ihre Gebäude, Waren, Forschung und Personen. Herkunft beeinflusst weder KI-Profil noch Aussehen oder Heiratsfähigkeit.

## Umsetzung im Versuch

- Der [3D-Editor](../../Assets/Lumen/Front/CreatorHud.cs) nutzt die vorhandene Kamera vor dem Start. Körpermaße verändern weder Kampfwerte noch Reichweite. Ein Teil der Erscheinung ist an der Hand und am Ärmel im Spiel sichtbar.
- Lokales Profil, Figurenname, Version der Darstellung, Partie, Versuch, Herkunft und Beziehungsstand sind im PC-3-Spielstand verbunden. Im Prototyp gibt es eine aktive Partie. Eine abgeschlossene Partie lässt sich durch eine neue ersetzen. Der Tod ohne Erben erhält den Entwurf der Figur und beginnt die Zone mit neuem Versuchsindex und ohne Beziehung erneut.
- Personen im Dorf nutzen die stabilen IDs der tatsächlichen Bewohner. Ihre fiktiven Namen, ihr Erwachsenenalter und ihre Herkunft ergeben sich aus der beständigen Reihenfolge der Bewohner im Versuch. Von den ersten drei kommen zwei aus der eigenen und eine Person aus der jeweils anderen Kultur. Der Zuzug bringt keine zusätzlichen Arbeitskräfte.
- Über F eine Person auswählen und in Gesprächsreichweite gehen. Eine Einheit Holz aus einem eigenen Lager holen oder selbst sammeln. Bei Übergabe zählt das Holz einmal als verbraucht. Die andere Person übernimmt die Vorbereitung der Sitzfläche. Mit einem freien Stein wird die Bank am Lager errichtet. Die Vorbereitung ist ein Dialogschritt ohne eigene Werkstattsimulation.
- Auf die Frage nach der Ehe äußert die andere Person nach beiden Aufgaben ihre Zustimmung. Der Spieler kann zustimmen, später antworten oder ablehnen. Die Antwort der anderen Person ist im Versuch fest vorgegeben. Bei Ablehnung bleiben verbrauchte Materialien verbucht und eine fertige Bank stehen. Bei einem neuen Vorhaben lässt sie sich erneuern.
- [FrontSave](../../Assets/Lumen/Persistence/FrontSave.cs) schreibt zwei eigene Generationen mit Schema 2, Inhaltskennung und Prüfsumme. Die PC-2-Dateien bleiben getrennt. Es gibt keine Übernahme bestehender Spielstände in das neue Szenario.

Kinder, Erbfolge, weitere Regionen, Fähigkeiten und eine historische Kampagnenmigration sind nicht Teil dieses Schritts. [Prüfbericht](../test-reports/PC-3.md)
