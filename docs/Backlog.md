# Backlog

## Aktueller Stand · Windows und Ego-Perspektive

- [x] M6 vom Auftraggeber abgenommen. M7 nach dem isolierten Raumfahrtversuch angehalten. Die bisherige Kameraregel wird ersetzt.
- [x] [Spieldesign](../LUMEN_Game_Design_Document.md), [Entwicklungsplan](../LUMEN_Technik_und_Entwicklungsplan.md) und [Entscheidung 010](decisions/010-PC-Ego.md) auf das neue Ziel ausrichten.
- [x] [Windows-Vorprüfung](test-reports/PC-Plan.md) für Editor, URP-Profil, Input System und x64-Playerdateien durchführen.

### PC-1 · Erste Holzlieferung im Flusstal (zur Abnahme)

- [x] [Eigene Szene](../Assets/Scenes/RiverCampPC1.unity) mit steuerbarer Person und einem Bewohner. Gemeinsame Reservierung, Abholung und Ablieferung über [ResourceTransfer](../Assets/Lumen/Simulation/ResourceTransfer.cs).
- [x] Ziel aus der Ego-Perspektive anvisieren. Entfernung und Eingabe prüfen. Holz selbst vom Stapel zum Lager tragen.
- [x] Dieselbe Lieferung delegieren und mit identischem Anfangsbestand die Bilanz beider Wege vergleichen.
- [x] Letzte Einheit, Abbruch vor und nach Abholung, volles Lager, doppelte Ablieferung und Wiederaufnahme nach Schreibfehler testen.
- [x] Deutsche und englische Anzeigen, durchlaufende Uhr im Auftragsfenster, Tastensperre für Weltaktionen und Sicherung beim Fokuswechsel.
- [x] Windows-x64-Testbuild mit der einzelnen Flusstal-Szene erstellt und im Hintergrund mit DirectX 11 gestartet.
- [ ] Persönliche Abnahme der Bedienung und des Spielgefühls durch den Auftraggeber.

[Entscheidung 011](decisions/011-PC1-Flusstal.md) · [Prüfbericht](test-reports/PC-1.md)

### PC-2 · Steinzeitsiedlung im Flusstal (abgenommen)

- [x] [D01, D02 und D14 für PC-2](decisions/012-PC2-Flusstal.md) festhalten. Militärische Niederlage, Tod ohne Erben und Sieg getrennt behandeln.
- [x] [Spielszene](../Assets/Scenes/ValleyFrontPC2.unity) mit Ego-Steuerung, Sichtprüfung, Bauvorschau, Bewohneraufträgen, Versorgung der Werkstatt, Forschung und Ausbildung.
- [x] Nahkampf des Anführers, Gegenangriffe, Einzel- und Gruppenbefehle, vier Formationen und aktive KI.
- [x] Eigene Sicherungen, Fokuswechsel, Sieg, militärische Niederlage und Rückkehr zur Zonenauswahl automatisiert prüfen.
- [x] PC-2 vom Auftraggeber abgenommen. [Prüfbericht](test-reports/PC-2.md)

### PC-3 · Menschen im Flusstal (zur Abnahme)

- [x] [D16, D17 und D18](decisions/013-PC3-Flusstal.md) für das Schweizer Mittelland eingrenzen und die historische Einordnung belegen.
- [x] [Eigene Szene](../Assets/Scenes/RiverPeoplePC3.unity) mit lokalem Profil, deutscher und englischer Anzeige, drehbarer Vorschau und Figur je Partie.
- [x] Beide Dörfer aus derselben Liste besetzen, getrennte Bestände erhalten und unzulässige Kombinationen ablehnen.
- [x] Erwachsene persönlich ansprechen, Holz übergeben, Bank errichten und gegenseitige Zustimmung zur Ehe einholen. Einheimische und Zugewanderte berücksichtigen.
- [x] Fortsetzung und fehlerhafte Sicherungen prüfen. [Prüfbericht](test-reports/PC-3.md)
- [ ] Persönliche Abnahme der Figurengestaltung und Partneraufgaben.

### PC-4 · Familie und Aufbruch ins Niltal (abgenommen)

