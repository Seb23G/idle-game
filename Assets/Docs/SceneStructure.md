# Scene Structure Guide

Reference for assembling the idle game scene in Unity Editor. This document covers the GameObject hierarchy, critical setup requirements, component wiring, and responsive layout guidance. Covers Phase 1 (Click Loop) and Phase 2 (Generators and Persistence).

## Scene Hierarchy

```
SampleScene
  EventSystem (with InputSystemUIInputModule)
  Main Camera (with Physics2DRaycaster)
  GameManager (empty GameObject, GameManager.cs)
  GeneratorManager (empty GameObject, GeneratorManager.cs)
  SaveManager (empty GameObject, SaveManager.cs)
  ResourceNode (sprite GameObject, ResourceNode.cs, BoxCollider2D or CircleCollider2D)
  HUDCanvas (Screen Space - Overlay Canvas, Sort Order 0)
    GoldPanel (top-left anchored panel)
      GoldText (TextMeshProUGUI, bound to HUDController.goldText)
      GoldPerSecText (TextMeshProUGUI, bound to HUDController.goldPerSecText)
    GearButton (Button, top-right, bound to SettingsMenu.gearButton)
    SaveIndicator (bottom-center or bottom-right)
      SavedText (TextMeshProUGUI, bound to SaveIndicator.savedText)
      CanvasGroup (bound to SaveIndicator.canvasGroup)
    HUDController.cs (on HUDCanvas or GoldPanel)
    SettingsMenu.cs (on HUDCanvas)
    SaveIndicator.cs (on SaveIndicator GameObject)
  SettingsPanel (child of HUDCanvas, hidden by default)
    Title text ("Settings")
    SaveButton (Button, bound to SettingsMenu.saveButton)
    LoadButton (Button, bound to SettingsMenu.loadButton)
    CloseButton (Button, bound to SettingsMenu.closeButton)
    ConfirmDialog (child, hidden by default)
      ConfirmText ("Load save? Current progress will be replaced.")
      ConfirmLoadButton (Button, bound to SettingsMenu.confirmLoadButton)
      CancelLoadButton (Button, bound to SettingsMenu.cancelLoadButton)
  GeneratorCanvas (Screen Space - Overlay Canvas, Sort Order 0)
    GeneratorPanel (right-side anchored panel)
      ScrollView (ScrollRect component)
        Viewport (Mask component)
          Content (VerticalLayoutGroup + ContentSizeFitter)
            -- GeneratorRowUI instances spawned here at runtime --
      GeneratorPanel.cs (on GeneratorPanel or ScrollView)
  FloatingNumberCanvas (Screen Space - Overlay Canvas, Sort Order 1)
    FloatingNumberPool.cs (on this Canvas GameObject)
  Prefabs/ (project folder, not scene object)
    FloatingNumber.prefab (TextMeshProUGUI + CanvasGroup + FloatingNumber.cs)
    GeneratorRow.prefab (GeneratorRowUI.cs + child TMP texts + CanvasGroup)
```

## Critical Setup Notes

These items MUST be configured correctly or the game will not function.

### Phase 1 (Click Loop)

- **Camera must have Physics2DRaycaster** -- Without this component on the Main Camera, `IPointerClickHandler` never fires on 2D sprites. The ResourceNode will not respond to clicks.
- **ResourceNode must have a Collider2D** -- Attach a `BoxCollider2D` or `CircleCollider2D` sized to match the sprite bounds. Physics2DRaycaster requires a collider to detect pointer hits.
- **EventSystem must use InputSystemUIInputModule** -- The project uses the Input System package. Do NOT use the legacy `StandaloneInputModule`. If your EventSystem has `StandaloneInputModule`, remove it and add `InputSystemUIInputModule` instead.
- **Import TMP Essential Resources first** -- Before creating any TextMeshPro objects: Window > TextMeshPro > Import TMP Essential Resources. Without this, TMP text will not render.
- **FloatingNumber prefab needs both TextMeshProUGUI and CanvasGroup** -- The prefab must have a `TextMeshProUGUI` component for the text display and a `CanvasGroup` component on the same GameObject for alpha fading.

### Phase 2 (Generators and Persistence)

- **GeneratorManager must be on a DontDestroyOnLoad GameObject** -- Either a standalone GameObject or the same object as GameManager. The Awake() method calls DontDestroyOnLoad automatically.
- **SaveManager must be on a DontDestroyOnLoad GameObject** -- The auto-save coroutine stops if the object is disabled or destroyed. Awake() calls DontDestroyOnLoad automatically.
- **GeneratorManager's `generators` array** -- Either assign ScriptableObject assets in the Inspector (Assets > Create > IdleGame > Generator), or leave the array empty to use the built-in 10 fantasy-themed defaults.
- **ScrollView setup** -- ScrollRect on parent > Viewport with Mask > Content with VerticalLayoutGroup + ContentSizeFitter. Content anchor should be top-stretch, pivot (0.5, 1) for top-aligned growth.
- **GeneratorRow.prefab needs** -- CanvasGroup (root), nameText (TMP), costText (TMP), countText (TMP), productionText (TMP), all wired to GeneratorRowUI serialized fields.

