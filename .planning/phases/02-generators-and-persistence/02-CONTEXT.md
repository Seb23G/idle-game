# Phase 2: Generators and Persistence - Context

**Gathered:** 2026-03-01
**Status:** Ready for planning

<domain>
## Phase Boundary

Player can buy generators that produce gold automatically, see them in a side panel, save/load game state, and play on both desktop and mobile. This phase covers GEN-01 through GEN-04, SAVE-01 through SAVE-04, and UI-01 through UI-03. Prestige, offline progress, and upgrades are separate phases.

</domain>

<decisions>
## Implementation Decisions

### Generator visibility and count
- All 10 generators visible from the start
- Unaffordable generators are grayed out (per UI-02) but still shown — player sees the full progression path
- 10 generator types total (sweet spot for variety vs. balance)

### Side panel placement
- Right side panel on desktop, always visible (not collapsible)
- Resource node stays center-left, generators fill the right panel
- Scrollable list if generators exceed visible area

### Buy interaction
- Tap/click the entire generator row to purchase
- Larger touch target, simpler interaction, standard for idle games

### Save/load controls
- Auto-save runs every 30-60 seconds with a subtle indicator (brief "Saved" flash that fades after ~1 second)
- Manual save/load accessed through a settings/menu screen (gear icon on HUD)
- Confirmation dialog before loading ("Load save? Current progress will be replaced.")
- Single save slot — no slot management

### Responsive layout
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

</decisions>

<specifics>
## Specific Ideas

No specific requirements — open to standard approaches. No reference games specified. Claude has creative freedom on visual design and layout while following the structural decisions above.

</specifics>

<code_context>
## Existing Code Insights

### Reusable Assets
- `GameManager` (singleton): Already has `GoldPerSecond` property and `Gold` with setter that fires events. Generators will set `GoldPerSecond` and deduct `Gold` on purchase.
- `GameEvents` (static event bus): `OnGoldChanged` and `OnGoldEarned` events. Can be extended with generator-related events (e.g., `OnGeneratorPurchased`).
- `NumberFormatter`: Handles K/M/B/T/AA notation. Will be used for generator costs and production rates in the panel.
- `HUDController`: Already reads `GoldPerSecond` and formats it. Will auto-update when generators start producing.
- `FloatingNumberPool`: Object pooling pattern established. Can be referenced for similar pooling needs.

### Established Patterns
- Singleton pattern (`GameManager.Instance`) for global state access
- Static event bus (`GameEvents`) for decoupled communication — UI subscribes to events, not to managers directly
- TextMeshPro for all UI text
- Unity EventSystem + `IPointerClickHandler` for input (works for both mouse and touch)
- Object pooling (`FloatingNumberPool`) for frequently spawned UI elements

### Integration Points
- `GameManager.GoldPerSecond` — generators must update this value as they're purchased
- `GameManager.Gold` — must be deducted on generator purchase, checked for affordability
- `GameEvents` — new events needed for generator purchase, save/load actions
- HUD — may need a gear/settings button added alongside gold display
- Scene hierarchy — new UI Canvas elements for side panel and settings menu

</code_context>

<deferred>
## Deferred Ideas

None — discussion stayed within phase scope.

</deferred>

---

*Phase: 02-generators-and-persistence*
*Context gathered: 2026-03-01*