- [x] [D01 und D04](decisions/014-PC4-Dynastie.md) um die regionale Kulturwahl nach dem Tod ohne Erben, Vorrang der militärischen Niederlage und Behandlung von Importen ergänzen.
- [x] [Eigene Kampagnenszene](../Assets/Scenes/RiverDynastyPC4.unity) mit Familie, Reise, Chronik und Exportfreigaben. Beide Steinzeitzonen gegen die KI gewinnen und Forschung nach dem Sieg prüfen.
- [x] Die Führung nach einem tödlichen Treffer am Aufenthaltsort des Erben übernehmen. Ladung, Aufträge, Material und Forschung erhalten.
- [x] Expedition, Wiederherstellung nach Schreibabbruch, regionale Neustarts, volles Ziellager und Übergang ins Niltal prüfen. [Prüfbericht](test-reports/PC-4.md)
- [x] D17 mit Kindheit im Dorf, früher Nachfolge per erzählerischem Zeitsprung und mitreisender bisheriger Führung umsetzen. Drei Generationen in einer Zone prüfen.
- [x] Windows-x64-Build mit einer Szene erstellen und 16 Sekunden im Hintergrund starten.
- [x] Mehrere Kinder je Ehe, Nachfolge durch das älteste Kind, Namenseingabe, grafischer Stammbaum mit Geschwistern und beiden Eltern. Alte PC-4-Daten auf das zweite Speicherformat übertragen.
- [x] PC-4 mit Stammbaum, Nachfolge und Epochenwechsel vom Auftraggeber abgenommen.

### PC-5 · Verbündete im Flusstal (abgenommen)

- [x] [D06](decisions/015-PC5-Koop.md) fortschreiben. Ohne Erben beginnt die Gruppe die aktuelle Zone gemeinsam neu. Mit Erben übernimmt nur die betroffene Person die nächste Generation.
- [x] Getrennte Führung und Eigentumsrechte für zwei bis vier Plätze. Warenhandel, Verbindungsabbruch und Wiedereinstieg mit der richtigen Person lokal testen.
- [x] Einzelne Ladungen, gemeinsamen Aufbruch, Erbfolge, gruppenweiten Neustart und Wiederherstellung nach Schreibfehlern prüfen. [Prüfbericht](test-reports/PC-5.md)
- [x] Unity-Spielmodus mit lokalem TCP-Gast und Fokuswechsel prüfen. Windows-x64-Build starten und Laufzeitdateien für den zweiten Rechner als ZIP bündeln.
- [x] Beim Laden auf alle Gäste warten und die Figuren in der Lobby anzeigen. Wiedereinstieg, Handel und gemeinsames Laden mit [zwei, drei und vier Windows-Prozessen](../tools/Test-PC5-Windows.ps1) auf einem Rechner prüfen.
- [x] Antwortzeit und Lobbybelegung anzeigen. Bei zwei bis vier Plätzen den Testhost mit offener Lieferung beenden und die Wiederherstellung in einem neuen Prozess prüfen.
- [x] PC-5 vom Auftraggeber abgenommen. [Checkliste für zwei PCs](PC5-LAN.txt) für spätere Netztests beibehalten. Keine separate Messreihe auf zwei Geräten dokumentiert.

### M6 · Niltal auf Windows (Ausbau)

- [x] Kupfer und Zinn als unerschöpfliche Quellen festgelegt. Eine Einheit je Abholung, Transport zum Lager und getrennte Bestände für beide Seiten.
- [x] Persönliche Abholung, delegierte Arbeit, Nachschub für die KI, Guss und Handel im Niltal prüfen. [M6 auf Windows](test-reports/M6-PC.md)
- [x] Persönliche Chronik, Forschung nach einem Sieg und Wiederherstellung laufender Transporte testen.
- [ ] Bedienung und Balance des neuen Niltals in einer vollständigen Windows-Partie abnehmen.

### PC-6 · Größeres Flusstal im Solospiel

- [x] Zwei Ufer, zwölf Gebiete und drei Übergänge in einer zusammenhängenden ersten Zone anlegen.
- [x] Trampelpfade aus tatsächlicher Bewegung in beliebiger Richtung bilden. Gras und Boden zeigen die Nutzungshäufigkeit.
- [x] Sichtgrenzen berücksichtigen und Spuren im separaten PC-6-Spielstand sichern.
- [ ] Im freien Spiel Weglesbarkeit, Orientierung und Marschzeiten bis zum Zonensieg abnehmen. [Prüfbericht](test-reports/PC-6.md)
- [x] Natürliche Pfade bei Nichtnutzung zuwachsen lassen. Befestigte Erdwege nach Erforschung der Steinwerkzeuge für ein Holz und einen Stein je drei Meter ermöglichen.
- [x] Sichtbare Wege in die Wegwahl einbeziehen und diagonale Schritte an belegten Bauplätzen und Ufern sperren.
- [x] Im Flusstal hügeliges Gelände und sichtbaren Abbau von Holz, Steinen und Nahrung darstellen.
- [ ] Übertragung auf weitere Karten und Koop festlegen. Schotter, Pflaster und Asphalt je nach späterer Epoche mit eigenen Technologien und Kosten ausarbeiten.

