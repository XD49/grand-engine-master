---
name: texture-every-light-area-explains-itself
description: 12-16 director - no unexplained pale blurry bands or patches on metal; high-to-low bake stopped for the fire maker (old texture kept)
metadata:
  type: feedback
---
12-16 early, director on the fire maker: "I don't like the white blurry band around the waist. I don't know what it is... It doesn't explain what it is on the texture." He saw it on the body too. Also decided: **stop the high-to-low bake for the fire maker, keep the old (v16c procedural) texture.** The bake worked technically but was soft and showed nothing at game distance.
**Why:** a light area he cannot read as a cause (wear, frost, another metal) looks like a mistake.
**How to apply:** Lead checks every textured model for soft pale patches and reflection bands on round parts before it reaches him; bright metal only where a cause shows (worn edges, rub points); broad faces matte forge scale. The waist band was the ASH layer (pale soft streaks painted down from the firebox), proven by Art layer by layer (SHEEN-1, fe316b3f, board stoker_sheen_v16cs). The Lead's first reading (sky reflection) was WRONG: part averages hid it. Lesson: find the cause by switching layers off one at a time, not from averages. Fix v16cs: ash only on up-facing ledges, matte scale, crisp wear on edges; con: grille spokes lost their pale outline, body flatter. Baking may still suit close objects (pack, character) but he has not asked for that. Related: [[mesh-budget-rules]], [[washed-out-look]], [[ps2-art-style]].
