# Morning page, 24 Dec

Lead. Everything here passed the Checker, and I opened every picture named.
Nothing on this page was seen moving in the game.
Take them one at a time, in this order.

## Your first sleeper play: the map (LD-PLAY-MAP-1)

![map](../level/ld-play-map-1/play_map_seed1.png)

- World 1, on the land the game has today. A map from numbers, not a game picture.
- From the crash go 400 m north, uphill, about 5 minutes. Cross the creek left of the open water.
- Ten dead trees stand within 100 m of the sleeper.
- **Not playable yet.** Coder 3 has sleepers in the crash world; the start line and a bot walk of the whole loop are still missing.

## 1. Listen: the Watcher's sounds (SND-WATCH-1)

- Three demos, 47 s each: `ArtSource/Sound/snd_watch_1/` demo_a, demo_b, demo_c.
- **Question:** which family, A, B or C?
- Sound picks A. Nobody has heard them by ear, me included.
- Use headphones. Most of the search and release sound is below 200 Hz and a laptop speaker loses it.
- Known fault: the loops click once a round. Sound recuts them before wiring. The demos do not show the click.
- Also to hear, no decision needed: ice sounds, `ArtSource/Sound/snd_env_1/demo_thin_ice_in_blizzard.wav` (15 s). 44 clips, not wired, the Checker has not passed it yet.

## 2. All states at the top (UI-TOP-3)

**DECIDED 24 Dec: all four picks below (C, 8 px, the line, what hurts nearest).** Nothing left to answer here.

Pictures: [halo](../ui/ui-top-3/1_halo_three_lines.png), [states](../ui/ui-top-3/2_states_at_the_top.png), [whole screen in four lights](../ui/ui-top-3/6_my_pick_in_four_lights.png).

1. **Layout:** A beside the ring, B an arc, C a thin rail? UI picks C. I pick C: it is the only one that leaves the halo whole at 100.
2. **Wanted line:** 5, 8 or 12 px? UI picks 8. I pick 8: at 12 it starts to look like the wind blocks.
3. **Times:** a line that gets shorter, or numbers? UI picks the line. I agree.
4. **Order:** what hurts him nearest the ring, or always wet nearest? UI picks what hurts. I agree.

My faults with it:
- By day, while he hides, the wanted line is white on white. UI is fixing this now (UI-TOP-4).
- The signs are 36 px. A new player will not know them. Only the open pack names them.
- The whole-screen stills use the old grey-box world and old body. Judge the UI only.

## 3. The state list (SYS-STATE-1)

Page: [SYS-STATE-1](../systems/sys-state-1/SYS-STATE-1.md), [sheet](../systems/sys-state-1/SYS-STATE-1_sheet.png).

1. Does fire follow him only when he is oiled? Systems: yes. Me: yes.
2. Is frostbite over as soon as he is warm? Systems: yes. Me: yes for now, but it makes the cold cheap. Try it, then judge.
3. May the "out of breath" sign go, with the stamina glass also showing on the ground? Systems: yes. Me: yes.
4. Does oil wear off after 90 s, and water never washes it? Systems: yes. Me: yes.

## 4. The Watcher's rules (SYS-WATCH-1), three questions

1. He is free only when wanted has run down to 0, not when he breaks line of sight. Me: yes.
2. Wanted falls twice as fast behind hard cover (30 s) as in trees or blizzard (60 s). Me: yes.
3. A scout may find an open camp fire and bring a raid, never on the first night. This changes your calm-camp rule of 19 Dec. Me: yes, it gives walls a reason.

## 5. The land (LD-GEN-2, LD-CRASH-4)

Pictures: [rocks before and after](../level/ld-gen-2/step1_cover.png), [first sleeper and scout](../level/ld-crash-4/crash4_seed1.png).

Faults the Level Designer found in today's land:
- The Watcher sees 76% of it. Near the start only 22% of that ground has cover within one sprint.
- No cliff closes anything off, so climbing is never needed.
- The 8 km map you decided is not in the code. Past 5 km the land repeats as a mirror.

