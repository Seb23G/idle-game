# Feature Research

**Domain:** 2D Idle/Clicker Game (Fantasy Theme, Unity)
**Researched:** 2026-03-01
**Confidence:** HIGH

## Feature Landscape

### Table Stakes (Users Expect These)

Features users assume exist. Missing these = product feels incomplete. These are non-negotiable for any idle/clicker game that wants to be taken seriously.

| Feature | Why Expected | Complexity | Notes |
|---------|--------------|------------|-------|
| Click-to-earn core loop | The defining mechanic of the genre. Players click a resource node and see a number go up immediately. Without this, it is not a clicker game. | LOW | Must feel responsive: visual feedback on click (number popup, animation). Cookie Clicker's big cookie is the archetype. Fantasy equivalent: clicking a mine/crystal/tree. |
| Currency display with live counter | Players need to see their gold count update in real time, both from clicks and from passive income. A visible "per second" rate is essential. | LOW | Show both total gold and gold/sec. Use large, readable font. This is the primary feedback mechanism that drives the entire dopamine loop. |
| Purchasable generators (helpers/buildings) | Automated income sources that produce gold per second without clicking. Cookie Clicker has cursors, grandmas, farms, etc. This is what transitions the game from "clicker" to "idle." | MEDIUM | Need 8-12 generator types for v1. Each should have escalating cost (exponential) and escalating output. Fantasy theme: miners, wizards, dragon hatcheries, enchanted forges, crystal gardens. |
| Upgrade system (multipliers) | Upgrades that boost click power or generator output. Without these, progression stalls and the game feels flat. Every successful idle game has layered upgrades. | MEDIUM | Two categories: click power multipliers and generator efficiency multipliers. Unlocked at milestones (e.g., "own 10 miners" unlocks a miner upgrade). |
| Prestige/rebirth system | The long-term progression hook. Without prestige, the game hits a ceiling and players leave. This is the single most important retention mechanic in idle games. | HIGH | Reset gold and generators for permanent multiplier currency (e.g., "prestige crystals"). Each rebirth makes the next run faster. Cookie Clicker calls these "heavenly chips." |
| Save/load system | Players invest hours/days. Losing progress is unforgivable. Auto-save is mandatory, not optional. | MEDIUM | JSON serialization per PROJECT.md constraints. Auto-save every 30-60 seconds. Manual save button. Must capture all game state: gold, generators owned, upgrades purchased, prestige currency, timestamps. |
| Offline progress calculation | The "idle" in idle game. When players return after being away, they expect to see accumulated resources. Without this, the game punishes players for having a life. | MEDIUM | Calculate elapsed time since last save. Apply gold/sec rate for that duration. Show a "Welcome Back" popup with earnings summary. Cap at 24 hours to encourage regular returns. Consider a reduced rate (e.g., 50-75% of online rate) for balance. |
| Big number formatting | Idle games reach millions, billions, trillions and beyond within hours. Raw numbers become unreadable. Every idle game solves this. | LOW | Use letter notation: K, M, B, T, then AA, AB, AC... This is the community standard. Scientific notation as an option for power users. Numbers below 1,000 show as-is. |
| Cost scaling (exponential) | Generator costs must increase exponentially with each purchase. Linear scaling breaks the economy within minutes. This is the mathematical backbone of the genre. | LOW | Standard formula: cost = baseCost * multiplier^owned. Multiplier of 1.15 is the Cookie Clicker standard and feels right. Too low = too easy, too high = too punishing. |
| Responsive click feedback | Every click must produce visible, satisfying feedback. Floating number popups, particle effects, screen shake (subtle). Without this, clicking feels dead. | LOW | Float "+X gold" text upward from click point. Small particle burst. Scale effect on the resource node. This is what makes the first 5 minutes addictive. |
| Side panel / upgrade shop UI | A persistent panel (typically right side) showing available purchases, their costs, and effects. The Cookie Clicker layout is the proven standard. | MEDIUM | Scrollable list of generators and upgrades. Show name, cost, owned count, production rate. Gray out unaffordable items. Highlight newly affordable items. Must work on both desktop and mobile. |

