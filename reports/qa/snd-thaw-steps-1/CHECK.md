# Check: SND-THAW-STEPS-1, corrected

**PASS.** My three notes are in, at `b31852a96`. Step 3 is now the loudest by its volume: 0.8, 0.85 and 1.0. The old crack goes in both places, lines 397 and 415. I read the changes only. The files did not change.

**Not proved:** how it sounds, and anything in the game.

---

## Older check

### Check: SND-THAW-STEPS-1, the ice comes off in four steps

**PASS WITH NOTES.** The four moments fit Art's four ice models, and none of the clips is a crack.

Checked at `64f6b4a6a`: the page, the files by meter, and `SwarmSleeper.cs` on `survival/sleeper-1`. I did not listen.

1. **"Every step is bigger than the one before" holds for length, not for loudness.** The measured loudness is 0.117, 0.127 and 0.119. So step 3 is quieter than step 2, and all three play at the same volume.
2. **The old crack must go in two places at 100%.** The game plays `ice_crack_big` in `IceOff` (line 415) and again in `Blast` (line 397). SND-RAID-1 step 3 has both, with older line numbers in its text. This page only points there. If one stays, he hears the lake's crack.
3. **"6 times" for step 3 depends on how it is measured.** I get 11 to 15 times, and 42 to 187 for the lake's crack. The conclusion stays the same.

**Holds up:** 25, 50, 75 and 100% are the points where Art's models change. Lengths, peaks and loudness are right. The con about the jump in one frame is honest.

**Not proved:** how it sounds, and that a step is heard through a wave of machines.
