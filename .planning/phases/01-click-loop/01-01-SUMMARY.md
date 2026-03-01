---
phase: 01-click-loop
plan: 01
subsystem: gameplay
tags: [unity, csharp, event-bus, singleton, number-formatting, click-handler, animation-curve]

# Dependency graph
requires:
  - phase: none
    provides: first phase, no prior dependencies
provides:
  - Static event bus (GameEvents) for decoupled communication
  - Singleton GameManager with gold state tracking
  - NumberFormatter utility for K/M/B/T/AA+ notation
  - ResourceNode click handler with bounce animation
  - HUDController for gold total and gold/sec display
affects: [01-02, 02-generators, 03-prestige]

# Tech tracking
tech-stack:
  added: []
  patterns: [static-event-bus, lazy-singleton-monobehaviour, coroutine-animation-curve, stringbuilder-reuse]

key-files:
  created:
    - Assets/Scripts/Core/GameEvents.cs
    - Assets/Scripts/Core/GameManager.cs
    - Assets/Scripts/Core/NumberFormatter.cs
    - Assets/Scripts/Gameplay/ResourceNode.cs
    - Assets/Scripts/UI/HUDController.cs
  modified: []

key-decisions:
  - "Used double for gold storage to avoid Phase 2 refactor when generators produce fractional rates"
  - "Static event bus over ScriptableObject event channels for simplicity in code-only project"
  - "AnimationCurve bounce keyframes (0,1), (0.3,0.85), (0.7,1.08), (1,1) for squish-overshoot-settle feel"

patterns-established:
  - "Static event bus: GameEvents with System.Action delegates and null-conditional invoke"
  - "Lazy singleton: GameManager with Awake-based Instance, DontDestroyOnLoad, duplicate destruction"
  - "Coroutine + AnimationCurve: ResourceNode bounce pattern for simple animations without tween libraries"
  - "StringBuilder reuse: NumberFormatter static StringBuilder to avoid GC in number formatting"

requirements-completed: [CLICK-01, CLICK-02, CLICK-04]

# Metrics
duration: 2min
completed: 2026-03-01
---

# Phase 1 Plan 1: Core Click Loop Summary

**Static event bus, singleton GameManager, number formatter (K/M/B/T/AA+), clickable ResourceNode with bounce animation, and event-driven HUD controller**

## Performance

- **Duration:** 2 min
- **Started:** 2026-03-01T17:44:53Z
- **Completed:** 2026-03-01T17:47:42Z
- **Tasks:** 3
- **Files modified:** 5

## Accomplishments
- Complete click-to-display pipeline: ResourceNode click -> GameManager.AddGold -> GameEvents.GoldChanged -> HUDController.UpdateGoldDisplay
- NumberFormatter handles values from 0 through trillion+ with two-letter notation (AA, AB, AC...) beyond T
- ResourceNode supports both mouse and touch via IPointerClickHandler with configurable AnimationCurve bounce
- HUD initializes on Start and updates reactively via events (gold total) and polling (gold/sec)

## Task Commits

Each task was committed atomically:

1. **Task 1: Create core systems (GameEvents, GameManager, NumberFormatter)** - `06d34c7` (feat)
2. **Task 2: Create ResourceNode click target with bounce animation** - `be4f15a` (feat)
3. **Task 3: Create HUD controller for gold display** - `0ffd47d` (feat)

## Files Created/Modified
- `Assets/Scripts/Core/GameEvents.cs` - Static event bus with OnGoldChanged and OnGoldEarned events
- `Assets/Scripts/Core/GameManager.cs` - Singleton game state holder with gold tracking, AddGold, GoldPerSecond/GoldPerClick
- `Assets/Scripts/Core/NumberFormatter.cs` - Static number formatting utility (K/M/B/T/AA+ notation) with StringBuilder reuse
- `Assets/Scripts/Gameplay/ResourceNode.cs` - Clickable resource node with IPointerClickHandler and AnimationCurve bounce
- `Assets/Scripts/UI/HUDController.cs` - HUD displaying formatted gold total and gold/sec via TextMeshProUGUI

## Decisions Made
- Used `double` for gold storage from the start -- Phase 2 generators will produce fractional rates, avoiding a refactor
- Static event bus (System.Action delegates) over ScriptableObject event channels -- simpler for a code-only project where Claude writes all scripts
- AnimationCurve bounce keyframes (0,1), (0.3,0.85), (0.7,1.08), (1,1) provide a squish-overshoot-settle feel; tweakable in Inspector

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered
None

## User Setup Required
None - no external service configuration required.

## Next Phase Readiness
- Core systems (event bus, game manager, number formatter) ready for Plan 02 (floating numbers, scene structure)
- ResourceNode requires Collider2D on its GameObject and Physics2DRaycaster on Camera to receive click events (documented for scene setup)
- HUDController requires TextMeshProUGUI references assigned in Inspector
- TMP Essential Resources must be imported by user: Window > TextMeshPro > Import TMP Essential Resources

## Self-Check: PASSED

All 5 created files verified on disk. All 3 task commits (06d34c7, be4f15a, 0ffd47d) verified in git history.

---
*Phase: 01-click-loop*
*Completed: 2026-03-01*
