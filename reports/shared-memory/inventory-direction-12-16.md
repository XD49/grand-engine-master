---
name: inventory-direction-12-16
description: 12-16 director's inventory direction: full Minecraft/Valheim-style inventory + hotbar for small things (generous, for planning a trip), equipment side; big things (logs, bulk resources) only by hauling/transport
metadata:
  type: project
---

Director, 16 Dec 2026 (pack + gear talk). He set aside the Lead's "armful for wood + tiny pack" split.

His direction:
- A FULL inventory like Minecraft / Valheim: one system that holds everything small, easy to understand. A shortcut bar at the bottom (he said 10). Putting sticks on the bar = one stick in the hand, the rest on the back; throw it on the fire and the next one comes to the hand.
- The inventory is NOT too limited: travel and cold are hard already, so small things should be easy. It must have room to PLAN and PREPARE for a journey (many kinds of small things: mushrooms, sticks, crafting bits, utilities, "prepare for the worst").
- LOGS and big things are different: only by hauling, held one at a time, organised one by one (building + fire system). The hard part of the game, and where it differs from other games, is carrying the big/bulk things: logs, iron, coal, resources "that use a lot of power" -> hauling, transport, driving, trains later. That IS the gameplay.
- Equipment side: agrees with the Lead's list (back/bag, feet, face, body). A bigger backpack may come later.

**Why:** easy small things + hard big things puts the difficulty where the game is unique.

**How to apply:** do not propose tight slot counts or weight on small items. Today's code (branch survival/oneworld) has NO inventory: an "armful" budget of 30 points (twig 1, stick 3, light piece 6), pieces of 2 kg+ alone, over 2.5 m dragged, first 10 kg free then stamina per kg per metre; the armful gets replaced by the inventory for small pieces. Lead's proposal given, awaiting his answer: dividing rule = fits in one hand -> inventory, needs two arms -> hauled; inventory weightless, ~30 places (10 bar + 20); bulk (ore, coal, charcoal) is loose in the inventory only in small amounts, real amounts travel in a basket/crate that is itself a hauled object (arms, sledge, vehicle); caution: sticks in stacks must not replace logs as fuel (sticks burn fast, stack cap). Related: [[crafting-mechanic-12-16]], [[inventory-and-campfire]] (old 10-slot sack, superseded), [[modular-character-equipment]].

**AGREED 12-16:** the BASKET RULE: bulk resources (ore, coal, charcoal) travel in real amounts only in a container that is itself a hauled object (arms one at a time, sledge, later vehicle/train); a few loose lumps may sit in the inventory. Sticks: no stack cap or weight for now; director: "if the stick might pose a problem, we can add inventory weight later". So inventory starts weightless and generous; weight is the fallback fix, not a starting rule.

**12-23 DECIDED (director):** "For inventory i think let's go with similar to valheim right now first where stack limit + weight limit. Which people already consider that too small. And we solve that with our own vehicles and hauling." Pack = slots + stacks + a weight limit, small on purpose; sledge, vehicles and hauling are the answer. Coder 6 adds weight to the playground pack (PLAY-INV-1); Systems SYS-CARRY-1 gives weights, limit and trip numbers. See [[game-concept-12-23]].

**12-23 correction (director, minutes later):** "The pack then shouldnt be that small. I dont want player to feel frustrate." Keep stacks + weight limit, but generous: everyday items never feel tight; only bulk (logs, stone, metal, heavy base parts) hits the limit and needs sledge/vehicles. Do not design for "too small".

**12-23 (director):** "Valheim carry weight is 300.. we can have abit more too maybe like 500.. does[n't] need to be realistic." Carry limit about 500 on Valheim's weight scale.

**12-23 DECIDED (director): "Yes to 40".** Pack = 40 places (10 bar + 30 pack), replaces 10 + 20 from 12-16. Weight limit ~500 on top.

**12-23 DECIDED ("Yes agree with lead suggestion"):** over 500 = slow walk, no run / jump / dodge, no stamina regain; hard top 600; climbing still allowed over 500 at double stamina cost.

**12-23 DECIDED ("Yes to all ABC"):** worn clothes, two guns and tool weigh nothing; only metal and stone blocks are heavy on purpose; loot left in a wreck stays until he returns (saved).

**30 Dec: director wants an equipment slot + inventory mockup "like Path of Exile as mockup first", then discuss.** He sent a PoE2 inventory screenshot (equipment doll above, grid pack below). Lead made mockup 1 (layout only, our own cold look, panel on the right so the world stays in view): slots Weapon 1 (with mod sockets), Weapon 2, Head (lamp + battery bar), Face, Body (coat +3), Back, Belt (climbing gear), Feet, 2 Device, Heat (heater), Injector; pack grid below; bar of 10 at the bottom. State today: 10 bar + 20 pack places, stacks of 10, weightless, NO equipment slots (coat and lamp are worn at once on pick-up). Open questions put to him: one place per thing (as now) vs PoE's items of different sizes; which slots; worn by dragging vs at once; pack size from the Back slot. NOT decided, nothing built.

**30 Dec, director in the mockup discussion:** "Yes. I want looting to be the main pleasure.. only the equipment and cloth eat up space?" So: looting is meant as a MAIN pleasure (this overrules the Lead's 'fewer finds' reading), and his idea for the pack is PoE's own split: equipment and clothes take several squares by size, everything else (materials, parts, ammo, cells) stays one square and stacks. Still a discussion, not ordered. Lead agreed with the split and said what it demands (more gear drops with rolled bonuses, a bigger grid, compare on hover, a stash at home, no rotation).

**30 Dec, director:** agrees the shortcut bar is a different system from the equipment panel today; "i still think we shouldnt allow more than 2 slot weapon.. but alot of this should be test in the play"; asked for OPTIONS. Lead gave four (A two weapons + short quick bar; B keep the bar of 10, rule of max 2 weapons on it; C two weapons + hold-key wheel; D quick slots come from the belt) and picked B now as the cheap play test, A+D with the pack rebuild. Awaiting his pick.

**30 Dec, director's own idea (discussion):** two modes switched with Tab. BUILD mode = today's bar of 10, no rebuild, no gun may go on it. WEAPON mode = a new UI with shortcuts for grenade / injector / weapon switch (max 2 weapons). Lead likes it better than options A-D: axe, sticks, torch, building live in the bar mode ("work"), the fight keys are fixed; torch in hand = no gun, which gives the head lamp its reason. Lead's open points: default mode, a short draw time on the switch, a clear sign of the mode, the key (Tab may be taken). Not decided, nothing ordered.
