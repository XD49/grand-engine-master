# START-1b: scripted session (BuildThuCheck), 9-10 Dec

Batch Unity on the home PC in the worktree GE-raider, branch coder3/start-1b.
Knobs on: ring1_start_zero, art_props, hud_lean, weather_on, look_v2, sleep_night, sleep_factory.
The stills in this folder come from the last run (run 15). Each runN/ folder has that run's bot log and, for some runs, its stills.

## Verdict

**Mergeable. Run 15 reached step 7 with a clip made, at game min 12.5, with 0 downs.** It woke, gathered, made a campfire, axe and pick, chopped, took coal, lit the stove (2.5 min), built the bench, survived raid 1, made an ore campfire, mined 10 iron, built the smelter, smelted 4 bars, and made the clip. All 6 items are in.
Tonight's game change, beyond the 34354826 code commit, is the wake rule: no waking beside a raider. It was found in run 9.
Still 7a misses the smelter (the camera looks down after the feed); 7b shows CLIP 1 in the slot bar.
The bot log's "clip NOT MADE after 30 s" in run 15 is a bot logging quirk: the inventory on the same line shows clips 1, bars 0.

## Item by item (as seen in the runs)

| Item | Seen | Notes |
|---|---|---|
| 1. Campfire reads as a fire | yes | Wake prompt "Fire: burning", "E: Feed", no chest window. Out: "Fire: no wood" (lean status), aimed "Fire out. Feed it wood". Its ruin: "Dead fire" (test). |
| 2. NEW RECIPE pops when makeable | yes | Pops seen: Pick, Campfire, Axe, Bunk, Bench, Stove, and "Sledge, Smelter" as one pop (two became makeable together). Player names only. |
| 3. Lean prompts | yes | "Hold right mouse: mine iron (300 left)" now shows "Right mouse: Mine". Stove status: "Stove: burning", "No coal". |
| 4. INV-1 10 slots | yes, with notes | 10 slots on. E feeds the stove (wood 8 -> 0 in 8 s). G drops a stack. **The axe and pick take no slot**: INV-1 data has them "worn", not one slot each as the brief said. I did not change it. Your call. |
| 5. No death spiral | yes, after a fix tonight | You keep the axe, pick and pistol. You wake at the nearest lit fire, or beside a new dying fire at home. Raids: 1, 1, then 2. Raid 2 came 8:00 after raid 1. **Run 9 still spiralled: 65 downs.** You woke at the ore-camp fire beside the raider that downed you. Fix: never wake within ring1_zero_wake_safe_m (25 m) of a live raider; if no fire is safe, the lit fire farthest from them. Test Down_NeverWakesBesideARaider. |
| 6. Bot stuck between trees | fixed | Only short TrunkCol blocks remain; the side-step clears them. |

## Prompt list as seen (all runs; count = frames logged)

E: Take, E: Chop, E: Feed, Sack full, E: Open, E: Pick, No coal, Fire: burning, Fire: no wood, Click: Open (bench chest),
Right mouse: Pick, Needs an axe, Right mouse: Mine, Fire out, Feeding, E: Store, Stove: burning, E: Repair, E: Relight,
E: Eat, Too far.
Flashes: "YOU WENT DOWN   N items spilled where you fell". Pop: "NEW RECIPE" + name.
One-time hint: "WASD move   SHIFT run   LEFT fire   RIGHT aim   H holster   B build view".

## Findings (frank)

- **Waking beside the raider** was a real spiral (run 9: 65 downs in 14 min). Fixed above; needs the director's eye on Thursday.
- **The iron field is 71 m from home.** Warmth is 90 s at drain 1.5, so you can't work it without an ore campfire.
  The bot makes one (3 wood) and refuels it on later trips. A player has to discover that. Probably fine for "hard"; worth watching.
- **Raw stacks of 2 make 10 slots tight.** "Sack full" was the 4th most common prompt. The bot drops wood with G to make room.
- **The stove going out while you're away** is the common way to lose the base: raid 2 found it out in runs 11-13.
- The bot's pistol misses in batch (bot aim, not the game).
- "Slept. The world is kept." flashes at boot (a stale sleep flag). Not START-1b's; left alone.

## Bot fixes made tonight (Editor/BuildThuCheck.cs only)

- The stuck timer resets on a new goal (no more false teleports).
- Sack full: G drops the commonest raw item.
- Warm-up uses the game's own drain.
- Builds an ore campfire and refuels it on later trips.
- Aims the crosshair at the ore.
- Holsters after a raid.
- Walks to the bench before bench recipes.
- The smelter wait has its own clock.
- Takes the bars out with TakeOut slot 2; Collect is the engine-charge command, which is why "bars 0" before.

## Runs

| Run | Reached | Why it stopped |
|---|---|---|
| 1-7 | step 6 | Bot problems, one per run (see above) |
| 8 | 7b | Mining worked; the smelter was refused, "Needs a bench" (the bot stood 3 m from the stove, outside the bench's 4 m) |
| 9 | 7 | Smelter made and fed, then the wake spiral: 65 downs |
| 10 | 7 | The ore camp went out; the bot walked home to warm up again and again |
| 11-12 | 7a | Smelter fed; the warm-up reset the bot's wait clock |
| 13 | 7a + 4 bars | The smelter made 4 bars by 13.6 min; the bot used the wrong take-out command |
| 14 | 7a | The bot took the smelter's ore slot (slot 0) back out, not the bars (slot 2) |
| 15 | **7b, clip made** | Done: 0 downs, step 7 at 12.5 min, then soak |