### Differentiators (Competitive Advantage)

Features that set the product apart. Not required at launch, but create memorable experiences and improve retention.

| Feature | Value Proposition | Complexity | Notes |
|---------|-------------------|------------|-------|
| Golden cookie / random event system | Periodic random events that reward attentive players with temporary boosts (production frenzy, click frenzy, lucky drops). Cookie Clicker's golden cookies are the genre's most copied mechanic because they work: they add variable-ratio reinforcement that keeps players watching the screen. | MEDIUM | Spawn a clickable bonus object at random intervals (30-120 sec). Effects: 7x production for 77 sec, or a lump sum of current bank. Adds active engagement to an otherwise passive game. Fantasy theme: glowing treasure chests, wandering merchants, dragon visits. |
| Achievement / milestone system | Gives players concrete goals beyond "number go up." Achievements create collection drive and provide a sense of accomplishment. Deferred in PROJECT.md scope, but a strong v1.x candidate. | MEDIUM | Track milestones: total gold earned, generators owned, clicks made, prestige count. Display in a dedicated panel. Some achievements grant small permanent bonuses. |
| Statistics / stats page | A page showing lifetime stats: total gold earned, total clicks, time played, generators purchased, prestige count. Players love seeing how far they have come. Low cost, high perceived value. | LOW | Simple data tracking and display. Accumulate counters during gameplay. Display in a dedicated UI panel. Minimal implementation effort for meaningful player satisfaction. |
| Visual progression (theme evolution) | The game world visually changes as the player progresses: a basic mine becomes a sprawling underground kingdom, a single crystal becomes a crystal forest. This makes progression tangible beyond numbers. | HIGH | Requires art assets at multiple tiers. Swap background/sprites at milestones. High impact but depends on user handling asset creation per PROJECT.md constraints. |
| Multiple prestige currencies / layers | Beyond a single prestige reset, add a second layer (and eventually third). Realm Grinder has abdicating, reincarnating, and ascending. Each layer adds exponential depth. | HIGH | v2+ feature. Requires the base prestige system to be solid first. Adds weeks of additional gameplay. Risk: if base economy is not balanced, layered prestige amplifies problems. |
| Prestige upgrade tree | Instead of a flat multiplier, prestige currency buys specific upgrades from a tree/shop. Cookie Clicker's heavenly upgrades are the gold standard: each prestige run lets you pick new permanent bonuses. | HIGH | Requires designing 15-30 prestige upgrades with meaningful choices. Dramatically increases replayability. Should be the primary v1.x feature after core loop validation. |
| Tooltips and information density | Hovering/tapping on any element shows detailed breakdowns: where production comes from, what multipliers apply, cost to next milestone. Informed players make better decisions and feel more engaged. | LOW | Tooltip system that reads from game data. Shows per-generator breakdown, multiplier sources, time-to-afford estimates. Low implementation cost, high quality-of-life impact. |
| Bulk buy options (x1, x10, x25, xMax) | Let players buy multiple generators at once instead of clicking 100 times. Quality of life feature that prevents RSI and frustration in mid-to-late game. | LOW | Toggle between buy amounts. Calculate total cost for N units with geometric series formula. Cookie Clicker added this and it was universally praised. |
| Notification on milestone / welcome back | Inform players when they reach milestones or when offline earnings are ready to collect. The "welcome back" screen showing accumulated riches is one of the most satisfying moments in idle gaming. | LOW | On game load: calculate offline earnings, show modal with summary. During play: toast notifications for achievements and unlocks. |

### Anti-Features (Commonly Requested, Often Problematic)

Features that seem good but create problems. Deliberately NOT building these avoids scope creep and design pitfalls.

