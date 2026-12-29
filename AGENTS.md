# AGENTS.md – LUMEN

## Project intent
LUMEN (no slogan yet) is an original mobile cozy real-time settlement strategy game spanning human technological history to an interactive first-person space-building endgame. Expanders are its recurring explorers. Android/iOS, phones/tablets, landscape, DE/EN. The player develops real economic chains, conquers zones and leaves a self-sustaining Economic Legacy. Use Unity/C#/URP. It is not a recreation of another game or its protected assets.

Read the full LUMEN_Game_Design_Document.md and LUMEN_Technik_und_Entwicklungsplan.md (root or docs/) before major work. Master prompt describes the first staged assignment. If documents conflict, stop for the conflicting choice; FEST is approved, ENTWURF is provisional, OFFEN must be resolved before implementing that feature. Ask owner before changing approved game rules.

## Product invariants (must preserve)
- No manual pause, selectable speeds or zone time limits. Zones end by win (all enemies defeated) or loss. The offline mobile lifecycle must safeguard saves; don't introduce a playable pause.
- AI enemies build and attack dynamically with fair economics and visibility. Personality profiles; no cheating or hidden adaptive difficulty. Difficulty selectable before each zone, fixed while playing. No diplomacy with enemy AI.
- Calm deliberate combat, provisional 1s attack interval configurable; no blood/gore. Select individual characters, group units, formations. No military supply/upkeep of food, ammunition, equipment. Training/creation cost resources.
- Autonomous work, selectable people; housing produces new Expanders. No required family/social simulation. Civil and military outposts expand territory. All enemy buildings transferred on conquest; opposing civilians flee at map edge and cannot be targeted. New own workers/inputs required to use buildings.
- Physical economic stock/transport, real input/output, tech and complexity evolve with epoch. Hybrid research (key tech + free priorities + practical discoveries). Epochenende requires wins of necessary zones AND key technologies.
- Expedition transfers and previous settlements persist; automated legacy exports only real surplus after local needs, never force a return. Returning for adjustments/modernization voluntary.
- Flux earned from victory, spent on rewind/upgrades, starts within zone. No purchasable/ad-rewarded Flux. Meta ledger, upgrade and reward claim outside revertible timeline. No duplicate claim after rewind; insufficient Flux => restart (scope pending). No PvP rewind. Artifact rules/PvP Impulse unsettled: don't implement without approval.
- Original stylized detailed 3D. Strategy camera and eye-height observation from Stone Age; later interactive first person + strategy. Historic transition films with accurate, sourced, culturally respectful facts and clear separation of fiction. Music with deliberate quiet intervals and event introductions/repetition after inactivity; ambient responds to location. No borrowed copyrighted assets/music.
- Campaign and co-op first (separate adjacent allied civilizations, each economy/army/research), then PvP, then free play/sandbox. Offline solo, optional accounts/cloud, network play opt-in. No online/ads blocking solo.
- Free-to-play, ads plus one-time permanent ad-free at target €2.99; no pay-to-win/paid advantage/forced ad for progression. Ad placement/SDK services need approval, test fakes first; no manual pause.
- German & English at release, all UI localization-ready, no slogan without owner's request.

## Engineering
- Inspect workspace and Git before edits. Respect existing user changes; no reset, destructive migrations, external publishing or cloud/SDK cost without request. Never commit credentials or personal data. Use original/licensed assets.
- Verify Unity/URP/package versions and build support. Don't claim current behavior without verifying relevant official docs. Keep domain pure C# where feasible, Unity presentation/input separate; stable IDs and data-driven content, versioned save/DTOs.
- Authoritative fixed-tick simulation independent of FPS. Validate commands for player/AI/network. Use stable order/RNG, verify deterministic Replay/StateHash or use authority+snapshots; never assume Unity Physics determinism. No UI directly mutates state.
- Inventory reservation + transaction invariants: no negative/double inventory; stable ownership/transactions. Legacy aggregate and full zone cannot both run simultaneously. Flux rewind must atomically debit persistent meta and restore snapshot; no duplicate rewards/exports across time.
- Limit CPU/memory, LODs/pooling/path budgets; actual device profiling before performance claims. Store schema, content and save version; validation/migrations and crash-safe backups.
- Build abstractions only as needed; docs/decisions record meaningful changes and unresolved choices. Keep public API names English, user-facing communication German, UI localized DE/EN.
- Incrementally implement stages. First real prototype M1 before KI/combat (M2), flux (M3), legacy (M4), co-op (M5). Don't claim full game or fabricate terminal output, test/device results, assets or successful iOS builds. If tools missing, say so and provide reproducible instructions.
- For each task: inspect, propose short plan, implement small verifiable slice, run tests, report paths/diffs/test outcomes/failures/untested items and next step. Update README/backlog/test report. Do not start subsequent major milestone without approval.