Questions:
1. Rocks first (1 day), then the 8 km map (4 days)? I already ruled rocks first so nobody waits. Say no and I turn it round.
2. Keep about 30% of the ground bare on purpose? Me: yes. Crossing open ground is the tension.
3. May the generator cut short ramps for a sled road? Me: yes.
4. First sleeper 400 m from the crash, with the first scout met on the way? Me: yes.

## 6. Vehicles, five questions (VEHICLE-QUESTIONS-1)

Page: [questions](../systems/sys-vehicle-1/VEHICLE-QUESTIONS-1.md), [sheet](../systems/sys-vehicle-1/VEHICLE-QUESTIONS-1_sheet.png).

You have not driven anything yet, so these are answered without feel.

1. Hanging monorail instead of the ground train as the last step? Systems: yes. Me: yes, it is the only one that climbs. You lose long trains and driving over the enemy.
2. Each vehicle brings home the part for the next? Systems: yes. Me: yes.
3. Modules changed only at home? Systems: yes. Me: yes.
4. A running engine draws machines like a fire? Systems: yes. Me: yes.
5. Fires at home may burn coal, as comfort only? Systems: yes. Me: not sure. A coal heater ends the night feeding, and that feeding is the tension you approved to try.

## 7. One change to tell you: ice

- You approved weight on ice adding up over 2 m. The code now uses 8 m.
- Reason: with 2 m a crowd of machines never broke the ice.
- It needs your yes. Page: [SYS-ENV-1](../systems/sys-env-1/SYS-ENV-1.md).

## 8. Build costs (SYS-COST-1)

Page: [SYS-COST-1](../systems/sys-cost-1/SYS-COST-1.md), [sheet](../systems/sys-cost-1/SYS-COST-1_sheet.png). Checker has it, no verdict yet.

Three prices exist today: 6 sticks a wall (your yes, 18 Dec), 3 in the game, 2 proposed.
A first hut with bench and campfire takes 22 min at 6, 11 min at 3, 8 min at 2 (corrected 24 Dec: the first sheet used the fist's stamina cost for the axe; the Checker caught it). The light lasts 20 min.

1. Wall 2 sticks, floor 1, stairs 2? Systems: yes. Me: no, keep what is in the game (3 and 2). The hull is his first shelter, so the hut is not needed on night one. With the corrected times, 11 against 8 min, my preference is weak: 3 and 2 is in the game already.
2. Lean-to from 24 sticks, not long poles? Systems: yes. Me: yes.
3. May he split logs at the tree and carry only sticks? Systems: yes. Me: yes.

My fault with it: one full pack carries wood for 122 walls. So weight never limits wood, only chopping does (about 3.9 min a big tree, not timed in the game). Hauling only starts to matter with stone, and stone cannot be mined yet.

## 9. Still waiting from before

- Climb-down toe 30 cm.
- Benches and builds use boxes within 5 m.
- Which old scenes are retired at ONE-1 step 7. Nothing is deleted before your word.
- The swarm inside the lock light: cost and shadow size (Coder 2, laptop, not in yet).

## What you cannot play yet

- The one body with the one HUD is not joined. Coder 5 is on step 3 of 8, Coder 6 on HUD step 2.
- So ENV-1 ice, the vehicles and the Watcher's gaze still wait, by your own rule.
- The gaze works in checks on three seeds. He is found about 6 s after the beat.
- Vehicles: the Checker has sent Coder 4 back for proof twice. The hauler gets stuck pulling the sledge on a 12 degree slope.

## Running now

- Art: crash hulls fixed in the file ([sheet](../art/art-crash-fix/ART-CRASH-FIX_sheet.png), Blender only; Coder 3 swaps it into the game next). Now cover rocks, then kindling burn stages.
- Level Designer: rock rule for the generator, then cliff lines.
- Systems: the "always create demand" table.
- UI: day contrast, then the map on M.
- Sound: recutting the Watcher loops, then state cues, then vehicle engines.
- Coders 3, 4, 5, 6 and the raider: gates running.
