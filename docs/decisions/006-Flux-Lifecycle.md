# 006 · Flux-Reichweite, Neustartgrenze und Mobile-Lebenszyklus (D01, D13)

Status: FEST (vom Auftraggeber am 29.12.2026 für M3 bestätigt).

## Festgelegte Regeln
1. **Neustart ohne ausreichende Flux-Energie (D01a):** Verliert der Spieler eine Zone und besitzt nicht genügend Flux-Energie für eine Zeitreise, wird die **laufende Epoche neu gestartet** (alle abgeschlossenen Zonen der laufenden Epoche werden zurückgesetzt, Start wieder bei Zone 1 der Epoche auf einer neuen `TimelineId`). Das persistente **Meta-Ledger** (Flux-Kontostand, gekaufte Reichweiten-Upgrades, bereits eingelöste `RewardClaimIds`, Buchungsjournal) sowie `UserSettings` bleiben dabei erhalten.
2. **Reichweite von Flux-Zeitreisen und Upgrades (D01b):** In M3 gelten Flux-Zeitreisen und Reichweiten-Upgrades strikt **innerhalb der aktiven Zone**. Zonen- und epochenübergreifende Zeitreisen bleiben technisch gesperrt (`CrossZoneLocked`), bis eine spätere Freigabe mit Vermächtnis- und Handels-Timeline erfolgt.
3. **Offline-App-Lebenszyklus im Hintergrund (D13):** Beim Wechsel in den Hintergrund oder beim Beenden der App (z. B. Anruf) im Offline-Einzelspieler wird der Zustand automatisch crashsicher gespeichert und die Simulationsuhr angehalten. Beim Zurückkehren setzt die Simulation nahtlos am gespeicherten Tick fort. Es gibt weiterhin **keinen** manuellen Pause-Button und keine Tempowahl.

## Unveränderliche Leitplanken
- Kein kaufbares oder durch Werbung verdienbares Flux.
- Keine Rückerstattung verbrauchter Flux-Energie durch Zeitreise; keine doppelten Siegprämien für dieselbe `RewardClaimId`.
- PvP-Zeitreisen werden im Domänenkern hart abgewiesen (`ForbiddenInPvp`).
