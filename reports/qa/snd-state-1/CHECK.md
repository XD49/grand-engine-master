# Check: SND-STATE-1, a sound for each state coming on and going off

**PASS WITH NOTES.** The director can listen now. Fix notes 1 to 3 on the page before a coder wires it.

Checked: the page, all 16 clips and the demo by meter, all 20 Freesound pages, and the wiring against `Sfx.cs` and `LoopSfx.cs` on `survival/one-1`. I cannot listen.

1. **Two wiring rules cannot be done with today's sound code, and the page does not say so.**
   - Rule 6 asks for no pitch change on five states. `Sfx.Shot` always changes the pitch by up to 6%, and no setting turns it off.
   - Rule 8 asks to stop `shiver`. It is played as a one-shot, and `Sfx` has no way to stop one.
   - Both need a small code change. The page should list it.
2. **An "off" cue can play without its "on" cue.** Rules 2 and 4 skip the "on" of a good state. No rule then skips its "off". He could hear the wind come back without having heard it stop.
3. **The rules do not say which group an "off" cue is in.** `state_wet_off` is good news from a bad state. `state_heated_off` is bad news from a good state. Rules 3 and 4 treat good and bad cues differently, so the coder must guess.
4. **`state_fed_on` also gets lost in a blizzard.** The page's own table gives it +0 dB at best. Con 7 names only `state_wet_off` and `state_fed_off`.
5. **Five rows of the blizzard table are not at the volume used in the game.** The "off" cues of the bad states are measured at 1.0 but wired at 0.7 or 0.8. In the game they are 2 to 3 dB lower. `state_wet_off` then falls to about level with the wind.
6. **Cold and hot food share one sound.** SYS-STATE-1 gives them different effects and signs. The page does not say that the sound is the same.
7. **The demo is 42 s,** not 43.

Holds up:
- All 16 clips exist, mono, 44.1 kHz. Length, peak, loudness and share of low sound match the table.
- My own sum over the blizzard gives the same picture, within a few dB. All five bad "on" cues are 12 dB or more over the wind in at least one range.
- All 20 Freesound pages show Creative Commons 0 today.
- The order of danger matches SYS-STATE-1.
- Faults come first, and "not listened to" and "not in the game" are stated.

For the director: listen to the demo. The list of eight states is still a proposal.