### PC-7 · Landschaft und Vegetation

- [x] Mischwald, Bergketten, Weiden und Uferbewuchs im ersten Flusstal gestalten.
- [x] Holzvorkommen und Baumstümpfe an den Abbau und die Sichtbarkeit koppeln.
- [x] Wiesen mit Wildblumen, Wind, Schatten und entfernungsabhängiger Darstellung ergänzen. Straßen und Spuren beibehalten.
- [x] Wasser mit Strömung und flachen Uferbereichen darstellen.
- [ ] Sicht auf Personen, Wege und Brücken in einer Windows-Partie abnehmen und die Leistung auf dem Gaming-PC messen. [Prüfbericht](test-reports/PC-7.md)

### PC-8 · Dorfleben

- [x] Freie Bewohner treffen sich, ruhen aus und gehen zur eigenen Hütte oder zum Lager. Arbeit hat Vorrang, auch bei der KI.
- [x] Bewohner mit Abstand am Lagereingang aufstellen. Arbeitsbewegungen und getragene Waren darstellen.
- [x] Dorfübersicht mit **N**, Tätigkeit, Ladung und Zugang zur Auftragswahl auf Deutsch und Englisch.
- [ ] Bedienung und Ablauf im freien Windows-Spiel abnehmen. [Prüfbericht](test-reports/PC-8.md)

### PC-9 · Familien der Bewohner im Flusstal

- [x] Zwei freie Wohnplätze je neuer Hütte. Heranwachsende Kinder im Dorf vor Zuzug berücksichtigen. Keine feste Kinderzahl je Paar. [Entscheidung 020](decisions/020-PC8-Dorfleben.md)
- [x] Begegnungen unterwegs, Herzen, zufällige Platzvergabe, drei Dorftage Kindheit und Wohnraum statt fester Obergrenze. [Entscheidung 021](decisions/021-PC9-Familien.md)
- [x] Für jede neue Flusstal-Partie eine eigene Zufallsfolge starten. Beim Speichern und Laden die Termine und den Zufallszustand beibehalten.
- [x] Haushalte und Wohnplätze mit stabilen Personen-IDs, Speicherübernahme und gemeinsamen Tests für Spieler und KI umsetzen. Nachfolge der Führung getrennt halten.
- [ ] Im freien Windows-Spiel die Erkennbarkeit der Herzen, den Rhythmus des Zuzugs, die Auswahl bei mehr als zehn Personen und das Verhältnis von Wohnraum zu Arbeit abnehmen. [Prüfbericht](test-reports/PC-9.md)

### PC-10 · Hüttenbau aus der Ego-Perspektive

- [x] [Bauablauf und Besitzerwechsel](decisions/022-PC10-Huettenbau.md) für neue Hütten auf beiden Seiten der ersten Solo-Zone festlegen.
- [x] Material reservieren, von einem Erwachsenen liefern lassen und den Wohnraum erst bei Fertigstellung freigeben.
- [x] Bauphasen darstellen, Mitarbeit mit **E** ermöglichen und den Bau nach Loslassen autonom fortsetzen.
- [x] Speichern, Übernahme vor und nach der Lieferung sowie Fortsetzung durch die neue Seite prüfen.
- [ ] Baugeschwindigkeit, Reichweite, Sicht auf die Baustelle und Verständlichkeit der Anzeige im freien Windows-Spiel abnehmen. [Prüfbericht](test-reports/PC-10.md)

### PC-11 · Werkstatt und Kaserne im Flusstal

- [x] [Bauphasen der Hütte](decisions/023-PC11-Werkstatt-Kaserne.md) auf beide Gebäude und beide Seiten der ersten Solo-Zone übertragen.
- [x] Material getrennt reservieren, anliefern und bei Eroberung nach Lieferstatus behandeln.
- [x] Fortschritt und Mitarbeit mit **E** anzeigen. Werkzeugproduktion und Ausbildung erst in fertigen Gebäuden erlauben.
- [ ] Im freien Windows-Spiel Bauzeit, Erkennbarkeit der Gebäude und den Übergang zur ersten Ausbildung abnehmen. [Prüfbericht](test-reports/PC-11.md)

### PC-12 · Außenposten und Gebietserweiterung

