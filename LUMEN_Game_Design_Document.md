# LUMEN – Game Design Document

Version 0.1 · Konzeptstand 29.12.2026 · Deutsch
Status: Festgelegte Vision und erste Produktionsspezifikation. Kein implementiertes Spiel.

## 0. Verbindlichkeit und Leseschlüssel
- **FEST**: ausdrücklich mit dem Auftraggeber entschieden.
- **ENTWURF**: Vorschlag, sinnvoll für Planung/Prototyp; nicht als endgültig festgelegt ausgeben.
- **OFFEN**: Entscheidung vor Umsetzung des betreffenden Systems einholen.
- Abweichungen von FEST-Entscheidungen nur mit Zustimmung. Technische Defaults, Testdaten, Zahlen und UI-Beispiele sind austauschbar.
- Keine Kopie vorhandener Spiele: originale Welt, Gebäudedesigns, Figuren, Karten, Texte, Audio, Spielregeln im Detail und Interface. Vorbild ist das ruhige Spielgefühl klassischer wirtschaftsorientierter Echtzeitstrategie, nicht ein zu reproduzierendes Produkt.

## 1. Identität und Spielversprechen (FEST)
**Arbeitstitel und gewünschter Spieltitel: LUMEN** (ohne Slogan oder Untertitel, bis der Auftraggeber einen festlegt). Marken-/Storeverfügbarkeit ist noch nicht geprüft. Expanders bezeichnet die Gemeinschaft wiederkehrender Entdecker; kein zweiter offizieller Spieltitel.

LUMEN ist ein mobiles, stilisiertes 3D-Aufbaustrategiespiel für Android/iOS, Smartphones und Tablets. Es begleitet die Expanders durch die technologische und kulturelle Entwicklung der Menschheit, von der Steinzeit bis zur Besiedlung des Weltraums. Der Spieler errichtet Siedlungen, entwickelt Wirtschaft und Forschung, besiegt alle Gegner einer Zone, hinterlässt ein wirtschaftliches Vermächtnis und zieht weiter. Im Endgame wächst die Strategie zu einer interaktiven Ich-Perspektive mit planetarem und interplanetarem Aufbau zusammen.

### Designpfeiler
1. Entspanntes Erlebnis, echte strategische Herausforderung. Keine künstliche Hektik, keine trivialen Gegner.
2. Beobachtbare Wirtschaft. Waren, Wege, Gebäude und arbeitende Figuren machen Produktion sichtbar.
3. Menschheitsgeschichte als Reise, nicht als universeller linearer Entwicklungszwang: unterschiedliche Kulturen, Regionen, parallele Entwicklungen, nachvollziehbare Zeitbezüge.
4. Fortschritt bringt neue Möglichkeiten und entlastet bestehende Systeme. Altlasten werden nicht zur Verwaltungspflicht.
5. Wiederkehrende Persönlichkeiten verbinden Epochen emotional.
6. Ein Spiel für lange Sessions und kurze mobile Spielphasen ohne tägliche Pflichten.
7. Keine Pay-to-Win-Systeme; kein kaufbarer Machtvorteil.

### Zielkonflikte
- Die Gegner greifen aktiv an. Ruhe entsteht durch Animation, lesbare Informationen, kalkulierbare Spielregeln und gleichbleibendes Tempo, nicht durch Pause oder verlangsamtes Spiel.
- Komplexität wächst über Epochen. Taktische Tiefe ohne Versorgungsmikromanagement.
- Mehrspieler erfordert eine reproduzierbare und faire Simulation; Offline-Kampagne darf deshalb nicht von Servern abhängen.
- Historische Genauigkeit und fiktive Epochenreise sind klar voneinander zu trennen.
- Eine detailreiche 3D-Welt muss auf mobilen Geräten performant bleiben.

## 2. Spielstruktur
### 2.1 Zonen-Loop (FEST)
1. Zone/Karte und Schwierigkeitsgrad wählen (Kampagne: freigeschaltete vorgegebene Zone; Koop: gemeinsam).
2. Expedition aus zuvor verfügbaren Bewohnern, Rohstoffen, Werkzeugen und Einheiten zusammenstellen; Startbedingungen der Zone respektieren.
3. Zivilen Außenposten errichten, Siedlung ausbauen, Bevölkerung durch Wohngebäude erweitern.
4. Ressourcen erschließen, Produktionsketten und Transport aufbauen, Schlüsseltechnologien erforschen.
5. Gegner beobachten, militärisch expandieren, Formationen einsetzen, alle Gegner der Zone besiegen; aktive KI baut eigene Wirtschaft auf.
6. Bei Sieg Gebäude übernehmen, Wirtschaft optimieren, Vermächtnis vorbereiten, Überschüsse und Expedition planen.
7. Sieg belohnt mit Flux-Energie (in Kampagne/Koop); neue Zonen freischalten.
8. Epochenwechsel erst, wenn alle erforderlichen Zonen gewonnen und notwendige Schlüsseltechnologien erforscht sind. Historischer Film und Reise zur nächsten Epoche.

