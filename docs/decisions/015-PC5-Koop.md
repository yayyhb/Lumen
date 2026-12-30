# 015 · PC-5 und die Nachfolge im Koop

30.12.2026 · Aufbau auf [PC-4](014-PC4-Dynastie.md) und [M5](008-Coop.md). Die Entscheidung ersetzt für PC-5 die Flux- und Zeitreiseregeln des älteren Koop-Versuchs.

## D06 · Beschluss

Bei Tod mit Erben übernimmt das älteste Kind der betroffenen Führung. Die anderen behalten ihre Personen und Fortschritte. Bei Tod ohne Erben beginnt die Gruppe die aktuelle Zone gemeinsam neu. Frühere Zonen bleiben erhalten.

## Umsetzung im Versuch

- Zwei bis vier Plätze einschließlich Host. Jeder Platz hat eine eigene PC-4-Simulation, eine gegnerische KI und eigene Personen, Lager, Forschung und Streitkräfte. Die Kombination aus Platz und lokaler Kennung identifiziert eine Person. Gleiche Kultur oder derselbe Name verleihen keine Rechte an einer anderen Siedlung.
- Der [Host](../../Assets/Lumen/Networking/Alliance.cs) verarbeitet die Absichten pro Verbindung in Reihenfolge und bewegt die Figuren in festen Takten. Die Nachrichten nennen Platz, aktuelle Person, Zonenrevision, Takt und Sequenznummer. Eingaben aus der Zukunft, ältere als zwei Spielsekunden und doppelte Befehle werden zurückgewiesen. Kein Rücksprung, keine Belohnung in Flux.
- Beim Handel werden freie Ware und Zielkapazität geprüft. Am Ausgang wird die Menge entnommen und am Ziel Platz gebunden. Nach zwei Spielsekunden wird die Sendung verbucht. Eine offene Lieferung verhindert den Aufbruch. Bei einem gemeinsamen Neustart werden die beiden aktuellen Lager aus den Eintrittszuständen wiederhergestellt. Damit entfallen auch interne Transporte des verworfenen Versuchs. Die noch laufenden Importe aus Altsiedlungen bleiben bestehen.
- Erst wenn jeder Abschnitt gesichert ist, kann die Gruppe aufbrechen. Alle legen eigene Ladungen fest. Die letzte Bestätigung löst eine erneute Prüfung aller Manifeste und eine gemeinsame Speicherung aus. Bei einem Schreibfehler bleibt die Gruppe in der bisherigen Zone. Die nächste Region beginnt mit der vom Host gewählten Schwierigkeit und KI-Persönlichkeit.
- Beim Tod ohne Erben darf jeder die regional zulässige Kultur neu wählen. Die Schwierigkeit bleibt gleich. **Entwurf für den Spieltest** · Eine militärische Niederlage beendet ebenfalls den Gruppenversuch. Sie hat bei Gleichzeitigkeit Vorrang. Der Host wählt die nächste Schwierigkeit. Die Gruppe bestätigt den neuen Versuch. Im Niltal ist bisher nur Ägypten zulässig.

## Transport und Wiederherstellung

Die [Verbindung](../../Assets/Lumen/Networking/AllianceLan.cs) verwendet TCP mit begrenzten Nachrichtenlängen und einem eigenen PC-5-Protokoll. Standardmäßig ist der Host nur auf demselben PC erreichbar. Für LAN ist eine private IPv4-Adresse zu wählen. Es gibt keine Vermittlung, Konten oder Verschlüsselung. Einladungen bleiben während der Sitzung gültig und dürfen nur an den vorgesehenen Gast gehen. Die alte M5-Verbindung und ihre Spielstände bleiben unverändert.

Der Gast sieht eine gefilterte Kopie des eigenen Abschnitts und eine kleine Gruppenübersicht. Die KI-Pläne und gegnerischen Bestände werden ausgeblendet. Der Host schließt eine inaktive Verbindung nach vier Sekunden. Die Bewohner arbeiten autonom weiter. Gehaltene Bewegungen verfallen, eine offene Zusage für diesen Platz erlischt. Ein Gast kann nach getrennter Verbindung denselben Platz wieder einnehmen.

Der [Gruppenspeicher](../../Assets/Lumen/Persistence/AllianceSave.cs) umfasst alle Gebiete, die laufende Fracht, die Zonenrevision und die Sequenzen. Zwei abwechselnde Dateien, Prüfsumme und Rücklesen vor dem Ersetzen schützen die letzte vollständige Fassung. Der Host stellt die Gruppe lokal wieder her und erzeugt neue Einladungen. Verbindungsdaten und unbestätigte Reisepläne werden nicht gespeichert.

Beim Laden zeigt die Host-Lobby die gespeicherten Figuren und wartet auf alle Plätze. Erst dann beginnt die Simulation wieder. Ein Abbruch in der Lobby lässt den Spielstand unverändert. In einer laufenden Partie hält der Ausfall eines Gastes die Gruppe weiterhin nicht an. Für den schnellen Wiedereinstieg behält das Gastfenster die zuletzt erfolgreich genutzte Einladung im Arbeitsspeicher. Nach einem Host-Neustart ist eine neue Einladung nötig.

Der Host misst die Antwortzeit je Gast mit einer fortlaufenden Kennung im regulären Spielverkehr. Je Verbindung ist höchstens eine Messung offen. Der Gast sendet die Kennung bei der nächsten Schreibmöglichkeit zurück. Der angezeigte Wert schließt die Wartezeit bis zur Verarbeitung in beiden Spielinstanzen ein. Verbindungswerte werden beim Trennen verworfen und haben keinen Einfluss auf Simulation oder Spielstände.

Die Welt besteht im Versuch aus getrennten Talabschnitten. Die Gruppe kann noch keine gemeinsame Grenze zu Fuß überqueren und keine Truppen im Gebiet der Verbündeten einsetzen. Der historische Weg folgt den drei bisherigen Zonen. [Prüfbericht](../test-reports/PC-5.md)