- [x] [Regeln für beide Außenposten](decisions/024-PC12-Aussenposten.md) für die erste Solo-Zone festhalten.
- [x] Neutrale Nachbarsektoren exklusiv reservieren. Rohstoffe, Gebäude und weitere Expansion erst bei Fertigstellung freigeben.
- [x] Fundament, Gerüst, Plattform und fertige Türme aus Augenhöhe zeigen. Mitarbeit, Materiallieferung und automatische Arbeit für beide Posten übernehmen.
- [x] Konkurrierende Aufträge, Übernahme durch Truppen, KI-Ausbau, Speichern und militärische Wirkung prüfen.
- [ ] Im freien Windows-Spiel Erkennbarkeit der Reservierung und den Weg vom Start zur ersten Gebietserweiterung abnehmen. [Prüfbericht](test-reports/PC-12.md)

### PC-13 · Holz schlagen und Stein abbauen

- [x] [Persönliche Arbeit im Flusstal](decisions/025-PC13-Rohstoffabbau.md) mit Steinaxt, Steinpickel und Fortschrittsanzeige umsetzen.
- [x] Treffer, fallende Bäume und Abbaustufen an den vorhandenen Simulationszustand koppeln.
- [x] Reservierung, Abbruch, Fortsetzung nach Laden, letzte Einheit und einmalige Lagerbuchung prüfen.
- [ ] Im freien Windows-Spiel Reichweite, Werkzeugbewegung, Lesbarkeit und Wechsel zur getragenen Ladung abnehmen. [Prüfbericht](test-reports/PC-13.md)

### PC-14 · Beeren, Fisch und Fleisch

- [x] [Drei Nahrungsarten](decisions/026-PC14-Nahrung.md) mit getrennten Beständen und gemeinsamer Lagergrenze einführen.
- [x] Beerenpflücken, Fischspeer und Jagdbogen mit **E** aus der Ego-Perspektive bedienen.
- [x] Hirsche beim Grasen, Aufschauen und Ausweichen zeigen. Fische schwimmen im Schwarm. Tierbewegungen unterbrechen keine Aufträge.
- [x] Reservierung, Entnahme, Erholung, Verbrauch, Ladung und Übernahme älterer Spielstände abbilden.
- [x] Mit **I** freie, reservierte und eingehende Mengen je Sorte, nächste Entnahme und bekannte Fundorte anzeigen. Ladungen bei Bewohnern unterscheidbar machen.
- [x] Einen Windows-Test für den Weg vom Start über die Errichtung eines Außenpostens bis zum Fischfang und zur Rückkehr ins Lager ergänzen.
- [ ] Im freien Windows-Spiel Zielerkennung am Ufer, Jagdbogen und Lesbarkeit der Bestände abnehmen. [Prüfbericht](test-reports/PC-14.md)

### Anschließende Etappen

**PC-17 abgenommen. PC-18 umgesetzt. PC-19 im Solo-Spiel zur Abnahme. Ab PC-20 Entwurf.** [Entscheidungen, offene Detailfragen und Prüfplan](decisions/027-Welt-und-Epochen.md). Jeder Schritt braucht eine eigene Freigabe. Die Abnahmespalte beschreibt künftige Prüfungen.

