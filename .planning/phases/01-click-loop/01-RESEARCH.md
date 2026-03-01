# Phase 1: Click Loop - Research

**Researched:** 2026-03-01
**Domain:** Unity 6 2D idle clicker -- click detection, HUD, floating numbers, number formatting
**Confidence:** HIGH

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions
- **Click Target:** Big centered object, Cookie Clicker style -- one large resource node (crystal, mine, anvil) dominating the left/center of the screen
- **Click Animation:** Scale bounce animation on click -- node squishes down then bounces back, no glow or particles
- **Input:** Must support both mouse click and touch input
- **HUD Layout:** Gold total and gold/sec display in top-left corner, out of the way, not competing with the click target
- **Floating Numbers:** "+X gold" popups spawn at slightly random positions around the click point to avoid overlap; drift upward and fade out; gold/yellow colored text; must handle rapid clicking without visual clutter
- **Scene Guidance:** High-level structure document -- general hierarchy and key objects, not step-by-step inspector values. User fills in visual details themselves
- **Existing Assets:** Unity Input System already configured (InputSystem_Actions.inputactions); URP 2D Renderer configured; SampleScene.unity is the starting scene
- **No third-party plugins** unless essential (PROJECT.md constraint)

### Claude's Discretion
- Exact bounce animation timing and easing curve
- Float number drift speed and fade duration
- Number formatting thresholds and notation style (K/M/B breakpoints)
- Gold/sec update frequency
- Font choices and text sizing for HUD

### Deferred Ideas (OUT OF SCOPE)
None -- discussion stayed within phase scope
</user_constraints>

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|-----------------|
| CLICK-01 | User can click a fantasy resource node to earn gold | Click detection via IPointerClickHandler + Physics2DRaycaster on Camera; GameManager singleton holds gold state; C# static events for decoupled communication |
| CLICK-02 | User sees gold total and gold/sec updating in real time | Canvas HUD with TextMeshProUGUI bound to GameManager state; event-driven UI updates on gold change |
| CLICK-03 | User sees floating number popup and visual feedback on each click | Object-pooled TextMeshProUGUI popups using UnityEngine.Pool.ObjectPool; coroutine-driven drift + fade; scale bounce via coroutine + AnimationCurve |
| CLICK-04 | Large numbers display in formatted notation (K, M, B, T, AA...) | NumberFormatter utility using double precision with letter notation; sufficient for Phase 1 scope (click-only gold, no generators yet) |
| UI-04 | Scene structure guidance provided for user to build scenes | Scene hierarchy document covering Canvas setup, Camera components, object naming conventions, and component assignments |
</phase_requirements>

## Summary

Phase 1 establishes the core click loop for a 2D idle clicker in Unity 6 (6000.3.9f1). The player clicks a centered resource node, sees gold accumulate with a scale bounce animation and floating "+X gold" popups, and reads formatted numbers on a HUD. This phase creates the foundational architecture (GameManager, event system, number formatting, object pooling) that all future phases build upon.

The project already has Unity Input System 1.18.0, URP 17.3.0, and uGUI 2.0.0 (which includes TextMeshPro merged in). No third-party plugins are needed -- all click detection, animation, pooling, and text rendering use Unity's built-in systems. The existing InputSystem_Actions.inputactions file is a default template with Player/UI action maps; the "Attack" action already binds left mouse button and touchscreen tap, which can be repurposed, but for a clicker game the simpler approach is IPointerClickHandler on the click target with Physics2DRaycaster on the camera.

**Primary recommendation:** Use IPointerClickHandler for click detection (works with both mouse and touch via EventSystem), coroutines with AnimationCurve for the bounce animation (no tween library needed), UnityEngine.Pool.ObjectPool for floating number recycling, and a static C# event bus for decoupled GameManager-to-UI communication. Use `double` for gold storage -- it handles values up to ~10^308, more than sufficient before the generator/prestige phases introduce truly large numbers.

## Standard Stack

