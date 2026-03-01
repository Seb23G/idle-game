# Pitfalls Research

**Domain:** Unity 2D Idle/Clicker Game (Fantasy Theme)
**Researched:** 2026-03-01
**Confidence:** HIGH (well-documented domain with extensive community postmortems)

## Critical Pitfalls

### Pitfall 1: Number Overflow and Precision Loss

**What goes wrong:**
Idle games compound currency exponentially. Using `int` (max ~2.1 billion), `long` (max ~9.2e18), or even `float` (7 digits precision) for gold/currency hits overflow or precision collapse far sooner than developers expect. A player might have 1.5 trillion gold and buy a 100-gold item -- and nothing changes because the precision is gone. Or worse, currency wraps to negative.

**Why it happens:**
Developers start with `int` or `long` because the early game deals in small numbers. By the time exponential scaling reveals the problem, the currency type is baked into every system -- save files, UI, upgrade calculations, prestige formulas.

**How to avoid:**
Use `double` as the base currency type from day one. `double` handles up to ~1.7e308 with 15-17 significant digits, which is sufficient for idle games where players do not care about penny-level precision when they have billions. For display, implement a number formatting utility early (e.g., "1.5K", "2.3M", "1.1B", "4.7T") with suffix tiers. If the game needs numbers beyond 1e308 (unlikely for v1), implement a custom mantissa+exponent struct (as InnoGames documented: a `double` mantissa and `uint` exponent, which benchmarks at ~15x faster than BigInteger).

Do NOT use `BigInteger` -- it is at least 50x slower than primitive types, is immutable (each operation allocates), and is not directly JSON-serializable.

**Warning signs:**
- Currency stored as `int` or `long` anywhere in the codebase
- No number formatting utility exists
- Players report "gold stopped changing" or negative numbers
- Test: buy 100 of the cheapest item rapidly and verify currency subtracts correctly at high values

**Phase to address:**
Phase 1 (Core Systems). The currency type must be `double` from the very first line of code. Number formatting utility should be built alongside the first UI.

---

### Pitfall 2: Save File Corruption on Crash/Force-Quit

**What goes wrong:**
If the game writes a save file and the process is killed mid-write (app force-close, phone dies, PC crash), the file ends up partially written or zeroed out. Player loses all progress. This is documented across multiple Unity idle games including "Idle Atomic" which had to ship a save system rework specifically for this issue.

**Why it happens:**
Naive save implementation: `File.WriteAllText(savePath, json)`. If the process terminates during that write, the file is corrupt. On mobile, OS can kill background apps at any time.

**How to avoid:**
Implement atomic writes using the temp-file-then-rename pattern:
1. Write to a temporary file (`save.tmp`)
2. If the write succeeds, delete the old save (`save.json.bak`)
3. Rename current save to backup (`save.json` -> `save.json.bak`)
4. Rename temp to save (`save.tmp` -> `save.json`)
5. On load: if `save.json` is corrupt or missing, fall back to `save.json.bak`

Also implement autosave on a timer (every 30-60 seconds) and on `OnApplicationPause`/`OnApplicationQuit`. Never rely solely on manual saves.

**Warning signs:**
- Save system uses a single `File.WriteAllText` call with no backup
- No `OnApplicationPause` handler for mobile
- No autosave timer
- No fallback/recovery path when load fails
- Test: force-kill the app during save and verify recovery

**Phase to address:**
Phase 2 (Save/Load System). Must be designed with atomic writes from the start. This is not something to retrofit.

---

### Pitfall 3: Save Schema Versioning Absent

**What goes wrong:**
Developer adds a new feature (e.g., prestige currency, new building type, offline income timestamp). Old save files lack the new fields. Deserialization either crashes, silently drops data, or loads garbage defaults. Player loses progress or game enters broken state.

**Why it happens:**
JsonUtility (and most JSON deserializers) do not error on missing fields -- they silently use default values. This seems fine until a `0` default means "no prestige multiplier" and the player's income drops to zero after updating.

**How to avoid:**
Include a `saveVersion` integer in every save file from day one. On load:
1. Read the version number first
2. If version < current, run migration functions sequentially (v1->v2, v2->v3, etc.)
3. Each migration sets sensible defaults for newly added fields
4. Design save data classes with explicit default values that represent "not yet unlocked" rather than relying on C# type defaults