| Etappe | Was du spielen kannst | Woran wir die Etappe abnehmen |
|---|---|---|
| PC-15 · [Wald, Ufer und Dorf](test-reports/PC-15.md) | Vom Dorf durch einen begehbaren Wald zum Fischgrund. Stilisierte 3D-Umgebung mit feinen Materialien, Fassaden, Licht, Gesichtern, Kleidung und sichtbaren Handgriffen. Gebäude bleiben geschlossen. | Wege, Arbeitsplätze und Übergaben von außen testen. Werkzeuge und Ladung aus Augenhöhe erkennen. Dieselbe Strecke bei niedriger und hoher Detailstufe (F8) messen. |
| PC-16 · [Neue Flusstäler](test-reports/PC-16.md) | Rund 600 Meter von Rand zu Rand in etwa zwei Minuten auf direktem Weg. Gelände, Übergänge, Ressourcen und Startorte variieren. Den Kartenwert teilen. | Dieselbe Welt aus demselben Kartenwert und passender Version nachbilden. Gelände nach Niederlage und Tod ohne Erben erhalten, beide Dörfer und Vorkommen neu verteilen. Fischfang, Expansion und Rückwege für beide Seiten prüfen. |
| PC-17 · [Grenzen und Pioniere](test-reports/PC-17.md) | Das Hauptlager beansprucht das Startgebiet. Pioniere und Militärtürme erweitern das Land. Zivilposten unterstützen die Pioniere. | Zivilposten allein verändert keine Grenze. Wappen, Hervorhebung, Anschluss und Hindernisse prüfen. Bauvorschau, Abbau und KI stimmen überein. |
| PC-18 · [Gebäude einnehmen](test-reports/PC-18.md) | Anführer und Soldaten nehmen Gebäude einzeln ein. Dauer je Gebäudetyp, bei Gegenwehr ruht der Fortschritt. Nur Gebäude und Grundfläche wechseln den Besitzer. | Nach militärischem Sieg über den letzten Gegner zwei übrige Hütten einzeln übernehmen. Erst die zweite löst den Zonensieg aus. Nachbarland, Flucht, Lieferungen und Laden zwischen beiden Einnahmen prüfen. |
| PC-19 · [Hochland und Rückweg](test-reports/PC-19.md) | Über einen Regionsausgang ins Hochland reisen. Andere Hänge, Vegetation, Bauformen und Engpässe erkunden. Zum ersten Dorf zurückkehren. | Beim Rückbesuch sind Wege, Gebäude, Familie und Grenzen wiedererkennbar. Ein laufender Export erreicht sein Ziel genau einmal. Speichern während des Übergangs prüfen. |
| PC-20a · Erfahrung und Wissenschaft | Nur eigene Arbeit der Führungsperson füllt die Erfahrungsleiste. Pro Level gibt es einen Punkt. Bei erfüllten Voraussetzungen schaltet ein Punkt eine Technologie sofort frei. | Persönlich mahlen und delegieren vergleichen. Übergabe an den Erben mit eigenem Erfahrungsstand und Wissen des Volkes prüfen. Zonen-Neustart stellt Erfahrung, Level, Punkte und Forschung vom Eintritt wieder her. |
| PC-20b · Automatischer Warentransport | Expanders transportieren alle Waren selbstständig zwischen Quellen, Arbeitsplätzen, Lagern und Baustellen. Lebensmittel separat lagern. Portionen und Sättigung unterscheiden. | Dieselbe Ware bleibt bei Abbruch, vollem Lager und Nachfolge genau einmal vorhanden. Alte Vorräte, Baustellen, Metalle und Lebensmittelsorten prüfen. |
| PC-20c · Feldanlage und Ernte vorbereiten | Die automatische Feldanlage am Bauernhof und die Getreidetransporte für das Niltal vorbereiten. | Zwei Ernten ohne manuelle Feldplatzierung oder Saatgutbestand prüfen. Fehlende Ackerfläche als Engpass anzeigen. Bauernhöfe in der Steinzeit ausschließen. |
| PC-20d · Bedürfnisse und Lebensbalken | Zufriedenheit aus Sättigung, Durst, Wärme und Umgebungsästhetik berechnen. Bei akutem Mangel unterbrechen Bewohner die Arbeit. Die Führungsperson erhält Warnungen. Lebensbalken aller Lebewesen bei Mouseover oder Auswahl per Mausklick anzeigen. Wird ein sichtbarer verbündeter Soldat getroffen, erscheint sein Lebensbalken automatisch. | Die Gewichtung 20/20/30/30 mit umgekehrtem Durstwert prüfen. 33 % Mehrverbrauch bei Soldaten, Selbstversorgung, unterbrochene Lieferungen, Folgetreffer, Abwahl, Sichtverlust, Nachfolge und Wiederbeitritt prüfen. |
| PC-21 · Bronzezeit im Niltal | Mit dem ältesten Kind aufbrechen und einen Bauernhof bauen. Bewohner legen Felder an. Am Feuer ergeben ein Getreide und ein Wasser eine Portion Brei, ohne zusätzliches Holz. | Erbfolge, Ernte, Metallförderung und Rückbesuch prüfen. Expanders nutzen je nach Erreichbarkeit Ufer oder Brunnen. Beide Wege, eine Sperre und das Laden während der Wasserlieferung prüfen. |
| PC-22 · Gemeinsame Regionen | Gemeinsam dieselbe erzeugte Welt besiedeln, Grenzen benachbarter Verbündeter erkennen und Waren austauschen. | Zwei bis vier Menschen mit getrennten Siedlungen und bis zu vier KI-Gegnern. Nach Wiederbeitritt dieselbe Karte, korrekte Sicht und Bestände. Gemeinsamen Neustart ohne Erben und Übergang ins Niltal prüfen. |
| PC-23 · Eisenzeit | Nach dem Niltal aus mehreren historisch plausiblen Reisezielen wählen. Eine neue Generation erschließt die erste Eisenproduktion. | Jede Route von der Wahl bis zum erreichbaren Sieg durchspielen. Region, Kontakte und Übergangstext in DE/EN prüfen. |
| PC-24 · Antike | Eine eigenständige Epoche mit ausgebauten Städten, Straßen und Handel erproben. | Eigenen Übergang aus der Eisenzeit und eine neue Warenkette prüfen. Parallel laufende Lieferungen und die Rückkehr in frühere Regionen testen. |
| PC-25 · Mittelalter | Vollständige Brotkette mit Windmühle, Brunnen und Bäckerei. Ein Getreide ergibt ein Mehl. Ein Mehl, ein Wasser und ein Holz ergeben ein Brot. | Nachfolge und Freischaltung prüfen. Ein Expander schöpft und liefert je Backvorgang eine Einheit Wasser. Bauholzreservierungen, fehlende Zutaten, getrennte Lagerung und Sättigung prüfen. Für höherwertige Rezepte oder Aufgaben reserviertes Brot bleibt geschützt. |

