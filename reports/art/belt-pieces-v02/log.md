# Belt pieces v02 — log

**Brief.** GM APPROVED v01 in round 1. v02 carries GM's four notes, which need no re-review:
1. The caption says "fits the Turntable" (SIGNED 12-04).
2. One short stripe at each roller end (the pinch point), and nowhere else.
3. A Turntable check: one Turntable beside the straight piece and one beside the raised run, each showing the tong reaching the slat top. If it can't reach +0.5 m, flag it to Systems and don't change the belt.
4. The corner's outer rail stays ankle-high all the way round.

Eevee only, flat-shaded. The grey-box Master is a PLACEHOLDER for scale.

## What changed from v01
- **Caption** now ends "fits the Turntable".
- **Stripes:** each roller end has one short stripe (0.14 m long × 0.15 m tall) on the outside of each rail, with its top flush with the slats. There are no other stripes on the belt.
- **Rails:** no change. They were already 0.09 m (ankle-high) on every piece in v01, including the corner's outer rail.
- **Turntables:**
  - Two 1×1 units (3 tongs, 2.5 s per turn, rim r 0.45, Systems' sizes) are placed using the v03 Turntable rig.
  - The ore on the belt is spaced half a grab interval apart. The unit beside the straight picks every odd ore and the unit beside the raised run picks every even ore.
  - Each unit swings its ore 180° and drops it into a bin.
- **Loop:** 7.5 s, which is 3 Turntable turns (v01 was 5.4 s).

## Turntable check (from `meta_v02.json`)
| | Value |
|---|---|
| Hub | 1.22 m |
| Peak (measured on every 3rd frame) | 1.325 m (limit 1.6) |
| Grab at straight slat top | 0.12 m: reached |
| Grab at raised-run slat top | 0.62 m: reached |
| Riding (rest) tong height | 0.93 m |
| Tong head | 0.24 m |

The tong reaches both heights without changing the belt, so no flag to Systems is needed.

## Files
- `belt_pieces_v02.py`: the scene, stills, orbit frames, meta and .blend. It was assembled from v01 plus the v03 Turntable class.
- `compose_v02.py`: builds the sheet and the loop.
- Stills: `still_{straight,corner,ramp,tt_straight,tt_raised}_v02.png` and `iso_v02.png`.
- Loop: `belt_orbit_v02.gif/.mp4`.
- Sheet: `belt_pieces_v02_sheet.png`.

The .blend, the frame folder and the render log stay out of git.

## Simplifications
- An ore that is picked rides the tong and drops into the bin over 0.2 s, then hides. The bins are static heaps.
