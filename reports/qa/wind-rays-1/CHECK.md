# Check: WIND-RAYS-1, two ordinary saves with all their wood

**PASS WITH NOTES.** The missing run is made, and every number in the new tables agrees with the logs. The notes are about what the two saves stand for.

Checked at `d5d6526b7` on `survival/wind-rays-1` (compare only, not for merging): the page, the code change and all six new fact files. I ran no Unity.

## Findings

1. **day_0 is a night of about 14 places, not of 30.** The game as it is asked again 299 times. 235 of those asked 13 to 15 places, and 19 asked 30 (`r3_day_0_run1.txt`, "places in a step"). The page calls it the save "with 30 places" and does not say that the number falls. So it shows less than it seems about a whole night with 30 places.
2. **The answer is still not tested where it is close.** It turned once in each night, and asking in every step also gives the same 120 answers. The page says this itself. The one older case on the edge of dying had 3 places at most.
3. **"The wood and heat are the same in all three" is not exact for day_0.** Run 3 differs a little from runs 1 and 2: 4830 places asked against 4829 in the "1 s later" copy, and a mean heat difference of 0.137 against 0.138 kW. It changes nothing in the tables.
4. **The proposed "places / 20" is a calculation.** The page says it is not built and not run. No worst step or oldest answer is known for it.

## Holds up

- The rays' worst step falls from 8.7 to 9.2 ms to 3.7 to 4.4 ms on day_0, and from 18.9 to 25.9 ms to 9.1 to 10.8 ms on day_16.
- On day_16 two a step falls behind: 24 to 26 places in one step, 149 times (95 + 50 + 4), with answers up to 4.0 s old.
- The same answer at 120 of 120 counts on both saves. Wood differs by at most 0.016 kg, heat by at most 3.5 kW for a moment.
- The first step after a load asks every place at once in each way.
- The fire never went out in either night. All the wood he does not hold is copied: 96 and 93 pieces.
- With the switch off, the game's answers are as before. The only new line in the game's code there keeps the age of the oldest answer.
- The older notes are worked in, and the old ruling's leftover phrase is gone.

## Not proved

- What two a step does in a real play. This is copied wood in a tester build, and the page says so.
- Any gain at the first step after a load. There is none in these runs.

## For the Lead

- You ruled in park add 316: take it as places / 20 a step, never under 2, if no answer is older than 2 s.
- **As worded, these logs already fail that condition on day_0.** 30 places / 20, rounded up, is 2 a step. That is the very setting run here, and its oldest answer was 3.3 s old in all three runs. So either the rule or the 2 s limit has to change.

---

## Older check

### Check: WIND-RAYS-1, the corrected page

**PASS as a page.** All the notes are worked in, and the wrong line on ordinary fires is taken back at the top.

Checked at `6d7457013`. Only the page changed since `7c4c30dc6`. No new run was made.

1. **One line under the ruling is still from before.** The switch stays "for the day wide wood burns in real play". The top of the page now says that wood lying about the camp is enough.

**Not proved, and the page says so:** what two a step gains in an ordinary save, and that it keeps the answer with 28 to 31 places and a fire that burns.

**For the Lead:** still open: does "not taken now" stand, and is the missing run wanted (all the wood of a real save, with a fire that burns while the wind turns)?

---

## Older check

### Check: WIND-RAYS-1, the wind rays spread over the steps

**SEND BACK.** "Ordinary fires gain nothing" is not true of the game. The test left out most of the wood that the game asks about, and the Lead's ruling rests on that line.

Checked at `7c4c30dc6` on `survival/wind-rays-1` (compare only, not for merging): the page, the code and the seven fact files. There are no pictures in this job. I ran no Unity.

1. **The cost of ordinary play is measured on too little wood.**
   - The game asks the rays for every piece of wood in the fire model that he does not hold, burning or cold, near or far (WoodFire.cs:301).
   - The test copies only the wood within about 4 m of the biggest fire (RaysCompare.cs, `reach`). That is 16 pieces, and 3 or 4 places in one step.
   - Coder 2's own SNOW-EDGE-2 measured two ordinary saves after a load, with all their wood. There it was 28 to 31 places in one frame, 3.8 to 7.8 ms, again every 2 s (its `fire.txt`; 96 and 67 pieces). This beat is why the job was ordered.
   - Those saves are far closer to the "wide pile" row (41 places, 11.7 ms) than to the ordinary rows.
   - So wide *burning* wood is not needed. Wood lying about the camp is enough.
   - The page does not name SNOW-EDGE-2 or the difference.
2. **"Same answer" is tested at two moments only.** Between them the shelter hardly changes, so spreading has almost nothing to get wrong. The wind turns once, at 200 s, and one wall goes up, at 400 s. Asking the rays anew in every step gives the same answer in 60 of 60 counts in all runs, and the same wood within 0.002 kg.
3. **Where spreading makes places wait, there was no fire to test.** With 3 or 4 places, two a step makes a place wait about one step. On the wide pile places wait longer, but that fire had 0.48 kW at 180 s, before the wind turned, and was out by 240 s. The page says this of the pile. It does not say that no run has both a burning fire and many places. Such a run is what the 28 to 31 places of real play need.
4. **The "1 of 60" for scale is one special moment.** That count is at 200 s, the very step in which the wind turns (`r2_thin.txt`). It does not show how often the answer would differ in play.
5. **The first 3 s of each run are left out of the cost** (`i > 30` in the code). The page does not say so. All places are asked at once in the first step, with or without spreading.
6. **The worst times are for the rays alone.** The whole step at its worst was 11.9 ms against 5.3 ms on the wide pile. On night_clean with 13 logs it was 3.9 ms as it is and 7.9 ms with two a step. One run each, so that is no proof against it, but it is not on the page.
7. **The burning wall (5 to 12 places) and the 5 x 5 m building (36 places) are worked out, and the page says so.** They leave out the other wood in the world, which is asked for in the same step after a load.

**Holds up:**
- Every number in both tables agrees with the logs.
- With the switch off, the code does what it did before. The heat step is not touched.
- A place never asked before is always asked at once.
- The weak points on the page are true: the pile went out, night_16 says nothing, one a step falls behind and then asks 22.

**Not proved:** that two a step gives the same answer with 28 to 31 places and a fire that burns.

**For the Lead:** you ruled "not taken now" because ordinary fires gain nothing. The measured saves say otherwise: 4 to 8 ms in one frame every 2 s after a load. Does the ruling stand with that known?
