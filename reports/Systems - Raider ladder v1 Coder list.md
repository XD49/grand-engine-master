# Raider ladder v1: Coder list and bot plan (for home)
office-Systems, 2026-12-02. The rule is `reports/world-book/Systems - Raider size and toughness ladder v1 (decided).md` (director picked B on of-sys-raider-size, 16:36Z). This is the build list in order. Every number is a knob.

---

## Step 1. Knob changes (no new code)
| Knob | Now | Set to |
|---|---|---|
| `fight_hunter_hp` | 6 | 10 |
| `fight_hunter_pounce_m` | 10 | 12 (check that the tell start at ~0.85 of the leap still reads) |
| `fight_knocker_hp` | 12 | 40 |
| `fight_knocker_hit` | 35 | 40 |
| `fight_knocker_charge_hit` | 30 | 35 |
| `knocker_points` | 6 | 14 |

## Step 2. Bigger bodies (Art models; Coder scale + colliders)
- Use Art's size chart v01. Until the models land, scale the grey-box parts in `Gleaner.cs` (the Prim.Shape bodies): Siphon to 1.3 m tall, Glowplug to ~3 m long and 1.5 m at the shoulder, Knocker to ~5 m tall and 3 m wide.
- New knobs: `fight_siphon_scale`, `fight_hunter_scale`, `fight_knocker_scale` (1 = Art's chart size), so the bot runs can test sizes.
- Scale the colliders, hit reach and lunge reach with the body (`fight_knocker_lunge_m`, `fight_hunter_pounce_reach_m`). Check that a 3 m-wide Knocker still finds a path; it smashes what blocks it (`Blocks(b) => brute`).
- The gun's raycast must hit the bigger bodies at the right height; the aim point moves up with them.

## Step 3. The Knocker's front plate
- New knobs: `fight_knocker_front_mult` 0.25, `fight_knocker_front_deg` 90.
- A gun hit whose direction is within ±45° of the Knocker's facing does ×0.25. A hit from the side or back does full damage.
- Feedback: a plate hit shows a spark and a dull clank (Sound); a back hit shows the normal hit. No numbers on screen.
- The Power Stroke ignores the plate.

## Step 4. The Seizer (new enemy)
| Part | Build | Knobs |
|---|---|---|
| Spawn | At each nest from the 2nd on, lying at the nest; the herald Knocker stands beside it as its escort. The first nest is unchanged (herald Knocker only). It wakes when the Master comes within range or the nest is hit. A nest is cleared only when the nest and the Seizer are both down | `seizer_from_nest` 2, `seizer_wake_m` 25 |
| Body | 8–10 m tall, ~5 m wide, ~9 m long, high hump (Art chart v01); violet firebox door `#A86CFF` at chest height or lower | `seizer_scale` 1 |
| Health and armour | 200 hp; gun ×0.1 on the body, ×1.0 on the firebox (a separate hit box) | `seizer_hp` 200, `seizer_armour_mult` 0.1 |
| Walk | Slow; breaks what blocks it | `seizer_speed` 1.5, `seizer_building_dmg` 10 |
| Seize | Grabs one building or belt within reach; that machine stops (lock icon, no number) until the Seizer takes the break damage, or dies. One at a time | `seizer_seize_m` 4, `seizer_seize_break_dmg` 20 |
| Stomp | Leg-raise tell, then a hit in a circle | `seizer_stomp_dmg` 40, `seizer_stomp_r` 3, `seizer_stomp_tell_s` 1.0, `seizer_stomp_every_s` 4 |
| Fed / cold | Fed while enough Siphons stand at its firebox (the nest keeps sending them); cold when they die: slower, firebox takes more damage | `seizer_feeders` 2, `seizer_cold_speed` 0.6, `seizer_cold_weak_mult` 1.5 |
| Call-downs | Power Stroke damage ×2 against it | `seizer_stroke_mult` 2 |
| Camera | While a Seizer is within ~20 m, the third-person camera pulls back and up a little so its stomp leg and firebox stay in frame; eases back when it is gone or dead | `seizer_cam_m` 20, `seizer_cam_back` 2.5, `seizer_cam_up` 1.0 |
| Telemetry | `seizer_wake`, `seizer_seize`, `seizer_seize_break`, `seizer_stomp` (hit/miss), `seizer_cold`, `seizer_kill` (time awake, damage from gun / firebox / Stroke) | n/a |
| On screen | The locked spiked marker like every enemy; its name in the codex only | n/a |

## Step 5. Bot plan (PC1 at home, after steps 1–3, then again after 4)
Run it on PC1 after the R3/fight plan that is already waiting. Seeds 0–3 unless noted.

| Batch | What | Runs | Measures (telemetry) | Pass band |
|---|---|---|---|---|
| L1 | Ladder knobs + scale, no Seizer: today's v1 vs ladder v1 | 2 × 4 seeds × 40 min | Time to kill per type; Knocker kills by front vs side; downs per raid; raid length; buildings lost per raid | Siphon ≤ 0.5 s; Glowplug 1–2 s; Knocker 6–15 s; downed in ≤ 2 of 7 first raids; raid length within +30% of today |
| L2 | First raid only: 3 vs 2 Glowplugs at 10 hp | 2 × 4 seeds, first raid | Downs in the first raid, first-raid length | Pick the variant with ≤ 2 of 7 downed |
| L3 | Seizer at the 2nd nest | 4 seeds × 60 min, the bot attacks nests | Seizer time awake; seizes and breaks; stomp hits; downs near it; share of damage from firebox vs Stroke | Kill in 60–120 s; ≤ 1 down per Seizer fight; ≥ 50% of damage from the firebox or Strokes |

**Bot logic needed:** today the bot shoots what is nearest. For L1 it needs a simple flank rule for the Knocker (sidestep its charge, shoot when it's side-on). For L3 it needs to aim at the firebox hit box and to shoot the feeders first. Without these the numbers will read worse than a player.

## Order and size
1. Steps 1–3 (knobs, scale, front plate): small, then L1 + L2.
2. Step 4 (the Seizer): a new enemy, the biggest item; then L3.
3. Art's models replace the scaled grey boxes whenever they land; the scale knobs stay for tuning.
