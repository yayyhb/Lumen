# LUMEN – Game Design Document

Version 0.2 · 30.12.2026 · Deutsch

Dieses Dokument beschreibt das Spielziel für Windows. M1 bis M6 sind frühere Prototypen. M7 ruht. [Entscheidung 010](docs/decisions/010-PC-Ego.md) dokumentiert den Wechsel und grenzt die neuen Regeln vom ausführbaren Stand ab.

## 0. Verbindlichkeit und Leseschlüssel
- **FEST**: ausdrücklich mit dem Auftraggeber entschieden.
- **ENTWURF**: Vorschlag, sinnvoll für Planung/Prototyp; nicht als endgültig festgelegt ausgeben.
- **OFFEN**: Entscheidung vor Umsetzung des betreffenden Systems einholen.
- Abweichungen von FEST-Entscheidungen nur mit Zustimmung. Technische Defaults, Testdaten, Zahlen und UI-Beispiele sind austauschbar.
- Keine Kopie vorhandener Spiele: originale Welt, Gebäudedesigns, Figuren, Karten, Texte, Audio, Spielregeln im Detail und Interface. Vorbild ist das ruhige Spielgefühl klassischer wirtschaftsorientierter Echtzeitstrategie, nicht ein zu reproduzierendes Produkt.

## 1. Identität und Spielversprechen (FEST)
**Arbeitstitel und gewünschter Spieltitel: LUMEN** (ohne Slogan oder Untertitel, bis der Auftraggeber einen festlegt). Marken-/Storeverfügbarkeit ist noch nicht geprüft. Expanders bezeichnet die Gemeinschaft wiederkehrender Entdecker; kein zweiter offizieller Spieltitel.

LUMEN ist ein stilisiertes 3D-Aufbaustrategiespiel in Echtzeit. Der Spieler führt eine Zivilisation von der Steinzeit bis zur Besiedlung des Weltraums. Er erlebt die Welt ausschließlich aus den Augen des amtierenden Anführers oder der amtierenden Anführerin. Er kann selbst Hand anlegen oder Arbeiten und militärische Aufgaben an Expanders delegieren. Seine Nachkommen übernehmen tatsächlich die Führung. Die Siedlungen, die sie erben, spiegeln die Entscheidungen früherer Generationen wider.

**Plattform** · Windows-PC zuerst, mit Maus und Tastatur. Steam ist das angestrebte Vertriebsziel. Android und iOS sind zurückgestellt. Es gibt keine Zusage für einen Port.

### Designpfeiler
1. Entspanntes Erlebnis, echte strategische Herausforderung. Keine künstliche Hektik, keine trivialen Gegner.
2. Beobachtbare Wirtschaft. Waren, Wege, Gebäude und arbeitende Figuren machen Produktion sichtbar.
3. Menschheitsgeschichte als Reise, nicht als universeller linearer Entwicklungszwang: unterschiedliche Kulturen, Regionen, parallele Entwicklungen, nachvollziehbare Zeitbezüge.
4. Fortschritt bringt neue Möglichkeiten und entlastet bestehende Systeme. Altlasten werden nicht zur Verwaltungspflicht.
5. Tatsächliche Erbfolge und wiederkehrende Entdecker verbinden die Epochen.
6. Die Spielwelt lässt sich in kurzen und langen Sitzungen ohne tägliche Pflichten erleben.
7. Keine Pay-to-Win-Systeme; kein kaufbarer Machtvorteil.

### Zielkonflikte
- Die Gegner greifen aktiv an. Ruhe entsteht durch Animation, lesbare Informationen, kalkulierbare Spielregeln und gleichbleibendes Tempo, nicht durch Pause oder verlangsamtes Spiel.
- Komplexität wächst über Epochen. Taktische Tiefe ohne Versorgungsmikromanagement.
- Mehrspieler erfordert eine reproduzierbare und faire Simulation; Offline-Kampagne darf deshalb nicht von Servern abhängen.
- Historische Genauigkeit und fiktive Epochenreise sind klar voneinander zu trennen.
- Arbeit und Orientierung müssen aus Augenhöhe auch innerhalb einer großen Siedlung verständlich bleiben.

## 2. Spielstruktur
### 2.1 Zonen-Loop (FEST)
1. Zum Kampagnenstart einen Charakter erstellen und für das Szenario ein zulässiges Volk wählen. Vor jeder freigeschalteten Zone die Schwierigkeit festlegen.
2. Expedition aus verfügbaren Bewohnern, Rohstoffen, Werkzeugen und Einheiten zusammenstellen. Die Führungsperson bleibt dieselbe, bis die Nachfolge eintritt.
3. Einen zivilen Außenposten errichten, Wohnraum schaffen und Bewohnern Aufgaben übertragen. Der Anführer kann selbst sammeln, tragen, bauen, herstellen und kämpfen.
4. Rohstoffe erschließen, Produktionsketten aufbauen und Schlüsseltechnologien erforschen. Parallel zur Entwicklung der Siedlung kann der Spieler einen Partner kennenlernen und die Erbfolge sichern.
5. Das Gebiet erkunden, Truppen befehligen und alle gegnerischen Fraktionen militärisch besiegen. Für den Zonensieg ab PC-18 muss zusätzlich jedes gegnerische Gebäude einzeln eingenommen sein. Die KI baut ihre eigene Wirtschaft auf.
6. Nach dem Sieg die Wirtschaft bei Bedarf optimieren und mit der Abreise die Siedlung dem Vermächtnis übergeben. Neue Zonen werden ohne Flux-Prämie freigeschaltet.
7. Sind alle Pflichtzonen gewonnen, alle Schlüsseltechnologien erforscht und ein Erbe vorhanden, kann der Spieler die Epoche wechseln. Der Erbe übernimmt die Führung und der historische Übergang wird gezeigt.

Es gibt keinen Countdown, keine manuelle Pause und keine Tempowahl. Nach dem Sieg bleibt Zeit für die Siedlung und die Nachfolge. Ein fehlender Erbe verhindert den Epochenwechsel, keinen einzelnen Zonensieg. Tod und militärische Niederlage sind unterschiedliche Ereignisse (Abschnitt 9).

**Viele Wege zum Ziel** · Die Spieler entscheiden, wie viel sie selbst arbeiten, welche Produktionsketten sie priorisieren und wie sie Forschung, Austausch, Gebietsgewinn und militärische Stärke verbinden. ENTWURF für zwei Durchläufe derselben Zone. Eine Führungsperson sammelt selbst Holz und baut früh eine Werkstatt. Eine andere delegiert die Holzversorgung, erkundet Wege und beschafft Werkzeuge durch Handel im Koop. Beide müssen dieselben Voraussetzungen erfüllen. Alternative Siegbedingungen und Diplomatie mit feindlicher KI sind nicht freigegeben.

### 2.2 Expedition und Kontinuität (FEST)
Zonen in geografisch und historisch plausiblen Regionen. Bereits erschlossene Siedlungen bleiben erhalten; spätere Handelsrouten verbinden sie. Reise bleibt regional und später planetar/interplanetar. Mitnahme von Bewohnern, Rohstoffen, Werkzeugen und Einheiten unter klaren Kapazitätsgrenzen, die aus Epoche/Transporttechnik hervorgehen. Transfer abbuchen und am Ziel gutschreiben; keine Duplikation.
- ENTWURF: Startpakete verhindern unlösbare Expeditionen; Startbedingungen in Kampagnenkarten dokumentieren.
- [D04](docs/decisions/007-Legacy-Campaign.md) erlaubt die sofortige Abreise oder freiwillige Optimierung. Genaue Kapazitäten pro Epoche bleiben offen.

### 2.3 Epochen

