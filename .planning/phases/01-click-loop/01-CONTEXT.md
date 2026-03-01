# Phase 1: Click Loop - Context

**Gathered:** 2026-03-01
**Status:** Ready for planning

<domain>
## Phase Boundary

Player clicks a fantasy resource node to earn gold, sees gold accumulate with visual feedback and formatted numbers. Scene structure guidance document for user to build the scene. No generators, no upgrades, no save system — just the core click loop feeling good.

</domain>

<decisions>
## Implementation Decisions

### Click Target
- Big centered object, Cookie Clicker style — one large resource node (crystal, mine, anvil) dominating the left/center of the screen
- Scale bounce animation on click — node squishes down then bounces back, no glow or particles
- Must support both mouse click and touch input

### HUD Layout
- Gold total and gold/sec display in top-left corner
- Out of the way, not competing with the click target for attention

### Floating Numbers
- "+X gold" popups spawn at slightly random positions around the click point to avoid overlap
- Numbers drift upward and fade out
- Gold/yellow colored text to match the currency theme
- Must handle rapid clicking without visual clutter (random spread prevents stacking)

### Scene Guidance
- High-level structure document — general hierarchy and key objects, not step-by-step inspector values
- User fills in visual details (sprites, exact positioning) themselves

### Claude's Discretion
- Exact bounce animation timing and easing curve
- Float number drift speed and fade duration
- Number formatting thresholds and notation style (K/M/B breakpoints)
- Gold/sec update frequency
- Font choices and text sizing for HUD

</decisions>

<specifics>
## Specific Ideas

- Cookie Clicker is the primary reference for the click target layout and feel
- Fantasy theme: resource node could be a glowing crystal, enchanted mine, or magical anvil — user will assign the actual sprite

</specifics>

<code_context>
## Existing Code Insights

### Reusable Assets
- Unity Input System already configured (InputSystem_Actions.inputactions) — use for cross-platform click/touch input
- URP 2D Renderer configured — sprites and UI will render through this pipeline

### Established Patterns
- Fresh project — no existing C# scripts or patterns. This phase establishes the foundational patterns (event bus, game manager, number formatting) that all future phases build on.

### Integration Points
- SampleScene.unity is the starting scene — all game objects will live here
- Canvas hierarchy needs to be established in this phase for HUD elements

</code_context>

<deferred>
## Deferred Ideas

None — discussion stayed within phase scope

</deferred>

---

*Phase: 01-click-loop*
*Context gathered: 2026-03-01*
