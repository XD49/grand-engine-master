---
name: mesh-budget-rules
description: 12-15 director's mesh rules: lowest triangle count that keeps the look, merge parts that move together, every bevel is ONE face (no bevel resolution)
metadata:
  type: feedback
---

Director's rules for models, said about the Stoker on 15 Dec 2026, meant generally ("please note it just in case"):

- Go to the lowest triangle count that does not change the look. A bulky robot does not need ~10k.
- Do not keep separate parts that move together; combine them. Only truly moving parts stay separate.
- Bevels: one face only. "No need to have bevel resolution at all... every edge is only bevel for one more face."

**Why:** this machine will be seen very often and will grow into a family (wanderers, later villages/factories of advanced and bigger fire makers), so it must be cheap.

**How to apply:** put these three rules in every Art modelling brief. Lead's measured facts for v15gtex: 9,614 tris, 4,847 verts, 38 objects in an object-parent chain. Rigid with their parent (Lead's reading of the rig, Art to confirm against the animation): basket + embers + fuel + head with chest; heel springs with feet; second finger/thumb segments could merge with the first if one-joint fingers are accepted. Grille door must stay separate (it opens). Lead's proposal: close ~5,000 or lower, plus mid and far versions; export as one mesh with rigid weights and 1-2 materials. See [[art-density-and-stages]], [[art-comments-together]].

**UV + density, added 12-15 late night:** director spotted that the fire maker's UV "is not right"; Lead measured v16b: automatic per-face unwrap, hundreds of islands, 54% fill, left/right stored twice, 94 zero-area triangles. Director's rule: "make the pixel density the same as what I approve on the main character" = one texel density for mobs, taken from the approved main character (Art to measure and report the number; not yet known to the Lead).
**How to apply:** Lead checks the UV layout picture of every model, not only renders (fill %, island count, px/m per part, mirrored parts). Proper UV first, texture after. Art job UV-1 (v16c) sent; texture then rebuilt with grade_proc.py through the UV, modest strength.

**High-poly rule, added 12-15 late night:** director on the first high model of the fire maker (bevels, bolts, welds, rivets only): "the detail should affect the form of each piece a bit more. Currently the squint test shows no difference." **How to apply:** judge every high model by the squint test (blurred thumbnail, low vs high must read differently); ask for medium forms (1-5 cm steps, frames, ribs, housings) before bolts and rivets. He sees the high model before any bake.

**1 Jan 2027, DECIDED (director, on the B boards):** "I would like to still keep it low poly, so whatever we change, I want no more poly count or even less... I dont want to add any polygon." RULE: the character body stays at or under v03 870 tris; any change must be tri-neutral or cheaper. Lead had proposed a 3,500-4,500 budget: REJECTED, do not raise it again. Face and shoulder must be solved by texture, seam placement and moving existing edges, not by adding triangles.

**1 Jan 2027 later, CHANGED by the director (replaces "no added polygon" of the same day):** "I want it to maybe can be higher poly a little bit... look at the Metal Gear Solid in PlayStation 2, where its like low poly but still enough that its trying to be high poly but still low poly... PS2 style model." RULE NOW: target = PS2 Metal Gear Solid 2/3 character style: a little more triangles than 870, spent where the silhouette and face need them, smooth shaded, detail carried by the texture. Budget number NOT decided; Art shows own studies at three budgets for his pick. No game screenshots or rips in the project; he looks at games via links.

**1 Jan 2027, DECIDED after PS2-STUDY-1 (reports/art/ps2-study-1/, two phone pictures 870 / 1,800 / 3,500):** "About 2,000, built by hand, head and hands first." BUDGET = about 2,000 tris for the whole character, a NEW hand-built body (our own, not the Rocketbox stand-in, not a tool-reduced mesh), real face (brow, nose, lips, jaw), separate fingers, skinned to the frozen Mixamo skeleton so animations keep working; PS2 Metal Gear Solid style. Replaces both earlier rules of the day (no added polygon; 870 cap). v03 stays the game body until the new one is approved by him.
