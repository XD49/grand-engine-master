# World Book 5: Creatures and raiders, Art
**Lead:** Art (Office Art Director). Answers GM's brief in `05 - Creatures and raiders.md` §9 and GAP 1. Draft, 2026-12-02. The Glowplug's full Art entry is `05a - Glowplug - Art.md`.
Tags as in chapter 1: **Locked** / **PROPOSED** / **DRAFT** / **GAP**.

**Picture:** `reports/board/img/Art - Ch5 creatures v02.png` (2D, Pillow; no GPU). v01 kept (its clash panel had text over a figure). Script: `tools/art2d/draw_ch5_creatures_v02.py`.

## 1. Locked rules this page follows
- Names Siphon, Glowplug, Knocker; numbers per sys-fight-numbers-v1.
- Enemy family is rust red (`#6A2E28`; DECIDED 12-02: it stays this dark, the value floor was lowered to `#383838`, see ch 7). Danger red `#FF3B2E` is the Knocker's alone. The HUD's enemy marker red `#E8553C` is a different red, on purpose.
- They arrive in the Blow-by (one dark rolling bank). Light only from heat; their lanterns and eyes are the only light they carry.
- Scrap, spikes, asymmetry: never Ancient stone or brass, never the Master's bolted steel.

## 2. GAP 1 answered: three silhouettes (row 1)
**Art confirms GM's proposal.**

| Creature | Shape | Size | Its one light | From the iso camera |
|---|---|---|---|---|
| **Siphon** | **tall hunch** → design A, gorilla hunch on long knuckle arms, lantern on a bent stalk (DECIDED 12-03, see §5d): leaning body, sack on its back, hose snout | body 1.3 m, lantern ~1.5 m (grey box s0 capsule) | lantern, amber `#FFB04A` (DECIDED 12-02, see §3) | a dot with an amber light |
| **Glowplug** | **flat arrow** → design A, low wolf with a saw of fins on the spine (DECIDED 12-03, see §5d): low wedge, plug-head nose held level, cable tail | 1.8 × 0.9 m | plug tip, tell orange `#FF7040` (eyes dim ember `#B8452E`) | a wedge with a grey tip |
| **Knocker** | ~~block~~ → **design A, one giant hammer arm** (DECIDED 12-03, see §5c): top-heavy brute, hammer arm as big as its body on one side | 1.6 × 2.0 × 1.4 m | glowing slit, danger red `#FF3B2E` | a big square with a red slit |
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
- **DECIDED (director, 12-02): Siphon lanterns are amber `#FFB04A`**, and nest lanterns too. They are never the tell orange `#FF7040`, which is now only the Glowplug's pounce warning. This replaces the old grey-box plan (art-colours), where the lanterns were `#FF7040`.