Sieg oder Verlust entscheiden über den Ausgang der Zone, kein Countdown. Der Spieler kann nicht manuell pausieren oder Spielzeit beschleunigen. Die Spielgeschwindigkeit ist einheitlich. Die nach Sieg mögliche Optimierung der Siedlung endet durch explizite Abreise (ENTWURF: kein künstlicher Zeitdruck; keine zweite Siegesprämie). Bei Verlust wird eine Flux-Zeitreise angeboten; ohne ausreichende Flux-Energie muss neu begonnen werden. Ob Neustart nur die aktuelle Zone oder ein größerer Abschnitt zurücksetzt, ist noch OFFEN; für Prototyp aktuelle Zone, explizit konfigurierbar.

### 2.2 Expedition und Kontinuität (FEST)
Zonen in geografisch und historisch plausiblen Regionen. Bereits erschlossene Siedlungen bleiben erhalten; spätere Handelsrouten verbinden sie. Reise bleibt regional und später planetar/interplanetar. Mitnahme von Bewohnern, Rohstoffen, Werkzeugen und Einheiten unter klaren Kapazitätsgrenzen, die aus Epoche/Transporttechnik hervorgehen. Transfer abbuchen und am Ziel gutschreiben; keine Duplikation.
- ENTWURF: Startpakete verhindern unlösbare Expeditionen; Startbedingungen in Kampagnenkarten dokumentieren.
- OFFEN: exakte Kapazitätsgrenzen und ob einzelne Zonen nach Eroberung sofort verlassen werden können.

### 2.3 Epochen (ENTWURF, Reihenfolge und Teilung validieren)
| Abschnitt | Wirtschaft/Technik | Beispielregionen und Motive |
|---|---|---|
| Steinzeit | Sammlertätigkeit, Stein/Holz, Feuer, frühe Werkzeuge, Landwirtschaft in späteren Phasen | unterschiedliche prähistorische Landschaften; Chronologie regional präzisieren |
| Bronzezeit | Metallbearbeitung, Vorratshaltung, Handel, Ackerbau | Flusstäler, Küsten, regional unterschiedliche Entwicklung |
| Eisenzeit / Antike | Eisen, Straßen, organisierte Produktion, Städte | Mittelmeerraum, Afrika, Asien und weitere Regionen |
| Mittelalter | spezialisierte Handwerke, landwirtschaftliche und städtische Strukturen | verschiedene Regionen, nicht nur Europa |
| Renaissance / frühe Neuzeit | Forschung, neue Verfahren, Handel und Erkundung | unterschiedliche kulturelle Kontexte |
| Industriezeitalter | Maschinen, Fabriken, Eisenbahn | Industrie- und Agrarregionen |
| Moderne | Elektrizität, Motorisierung, Infrastruktur | Stadt/Land, globale Produktionsnetze |
| Informationszeitalter | Automatisierung, Digitalisierung, Robotik | automatisierte Anlagen, Infrastruktur |
| Raumfahrtzeitalter | Raketen, Raumstationen, Lebenserhaltung, Kolonien | Erde/Orbit, Mond/andere Himmelskörper |
| Interstellares Zeitalter | planetare Rohstoffe, vernetzte Kolonien, Raumflotten, Forschung | fiktive Zukunft mit plausiblen und explizit spekulativen Elementen |
Kein Anspruch, dass alle realen Nationen diese Schritte gleich oder im selben Zeitraum durchliefen. Spielmechaniken sind modellierte Vereinfachungen. Keine exakten Jahre oder historischen Behauptungen erfinden; Inhalte redaktionell prüfen. Epochen sind Inhaltspakete, nicht zehn hartcodierte Spielmodi. Kampagne pro Region/Zone gestaltbar.