Use a flat, simple save data structure. Avoid inheritance/polymorphism in save classes -- JsonUtility cannot handle it without `[SerializeReference]` workarounds.

**Warning signs:**
- No `version` or `saveVersion` field in the save data class
- Adding new features without writing a migration function
- Using `0` or `null` as defaults without considering what they mean gameplay-wise
- Test: load a save from an older build after adding new features

**Phase to address:**
Phase 2 (Save/Load System). The version field must exist from the first save format. Migration framework should be in place before any feature additions.

---

### Pitfall 4: Exponential Balance Collapse

**What goes wrong:**
The cost/income curve is either too steep (players hit a wall and quit) or too flat (players skip content and get bored). Even a 0.01 difference in an exponential growth rate exponent causes massive divergence at higher levels. A cost formula of `base * 1.15^n` vs `base * 1.14^n` can mean the difference between 2 hours and 20 hours to reach level 50.

**Why it happens:**
Developers test the first 10 minutes of gameplay and assume the curve is fine. Exponential math is unintuitive -- small parameter changes compound into enormous differences over hundreds of purchases. Without a spreadsheet model, balance is pure guesswork.

**How to avoid:**
Build a balance spreadsheet BEFORE coding upgrade costs. Model:
- Cost per level: `baseCost * growthRate^level`
- Income per level for each generator
- Time-to-next-purchase at each level
- Prestige breakpoints (when should prestige feel appealing?)

Use Kongregate's published idle game spreadsheet models as a starting template. Key rules:
- Cost growth must exceed income growth (exponential costs vs polynomial income) or the game trivializes
- Target "time to next meaningful purchase" should stay between 30 seconds (early game) and 5-10 minutes (late game before prestige)
- Prestige should feel appealing around 30-60 minutes into a run

Externalize all balance constants to a ScriptableObject or data file so tuning does not require code changes.

**Warning signs:**
- Balance constants hardcoded in C# scripts
- No spreadsheet model exists
- Playtesters report "nothing to do" or "stuck for too long"
- Time-to-next-purchase varies wildly (2 seconds then 30 minutes)
- Test: simulate 1000 purchases in a spreadsheet before implementing

**Phase to address:**
Phase 1 (Core Game Loop). Balance data must be externalized and modeled before the upgrade system is implemented. Revisited heavily during Phase 3 (Prestige) and during playtesting.

---

### Pitfall 5: UI Canvas Rebuild Storm

**What goes wrong:**
The gold counter updates every frame. Every text change triggers a Canvas rebuild. If the gold counter shares a Canvas with the upgrade panel (which has 20+ buttons, icons, cost labels), the entire Canvas rebuilds every frame. On mobile this can cost 1-5ms per frame -- turning a 60fps game into 30fps or worse.

**Why it happens:**
Unity's UI system rebuilds the entire Canvas when any child element is marked dirty. Developers put all UI on one Canvas because it is simpler. With idle games displaying constantly-updating numbers, this becomes a per-frame full rebuild of potentially hundreds of UI elements.

**How to avoid:**
Split UI into multiple Canvases by update frequency:
- **Static Canvas:** Background panels, decorative frames, labels that never change
- **Dynamic Canvas (slow):** Upgrade buttons, cost labels (update on purchase only)
- **Dynamic Canvas (fast):** Gold counter, DPS display, progress bars (update every frame or every 0.1s)

Additionally:
- Disable `Raycast Target` on all non-interactive elements (text labels, icons, backgrounds)
- Do NOT update gold display every frame -- update every 0.1 seconds (10 FPS visual refresh is indistinguishable for a number counter)
- Cache `TextMeshProUGUI` references in `Awake()`, never `GetComponent<>()` in `Update()`
- Use `StringBuilder` for number formatting to avoid string allocation garbage

**Warning signs:**
- Single Canvas for entire game UI
- `GetComponent<Text>()` or `GetComponent<TMP_Text>()` called in `Update()`
- String concatenation (`"Gold: " + amount`) in `Update()`
- Profiler shows `Canvas.BuildBatch` or `Canvas.SendWillRenderCanvases` taking >1ms
- Test: open Profiler, check CPU time on Canvas rebuild each frame

