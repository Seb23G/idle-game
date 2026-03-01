# Stack Research

**Domain:** Unity 2D idle/clicker game (fantasy theme)
**Researched:** 2026-03-01
**Confidence:** HIGH

## Project Context

This project uses **Unity 6** (version 6000.3.9f1) -- not Unity 2022 LTS. The project already ships with URP 17.3.0, Input System 1.18.0, uGUI 2.0.0 (with integrated TextMeshPro), and a configured 2D Renderer pipeline. The constraint is "no third-party plugins unless essential." All recommendations below respect that boundary.

## Recommended Stack

### Core Technologies

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Unity 6 | 6000.3.9f1 | Game engine | Already installed. Current LTS branch with full 2D pipeline, URP 2D Renderer, and modern C# support. |
| C# (.NET Standard 2.1) | 9.0+ | Scripting language | Unity 6 supports modern C# features (pattern matching, nullable references, records). Use them for cleaner game logic. |
| URP 2D Renderer | 17.3.0 | Rendering pipeline | Already configured in project. Provides 2D lighting, sprite batching, and SRP Batcher for good mobile performance. Stick with the default Sprite-Lit-Default material unless you need unlit sprites. |
| New Input System | 1.18.0 | Input handling | Already installed. Unified mouse/touch input through a single Action Map. A "Point" + "Click" action pair handles both desktop mouse and mobile touch with zero branching code. |
| uGUI + TextMeshPro | 2.0.0 | UI system | Already installed. TMP is merged into uGUI as of Unity 6. Best choice for this project -- rich text formatting for big number display, familiar Canvas/Panel workflow, extensive community resources for clicker UIs. |
| ScriptableObjects | Built-in | Data architecture | Unity's recommended architecture for data-driven design. Store upgrade definitions, building stats, prestige formulas as SO assets. Unity published a Unity 6-specific ebook and sample project (PaddleBallSO) validating this pattern. |

### Data and Persistence

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Newtonsoft.Json (Unity package) | 3.0.x | JSON serialization | `com.unity.nuget.newtonsoft-json` is Unity's official maintained fork. JsonUtility cannot serialize Dictionaries, polymorphic types, or nullable fields -- all needed for a flexible save system. Add via Package Manager by name. |
| System.IO (File.WriteAllText / ReadAllText) | Built-in | File I/O | Write JSON to `Application.persistentDataPath`. Simple, cross-platform, works on PC/WebGL/mobile. No PlayerPrefs. |
| System.DateTime / DateTimeOffset | Built-in | Offline progress | Store UTC timestamps in save file. On load, calculate `(DateTime.UtcNow - lastSaveTime).TotalSeconds * productionRate` for offline income. Use UTC exclusively to avoid timezone bugs. |

