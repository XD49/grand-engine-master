# Systems: the tutorial series v1 (the Factorio way, proposal, needs the director's yes)

Systems Designer, 2026-12-01. Card `sys-tutorial`. Pictures: `ArtSource/Board/Loop/tutorial_*.png`.
**The director:**
- On sys-first10, "Revise": the first 10 minutes must also teach someone who has never played. List every mechanic and teach them one by one, in a series.
- On sys-factorio-study, "Yes: plan our tutorial the Factorio way."

**Folds in:**
- `Systems - First 10 minutes v1.md`: the knobs, the starter pile and the safe first burn;
- `Systems - First raid fight.md`: the hunter, the dash, and the addendum (no visible waves, the base can die);
- the engine brief objectives 1–9.

## How it teaches (Factorio's tools, from the study)
1. **It's the real game, not a separate level.** One long world: the tutorial is the first 20 minutes of your save.
2. **A rigged start:** a spilled pile of coal + iron ore at the engine is our crash wreckage.
3. **One objective line at a time** (top left). Each one is a verb and a counter: "Gather the spilled coal (0/20)". You can play the whole thing reading only that line.
4. **The build menu shows only what you've unlocked.** A new item appears with a short glow: Factorio's locked recipes.
5. **Research by doing:** the first 6 techs unlock by doing the pain ("Mine 20 by hand" → the drill), not by paying.
6. **Hints only on trouble**, shown once, and **they skip themselves** if you've already done it right.
7. **No word for a wave or a raid** (round 7). Fight objectives react to what you see: "They're taking your ore."
8. **Never explained:** ratios, the hidden ceiling, sockets, the best layout. You find those yourself.

## The series: 15 lessons, one new thing each
Times are targets for a first-time player. **Each lesson:**
- teaches one thing;
- ends on what you *do*, never on reading;
- opens the next lesson only when it's done.

| # | Lesson | Time | How it starts | Objective line | Hint on trouble (once, skips if you already do it) | What it unlocks |
|---|---|---|---|---|---|---|
| 1 | **Move and gather** | 0:00 | you wake by the cold engine; the spilled pile is in view | "Gather the spilled coal and ore (0/30)" | nothing for 20 s: the pile glints | — |
| 2 | **Feed the engine** | 0:20 | the pile is in your hands | "Feed the engine past the line" | coal only: "Add ore: coal burns, ore becomes bars" (`ignite_needs_ore`) | — |
| 3 | **Wake it** (the hand crank) | 0:40 | the load is past the line | "Climb to the lever and crank the engine awake" | 3 off-beat pulls: "Pull on the chuff" | — |
| 4 | **Rev and shift** | 1:00 | the safe first burn (60 s, it can't melt down) | "Shift gears (0/3)" | released too early twice: "Let go when the needle is in the band" | — |
| 5 | **Ship and collect** | 1:40 | the 3rd shift | "Ship the burn, then walk down and pick up the bars" | bars on the ground for 15 s: they glint | **ship once** → hand mining tool |
| 6 | **Mine by hand** | 2:00 | the pile is gone | "Mine coal (0/15)" at the vein 17 m away (Level Designer start area S2) | 3 off-beat strikes: "Strike in time for a twin" | — |
| 7 | **Keep it hot** | 2:40 | the second burn ships | "Feed it again before it cools" | it goes cold the first time: "Cold engine: the field runs at half speed" | **mine 20 by hand** → **drill** |
| 8 | **The drill** | 3:00 | the drill glows in the build menu | "Place a drill on coal" | placed off ore: a red outline | — |
| 9 | **The belt** | 4:00 | the drill's buffer fills while you carry by hand | "Belt the drill to the engine" | wrong item on a typed lane: "This side takes coal and ore on separate lanes" | **carry 30 by hand** → **belt** |
| 10 | **The inserter** | 5:00 | the belt reaches the engine edge | "Put an inserter at the engine's mouth" | it's placed off a mouth: the mouth tiles light up | **belt 20 tiles** → **inserter** |
| 11 | **Mixed feed** (the first combo) | 6:30 | an iron vein is in view | "Feed two kinds of ore together" | 3 burns with one ore only: "Mix two ores for a combo" | **first combo** → **research desk** |
| 12 | **Research** | 7:30 | the research desk is in the build menu | "Pick your first research" | — | research becomes the goal list from here |
| 13 | **Shoot** | 8–12 | the first Siphon group walks to your drill. No tell text: a rumble from that direction | "They're taking your ore. Stop them." | 5 s of no fire while they steal: "Click to shoot" | — |
| 14 | **Dodge** | +0:30 | hunters arrive in the 3rd or 4th group | none: the pounce tell shows itself | hit by a pounce: "Dash to the side: [key]" | — |
| 15 | **Rebuild** | after it's quiet | a drill was destroyed (if none was, skip this lesson) | "Rebuild from the outline" | — | **kill 10** → **wall** |

**After lesson 15, the series ends.** From then on it's hints on trouble only:
- the wall and the break-in;
- the first meltdown;
- the next side opening;
- the Knocker;
- sockets.

No more objective lines. The research list is the goal list from then on.

## Fit with First 10 minutes v1
- **Its knobs all stay:** `start_coal_pile`, `ignite_min_load` 8, `ignite_needs_ore`, `first_burn_floor_s` 60/40, `burn_eat_s` 2.5, `cool_grace_s` 20, `mine_time_s` 0.8, `mine_rhythm`, veins at 10–12 tiles, flush ore, Siphon 5 hp.
- **Its pass check stays:** first ship by 2:00, first drill by about 3:30, first belt by about 5:00, first attack 8–12 min.
- **New:** lesson 3 (the hand crank, approved direction 2026-11-30). If the crank isn't built in time, lesson 3 is a single key to ignite, and the timings move up 20 s.

## New knobs and systems for the Coder (rough cost)
- An **objective line** (one string + a counter, driven by a list of 15 steps): small, about half a day.
- **Hints:** a table (trigger, text, "skip if" condition, shown-once flag): about half a day.
- **Research by doing:** 6 trigger techs (`ship once`, `mine 20 by hand`, `carry 30 by hand`, `belt 20 tiles`, `first combo`, `kill 10`): small; the telemetry counters already exist for most.
- **Build-menu glow** on unlock: small.
- `tutorial_on` 1, so playtests and the bot can turn it off.

## Pass check (playtest with someone new to the game, then the director)
- They finish lessons 1–12 by 8:00 without asking anyone.
- Each hint fires at most once. A player who does it right sees at most 3 hints in the first 10 min.
- First ship by 2:00, first drill by 3:30, first attack 8–12 min (First 10 minutes v1).
- After the first attack they say it felt like something happening, not "a wave".

## Open question for the director (on the card)
- **Objective line or none?** Factorio's tutorial uses one; its freeplay uses none.
- Systems' pick: the line for lessons 1–12 only, gone by minute 10. After that the game says nothing.

## Update (round 8): the walk-up lever
The lever is now a raised platform reached by a stair in the engine's face (`engine-brief/Systems - Engine layout options.md` §1d). Lessons 3 and 5 now include the climb and the walk down, about 4 s and 3 s, so each gets 5 s more.

## Update (2026-12-02): the Level Designer's start area S2
- **Distances:** the coal pair is 17 m out on the fuel-mouth line. The first belt is about 20 tiles to the coal and 23 to the iron.
- **Starting belts:** `start_belts` is **24**, enough for the coal line plus slack. You make the iron line yourself, which teaches crafting. The "carry 30 by hand → belt" unlock stays as it is.
- **The inserter unlock** ("belt 20 tiles") still fires on the coal line.