Die Koop-Bedingungen fließen ab PC-16 in die Kartenprüfung ein. PC-22 ist die gemeinsame Spielprüfung. Weitere Epochen benötigen diese Prüfung jeweils auch im Koop. M7 mit Cockpit und Raumhandel ruht weiterhin. D19 bleibt vor jeder Nutzung von Flux zu klären.

## Frühere Prototypen und Prüfungen

Die folgenden Einträge M0 bis M6 dokumentieren frühere Anforderungen und Teststände. Mobile Prüfungen sind zurückgestellt. Alte Kamera-, Flux- und Neustartregeln werden durch Entscheidung 010 eingegrenzt.

## M0 · Projektbasis

- [x] Bestand prüfen, Git lokal auf main initialisieren und Originaldokumente erhalten.
- [x] Architekturentscheidungen und Prüffälle festhalten.
- [x] Android als erstes Ziel festlegen. Die Prüfung von iOS ist für M0 optional.
- [x] Unity 6000.7.1f1 und die leere Universal-3D-Vorlage mit URP 17.7.0 einrichten.
- [x] Skripte kompilieren und Zuordnung der mobilen Renderpipeline für Android prüfen.
- [x] Bei ausreichendem Speicher Android Build Support, SDK, NDK und OpenJDK installieren. Danach muss die Prüfung mit `-RequireUnity` bestehen.
- [ ] Auf Android als aktives Ziel wechseln, Editorprüfung wiederholen und Querformat auf einem Android-Gerät testen (lokale APK im AVD `Small_Phone` mit `-gpu host` gestartet; physisches Gerät noch offen). Ergebnisse im [Bericht](test-reports/M0.md) festhalten.
- [ ] Risiken und Umfang vor M1 bestätigen. Schwerpunkt sind korrekte Warenbuchungen und die Kosten für Wegfindung und Darstellung auf Mobilgeräten.

## M1 · Steinzeit-Test im Editor

- [x] Szene, feste Simulationstakte, vier Waren, Transport, Bau und Testrezepte umsetzen.
- [x] Baukosten und Bestände über 4.000 Takte prüfen. Auswahl, Augenhöhe und Platzierung im Playmode prüfen. Siehe [Prüfbericht](test-reports/M1.md).
- [x] Konkurrierende Reservierungen, Bevölkerungsgrenze, zwei parallele Simulationsinstanzen, virtuelle Gesten, Sprachwechsel und Bauhinweise in drei Querformaten prüfen.
- [ ] Transportabbruch vor und nach Abholung prüfen, sobald Abbrechen unterstützt wird.
- [x] D02 für den Steinzeitversuch in Entscheidung 012 geklärt. Die frühere Kamerafrage D07 ist durch Entscheidung 010 geklärt.
- [ ] DE/EN-Anzeige, Kameragesten, Bauauswahl und Lesbarkeit auf Telefon und Tablet prüfen.
- [x] M0 und M1 vom Auftraggeber bestätigt (29.12.2026); D03 in [ADR 005](decisions/005-Combat-Territory.md) festgelegt.

## M2 · KI-Gegner, Kampf, Formationen, Territorium & Forschung

