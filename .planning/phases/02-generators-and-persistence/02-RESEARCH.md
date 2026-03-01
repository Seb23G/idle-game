# Phase 2: Generators and Persistence - Research

**Researched:** 2026-03-01
**Domain:** Unity idle game systems (generators, JSON persistence, responsive UI)
**Confidence:** HIGH

## Summary

Phase 2 adds three interconnected systems to the existing click loop: a generator economy (buy generators that produce gold/sec), game state persistence (auto-save/manual save-load via JSON), and responsive UI (side panel with scrollable generator list that works on desktop and mobile). The existing codebase provides strong integration points -- `GameManager` already has `GoldPerSecond` and `Gold` with event-driven updates, `GameEvents` provides the decoupled communication pattern, and `NumberFormatter` handles large number display.

The primary technical challenges are: (1) designing a clean data model that separates generator definitions (static config) from generator runtime state (owned count), (2) ensuring JsonUtility can serialize `double` fields used for gold (confirmed: Unity 6 serialization supports `double` as a primitive type), and (3) implementing atomic file writes to prevent save corruption (write-to-temp-then-rename pattern). The UI work is straightforward uGUI ScrollRect with VerticalLayoutGroup, following the project's established Screen Space Overlay canvas pattern.

**Primary recommendation:** Use ScriptableObjects for generator definitions (static data), a plain `[Serializable]` class for save data, `JsonUtility` for serialization (no third-party JSON library needed), and the write-temp-then-rename pattern for atomic saves. Keep all 10 generators visible from the start with grayed-out unaffordable state.

<user_constraints>

## User Constraints (from CONTEXT.md)

### Locked Decisions
- All 10 generators visible from the start
- Unaffordable generators are grayed out (per UI-02) but still shown -- player sees the full progression path
- 10 generator types total (sweet spot for variety vs. balance)
- Right side panel on desktop, always visible (not collapsible)
- Resource node stays center-left, generators fill the right panel
- Scrollable list if generators exceed visible area
- Tap/click the entire generator row to purchase (larger touch target)
- Auto-save runs every 30-60 seconds with a subtle indicator (brief "Saved" flash ~1 second)
- Manual save/load accessed through a settings/menu screen (gear icon on HUD)
- Confirmation dialog before loading ("Load save? Current progress will be replaced.")
- Single save slot -- no slot management
- Desktop and mobile equally prioritized (matches UI-03)
- Right side panel is the desktop layout baseline

### Claude's Discretion
- Fantasy generator names and theming (should feel like a progression from humble to epic)
- Cost progression between generator tiers (base cost jumps)
- Generator row layout and visual treatment (icons, spacing, typography)
- Mobile layout adaptation (panel repositioning, orientation support)
- Auto-save indicator exact design
- Settings menu layout and visual style
- Touch target sizing and spacing adjustments for mobile

### Deferred Ideas (OUT OF SCOPE)
None -- discussion stayed within phase scope.

</user_constraints>

<phase_requirements>

## Phase Requirements

| ID | Description | Research Support |
|----|-------------|-----------------|
| GEN-01 | User can purchase fantasy-themed generators that produce gold per second | ScriptableObject generator definitions + GeneratorManager runtime logic; GameManager.GoldPerSecond integration |
| GEN-02 | Generator costs scale exponentially with each purchase (1.15x multiplier) | Standard idle game cost formula: `baseCost * 1.15^owned`; validated against Kongregate idle math |
| GEN-03 | User can view 8-12 generator types with escalating cost and output | 10 generators (user decision); ScriptableObject array for definitions with escalating baseCost and baseProduction |
| GEN-04 | Generator list shows name, cost, owned count, and production rate | Generator row UI prefab with 4 TMP fields; NumberFormatter for cost/production display |
| SAVE-01 | Game auto-saves to JSON file every 30-60 seconds | Coroutine with WaitForSecondsRealtime (unaffected by timeScale); JsonUtility.ToJson + atomic write |
| SAVE-02 | User can manually save and load game state | SaveManager with Save()/Load() methods; settings menu with gear icon on HUD |
| SAVE-03 | Save captures all state: gold, generators, prestige currency, timestamps | [Serializable] SaveData class with double gold, int[] generatorCounts, string timestamp; prestige fields added but unused until Phase 3 |
| SAVE-04 | Save system uses atomic writes to prevent corruption | Write to .tmp file then File.Move/File.Replace to final path; try-catch with error logging |
| UI-01 | Side panel displays purchasable generators in a scrollable list | ScrollRect + VerticalLayoutGroup + ContentSizeFitter on right-anchored panel |
| UI-02 | Unaffordable items are visually grayed out | CanvasGroup.alpha or color tint on generator row; check affordability on OnGoldChanged event |
| UI-03 | UI works on both desktop (mouse) and mobile (touch) | CanvasScaler "Scale With Screen Size" 1920x1080 reference; anchor-based responsive layout; IPointerClickHandler (already works for both) |