**FEST für die nächste Ausbaureihe** · Steinzeit → Bronzezeit → Eisenzeit → Antike → Mittelalter. Eisenzeit und Antike sind eigenständige Spielabschnitte. Nach dem Niltal wählt der Spieler zwischen mehreren historisch plausiblen Reisezielen. Konkrete Ziele, Zuordnung und die späteren Epochen bleiben Entwürfe.

| Abschnitt | Wirtschaft/Technik | Beispielregionen und Motive |
|---|---|---|
| Steinzeit | Sammlertätigkeit, Stein/Holz, Feuer, frühe Werkzeuge, Landwirtschaft in späteren Phasen | unterschiedliche prähistorische Landschaften; Chronologie regional präzisieren |
| Bronzezeit | Metallbearbeitung, Vorratshaltung, Handel, Ackerbau | Flusstäler, Küsten, regional unterschiedliche Entwicklung |
| Eisenzeit | Eisenverarbeitung, Holzkohle und Handwerk | Regionale Reiserouten nach dem Niltal zur Auswahl ausarbeiten |
| Antike | Straßen, organisierte Produktion, Städte und Handel | Historisch passende Verbindungen zu den gewählten Regionen prüfen |
| Mittelalter | spezialisierte Handwerke, landwirtschaftliche und städtische Strukturen | verschiedene Regionen, nicht nur Europa |
| Renaissance / frühe Neuzeit | Forschung, neue Verfahren, Handel und Erkundung | unterschiedliche kulturelle Kontexte |
| Industriezeitalter | Maschinen, Fabriken, Eisenbahn | Industrie- und Agrarregionen |
| Moderne | Elektrizität, Motorisierung, Infrastruktur | Stadt/Land, globale Produktionsnetze |
| Informationszeitalter | Automatisierung, Digitalisierung, Robotik | automatisierte Anlagen, Infrastruktur |
| Raumfahrtzeitalter | Raketen, Raumstationen, Lebenserhaltung, Kolonien | Erde/Orbit, Mond/andere Himmelskörper |
| Interstellares Zeitalter | planetare Rohstoffe, vernetzte Kolonien, Raumflotten, Forschung | fiktive Zukunft mit plausiblen und explizit spekulativen Elementen |
Kein Anspruch, dass alle realen Nationen diese Schritte gleich oder im selben Zeitraum durchliefen. Spielmechaniken sind modellierte Vereinfachungen. Keine exakten Jahre oder historischen Behauptungen erfinden; Inhalte redaktionell prüfen. Epochen sind Inhaltspakete, nicht zehn hartcodierte Spielmodi. Kampagne pro Region/Zone gestaltbar.

### 2.4 Völker und Fraktionen (FEST)
Langfristiges Ziel ist die Auswahl aller großen historischen Völker der jeweiligen Epoche. Die erste Produktion bleibt regional begrenzt. Ägypten und das Niltal bilden den ersten Bronzezeit-Schwerpunkt. Weitere Zuordnungen erfordern Quellen und redaktionelle Prüfung. Für frühe, schlecht belegte Regionen bleiben Benennungen und Datierungen offen.

Volk bezeichnet hier die kulturelle Zuordnung. Eine Fraktion ist die selbstständig geführte Gemeinschaft mit eigenen Personen, Beständen, Forschung, Streitkräften und Gebiet. Spieler, Verbündete und Gegner wählen aus demselben zulässigen Bestand. Mehrere Fraktionen dürfen dasselbe Volk haben. Das begründet weder ein Bündnis noch gemeinsame Waren oder Verwandtschaft.

**ENTWURF für die Szenarien** · Die Redaktion prüft Zeitfenster, Region, erreichbare Wege und plausible Kontakte der gesamten Besetzung. Eine gemeinsame Epochenbezeichnung allein reicht dafür nicht. Nicht belegte Kombinationen werden vor dem Start mit einem verständlichen Grund zurückgewiesen. Die Wahl des Volkes legt weder KI-Persönlichkeit noch einen einzigen wirtschaftlichen Weg fest. Kulturelle Entwicklung und mögliche Wechsel zwischen Epochen sind offen.

## 3. Karten, Regionen, Territorien

- **FEST · Trampelpfade** entstehen durch Bewegung in jeder Richtung. Je häufiger dieselbe Strecke begangen wird, desto deutlicher zeichnet sie sich im Gelände ab. Auch Kurven, Kreuzungen und Abzweigungen entstehen aus dem Laufweg.
- **FEST · Straßenentwicklung** · Aus Wiesen werden durch Nutzung erst niedergetretenes Gras und dann Trampelpfade. Ungenutzte Naturpfade wachsen langsam zu. Bewohner bevorzugen Wege bei kleinen Umwegen. Gebaute Straßen bleiben bestehen. Im Steinzeit-Flusstal darf die Führungsperson nach Erforschung der Steinwerkzeuge einen deutlich sichtbaren Trampelpfad im eigenen Gebiet für je ein Holz und einen Stein pro drei Meter zum Erdweg befestigen. Schotter, Pflaster und Asphalt erfordern später eigene Bauaufträge, Technologien und Rohstoffe.
- **FEST für neue Kampagnen ab dem geplanten Weltgenerator** · Regionen und Geschichte bleiben redaktionell festgelegt. Pro Partie entstehen Gelände, Gewässer, Siedlungsstandorte und Rohstofflagen neu, passend zu Klima, Vegetation und regionalen Aufgaben. Geografisch verbundene Regionen werden einzeln geladen. Bereits besuchte Siedlungen bleiben erreichbar. Startwert, Kartenversion und Inhaltsreferenzen sichern die Wiederholbarkeit. Jede Seite braucht einen erreichbaren Start, Ressourcen, Fluchtwege und einen möglichen Weg zum Sieg. Die bisherigen festen Karten bleiben für alte Partien erhalten. Die spätere Ausgestaltung des freien Spiels bleibt offen.
- **FEST · Maßstab** · Erste generierte Region rund 600 Meter von Rand zu Rand, direkt zu Fuß etwa zwei Minuten. Neue Kampagne, neue Welt. Bei Niederlage oder Tod ohne Erben bleibt das Gelände gleich. Der Kartenwert lässt sich teilen. Gewässer bleiben ebenfalls erhalten. Startplätze, Infrastruktur und Rohstoffe werden unabhängig für beide Seiten neu verteilt.
- **FEST · Grenzsystem** · Das Hauptlager bestimmt das Startgebiet. Die Erweiterung setzt Gebietsanschluss voraus. Berge und breite Flüsse stoppen die Grenze bis zu einem nutzbaren Übergang. Nur Pioniere und Militärtürme verschieben die Grenze. Der Zivilposten unterstützt die Pioniere und erweitert das Gebiet selbst nicht.
- **FEST · Pioniere** · Je drei Meter kosten einen Stein aus dem Lager und vier Sekunden Arbeit. Fertige Zivilposten halbieren die Arbeitszeit im Umkreis von 18 Metern. Fertige Militärtürme beanspruchen zusammenhängendes neutrales Land im Umkreis von 24 Metern. Vor Ort die Richtung markieren, selbst mitarbeiten oder Pioniere entsenden. Stein für Stein wird angrenzendes neutrales Land bis zum Ziel oder Hindernis erschlossen. Kleine Grenzsteine tragen Farbe und eigenes Wappen. Beim Bauen oder auf Tastendruck wird die Grenze hervorgehoben.
- **FEST · Einzelübernahme** · Die Einnahme beginnt in der Nähe automatisch. Eine Hütte dauert 5 s, Werkstatt und Zivilposten je 8 s, Kaserne 12 s, Militärturm 15 s, Hauptlager 20 s. Verteidiger im Umkreis von 6 m blockieren die Einnahme. Beim Rückzug bleibt der Stand dauerhaft erhalten. Baustellen kosten die volle Zeit und behalten ihre Arbeit und gelieferten Waren. Ein eroberter Turm erweitert das Gebiet auch bei späterer Fertigstellung nicht. Anführer und Soldaten nehmen Gebäude einzeln ein. Die Dauer hängt vom Gebäudetyp ab. Gegenwehr unterbricht die Einnahme und erhält den Fortschritt. Bei Abschluss wechseln Gebäude und Grundfläche gemeinsam den Besitzer. Die übrige Grenze bleibt unverändert. Die bisherige Sektorübernahme gilt für die bisherigen Karten.
- **FEST · Passreise PC-19** · Die Führungsperson geht zum markierten Pass und öffnet dort mit E die Reiseauswahl. Nach dem Sieg im Hochland kann sie das erste Dorf zu Fuß erkunden, seine Exporte einstellen und über den Pass ins Hochland zurückkehren.
- **FEST · Zonensieg ab PC-18** · Ein Gegner ohne aktive Kämpfer, Hauptlager und Militärgebäude ist militärisch besiegt. Seine übrigen Gebäude müssen einzeln eingenommen werden. Der Zonensieg tritt erst ein, wenn alle Gegner militärisch besiegt sind und kein gegnerisches Gebäude mehr aussteht. Für die eigene Niederlage bleibt D01 maßgeblich.
- **FEST für PC-12 im Flusstal** · Die erste zivile oder militärische Außenpostenbaustelle reserviert den neutralen Nachbarsektor exklusiv. Der Sektor wird erst mit Fertigstellung für Abbau, weitere Gebäude und die nächste Gebietserweiterung nutzbar. Truppen können die Reservierung samt Baustelle nach D03 übernehmen. Beide Seiten nutzen die Bauphasen und die Materiallieferung aus PC-11.
- Reichweiten und Anschlussregeln sind als Daten zu hinterlegen. Bauen auf fremdem Gebiet erfordert zuerst einen gültigen Besitzwechsel.
- Alle eingenommenen Gebäude bleiben intakt. Gegnerische Zivilbevölkerung flieht selbstständig über den Kartenrand; keine Angriffsbefehle gegen sie, nicht dramatisch inszenieren. Nach Eroberung eigene Expanders als Arbeitskräfte einsetzen; passende Inputs erforderlich. Militärische Einheiten: Details zu Rückzug/Kapitulation/Entfernung offen, non-gory Darstellung.
- Fog of War/Erkundung, KI kennt nur aufgedeckte bzw. legitim beobachtete Informationen. Kartenlesbarkeit und klare Besitzfarben/Schraffuren.
- [D03](docs/decisions/005-Combat-Territory.md) regelt im bisherigen Prototyp die Sektorübernahme und den Ausfall einer Fraktion. Verliert eine Fraktion alle aktiven Kämpfer und besitzt sie weder Hauptlager noch Militärgebäude, scheidet sie aus.

