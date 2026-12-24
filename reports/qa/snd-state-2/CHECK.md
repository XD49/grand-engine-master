# Check: SND-STATE-2 version 3, one man and no radio

**PASS WITH NOTES.** The sound at second 10 is found and is out. The demo leaves out some cues that changed.

Checked at `82220cdff`: the page, all 24 clips against version 2 and SND-STATE-1, and both demos by meter. I cannot listen.

1. **The demo does not play every cue, but the page says "Each cue plays twice".** It has 10 cues. Missing are heated off, oiled off, wet on and off, and sheltered on and off.
   - Heated off has changed since he heard it: the ticks are another recording.
   - `_02` and `_03` of sheltered and heated are in no demo now, because `demo_states_2.wav` is removed.
2. **"Every other sound is as he heard it, with one exception" (section 3) leaves out the added versions.** He has not heard versions 2 and 3 of sheltered and heated.
3. **His complaint is solved in this set only.** The page says so (con 3). The climbing breaths, fall gasps, hurt grunts and snow dive are still other people. No job for that is named on the page.

**Holds up:**
- In the old demo `state_oiled_on` starts at 10.2 s, and it is the only cue that starts near second 10.
- By my own meter, 21% of that clip has a voice-like pitch, and the new clip has 0%. Sound's meter says 37% and 4%. The direction is the same.
- Four clips changed since version 2: burning off, fed on, fed off and oiled on. The other 20 are the same files, as Sound says.
- I found the burning, frostbite, oiled and heavy cues in the new demo at the times in the table, within 0.1 s.
- The old set did mix six voices, by the page's own source list.
- The old clips are in no game branch on the server.

**For the Lead:**
- The card for the director should hold `demo_states_old_new.wav` (47 s).
- Who recuts the climbing, falling and hurt voices to the same man, and when, is open.

**Not proved:** that 516643 is what he heard, that all breaths sound like one man, and anything in the game. The page says it was found by measuring, and that his ears decide.

---

## Older check: SND-STATE-2, more versions and one man's breath

**PASS.** The clips can replace SND-STATE-1.

Checked at `d75e20948`: the page, all 24 clips and the demo by meter, the two new Freesound pages, and `Sfx.cs` on `survival/one-1`. I cannot listen.

1. **The board card still holds SND-STATE-1.** The page says so (con 2). If he judges that card, he judges clips that will not be used. This is for the Lead.
2. **Skipping comfort cues while the Watcher holds him is Sound's own rule** (rule 12). The page says so. It is not a decision.

Holds up:
- 3 versions each of sheltered and heated, on and off.
- The four wet and oiled clips, `sheltered_on_01` and `sheltered_off_01` are the same files as before, as the page says.
- Length, peak and loudness match the table for all 24.
- Three rows of the wind table, summed again by me, are within 3 dB.
- `Sfx` does pick among numbered files, and does count an old file without a number as one more version.
- 444726 and 624429 are Creative Commons 0. 444726 is described as one male breathing.
- Notes on SND-STATE-1, SND-WATCH-1 and SND-TAIL-1 are worked in at `6abbd5e6c`.

For the director: listen to `demo_states_2.wav` (54 s). Nobody has.

**Second read, `d0923e58f`: PASS.** Notes 1 and 2 are done. The demo is 72 s. I found heated off and all extra versions of heated and sheltered in it at the times on the page. The page now says that oiled off and wet are not in the demo, because they are the files he heard. The card should hold this demo.