</phase_requirements>

## Standard Stack

### Core
| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| Unity uGUI | 2.0.0 (com.unity.ugui) | All UI rendering (ScrollRect, LayoutGroups, Canvas) | Already in project; project uses Screen Space Overlay pattern |
| Unity JsonUtility | Built-in (com.unity.modules.jsonserialize) | JSON serialization for save/load | Built-in, zero-allocation except return string, supports double fields, faster than Newtonsoft |
| TextMeshPro | Built-in with Unity 6 | All text rendering | Already used throughout project (HUDController, FloatingNumber) |
| Unity Input System | 1.18.0 (com.unity.inputsystem) | Mouse + touch input via EventSystem | Already in project; IPointerClickHandler works for both input types |

### Supporting
| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| ScriptableObject | Built-in | Generator definition data (static config) | Define each generator type's base stats as an asset |
| System.IO | .NET BCL | File read/write for save system | Application.persistentDataPath + File.WriteAllText/ReadAllText |
| UnityEngine.Pool | Built-in | Object pooling (already used for FloatingNumber) | Reference pattern only; generator rows are static count (10), no pooling needed |

### Alternatives Considered
| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| JsonUtility | Newtonsoft.Json (Json.NET) | Newtonsoft supports Dictionary and polymorphism but adds a dependency; JsonUtility is sufficient since save data is flat [Serializable] classes |
| ScriptableObject for generator defs | Hardcoded arrays/enums | ScriptableObjects allow Inspector editing and are the Unity-standard approach for data-driven design; hardcoded arrays mix data with logic |
| System.IO File.WriteAllText | PlayerPrefs | PlayerPrefs has size limits, no atomic write, and is meant for settings not game state |

**Installation:** No additional packages needed. All dependencies are already in the project.

## Architecture Patterns

### Recommended Project Structure
```
Assets/Scripts/
├── Core/
│   ├── GameManager.cs        # (existing) Add passive gold tick in Update
│   ├── GameEvents.cs         # (existing) Add OnGeneratorPurchased event
│   └── NumberFormatter.cs    # (existing) No changes needed
├── Gameplay/
│   ├── ResourceNode.cs       # (existing) No changes needed
│   ├── GeneratorData.cs      # NEW: ScriptableObject definition for a generator type
│   └── GeneratorManager.cs   # NEW: Manages all generator state, purchase logic, production calc
├── Save/
│   ├── SaveData.cs           # NEW: [Serializable] data class for JSON
│   └── SaveManager.cs        # NEW: Save/Load/AutoSave logic with atomic writes
└── UI/
    ├── HUDController.cs      # (existing) Add gear button reference
    ├── FloatingNumber.cs     # (existing) No changes needed
    ├── FloatingNumberPool.cs # (existing) No changes needed
    ├── GeneratorPanel.cs     # NEW: Controls the side panel, spawns/updates rows
    ├── GeneratorRowUI.cs     # NEW: Individual generator row display + purchase button
    ├── SettingsMenu.cs       # NEW: Settings panel with save/load buttons
    └── SaveIndicator.cs      # NEW: Brief "Saved" flash text

Assets/Data/
└── Generators/               # ScriptableObject assets for each generator type
    ├── Gen_01_Goblin.asset
    ├── Gen_02_Dwarf.asset
    └── ... (10 total)
```

