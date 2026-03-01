---
phase: 02-generators-and-persistence
plan: 02
subsystem: save
tags: [json, persistence, atomic-write, auto-save, settings-menu]

# Dependency graph
requires:
  - phase: 02-generators-and-persistence/01
    provides: "GeneratorManager with GetOwnedCounts/SetOwnedCounts for save serialization"
  - phase: 01-click-loop
    provides: "GameManager singleton with Gold, GoldPerClick, AddGold"
provides:
  - "SaveData serializable class with gold, generators, timestamp, prestige placeholders"
  - "SaveManager singleton with atomic writes, auto-save, auto-load"
  - "SaveIndicator flash UI component"
  - "SettingsMenu with save/load buttons and load confirmation dialog"
  - "GameManager.SetGold method for load state restoration"
affects: [03-prestige-and-offline]

# Tech tracking
tech-stack:
  added: [JsonUtility, System.IO]
  patterns: [atomic-write-temp-rename, auto-save-coroutine, canvasgroup-fade]

key-files:
  created:
    - Assets/Scripts/Save/SaveData.cs
    - Assets/Scripts/Save/SaveManager.cs
    - Assets/Scripts/UI/SaveIndicator.cs
    - Assets/Scripts/UI/SettingsMenu.cs
  modified:
    - Assets/Scripts/Core/GameManager.cs

key-decisions:
  - "Atomic write via temp file + File.Replace to prevent save corruption"
  - "Auto-save interval 30 seconds via WaitForSecondsRealtime (pause-safe)"
  - "Prestige placeholder fields in SaveData to keep save format stable through Phase 3"
  - "Load button enabled only when save file exists (checked on panel open, not per-frame)"

patterns-established:
  - "Atomic file write: write to .tmp then File.Replace/Move for corruption safety"
  - "CanvasGroup alpha fade with unscaledDeltaTime for pause-safe UI animations"
  - "Confirmation dialog pattern: show overlay, confirm/cancel buttons"

requirements-completed: [SAVE-01, SAVE-02, SAVE-03, SAVE-04]

# Metrics
duration: 3min
completed: 2026-03-01
---

# Phase 2 Plan 2: Save/Load System Summary

**JSON save/load with atomic writes, 30s auto-save coroutine, settings menu with load confirmation dialog, and "Saved" flash indicator**

## Performance

- **Duration:** 3 min
- **Started:** 2026-03-01T20:22:10Z
- **Completed:** 2026-03-01T20:25:00Z
- **Tasks:** 2
- **Files modified:** 5

## Accomplishments
- SaveData serializable class capturing gold, goldPerClick, generatorCounts, timestamp, and prestige placeholders
- SaveManager with atomic write pattern (temp file + File.Replace), auto-save every 30s, auto-load on startup, save on pause/quit
- SaveIndicator "Saved" flash with CanvasGroup alpha fade (0.3s hold + 0.7s fade)
- SettingsMenu with gear button, save/load buttons, and load confirmation dialog

## Task Commits

Each task was committed atomically:

1. **Task 1: Create SaveData class and SaveManager with atomic writes and auto-save** - `42e625a` (feat)
2. **Task 2: Create SaveIndicator flash and SettingsMenu with save/load controls** - `729a7cb` (feat)

## Files Created/Modified
- `Assets/Scripts/Save/SaveData.cs` - Serializable data class with all save fields (gold, generators, timestamp, prestige placeholders)
- `Assets/Scripts/Save/SaveManager.cs` - Singleton save/load manager with atomic writes, auto-save coroutine, auto-load, and save-on-exit
- `Assets/Scripts/UI/SaveIndicator.cs` - Brief "Saved" flash text with CanvasGroup alpha fade using unscaledDeltaTime
- `Assets/Scripts/UI/SettingsMenu.cs` - Settings panel with gear button, save/load buttons, load confirmation dialog
- `Assets/Scripts/Core/GameManager.cs` - Added SetGold(double) method for load state restoration

## Decisions Made
- Atomic write via temp file + File.Replace to prevent save corruption on unexpected exit
- Auto-save at 30s interval using WaitForSecondsRealtime (unaffected by Time.timeScale)
- Prestige placeholder fields included in SaveData now so save format stays stable through Phase 3
- Load button interactability checked on panel open (not per-frame) to avoid unnecessary File.Exists calls
- Added SetGold method to GameManager rather than using reflection for clean load support

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

None

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness
- Save/load system complete and ready for scene wiring (Plan 03)
- SaveManager needs SaveIndicator reference wired in Inspector
- SettingsMenu needs all button references wired in Inspector
- Phase 3 prestige fields pre-allocated in SaveData, ready for use

## Self-Check: PASSED

All files verified present on disk:
- Assets/Scripts/Save/SaveData.cs
- Assets/Scripts/Save/SaveManager.cs
- Assets/Scripts/UI/SaveIndicator.cs
- Assets/Scripts/UI/SettingsMenu.cs

All commits verified in git log:
- 42e625a (Task 1)
- 729a7cb (Task 2)

---
*Phase: 02-generators-and-persistence*
*Completed: 2026-03-01*
