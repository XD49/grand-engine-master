# World rules fixes B and D v01 (Systems, explore)
office-Systems, 2026-12-04. Answers home's brief 11 (`origin/inbox` msgs/20261203-235244), the Systems parts B6, B8 and D. The A1–A5 fixes are in place in their own docs (see the state file). **B6, B8 and D are LOCKED (Lead, delegated), home reply 20261203-235650; the director can overturn any.** Neither changes M1 play (one player, one zone).

## Brief 10: what I understand (5 lines)
1. The factory is records ticked at 20 Hz: design on rates, buffers and timers. Animation and VFX are view-only, and no item is ever a physics object (spills are counts).
2. Idle costs nothing: no per-building per-tick rule. Use events or one roll per 64 m zone.
3. Far zones have no GameObjects. Far raids and far enemies are rules (pressure → roll → report, or tokens on zone routes); real ones spawn only near a player, with an "arrive" view.
4. Co-op ready: commands, the nearest player is the target, a per-player HUD and rev game, no global pause, never "the player". Third person judges everything; iso is build mode only.
5. Distance is real (4.5 m/s on foot), ground is flat, the far rings stay sparse, and Systems carries the travel budget in pacing.

## B6. Tension director: Strain and "down" per player — LOCKED (Lead, delegated)
**Locked now** (sys-pressure, SD-019; `Systems - Tension director.md` §3): "+0.5 per % of Driver health missing"; "no raid while the Driver is down". Both assume one player.

**Locked (home 12-04):**
- **Noise stays one base clock** (home).
- **Strain is counted per player** who is within `raid_real_r` 150 m of the engine. Each player's Strain uses the same inputs: raiders alive within 40 m of *them*, *their own* health missing, and the base-wide wrecks and stolen ore (shared, as today).
- **The director reads the highest Strain** among the players near the base. The band (35–65), the moods, the 80/90 holds and shape B are unchanged.
- **"Down" = every player near the base is down.** One player still up means raids go on (they pick the nearest standing player, rule 6). With no player near, the raid is the away roll (brief 11 A1).
- **Solo is identical to today**, so M1 and the M1 bots don't change.
- *Why the highest, not the average:* the band is about not overwhelming anyone; an average would let one player be swamped while others idle.

Knobs: `strain_scope` = per player · `strain_pick` = max · `strain_near_r` 40 · `down_rule` = all near players.

## B8. Radial heat: the burn swell is look-only — LOCKED (Lead, delegated)
**Locked now** (radial heat, 12-02; `engine-brief/Systems - Radial heat (frost) mechanic.md` l.17, 28): R × (1 + 0.06 × (power level − 1)), "the frost edge breathes out a little on every burn". The rule edge moves with every burn, so machines on the edge wake and sleep with each ship (rule 3).

**Locked (home 12-04):**
- **The rule edge** R = `heat_base_m` + `heat_per_stage_m` × stage. It moves **only when the stage changes** (and on a face opening, the existing 2 m/s front). On each change, the machines in the ring band between the old and new R get one wake event.
- **The swell stays, look-only:** the frost shader breathes out the same 6% per power level and settles back. The look never claims warmth that the rule doesn't give, because the swell only draws *outside* the rule edge as a thinner frost tint, not bare ground.
- **The blackout exception is kept**: power is off then, so the creep is honest.
- *Player effect:* a machine placed just past the stage edge never runs, even at a big burn. That's clearer than today, where it flickered on during burns.

Knobs: `heat_swell_rule` 0 (was 1, implied) · `heat_swell_look` 0.06 per level.

## D. Travel time per ring (rule 8) — order LOCKED (Lead, delegated); final numbers at phase 3 planning
**Locked order (home 12-04):** 1) the first outposts within ~500 m (the near ring, on foot); 2) a tractor unlocks **before the Wilds ring**. Outposts and trains are phase 3 (after M1 and save/load); in the first 3–5 km test, outposts get no raids and the base gets the away dice roll (brief 11 A1).
On foot at 4.5 m/s (brief 10). **Tractor at 10 m/s (Systems proposal, new knob `tractor_mps` 10).** It's on the side 2 list in the numbers page, so ~2:15–3:00 h. Ring distances are from `Systems - Factory and raid numbers v01.md` §4. Times are one way, from the engine.

| Ring | Distance | On foot | Tractor | When it matters |
|---|---|---|---|---|
| Warm ring (the base) | 0–0.12 km | ≤ 0.5 min | — | M1 (the 240 m map is all of this) |
| Outskirts | 0.2–0.6 km | 0.7–2.2 min | 0.3–1.0 min | Side 1–2 raids for seams; fine on foot |
| Wilds | 0.6–1.5 km | 2.2–5.6 min | 1.0–2.5 min | Side 2–3: **needs the tractor or a warm halt** |
| Deep | 1.5–3 km | 5.6–11 min | 2.5–5 min | Side 3–4: trains (T8 light, T10 heavy) |

**Budget rule for the hour plan:** a trip out and back may cost at most ~25% of the time spent at the goal. So on foot, goals stay inside ~0.6 km. The tractor opens the Wilds. Deep goals wait for trains. Pacing v02/v03 already fit this except the side 2 expedition (Meeting 1, in the Wilds), which needs the tractor before it. **Flag:** the tractor must land by the side 2 expedition.

**Flag for later (not changed now):** Game structure v02 needs at least 60% of the face load to come by train from T10. That puts phase 3's biggest system (trains + outposts, home's order step 4) on the path to the ending. Raise it with the director when phase 3 is planned.

**World rules check:** touches rules 3 (B8: wake on stage change only), 4 (B6 hands off to the away roll), 6 (B6 per-player Strain and "all down") and 8 (D: the travel budget). All pass. Rules 1, 2, 5, 7, 9 and 10 are n/a.
