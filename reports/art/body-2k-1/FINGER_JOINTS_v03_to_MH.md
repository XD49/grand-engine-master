# BODY-2K-1: v03 finger joints → MakeHuman proportions (for Coder 5)

Art, 1 Jan 2027. Numbers come from `ArtSource/Characters/BaseMesh/v03_zones/Mannequin_v03_zoned.blend`, left hand, rest pose. Distances are in mm, measured from the head of the LeftHand bone (the wrist). The right hand is the mirror.

**Why these differ from Coder 5's numbers (52 / 108 / 155 / 197).** This blend gives 47 / 106 / 152 / 195. The gap is 2–5 mm, probably because the Unity FBX is a different copy of the rig. If the project file is the one that counts, the differences in the tables still hold: apply them to the project file's numbers.

**Which scale the MakeHuman hand uses.** The MakeHuman hand is scaled by **body height** (the same 1.783 m as v03). With that scale, the knuckle is too near the wrist and the tip too far out, which matches Coder 5's reading. My earlier HAND-FROM-MH note scaled the hand so that the knuckle matched v03. That is why it said "all joints 2–4.5 cm too far out". The height scale is the right one for a whole MakeHuman body.

Script: `tools/art/body_2k_1/finger_joints.py`. Its method: place the MakeHuman joints with the wrist on the v03 wrist, turn them so that wrist → index knuckle lies along v03's Hand → Index2, and scale by height.

## Option A: slide only (every bone keeps its rest rotation). Recommended.

Every bone keeps its direction; only the bone lengths change to MakeHuman's. Index1 and Thumb1 heads stay where they are. This is the "slide along its own line" case that Coder 5 calls safe.

| Joint (head of) | old dist from wrist | new dist from wrist | joint moves | bone length old → new |
|---|---|---|---|---|
| Index1 | 47.4 | 47.4 | 0 | (Index1 bone) 58.6 → 73.0 |
| Index2 (knuckle) | 105.7 | 120.0 | 14.4 out | (Index2) 47.0 → 29.3 |
| Index3 | 152.3 | 149.1 | 4.0 in | (Index3) 43.6 → 26.5 |
| Index4 | 195.2 | 175.2 | 20.0 in | (Index4) 43.6 → 29.8 |
| Index4 tail (tip) | 238.5 | 204.7 | 33.8 in | |
| Thumb1 | 35.1 | 35.1 | 0 | (Thumb1 bone) 28.1 → 24.6 |
| Thumb2 | 63.2 | 59.7 | 3.5 in | (Thumb2) 46.3 → 35.1 |
| Thumb3 | 108.4 | 93.8 | 14.6 in | (Thumb3) 45.6 → 41.4 |
| Thumb4 | 153.9 | 135.1 | 18.8 in | (Thumb4) 45.6 → 31.2 |
| Thumb4 tail (tip) | 199.4 | 166.3 | 33.2 in | |

**Thumb directions change in option A: none.**

What option A does not fix: it keeps v03's thumb line. The real thumb base (CMC and MCP) sits about 28 mm to the side of v03's Thumb2, and about 50 mm off at Thumb3. The mesh can be built to hide part of that, but a real fist will not close as tightly as it did in the fitted test.

## Option B: full move to MakeHuman's joints (for information only; it breaks clips)

Each joint goes onto MakeHuman's joint. The "bone turns" column is how far the bone starting at that joint changes direction.

| Joint | old dist | new dist | joint moves | bone turns |
|---|---|---|---|---|
| Index1 | 47.4 | 47.4 | 0 | 0.8° |
| Index2 | 105.7 | 120.1 | 14.4 | 7.3° |
| Index3 | 152.3 | 148.5 | 4.0 | 34.8° |
| Index4 | 195.2 | 173.0 | 30.2 | 42.0° |
| Index4 tail | 238.5 | 199.9 | 59.2 | |
| Thumb1 | 35.1 | 35.1 | 0 | 64.0° |
| Thumb2 | 63.2 | 50.9 | 28.1 | 32.8° |
| Thumb3 | 108.4 | 78.8 | 49.6 | 31.7° |
| Thumb4 | 153.9 | 119.8 | 72.4 | 52.1° |
| Thumb4 tail | 199.4 | 148.8 | 108.3 | |

In option B, the Index3/4 turns come mostly from MakeHuman's relaxed finger curl in its rest shape. The thumb turns are real placement differences. Option B re-aims the thumb bones, so every clip's thumb would look wrong. That is Coder 5's warning, and these numbers confirm it.

## Suggestion

Use option A on the test copy. Sliding Index2 out 14 mm and pulling Index3, Index4 and the tip in is the bulk of the gain: the fingers become 30–34 mm shorter, and the knuckle lands on the real knuckle. Shortening the thumb the same way is safe. The thumb's sideways position stays a known compromise.
