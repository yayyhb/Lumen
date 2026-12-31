# LUMEN

**Entwicklungsziel** · Windows-PC mit Maus und Tastatur. Der Spieler erlebt die Geschichte seiner Zivilisation aus den Augen ihrer Anführer und ihrer tatsächlichen Erben. Er kann selbst arbeiten oder delegieren. Steam ist das angestrebte Vertriebsziel. Android und iOS sind zurückgestellt.

**Stand PC-19** · Über den Pass geht es ins Hochland und nach dem dortigen Sieg zurück ins alte Dorf. In neuen Solo-Flusstälern wechseln Gebäude einzeln den Besitzer. Die Zone bleibt nach dem militärischen Sieg offen, bis auch das letzte gegnerische Gebäude übernommen wurde. Die Raumfahrtetappe M7 ruht.

- [Spielregeln](LUMEN_Game_Design_Document.md) · [Technik und Etappen](LUMEN_Technik_und_Entwicklungsplan.md) · [Entscheidung 010](docs/decisions/010-PC-Ego.md)
- [Backlog](docs/Backlog.md) · [PC-3-Prüfbericht](docs/test-reports/PC-3.md) · [Prüfbericht zum Plattformwechsel](docs/test-reports/PC-Plan.md) · [Unity-Vorlage](docs/Unity-Template-License.md)