### Core
| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| Unity Engine | 6000.3.9f1 (Unity 6) | Game engine | Project already configured |
| com.unity.ugui | 2.0.0 | UI system + TextMeshPro (merged) | Canvas-based HUD, TMP text rendering; already in manifest |
| com.unity.inputsystem | 1.18.0 | Input handling | Already in manifest; EventSystem works with both old and new input |
| UnityEngine.Pool | Built-in (Unity 2021+) | Object pooling | ObjectPool<T> for floating numbers; no third-party needed |
| UnityEngine.EventSystems | Built-in | Click/touch detection | IPointerClickHandler + Physics2DRaycaster |

### Supporting
| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| TMPro (namespace) | Merged into ugui 2.0 | Rich text rendering | All UI text (HUD labels, floating numbers) |
| System.Text (StringBuilder) | .NET built-in | String building | Number formatting without GC allocation |

### Alternatives Considered
| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| Coroutine + AnimationCurve | DOTween/PrimeTween | Third-party dependency; overkill for a single bounce + fade; violates "no plugins" constraint |
| IPointerClickHandler | OnMouseDown / Raycast2D manual | OnMouseDown doesn't handle touch; manual raycasting duplicates EventSystem's built-in behavior |
| Static C# events | ScriptableObject event channels | SO events better for designer-driven workflows; static events simpler for a code-only project where Claude writes all scripts |
| double for gold | Custom IdleNumber (mantissa+exponent) | double handles up to 10^308; custom type only needed if gold exceeds that, which won't happen in Phase 1 or likely Phase 2 |
| UnityEngine.Pool.ObjectPool | Custom pool / Instantiate+Destroy | Built-in pool is well-tested, GC-friendly, and standard since Unity 2021; custom pool adds unnecessary code |

**Installation:**
No additional packages needed. Everything required is already in the project's `manifest.json`.

**TMP Essential Resources:**
TextMeshPro requires importing essential resources on first use. The user must do: `Window > TextMeshPro > Import TMP Essential Resources` in Unity Editor before any TMP text will render. This is a one-time manual step.

## Architecture Patterns

### Recommended Project Structure
```
Assets/
  Scripts/
    Core/
      GameManager.cs          # Singleton, holds gold state, exposes events
      NumberFormatter.cs       # Static utility for K/M/B/T/AA notation
      GameEvents.cs            # Static event bus (System.Action delegates)
    UI/
      HUDController.cs         # Binds gold total + gold/sec TMP text to GameManager
      FloatingNumberPool.cs    # ObjectPool<FloatingNumber> manager
      FloatingNumber.cs        # Individual popup: drift up, fade out, return to pool
    Gameplay/
      ResourceNode.cs          # Click target: IPointerClickHandler, bounce animation
  Prefabs/
    FloatingNumber.prefab      # TMP text with CanvasGroup for fading
  Docs/
    SceneStructure.md          # Guidance for user to build scene hierarchy
```

### Pattern 1: Static Event Bus
**What:** A static class with C# `System.Action` events that any script can subscribe to without direct references.
**When to use:** When GameManager needs to notify HUD/UI/effects without tight coupling.
**Example:**
```csharp
// GameEvents.cs
public static class GameEvents
{
    public static event System.Action<double> OnGoldChanged;
    public static event System.Action<double, Vector3> OnGoldEarned;
    // OnGoldEarned passes amount + world position for floating number spawn

    public static void GoldChanged(double newTotal)
    {
        OnGoldChanged?.Invoke(newTotal);
    }

    public static void GoldEarned(double amount, Vector3 worldPos)
    {
        OnGoldEarned?.Invoke(amount, worldPos);
    }
}
```

### Pattern 2: Lazy Singleton MonoBehaviour
**What:** A MonoBehaviour with a static `Instance` property, self-creating if absent, using `DontDestroyOnLoad`.
**When to use:** GameManager -- single source of truth for game state.
**Example:**
```csharp
// GameManager.cs
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private double _gold;
    public double Gold
    {
        get => _gold;
        private set
        {
            _gold = value;
            GameEvents.GoldChanged(_gold);
        }
    }

    public double GoldPerSecond { get; set; } // Will be 0 until Phase 2

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddGold(double amount, Vector3 worldPos)
    {
        Gold += amount;
        GameEvents.GoldEarned(amount, worldPos);
    }
}
```

