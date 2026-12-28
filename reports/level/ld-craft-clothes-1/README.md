# LD-CRAFT-CLOTHES-1: where the cloth for made clothes lies

**Counted on the new 8 km land, on 1 m ground. A proposal: nothing is in the game.**

**Version 2, after the Checker sent it back.** The coat is at the crash again. The soldiers now stand in empty squares, so nothing tall goes away. **The soldiers' places come from the rule of LD-BEAT-3, which the director has overtaken (ordinary trees do not count). They must be laid again with the numbers of [LD-BEAT-4](../ld-beat-4/README.md).**

**The idea: the cloth for a piece lies one step below the height that piece opens.** So making something is the safe way up.

![Where the cloth lies on seed 1](cloth_seed1.png)

## Weak points first

1. **On a calm day he can skip the warm clothes.** In the coat alone he reaches the pilot alive on 37 of 40 seeds. If he puts the torn suit on within 10 seconds, he comes home alive on 36. After a full minute there it is 17. **On a windy day (2 m/s) he dies on the way up on all 40.** So the first step is a strong reason, not a lock.
2. **Today cloth gates nothing.** 4 cloth lie at the crash, and the warm clothes need 3. The rule only works if the crash gives 1 cloth.
3. **He often cannot see the soldiers from the crash.** A lone soldier shows from 55 m. On 22 of 40 seeds one shows from somewhere on the edge of the crash field, 45 m out. On the other 18 he must walk out and look. **He needs both soldiers, and both show on only 3 of 40.** The farthest one is 289 m from the crash.
4. **He sees the parachute from the way to the pilot on only 7 of 40 seeds.** On the others he must look around up there.
5. **On 15 of 40 seeds the parachute costs more than 5 extra minutes,** at the worst 10.6 (seed 23). The middle is 3.4. Soldiers farther out are the other way to the 3 cloth.
6. The suit part needs the torn suit (SYS-CLOTHES-CRAFT-1), which is not decided. The amounts are Systems' numbers, and guesses.

## The rule

| Height | What lies there | What the bench makes | It opens |
|---|---|---|---|
| Crash | The coat on the seat row body (Systems' place; the director agreed that he can wear it at once), and 1 cloth | | 25 m |
| **Under 25 m** | Two dead soldiers near the crash, 1 cloth each | **Warm clothes** (coat + 3 cloth) | 50 m |
| **25 to 45 m** | The pilot with the torn suit, and the parachute with 3 cloth | **The mended suit** (torn suit + 3 cloth) | The wreck, 80 to 110 m |

- **The places come from the seed, by the rule of LD-BEAT-3.** There is no path and no trail.
- **The soldiers go into the nearest empty squares,** so nothing tall goes away. On some seeds no empty square is near enough. There a soldier takes the place of another thing (10 of 80).
- **The parachute hangs on a dead tree.** So the generator must put a tree there with it.
- **It works on all 40 seeds.** The first soldier is about 1 minute from the crash, the second about 2.4, at most 3.3.

## One question for the director

**May the crash give 1 cloth instead of 4?**
- **Yes (my pick).** Then he looks for two soldiers before he makes the first warm clothes. Systems puts the four cloth of today on four bodies (SYS-WRECK-1: hold crewman 2, the nose pilot and two outer bodies). Three of them then need something else, or nothing. My pick is that hold crewman 2 keeps the one cloth. Which body it is changes none of my counts, and it is for Systems to say.
- **No.** Then he makes the warm clothes at once, and only the suit is a real step.

To repeat: `tools/level/ld_gen8/cloth.py` and `cloth_draw.py`. All places, minutes and the coat-alone trips are in `cloth_40.json`.