## 4. Bevölkerung und Wirtschaft
### 4.1 Bevölkerung (FEST)
- Im Steinzeit-Prototyp starten beide Seiten mit je drei Bewohnern. Jede neu gebaute Hütte bringt zwei weitere. Die Obergrenze ist zehn. Eine Hütte setzt Platz für beide voraus. Verluste werden nicht kostenlos aufgefüllt.
- Alle Figuren einzeln auswählbar: Bewohnerstatus und Funktion verständlich anzeigen; Kampfeinheiten ebenfalls. Bewohner erledigen Arbeitsabläufe eigenständig und der Spieler kann Aufgaben zuweisen.
- Wohngebäude ermöglichen den Zuzug weiterer Expanders. Der Familienweg des Anführers ist davon getrennt. Ein Hausbau darf weder einen Erben erzeugen noch ein Familienmitglied verdoppeln.
- **FEST für PC-10 im Flusstal** · Neue Hütten entstehen in sichtbaren Bauphasen. Das Lager reserviert beim Platzieren 2 Holz, 1 Stein, 1 Nahrung und 1 Werkzeug. Ein erwachsener Bewohner liefert das Material und baut selbstständig. Die Führungsperson kann vor Ort mit gedrücktem **E** mitarbeiten. Loslassen beendet nur die eigene Mitarbeit. Erst die fertige Hütte bietet Wohnraum. Bei Eroberung bleiben Fortschritt und bereits angeliefertes Material erhalten. Die neue Seite stellt eigene Arbeitskräfte und noch fehlendes Material.
- **PC-13 · Flusstal** · Beim persönlichen Holzschlagen und Steinabbau sind das geführte Werkzeug und der Arbeitsfortschritt sichtbar. Die Führungsperson und die Bewohner teilen sich die Vorkommen. Eine Ladung belegt bis zur Ablieferung einen eingehenden Lagerplatz. Die Werkzeugdarstellung und die sichtbaren Abbaustufen sind Testwerte gemäß [Entscheidung 025](docs/decisions/025-PC13-Rohstoffabbau.md).
- **FEST für PC-14 im Flusstal** · Beeren im Startgebiet, Fisch am Fluss und Fleisch aus der Jagd in den übrigen Landsektoren haben getrennte Bestände unter der gemeinsamen Nahrungsgrenze. Einmal **E** startet die Arbeit für eine Ladung. Nach einem Dorftag ohne Entnahme erholt sich die Quelle vollständig. Kosten belasten den größten freien Bestand, bei Gleichstand zuerst Beeren, dann Fisch, dann Fleisch. [Entscheidung 026](docs/decisions/026-PC14-Nahrung.md)
- **FEST für PC-14 im Flusstal** · Hirsche grasen, schauen bei Annäherung auf und weichen aus. Fische schwimmen im Schwarm. Die Bewegung der Tiere unterbricht einen mit **E** gestarteten Auftrag nicht.
- **FEST für PC-11 im Flusstal** · Werkstätten und Kasernen entstehen für beide Seiten nach denselben Bau- und Übernahmeregeln wie Hütten. Jede Baustelle benötigt die bisherigen Kosten ihres Gebäudetyps. Erst eine fertige Werkstatt kann Werkzeuge herstellen. Erst eine fertige Kaserne kann Truppen ausbilden.
- **FEST für PC-8** · Wenn keine Arbeit verfügbar ist, können Bewohner einander treffen, ausruhen oder heimgehen. Verfügbare Arbeit hat Vorrang. Produktion und KI laufen weiter.
- **FEST für PC-9 im Flusstal** · Beide Dörfer starten mit drei Erwachsenen in zwei Hütten. Bei einer Begegnung unterwegs werden zwei freie, nicht verwandte Erwachsene mit 50 % Wahrscheinlichkeit ein Paar. Über beiden Köpfen erscheinen Herzen. Nachwuchs und Zuzug erfolgen zu zufälligen Zeitpunkten. Jede Hütte bietet zwei Erwachsenenplätze und darf höchstens so viele Kinder beherbergen, wie dort Erwachsene wohnen. Bei der Geburt wird ein freier Erwachsenenplatz reserviert. Erst danach kommt Zuzug in Frage. Kinder werden separat gezählt und arbeiten erst nach drei Dorftagen. Wohnraum begrenzt das Wachstum. Es gibt weder eine feste Dorfgröße noch eine feste Kinderzahl je Paar. Für die Führung und ihre Nachfolge gelten weiterhin die eigenen Regeln.
- Arbeitsplätze mit Kapazität, Priorität und Anforderungen. Verfügbare Figuren übernehmen passende Aufgaben; keine zwingende manuelle Zuweisung. Bei Wegfall des Arbeitsplatzes Rückkehr in Pool.
- Figuren arbeiten sichtbar und selbstständig. Das Zuweisen einzelner Handgriffe ist freiwillig.
- **FEST für PC-20d** · Jede Figur hat persönliche Prozentwerte für Sättigung, Durst, Wärme und Zufriedenheit. 100 % Sättigung und Wärme sind gut. Durst steigt bei Mangel von 0 bis 100 %. Die Zufriedenheit beträgt 20 % der Sättigung plus 20 % von (100 − Durst) plus 30 % der Wärme plus 30 % der Umgebungsästhetik.
- **FEST · Selbstversorgung** · Bewohner suchen selbstständig Essen, Wasser oder Wärme. Bei akutem Mangel hat dies Vorrang vor Arbeit. Die Führungsperson erhält Warnungen. Außerhalb dieser Ausnahmesituation gilt der Arbeitsvorrang von PC-8.
- **FEST · Gesundheit** · Alle Lebewesen einschließlich der Tiere haben einen eigenen Lebensbalken. Lebensbalken erscheinen beim Mouseover oder bei Auswahl per Mausklick. Wird ein sichtbarer verbündeter Soldat getroffen, erscheint sein Lebensbalken automatisch. Zivilisten bleiben vor Angriffen geschützt. Gesundheit ist kein weiterer Summand der Zufriedenheit.
- **FEST · Soldaten** · Auch Soldaten haben die persönlichen Werte. Bei erhöhter Belastung sinkt die Sättigung 33 % schneller und der Durst steigt 33 % schneller. Die genauen Einsatzbedingungen und die Versorgung im Feld sind noch offen.

