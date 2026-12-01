# Systems: the first 10 minutes with the wall twice as far, and the ore scaled out

Systems Designer, 2026-12-02. For the Level Designer and the Lead.

**The director:** "We can expand the ore too. So some still stay in and some stay out."

**Code numbers used** (checked 2026-12-02):
- the face line is 23.5 m from the centre;
- walk `MoveSpeed` 4.5 m/s, sprint 6.75;
- `BeltSpeed` 2.2 tiles/s;
- a belt craft is 4 iron ore → 10 belts, 1.5 s (`Progress.cs`);
- `start_belts` 24;
- `mine_time_s` 0.8;
- `DrillInterval` 2.0 s;
- `cool_grace_s` 20 in tier 0;
- **drills must stand in the power field** (`Power.Covers`): `field_base_m` 46 from the centre, so 22.5 m from the face at stage 0, plus 8 per stage;
- `map_half_m` 112, Siphon 5 m/s.

## Two ways to scale the rings
| | **S1: ring 0 stays, rings 1–2 scale** | **S2: every ring ×2** |
|---|---|---|
| Wall (D1) | 73.5 from the centre (50 from the face) | same |
| Ring 0 from the face | 14.5–16.5 (inside) | **29–33** (inside) |
| Ring 1 | 32–38 → inside, the "home" ring | 64–76 (outside) |
| Ring 2 | 55–65 (outside) | 90–110 (outside: needs `map_half_m` about 135) |
| In / out | rings 0 + 1 in, ring 2 out | ring 0 in, rings 1 + 2 out |

Both match "some in, some out". **S1 changes nothing in the first 10 minutes.** S2 needs the knobs below.

## S2 timing check (ring 0 at about 31 m from the face)
| Target | Today (16 m) | S2 (31 m) | Verdict |
|---|---|---|---|
| Walk engine ↔ ring 0, one way | 3.6 s | 6.9 s | +7 s a round trip |
| Hand mining 1:30–3:00 (2–3 trips: T2 20 mined, T3 30 carried) | fits | about +20 s | ✓ fits |
| The engine cools while you walk (`cool_grace_s` 20) | ✓ | ✓ (one trip 14 s) | ✓ |
| **First drill (step 8)** | in the field | **outside the field (22.5 m)** | ✗ **blocker** |
| **First belt line** (vein → mouth, plus about 4 turn-in tiles) | about 20 belts, 24 in hand ✓ | **about 35 belts** | ✗ **blocker** (24 in hand, and the pile's 10 iron ore goes into the engine) |
| Belt travel time | 9 s | 16 s | ✓ (under the 20 s grace) |
| **Iron line by about 6:00** (a second line) | about 20 more belts: 2 crafts (8 ore) | about 35 more: 4 crafts (16 iron ore, about 40 s of mining and walking) | ⚠ about 6:40 |
| First attack by 12 min | timer | timer | ✓ unchanged |
| Siphons map edge → ring 0 drills | 72 m / 14 s | 57 m / 11.5 s (at `map_half_m` 112); 80 m / 16 s at 135 | ✓ the 30 s far beat covers it |
| Driver sprint engine → ring 0 | 2.4 s | 4.6 s | ✓ still beats them |

## Knobs that keep the first 10 minutes on target under S2
| Knob | Now | S2 value | Why |
|---|---|---|---|
| `field_base_m` | 46 | **≥ 23.5 + ring0_max + 2 = 58.5 → 60** | the first drill must stand in the field. (With +8 per stage, the field reaches the D1 wall at stage 2, not stage 4) |
| `start_belts` | 24 | **70** | one coal line + one iron line of about 35 each, with no crafting before 6:00 |
| `ore_ring0_min_m` / `max_m` | 14.5 / 16.5 | 29 / 33 | the LD's scale |
| `map_half_m` | 112 | 135 (only if ring 2 goes to 90–110) | keeps a 38 m approach past ring 2 |
| `mine_time_s` | 0.8 | **unchanged** | mining isn't the slow part; the walk is |
| belt craft (4 ore → 10) | — | **unchanged** | with 70 in hand, crafting starts after the first 10 |
| `first_raid_by_min` | 12 | unchanged | timer-based |
| tutorial step 6 text / vein | "vein at 17 m" | ring 0 coal at about 31 m | the hint marker points there |

## Systems' pick
1. **S1 if the LD can keep ring 0 near.** It is already "some in, some out", and the first 10 minutes need no retune.
2. **If ring 0 must move out (S2), add a small starter pair close in** (one coal and one iron patch at about 10–12 m from the face, ring 0's 0.6 size). Hand mining, the first drill and the first belt (12–16 belts) stay where they are tested, and the ring 0 patches at about 31 m become the first expansion around minute 8–12, right where the first attack bites.
   - Code: `ore_starter_pair_m` exists, but the L2 layout (`ore_layout` 4) skips it today (`PlaceRings` returns before it). **The Coder must call it in L2 too** (a few lines).
   - With the starter pair, `field_base_m` 46 and `start_belts` 24 can stay. Raise `field_base_m` to 60 only when ring 0 should be drilled in tier 0.
3. **Pure S2 with no starter pair:** use the knob table above (`field_base_m` 60, `start_belts` 70). The iron line lands about 6:00–6:30. Check it in a bot run.

## The Level Designer's reading 1 (wall row 73, 49 m out): Systems check, 2026-12-02
Reading 1 is S1 above, so the first 10 minutes stay as they are. **Systems ✓ reading 1.** The LD's five questions:

| # | Question | Systems' answer |
|---|---|---|
| 1 | Ring 1 safe inside the wall? Step its richness down? | **Keep the richness at 0.9–1.3.** Ring 1 isn't fully safe: the 24 m port is open, so gap-seek brings raiders straight in. It's "home ground you must hold", not a free zone. It gets power at stage 2 (46 + 16 = 62 from the centre ≥ 23.5 + 38), which is already a step. |
| 2 | Strays on ring 2 outposts? | **Yes, from the first drill there** (still after the first attack, `stray_after_first_raid` 1). That's the outpost tension. **New issue:** ring 2 at 56–66 m out needs the field at ≥ 80 m from the centre, which is **stage 5** (today stage 3). Either accept outposts 2 stages later, or give ring 2 a local power post (later). Systems: accept it for M1. |
| 3 | `front_wall_gap_m` 35 | **✓.** 7 s at Siphon speed, as today. The beats stay: far 30 s, near 10 s. Rule: the front is the further of the wall + 35 and ring 2's outer edge + 6. |
| 4 | Half-price foundation walls on 456 m | **Change to `foundation_wall_cost_mult` 0.35.** A full seal is then about 160 wall items (today 132 at 0.5 on 264 m). It stays a real job but not a 1.7× chore. |
| 5 | 10 s from the wall to the engine vs the first attack at 8–12 min | **✓, no change.** The first attack goes for drills, and ring 0 drills are about 33 m (6.6 s) inside the wall. The longer court gives a first-time player more room to catch them, which suits a first fight. Knockers' 10 s walk to the engine is fine: the near beat plus 10 s is enough to intercept. |
