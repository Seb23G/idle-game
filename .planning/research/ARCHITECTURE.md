# Architecture Research

**Domain:** 2D Unity Idle/Clicker Game (Fantasy Theme)
**Researched:** 2026-03-01
**Confidence:** HIGH

## Standard Architecture

### System Overview

```
+-----------------------------------------------------------------+
|                        PRESENTATION LAYER                       |
+------------------+------------------+---------------------------+
|  ClickableNode   |  SidePanelUI     |  HUD / Floating Text     |
|  (handles tap/   |  (upgrades,      |  (gold counter,           |
|   click input)   |   buildings,     |   gold-per-sec,           |
|                  |   helpers tabs)  |   prestige info)          |
+--------+---------+--------+---------+-------------+-------------+
         |                  |                       |
         v                  v                       v
+-----------------------------------------------------------------+
|                        MANAGER LAYER                            |
+------------------+------------------+---------------------------+
|  ClickManager    |  UpgradeManager  |  PrestigeManager          |
|  (click power,   |  (purchase       |  (reset logic,            |
|   multipliers)   |   validation,    |   permanent               |
|                  |   apply effects) |   multipliers)            |
+--------+---------+--------+---------+-------------+-------------+
         |                  |                       |
         v                  v                       v
+-----------------------------------------------------------------+
|                        ECONOMY LAYER                            |
+-------------------------------------------------------------+  |
|  CurrencyManager (gold tracking, income/sec calculation)    |  |
+-------------------------------------------------------------+  |
|  IdleIncomeEngine (per-frame accumulation, offline calc)    |  |
+-------------------------------------------------------------+--+
         |                  |                       |
         v                  v                       v
+-----------------------------------------------------------------+
|                        DATA LAYER                               |
+------------------+------------------+---------------------------+
|  ScriptableObj   |  GameState       |  SaveManager              |
|  Definitions     |  (runtime data)  |  (JSON serialize/         |
|  (buildings,     |                  |   deserialize,            |
|   upgrades,      |                  |   file I/O)               |
|   helpers)       |                  |                           |
+------------------+------------------+---------------------------+
```

### Component Responsibilities

| Component | Responsibility | Typical Implementation |
|-----------|----------------|------------------------|
| GameManager | Bootstrap, game loop coordination, scene lifecycle | Singleton MonoBehaviour, `DontDestroyOnLoad` |
| CurrencyManager | Track gold balance, add/spend validation, fire balance-changed events | Singleton or service, holds `BigNumber` for gold |
| ClickManager | Handle click/tap input, calculate click value with multipliers, spawn floating text | MonoBehaviour on the clickable node, delegates to CurrencyManager |
| UpgradeManager | Store owned upgrades, validate purchase requirements, apply multiplier effects | Manager referencing ScriptableObject upgrade definitions |
| BuildingManager | Track owned buildings/helpers, calculate total income-per-second | Manager referencing ScriptableObject building definitions |
| IdleIncomeEngine | Per-frame gold accumulation from buildings, offline income on return | Runs in Update(), calculates `deltaTime * incomePerSecond` |
| PrestigeManager | Calculate prestige currency earned, execute reset, apply permanent bonuses | Reads total gold earned, resets GameState, persists prestige data |
| SaveManager | Serialize GameState to JSON, write to `Application.persistentDataPath`, load on start | Uses `JsonUtility` or `Newtonsoft.Json`, timestamp for offline calc |
| UIManager | Coordinate UI panel visibility, tab switching, button bindings | MonoBehaviour managing Canvas children |
| BigNumber | Represent and format numbers beyond double range (1e308+) | Custom struct with mantissa + exponent, display formatting |

## Recommended Project Structure

