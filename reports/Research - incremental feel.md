# Research: the incremental-game feeling, and how Grand Engine gets it

Date: 2026-11-30. Requested by the director: "I think we have to have this kind of feeling in this game."

## What makes incremental games feel good

1. **A number is always going up, where you can see it.** Something grows every second, even while you do something else. The rising number is the reward in its own right.
2. **Costs grow exponentially; your power grows in multiplied jumps.** Each purchase costs base × rate^owned. Income catches up through multipliers (×2, ×3), not small additions. Income keeps falling behind the prices, so there is always a next wall to break. Source: Pecorella's "Math of Idle Games".
3. **The next purchase is always close.** Practitioner rule of thumb: first upgrade within 60 s, first automation within 3 min, first prestige within 10–15 min. Front-load the early game, and never leave a long gap with nothing to buy.
4. **New layers keep unlocking.** New systems keep appearing, and the depth comes from how the layers interact, not from any one being complex (Gnorp Apologue).
5. **You automate what you used to do by hand.** The click you did 100 times becomes a machine. That is the payoff moment of the genre.
6. **Prestige: reset for a permanent bonus.** You give up the run and keep a multiplier or meta-currency, so the next climb is faster. Without it, players hit a wall and quit; with it, they restart willingly. It's the roguelite meta loop under another name.
7. **Show the scale.** Gnorp shows 2,000 units and 20,000 shards on screen on purpose: "excessive" is the point. Numbers alone are weaker than numbers you can see.
8. **Active beats idle for a skill game.** Nodebuster (active dodging plus an upgrade tree, about 4 hours) is praised for its short, tight pacing. The common criticism is upgrades that are just flat stat bumps.

## Where Grand Engine stands (v7.2 bot run + v7.3)

| Feeling | Today |
|---|---|
| Number always going up | **Partly.** v7.3 smelting ticks bars into the quota over time. The numbers are small (quota 300, iron bar = 3). |
| Multiplied jumps | **Weak.** Research is mostly additive: hopper +12, yield 0.3 → 0.4. The burn multiplier is the only big multiplier. |
| Next purchase always close | **No.** The bot went 12 minutes (5.2 → 17.8 min) with no research. |
| New layers | **Good.** Hand → drills → belts → assemblers → engine sides is a real ladder. |
| Hand first, automation later | **Good**, and it's our pillar. |
| Prestige | **None.** Restart wipes everything (`GameState.Reset`). Embers don't carry over. |
| Show the scale | **Weak.** Bars appear as a count in a tray. |

## Pillar check

- **"Master of the engine"** means the skill burn must stay the source of the biggest multiplier. Incremental growth should *amplify* good shifts, not replace them.
- **No idle or offline progress:** it would drift into a game that plays itself. The v7.3 queue is about as idle as it should get: minutes of smelting while you work elsewhere, not hours away.

## Proposals

- **A. The next buy within 90 s, always.** Cheaper early research nodes, plus a small upgrade (engine or tool) to buy with bars in the gaps. This fixes the 12-minute drought.
- **B. Milestone multipliers.** Every N bars of a type smelted in a run (25 / 100 / 250 / 1000) doubles that bar's value, with a big pop and sound. Cheap to build, and it gives multiplied jumps to chase.
- **C. Make the numbers big and visible.** Roll-up counters on the quota and stage, ×10 the value scale (iron bar 30, quota 3,000), and bars visibly spilling out of the engine onto the output side as they smelt. Pure feel, no balance change.
- **D. Prestige: Engine Cores (v8).** When a run ends (the engine goes dark, or you choose to bank after stage N), convert lifetime bars into Cores. Spend them on a permanent tree: start with drills, +1 queue, start warm, +10% bar value. This is the roguelite meta loop and the biggest change.
- **E. Engine level.** Smelted bars fill an engine XP bar, and each level gives a visible jump (a new side lights up, ×1.25 smelting). It's an always-rising bar that sits on our main character.

Recommended: **A + B + C as v7.4** (small, mostly tuning and UI, directly on top of v7.3). **D designed in chat next**, as v8.

## Sources

- [The Math of Idle Games, Part I (Game Developer)](https://gamedeveloper.com/design/the-math-of-idle-games-part-i)
- [The Math of Idle Games, Part III (Game Developer)](https://gamedeveloper.com/design/the-math-of-idle-games-part-iii)
- [Quest for Progress: the math of idle games (Kongregate blog)](https://blog.kongregate.com/quest-for-progress-the-math-of-idle-games)
- [Incremental game (Wikipedia)](https://en.wikipedia.org/wiki/Incremental_game)
- [Numbers getting bigger: what are incremental games and why are they fun (Tuts+)](https://code.tutsplus.com/numbers-getting-bigger-what-are-incremental-games-and-why-are-they-fun--cms-23925a)
- [I built 7 idle games in 30 days (DEV)](https://dev.to/aguier/i-built-7-idle-games-in-30-days-what-i-learned-about-incremental-design-5d3f)
- [Interview: The Gnorp Apologue (Game Developer)](https://gamedeveloper.com/design/interview-the-gnorp-apologue)
- [Nodebuster review (The Mancunion)](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)
- [Nodebuster review (IncrementalDB)](https://www.incrementaldb.com/community/review/5808)
- [10 rules for incremental games (Subpixel, Patreon)](https://www.patreon.com/Subpixel/posts/10-rules-for-160530914)
