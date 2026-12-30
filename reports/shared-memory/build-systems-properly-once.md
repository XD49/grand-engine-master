---
name: build-systems-properly-once
description: 29 Dec director: every system is built properly the first time, as shared functions that things opt into by data, so nothing is redone later; discuss the types first
metadata:
  type: feedback
---

29 Dec 2026, director's words: "every system.. when we make it please make it properly. so we dont have to redo like this again." He asked whether systems are coded as functions that each item chooses to use or not, instead of coding every piece separately.

**Why:** the Lead found 117 places on the trunk where game code names one specific item (inventory stack sizes, tool bar), so every new item costs code edits. He does not want a second rework.

**How to apply:** before a system is built, agree its data model with him (what types/parts exist, what columns). Things opt into shared functions by rows in the sheet, never by name in code. His own list to discuss: items, consumables, equipment (slots/modifiers), weapons (slots/modifiers), buildings, processors/bench. Lead's position (mine, not yet approved): these are parts one thing can have, not separate types; one stat list and one modifier system shared by all. See [[one-balance-spreadsheet]], [[systemic-game]], [[loot-modifiers-on-finds]], [[weapon-slots-direction]], [[plan-needs-approval]].

**DECIDED 29 Dec (director's answers):**
1. AGREED: one thing, many parts (not six types). Parts can be added later.
2. Modifiers: rolled on finds AND changeable later (at a bench). Modifiers get their own discussion. His frame: every equipment has BASE STATS (his examples: attack power, critical rate, elemental damage) and a modifier is only an addition or multiplication on a base stat. Lead to propose the stat list.
3. Buildings are PLAIN for now (no tiers, no modifiers). Factorio-style MODULES that make a processor faster may come later (= the slot system on a building).
He also ordered an audit of the whole code for spots still coded piece by piece that should be systems.

**29 Dec, later (director):**
- NO "Worn" rarity: Normal is the lowest, "or else we will have too many". Ladder = Normal / Rare / Special / Unique.
- Damage types, his list to consider: bullet, explosion (RPG), spread (shotgun?), slash (axe). Lead's answer (awaiting his word): shotgun = bullets, several at once, not its own kind; kinds = bullet, blast, cut, crush (pick/hammer); my earlier heat/shock kinds dropped for now.
- His idea: the axe fells a tree through the HEALTH system, so rock and ore later use the same system and each tool is very effective against certain resources. Lead agrees: every target row says how much it takes from each damage kind; tree health comes from its thickness (keeps the physical rule). Not ordered.

**RULE, 29 Dec, director's words: "When we build new system. We build it for the whole game. Not just random one off code we cant scale."** Standing rule for every order: a new system is built for the whole game (a shared function + rows things opt into), never as one-off code for one thing. Every coder order for a new mechanic says which table/part it uses; a one-off needs the Lead's stated reason (unique feel code).
**APPROVED 29 Dec:** the conversion order 0-8 in reports/lead/system-audit-20261229.md, steps 0-2 to start now (0 table reader beside the sheet, 1 thing table, 2 recipe table). Each step through the office gate with before/after proof; once an area has its table nothing new is added the old way. Step 7 needs his pick of the real building system first.

**DECIDED 29 Dec ~15:00 (director):**
- Damage kinds = bullet, blast, cut, crush: YES. (Shotgun = bullets, several at once.)
- Critical hits by AIM (weak-point multiplier, no dice): YES. NOISE as a weapon stat: YES.
- Modifier lines per rarity, Path of Exile way: Normal = NONE; Rare = 1 or 2; Special = 3 to 6; Unique = fixed (my earlier "Normal carries one" is overruled).

**DECIDED 29 Dec ~16:00 (director), closing data-model-v1 (reports/lead/data-model-v1.md):**
- Body slots AGREED: body, back, feet, climbing gear, lamp, weapon 1, weapon 2, one quick use.
- NO DURABILITY for now, on anything ("we can add it later easily"); the axe's 120 goes. Later it is one column.
- Weapon + Tool = ONE part, Attack: AGREED.
- His idea for LATER (not ordered): a grenade shapes the land a bit, so weapons can "dig". Lead: the model allows it, ground kinds become MATERIALS rows that take a share from blast; cost is terrain/snow rebuild, save size and co-op sync, so later.

**29 Dec late, director: "I want office coder to have more real work. We have less token to spare here."** The whole rework (steps 0-3, then 4-6) moved to the OFFICE Coder as REWORK-1, with ownership of Items, Inventory, LoopInventory, ItemTable.asset, LoopCraft. Home = play fixes (Coders 5, 6) + 12 km world (Coders 4, 3); home coders stop when their queue is empty (home tokens short). Home hands over data lists only (recipes 4ef1a6531, things list from Coder 6). craft.slice is finished on the tables, not the old way.

**29 Dec, stick 2 kg in the pack vs 0.11 kg real wood: NOT DECIDED.** The director ASKED "the weight is bigger in the backpack because the size why it's bigger" (= is it because of size? why?). I misread it as his explanation and recorded a decision; he corrected me: "No. I asked a questions." Facts: pack weights are hand-set numbers in CarrySettings, the real pieces came later with the wood fire; nobody tied them together. A pack stick (2 kg) weighs almost as much as a split log (2.14 kg). Open until he decides.

**29 Dec, WHY the stick is 2 kg (office found it; my "old number nobody revisited" was WRONG):** chosen on purpose 23 Dec, reports/systems/sys-carry-1/SYS-CARRY-1.md line 7, director: "Valheim carry weight is 300. We can have a bit more too, maybe like 500. Doesn't need to be realistic." Pack weights are on Valheim's PLAY scale (stick 2, metal 20, limit 500); the fire burns the real piece (0.11 kg). Two scales by his own decision. Still his to say whether that stays; do not propose "one real weight" as if the pack number were a fault.

**29 Dec DECIDED (director), replaces the 23 Dec Valheim play scale for weights:** "yes one weight for things and for sticks, which are ingredients, we don't need to make it awkward to carry. I think we have to have sticks the same as crafting ingredients, so it shouldn't weigh the player. Only the hauling, which is like the ingredient we use a lot, maybe like log or rocks." -> ONE weight column per thing (the real one). Small crafting ingredients (stick, kindling and the like) do not burden him; the weight that matters in play is on hauled things (logs, rocks). Lead's reading, to confirm with numbers: real kg everywhere, pack limit re-set so ingredients never bite and hauling does. Ordered at the office for the thing table.

**29 Dec DECIDED (director), same talk:** "I think wood should be heavier because we increased the stick size. Can we check again what the volume would equal to in terms of mass, and we use that number. All the same to other rocks and kindling too." -> a thing's ONE weight = volume of what is drawn x density of its material (density per material in MATERIALS; weight computed, not typed). So sticks 1.6x is no longer look only. Coder 6 measures volumes/implied densities (page owed); office builds it into the thing table. Consequence told to him: the fire burns by mass, so a fatter stick burns longer.

**29 Dec DECIDED (director) on two duplicates:** (1) "Building system. The grid is the main system" -> Loop/Grid/GridBuild is THE building system; lean-to, post wall, Dig/Pieces, snow test wall fold into it or go. (2) Hauling, his words: "hauling by hand and later haul by hand from mine to the vehicles.. later we automate all and no hand. So hand hauling is needed. But it also need vehicle hauling too as a solution for hand hauling every pieces". -> the ladder is hands -> vehicle -> automation, each the answer to the chore before it; hand hauling stays as the base. Lead's reading: ONE hauling rule = a hauled thing (log, rock, ore) + a carrier (hands, sledge, vehicle, later belts/rail) as rows; sledge (Loop/LoopHaul) and trunk drag (Haul/TrunkRig) both become carriers on it, neither is deleted as a feature.

**29 Dec APPROVED (director): "Yes add the 3 steps"** after the second sweep (reports/lead/system-audit-20261229.md, "Second sweep"). REWORK ORDER NOW: thing table, one weight, wind shield, fire.away_wind, HEAT-1 (~15 h), HARM first piece (guns + core blast on one harm rule, today's numbers; whole step 20-25 h; trees and walls move later one at a time, each proven the same), SIGNALS first piece (fire + shot on one list, patrols read it as today; whole step 15-20 h), enemies, building on the grid, KEPT CHANGES + far-away (25-35 h; only its foundation early: an id for every placed thing + the one store, settled before building starts). Together 60-80 h more; each first piece starts OFF = today. Office returns to company work ~7 Jan, so part will come home or run later.

**29 Dec, director unlocked the office:** it finishes the whole rework plan even after 6 Jan; no new code to the office after that plan (see [[office-pc-work-account]]). So the "not before 7 Jan / bring home" split is void: enemies, building and kept changes stay at the office.

**29 Dec, office's redrawn closed plan (mail 094612):** 12 steps: thing table; one weight; wind shield + away wind; HEAT-1; harm first piece; signals first piece; harm rest (30-46 h); signals rest (20-30); enemies (20-35); ids + store (8-10, after ruling on Fable's page); building on the grid (40-70); kept changes rest (30-50). Total ~190-290 h building + 75-90 h proofs. End: mid Feb to mid Mar at half pace from 7 Jan (end Jan at full pace); redrawn after step 5. Limit = one Unity, not tokens. Lead ruled: wall harm moves into the building step; home takes the before/after light pictures; LEAD OWES: ask the director, while he plays, what he likes in grid build play, camp post wall, lean-to, digging pieces (his words to the office before the building step).

**29 Dec DECIDED (director) on the hand rock:** "Agree with smaller now, but later we can have big rocks too, and maybe we can have it already around because only small rock make it look unnatural." -> hand rock drawn about 14 x 9 x 12 cm = a real 2 kg stone, stays a pack item. Big rocks: wanted lying around NOW as scenery so the ground looks natural (mixed sizes), and LATER as a hauled thing. Lead's reading: scenery rocks first (home work, not on the office's closed list), hauled big rock = a later row on the hauling rule.