**Phase to address:**
Phase 1 (Core UI Setup). Canvas hierarchy must be planned before any UI is built. Retrofitting Canvas splits is painful because it affects layout, sorting, and raycasting.

---

### Pitfall 6: Offline Income Time Cheating and Calculation Errors

**What goes wrong:**
Offline income is calculated as `incomePerSecond * secondsAway`. Players change their device clock forward by a year and get infinite gold. Alternatively, the calculation does not account for upgrades purchased during the session, giving incorrect offline amounts. Or the timestamp is stored as local time, and timezone changes cause negative offline durations.

**Why it happens:**
Developers calculate offline time as `DateTime.Now - lastSaveTimestamp` without validation. Device clocks are user-controlled. Timezone and DST transitions are not accounted for.

**How to avoid:**
- Use `DateTime.UtcNow` for all timestamps, never `DateTime.Now`
- Cap offline duration to a reasonable maximum (e.g., 8 hours, or 24 hours) -- this is standard in the genre and also prevents absurd numbers from breaking the game
- Validate: if calculated offline time is negative or absurdly large (> cap), clamp it
- Store the income-per-second rate at save time so offline calculation uses the rate the player actually had, not the rate after loading
- Consider giving only a percentage of full offline income (e.g., 50-75%) as a design choice -- most successful idle games do this to maintain active play incentive
- For v1, a simple linear calculation is fine. Do NOT try to simulate compound effects offline (purchases during offline, prestige triggers, etc.) -- the complexity is enormous and rarely worth it

**Warning signs:**
- Using `DateTime.Now` instead of `DateTime.UtcNow`
- No maximum offline duration cap
- No validation for negative or extreme time deltas
- Players report wildly different offline earnings than expected
- Test: change device clock forward 1 year, backward 1 day, and across DST boundaries

**Phase to address:**
Phase 2 (Save/Load and Offline Income). Timestamp handling and caps must be designed when the save system is built.

---

## Moderate Pitfalls

### Pitfall 7: JsonUtility Serialization Limitations

**What goes wrong:**
Unity's built-in `JsonUtility` cannot serialize `Dictionary<>`, does not support polymorphism, mishandles top-level arrays, and requires `[System.Serializable]` on all classes. Developers discover this after building their save data structure around dictionaries or inheritance.

**How to avoid:**
Design save data as flat classes with `List<T>` instead of `Dictionary<K,V>`. Use wrapper classes for arrays. Mark everything `[System.Serializable]`. If complexity demands dictionaries, use Newtonsoft.Json (Json.NET) instead -- but note this adds a third-party dependency, which this project wants to avoid. For v1, keep the save structure simple enough that JsonUtility works fine:
- Use `List<HelperSaveData>` not `Dictionary<string, HelperSaveData>`
- Use lookup by index or a `string id` field within each list element
- Avoid class inheritance in save data

**Warning signs:**
- Save data class uses `Dictionary<>` fields
- Polymorphic types in save hierarchy
- Silent deserialization failures (data loads but fields are default/zero)
- Test: serialize then deserialize a save and verify all fields round-trip correctly

**Phase to address:**
Phase 2 (Save/Load System).

---

### Pitfall 8: Garbage Collection Stutter from String Allocations

**What goes wrong:**
Every frame, the gold counter does something like `goldText.text = "Gold: " + FormatNumber(gold);`. String concatenation allocates new strings. `FormatNumber` creates intermediate strings. Over time, this generates enough garbage to trigger GC pauses -- visible as periodic micro-stutters (frame hitches of 10-50ms).

**How to avoid:**
- Use `StringBuilder` for all number formatting, reusing the same instance
- Cache formatted strings and only reformat when the value actually changes (check `if (displayedGold != currentGold)`)
- Throttle UI updates: update text at most every 0.1 seconds, not every frame
- Avoid LINQ in Update loops (allocates enumerators)
- Avoid `string.Format()` in hot paths (allocates)
- Pre-allocate lists and arrays; reuse them via object pooling

**Warning signs:**
- Profiler shows GC.Alloc in Update methods
- Periodic frame drops every few seconds
- String operations in any method called per-frame
- Test: run Profiler in deep mode, check GC allocations per frame