## 3. Karten, Regionen, Territorien
FEST: Handgefertigte Kampagnenkarten mit regionalem Klima, Landschaft, Ressourcen, Pflanzenwelt und strategischen Herausforderungen. Freies Spiel nutzt später prozedural generierte Karten (Hybrid). Seed, Map-Version und Inhaltsreferenzen sichern Reproduzierbarkeit. Spielbare Ränder, eindeutige Rand-Fluchtziele, sichtbar markierte Grenzen; keine unfairen, unerreichbaren Spawnlagen.
- Zivile Außenposten erschließen unbesetztes Territorium; militärische Außenposten sichern und erobern. Reichweiten/Anschlussregeln als Daten. Kein Bau im fremden Gebiet ohne legitimierten Kontrollwechsel.
- Gegnerische Gebäude werden **alle** übernommen. Eroberte Gebäude werden nicht pauschal gelöscht/blown up. Gegnerische Zivilbevölkerung flieht selbstständig über den Kartenrand; keine Angriffsbefehle gegen sie, nicht dramatisch inszenieren. Nach Eroberung eigene Expanders als Arbeitskräfte einsetzen; passende Inputs erforderlich. Militärische Einheiten: Details zu Rückzug/Kapitulation/Entfernung offen, non-gory Darstellung.
- Fog of War/Erkundung, KI kennt nur aufgedeckte bzw. legitim beobachtete Informationen. Kartenlesbarkeit und klare Besitzfarben/Schraffuren.
- ENTWURF: Eroberungsregel pro Region, Gebäude-/Außenposten-/Hauptquartier-Kriterien; genaue Sieg- und Verlustbedingungen in einem gemeinsamen Regeln-System konfigurierbar, Endzustände genau einmal auslösen.

## 4. Bevölkerung und Wirtschaft
### 4.1 Bevölkerung (FEST)
- Alle Figuren einzeln auswählbar: Bewohnerstatus und Funktion verständlich anzeigen; Kampfeinheiten ebenfalls. Bewohner erledigen Arbeitsabläufe eigenständig und der Spieler kann Aufgaben zuweisen.
- Neue Wohngebäude erzeugen neue Expanders, keine natürliche Familien-/Nachwuchs-/Freizeit-/Beziehungssimulation. ENTWURF: je Gebäude definierte Einwohnerzahl/Kapazität, einmalige Spawns nach Fertigstellung (sonst Exploit durch Zerstören/Neubauen verhindern); zeitliche Staffelung und Wiederauffüllung offen.
- Arbeitsplätze mit Kapazität, Priorität und Anforderungen. Verfügbare Figuren übernehmen passende Aufgaben; keine zwingende manuelle Zuweisung. Bei Wegfall des Arbeitsplatzes Rückkehr in Pool.
- Arbeit sichtbar: Figuren bewegen sich zu Aufgaben, sammeln, liefern, produzieren. Keine unnötige Klickpflicht oder Individualbedürfnisse.

### 4.2 Wirtschaft (FEST: Komplexität wächst mit Epochen)
- Rohstoffvorkommen, Abbau, Transport, Lager, Bau, Produktion, Forschung und Einheitenausbildung bilden physische/gezählte Bestände ab.
- Produzierte Waren existieren im Bestand; Warentransporte werden visuell nachvollziehbar. Kein reines Ansteigen einer globalen Zahl ohne Herkunft. Darstellung darf für Performance aggregiert werden, solange Buchungsregeln korrekt sind.
- Rezepte: Inputs, Outputs, Dauer, Personal, Gebäude, Technologie, ggf. Transport/Energie. Inputreservierung verhindert doppelte Verwendung; fehlende Inputs/Lagerkapazität/Personal erzeugen klaren Status.
- Ressourcen endlicher Vorkommen nehmen beim Entnehmen ab; erneuerbare Ressourcen ggf. mit plausiblen Regrowth-Regeln; keine unbegründete Erzeugung.
- Warenlager mit Volumen, Reservierungen und Prioritäten. Transportjob vom Quell- zum Zielbestand; kein negativer Bestand.
- Material für Ausbildung und Herstellung militärischer Einheiten wird verbraucht. Keine laufende militärische Nahrung, Munition, Ausrüstung, Erschöpfung aus Versorgungszustand oder separate Nachschubverwaltung.
- Handelsnetz zwischen befreundeten/abgeschlossenen eigenen Siedlungen; Koop-Handel zwischen Spielern. Keine diplomatischen Handelsverträge mit gegnerischer KI.
- Epochen eröffnen neue Transportarten; zunächst Träger, später z. B. Karren/Schiffe/Eisenbahnen/LKW/Drohnen/Raumschiffe. Neue Technik vereinfacht frühere Aufgaben.
- Spielwerte in Daten, nicht Code verstreut.
- UI: Engpass, aktuelle/stündliche Produktion, Verbrauch, Lager, reservierte Lieferungen, Defizit und Überschuss. Formate DE/EN.

