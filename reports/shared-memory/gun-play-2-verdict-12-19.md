---
name: gun-play-2-verdict-12-19
description: 12-19 director played GUN-PLAY 2: likes it; mod-sequence idea (NOT decided), axe always swings, rushers too fast, ammo box as a prepared auto-refill block, brainstorm new gun mechanics
metadata:
  type: project
---

Director played GUN-PLAY 2 (laptop, c885ae32) on 2026-12-19: "I play it and I like it... so far so good, still very nice."

- **Loved:** burst + bounce + spread chaining ("the broken thing that I want").
- **IDEA, NOT decided, discuss later, do not build:** mods as a SEQUENCE (slot 1 to 6 = order of behaviour: hit, then bounce, then burst, "after the burst then what"), as our difference from Path of Exile. He is not sure it is better; must be tried.
- Fact (Lead read LoopGun.cs): today slot order does NOT matter; mods are counted, fixed order spread at firing > pierce along the line > hit > burst at every landing > bounce; each bounce landing bursts again, which is the chain he saw.
- **Axe:** must ALWAYS swing on click/hold, target or not (he wants to time the swing so the enemy runs into it). Axe still weak: short reach, animation. No reload on the axe feels good.
- **Rushers too fast:** cannot escape, cannot kill; with strong mods it flips to too easy. Balance needs much work (his to tune; give handles).
- **Ammo pile on the ground: liked.** Auto reload by standing near = strategic placement. Make it a BLOCK the player prepares before a fight (must stock it, must be able to run back). Carry more magazines than now. This is his answer to the ammo question (ammo ON, with the box).
- Wants a brainstorm: many gun varieties, gun mechanics not seen in other games.

**How to apply:** ammo box = a grid block ([[build-grid-block-idea]]); mods see [[weapon-slots-direction]]; do not raise the sequence idea as decided.

**Research done 12-19 (director asked for a preliminary baseline):** reports/research/poe-support-gems-study.md (226 PoE1 supports, numbers, order rules, baseline suggestions) and reports/research/poe-balance-method-study.md (why GGG churns; lesson for us: copy the discovery, not the churn; no wipe = nerfs feel like theft). Director said "not yet" to a kills-per-second measuring table from Coder 2. Baseline numbers presented to him, NOT approved, NOT ordered.

**GUN-PLAY 3 played 12-19 (3eb61915):** "better, but a lot of tuning later." The gun + mods are a PROOF OF CONCEPT for him: not started for real, plan the real build carefully, later. Open question he raised: always-swinging axe no longer cuts wood; one combined axe (tool + weapon) or a separate melee weapon? Lead's position: one swing, resolved by what is in the arc (enemy first, else wood); dedicated melee frames later can fight better. Not decided.

**Loops study 12-19 (reports/research/poe-loops-and-builds-study.md):** director was RIGHT: "burst never triggers burst" is NOT a PoE rule (PoE1 wiki: explosions may cause further explosions; triggered skills may trigger others). Real limits: one trigger per skill, cooldowns, on-kill not on-hit, needs a state, damage from victim's life, small radius, single-item "cannot" lines. PoE2 is stricter (closed the two-herald loop in 0.2.0). Three kinds: chain through NEW enemies (allowed, loved), self loop with no enemy, same-target repeat (always removed). Study's advice: keep burst on every bounce; only forbid blast-hit spawning burst; chain builds weak on one big enemy on purpose; first test = on-kill "kill blast" mod. 10 combo ideas in section 10.3. Presented to him, nothing ordered; discussion pending.