## Component Assignments

Which scripts go on which GameObjects, and which serialized fields need wiring in the Inspector.

### Phase 1 Components

- **GameManager.cs** -> GameManager GameObject
  - No serialized fields to wire

- **ResourceNode.cs** -> ResourceNode GameObject
  - `bounceCurve`: Assign an AnimationCurve in Inspector, or leave empty to use the code default (squish-overshoot-settle)

- **HUDController.cs** -> HUDCanvas or a child GameObject
  - `goldText`: Drag the GoldText TMP object into this slot
  - `goldPerSecText`: Drag the GoldPerSecText TMP object into this slot

- **FloatingNumberPool.cs** -> FloatingNumberCanvas GameObject
  - `prefab`: Drag the FloatingNumber prefab into this slot
  - `parentCanvas`: Drag the FloatingNumberCanvas itself into this slot

- **FloatingNumber.cs** -> FloatingNumber prefab root
  - `text`: Drag the TextMeshProUGUI component (or child with TMP) into this slot
  - `canvasGroup`: Drag the CanvasGroup component into this slot

### Phase 2 Components

- **GeneratorManager.cs** -> GeneratorManager GameObject
  - `generators`: Assign GeneratorData ScriptableObject assets (10 total), or leave empty for defaults

- **SaveManager.cs** -> SaveManager GameObject
  - `saveIndicator`: Drag SaveIndicator component into slot

- **SaveIndicator.cs** -> SaveIndicator GameObject
  - `savedText`: Drag SavedText TMP into slot
  - `canvasGroup`: Drag CanvasGroup into slot

- **SettingsMenu.cs** -> HUDCanvas (or child)
  - `settingsPanel`: Drag SettingsPanel into slot
  - `confirmDialog`: Drag ConfirmDialog into slot
  - `gearButton`: Drag GearButton into slot
  - `closeButton`, `saveButton`, `loadButton`, `confirmLoadButton`, `cancelLoadButton`: Drag respective Buttons

- **GeneratorPanel.cs** -> GeneratorPanel or ScrollView
  - `rowPrefab`: Drag GeneratorRow prefab into slot
  - `contentParent`: Drag Content transform (the one with VerticalLayoutGroup) into slot

## Canvas Configuration

- **HUDCanvas**: Screen Space - Overlay, Sort Order 0
- **GeneratorCanvas**: Screen Space - Overlay, Sort Order 0 (same layer as HUD, different canvas for layout isolation)
- **FloatingNumberCanvas**: Screen Space - Overlay, Sort Order 1 (renders on top of HUD and generators)
- All canvases should have a **CanvasScaler** set to "Scale With Screen Size" with reference resolution 1920x1080, match width/height = 0.5

## Responsive Layout

Responsive behavior is achieved through anchor-based layout, not code. These settings ensure the game adapts to both desktop and mobile resolutions automatically.

- **Canvas scaling**: CanvasScaler "Scale With Screen Size", reference 1920x1080, match width/height = 0.5
- **Generator panel anchors**: left=0.65, right=1, top=1, bottom=0 (right 35% of screen)
- **Resource area anchors**: left=0, right=0.65, top=1, bottom=0 (left 65% of screen)
- **VerticalLayoutGroup spacing**: 4-8px between rows
- **Generator row minimum height**: 60-80px for comfortable touch targets on mobile
- **Layout adapts automatically** to different resolutions via anchors -- no code-based layout switching needed
- **IPointerClickHandler** handles both mouse and touch via the EventSystem (same pattern as ResourceNode)

## GeneratorRow Prefab Structure

```
GeneratorRow (RectTransform, CanvasGroup, GeneratorRowUI.cs)
  NameText (TextMeshProUGUI, left-aligned)
  InfoPanel (horizontal layout)
    CountText (TextMeshProUGUI, e.g. "x5")
    ProductionText (TextMeshProUGUI, e.g. "1.5/s")
  CostText (TextMeshProUGUI, right-aligned, e.g. "1.1K")
```

Wire each TMP child to the corresponding serialized field on GeneratorRowUI. The CanvasGroup on the root enables the affordability gray-out effect (alpha 0.5 when unaffordable).

## ResourceNode Placement

- Large, centered sprite dominating the left/center of the screen (Cookie Clicker style)
- With the generator panel on the right (anchors 0.65-1.0), the resource node should be positioned in the left 65% of the screen
- Assign any fantasy-themed sprite (crystal, mine, anvil, enchanted tree, etc.)
- Ensure the Collider2D bounds match the visible sprite area so clicks register accurately