```
Assets/
+-- Scripts/
|   +-- Core/                  # Foundational systems
|   |   +-- GameManager.cs     # Game bootstrap and coordination
|   |   +-- BigNumber.cs       # Large number representation
|   |   +-- GameEvents.cs      # Static C# event bus
|   |   +-- Constants.cs       # Magic numbers, format strings
|   |
|   +-- Economy/               # Currency and income systems
|   |   +-- CurrencyManager.cs # Gold tracking and validation
|   |   +-- IdleIncomeEngine.cs# Per-second accumulation
|   |   +-- OfflineCalculator.cs# Offline earnings on return
|   |
|   +-- Gameplay/              # Click and progression mechanics
|   |   +-- ClickManager.cs    # Click input and value calculation
|   |   +-- UpgradeManager.cs  # Upgrade purchase and effects
|   |   +-- BuildingManager.cs # Building/helper management
|   |   +-- PrestigeManager.cs # Prestige/rebirth system
|   |
|   +-- Data/                  # ScriptableObject definitions
|   |   +-- BuildingData.cs    # SO class for building definitions
|   |   +-- UpgradeData.cs     # SO class for upgrade definitions
|   |   +-- PrestigeData.cs    # SO class for prestige tier defs
|   |   +-- GameConfig.cs      # SO for global game balance values
|   |
|   +-- Save/                  # Persistence
|   |   +-- SaveManager.cs     # JSON file I/O
|   |   +-- SaveData.cs        # Serializable save state class
|   |   +-- MigrationHelper.cs # Save version migration
|   |
|   +-- UI/                    # All UI scripts
|   |   +-- UIManager.cs       # Panel coordination
|   |   +-- SidePanelUI.cs     # Side panel tab system
|   |   +-- BuildingItemUI.cs  # Individual building row in panel
|   |   +-- UpgradeItemUI.cs   # Individual upgrade row in panel
|   |   +-- HUD.cs             # Gold counter, income/sec display
|   |   +-- FloatingText.cs    # Click feedback numbers
|   |   +-- PrestigeUI.cs      # Prestige confirmation dialog
|   |   +-- SafeAreaHandler.cs # Mobile notch/safe area handling
|   |
|   +-- Input/                 # Input abstraction
|       +-- InputHandler.cs    # Unified mouse/touch input
|
+-- Data/                      # ScriptableObject asset instances
|   +-- Buildings/             # Building SO assets (Mine, Crystal, etc.)
|   +-- Upgrades/              # Upgrade SO assets
|   +-- Config/                # GameConfig SO asset
|
+-- Prefabs/                   # Reusable prefabs
|   +-- UI/                    # UI element prefabs
|   +-- FloatingText.prefab    # Click feedback prefab
|
+-- Scenes/
    +-- GameScene.unity         # Main (and likely only) scene
```

### Structure Rationale

- **Scripts/Core/:** Foundation that everything depends on. Built first, changed least. BigNumber and GameEvents live here because they are cross-cutting concerns used by every other layer.
- **Scripts/Economy/:** Isolated because currency math is the most sensitive system. Bugs here break everything. Keeping it separate makes testing straightforward.
- **Scripts/Gameplay/:** The "what makes it a clicker" layer. Depends on Economy but not on UI. This separation means gameplay logic can be tested and tuned without touching presentation.
- **Scripts/Data/:** ScriptableObject class definitions only (not instances). Instances live in Assets/Data/ as actual .asset files the user creates in the Unity Editor. This separation keeps code and content distinct.
- **Scripts/UI/:** Strictly presentation. UI scripts read from managers via events -- they never modify game state directly. This enforces one-way data flow.
- **Scripts/Save/:** Isolated persistence. Only SaveManager touches the filesystem. SaveData is a plain serializable class that mirrors GameState. MigrationHelper handles version bumps gracefully.

## Architectural Patterns

### Pattern 1: Lightweight Singleton for Managers

**What:** A generic `MonoBehaviour`-based singleton that survives scene loads. Each manager (GameManager, CurrencyManager, etc.) inherits from it.
**When to use:** For the 4-6 core managers that need global access and must persist across the game lifetime.
**Trade-offs:** Simple and direct for a single-scene game. Avoids dependency injection overhead. Risk of overuse -- limit to true infrastructure managers only.

**Example:**
```csharp
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    public static T Instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError($"{typeof(T).Name} singleton not found in scene.");
            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = (T)this;
        DontDestroyOnLoad(gameObject);
    }
}
```

### Pattern 2: ScriptableObject Data Definitions

