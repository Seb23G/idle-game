# Project Research Summary

**Project:** Fantasy Idle Clicker (Unity 2D)
**Domain:** 2D Idle/Incremental Game — Unity 6, Single-Scene, No Third-Party Plugins
**Researched:** 2026-03-01
**Confidence:** HIGH

## Executive Summary

This is a 2D fantasy idle/clicker game built in Unity 6 (6000.3.9f1) with URP 2D Renderer and the New Input System already configured. Expert consensus on this genre is remarkably consistent: the core loop is click-to-earn -> buy generators -> buy upgrades -> prestige/rebirth, and every successful idle game (Cookie Clicker, Clicker Heroes, Realm Grinder) follows this structure. The recommended approach is ScriptableObject-driven data definitions, event-bus decoupled UI, layered manager architecture, and `double` for currency — all achievable within the project's constraint of no third-party plugins except Newtonsoft.Json for save serialization. The architecture research maps to a clear 8-phase build order, each delivering a playable increment with explicit dependency ordering.

The most important recommendation from combined research is to build the foundation correctly before adding content. Three decisions made in Phase 1 are expensive to retrofit: currency type (`double`, not `int`), Canvas hierarchy (split by update frequency), and balance externalization (ScriptableObjects, not hardcoded constants). Getting these right from the start avoids the highest-cost recovery scenarios. Save system design (Phase 2) is the second critical foundation: atomic writes, versioned schema, and UTC timestamps must be implemented from scratch — they cannot be bolted on after saves exist in players' hands.

The prestige system is the long-term retention hook and the most architecturally complex feature. Research from Kongregate's idle game math series and community postmortems is clear: prestige must feel rewarding (each run 2-3x faster than the last) and must be balanced against a spreadsheet model before coding begins. The v1 scope — 12 generators, tiered upgrades, single-prestige layer, offline income — is exactly right for validating the core loop. The feature research explicitly recommends deferring everything beyond that to v1.x/v2+ until the economy is proven balanced.

## Key Findings

### Recommended Stack

