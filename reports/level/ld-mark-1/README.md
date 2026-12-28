# LD-MARK-1: how he finds the first way up

**The rule for seeds 2 and 3 is replaced by [LD-MARK-2](../ld-mark-2/README.md):** the crash is now chosen by the mast. The mast, the lamp and what he sees stay as written here.

Level Designer, 24 Dec 2026. A proposal, for the director through the Lead. **Calculated, not looked at in the game. Nothing is built.**

**My answer: a 10 m mast with a slow blinking lamp, on top of the cliff beside one way up by hand.** The lamp does the work at night. The mast helps by day, but it is small.

**The rule that makes it work on all six seeds: mark the nearest way that shows AND leads towards the Watcher.** Seed 2 passes with a long walk, seed 3 only with a second small lamp.

**This is version 2. Version 1 (4c84a5017) was wrong on seeds 2 and 3.** It looked only at what shows from the crash. The ways it marked there lead to the wrong side of the land: 41 and 55 minutes from the crash to 300 m from the Watcher, instead of 30 and 28.

Pictures: `mark1_maps.png` first, then `mark1_views.png` (seeds 1 and 2).

## Faults first

1. **Seed 2 is weak.** The marked way is 7.2 minutes on foot. By day nothing of the mast can be seen from the crash: 8% comes through the fog. On the walk the lamp disappears for 160 m. He finds this way at night or by luck.
2. **On seed 3 the mast does not show from the crash at all.** It would have to be 34 m high. A second lamp, 3 m high, stands 100 m along the walk. He sees that one from the crash, at 110 m, and the mast from there on.
3. **By day the mast is small everywhere.** From the crash 10 m is 21-27 pixels high on a 1080 line screen on seeds 1, 4, 5 and 6, and 28-35% of it comes through the fog. A pole 1 m thick is 2-3 pixels. He can miss it.
4. **A bare pole will not do.** Something at least 3 m wide must hang on it, such as a torn wing plate. I have not seen how that looks. Art has to test it in the fog.
5. **The lamp does not shine by day in today's game.** The far light of the December test comes on at dusk only.
6. **The lamp has the colour of fire today.** At the crash several fires burn at the same time. Only the blinking tells them apart.
7. **If he strays he can lose it.** On seed 3 the main lamp shows from only 42% of the low land within 200 m of the crash, on seed 6 from 79%.
8. **On seed 5 the marked way is 3 minutes longer to the Watcher** than the best gate.
9. **He sees the lamp at night but cannot walk to it at night.** At midnight he dies after about 1 minute in the open. He must remember the direction and go by day. (The Checker's sums.)
10. **The marked way does not pass the last gate,** where SYS-WRECK-2 puts the warm suit. Without it he dies above. LD-ABOVE-1 proposes the suit at the top of the marked way.
11. **The limits sit close to single seeds.** Seed 2 fails at 7 minutes instead of 8, seed 5 at 3 minutes longer instead of 4, seed 3 at 90 m instead of 120 m or at 55% of the walk instead of 50%.
12. **All of this counts on the closed cliff line,** which the director has not decided. With an open slope he needs no marker.

## The rule, for the generator

1. Take all ways up by hand that are at most 8 minutes on foot from the crash.
2. Keep those that lead on: from the crash to 300 m from the Watcher at most 4 minutes longer than by the best gate.
3. Keep those where the lamp shows from the crash, or after at most 120 m of the walk, and on at least half of the walk.
4. Of the rest, mark the nearest one. Mark no other.
5. The mast stands on top, about 5 m behind the edge, and beside the way, never in it.
6. If it does not show from the crash, a second lamp, 3 m high, stands where the first comes into sight.
7. If nothing is left, throw the seed away. That did not happen on six seeds.

| | Seed 1 | Seed 2 | Seed 3 | Seed 4 | Seed 5 | Seed 6 |
|---|---|---|---|---|---|---|
| Which way, by walk | Nearest | 4th | Nearest, **with a second lamp** | Nearest | 3rd | 2nd |
| On foot from the crash | 2.6 min | **7.2 min** | 2.6 min | 3.0 min | 4.1 min | 3.7 min |
| How much of the 10 m shows from the crash | All | 7 m | **None** | All | All | All |
| Through the day fog, from the crash | 34% | **8%** | Hidden | 35% | 36% | 28% |
| Height on screen, from the crash | 27 px | 11 px | Hidden | 26 px | 21 px | 21 px |
| Lamp in sight on the walk | 100% | 77% | 52% | 100% | 100% | 100% |
| Upper half of the mast by day on the walk | 100% | 7% | 35% | 100% | 100% | 100% |
| Lamp from the low land within 200 m | 100% | 94% | 42% | 100% | 98% | 79% |
| Crash to 300 m from the Watcher, this way | 29.9 min | 29.5 min | 28.0 min | 29.7 min | 41.0 min | 27.6 min |
| The same by the best gate | 31.4 min | 29.8 min | 28.0 min | 38.6 min | 37.7 min | 31.5 min |

- **The other choice for seeds 2 and 3:** keep the near way of version 1, which shows well, and put the first reward beside it. Then that way does not lead on to the Watcher. My pick is the way that leads on.
- **On seed 1 the test stretch has ways nearer than these** (182 and 184 m). If it is built, the mast goes on its way A. I did not calculate the sight for it.

## What he sees, and when

| | Mast | Lamp |
|---|---|---|
| **Day** | Small and pale from the crash. Clear from about 100 m | Off today. My pick: on, but weak |
| **Night** | Nothing. The night fog hides everything after about 50 m | **Seen at any distance where no land is in the way.** On seed 3 the small lamp comes first |
| **Blizzard** | Nothing | Today's far light ignores the weather. My pick: the blizzard hides it |

The Watcher's eye already shines weaker by day and stronger at night. The lamp could use the same idea.

## The four options

| | Good | Bad |
|---|---|---|
| **A. Mast and lamp. My pick** | Shows at night on all six seeds | Small by day. Seed 3 needs a second lamp |
| **B. A trail of debris to the foot** | Good by day. A 3 m piece shows at 60 m | 4 to 6 pieces on every map. Useless at night. It mixes with the crash field, and he will look for loot in every piece |
| **C. Lamp only** | Cheapest | By day there is nothing |
| **D. A big wreck piece on the edge** | Wider than a mast, so better by day | He expects a wreck up there and finds a scrap. It steals the surprise from the small roofed wreck |

## One language for lights

Systems wants a blinking lamp on the small wreck above (SYS-WRECK-2). I would use **the same lamp for both**, and make it a rule: **a slow blink means people were here, go and look.** The first lamp brings him up the cliff. The next lamp waits above.

- White stays the Watcher's.
- Steady orange stays fire.
- Scouts notice his body, his gunfire and, since 24 December, an open camp fire. Whether a lamp calls them is not decided. My pick: no.

## For the director

**Does a slow blinking lamp on a mast show him the first way up?** My pick: yes.

**Does the lamp also shine by day, weakly?** My pick: yes. Without it he has about 20 pixels of mast to go by, and on seeds 2 and 3 nothing.

## What I guessed

- **15% through the fog** is my limit for "the mast shows by day". That is about 20 grey steps of 255 for a solid dark pole. Art's real models are about half as dark (ART-MAST-1), so the day mast is weaker than this page counts.
- **8 minutes, 4 minutes longer, 120 m and half of the walk** are my limits. I set them after seeing six seeds, so a seventh may fail.
- **1.5 minutes for the climb** is a guess. It is in the times to the Watcher.
- **The land has points 9.8 m apart.** Rocks and trees are not in it. A tree near the crash can hide the lamp.
- **The day fog is read from the code** on Coder 3's branch, which is not on main. The night fog comes from the game's own log.
- **The glow in the picture** uses the size in the game's code, 2 s on and 3 s off. Its brightness in the picture is mine.

Script: `tools/level/ld_gen8/mark1.py`, after `cliff8.py`.
