# LD-CRAFT-CLOTHES-1: where the cloth for made clothes lies

**Counted on the new 8 km land, on 1 m ground. A proposal: nothing is in the game.**

**The idea: the cloth for a piece always lies one step below the height that piece opens.** So he must make something before he can go higher.

![Where the cloth lies on seed 1](cloth_seed1.png)

## Weak points first

1. **Today cloth gates nothing.** 4 cloth lie at the crash, and the warm clothes need 3. With two soldiers he can even mend the suit without the parachute. The rule only works if the crash gives 1 cloth, not 4.
2. **He sees the parachute from the way to the pilot on only 10 of 40 seeds.** On the others he must look around up there.
3. **On 12 of 40 seeds the parachute costs more than 5 extra minutes,** at the worst 9.8 (seed 23). The middle is 3.1. Soldiers farther out are the other way to the 3 cloth.
4. The suit part needs the torn suit (SYS-CLOTHES-CRAFT-1), which is not decided. The amounts are Systems' numbers, and guesses.

## The rule

| Height | What lies there | What the bench makes | It opens |
|---|---|---|---|
| Crash | 1 cloth | | |
| **Under 25 m** | The two soonest things are dead soldiers: the coat and 2 cloth | **Warm clothes** (coat + 3 cloth) | 50 m |
| **25 to 45 m** | The pilot with the torn suit, and the parachute with 3 cloth | **The mended suit** (torn suit + 3 cloth) | The wreck, 80 to 110 m |

- **No thing moves.** The places are those of the beat (LD-BEAT-3). The height only decides what lies on them. So there is no path and no trail.
- **It works on all 40 seeds:** each has two places under 25 m and one at 25 to 45 m. The first soldier is about 1 minute from the crash, the second at most 2.8.
- **By chance it does not work.** Without the rule only 7 of 40 seeds have a parachute at that height within 8 minutes.

## One question for the director

**May the crash give 1 cloth instead of 4?**
- **Yes (my pick).** Then he must find two soldiers before the first warm clothes, about 3 to 4 minutes of walking.
- **No.** Then he makes the warm clothes as soon as he has a coat, and only the suit is a real step.

To repeat: `tools/level/ld_gen8/cloth.py` and `cloth_draw.py`. All places are in `cloth_40.json`.