### 4.2 Führung durch eigenes Handeln (FEST)
Der Anführer kann Tätigkeiten ausüben, die einem Menschen mit den verfügbaren Werkzeugen, Kenntnissen und Möglichkeiten der Epoche offenstehen. Das ist die langfristige Gestaltungsregel. Die tatsächlich spielbaren Tätigkeiten werden pro Etappe einzeln ausgewiesen.

**ENTWURF für die erste Spielszene** · Der Spieler nähert sich einem Holzvorkommen, nimmt Holz auf, trägt es ins Lager und beauftragt einen Bewohner mit der Weiterverarbeitung. Alternativ lässt er den Bewohner den ganzen Weg erledigen. Beide nutzen dieselben Wege, Bestände, Baukosten und Arbeitsplätze. Wenn das letzte Holz schon reserviert ist, erklärt die Anzeige den Engpass. Bei der Übergabe einer Aufgabe bleiben angefangene Arbeit und Ladung nachvollziehbar. Währenddessen läuft die übrige Siedlung weiter.

### 4.3 Wirtschaft (FEST, Komplexität wächst mit Epochen)
- Rohstoffvorkommen, Abbau, Transport, Lager, Bau, Produktion, Forschung und Einheitenausbildung bilden physische/gezählte Bestände ab.
- **FEST · Ackerbau** · Die Expanders transportieren alle Waren automatisch. Der Spieler kann selbst mitarbeiten. Nach dem Bau eines Bauernhofs legen Bewohner in seiner Umgebung selbstständig Felder an. Für Aussaat und Nachsaat reichen geeigneter Boden und Arbeit. Saatgut als eigene Ware folgt später. Der Bauernhof wird mit Beginn der Bronzezeit im Niltal verfügbar.
- **FEST · Getreidebrei im Niltal** · Eine Einheit Getreide und eine Einheit Wasser ergeben am Feuer eine Portion Brei. Zusätzliches Holz entfällt im ersten Ausbau. Expanders schöpfen Wasser am Ufer oder am Brunnen und wählen die besser erreichbare Quelle. Der Kochvorgang braucht weder Mehl noch Windmühle.
- **FEST · Mittelalter** · Die vollständige Brotkette wird erst im Mittelalter verfügbar. Die Windmühle verarbeitet ein Getreide zu einem Mehl. Pro Backvorgang schöpft ein Expander eine Einheit Wasser am Brunnen und bringt sie zur Bäckerei. Der Bäcker verbraucht ein Mehl, ein Wasser und ein Holz aus dem normalen Bestand für genau ein Brot.
- **FEST · Lebensmittel** · Beeren, Fisch, Fleisch, Getreidebrei und Brot werden je Sorte separat gelagert. Die Sättigung einer Portion richtet sich nach dem Aufwand für Beschaffung und Verarbeitung. Bestimmte höherwertige Rezepte oder Aufgaben erfordern ausdrücklich Brot. Reservierte Portionen bleiben geschützt.
- **OFFEN** · Aufteilung der Lagerplätze, konkrete Sättigungswerte und ihre Anwendung auf Mahlzeiten und einmalige Nahrungskosten klären. Der bisherige Vorschlag mit einer gemeinsamen Nahrungsgrenze und Verbrauchsvorrang für Brot wird dabei überprüft. Die bestehende PC-14-Version behält ihre Regeln.
- Produzierte Waren existieren im Bestand; Warentransporte werden visuell nachvollziehbar. Kein reines Ansteigen einer globalen Zahl ohne Herkunft. Darstellung darf für Performance aggregiert werden, solange Buchungsregeln korrekt sind.
- Rezepte: Inputs, Outputs, Dauer, Personal, Gebäude, Technologie, ggf. Transport/Energie. Inputreservierung verhindert doppelte Verwendung; fehlende Inputs/Lagerkapazität/Personal erzeugen klaren Status.
- Ressourcen endlicher Vorkommen nehmen beim Entnehmen ab; erneuerbare Ressourcen ggf. mit plausiblen Regrowth-Regeln; keine unbegründete Erzeugung.
- Warenlager mit Volumen, Reservierungen und Prioritäten. Transportjob vom Quell- zum Zielbestand; kein negativer Bestand.
- **FEST für M6 auf Windows** · Im Niltal können Spieler und KI an denselben Arten von Quellen unbegrenzt Kupfer und Zinn schöpfen. Die Quellen erschöpfen sich nicht. Für die tatsächlich nutzbare Menge zählen Arbeit, Transport, freie Lagerplätze und Verbrauch. Die übrigen Vorkommen bleiben endlich.
- Material für Ausbildung und Herstellung militärischer Einheiten wird verbraucht. In den bisherigen Versionen gibt es keine laufende Heeresversorgung. Für PC-20d ist die persönliche Versorgung mit Essen und Wasser im Einsatz noch zu klären. Munition und Ausrüstung erfordern weiterhin keinen laufenden Nachschub.
- Handelsnetz zwischen befreundeten/abgeschlossenen eigenen Siedlungen; Koop-Handel zwischen Spielern. Keine diplomatischen Handelsverträge mit gegnerischer KI.
- Epochen eröffnen neue Transportarten; zunächst Träger, später z. B. Karren/Schiffe/Eisenbahnen/LKW/Drohnen/Raumschiffe. Neue Technik vereinfacht frühere Aufgaben.
- Spielwerte in Daten, nicht Code verstreut.
- UI: Engpass, aktuelle/stündliche Produktion, Verbrauch, Lager, reservierte Lieferungen, Defizit und Überschuss. Formate DE/EN.

### 4.4 Erster Steinzeit-Prototyp (ENTWURF/Testdaten, keine historischen Festlegungen)
Waren: Holz, Stein, Nahrung, einfache Werkzeuge. Gebäude: Wohnstätte, Sammelstelle, Holz-/Stein-Gewinnung, Werkstatt, Lager, ziviler/militärischer Außenposten, Ausbildungsstätte. Einheiten: zivile Träger/Arbeiter, Nahkämpfer, Wurfwaffen-Einheit. Minimaler Forschungsgraph (z. B. Feuer, Werkzeuge, Lagerwissen). Forschung und Rezepte nicht als modern behauptete genaue Chronologie erzählen. Ein vollständiger Wirtschaftskreislauf mit sichtbaren Lieferungen und Engpässen vor Ausbau des Umfangs. Konstanten in Datendateien; keine finalen Balancingwerte.

