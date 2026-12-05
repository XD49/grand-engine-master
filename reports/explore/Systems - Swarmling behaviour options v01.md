# Swarmling behaviour options v01 (PROPOSED)
Systems, Sat 5 Dec. Brief: the Lead, 14:26. The director, after the Fight Gym try: "they have to have better pathfinding or the way they move. Now it's like everyone just keep walking towards me."
- **Visuals (live, one panel per option):** `ArtSource/Board/Fight/swarm_behaviour.html`. Open it in a browser. Each panel runs the option top-down, 60 × 60 m.
- **The rule:** hard stays. With 45-round clips (starter gun spec v01), the pressure comes from **how the swarm moves**, not from ammo.
- **Marks:** ★ = my pick. All knob names are new (no `swarm_*` knob exists yet) and are Coder 2's to wire.
- **Today's numbers kept:** Swarmling hp 1, speed 7.0 (§15), bite 1. Player sprint ~6.75. All options are plain sim data on the one flow field (fight spec §6), so they stay co-op ready.

## 0. Today: straight seek
- **What happens:** every Swarmling steers straight at you. They come from one side in a line, and they stack behind rocks.
- **What the player feels:** "back up and hold the trigger." One direction, no surprise. That's the director's complaint.

## A. Flow + spacing (boids) ★ the base
- **What it is:**
  - follow the flow field (it already routes round rocks);
  - **separation:** push off neighbours closer than 1.4 m;
  - a small **weave** (±20°, each on its own phase) and ±15% speed spread;
  - look 3-4 m ahead and slide round obstacles.
- **Feel:** they pour round rocks like water and arrive as a **wide, wobbling front**, not a queue. The spray has to sweep. It looks alive. Close to Helldivers 2 bug waves.
- **Build:** ~0.5 day. Separation uses the swarm's spatial grid (needed anyway at 300 alive).
- **Knobs:** `swarm_sep_m` 1.4, `swarm_sep_w` 1.5, `swarm_weave_deg` 20, `swarm_weave_hz` 0.5, `swarm_speed_var` 0.15, `swarm_avoid_m` 4.
- **Combines:** with everything. It's the base layer the others steer on top of.

## B. Flank + surround ★
- **What it is:** ~40% of each pack get a **slot angle** 70-160° off the direct line (left or right). They run to a point ~9 m out at that angle, then collapse in. They drop the slot early if you come within 6 m.
- **Feel:** "they're coming round the side." You can't just back away from one front: you have to turn, and tunnel vision gets you bitten from behind. This is the L4D horde feel (they come from everywhere).
- **Build:** ~0.5 day (a per-agent target offset; no new pathing).
- **Knobs:** `swarm_flank_share` 0.4, `swarm_flank_min_deg` 70, `swarm_flank_max_deg` 160, `swarm_flank_r_m` 9, `swarm_collapse_m` 6.
- **Combines:** with A (the flankers spread too). With E it's the strongest "no safe side" mix. Re-use the hunters' `fight_flank_deg` idea, but keep the knobs separate.

## C. Pulses (rush, fall back, rush)
- **What it is:** a pack clock: **rush 3 s**, then scatter back to a ~12 m ring for **1.5 s**, then rush again.
- **Feel:** the chaos gets a beat. There's a breath to reload, then the next hit. It reads as smart, but it also lowers pressure (they stop biting half the time).
- **Build:** ~0.25 day (one timer per pack).
- **Knobs:** `swarm_rush_s` 3, `swarm_back_s` 1.5, `swarm_back_m` 12, `swarm_pulse_share` 0.5 (share of packs that pulse).
- **Combines:** fights with D (a lunge mid-retreat looks wrong) and softens the hard edge. ★ **Park it** as a later pack type (a "stalker" pack) or a Caller-led pack (the Caller times the rush).

