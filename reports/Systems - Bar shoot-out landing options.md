# Systems: bar shoot-out landing options (2026-12-02)

## Update 2026-12-02: bar openings settled (Systems + GM; Art's gap)
- **Final: 3 openings in the face at x −3, 0, +3, as built in grey box v08.** The side openings are 0.6 × 0.4 with sill 1.1. **The centre one is the Casting Wheel notch** (x ±1.2, y 1.3–2.2), so before sorting every bar comes off the Wheel. Lore (GM): one wheel gives, through three openings into one gutter. The plain word "mouth" stays.
- Picked over the one-mouth + gutter variant because it needs no change to the grey box or the code, and the home departments are paused.
- **Art:** outline v13 keeps the ±3 holes and adds the centre opening (the notch). A brass gutter look behind the openings is optional, Art and GM's call.
- The Locked row says "a mouth"; three openings are built. That's a wording fix for the Home Lead if wanted.

## Build check, grey box v08 (office-Systems, 2026-12-02, code read of `BarDrop.cs` + `EngineCore.cs:193`)
- **Pass: each bar drops from its zone's mouth onto its own zone.** The zone comes from `ShelfZones()` for the newest bar. `BarMouth_Iron/_Any/_Copper` are read from the v08 model, with knob fallbacks. The rest spot is kept inside the zone (side ±0.4, Any ±1.2; with the bar's half-width it stays inside the zone edge at ±1.5). The bar can't land past its rest spot. Lag catch-ups are staggered 0.05 s apart. The cap of 40 on screen is kept.
- **Pass: the sparks die in the air.** They start from the spout at about 7 m with up speed 5–8 m/s and live 0.9 s, so the lowest spark ends at about 7.5 m, far above the shelf (0.5 m).
- **Gap against the newer lock rev-playtest-1:** the lock says the shelf "shows how many are there (a visible pile)". Today each dropped bar disappears after `bar_drop_life` 2.5 s, and the count shows only in the Alt label (`HudAlt.cs:181`). This spec had left the lasting pile as a later visual task. **The lock now makes it needed.** Proposed fix (Coder): the bar stays at its rest spot until it is picked; past about 14 per zone, it hides and only counts. That needs the director's OK through the Lead.
- Small point: the outward and up spark speeds are hard-coded to the spec values (3.5–6, 5–8). Only the side speed is a knob. That's fine unless someone wants to tune them.

## DECIDED: the fountain is VFX only, and the bars drop into the shelf (director, 2026-12-02)
Options A, B and C below are **out**. The director said: "reduce the scope… let the shoot out only the vfx. For now the ore just dropped into the tray." No new card.

### 1. The bar mouths: one per zone, three in all
- **Where:** in the south face (the factory side), just above the P2 shelf's back edge (o 0), at the centre of each zone:

  | mouth | x | zone |
  |---|---|---|
  | `BarMouth_Iron` | −3 | iron, columns −4..−2 |
  | `BarMouth_Any` | 0 | any, −1..+1 |
  | `BarMouth_Copper` | +3 | copper, +2..+4 |

  - The Any mouth reuses the Casting Wheel notch under the deck grate (x ±1.2, y 1.3..2.2), so the bar visibly comes off the Wheel. The side mouths sit between the notch (±1.2) and the stair slot (±4.6), so nothing clashes.
  - This matches the GM's "Offering Table, 3 spouts".
- **Size:** an opening 0.6 m wide and 0.4 m tall, with its sill at **y 1.1**. A short brass lip runs out to o +0.3 and tips down. That is 0.6 m above the shelf top (0.5), so the bar drops in clear view, below the deck (3.9) and the picking inserters (row 2, o 2..3).
- **Which mouth:** the bar's zone from `ShelfZones()[output.Count − 1]`. This works with or without the `shelf_sort` upgrade: without it, bars fill the zones in order, as the shelf logic already does.
- **The drop (scripted, no Rigidbody):**
  1. The bar appears 0.3 m inside the mouth.
  2. It slides out along the lip at `bar_drop_push` 1.5 m/s.
  3. It falls 0.6 m to the shelf (about 0.35 s).
  4. It slides along its zone, slowing at `bar_drop_decel` 5 m/s², to a random rest spot inside the zone: o 0.4..1.6, column ±0.4 off the zone centre (±1.2 for Any). It must not cross a zone border.
  5. It makes one clink, rests, its glow fades, and it goes after `bar_drop_life` 2.5 s, as today.
  - A pile that stays until the bar is picked is a later visual task, not part of this.

### 2. Timing
- **One bar per forge tick.** That is already the case: `BarFly` is called once for each bar in `ProcessQueue` (EngineCore.cs:191). A tick is `GameState.BarTime` 1.0 s divided by the burn speed, so late burns run up to about 14 bars/s, roughly 5 per mouth. The drop takes about 1 s and the bars overlap, which is fine.
- Keep the visual cap (`flying > 40` → skip the model, still count the bar).
- If several bars come out in one frame (a lag catch-up), stagger them 0.05 s apart.