- [x] Reiner C#-Simulationskern (`ZoneRules`, `ResearchGraph`, `ZoneSimulation`) mit 6-Sektor-Karte, Fog of War, 1s-Kampfkadenz, 4 Formationen, Zivilistenschutz und D03-Eroberung/Flucht/Übernahme.
- [x] Faire KI (`ZoneAiController`) mit 4 Schwierigkeitsgraden (vor Zone wählbar, im Lauf unveränderlich) und 4 Persönlichkeiten ohne Maphack, Gratisressourcen oder Diplomatie.
- [x] Datengetriebener, azyklischer Steinzeit-Forschungsgraph mit Zyklenprüfung, Schlüsseltechnologien und praktischen Entdeckungsbeiträgen (`StoneAgeM2.json`, DE/EN).
- [x] 3D-Ansicht (`ZoneView`), DE/EN-HUD (`ZonePrototype`), Unity-Szene (`StoneAgeZoneM2.unity`) und automatisierte Domänen- & Playmode-Tests ([M2-Prüfbericht](test-reports/M2.md)).
- [x] M2-Szene als Android-APK (`Builds/Android/LUMEN-M2.apk`) gebaut und im Android-Studio-AVD (`Small_Phone`, API 36, `-gpu host`) gestartet (Lobby, DE/EN-Touch, Zonenstart, 3D-Insel, `Bauen`/`Militär`/`Forschung`-Tabs verifiziert).
- [x] M2-Freigabe sowie Entscheidungen **D01** (Epochen-Neustart ohne Flux; M3-Rewind innerhalb aktiver Zone) und **D13** (Auto-Save & Halt im Hintergrund) in [ADR 006](decisions/006-Flux-Lifecycle.md) festgehalten.

## M3 · Persistenz, Flux-Zeitreise & Mobile-Lebenszyklus

- [x] Verlustfreie Snapshot-/Restore-Serialisierung für `ZoneSimulation`, `ZoneAiController` und `FactionResearch` ([ZoneSimulationSnapshot.cs](../Assets/Lumen/Simulation/ZoneSimulationSnapshot.cs)).
- [x] Persistentes, nicht rücksetzbares `MetaLedger` (Flux-Saldo, Reichweiten-Upgrades, idempotente `RewardClaimIds`, Transaktionsjournal; kein kaufbares/Werbe-Flux) und Datenmodell ([FluxRules.json](../Assets/Lumen/Resources/FluxRules.json)).
- [x] Crashsichere atomare Persistenz (`SaveManager`, `FileSaveStorage`, `InMemorySaveStorage` mit Fehler-Injektion in 5 Schreibphasen), `.bak`-Rotation, `.corrupt`-Sicherung, Schemamigration `v1 → v2` und getrennte `UserSettings`.
- [x] `TimelineSession` mit Snapshot-Ring + Befehlslog-Replay, atomarem Rewind, D01a-Epochen-Neustart, D01b-Zonensperre, PvP-Hartabweisung (`ForbiddenInPvp`) und D13-Hintergrundsicherung.
- [x] M3-HUD-Integration (Fortsetzen, Backup-Recovery-Hinweis, `Flux`-Tab mit Reichweiten-Upgrade und Kosten-Vorschau/Bestätigung) und vollständige M3-Testsuite ([M3-Prüfbericht](test-reports/M3.md)).
- [x] M3/M4-Stand als Android-APK (`Builds/Android/LUMEN-M4.apk`) gebaut und im AVD (`Small_Phone`, API 36, `-gpu host`) geprüft (Lobby, DE/EN, Zonenstart, `Flux`-Tab, D13-Hintergrundspeicher + `.bak`-Rotation, Kaltstart mit **Spielstand fortsetzen**); Test auf physischer Android-Zielhardware noch offen.
- [x] M3 vom Auftraggeber bestätigt (29.12.2026); Entscheidung **D04** (Übergabezeitpunkt, 25 %-Reserve in aktiver Spielzeit, Timeline-gebundene Legacy-Lieferungen) in [ADR 007](decisions/007-Legacy-Campaign.md) festgehalten.

## M4 · Zweite Zone, Expedition, Vermächtnis & Epochenwechsel