### 4.3 Erster Steinzeit-Prototyp (ENTWURF/Testdaten, keine historischen Festlegungen)
Waren: Holz, Stein, Nahrung, einfache Werkzeuge. Gebäude: Wohnstätte, Sammelstelle, Holz-/Stein-Gewinnung, Werkstatt, Lager, ziviler/militärischer Außenposten, Ausbildungsstätte. Einheiten: zivile Träger/Arbeiter, Nahkämpfer, Wurfwaffen-Einheit. Minimaler Forschungsgraph (z. B. Feuer, Werkzeuge, Lagerwissen). Forschung und Rezepte nicht als modern behauptete genaue Chronologie erzählen. Ein vollständiger Wirtschaftskreislauf mit sichtbaren Lieferungen und Engpässen vor Ausbau des Umfangs. Konstanten in Datendateien; keine finalen Balancingwerte.

## 5. Wirtschaftliches Vermächtnis (FEST, Kernmechanik)
Nach Epochenwechsel läuft die hinterlassene Wirtschaft automatisiert auf Basis der realen Infrastruktur, Rezepte, Ressourcen, Arbeitskräfte und Lieferkapazitäten. Nur tatsächliche Überschüsse nach Eigenbedarf, Reservierungen und Lager-/Transportgrenzen stehen dem Spieler zur Verfügung. Beispiel: Produktion 120 Holz/h − Eigenbedarf 80 Holz/h = maximal 40 Holz/h exportierbar, vorbehaltlich der genannten Grenzen.

- Keine Full-Simulation jeder alten Karte; reduziertes deterministisches Modell mit klarer Exportbilanz, endlichen Vorkommen und erneuerbaren Ressourcen. Kein Echtzeit-Farming durch Schließen der App; Simulationszeit-Verhalten bei inaktiven Regionen definieren. Einnahmen entstehen in aktiver Spiel-/Kampagnenzeit, nicht durch echte Wartezeit (ENTWURF).
- Frühere Zonen optional erneut besuchen. Verwaltung: Prioritäten und Exporte anpassen, modernisieren, umbauen, Handel einrichten. Rückkehr niemals verpflichtend; keine Angriffe, Notfälle oder Warnpflichten aus älteren Zonen, die den Spieler zur Rückkehr zwingen.
- Ehemalige Siedlungen haben das Recht, ihren Eigenbedarf zuerst zu decken. Export bei Defizit = 0, ggf. automatisch reduziert statt Bestrafung.
- Modernisierung nur innerhalb erforschter und sinnvoller Technologien; Wechsel zwischen aggregiertem und vollem Zustand ohne Ressourcen-, Zeit- oder Bevölkerungsduplikation. Beim Öffnen/Schließen Bestände und Jobs sauber übertragen.
- Optionaler Handel abhängig von Netz, Transportzeit, Kapazität. Keine voraussetzungsfreie Teleportation von Gütern.
- Zeitreisen: Grenze zunächst aktive Zone; globale Vermächtnis-Transaktionen müssen atomar mit passender Timeline rücksetzbar oder während Timeline ausgeschlossen sein. Keine doppelte Liefergutschrift. Spätere erweiterte Reichweite erfordert explizites Timeline-Design.
- Definition einer fertig eroberten Zone, Übergabezeitpunkt und Legacy-Snapshot im Prototyp dokumentieren.

## 6. Forschung
FEST: Hybrid. Historisch erforderliche Schlüsseltechnologien, frei wählbare Schwerpunkte, praktische Entdeckungen/Erfahrung unterstützen Forschung. Epoche wechselt erst nach erforderlichen Siegen und Schlüsseltechnologien.
- Forschungsgraph mit eindeutigen IDs, Voraussetzungen, Kosten, Forschungsvoraussetzungen (z. B. Bau/Produktion/Entdeckung), Effekten und lokalisierten Texten.
- Prerequisites validieren (keine Zyklen); Effekte und Freischaltungen nachvollziehbar. Keine absichtliche Sackgasse.
- Epochenwechsel ersetzt oder erweitert Rezepte/Transport/Einheitentypen; erhaltene Vermächtnisse und Ausrüstungsprogramme nicht stillschweigend ungültig machen.
- Keine vollständige Selbstentwicklung aller Technologien im ersten Prototyp. Datenmodell genügt, dann kuratieren.