### Pattern 3: Coroutine + AnimationCurve for Animation
**What:** Use Unity's built-in AnimationCurve to define easing, evaluated inside a coroutine over time.
**When to use:** Scale bounce on click, floating number drift + fade.
**Example:**
```csharp
// ResourceNode.cs bounce snippet
[SerializeField] private AnimationCurve bounceCurve; // Set in Inspector: overshoot then settle

private IEnumerator BounceRoutine()
{
    float elapsed = 0f;
    float duration = 0.2f; // Claude's discretion
    Vector3 originalScale = transform.localScale;

    while (elapsed < duration)
    {
        elapsed += Time.deltaTime;
        float t = elapsed / duration;
        float curveValue = bounceCurve.Evaluate(t);
        // Curve goes: 1.0 -> 0.85 -> 1.05 -> 1.0 (squish, overshoot, settle)
        transform.localScale = originalScale * curveValue;
        yield return null;
    }
    transform.localScale = originalScale;
}
```

### Pattern 4: ObjectPool for Floating Numbers
**What:** Use UnityEngine.Pool.ObjectPool to recycle TextMeshPro popup GameObjects.
**When to use:** Any time the player clicks (could be many times per second).
**Example:**
```csharp
// FloatingNumberPool.cs
using UnityEngine.Pool;

public class FloatingNumberPool : MonoBehaviour
{
    [SerializeField] private FloatingNumber prefab;
    private ObjectPool<FloatingNumber> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<FloatingNumber>(
            createFunc: () => Instantiate(prefab, transform),
            actionOnGet: fn => fn.gameObject.SetActive(true),
            actionOnRelease: fn => fn.gameObject.SetActive(false),
            actionOnDestroy: fn => Destroy(fn.gameObject),
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 30
        );
    }

    public void SpawnNumber(double amount, Vector3 worldPos)
    {
        var fn = _pool.Get();
        fn.Initialize(amount, worldPos, _pool);
    }
}
```

### Anti-Patterns to Avoid
- **Instantiate/Destroy per click:** Creates GC pressure; use ObjectPool instead. Rapid clicking can spawn dozens of popups per second.
- **Direct UI references in GameManager:** Tight coupling; use events so GameManager doesn't know about UI.
- **Update() polling for gold display:** Wasteful; use event-driven updates (OnGoldChanged event).
- **String concatenation in Update:** Use StringBuilder or cache formatted strings to avoid GC allocations every frame.
- **Forgetting Physics2DRaycaster:** IPointerClickHandler on 2D sprites requires Physics2DRaycaster on the Camera AND a Collider2D on the sprite. Without either, clicks will not register.
- **Forgetting EventSystem:** The scene must have an EventSystem GameObject. Unity's Input System package provides an InputSystemUIInputModule component that replaces StandaloneInputModule for the new Input System.

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Object pooling | Custom linked list pool | `UnityEngine.Pool.ObjectPool<T>` | Built-in since Unity 2021; handles capacity, destruction, collection checks; well-tested |
| Click/touch detection | Manual raycast from screen position | `IPointerClickHandler` + `Physics2DRaycaster` | EventSystem handles mouse, touch, pen automatically; works cross-platform out of the box |
| Tween/easing | Custom easing math functions | `AnimationCurve` + Coroutine | AnimationCurve is visually editable in Inspector; coroutines handle timing cleanly |
| Text rendering | Unity legacy Text component | `TextMeshProUGUI` (TMPro namespace) | TMP has vastly superior rendering quality, rich text support, and is the standard since Unity 2018 |

**Key insight:** Unity 6 has mature built-in solutions for every technical need in this phase. Using built-in APIs means zero dependency management, guaranteed compatibility, and access to Unity's official documentation.

## Common Pitfalls

### Pitfall 1: Missing Physics2DRaycaster
**What goes wrong:** IPointerClickHandler never fires; clicks do nothing.
**Why it happens:** Physics2DRaycaster must be on the Camera for EventSystem to detect clicks on 2D objects with Collider2D. This is easy to forget because UI elements (Canvas) use GraphicRaycaster instead.
**How to avoid:** Scene structure document must explicitly list: Camera needs Physics2DRaycaster component. ResourceNode needs a Collider2D (BoxCollider2D or CircleCollider2D).
**Warning signs:** Click handler code looks correct but `OnPointerClick` never fires.

