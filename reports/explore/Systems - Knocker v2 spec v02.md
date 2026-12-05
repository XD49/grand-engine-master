# Knocker v2 spec v02 (APPROVED FOR NOW, 5 Dec 15:08): the Charger feel
**v02 (5 Dec, from Coder 2's Gym build 695f83a2):**
- **The punish window is back to 2.4 s.** v01's "8 m at 10 m/s²" really takes 1.3 s of braking, so the window was ~2.9 s. Now:
  - `knocker_overshoot_brake` 10 → **13** m/s². That's 1.0 s and ~6.5 m from 13 m/s, so it stops closer to you (harder).
  - `knocker_stumble_s` 1.6 → **1.4**.
  - 1.0 + 1.4 = **2.4 s**.
- **The knob split:** `knocker_charge_max_m` meant two things. It's now `knocker_charge_cone_min_m` 6 / `knocker_charge_cone_max_m` 26 (when it starts a charge) and `knocker_charge_run_m` 30 (the longest run).
- Everything else is as v01.
> **Director, 5 Dec 15:08:** yes for now, may change later. Approved: the charge tell 0.6 -> 0.8 s, and this spec replaces World Book ch5's M1 Knocker numbers (hp 40, front x0.25, charge 30 at 6 m/s). Placement in the progression stays parked.
Systems, Sat 5 Dec. Brief: the Lead, approved by the director: "make the Knocker as scary as the Helldivers 2 Charger". **Mechanics only.** The director designs the final look, so the shape here is only what the mechanics need.
- **Blocking sheet + charge cycle (live):** `ArtSource/Board/Fight/knocker_v2_blocking.html` has front, side and top views in metres, the armour zones, the collider, Art's parts table, and an animated top-down charge cycle.
- **Kept from the World Book (ch5):** ~5 m tall, one giant hammer arm on its right, a small claw on its left, a riveted front plate, a bare back with the sack, one light (the red slit), danger red `#FF3B2E`, every step a deep knock.
- **Today's numbers:** hp 40 + front ×0.25 (M1 target; the code is still 12), smash 35, charge 30 at 6 m/s, charge tell 0.6 s (Locked, with three knocks), walk 2.4.
- **Mindset:** start hard; the playtest softens. **Marks:** ★ = my pick. **Units:** health counts starter-gun shots (`fight_gun_dmg` 1, starter gun spec v01: 10/s, 45 per clip). Player health = 100 (the 25/35 hits down you in 3-4).

## 1. The reference: the Helldivers 2 Charger
| | What it does | Why it's scary |
|---|---|---|
| **Armour** | the wiki lists main body 2,400, head 1,200, rear armour plates 2,200 (heavy, 75% durability), and **legs 800 each, heavy, which reveal weak flesh when broken**. The guides call the **rear / underside** the weak spot, and patches have moved it (the Behemoth's "butt" weak spot went 1,200 → 950) | your main gun **does nothing to its face**. You need a plan, not more bullets |
| **The tell** | it lowers its head, scrapes and builds up before the charge | you know it's coming, and that makes the wait worse |
| **The charge** | fast; **you can't outrun it in a straight line**. It keeps going until it passes you, hits solid terrain, or hits another Charger. It **turns badly** | the only answer is a **late sideways dive**. Too early and it turns onto you, too late and you're flattened |
| **Overshoot + stun** | it runs past and has to turn round. **Ramming a wall or a big rock stuns it briefly.** It walks over small rocks | the window: its back is open, and luring it into a rock is a skill |
| **Beating it** | dive sideways, then shoot the back/legs; strip a leg's armour to reach the flesh; or use anti-armour to the head | two answers: skill (dodge + punish) or kit (anti-armour) |
| **Sound** | the thunder of the run, which you hear before you see it | — |

**Sources:** [Helldivers wiki: Charger](https://helldivers.wiki.gg/Charger) (armour table), [Charger Behemoth](https://helldivers.wiki.gg/Charger_Behemoth) (patch history), [GamesRadar](https://www.gamesradar.com/helldivers-2-chargers), [Dexerto](https://www.dexerto.com/helldivers/how-to-kill-chargers-in-helldivers-2-2529954/), [Kotaku](https://kotaku.com/helldivers-2-how-to-kill-chargers-tips-stratagem-armor-1851261861), [Siliconera](https://www.siliconera.com/how-to-deal-with-chargers-in-helldivers-2/), [Gamerguides](https://www.gamerguides.com/helldivers-2/guide/enemies/terminids/helldivers-2-chargers).
- **Caveat:** the numbers change with patches, and "the rear is weak" is from older versions and the guides; the current wiki lists rear plates. The late-dodge advice is the same across guides, and the bad turning is reported by a few. I found no source for the exact tell sound, so §6 is our own design.

## 2. The armour map
- **Zones** (see the sheet; "bounce" = 0 damage, sparks + a ping, so the player learns at once):

| Zone | Starter gun | Knob | Why |
|---|---|---|---|
| **Front plate** (chest to knees, the front ±45°) + shoulder spikes | **bounce** | `knocker_plate_mult` 0 | the Charger's face: your gun does nothing |
| **Hammer arm + block** (its right side) | **bounce** | `knocker_arm_mult` 0 | it shields the right, so "go round its left" |
| **Head shutter** | bounce | `knocker_head_mult` 0 | — |
| **Slit**, open only during a tell (charge or smash), 0.8 × 0.15 m | **×2** | `knocker_slit_mult` 2 | the frontal skill shot: aimed fire (0.8° spread) in the tell. Fair, because it only opens when it's about to hurt you |
| **Shin plates** (2) | ×0.5 to the plate, **10 hp each**, then they break off | `knocker_shin_hp` 10, `knocker_shin_mult` 0.5 | the slow frontal answer (Charger legs) |
| **Bare leg** (once its plate is off) | **×1.5**, leg hp **15** → the leg breaks | `knocker_leg_mult` 1.5, `knocker_leg_hp` 15 | **a broken leg = a limp:** speed ×0.5, **no charge** |
| Torso sides, claw arm | ×1 | — | — |
| **Back frame + sack** | **×1.5** | `knocker_back_mult` 1.5 | the punish side |
| **Back core** (the piston pump under the sack, 0.9 × 0.8 m) | **×2.5** | `knocker_core_mult` 2.5 | the reward for a clean dodge |

- **Body hp: 60** (`fight_knocker_hp` 60; was 40 + front ×0.25). Shots to kill:
  - back ~40; core ~24; side 60;
  - front 0 (bounce);
  - frontal answers: the slit (30 in tell windows), or a leg (20 for the plate + 10 for the leg = 30 shots, and the limping Knocker can't charge).
- **One punish window** (braking 1.0 s + stumble 1.4 s = 2.4 s at 10/s, ~70% hits, 30% on the core) ≈ **30 damage**. So **a Knocker takes ~2 dodge-and-punish cycles** solo with the starter gun. The page's animation shows exactly this.
- **Later anti-armour** (by pen level, for a later spec; the names are working names):

| Pen level | Weapon | Plate |
|---|---|---|
| 1 | starter gun, turret | bounce |
| 2 | Hard rounds (fight §10), the heavy rifle (gun spec §5) | ×0.25 / ×0.5 |
| 3 | the airstrike | full |

- Knobs: `knocker_plate_pen` 2, `pen_*` per weapon.
- **The turret:**
  - it's pen 1, so it **bounces off the front** (`turret_plate_mult` 0.25 → **0**) and hits the sides and back normally;
  - a Knocker still goes for the nearest turret within 40 m first (`knocker_turret_m`), and now it **charges it**;
  - so a single turret facing out is food. **Two turrets that cross their fire** (one sees its back while it charges the other) is the build answer. Hard, and a real choice.

## 3. Behaviour
1. **Approach:**
   - it walks at **3.0 m/s** (was 2.4) toward its goal: the nearest turret within 40 m, then the nearest open engine face, smashing through walls in the way (5 per smash, as now);
   - every step is a knock;
   - it turns to face you at 90°/s once you're within 30 m and visible.
2. **The charge tell** (`knocker_charge_tell_s` **0.8 s**, ⚠ was Locked at 0.6):
   - **When:** you're in its front cone (±30°), 6-26 m away, with line of sight and the cool-down ready, **or** you hit it (as now).
   - **What it does:** it plants, rears up, scrapes the ground (dust), and the **slit opens and flares**, with **three knocks that speed up** (the Locked three-knock tell, stretched).
   - It tracks you at 120°/s during the tell.
   - The extra 0.2 s is because the charge is now 2× faster.
3. **The charge:**
   - **Speed:** it accelerates to **13 m/s** over 0.5 s, about 2× your sprint, so you can't outrun it.
   - **Turning:** only **25°/s**, so a late sideways dodge beats it and an early one doesn't.
   - It runs until it **passes you** (you're behind its front), hits something solid, or reaches `knocker_charge_run_m` 30 m / 3 s.
   - **Overshoot:** it doesn't stop at you. It brakes at 13 m/s² for **1.0 s, ~6.5 m** past you.
4. **The hit on the player:**
   - contact with its front 3 m during the charge = **60 damage + a knockdown 1.2 s + a shove 6 m** (was 30);
   - two charges down you, and a knockdown in front of a smash is likely a down. Hard, and readable.
5. **Hits on buildings:**
   - **Charging into a wall, building or big rock:** the target takes **20** (= 4 smashes; `wall_hp` 60), the Knocker **stops dead and is stunned 2.5 s** (bigger than the stumble).
   - **The lure** (from the Charger's wall stun): bait it into your own wall and its back is yours. It costs you wall hp.
   - **Small things** (belts, inserters, poles, under 1 tile) it **tramples** without stopping: they're destroyed. Hard: keep it off your lines.
   - Swarmlings and Siphons in its path are shoved aside, with no damage.
6. **The stumble window:** after the overshoot it skids to a stop and takes **1.4 s** to turn round (60°/s), with its back to you. Total window 1.0 + 1.4 = **2.4 s**; after a wall stun, 2.5 s.
7. **Close in** (within ~4 m in front): the hammer smash, kept: 35 damage, wind-up 0.45 s (the slit flares), 1.4 s between swings, reach ~4 m (scaled by the 5.4 m model).
8. **Behind it** (within 3 m behind, for 1 s): ★ new, a **back-kick**: a 0.5 s tell (a foot lift + a hiss of steam), 20 damage + a shove 4 m. So you can't camp the back; you have to dodge again.
9. **Repeats:** after the stumble it walks again. Next charge after a **4 s** cool-down from the charge end. Hit while on cool-down = it turns to you (it doesn't charge).
10. **Broken leg:** limp at ×0.5 speed, no charge, smash + back-kick only.

## 4. Numbers (knobs), for a ~5.4 m Knocker
| Knob | Today | **v2 ★** | Note |
|---|---|---|---|
| `fight_knocker_hp` | 40 (code 12) | **60** | §2 |
| `knocker_plate_mult` / `_arm_mult` / `_head_mult` | 0.25 (front) | **0 / 0 / 0** | bounce |
| `knocker_slit_mult` / `knocker_slit_open` | — | **2** / tells only | |
| `knocker_shin_hp` / `knocker_shin_mult` | — | **10 / 0.5** | |
| `knocker_leg_hp` / `knocker_leg_mult` / `knocker_limp_mult` | — | **15 / 1.5 / 0.5** | |
| `knocker_back_mult` / `knocker_core_mult` | — | **1.5 / 2.5** | |
| `knocker_front_cos` | `turret_plate_cos` 0.5 | **0.707** (±45°) | one cone for every weapon |
| `fight_knocker_speed` | 2.4 | **3.0** | |
| `knocker_face_dps` | — | **90** | turn while walking |
| `fight_knocker_charge_tell_s` | 0.6 (Locked) | **0.8** ⚠ | the director's call; three knocks kept |
| `knocker_tell_track_dps` | — | **120** | |
| `knocker_charge_cone_deg` / `knocker_charge_cone_min_m` / `knocker_charge_cone_max_m` | — | **30 / 6 / 26** | when it starts a charge (v02 names) |
| `fight_knocker_charge_speed` | 6 | **13** | |
| `knocker_charge_accel_s` | — | **0.5** | |
| `knocker_charge_turn_dps` | — | **25** | the bad turning |
| `knocker_charge_run_m` / `knocker_charge_max_s` | 3 s | **30 / 3** | the longest run (v02 name) |
| `knocker_overshoot_brake` | — | **13** m/s² (1.0 s, ~6.5 m) | v02: was 10 (1.3 s) |
| `fight_knocker_charge_hit` | 30 | **60** | + knockdown |
| `knocker_knockdown_s` / `knocker_shove_m` | — | **1.2 / 6** | |
| `knocker_charge_build_dmg` | — | **20** | then it stops |
| `knocker_wall_stun_s` | — | **2.5** | |
| `knocker_trample` | — | **1** | belts, inserters, poles |
| `knocker_stumble_s` / `knocker_recover_dps` | — | **1.4 / 60** | v02: was 1.6; window 2.4 s |
| `knocker_charge_cd_s` | — | **4** | |
| `fight_knocker_hit` / `_windup_s` / `_swing_s` | 35 / 0.45 / 1.4 | **kept** | |
| `knocker_kick_hit` / `_tell_s` / `_m` / `_shove_m` | — | **20 / 0.5 / 3 / 4** | ★ new |
| `turret_plate_mult` | 0.25 | **0** | §2 |
| `knocker_points` | 6 | **kept** | |
| Collider | ×model/2.2 | **capsule r 1.25 h 5.0 + a hammer box 1.4 × 1.4 × 1.4** | per-zone hit boxes on the sheet |

- **Bot checks (M1-F):**
  - the solo bot kills a Knocker in **25-50 s** median (< 15 = too soft);
  - **2-3 charges per kill**;
  - charge hits on the bot **30-50%** (the bot sidesteps 0.25 s before contact, with ±0.15 s noise);
  - bounced shots **< 30%** of the bot's Knocker shots (the bot learns to flank);
  - wall-stun lures ≥ 1 in 5 kills;
  - downs per Knocker 0.3-0.7.
- **Telemetry:**
  - `knocker_charge` (hit / miss / wall / turret);
  - `knocker_zone_hit` (zone, damage, bounce);
  - `knocker_leg_break`;
  - `knocker_kick`.
- **Bot rules:** flank to its left (the claw side); never stand in its front cone at 6-26 m without cover; shoot the slit only in a tell; strip a leg if a turret is in its path.

## 5. The blocking shape
- **Where:** `ArtSource/Board/Fight/knocker_v2_blocking.html`. Front, side and top views in metres (grid 1 m), coloured by **armour zone, not art colour**. It has the collider (dashed), the front ±45° cone, and a **parts table Art can grey-box from** (15 boxes).
- **Key sizes:**
  - total height 5.3 m (spikes); torso 2.2 × 2.7 × 1.6 m;
  - front plate 2.4 × 2.3 m from the knees (1.0 m) to under the head (3.3 m);
  - head 1.0 m with the **slit at ~3.6 m**;
  - hammer block 1.4 m cube at 0.5-1.9 m, its shaft 1.78 m right of the centre;
  - bare back frame + sack, with the **core at 2.4-3.2 m** under the sack;
  - legs 0.8 × 2.0 m with shin plates.
- **It's a sketch, not the look.** The rules the look must keep:
  - the plate reads as "hard" from the front;
  - the back reads as "soft" from behind;
  - the slit is the only light and opens on tells;
  - the hammer side and the claw side read apart at 25 m.
- The World Book's open item (slit height ~3.1-3.5 m) is checked on the stage-1 model in the game camera.

## 6. Sound and VFX cues it needs (list only)
- **Sound:**
  - every step a deep knock (kept);
  - the **charge tell: three knocks speeding up + a rising engine whine** (an engine about to fail);
  - the charge run: a thunder of fast knocks, heard off-screen first;
  - a **bounce ping** on the plate (it must sound useless);
  - a **wet/soft hit** on the back and core, a crack when a shin plate breaks, a crunch + a scream-like steam shriek on a leg break;
  - a wall-impact boom + a dazed rattle (the stun);
  - the smash wind-up (kept); the back-kick hiss;
  - the death: the knocks stop one by one.
- **VFX:**
  - **sparks on bounce** (white, small) vs dust/oil on a soft hit;
  - **the slit opening and flaring** on tells (`#FF3B2E` → `#FF8A70`);
  - dust kicked up in the tell, a dust trail + ground cracks in the charge;
  - a skid mark on the overshoot;
  - an impact star + debris on a wall hit, and a dazed shimmer over its head;
  - a plate breaking off a shin; a steam vent on the back-kick tell;
  - the knockdown camera shake on the player.
- **UI** (through the Lead): the hit-marker shows "bounce" (grey) vs "hit" (white) vs "weak" (orange). No health bar (hard).

## World rules check
- **Co-op:**
  - the Knocker is host sim on plain data (state, timers, zone hp);
  - the charge targets one player, and others in the path are hit too;
  - zone damage comes from each player's fire `Cmd`;
  - the knockdown is per player. Pass.
- **Rule 5 (the freeze):** the Knocker and its charge or stun freeze with the zone; a frozen charge resumes at its speed. Pass.
- **Rule 2:** n/a.
- **Rule 6:** n/a.
- **Rules 1, 3, 4:** n/a.
- **Player words:** "Knocker" is Locked. The zone names, "bounce", "shin plate" and "core" are design words; the GM names anything on screen. No casino words. Pass.
- **⚠ Locked rows touched** (the director's call):
  - `fight-knocker-charge-tell` 0.6 → 0.8 (the three knocks are kept);
  - the M1 target numbers in World Book ch5 (hp 40, front ×0.25, charge 30 at 6 m/s) are replaced by §4 if approved.