## 5. Wirtschaftliches Vermächtnis (FEST, Kernmechanik)
Nach Epochenwechsel läuft die hinterlassene Wirtschaft automatisiert auf Basis der realen Infrastruktur, Rezepte, Ressourcen, Arbeitskräfte und Lieferkapazitäten. Nur tatsächliche Überschüsse nach Eigenbedarf, Reservierungen und Lager-/Transportgrenzen stehen dem Spieler zur Verfügung. Beispiel: Produktion 120 Holz/h − Eigenbedarf 80 Holz/h = maximal 40 Holz/h exportierbar, vorbehaltlich der genannten Grenzen.

- Keine Full-Simulation jeder alten Karte; reduziertes deterministisches Modell mit klarer Exportbilanz, endlichen Vorkommen und erneuerbaren Ressourcen. Kein Echtzeit-Farming durch Schließen der App; Simulationszeit-Verhalten bei inaktiven Regionen definieren. Einnahmen entstehen in aktiver Spiel-/Kampagnenzeit, nicht durch echte Wartezeit (ENTWURF).
- Frühere Zonen optional erneut besuchen. Verwaltung: Prioritäten und Exporte anpassen, modernisieren, umbauen, Handel einrichten. Rückkehr niemals verpflichtend; keine Angriffe, Notfälle oder Warnpflichten aus älteren Zonen, die den Spieler zur Rückkehr zwingen.
- Ehemalige Siedlungen haben das Recht, ihren Eigenbedarf zuerst zu decken. Export bei Defizit = 0, ggf. automatisch reduziert statt Bestrafung.
- Modernisierung nur innerhalb erforschter und sinnvoller Technologien; Wechsel zwischen aggregiertem und vollem Zustand ohne Ressourcen-, Zeit- oder Bevölkerungsduplikation. Beim Öffnen/Schließen Bestände und Jobs sauber übertragen.
- Optionaler Handel abhängig von Netz, Transportzeit, Kapazität. Keine voraussetzungsfreie Teleportation von Gütern.
- Bei Abreise, Nachfolge und Zonen-Neustart bleiben Lieferungen eindeutig verbucht. Die Übergabe erfolgt mit der Abreise. Die Altsiedlung berücksichtigt ihren Eigenbedarf und eine konfigurierbare Reserve, im Prototyp 25 % der Lagerkapazität.

## 6. Forschung
**FEST ab PC-20a** · Erfahrung erhält ausschließlich die jeweilige Führungsperson für erfolgreich selbst geleistete Arbeit. Aufträge an andere, autonome Arbeit und Lieferungen der Expanders bringen keine Erfahrung. Die Erfahrungsleiste zeigt den Fortschritt zum nächsten Level. Jeder Aufstieg vergibt genau einen Wissenschaftspunkt.
- Sind alle Voraussetzungen erfüllt, schaltet ein Punkt eine Technologie sofort frei. Eine zusätzliche Forschungszeit entfällt. Wissenschaft eröffnet neue Produktionsketten. Das erforschte Wissen gehört dem Volk und bleibt beim Erbfall erhalten.
- Der Neustart einer gescheiterten Zone stellt Erfahrung, Level, verfügbare Punkte und den Forschungsstand bei Zoneneintritt wieder her. Laufende Lieferungen und Expeditionen unterliegen weiter D04.
- Schlüsseltechnologien, frei wählbare Schwerpunkte und praktische Entdeckungen bleiben Teil der Forschung. Die Rolle praktischer Entdeckungen als Voraussetzung ist noch offen. Der Epochenwechsel verlangt weiterhin Pflichtsiege, Schlüsseltechnologien und einen Erben.
- Forschungsgraph mit eindeutigen IDs, Voraussetzungen, Kosten, Forschungsvoraussetzungen (z. B. Bau/Produktion/Entdeckung), Effekten und lokalisierten Texten.
- Prerequisites validieren (keine Zyklen); Effekte und Freischaltungen nachvollziehbar. Keine absichtliche Sackgasse.
- Epochenwechsel ersetzt oder erweitert Rezepte/Transport/Einheitentypen; erhaltene Vermächtnisse und Ausrüstungsprogramme nicht stillschweigend ungültig machen.
- Keine vollständige Selbstentwicklung aller Technologien im ersten Prototyp. Datenmodell genügt, dann kuratieren.

## 7. Militär
**PC-2 · FEST** Der Anführer kämpft selbst im Nahkampf und kann gleichzeitig Truppen führen. Er trifft mit einem gezielten Linksklick. Als Testwert gilt eine Sekunde zwischen Schlägen. [Entscheidung 012](docs/decisions/012-PC2-Flusstal.md) beschreibt die Grenzen des Versuchs.

FEST: taktisch anspruchsvoll, entschleunigt, mit wachsender Komplexität; keine Versorgung.
- Zielgerichtete, ruhige Angriffs- und Bewegungsanimationen. Richtwert ein Angriff pro Sekunde je Kämpfer, konfigurierbarer Testwert, nach Animation/Spieltest anpassen. Simulationsangriff nicht an tatsächliche Bildwiederholrate binden. Klarer Windup/Hit/Recovery, keine unnötigen Hektiksprünge.
- Gegnerisch geführte Einheiten greifen aktiv an. Kampfeinheiten einzeln oder in Gruppen auswählbar; Formation zentral. Vorschlagsformationen Linie, Keil, Block, defensiv; genaue Vor-/Nachteile datengetrieben und getestet. Befehle: Bewegen, Angreifen, Position verteidigen, Rückzug, Formation wählen. Formation an Engstellen kollisionsarm auflösen/wiederherstellen; Einzelbefehl löst Zugehörigkeit kontrolliert.
- Einheitenkategorien und Konter, Gelände, Richtung/Flanke, Reichweite. Wachsende Komplexität von einfachen Nah-/Fernkämpfern zu Fahrzeugen, Luft-/Raumflotten. Die persönlichen Prozentwerte allein lösen keinen militärischen Nachschub aus. Es gibt keine laufende Munitionsversorgung.
- Schaden, HP, Verteidigung, Angriffskadenz und Effektmodifikatoren konfigurierbar. Verwundeten-Rückzug ist ENTWURF, nicht beschlossen. Keine Gewalt gegen fliehende Zivilisten; keine Blut-/Gore- oder brutalen Todesszenen. Verlust lesbar, freundlich animiert.
- Eroberte Gebäude bleiben erhalten. Auf den bisherigen Karten gilt D03. Die geplante Einzelübernahme ist in [Entscheidung 027](docs/decisions/027-Welt-und-Epochen.md) beschrieben.
- Keine Diplomatie mit KI (FEST). Keine Bündnisse/Handelsabkommen/Waffenstillstände als KI-Mechanik. Koop-Zivilisationen sind verbündet.

