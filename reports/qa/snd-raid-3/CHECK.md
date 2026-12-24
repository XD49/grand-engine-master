# Check: SND-RAID-3, the six repairs

**PASS.** All six points from the last check are on the page and on the clips.

Checked at `8672f4d3b`: the page, and a picture and the peak of all 19 clips in the folder on the home PC (00:18). Newest park note: add 169.

- The four siren clips say "together with its pulse". Clip `both` says the later siren is a proposal.
- "You got away" says it is not in the Watcher raid.
- All 19 peaks lie between 0.68 and 0.73, measured in the finished clips. The page says 0.70.
- The thaw and ice-off clips name the Knocker, and say that the first sleeper is now the charger.
- The slow and fast thaw forms, and the source of the quote, are on the page.

**For the Lead:** the board card still needs the corrected clips. Sound says you have the list of 8.

**Not proved:** how it sounds. I measured and did not listen. I did not look at the board.

## Older check

# Check: SND-RAID-3, the second round of raid sounds

**PASS WITH NOTES.** The files, counts and pairs are right. Three lines need correcting, because the director reads them as he picks.

Checked at `c5eb1b781`, 25 Dec 2026. I measured every file. I did not hear any of them.

1. **The siren line is not what the game does.** The four siren clips say the siren comes "right after its pulse". In the game (`SwarmSleeper.cs`, `Pulse()`) the pulse and the siren start at the same moment, on every beat. The clip shows a proposal and must say so.
2. **"You got away" is not heard in the Watcher's raid.** `Escape()` runs only when the Watcher's raid is off (`GazeCalls.cs` line 38 turns it on). Neither the page nor the clip says so.
3. **Weak point 9 is not true.** It says every clip is raised to the same peak. The LAST clips peak at 0.58 (ice off), 0.68 (pry) and 0.65 (take). The NEW clips peak at 0.70. For ice off and take, the new sound is also louder over its loudest 0.4 s (0.21 against 0.19, 0.27 against 0.20). The louder one can win for that reason alone.
4. **The thaw pictures show the Knocker.** The first sleeper is now the charger (`board-answers-12-24-night`). The page says the stills are from last round, but not that they show the wrong machine.
5. **A picked thaw is one loop.** Last round had a slow and a fast one. The page says early and late forms are still to come for the pulse, but not for the thaw.
6. **The quote "No sound is good enough yet" has no source.** The record of his answer is "no to all four". Give the source or take the quotation marks off.

Holds up:
- 14 sounds and 19 clips, as listed. The measured table matches my numbers.
- Every LAST clip holds last round's file, and every NEW clip holds its own.
- "Left as they are" is complete against last round's 15 sounds.
- The loop joins are smaller than the sounds' own steps, so no click is expected.
- The late beat of 3.5 s is the game's number.

For the Lead: the siren clips are already on the board card. The card needs the same correction as point 1.

Not proved: how any of it sounds, on speakers or a phone.
