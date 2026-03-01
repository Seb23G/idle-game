# Requirements: Fantasy Idle Clicker

**Defined:** 2026-03-01
**Core Value:** The click-earn-upgrade loop must feel satisfying and functional end-to-end — clicking produces gold, gold buys upgrades, upgrades increase income, and the cycle compounds.

## v1 Requirements

Requirements for initial release. Each maps to roadmap phases.

### Click Loop

- [x] **CLICK-01**: User can click a fantasy resource node to earn gold
- [x] **CLICK-02**: User sees gold total and gold/sec updating in real time
- [x] **CLICK-03**: User sees floating number popup and visual feedback on each click
- [x] **CLICK-04**: Large numbers display in formatted notation (K, M, B, T, AA...)

### Generators

- [x] **GEN-01**: User can purchase fantasy-themed generators that produce gold per second
- [x] **GEN-02**: Generator costs scale exponentially with each purchase (1.15x multiplier)
- [x] **GEN-03**: User can view 8-12 generator types with escalating cost and output
- [ ] **GEN-04**: Generator list shows name, cost, owned count, and production rate

### Prestige

- [ ] **PRES-01**: User can prestige to reset gold and generators for prestige crystals
- [ ] **PRES-02**: Prestige crystals provide a permanent multiplier to all gold income
- [ ] **PRES-03**: User can see prestige preview (crystals to earn) before committing

### Persistence

- [x] **SAVE-01**: Game auto-saves to JSON file every 30-60 seconds
- [x] **SAVE-02**: User can manually save and load game state
- [x] **SAVE-03**: Save captures all state: gold, generators, prestige currency, timestamps
- [x] **SAVE-04**: Save system uses atomic writes to prevent corruption

### Offline

- [ ] **OFFL-01**: Game calculates idle earnings based on time away when reopened
- [ ] **OFFL-02**: User sees "Welcome Back" popup showing offline earnings
- [ ] **OFFL-03**: Offline earnings capped at 24 hours

### UI

- [ ] **UI-01**: Side panel displays purchasable generators in a scrollable list
- [ ] **UI-02**: Unaffordable items are visually grayed out
- [ ] **UI-03**: UI works on both desktop (mouse) and mobile (touch)
- [x] **UI-04**: Scene structure guidance provided for user to build scenes

## v2 Requirements

Deferred to future release. Tracked but not in current roadmap.

### Upgrades

- **UPG-01**: User can purchase click power multiplier upgrades
- **UPG-02**: User can purchase generator efficiency multiplier upgrades
- **UPG-03**: Upgrades unlocked at ownership milestones (e.g., own 10 miners)

### Quality of Life

- **QOL-01**: User can bulk buy generators (x1, x10, x25, xMax)
- **QOL-02**: Tooltips show detailed breakdowns on hover/tap
- **QOL-03**: Statistics page showing lifetime stats

### Events

- **EVNT-01**: Random golden events spawn for temporary boosts
- **EVNT-02**: Achievement/milestone tracking system

### Prestige Expansion

- **PEXP-01**: Prestige upgrade tree with specific permanent bonuses
- **PEXP-02**: Multiple prestige layers

## Out of Scope

| Feature | Reason |
|---------|--------|
| Scene creation / asset work | Handled by user manually |
| Multiple zones / biomes | Multiplies content and balancing work; deferred past v1 |
| Sound / music | Deferred past v1 per project constraints |
| Multiplayer / leaderboards | Requires server infrastructure, fundamentally changes design |
| Cloud saves | JSON local file sufficient for v1 |
| Real-money microtransactions | Destroys trust, requires server validation and store integration |
| Complex narrative / branching story | Separate skill set, clutters UI; use flavor text instead |
| Push notifications | Annoying; welcome-back screen is sufficient |
| Real-time background simulation | Impossible on mobile; offline calculation on return is standard |

## Traceability

Which phases cover which requirements. Updated during roadmap creation.

| Requirement | Phase | Status |
|-------------|-------|--------|
| CLICK-01 | Phase 1 | Complete |
| CLICK-02 | Phase 1 | Complete |
| CLICK-03 | Phase 1 | Complete |
| CLICK-04 | Phase 1 | Complete |
| GEN-01 | Phase 2 | Complete |
| GEN-02 | Phase 2 | Complete |
| GEN-03 | Phase 2 | Complete |
| GEN-04 | Phase 2 | Pending |
| PRES-01 | Phase 3 | Pending |
| PRES-02 | Phase 3 | Pending |
| PRES-03 | Phase 3 | Pending |
| SAVE-01 | Phase 2 | Complete |
| SAVE-02 | Phase 2 | Complete |
| SAVE-03 | Phase 2 | Complete |
| SAVE-04 | Phase 2 | Complete |
| OFFL-01 | Phase 3 | Pending |
| OFFL-02 | Phase 3 | Pending |
| OFFL-03 | Phase 3 | Pending |
| UI-01 | Phase 2 | Pending |
| UI-02 | Phase 2 | Pending |
| UI-03 | Phase 2 | Pending |
| UI-04 | Phase 1 | Complete |

**Coverage:**
- v1 requirements: 22 total
- Mapped to phases: 22
- Unmapped: 0

---
*Requirements defined: 2026-03-01*
*Last updated: 2026-03-01 after roadmap creation*