## 8. Gegner und Schwierigkeit
FEST: dynamische KI baut Wirtschaft auf, expandiert, greift an und verfolgt Persönlichkeit. Beispiele: Expansionist, defensiver Anführer, wirtschaftlicher/Forschungs-Fokus, Taktiker.
- Dieselben Produktions-, Ressourcen-, Bevölkerungs-, Bau-, Sicht- und Kampfregeln wie Spieler; kein verdeckter Rohstoffbonus/Maphack. Leichtere KI verwendet einfachere Entscheidungsprofile und weniger effiziente Strategien; stärkere KI plant effizienter, nicht über künstliche Geschwindigkeit.
- Schwierigkeitsgrad vor jeder Zone wählen, während Zone unverändert. Keine automatische, versteckte Anpassung. Keine individuell einstellbaren KI-Regler als bestätigte Funktion. Profile z. B. Entspannt/Normal/Anspruchsvoll/Meisterstratege (Bezeichnungen ENTWURF).
- KI greift in nachvollziehbaren Phasen an, keine dauernden Angriffswellen ohne Grund. Ankündigung und Lesbarkeit kritischer Ereignisse statt Pause. Fairness-Tests automatisieren.
- Einheitliche Funktionsschnittstelle für Player-, AI- und Netzwerkbefehle.

## 9. Spielerprofil, Familie und Erbfolge

### 9.1 Profil und Figur
**FEST** · Der Spieler wählt zu Beginn einen männlichen oder weiblichen Anführer und gestaltet Gesicht und Körper in einem umfangreichen 3D-Editor. Die Vorschau dient nur der Charaktererstellung. Während des Spiels gibt es keine Außenkamera. Eine kontinuierliche sichtbare Alterung entfällt auch auf dem PC. Im PC-4-Prototyp gibt es keinen natürlichen Tod durch Alter.

**FEST für PC-3** · Ein lokales Profil hat einen Namen und eine Sprache. Jede Partie erhält eine eigene Figur mit Namen, Erscheinung, Bindungen und Aufgaben. Der Tod einer Figur löscht weder das Profil noch andere Kampagnen. Das Solospiel braucht kein Onlinekonto. Fähigkeiten folgen später. Profilweite Statistiken und Merkmalsvererbung bleiben Vorschläge.

**FEST für PC-20a** · Die Erfahrungsleiste gehört zur aktiven Führungsperson. Der Erbe hat einen eigenen Erfahrungsstand. Die Technologien des Volkes stehen ihm weiterhin zur Verfügung. Die Behandlung ungenutzter Punkte bei der Nachfolge ist noch offen.

### 9.2 Persönliche Partnerwahl
**FEST** · Der Spieler wählt selbst eine konkrete Person aus der Bevölkerung. Eine Ehe innerhalb des eigenen Volkes und mit Angehörigen eines anderen Volkes ist möglich. Der Partner wird weder automatisch zugeteilt noch an das Vorhandensein einer fremden Fraktion gebunden. Die Eheschließung begründet keinen diplomatischen Vertrag mit einer gegnerischen KI.

**FEST für PC-3** · Im eigenen Dorf eine erwachsene Person ansprechen. Auch Zugewanderte anderer Herkunft sind wählbar. Nach einer gemeinsamen Lieferung und einer Bauaufgabe können beide einer Ehe zustimmen. Der Weg muss auch in einer Zone mit nur einer Kultur auf beiden Seiten und nach einem Sieg erreichbar bleiben. [Entscheidung 013](docs/decisions/013-PC3-Flusstal.md) beschreibt die erste Umsetzung. Kontakte mit Angehörigen anderer Fraktionen bleiben offen.

### 9.3 Nachfolge und Tod (FEST)
Der Erbe ist eine eigenständige Person in der Siedlung. Bei der Übergabe übernimmt der Spieler genau diese Person mit ihrer Identität. Die Figur des bisherigen Anführers wird nicht umbenannt oder als Erbe kopiert.

| Ereignis | Folge |
|---|---|
| Anführer stirbt mit Erben | Spieler übernimmt den Erben sofort in derselben Zone. Wirtschaft, Gebäude, Forschung und laufende Aufträge bleiben erhalten. |
| Der Nachfolger regiert in derselben Epoche | Er kann erneut einen Partner wählen und selbst einen Erben bekommen. Mehrere Generationen pro Epoche sind möglich. |
| Anführer stirbt ohne Erben | Nur die aktuelle Zone neu beginnen. Bereits abgeschlossene Zonen, frühere Epochen und deren Vermächtnisse bleiben erhalten. |
| Fraktion militärisch besiegt, Anführer lebt | Niederlage speichern und zur Zonenauswahl zurückkehren. |
| Alle Pflichtsiege und Technologien vorhanden, Erbe fehlt | In der aktuellen Epoche weiterspielen und die Nachfolge sichern. |
| Vollständige Voraussetzungen und bestätigter Epochenwechsel | Der bisherige Erbe regiert in der neuen Epoche. Für den nächsten Übergang braucht er einen eigenen Erben. |

**FEST für PC-4** · Beim Tod ohne Erben die Kultur für den neuen Versuch aus den regional zulässigen Optionen wählen. Die militärische Niederlage hat Vorrang und führt mit gespeichertem Ergebnis zur Zonenauswahl. Der Neustart stellt den Eintrittszustand der Zone einschließlich der einmaligen Expedition wieder her. Bereits zugestellte Importe des gescheiterten Versuchs verfallen. Laufende Lieferungen und Altsiedlungen bleiben erhalten. [Entscheidung 014](docs/decisions/014-PC4-Dynastie.md)

**FEST für PC-4** · Nach der Hochzeit kann die Familie mehrere Kinder bekommen. Für jedes Kind treffen die Eltern eine gemeinsame Entscheidung. Die Kinder wachsen im Dorf auf. Der Stammbaum der Partie hält beide Eltern und alle Geschwister über Generationen und Epochen hinweg fest. Bei Tod oder Epochenwechsel übernimmt immer das älteste Kind. Bei einer frühen Übergabe überbrückt ein erzählerischer Zeitsprung die verbleibende Kindheit. Der Erbe tritt die Nachfolge immer als erwachsene Person an. Beim Epochenwechsel reist die bisherige Führung als Familienmitglied ins Niltal.

**FEST für PC-5** · Im Koop übernimmt beim Tod einer Führungsperson deren ältestes Kind. Alle anderen behalten ihre Führung und ihren Fortschritt. Stirbt eine Führungsperson ohne Erben, beginnt die Gruppe die aktuelle Zone gemeinsam neu. Frühere Zonen und ihre Vermächtnisse bleiben erhalten. [Entscheidung 015](docs/decisions/015-PC5-Koop.md)

**OFFEN** · Spätere Ausgestaltung der Kindheitsphase.

### 9.4 Flux (FEST)
Im regulären Solo- und Koop-Spiel entfallen Flux-Siegprämien, Zeitreisen, Upgrades und die dazugehörigen Anzeigen. Es gibt keine Flux-Zahlung für die Nachfolge. Die M3-Mechanik bleibt als technische Vorarbeit für das Endgame erhalten. Zeitpunkt, Funktion und Kosten dort sind OFFEN. Kein käuflicher oder durch Werbung verdienter Flux und keine Zeitreise im PvP.

## 10. Artefakte und PvP-Energie
KONZEPT DES AUFTRAGGEBERS, Details OFFEN: Kampagne/Koop können Artefakte, Waffen, Relikte, Reliquien u. a. vergeben, die Wirtschaft und PvP stärken. Andere PvP-Energie denkbar. PvP-Zeitreise ausgeschlossen.
- Entwurf: optionales, erspielbares Inventar und begrenzte Ausrüstungsplätze; Modifikatoren über Daten; Beispiele +5 % Holzproduktion, +4 % Verteidigung (alle Beispielwerte, keine Balanceentscheidung).
- Gegenstände keine Lootboxen/Pay-to-Win; historische Gegenstände als inspiriert/abstrahiert kennzeichnen, keine falschen Echtheitsbehauptungen.
- Vorschlag „Impuls-Energie“ als alternative, innerhalb einer PvP-Partie verdiente Ressource für temporäre taktische Effekte, kein Zurückspulen. Name, Wirkungen, Meta-Fortschritt nicht beschlossen.
- Vorschlag: freies PvP darf persistente Artefakte zulassen; Ranglisten-PvP nutzt standardisierte Leih-Optionen/Loadout-Budget/gleichwertigen Zugang. Explizite Balanceentscheidung vor Umsetzung; ein Punktelimit allein garantiert keine Fairness.
- Entwurfsdaten und leere Extensionschnittstelle zulässig. Keine endgültigen Artefaktregeln, Einkauf, Ranglisten oder Impuls-Mechanik ohne Bestätigung.