### Pattern 1: ScriptableObject for Generator Definitions
**What:** Each generator type is a ScriptableObject asset containing static data (name, description, base cost, base production, icon). Runtime state (owned count) lives in GeneratorManager, not in the SO.
**When to use:** Any time you have static, designer-editable game data that multiple systems reference.
**Example:**
```csharp
// Source: Unity official docs - ScriptableObject data-driven design
[CreateAssetMenu(fileName = "NewGenerator", menuName = "IdleGame/Generator")]
public class GeneratorData : ScriptableObject
{
    public string displayName;
    public string description;
    // public Sprite icon;  // optional, for future visual polish
    public double baseCost;
    public double baseProduction; // gold per second per unit
    public float costMultiplier = 1.15f;

    public double GetCost(int owned)
    {
        return baseCost * System.Math.Pow(costMultiplier, owned);
    }

    public double GetProduction(int owned)
    {
        return baseProduction * owned;
    }
}
```

### Pattern 2: Centralized Generator Manager
**What:** A single MonoBehaviour manages all generator runtime state (owned counts), handles purchases, and recalculates total gold/sec. Updates `GameManager.GoldPerSecond` whenever state changes.
**When to use:** When you need a single source of truth for game economy state.
**Example:**
```csharp
public class GeneratorManager : MonoBehaviour
{
    [SerializeField] private GeneratorData[] generators; // assign all 10 in Inspector
    private int[] ownedCounts; // parallel array to generators

    public bool TryPurchase(int index)
    {
        double cost = generators[index].GetCost(ownedCounts[index]);
        if (GameManager.Instance.Gold < cost) return false;

        GameManager.Instance.Gold -= cost; // needs a public method or internal access
        ownedCounts[index]++;
        RecalculateGoldPerSecond();
        GameEvents.GeneratorPurchased(index, ownedCounts[index]);
        return true;
    }

    private void RecalculateGoldPerSecond()
    {
        double total = 0;
        for (int i = 0; i < generators.Length; i++)
            total += generators[i].GetProduction(ownedCounts[i]);
        GameManager.Instance.GoldPerSecond = total;
    }
}
```

### Pattern 3: Passive Gold Tick
**What:** GameManager.Update() adds passive gold each frame based on GoldPerSecond, using `Time.deltaTime` for frame-rate independence.
**When to use:** Standard pattern for idle game passive income.
**Example:**
```csharp
// In GameManager.Update()
private void Update()
{
    if (GoldPerSecond > 0)
    {
        Gold += GoldPerSecond * Time.deltaTime;
    }
}
```

### Pattern 4: Atomic Save with Temp File
**What:** Write JSON to a `.tmp` file first, then rename/move to the final save path. If the game crashes during write, the old save file remains intact.
**When to use:** Any time you write files where data loss is unacceptable.
**Example:**
```csharp
// Source: Standard C# atomic write pattern
public static void AtomicWriteText(string path, string content)
{
    string tempPath = path + ".tmp";
    File.WriteAllText(tempPath, content);
    if (File.Exists(path))
        File.Replace(tempPath, path, null);
    else
        File.Move(tempPath, path);
}
```

### Pattern 5: Auto-Save Coroutine with WaitForSecondsRealtime
**What:** Use a coroutine with `WaitForSecondsRealtime` so auto-save fires on real-world time, unaffected by `Time.timeScale` (e.g., if game is paused).
**When to use:** Any timed operation that should run regardless of game pause state.
**Example:**
```csharp
private IEnumerator AutoSaveLoop()
{
    while (true)
    {
        yield return new WaitForSecondsRealtime(30f);
        Save();
        // Show brief "Saved" indicator
    }
}
```

### Pattern 6: Responsive UI with Anchors
**What:** Use RectTransform anchors to create layouts that adapt to screen size. Right panel anchored to right edge, resource area fills remaining space.
**When to use:** Any UI that must work across desktop and mobile resolutions.
**Example structure:**
```
Canvas (CanvasScaler: Scale With Screen Size, 1920x1080, Match=0.5)
├── ResourceArea (anchors: left=0, right=0.65, top=1, bottom=0)
│   └── ... existing resource node area
├── GeneratorPanel (anchors: left=0.65, right=1, top=1, bottom=0)
│   └── ScrollView
│       └── Content (VerticalLayoutGroup + ContentSizeFitter)
│           ├── GeneratorRow_0
│           ├── GeneratorRow_1
│           └── ... (10 rows)
└── HUD (existing, anchored top-left)
```