**Phase to address:**
Phase 1 (Core UI and Game Loop). Establish allocation-free patterns from the start.

---

### Pitfall 9: Touch vs Mouse Input Divergence

**What goes wrong:**
Game works perfectly with mouse clicks on desktop but does not respond to taps on mobile, or vice versa. UI buttons work but the clickable resource node does not. Multi-touch causes double-click bugs. Touch through UI to gameplay layer.

**How to avoid:**
- Use Unity's `EventSystem` and `IPointerClickHandler` interface for all clickable elements -- this handles both mouse and touch automatically
- Never use `Input.GetMouseButtonDown()` for gameplay clicks if targeting mobile -- use the new Input System or pointer events
- Implement `IPointerClickHandler` on the resource node, not a raycast-based custom click detector
- Use `EventSystem.current.IsPointerOverGameObject()` to prevent clicks passing through UI to gameplay
- Set Canvas Scaler to "Scale With Screen Size" with a reference resolution and "Match Width Or Height" slider at 0.5 for responsive layout

**Warning signs:**
- Using `Input.GetMouseButtonDown(0)` directly instead of event interfaces
- No `Canvas Scaler` configuration for responsive layout
- Clicks "pass through" UI panels to hit game objects behind them
- Test: build to an actual mobile device early, not just the editor

**Phase to address:**
Phase 1 (Core Click Mechanic and UI Setup). Input handling must be cross-platform from the first interaction.

---

### Pitfall 10: Prestige Timing Feels Punishing

**What goes wrong:**
Players prestige and feel weaker than before with no perceivable benefit. The prestige multiplier is too small to offset the reset cost. Or the opposite: prestige is so powerful that normal gameplay becomes a formality -- just prestige as fast as possible.

**How to avoid:**
- Prestige currency formula should use diminishing returns on repeat resets at the same point (e.g., `sqrt(totalGoldEarned)` means earning 4x more gold yields only 2x more prestige currency)
- First prestige should take ~30-60 minutes and grant enough power that the second run reaches the same point in ~10-15 minutes
- Subsequent prestiges should open new upgrade paths, not just multiply existing income
- Clearly communicate prestige rewards BEFORE the player resets -- show projected gains
- Test with a spreadsheet: model 5 consecutive prestige cycles and verify time-to-same-point decreases each cycle

**Warning signs:**
- Players quit after first prestige (felt punishing, not rewarding)
- Players prestige every 2 minutes (too rewarding, trivializes main loop)
- No preview UI showing prestige rewards before reset
- Time-to-same-point does not meaningfully decrease after prestige

**Phase to address:**
Phase 3 (Prestige System). Requires careful balance modeling before implementation.

---

## Technical Debt Patterns

Shortcuts that seem reasonable but create long-term problems.

| Shortcut | Immediate Benefit | Long-term Cost | When Acceptable |
|----------|-------------------|----------------|-----------------|
| Hardcoding balance values in C# | Faster initial development | Every balance tweak requires recompile; impossible to A/B test | Never -- use ScriptableObjects or JSON data files from day one |
| Single Canvas for all UI | Simpler hierarchy | Performance death spiral as UI grows; full rebuild every text change | Never for idle games -- split by update frequency from the start |
| Using `int` for currency | Simple, familiar | Overflow at ~2 billion, impossible to retrofit without touching every system | Never in an idle game |
| Skipping save versioning | One less thing to build | First feature addition corrupts all existing saves | Never -- add version field from first save format |
| Testing only in Unity Editor | Faster iteration | Mobile-specific bugs (touch, performance, resolution) discovered too late | Only acceptable if mobile build is tested at least weekly |
| Using `PlayerPrefs` for saves | Quick and built-in | 1MB limit, no structure, platform-specific quirks, hard to debug | Never for idle games with complex state |

## Performance Traps

Patterns that work at small scale but fail as complexity grows.

