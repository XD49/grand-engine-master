# LD-MARK-1: how he finds the first way up

Level Designer, 24 Dec 2026. A proposal, for the director through the Lead. **Calculated, not looked at in the game. Nothing is built.**

**My answer: a 10 m mast with a slow blinking lamp, on top of the cliff beside one way up by hand.** The lamp does the work at night. The mast helps by day, but it is small.

**The rule that makes it work on all six seeds: mark the way that shows, not always the nearest one.** On seeds 2, 3 and 5 that is the second nearest. It costs at most 0.8 minutes more.

Pictures: `mark1_maps.png` first, then `mark1_views.png`.

## Faults first

1. **By day the mast is tiny.** From the crash 10 m is 19-28 pixels high on a 1080 line screen, and about 30% of it comes through the fog. A pole 1 m thick is 2-3 pixels. He can miss it.
2. **A bare pole will not do.** Something at least 3 m wide must hang on it, such as a torn wing plate. I have not seen how that looks. Art has to test it in the fog.
3. **The lamp does not shine by day in today's game.** The far light of the December test comes on at dusk only.
4. **The lamp has the colour of fire today.** At the crash several fires burn at the same time. Only the blinking tells them apart.
5. **On seed 2 the mast does not stand against the sky.** Land rises 30 m behind it. Against snow it is still darker by about 34 grey steps. Against bare rock it would vanish.
6. **On seeds 5 and 6 he loses the lamp if he strays to the wrong side.** It shows from only 57% and 58% of the low land within 200 m of the crash. On seed 3 it is 65%.
7. **All of this counts on the closed cliff line,** which the director has not decided. With an open slope he needs no marker.

## The rule, for the generator

1. Take all ways up by hand that are at most 5 minutes on foot from the crash.
2. Drop those where less than 4 m of a 10 m mast would show from the crash.
3. Drop those where the lamp shows on less than 80% of the walk there.
4. Of the rest, mark the nearest one. Mark no other.
5. The mast stands on top, about 5 m behind the edge, and beside the way, never in it.
6. If nothing is left, throw the seed away or lay a trail (option B). That did not happen on six seeds.

| | Seed 1 | Seed 2 | Seed 3 | Seed 4 | Seed 5 | Seed 6 |
|---|---|---|---|---|---|---|
| Which way | Nearest | 2nd | 2nd | Nearest | 2nd | Nearest |
| On foot from the crash | 2.6 min | 4.0 min | 3.4 min | 3.0 min | 3.9 min | 2.6 min |
| The nearest way of all | 2.6 min | 3.7 min | 2.6 min | 3.0 min | 3.6 min | 2.6 min |
| How much of the 10 m shows from the crash | All | All | 6 m | All | All | All |
| Lamp in sight on the walk | 100% | 100% | 94% | 100% | 100% | 100% |
| Upper half of the mast in sight by day | 100% | 100% | 72% | 100% | 100% | 100% |
| Height on screen, from the crash | 27 px | 19 px | 23 px | 26 px | 20 px | 28 px |

- **Seed 3 is solved.** In LD-FAR-1 I said no way up faces the crash there. That is still true. But the mast stands on top and shows over the edge.
- **On seed 2 the nearest way is no good.** The lamp shows from the crash, then disappears for 190 m of the walk.
- **Every marked way leads onto the big upper land.** On seed 6 it starts on a tongue only 55 m wide.
- **On seed 1 the test stretch has ways nearer than these** (182 and 184 m). If it is built, the mast goes on its way A. I did not calculate the sight for it.

## What he sees, and when

| | Mast | Lamp |
|---|---|---|
| **Day** | Small and pale from the crash. Clear from about 100 m | Off today. My pick: on, but weak |
| **Night** | Nothing. The night fog hides everything after about 50 m | **Seen at any distance where no land is in the way** |
| **Blizzard** | Nothing | Today's far light ignores the weather. My pick: the blizzard hides it |

The Watcher's eye already shines weaker by day and stronger at night. The lamp could use the same idea.

## The four options

| | Good | Bad |
|---|---|---|
| **A. Mast and lamp. My pick** | Works at night on all six seeds. One object | Small by day |
| **B. A trail of debris to the foot** | Good by day. A 3 m piece shows at 60 m | 4 to 6 pieces on every map. Useless at night. It mixes with the crash field, and he will look for loot in every piece |
| **C. Lamp only** | Cheapest | By day there is nothing |
| **D. A big wreck piece on the edge** | Wider than a mast, so better by day | He expects a wreck up there and finds a scrap. It steals the surprise from the small roofed wreck |

## One language for lights

Systems wants a blinking lamp on the small wreck above (SYS-WRECK-2). I would use **the same lamp for both**, and make it a rule: **a slow blink means people were here, go and look.** The first lamp brings him up the cliff. The next lamp waits above.

- White stays the Watcher's.
- Steady orange stays fire.
- By a decision of 20 December scouts notice only his body and his gunfire. So the lamp does not call them.

## For the director

**Does a slow blinking lamp on a mast show him the first way up?** My pick: yes.

**Does the lamp also shine by day, weakly?** My pick: yes. Without it he has 20 pixels of mast to go by.

## What I guessed

- **15% through the fog** is my limit for "the mast shows by day". That is about 20 grey steps of 255.
- **4 m of mast, 80% of the walk and 5 minutes** are my limits.
- **The land has points 9.8 m apart.** Rocks and trees are not in it. A tree near the crash can hide the lamp.
- **The day fog is read from the code** on Coder 3's branch, which is not on main. The night fog comes from the game's own log.
- **The glow in the picture** uses the size in the game's code, 2 s on and 3 s off. Its brightness in the picture is mine.

Script: `tools/level/ld_gen8/mark1.py`, after `cliff8.py`.