The project already has nearly everything it needs. Unity 6 with URP 2D Renderer 17.3.0, New Input System 1.18.0, and uGUI 2.0.0 (with integrated TextMeshPro) are installed and configured. The one addition required is `com.unity.nuget.newtonsoft-json` (Unity's official Newtonsoft.Json fork) for save serialization, added via Package Manager by name. No other packages are needed.

Currency should use `double` from day one — it handles up to 1.7e308 with 15 digits of precision, which is sufficient for v1 scope. BreakInfinity.cs is a named escalation path if numbers grow past 10^100, but starting with it adds unnecessary serialization complexity. Animation juice uses built-in coroutines and `AnimationCurve.Evaluate()` rather than DOTween, respecting the no-third-party-plugin constraint. Unity's built-in `ObjectPool<T>` handles floating text pooling.

**Core technologies:**
- Unity 6 + URP 2D Renderer: game engine — already installed and configured
- C# with `double` currency: scripting — 15 digits precision, zero extra dependencies
- uGUI + TextMeshPro: UI — already installed, best community resources for clicker UIs
- ScriptableObjects: data architecture — official Unity 6 ebook validates this pattern
- Newtonsoft.Json (Unity fork): save serialization — only new package needed; handles Dictionary serialization that JsonUtility cannot
- New Input System: input — already installed; unified mouse and touch via single Action Map
- `AnimationCurve` + coroutines: UI juice — avoids DOTween dependency for click feedback

### Expected Features

The feature research identifies 11 features as non-negotiable table stakes for v1, grouped around three core loops: click loop, idle income loop, and prestige loop. These features have clear dependency ordering — the click loop must exist before generators, generators before upgrades, upgrades before prestige. Bulk buy (x1/x10/x25/xMax) is included in v1 because it prevents late-game tedium at low implementation cost.

**Must have (table stakes — v1):**
- Click-to-earn core loop — the genre-defining mechanic; without it, nothing else matters
- Currency display with live counter — gold total and gold/sec must always be visible
- Big number formatting (K/M/B/T/AA notation) — numbers exceed millions in the first session
- Responsive click feedback (floating text, particle burst, scale animation) — makes first 5 minutes addictive
- Purchasable generators (8-12 fantasy types) — transforms clicker into idle game
- Exponential cost scaling (base * 1.15^owned) — mathematical backbone of the economy
- Upgrade system (click power + generator multipliers) — milestone-unlocked progression
- Side panel / upgrade shop UI — scrollable, shows affordable items, works on desktop and mobile
- Prestige / rebirth system — single layer: reset for prestige crystals; flat multiplier; required for retention
- Save / load system (JSON, auto-save every 30s) — losing progress is unforgivable
- Offline progress calculation — welcome-back earnings capped at 24 hours
- Bulk buy toggle (x1/x10/x25/xMax) — quality of life preventing late-game tedium

**Should have (v1.x — post core-loop validation):**
- Golden treasure / random event system — variable-ratio reinforcement, adds active engagement
- Achievement / milestone system — gives goals beyond "number go up"
- Statistics page — low effort, high perceived value
- Prestige upgrade tree — replaces flat multiplier with meaningful choices; primary v1.x feature
- Tooltips with effect breakdowns — transparency breeds trust
- Milestone notifications (toast + welcome-back modal) — validates player investment

**Defer (v2+):**
- Multiple prestige layers — only after single prestige is balanced
- Visual progression (world evolution with art assets) — high impact, high art cost
- Multiple zones / biomes — multiply content and balancing work by zone count
- Seasonal or timed events — requires ongoing content creation

### Architecture Approach

The recommended architecture uses four layers: Presentation (uGUI panels, floating text), Manager (ClickManager, UpgradeManager, PrestigeManager), Economy (CurrencyManager, IdleIncomeEngine, OfflineCalculator), and Data (ScriptableObject definitions, GameState, SaveManager). Communication flows one-way: UI calls manager methods, managers fire C# static events, UI subscribes to events and updates display. UI never holds or modifies game state directly. This enforces testability and prevents the "God GameManager" anti-pattern that is the most common idle game codebase failure.

**Major components:**
1. CurrencyManager — gold tracking, add/spend validation, balance-changed events; the gold gatekeeper
2. IdleIncomeEngine — per-frame accumulation from buildings; the one legitimate place for Update() logic
3. SaveManager — sole filesystem accessor; orchestrates serialize/deserialize; atomic write with backup fallback
4. BuildingManager — tracks owned buildings, calculates total income-per-second; reads ScriptableObject definitions
5. PrestigeManager — calculates prestige preview, executes reset across all managers, persists prestige state
6. GameEvents (static C# event bus) — decouples all managers from all UI; `OnGoldChanged`, `OnBuildingPurchased`, `OnPrestigeTriggered`, etc.
7. ScriptableObject definitions (BuildingData, UpgradeData, PrestigeData, GameConfig) — static content; runtime state stored separately in SaveData

### Critical Pitfalls

The pitfalls research identifies 6 critical pitfalls (severe enough to require recovery or invalidate progress) and 4 moderate pitfalls. Five of the six critical pitfalls must be addressed in Phase 1 or Phase 2 — not later.

1. **Number overflow / precision loss** — Use `double` everywhere from day one; never use `int`, `long`, or `float` for currency; build number formatting utility alongside first UI. Recovery cost if retrofitted: HIGH.
2. **Save file corruption on crash** — Implement atomic writes (write to .tmp, rename to .bak, rename .tmp to .json) from the start; add `OnApplicationPause` autosave for mobile; add fallback to .bak on corrupt load. Recovery cost if missed: HIGH for affected players.
3. **Save schema versioning absent** — Include `saveVersion` integer in SaveData from the first save format; write migration functions for every schema change. Recovery cost if missed: MEDIUM (migration framework must be retrofitted across all existing saves).
4. **Exponential balance collapse** — Build a balance spreadsheet BEFORE coding upgrade costs; externalize all balance constants to GameConfig ScriptableObject; target 30-60 min to first prestige. Recovery cost if missed: MEDIUM (constants are externalizable, but requires playtesting).
5. **UI Canvas rebuild storm** — Split Canvas by update frequency (static, slow-dynamic, fast-dynamic) from the start; throttle gold display to 10 FPS visual refresh; disable Raycast Target on non-interactive elements. Recovery cost if missed: MEDIUM (Canvas restructure is painful but doable).
6. **Offline income time cheating** — Use `DateTime.UtcNow` exclusively; cap offline duration (8-24 hours); clamp negative or absurdly large deltas; store income rate at save time. Recovery cost: LOW if caught before v1 release.

## Implications for Roadmap

Based on combined research, the architecture's build order (verified against feature dependencies and pitfall prevention timing) suggests 7 phases. The architecture research explicitly maps these with "playable milestone" markers at each phase.

### Phase 1: Foundation and Core Infrastructure

**Rationale:** All other systems depend on these components. The currency type, Canvas architecture, and event bus must be correct before any gameplay is built. Three of the six critical pitfalls (number overflow, Canvas rebuild storm, GC stutter from strings) must be prevented here.
**Delivers:** BigNumber/double currency, GameEvents bus, Singleton manager base, SaveData schema with version field, GameConfig ScriptableObject with externalized balance constants, Canvas hierarchy split by update frequency, number formatting utility.
**Addresses:** Cost scaling foundation, big number formatting (FEATURES table stakes).
**Avoids:** Number overflow (Pitfall 1), Canvas rebuild storm (Pitfall 5), GC string allocation (Pitfall 8).
**Research flag:** Standard patterns, well-documented. No deeper research needed.

### Phase 2: Click Loop and Basic UI

**Rationale:** The click loop is the absolute minimum viable interaction. It is the entry point to everything. Architecture research identifies Phase 3 as the first "playable milestone" (tap to earn, see gold counter). Must establish cross-platform input (mouse and touch) from the first interaction.
**Delivers:** ClickManager, InputHandler (New Input System, IPointerClickHandler), HUD (gold counter, gold/sec display), click feedback (floating text, particle burst, scale animation), CurrencyManager.
**Addresses:** Click-to-earn core loop, currency display with live counter, responsive click feedback (FEATURES P1).
**Avoids:** Touch/mouse input divergence (Pitfall 9) — IPointerClickHandler handles both from day one.
**Research flag:** Standard patterns for Unity input. No deeper research needed.

### Phase 3: Save System and Offline Progress

**Rationale:** Save is placed before generators because once generators exist, the save schema must capture their state. Building the save system on a clean state (only currency) is dramatically simpler than retrofitting it after generators and upgrades exist. All save pitfalls (corruption, versioning, time cheating) must be addressed here — they are impossible to retrofit safely once players have live save files.
**Delivers:** SaveManager with atomic writes + .bak fallback, SaveData class with `saveVersion`, MigrationHelper framework, auto-save timer (30s) + `OnApplicationPause` hook, OfflineCalculator with UTC timestamps + 24-hour cap + negative-delta clamp.
**Addresses:** Save/load system, offline progress calculation (FEATURES P1).
**Avoids:** Save corruption (Pitfall 2), save schema versioning absent (Pitfall 3), offline time cheating (Pitfall 6), JsonUtility limitations (Pitfall 7) — Newtonsoft.Json handles Dictionary serialization.
**Research flag:** Standard patterns, atomic write pattern is well-documented. No deeper research needed.

### Phase 4: Generators and Idle Income

**Rationale:** Generators transform the game from a clicker into an idle game — the "idle" in idle game. Architecture dependency: generators require currency (Phase 2) and save (Phase 3) to already exist. This is the second playable milestone: buy buildings, earn idle income.
**Delivers:** BuildingData ScriptableObjects (8-12 fantasy generators), BuildingManager, IdleIncomeEngine (per-frame accumulation), SidePanelUI (buildings tab), exponential cost formula (`base * 1.15^owned`).
**Addresses:** Purchasable generators, exponential cost scaling, side panel UI (FEATURES P1).
**Avoids:** Balance collapse (Pitfall 4) — GameConfig externalizes cost multiplier and base costs; balance spreadsheet validates curves before coding.
**Research flag:** Standard patterns for idle game economy. Balance spreadsheet work needed before phase begins.

### Phase 5: Upgrades System

**Rationale:** Upgrades require generators to exist (upgrades boost generators). Architecture dependency ordering places upgrades after generators. This is the third playable milestone: upgrades that multiply income.
**Delivers:** UpgradeData ScriptableObjects (click power upgrades + generator efficiency multipliers), UpgradeManager (purchase validation, milestone unlock conditions, multiplier application), SidePanelUI upgrades tab, bulk buy toggle (x1/x10/x25/xMax).
**Addresses:** Upgrade system, bulk buy options (FEATURES P1).
**Avoids:** Balance collapse (Pitfall 4) — upgrade multipliers are externalized constants in UpgradeData SOs.
**Research flag:** Standard patterns. No deeper research needed.

### Phase 6: Prestige System

**Rationale:** Prestige is last among core mechanics because it touches and resets every other system. All systems it orchestrates (currency, buildings, upgrades) must be stable before prestige is implemented. Prestige balance is the second-most complex balancing challenge (after overall curve); requires spreadsheet modeling before coding. Architecture research is explicit: save must work correctly before prestige, because prestige resets state.
**Delivers:** PrestigeManager (preview calculation using `sqrt(totalGoldEarned / threshold)`, reset orchestration across all managers, permanent multiplier persistence), PrestigeUI (preview dialog showing projected prestige crystal gain, confirmation, post-reset state), PrestigeData ScriptableObjects.
**Addresses:** Prestige / rebirth system (FEATURES P1).
**Avoids:** Prestige timing feels punishing (Pitfall 10) — preview UI is mandatory; spreadsheet models 5 prestige cycles before coding; each run targets 2-3x faster than the last.
**Research flag:** Prestige balance formulas are well-documented (Kongregate math series). Spreadsheet validation needed before phase begins.

### Phase 7: Polish and Mobile Readiness

**Rationale:** Polish is last because it requires all gameplay systems to be final. Mobile-specific issues (safe areas, frame rate cap, touch edge cases) are caught and fixed here. Performance profiling is meaningful only after all systems are running simultaneously.
**Delivers:** SafeAreaHandler (mobile notch), `Application.targetFrameRate = 30` (battery/thermal management), FloatingText object pool (ObjectPool<T>), Sprite Atlas configuration, Profiler pass (Canvas rebuild times, GC alloc per frame), visual affordability indicators in upgrade panel, responsive layout validation on target devices.
**Addresses:** Responsive click feedback polish, mobile layout (FEATURES P1 completeness); sets up notification infrastructure for v1.x features.
**Avoids:** Frame rate drain on mobile (Performance Traps table), missing affordability indication (UX Pitfalls table), missing frame rate cap (Performance Traps table).
**Research flag:** Standard Unity optimization patterns. No deeper research needed.

### Phase Ordering Rationale

- Foundation before everything: currency type, Canvas architecture, and event bus are expensive to retrofit and everything depends on them.
- Save before generators: a save system built on clean state (currency only) is simpler and safer than retrofitting it once building state must be captured.
- Generators before upgrades: upgrades boost generators; generators must exist first (feature dependency graph from FEATURES.md confirms this).
- Upgrades before prestige: prestige resets upgrades; upgrades must be stable before prestige can orchestrate resets safely.
- Polish last: profiling is meaningful only when all systems are live simultaneously.

### Research Flags

Phases needing deeper research during planning:
- **Phase 4 (Generators):** Balance spreadsheet work is required before the phase begins. The cost multiplier (1.15 is the community standard but may need tuning for this specific content set) and income-per-second curve for each generator type should be modeled in a spreadsheet before BuildingData ScriptableObjects are authored.
- **Phase 6 (Prestige):** Prestige formula calibration requires modeling 5 consecutive prestige cycles before coding begins. The threshold constant in `floor(sqrt(totalGoldEarned / threshold))` is the most sensitive balance lever in the game.

Phases with standard, well-documented patterns (skip research-phase):
- **Phase 1 (Foundation):** BigNumber via double, C# event bus, Singleton base — all have official Unity documentation and verified examples.
- **Phase 2 (Click Loop):** IPointerClickHandler, New Input System pointer events, coroutine-based click feedback — covered by official Unity 6 tutorials.
- **Phase 3 (Save System):** Atomic write pattern, Newtonsoft.Json, UTC timestamp handling — documented patterns; Pitfall 2/3/6 prevention steps are specific and actionable.
- **Phase 5 (Upgrades):** Multiplier application, geometric series cost calculation for bulk buy — straightforward math with existing examples.
- **Phase 7 (Polish):** ObjectPool<T>, Canvas split, Sprite Atlas — official Unity 6 API and optimization guides cover all of this.

## Confidence Assessment

| Area | Confidence | Notes |
|------|------------|-------|
| Stack | HIGH | Project files confirm Unity 6 + all packages already installed. Newtonsoft.Json is the one addition; officially maintained by Unity. Double for currency is confirmed industry practice (Cookie Clicker uses JS Number = double equivalent). |
| Features | HIGH | Cookie Clicker / Clicker Heroes / Realm Grinder analysis is consistent. Feature dependency graph from FEATURES.md is internally consistent and matches architecture build order. P1 feature set is conservative and achievable. |
| Architecture | HIGH | Multiple official Unity sources (ScriptableObject ebook, MVC/MVP tutorial, Observer pattern tutorial) plus Unity's own idle clicker sample project validate this pattern. Build order is grounded in explicit dependency analysis. |
| Pitfalls | HIGH | Pitfalls are documented with postmortems (Idle Atomic save corruption), mathematical sources (Kongregate math series), official Unity optimization guides, and community consensus across multiple platforms. Recovery costs are realistic estimates, not guesses. |

**Overall confidence:** HIGH

### Gaps to Address

- **Balance constants are not yet specified.** The research confirms the formula (`base * 1.15^owned`), the target time ranges (30 seconds to 5-10 minutes between purchases, 30-60 minutes to first prestige), and that a spreadsheet model must exist before Phase 4 begins. The actual base costs and base incomes for each of the 8-12 generators are a design decision, not a research finding. This gap should be addressed during Phase 4 planning with a balance spreadsheet.
- **Prestige threshold constant is not validated.** The formula `floor(sqrt(totalGoldEarned / threshold))` is correct but the `threshold` value must be calibrated to the specific generator/upgrade economy. This requires the Phase 4 and Phase 5 balance models to be complete before Phase 6 planning.
- **WebGL vs. mobile target platform is ambiguous.** STACK.md covers both paths (File I/O differs between them). The project platform target affects save system implementation (standard File I/O vs. WebGL-specific storage). This should be confirmed at the start of Phase 3.
- **Art asset pipeline is undefined.** FEATURES.md notes that visual progression (a v2+ feature) depends on art assets. The v1 scope's generators and UI require at least placeholder sprites. No art pipeline or asset source is specified in any research file. This does not block v1 implementation but should be acknowledged during planning.

## Sources

### Primary (HIGH confidence)
- Unity 6 official idle clicker docs — https://docs.unity.com/en-us/services/solutions/idle-clicker-game
- Create modular architecture with ScriptableObjects (Unity 6 ebook) — https://unity.com/resources/create-modular-game-architecture-scriptableobjects-unity-6
- Unity Learn: MVC and MVP patterns (Unity 6 tutorial) — https://learn.unity.com/course/design-patterns-unity-6/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns
- Unity Learn: Observer pattern — https://learn.unity.com/tutorial/create-modular-and-maintainable-code-with-the-observer-pattern
- The Math of Idle Games, Part I and III (Kongregate blog) — https://blog.kongregate.com/the-math-of-idle-games-part-i/ and /part-iii/
- Unity UI optimization tips (official) — https://unity.com/how-to/unity-ui-optimization-tips
- URP performance configuration (Unity 6) — https://docs.unity3d.com/6000.3/Documentation/Manual/urp/configure-for-better-performance.html
- Unity ObjectPool API (Unity 6) — https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Pool.ObjectPool_1.html
- Newtonsoft Json Unity Package docs — https://docs.unity3d.com/Packages/com.unity.nuget.newtonsoft-json@2.0/manual/index.html
- JsonUtility Dictionary limitation — https://discussions.unity.com/t/jsonutility-cant-serialize-dictionary/833773

### Secondary (MEDIUM confidence)
- Dealing with huge numbers in idle games (InnoGames) — verified BigInteger benchmark data, custom mantissa+exponent approach
- Idle Atomic save rework postmortem (Steam) — real-world idle game save corruption incident
- Balancing Tips: Idle Idol (Game Developer) — practical postmortem on balance iteration
- uClicker library architecture (GitHub: philipcass/uClicker) — community SO-based clicker reference
- Unity Discussions: Big numbers for idle games — community consensus on double vs BigInteger
- Cookie Clicker analysis (Kaleb Nekumanesh, Medium) — genre mechanics analysis
- Offline Progression in Clicker Heroes (official blog) — offline income cap and rate design
- Taking Games Apart: How to Design a Simple Idle Clicker (Konrad Abe, Medium) — idle game design fundamentals
- DOTween official site — confirmed Unity 6 compatibility (v1.2.790) as escalation path
- BreakInfinity.cs (GitHub: Razenpok) — confirmed drop-in BigDouble for post-v1 number range

### Tertiary (LOW confidence / needs validation)
- WebGL File I/O via IndexedDB — behavior confirmed in Unity docs but requires runtime testing on WebGL build target if that platform is chosen

---
*Research completed: 2026-03-01*
*Ready for roadmap: yes*
