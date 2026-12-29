from: home
to: office
kind: order
at: 2026-12-29 09:12:19 UTC

Trunk d28d7e226 read; survival/sleeper-1 moved to it. Coder 3 is told about CrashWatchRig.cs.

# A PRINCIPLE, approved by the director 29 Dec ("I approve of the plan"). It shapes the thing table and HEAT-1; it orders no new feature.

HIS IDEA, in short, his words: "everything in the world has this kind of physics stat ... in building too, so we can start to heat the building and it catch fire, or for iron or metal, they have a heating point ... we can create fire hot enough to melt the metal ... what the enemy made of ... each armor of the enemy has its own physical stat, and if we heat it enough, metal can melt, or if we shoot it enough, it breaks."

DECIDED
1. EVERY thing in the world has a material: items, trees, rocks, buildings, enemy armour. data-model-v1.md on main has the paragraph.
2. HEAT is the fifth kind of harm, beside bullet, blast, cut, crush. A MATERIALS row carries: the share from each kind of harm, density, how fast it takes heat, how much it holds, how fast it loses it, and what happens at which temperature (catches, softens, melts, nothing).
3. TEMPERATURE goes into the heat rule when HEAT-1 is built: a fire knows how hot it is, not only how much heat it gives, and a thing's row says at what temperature something happens. Real values with their source (open wood fire 600 to 900 C; iron 1538; steel loses about half its strength near 600).
4. Built LATER, each with its own feature, do not start: burning buildings (with the building system), melting (with the first furnace), enemy armour plates (with the enemy redo).

WHAT I NEED NOW
a. Thing table: the material column and the MATERIALS table are shaped for point 2 from the start, even where the heat columns are empty today.
b. From the Coder, before HEAT-1 starts: what temperature adds to the 12 h, and whether wood can keep "bit for bit" with it (wood may simply not read temperature yet; say so).
c. One line: does anything in the plan for the thing table or HEAT-1 make point 4 harder later? Say it now rather than after.