## 11. Expanders: Figuren und Erzählung
FEST: Gemeinschaft von Entdeckern verschiedener Kulturen. Aus einer Epoche bekannte Persönlichkeiten kehren in sehr ähnlicher, passend gekleideter und ausgerüsteter Form zurück. Wiedererkennbare Silhouette, Mimik, Bewegungen; kein Anspruch, historische Menschen lebten jahrtausendelang.
- Rollen (ENTWURF): Erfinder, Entdeckerin, Baumeister, Händlerin, Krieger. Konkrete Namen, Aussehen, kulturelle Zuordnung, Rollenbezug und Stimmen offen.
- Figuren begleiten Übergänge, optional als Erzähler. Wiederkehrende Erzählfiguren sind von den tatsächlich gespielten Generationen zu unterscheiden. Allgemeine Siedler bleiben eigenständige Arbeitskräfte. Repräsentation unterschiedlicher Kulturen respektvoll und nicht stereotyp.
- Kunst und Animation eigenständig. Keine fremden Figuren, 1:1 Kostüme, Medien oder Textübernahmen.

## 12. Historische Übergangsfilme (FEST)
Zwischen Epochen Filme, die relevante historische Figuren, Ereignisse und Nationen/Kulturen der abgeschlossenen mit der kommenden Epoche in Verbindung setzen. Kein reines Fortschrittsranking. Beachtliche Errungenschaften, Alltagsgeschichte, unterschiedliche geografische Entwicklungen, Technologie und Kontext. Dokumentarische Fakten und fiktive Expanders klar unterscheidbar. Nicht behaupten, fiktive Charaktere hätten reale Erfindungen gemacht.
- Stil: liebevoll animiert im Spielstil, ruhiger dokumentarischer Erzähler DE/EN, Untertitel, barrierearm. ENTWURF: Chronik mit erneutem Abspielen übersprungener/abgeschlossener Filme; Skip/Replay ohne Fortschrittsverlust.
- Redaktion: je Film Storyboard, Faktenliste, Belege mit Quellen/Datum, Herkunft der Medien und Lizenz; Historiker-/Redaktion-Prüfung vor Veröffentlichung. Rechteprüfungen für Bilder, Stimmen, Musik und Material; nur eigene, lizenzierte oder rechtssicher gemeinfreie Assets.
- Content vom Code trennen, Video/Timeline optional streamen oder paketieren; Offline-Basiskampagne darf bei fehlendem Film nicht unspielbar sein. Download-/Offlinepaket und Gerätespeicher begrenzen.
- Keine finale Filmserie im Prototyp. Text/Storyboard-Platzhalter und Testübergang.

## 13. Grafik, Animation, Kamera
FEST: detailliertes, stilisiertes 3D, liebevoll/niedlich, organisch und übersichtlich. Abgerundete Formen, weiche Lichtführung, farblich differenzierte Regionen. Figuren, Werkzeuge, Eingänge und Bauplätze müssen aus Augenhöhe gut erkennbar sein. Verzicht auf fremde UI-Layouts und Grafikreproduktion.
- **FEST ab PC-15** · Gebäude sind nicht begehbar. Fassaden, Materialien, Kleidung, Gesichter, Licht und Animationen werden detaillierter. Interaktion, Arbeit und Übergaben finden an erreichbaren Stellen vor den Gebäuden statt.
- Die Kamera bleibt ab der Steinzeit bei der gesteuerten Person. Man bewegt sich zu Fuß, führt selbst Arbeiten aus oder erteilt Befehle. Weder ein Kartentisch noch ein Dialog öffnet eine frei steuerbare Übersicht. Befehle übernehmen nur legitim bekannte Informationen. Keine Umschaltung auf einen Arbeiter oder eine Strategiekamera.
- Im Endgame kann der Spieler selbst ins Cockpit steigen, das Schiff steuern, fremde Welten erkunden, Ressourcen erschließen, begehbare Stationen und Kolonien errichten und Handelsrouten betreiben. Ein- und Aussteigen wechseln den Bedienkontext innerhalb derselben Spielwelt und Spieluhr.
- Animationen: gezielte ruhige Bewegungen, Arbeit, Transport, Natur, Angriffsintervall Richtwert 1 s. Lesbarer Kampfeffekt ohne brutale Gewalt. VFX und Licht nie hektisch/blendend. Option für geringere Kamerabewegung, Sichtbarkeit/lesbare Symbole.
- Originale Assets, konsistentes Styleguide. URP, LODs, Instancing/Pooling, abgestufte Texturauflösungen; technische Details siehe Architektur. Prototyp: einfache original primitive Assets als Platzhalter, keinen finalen Kunststil vortäuschen.
- Landschaft und Wetter als Atmosphäre; kein akustisch/visuell überfordernder Dauerbetrieb. Wettereffekte in Wirtschaft sind offen.

## 14. Audio
FEST: musikalische Ruhephasen. Umgebungsgeräusche ändern sich durch Ort und Geschehen. Musik nicht ständig dynamisch umschalten; passende Stücke, wenn etwas Neues anfängt (Entdeckung, neue Zone/Epoche o. ä.); wenn länger nichts Neues anfängt, Musik nach einer konfigurierbaren Weile wiederholen. Ruhige Ereignis-Priorisierung/Cooldown; häufige Mikroereignisse lösen keine permanente Musik aus. Keine hektische Kampfmusik.
- Originale/lizenzierte Titel je Epoche; nicht bestehende Soundtracks nachbilden. Natur, Werkstätten, Geräte, Schritte, Stimmen, ruhige stilisierte Kampftöne. Mixergruppen getrennt regelbar (Musik, Umgebung, Figuren, Kampf, UI), Entwurfsstandard.
- Räumliches Audio an der Spielfigur ausrichten und sinnvoll begrenzen (gleichzeitige Stimmen, Distanz, Anzahl). Pause zwischen Titeln mit einstellbaren Intervallen.
- Kein endgültiger Soundtrack im Prototyp; Platzhalter stumm oder original/freigegeben. Keine geschützte Musik aus externen Quellen.

## 15. Bedienung und UX
**FEST** · Maus und Tastatur auf Windows. Auswahl einzelner Personen, Gruppen und Formationen aus der Ich-Perspektive. Keine Bedienelemente für Pause, Spieltempo oder eine zweite Kamera.

**ENTWURF für die Bedienung**

| Eingabe | Zweck |
|---|---|
| WASD und Maus | Gehen und umsehen |
| E | Angezeigte Interaktion, etwa sprechen, aufnehmen, abgeben oder einsteigen |
| B | Bauen mit einer Vorschau am anvisierten Ort |
| Linke Maustaste | Angezeigte Arbeit oder Platzierung bestätigen |
| Rechte Maustaste | Vorschau abbrechen oder zurück |
| Tab | Aufträge, Bestände und Forschung einsehen |
| Escape | Aktuellen Dialog schließen oder Einstellungen öffnen, Spielzeit läuft weiter |

