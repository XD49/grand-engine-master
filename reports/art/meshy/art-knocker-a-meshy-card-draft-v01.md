# Board card draft: Meshy for raider models? (Knocker A test)

**Title:** Meshy test on the Knocker A: use it to make the first raider models?

**Question:** Do we let Meshy make the first 3D shape of each raider and clean it up in Blender, keep building every raider by hand in Blender, or mix the two?

**Summary:** Meshy turned the Knocker A front view into a 4,054-triangle model in about 3 minutes for 15 credits. Our hand-built Blender s1 is 4,192 triangles. Meshy's shape is closer to the concept (round hood, sack, junk, chains, claw) and the hammer arm reads. But it is not game-ready: one fused mesh with 56 small floaters, the hammer arm isn't split for the swing, and the weak open-frame back is missing. Picture: `art-knocker-a-meshy-vs-s1-v01.png` (top s1, bottom Meshy, same cameras, the Master 1.8 m beside it).

**Details:**
- Input: one clean crop of the refined sheet (front view). Only the picture goes to Meshy, no text, no names.
- Jobs: 2 run (front view, 3/4 view), 30 credits; balance was 2,548. The 3/4 job gave wrong colours (grey-blue sack and shaft). A 3-view job was refused by Meshy's content filter by mistake (not charged). 3 jobs kept in reserve, unused.
- Blender pass: scaled to 5.0 m, origin at the feet, recoloured to our palette, the slit #FF3B2E the only light. Eevee + ray tracing, never Cycles.
- Triangles: Meshy 4,054 / s1 4,192. Height: Meshy 5.0 m (as asked) / s1 5.3 m.
- Clean: after welding the UV seams, Meshy has 73 pieces, 56 of them tiny floaters (chain links, rods) and 56 open edges. s1 has named parts and no holes.
- Hammer arm: reads on Meshy (shaft plus spiked block on the ground), but it sits close to the body like the sheet. The v02 "move the arm out" fix would have to be redone.
- Back: Meshy guessed it from the front picture, so it is a closed body under the sack, not the open frame that shows the weak side. That is a gameplay read, so it has to be modelled in Blender.
- Colour: Meshy's painted texture gives a patchy, dark lower body. It needs our usual repaint and PS2 pass.
- Outside service: art crops leave the studio. Meshy keeps the task files for 3 days.

**Options:**
1. **Adopt Meshy as step 1 for raiders.** Meshy makes the first shape from the refined sheet for every raider. Art then cleans it in Blender: weld, delete floaters, split the parts to rig, model the weak side, repaint. ~15-30 credits per raider.
2. **Blender only.** Keep building every raider by script. Clean, split, rig-ready parts every time; slower, and blockier than the concept.
3. **Meshy for some.** Use Meshy for the busy, junk-covered raiders (Knocker, Seizer), where its shape saves the most time. Keep the simple ones (Siphon, Glowplug) and every gameplay part (the weak side, the swinging arm) in Blender.

**Recommendation (Art 3D):** Option 3, Meshy for some. Meshy wins on shape for the busy raiders. Blender stays the place where the parts that matter for play are built and checked.
