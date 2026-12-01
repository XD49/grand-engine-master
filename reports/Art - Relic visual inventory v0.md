# Art - Relic visual inventory v0 (Art Director, 2026-12-01)

What the current relic does visually: the starting point for the grey-box redesign. Sources: memories engine-camera-cutaway and relic-build-state, the rigging guide, and a read-only measurement of `Resources/Relic/RelicArm_S.fbx` (director's model; not edited).

## Layout and sizes (south arm, Blender coordinates, metres)

| Part | Where | Size / note |
|---|---|---|
| Engine square | −15.5..+15.5 on both axes | 31 × 31 tiles; four arms in a plus around an open centre |
| Arm block (one straight 4) | x −2.45..2.47, y −14.5..−4.1, z 0..7.1 | about 5 m wide, 10.4 m long, 7 m tall |
| Deck | x −14.1..14.1, y −14.5..−3.9, z 0..2.9 | Platform the whole width of the side |
| Crank | axis along y at z ≈ 3.8 | Runs the arm's full length |
| Flywheel | y ≈ −3.5 (inner end, faces the centre) | 4.5 m diameter, 6 spokes |
| Pistons / bores | vertical, tops at z ≈ 7.6 | 1.5 m bore; piston 1 sits at y ≈ −12.2 (outer end) |
| Stacks (4) | tops at z ≈ 12.1 | 0.85 m wide; flames reach z ≈ 14.4 |
| Pipes (headers) | x −12.4..12.4, z 0..4.9 | Sweep out to both corners; 92% of the arm's vertices |
| Mouths `Mouth_S_1..20` | x −12..−3 and 3..12, y −14.44, floor z 0 | One per tile column on the outer edge; belts feed any mouth |
| Lever box | south (1.5, 0, −15) in Unity; player stands at z −16.2 | Code-made boxes: gate (gear), throttle, lamp |

Note: the rigging guide says cylinder 1 is nearest the pit, but in the exported arm piston 1 is at the outer end. Code reads positions, so it works either way; flag only if the GM's firing-order lore depends on it.

## What the player sees

1. **Factory view** (orthographic, size 6.8–10): the plus reads as four long blocks with stacks, pipes filling the corners, a dark centre pit.
2. **Third person** (walking around): 60° FOV, 3.8 m behind. The deck is 2.9 m high, so the player walks below it at the edges; mouths are at ground level.
3. **Burn view** (F at a lever box): the camera glides over 1.1 s to the director's "Camera ref": low, 14 mm lens (104° horizontal), at the outer-left corner of the arm looking along its side. Copied to whichever side the player uses.
4. **X-ray section cut** (in the burn view): a real clip plane through the bore centres of the active arm. Cut faces glow orange; bore liners dark. Shows pistons, rods and crank moving.
5. **Fire:** each stack flames as its piston passes the top in firing order 1-3-4-2; size and colour from rev; tier 0–4 from the shift streak (orange to blue); all 16 stacks fire at the ship moment.
6. **Ship finale (designed, partly built):** light beam rises from the centre pit, explosion sized by gears pushed. Meltdown is the bad outcome.
7. **Lever box:** stands at the outer end of each arm, beside the bellhousing. Lamp shows open / running / idle.

## Known open visual problems

- The burn HUD covers the stack tops in the director's camera framing.
- Stray thin lines in the Deck and Pipes meshes.
- All steel is one flat grey (`#6B6E78`); textures exist but aren't applied.
- Per-side running isn't built; idle sides should look stalled.
- From the factory view the centre beam pit is dark and small next to the arms.

## Questions for the redesign (to settle with the GM)

- Must the centre pit and beam stay the focus? Today the arms dominate.
- Where should the lever box and the player stand so the burn camera, the x-ray cut and belts at the mouths don't fight each other?
- Does every side need 20 mouths, or fewer, larger, lore-meaningful mouths (e.g. intake vs exhaust)?
- Must the arms stay straight-4s with vertical pistons (director's correction), or is that open in the redesign?