### Big Number Handling

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| `double` (C# built-in) | N/A | Primary currency type for MVP | Handles up to 1.7x10^308 with ~15 digits of precision. Sufficient for v1 where numbers likely stay under 10^100. Zero dependency, zero serialization friction, zero learning curve. |
| BreakInfinity.cs (deferred) | master | Future big number support | Single-file drop-in (`BigDouble.cs`) that handles up to 1e(9e15). Adopt ONLY if/when double precision becomes insufficient (post-v1). Serializes to string. GitHub: Razenpok/BreakInfinity.cs. |

**Rationale for starting with `double`:** The project constraint says "no third-party plugins unless essential." For a v1 idle game, double's range (10^308) is more than enough. Cookie Clicker itself uses JavaScript's `Number` type (which is a double). Introducing BreakInfinity adds serialization complexity (must convert to/from strings) and operator overload overhead. Start simple; upgrade when needed.

### Animation and Juice

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Unity Animation system | Built-in | Sprite animations | Use Animator + Animation Clips for character/building idle animations. Built-in, zero overhead to add. |
| AnimationCurve (C# scripting) | Built-in | Programmatic tweens | For click feedback (scale punch, color flash), use `AnimationCurve.Evaluate()` driven by coroutines. Avoids DOTween dependency while giving full control over easing. |
| Coroutines | Built-in | Async game logic | Timers, delayed effects, animation sequences. Built into MonoBehaviour. Simpler than async/await for game-specific timing. |

**Why not DOTween:** DOTween (v1.2.790) is excellent and Unity 6 compatible, but it is a third-party plugin. The project constraint explicitly prefers built-in solutions. Simple coroutine-driven tweens with AnimationCurve cover 90% of idle game UI juice needs (scale punch on click, fade in/out, slide panels). If the number of tween calls becomes unmanageable, DOTween is the right escalation path -- but not for v1.

### Performance Utilities

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| UnityEngine.Pool.ObjectPool<T> | Built-in (Unity 6) | Object pooling | Built-in generic pool for floating damage numbers, click particles, etc. No third-party pooling library needed. |
| Sprite Atlas | Built-in | Texture batching | Pack sprites into atlases to reduce draw calls. Unity's Sprite Atlas tool with the new Sprite Atlas Analyser helps identify waste. Critical for mobile performance. |
| Canvas optimization | Built-in | UI performance | Split UI into multiple Canvases: one for static elements (background panel), one for frequently-updating elements (gold counter, DPS display). Prevents full Canvas rebuild on every text change. |

### Project Structure

| Component | Purpose | Notes |
|-----------|---------|-------|
| `Assets/Scripts/Core/` | Game managers (GameManager, SaveManager, TimeManager) | Singleton pattern via ScriptableObject-based service locator, not static classes |
| `Assets/Scripts/Data/` | ScriptableObject definitions | UpgradeData, BuildingData, PrestigeData, GameConfig |
| `Assets/Scripts/UI/` | UI controllers | ClickHandler, UpgradePanel, BuildingPanel, PrestigePanel |
| `Assets/Scripts/Systems/` | Game systems | CurrencySystem, UpgradeSystem, PrestigeSystem, OfflineProgressSystem |
| `Assets/Resources/` | Runtime-loaded assets (minimal) | Only for assets that MUST be loaded by string name. Prefer direct references. |
| `Assets/ScriptableObjects/` | SO asset instances | Concrete upgrade/building/config assets created in editor |
| `Assets/Prefabs/` | Reusable GameObjects | UI prefabs, floating text prefab, particle prefabs |

### Development Tools

| Tool | Purpose | Notes |
|------|---------|-------|
| Rider or VS Code | C# IDE | Rider has best Unity integration (already in manifest as com.unity.ide.rider). VS Code is free alternative. |
| Unity Test Framework | Testing | Already installed (com.unity.test-framework 1.6.0). Use for testing prestige formulas, offline calculation, save/load round-trips. |
| Git + .gitignore | Version control | Already initialized. Ensure Library/, Temp/, Logs/, obj/ are in .gitignore. |

## Package Installation

```
# Add Newtonsoft.Json via Unity Package Manager (by name):
com.unity.nuget.newtonsoft-json

# No other packages needed. Everything else is already in the project.
```

To add Newtonsoft.Json: Unity Editor > Window > Package Manager > "+" > Add package by name > enter `com.unity.nuget.newtonsoft-json`.

Alternatively, add to `Packages/manifest.json`:
```json
"com.unity.nuget.newtonsoft-json": "3.0.2"
```

## Alternatives Considered

| Recommended | Alternative | When to Use Alternative |
|-------------|-------------|-------------------------|
| uGUI + TMP | UI Toolkit | If building data-heavy screens with 100+ list items (inventory). UI Toolkit has better virtualized lists and CSS-like styling. Not recommended for v1 because uGUI is already configured, has more community resources for clicker UIs, and UI Toolkit runtime is still maturing for game HUDs with heavy animation. |
| `double` | BreakInfinity.cs BigDouble | When numbers exceed 10^100 and you need scientific notation display (e.g., "1.23e156"). Not needed for v1 scope. |
| Newtonsoft.Json | JsonUtility (built-in) | For projects with only flat data classes (no Dictionaries, no polymorphism). JsonUtility is 2x faster but cannot serialize Dictionary<string, T>, which save systems almost always need for dynamic upgrade states. |
| Coroutine tweens | DOTween | When you have 20+ different tween animations and writing coroutines becomes tedious. DOTween (free, 235KB, Unity 6 compatible) is the standard choice if you outgrow manual tweens. |
| Direct asset references | Addressables | For large projects with many assets that need async loading and memory management. Overkill for a small 2D clicker with <100 sprites. |
| AnimationCurve scripting | Unity Animator for UI | If UI animations are complex (multi-step sequences with events). For simple punch/fade effects, scripted curves are lighter and more controllable. |

## What NOT to Use

| Avoid | Why | Use Instead |
|-------|-----|-------------|
| PlayerPrefs for save data | 4KB limit on WebGL, not designed for structured data, platform-inconsistent storage locations, no encryption support | Newtonsoft.Json + File.WriteAllText to Application.persistentDataPath |
| Old Input Manager (UnityEngine.Input) | Deprecated path. The new Input System is already installed and configured in this project (InputSystem_Actions.inputactions exists). Mixing old and new causes confusion. | New Input System with Action Maps |
| `float` for currency | Only ~7 digits of precision. At 10 million gold, you lose single-unit accuracy. Players notice when clicking adds 0 gold. | `double` (15 digits precision, range to 10^308) |
| Static singletons (`public static Instance`) | Creates hidden coupling, makes testing impossible, survives scene loads unpredictably, causes initialization order bugs | ScriptableObject-based service locator or dependency injection through inspector references |
| Resources.Load for everything | Everything in a Resources/ folder is loaded into memory index at startup. Slows down initial load, especially on mobile. | Direct serialized references in Inspector (drag-and-drop). Use Resources/ only for truly dynamic loading. |
| Visual Scripting (Bolt) | Installed by default but adds overhead for a code-first project. C# scripts are more maintainable, testable, and version-control friendly for game systems. | C# scripts exclusively |
| `System.Numerics.BigInteger` | Not reliably available across all Unity build targets (especially WebGL/IL2CPP). Heavy for what idle games need. | `double` for v1, BreakInfinity.cs if you outgrow it |
| Complex ECS/DOTS | Massive architectural overhead for a game that updates a handful of numbers per frame. ECS is for thousands of entities with tight simulation loops. | Standard MonoBehaviour + ScriptableObject architecture |

## Stack Patterns by Variant

**If targeting WebGL (browser play):**
- File I/O uses `Application.persistentDataPath` which maps to IndexedDB on WebGL
- Newtonsoft.Json works on WebGL via IL2CPP
- Ensure no `System.IO.File` calls -- use `PlayerPrefs` as fallback transport or `Application.ExternalCall` for browser storage
- Test offline progress carefully (browser tab suspension behaves differently than mobile backgrounding)

**If targeting mobile (Android/iOS):**
- URP 2D Renderer already has mobile-optimized defaults
- Disable HDR in URP asset (unnecessary for 2D pixel/hand-drawn art)
- Disable Depth Texture and Opaque Texture in URP settings
- Use Sprite Atlases aggressively to stay under 5 draw calls for the main game view
- Test touch input through Input System's "Pointer" device (unifies mouse + touch)

**If numbers grow past 10^100 (post-v1):**
- Drop in `BigDouble.cs` from BreakInfinity.cs
- Replace `double` with `BigDouble` in CurrencySystem
- Update save system to serialize BigDouble as string
- Add number formatting utility: "1.23K", "4.56M", "7.89T", "1.23aa" etc.

## Version Compatibility

| Package | Compatible With | Notes |
|---------|-----------------|-------|
| com.unity.ugui 2.0.0 | Unity 6 (6000.x) | TMP is now integrated into uGUI. Do NOT install separate com.unity.textmeshpro -- it is deprecated. |
| com.unity.inputsystem 1.18.0 | Unity 6 (6000.x) | Fully supported. Use Input Actions asset (already exists: InputSystem_Actions.inputactions). |
| com.unity.render-pipelines.universal 17.3.0 | Unity 6 (6000.x) | 2D Renderer asset already configured at Assets/Settings/Renderer2D.asset. |
| com.unity.nuget.newtonsoft-json 3.0.x | Unity 6, IL2CPP, WebGL, Mono | Official Unity fork. Works across all build targets. |
| BreakInfinity.cs (BigDouble.cs) | Any Unity version | Pure C# single file, no Unity API dependencies. Drop-in compatible. |

## Confidence Assessment

| Recommendation | Confidence | Basis |
|----------------|------------|-------|
| Unity 6 + URP 2D Renderer | HIGH | Verified from project files -- already configured and running |
| uGUI over UI Toolkit | HIGH | Multiple sources agree: uGUI better for game HUDs, UI Toolkit still maturing for runtime game UI. Official Unity comparison doc confirms. |
| New Input System | HIGH | Already installed in project, official Unity video tutorial series for Unity 6 confirms best practices |
| ScriptableObject architecture | HIGH | Official Unity ebook updated for Unity 6, PaddleBallSO sample project, multiple official blog posts |
| Newtonsoft.Json over JsonUtility | HIGH | Official Unity package (com.unity.nuget.newtonsoft-json), multiple developer guides confirm Dictionary serialization gap in JsonUtility |
| `double` over BigDouble for v1 | MEDIUM | Community consensus for "start simple" approach. Cookie Clicker uses JS Number (equivalent to double). Risk: if scope creeps past 10^100 numbers, refactoring needed. |
| Coroutine tweens over DOTween | MEDIUM | Respects project constraint. DOTween confirmed Unity 6 compatible (v1.2.790). If tween needs grow, switching is low-friction. |
| ObjectPool<T> built-in | HIGH | Verified in Unity 6 scripting API docs. Available at UnityEngine.Pool namespace. |

## Sources

- [Unity 6 Idle Clicker Game docs](https://docs.unity.com/en-us/services/solutions/idle-clicker-game) -- official Unity solutions guide
- [Unity UI Toolkit vs UGUI 2025 Guide](https://medium.com/@studio.angry.shark/unity-ui-toolkit-vs-ugui-2025-developer-guide-8407312c91ed) -- comprehensive comparison
- [Unity Manual: Comparison of UI systems](https://docs.unity3d.com/6000.2/Documentation/Manual/UI-system-compare.html) -- official Unity comparison
- [Create modular game architecture with ScriptableObjects (Unity 6)](https://unity.com/resources/create-modular-game-architecture-scriptableobjects-unity-6) -- official Unity ebook
- [Separate Game Data and Logic with ScriptableObjects](https://unity.com/how-to/separate-game-data-logic-scriptable-objects) -- official Unity guide
- [BreakInfinity.cs GitHub](https://github.com/Razenpok/BreakInfinity.cs) -- BigDouble library for idle games
- [Dealing with huge numbers in idle games (InnoGames)](https://blog.innogames.com/dealing-with-huge-numbers-in-idle-games/) -- industry practices
- [Newtonsoft Json Unity Package docs](https://docs.unity3d.com/Packages/com.unity.nuget.newtonsoft-json@2.0/manual/index.html) -- official package documentation
- [Unity 6 Input System video tutorials](https://unity.com/resources/input-system-video-tutorial-series) -- official Unity tutorials
- [Unity ObjectPool API](https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Pool.ObjectPool_1.html) -- official scripting API
- [URP performance configuration (Unity 6)](https://docs.unity3d.com/6000.3/Documentation/Manual/urp/configure-for-better-performance.html) -- official optimization guide
- [DOTween official site](https://dotween.demigiant.com/) -- confirmed Unity 6 compatibility v1.2.790

---
*Stack research for: Fantasy Idle Clicker (Unity 2D)*
*Researched: 2026-03-01*
