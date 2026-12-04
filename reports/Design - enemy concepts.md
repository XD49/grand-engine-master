# Design: enemy concepts (for you to pick one)

> **STALE (2026-12-03):** the "not like Factorio's biters (nests you clear out)" line below is out of date. Nests are Locked now: the nest 1–5 setup (`reports/explore/Systems - Nest raids 1-5.md`), plus Grow for nests 6–11 (director pick, 2026-12-03). See `reports/Systems - Tier 3 and Grow Coder spec.md` §2.

Date: 2026-11-30, night. This doc is design only: nothing here is coded. You pick one in the morning, and I build that one next (v8 graybox).

**What all three must do:**
- Use something only our game has: slag, heat and light, the engine's own history.
- Not play like Factorio's biters (nests you clear out, pollution clouds, turret walls).
- Be fought mainly **through the burn** ("master of the engine"), with the hands as a backup early on ("hand first, automation later").
- Give honest tells: you always see a threat coming, and why it came.

---

## 1. Slagborn: your own waste gets up and walks

**What it is.** Every meltdown, over-rev and redline leaves **slag**: glowing puddles around the engine. Slag that sits too long cools into a **slagborn**, a slow lump of half-melted metal. It crawls back to the engine to climb in and re-melt. On the way it sits on belts and drills and jams them.

**What makes it ours.** The enemy is made by *how you play the engine*. Clean, careful burns make almost none. Greedy red-zone pushes make a lot. Risk now has a second, visible cost beyond the meltdown roll.

**Tells.** Slag puddles glow and slowly dim. A puddle about to wake pulses and shows a timer ring. You can see every puddle on the ground at any time.

**How you deal with it.**
- Hands: walk over a fresh puddle and **scoop it** (E) before it wakes. It goes in your carry as slag.
- Burn: **shipping sends a shockwave**. Its size grows with the multiplier and the fire tier, and it shatters slagborn into slag again.
- Use for slag: feed it back into the engine as poor fuel, or (later) research a slag-to-gear recipe. Waste becomes a resource, which is very factory.

**Pillar fit.** Strong. Your skill at the burn decides how many enemies exist. It makes the red zone feel even more like a real gamble.

**Scope.** Smallest of the three. It needs:
- puddles (decals plus a timer)
- one walking enemy with simple pathing to the engine
- a "jammed" flag on buildings
- the ship shockwave

There are no waves to schedule and no spawn points to place.

**Risk.** If tuned hard, players stop pushing into the red, which is the opposite of what we want. Fix: the slag you scoop pays embers, so the red zone stays worth it.

---

## 2. Cinder moths: the light draws them in

**What it is.** The engine's power field is the only light on a dark, dead land. At night-like "dim" phases, swarms of **cinder moths** fly in from the dark toward the brightest light. Brightness comes from power level and fire tier. They land on powered machines and **drink the power**: the machine slows, and the field shrinks a little while they sit there.

**What makes it ours.** It uses the power field (already in the game) and the fire tiers. A BLAZING engine is a beacon: more bars, but more moths. It's a trade you choose every burn.

**Tells.**
- A brightness meter on the ENGINE panel.
- A "dim" phase is announced 30 s ahead ("The land goes dark").
- Swarms show as moving sparks at the field edge before they arrive.

**How you deal with it.**
- Burn: every **perfect shift** sends a flare pulse that burns the moths nearest the engine. On fire = 2 pulses.
- Hands: the engineer can swat a swarm off a machine (hold E), which is slow but works early.
- Factory: **lamps** placed at the field edge pull swarms away from the core (a decoy, not a turret). This needs power, so it's a build puzzle.

**Pillar fit.** Good. The skill moment (perfect shift) is the attack moment. The lamps give factory players something to build that isn't a gun wall.

**Scope.** Medium. It needs:
- a day/dim cycle
- flocking swarms (cheap boids, no pathing)
- a power-drain effect
- flare pulses
- a lamp building

It also needs the most art and VFX to read well.

**Risk.** Swarms on every machine could become noise. The moths must never touch the burn itself; a burn already takes all your attention.

---

## 3. Echoes: the engine remembers its old masters

**What it is.** The engine belonged to a dead civilisation. When it reaches a new **stage**, it remembers, and **echoes** appear: shimmering copies of the old workers who walk the paths they used to walk. An echo walks toward a part of *your* factory and tries to **rebuild it their way**. It rotates belts, swaps inserter filters, and turns machines off. It's not damage; it's sabotage by ghosts who think it's still their engine.

**What makes it ours.** It's tied to the story (the dead civilisation, the relics, the engine waking stage by stage). The "enemy" changes your factory's logic rather than its HP, which is a factory-game twist that nothing else in the genre does.

**Tells.**
- Each stage wake shows "the engine remembers..." and marks where echoes will walk, as faint footprints, 20 s before they appear.
- Every change an echo makes leaves a glowing mark until you fix it.

**How you deal with it.**
- Burn: an echo standing in the **power field during a ship** is "laid to rest" by the surge, and leaves an **ember**.
- Hands: walk into an echo to dispel it; that's the early-game answer.
- Factory: a later research ("Ward lines") makes parts of your factory "yours" so echoes skip them.

**Pillar fit.** OK to good. It's clever, but the burn is less central than in 1 and 2. It's mostly a factory puzzle.

**Scope.** Medium. It needs:
- ghost actors that walk set paths
- a list of "edit" actions on buildings, plus marks
- one research node

There's no combat or HP, which keeps it cheaper.

**Risk.** Sabotage can feel unfair ("I didn't do that!"). The marks and footprints must be very clear, and it should never break more than a couple of things per stage.

---

## Side by side

| | Slagborn | Cinder moths | Echoes |
|---|---|---|---|
| Comes from | your risky burns | how bright your engine is | each stage wake |
| Hurts | jams belts and drills | drains power, shrinks the field | rewires your factory |
| Main answer | ship shockwave | perfect-shift flares | ship surge in the field |
| Burn is central | yes, a lot | yes | some |
| Build cost | small | medium (and VFX) | medium |
| Fits the story | good | good | best |

**My suggestion:** start with **Slagborn**. It's the cheapest, it puts the most weight on the burn, and it makes the red zone matter twice. The moths and echoes can come later as stage-specific threats, for example echoes from stage 4 onward.

**Decision waiting for you:** which one, or a mix (e.g. slag puddles plus the ship shockwave only, with no walking enemies yet).