## 7. Militär
FEST: taktisch anspruchsvoll, entschleunigt, mit wachsender Komplexität; keine Versorgung.
- Zielgerichtete, ruhige Angriffs- und Bewegungsanimationen. Richtwert ein Angriff pro Sekunde je Kämpfer, konfigurierbarer Testwert, nach Animation/Spieltest anpassen. Simulationsangriff nicht an tatsächliche Bildwiederholrate binden. Klarer Windup/Hit/Recovery, keine unnötigen Hektiksprünge.
- Gegnerisch geführte Einheiten greifen aktiv an. Kampfeinheiten einzeln oder in Gruppen auswählbar; Formation zentral. Vorschlagsformationen Linie, Keil, Block, defensiv; genaue Vor-/Nachteile datengetrieben und getestet. Befehle: Bewegen, Angreifen, Position verteidigen, Rückzug, Formation wählen. Formation an Engstellen kollisionsarm auflösen/wiederherstellen; Einzelbefehl löst Zugehörigkeit kontrolliert.
- Einheitenkategorien und Konter, Gelände, Richtung/Flanke, Reichweite. Wachsende Komplexität von einfachen Nah-/Fernkämpfern zu Fahrzeugen, Luft-/Raumflotten. Keine Pflichtversorgung, keine laufenden Nahrung/Munition-Statuswerte.
- Schaden, HP, Verteidigung, Angriffskadenz und Effektmodifikatoren konfigurierbar. Verwundeten-Rückzug ist ENTWURF, nicht beschlossen. Keine Gewalt gegen fliehende Zivilisten; keine Blut-/Gore- oder brutalen Todesszenen. Verlust lesbar, freundlich animiert.
- Eroberte Gebäude bleiben erhalten; die genaue militärische Einnahmebedingung ist OFFEN.
- Keine Diplomatie mit KI (FEST). Keine Bündnisse/Handelsabkommen/Waffenstillstände als KI-Mechanik. Koop-Zivilisationen sind verbündet.

## 8. Gegner und Schwierigkeit
FEST: dynamische KI baut Wirtschaft auf, expandiert, greift an und verfolgt Persönlichkeit. Beispiele: Expansionist, defensiver Anführer, wirtschaftlicher/Forschungs-Fokus, Taktiker.
- Dieselben Produktions-, Ressourcen-, Bevölkerungs-, Bau-, Sicht- und Kampfregeln wie Spieler; kein verdeckter Rohstoffbonus/Maphack. Leichtere KI verwendet einfachere Entscheidungsprofile und weniger effiziente Strategien; stärkere KI plant effizienter, nicht über künstliche Geschwindigkeit.
- Schwierigkeitsgrad vor jeder Zone wählen, während Zone unverändert. Keine automatische, versteckte Anpassung. Keine individuell einstellbaren KI-Regler als bestätigte Funktion. Profile z. B. Entspannt/Normal/Anspruchsvoll/Meisterstratege (Bezeichnungen ENTWURF).
- KI greift in nachvollziehbaren Phasen an, keine dauernden Angriffswellen ohne Grund. Ankündigung und Lesbarkeit kritischer Ereignisse statt Pause. Fairness-Tests automatisieren.
- Einheitliche Funktionsschnittstelle für Player-, AI- und Netzwerkbefehle.