### Anti-Patterns to Avoid
- **Storing runtime state in ScriptableObjects:** SOs are shared assets. If you store `ownedCount` in a SO, it persists between play sessions in the editor and causes confusion. Keep runtime state in MonoBehaviour fields or plain classes.
- **Using PlayerPrefs for game state:** PlayerPrefs is for settings (volume, resolution). It has platform-specific size limits, no atomic write support, and makes debugging difficult since data is in the registry/plist.
- **Polling gold amount every frame in every generator row:** Subscribe to `OnGoldChanged` event to update affordability state. Do NOT check `GameManager.Instance.Gold >= cost` in each row's `Update()`.
- **Using InvokeRepeating for auto-save:** InvokeRepeating uses `Time.timeScale`-dependent timing and cannot be paused/resumed cleanly. Coroutine with `WaitForSecondsRealtime` is the correct approach.
- **Recalculating gold/sec every frame:** Only recalculate when a generator is purchased. Cache the total in `GameManager.GoldPerSecond`.

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| JSON serialization | Custom string builder / manual JSON parsing | `JsonUtility.ToJson()` / `JsonUtility.FromJson<T>()` | Handles nested [Serializable] classes, arrays, lists; zero GC except return string; battle-tested |
| Number formatting | New formatter for generator costs | Existing `NumberFormatter.Format()` | Already handles K/M/B/T/AA notation; reuse it for costs and production rates |
| Object pooling for UI rows | Custom pool for generator rows | Direct instantiation (only 10 rows, created once) | Pooling adds complexity for zero benefit when items are static count |
| Scrollable list | Custom scroll implementation | `ScrollRect` + `VerticalLayoutGroup` + `ContentSizeFitter` | Built-in uGUI components handle touch/mouse scrolling, momentum, and clamping |
| Event system for UI clicks | Raycast-based click detection | `IPointerClickHandler` on generator rows | Already proven in ResourceNode; works for both mouse and touch via EventSystem |
| Responsive scaling | Manual resolution detection + scaling code | `CanvasScaler` "Scale With Screen Size" + anchor-based layout | Built-in Unity solution; handles all aspect ratios automatically |

**Key insight:** This phase adds significant game systems but uses zero new dependencies. Every technical need is covered by Unity built-ins already in the project. The complexity is in architecture and data flow, not tooling.

## Common Pitfalls

### Pitfall 1: Gold Deduction Race Condition
**What goes wrong:** Player rapidly clicks a generator row, and two purchases process before the UI updates, overdrawing gold into negative values.
**Why it happens:** Event-driven UI updates are asynchronous from the click handler.
**How to avoid:** Check affordability AND deduct gold atomically in `TryPurchase()`. Use a single method that checks and deducts in one step. The `Gold` property setter fires `OnGoldChanged`, which updates UI after deduction.
**Warning signs:** Gold total goes negative; generator count jumps by 2 on a single click.

### Pitfall 2: Save Data Class Not Marked [Serializable]
**What goes wrong:** `JsonUtility.ToJson()` returns `"{}"` for the save data object.
**Why it happens:** JsonUtility only serializes fields of classes marked with `[System.Serializable]`. Properties (get/set) are never serialized. Private fields without `[SerializeField]` are ignored.
**How to avoid:** Mark the `SaveData` class and all nested classes with `[System.Serializable]`. Use public fields, not properties. Verify serialization output during development with `Debug.Log(JsonUtility.ToJson(saveData, true))`.
**Warning signs:** Empty JSON string, missing fields in saved file.

### Pitfall 3: Floating-Point Precision Loss in Save/Load
**What goes wrong:** Player has 1,234,567.89 gold, saves, loads, and now has 1,234,567.875 due to precision loss.
**Why it happens:** JSON text representation of doubles can lose precision if not handled carefully.
**How to avoid:** Unity's JsonUtility serializes `double` fields correctly (confirmed: double is a supported primitive type in Unity 6 serialization). Use `double` fields in the SaveData class, not `float`. The serializer will preserve full double precision.
**Warning signs:** Gold amount changes slightly after save/load cycle.