### Pitfall 2: Missing EventSystem or Wrong Input Module
**What goes wrong:** No input events fire at all.
**Why it happens:** Unity 6 with Input System package requires `InputSystemUIInputModule` on the EventSystem, not the legacy `StandaloneInputModule`. If the EventSystem was auto-created with the wrong module, nothing works.
**How to avoid:** Ensure the scene has an EventSystem with `InputSystemUIInputModule` component. The user may need to replace StandaloneInputModule if it was auto-added.
**Warning signs:** No pointer events fire anywhere, including UI buttons.

### Pitfall 3: Floating Number Z-fighting / Sorting
**What goes wrong:** Floating numbers appear behind sprites or don't render.
**Why it happens:** Floating numbers (world-space or screen-space overlay Canvas) need correct sorting layer / render order relative to the game's sprite layers.
**How to avoid:** Use a Screen Space - Overlay Canvas for floating numbers (always renders on top). Or use a world-space Canvas with a higher sorting order.
**Warning signs:** Numbers spawn but are invisible or flicker.

### Pitfall 4: GC Spikes from String Allocation
**What goes wrong:** Frame rate stutters during rapid clicking.
**Why it happens:** Each `$"+{amount} gold"` creates a new string. At 10+ clicks per second, this generates garbage.
**How to avoid:** Use `StringBuilder` and reuse it. Cache the NumberFormatter output. TMP's `SetText()` method with format args can reduce allocations.
**Warning signs:** Profiler shows GC.Alloc spikes correlated with clicking.

### Pitfall 5: AnimationCurve Not Configured
**What goes wrong:** Bounce animation does nothing or looks linear.
**Why it happens:** `AnimationCurve` fields default to empty or linear. The developer must set up keyframes in the Inspector.
**How to avoid:** Provide a default curve in code via `AnimationCurve.EaseInOut()` or set keyframes programmatically. Document recommended curve shape for the user.
**Warning signs:** Scale change happens but looks robotic, no bounce feel.

### Pitfall 6: TMP Essential Resources Not Imported
**What goes wrong:** TextMeshPro text appears as pink/missing or throws errors.
**Why it happens:** TMP requires a one-time import of essential resources (default font, shaders, etc.) via the Unity menu.
**How to avoid:** Scene structure document must instruct user: `Window > TextMeshPro > Import TMP Essential Resources`.
**Warning signs:** TMP components show "The required resources..." warning in Inspector.

### Pitfall 7: Double Precision Display Artifacts
**What goes wrong:** Gold shows as "1000.0000000001" instead of "1000".
**Why it happens:** Floating-point precision errors accumulate with repeated additions.
**How to avoid:** Round display values. Use `Math.Floor()` or `Math.Round()` before formatting. Consider storing gold as `long` internally if values stay below ~9.2 quintillion (Phase 1 only needs basic values).
**Warning signs:** Odd decimal places appearing in the HUD text.

## Code Examples

Verified patterns from official sources and standard Unity practices:

### Click Detection on 2D Sprite
```csharp
// ResourceNode.cs
// Source: Unity docs - IPointerClickHandler + Physics2DRaycaster
// Requires: Collider2D on this GameObject, Physics2DRaycaster on Camera,
//           EventSystem with InputSystemUIInputModule in scene

using UnityEngine;
using UnityEngine.EventSystems;

public class ResourceNode : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private double goldPerClick = 1;
    [SerializeField] private AnimationCurve bounceCurve = AnimationCurve.EaseInOut(0, 1, 1, 1);

    private Coroutine _bounceCoroutine;
    private Vector3 _baseScale;

    private void Start()
    {
        _baseScale = transform.localScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Convert screen position to world position for floating number spawn
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(eventData.position);
        worldPos.z = 0;

        GameManager.Instance.AddGold(goldPerClick, worldPos);

        // Trigger bounce
        if (_bounceCoroutine != null)
            StopCoroutine(_bounceCoroutine);
        _bounceCoroutine = StartCoroutine(BounceRoutine());
    }

    private System.Collections.IEnumerator BounceRoutine()
    {
        float elapsed = 0f;
        float duration = 0.15f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = bounceCurve.Evaluate(t);
            transform.localScale = _baseScale * scale;
            yield return null;
        }
        transform.localScale = _baseScale;
    }
}
```

