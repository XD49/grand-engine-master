# Check: SND-RAID-1, sounds for the first sleeper raid

**PASS WITH NOTES.** The faults in the game are real, and the wiring lines are right for `survival/one-1`.

Checked at `4838d6ac0`: the page, all eleven files measured again, the code at `1e017d397` and on `survival/env-1`. I cannot hear, so I say nothing about how it sounds.

**Your three questions:**
- **The wave cue is close to silent today: yes.** Sound falls in a straight line from 2 to 45 m, so at 42 m 7% is left. In the demo that part is hardly over its background. When he stands beside the sleeper, a wave that starts at 45 m or more is fully silent.
- **The siren overlaps: yes.** At the end it lasts about 7.3 s and the beats come 3.5 s apart, so three can sound together.
- **The lines are right on `survival/one-1`:** 266, 267, 285, 346, 359, 405, 422, `CrashWatchPatrol.cs` 229 and `SwarmLife.cs` 242.

**Closed at `c39563a7d`: notes 1 to 3.** The carried core plays the slow beat, chosen before the thaw is looked at. The page has the lines for both branches, and the 120 s. The slow beat on his back is Sound's choice, and the demo does not hold it.

**Notes:**
1. **The beat does not stop when the core is free.** The same two lines also play while he carries it, every 6 to 20 s, and when it lies on the snow. The thaw is then full, so step 2 would play `core_beat_late` each time. `core_take` has the motor running down just before. The page does not say what the carried core should sound like.
2. **`CueAt` and `RaidClock` are on `survival/env-1` only.** On `survival/one-1` it is `Cue`. After the merge the lines move: the cue to 308, the taking to 336, the blast to 397, the ice to 415.
3. **The thaw in the first raid is 120 s, not 180.** 180 is the normal setting. The raid of 20 Dec sets 120.
4. **"Nobody has listened" is the biggest gap,** and the page says it first.

**Holds up:** lengths, peaks and loudness of all ten clips, mono, 44.1 kHz, 16 bit. No clip starts or ends with a jump. Every beat is shorter than 3.5 s.

**Not checked:** the shares "voice-like" and "note", and the licences on Freesound.
