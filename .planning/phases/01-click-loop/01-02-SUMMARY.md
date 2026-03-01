---
phase: 01-click-loop
plan: 02
subsystem: ui
tags: [unity, csharp, object-pool, floating-text, tmpro, canvas-overlay, scene-guidance]

# Dependency graph
requires:
  - phase: 01-click-loop plan 01
    provides: GameEvents.OnGoldEarned event, NumberFormatter.Format utility, GameManager singleton
provides:
  - FloatingNumber popup with drift-up and fade-out behavior
  - FloatingNumberPool with Unity ObjectPool recycling
  - Scene structure guidance document for user to assemble the game scene
affects: [02-generators, 03-prestige]

# Tech tracking
tech-stack:
  added: [UnityEngine.Pool.ObjectPool]
  patterns: [object-pool-recycling, screen-space-overlay-canvas, world-to-screen-conversion, event-driven-spawning]

key-files:
  created:
    - Assets/Scripts/UI/FloatingNumber.cs
    - Assets/Scripts/UI/FloatingNumberPool.cs
    - Assets/Docs/SceneStructure.md
  modified: []

key-decisions:
  - "Object pool with max 30 instances for floating numbers to avoid GC during rapid clicking"
  - "Screen Space Overlay canvas for floating numbers, separate from HUD canvas with higher sort order"
  - "Random spread offset (40px radius) on popup spawn position to prevent stacking during rapid clicks"

patterns-established:
  - "Object pool pattern: UnityEngine.Pool.ObjectPool with create/get/release/destroy callbacks for recyclable UI elements"
  - "Event-driven spawn: Subscribe to GameEvents in OnEnable, unsubscribe in OnDisable, spawn pooled objects in handler"
  - "World-to-screen conversion: Camera.main.WorldToScreenPoint for positioning screen-space UI at world object locations"

requirements-completed: [CLICK-03, UI-04]

# Metrics
duration: 5min
completed: 2026-03-01
---

# Phase 1 Plan 2: Floating Numbers and Scene Structure Summary

**Object-pooled floating +gold popups with drift/fade using UnityEngine.Pool, and scene structure guidance document covering full hierarchy, critical setup, and component wiring**

## Performance

- **Duration:** ~5 min (across two sessions with human verification checkpoint)
- **Started:** 2026-03-01T19:30:00Z
- **Completed:** 2026-03-01T19:39:00Z
- **Tasks:** 3 (2 auto + 1 human-verify checkpoint)
- **Files created:** 3

## Accomplishments
- Floating number popup system with object pooling: each click spawns a gold-colored "+X" text that drifts upward and fades out, then returns to pool
- Random spawn offset prevents popup stacking during rapid clicking (40px spread radius)
- Complete scene structure guidance document covering hierarchy tree, critical setup notes (Physics2DRaycaster, Collider2D, InputSystemUIInputModule, TMP import), component assignments, and canvas configuration
- Human-verified end-to-end click loop in Unity Editor: gold increments, bounce animates, popups float, HUD updates, rapid clicking works without stuttering

## Task Commits

Each task was committed atomically:

1. **Task 1: Create floating number popup system (FloatingNumber + FloatingNumberPool)** - `20b73b9` (feat)
2. **Task 2: Create scene structure guidance document** - `fc65010` (docs)
3. **Task 3: Verify click loop works end-to-end in Unity Editor** - checkpoint:human-verify (approved, no commit needed)

## Files Created/Modified
- `Assets/Scripts/UI/FloatingNumber.cs` - Individual popup with drift-up, fade-out, and return-to-pool via CanvasGroup alpha
- `Assets/Scripts/UI/FloatingNumberPool.cs` - ObjectPool manager subscribing to GameEvents.OnGoldEarned, converting world-to-screen coords, spawning recycled popups
- `Assets/Docs/SceneStructure.md` - Scene hierarchy guidance with critical setup notes, component assignments, and canvas configuration

## Decisions Made
- Object pool max size 30, default capacity 10 -- sufficient for rapid clicking without over-allocating
- Separate Screen Space Overlay canvas for floating numbers (sort order 1) so popups render above HUD (sort order 0)
- Random spread of 40px horizontal, -10 to +20px vertical per popup to prevent stacking during rapid clicks
- Gold/yellow text color (1, 0.84, 0) set programmatically in Initialize as fallback

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered
None

## User Setup Required
None - no external service configuration required. Scene setup instructions are in Assets/Docs/SceneStructure.md (already used by the user to build and verify the scene).

## Next Phase Readiness
- Phase 1 complete: full click loop verified end-to-end (click -> earn gold -> HUD updates -> floating popup -> pool recycle)
- All 7 scripts from Phase 1 in place (5 from Plan 01 + 2 from Plan 02) plus scene guidance document
- Ready for Phase 2: generators, persistence, and side panel UI
- Phase 2 will need: generator data model, save/load system, side panel UI, responsive layout

## Self-Check: PASSED

All 3 created files verified on disk. Both task commits (20b73b9, fc65010) verified in git history. Task 3 was a human-verify checkpoint (approved, no commit).

---
*Phase: 01-click-loop*
*Completed: 2026-03-01*
