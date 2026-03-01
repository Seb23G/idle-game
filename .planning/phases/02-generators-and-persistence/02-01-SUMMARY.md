---
phase: 02-generators-and-persistence
plan: 01
subsystem: gameplay
tags: [scriptable-object, singleton, idle-economy, generators, passive-income]

# Dependency graph
requires:
  - phase: 01-click-loop
    provides: GameManager singleton with Gold property, GameEvents static event bus
provides:
  - GeneratorData ScriptableObject with exponential cost scaling and linear production
  - GeneratorManager singleton with purchase logic, production calculation, save/load API
  - GameManager.SpendGold for purchases without floating popups
  - GameManager.Update passive income tick using GoldPerSecond
  - GameEvents.OnGeneratorPurchased event
  - 10 fantasy-themed default generators with balanced economy values
affects: [02-02, 02-03, 03-prestige-and-offline]

# Tech tracking
tech-stack:
  added: []
  patterns: [ScriptableObject-data-driven-generators, fallback-defaults-for-inspector-testing, clone-array-for-save-safety]

key-files:
  created:
    - Assets/Scripts/Gameplay/GeneratorData.cs
    - Assets/Scripts/Gameplay/GeneratorManager.cs
  modified:
    - Assets/Scripts/Core/GameManager.cs
    - Assets/Scripts/Core/GameEvents.cs

key-decisions:
  - "Programmatic fallback generators via CreateDefaultGenerators() so game is testable without manually creating SO assets"
  - "GetOwnedCounts returns clone to prevent external mutation of internal state"
  - "SpendGold deducts gold through private setter (fires GoldChanged for HUD) but skips GoldEarned (no floating popups)"

patterns-established:
  - "ScriptableObject data + Manager MonoBehaviour pattern: static data in SO, runtime state in Manager"
  - "Fallback default pattern: Inspector-assignable arrays with programmatic defaults if empty"
  - "Clone-on-read for save-system-exposed arrays to prevent mutation"

requirements-completed: [GEN-01, GEN-02, GEN-03]

# Metrics
duration: 2min
completed: 2026-03-01
---

# Phase 2 Plan 1: Generator Backend Summary

**10 fantasy-themed generators with 1.15x cost scaling, passive gold/sec accumulation, and save-ready owned count tracking**

## Performance

- **Duration:** 2 min
- **Started:** 2026-03-01T20:15:49Z
- **Completed:** 2026-03-01T20:17:53Z
- **Tasks:** 2
- **Files modified:** 4

## Accomplishments
- GeneratorData ScriptableObject with exponential cost formula (baseCost * 1.15^owned) and linear production (baseProduction * owned)
- GeneratorManager singleton handling purchases via SpendGold (no floating popups), automatic GoldPerSecond recalculation, and save/load API
- GameManager extended with SpendGold method and frame-independent passive income tick in Update()
- 10 fantasy generators from Goblin Pickaxe (10 gold) to World Tree (75B gold) created as runtime fallbacks

## Task Commits

Each task was committed atomically:

1. **Task 1: Extend GameManager and GameEvents** - `bd06d65` (feat)
2. **Task 2: Create GeneratorData and GeneratorManager** - `ab46e72` (feat)

## Files Created/Modified
- `Assets/Scripts/Gameplay/GeneratorData.cs` - ScriptableObject defining generator type with GetCost/GetProduction formulas
- `Assets/Scripts/Gameplay/GeneratorManager.cs` - Singleton manager for generator state, purchases, production calculation, save/load
- `Assets/Scripts/Core/GameManager.cs` - Added SpendGold(double) and passive income Update() tick
- `Assets/Scripts/Core/GameEvents.cs` - Added OnGeneratorPurchased event with (int index, int owned) signature

## Decisions Made
- Used programmatic fallback generators (CreateDefaultGenerators) so the game is immediately testable without manually creating 10 ScriptableObject assets in Unity Editor
- GetOwnedCounts returns a clone array to prevent external code from mutating internal generator state
- SpendGold uses the private Gold setter (fires GoldChanged for HUD updates) but deliberately skips GoldEarned (no floating number popups on purchase)

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered
None

## User Setup Required
None - no external service configuration required. Generator system works out of the box with programmatic defaults. Users may optionally create ScriptableObject assets in Unity (Assets > Create > IdleGame > Generator) and assign them in the GeneratorManager Inspector to override defaults.

## Next Phase Readiness
- Generator backend complete, ready for save/load system (Plan 02) and generator UI panel (Plan 03)
- GeneratorManager.GetOwnedCounts/SetOwnedCounts API exposed for persistence integration
- GameEvents.OnGeneratorPurchased event available for UI binding

## Self-Check: PASSED

All 4 source files verified on disk. Both task commits (bd06d65, ab46e72) found in git log.

---
*Phase: 02-generators-and-persistence*
*Plan: 01*
*Completed: 2026-03-01*