### Number Formatting Utility
```csharp
// NumberFormatter.cs
// Source: InnoGames blog pattern + idle game community standard

using System.Text;

public static class NumberFormatter
{
    private static readonly string[] Suffixes =
    {
        "", "K", "M", "B", "T"
    };

    private static readonly StringBuilder sb = new StringBuilder(16);

    public static string Format(double value)
    {
        if (value < 0) return "-" + Format(-value);
        if (value < 1000) return ((long)value).ToString();

        int magnitude = 0;
        double display = value;
        while (display >= 1000 && magnitude < int.MaxValue)
        {
            display /= 1000;
            magnitude++;
        }

        sb.Clear();
        if (magnitude < Suffixes.Length)
        {
            sb.AppendFormat("{0:0.##}", display);
            sb.Append(Suffixes[magnitude]);
        }
        else
        {
            // Beyond T: AA, AB, AC, ..., AZ, BA, BB, ...
            int index = magnitude - Suffixes.Length;
            char first = (char)('A' + (index / 26));
            char second = (char)('A' + (index % 26));
            sb.AppendFormat("{0:0.##}", display);
            sb.Append(first);
            sb.Append(second);
        }
        return sb.ToString();
    }
}
```

### Floating Number with Pool Return
```csharp
// FloatingNumber.cs
// Source: Unity ObjectPool pattern + standard floating text approach

using UnityEngine;
using UnityEngine.Pool;
using TMPro;

public class FloatingNumber : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float driftSpeed = 80f;      // pixels per second
    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private float randomSpread = 40f;     // pixels

    private IObjectPool<FloatingNumber> _pool;
    private float _elapsed;

    public void Initialize(double amount, Vector3 screenPos, IObjectPool<FloatingNumber> pool)
    {
        _pool = pool;
        _elapsed = 0f;

        text.text = "+" + NumberFormatter.Format(amount);
        canvasGroup.alpha = 1f;

        // Random offset to prevent stacking
        Vector3 offset = new Vector3(
            Random.Range(-randomSpread, randomSpread),
            Random.Range(-10f, 20f),
            0
        );
        transform.position = screenPos + offset;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;

        // Drift upward
        transform.position += Vector3.up * (driftSpeed * Time.deltaTime);

        // Fade out
        float t = _elapsed / fadeDuration;
        canvasGroup.alpha = 1f - t;

        if (t >= 1f)
        {
            _pool.Release(this);
        }
    }
}
```

### HUD Controller
```csharp
// HUDController.cs
using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI goldPerSecText;

    private void OnEnable()
    {
        GameEvents.OnGoldChanged += UpdateGoldDisplay;
    }

    private void OnDisable()
    {
        GameEvents.OnGoldChanged -= UpdateGoldDisplay;
    }

    private void UpdateGoldDisplay(double gold)
    {
        goldText.text = NumberFormatter.Format(gold);
    }

    // Gold/sec can update on a slower tick since it won't change in Phase 1
    // (goldPerSecond is 0 until generators are added in Phase 2)
    private void Update()
    {
        goldPerSecText.text = NumberFormatter.Format(GameManager.Instance.GoldPerSecond) + "/s";
    }
}
```

## State of the Art

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| Separate TextMeshPro package | TMP merged into com.unity.ugui 2.0 | Unity 2023.2+ | No need to install TMP separately; `using TMPro;` still works |
| StandaloneInputModule | InputSystemUIInputModule | Unity Input System 1.0+ | Must use InputSystemUIInputModule on EventSystem when Input System package is installed |
| OnMouseDown for clicks | IPointerClickHandler via EventSystem | Long-standing best practice | OnMouseDown doesn't work with touch; EventSystem is cross-platform |
| Instantiate/Destroy pattern | UnityEngine.Pool.ObjectPool | Unity 2021+ | Built-in pooling eliminates need for custom pool implementations |
| Legacy Text (UnityEngine.UI.Text) | TextMeshProUGUI | Unity 2018+ (standard) | Superior rendering, rich text, SDF fonts; legacy Text is effectively deprecated |

