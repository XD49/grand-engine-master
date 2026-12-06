# Coder 2: Push drill in the Fight Gym (v01)
This is built to `reports/explore/Systems - Final push v02 (director's design).md`, §5 for the scope and §2 for the waves. Lead brief 12-06; the director approved ~1 day. **Fight Gym only:** nothing runs in the live game.

**The playtest question:** does an 85% factory feel hard-but-fair, and a 60% factory possible-but-brutal?

## What to press
1. Open the Fight Gym, then press **F6** (the Push drill panel, on the right). F4 is still the Fight Gym panel.
2. Click **Start 60% / Start 85% / Start 100%** (the stand-in factory level). Its effects:
   - you are moved to the **S lever** and the pen is cleared;
   - the drill keeps the chamber fed with coal (the Gym has no factory).
3. Press **F** at the lever to light the engine, then **rev and shift**.
   - Each landed shift adds **+1 step**, or **+2 if you revved from the red** (Lead 12-06).
   - The multiplier is x(1 + 0.1 × step), up to step 8 (x1.8).
   - A short shift doesn't climb.
   - Any landed shift fills the bonus timer.
4. The waves come on the §2 clock. Leave the lever to fight, then get back before the bonus timer runs out.
5. **Other panel controls:**
   - **Stop**;
   - **Waves** on/off (off = the bar and timer only);
   - **Fallen face switch N / E / S / W** (-25% each; click again to raise it);
   - **Mixed wave** (swarm, 2 Kindlers, 1 Knocker v2, 1 Whistle, from the north; it works without a push running too).

## The HUD (stand-in: bars and text, top centre)
- **The Turnover bar** shows % and the push clock. It reads OVERTIME n after 6:00, and FULL at m:ss when done.
- **The rate needle** shows output against the needed rate. The white mark is at 100%; the needle is green above it and amber below. Under it: base %, x multiplier and step n/8.
- **The bonus timer bar** (stand-in for the ring round the lever icon):
  - blue, red in the last 10 s;
  - "held" while you're within 6 m of a lever box, "draining" away from it;
  - when empty it counts down to the next -1 step.
