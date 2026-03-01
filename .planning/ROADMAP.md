# Roadmap: Fantasy Idle Clicker

## Overview

Deliver a complete idle/clicker game in three phases: first make clicking work and feel good, then build the idle economy (generators, save/load, side panel UI), then add prestige and offline progress for long-term retention. Each phase produces a playable increment. The user builds scenes and assigns assets; Claude provides all C# scripts and scene structure guidance.

## Phases

**Phase Numbering:**
- Integer phases (1, 2, 3): Planned milestone work
- Decimal phases (2.1, 2.2): Urgent insertions (marked with INSERTED)

Decimal phases appear between their surrounding integers in numeric order.

- [x] **Phase 1: Click Loop** - Clicking a resource node earns gold with visual feedback and formatted numbers
- [ ] **Phase 2: Generators and Persistence** - Purchasable generators produce idle income, side panel UI, save/load system, responsive layout
- [ ] **Phase 3: Prestige and Offline Progress** - Prestige/rebirth system with permanent multipliers, offline earnings on return

## Phase Details

### Phase 1: Click Loop
**Goal**: Player can click a fantasy resource node, see gold accumulate with satisfying feedback, and understand the game's visual structure
**Depends on**: Nothing (first phase)
**Requirements**: CLICK-01, CLICK-02, CLICK-03, CLICK-04, UI-04
**Success Criteria** (what must be TRUE):
  1. Player clicks the resource node and gold total increases
  2. Gold total and gold/sec display update in real time on the HUD
  3. Each click produces a floating number popup with visual feedback (scale animation, particle burst)
  4. Gold displays in formatted notation (K, M, B, T, AA...) once values grow large enough
  5. Scene structure guidance document exists so the user can build the scene with correct hierarchy, object names, and component assignments
**Plans:** 2 plans

Plans:
- [x] 01-01-PLAN.md — Core systems (GameEvents, GameManager, NumberFormatter), click target with bounce, HUD controller
- [x] 01-02-PLAN.md — Floating number popup system (object-pooled), scene structure guidance document, human verification

### Phase 2: Generators and Persistence
**Goal**: Player can buy generators that produce gold automatically, see them in a side panel, save/load game state, and play on both desktop and mobile
**Depends on**: Phase 1
**Requirements**: GEN-01, GEN-02, GEN-03, GEN-04, SAVE-01, SAVE-02, SAVE-03, SAVE-04, UI-01, UI-02, UI-03
**Success Criteria** (what must be TRUE):
  1. Player can purchase fantasy-themed generators from the side panel and gold/sec increases accordingly
  2. Generator costs scale exponentially (1.15x) with each purchase and the panel shows name, cost, owned count, and production rate
  3. Unaffordable generators are visually grayed out in the side panel
  4. Game auto-saves every 30-60 seconds and player can manually save/load without losing any state (gold, generators, timestamps)
  5. UI works correctly on both desktop (mouse) and mobile (touch) with responsive layout
**Plans**: TBD

Plans:
- [x] 02-01-PLAN.md -- Generator backend: GeneratorData SO, GeneratorManager, SpendGold, passive income tick
- [x] 02-02-PLAN.md -- Save/load system: SaveData, SaveManager (atomic writes, auto-save), SaveIndicator, SettingsMenu
- [ ] 02-03-PLAN.md -- TBD

### Phase 3: Prestige and Offline Progress
**Goal**: Player can prestige for permanent multipliers and receive offline earnings when returning to the game
**Depends on**: Phase 2
**Requirements**: PRES-01, PRES-02, PRES-03, OFFL-01, OFFL-02, OFFL-03
**Success Criteria** (what must be TRUE):
  1. Player can prestige to reset gold and generators in exchange for prestige crystals that permanently multiply all gold income
  2. Player can preview how many prestige crystals they would earn before committing to prestige
  3. After being away, the game calculates idle earnings based on time elapsed (capped at 24 hours) and shows a "Welcome Back" popup with the amount earned
**Plans**: TBD

Plans:
- [ ] 03-01: TBD
- [ ] 03-02: TBD

## Progress

**Execution Order:**
Phases execute in numeric order: 1 -> 2 -> 3

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Click Loop | 2/2 | Complete | 2026-03-01 |
| 2. Generators and Persistence | 2/3 | In progress | - |
| 3. Prestige and Offline Progress | 0/0 | Not started | - |
