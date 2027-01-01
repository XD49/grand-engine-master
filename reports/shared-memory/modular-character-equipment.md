---
name: modular-character-equipment
description: 12-10 director wants swappable pack, tank, clothes and armour on a locked skeleton; think carefully before building
metadata:
  type: project
---

Director, 2026-12-10 evening: the player character must be modular. Pack is a visible upgrade showing what is carried; tank changeable; clothes/apparel and armour interchangeable and upgradable ("when playing survival the equipment needs to be interchangeable"). The skeleton/armature is to be confirmed and locked; mesh, character, inventory and apparel systems are expected to change. Body A2b is a mock-up only. Texture standard agreed (unofficial): 1024 for the character.

**Why:** survival progression is felt through gear you can see; he wants the foundation right before more character work.

**How to apply:** "think about this carefully before we continue" = no build yet; discuss slots/approach with him first (see [[plan-needs-approval]]). Do not spend hand-animation or body-fix effort on A2b's fused mesh. Animation work must target the locked skeleton, not a specific mesh. Related: [[character-motion-heavy-loaded]], [[inventory-and-campfire]], [[no-comic-gauges]].

**Update 2026-12-10 (later):** director's sketch, NOT confirmed: tank depletable; backpack expands inventory; tools/mask/coat that let us walk deeper into snow; full-body thermal base layer always on (never naked); boots, gloves; armour light/heavy affecting walk speed; wetness exists but must stay simple. His principle: the environment mechanics are the QUESTION, equipment is the ANSWER, so tune the environment and find the constraints that create upgrade needs first; tiers and counts come after. The one firm want now: the player can change and craft wearable items.

**12-20 DECIDED with the new base-mesh mannequin ([[animation-redo-mixamo]]):** "Cut those zones first. So when we have clothes, we can hide it." The body is cut into hideable zones from the start (head, torso, upper/fore arm, hand, hips, upper/lower leg, foot); a garment hides the zone it covers. One Mixamo skeleton, never changed, so clothes and armour bound to it get every animation for free. Ordered from Art as part of MANNEQUIN-2 (upload mesh stays one piece; split after rigging).

12-20: director on feet: the base body is barefoot and its foot size is right as it is. Shoes/boots are a garment over the Foot zone and should be BIG ("I just want to have big shoes when the character wears shoes"). Do not enlarge the bare foot.

**2 Jan 2027 (director, open question, NOT decided):** "Can we also have someone work on the base model? And is it possible for character customization before, similar to how Valheim people create the character before enter the world? I think we need to have what the player look like when not wearing anything, or maybe we have the first equipment as a uniform or something. Can we think of idea for this so we do not come out naked? But I don't know, maybe we can come out naked. What do you think?" Lead's position given: not naked; a thin torn rebel under-suit that is part of the body (no warmth, hands and feet bare), seen at start and after every death; a small Valheim-size creator (body type, skin, head/hair, marking for co-op), face visible at the start, mask later as a garment. Art job BASE-BODY-1 (concepts only) ordered at the art-director session.

**2 Jan 2027 DECIDED (director): "Under-suit is okay, show me the concepts"** = the unclothed state is the thin rebel under-suit, not naked. Concepts (BASE-BODY-1) still to be shown.
**Same day, director on the base body:** "Please look at the mesh on the shoulder abit too. Currently it loooks like hard edges. And texture the character the same way as tree. Realisitc texture low resolution" = smooth the shoulder (rest + arm raised), character textured from real photos at low res like TREE-LOOK-2 / the hull. Ordered at Art inside BASE-BODY-1.
**CORRECTED at once by him:** "The mesh.. doesnt need to be smooth. It just need to match the under suit" = do not smooth the shoulder; its edges must read as the under-suit (seams, panels, padded cap sit on the mesh edges). Lead had wrongly ordered smoothing.
**Same day, verdict on the first pass (01 + 03):** "Not nearly right yet. Can we talk reference first. Please show me directions in term of reference first. ? And also. The detail on the face and the shoulder doesnt look right yet" = for character look work, REFERENCE BOARDS come before any render; face and shoulder detail of the stand-in rejected. BASE-BODY-REF-1 ordered at Art (4 under-suit directions, PS2 body/face quality, cold on a body).
**1 Jan afternoon:** the director asked Art DIRECTLY to fix the sharp edges where legs meet the body and at the shoulders: Mannequin v04 (140768875; 870 -> 1084 tris, bevel at hip band + armholes, skeleton unchanged, 15 zones kept; files on disk ArtSource/Characters/BaseMesh/v04_zones/, picture reports/art/base-body-1/15_joints_v03_v04.jpg sent to him by Art). Not in Unity; a coder imports v04 only if he approves. His verdict not known to the Lead.
**VERDICT on v04 (director, 1 Jan):** "I like the old version of base model more." = v04 REJECTED, v03 stays the game body; no import. Lesson: bevelled joints lost what he liked in the faceted body; do not smooth it.

**1 Jan 2027, DECIDED on reference boards A1-A4 (director):**
- BASE (unclothed state) = A1 heated flying suit, a wired heated under-layer, with A2 knitted wool long johns as the last layer under it.
- GEARED LOOK = A4 + A3 combined: A4 is the STYLE of wearing makeshift items taken from enemies (wraps, scraps, layered); A3 inspires the EQUIPMENT found later, retro space suit; "I like the helmet design" (the flight helmet / mesh hood on board A3).
- Boards: reports/art/base-body-ref-1/A1..A4. Game-screenshot board B1 not shown to him and kept out of git; PS2 budget finding (hero 3,000-5,000 tris, face ~1,200, ours 870) told in text; triangle budget for the character is an open decision, own grey studies ordered.
- Helmet he likes on A3 = the PILOT HARD HELMET in the bottom-left photo (1950s X-1E pilot, hard shell with visor + oxygen mask, laced partial pressure suit), NOT the soft mesh hoods.

**1 Jan 2027, DECIDED (director, on the B boards):** "I would like to still keep it low poly, so whatever we change, I want no more poly count or even less... I dont want to add any polygon." RULE: the character body stays at or under v03 870 tris; any change must be tri-neutral or cheaper. Lead had proposed a 3,500-4,500 budget: REJECTED, do not raise it again. Face and shoulder must be solved by texture, seam placement and moving existing edges, not by adding triangles.

**1 Jan 2027 later, CHANGED by the director (replaces "no added polygon" of the same day):** "I want it to maybe can be higher poly a little bit... look at the Metal Gear Solid in PlayStation 2, where its like low poly but still enough that its trying to be high poly but still low poly... PS2 style model." RULE NOW: target = PS2 Metal Gear Solid 2/3 character style: a little more triangles than 870, spent where the silhouette and face need them, smooth shaded, detail carried by the texture. Budget number NOT decided; Art shows own studies at three budgets for his pick. No game screenshots or rips in the project; he looks at games via links.
