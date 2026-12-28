# Check: SND-RUN-1, corrected

**PASS.** My four notes are in, at `b31852a96`: the small change to `SwarmLife.Call`, the longer gap before he is free, step 7 of SND-RAID-1, and that the beats are not in the game yet. I read the changes only. The files did not change.

**For the Lead:** the steady beat of about 7 s in the run belongs to Systems.

**Not proved:** how it sounds, and anything in the game.

---

## Older check

### Check: SND-RUN-1, the run home with the core

**PASS WITH NOTES.** The wiring fits the code on `survival/sleeper-1`.

Checked at `b0191edc8`: the page, the files by meter, `SwarmSleeper.cs`, `SwarmLife.cs` and `Sfx.cs`. I did not listen.

1. **`Call` does not say which machines it called.** It only gives back how many (`SwarmLife.cs:122`). So step 1 needs a small change there, and the page does not say it.
2. **The free moment has a longer gap than the page says.** By the code the beats come 6, 13, 23 and 34 s after he takes the core. The next would come 14 s later, not 9 to 11. So he waits longer before he can be sure.
3. **It replaces a line of SND-RAID-1.** That page says for the escape "play `raid_leave` or nothing". This one says `core_quiet`. The older page should point here, or a coder finds two answers.
4. **The beat on his back is a sound that is not in the game yet.** The branch still plays the knock and the siren at every carried beat. SND-RAID-1 step 2 must go in first. "What we have and keep" reads as if it were there.

**Holds up:** 120 m for a call and 150 m to be free. Nothing is heard beyond 45 m. The siren runs at more than double speed for 3.5 s, all of it a held note. The new clips hold almost none. A dropped core calls nobody. Under the Watcher's raid a carried core is silent.

**For the Lead:** doubt 4 asks for a steady beat of about 7 s in the run. Each beat calls machines, so that changes how hard the run is. It belongs to Systems.

**Not proved:** how it sounds, and where machines really are in a run.