## 9. Flux und Zeitreisen
FEST: Flux-Energie wird durch Siege verdient. Zeitreise kostet Flux. Startreichweite innerhalb aktiver Zone; mit Flux die Reichweite der Zeitreise verbessern. Keine Zeitreisen im PvP; keine käufliche Energie und keine Werbeprämie für Flux. Bei fehlender Energie Neustart (genaue Grenze OFFEN).
- Persistent/meta: Flux-Ledger, gekaufte Reichweiten-Upgrades, Belohnungs-IDs und Transaktionen. Diese liegen außerhalb des rücksetzbaren Zustands. Kosten/Upgrade-Kosten und zeitliche Reichweite datengetrieben. Kein Rückerstatten verbrauchter Flux durch Rückreise; keine mehrfachen Siegprämien für denselben belohnten Erfolg.
- ENTWURF: Snapshots + deterministischer Befehlslog; auswählbare Zeitpunkte in zulässigem Zeitfenster; Kosten im UI vor Bestätigung; Konsistenztest; neue Timeline verwerfen oder sauber archivieren, nie parallel auszahlen. Kein echtes Zurücksetzen der Gerätezeit.
- Koop: Zeitreise betrifft alle Spieler (zurück auf gemeinsamen autoritativen Tick); einstimmige Zustimmung als bisheriger Designvorschlag, noch nicht ausdrücklich bestätigt. Entscheidung über gemeinsamen oder persönlichen Flux-Pool, Ablehnung, Kosten, Disconnect offen. Prototyp zunächst lokale Zeitreise.
- Ob spätere Upgrades zonen- oder epochenübergreifende Reisen erlauben, ist OFFEN. Nicht ohne Zustimmung implementieren, weil Weltzustand, Vermächtnis und Handel konsistent bleiben müssen.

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
- Figuren begleiten Übergänge, optional als Erzähler. Allgemeine Siedler bleiben eigenständige Arbeitskräfte; keine aufwendige Familiensimulation. Repräsentation unterschiedlicher Kulturen respektvoll und nicht stereotyp.
- Kunst und Animation eigenständig. Keine fremden Figuren, 1:1 Kostüme, Medien oder Textübernahmen.

## 12. Historische Übergangsfilme (FEST)
Zwischen Epochen Filme, die relevante historische Figuren, Ereignisse und Nationen/Kulturen der abgeschlossenen mit der kommenden Epoche in Verbindung setzen. Kein reines Fortschrittsranking. Beachtliche Errungenschaften, Alltagsgeschichte, unterschiedliche geografische Entwicklungen, Technologie und Kontext. Dokumentarische Fakten und fiktive Expanders klar unterscheidbar. Nicht behaupten, fiktive Charaktere hätten reale Erfindungen gemacht.
- Stil: liebevoll animiert im Spielstil, ruhiger dokumentarischer Erzähler DE/EN, Untertitel, barrierearm. ENTWURF: Chronik mit erneutem Abspielen übersprungener/abgeschlossener Filme; Skip/Replay ohne Fortschrittsverlust.
- Redaktion: je Film Storyboard, Faktenliste, Belege mit Quellen/Datum, Herkunft der Medien und Lizenz; Historiker-/Redaktion-Prüfung vor Veröffentlichung. Rechteprüfungen für Bilder, Stimmen, Musik und Material; nur eigene, lizenzierte oder rechtssicher gemeinfreie Assets.
- Content vom Code trennen, Video/Timeline optional streamen oder paketieren; Offline-Basiskampagne darf bei fehlendem Film nicht unspielbar sein. Download-/Offlinepaket und Gerätespeicher begrenzen.
- Keine finale Filmserie im Prototyp. Text/Storyboard-Platzhalter und Testübergang.

## 13. Grafik, Animation, Kamera
FEST: detailliertes, stilisiertes 3D, liebevoll/niedlich, organisch und übersichtlich. Abgerundete Formen, weiche Lichtführung, farblich differenzierte Regionen. Charaktere und Gebäude müssen im Überblick und auf Augenhöhe funktionieren. Verzicht auf fremde UI-Layouts/Grafikreproduktion.
- Strategiekamera frei drehen, stufenlos zoomen, bewegen; verfolgte ausgewählte Figur. Frühzeitiger Beobachtungsmodus auf Augenhöhe ab der ersten Epoche, nahtloser Rückweg mit stabiler Strategiekamera. Ob bereits frei begehbar in Steinzeit oder zunächst Beobachtung/Follow: ENTWURF, keine verpflichtende Interaktion bis später.
- Endgame: D – Verschmelzung. Strategieansicht bleibt erhalten, Ich-Perspektive wird aktiv: fremde Welten erkunden, Raumschiff steuern, Stationen und Kolonien bauen, Rohstoffe entdecken, begehbare Gebäude/Forschung, interplanetare Handelsrouten. Beim Perspektivwechsel dieselbe Simulation/Spieluhr. Keine getrennten widersprüchlichen Welten.
- Animationen: gezielte ruhige Bewegungen, Arbeit, Transport, Natur, Angriffsintervall Richtwert 1 s. Lesbarer Kampfeffekt ohne brutale Gewalt. VFX und Licht nie hektisch/blendend. Option für geringere Kamerabewegung, Sichtbarkeit/lesbare Symbole.
- Originale Assets, konsistentes Styleguide. URP, LODs, Instancing/Pooling, mobile Texturen; technische Details siehe Architektur. Prototyp: einfache original primitive Assets als Platzhalter, keinen finalen Kunststil vortäuschen.
- Landschaft und Wetter als Atmosphäre; kein akustisch/visuell überfordernder Dauerbetrieb. Wettereffekte in Wirtschaft sind offen.