| Trap | Symptoms | Prevention | When It Breaks |
|------|----------|------------|----------------|
| Updating all upgrade button costs every frame | Low FPS on upgrade panel | Only recalculate costs on purchase events, not in Update() | 10+ upgrade buttons visible simultaneously |
| Instantiating/destroying UI elements for dynamic lists | GC stutters when opening upgrade panel | Use object pooling for upgrade list items | 20+ items in a scrollable list |
| Running full income calculation every frame | CPU spike each frame | Cache income-per-second; recalculate only on purchase/prestige | 10+ generators contributing to income |
| Sprite atlas not configured | High draw calls on mobile | Use Sprite Atlas for all UI sprites; batch draws | 50+ UI sprites on screen |
| No frame rate cap on mobile | Battery drain, device overheating, thermal throttling | Set `Application.targetFrameRate = 30` for idle games on mobile | Immediately on any mobile device |

## UX Pitfalls

Common user experience mistakes in idle/clicker games.

| Pitfall | User Impact | Better Approach |
|---------|-------------|-----------------|
| No visual/audio feedback on click | Clicking feels dead, players doubt it works | Number popup, particle burst, slight scale animation on click |
| Upgrade costs shown in raw numbers only | "Cost: 1382847291" is unreadable | Format as "1.38B" with the same formatter used for currency display |
| No indication of what upgrades DO | Players cannot make informed purchase decisions | Show effect preview: "+5 gold/click" or "2x idle income" |
| Hiding the income rate (DPS) | Players cannot gauge progress | Always show current gold-per-second prominently |
| No buy-in-bulk option | Late game: clicking "buy" 100 times is tedious | Add buy 1x/10x/25x/MAX toggle buttons |
| Prestige available but not explained | Players afraid to reset, or reset too early | Tooltip/tutorial explaining prestige; show projected rewards |
| Upgrade panel requires scrolling to see all options | Players miss upgrades they can afford | Sort affordable items to top or highlight affordable ones |

## "Looks Done But Isn't" Checklist

Things that appear complete but are missing critical pieces.

- [ ] **Click mechanic:** Often missing click feedback (particles, number popup, sound hook) -- verify visual response exists
- [ ] **Save system:** Often missing corruption recovery -- verify atomic write + backup + fallback load path
- [ ] **Save system:** Often missing version migration -- verify adding a new field does not break old saves
- [ ] **Offline income:** Often missing time validation -- verify clock manipulation does not yield infinite gold
- [ ] **Offline income:** Often missing cap -- verify 30-day offline does not overflow currency
- [ ] **Upgrade panel:** Often missing affordability indication -- verify player can tell what they can buy at a glance
- [ ] **Prestige system:** Often missing reward preview -- verify player sees projected gains before committing
- [ ] **Number display:** Often missing large number formatting -- verify numbers above 1 million display as "1.00M" not "1000000"
- [ ] **Mobile build:** Often missing touch testing -- verify all interactions work on actual mobile device, not just editor
- [ ] **Mobile build:** Often missing frame rate cap -- verify `Application.targetFrameRate` is set (30 for idle games)

## Recovery Strategies

When pitfalls occur despite prevention, how to recover.

| Pitfall | Recovery Cost | Recovery Steps |
|---------|---------------|----------------|
| Number overflow (used int) | HIGH | Replace all int currency with double; update all arithmetic, comparisons, serialization, and formatting; requires full regression test |
| Save corruption (no backup) | HIGH for affected players | Add atomic writes going forward; offer players a "recovery save" with estimated progress; cannot recover lost data |
| No save versioning | MEDIUM | Add version field and migration framework; write a "v0 to v1" migrator that adds defaults for all new fields; existing saves treated as v0 |
| Balance collapse (too fast/slow) | MEDIUM | Externalize constants to ScriptableObject; build spreadsheet model retroactively; playtest 5 full prestige cycles; may need save wipe or compensation |
| Canvas rebuild performance | MEDIUM | Split into sub-canvases; move dynamic elements to separate canvas; requires re-parenting UI objects and retesting layout |
| GC stutter from strings | LOW | Replace string concatenation with StringBuilder; add value-change checks before UI updates; targeted fix per hot path |
| Touch not working on mobile | LOW | Replace Input.GetMouseButton with IPointerClickHandler; add EventSystem check for UI passthrough; focused code change |

## Pitfall-to-Phase Mapping

How roadmap phases should address these pitfalls.

