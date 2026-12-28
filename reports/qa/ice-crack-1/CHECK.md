# Check: ICE-CRACK-1, thin ice warns, then breaks under him (Coder 4)

**PASS WITH NOTES. The Lead's first two mends are shown on seeds 1 and 2. The third, the long walk gate's last line, is written and not run. I found no bug that must hold the merge.**

Checked at `097c00b36` (game code `88bbb87f0`), 28 December, park read to add 502. I read the page, the ice and swim gate outputs, both long walks, the code change against `df697dd3f` and how the ice gate measures. I opened all ten stills. I ran no Unity.

1. **This is not yet the ice rule the director approved, and the page does not say so.** It lists the limits, but not that they differ from a decision.
   - Approved (`SYS-ENV-1.md` lines 70 and 86 to 93, memory `ice-and-wet-decisions-12-15`): ice breaks under load, any body counts, his pack counts, axe and shovel break it, and a hole freezes over in one night.
   - Built: only he breaks it, by thickness alone, his pack changes nothing, and holes never freeze over.
   - The Lead ordered only a crack and a warning now, so this is not a fault in the work. The page should name what is still owed.
2. **"If he turns back at the crack at once he stays dry" rests on one try at one place on each seed.** The gate turns him in the very frame of the crack.
   - One frame later (1/30 s) he got wet at the seed 2 place, on `0a32c4f33`.
   - A person needs longer than one frame to react. So at that place a player would most likely get wet.
   - The page says it is tight. "At once" should say "in the same frame". The times are stand-ins and the director's to judge.
3. **Mend 1 changed the crack rule, not what holds his body up.** Between `729dfe0b8` and `88bbb87f0` only `ThinIce.cs` and a measuring function in `GroundData.cs` changed in the game code. The ground's collider and his walking code did not.
   - So the 23 to 27 cm in the table is how far the crack rule still counted him as on ice. It does not show that he stood there.
   - The collider now measures 0 cm past the drawn ice. It was not measured on the old code.
   - The 17 to 36 cm his body hangs over the edge was not measured before the mend either.
4. **The creak is a wood sound.** `ThinIce.cs` plays `wood_crack` at a lower pitch for each creak. The page says nobody has listened, but not that this sound is a stand-in.
5. **The first step onto ice under 6 cm is shown only FORCED,** by switching the rule on under his feet. The long walk with 5 breaks and 0 creaks is on the old code and was not run again.
6. **The new test for a hole that leaves the window and comes back (`AHoleInTheIceComesBack`) has no result on the page.** It is not said whether it was run.
7. **The swim gate was changed in one more way than the page says.** When he climbs out over ice he now walks 8 m on, not 2 m.
8. **On three seed 1 stills there is a round white glow on the water** (`1_crack_start_view`, `1_crack_looking_down`, `1_hole`). Seed 2 has only a faint puff in the same place. The page does not mention it, and I do not know the cause.
9. **Small:** the page says 24 checks on each seed. Each file has 26 lines marked ok.

**Holds up**

- Both gates pass on both seeds with no red line: ice, and swimming with 91 and 42 checks.
- Carried ice ends at the drawn ice at all 12 edges, and at every 10 cm within 45 m of the start place.
- FORCED onto thin ice: creak after 0.03 s, crack 0.3 s later, break 1.2 s after that, on both seeds.
- No thickness and no break time was changed, as the Lead ordered.
- The red run on `0a32c4f33` is kept, and its causes fit the files.
- The long walk table matches its two files.
- The stills carry the FORCED line. The page owns up that the line leaves out that he lets go of W.

**Not proved**

- A window run, the sounds, saving and loading a hole, and the long walk gate's new last line.
- The merge. The play branch (`301394861`) clashes with it in `CwProbe.cs`, a gate file. Both ice gates should run again on the merged commit.

**For the Lead**

- When this goes in is yours: before or after the first play. Nothing I found decides it.
- For the director later: how much time he gets to turn back at the crack (point 2).
