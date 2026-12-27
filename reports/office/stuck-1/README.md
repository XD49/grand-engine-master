**Answer: no. With plain W held (no jump, no side step) he does not stick near (23, -133): 0 of 20 walks, 10 with a log in his arms and 10 with empty arms, all arrived at the bench.** What he meets there is a short steep bank at x ≈ 20–21. He climbs about 1.3 m on ground at roughly 46–54° (normal y 0.59–0.70; his slope limit is 55°). He slows to 0.02–0.3 m/s for 1–2 s and walks on by himself. A player holding W gets over it without help. The cw40 bot's stucks at that spot came from how the bot walks, not from anything that holds him. Per the order, I stopped here: no mend.

STUCK-1, Office Coder, 2026-12-27.
- Branch `office/stuck-1` from survival/sleeper-1 at **2325412b8272af8ef41adc64f748904a4f7bc3b7**.
- Seed 1, batch `-nographics`, Unity 6000.6.10f1, one Unity at a time.
- Gate code only: a new probe `CwProbeStuck.cs`, plus one dispatch line in `CwProbe.cs`.

## How it was run

`-cw40 -cwStuck1 [-cwStuckTree] -cwSeed 1`: the cw40 world start, then this probe instead of the clothes run.
- **Clock and cold:** set to 12:00, and the cold body held so he can't freeze. Warmth plays no part in the walk.
- **Each walk:** he is placed on the line, takes a 1.0 m x 11 cm log into his arms with F (or not), then holds W. The camera is steered at the line's end near the bench, as a player steers with the mouse.
- **What is logged:** every 0.5 s within 6 m of the spot, or whenever he is slower than 0.5 m/s:
  - his position and speed, and whether he is grounded
  - the last thing his CharacterController touched sideways (`OnControllerColliderHit`, ground under the feet left out)
- **Stuck rule:** a stuck is less than 0.3 m moved in 3 s. After one, W stays held 20 s more to see whether he gets free by himself.
- **His controller:** radius 0.35 m, height 1.80 m, step 0.30 m, slope limit 55°.

Two sets of lines, each walked 5 times carried and 5 times empty, at side offsets 0, +0.8, −0.8, +1.6 and −1.6 m:
- **A:** 28 m out on the line from the bench (about (11, −129.5)) through the red runs' spot (23.2, −133).
- **B (`-cwStuckTree`):** 40 m out on the line from the tree cw40 fells second to the bench. That is the standing tree nearest the bench by the gate's own rule, at (112.4, −122.0), 102 m from the bench. Line B passes 4.4 m north of the spot. So the red runs only reached the spot because the bot steered off its straight line.

| Set | Carried | Empty | Time per walk | Slowest near the spot | Stuck for good |
|---|---|---|---|---|---|
| A (through the spot) | 5 arrived | 5 arrived | 18.9–20.6 s | 0.01–0.16 m/s, for 1–2 s | 0 |
| B (the far tree's line) | 5 arrived | 5 arrived | 25.1–27.0 s | 0.02–0.52 m/s | 0 |

## What he touches there

- **The bank: `Chunk 8,7` ground (MeshCollider).** Side contacts with normal y 0.59–0.70 at x ≈ 20.0–20.9, z −131.7 to −133.9. He rises from about y 14.5 to y 15.9 there. The slow samples (shown as orange circles in the plot) all sit on it, and he always went on within about 2 s.
- **A charred snag:** `Charred stand (CW-13a, stand-in look)/charred snag 7 cm x 1.7 m` (CapsuleCollider), at about (19.9, −132.4). On 3 of the 10 set-A walks he brushed it after the bank. It slid him sideways, never stopped him.
- **At the red-run stuck points** (22.2–23.7, −129.8 to −136.3), plain W walked at normal speed on every line that crossed them.

## Why the cw40 bot stuck there (from its code, not proved by a run)

The bot's walker (`CwProbeWalk.cs:79-118`, `Go30`) does not hold W the way a player does:
- It holds W only while the view is within 50° of its heading (12° when near).
- It keeps to the straight line from where it set out, picking side angles (`Pick30`).
- It counts a stuck after 3 s under 0.3 m, then jumps and turns 60° aside.

On the bank, slowed to 0.02–0.3 m/s, those rules can trip and turn it along the slope. Its "touching" list is a 0.75 m probe, so it also names his own carried log's colliders (`Hold (hosted)/log`, `body keep-out`). That is why they appeared in the red runs. If home wants the bot fixed, the place is `Go30`'s stuck handling on slow climbs. That is gate work, not ordered here.

## Plot and stills

- Stills could not be made: `-nographics` can't render, and the GPU needs XD MAN's OK.
- Instead, `topdown.svg` plots the logged positions near the spot: blue = carried, green = empty, orange circles = slower than 0.3 m/s, small brown dots = bank contacts, red dots = snag contacts, red X = the red runs' stuck points.
- `plot_topdown.py` redraws it from the logs (no extra packages).

## Files

- `probe_lines_a.txt`, `probe_lines_tree.txt`: every probe line of the two runs.
- `GrandEngine/Assets/_Survival/CrashWatch/Editor/CwProbeStuck.cs`: the probe.
- `CwProbe.cs`: `-cwStuck1` picks it at the cw40 dispatch.

## Weak points

- **Approximate bench point:** about (11, −129.5), worked out from the red runs' distances. The bench ghost only exists after the cloth step, which this probe skips.
- **Not his exact path:** he started 28 m or 40 m out, not after a 102 m walk.
- **One log only:** the carried log is 1.0 m x 11 cm. Nothing longer or heavier was tested.
- **Slowdowns below the log's resolution:** they show only in the 0.5 s samples. A sub-second catch would not show.
