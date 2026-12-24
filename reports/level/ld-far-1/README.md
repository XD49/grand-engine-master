# LD-FAR-1: what he sees of the cliff line from the crash and from first coal

Level Designer, 24 Dec 2026. For the Lead and the Checker. Seeds 1 to 3 on the round 8 km land, by day, with the closed line of LD-CLIFF-3. **Calculated, not looked at in the game. Nothing is built.** The closed line is not decided yet. The day fog's height rule is on Coder 3's branch only, not on main.

**Two answers**

1. **He sees the cliff well, from both places.** Its nearest top stands 129-159 m from the crash, 17-21° up, and 40-51% of it comes through the fog.
2. **No, a hand way notch cannot be on his skyline from the crash, on any of the three seeds.** I tried every place where one fits. The hill behind is always higher. From first coal it works only by luck, within about 120 m.

![Seed 1](far1_seed1.png)

The other views: [seed 2](far1_seed2.png), [seed 3](far1_seed3.png). The dark red line on top is my mark, not something he sees.

## Faults first

1. **He cannot find a hand way from the crash.** One is in open sight on seed 1 (290 m), two on seed 2 (346 and 405 m), none on seed 3. Only 19-22% of them comes through the fog. That makes a way about 4 grey steps of 255 paler than the wall. Art's was already faint with 6 steps, at 150 m.
2. **From first coal it is no better.** None on seed 1, one on seed 2 (341 m), two on seed 3 (329 and 442 m). 15-24% comes through.
3. **A deeper notch does not solve it.** On the best places in sight from the crash it would have to be 8 m deeper on seed 1, 4 m on seed 2 and 12 m on seed 3.
4. **The first night shows him none of this.** He sees about 55 m then. The cliff first appears in the morning.

## The numbers

| By day | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| **From the crash** | | | |
| Nearest top of the cliff | 129 m | 159 m | 129 m |
| How high it stands in his view | 21° | 21° | 17° |
| How much of it comes through the fog | 49% | 51% | 40% |
| Farthest top he can still make out | 648 m | 684 m | 660 m |
| How far round him the cliff shows, of 360° | 286° | 264° | 267° |
| Of that, right against the sky | 74° | 179° | 126° |
| Hand ways in open sight | 1 | 2 | 0 |
| Places that fit a hand way: in all / in open sight / on the skyline | 139 / 2 / **0** | 250 / 13 / **0** | 237 / 1 / **0** |
| **From first coal** | | | |
| Nearest top of the cliff | 15 m | 18 m | 18 m |
| How far round him the cliff shows, of 360° | 344° | 330° | 321° |
| Of that, right against the sky | 162° | 109° | 154° |
| Hand ways in open sight | 0 | 1 | 2 |
| Places that fit: in open sight / on the skyline | 4 / **0** | 4 / **1** | 13 / **0** |

- **"In open sight"** means no land in between, and he looks at the way's front, turned at most 50°.
- **I also tried spots 50 m around each place.** From the crash: still none on the skyline. From coal: none on seeds 1 and 2. On seed 3 some, 25-119 m from him.
- **The one on seed 2 is 19 m from the coal.** That is right over his head, not something seen from afar.

## Why the skyline is so hard

A hand way needs gentle ground at its foot and behind its notch. On this land such places lie where the hill goes on rising. Where the cliff stands against the sky, the ground is mostly too steep for one.

## The fog is kinder than we thought

The Coder's numbers say 90% gone at 135 m and 99% at 515 m. That is right for things at his own height. But the game's day fog is a low layer. It thins with height over the crash. So this much comes through:

| Distance | On the ground | Half way up the cliff | Top of the cliff |
|---|---|---|---|
| 75 m | 61% | 70% | 74% |
| 150 m | 9% | 31% | 41% |
| 250 m | 3% | 24% | 33% |
| 400 m | 2% | 18% | 24% |
| 600 m | 1% | 9% | 13% |

Here the foot of the cliff is 25 m over the crash. The table can be up to 3 points too kind near 150 m, because the game joins the fog's points with a curve and I use straight lines. No answer changes. **Art's 150 m pictures use a plain fade by distance, and it gives the same 31% there.** So their verdict "findable but faint" holds. Farther out Art's fade would make the cliff too faint: 15% at 250 m, where the game's rule gives 24%.

## For the director

**How does he find his first way up?** My pick: **a tall broken mast from the crash, stuck in the cliff's top beside the nearest hand way.** 10 m is enough to stand against the sky for the one way on seed 1. On seed 2 it is enough for the way at 346 m (it needs about 8.5 m), not for the one at 405 m (about 18 m). On seed 3 no hand way faces the crash, so there it needs a second sign on the way, or another place.

**This is not ready to decide.** I did not calculate the mast through the fog. Only 20-22% of the wall behind it comes through. Art should test a thin mast in the fog first.

## What I guessed, and what is not checked

- **The fog rule is read from the code, not measured.** It is in the Coder's branch (`DayFog.cs`, `DayFogVeil.shader`, `LoopTerrainSettings.asset`), not on main. The drift of the fog and the weather are left out. I set the end of all sight at 820 m, as the Coder measured it.
- **"He can make it out" means 10% or more comes through.** That is about 7 grey steps between wall and fog. It is my guess for a big shape.
- **The 4 grey steps are scaled from Art's measured 6.** Nobody rendered it.
- **The cliff is a plain 24 m step here,** without Art's pieces. Trees, rocks and wreck do not block the view.
- **The land has one height every 9.8 m.** Eyes are 1.7 m up. The game's camera sits behind him, so it sees a little more or less.

Script: `tools/level/ld_gen8/far1.py`.