**Planung PC-15 bis PC-25** · [Welt, Grenzen und Epochen](docs/decisions/027-Welt-und-Epochen.md) · [Vorgeschlagene Reihenfolge und Abnahme](docs/Backlog.md#anschließende-etappen). Pioniere und Militärtürme erweitern das Land. Für den Zonensieg ist jedes gegnerische Gebäude einzeln einzunehmen. Nur eigene Arbeit bringt der Führungsperson Erfahrung. Pro Level gibt es einen Punkt zur sofortigen Freischaltung einer verfügbaren Technologie. Das Wissen bleibt beim Volk. Sättigung, Durst, Wärme und Umgebungsästhetik bestimmen die Zufriedenheit jeder Figur. Bei akutem Mangel versorgen sich Bewohner vor der Arbeit. Lebensbalken erscheinen bei Mouseover oder Auswahl per Mausklick. Wird ein sichtbarer verbündeter Soldat getroffen, erscheint sein Lebensbalken automatisch. Expanders übernehmen den automatischen Warentransport. Nach der Bronzezeit folgen Eisenzeit, Antike und Mittelalter. Ab der Bronzezeit im Niltal legen die Bewohner am Bauernhof Felder an und kochen aus Getreide und Wasser Brei. Expanders wählen dafür den besser erreichbaren Weg zum Ufer oder Brunnen. Erst im Mittelalter liefern Windmühle, Brunnen und Holzlager die Zutaten für die Bäckerei. Die Etappen ab PC-20 sind noch nicht spielbar.

## PC-19 ausprobieren

Das lokale Testpaket `Builds/LUMEN-PC19.zip` vollständig entpacken und `LUMEN.exe` starten. In Unity die bestehende Szene `Assets/Scenes/RiverCrossingPC6.unity` öffnen. Das Menü **LUMEN → Build PC-19 Windows x64** erzeugt die Anwendung unter `Builds/Windows-PC19/`. Das Spiel verwendet dieselben Solo-Speicherplätze wie PC-6 bis PC-18. Vor einem Rückwechsel den Spielstand sichern. Frühere Versionen kennen die neuen Karten noch nicht.

**Bisherige Partie behalten** · Beim Programmstart lädt Platz 1 wie bisher. Im Dorf mit **Tab** die Übersicht öffnen. Unten mit **− / +** den Zielplatz auswählen und auf **Lade Platz 2** klicken. Ist er leer, erscheint die Zonenauswahl. Eine vorhandene Kampagne wird beim Wechsel gespeichert. Um nach einem Programmstart die zweite Partie fortzusetzen, erneut Platz 2 laden. Auch in der Zonenauswahl ist der Wechsel möglich.

**Kartenwert** · Unter „Identität“ eine Zahl von 1 bis 999999999 eingeben oder den Vorschlag stehen lassen. Zum Vergleichen auf zwei PCs dieselbe Version und denselben Wert verwenden. Die Zahl steht im Spiel oben beim Kompass. Ein neuer Versuch behält Gelände und Gewässer, verteilt aber beide Dörfer und die Quellen neu. Laden setzt den gespeicherten Versuch fort. Vorhandene klassische Partien behalten ihre bisherige Karte.

**F8** wechselt im freien Spiel zwischen hohen und niedrigen Naturdetails. Vergleiche die Wiese am Lager, das Unterholz zwischen den Baumgruppen und die Kiesel am Ufer. Der Wechsel betrifft nur die Darstellung und gilt für diese Sitzung. Beim nächsten Programmstart ist wieder die hohe Stufe aktiv.

**Einnahme** · Nähere dich dem gegnerischen Gebäude auf 3,5 Meter oder schicke ausgewählte Soldaten mit Rechtsklick zum Eingang. Die Einnahme beginnt automatisch. Richte den Blick auf das Gebäude, um den Fortschritt zu sehen. Verteidiger im Umkreis von sechs Metern blockieren die Einnahme. Du kannst dich zurückziehen und später beim erreichten Stand weitermachen. Auch Baustellen zählen für den Sieg.

**Pass und Rückweg** · In einer neuen Solo-Partie nach dem Sieg im Flusstal weiterspielen. Folge der Entfernungs- und Richtungsanzeige zum Tor mit den türkisfarbenen Fahnen. Drücke dort **E** und stelle die Expedition ins Hochland zusammen. Die drei Schluchten im Felsriegel sind die Übergänge zwischen beiden Seiten.

Nach dem Hochlandsieg am dortigen Pass **E** drücken und das Flusstal besuchen. Mit **WASD** das Dorf erkunden, mit **J** Bestände ansehen und Exporte ein- oder ausschalten. Am selben Pass mit **E** ins Hochland zurückreisen. Während des Besuchs läuft die Hintergrundwirtschaft des alten Dorfes weiter. Bauen und Befehle sind dort gesperrt. Bereits begonnene klassische Hochlandpartien behalten ihre alte Karte.

**Grenzen** · Für PC-19 eine neue Solo-Partie auf einem freien Platz beginnen. Vorhandene Partien behalten ihre bisherigen Grenz- und Eroberungsregeln. Mit **U** die Grenzlinie einblenden. Im eigenen Gebiet bis an die Grenze gehen und nach außen blicken. Eine goldene Markierung zeigt das erste Zielfeld. **X** beauftragt einen Abschnitt von 3 m, **Y** bis zu sechs in Blickrichtung. Der Pionier holt jeden Stein im Lager. Am Ziel mit gedrücktem **E** mithelfen. Das Dorfmenü **N** zeigt die Tätigkeit.

**Außenposten** · Der fertige Zivilposten halbiert im Umkreis von 18 m die Arbeitszeit von vier auf zwei Sekunden pro Stein. Ein fertiger Militärturm erschließt angeschlossenes neutrales Land bis 24 m. Breite Flüsse sind nur über Brücken passierbar. Für den Fischfang das Vorkommen ins eigene Gebiet bringen. Auf älteren Karten gilt weiter die Freischaltung des Sektors beim Abschluss des Außenpostens.

[Prüfbericht PC-19](docs/test-reports/PC-19.md) · [Prüfbericht PC-18](docs/test-reports/PC-18.md) · [Prüfbericht PC-17](docs/test-reports/PC-17.md) · [Prüfbericht PC-16](docs/test-reports/PC-16.md) · [Prüfbericht PC-15](docs/test-reports/PC-15.md)

### Nahrung beschaffen

Mit **I** öffnest du die Übersicht „Nahrung und Fundorte“. Dort siehst du die verfügbaren, reservierten und eingehenden Mengen für jede Sorte, die freien Plätze und die nächste Entnahme. **N** zeigt die Ladung der Bewohner. Die Körbe unterscheiden sich je nach Inhalt.

Wähle in der Übersicht eine entdeckte Quelle aus. Rechts oben im Spiel stehen dann Himmelsrichtung und Entfernung in Luftlinie. Mit Nahrung in der Hand siehst du den Wegweiser zum nächsten eigenen Lager. Nach dem Abliefern erscheint dein gewähltes Ziel wieder. Über **I** kannst du es abwählen. Die Spielzeit läuft in der Übersicht weiter.

1. **Beeren** findest du vom Start aus im Westen, links vom Lager am südlichen Kartenrand. Zum **Fischen** erschließe den Sektor im Norden bis zum Fluss. Dort kannst du das Netz am Sammelplatz oder die Fische am Ufer anvisieren. Zur **Jagd** erschließe den östlichen Nachbarsektor und suche am Südrand nach Hirschen.
2. Nähere dich mit leeren Händen und drücke einmal **E**. Erneutes **E** oder Weggehen bricht die Arbeit ab. Am Lager mit **E** abliefern. Ist die Quelle belegt, kannst du unter **N** die Sammelpriorität der Bewohner ändern.
3. Rechts oben stehen die freien Bestände für Beeren, Fisch und Fleisch. **Tab** zeigt auch reservierte Mengen. Alle Sorten teilen sich die Lagergrenze für Nahrung. Für einen Auftrag zählt zuerst die häufigste freie Sorte. Bei Gleichstand gilt die Reihenfolge Beeren, Fisch, Fleisch.
4. Nach einem Dorftag ohne Entnahme ist die Quelle wieder voll. Die Ruhezeit beginnt mit der letzten Entnahme, auch wenn sie von einem Bewohner stammt. Insgesamt gibt es weiterhin eine Einheit je Lieferung.

[Regeln und Spielstände](docs/decisions/026-PC14-Nahrung.md) · [Prüfbericht](docs/test-reports/PC-14.md)

### Holz schlagen und Stein abbauen

1. Vom Start nach Norden am Lager vorbeigehen. Hinter den beiden Hütten liegen links eine Baumgruppe mit Holzstapeln und rechts die Felsen mit einem hellen Streifen.
2. Mit leeren Händen bis auf 3,8 Meter herangehen. Unten den Stamm oder den Felsen anvisieren. Ist das Vorkommen für einen Bewohner reserviert, seinen Namen beachten. Unter **N** lässt sich seine Sammelpriorität ändern. Die laufende Arbeit beendet er noch.
3. Einmal **E** drücken. Die Figur greift automatisch zur Steinaxt oder zum Steinpickel. Die Anzeige zeigt den Fortschritt. Ein weiteres **E** oder Weggehen bricht die Arbeit vor der Aufnahme ab.
4. Nach zwei Schlägen trägt die Figur eine Einheit. Zum Lager zurückgehen, es anvisieren und mit **E** abliefern. Erst jetzt steigt der Lagerbestand.

Das Vorkommen liefert mehrere Ladungen. Pro abgetragenem Drittel fällt ein Baum oder der Felsen wird kleiner. [Ablauf und Grenzen](docs/decisions/025-PC13-Rohstoffabbau.md) · [Prüfbericht](docs/test-reports/PC-13.md)

### Einen Sektor erschließen

1. Vom Start nach Norden in Richtung Westbrücke gehen, bis links oben Sektor 2 angezeigt wird. Auf der Wiese vor dem Fluss einen freien Bauplatz suchen.
2. **B**, dann **4** für den Zivilposten oder **5** für den Militärposten drücken. Der Zivilposten kostet 3 Holz und 2 Stein. Für den Militärposten braucht ihr 3 Holz, 3 Stein und 1 Werkzeug.
3. Die grüne Vorschau mit Linksklick bestätigen. Der Sektor ist jetzt reserviert. Die Fahne bekommt einen goldenen Streifen. Im Dorfmenü **N** lässt sich die Lieferung verfolgen.
4. Nach der Materiallieferung baut der Bewohner selbstständig weiter. Wer mithelfen möchte, visiert die Baustelle mit freien Händen an und hält aus höchstens 3,8 Metern **E** gedrückt. Den Zivilposten erkennt man am Wimpel, den Militärposten an den Schilden.
5. Nach der Fertigmeldung Holz oder Stein im neuen Gebiet sammeln oder dort ein weiteres Gebäude errichten. Gegnerische Truppen können die Baustelle bereits während des Baus übernehmen.

[Regeln für Außenposten](docs/decisions/024-PC12-Aussenposten.md) · [Prüfbericht PC-12](docs/test-reports/PC-12.md)

### Werkstatt und Kaserne mitbauen

1. Mit **B**, dann **1** die Werkstatt wählen. Im eigenen Gebiet einen grünen Bauplatz mit Linksklick bestätigen. Im Lager bleiben 3 Holz und 2 Stein bis zur Abholung reserviert.
2. Mit **B**, dann **3** eine Kaserne platzieren. Die 4 Holz, 3 Stein und das Werkzeug für die zweite Baustelle sind im Startvorrat ebenfalls enthalten. Mit **N** lassen sich beide Lieferungen verfolgen.
3. Das Schild am Pflock zeigt das spätere Gebäudesymbol. Nach der Lieferung eine der Baustellen aus der Nähe anvisieren. Mit freien Händen **E** halten, um dort mitzuarbeiten. Beim Loslassen baut der Bewohner weiter. In der letzten Bauphase erkennt man die Werkbank oder das leere Speergestell.
4. Sobald die Werkstatt fertig ist, kann ein freier Bewohner mit automatischem Auftrag Werkzeuge herstellen. Für die Ausbildung müssen die Kaserne fertig und die Ausbildungskosten im Lager verfügbar sein. Unter **G** eine Einheit wählen.

[Regeln für beide Gebäude](docs/decisions/023-PC11-Werkstatt-Kaserne.md) · [Prüfbericht PC-11](docs/test-reports/PC-11.md)

### Eine Hütte mitbauen

1. **B** drücken und mit **2** die Hütte wählen. Einen freien Platz im eigenen Gebiet anvisieren. Bei grüner Vorschau mit der linken Maustaste bestätigen. Rechtsklick verwirft die Vorschau.
2. Im Lager sind jetzt 2 Holz, 1 Stein, 1 Nahrung und 1 Werkzeug reserviert. Ein erwachsener Bewohner holt das Material ab und trägt es zur Baustelle. Mit **N** lässt sich der Auftrag verfolgen.
3. Die Baustelle anvisieren. Die Anzeige nennt die Bauphase, den Fortschritt und die zuständige Person. Nach der Lieferung entstehen Fundament, Holzgerüst, Wände und Dach.
4. Mit freien Händen bis auf 3,8 Meter herangehen und **E** gedrückt halten. Der Bau geht dann doppelt so schnell. Nach dem Loslassen, beim Wegsehen oder beim Weggehen baut der Bewohner selbstständig weiter.
5. Unter **N** prüfen, dass die beiden Erwachsenenplätze erst mit Fertigstellung verfügbar werden. Ab dann gelten die zufälligen Termine für Nachwuchs und Zuzug.

Die beiden Starthütten und bereits bewohnte Hütten stehen von Anfang an. [Bauablauf und Übernahme](docs/decisions/022-PC10-Huettenbau.md) · [Prüfbericht PC-10](docs/test-reports/PC-10.md)

### Das Dorf beobachten

1. Mit **N** das Dorfleben öffnen. Die Liste zeigt Name, Tätigkeit, Ladung, Auftrag und Wohnort. Die Simulation läuft weiter. Eine Zeile anklicken, um den Auftrag zu ändern. Mit **E** geht das auch direkt bei einer Person im Dorf.
2. Zum Ausprobieren anfangs mehreren Personen Holz zuweisen. Ein einzelnes Vorkommen kann nur einmal gleichzeitig reserviert werden. Wer gerade keine Arbeit übernehmen kann, geht dem Tagesablauf nach.
3. Freie Bewohner halten sich morgens am Lager auf, treffen sich mittags, ruhen sich nachmittags aus und gehen abends zur Hütte oder zum Lager. Im Versuch dauert jeder Abschnitt 15 Sekunden. Die Beleuchtung bleibt gleich.
4. Einer freien Person einen verfügbaren Auftrag geben oder auf **Auto** zurückstellen. Freie Bewohner übernehmen Arbeit sofort. Wer bereits Waren trägt, liefert sie zuerst ab.

### Eine Dorffamilie beobachten

Beide Dörfer beginnen mit drei Erwachsenen und zwei Hütten. Ein Erwachsenenplatz ist frei. Lass die Bewohner arbeiten und achte am Lager auf Begegnungen. Wenn sich zwei ungebundene Erwachsene unterwegs füreinander entscheiden, erscheinen kurz rote Herzen. Für die eigene Partnerwahl mit **F** sind Personen in einer Beziehung und Kinder ausgeschlossen.

Mit **B** eine weitere Hütte für zwei Erwachsene bauen. Für jeden neuen Platz wird die Wartezeit einzeln ausgelost, vorläufig zwischen 15 und 45 Spielsekunden. Jede neue Flusstal-Partie startet mit einer eigenen Zufallsfolge. Beim Laden bleiben die Termine erhalten. Nachwuchs aus dem Dorf hat Vorrang. Sind die Voraussetzungen dafür nicht erfüllt, zieht ein Erwachsener zu. Die frühere Zahl von zehn Bewohnern begrenzt das Flusstal nicht mehr.

Mit **N** den Wohnort prüfen. Bei Kindern zeigt die Zahl hinter dem Pfeil die für später reservierte Hütte. Nach drei Dorftagen, aktuell drei Spielminuten, zieht das Kind dort als Erwachsener ein und kann arbeiten. Die eigene Nachfolge unter **J** und der Stammbaum unter **K** bleiben unabhängig.

[Regeln der Dorffamilien](docs/decisions/021-PC9-Familien.md) · [Prüfbericht PC-8](docs/test-reports/PC-8.md) · [Prüfbericht PC-9](docs/test-reports/PC-9.md)

### Das Flusstal erkunden

Auf dem Weg vom Dorf zur Westbrücke liegen die Holzvorkommen und eine offene Blumenwiese. Am Ufer stehen Weiden und Schilf. Auf der Brücke lässt sich der Fluss am besten mit Blick nach Osten beobachten. [Landschaft](docs/decisions/019-PC7-Landschaft.md) · [Prüfbericht](docs/test-reports/PC-7.md)

In der ersten Solo-Zone führt der Blick beim Start nach Norden zur westlichen von drei Brücken. Mit Maus und WASD eine Kurve durch die Wiese laufen, umdrehen und der eigenen Spur folgen. Mit jedem Durchgang drückt sich das Gras weiter nieder und der Boden tritt deutlicher hervor. Auch Bewohner und Truppen hinterlassen Spuren. An einer Abzweigung lässt sich der Unterschied zwischen einem häufig und einem selten genutzten Weg gut sehen.

### Einen Erdweg befestigen

1. Mit **T** zuerst Feuer und danach Steinwerkzeuge erforschen.
2. Im eigenen Gebiet mehrmals dieselbe Strecke gehen. Am Start eignet sich das erste Stück Richtung Westbrücke. Auf der Anzeige unter dem Kompass wechselt „Spuren“ zu „Trampelpfad“.
3. Auf den Pfad stellen, entlang der Spur schauen und **P** drücken. Leicht nach unten schauen, um die Umrandung zu sehen. Grün bedeutet baubar. Bei Rot erklärt der Hinweis am unteren Rand, was fehlt.
4. **Linksklick** befestigt die nächsten drei Meter für ein Holz und einen Stein. Für den Anschluss ungefähr drei Meter vorgehen und erneut klicken. **P** oder **Rechtsklick** beendet den Straßenbau.

Ungenutzte Naturpfade wachsen langsam zu. Befestigte Erdwege bleiben erhalten. Bewohner und Truppen bevorzugen sichtbare Wege bei kleinen Umwegen. Die spätere Entwicklung über Schotter und Pflaster bis zum Asphalt ist für spätere Epochen vorgesehen.

Alte PC-6-Spielstände lassen sich laden. Die spätere Kampagne und Koop verwenden weiterhin ihre bisherigen Karten. [Flusstal](docs/decisions/017-PC6-Flusstal.md) · [Straßenbau](docs/decisions/018-PC6-Strassen.md) · [Prüfbericht](docs/test-reports/PC-6.md)

## Windows vorbereiten

Das vorhandene Projekt mit Unity 6000.7.1f1 öffnen. Für die Vorprüfung im Projektordner genügt PowerShell.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tools\Check-M0.ps1 -RequireUnity
```

Der Standardlauf ohne Schalter prüft Projektdateien, Git-Regeln, lokale README-Links, URP, Input System und die Zuordnung des PC-Renderers. `-RequireUnity` prüft zusätzlich die passende Editorversion und lokale Windows-x64-Dateien für Mono. Bei abweichendem Installationsort `-EditorPath 'D:\Unity\Editor\Unity.exe'` ergänzen. `-IncludeAndroid` und `-IncludeIOS` ergänzen jeweils optionale Modulprüfungen. Der Test startet keinen Editor und baut keine Anwendung.

## M6 · Kupfer und Zinn auf Windows

Für Solo `Builds/LUMEN-M6-Solo.zip` entpacken, für zwei bis vier Personen auf allen PCs dieselbe Version von `Builds/LUMEN-M6-Koop.zip` verwenden. Jeweils `LUMEN.exe` starten. Die [LAN-Anleitung](docs/PC5-LAN.txt) gilt auch für den neuen Koop-Build. Die lokalen Archive sind von Git ausgenommen. Die [Bauanleitung und Tests](docs/test-reports/M6-PC.md) beschreiben die Wiederholung im Projekt.

1. Flusstal und Hochland gewinnen, Feuer und Steinwerkzeuge erforschen und die Nachfolge sichern. Beim Epochenwechsel übernimmt das älteste Kind. Wer bereits im Niltal ist, kann den bisherigen Windows-Spielstand laden. Nach dem Speichern den neuen Build weiterverwenden.
2. Im Niltal eine orange Kupferquelle oder eine blaugraue Zinnquelle anvisieren. Mit **E** abbauen und am Lager mit **E** abgeben. Die Quelle bleibt erhalten. Das Lager hat eine Kapazitätsgrenze.
3. Zum Delegieren über **Tab** eine Person und „Kupfer“ oder „Zinn“ wählen. „Auto“ wechselt zurück zur selbstständigen Arbeit. Die Anzeige trennt verfügbaren Bestand von unterwegs befindlicher Ware.
4. Über **T** Kupferarbeit und Zinnbronze erforschen. Eine Werkstatt verbraucht für ein Bronzewerkzeug ein Holz, zwei Kupfer und ein Zinn. Verbündete können über **V** im Niltal auch beide Metalle liefern.
5. **C** öffnet im Niltal die Chronik aus der Ego-Ansicht. Sie zeigt die Übergabe in der eigenen Familie, den historischen Text und die fiktive Handlung. Die Spielzeit läuft weiter.

[Spielregeln und Übernahme alter Spielstände](docs/decisions/016-M6-Niltal-PC.md)

## PC-5 · Gemeinsam im Flusstal

Für den LAN-Test `Builds/LUMEN-PC5-LAN.zip` auf beiden PCs vollständig entpacken. Die [Kurzanleitung](docs/PC5-LAN.txt) liegt neben `LUMEN.exe`. Das Archiv ist ein lokales Build-Ergebnis. Nach einem Git-Klon die [Koop-Szene](Assets/Scenes/RiverAlliancePC5.unity) über **LUMEN → Build PC-5 Windows x64** bauen und auf allen PCs denselben Stand aus `Builds/Windows-PC5` verwenden. Der [automatische Windows-Test](tools/Test-PC5-Windows.ps1) startet zwei bis vier Spielinstanzen auf einem Rechner. Die Solokampagne bleibt in PC-4.

1. **Host** öffnet `LUMEN.exe`, wählt zwei bis vier Plätze, Schwierigkeit und KI. „Nur dieser PC“ erlaubt mehrere Fenster auf einem Rechner. Für ein privates LAN auf diese Schaltfläche klicken und die passende lokale IPv4-Adresse auswählen. Dann „Neue Partie“ und die eigene Figur gestalten.
2. **Einladung** pro Gast einzeln kopieren und privat weitergeben. Sie berechtigt zur Kontrolle genau eines Platzes. Nur im vertrauten Netz verwenden. Die Übertragung ist unverschlüsselt. Keine Portweiterleitung ins Internet einrichten.
3. **Gast** kopiert die vollständige Einladung in die Zwischenablage, wählt „Mit Einladung beitreten“ und erstellt die eigene Figur. Die neue Partie beginnt, wenn alle Plätze belegt sind. Bei einem Verbindungsabbruch läuft die Partie weiter. Solange dieselbe Sitzung offen ist, genügt im Gastfenster „Letzten Platz erneut verbinden“.
4. **V** öffnet Gruppe und Handel. Zielplatz, Warenart und Menge wählen. Eine Lieferung benötigt zwei Spielsekunden. Jeder führt seinen eigenen Talabschnitt mit eigener KI. Die Abschnitte sind über Warenlieferungen und gemeinsame Ziele verbunden. Es gibt noch keinen begehbaren Übergang zu Verbündeten.
5. **F**, **J** und **K** öffnen Dorf, Familie und Stammbaum. Nach dem gemeinsamen Sieg über **J** je eine Expedition packen und bestätigen. Vor dem Niltal müssen alle die nötige Forschung und einen Erben haben. Die Gruppe wechselt gemeinsam.
6. **Neustart** nach einem Tod ohne Erben betrifft die gesamte aktuelle Zone. Alle Plätze bestätigen. Frühere Siedlungen bleiben erhalten. Bei einem Tod mit Erben übernimmt nur an diesem Platz das älteste Kind.
7. **Fortsetzen** auf dem bisherigen Host-PC. Für LAN zuerst wieder die private Adresse wählen, dann „Als Host fortsetzen“. Neben jeder gespeicherten Figur die neue Einladung kopieren. Jeder Gast kopiert seine neue Einladung und wählt „Mit Einladung zurückkehren“. Sobald alle Plätze verbunden sind, läuft die Partie ab dem gespeicherten Zeitpunkt weiter. Die Dateien `lumen_pc5.0` und `lumen_pc5.1` liegen beim Host.

**Verbindung prüfen** · Die Lobby des Hosts zeigt die gewählte Adresse oder „Nur dieser PC“. Gäste sehen ihren Platz und die Zahl der verbundenen Spieler. Im Gruppenfenster **V** sieht der Host die Antwortzeit pro Gast und jeder Gast seine Antwortzeit beim Host. Der Wert in Millisekunden enthält die Verarbeitung auf beiden PCs.

[PC-5-Entscheidungen](docs/decisions/015-PC5-Koop.md) · [Prüfbericht](docs/test-reports/PC-5.md)

## PC-4 · Familie und Aufbruch ins Niltal

Starte `Builds/Windows-PC4/LUMEN.exe` mit dem zugehörigen Datenordner und den Bibliotheken. Die [PC-4-Szene](Assets/Scenes/RiverDynastyPC4.unity) verwendet einen eigenen Kampagnenspielstand. **Enter** startet den Editor. Die Schritte für Profil, Figur und Hochzeit unter PC-3 gelten auch hier. **J** öffnet die Familie und zeigt die noch fehlenden Ziele. Die Zeit läuft weiter.

- Nach der Hochzeit mit **J** für jedes Kind einzeln die Familienentscheidung treffen. Namen anklicken und tippen oder einen Vorschlag übernehmen. Die Kindheit dauert im Test pro Kind drei aktive Spielminuten. Bei früher Nachfolge überspringt die Erzählung die restliche Kindheit.
- **K** öffnet den Stammbaum auch direkt im Spiel. Die Linien verbinden die Eltern mit allen Kindern. Mit den Pfeilen durch die Geschwister blättern. „Eltern“ führt eine Generation zurück, „Nachfolge“ zur nächsten und „Heute“ zur amtierenden Führung. Ein goldener Ring kennzeichnet den Erben im Dorf. Bei Tod oder Epochenwechsel übernimmt immer das älteste Kind.
- Nach dem ersten Sieg über **J** eine Expedition ins Hochland vorbereiten. Waren, Bewohner und Truppen wählen und vor dem Aufbruch die Schwierigkeit festlegen. Eine bestehende Ehe bleibt erhalten.
- Unter **Vermächtnis und Chronik** lassen sich die Bestände der früheren Siedlungen prüfen und Überschusslieferungen umschalten.
- Für die Bronzezeit müssen beide Steinzeitzonen gewonnen, Feuer und Steinwerkzeuge erforscht und ein Erbe vorhanden sein. Beim bestätigten Aufbruch ins Niltal übernimmt der Erbe. Die bisherige Führung reist mit und ist am Lager am türkisfarbenen Ring erkennbar. Die Übergangstafeln lassen sich mit **Enter** schließen und in der Chronik erneut aufrufen.
- Stirbt die Führung mit Erben, geht das Spiel am Standort des Erben weiter. **J** zeigt die Richtung zu zurückgelassener Ladung. Mit **E** am Todesort aufheben.
- Ohne Erben nur die aktuelle Zone neu beginnen. Für die Steinzeit ist die Kultur erneut wählbar. Im Niltal ist bisher nur Ägypten verfügbar. Bei einer militärischen Niederlage öffnet sich die Zonenauswahl. Bereits zugestellte Importe gehen mit dem Versuch verloren. Die Expedition wird einmal übernommen und laufende Lieferungen bleiben erhalten.

**LUMEN → Build PC-4 Windows x64** erstellt `Builds/Windows-PC4/LUMEN.exe`. Die Sicherungen `lumen_pc4.0` und `lumen_pc4.1` liegen getrennt von älteren Versuchen unter `Application.persistentDataPath`. [Entscheidungen](docs/decisions/014-PC4-Dynastie.md) · [Prüfbericht](docs/test-reports/PC-4.md)

## PC-3 · Menschen im Flusstal

Starte `Builds/Windows-PC3/LUMEN.exe` mit dem zugehörigen Datenordner und den Bibliotheken. Alternativ die [PC-3-Szene](Assets/Scenes/RiverPeoplePC3.unity) in Unity öffnen. Die Grundsteuerung von PC-2 gilt weiter.

1. **Enter** öffnet nach der Wahl der Schwierigkeit und der KI den 3D-Editor. Namen anklicken und tippen. Mit **Tab** zwischen Identität, Gesicht und Körper wechseln. Der Regler unter der Figur dreht die Vorschau. Die Porträtansicht zeigt die Gesichtszüge im Detail.
2. Für beide Dörfer **Pfyn** oder **Cortaillod** wählen. Gleiche Herkunft ist erlaubt. Die fiktive Zone liegt im Schweizer Mittelland um 3800 v. Chr. [Hintergrund und historische Quellen](docs/decisions/013-PC3-Flusstal.md).
3. **Enter** startet die Partie. **F** öffnet die Dorfübersicht. Eine erwachsene Person auswählen und in ihre Nähe gehen. Die Richtungsangabe hilft beim Wiederfinden. Die Zeit läuft während des Gesprächs weiter.
4. Gemeinsam beginnen. Am eigenen Lager mit **F** ein Holz abholen oder selbst mit **E** sammeln. Das Holz der gewählten Person mit **F** übergeben. Am Lager mit **F** die Sitzbank für einen Stein bauen. Die Aktionsschaltfläche erscheint jeweils in Reichweite.
5. Die Person erneut aufsuchen und nach einer Ehe fragen. Erst nach der Antwort die eigene Entscheidung treffen. Auch nach dem Sieg ist dieser Weg noch möglich. **E** bleibt für Arbeitsaufträge verfügbar.

Es gibt ein lokales Profil und eine aktive Partie. Beim nächsten Start lädt die Anwendung den letzten Stand. Eine neue Partie nach Sieg oder Niederlage ersetzt die abgeschlossene Partie. Die Sicherungen `lumen_pc3.0` und `lumen_pc3.1` liegen unter `Application.persistentDataPath`. **LUMEN → Build PC-3 Windows x64** baut die Szene. **LUMEN → Test PC-3 River People** prüft die Simulation.

## PC-2 · Die Siedlung im Flusstal

Für den lokalen Test `Builds/Windows-PC2/LUMEN.exe` mit dem zugehörigen Datenordner und den Bibliotheken starten. Im Editor die [PC-2-Szene](Assets/Scenes/ValleyFrontPC2.unity) öffnen. Die Zonenauswahl enthält das Flusstal. Schwierigkeit und Persönlichkeit der KI wählen und mit **Enter** starten.

**Erste Partie** · Am Start **B**, dann **1** drücken. Die grüne Werkstatt rechts vom Lager mit einem Linksklick setzen. Bewohner tragen Holz und Stein zur Werkstatt und bringen fertiges Werkzeug ins Lager. Mit **B**, dann **3** eine Kaserne auf einem anderen freien Platz errichten. Dafür zum näheren Feld rechts vor dir hinunterschauen. Unter **G** Nahkämpfer ausbilden, sobald Material und Werkzeug verfügbar sind. Der Vorrat zeigt freie und unterwegs befindliche Waren.

| Eingabe | Aktion |
|---|---|
| WASD und Maus | Gehen und umsehen. Der Kompass zeigt Richtung, Sektornummer und Besitzer. |
| E | Rohstoff in Reichweite sammeln, Sammeln abbrechen oder am Lager abliefern. Bewohner anvisieren und Sammelpriorität wählen. Bei eigenen Kämpfern die Auswahl umschalten. |
| B, dann 1 bis 5 | Werkstatt, Hütte, Kaserne, Zivilposten oder Militärposten vorschauen. Linksklick bestätigt, Rechtsklick verwirft. |
| Tab oder Esc | Siedlung und Speicherung öffnen oder zurück ins Spiel. Alle Fenster lassen die Welt weiterlaufen. |
| T und G | Forschung oder Truppenverwaltung öffnen. Nach dem Sieg zeigt G das Ergebnis. |
| Q und 1 bis 4 im Feld | Alle eigenen Truppen auswählen und Linie, Keil, Block oder Defensivformation setzen. |
| Rechtsklick, Leertaste, H, R | Zum sichtbaren Ziel marschieren oder einen Gegner angreifen, bei dir sammeln, Zielposition halten oder zurückziehen. |
| Linksklick im Feld | Selbst einen sichtbaren gegnerischen Kämpfer im Nahbereich treffen. Zuvor Ladung abgeben. Ein Schlag pro Sekunde als Testwert. |
| L | Deutsch oder Englisch |

Erkunde den Nordosten und führe Truppen nach. Verteidige das eigene Lager. Eine unverteidigte gegnerische Region kann durch eigene Truppen übernommen werden. Nach dem Sieg kannst du im Tal weiterarbeiten. Bei militärischer Niederlage mit lebendem Anführer bleibt das Ergebnis in der Zonenauswahl erhalten. Beim Tod ohne Erben wird nur das Flusstal mit derselben Schwierigkeit und KI neu begonnen.

PC-2 führt eine laufende Partie. Der nächste Start lädt sie automatisch. Zwei wechselnde Sicherungen `lumen_pc2.0` und `lumen_pc2.1` liegen unter `Application.persistentDataPath`. **LUMEN → Build PC-2 Windows x64** baut nur diese Szene. **LUMEN → Test PC-2 Valley** prüft die Simulation. [Entscheidung 012](docs/decisions/012-PC2-Flusstal.md) · [Testanleitung](docs/test-reports/PC-2.md)

## PC-1 · Erste Holzlieferung im Flusstal

Die eigenständige [PC-1-Szene](Assets/Scenes/RiverCampPC1.unity) startet direkt in der Ego-Perspektive. Für die lokale Windows-Version `Builds/Windows-PC1/LUMEN.exe` mit dem zugehörigen Datenordner und den Bibliotheken zusammenlassen. Build und Spielstände gehören nicht ins Git-Repository.

**Selbst arbeiten** · Zum Holzstapel links gehen, den Blick auf die Stämme richten und **E** drücken. Bis zur Aufnahme in Reichweite bleiben. Mit der Ladung zum offenen Eingang des Lagers rechts gehen, den Eingang anvisieren und nochmals **E** drücken.

**Delegieren** · **F** beauftragt den Bewohner mit einer Lieferung. Sein Weg und die Ladung sind sichtbar. Das Auftragsfenster zählt eigene und delegierte Lieferungen getrennt. Bei sechs eingelagerten Einheiten ist die Runde abgeschlossen. Im Auftragsfenster kann man auch vorher eine neue Runde bestätigen.

| Eingabe | Aktion |
|---|---|
| WASD, Maus oder Pfeiltasten | Gehen und umsehen |
| E oder Linksklick | Anvisiertes Holz aufnehmen, abliefern oder den Bewohner beauftragen |
| F | Eine Lieferung beauftragen oder fortsetzen |
| C | Eigenes Sammeln abbrechen, sonst den Auftrag des Bewohners zurücknehmen. Bereits aufgenommenes Holz bleibt beim Träger. |
| Tab oder Esc | Aufträge, Rundenneustart und Spielende. Die Simulation läuft im Dialog weiter. |
| L | Deutsch oder Englisch |

Beim Fokusverlust, Beenden und regelmäßig während der Runde schreibt PC-1 eigene Dateien unter `Application.persistentDataPath` mit den Namen `lumen_pc1.0` und `lumen_pc1.1`. Die älteren Szenen behalten ihre Speicherstände und Regeln.

Zum Nachbauen Unity 6000.7.1f1 mit Ziel Windows x64 öffnen und **LUMEN → Build PC-1 Windows x64** auswählen. Der Eintrag baut nur die PC-1-Szene. **LUMEN → Test PC-1 River Camp** prüft die Wirtschaft. [Prüfbericht](docs/test-reports/PC-1.md) · [Entscheidung 011](docs/decisions/011-PC1-Flusstal.md)

## Bisherige Prototypen

In Unity die jeweilige Szene öffnen und Play drücken. Android-Bauanleitungen und Flux-Verhalten beziehen sich auf den jeweiligen früheren Stand. M7 ist im bisherigen Lobby-Prototyp über **Raumfahrt · M7** erreichbar. Der dortige Kamerawechsel gehört nur zum alten Versuch.

## M6.1 · Bronzezeit im Niltal

Die erste spielbare Bronzezeit-Zone ist Teil der Kampagne in [StoneAgeZoneM2](Assets/Scenes/StoneAgeZoneM2.unity). Zum Freischalten im Flusstal und Hochland siegen, **Feuer** und **Steinwerkzeuge** erforschen und beide Siedlungen über **Abreisen → Vermächtnis** übergeben. Dann **Epochenwechsel → Bronzezeit** wählen. Nach der zweisprachigen Texttafel ist **Niltal · Ägypten** ausgewählt.

Im Niltal eine Werkstatt bauen und zuerst **Kupferarbeit**, dann **Zinnbronze** erforschen. Die Werkstatt verarbeitet die begrenzte Metallladung automatisch und nutzt danach wieder Holz und Stein. Kornspeicher und Bogenbau sind weitere Forschungswege. Frühere Siedlungen liefern Überschüsse.

**LUMEN → Test M6 Nile Valley** prüft die Domäne im Editor. **LUMEN → Build M6 Android APK** erzeugt `Builds/Android/LUMEN-M6.apk`. [Entscheidung und Quellen](docs/decisions/009-Niltal.md) · [M6-Prüfbericht](docs/test-reports/M6.md)

## M5/M6 · Koop im lokalen Netz testen

In [StoneAgeZoneM2](Assets/Scenes/StoneAgeZoneM2.unity) in der Lobby **Koop LAN** öffnen. Alle Teilnehmer brauchen denselben M6-Stand. Nur in einem vertrauenswürdigen Netz verwenden. Die Übertragung über UDP 43752 ist unverschlüsselt.

1. Der Host wählt zwei bis vier Spieler, ein bis vier Gegner, Schwierigkeit und einen freien Speicherplatz. **Host starten** öffnet die Sitzung. Bei einem belegten Platz lädt **Host fortsetzen** die gespeicherte Partie mit ihren bisherigen Einstellungen.
2. Der Host kopiert für jeden Gast dessen eigene Einladung und teilt ihm zusätzlich seine lokale IPv4-Adresse mit. Gäste tragen beides ein und wählen **Beitreten**. Die Zone startet, sobald alle verbunden sind.
3. Oben eine Ware auswählen, den Empfänger mit **→ P…** wechseln und eine Einheit senden. Die Bauknöpfe nutzen den ersten freien Bauplatz. Die Gebietstasten schicken die eigene Armee in einen der acht Sektoren.
4. Nach Gastverlust dieselbe Einladung erneut verwenden. Nach einem Neustart des Hosts den bisherigen Speicherplatz laden und neue Einladungen verteilen. Solo-Spielstände bleiben getrennt.

Nach einem gemeinsamen Sieg wählt jeder seine eigene Ladung. Antippen erhöht die Menge bis zur verfügbaren Grenze und setzt sie danach auf null zurück. Sobald alle die Abreise bestätigt haben, wechselt die Gruppe zur nächsten Zone. Vor der Bronzezeit muss jede Zivilisation beide Schlüsseltechnologien erforscht haben. Koop verwendet weiterhin die Sektoransicht. [Entscheidung D06](docs/decisions/008-Coop.md) · [M5-Prüfbericht](docs/test-reports/M5.md)

## M2/M3/M4 spielen (KI, Kampf, Flux, zweite Zone, Vermächtnis & Epochenwechsel)

Im Unity-Projekt [StoneAgeZoneM2](Assets/Scenes/StoneAgeZoneM2.unity) im Querformat starten. Vor Zonenbeginn lassen sich ein vorhandener Spielstand fortsetzen, die Zone (`stone_zone_1` Flusstal / nach Sieg `stone_zone_2` Hochland inkl. freiwilligem Rückbesuch in Vermächtnis-Siedlungen) sowie Schwierigkeit und KI-Persönlichkeit wählen (während der Zone unveränderlich). Nach einem Zonensieg übergibt **Abreise → Vermächtnis** die Siedlung ans Hintergrundmodell (D04a/D04b); sind beide Pflichtzonen gewonnen und die Schlüsseltechnologien erforscht, öffnet **Epochenwechsel** den Übergangsfilm-Platzhalter (überspringbar und über die **Chronik** erneut abrufbar). Unten wechseln **Bauen**, **Militär**, **Forschung** und **Flux** (Reichweiten-Upgrade und Zeitreise inkl. D04c-Lieferungs-Rollback); beim App-Wechsel in den Hintergrund wird automatisch crashsicher gespeichert (D13). Keine Pause, kein Tempowechsel, keine KI-Diplomatie. [M2-Prüfbericht](docs/test-reports/M2.md) · [M3-Prüfbericht](docs/test-reports/M3.md) · [M4-Prüfbericht](docs/test-reports/M4.md)

## M1 · Steinzeit-Wirtschaftsdemo

Im Unity-Projekt [StoneAgePrototype](Assets/Scenes/StoneAgePrototype.unity) doppelklicken, die Game-Ansicht im Querformat einstellen und Play drücken. Beim Start entstehen Karte und Figuren. Ein neuer Play-Lauf beginnt von vorn.

1. Wähle **Werkstatt** und tippe ein gelbes Feld an. Erneutes Tippen auf die Schaltfläche beendet die Bauauswahl. Der Bau kostet drei Holz und zwei Stein.
2. Beobachte die Träger. Oben steht die verfügbare Menge je Ware im Verhältnis zur Kapazität. Eine Werkstatt verarbeitet je ein Holz und einen Stein zu einem Werkzeug. Tippe auf die Werkstatt oder die Vorkommen für Details.
3. Baue eine **Hütte**, sobald zwei Holz, ein Stein, eine Nahrung und ein Werkzeug verfügbar sind. Der Wohnbau verwendet vorläufige Testwerte aus [StoneAge.json](Assets/Lumen/Resources/StoneAge.json).
4. Wähle eine Figur und dann **Augenhöhe**. **Zurück** stellt die vorige Ansicht wieder her. **Übersicht** setzt die Kamera zurück.
5. Ziehen verschiebt die Karte. Mausrad oder zwei Finger zoomen, rechte Maustaste mit Ziehen oder eine Zweifingerdrehung rotieren. Die Schaltfläche oben rechts wechselt zwischen Deutsch und Englisch.

Die Zone ist eine endliche Wirtschaftsdemo. Verbrauchte Vorkommen wachsen im Test nicht nach. [M1-Prüfbericht](docs/test-reports/M1.md)

- [Spielregeln](LUMEN_Game_Design_Document.md) · [Technik](LUMEN_Technik_und_Entwicklungsplan.md) · [Projektregeln](AGENTS.md)
- [Backlog und Abnahme](docs/Backlog.md) · [Prüfbericht](docs/test-reports/M0.md)
- Entscheidungen zu [Simulation](docs/decisions/001-Simulation.md), [Speicherung](docs/decisions/002-Persistence.md), [Netzwerk](docs/decisions/003-Network.md), [Spieldaten](docs/decisions/004-Content.md), [Kampf/Territorium (D03)](docs/decisions/005-Combat-Territory.md), [Flux/Lebenszyklus (D01, D13)](docs/decisions/006-Flux-Lifecycle.md) und [Vermächtnis/Kampagne (D04)](docs/decisions/007-Legacy-Campaign.md)

Die [M1-Testanleitung](docs/test-reports/M1.md) beschreibt die früheren Prüfungen mit virtuellem Touchscreen. Für frühere Android-Modulprüfungen heute `-RequireUnity -IncludeAndroid` verwenden. Die Android-Einstellungen und Test-APKs sind weiterhin über das Unity-Menü **LUMEN** erreichbar.