**Deprecated/outdated:**
- `OnMouseDown()` / `OnMouseUp()`: Does not handle touch input; use IPointerClickHandler instead
- `UnityEngine.UI.Text`: Inferior rendering quality; always use TextMeshProUGUI
- `StandaloneInputModule`: Replaced by `InputSystemUIInputModule` when using Input System package
- Separate `com.unity.textmeshpro` package: Deprecated in 2023.2; merged into `com.unity.ugui`

## Open Questions

1. **AnimationCurve default keyframes for bounce**
   - What we know: AnimationCurve.EaseInOut creates a basic ease but not a bounce overshoot
   - What's unclear: The exact keyframe values for a satisfying "squish down, overshoot up, settle" feel
   - Recommendation: Define curve programmatically in code with keyframes at (0, 1), (0.3, 0.85), (0.7, 1.08), (1, 1) as a starting point. User can tweak in Inspector. Mark as Claude's discretion per CONTEXT.md.

2. **Screen Space Overlay vs World Space Canvas for floating numbers**
   - What we know: Overlay always renders on top (good for popups). World space allows numbers to appear "in the game world."
   - What's unclear: Whether the user's art style preference favors one over the other.
   - Recommendation: Use Screen Space - Overlay Canvas for floating numbers. It guarantees visibility, is simpler to set up, and matches Cookie Clicker's style where popups float above everything. Convert world click position to screen position for spawning.

3. **Gold data type: double vs long**
   - What we know: Phase 1 click-only gold will stay small. `long` avoids precision issues. `double` is needed once generators produce fractional gold/sec.
   - What's unclear: Whether to start with `double` now or refactor later.
   - Recommendation: Use `double` from the start. Phase 2 generators will produce fractional rates, so starting with `double` avoids a refactor. Apply `Math.Floor()` on display to avoid showing decimal artifacts from clicking.

## Sources

### Primary (HIGH confidence)
- Unity 6000.2 Scripting API: ObjectPool<T> - https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Pool.ObjectPool_1.html
- uGUI 2.0.0 Supported Events - https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/SupportedEvents.html
- uGUI 2.0.0 TextMeshProUGUI API - https://docs.unity3d.com/Packages/com.unity.ugui@2.0/api/TMPro.TextMeshProUGUI.html
- Project manifest.json - verified package versions directly from project files
- Project ProjectVersion.txt - Unity 6000.3.9f1 confirmed

### Secondary (MEDIUM confidence)
- InnoGames blog: Dealing with huge numbers in idle games - https://blog.innogames.com/dealing-with-huge-numbers-in-idle-games/ (verified notation pattern matches community standard)
- Unity Learn: Object Pooling course for Unity 6 - https://learn.unity.com/course/design-patterns-unity-6/tutorial/use-object-pooling-to-boost-performance-of-c-scripts-in-unity
- Unity official: ScriptableObjects as event channels - https://unity.com/how-to/scriptableobjects-event-channels-game-code (verified static events are simpler alternative)
- Omitram: DOTween vs LeanTween vs PrimeTween guide (2026) - https://omitram.com/unity-tweening-guide-dotween-leantween-primetween/ (confirmed coroutine approach is simplest for single animation)

### Tertiary (LOW confidence)
- AnimationCurve bounce keyframe values (0, 1), (0.3, 0.85), (0.7, 1.08), (1, 1) -- proposed values based on common bounce patterns, needs play-testing to confirm feel

## Metadata

**Confidence breakdown:**
- Standard stack: HIGH - all packages verified directly in project manifest.json; API signatures verified against Unity 6 docs
- Architecture: HIGH - patterns (singleton, event bus, object pool, coroutine animation) are well-established Unity standards with official documentation
- Pitfalls: HIGH - Physics2DRaycaster requirement, EventSystem InputModule, TMP resource import are well-documented requirements; GC concerns from string allocation are standard Unity performance knowledge
- Code examples: MEDIUM - patterns are standard but exact implementation details (curve values, timing, spread amounts) need play-testing

**Research date:** 2026-03-01
**Valid until:** 2026-04-01 (stable Unity 6 APIs, unlikely to change)