## 4. The Knocker's piston arm (row 2 right; DRAFT)
Three frames against the Master's steel wall:
1. **Wind-up 0.45 s** (Systems' tell): the ram pulls back, the slit flares lighter (`#FF8A70`).
2. **Knock:** the ram shoots out; the wall plate buckles; a white impact star.
3. **Recoil:** dust at the foot, the plate stays dented (5 damage per hit vs a Siphon's 1).
- The sound is the warning (every step a deep knock). The flare must land on the same beat as Sound's wind-up.
- **One-sided ram: wanted** (Systems, 2026-12-02). It reads at a glance as "go round to the other side". The front plate guards the front 90° (×0.25 damage); the sides and back are weak. Art's next pass (optional, Systems): a thicker plate look on the ram side, the bare back showing on the open side.
- PROPOSED: wall dents are **visible damage states** on the wall plate (2 steps before it breaks), so the player sees the Knocker's work before the wall falls.

## 5. The nest (row 3; DRAFT look, PROPOSED P5-2 lore)
| State | Look |
|---|---|
| By day | Patched tents on scrap poles round a crater rim, one fire in the middle; a **smoke column you can see from the court** (it points you to it) |
| By night | One fire glow plus a **ring of lanterns** on the rim |
| Cleared: the Warm Crater | Tents gone; the ground inside the rim **thawed** (tan-grey), a low ember core, steam rising, a soft frost edge at the rim |

- **Frost under a live nest (Systems, 2026-12-02): look only.** A small melted, damp patch right under the nest (a few metres) with a heat glow. It is **not** heat in play: no build area, and the frost line still comes only from the engine. After the nest is cleared, that patch stays as the Warm Crater.
- Same rust and scrap kit as the creatures. **No Ancient A/B/C shapes** (ch 2 GAP 1, until who the Siphons are is decided).
- The Warm Crater shows heat **the same way the engine does**: thawed ground, a soft frost edge, no glow from below. Art backs GM P5-2.

## 5b. Sizes: option B picked (director, 2026-12-02)
The §2 heights above are today's build. The director picked **size option B**; the final-look sheets show it beside the Master (1.8 m):
| Raider | Size (B) | Sheet |
|---|---|---|
| Siphon | 1.3 m (lantern ~1.5 m) | `Art - Siphon final look v01.png` |
| Glowplug | ~3 m long, 1.5 m at the shoulder | `Art - Glowplug final look v03.png` |
| Knocker | ~5 m tall, 3 m wide, armoured front | `Art - Knocker final look v03.png` |
| **Seizer** (giant, nests from the 2nd on) | 8–10 m tall, ~5 m wide, ~9 m long | `Art - Seizer final look v01.png` (old shape; design B DECIDED 12-03, see §5e) |

**The Seizer (shape settled by GM + Systems; name DECIDED by the director 12-03, names-4):** a long body with a high hump of cylinder heads, **never a cube**. The firebox door sits at chest height or lower and is the **brightest thing on it**, violet `#A86CFF` (PROPOSED colour, the only free hue). It smashes through gaps between buildings. **Arms (Systems, ladder v1 §3): wider, not lower.** They hang about 4 m out from the body, matching the seize reach, so the grab range reads from the arms and the firebox shows from the side. Lower arms would cover the door from the front. Sheet v01 still has the old arms (they hide the door from the side): fix in the next Seizer pass.

## 5c. Knocker design A: one giant hammer arm (DECIDED, director, 2026-12-03)
The director picked design A from the Codex design explore (board 18:44Z: "Omg I love it. More please"). It replaces the plain block.
- **Shape:** top-heavy, upright brute about 5 m tall. **One giant piston hammer arm on its right, as big as its body**, ending in a spiked riveted hammer block. A small claw arm on the left. Shoulder spikes, chains, and the loot sack strapped high on its back with junk on top.
- **Kept from the locked rules:** a tall riveted front plate hanging from the chest guards the front; the back is bare and weak (frame, pipes, sack straps). One light only: the narrow slit in a dark round head, danger red `#FF3B2E`, flaring `#FF8A70` on the wind-up. Dark rust body `#6A2E28` to `#7A3A2E`, never bright orange.
- **Why it works:** the arm is half its mass, so the one-sided ram reads from anywhere, and the bare side is the side to flank (Systems' "go round to the other side").
- **Sheets:** `Art - Knocker codex design explore v01.png` (the pick), `Art - Knocker A refined v01.png` (turnaround, hammer swing, slit close-up: the guide for the Blender stage 1 model). Codex base + Art pass, ideas only; the shapes are built in Blender.
- **Open:** the slit sits at mid height (about 3.5 m); check it in the game camera on the stage 1 model.
- **Stage 1 v01 = CHANGE (director 12-03):** "the Giant right arm might need to extend to the right abit so that it doesn't overlapp with the body and the leg". Checked (`img/Art - Knocker A overlap check v01.png`): the hammer block sat 0.45 m inside the right leg and the shaft 0.08-0.16 m inside the frame. Fix, PROPOSED: arm centre 1.18 m -> 1.78 m out + a shoulder bracket to the yoke (`tools/blender/make_knocker_a_s1_v02.py`). **Built 12-03 as s1 v02** (`img/Art - Knocker A s1 v02.png`, 2318 verts): the block stands clear of the leg in front and back views; 0.6 m wider. Card "the overlap, and the fix" with the director.

## 5d. Siphon design A and Glowplug design A (DECIDED, director, 2026-12-03)
- From the Codex design explores v01 (`img/Art - Siphon codex design explore v01.png`, `img/Art - Glowplug codex design explore v01.png`; Codex base + Art pass).
- **Siphon A:** today's family read made heavier. Gorilla hunch, knuckle-walking on long arms, a rag cape over a riveted back plate, the ore sack on top, the amber lantern on a bent stalk from its back. 1.3 m body, lantern ~1.5 m. Scrap only.
- **Glowplug A:** today's flat arrow with a clear top line: a saw of bent fins from neck to tail, the plug head held low and level like a lance, coiled-piston legs, hooked forelegs, cable tail with copper ends. ~3 m long, 1.5 m at the shoulder. Only the plug tip glows `#FF7040`.
- **Refined sheets: build = yes (director 12-03).** `img/Art - Siphon A refined v01.png`, `img/Art - Glowplug A refined v01.png` (turnaround + pose with the Master, Art pass v02). **Stage 1 models v01 built 12-03:** `img/Art - Siphon A s1 v01.png` (1264 verts), `img/Art - Glowplug A s1 v01.png` (2116 verts; ~3.1 m tip to rear feet, the guide said ~2.8). Cards with the director.

## 5e. Seizer design B: the crab, arms raised (DECIDED, director, 2026-12-03)
- From `img/Art - Seizer codex design explore v01.png` (pick B). The fight is decided as "parts" (Systems, Seizer fight v2).
- **Shape needs from Systems (fight v2 §7), all apply now:** shoulder couplings seen from the front 3/4 and the side (thick pins + hoses in a lighter metal than the rust, not violet, with a gap between claw and shoulder); two hump stacks made clearly bigger as open-mouthed feed chutes on the top or back; claws that open and close + a hold-overhead pose (the Hurl); a broken-arm pose (one arm hanging, hoses spraying steam); front legs that rear up (the stomp); a lying-wreck pose (legs splayed, claws forward, firebox dark); firebox low and in front.
- The shapes are our own, from design B; nothing is copied from another game.
- Next: a Seizer B refined sheet (turnaround + those poses, the Master for scale, Codex base + Art pass), after the concept batches.

## 6. GAPS for Art
1. **Who the Siphons are** (GM GAP 3) may let their kit use Ancient pieces (the Glowplug's plug head is already one stolen Ancient part). Until decided: scrap only.
2. **The Siphon needs a stage 1 model** (only the s0 capsule exists). Needs a GPU clearance; same pipeline as the Glowplug s1.
3. **The Knocker needs a stage 1 model**, now to design A (§5c). The final-look build (Knocker v03 sheet) is primitives only. Its slit came out pale in every AI paint-over: the true colour is the Eevee render.
4. **The swarm string at night** must be checked at the real iso camera. The lantern at 1.5 m is only a few pixels: it may need a small glow halo (Eevee bloom is not in Unity: a sprite).
5. **The nest's name** (ch 6) does not change the look.