### Pitfall 4: ContentSizeFitter + VerticalLayoutGroup Ordering
**What goes wrong:** Generator rows don't appear, or the scroll content has zero height.
**Why it happens:** ContentSizeFitter must be on the Content object (the one with VerticalLayoutGroup), NOT on the ScrollRect's viewport. The ContentSizeFitter drives the content's height based on child layout elements. If placed on the wrong object, layout breaks silently.
**How to avoid:** Hierarchy must be: ScrollRect (on parent) > Viewport (with Mask) > Content (with VerticalLayoutGroup + ContentSizeFitter). Content's anchor should be top-stretch. Content's pivot should be (0.5, 1) for top-aligned growth.
**Warning signs:** Content area has height 0; scroll doesn't move; rows are invisible.

### Pitfall 5: File I/O Exceptions on Mobile
**What goes wrong:** Save fails silently or crashes on Android/iOS.
**Why it happens:** `Application.persistentDataPath` differs per platform. Some platforms require directory creation. File.Replace may behave differently.
**How to avoid:** Always use `Application.persistentDataPath` (never `dataPath`). Wrap all file I/O in try-catch. Create directory if it doesn't exist (`Directory.CreateDirectory`). Log errors to console. Test with `File.Exists()` before loading.
**Warning signs:** Save indicator never appears on mobile; load finds no save file.

### Pitfall 6: Auto-Save Coroutine Stops When GameObject is Disabled
**What goes wrong:** Auto-save stops working after a scene transition or if the SaveManager GameObject is accidentally disabled.
**Why it happens:** Coroutines stop when their MonoBehaviour's GameObject is deactivated or destroyed. Unlike `InvokeRepeating`, they do not survive deactivation.
**How to avoid:** Put SaveManager on a `DontDestroyOnLoad` GameObject (same pattern as GameManager). Or put the auto-save coroutine on GameManager itself. Restart the coroutine in `OnEnable()`.
**Warning signs:** Auto-save stops after some game event; no "Saved" indicator appears.

### Pitfall 7: Generator Gold/Sec Not Updating HUD
**What goes wrong:** Player buys a generator but the gold/sec display stays at 0.
**Why it happens:** `GameManager.GoldPerSecond` is set correctly, but `HUDController.Update()` reads it every frame. If the HUD reads before GeneratorManager updates, there's a 1-frame lag. More critically, if `GoldPerSecond` has a private setter, GeneratorManager can't set it.
**How to avoid:** `GameManager.GoldPerSecond` already has a public setter (confirmed in codebase). HUDController already reads it in `Update()`. The system works as-is; just ensure `RecalculateGoldPerSecond()` is called after every purchase.
**Warning signs:** Gold/sec shows 0 even after purchasing generators.

## Code Examples

### Save Data Class Structure
```csharp
// Flat serializable class for JsonUtility
[System.Serializable]
public class SaveData
{
    public double gold;
    public double goldPerClick;
    public int[] generatorCounts; // parallel to GeneratorData[] array
    public string lastSaveTimestamp; // ISO 8601 for offline calc in Phase 3

    // Phase 3 placeholder fields (saved but unused until prestige is implemented)
    public double prestigeCurrency;
    public double prestigeMultiplier;
    public int totalPrestiges;
}
```

### Generator Purchase Flow
```csharp
// GeneratorManager.TryPurchase -- called by GeneratorRowUI.OnPointerClick
public bool TryPurchase(int generatorIndex)
{
    var gen = generators[generatorIndex];
    int owned = ownedCounts[generatorIndex];
    double cost = gen.GetCost(owned);

    if (GameManager.Instance.Gold < cost)
        return false;

    // Atomic: deduct gold and increment count
    GameManager.Instance.SpendGold(cost); // new method needed on GameManager
    ownedCounts[generatorIndex]++;
    RecalculateGoldPerSecond();
    GameEvents.GeneratorPurchased(generatorIndex, ownedCounts[generatorIndex]);
    return true;
}
```

### Generator Row UI Update
```csharp
// GeneratorRowUI -- subscribes to OnGoldChanged to update affordability
public void UpdateDisplay(GeneratorData data, int owned, double currentGold)
{
    nameText.text = data.displayName;
    countText.text = owned.ToString();
    costText.text = NumberFormatter.Format(data.GetCost(owned));
    productionText.text = NumberFormatter.Format(data.baseProduction) + "/s";

    bool canAfford = currentGold >= data.GetCost(owned);
    canvasGroup.alpha = canAfford ? 1f : 0.5f;
    canvasGroup.interactable = canAfford;
}
```

