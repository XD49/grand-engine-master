# Systems: bar shoot-out landing options (2026-12-02)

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