### 3. The VFX fountain (no bars in it)
On each forge tick, a burst of sparks and glow comes out of the old spout at the same spot as today (1 m inside the face, 7 m up), tinted with the bar's ore colour. It keeps the rhythm and the lift the director likes. The sparks die in the air, so nothing appears to land far off.

| knob | value | meaning |
|---|---|---|
| `fountain_on` | 1 | 0 = off |
| `fountain_sparks` | 6 | sparks per bar |
| `fountain_v_out` | 3.5..6 | outward speed (m/s), same as today's throw |
| `fountain_v_up` | 5..8 | upward speed (m/s), same as today |
| `fountain_v_side` | ±2 | sideways speed (m/s) |
| `fountain_life` | 0.9 | seconds; sparks fade out before they come down near the shelf |
| `fountain_size` | 0.08 | spark size (m) |
| `fountain_glow` | 6 | spout light intensity per burst (decays over 0.3 s; one light, not one per spark) |
| `fountain_max` | 300 | particle cap |

Use one Unity ParticleSystem at the spout and `Emit(n)` per bar, not primitives. The Coder's version is a placeholder; Art can restyle the particles later.

### 4. What the Coder changes in `EngineCore.BarFly`
1. Split it into `Fountain(bar)` (the particle burst above) and `BarDrop(bar, zone)` (the scripted drop from the zone's mouth). `ProcessQueue` calls both at line 191.
2. Remove the Rigidbody throw (the speeds at lines 146–150). Keep the old throw only when there is no shelf (`!Layout.HasShelf`, `greybox_model 0`), so the old trays still work.
3. Mouth positions: read the empty nodes `BarMouth_Iron`, `BarMouth_Any` and `BarMouth_Copper` from the grey box FBX. Until the nodes exist, use the knobs `bar_mouth_x` 3 (±x for the side mouths), `bar_mouth_y` 1.1 and `bar_mouth_o` −0.3. Spout position: the node `BarSpout`, or the knobs `fountain_o` −1 and `fountain_y` 7.
4. New knobs in knobs.csv: the `fountain_*` and `bar_drop_*` rows above, plus `bar_mouth_*`.
5. Tests: no change to `output`, `GameState` or the shelf counts. This is visual only, and the existing tests must still pass.

### 5. The Level Designer: empty nodes and holes in the grey box FBX (rule 17)
- `BarMouth_Iron` (−3, o −0.3, y 1.3), `BarMouth_Copper` (+3, o −0.3, y 1.3), `BarMouth_Any` (0, o −0.3, y 1.5; it sits on the notch's sill at 1.3, so it drops 0.8 m). These are the points a bar appears from, inside each opening.
- `BarSpout` (0, o −1, y 7), where the fountain comes from.
- Cut two 0.6 × 0.4 m openings with lips at x ±3 (sill y 1.1). The Any mouth uses the Casting Wheel notch.
- The south face first; mirror ×4 like the rest.

---
*(Below: the earlier options, kept for the record.)*

**Director (playtest):** "When the engine ignition finishes, I like that the ore shoots out like now, but it shoots further than the tray we designed. Can we have solutions proposed?"

**Picture for the card:** `ArtSource/Board/Engine/bar_landing.png` (script `make_bar_landing.py`, side view: Today, A, B, C). The arcs are computed with Unity's gravity (9.81), not hand-drawn.

## Why it misses today
- `EngineCore.BarFly` (EngineCore.cs:141) spawns each smelted bar 1 m inside the south face at 7 m up, at a random x from −5 to +5. Its speed is 3.5–6 m/s outward, 5–8 m/s up and ±2 m/s sideways. It is a Rigidbody, and it is destroyed after 2.6 s.
- The bars land **5.3–12.6 m** out from the face. The P2 shelf is **0–2 m** out (rows 0–1, x −4.5..+4.5, top 0.5), so the bars fly 3–6× too far. The spawn x (±5) is also wider than the shelf (±4.5).
- The shelf plate has no collider (`Prim.Box(..., false)`, Layout.cs:703), so even a bar that crosses the shelf falls through to the ground.
- The flying bar is only a visual. The real bar goes into `output` (the shelf count) as soon as it is forged. The only fix needed is to make the picture match: the bar should land where it is counted.

## The options

### A. Aimed fountain (recommended)
Each bar keeps the same high pop as today (it rises 2–3 m above the spout, so the apex is 9–10 m), but its flight is **solved to land on the shelf**, inside **its own zone**: iron to the left columns, any in the middle, copper to the right. On landing it makes one small skip (a clink), settles, its glow fades, and it goes. The outward speed drops from 3.5–6 m/s to **1.4–1.9 m/s**. The flight lasts about 2.0 s.
- **What changes:** code only. No new model.
- **Good:** every bar lands, the lift and the glowing stream stay, and the bars show the zones without any text (iron left, copper right), which teaches the shelf.
- **Cost:** it reads as a fountain that rises and drops onto the table, not a long throw. That is the trade.
- **Knobs (new rows in knobs.csv):**

  | knob | value | meaning |
  |---|---|---|
  | `bar_fly_mode` | 1 | 0 = today's throw (for A/B testing), 1 = aimed |
  | `bar_fly_from_o` | −2.5 | spout, metres in from the face |
  | `bar_fly_from_y` | 7 | spout height (m) |
  | `bar_fly_apex_m` | 2.5 | rise above the spout |
  | `bar_fly_apex_jitter` | 0.5 | ± random rise, so the stream looks alive |
  | `bar_fly_land_margin` | 0.3 | lands o 0.3..1.7 and at least 0.3 m inside the zone's edge |
  | `bar_fly_skip` | 0.25 | landing skip as a fraction of the fall speed (0 = dead stop) |
  | `bar_fly_life` | 2.8 | seconds until it is removed (flight ~2.0 + settle and fade ~0.6) |
- **Code (Coder, ~30–40 lines):**
  1. In `BarFly`, get the landing tile from `ShelfZones()[output.Count − 1]`, the zone this bar was just given. Pick a random column in that zone (iron offset < −h, any −h..+h, copper > +h) and a random o in the margin band.
  2. Solve the velocity: `vy = √(2g·apex)`, `T = vy/g + √(2(from_y + apex − 0.5)/g)`, `v = ((tx − x0)/T, vy, (to − o0)/T)`. The south face is world-aligned, so o is −z.
  3. Move the bar with a small scripted arc component (like `TankBurst`'s nuggets), not a Rigidbody. That way it is exact, needs no shelf collider, and cannot roll off. At y 0.5: skip once (`vy = skip·|vy|`, horizontal ×0.3), then rest and fade.
  4. With no shelf (`!Layout.HasShelf`, the old trays at `greybox_model 0`), keep today's throw.
- **For the Level Designer later (optional):** an empty `BarSpout` node in the grey box FBX, so the spout follows the model instead of knobs (rule 17). Art can add a small brass spout there.

### B. Bell Hood (deflector)
Today's throw stays exactly as it is. A curved brass hood hangs over the shelf, from the face at about 11 m out to o +2 at about 7.5 m. Every bar hits its underside at 7.5–10 m up, clangs, throws sparks and drops straight onto the shelf (landings at o 0.7–1.6).
- **What changes:** a new model, a collider and a sound.
- **Good:** the strongest hit, because the full-speed throw stays and the clang adds weight.
- **Cost:** a 3 m deep, 9 m wide hood 8–11 m up sits between the iso camera and the shelf and the Pulpit deck. It needs the dithered wall fade, or the player loses sight of the shelf and the lever. It also adds a big new silhouette to the engine face that the GM and Art have not designed.
- **Knobs and code:**
  - The LD or Art models the hood (rule 17).
  - The Coder either does a scripted hit test against the hood curve (`hood_o`, `hood_y`, `hood_r`) or gives the hood a MeshCollider on the Debris layer with low bounce (0.1). With physics, some bars bounce off the 2 m shelf, so the scripted way is safer.
  - The Coder adds a camera fade on the hood and a clang (Sfx).

### C. Low spit + back-lip
The bars shoot fast and flat (4–5.5 m/s) out of a low mouth: the Casting Wheel notch under the deck grate, which already exists in grey box v07 (x ±1.2, z 1.3..2.2). They skid along the shelf, knock a 0.5 m brass back-lip on the outer edge, and stop (landings at o 1.7–1.9).
- **What changes:** a mouth (the existing notch) and a lip on the shelf model.
- **Good:** a real "shot" that stays short, and it ties the bars to the Casting Wheel.
- **Cost:**
  - The high fountain the director liked is gone.
  - All bars leave a 2.4 m wide notch, so filling the zones across 9 m needs a wide sideways fan.
  - The lip sits right where the row-2 inserters pick from the shelf. The pick reach and height would need re-checking with the LD and GM.
- **Knobs:**

  | knob | value | meaning |
  |---|---|---|
  | `bar_spit_v` | 4–5.5 | outward speed (m/s) |
  | `bar_spit_up` | 0.5–2 | upward speed (m/s) |
  | `bar_skid_decel` | 6 | slowdown while skidding on the shelf (m/s²) |
  | `bar_lip_h` | 0.5 | back-lip height (m) |
  | `bar_lip_bounce` | 0.3 | how much speed a bar keeps off the lip |

  The code is the same scripted-arc component as A, plus the skid.

## Recommendation
**A, the aimed fountain.** It keeps what the director likes (the glowing lift out of the engine), every bar lands on the shelf, it needs no new model, it hides nothing from the camera, and it shows the zones for free. It is one Coder change behind `bar_fly_mode`, so the director can compare it with today's throw (mode 0) in one build.
- If the director wants more "throw" than A gives, **B** is the add-on. It can come later as an engine upgrade moment ("the Hood is forged"). C changes the feel the most and touches the pick row, so I don't recommend it.

## Not in scope (note only)
- Bars don't stay on the shelf as models. The shelf shows only a count (HudAlt.cs:188). If the director wants to see a pile grow per zone, that is a separate visual task (Art and the Coder) and needs a card.