### Atomic Save Implementation
```csharp
public void Save()
{
    SaveData data = GatherSaveData();
    string json = JsonUtility.ToJson(data, true);
    string savePath = Path.Combine(Application.persistentDataPath, "save.json");
    string tempPath = savePath + ".tmp";

    try
    {
        Directory.CreateDirectory(Path.GetDirectoryName(savePath));
        File.WriteAllText(tempPath, json);

        if (File.Exists(savePath))
            File.Replace(tempPath, savePath, null);
        else
            File.Move(tempPath, savePath);

        Debug.Log($"Game saved to {savePath}");
    }
    catch (System.Exception e)
    {
        Debug.LogError($"Save failed: {e.Message}");
        // Clean up temp file if it exists
        if (File.Exists(tempPath))
            File.Delete(tempPath);
    }
}
```

### Load with Validation
```csharp
public bool Load()
{
    string savePath = Path.Combine(Application.persistentDataPath, "save.json");

    if (!File.Exists(savePath))
    {
        Debug.Log("No save file found.");
        return false;
    }

    try
    {
        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        ApplySaveData(data);
        Debug.Log("Game loaded successfully.");
        return true;
    }
    catch (System.Exception e)
    {
        Debug.LogError($"Load failed: {e.Message}");
        return false;
    }
}
```

## Generator Balance Recommendations

Based on idle game math analysis (Kongregate idle game mathematics), here is a recommended balance table for 10 fantasy-themed generators. The user locked the 1.15x per-purchase cost multiplier. Base costs and production rates follow an exponential tier progression.

### Recommended Generator Table

| # | Name | Base Cost | Base Production (/s) | Theme Tier |
|---|------|-----------|---------------------|------------|
| 1 | Goblin Pickaxe | 10 | 0.1 | Humble |
| 2 | Dwarven Miner | 100 | 1 | Apprentice |
| 3 | Elven Enchanter | 1,100 | 8 | Journeyman |
| 4 | Alchemist's Lab | 12,000 | 47 | Skilled |
| 5 | Dragon Hatchery | 130,000 | 260 | Expert |
| 6 | Arcane Tower | 1,400,000 | 1,400 | Master |
| 7 | Phoenix Forge | 20,000,000 | 7,800 | Legendary |
| 8 | Titan Quarry | 330,000,000 | 44,000 | Mythical |
| 9 | Celestial Mine | 5,100,000,000 | 260,000 | Divine |
| 10 | World Tree | 75,000,000,000 | 1,600,000 | Cosmic |

**Design rationale:**
- Base costs scale roughly 8-15x between tiers (geometric progression)
- Production scales to give each new generator a meaningful DPS boost
- Cost-to-production ratio increases per tier, maintaining the "save up" tension
- Names progress from humble (goblin) to cosmic (world tree) per user's theming direction
- The 1.15x per-purchase multiplier applies ON TOP of these base costs

**Note:** These are starting values. Balance should be tuned during playtesting. The ScriptableObject approach makes it easy to adjust values in the Inspector without code changes.

## State of the Art

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| PlayerPrefs for all data | JSON file at persistentDataPath | Long-standing best practice | Structured data, no size limits, debuggable |
| Newtonsoft.Json (external) | JsonUtility (built-in) | Unity 5.3+ (2015) | No dependency; faster serialization; sufficient for flat data |
| InvokeRepeating for timers | Coroutine + WaitForSecondsRealtime | Unity 5.4+ added WaitForSecondsRealtime | Real-time timing unaffected by timeScale |
| Legacy StandaloneInputModule | InputSystemUIInputModule | Unity Input System package | Unified mouse/touch/gamepad handling |
| Manual UI scaling | CanvasScaler "Scale With Screen Size" | Unity 4.6+ uGUI | Automatic responsive scaling across resolutions |

**Deprecated/outdated:**
- **PlayerPrefs for game saves**: Use only for user preferences (volume, language). Game state belongs in files.
- **StandaloneInputModule**: Project already uses InputSystemUIInputModule. Do not add StandaloneInputModule.

## Open Questions

