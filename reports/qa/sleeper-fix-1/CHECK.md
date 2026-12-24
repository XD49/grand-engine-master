# Check: SLEEPER-FIX-1, the six faults of the first play

**PASS WITH NOTES.** Five of the six faults are fixed and proved on seed 1. The black screen is guarded, not cured, and the page says so.

Checked at `70c76666c` (`survival/sleeper-1`), 24 Dec 2026.

1. **The black screen guard is proved for one bad frame only.** The probe writes NaN once (`CwProbeFix1.cs`, part 3). If the bad number came back every frame, the guard would put back the same warmth each time. The cold would then stop working and the picture could stay black. That case is not tested and not on the page.
2. **The page's story of the black screen does not match the play log.** Page line 8 says the fire "went down to embers". The play log `2026-12-24_20-08-46` gives 16.9 kW at 90 s and 16.1 kW at 100 s, and has no line about embers. The page does not say where it read that. In the row where warmth is NaN, the felt temperature is still a normal number, -3.0. Both facts belong in the search for the source.
3. **The first night is not measured without the rock bank.** The page says so. The decision is that the hull with a fed fire survives the night (`first-night-fire-and-shelter`). The night start of ONE-WORLD-1 depends on it. cw27, the hull gate, was not run again, and it tests the hull's ground at noon, not his warmth through a night.
4. **Coder 5's SleeperWorldGate is red on this branch.** The rifle is 18 degrees off the view, limit 12, 0.07 s into a turn. The page says so. No one owns the repair yet.
5. **The box stands at all three sleepers.** The decision names "the first sleeper raid". The page says "each ice block" but does not name the difference.
6. **A held patrol can still be lost.** Page line 28 says it is "made when he is back". `CrashWatchPatrol.cs` also needs `!late`, so if he comes back after the last spawn hour it never comes. If he comes back in time, it is made at the crash as he arrives, perhaps with the core on him. Neither is on the page.
7. **The cost of the rocks on the map is not given.** The map is read again each time it moves to or from a sleeper, with up to five rays per cell near a rock. There is no frame time for that moment.
8. **Two claims have no file.** EditMode "594 pass, 1 fails" has no result file in `fix1/`. "The same on two runs" for the SleeperWorldGate has one run.
9. **The box was tested by teleport, with the gate emptying his magazines.** The one walk with real keys died before the raid, and its lines do not mention the box.
10. **`fix1_seed1_4_ammo_box.png` does not show that the box stands clear of the ice.** It is drawn over the block's foot in the ice's own colour. The code puts it 1 m clear.

Holds up:
- No machine was inside the rock with the fix on (0 frames, 6 of 6 reached him). With it off, 6 of 6 went through (754 frames).
- The box fills him to 6 spare magazines, one at a time, and ends empty after 10.
- The clock reads noon after a new start.
- The rock bank is gone, in the log and in the still.
- cw22, 24, 25, 26, 28, 29 and 31 read PASS in their files.
- Forced things are written on all four stills.
- UI-BUILD-1 (`1374e4882`) and WALK-UNARMED-1 (`ea3c65c75`) each still merge into this commit without a text clash.

For the Lead:
- Coder 3 asks for one line in `FireScene/ColdBody.cs`. The cure needs your grant.
- Who repairs the 18 degree turn: Coder 5, or is the limit changed?
- Is the box at all three sleepers what you want, or only at the first?

Not proved: seeds other than 1, a raid of 40 at a rock, the first night, and the Alt+R key itself. cw22 to cw29 and the walk ran before the last two small changes.
