# LD-MAP8-1: the round 8 km land, and one ramp

Level Designer, 24 Dec 2026. Rules, scripts, maps and one still. Nothing is built in Unity.

**The round land works on all six seeds I tried. It can be handed to a coder.**

Pictures: `ramp_still.png` (the ramp), `map8_compare.png` (today against new), `map8_seed1.png`, `map8_seed2.png`, `map8_seed3.png`, `map8_seed4.png`, `map8_seed5.png`.

## Faults first

1. **My line "he can walk any way for 3 km" was wrong.** The storm is 1.7-2.2 km from the start on its nearest side. It is 3 km or more away in only 54-63% of directions. An 8 km circle with the start off the middle cannot do better.
2. **Every place moves.** Seed 1 is a new land. The crash, the first sleeper, the scouts, the cover rocks and the cliff line must all be fitted again. I have not done that.
3. **The Watcher still sees most of it.** 56-69% of the land, and 78-83% within 2.5 km of the start. The cover rocks stay needed.
4. **Sled land is still small.** 16-17% of the land with ramps, 9-15% without.
5. **Ramps help little on most seeds.** On five seeds they add about 2-3 points. Seed 4 is the one that truly needs them: 9% goes to 16%, and base places in sled reach go from 8 to 22.
6. **The big mountain has rings on it, seen from above.** They come from a rule already in the game: a shelf every 50 m of height. They may look man-made from far away. I did not change it.
7. **The edge runs straight for a short stretch** where it touches the end of the 8 km data. Seen best at the top of seed 2.
8. **Making the land is slower.** About 10 s here, against about 3 s today.

## The ramp

The director's words: "The ramps need to looks natural okay".

![The ramp](ramp_still.png)

- **It is a fan of rubble.** In real mountains a stream drops its stones where a steep gully meets a flat valley. The stones pile up in a wide, low fan.
- **It only adds ground. It never cuts.** So there is no trench and no sharp edge.
- **This one is the biggest I found.** It is on seed 5. The drop is 33 m. Most ramps add 5-15 m at their highest.
- **Size:** 162 m long, up to 19.5 m of added ground, 7.5 hectares.
- **To drive:** 266 m of track, 7.4 degrees on average, 9.1 at the steepest. The sled's limit is 16. Before, it was up to 35.
- **What makes it look natural:** it runs out farther on some sides, an old stream bed winds down it, and stones lie thickest near the top.
- **The still is a Blender mock-up.** The big shape is the generator's land. The small bumps, stones, trees and stream bed are mine.

### The ramp rule

1. Find a short steep stretch that shuts off sled ground, up to 70 m long.
2. Lay one fan from its top: 15 degrees near the top, 8 at the foot.
3. Refuse it if it covers a main river, or more than a quarter of a lake.
4. Refuse it if it opens less than half of what it promised.
5. At most six on a map. They used 3-6.

## The round land

![Today against new](map8_compare.png)

- **Edge:** a rough circle, 3.2 km out, plus 800 m where the land sinks to flat snow. It wanders by up to 300 m. As decided on 16 Dec.
- **Past the edge:** flat deep snow. No mirrored land any more.
- **One mountain,** 750 m high, whole, with the Watcher on its side facing the start. It pushes the edge out if it stands near.
- **One broad valley** winds across the land from edge to edge, on the far side from the mountain. Side valleys join it.
- **The start** lies about 2 km in from the flat snow, near a lake and a river.

**Tried and dropped:**
- Water leaving on all sides. It gave a dome of short ravines.
- A closed ring of hills. It looked like a drawn crater.
- A broad valley with no fall. Its floor was dead flat and straight.

## Numbers

| Seed | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Start to the storm, nearest | 2.1 km | 1.8 km | 1.9 km | 2.1 km | 1.7 km | 2.2 km |
| Start to the Watcher | 2.2 km | 2.5 km | 2.2 km | 2.2 km | 2.6 km | 2.0 km |
| Mountain top, above the start | 763 m | 771 m | 756 m | 764 m | 773 m | 756 m |
| Land the Watcher sees | 69% | 68% | 61% | 66% | 62% | 56% |
| Sled land from the start, no ramps | 15% | 14% | 14% | 9% | 13% | 15% |
| Sled land from the start, with ramps | 17% | 16% | 16% | 16% | 16% | 17% |
| Ramps | 6 | 6 | 4 | 3 | 5 | 6 |
| Base places a sled reaches, 2 km or more out | 25 | 23 | 24 | 22 | 26 | 26 |

- **On foot** he reaches 86-87% of the land.
- **Steep ground,** over 42 degrees, is 9-10%.
- **Land:** about 50 square km with the sinking edge. Today it is 25.
- Sled land leaves out the last 400 m before the storm.

## How sure is this?

- **The land is real generator output.** I ran a changed copy of the game's code outside Unity. With the round rule off, it gives exactly the same land as today on seed 1.
- **It is coarse.** One point each 9.8 m.
- **The Watcher's eye height is an estimate** on this land: 890 m above his seat.
- **The ramps are laid after the land is made,** by my script. They are not in the changed copy.
- **Not tested:** frame time, memory, snow on 8 km, saves, walking it in Unity.
- **Six seeds only.**

## Build list for a coder

Days are my guesses. No coder has seen them.

| Step | What | Days |
|---|---|---|
| 1 | Port the round rule. `make_round.py` writes the changed code, each change with a comment. Setting `roundR` to 0 must give today's land | 1 |
| 2 | Set world 8000 m, 816 cells, one mountain 750 m high and 1410 m in radius, 1700 m from the middle. Use the start and mountain distances in `dump8.cs.txt` | 0.5 |
| 3 | Flat snow past the edge. Remove the mirror. Check snow, trees, map and saves at the new size | 1.5 |
| 4 | Ramps: port `ramps.py` and `fan.py`, run after the rivers and before the snow | 1 |
| 5 | Find the Watcher's seat for any seed, as `check8.py` does | 0.5 |

**About 4.5 days,** against the 4 decided. The storm wall at the edge, its look and its cold, is not in it.

**Then for me:** fit the crash, the sleeper, the scouts and the cover rocks to the new land. The cliff line waits for the answer on LD-CLIFF-1.

**Good if:** the coder's seeds 1-3 match these maps.

## For the director

1. **Is it right that the storm is about 2 km from home on one side?** My pick: yes. It gives a wall to see from the start, and the far side is still 5 km or more away. The other way is a bigger map.
2. **One big mountain, or more?** My pick: one for now. It makes the Watcher's mountain special, and it is quicker to judge.

## Running it again

Tools: `tools/level/ld_gen8/`. `make_round.py` changes a copy of `ValleyNet.cs`. `dump8.cs.txt` is compiled with it and with `Noise.cs`, outside Unity, and writes one file per seed. Then `check8.py` for numbers, `fan.py` and `ramps.py` for ramps, `map8.py` for the maps, and `ramp_patch.py`, `ramp_still.py` and `ramp_label.py` for the still. `LDGEN2_DATA` points at the files.
