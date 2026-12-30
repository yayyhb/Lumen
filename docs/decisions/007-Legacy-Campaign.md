# 007 · Wirtschaftliches Vermächtnis, Expedition und Epochenwechsel (D04)

Status: FEST (vom Auftraggeber am 29.12.2026 für M4 bestätigt).

## Festgelegte Regeln
1. **Übergabezeitpunkt & freiwillige Optimierung (D04a):** Nach einem Zonensieg ist sowohl die sofortige Abreise als auch eine freiwillige Weiteroptimierung ohne Zeitdruck möglich (keine zweite Siegesprämie). Die Übergabe ins Wirtschaftliche Vermächtnis (`LegacySettlementState`) erfolgt atomar bei expliziter Abreise aus der eroberten Zone.
2. **Aktive Spielzeit & Sicherheitsreserve (D04b):** Altsiedlungen laufen ausschließlich in aktiver Spiel-/Kampagnenzeit (kein Offline-Realzeit-Farming). Vor Exporten deckt eine Altsiedlung zuerst ihren Eigenbedarf plus eine konfigurierbare Sicherheitsreserve (Prototyp-Standard `25 %` der Lagerkapazität). Nur echter Überschuss oberhalb dieser Reserve wird im Rahmen der Transportkapazität exportiert. Bei Defizit gilt `Export = 0` ohne Strafe und ohne Pflichtalarm.
3. **Timeline-Grenze bei Flux-Zeitreise (D04c):** Laufende Legacy-Lieferungen und Exporte während einer aktiven Zone sind an den Zonen-Snapshot/das Timeline-Journal gekoppelt. Bei einer Flux-Zeitreise werden sie gemeinsam mit dem Zonenzustand sauber auf den Ziel-Tick zurückgerollt, sodass keine Lieferung doppelt gutgeschrieben oder dupliziert wird.

## Unveränderliche Leitplanken
- `ActiveZoneState` (volle `ZoneSimulation`) und `LegacySettlementState` (reduziertes Hintergrundmodell) laufen für dieselbe Zone **niemals gleichzeitig**.
- Rückbesuche in frühere Siedlungen sind freiwillig (keine Angriffe, Notfälle oder Rückkehrpflichten aus Altzonen).
- Epochenwechsel erfordert zwingend alle Pflichtzonensiege **und** alle Schlüsseltechnologien der Epoche.
- Übergangsfilme trennen dokumentarische Fakten klar von den fiktiven Expanders und sind im Prototyp als redaktionelle Platzhalter mit Überspringen und Chronik-Wiederholung umgesetzt.
