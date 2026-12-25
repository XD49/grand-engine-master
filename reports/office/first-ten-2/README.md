# OFFICE-FIRST-TEN-2: the second run, on 4596b995b

- **Build:** survival/sleeper-1 @ 4596b995b, with the office tests on top: office/first-ten-2 @ ee6c52cc7 (test code only, no game code changed). Seed 1, windowed editor, 12-25.
- **Nothing forced:** no clock change, no held machines, the rifle read from the rig (it now lies at the hull's mouth, 6.4 m from his place).
- **Three runs:**
  - **r2nine** (cw55): the nine steps of run 1, with the death by itself and Alt+R. Stills 01-72.
  - **r2more** (cw56): the pack, feeding the fire, I and F3, the tree, and last the death by a crewman. Stills 101-151.
  - **r2tree** (cw56 -cw56tree): the tree and the carry in a life of their own, from the wake spot straight there. Stills 201-206.
- **Files:** every still is the Game view with the HUD, in `stills/`; `stills/stills.txt` names each one. The test's own lines are in `r2nine_seed1_run.txt`, `r2more_seed1_run.txt` and `r2tree_seed1_run.txt`. The game's restart, death, wood and rock lines are in `restart_lines.txt`.
- **Script mends, one step each:** the tree life first went to the hull fire to warm before the walk, so I took that out and ran that step again (r2tree). My death check also saw that death only after the restart was done, so its timeline is missing (see the tree life).

## Run 1's faults: still there or gone

| run 1 | now (4596b995b) | stills |
|---|---|---|
| 1. The first picture after the restart by itself showed the fire out and the gauge at -32° | **GONE.** The first picture of every restart (5 by itself, 1 Alt+R) shows the hull fire burning (2 pieces, 9.1 kW) and the gauge at **+28°**. | 28, 43, 51, 125, 138, 151 |
| 1b. W moved him only about 4.5 s after that first picture (0.7 s after Alt+R) | **GONE.** W, pressed and held on the first picture itself, moved him 0.1 m in **0.17 to 0.20 s**, after a death and after Alt+R alike. | the same |
| 2. "(test caption) a dying fire and an axe: no matches ..." on the player's screen after the restart by itself | **GONE from the screen.** The fire rig's top line is empty on every first picture, and no "(test caption)" is in any still. The line is still written to the log at each start (`WOODFIRE (test caption) ... no matches ...`). | the same |
| 3. The death screen beside a dead crewman: "F a dead crewman: hold to search" stood beside the death line | **GONE, as far as seen.** In r2more lives 2 and 3, the machines killed him 4 m from the nearest dead crewman (at (-26.1, -156.7) and (-26.6, -158.5); crewman at (-22.5, -159.1)). Only the death line shows, with no prompt. None of the other deaths showed a prompt either. | 126, 129, 139 |
| Not done in run 1: opening the pack | **Done.** Tab shows the pack (matches x3, a magazine x1), and Tab again hides it. | 101-104 |
| Not done in run 1: feeding the fire | **Done.** F took a twig and a stick into the pack. At the hull fire he chose each from the bar, and Q laid each on the fire (feeds 0 to 1 to 2). | 105-110 |
| Not done in run 1: the thin tree, the felled piece, the carry | **Partly.** The axe's nearest standing tree is 139 m from his place (none within 80 m). He walked there and felled it in 4 strikes (6 pieces). **He could not take the thin tree**: see bug A. No carry. | 201-203 |
| I and F3 (known) | As asked, the stills: I says the fire rig's debug is on, and F3 says the snow rows are on, but nothing new is on the screen in either. | 111, 112 |

## Bugs

**A. "The thin tree's end is out of reach (2.0 m)" while he stands 0.74 m from that end.**
- **Where:** the felled 'dead tree 13 cm x 3.9 m' at (112, -136).
- **The piece's ends after the fall:** (114.02, 13.38, -135.90) and (117.86, 13.29, -136.17).
- **He stood at** (113.29, 13.13, -135.84): 0.74 m flat from the near end, 0.78 m in 3D from his feet, 4.59 m from the far end.
- **What happened:** with the crosshair on the end, F took a stick lying there instead ("stick into the inventory (2)"). Then, facing the piece from 0° and 180°, F said "the thin tree's end is out of reach (2.0 m): walk to its end" and "(2.1 m)". At ±60° and ±120° the crosshair fell on the small pieces around it.
- **Seen in both tries,** the first tree life and the mended one. I can't tell from here which point the game measures from.

**B. The restart: about 10.5 s with no new frame at all.** In the editor this looks like a hang. See the timeline below.

Nothing else I saw counts as a bug. The F on the standing tree took a stick at its foot (the crosshair read 'stick', still 202); that may just be where the stick lay.

## After a death and after Alt+R

Times are real seconds from the death (the moment health hit 0) or from the key. Stills come every 2 s, and the screen is sampled every 0.5 s while frames come. "Black" means a mean brightness under 0.03.

**The restart by itself** (the same shape all 5 times: r2nine life 1 and step 8, r2more lives 1 to 3):

| time | what is on the screen | stills (r2nine life 1) |
|---|---|---|
| 0 to ~2 s | his last picture under the frost, dimming; "you froze" or "the machines tore you down" at the bottom; the HUD | 17, 18 |
| ~2 to ~5 s | near black, the frost frame, and in the middle in dim grey: **"You died (you froze)."** No other words, no prompt. Nothing moves. | 19 (and 34, 116, 129) |
| ~5 to 15.5 s | **no frame comes at all, for about 10.5 s.** Nothing can be sampled. The log says the old scene went and the new one came in 10.3 s later. Whatever was on screen last (the death line) stands still. **To a player this would look like a hang.** | none possible |
| 15.5 to 21.0 s | black, with **"Starting again ..."** in the middle in light grey. Nothing else moves. The game: "the black screen stayed 5.5 real s more, until the world was ready (ready for 20 frames ...)". | 20-27 |
| 21.1 s | the first picture: the fire lit, +28°, the HUD, no words | 28 |

- **In numbers:** from the death to the first picture took 20.9 to 21.1 s (5 times). The restart counter changed at 15.4 to 15.6 s. Black or near black (no frame) lasted 18.5 to 19.3 s of it, counting the 10.5 s with no frame as black, since that is what the death line looks like.
- **W:** pressed in the frame of the first picture and held, he moved 0.1 m 0.17 to 0.20 s later.

**Alt+R** (r2nine step 8, once):
- After the key, **no frame came for 15.0 s.** The last game picture stood still, not black and with no words. **This too would look like a hang.**
- Then came 0.5 s of black (with "Starting again ..." for those few frames), and the first picture at 15.6 s: fire lit, +28° (still 51).
- W moved him 0.17 s after it.
- The game: "the black screen stayed 5.3 real s more". Those seconds overlap the 15 s with no frame, which is why only 0.5 s of black was seen.
- Run 1 had the picture at 14.6 s, with W at 15.3 s.

**Prompts while dead:** none. In every death still (16, 19, 31, 34, 113, 116, 126, 129, 139) only the death line and the dimmed HUD show. No rifle, tree, core, build, search or ammo prompt.

**"NOT ready":** it never came. All 6 restarts said "ready for 20 frames".

**The tree life's restart:** my test saw that death only after the restart was done, so it has no timeline (still 206 is a frame after it).

**Wood and rocks at each start (seed 1):**
- **Wood:** every start printed `CW charred stand settled: 48 trees cleared, 18 stumps, 26 snags, 4 trunks, 48 parts under its root`. The first start adds "0 second lays taken away"; each start after a restart adds "5 second lays taken away". Those are 5 parts ('big tree' and 'burnt' at (11.0, -93.2), (10.4, -106.7), (14.2, -120.3), (6.5, -116.4) and (-2.7, -120.8)) laid again 0.9 s after the load and taken away, so the 48 hold.
- **Rocks:** every start printed `70 rocks in 30 groups; the sum of their places (3299.52, -5658.81); places code -214361739348241997`, the same as the first start.

## The steps

**r2nine** (the nine steps, nothing forced):
1. **He wakes** 1.3 m from the wake spot; the rifle lies at the hull's mouth; the maze took 14 out.
2. **Straight at his hull place:** held at (-21.4, -159.2), 2.4 m off, 2 times in 42 s. S for 1.5 s moved him 1.9 m back, and along the game's way he got there in 10 s.
3. **The rifle,** read from the rig at (-18.6, 17.8, -153.6): from 2.8 m F said "nothing there to take"; from 0.7 m he "took the rifle: 45 rounds in it, 1 magazine into the pack". Then the hull fire and his bunk: both reached.
4. **At the hull fire,** the crosshair read 'stick'.
5. **The axe** taken; kindling and a stick into the pack. No thin tree within 80 m: that is the tree life's step.
6. **The 12 m snow line:** life 1 froze before it (00:29, at (-15.4, -150.3), still 16). Life 2: 3 passes, mean depth 5.6, then 7.3, then 11.2 cm, trodden 6, then 8, then 9 of 11.
7. **The nose gap** at (-23.6, -157.5), 0.00 m apart.
8. **The death by itself:** standing, no key, the machines at 22:48 (still 31). Then the restart by itself and Alt+R, as above. The maze took 14 out after each.
9. **With F12 off,** the same 77 keys as run 1. The same answers: P and Alt+P pause; U is the hand light; Alt+F5 saved; Alt+F9 spiked; Alt+digit picks the bar. F2's and Alt+K's lines were the rocks settling and the patrol coming in, at those moments, not from the keys. Health fell during the Alt+digits because the machines were on him.

**r2more** (the new steps):
- **3 and 4:** the pack and feeding, as in the table.
- **9b:** I and F3, stills 111 and 112.
- **5:** he warmed at the hull fire before the long walk, and froze there (still 113).
- **Lives 2 and 3:** the machines killed both at the hull, near the dead crewmen, before the long walk or the crewman step was finished.
- **Not reached:** the tree, the carry and the planned death by the crewman.

**r2tree** (from the wake spot straight there):
- **The way:** the axe first, then 82 s on foot to the tree at (112, -136).
- **The fall:** 4 strikes in 8 s.
- **The end:** bug A. He froze there (warmth 0 at the tree), so there was no carry and no walk past the nose.