## 14. Audio
FEST: musikalische Ruhephasen. Umgebungsgeräusche ändern sich durch Ort und Geschehen. Musik nicht ständig dynamisch umschalten; passende Stücke, wenn etwas Neues anfängt (Entdeckung, neue Zone/Epoche o. ä.); wenn länger nichts Neues anfängt, Musik nach einer konfigurierbaren Weile wiederholen. Ruhige Ereignis-Priorisierung/Cooldown; häufige Mikroereignisse lösen keine permanente Musik aus. Keine hektische Kampfmusik.
- Originale/lizenzierte Titel je Epoche; nicht bestehende Soundtracks nachbilden. Natur, Werkstätten, Geräte, Schritte, Stimmen, ruhige stilisierte Kampftöne. Mixergruppen getrennt regelbar (Musik, Umgebung, Figuren, Kampf, UI), Entwurfsstandard.
- Audio in 3D räumlich und in Strategieansicht sinnvoll begrenzen (gleichzeitige Stimmen, Distanz, Anzahl). Pause zwischen Titeln mit einstellbaren Intervallen.
- Kein endgültiger Soundtrack im Prototyp; Platzhalter stumm oder original/freigegeben. Keine geschützte Musik aus externen Quellen.

## 15. Bedienung und UX
FEST: nur Querformat, Android/iOS auf Smartphones und Tablets; breite Tablet-Panels auf größerer Fläche, optionale Bluetooth-Maus/Tastatur. Kein manuelles Pausen-/Geschwindigkeitselement.
- Einfaches Antippen: auswählen; Doppeltap auf Einheitentyp: gleichartige wählen; langer Tap: Kontext; Wischen: Kamera; Pinch/Rotation: Zoom/Drehung; expliziter Rahmen-Auswahlmodus; Maus/Keyboard Äquivalente. Gesten als UX-Entwurf, nach Tests ggf. ändern. Keine unbeabsichtigten Bau-/Angriffsbefehle bei Kameragesten.
- UI minimiert: Ressourcen, Auswahl, Bauen, Wirtschaft, Militär, Forschung, Karte; Kontextpanel, Bauvorschau, Status. Wichtige Warnungen klar, zurückhaltend, nicht dauerhaft blinkend. Confirm destructive actions/Flux-Ausgabe. Sichere Ränder, skalierbare Schrift, Farben plus Symbole, Untertitel, reduzierte Bewegung, Steuerung ohne lange Präzisionsgesten.
- Deutsch und Englisch ab erstem Release; keine hartcodierten Strings, Pseudo-Lokalisierung testen, Region/Plural/Einheiten; Sprache frei umstellbar.
- Mobile App-Lebenszyklus: kein Spielzeit-Pause-Knopf. Beim Schließen/Hintergrund im Einzelspieler automatisch sichern, Simulation sicher stoppen; keine Niederlage durch Anruf/offline (technische Sicherheitsannahme, gesondert bestätigen). Koop/PvP-Disconnect/Timeout/Wiederverbindung klar, fair, serverseitig kontrolliert, nicht lokal pausieren.
- Onboarding progressiv: Bewegung, Bauen, Transport, Produktion, Forschung, Kampf, Flux, Vermächtnis. Keine endlosen Tutorials.

## 16. Modi/Reihenfolge (FEST)
1. Kampagne und Koop als erste Produktpriorität. Entwicklungsreihenfolge: lokaler Steinzeit-Vertikalschnitt, dann Netz-Prototyp, dann Kampagne/Koop ausbauen.
2. PvP (keine Zeitreisen; optional neue Energie/Artefakte offen).
3. Freies Spiel und Sandbox. Freies Spiel: prozedurale Karten, Einstellungen; Sandbox: entspanntes kreatives Bauen ohne Gegner/Druck. Genaues Feature-Set offen.
Koop: getrennte benachbarte verbündete Zivilisationen, je eigene Wirtschaft/Einheiten/Forschung. Warenhandel, Koordinierung, gemeinsamer Sieg über Gegner. Crossplay Android/iOS als Ziel; genaue Spieleranzahl, gemeinsamer Epochenfortschritt, Expedition/Flux-Verteilung und Disconnect-Regeln offen. Keine gemeinsame Ressourcenbank erzwingen. Einzelspielerkampagne offline ohne Konto.

