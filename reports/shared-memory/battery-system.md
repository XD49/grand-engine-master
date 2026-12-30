---
name: battery-system
description: 29 Dec director's idea - power cells as a common system that replaces durability; everything powered eats battery, enemies drop them, better ones later, crafted later
metadata:
  type: project
---

29 Dec 2026 evening, director (idea, he likes it, asked the Lead's view): "Can the power cell be a system? I think I like the idea, and I think it can be a more common one where actually everything might need some kind of battery, and the enemy drop battery and we have better battery, and later maybe we can craft our own battery. So the idea is that there is no durability, but there is the battery usage that we have to balance, and we have to keep battery for ourselves when we plan to go on journey."

**Why:** carried batteries = how prepared he is for a trip, the same thought as [[magazines-in-the-pack]]; one resource to plan instead of many wear bars.

**Lead's proposal put to him (his answer goes below):** yes. Power cell moves from the rare list to the common one (every machine runs on one; small machine drops one about 1 in 5); rare list = chip + lens. ONE cell shape fits every device, so no sorting. Devices drain only while on. First devices: head lamp, heater slot ([[heater-is-a-slot-heat-carriers]] already names a heat cell); later map, binoculars, turrets, tools. Guns stay on ammo. Better cells = same shape, more charge, from higher enemy tiers. Later: craft cells, then recharge at base (first automation use of power). No durability on anything. Lead's caution: it becomes a chore if too many things drain at once; keep few devices and one bar each. Lamp recipe becomes 1 lens + 2 wire + 2 cloth and runs on a cell; first box = 1 lens + 2 cells.

**How to apply:** nothing changed in the orders until he answers; LOOT-1 at the office still lists the power cell as rare.

**29 Dec DECIDED:** "Approve 1/2/3 agree with charger".
1. Battery system built as the Lead proposed, drop chance nearer 1 in 15 per small machine (a raid is 84 machines, so about 5-6 cells a raid; stand-in to tune).
2. NO DURABILITY on anything, axe and clothes included. Only power runs out.
3. The charger gives the sure rare part (chip or lens) until the "big one" exists.
So: power_cell is a COMMON part; rare list = chip + lens; one cell shape for every device; drain only while on; guns stay on ammo; better cells = same shape, more charge, from stronger enemies; later crafted, then recharged at base. Head lamp recipe = 1 lens + 2 wire + 2 cloth, runs on a cell. First box = 1 lens + 2 power cells. Lead's caution stands: few devices, one bar each, nothing drains while off.
Ordered: office (rows, chances, charger row, durability check), Coder 5 (shared cell part), Coder 4 (first box contents). Heater on cells waits for the heater slot build ([[heater-is-a-slot-heat-carriers]]).

**29 Dec, Lead's stand-in rulings (NOT his words, he judges in play):** a cell goes into a device only when the device is empty and never comes out; so no part-used cells in the pack, one charge saved per device. Office's alternative if he wants to move cells between devices: a part-used cell keeps its charge and lies in its own slot. Office fact: nothing he carries wears out today; the old "Worn" counter (Inventory.cs, bar in LoopInventory.cs) is dead code, to go with the inventory rework.

**30 Dec DECIDED (director):** "The head lamp battery can be shown like a durability bar on the inventory or equipment". So a device's battery charge is a small bar on its slot (inventory / equipment), the familiar durability-bar look; Lead's reading: the same bar for every battery device, no extra HUD gauge. Ordered at Coder 6 (Hud).
Confirmed by the director 30 Dec ("Yes correct"): the same bar on every battery device and on a loose power cell in the pack.