**29 Dec DECIDED (director) on stick burn time: "Let the fat stick burn longer"** -> the fire counts the 1.6x thickness for sticks and kindling (fire's stick 2 -> 3.2 cm: Coder 6 measured ~473 s flame vs 223 s, 2.6x the heat per stick; WEIGHTS-1 page). NOT the full drawn size (6.4 cm, no flame alone). Lead's mend so nothing breaks: a match must still light kindling (kindling 1 -> 1.6 cm vs match limit 1.5 cm, Fire/WoodFire.cs:118) -> limit raised just enough. Behind a switch so he can compare; he judges the night ([[feel-is-the-directors-to-judge]]).

**30 Dec DECIDED (director), for the office's building step:** "Remove the lean to and snow test wall. And talk to me about post wall and digging pieces again". -> lean-to and snow test wall GO (not moved to the grid). Post wall (Camp/PostWall.cs, his 17 Dec fence idea, off since 18 Dec) and digging pieces (Dig/Pieces.cs: free-snapping wall/floor/roof on posts) are OPEN: Lead presented facts + position (both go as systems; wind-blocking + burning + a roof piece carried onto the grid); awaiting his word. Office needs it ~1 Jan.
**30 Dec DECIDED (director), closes the building question:** "1. yes 2. Yes but we can design that later". -> post wall and digging pieces both GO as systems; wind blocking, catching fire and a roof piece are carried onto the grid. A cheap quick fence as its own grid piece: wanted, designed LATER (not in the office's building step). Mailed to the office.