**What:** All game content (buildings, upgrades, helpers) defined as ScriptableObject assets. Runtime state (how many owned, current level) stored separately in GameState, not on the SO.
**When to use:** For every piece of content that has static properties (name, base cost, base income, icon, description).
**Trade-offs:** Excellent for content iteration (change values in Inspector, no recompile). Separates "what exists" from "what the player has." Requires discipline to never store runtime state on ScriptableObjects.

**Example:**
```csharp
[CreateAssetMenu(fileName = "NewBuilding", menuName = "IdleGame/Building")]
public class BuildingData : ScriptableObject
{
    public string displayName;
    public string description;
    public Sprite icon;
    public double baseCost;
    public double baseIncome;      // gold per second per unit
    public double costMultiplier;  // cost scaling per purchase (typically 1.15)
    public int unlockRequirement;  // e.g., total gold earned threshold
}
```

### Pattern 3: C# Event Bus for Decoupling

**What:** A static event system using C# `Action` delegates. Managers fire events when state changes; UI subscribes to update display. No direct references between managers and UI.
**When to use:** For all communication from game logic to UI, and for cross-manager notifications (e.g., prestige reset triggers building reset).
**Trade-offs:** Clean decoupling with minimal boilerplate. Simpler than ScriptableObject-based event channels for a solo-dev project. Must unsubscribe in `OnDisable`/`OnDestroy` to prevent leaks.

**Example:**
```csharp
public static class GameEvents
{
    // Economy events
    public static event Action<double> OnGoldChanged;
    public static event Action<double> OnIncomePerSecondChanged;

    // Gameplay events
    public static event Action<double> OnClick;
    public static event Action<BuildingData, int> OnBuildingPurchased;
    public static event Action<UpgradeData> OnUpgradePurchased;

    // Prestige events
    public static event Action OnPrestigeTriggered;
    public static event Action<double> OnPrestigePointsEarned;

    // Save events
    public static event Action OnGameSaved;
    public static event Action OnGameLoaded;

    // Invoke helpers (called by managers)
    public static void GoldChanged(double newBalance) => OnGoldChanged?.Invoke(newBalance);
    public static void Click(double value) => OnClick?.Invoke(value);
    public static void BuildingPurchased(BuildingData data, int newCount)
        => OnBuildingPurchased?.Invoke(data, newCount);
    // ... etc
}
```

### Pattern 4: Exponential Cost Scaling Formula

**What:** Every building/upgrade uses the standard idle game cost formula: `cost = baseCost * pow(costMultiplier, owned)`. This produces the characteristic exponential curve that paces progression.
**When to use:** All purchasable items. The `costMultiplier` (typically 1.07-1.15) controls how aggressively cost scales.
**Trade-offs:** Well-understood by players, easy to balance. The multiplier value is the single most important balance lever in the entire game.

**Example:**
```csharp
public static double CalculateCost(BuildingData data, int owned)
{
    return data.baseCost * Math.Pow(data.costMultiplier, owned);
}
```

## Data Flow

### Click Flow

```
[Player Tap/Click]
    |
[InputHandler] -- detects click on resource node
    |
[ClickManager] -- calculates click value:
    |             baseClickValue * clickMultiplier * prestigeMultiplier
    |
[CurrencyManager.AddGold(clickValue)]
    |
[GameEvents.GoldChanged(newBalance)]
    |
    +---> [HUD] updates gold display
    +---> [SidePanelUI] re-evaluates button affordability
    +---> [FloatingText] spawns "+{value}" at click position
```

### Idle Income Flow (per frame)

```
[IdleIncomeEngine.Update()]
    |
[BuildingManager.GetTotalIncomePerSecond()]
    |   (sum of: each building's baseIncome * count * upgradeMult * prestigeMult)
    |
[incomeThisFrame = incomePerSecond * Time.deltaTime]
    |
[CurrencyManager.AddGold(incomeThisFrame)]
    |
[GameEvents.GoldChanged(newBalance)]  -- same event, UI updates automatically
```

### Purchase Flow

```
[Player taps "Buy" on building row]
    |
[BuildingItemUI] --> [BuildingManager.TryPurchase(buildingData)]
    |
[BuildingManager] --> [CurrencyManager.TrySpend(cost)]
    |                      |
    |                  [if insufficient] --> return false, UI shows feedback
    |                      |
    |                  [if sufficient] --> deduct gold, fire GoldChanged
    |
[BuildingManager] increments owned count
    |
[GameEvents.BuildingPurchased(data, newCount)]
    |
    +---> [BuildingItemUI] updates count, recalculates next cost display
    +---> [IdleIncomeEngine] recalculates total income/sec
    +---> [GameEvents.IncomePerSecondChanged] --> [HUD] updates income display
```

