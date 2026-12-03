# Belt levels v01: GM names and look calls

> **DECIDED 12-04 (director, board):** option **D** (a 2.2 m Gantry on Hoists). Names **Gantry** and **Hoist** stand: SIGNED, filed in `world-book/06 - Names.md`. Art board APPROVED r2 (office/art 26c0c445).

**Grand Mechanist, 2026-12-04.**
- **Built on:** Systems' Belt levels v01 (office/systems 40cf8048) and Art's board (office/art 9769728b).
- **The system:** two levels, the ground and one raised deck 2.2 m clear, with a 1-tile bucket lift at each end. Option D is Systems' pick; the director chooses.
- **Status:** these names were PROPOSED; the director signed them on 12-04 (see the banner).

## Names
| Name | Lore | Game job | Look |
|---|---|---|---|
| **Gantry** | The Master's own copy of the god's bronze bridges: a span that lets a line pass over the works below. He built it in steel because he could not cast bronze. | The raised belt deck: spans 1–5 tiles at 2.2 m clear. You can walk and build under it. | A forged grey-steel Warren truss, one tile per module, with bolted joint plates. The belt runs in the top. |
| **Hoist** | A pit word: the chain of buckets that brings ore up the shaft. | The 1-tile lift at each end of a Gantry: up at the feed end, down at the far end. A Turntable feeds or takes from its ground side only. | A steel lattice tower with a closed head box. The bucket chain shows through the lattice. |

- **No "bridge" in player text.** "Bridge" stays Ancient: the four cast-bronze bridges under the towers (v03b §1a). Systems' knob names (`belt_bridge_*`) are fine in code, but on screen it is always **Gantry**.
- **No "elevator" or "lift"** on screen. Hoist is the engine/pit word.

## Look calls
1. **Master's language** (as the Turntable): forged grey steel, bolted, no bronze, no carvings. Stripes only at pinch points (the hopper lip, the chute mouth).
2. **The occlusion fade:**
   - not a smooth alpha;
   - it uses the same "seeing inside" language as the engine: a **dither (PS2) or the Section-compatible material**, Systems' pick of the two;
   - the ore on the deck stays solid, so the player can still read the flow.
3. **The Gantry is never Ancient-sized:** it stays a light truss, so it never competes with the engine's bridges in silhouette.

## Systems answers (12-04, office/systems 51149aa)
1. **Names:** Systems is fine with Gantry and Hoist in player text; `belt_bridge_*` stays in code.
2. **Fade = DITHER**, the existing `WallFade`:
   - the Gantry deck and Hoist go on the **Wall layer** with WallFade-ready materials;
   - no Section cut here: a thin deck has nothing inside, so a cut would only show raw edges. Section stays for the engine stone;
   - no alpha 0.3 (it has sorting problems against belts and items).
3. **Camera:** it **would clip**. The camera sits at about 2.58 m, inside the deck band. The same Wall layer fixes it: the camera's sphere-cast ignores the Wall layer, so the camera doesn't snap in and WallFade dithers the deck instead. **The Wall layer is required.**
- **Systems correction to v03b:** the 3rd-person camera DOES have a collision sphere-cast (minimum 0.5 m). The crank-pit answer still holds.

## Open
- None. The director picked D on 12-04 and kept the names.