| Feature | Why Requested | Why Problematic | Alternative |
|---------|---------------|-----------------|-------------|
| Real-money microtransactions / pay-to-win | Industry standard monetization for mobile idle games. Tempting revenue source. | Destroys trust and fun in a solo hobby project. Requires server-side validation, store integration, economy rebalancing around IAP. The PROJECT.md scope is a game, not a business. Overt monetization is the number one reason players abandon idle games. | Keep the game free and complete. If monetization is desired later, use optional cosmetics or a one-time "supporter pack" -- never pay-to-skip-time. |
| Multiplayer / leaderboards | Players might want to compare progress. Social features drive engagement in some genres. | Already out of scope per PROJECT.md, and for good reason. Requires server infrastructure, anti-cheat, account systems. Idle games are fundamentally single-player experiences. Adding multiplayer changes the entire design from "relaxing progression" to "competitive grind." | Add a local stats export or screenshot-share feature if social is desired. No server infrastructure needed. |
| Complex narrative / branching storyline | Story-driven idle games exist (e.g., A Dark Room, Candy Box). Fantasy theme suggests rich lore. | Narrative requires writing, pacing, and integration with game mechanics. It is a completely separate skill set and doubles the content burden. Poor narrative is worse than no narrative -- it clutters the UI and slows progression. | Use flavor text on upgrades and generators to hint at world-building. Short, punchy descriptions ("The dragon hatchery warms the mountain, melting ancient ice..."). Lore through item descriptions, not cutscenes. |
| Too many currencies | Multiple currencies add perceived depth. Many mobile idle games have 3-5 currencies. | Multiple currencies confuse players, create balancing nightmares, and fragment the upgrade path. The PROJECT.md scope is clear: gold is the primary currency, prestige crystals are the secondary. Two currencies is the right number for v1. | Gold (primary, earned by clicking/generators) and Prestige Crystals (secondary, earned by prestiging). That is it. A third currency is a v2+ consideration only after the two-currency economy is proven balanced. |
| Aggressive push notifications | Standard mobile retention tactic. "Your miners found a treasure!" | Annoying. The number one complaint about mobile idle games is notification spam. Players uninstall games that nag them. | Minimal, opt-in notifications only. One "welcome back" screen on return is sufficient. Let the game be respectful of player attention. |
| Auto-clicker / turbo click built-in | Players want to click faster. Some request built-in auto-click. | Undermines the core clicking mechanic and makes the manual-to-idle transition meaningless. If the game clicks for you from the start, there is no progression arc. | The transition from manual clicking to automated generators IS the progression. Auto-click can be an expensive late-game upgrade (a "cursor" generator), not a free feature. |
| Cloud saves | Syncing saves across devices seems user-friendly. | Requires server infrastructure, authentication, conflict resolution for simultaneous sessions. Massive scope increase for minimal v1 value. Already ruled out in PROJECT.md. | JSON local save is sufficient. Provide clear save file location so players can manually back up or transfer. |
| Real-time simulation while app is closed | Some players expect the game to literally run in the background with full fidelity. | Impossible on mobile (OS kills background processes) and unnecessary. Full simulation means running every game tick offline, which is computationally expensive for complex systems. | Offline progress calculation on return: snapshot state at close, calculate elapsed time on open, apply simplified earnings formula. This is what every successful idle game does. |
| Multiple zones / biomes at launch | Variety is appealing. Different areas with different resources. | Multiplies content, art, and balancing work by the number of zones. Already deferred in PROJECT.md. Each zone needs its own economy, generators, and upgrades. | Single zone for v1 (the fantasy mine/crystal cave). Make it deep, not wide. Add zones in v2 as a prestige-tier unlock if the game warrants expansion. |

## Feature Dependencies

