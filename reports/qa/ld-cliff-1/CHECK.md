# Check: LD-CLIFF-1 v2, the first cliff line

**PASS.** All notes are fixed at `d488bef1f`. It can go to the director as a proposal.

Checked: the page, the redrawn `cliff_ways.png`, and `cliff_coal.py`, which I ran again.

- Bare hands now cost about 13 stamina on the page and the picture. The gear numbers are from CLIMB-1e.
- The clash with his wish of 14 Dec is fault 1 and question 1.
- First coal (added at `374f0870f`): 0.2 / 0.7 / 0.6 km² is the same in my run. **On seed 2 it depends on the guess of 16 degrees:** at 10 degrees only 0.01 km² is left. The page names the guess, but not this.

For the director: the page's three questions. The closed line is not decided.

---

## Older check: LD-CLIFF-1, the first cliff line

**PASS WITH NOTES.** The land numbers are right. Fix the bare-hand stamina, and show the director the clash in point 1 before he answers.

Checked: the page and its five pictures at `1ef72e45e`. I re-ran `cliff.py` and `cliff_more.py` on the same land data. I compared the climbing and fall numbers with Coder 6's reports and the settings on `survival/one-1`.

1. **A closed line clashes with an older request of the director, and the page does not say so.** On 14 Dec he asked for "a flatter bare mountain foot you can simply walk up from the start (not every way out through a valley)" (terrain-direction-12-14, "the one firm ask"). With this line, the nearest walk up is a gate 7 to 9 minutes away. The request is about the old test terrain. On 17 Dec home moved into a valley, so I cannot say if it still holds.
2. **"One way on foot always stays open" is not a decision.** I found it only in LD-GEN-2, which is the Level Designer's own proposal. I found no 16 Dec note that says it. The page calls it "the older rule". It should say "my rule".
3. **Bare-hand stamina is about double the real cost.** The page and `cliff_ways.png` say about 25 of 100 for 25 m. The game's settings give 0.5 for each metre of height, so about 13. Coder 6 measured 3 of 100 for 6 m at 55 degrees (`climb2B_gate_on.txt`, line 4). The code's default is 1 a metre, but the settings file overrides it.
4. **"99-100% of the land above can still be walked to" is only for walkable ground within 2 km.** The script also prints the share of all land above: 90 / 93 / 91%. That number counts steep rock too. The page should say which land it means.
5. **The gear numbers come from an older test.** The newest is CLIMB-1e: a full bar is 12.0 m, not 12.9 m. A 6 m wall costs 35 to 48, not 35 to 47. In a blizzard it costs 50 to 91, not 49 to 89.
6. **"A fall to the shelf below" is not proved.** 6 m does cost 50 health. But nobody tested that he stops on a shelf 2 or 3 m deep. From a 57 degree face he tumbles, and the game counts the whole height he loses. The picture says "a fall costs half his health, not his life".

Holds up:
- Every number I re-ran matches: distances, line length, cliff heights, gates, hand ways, walking times, minutes saved, the Watcher, the view, the streams and the second line.
- Fall hurt: 10 at 2 m, then 10 more for each metre. So 6 m costs 50 and 8 m costs 70. Snow deeper than 0.3 m halves it. The director decided only the 10 at 2 m. The rest is the Lead's.
- Bare hands to 60 degrees and gear above that is decided. Colder with height, 0.06 degrees a metre, is in the settings.
- Faults come first, the still is described as a Blender picture, and the guesses are named.

For the director, besides the page's three questions: must there still be a way to simply walk up from the start, or may a closed cliff line replace it?
