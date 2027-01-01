---
name: art-base-body-state
description: "1 Jan 2027 Art seat state - MANNEQUIN-4 joints done (140768875), BASE-BODY-REF-1 reference boards in progress (A1 first)"
metadata:
  node_type: memory
  type: project
  originSessionId: d45c1f05-1232-43ea-8a6c-639a6e55ecb6
  modified: 2027-01-01T07:48:36.710Z
---

The Art seat session (local_860ddac3-c761-41b2-adf9-da21dcd38c18) reports to the Lead (local_02a763ff-6e6d-45ad-a30e-983ccab19d7e).

**1 Jan verdict: v04 REJECTED.** The director said "I like the old version of base model more." v03 stays the game body. v04 files are kept on disk with no more work on them, and there are no more joint fixes unless he asks.

**Done on 1 Jan 2027**
- The director asked directly: "adjust the model at the sharp edge at how the leg connect to body. And at the shoulder."
- Mannequin v04 answers it, commit 140768875. Tris went 870 -> 1084. The skeleton and the 15 zones are unchanged, and the seams hold. Shading is still flat.
- Script: tools/art/mannequin_v04/soften_joints_v04.py.
- The mesh is at ArtSource/Characters/BaseMesh/v04_zones/ (the fbx and blend stay on disk only).
- Picture: reports/art/base-body-1/15_joints_v03_v04.jpg.
- The picture went to the director and the report went to the Lead. A coder has to import v04 into Unity; the Art seat does not.

**Stopped by the Lead:** the under-suit texture takes (knit, quilt, cable) on the stand-in body. The quilt and cable bakes came out black and were never fixed.

**BASE-BODY-REF-1: all 7 boards were sent to the Lead on 1 Jan; waiting for the director's picks.**
- Boards: reports/art/base-body-ref-1/*.jpg. Scripts: 7a4a841e1.
- Art's picks: A1 with A4 wraps as found gear; B at 3,500-4,500 tris with a real head of about 1,000-1,200 tris (the head is 136 tris now; the hands already have 150 tris each with fingers); seams placed on clothing seams (raglan or yoke); cold shown as frost-bead and red-skin decals.

**Earlier brief: BASE-BODY-REF-1, reference boards for the director's phone**
- Format: 1920 wide, a big title, 4-6 large pictures, and one line on what we take from it. Free sources only. Open each board before sending it, and send each one to the Lead as soon as it is ready.
- Boards:
  - A1 heated flying suit (the Lead's lean)
  - A2 worker's wool long johns
  - A3 technical bodysuit
  - A4 post-cyberpunk salvage
  - B1 PS2-era low-poly bodies with photo faces, with tri counts
  - B2 how PS2 shoulders and collars were built
  - C cold on a body
- After the boards: one pick per group, plus what our body needs to reach B's level (a triangle budget and a real head).
- Tools:
  - tools/art/base_body_1/ref_commons.py (Commons search/get, writes credits.txt)
  - ref_contact.py (contact sheet)
  - bb1_meshlook.py (grey close-ups)
- Sources go to D:/Game Dev/art-out/base-body-ref-1/src/<board>/. A1 has 6 public-domain photos in src/a1b. The best are Lusic 1943 01 (long johns + blue heated suit) and 02 (suit worn). It still lacks a close-up of the wiring or plug.
- Commons has little on heated suits. Museum pages are the next lead: the 303rdbg.com F-1/F-2/F-3 gallery, NMUSAF, NASM, and Science Museum Group.

Related: [[ps2-art-style]], [[cards-need-visuals]], [[look-before-sending-stills]].
