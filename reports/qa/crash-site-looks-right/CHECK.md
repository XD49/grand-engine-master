# Check: the crash site looks right, and the rocks sunk (Coder 3)

**PASS WITH NOTES.** Hulls, drifts and rocks do what the page says, and the gaps come first. But the hull night was not run again after his place and the fire moved, and the lock times on the rocks page are not from the committed run.

Checked at `f183e8990`: both pages, the code change, all fact files, and 27 stills. I ran no Unity.

1. **The hull night was not run again, and the page does not say so.** The decision is "Hull alone freezes, fire alone freezes, hull and fed fire survives" (DECISIONS line 144).
   - Its last runs are from 22 December (`facts11…`, `facts12…`, `facts13a_night…`), with the old places.
   - Since then the hulls lean, the fire stands on other floor, and his place is picked by other rays. On seed 2 the fire is in another hull (Mid, it was Nose).
   - The old logs gave his shelter there: 0.86 on seed 1, 0.99 on seed 2. No new number is given for any seed.
2. **15 of 21 lock times on the rocks page do not match the files of the same commit.** On seed 1 all seven differ.

   | Seed 1 | A | B | C | D | E | Low_A | Low_B |
   |---|---|---|---|---|---|---|---|
   | Page | 2.7 | 2.8 | 2.8 | 2.9 | 2.8 | 2.8 | 2.9 |
   | `facts28rocks_seed1.txt` | 2.8 | 2.9 | 2.6 | 2.4 | 2.5 | 2.6 | 2.4 |

   Seed 2: B, C and E differ. Seed 3: A, C, D, E and Low_B differ. The gate still holds. This was note 1 of my last check too.
3. **The night stills show a cold number that is not his by the fire.** They read "feels like -16" or "-17" with no fire line.
   - The bot leaves his body on the snow bank outside, and only the camera goes into the hull (`CwProbeHull.cs` lines 97 to 128).
   - On a card this looks as if the hull fire gives no warmth. The old logs have him at about 17 to 23 degrees there.
   - The noon stills inside have the same fault.
4. **The hull fire looks wrong on seeds 1 and 3.** `hull_seed1_inside_by_fire.png` and `hull_seed3_inside_by_fire.png` show a few thin red lines on a black floor, and no wood. Seed 2 shows a real fire. The page does not name it, and says seed 1 and 3 can go to the board.
5. **The shelter limit cannot be judged by the old measure.** The spot it calls best, in the Mid hull, gives his real body a shelter of 0.37 and -24.0 degrees in a blizzard (`facts6_seed1.txt`, "the best hull spot"). The page leaves that line out. The same line was 0.90 before. For his body's rays there is no "before" number, so "holds" for Mid and Nose is shown only by the old measure. Seed 1 only.
6. **The failed line on seed 2 is not explained.** The page quotes "did not catch". But that is the right answer in this test: a stick set beside the fire must not catch. So something else failed, and the bad run's log is not in the folder. Please keep it, as you did for the slow "found".
7. **The rock drifts read as separate plates.** On `rock_seed1_CoverRock_A_noon_watcher_side.png` and `rock_seed2_CoverRock_C_noon_watcher_side.png` a flat disc with its own edge lies in front of the rock. The page says "squeezed to fit", not that it shows. The look is for the Lead and Art.
8. **One line is out of date.** "Which side the seen part lies on was not looked at again", but the new files say it: the Watcher's side, and also 0.1 m² on the far side at rock B on seed 1.

Holds up:
- The table of hull numbers, the 23 solid drifts, the bare floor and the steep faces match the files on all three seeds.
- He stands on the nose bank on all three seeds, and the stills show it. My old notes on the crash site are closed.
- The drifts are not in the wind rays, so they do not cause the Tail's change.
- The hidden ground and the overhang table match.
- cw22, cw24, cw25 and cw26 say PASS in their files.
- FORCED stands on every noon and night still I opened.
- Seed 2's slope is told plainly, and the still shows it.

For the Lead:
- The Tail at 0.63 is more shelter than before, not less. Whether that is fine is yours to say.
- Seed 2: the site lies on 17 to 27 degrees. That is a placing question for the Level Designer's crash rule.
- I would not put the night stills on the board before note 3 is fixed.

Not proved: walking up a bank by the keys, "one fire lights the walls" (by eye), and the shelter on seeds 2 and 3. The page says the first two.
