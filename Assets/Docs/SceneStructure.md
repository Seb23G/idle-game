# Scene Structure Guide

Reference for assembling the idle game scene in Unity Editor. This document covers the GameObject hierarchy, critical setup requirements, and component wiring.

## Scene Hierarchy

```
SampleScene
  EventSystem (with InputSystemUIInputModule)
  Main Camera (with Physics2DRaycaster)
  GameManager (empty GameObject, GameManager.cs)
  ResourceNode (sprite GameObject, ResourceNode.cs, BoxCollider2D or CircleCollider2D)
  HUDCanvas (Screen Space - Overlay Canvas)
    GoldPanel (top-left anchored panel)
      GoldText (TextMeshProUGUI, bound to HUDController.goldText)
      GoldPerSecText (TextMeshProUGUI, bound to HUDController.goldPerSecText)
    HUDController.cs (on HUDCanvas or GoldPanel)
  FloatingNumberCanvas (Screen Space - Overlay Canvas, higher sort order than HUDCanvas)
    FloatingNumberPool.cs (on this Canvas GameObject)
  Prefabs/ (project folder, not scene object)
    FloatingNumber.prefab (TextMeshProUGUI + CanvasGroup + FloatingNumber.cs)
```

## Critical Setup Notes

These items MUST be configured correctly or clicks and text will not work.

- **Camera must have Physics2DRaycaster** -- Without this component on the Main Camera, `IPointerClickHandler` never fires on 2D sprites. The ResourceNode will not respond to clicks.
- **ResourceNode must have a Collider2D** -- Attach a `BoxCollider2D` or `CircleCollider2D` sized to match the sprite bounds. Physics2DRaycaster requires a collider to detect pointer hits.
- **EventSystem must use InputSystemUIInputModule** -- The project uses the Input System package. Do NOT use the legacy `StandaloneInputModule`. If your EventSystem has `StandaloneInputModule`, remove it and add `InputSystemUIInputModule` instead.
- **Import TMP Essential Resources first** -- Before creating any TextMeshPro objects: Window > TextMeshPro > Import TMP Essential Resources. Without this, TMP text will not render.
- **FloatingNumber prefab needs both TextMeshProUGUI and CanvasGroup** -- The prefab must have a `TextMeshProUGUI` component for the text display and a `CanvasGroup` component on the same GameObject for alpha fading.

## Component Assignments

Which scripts go on which GameObjects, and which serialized fields need wiring in the Inspector.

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

## Canvas Configuration

- **HUDCanvas**: Screen Space - Overlay, Sort Order 0
- **FloatingNumberCanvas**: Screen Space - Overlay, Sort Order 1 (renders on top of HUD)
- Both canvases should have a **CanvasScaler** set to "Scale With Screen Size" with reference resolution 1920x1080 for consistent sizing across display sizes

## ResourceNode Placement

- Large, centered sprite dominating the left/center of the screen (Cookie Clicker style)
- Assign any fantasy-themed sprite (crystal, mine, anvil, enchanted tree, etc.)
- Ensure the Collider2D bounds match the visible sprite area so clicks register accurately
