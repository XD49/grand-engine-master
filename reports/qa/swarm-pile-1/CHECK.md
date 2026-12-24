# Check: SWARM-PILE-1, corrections (raider coder)

**PASS.** All six notes are repaired.

Checked at `5ffc2a9da` on `survival/swarm-pile-1`: the page change, `early_lines.txt`, all 24 stills. No code changed since `0f1d1439e`. I ran no Unity.

1. Safe height: now about 2.8 m, marked as from the code.
2. "7 machines": now only for the back of the block (2.06 m); 10 above about 2.18 m; other sides not tested.
3. Raw lines: `early_lines.txt` shows the wall leak in 3 waves off and 1 on, and frames of 175, 264, 392 and 468 ms.
4. Stills: all 24 now say what the test forced.
5. Stick wall: both waves are shown and labelled.
6. The torn earth bank is on the page. Its cause is unknown.

**Still open, as the page says:** the machine through a standing wall, the ledge's two answers, the breaker past the wall on a long frame.

**For the Lead:** unchanged. The switch takes away the high ground the director liked on 20 December, so turning it on is their call.

## Older check

# Check: SWARM-PILE-1, the swarm climbs by piling up (raider coder)

**PASS WITH NOTES.** The switch is off by default and the off path holds in the code, but one safety number on the page is wrong.

Checked at `0f1d1439e` on `survival/swarm-pile-1`: the page, the code change since `a2bc0d1e3`, both raw logs, all stills. I ran no Unity.

1. **Weak point 4 has the wrong height.** The page says tops over about 3.3 m stay safe. The code stops lower, at about 2.8 m. `SlowReady` in `SwarmPile.cs` lets the top one over only if full steps of 0.64 m plus the 0.9 m reach get to the edge. Only 3 full steps fit in 2.4 m, so the limit is 3 x 0.64 + 0.9 = 2.82 m. Between 2.8 and 3.3 m a pile forms and nobody ever gets up. This is from reading the code; the bench tested no top over 2.06 m of pile.
2. **"It takes 7 machines" holds only up to about 2.18 m of climb.** Above that a third full step is needed, so 10 machines. The tested side of the block had 2.06 m to climb (`bench.txt`, the ice lines). That is 0.12 m under the line. The page tested only the back and does not say the count can change with the side or the snow.
3. **The proof for two lines is not in the raw files.** The machine through a standing wall (weak point 10: 3 waves off, 1 on), and the 175 to 468 ms freezes in the red D3 run. The files show only the later 0 of 4 waves, and the D3 line itself.
4. **The stills do not say what is forced.** He is placed on top, the walls cannot break, and nothing is written on the pictures. The page says it in weak point 8 and in the table, not at the pictures. The rule is that anything forced is written on the still.
5. **The stick-wall pictures are not of the stick-wall row.** The row is with gnawing paused (26.3 s). The page shows the `stick_*` stills, from a wave where they gnaw. The `stick_nognaw_*` stills are in the folder and not shown.
6. **The earth bank's face looks torn in `ledge_2_half.jpg` and `ledge_3_over.jpg`.** It is smooth in `ledge_1_start.jpg`. The page's list of what looks wrong leaves it out.

**The five points the coder asked about:**
- **Switch off = old behaviour:** yes, by reading. Each new branch waits for `pileOn` (default false; the one scene that stores it has 0), and the per-machine marks stay 0 with it off. The old build was not run beside it, as the page says.
- **D3 red once, then green twice:** the logs agree. The breaker tests one point ahead per frame, at about 12 m/s, so a long frame can jump a thin wall. The guess fits the code. It is still not proven.
- **Ledge, two answers:** the logs agree: 9 up in the full run, none in 3 of 3 alone. Cause unknown.
- **Through a wall without a pile:** not solved, see note 3.
- **Machine counts:** one wave each, as the page says. 7 is the least the steps allow at 2.06 m, so 5 and 6 failing is no accident.

**Holds up:** both bench tables match `bench.txt`. The old checks have one red line in seven runs. The try was ordered with the switch off, bench only (park add 154), and that is what it is. A trial merge into `survival/sleeper-1`, `survival/raidlight-1` and `survival/hud-sleeper-1` gives no conflict.

**For the Lead:** on 20 December the director named high ground with ammo near as what is "very nice". This switch takes that safety away, so turning it on is their call. The page does not remind them of it.

**Not proved:** how it looks in motion, him climbing up by himself, a real player shooting at it, co-op.
