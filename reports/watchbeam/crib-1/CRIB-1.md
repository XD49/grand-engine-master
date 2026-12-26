# CRIB-1: the crib test and the "pop over 3 cm"

Branch `survival/crib-1`. The stricter rule the Lead asked for is built. It hides no real push out, **but the test is still red**: seed 1 is now
green, and seeds 2 and 4, green before, are red. The rule is not taken as it stands. The game is not changed.

## Weak points first

1. **Seeds 2 and 4 are red and I cannot prove they are harmless.** They do not look like push outs (table below), but every number I tried
   either lets real push outs through or keeps these two red.
2. **The last idea failed.** A piece pushed out of another gives depth back as it rises. Real push outs gave back 2.0 to 3.4 cm; the two branches
   2.3 and 5.1 cm. They overlap. I stop here rather than fit a rule to two branches.
3. **The cause of seed 1 is only partly known.** The Checker's own test, 2d7372dbb with sureCatchS = 0, still lets log 16 rise 3.0 cm (4.9 cm with
   15 s). The sure catch makes the rise bigger; it is not the whole cause. The sure catch stays as it is.
4. "A person sees a pile fall, not a jump" (seed 1) is my reading of four stills and the steps. "Not a fault of the game" is likely, not proved.
   Nobody has looked at the two branches of seeds 2 and 4 at all.
5. The push outs are made up: logs set 5, 6 and 8 cm inside each other on flat ground.
6. The final code ran the five piles once. Its rule is the same as the run before it, and the two agree.

## The rule as it is now (`FireScene/WoodRise.cs`, used by the crib test only)

A rise over 3 cm is let off in two cases, both counted on the wood that is left, not on ash:
- **carried by a falling pile:** 1 s or less, never over 0.5 m/s, and the rest of the pile fell by at least as much weight times height;
- **a tip:** one end stays down while the other goes up.

And in both cases only if the piece sat **no more than 1 cm inside another** as it rose. This changes tips too, which the first page did not
say: without it 12 of the 36 push outs were let off as tips.

| 36 push outs, some while other logs fall | let off |
|---|---|
| the rule as first granted | 23 |
| with the 1 cm limit, tips too | **0** |

All ten proofs pass, the Checker's among them: a push out while other logs fall is a pop. The old known pop (62cea2067) is
still red, on seeds 1, 2 and 3 (`facts/old_pop.txt`).

## The five piles

| seed | before | now | |
|---|---|---|---|
| 1 | red | green | log 16, 5.2 cm; carried by the falling pile |
| 2 | green | **red** | branch 22, 5.2 cm: 0.2 cm inside as it began, got deeper to 3.4 cm |
| 3 | green | green | |
| 4 | green | **red** | branch 30, 5.4 cm: one end up 10.8 cm, the other 0; 0.1 cm inside as it began, 1.7 cm for a moment |
| 5 | green | green | |

In a real push out the piece is deepest at the start and comes free. These two begin almost free. That is why I doubt they are push outs, and it
is not proof: some of the made-up push outs also read 0 at their very first step.

Nothing is thrown on any seed. The six "thrown" branches of before were a fault of the count, which went by ends that were ash.

## For the Lead to decide

- **My pick:** leave the crib test on its old rule, seed 1 known red, and keep WoodRise beside it. One known red line, no real pop hidden.
- Or take the strict rule: seed 1 green, seeds 2 and 4 known red until someone has looked at them.
- Either way I can record the two branches as I did log 16, so that a person can judge them.

## Also changed, and not

- `WoodBodies.InsideOf(piece)`: a new function that only reads how deep a piece sits in others. For the tests; the game does not call it.
- `Fire2RestGate` and `RiseWatch` are untouched and still go by the old rule.
- `WoodBodies.MinKg` and `ApartMs` are named numbers with their old values.

## Seed 1, log 16

![before](stills/seed1_log16_1_before.png)
![during](stills/seed1_log16_2_during.png)
![after](stills/seed1_log16_3_after.png)
![wide](stills/seed1_log16_4_wide.png)

At 203 s the upper part of the stack falls over to one side. Log 16 lies on two logs that tip, and rides up on them: 5.2 cm in 0.50 s, at most
0.24 m/s. The middle of the rest of the pile falls 3.5 cm in the same time. 0.3 s later everything lies lower.

## Facts (`facts/`)

- `push_outs.txt`: the proofs and the 36 push outs. `five_piles_new_rule.txt`: the piles now. `checkers_test.txt`: sureCatchS 0 and 15.
- `same_runs.txt`: the runs that are the same to the byte.
- `five_piles.txt`, `real_ends.txt`: before. The "at most 0.67 m/s" of the first page is only for the pieces in `real_ends.txt`; seed 1 branch 30
  reaches 0.8 m/s in `five_piles.txt`, which may count ash. The 2 m/s count covers all pieces and finds none.
- `search.txt`, `trials.txt`: the search and the trials; none is kept.
