# Fantasy Idle Clicker

## What This Is

A 2D Unity idle/clicker game with a fantasy theme. The player clicks a resource node (mine, crystal, magical tree) to earn gold, then spends gold on helpers, buildings, and upgrades that automate income. A prestige/rebirth system provides long-term progression. Targets both PC/WebGL and mobile.

## Core Value

The click-earn-upgrade loop must feel satisfying and functional end-to-end — clicking produces gold, gold buys upgrades, upgrades increase income, and the cycle compounds.

## Requirements

### Validated

(None yet — ship to validate)

### Active

- [ ] Click a fantasy resource node to earn gold
- [ ] Buy helpers that auto-generate gold per second
- [ ] Buy buildings that auto-generate gold per second
- [ ] Purchase upgrades that multiply click power or idle income
- [ ] Prestige/rebirth system — reset for permanent multipliers
- [ ] Side panel UI for upgrades, helpers, buildings
- [ ] JSON-based save/load system
- [ ] Offline income calculation on return
- [ ] Responsive layout for PC and mobile
- [ ] Scene guidance documentation (structure, objects, components)

### Out of Scope

- Scene creation and asset work — handled by user manually
- Multiple zones/biomes — deferred past v1
- Achievements system — deferred past v1
- Sound/music implementation — deferred past v1
- Multiplayer/leaderboards — complexity too high for v1
- Cloud saves — JSON local file is sufficient for v1

## Context

- Existing Unity project (Unity 2D) — project structure already in place
- User handles scene setup, asset import, and visual design
- Claude provides all C# scripts and scene structure guidance
- Cookie Clicker is the primary design reference
- Fantasy theme: think mines, crystals, gold, wizards, dragons — not modern/sci-fi

## Constraints

- **Tech stack**: Unity 2D, C# scripts only — no third-party plugins unless essential
- **Asset boundary**: Claude writes code and provides scene structure guidance; user builds scenes and assigns assets
- **Platform**: Must work on both desktop (mouse) and mobile (touch) — responsive UI required
- **Save format**: JSON serialization to local file (not PlayerPrefs)

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| JSON save over PlayerPrefs | More flexible, handles complex game state, portable | — Pending |
| Side panel UI layout | Classic clicker layout (Cookie Clicker style), proven UX | — Pending |
| Prestige as core loop | Standard clicker retention mechanic, keeps minimal scope interesting | — Pending |
| No third-party plugins | Reduce dependency complexity, Unity built-ins sufficient | — Pending |

---
*Last updated: 2026-03-01 after initialization*