Die Anzeige nennt Ziel, Tätigkeit, benötigtes Werkzeug und gegebenenfalls den Grund einer Ablehnung. Im Dialog löst ein Klick keine Weltaktion aus. Ein Auftragsbuch oder später ein Kartentisch kann die Verwaltung entfernter Siedlungen erleichtern. Die Kamera bleibt an der Figur. Kritische Meldungen sind auch ohne Farbe verständlich. Einstellbare Empfindlichkeit, Tastenbelegung, Schriftgröße, Untertitel und reduzierte Kamerabewegung sind Testziele.
- Deutsch und Englisch ab erstem Release; keine hartcodierten Strings, Pseudo-Lokalisierung testen, Region/Plural/Einheiten; Sprache frei umstellbar.
- Bei technischem Fokusverlust und Beenden im Offline-Solo sicher speichern und die Simulation anhalten. Nach Rückkehr ohne nachgeholte Echtzeit fortsetzen. Dialoge, Bauvorschau und Verwaltung sind keine technische Unterbrechung. Im Koop läuft die Welt auf dem Host weiter.
- Einführung über eine nützliche Aufgabe, zunächst selbst arbeiten, dann delegieren, den Weg der Ware verfolgen und eine Siedlung führen.

## 16. Modi/Reihenfolge (FEST)
1. Kampagne und Koop als erste Produktpriorität. Entwicklungsreihenfolge: lokaler Steinzeit-Vertikalschnitt, dann Netz-Prototyp, dann Kampagne/Koop ausbauen.
2. PvP (keine Zeitreisen; optional neue Energie/Artefakte offen).
3. Freies Spiel und Sandbox. Freies Spiel: prozedurale Karten, Einstellungen; Sandbox: entspanntes kreatives Bauen ohne Gegner/Druck. Genaues Feature-Set offen.
**Koop** · Zwei bis vier Menschen einschließlich Host, höchstens drei Verbündete pro Person und bis zu vier KI-Gegner. Getrennte benachbarte Zivilisationen, je eigene Wirtschaft, Truppen und Forschung. Gemeinsamer Sieg und Aufbruch, individuelle Expeditionsladungen. Warenhandel, Wiederbeitritt und Host-Wiederherstellung gemäß [D06](docs/decisions/008-Coop.md), ausgenommen die frühere Flux-Regel. Ein lokaler Dialog hält die Welt anderer Spieler nicht an.

## 17. Vertrieb und Onlinefunktionen
**FEST** · Windows zuerst. Der Solomodus bleibt offline ohne Kontozwang spielbar. Keine käuflichen Spielvorteile oder Werbepflicht. Onlinefunktionen bleiben freiwillig.

**ENTWURF** · Steam als angestrebter Vertriebskanal, werbefreier Einmalkauf als Option. Das frühere Mobilmodell mit Werbung und Freischaltkauf ist keine Vorgabe für den Windows-Prototyp. Geschäftsmodell, Preis, Early Access und Freigabe zur Veröffentlichung stehen aus. Keine Store-, Werbe-, Zahlungs- oder Cloud-Integration im ersten PC-Test.
- Optionale Konten, Cloud-Abgleich und Online-Koop separat planen. Bei Konflikten lokale Stände sichern und eine nachvollziehbare Auswahl bieten.
- Daten minimieren, Zugriffs- und Löschwege, Kosten, Rechte und Altersfragen vor einer Veröffentlichung prüfen. Keine vertraulichen Schlüssel im Client.

## 18. Entscheidungen und offene Fragen
| ID | Entscheidung | Spätestens |
|---|---|---|
| D01 | Tod ohne Erben setzt nur die laufende Zone zurück. Regionale Kultur neu wählen. Militärische Niederlage hat Vorrang, Ergebnis behalten und zur Zonenauswahl | PC-4 fest |
| D02 | PC-9 im Flusstal gemäß [Entscheidung 021](docs/decisions/021-PC9-Familien.md). Zwei Plätze je Hütte, Reservierung bei Geburt, drei Dorftage bis zur Arbeit. | Zufallsintervall im freien Spiel prüfen. Frühere Prototypen behalten ihre bisherigen Regeln. |
| D03 | Bisherige Karten gemäß ADR 005. Geplante Regionen mit Militärtürmen, Pionieren und Einzelübernahme aller Gebäude für den Zonensieg gemäß ADR 027 | PC-17 und PC-18 fest, Einzelwerte offen |
| D04 | Übergabe und Reserve gemäß ADR 007. Expedition einmalig, zugestellte Importe verfallen beim Neustart, laufende Lieferungen bleiben erhalten | PC-4 fest |
| D05 | Artefakte, Slots, Effekte, PvP-Fairness und Impuls-Energie | vor Artefakt- oder PvP-Produktion |
| D06 | Koop gemäß ADR 008 ohne regulären Flux. Nachfolge durch das älteste Kind je Platz. Bei Tod ohne Erben gemeinsamer Neustart der aktuellen Zone mit Erhalt der früheren Zonen | PC-5 fest |
| D07 | Ausschließlich aktive Ego-Perspektive bis ins Cockpit | entschieden, ersetzt den Kamerawechsel |
| D08 | PC-Vertriebsmodell, Preis, Steam, Early Access, Konto und Cloud | vor Dienstintegration oder Vertrieb |
| D09 | Geräte-Mindestanforderungen, Ziel-Framerate, dargestellte/aktive Einheiten, Qualitätsstufen | technische Performance-Spikes |
| D10 | Marken-/Storeverfügbarkeit LUMEN, Gesamtumfang/Releases, historische Filmredaktion | vor Markteinführung |
| D11 | Slogan (bewusst offen, nicht selbst erfinden) | falls Auftraggeber ihn festlegt |
| D12 | Historische Epochengrenzen/Karten/Biografien und Fiktion | Content-Produktion |
| D13 | Automatisches Sichern und Anhalten im Offline-Hintergrund | Windows-Fokuswechsel testen |
| D14 | PC-2 mit eigenem Nahkampf und Truppenbefehlen, vorläufig eine Sekunde zwischen Schlägen. Detailwerte, Forschungsgraph, Balance und visuelle Prioritäten weiter testen | kontinuierliche Tests |
| D15 | [Prozedurale Kampagnenregionen](docs/decisions/027-Welt-und-Epochen.md) bei festgelegter Geschichte. Qualitätskriterien vor der ersten generierten Region prüfen. Regeln für freies Spiel und Sandbox bleiben offen. | Generator vor PC-16, weitere Modi später |
| D16 | Erfahrung nur aus eigener Arbeit je Führungsperson. Ein Punkt je Level, sofortige Freischaltung bei erfüllten Voraussetzungen, Wissen bleibt beim Volk. Zonen-Neustart stellt Eintrittsstand wieder her. | PC-20a, Stufenschwellen und ungenutzte Punkte bei Nachfolge offen |
| D17 | Partnerwahl und Ehe gemäß PC-3. Mehrere Kinder, ältestes Kind als Erbe und fortlaufender Stammbaum, Kindheit im Dorf, frühe Nachfolge durch Zeitsprung. Bisherige Führung reist mit, kein natürlicher Alterstod im Prototyp | PC-4 fest |
| D18 | Mitteleuropäisches Flusstal mit belegten jungsteinzeitlichen Nachbarkulturen. Weitere Szenarien, Kulturentwicklung und alternative Siegbedingungen bleiben offen | vor weiterem Kampagnenausbau |
| D19 | Verwendung von Flux im Endgame | vor Aktivierung |

Bei Konflikten mit dem historischen Startauftrag gelten die in [Entscheidung 010](docs/decisions/010-PC-Ego.md) dokumentierten Änderungen. Die offenen Fragen blockieren jeweils nur die betroffene Funktion.