| Pitfall | Prevention Phase | Verification |
|---------|------------------|--------------|
| Number overflow | Phase 1: Core Systems | Currency type is `double` everywhere; format utility shows "1.5M" for large values |
| UI Canvas rebuild storm | Phase 1: Core UI | Profiler shows <0.5ms Canvas rebuild; Canvases split by update frequency |
| GC from string allocations | Phase 1: Core UI | Profiler shows zero GC.Alloc per frame in steady state |
| Touch/mouse divergence | Phase 1: Core Click Mechanic | Click works on both desktop mouse and mobile touch device |
| Balance collapse | Phase 1: Core Game Loop + Phase 3: Prestige | Spreadsheet model exists; time-to-purchase is within target range at all levels |
| Save corruption | Phase 2: Save/Load | Force-kill during save; verify game loads from backup |
| Save versioning | Phase 2: Save/Load | Add a dummy field to save class; load old save; verify it migrates correctly |
| JsonUtility limitations | Phase 2: Save/Load | Full round-trip test: save, quit, load, verify all data matches |
| Offline time cheating | Phase 2: Save/Load + Offline Income | Change clock forward 1 year; verify capped offline income |
| Prestige feels punishing | Phase 3: Prestige System | Playtest 3 prestige cycles; verify each run is faster than the last |
| Scope creep | All Phases | Feature list matches PROJECT.md; no unplanned additions without updating scope |

## Sources

- [Dealing with huge numbers in idle games - InnoGames](https://blog.innogames.com/dealing-with-huge-numbers-in-idle-games/) -- MEDIUM confidence, verified benchmarks for custom number types vs BigInteger
- [The Math of Idle Games, Part I - Kongregate](https://blog.kongregate.com/the-math-of-idle-games-part-i/) -- HIGH confidence, industry-standard reference for idle game balance math
- [The Math of Idle Games, Part III - Kongregate](https://blog.kongregate.com/the-math-of-idle-games-part-iii/) -- HIGH confidence, prestige system formulas and balance guidelines
- [Balancing Tips: Idle Idol - Game Developer](https://www.gamedeveloper.com/design/balancing-tips-how-we-managed-math-on-idle-idol) -- MEDIUM confidence, practical postmortem on balance iteration
- [Unity UI optimization tips - Unity](https://unity.com/how-to/unity-ui-optimization-tips) -- HIGH confidence, official Unity guidance on Canvas performance
- [Avoiding garbage collector spikes - Embrace](https://embrace.io/blog/garbage-collector-spikes-unity/) -- MEDIUM confidence, practical GC optimization for Unity
- [ScrollView performance in mobile - Andrea Svaglic](https://medium.com/a-bit-software/better-scrollrect-performance-in-unity-mobile-games-9df07c8e73d4) -- MEDIUM confidence, real-world mobile UI optimization
- [Fixing corrupted saves - Unity Discussions](https://discussions.unity.com/t/fixing-an-issue-with-corrupted-saves/899804) -- MEDIUM confidence, community solutions for save corruption
- [Safer file writes - Unity Discussions](https://discussions.unity.com/t/suggestions-for-safer-way-to-write-data-to-a-file/871499) -- MEDIUM confidence, atomic write patterns for Unity
- [JsonUtility limitations - Unity Discussions](https://discussions.unity.com/t/jsonutility-cant-serialize-dictionary/833773) -- HIGH confidence, confirmed via multiple community reports and official docs
- [Save data migration - Unity Discussions](https://discussions.unity.com/t/how-do-you-handle-saved-data-structure-change/870079) -- MEDIUM confidence, community best practices
- [Idle Atomic save rework - Steam](https://store.steampowered.com/news/app/1658620/view/2967294785914427709) -- MEDIUM confidence, real-world idle game postmortem on save corruption
- [Unity battery optimization - ModDB](https://www.moddb.com/tutorials/simple-battery-life-and-energy-optimization-for-mobile-games-using-unity) -- MEDIUM confidence, practical mobile optimization guide
- [Idle Game Math - GameAnalytics](https://gameanalytics.com/blog/idle-game-mathematics/) -- HIGH confidence, verified mathematical models for idle games
- [Scope creep in indie games - Wayline](https://www.wayline.io/blog/scope-creep-indie-games-avoiding-development-hell) -- MEDIUM confidence, aggregated data from indie postmortems

---
*Pitfalls research for: Unity 2D Fantasy Idle/Clicker Game*
*Researched: 2026-03-01*