## D. The lunge ★
- **What it is:** inside ~4 m, a Swarmling **tells** for 0.35 s (crouch + hiss + a glow), then **leaps 4 m** at 13 m/s (~0.3 s), then **recovers** 0.8 s (slow, easy to shoot). Cool-down 2.5 s.
- **Feel:** dodge, then shoot. Sidestep the tell and it lands on nothing. This is the "dodging" half of the director's "spam shooting, dodging and chaos". A dodge is a skill, not luck, because the tell is always there.
- **Build:** ~0.5 day (three states). Needs a sound cue (Sound) and a crouch pose or glow (Art), via the Lead.
- **Knobs:** `swarm_lunge_m` 4, `swarm_lunge_tell_s` 0.35, `swarm_lunge_speed` 13, `swarm_lunge_cd_s` 2.5, `swarm_lunge_recover_s` 0.8, `swarm_lunge_bite` 1.
- **Hard check:** at 7 m/s a Swarmling already outruns your 6.75 sprint, so you can't run away. The lunge is the one moment where a good dodge beats them.
- **Combines:** with A + B. With 40 in raid 1, expect ~3-6 lunges at once in a bad moment. Cap it with `swarm_lunge_max` 4 (at most 4 in tell/lunge at a time).

## E. Emerge from the ground ★ from raid 2
- **What it is:** a share of packs **burrow up** 12-20 m from you, 60% of them behind or beside you. A 1 s tell: the dirt boils + a rumble sound.
- **Feel:** no safe side, and your ears save you. It's Helldivers 2's bug-hole feel and kills "I backed into a corner and I'm safe".
- **Build:** ~0.5-1 day. Needs valid ground points (not inside walls, buildings or the build area), a dirt VFX and a sound.
- **Knobs:** `swarm_emerge_share` 0.25, `swarm_emerge_min_m` 12, `swarm_emerge_max_m` 20, `swarm_emerge_tell_s` 1, `swarm_emerge_behind` 0.6, `swarm_emerge_from_raid` 2.
- **Combines:** with A + B + D. Off for raid 1 so the first raid teaches the edge-in direction first.
- **World:** emerge never inside a wall ring or a lit build area. Your walls stay meaningful.

## ★ The recommended mix
| Layer | Raid 1 | Raid 2+ |
|---|---|---|
| **A** flow + spacing | on | on |
| **B** flank (40%) | on | on |
| **D** lunge | on | on |
| **E** emerge (25% of packs) | off | on |
| C pulses | parked | a later pack type |

- **Build total:** ~1.5 days for A + B + D, then +0.5-1 day for E.
- **What the player feels:** a wide weaving front, flankers closing from the sides, and lunges to dodge. Spray → dodge → turn → reload. From raid 2, a pack can come up behind you.
- **Order to build:** A → D → B → E. A alone already fixes the "everyone walks at me" complaint, so it's the first Fight Gym try.
- **Perf:** separation on the spatial grid costs O(n) per tick. Check it against the swarm spike (300 at 60 fps) with `swarm_max_alive` 120 (gun spec §4).

**Bot checks (M1-F):**
- arrival spread: in raid 1 the bites come from ≥ 3 of 4 quarters around the player (today: ~1);
- lunges dodged by the bot (a sidestep on the tell) ≥ 50%;
- no Swarmling stuck behind a rock for over 5 s;
- telemetry: `bite` gains `from_deg` (angle from your facing) and `lunge` (bool); `emerge` events log the angle and the distance.

## References
- **Helldivers 2 bugs:** wide waves that wrap round you, leap attacks with a wind-up, and bug holes that spawn near the fight.
- **Left 4 Dead hordes:** they come from every side and climb over things; an AI director spaces the pressure.
- **Boids (Reynolds, 1987):** separation, alignment and cohesion. Here we only need separation + a weave on top of the flow field.

## World rules check
- **Co-op:** all behaviour is host sim on plain data (slot angle, state, timers per agent). Clients only draw. Flank slots pick the nearest player. Pass.
- **Rule 5 (the freeze):** a frozen Swarmling holds its state and timers, including mid-lunge. Pass.
- **Rule 2 (Strain per player):** n/a (no change).
- **Player words:** "lunge", "emerge" and "flank" are design words, not player text. No casino words. Pass.
- **Rules 1, 3, 4, 6:** n/a.