### Save/Load Flow

```
SAVE (auto-save every 30s + on application pause/quit):
[SaveManager] --> collects state from all managers:
    |   CurrencyManager.GetState()    --> gold, totalGoldEarned
    |   BuildingManager.GetState()    --> building counts
    |   UpgradeManager.GetState()     --> purchased upgrade IDs
    |   PrestigeManager.GetState()    --> prestige points, multipliers
    |   + timestamp = DateTime.UtcNow
    |
[SaveData object] --> JsonUtility.ToJson()
    |
[File.WriteAllText(persistentDataPath + "/save.json")]

LOAD (on game start):
[File.ReadAllText] --> JsonUtility.FromJson<SaveData>()
    |
[SaveManager] distributes to managers:
    |   CurrencyManager.LoadState(saveData)
    |   BuildingManager.LoadState(saveData)
    |   UpgradeManager.LoadState(saveData)
    |   PrestigeManager.LoadState(saveData)
    |
[OfflineCalculator] uses saved timestamp:
    |   offlineSeconds = (DateTime.UtcNow - saveData.timestamp).TotalSeconds
    |   offlineGold = offlineSeconds * incomePerSecond * offlineMultiplier
    |   (cap at configurable max, e.g., 8 hours)
    |
[CurrencyManager.AddGold(offlineGold)]
    |
[Show "Welcome back! You earned X gold while away" dialog]
```

### Prestige Flow

```
[Player taps "Prestige" button]
    |
[PrestigeUI] --> [PrestigeManager.GetPrestigePreview()]
    |   Shows: "You will earn X prestige points"
    |   Formula: floor(sqrt(totalGoldEarned / threshold))
    |
[Player confirms]
    |
[PrestigeManager.ExecutePrestige()]
    |
    +---> Save prestige data (points, count)
    +---> [CurrencyManager.Reset()]     -- gold back to 0
    +---> [BuildingManager.Reset()]     -- all buildings to 0
    +---> [UpgradeManager.Reset()]      -- all upgrades cleared
    +---> [GameEvents.PrestigeTriggered]
              |
              +---> All UI resets to initial state
              +---> Prestige multiplier applied globally
```

### Key Data Flows Summary

1. **Click-to-Gold:** Input -> ClickManager -> CurrencyManager -> Event -> UI. One-directional, event-driven.
2. **Idle Accumulation:** Update loop -> BuildingManager query -> CurrencyManager add -> Event -> UI. Frame-based, continuous.
3. **Purchase:** UI action -> Manager validation -> CurrencyManager spend -> Manager state update -> Events -> UI refresh. Request-response with validation gate.
4. **Persistence:** Timer/lifecycle trigger -> Manager state collection -> JSON serialize -> File write. Reverse on load. Offline calculation bridges the gap.
5. **Prestige:** UI confirmation -> PrestigeManager orchestration -> Multiple manager resets -> Events -> Full UI refresh. The most complex flow, touching all systems.

## Scaling Considerations

| Scale | Architecture Adjustments |
|-------|--------------------------|
| MVP (1 building type) | Single manager handles everything. No BuildingManager needed yet -- inline in ClickManager. |
| 5-10 buildings + upgrades | Full manager separation as described above. ScriptableObject definitions pay off here. |
| 20+ buildings + prestige | BigNumber system becomes essential. Consider object pooling for floating text. Event bus may need categorization. |
| Multiple prestige layers | PrestigeManager needs layered state. Save format versioning becomes critical. Consider splitting into PrestigeLayer ScriptableObjects. |

### Scaling Priorities

1. **First bottleneck:** Number display. Double precision breaks around 1e15 for display purposes (looks ugly) and 1e308 for storage. Build BigNumber early even if the game initially only reaches millions -- retrofitting is painful.
2. **Second bottleneck:** UI list performance. With 20+ buildings in a ScrollView, instantiating and updating UI rows every frame is expensive. Use object pooling and only update visible rows.

