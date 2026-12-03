# Belt levels v01: GM names and look calls (PROPOSED)

**Grand Mechanist, 2026-12-04.**
- **Built on:** Systems' Belt levels v01 (office/systems 40cf8048) and Art's board (office/art 9769728b).
- **The system:** two levels, the ground and one raised deck 2.2 m clear, with a 1-tile bucket lift at each end. Option D is Systems' pick; the director chooses.
- **Status:** these names are PROPOSED, for the director.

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

## Open
- **Camera:** when the Master walks under a Gantry, does the 3rd-person camera (3.8 m back, aim 2.2 m) clip the deck? That's a Systems check.
- **The director's pick** among options A–D.
