# World Book 5: Creatures and raiders, Art
**Lead:** Art (Office Art Director). Answers GM's brief in `05 - Creatures and raiders.md` §9 and GAP 1. Draft, 2026-12-02. The Glowplug's full Art entry is `05a - Glowplug - Art.md`.
Tags as in chapter 1: **Locked** / **PROPOSED** / **DRAFT** / **GAP**.

**Picture:** `reports/board/img/Art - Ch5 creatures v02.png` (2D, Pillow; no GPU). v01 kept (its clash panel had text over a figure). Script: `tools/art2d/draw_ch5_creatures_v02.py`.

## 1. Locked rules this page follows
- Names Siphon, Glowplug, Knocker; numbers per sys-fight-numbers-v1.
- Enemy family is rust red (`#6A2E28`). Danger red `#FF3B2E` is the Knocker's alone. The HUD's enemy marker red `#E8553C` is a different red, on purpose.
- They arrive in the Blow-by (one dark rolling bank). Light only from heat; their lanterns and eyes are the only light they carry.
- Scrap, spikes, asymmetry: never Ancient stone or brass, never the Master's bolted steel.

## 2. GAP 1 answered: three silhouettes (row 1)
**Art confirms GM's proposal.**

| Creature | Shape | Size | Its one light | From the iso camera |
|---|---|---|---|---|
| **Siphon** | **tall hunch**: leaning body, sack on its back, hose snout, lantern on a stalk | body 1.3 m, lantern ~1.5 m (grey box s0 capsule) | lantern, amber `#FFB04A` (PROPOSED, see §3) | a dot with an amber light |
| **Glowplug** | **flat arrow**: low wedge, back fins, plug-head nose, cable tail | 1.8 × 0.9 m | plug tip, tell orange `#FF7040` (eyes dim ember `#B8452E`) | a wedge with a grey tip |
| **Knocker** | **block**: flat box on two thick legs, piston ram on one side | 1.6 × 2.0 × 1.4 m | glowing slit, danger red `#FF3B2E` | a big square with a red slit |
| Master (for scale) | round head, steel body | 1.8 m | none; yellow `#F2B226` | a dot with a yellow bar |

- **Height ladder:** Glowplug 0.9 < Siphon 1.3 < Master 1.8 < Knocker 2.0.
- **Top lines never repeat:** hump + stalk light / low wedge + fins / flat box + ram / round head.
- **One light each, one colour each.** The Master's yellow is never on an enemy.
- **Why not low and four-legged:** the clash panel shows a low four-legged Siphon next to the Glowplug. Same height, same legs, same wedge; at the iso camera only the stalk differs.
- PROPOSED: the lore line "a low four-legged scrap critter" (Loop names v2) becomes **"a hunched scrap thing with a lantern on a stalk"**. GM to change the text.

## 3. The swarm at night (row 2 left)
- Palette v2 deep night. The swarm reads as a **moving string of amber dots**, wobbling and bunching inside the Blow-by.
- Only the front ones show bodies, black against the thinned fog at the frost line.
- Glowplugs show only dim ember eyes until a tell; a Knocker shows its red slit.
- PROPOSED rule: **nothing else in the dark is amber.** Your own lights are white and yellow, so an amber dot always means Siphon.
- **PROPOSED colour change (needs a card):** the locked grey-box colour plan (art-colours) gives Siphon lanterns the tell orange `#FF7040`, the same as the Glowplug's tell. This sheet draws them **amber `#FFB04A`** instead, so a pounce tell is never lost in a string of lanterns. If the director says no, the lanterns go back to `#FF7040` and the Glowplug tell needs another cue (the collar alone).

## 4. The Knocker's piston arm (row 2 right; DRAFT)
Three frames against the Master's steel wall:
1. **Wind-up 0.45 s** (Systems' tell): the ram pulls back, the slit flares lighter (`#FF8A70`).
2. **Knock:** the ram shoots out; the wall plate buckles; a white impact star.
3. **Recoil:** dust at the foot, the plate stays dented (5 damage per hit vs a Siphon's 1).
- The sound is the warning (every step a deep knock). The flare must land on the same beat as Sound's wind-up.
- PROPOSED: wall dents are **visible damage states** on the wall plate (2 steps before it breaks), so the player sees the Knocker's work before the wall falls.

## 5. The nest (row 3; DRAFT look, PROPOSED P5-2 lore)
| State | Look |
|---|---|
| By day | Patched tents on scrap poles round a crater rim, one fire in the middle; a **smoke column you can see from the court** (it points you to it) |
| By night | One fire glow plus a **ring of lanterns** on the rim |
| Cleared: the Warm Crater | Tents gone; the ground inside the rim **thawed** (tan-grey), a low ember core, steam rising, a soft frost edge at the rim |

- Same rust and scrap kit as the creatures. **No Ancient A/B/C shapes** (ch 2 GAP 1, until who the Siphons are is decided).
- The Warm Crater shows heat **the same way the engine does**: thawed ground, a soft frost edge, no glow from below. Art backs GM P5-2.

## 6. GAPS for Art
1. **Who the Siphons are** (GM GAP 3) may let their kit use Ancient pieces (the Glowplug's plug head is already one stolen Ancient part). Until decided: scrap only.
2. **The Siphon needs a stage 1 model** (only the s0 capsule exists). Needs a GPU clearance; same pipeline as the Glowplug s1.
3. **The Knocker needs a stage 1 model.** Needs a GPU clearance.
4. **The swarm string at night** must be checked at the real iso camera. The lantern at 1.5 m is only a few pixels: it may need a small glow halo (Eevee bloom is not in Unity: a sprite).
5. **The nest's name** (ch 6) does not change the look.