## Anti-Patterns

### Anti-Pattern 1: God GameManager

**What people do:** Put click handling, currency math, save logic, UI updates, and prestige logic all inside a single GameManager script.
**Why it's wrong:** Becomes a 2000+ line unmaintainable monolith within days. Impossible to test individual systems. Every change risks breaking unrelated features.
**Do this instead:** GameManager only bootstraps and coordinates. Each domain (economy, upgrades, buildings, prestige, save, UI) gets its own manager with clear boundaries.

### Anti-Pattern 2: UI Directly Modifying Game State

**What people do:** A button's `OnClick` directly increments a gold variable or modifies building counts.
**Why it's wrong:** Bypasses validation (can the player afford this?), breaks event flow (other systems don't know state changed), makes save state inconsistent.
**Do this instead:** UI calls a manager method (e.g., `BuildingManager.TryPurchase()`). The manager validates, modifies state, and fires events. UI only reads via events.

### Anti-Pattern 3: Storing Runtime State on ScriptableObjects

**What people do:** Add an `int owned` field to a BuildingData ScriptableObject and modify it at runtime.
**Why it's wrong:** ScriptableObject values persist in the Editor between play sessions (but not in builds), causing confusing bugs. Conflates content definition with player state. Cannot serialize save data cleanly.
**Do this instead:** ScriptableObjects hold static definitions only. Runtime state (owned counts, levels) lives in a separate GameState/SaveData class keyed by the ScriptableObject's ID or name.

### Anti-Pattern 4: Using Update() for Everything

**What people do:** Every UI element checks game state in its own `Update()` method every frame.
**Why it's wrong:** Wasteful polling. With 30 UI elements each checking CurrencyManager every frame, you have 30 redundant checks. Scales terribly. Hard to debug because updates happen continuously.
**Do this instead:** Event-driven updates. UI subscribes to `GameEvents.OnGoldChanged` and only updates when gold actually changes. The IdleIncomeEngine is the one legitimate place for frame-based Update logic.

### Anti-Pattern 5: Using PlayerPrefs for Complex Save Data

**What people do:** Store each game value as a separate PlayerPrefs key (`PlayerPrefs.SetFloat("gold", gold)`).
**Why it's wrong:** No structure, no versioning, no migration path. Platform-dependent storage locations. Registry pollution on Windows. Cannot represent nested data (list of buildings with counts).
**Do this instead:** A single `SaveData` class serialized to JSON and written to `Application.persistentDataPath`. Include a version number for forward-compatible migrations.

## Integration Points

### External Services

This project has no external service dependencies by design (PROJECT.md constraint: "no third-party plugins unless essential"). All systems are self-contained Unity/C# code.

| Service | Integration Pattern | Notes |
|---------|---------------------|-------|
| File System | `File.WriteAllText` / `File.ReadAllText` at `Application.persistentDataPath` | Only integration point. Platform-abstracted by Unity. |
| Input System | Unity Input System package (1.18.0 already in project) | Use `InputAction` for unified mouse/touch. Already included in project packages. |

### Internal Boundaries

| Boundary | Communication | Notes |
|----------|---------------|-------|
| UI <-> Managers | Events (one-way: managers fire, UI listens) + Method calls (one-way: UI calls manager methods) | UI never holds game state. Managers never reference UI scripts. |
| Managers <-> Data | Direct reference to ScriptableObject assets (read-only) + GameState for runtime | Managers own their slice of runtime state. |
| SaveManager <-> All Managers | SaveManager calls `GetState()`/`LoadState()` on each manager | SaveManager is the only system that touches all managers. Orchestrates serialize/deserialize. |
| ClickManager <-> CurrencyManager | Direct method call: `CurrencyManager.Instance.AddGold()` | Tight coupling acceptable here -- clicking always produces gold. |
| BuildingManager <-> CurrencyManager | Method call for purchases: `CurrencyManager.Instance.TrySpend()` | Validation boundary -- CurrencyManager is the gold gatekeeper. |
| PrestigeManager <-> All Gameplay Managers | Method calls for reset: `CurrencyManager.Reset()`, `BuildingManager.Reset()`, etc. | Prestige is the only system that orchestrates multi-manager operations. |

