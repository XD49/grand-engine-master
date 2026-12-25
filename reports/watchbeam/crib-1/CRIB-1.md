# CRIB-1: the crib test, seed 1, "a pop over 3 cm: log 16 at 3.4 min"

Branch `survival/crib-1`. **It is a fault of the test, not of the game. No mend of the game is proposed.** The test is still red: the 3 cm limit is
untouched and the change below waits for the Lead.

## Weak points first

1. "A person sees the pile fall, not a jump" is my reading of four stills and the motion step by step. The flames are not drawn, the snow is flat,
   and nobody has watched it move.
2. **The cause is not proved.** The search gives 2d7372dbb (sure catch) as the first bad commit, but with the sure catch off (0 s) today's code
   still lets log 16 rise 3.0 cm. The Checker's own test, that commit with sureCatchS = 0, has not been run. The likely reading: when a log
   catches changes how the pile falls, and this fall happens to carry log 16 up.
3. Three runs before are the same to the byte, so a seed does not flip from run to run. There is no "after", as nothing in the game was changed.
4. The proposed rule has not been written or run. It could hide a slow push out of other wood that happens while a pile falls.
5. For some hours I took branches for thrown (6 ends faster than 2 m/s, up to 5.6 m/s) and tried a limit on the push. It did not work and was
   taken back. The throws were not real, see below.

## Seed 1, log 16

![before](stills/seed1_log16_1_before.png)
![during](stills/seed1_log16_2_during.png)
![after](stills/seed1_log16_3_after.png)
![wide](stills/seed1_log16_4_wide.png)

- At 203 s the upper part of the stack falls over to one side. Log 16 lies on two logs that tip, and rides up on them.
- It rises 5.2 cm in 0.50 s, at most 0.24 m/s, and goes 11 cm sideways. The middle of the rest of the pile falls 3.5 cm in the same time.
- 0.3 s later everything lies lower and further over. What one sees is a stack falling.

## The branches that looked thrown

The test's numbers go by a piece's two ends. When parts of it are ash they have no body and are not drawn, but the end is still counted there.
Counted on the wood that is left, **no pile of the five throws anything**: a real end rises at most 0.67 m/s (seed 4, branch 29), where the
old count said 5.6 m/s. That branch is a stub that tips over a log and falls; its weight only goes down.
(`facts/real_ends.txt`, `stills/seed4_branch29_2_during.png`)

This also means RiseWatch itself can count ash: a piece's middle is taken between its two ends, ash or not. Seed 1 is not such a case, log 16 was whole.

## What the 3 cm limit protects

A piece pushed up out of other wood, or bounced, with nothing to pay for it: that is what a person sees as a jump. It must stay.

## Proposed change to the test (the Lead decides)

A rise over 3 cm is not a pop only when all three hold, from its lowest to its highest:
1. it took 1 s or less and the rest of the pile fell meanwhile, by at least as much weight times height as the piece gained;
2. it never rose faster than 0.5 m/s (log 16: 0.24);
3. both are counted on the wood that is left, not on ash.

Everything else over 3 cm fails as now. The time limit matters: a burning pile always sinks, so over minutes the first rule would excuse anything.
Before it goes in it should be shown to still fail on a piece really pushed out (one log set inside another by the test).

## Facts

- `facts/five_piles.txt`: all five piles, every rise over 2 cm step by step. `facts/real_ends.txt`: the fastest real end of each.
- `facts/search.txt`: the test's results at the nine commits of the search. Seed 3 also failed once, at 62cea2067, before its later mend.
- `facts/trials.txt`: the trials with other least weights and pushes, and with the sure catch off. None is kept.
- The recording is `FireScene/Tests/CribStills.cs`, run by hand only. `WoodBodies.MinKg` and `ApartMs` are now named numbers with their old values.