1. **Mobile layout: bottom panel vs. scaled right panel?**
   - What we know: Desktop uses right side panel. Mobile screens are narrower (portrait) or similar (landscape).
   - What's unclear: Should mobile portrait use a bottom sheet / overlay panel, or just scale the right panel narrower?
   - Recommendation: Start with the same right-panel layout (anchor-based, it will scale). If it feels cramped on portrait mobile, add a conditional layout swap later. This is marked as Claude's discretion.

2. **GameManager.Gold needs a SpendGold method**
   - What we know: `Gold` property has a private setter. `AddGold()` exists but adds gold and fires `OnGoldEarned` (which spawns floating numbers). Generator purchases need to deduct gold without spawning floating numbers.
   - What's unclear: Best approach -- add `SpendGold(double amount)` method, or make the setter internal?
   - Recommendation: Add `SpendGold(double amount)` that deducts from Gold (firing `OnGoldChanged` via the property setter) without firing `OnGoldEarned`. This keeps the API clean and avoids floating "-100" popups on purchase.

3. **Save file location for WebGL builds**
   - What we know: `Application.persistentDataPath` works on desktop and mobile. WebGL uses IndexedDB under the hood.
   - What's unclear: Whether `File.Replace` / `File.Move` works correctly in WebGL's virtual filesystem.
   - Recommendation: Use `File.WriteAllText` directly for the initial implementation (simpler). If WebGL support becomes critical, test the atomic pattern on that platform specifically. For now, desktop and mobile are the stated targets.

## Sources

### Primary (HIGH confidence)
- [Unity 6000.3 Serialization Rules](https://docs.unity3d.com/6000.3/Documentation/Manual/script-serialization-rules.html) - Confirmed double is a supported primitive type
- [Unity 6000.3 JSON Serialization](https://docs.unity3d.com/6000.3/Documentation/Manual/json-serialization.html) - JsonUtility API, limitations (no Dictionary), [Serializable] requirement
- [Unity 6000.3 JsonUtility API](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/JsonUtility.html) - ToJson/FromJson/FromJsonOverwrite signatures
- [Unity Application.persistentDataPath](https://docs.unity3d.com/ScriptReference/Application-persistentDataPath.html) - Platform-specific save paths
- [Unity ScrollRect (uGUI 2.0)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-ScrollRect.html) - ScrollRect setup and behavior
- [Unity VerticalLayoutGroup (uGUI 1.0)](https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/script-VerticalLayoutGroup.html) - Layout group configuration
- [Unity CanvasScaler (uGUI 2.0)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-CanvasScaler.html) - Scale With Screen Size mode
- [Unity Separate Game Data with ScriptableObjects](https://unity.com/how-to/separate-game-data-logic-scriptable-objects) - Official ScriptableObject data pattern
- [Unity Coroutines Manual](https://docs.unity3d.com/Manual/Coroutines.html) - WaitForSecondsRealtime behavior
- Existing codebase: GameManager.cs, GameEvents.cs, NumberFormatter.cs, HUDController.cs, FloatingNumber.cs, FloatingNumberPool.cs, SceneStructure.md

### Secondary (MEDIUM confidence)
- [Kongregate: The Math of Idle Games, Part I](https://blog.kongregate.com/the-math-of-idle-games-part-i/) - Cost formula: baseCost * growthRate^owned; standard 1.07-1.15x multiplier range
- [C# Atomic File Write Pattern](https://gist.github.com/tugberkugurlu/a5a65602e30260eef00b) - Write-temp-then-rename pattern for corruption prevention
- [Atomic File Writes on Windows](https://antonymale.co.uk/windows-atomic-file-writes.html) - File.Replace behavior on Windows

### Tertiary (LOW confidence)
- Generator balance numbers (the specific baseCost/baseProduction values in the table) are estimates based on idle game math principles. They need playtesting validation.

## Metadata

**Confidence breakdown:**
- Standard stack: HIGH - All libraries already in project; Unity built-ins with official documentation verified
- Architecture: HIGH - ScriptableObject + Manager pattern is standard Unity architecture; confirmed via official Unity guides and existing codebase patterns
- Pitfalls: HIGH - Common Unity serialization and UI pitfalls verified against official docs and community discussions
- Balance numbers: LOW - Generator cost/production values are estimates; need playtesting

**Research date:** 2026-03-01
**Valid until:** 2026-04-01 (stable Unity 6 APIs; no fast-moving dependencies)