```
[Click-to-Earn Core Loop]
    |-- requires --> [Currency Display with Live Counter]
    |-- requires --> [Responsive Click Feedback]
    |-- requires --> [Big Number Formatting]

[Purchasable Generators]
    |-- requires --> [Click-to-Earn Core Loop] (need currency to buy)
    |-- requires --> [Cost Scaling (Exponential)]
    |-- requires --> [Side Panel / Upgrade Shop UI]

[Upgrade System (Multipliers)]
    |-- requires --> [Purchasable Generators] (upgrades boost generators)
    |-- requires --> [Side Panel / Upgrade Shop UI]

[Prestige / Rebirth System]
    |-- requires --> [Purchasable Generators] (must have something to reset)
    |-- requires --> [Upgrade System] (prestige multiplies existing systems)
    |-- requires --> [Save/Load System] (must persist prestige currency across resets)

[Offline Progress Calculation]
    |-- requires --> [Save/Load System] (needs timestamps)
    |-- requires --> [Purchasable Generators] (needs gold/sec rate)

[Save/Load System]
    |-- requires --> [Click-to-Earn Core Loop] (must have state to save)

[Golden Cookie / Random Events]
    |-- requires --> [Click-to-Earn Core Loop]
    |-- requires --> [Purchasable Generators] (effects reference production rate)
    |-- enhances --> [Prestige / Rebirth System] (adds active engagement between resets)

[Achievement System]
    |-- requires --> [Statistics Tracking] (achievements triggered by stat thresholds)
    |-- enhances --> [Prestige / Rebirth System] (gives goals between prestige runs)

[Bulk Buy Options]
    |-- requires --> [Purchasable Generators]
    |-- requires --> [Cost Scaling] (geometric series calculation)

[Prestige Upgrade Tree]
    |-- requires --> [Prestige / Rebirth System]

[Multiple Prestige Layers]
    |-- requires --> [Prestige Upgrade Tree] (first layer must be solid)
```

### Dependency Notes

- **Generators require the core click loop:** You cannot buy generators without currency from clicking. The click loop must work first.
- **Prestige requires generators + upgrades:** Prestige resets generators and upgrades. If these do not exist, there is nothing to prestige.
- **Offline progress requires save system:** Offline calculation reads the last-saved timestamp. The save system is a hard prerequisite.
- **Achievements require statistics tracking:** Achievements fire when stats cross thresholds. Stats tracking is a silent dependency.
- **Prestige upgrade tree requires base prestige:** Do not design the tree until the basic prestige loop (reset for flat multiplier) is validated.
- **Golden cookies enhance everything:** Random events multiply existing systems. They do not work until generators and upgrades exist to multiply.

## MVP Definition

### Launch With (v1)

Minimum viable product -- the smallest feature set that creates a complete idle game loop.

- [ ] **Click-to-earn core loop** -- Without this, nothing else matters. This is the entry point.
- [ ] **Currency display with live counter** -- Player must see gold and gold/sec at all times.
- [ ] **Big number formatting** -- Numbers exceed millions within the first play session.
- [ ] **Responsive click feedback** -- Floating numbers, click animations. Makes first impression addictive.
- [ ] **Purchasable generators (8-12 types)** -- The idle income backbone. Each with fantasy theme, escalating cost/output.
- [ ] **Cost scaling (exponential)** -- Mathematical foundation. Without this, economy collapses.
- [ ] **Upgrade system (multipliers)** -- Click power upgrades and generator efficiency upgrades.
- [ ] **Side panel / upgrade shop UI** -- The primary interaction surface after the click target.
- [ ] **Prestige / rebirth system** -- Long-term retention. Simple version: reset for a flat multiplier based on total gold earned.
- [ ] **Save / load system (JSON)** -- Auto-save + manual save. Losing progress kills the game.
- [ ] **Offline progress calculation** -- Welcome-back earnings. Cap at 24 hours.
- [ ] **Bulk buy options (x1, x10, x25, xMax)** -- Quality of life that prevents mid-game tedium.

### Add After Validation (v1.x)

Features to add once the core loop is proven fun and the economy is balanced.

- [ ] **Golden cookie / random event system** -- Add when base game feels too passive. Increases active engagement.
- [ ] **Achievement / milestone system** -- Add when players ask "what should I do next?" Gives goals beyond number growth.
- [ ] **Statistics / stats page** -- Add alongside achievements. Low effort, high perceived value.
- [ ] **Prestige upgrade tree** -- Add when players say "prestige feels same every time." Replaces flat multiplier with meaningful choices.
- [ ] **Tooltips and information density** -- Add when players ask "why is my production this number?" Transparency breeds trust.
- [ ] **Notification on milestones** -- Add toast notifications for unlocks and achievements.
- [ ] **Sound effects (per PROJECT.md, deferred)** -- Click sounds, purchase sounds, prestige fanfare. Audio feedback amplifies satisfaction.