## 17. Monetarisierung und Online
FEST: Free-to-play mit Werbung; Zielpreis 2,99 EUR einmalig für dauerhafte Werbefreiheit. Keine zeitlichen Gameplay-Wartebarrieren oder kaufbare Vorteile/Flux, keine verpflichtenden Ad-Views für Fortschritt. Werbeplatzierung als ENTWURF ausschließlich natürliche Unterbrechungen nach Zone, nicht mitten in Siedlung/Kampf/Film; Ad-Ausfall/Offline blockiert Einzelspieler nicht. Dauerhafte Entitlement-Prüfung, Store-Restore, Abgleich online nach Rückkehr. Cross-Store-Kaufübertragung nicht versprechen ohne rechtliche/technische Prüfung. Lokalisierte Store-Preise und Verfügbarkeit gemäß Store; Zielpreis ist kein Finanzierungsnachweis.
- Hybrid: Offline-Einzelspieler; freiwilliges Konto für Cloud-Sync, geräteübergreifende Spielstände, Freundesliste, Online-Koop/PvP. Serverbetrieb und Kosten vor Release evaluieren. Keine Werbung in laufenden Gefechten.
- Datenschutz: minimale Datenerfassung, Zustimmung/Altersregeln, Account-Löschung/Export, keine geheimen Schlüssel im Client. Rechtliche Prüfung vor Store-Release (keine Rechtsberatung). Keine Werbe-/Billing-SDKs in Erstprototyp, Schnittstellen/Fakes.
- Cloud-Speicher mit Version/Conflict Flow, ausdrücklich nicht zwei divergierende Spielstände heimlich zusammenführen.

## 18. Offene Entscheidungen vor jeweiligem Meilenstein
| ID | Entscheidung | Spätestens |
|---|---|---|
| D01 | Genaue Restart-Grenze ohne Flux (Prototypannahme: Zone), Upgrades über Zonen/Epochen ja/nein | Flux-Implementierung / vor erweiterten Reisen |
| D02 | Exakte Wohngebäude-Spawns, Bevölkerungsdeckel, Verlust/Neubau und Exploit-Prävention | Vertikalschnitt im Test |
| D03 | Qualifikation/Einnahme von Territorium, militärische Kapitulation, Endkriterien und Reparatur | Kampfprototyp |
| D04 | Legacy-Übergabe, aktive Spielzeit, Expeditionstransfer und Versionskonflikte | Legacy-Prototyp |
| D05 | Artefakte: Erhalt, Slots, Effekte, PvP-Fairness, Impuls-Energie | vor Artefakt-/PvP-Produktion |
| D06 | Koop: Spielerzahl, gemeinsamer Fortschritt, Flux-Zustimmung/Kosten und Reconnect/Leaver | Netzwerk-Prototyp |
| D07 | Kamera-Modus Steinzeit genaue Bewegungsfreiheit/Interaktion; Endgame-Übergänge | jeweiliger Kamerameilenstein |
| D08 | Ad-Frequenz/Consent/Preis und Kosten, Kaufplattform/Entitlement, Account/Cloud | vor Monetarisierung |
| D09 | Geräte-Mindestanforderungen, Ziel-Framerate, dargestellte/aktive Einheiten, Qualitätsstufen | technische Performance-Spikes |
| D10 | Marken-/Storeverfügbarkeit LUMEN, Gesamtumfang/Releases, historische Filmredaktion | vor Markteinführung |
| D11 | Slogan (bewusst offen, nicht selbst erfinden) | falls Auftraggeber ihn festlegt |
| D12 | Historische Epochengrenzen/Karten/Biografien und Fiktion | Content-Produktion |
| D13 | Technische Unterbrechung der Offline-Simulation beim App-Wechsel (sicherer Default: sichern und stoppen) | vor Mobile-Lebenszyklus |
| D14 | Detailwerte für Kampf, Forschungsgraph, Balance und visuelle Prioritäten | kontinuierliche Tests |
| D15 | genaue Freies-Spiel-/Sandbox-Regeln und Generator-Qualitätskriterien | spätere Modusproduktion |

Für tatsächliche Entwicklung zuerst Regeln und Akzeptanzkriterien in den begleitenden Dokumenten verwenden; Änderungen an vertraglichen Entscheidungen dokumentieren.