- **Status lines:**
  - the faces (DOWN, the Hand's crank countdown, rising, scars);
  - Siphons on the feed;
  - stalls;
  - the last wave;
  - Swarf live (+ waiting under the cap);
  - the best step.

## The rules as built (§1)
| Rule | Value as built |
|---|---|
| Bar | 360 s at 100%; fills at output / needed, capped at 125% (4:48 best) |
| Base | factory level × the four faces (a quarter each) × the Siphon cut (-5% per 4 Siphons inside the feed ring, 6 m past the engine wall) |
| Bonus timer | full on every landed shift; 50 s (0:00-2:00) / 45 s (2:00-4:00) / 38 s (4:00 on). Drains only away from the lever. Empty = -1 step every 5 s, back to x1.0 (it keeps dropping at the lever until you rev) |
| Stall | the smelter's **meltdown** is the stall (and so is going cold). It sets x1.0, empties the timer and scars a random face -5% for the push. Until the engine's own 45 s no-rev cool-down ends, the bar fills at base only |
| Fallen face | scripted at 3:00 (face E): -25%. The "first Hand" stand-in cranks it back in 60 s, then it rises from 50% to 100% over 30 s. The manual switches have no Hand |
| Push breaks (§3) | the bar not full by 12:00, or all 4 faces down for 20 s. Either stops the drill with a message |
| Overtime | from 6:00, wave 7 again every 40 s, +15% each time (compounding) |

**Checked in the Gym (Play mode, scripted revs on the real engine, start at 85%):**
- Revs 1-3 below the red: step 1, 2, 3 (rate 94%, 102%, 111%).
- Revs from the red: 4 → 6 → 8 (capped), rate 153%.
- Off the lever 3 s: bonus 50 → 47.
- Empty for 5.6 s: step 8 → 7.
- Face E down: base 0.638 (0.85 × 0.75).
- A meltdown at 60%: stalls 1, x1.0, a face scarred to 0.95, base 0.593 (0.60 × 0.9875).

## The waves (§2, around the engine; spawns 25 m past the wall, Whistles 8 m)
| Time | Wave | Live in the Gym check |
|---|---|---|
| 0:00 | 60 Swarf (N + E), 8 Siphons (W) | swarf 30 → 60 (it drips in), siphons 8 |
| 0:50 | 2 Whistles (N, E) + 80 Swarf in all, 4 Kindlers (S) | whistles 2, kindlers 4 |
| 1:40 | 2 Knockers v2 + 2 Stokers (W) | knockers 2, stokers 2 |
| 2:30 | 120 Swarf, 3 Whistles, 12 Siphons | whistles 5, siphons 20 |
| 3:00 | F2: face E falls | E down |
| 3:20 | 1 Old Knocker (W), 2 Knockers + 3 Stokers (N) | knockers 5, stokers 5 |
| 4:10 | 6 Kindlers in a ring 12 m from **you** + 150 Swarf | kindlers 10 |
| 4:30 | the Ladle (Titan stand-in, from E) | knockers 6 |
| 5:00 | 7, everything: Swarf to the cap, 4 Whistles, 2 Old Knockers, 4 Stokers, 4 Kindlers | whistles 8 (the master cap) |
| 6:00+ | overtime: wave 7 ×1.15ⁿ every 40 s | overtime 1 at 6:01 |

- **Live Swarf is capped at 60.** The rest waits and wakes as Swarf die. Each Whistle brings 20 of its own inside the cap.
- **Stand-ins (no new models):**

| Spec | Stand-in |
|---|---|
| Swarf | swarm |
| Whistle | swarm master (on death: frenzy, then its brood flees) |
| Siphon | gleaner |
| Kindler | glowplug |
| Knocker | Knocker v2 |
| Stoker | ranged |
| Old Knocker | v2, ×2 hp |
| Ladle | v2, ×4 hp, ×1.4 scale |

- **The swarm master cap is 8 alive** (SwarmMaster.MM), so wave 7 on top of earlier live Whistles tops out at 8.

## Not in this pass (so the playtest notes don't blame the drill)
- **Strain and face knocks** (steps 3-8 strain) are not built.
- **The 8-12 s hand-crank restart** isn't built: after a melt the engine's own 45 s no-rev cool-down runs. If integrity hits 0 it goes cold and you crank it at the lever.
- **The engine's own steps, payouts and stress are untouched.** The drill keeps its own step count beside them. The engine's heat and stress can melt it before step 8.
- **The red-line choice** (the 10 s window after the fill) is not built: the drill just stops at FULL.
- **The Master going down** (up after 15 s) is not built. The Gym's God toggle is as you left it.
- **No wave scaling by Hands.**
- **No Hands, walls or feed belts in the Gym:**
  - Siphons "on the feed" = inside a ring 6 m past the engine wall;
  - "wall breach" pulls (waves 3 and 5) are just Knockers coming at you;
  - the Hand that cranks the fallen face is a timer.
- **The Ladle goes for you, not a face.** Every stand-in goes for you.
- **No sound:** the rising whistle-tone in the last 10 s and the Knockers' sound in time with the engine are missing. **No art:** the lever-icon ring is a bar.
- **No pathing:** spawns stand on open ground round the engine and walk at you.

## Knobs
- **61 `fight_push_*` rows** are appended to knobs.csv: the numbers above and every wave's time and counts.
- `fight_push_base` (0.85) marks the default level on the panel.
- `fight_push_red_steps` (2) is the red double.
- **In memory only,** at drill start: `ignite_needs_ore` is set to 0 so coal alone lights the Gym engine. The Gym's build reloads the knobs.

## Knocker v2 follow-ups (Lead's review of 363c104f), also on this branch
1. **Trample** sends one damage command per victim per charge (it was every sub-step).
2. **A leg break** during the tell or the charge now starts the punish window (`winStart`).
3. **It charges what hit it:**
   - a grid turret's round makes it tell and charge **that turret**;
   - a Gym practice turret (not a building) provokes no charge at all;
   - your shots still charge you.
4. **The charge probes three points** across its 2.5 m front (centre and both shoulders), not one tile.
5. **Gym grid turret:** it refuses to place unless all 4 tiles are free (no stacked turrets).
6. **The knockdown uses sim time.** A stale entry from an earlier world never counts, and the Gym's build clears it.
7. **The turret search** runs every `fight_knocker_turret_scan_s` (0.25 s, a new row), not every sub-step.
- **The 42 `knocker_*` keys are kept** as you said.
- **Re-checked in the Gym, all the same as v01 pass 2:**
  - zones and shots to kill;
  - the 0.80 s tell, 13 m/s, the 60 hit, the 5.8 m shove, the 6.4 m overshoot;
  - the sidesteps and the wall stun 2.5 s;
  - the back-kick for 20;
  - the turret charge (60 → 30, 2.5 s stun);
  - knockdown true for ~1.2 s.

## Tests
- Editor tests: **64 pass, 0 fail** (1 skipped, as before). That includes 4 new `PushDrillTests`:
  - the bar: 6:00 at 100%, 4:48 at the cap, 10:00 at 60%;
  - the spec table: 85% ×1.2 and 60% ×1.7 reach 100%, a fallen face, a scar, the Siphon groups;
  - red = 2 steps, capped at 8;
  - the timer: it holds at the lever, drains off it, and drops a step 5 s after it empties.
- Tutorial bot: **PASS.**

## Knockdown test hook (Lead 12-06, after main 162d2b3f)
- **The hook:** `Raider.SetKnockdown(player, s)` (s ≤ 0 clears it). The charge hit uses it too.
- **Edit-mode test** `KnockdownTests`: it sets, clears, is per player, and a stale entry from an earlier world's clock never counts.
- **"A knocked-down player doesn't move" can't be an edit-mode test.** Edit mode has no frame time and no `Time.time`, so `Engineer.Move` can't travel, turn or bob there; the first try came back Inconclusive, so I took it out. It's checked in Play mode instead (Fight Gym, `In.FakeMove` held forward):
  - knocked down for 1.0 s: moved **0.00 m**;
  - after the knockdown ran out, 1.0 s: moved **4.52 m**.
- A real Play-mode test would need a PlayMode test assembly. There isn't one yet; that's the Lead's call.
- Editor tests: **70 pass, 0 fail** (1 skipped, as before).

## PC1 QA fixes (Lead 12-06, branch coder2/drill-fixes)
1. **The start spot:** Start now puts the Driver **on the S lever deck, gun holstered, facing the engine**. It's the Rev Bench's spot: `Layout.LeverSouth` + (0, 0.2, -0.6). Before, it was the floor 2.5 m south, gun out, facing away.
   - **Play check:** at the lever and holstered after Start; one Ignite lit the engine (Burning).
2. **`Swarm.Draw` threw MissingReferenceException in a second Play session:** the static Materials from the earlier session were destroyed, but the cache still held them.
   - `Swarm.Make` and `SwarmMaster.Draw` now remake any destroyed Material.
   - `Swarm.ResetDrawCache()` runs at every Play start (`RuntimeInitializeOnLoadMethod`, SubsystemRegistration) and clears SwarmMaster's cache too.
   - **New test `SwarmDrawCacheTests`:** a destroyed body Material is made again, and the reset starts a fresh cache.
   - **Play check:** two Play sessions in a row, no recompile, 40 swarm plus a master each time: 0 errors.
3. **Re-crank after a second stall works; it was the QA script.**
   - In the drill, I lit the engine, forced 2 melts (the second took integrity to 0, so the engine went Cold), then cranked.
   - After the burst of taps it caught: Burning, integrity 6, the drill still running, stalls 2.
   - **Why the script looked stuck:** the crank's spin bleeds off about 0.05/s near zero, and one tap adds 0.05. A tap about every 1 s never builds spin; my own first try at that rate stayed at 0 too. Tapping like a player (several taps a second) works.
- Editor tests: **76 pass, 0 fail**. Tutorial bot: **PASS.**