- [x] Kampagnen- und Film-Katalog (`CampaignM4.json`, `CampaignCatalog`) mit strikter Kreuzreferenz-Validierung für `epoch_stone` → `epoch_bronze`, `stone_zone_1` (Flusstal), `stone_zone_2` (Hochland) und Film-Platzhalter (`film_stone_to_bronze`).
- [x] Reduziertes Hintergrundmodell (`LegacySettlementState`) in reiner C#-Domäne mit realen Arbeitern/Vorkommen, D04b-Sicherheitsreserve (`25 %`), echtem Überschuss-Export ohne Defizitstrafe oder Pflichtalarm und striktem Ausschluss paralleler Voll-/Aggregatsimulation.
- [x] `CampaignSession` mit Zone-2-Freischaltung, atomarem Expeditionstransfer inkl. Kapazitätsprüfung/Überlauf-Erstattung, D04a-Abreise, freiwilligem Rückbesuch, D04c-Zeitreise-Rollback laufender Lieferungen, Epochenwechsel-Gate (Pflichtzonensiege **und** Schlüsseltechnologien) sowie Chronik-Wiederholung.
- [x] M4-HUD-Integration in `ZonePrototype.cs` (Zonenauswahl, Vermächtnis-Abreise & -Rückbesuch, Epochenwechsel-Schaltfläche, Film-Platzhalter-Modal mit Überspringen/Chronik, DE/EN-Lokalisierung) und vollständige Testsuite ([M4-Prüfbericht](test-reports/M4.md)).
- [x] M4-Stand als Android-APK (`Builds/Android/LUMEN-M4.apk`) gebaut und im AVD (`Small_Phone`, API 36, `-gpu host`) verifiziert; Prüfung auf physischer Zielhardware bleibt offen.

## M5 · Koop

- [x] [D06](decisions/008-Coop.md) geklärt und M5 vom Auftraggeber abgenommen. Der Host prüft getrennte Zivilisationen, Lieferungen, Wiederbeitritt, Sieg und gemeinsame Zeitreise.
- [ ] M5 im LAN zwischen zwei Geräten testen. Latenz, Paketverlust, Hintergrundwechsel, Wiederbeitritt und Host-Neustart messen.
- [x] Individuelle Expeditionen, Schlüsseltechnologien und gemeinsamer Zonenwechsel in M6.1 ergänzt.
- [ ] 3D-Karte und Sicht pro Gast umsetzen und prüfen.
- [ ] Vor öffentlichem Netzbetrieb Einladungsschutz, Transportverschlüsselung, Versionsabgleich und robuste Wiederherstellung beschädigter Speicherstände prüfen.

## M6 · Kampagne und Koop (abgenommen)

- [x] [D12 für den ersten Abschnitt](decisions/009-Niltal.md) entschieden. Die Bronzezeit beginnt im Spiel mit Ägypten und dem Niltal.
- [x] Niltal mit eigener Karte, lokalisierten Technologien, endlichen Metallbeständen, Gussrezept und zweisprachigem Textübergang spielbar. [M6-Prüfbericht](test-reports/M6.md)
- [x] Epochenwechsel, Expeditionen, alte Lieferungen, Neustart und Spielstandübernahme testen.
- [ ] Umfang und Balance der Bronzezeit erweitern. Insbesondere Metallnachschub, Forschung nach frühem Ausscheiden eines Koop-Sitzes und KI-Verhalten auf längeren Partien prüfen.
- [ ] Übergang für die endgültige Filmfassung redaktionell prüfen, animieren, vertonen und untertiteln. Chronik im Koop ergänzen.
- [ ] Kompletter Ablauf auf physischen Android-Geräten, WLAN-Test und Profiling. Keine Leistungs- oder Veröffentlichungsfreigabe.

## Übergreifende Prüffälle

| Fall | Eingabe | Erwartung |
|---|---|---|
| Bau | Ungültiges Feld oder zu wenig Material | Grund in DE/EN sichtbar, Bestand unverändert |
| Logistik | Zwei Aufträge konkurrieren um die letzte Einheit | Genau eine Reservierung, keine negative Menge |
| Transport | Vor und nach Abholung abbrechen | Ware bleibt genau einmal nachweisbar |
| Produktion | Lager voll oder Zutat fehlt, dann Engpass lösen | Keine Verluste, anschließend genau eine Rezeptbuchung je Durchlauf |
| Testkarte | Holz, Stein, Nahrung und Werkzeuge | Mindestens eine sichtbare Kette vom Abbau über Lager bis Werkstatt und Verbrauch |
| Wohnen | Gebäude fertigstellen, erneut prüfen | Begrenzter Zuwachs gemäß D02, keine doppelte Vergabe, autonome Arbeit |
| Bedienung | Figur ansprechen, Auftrag erteilen, Bauvorschau abbrechen | Kein Kamerasprung, keine Fehlplatzierung, Simulation läuft weiter |
| Anzeige | Windows-Fenster, Vollbild, verschiedene Auflösungen und DE/EN | Lesbare Bedienelemente, keine Pause oder Tempowahl |

D09 vor Leistungsfreigabe klären. D13 mit Windows-Fokuswechsel prüfen. Die offenen Fragen stehen im [GDD, Abschnitt 18](../LUMEN_Game_Design_Document.md).
