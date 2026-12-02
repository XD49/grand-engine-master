# Art checks, 2026-12-03: Knocker A views v02 (Art 3D) and UI edge caps v02 (UI)

Art, for the Lead. Look check only; nothing was redrawn.

## 1. Knocker A multi-view v02 (Art 3D): PASS, with two notes

Files checked: `reports/art/meshy/art-knocker-a-codex-multiview-v02.png` (against v01), `art-knocker-a-meshy-multiview-quick-v02.png`.

- **The director's REVISE is met.** The thin bar is now a thick riveted bracket, about head height, with a big round pivot hub and bolt. It is the same in the front, back and 3/4 views; the side view rightly shows almost none of it (it sits on the far side).
- **Nothing else moved.** Same pose, frame, top and foot lines (top 9-24 px, feet 957-968 px, as v01), same rust #6A2E28 to #7A3A2E, red slit the only glow, open air kept between the arm and the body.
- **Meshy result:** the bracket and hub survive in the remesh (4,019 tris). Two notes for the Blender pass:
  1. In the Meshy 3/4 view the hammer arm merges into the body; the gap of open air is lost. Rebuild the gap by hand.
  2. The sack loses its straps and the back chains are gone; the side view is noisy. Expected at 4k tris; the stage 1 build should take shapes from the Codex views, not the Meshy mesh.

## 2. UI Codex mix v02 edge caps (UI): M1 and M2 both sit outside the metal order as drawn

Files checked: `wt-ui/reports/board/img/UI Designer - Codex UI mix card v02.png`, `... mix edging close-up v02.png`. Colours sampled from the close-up.

The rule: stone and cast iron, then dark bronze #6E5236; brass only where hands wear it (lever, quadrant, rails). The Master's own builds are bolted steel with stripes (L21). No copper anywhere.

| Option | Cap colours (sampled) | Check |
|---|---|---|
| M1 Brass caps | #A08C69 mid, #604D30 dark, #C7B89E light | Brass on every corner of every panel. That is brass where no hand wears it. The dark tone is already close to dark bronze. |
| M2 Copper caps (UI's pick; the pieces the director liked) | #925835, #996D52, #634832 | Copper is not in the metal order. It also sits beside the raider body and wear colours (#7A3A2E, #8A4A3A), so a frame can read as raider material. The copper cap under the gauge sits right against the danger red #E8553C and muddies the redline. |

**Art's suggestion (for UI and the director, not a ruling):** keep the cap shapes and places the director liked (M2's), but colour them as dark bronze: base #6E5236, one wear tone #8E7352, dark #604D30. Put a brass rub (light #C7B89E) only on the one cap a hand would touch: the selected hotbar slot and the close button. That keeps the brass-like look and sits inside the metal order. Move the gauge's bottom cap off the redline end, or make it plain iron.

If the director wants M2 as it is, it needs to go in the WB as a UI-only exception ("the HUD frames are not world metal"), so the world does not pick up copper from it.
