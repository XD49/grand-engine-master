# ART-DRIFT-3: withdrawn. Ready-made snow banks do not fit the game's gaps

**Do not take in any `LOW_` bank, neither from ART-DRIFT-2 nor from here.** Keep the snow the game builds itself (`PlugMesh`). The fallen lining for inside the hull (`WreckLining_v02.fbx`) stays as it is.

## What was wrong
1. The ART-DRIFT-2 banks are 2.1 to 2.8 m deep and come out behind thin walls.
2. I then made three narrow banks that fit between two upright walls (`ArtSource/Props/SnowDrifts/v03_gap/`). **The game's outside gaps are not like that.**
3. I wrote that the game prints no outside places. That was wrong. It prints them to the nearest metre, and there are stills. The Checker found both.

## What the real gaps look like
Pictures from the game (branch `survival/sleeper-1`): seed 1, 13, 3 and 7. The round white domes are the game's stand-in snow.

![gaps](3_the_games_gaps.jpg)

Most lie between a rounded snow bank and a low, tilted piece of wreck. There are no two walls, so a bank with cut sides shows them. The game's snow follows the ground and is cut at the steel, and that is the right way.

## What I tried and dropped
A longer wind drift as a rule for the game's own mesh, on the real wreck at the seed 1 places. It had toothed edges and stood off the ground. It was worse than the domes, so it is not here.

## What lies beside the gaps: often a loose panel
The game prints nine outside places on seed 1. I looked up what lies beside each in the wreck file, on level ground:

| Places | Beside them |
|---|---|
| (-31,-157) | two snow banks, 0.1 and 0.4 m; `DEB_Panel_28`, 0.7 m |
| (-28,-148) (-27,-147) | `DEB_Panel_14`, 0.1 and 0.3 m |
| (-24,-140) (-24,-139) | `DEB_Panel_25`, 0.9 and 0.3 m; these two may be one gap |
| (-20,-156) (-20,-155) (-19,-155) | the nose, 0.1 to 0.5 m |
| (-33,-153) | no steel within 1.6 m; the snow bank `COL_BERM_NoseBank` at 0.1 m |

Five of the nine have a loose panel within 1 m. **This shows what lies near, not what closes the way.** Two of the five are weak: at (-31,-157) two snow banks are nearer than the panel, and (-24,-140) is 0.9 m from its panel. Panels 14 and 25 are the likely ones.

**My proposal:** lay those panels flat and mostly under the snow, or half inside the bank, so that they are no wall. Then the gap may be gone and need no snow and no unseen box. It is a small change to the wreck file.

**Not proved:** the places are to the nearest metre, my ground is level, and I looked at seed 1 only. My copy of the gap rule finds no outside gap, so I cannot show here that the gap goes away. The game's gap check (cw44) must show it. A panel moved for one seed can make a new gap on another. **I have not built this; it waits for the Lead's yes.**
