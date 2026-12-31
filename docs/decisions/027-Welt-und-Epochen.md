# 027 · LUMEN nach PC-14 · Welt, Grenzen und Epochen

31.12.2026 · Planung auf dem Windows-Zweig `pcversion` · [PC-15 bis PC-25 mit Abnahmekriterien](../Backlog.md#anschließende-etappen) · [Spielregeln](../../LUMEN_Game_Design_Document.md) · [Technik](../../LUMEN_Technik_und_Entwicklungsplan.md)

**Leseschlüssel** · FEST bezeichnet Entscheidungen des Auftraggebers für das Spielziel. ENTWURF bezeichnet vorgeschlagene Etappen, Beispiele und Prüfwerte. OFFEN kennzeichnet Entscheidungen vor der jeweiligen Umsetzung. PC-15 ist abgenommen. PC-16 ist abgenommen. PC-17 ist abgenommen. PC-18 ist freigegeben. Der [Prüfbericht](../test-reports/PC-15.md) beschreibt den tatsächlichen Umfang. Eine Planentscheidung startet keinen Meilenstein.

## Die erste Reise als Maßstab

**ENTWURF** · Du stehst vor deiner Hütte. Am Lager trägt eine Bewohnerin einen Korb vom Ufer zum Lager. Zwischen den Weiden erkennst du einen ausgetretenen Pfad und dahinter eure letzten Grenzsteine. Bei einer neuen Partie liegt dort vielleicht ein Hang. Du musst einen anderen Zugang zum Fischgrund finden. Ein Pionier erschließt den Uferstreifen. Nach dem Fang weist dir der Kompass den Weg zurück. Später kehrst du als Erbe wieder und erkennst das Dorf an seinem Flusslauf, den Häusern und der angelegten Straße.

Damit lässt sich der Ausbau an einer zusammenhängenden Spielsituation beurteilen. Jede Etappe erweitert einen Teil davon.

## Was für die Welt entschieden ist

- **FEST · Kampagne** · Historische Regionen und Geschichte bleiben vorgegeben. Die erste Route führt weiterhin vom mitteleuropäischen Flusstal ins Hochland und danach ins Niltal. Gelände, Gewässer, Siedlungsorte und Rohstoffe werden je Partie neu erzeugt. Regionale Kultur- und Zeitfenster gelten weiterhin für alle Fraktionen. Eine neue Karte ändert keine historischen Zuordnungen.
- **FEST · Reisen** · Eine geografisch zusammenhängende Welt mit einzeln geladenen Regionen. Alte Orte sind freiwillig erreichbar. Frühere Siedlungen liefern weiterhin nur reale Überschüsse. Die Dynastie und ihr Stammbaum bleiben über den Aufbruch hinaus erhalten.
- **FEST · Maßstab und Neustart** · Die erste generierte Region misst ungefähr 600 Meter von Rand zu Rand. Eine direkte, freie Strecke dauert zu Fuß etwa zwei Minuten. Eine neue Kampagne erhält eine neue Welt. Bei einer Niederlage oder beim Tod ohne Erben bleibt das Gelände der aktuellen Region gleich. Den Kartenwert kann man mit Freunden teilen. Beide Seiten erhalten unabhängig verteilte Startplätze, Infrastruktur und Rohstoffe. Bei einem neuen Versuch ändern sich diese Positionen. Gelände und Gewässer bleiben erhalten.
- **FEST · Detailpriorität** · Der stilisierte 3D-Stil bleibt. Wälder, Flussufer, Höhen, Böden und Tiere werden ebenso detailliert wie Fassaden, Materialien, Kleidung, Gesichter, Licht und Bewegungen. Gebäude sind nicht begehbar. Die Führungsperson erlebt Arbeit und Warenübergaben von außen aus der Ego-Perspektive.
- **FEST · Grenze** · Das Hauptlager beansprucht das Startgebiet. Eine Erweiterung schließt an vorhandenes Gebiet an. Berge und breite Flüsse begrenzen die Ausbreitung bis zu einem nutzbaren Übergang. Nur Pioniere und Militärtürme verschieben die Grenzlinie. Zivilposten unterstützen die Pioniere und beanspruchen selbst kein Land.
- **FEST · Pioniere** · Vor Ort die Richtung markieren, selbst mitarbeiten oder Pioniere losschicken. Sie setzen in angrenzendem neutralem Land Stein für Stein bis zum Ziel oder zum Hindernis. Kleine Grenzsteine zeigen Fraktionsfarbe und eigenes Wappen. Beim Bauen oder auf Tastendruck wird der Verlauf zusätzlich hervorgehoben.
- **FEST · Eroberung** · Anführer und Soldaten können jedes Gebäude einzeln einnehmen. Die Dauer hängt vom Gebäudetyp ab. Bei Gegenwehr ruht der Fortschritt. Nach der Einnahme wechseln Gebäude und Grundfläche gemeinsam den Besitzer. Die übrige Grenze bleibt bestehen.
- **FEST · Zonensieg** · Ein Gegner ohne aktive Kämpfer, Hauptlager und Militärgebäude ist militärisch besiegt. Seine übrigen Gebäude müssen weiterhin einzeln eingenommen werden. Der Zonensieg setzt voraus, dass alle Gegner militärisch besiegt und sämtliche gegnerischen Gebäude übernommen sind.
- **FEST · Epochen** · Nach dem Niltal stehen mehrere historisch plausible Reiseziele zur Wahl. Auf die Bronzezeit folgen Eisenzeit, Antike und Mittelalter als drei eigenständige Epochen. Die Regionen dieser Auswahl und ihre Voraussetzungen sind noch zu bestimmen.

## Was PC-14 mitbringt

| Ausgangspunkt | Konsequenz für die Planung |
|---|---|
| Das Solo-Flusstal hat 25 × 33 Zellen im Abstand von drei Metern, zwölf Sektoren und drei Brücken. [RiverMap.cs](../../Assets/Lumen/Simulation/RiverMap.cs) bestimmt sogar die Nahrungssorte über die Lage der Zelle. | Vor neuen Karten müssen Gelände, Übergänge, zulässige Bauplätze, Quellen und Startorte eigenständige Kartendaten werden. Ein neuer Zufallswert allein verschiebt weder Fluss noch Fischgrund. |
| [PC-12](024-PC12-Aussenposten.md) reserviert einen ganzen Sektor. [D03](005-Combat-Territory.md) überträgt ihn mit allen Gebäuden. | Ein Grenzstein markiert die Besitzlinie. Ob ein Haus funktioniert oder ein Baum gefällt werden darf, entscheidet überall dieselbe Besitzprüfung. Die Einzelübernahme ersetzt für neue Regionen die gemeinsame Übernahme nach D03a. Alte Karten behalten die Sektorregeln. |
| [PC-14](026-PC14-Nahrung.md) führt drei Lebensmittel unter einer Lagergrenze. Das [Niltal](016-M6-Niltal-PC.md) ergänzt Kupfer und Zinn. Kosten und Spielstände setzen an mehreren Stellen feste Warenlisten voraus. | Vor weiteren Epochen erhalten Waren und Rezepte dauerhafte Kennungen. Lager, KI, Träger, Handel, Bau und Spielstände müssen dieselbe Ware verstehen. |
| Hochland, Niltal und Koop haben eigene Karten und Funktionsstände. | Eine spielbare Neuerung im Flusstal belegt die anderen Regionen und den Koop erst nach eigenen Tests. |

## Wie eine Region entsteht und bestehen bleibt

**ENTWURF für die Umsetzung**

1. Die Kampagne wählt das passende Regionsprofil. Es legt etwa für das Flusstal fest, dass ein überquerbarer Fluss, erreichbare Ufer, bebaubare Flächen und Übergänge zu den Nachbarregionen vorhanden sind. Die konkrete Lage entsteht erst mit der Partie.
2. Zuerst werden Höhen, Gewässer, passierbare Hänge, Übergänge und Böden bestimmt. Danach folgen Startplätze mit Hauptlager, zwei Hütten, drei Erwachsenen und erreichbaren Übergabestellen vor den Gebäuden. Erst dann kommen Rohstoffe, Bauflächen und die Vegetation dazu. Eine Kollision im Wald darf keinen vorher geprüften Weg schließen.
3. Der Starttest spielt die ersten Schritte in wirtschaftlicher Reihenfolge durch. Holz, Stein und Beeren müssen schon vor der ersten Erweiterung nutzbar sein. Ein Übergang kann keine Ware voraussetzen, die nur jenseits desselben Übergangs erreichbar ist. Die Prüfung umfasst die Rückwege beladener Träger und einen erreichbaren Einnahmepunkt vor jedem gegnerischen Gebäude. Diese Prüfung gilt auch bei späterer Platzierung. Sonst könnte eine unerreichbare letzte Hütte den Zonensieg verhindern.
4. Eine unspielbare Karte wird vor dem Start verworfen. Wiederholungen sind begrenzt. Als letzter Ausweg dient eine geprüfte regionale Ersatzkarte. Der Test hält Ausgangswert, Versuch, Ablehnungsgrund und verwendete Karte fest.
5. Die Partie speichert den Zustand der erzeugten Region mit Version, Besitz, Befestigungen, Wegen, Vorkommen, Baustellen, Familien und offenen Lieferungen. Beim Wechsel wird die bisherige Region in das bestehende Hintergrundmodell überführt. Eine Region läuft stets genau einmal. Beim Wiederbesuch gelten zwischenzeitlich verbuchte Veränderungen.
6. Form, Lage und Material sichtbarer Objekte folgen dem gespeicherten Zustand. Eine andere Grafikstufe darf weder den Laufweg noch die Erträge, Grenzen oder KI-Sicht verändern. Wo ein Gebäude, ein Baum oder ein Fels ein Hindernis ist, gilt dieselbe Regel für Spieler, Bewohner und Truppen.
7. Ein geteilter Kartenwert erzeugt bei identischer Karten- und Inhaltsversion dieselbe Ausgangskarte. Er enthält weder den Spielstand noch Profilinformationen. Die Tests vergleichen Gelände, Übergänge, Quellen und Startorte. Ein Neustart verwendet das gespeicherte Gelände. Veränderungen an Siedlungen und Vorräten richten sich nach den Regeln für den jeweiligen Neustart.

## Detail aus der Nähe und in der Ferne

**ENTWURF für PC-15** · Ein begrenzter Weg im bestehenden Flusstal dient als Vergleichsstrecke. Den Wald, das Ufer und ein Stück Dorf auf dieser Strecke zuerst ausarbeiten. Dieselben Bauteile werden später in verschiedenen Kombinationen vom Generator platziert. So lässt sich früh beurteilen, ob die Umgebung aus Augenhöhe überzeugend wirkt.

| Ort | Was man sieht und hört | Was man ausprobieren kann |
|---|---|---|
| Wald und Hang | Unterholz, einzelne Baumarten, Wurzeln, Steine, unterschiedliche Bodenfarben und Schritte | Zwischen Stämmen einen eigenen Pfad austreten. Ein Bewohner findet mit Ladung zurück. Ein gefällter Baum hinterlässt am richtigen Ort eine Spur. |
| Ufer | Übergang von trockenem Boden über feuchten Schlamm zu Kies, Schilf, flaches Wasser und Fischschwarm | Ohne eingeblendete Karte einen zugänglichen Fangplatz erkennen. Die Speerbewegung passt zur Wasserhöhe. Ein Auftrag bleibt trotz Tierbewegung zuverlässig. |
| Dorf | Holzverbindungen, geflochtene Wände, Licht unter dem Vordach, Gesichter, Kleidung und Werkstattgeräusche | Die Lieferung am Lagerplatz verfolgen. Hände, Werkzeug und Werkstück treffen sich vor dem Gebäude. Alle Aktionen sind von außen erreichbar. |
| Distanz | Erkennbare Dächer, Baumgruppen und markante Geländelinien | Vom Ufer ins Dorf zurückfinden, auch wenn Kleinteile ausgeblendet sind. Keine verschwindenden Grenzmarken im relevanten Sichtbereich. |

**Übertrag auf die übrige Welt** · Für jede Region ein eigenes Set aus Gelände, Vegetation, Architektur, Kleidung, Arbeitsgeräuschen und Orientierungspunkten planen. Für jede Epoche mindestens eine erkennbare Änderung an Wohnraum, Produktion, Werkzeugen und Transport testen. Der Rückbesuch soll Unterschiede zwischen einer alten und einer modernisierten Siedlung zeigen.

**Geplanter Ablauf der ersten Abnahme** · Zuerst eine Passage bei identischer Blickrichtung vor und nach dem Ausbau vergleichen. Dann in einer durchgehenden Runde selbst fischen, die Ladung vor dem Lager abgeben und eine zweite Lieferung durch einen Bewohner verfolgen. Aus der Ferne sollen Dachform und Wegführung genügen, aus der Nähe müssen Werkzeug, Handgriff, Ladung und Ablage klar zusammenpassen. Zum Schluss denselben Weg mit niedrigerer Detailstufe wiederholen.

## Grenzen aus der Sicht des Anführers

**ENTWURF für die ersten Tests**

| Situation | Sichtbares Ergebnis, das wir prüfen |
|---|---|
| Du verlässt das Dorf und folgst der Grenze. | Die Steine folgen dem Gelände, sind aus beiden Richtungen erkennbar und lassen Wege und Eingänge frei. Ihre Stellung und ein eingeprägtes Zeichen machen die eigene Seite auch ohne Farberkennung verständlich. |
| Du willst am neutralen Ufer fischen. | Die Vorschau benennt den fehlenden Besitz und zeigt eine erreichbare Möglichkeit zur Erweiterung. Unentdeckte fremde Posten bleiben verborgen. |
| Ein Pionier trifft auf den Pionier einer anderen Fraktion. | Derselbe Landstreifen wird nur einmal vergeben. Beide Seiten erkennen das Ergebnis. Ein verlorener Auftrag gibt ungenutzte Reservierungen frei. Der Pionier bleibt als Zivilist geschützt. |
| Ein Zivilposten wird fertig. | Der Grenzverlauf bleibt gleich. Beim anschließenden Pionierauftrag ist jeder neu erschlossene Abschnitt erkennbar. |
| Ein Außenposten befindet sich im Bau. | Markierungen der Baustelle sind von der gültigen Grenze unterscheidbar. Die Baustelle gewährt bis zur Fertigstellung keine Abbaurechte. Ein Pionier kann keine fremde Baustelle überschreiben. |
| Ein Soldat beginnt die Einnahme einer Hütte. | Bei Gegenwehr bleibt der erreichte Fortschritt stehen. Nach Ende der Gegenwehr geht die Einnahme ab diesem Stand weiter. Die Spielzeit und die Arbeit im Dorf laufen durch. |
| Eine Hütte neben einer Werkstatt wird eingenommen. | Nur die Hütte und ihre Grundfläche wechseln den Besitzer. Werkstatt, Weg und benachbarte Vorkommen behalten ihre Zugehörigkeit. Übernommene Gebäude bleiben intakt. Der Sieger stellt eigene Arbeitskräfte und noch fehlende Materialien. |
| Der letzte Gegner ist militärisch besiegt, zwei Hütten stehen noch. | Nach der ersten Einnahme läuft die Zone weiter. Nach der zweiten wird der Zonensieg genau einmal verbucht. Laden zwischen beiden Einnahmen ergibt dasselbe Ergebnis. |
| Beim militärischen Sieg gibt es keine gegnerischen Gebäude mehr. | Alle Bedingungen sind bereits erfüllt. Die Zone wartet auf keinen zusätzlichen Einnahmebefehl. |
| Du kehrst nach mehreren Epochen zurück. | Gebäude und Grenzverlauf stimmen mit dem gespeicherten Gebiet überein. Aussehen und Material der Markierungen dürfen sich bei einer Modernisierung ändern. |

**Abgrenzung zu D03** · Die bisherigen Sektoren bleiben für bestehende Partien gültig. Für neue Regionen ersetzen die Entscheidungen 17 bis 20 den automatischen Sektorwechsel und ergänzen die Siegbedingung. Die bisherige Regel für die eigene militärische Niederlage gilt weiter. Bei mehreren Gegnern darf das Ausscheiden einer einzelnen Seite keinen vorzeitigen Zonensieg auslösen. Die Erkundung bleibt wirksam. Die Anzeige darf keine unbekannten Gebäude aufdecken.

## Wirtschaft und weitere Epochen

### Profil, Erfahrung und Wissenschaft

**FEST · Persönliche Arbeit** · Jede Führungsperson sammelt eigene Erfahrung ausschließlich durch erfolgreich selbst geleistete Arbeit. Befehle, delegierte Arbeit, automatische Herstellung, Transport durch Expanders und sonstige Ereignisse geben keine Erfahrung. Eine sichtbare Erfahrungsleiste zeigt den Fortschritt zum nächsten Level. Jeder Aufstieg bringt genau einen Wissenschaftspunkt.

**FEST · Wissen des Volkes** · Sind die Voraussetzungen erfüllt, schaltet ein ausgegebener Wissenschaftspunkt die gewählte Technologie sofort frei. Es gibt keine anschließende Forschungszeit. Die Technologie kann neue Produktionsketten eröffnen. Bei Nachfolge behält das Volk seine erforschten Technologien. Der Erbe sammelt eigene Erfahrung.

**FEST · Neuer Versuch** · Nach dem Scheitern einer Zone gilt wieder der Stand beim Zoneneintritt. Dazu gehören die Erfahrung und das Level der damaligen Führungsperson, verfügbare Wissenschaftspunkte und erforschte Technologien. Ein regulärer Erbfall innerhalb einer laufenden Partie löst diese Rücksetzung nicht aus.

**ENTWURF für PC-20a** · Die Leiste zeigt Level und Erfahrung bis zum nächsten Aufstieg. Freie Punkte stehen daneben. Im Wissenschaftsfenster sieht man Voraussetzung, Kosten, Wirkung und die dadurch verfügbare Produktionskette. Das Spiel läuft während der Auswahl weiter.

| Ereignis | Geplanter Nachweis |
|---|---|
| Die Führungsperson mahlt an der Windmühle selbst Getreide. | Ein erfolgreich abgeschlossener Arbeitsgang zählt einmal. Abbruch vor dem Erfolg, erneute Anzeige und erneutes Laden desselben Ergebnisses geben keine Erfahrung. |
| Expanders liefern Getreide und holen das Mehl ab. | Beide Transporte bleiben ohne Erfahrung. Auch ein ausdrücklich beauftragter Mahlvorgang durch einen Bewohner bringt der Führungsperson keine Erfahrung. |
| Ein Erfolg überschreitet eine oder mehrere Levelgrenzen. | Jede erreichte Stufe vergibt genau einen Punkt. Überschüssige Erfahrung bleibt erhalten. Speichern und Laden verändern die Bilanz nicht. |
| Ein Spieler gibt einen Punkt aus. | Bei erfüllten Voraussetzungen wird die Technologie im selben Simulationsschritt nutzbar. Fehlende Voraussetzungen, fehlende Punkte oder ein schon freigeschaltetes Ziel verhindern die Buchung. |
| Eine Führungsperson stirbt mit Erben. | Der Erbe behält die Technologie des Volkes und startet mit eigenem Erfahrungsstand. Die Erfahrung des Vorgängers wird nicht addiert. |
| Bei Eintritt sind zwei Punkte frei. Im Versuch kommt einer dazu und zwei werden ausgegeben. | Im Beispiel bleiben vor dem Scheitern ein Punkt und zwei neue Technologien. Nach dem Neustart sind genau die ursprünglichen zwei Punkte frei. Nur der beim Eintritt schon bekannte Forschungsstand bleibt erhalten. |
| Ein Spieler delegiert sämtliche Arbeiten. | Die Wirtschaft läuft weiter, die Erfahrungsleiste bleibt stehen. Der Entwurf für das Wissenschaftsfenster zeigt, welche selbst ausführbare Arbeit auch ohne die nächste Technologie möglich ist. |
| Ein Spieler priorisiert einen anderen Forschungszweig. | Auf jedem zugelassenen Weg bleiben Pflichttechnologien erreichbar. Eine Technologie darf kein Produkt voraussetzen, das ausschließlich sie selbst freischaltet. Persönliche Arbeit muss auch nach dem militärischen Sieg und nach der Nachfolge möglich sein. |
| Eine Partie läuft im Koop. | Der Host prüft Erfolge und Ausgaben pro Spieler. Ein Wiederbeitritt darf kein zweites Mal Punkte auszahlen. Auch die KI braucht einen erreichbaren Forschungsweg unter denselben Regeln. |

Die bisherige [Forschung](../../Assets/Lumen/Progression/ResearchGraph.cs) verwendet Forschungszeit und Zeitgutschriften. Für PC-20a entfällt die Wartezeit. Praktische Entdeckungen können als Voraussetzungen in Betracht kommen. Die genaue Zuordnung ist offen. Sie verleihen keine zusätzlichen Erfahrungspunkte. Der Wissenschaftsbaum braucht für jede Schlüsseltechnologie einen erreichbaren Weg über eigene Arbeit.

### Vom Feld zum Brot

**FEST · Bauernhof und Felder** · Der Bauernhof ist ab Beginn der Bronzezeit im Niltal verfügbar. Der Spieler baut einen Bauernhof. Die Bewohner legen automatisch auf geeignetem Boden in seiner Umgebung Felder an. Für die erste Aussaat und spätere Nachsaat reichen Boden und Arbeit. Saatgut als eigene Ware ist für einen späteren Ausbau vorgesehen.

**FEST · Getreidebrei** · In der Bronzezeit im Niltal ergeben 1 Getreide und 1 Wasser am Feuer genau 1 Portion Brei. Die Feuerstelle benötigt vorerst kein zusätzliches Holz. Die Verarbeitung funktioniert ohne Mehl und Windmühle.

**FEST · Wasser im Niltal** · Expanders können Wasser am Ufer oder am Brunnen schöpfen. Für die Lieferung zur Feuerstelle wählen sie die besser erreichbare Quelle.

**ENTWURF · Wegwahl** · Für beide Quellen die begehbare Strecke vom Standort des Expanders zur Entnahme und weiter zur Feuerstelle vergleichen. Eine gesperrte Stelle scheidet aus. Ein Ufer auf der anderen Flussseite kann nahe aussehen, obwohl der Weg über die Brücke länger ist. Bei gleichem Aufwand entscheidet die stabile Kennung der Quelle. Ist keine Quelle erreichbar, wartet der Kochauftrag. Bereits geliefertes Getreide bleibt erhalten.

**FEST · Brotkette im Mittelalter** · Erst im Mittelalter wird die vollständige Brotkette mit Windmühle verfügbar. Die Windmühle macht aus einer Einheit Getreide eine Einheit Mehl. Pro Backvorgang schöpft ein Expander eine Einheit Wasser am Brunnen und bringt sie zur Bäckerei. Hinzu kommt eine Einheit Holz aus dem normalen Holzbestand. Die Expanders transportieren alle Waren automatisch. Persönliche Mitarbeit bleibt möglich.

**Ein Backvorgang verbraucht 1 Mehl, 1 Wasser und 1 Holz und ergibt genau 1 Brot.** Das Getreide wurde bereits beim Mahlen verbraucht. Brot wird zusätzlich für bestimmte höherwertige Rezepte oder Aufgaben benötigt. Welche das sind, wird vor ihrer Umsetzung festgelegt.

```text
Bauernhof und Felder → 1 Getreide → Windmühle → 1 Mehl   ┐
Brunnen → Expander schöpft und liefert        → 1 Wasser ├→ Bäckerei → 1 Brot → Lager
Holzbestand → Expander liefert                → 1 Holz   ┘
```

**ENTWURF für die sichtbaren Arbeitsschritte**

| Ort | Was der Spieler sieht | Was die Simulation prüft |
|---|---|---|
| Bauernhof | Bewohner bearbeiten den Boden in der Nähe des Hofs. Die Felder zeigen Aussaat, Wachstum und Ernte. | Der Hof findet freie, geeignete und erreichbare Flächen im eigenen Gebiet. Zwei Höfe belegen dieselbe Fläche höchstens einmal. Fehlt Platz, zeigt der Hof den Grund an. |
| Ufer oder Brunnen im Niltal | Ein Expander schöpft Wasser und bringt es zur Feuerstelle. | Bei nahem, aber abgeschnittenem Ufer den Brunnen nutzen. Bei kürzerem Uferweg das Ufer wählen. Ohne erreichbare Quelle kein Wasser buchen. |
| Feuerstelle | Bewohner kochen aus Getreide und Wasser eine Portion Brei. | Erst bei vollständiger Lieferung je eine Einheit Getreide und Wasser verbrauchen. Auch mit leerem Holzlager gelingt der Kochvorgang. Keine Zutat doppelt verwenden. |
| Windmühle | Ein Expander bringt Getreide. Das Mahlwerk läuft während der Verarbeitung. Mehl steht am Übergabeplatz bereit. | Ein Mahlvorgang verbucht genau eine Einheit Getreide und erzeugt eine Einheit Mehl. Der Transport zur Bäckerei reserviert diese Ladung einmal. |
| Brunnen für die Bäckerei | Ein Expander schöpft Wasser und bringt es zur Bäckerei. | Je Backvorgang kommt genau eine Einheit Wasser an. Eine zweite Abholung für denselben Bedarf wird abgewiesen. |
| Holzlager | Ein Expander liefert Holz an die Bäckerei. | Das Holz stammt aus demselben Bestand wie das Bauholz. Eine für eine Hütte reservierte Einheit ist für den Ofen gesperrt. |
| Bäckerei | Der Bäcker arbeitet am Ofen. Ein Brot liegt zur Abholung bereit. | Der Auftrag verbraucht die drei gelieferten Zutaten genau einmal. Erst die Abgabe im Lager erhöht den verfügbaren Brotvorrat. |

**Abnahmevorschlag** · In der Steinzeit bleibt der Bauernhof gesperrt. Ab Beginn der Bronzezeit im Niltal sind Bauernhof, Getreideanbau und Brei zu prüfen. Die vollständige Brotkette bleibt gesperrt. Nach dem Bau des Hofs zwei Ernten ohne manuelle Feldplatzierung und ohne Saatgutbestand beobachten. Den Ablauf mit blockiertem Ackerland, einer belegten Windmühle, ausbleibendem Wasser und vollem Lager wiederholen. Während der Mehllieferung speichern und laden. Der Transport muss genau einmal ankommen. Nach Behebung eines Engpasses läuft die Kette selbstständig weiter. Im Mittelalter zwei vollständige Durchgänge prüfen. Zwei Getreide, zwei Wasserlieferungen und zwei Holz ergeben über zwei Mehl genau zwei Brote. Fehlt vor dem zweiten Durchgang ein Holz, bleibt es bei einem Brot, bis Holz geliefert wird.

### Getrennte Lebensmittel und Sättigung

**FEST · Entscheidung 42** · Beeren, Fisch, Fleisch, Getreidebrei und Brot werden je Sorte separat gelagert. Wie lange eine Portion satt macht, richtet sich nach dem Aufwand für Beschaffung und Verarbeitung. Der Mengenbestand zählt weiterhin die tatsächlich vorhandenen Portionen. Bereits reservierte Mengen bleiben geschützt.

**ENTWURF für die Anzeige** · Je Sorte gelagerte, freie, reservierte und eingehende Portionen sowie die Sättigung einer Portion anzeigen. Ein Laib bleibt beim Transport ein Laib. Der Wechsel zwischen Lagern erzeugt keine weiteren Portionen.

**Bisheriger Stand** · PC-14 führt drei Sorten mit einer gemeinsamen Kapazität. Für den späteren Brotausbau sahen die Entscheidungen 32 und 39 bisher einen gemeinsamen Lagerrahmen, ein Brot je Nahrungseinheit und Vorrang für freies Brot vor. Die Aufteilung der Fächer und die Verrechnung bei einmaligen Kosten bleiben offen. Die persönlichen Werte gelten für jede Figur.

**Prüfbeispiel** · Zwei Brote liegen im Lager. Eines ist für eine Aufgabe gebunden. Solange die Reservierung gilt, ist nur ein Brot frei. Speichern und Laden sowie ein zweiter Auftrag dürfen das gebundene Brot nicht freigeben. Ein Rezept, das ausdrücklich ein Brot erfordert, kann nicht mit anderen Speisen erfüllt werden.

### PC-20d · Bedürfnisse, Umgebung und Gesundheit

**FEST · Werte jeder Figur** · Sättigung, Durst, Wärme und Zufriedenheit reichen von 0 bis 100 %. Dies gilt für die Führungsperson, Familienmitglieder, Kinder, Bewohner und Soldaten. Hohe Sättigung und Wärme sind gut. Durst steigt bei Wassermangel. 0 % Durst bedeutet vollständig versorgt, 100 % maximal durstig. Die Umgebungsästhetik fließt als vierter Einfluss in die Zufriedenheit ein.

**FEST · Berechnung der Zufriedenheit** · Alle Eingaben werden auf einer Skala von 0 bis 100 ausgewertet.

```text
Zufriedenheit = 0,20 × Sättigung
              + 0,20 × (100 − Durst)
              + 0,30 × Wärme
              + 0,30 × Umgebungsästhetik
```

| Einfluss | Beispielwert | Beitrag zur Zufriedenheit |
|---|---:|---:|
| Sättigung | 90 % | 18 Prozentpunkte |
| Durst | 40 % | 12 Prozentpunkte |
| Wärme | 30 % | 9 Prozentpunkte |
| Umgebungsästhetik | 80 % | 24 Prozentpunkte |
| **Zufriedenheit** | | **63 %** |

**FEST · Verhalten** · Bewohner suchen bei Bedarf selbstständig Nahrung, Wasser oder Wärme. Bei akutem Mangel hat die Versorgung Vorrang vor der Arbeit. Sonst bleibt der Arbeitsvorrang von PC-8 bestehen. Die Führungsperson erhält Warnungen und bleibt unter Spielersteuerung. Ein akuter Einzelmangel zählt auch bei hoher Gesamtzufriedenheit. Selbst bei maximalem Durst können die drei anderen Einflüsse zusammen 80 % Zufriedenheit ergeben.

**FEST · Soldaten** · Auch sie haben die persönlichen Werte. Für den erhöhten Verbrauch gilt der Faktor 1,33. Sättigung sinkt und Durst steigt jeweils 33 % schneller. Wenn eine normale Figur im selben Zeitraum zehn Prozentpunkte Sättigung verliert, verliert ein Soldat unter dieser Belastung 13,3 Prozentpunkte. Wärme, Zufriedenheit und Gesundheit erhalten keinen eigenen Verbrauchsmultiplikator.

**FEST · Lebensbalken** · Alle Lebewesen erhalten einen Lebensbalken, einschließlich der Führungsperson, Kinder, Bewohner, Soldaten und Tiere. Der Lebensbalken erscheint beim Mouseover oder bei Auswahl per Mausklick. Das gilt auch für die Führungsperson. Wird ein sichtbarer verbündeter Soldat getroffen, erscheint sein Lebensbalken automatisch. Für alle anderen Lebewesen bleibt es bei Mouseover oder Auswahl per Mausklick. Gesundheit und Zufriedenheit sind getrennte Werte. Ein Lebensbalken gibt kein Angriffsrecht. Zivilisten bleiben geschützt und die Sammelaufträge von PC-14 an Jagd- und Fangplätzen bleiben zuverlässig.

**ENTWURF für die Anzeige** · In der Ego-Ansicht gilt das Fadenkreuz als Mauszeiger. Beim Wegsehen endet die Anzeige durch Mouseover. Eine Trefferanzeige bleibt als Entwurf drei Sekunden ab dem letzten sichtbaren Treffer aktiv. Bei Sichtverlust verschwindet sie sofort. Der Ablauf der Trefferanzeige hebt weder Auswahl noch Mouseover auf. Nach einem Klick bleibt er bis zur Abwahl oder bis zum Sichtverlust sichtbar. Für die eigene Führungsperson dient das Porträt im Profil als Ziel für Mouseover oder Klick. Die persönlichen Prozentwerte bleiben separat abrufbar. In den Details zur Zufriedenheit sind die vier Beiträge einschließlich der Umgebung sichtbar. Die Anzeige nennt konkrete Ursachen wie „Mira friert“. Durst ist eindeutig als steigender Mangel beschriftet. Symbole und Texte in DE und EN ergänzen die Farben. Verborgene Einheiten bleiben verborgen.

**Geplante Prüfungen**

| Fall | Erwartung |
|---|---|
| Zwei Bewohner stehen neben demselben Lager. | Beide behalten ihre Werte. Allein eine Lieferung macht niemanden satt. Nur der tatsächliche Verzehr verbraucht eine Portion. |
| Durst steigt von 40 auf 50 %, die anderen Beispielwerte bleiben gleich. | Die Zufriedenheit fällt von 63 auf 61 %. Steigt stattdessen die Ästhetik von 80 auf 90 %, steigt sie von 63 auf 66 %. |
| Eine Figur ist bei guten übrigen Werten akut durstig. | Sie sucht Wasser, selbst wenn gerade ein Auftrag läuft. Unterwegs befindliche Waren bleiben genau einmal nachweisbar. Die Simulation läuft weiter. |
| Eine Figur friert. | Sie sucht Wärme. Bei der Führungsperson erscheint eine Warnung. Keine automatische Kamerafahrt und keine erzwungene Bewegung. |
| Ein Tier wird anvisiert, dann wandert der Blick weiter. | Nur beim Anvisieren ist sein Lebensbalken sichtbar. Schaden allein löst keine Anzeige aus. |
| Ein sichtbarer verbündeter Soldat wird ohne Auswahl zweimal getroffen. | Sein Balken erscheint beim ersten Treffer. Der zweite erneuert die Anzeigedauer. Ein ausgewählter Soldat behält seinen Balken auch nach Ablauf der Dauer. |
| Ein verbündeter Soldat gerät außer Sicht. | Der Balken verschwindet sofort. Verdeckte Treffer lösen keine Anzeige aus. Ein getroffener Gegner erhält keine automatische Anzeige. |
| Ein Bewohner wird per Mausklick ausgewählt. | Der Balken erscheint und verschwindet bei Abwahl oder Sichtverlust. |
| Die Führung wechselt zum Erben. | Die persönlichen Werte folgen der neuen Führungsperson. Ihr Lebensbalken wird erst durch Mouseover oder Mausklick sichtbar. |
| Speichern, Laden und Wiederbeitritt | Bei unveränderter Umgebung ergeben sich identische Werte. Bildrate und Blickrichtung verändern weder Bedürfnisse noch Zufriedenheit. |

**OFFEN** · Auslöser des Mehrverbrauchs, Versorgung im Einsatz und Bewertung der Umgebung konkretisieren. Schwellen für akuten Mangel, Wiederaufnahme der Arbeit und etwaige Folgen für die Gesundheit eigens festlegen.

### Regeln für wachsende Warenlisten

**ENTWURF** · Jede neue Ware braucht eine erkennbare Herkunft, einen Träger oder ein Transportmittel, einen Lagerplatz und mindestens einen nachvollziehbaren Nutzen. Für jede Kette wird festgehalten, wie sie anläuft, was bei Engpässen möglich bleibt und wie die KI dieselben Voraussetzungen erfüllt. Die erste Version einer neuen Epoche sollte mindestens zwei spielbare Prioritäten bieten, etwa kürzere Transportwege oder bessere Werkzeuge.

- Bestehende Vorräte, Baustoffe und Waren unterwegs bleiben beim Wechsel genau einmal erhalten. Das Lager zeigt im Alltag die für die aktuelle Aufgabe relevanten Waren. Detailansichten erklären Herkunft, Verbrauch und den nächsten Engpass.
- Brot ergänzt die bisherige Nahrungsgruppe. Für weitere Speisen ist die Zuordnung jeweils zu entscheiden. Kupfer und Zinn im Niltal bleiben unbegrenzt förderbar. Das Gewinnen und Tragen erfordert weiterhin Arbeit.
- Eine neue Ware darf keinen unbemerkten Zwang zum Rückbesuch auslösen. Pflichtfortschritt bleibt auch bei ausbleibendem Überschuss alter Siedlungen erreichbar. Trainingskosten bleiben einmalig. Die bisherigen Versionen kennen keine laufende Heeresversorgung. Die persönliche Versorgung von Soldaten im geplanten Ausbau ist getrennt zu klären.
- Für jede neue historische Region werden Zeitfenster, Kontakte und Übergangstext separat belegt und in DE/EN geprüft. Die unten angeführten Waren und Rezepte sind Gestaltungsvorschläge für das Spiel. Sie treffen keine Aussage über reale Fundorte oder Datierungen.

### Mögliche Entwicklung über die Epochen

**ENTWURF** · Die Liste bietet eine Auswahl. Die Waren einer Zeile werden nicht automatisch gemeinsam zur Pflicht. Mit jeder Stufe soll auch eine bisher mühsame Aufgabe leichter werden.

| Spielabschnitt | Mögliche Waren und Verarbeitung | Neue Entscheidung aus der Ego-Perspektive |
|---|---|---|
| Späte Steinzeit | Lehm → Gefäße, Stamm → Bretter | Die erste Werkstatt am Lager oder näher am Abbauort bauen. Welche Strecke sollen Träger mit schweren Waren zurücklegen? |
| Bronzezeit | Getreide vom Bauernhof und Wasser vom Ufer oder Brunnen → Getreidebrei am Feuer. Als weitere Entwürfe Kupfer und Zinn → Bronze → Werkzeug, Ton → Ziegel, Pflanzenfasern → Gewebe | Ein Gussbetrieb und ein Bauauftrag brauchen dieselben Träger. Die Priorität im Dorf setzen oder eine Ladung selbst übernehmen. |
| Eisenzeit | Holz → Holzkohle, Erz und Holzkohle → Eisen → Werkzeug | Öfen nahe dem Wald oder beim Erz errichten. Auf bestehenden Wegen mehrere Ladungen mit einem Karren bewegen. |
| Antike | Bruchstein → bearbeiteter Stein, Fasern → Seile, Bretter und Seile → Schiffsteile | Eine längere Landverbindung ausbauen oder den Umschlag am Wasser einrichten. |
| Mittelalter | Windmühle und Bäckerei, außerdem als Entwurf Wolle → Garn → Tuch und Häute → Leder | Spezialisierte Betriebe entlang eines Dorfwegs verbinden, den Transport delegieren oder die Engpassware selbst liefern. |
| Frühe Neuzeit und Industrie | Glas und Papier, später Kohle, Stahl und Maschinenteile | Werkstätten bündeln, den Standort der Energieversorgung und die erste Bahnstrecke bestimmen. |
| Moderne und Informationszeitalter | Treibstoffe, Stromnetze, Elektronik und automatisierte Anlagen | Lieferketten überwachen, Netze erweitern und Ausfälle durch alternative Wege abfangen. |
| Raumfahrt und darüber hinaus | Treibstoff, Lebenserhaltung und Bauteile für Stationen | Die spätere Fracht selbst fliegen oder Routen anlegen. M7 bleibt zurückgestellt. |

Die Beispiele für Bronze als eigene Ware würden das heutige direkte Gussrezept erweitern. Bis zur Freigabe bleiben die bisherigen Rezepte erhalten. Ab der frühen Neuzeit ist die weitere Einteilung ein Ausblick.

## Offene Entscheidungen nach Etappe

Die Grundsatzfragen 1 bis 24, 29 bis 42 und 47 bis 50 sind in den Plan eingeflossen. PC-20c bereitet Feldanlage und Ernte vor. Im Spiel werden sie ab PC-21 mit Beginn der Bronzezeit im Niltal zugänglich. Die vollständige Brotkette folgt in PC-25 im Mittelalter.

| Vor | OFFEN | Warum das die Planung verändert |
|---|---|---|
| PC-15 · technische Ziele | Welche Auflösung und Bildrate sind auf dem Rechner mit RTX 3090 erwünscht? Welche niedrigere Qualitätsstufe soll der andere PC tragen? | Diese Ziele bestimmen, wie viel Wald und wie viele Bewohner gleichzeitig detailliert gezeigt werden können. |
| PC-15 · 25–28 | Wie wirken Tageslicht, Wetter, regionale Jahreszeiten und Tierleben? | Der bisherige Dorftag steuert Erholung und Kindheit. Änderungen am Licht dürfen diese Zeiten nur nach ausdrücklicher Entscheidung verändern. |
| PC-16 · entschieden | Unterschiedliche Starts mit zufälliger Infrastruktur und zufälligen Vorkommen. Diese Verteilung beim Neustart erneut auslosen. | Jede Seite braucht einen gangbaren Wirtschafts- und Siegpfad. |
| PC-17 · entschieden | Zivilposten halbieren die Arbeitszeit im Radius von 18 m. Militärtürme erschließen bis 24 m zusammenhängendes neutrales Land. | Je 3 m ein Stein aus dem Lager und vier Sekunden Arbeit. |
| PC-18 · entschieden | Automatische Einnahme aus der Nähe. Hütte 5 s, Werkstatt und Zivilposten 8 s, Kaserne 12 s, Militärturm 15 s, Hauptlager 20 s. Verteidiger bis 6 m blockieren. Rückzug erhält den Stand dauerhaft. | Baustellen brauchen die volle Zeit, behalten Baufortschritt und geliefertes Material. Ein eroberter Militärturm beansprucht selbst bei späterer Fertigstellung nur seine Grundfläche. |
| PC-19 | Erfolgt die Reise am Ausgang zu Fuß, per Transportmittel oder über eine Reiseauswahl? | Die Regionen bleiben einzeln geladen. Reisebedingungen und Wege zwischen ihnen müssen zur Epoche passen. |
| PC-20a | Wie zählen persönliche Teilbeiträge am Bau? Welche Stufenschwellen gelten? Was geschieht mit ungenutzten Punkten des Vorgängers? | Persönliche Erfahrung und das dauerhafte Wissen des Volkes haben unterschiedliche Geltungsbereiche. |
| PC-20b bis PC-25 · 43, 44 und 46 | Wie werden die Lagerplätze aufgeteilt? Wie stark sättigt eine Portion? Wie wird einmaliger Nahrungsbedarf abgerechnet? | Bestände, einzelne Portionen und persönliche Sättigung unterscheiden. |
| PC-20d · 51–53 | Wann gilt der Mehrverbrauch der Soldaten und wie versorgen sie sich? Wo wird Ästhetik gemessen? | Militärische Versorgung und die Bewertung der Umgebung klären. |
| PC-25 | Welche höherwertigen Rezepte oder Aufgaben erfordern Brot? | Der zusätzliche Nutzen soll im Wissenschaftsfenster und bei der Reservierung erkennbar sein. |
| PC-21 bis PC-25 | Welche belegten Reiseziele stehen zur Wahl? Was ist Pflicht, was eine alternative Route? | Die Routen brauchen passende Kulturen, Quellen, Technologien und Übergänge. |

## Prüfvermerk zur Planung

31.12.2026 · Dokumentenprüfung auf Basis von PC-14 (`29b0c75`). Die Prüfung der fünf Planungsdateien umfasste 165 lokale Verweisziele und alle 14 geplanten Schritte einschließlich PC-20a bis PC-20d. Für die Entscheidungen 17–24 wurden Grenzrechte, Einzelübernahme, Sieg, Erfahrungsquelle, Nachfolge, Technologie und Neustart im Planungstext abgeglichen. Für die Fragen 29 bis 42 wurden automatische Feldanlage im Niltal, Getreidebrei, Saatgutregel, Windmühle, Brunnen, Bäckerei, Rezept, Epochenfreigabe, Wasserwahl, getrennte Lebensmittel, geschützte Reservierungen und persönliche Bedürfnisse im Entwurf geprüft. Für PC-20d ergab die gesonderte Rechenprüfung 63 % im Ausgangsbeispiel, 61 % bei zehn Punkten mehr Durst und 66 % bei zehn Punkten mehr Ästhetik. Die Grenzfälle 0 %, 100 % und 80 % bei maximalem Durst und sonst optimalen Werten sowie der Faktor 1,33 wurden ebenfalls geprüft. Die Anzeigeregel aus Frage 54 samt Ausnahme für Treffer auf verbündete Soldaten wurde in allen fünf Planungsdateien abgeglichen. Die Vorprüfung `tools/Check-M0.ps1 -RequireUnity` bestätigte die Projektstruktur, README-Verweise, Unity 6000.7.1f1, URP 17.7.0, Input System 6.7.0 und Windows x64 Mono. Der Abgleich mit Kartendaten, Kampagnenkatalog, Warenfeldern und bisherigen Entscheidungen trennt den spielbaren Bestand von den geplanten Änderungen. Für diese Planung wurden weder Spielcode noch Szenen geändert. Es gab keinen neuen Spieltest oder Build.

## Geplante Abnahme über alle Etappen

- **Wiederholbarkeit** · Als erster Prüfumfang sind 100 festgehaltene Kartenwerte je Region vorgeschlagen. Jede freigegebene Karte besteht die Erreichbarkeitsprüfung für alle Seiten. Der Test protokolliert auch verworfene Versuche und Ersatzkarten. Für ausgewählte Fälle werden Start, Expansion, Siegpfad, Rückkehr und Laden in einer laufenden Lieferung gespielt.
- **Sicht und Fairness** · Spieler und KI nutzen dieselben Bau-, Sicht-, Transport- und Besitzregeln. Unentdecktes Land verrät keine gegnerischen Bauarbeiten durch neue Steine oder Wege. Im Koop müssen Host und Gäste beim Beitritt und nach einer Unterbrechung denselben freigegebenen Kartenstand sehen.
- **Bestandsschutz** · Alte Spielstände vor dem ersten Schreiben sichern. Die bisherige Karte bleibt bei einer alten Partie erhalten. Kein Update würfelt Standorte unter Gebäuden neu aus. Nach einem Abbruch gibt es jede Person, Reservierung, Ladung und Expedition genau einmal.
- **Erlebnis aus Augenhöhe** · Die Führungsperson muss bei Tageslicht und in den vorgesehenen Lichtverhältnissen Weg, Gelände, Arbeit und Zugehörigkeit erkennen können. DE/EN prüfen. Pläne und Übersichten lassen die Zeit weiterlaufen.
- **Leistung** · Dieselbe Strecke durch Wald, Dorf und Grenzgebiet mit identischem Spielstand messen. Bildzeiten, Arbeitsspeicher, Grafikspeicher, Ladezeit und Simulation bei starkem Verkehr dokumentieren. Zielwerte und Messungen getrennt ausweisen. Ein automatisierter Durchlauf ersetzt die Abnahme am PC mit Maus und Tastatur nicht.