## Build Order (Dependency Chain)

The following build order respects dependencies -- each layer only requires layers above it to exist.

```
Phase 1: Foundation (no dependencies)
    BigNumber, GameEvents, Singleton<T>, SaveData, Constants

Phase 2: Economy Core (depends on Phase 1)
    CurrencyManager, SaveManager (basic)

Phase 3: Click Loop (depends on Phase 2)
    ClickManager, InputHandler, basic HUD
    --- PLAYABLE MILESTONE: tap to earn, see gold counter ---

Phase 4: Buildings + Idle Income (depends on Phase 2, 3)
    BuildingData (SO), BuildingManager, IdleIncomeEngine
    SidePanelUI (buildings tab)
    --- PLAYABLE MILESTONE: buy buildings, earn idle income ---

Phase 5: Upgrades (depends on Phase 4)
    UpgradeData (SO), UpgradeManager
    SidePanelUI (upgrades tab)
    --- PLAYABLE MILESTONE: buy upgrades that multiply income ---

Phase 6: Persistence (depends on Phase 2-5)
    Full SaveManager, OfflineCalculator, MigrationHelper
    --- PLAYABLE MILESTONE: progress persists, offline earnings ---

Phase 7: Prestige (depends on Phase 2-5)
    PrestigeData (SO), PrestigeManager, PrestigeUI
    --- PLAYABLE MILESTONE: full game loop with rebirth ---

Phase 8: Polish (depends on all above)
    FloatingText, responsive layout, SafeAreaHandler, visual feedback
    Mobile input refinement, performance optimization
```

**Build order rationale:** Each phase produces a playable increment. The click loop (Phase 3) is the absolute minimum viable interaction. Buildings (Phase 4) transform it from a clicker into an idle game. Save (Phase 6) comes before prestige because prestige resets state, and you need save working correctly before implementing resets. Prestige (Phase 7) is last among core mechanics because it touches every other system -- all those systems must be stable first.

## Sources

- [Unity Official: Architect game code with ScriptableObjects](https://unity.com/how-to/architect-game-code-scriptable-objects) - HIGH confidence, official Unity guidance on SO architecture
- [Unity Official: ScriptableObjects as event channels](https://unity.com/how-to/scriptableobjects-event-channels-game-code) - HIGH confidence, official event pattern
- [Unity Learn: MVC and MVP patterns](https://learn.unity.com/course/design-patterns-unity-6/tutorial/build-a-modular-codebase-with-mvc-and-mvp-programming-patterns) - HIGH confidence, official Unity 6 tutorial
- [Unity Learn: Observer pattern](https://learn.unity.com/tutorial/create-modular-and-maintainable-code-with-the-observer-pattern) - HIGH confidence, official Unity tutorial
- [Unity Docs: UI Multi-Resolution](https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/HOWTO-UIMultiResolution.html) - HIGH confidence, official docs
- [uClicker library architecture](https://github.com/philipcass/uClicker) - MEDIUM confidence, community reference for SO-based clicker architecture
- [Unity Official: Idle Clicker Game sample](https://github.com/Unity-Technologies/com.unity.services.samples.use-cases/blob/main/Assets/Use%20Case%20Samples/Idle%20Clicker%20Game/README.md) - HIGH confidence, Unity's own idle clicker reference (cloud-based, but architecture principles apply)
- [InnoGames: Dealing with huge numbers in idle games](https://blog.innogames.com/dealing-with-huge-numbers-in-idle-games/) - MEDIUM confidence, industry practitioner blog
- [Unity Discussions: Big numbers for idle games](https://discussions.unity.com/t/using-very-large-numbers-and-prefixes-for-an-idle-game-e100-e1000-and-more/210560) - MEDIUM confidence, community consensus
- [Singleton best practices in Unity](https://gamedevbeginner.com/singletons-in-unity-the-right-way/) - MEDIUM confidence, well-regarded tutorial site
- [Game Design Patterns Complete Guide 2025](https://generalistprogrammer.com/tutorials/game-design-patterns-complete-guide) - MEDIUM confidence, comprehensive pattern reference

---
*Architecture research for: Fantasy Idle Clicker Game*
*Researched: 2026-03-01*