### Future Consideration (v2+)

Features to defer until the core game is validated and the economy is stable.

- [ ] **Multiple prestige layers** -- Only after single prestige is balanced and players are hitting its ceiling.
- [ ] **Visual progression (theme evolution)** -- Requires significant art assets. High impact but high cost.
- [ ] **Multiple zones / biomes** -- Per PROJECT.md, deferred past v1. Add as prestige-tier unlocks.
- [ ] **Mini-games within generators** -- Some idle games let you play mini-games to boost specific generators. High complexity.
- [ ] **Seasonal / timed events** -- Limited-time content that drives return visits. Requires ongoing content creation.
- [ ] **Achievements system (expanded)** -- Beyond milestones: hidden achievements, challenge achievements, meta-achievements.

## Feature Prioritization Matrix

| Feature | User Value | Implementation Cost | Priority |
|---------|------------|---------------------|----------|
| Click-to-earn core loop | HIGH | LOW | P1 |
| Currency display + counter | HIGH | LOW | P1 |
| Big number formatting | HIGH | LOW | P1 |
| Responsive click feedback | HIGH | LOW | P1 |
| Purchasable generators | HIGH | MEDIUM | P1 |
| Cost scaling (exponential) | HIGH | LOW | P1 |
| Upgrade system (multipliers) | HIGH | MEDIUM | P1 |
| Side panel / upgrade shop UI | HIGH | MEDIUM | P1 |
| Save / load system (JSON) | HIGH | MEDIUM | P1 |
| Prestige / rebirth system | HIGH | HIGH | P1 |
| Offline progress calculation | HIGH | MEDIUM | P1 |
| Bulk buy options | MEDIUM | LOW | P1 |
| Golden cookie / random events | HIGH | MEDIUM | P2 |
| Achievement system | MEDIUM | MEDIUM | P2 |
| Statistics / stats page | MEDIUM | LOW | P2 |
| Prestige upgrade tree | HIGH | HIGH | P2 |
| Tooltips / info density | MEDIUM | LOW | P2 |
| Milestone notifications | LOW | LOW | P2 |
| Multiple prestige layers | MEDIUM | HIGH | P3 |
| Visual progression | HIGH | HIGH | P3 |
| Multiple zones / biomes | MEDIUM | HIGH | P3 |

**Priority key:**
- P1: Must have for launch -- the complete idle game loop
- P2: Should have, add after core loop validation
- P3: Nice to have, future consideration after economy is stable

## Competitor Feature Analysis

| Feature | Cookie Clicker | Clicker Heroes | Realm Grinder | Our Approach |
|---------|---------------|----------------|---------------|--------------|
| Core resource | Cookies (click big cookie) | Gold (click monsters) | Gold (click the realm) | Gold (click fantasy resource node) |
| Generators | 20+ buildings (cursor to fractal engine) | 30+ heroes with DPS | 6 building types per faction | 8-12 fantasy generators (miner, wizard, dragon, forge, etc.) |
| Upgrades | Hundreds of tiered upgrades | Hero upgrades + ancients | Faction-specific upgrades + spells | Tiered upgrades unlocked at ownership milestones |
| Prestige | Heavenly chips + upgrade tree | Hero souls + ancients + transcendence | Abdication + reincarnation + ascension | Single prestige layer (v1), upgrade tree (v1.x), second layer (v2) |
| Random events | Golden cookies (production frenzy, click frenzy, lucky) | Clickables (fish, bee, etc.) | Faction-specific spells (semi-random) | Golden treasure / random event objects (v1.x) |
| Offline progress | Yes, with reduced rate | Yes, caps at 8 hours | Yes | Yes, capped at 24 hours, reduced rate |
| Achievements | 500+ achievements (some with bonuses) | Achievements with hero soul rewards | Achievement-based unlocks | Milestone achievements (v1.x) |
| Big numbers | Yes (letter notation + scientific option) | Yes (scientific notation) | Yes (letter notation) | Letter notation default, scientific option |
| Multiple currencies | Cookies + heavenly chips + sugar lumps + wrinkler cookies | Gold + hero souls + ancients + forge cores | Gold + faction coins + multiple prestige currencies | Gold + prestige crystals (two currencies only for v1) |
| Theme | Absurdist baking / cosmic horror | Fantasy RPG / monster slaying | Medieval fantasy / faction management | Fantasy resource gathering / magical expansion |
| Save system | Browser cookies / Steam cloud | Cloud save + local | Cloud + local | JSON local save, auto-save |
| Bulk buy | x1, x10, x100 | Not prominent | x1, x10, x100, xMax | x1, x10, x25, xMax |
| Stats page | Detailed statistics panel | Basic stats | Detailed stats + logs | Statistics page (v1.x) |

