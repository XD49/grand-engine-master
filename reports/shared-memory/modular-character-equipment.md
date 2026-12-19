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
