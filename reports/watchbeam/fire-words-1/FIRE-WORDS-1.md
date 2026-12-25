# FIRE-WORDS-1: the fire's words when he looks at it, and words for embers

Branch `survival/fire-words-1`, off build-1. Not merged. The words show only behind F12.

## Weak points first

1. **The look test does not repeat the old fault at 0.6 kW.** The old rule lost the fire 0 times there, so at 0.6 kW the test
   only proves that the new rule holds, not that it mended anything. At 1.0 and 1.15 kW the old rule lost it 184 and 248 times of 720.
2. **The first look test proved nothing** (`tests.txt`, run fw_t1): it looked straight at the wood and the old rule passed too.
   It now looks 0.27 m past the hot wood, which is the miss seen in the build walk.
3. **The FIRE-STATUS gate had been blind since e8fe272f2 (12-25)**, which put the words behind F12. The gate did not turn F12 on, so it
   read '' everywhere (`gate_blind.txt`). It turns them on now (caedd3cea, one line in `Loop/Editor/FireStatusGate.cs`) and passes.
4. **One gate line moved a lot between two runs:** line 6, how long the fire really holds against the count, was 12 % off in the blind run
   (limit 10 %, red) and 1 % off in the run that passed. In the blind run no count was made in play, so the two are not the same case,
   but I have not run it often enough to say it is always under 10 %.
5. A fire of about 0.1 kW can stop being a fire at all in the test (no group), so the ember test goes down to 0.15 kW.
6. After the last change to the look or the words, the FireScene and Fire tests gave 188 of 190. The two red ones: the crib (seed 1, known, CRIB-1)
   and an ember case at 0.1 kW (point 5, now 0.15). After that only the test file and the gate changed; I reran the 7 tests of this
   branch (7 of 7) and the gate, not all 190.
7. **The words are still empty now and then while a count is running:** 5 readings in the two walks (3 in the night one, 2 in the
   low-fire one), always marked "counting", with the look on the fire. Two are the first count after the load; three are later in the walk
   (22:38, 01:24, 13:03), on fires of 1.5 to 8.6 kW. How long each lasted is not measured. Not mended here: it is the count, not the look.

## What changed

- **a. The look** (e5ebcf15e, `FireScene/WoodFireLast.cs`): the angle is measured to the nearest hot wood, not to the fire's middle.
  It starts within 12 degrees and holds 3 degrees past that, so it does not blink at the edge.
- **b. The embers** (a6eb5e848, own commit): under 0.5 kW it says "Embers. Will not last.", and "Catching." when wood lies on them that
  will flame. Stand-in words: the wording is the director's, for the FIRE-STATUS card.
- The fire model, the heat step and the count itself are not touched.

## What was run

| run | result |
|---|---|
| Look, 720 looks each at 0.6 / 1.0 / 1.15 kW | new rule: no fire 0 / 0 / 0 times; old rule 0 / 184 / 248 |
| Embers fed at 0.4 / 0.2 / 0.15 kW | says "Catching."; flamed after 31.1 / 34.1 / 34.2 s |
| Edge test (no blinking) | passed |
| Build walk, night, 19 min | 52 word lines, "not looked at" 0 times, also where the earlier walk lost the words (1.2 and 0.6 kW) |
| Build walk, low fire, 19.6 min | "Embers. Will not last." and "Catching." both seen, from 0.50 down to 0.06 kW; the fed wood caught after 28 and 29 s; no errors |
| FIRE-STATUS gate, windowed | passed, 0 red lines (first run red, blind: point 3) |

The build walks were made with acba21bca; only the gate's one line came after.

## Merging

Trial merge with `survival/sleeper-1` @ fbb1c412a: clean. This branch does not touch `WoodFireRig.cs`, so Coder 3's `KeysOff` line stays.

Facts: `facts/tests.txt`, `gate_pass.txt`, `gate_blind.txt`, `walk_night.txt`, `walk_low.txt`.