### Competitive Positioning

Our game sits closest to Cookie Clicker in structure (resource node clicking, buildings for passive income, prestige loop) but with:
- **Fantasy theming** (mines, crystals, dragons vs. cookies and grandmas)
- **Deliberately simpler scope** (no 500 achievements, no sugar lumps, no minigames at launch)
- **Mobile-first responsive design** (Cookie Clicker was browser-first, mobile was an afterthought)
- **Clean, focused experience** (two currencies, one prestige layer, no monetization pressure)

The goal is not to compete with Cookie Clicker's decade of content. The goal is to nail the core loop -- click, earn, upgrade, prestige, repeat -- with a polished fantasy presentation.

## Sources

- [Cookie Clicker Analysis (Kaleb Nekumanesh, Medium)](https://kalebnek.medium.com/cookie-clicker-analysis-bf3787aa96d7)
- [Taking Games Apart: How to Design a Simple Idle Clicker (Konrad Abe, Medium)](https://allbitsequal.medium.com/taking-games-apart-how-to-design-a-simple-idle-clicker-6ca196ef90d6)
- [The Recipe Behind Cookie Clicker (Game Developer)](https://www.gamedeveloper.com/design/the-recipe-behind-cookie-clicker)
- [The Mechanics Behind Cookie Clicker (DEV Community)](https://dev.to/teple1993/the-mechanics-behind-cookie-clicker-3803)
- [How to Design Idle Games (Machinations.io)](https://machinations.io/articles/idle-games-and-how-to-design-them)
- [Top 7 Idle Game Mechanics (Mobile Free to Play)](https://mobilefreetoplay.com/top-7-idle-game-mechanics/)
- [Lessons of My First Incremental Game (Game Developer)](https://www.gamedeveloper.com/design/lessons-of-my-first-incremental-game)
- [The Math of Idle Games Part III - Prestige (Kongregate Blog)](https://blog.kongregate.com/the-math-of-idle-games-part-iii/)
- [Names of Large Numbers for Idle Games (Game Developer)](https://www.gamedeveloper.com/design/names-of-large-numbers-for-idle-games)
- [Dealing with Huge Numbers in Idle Games (InnoGames Blog)](https://blog.innogames.com/dealing-with-huge-numbers-in-idle-games/)
- [Offline Progression in Clicker Heroes (Clicker Heroes Blog)](https://blog.clickerheroes.com/offline-progression-in-clicker-heroes/)
- [Idle Clicker Game Design and Monetization (Mind Studios)](https://games.themindstudios.com/post/idle-clicker-game-design-and-monetization/)
- [How to Make an Idle Game (Adjust)](https://www.adjust.com/blog/how-to-make-an-idle-game/)
- [Realm Grinder (Almost Idle)](https://almostidle.com/game/realm-grinder)
- [Cookie Clicker (Wikipedia)](https://en.wikipedia.org/wiki/Cookie_Clicker)
- [Incremental Game (Wikipedia)](https://en.wikipedia.org/wiki/Incremental_game)
- [What Are Idle Games? Beginner's Guide (Popcorn Games)](https://popcorngames.io/en/blogs/what-are-idle-games)

---
*Feature research for: Fantasy Idle Clicker (Unity 2D)*
*Researched: 2026-03-01*
