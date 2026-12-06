# Weapon crafting v01 (Lead)
Mon 7 Dec 2026. **PROPOSAL for the director. No department works from this yet.**

Data: `reports/explore/research/Create mod crafting mechanics.md` (Create 6.0.8, read from the mod's own files).

**Already decided (director, 7 Dec):**
- The weapon is the hardest thing of its tier. The exact cost is for a play test.
- About ten materials go into one dedicated machine. No hand can craft it. Building that line is the puzzle.
- Attachments are fitted by hand at a bench (to be play-tested).
- The factory makes a large volume of expendables.
- No random failure. Keep "one material goes through many processes to become something valuable" as a design tool, and explore other mechanisms like it.

Everything below is my proposal. All numbers are examples, not values.

---

## 1. What Create teaches

| Create mechanic | How it works | What players feel |
|---|---|---|
| **Pattern grid** (mechanical crafter) | A wall of one-slot machines. Each slot holds one item in a fixed place. Up to 9 x 9; the largest real recipe is 5 x 5 with 21 slots. When every slot is full, the items slide together and become the product | Good: a wrong pattern costs nothing, the items are thrown back. The sliding together with rising clicks is a clear payoff. Bad: setting up the directions is fiddly |
| **Many passes** (sequenced assembly) | One blank goes under a row of stations. The real example is 3 steps repeated 5 times, 15 steps. Progress is stored on the item, so a half-made one can be carried and finished later | Good: watching the line is the most shared build in the mod. Bad: the 20% random failure, which we drop |
| How they are used | The grid is for the big one-time build. The passes are for the part you need many of | - |
| Two ways to build the passes | A **loop** (one set of stations, the item goes round 5 times: cheap and slow) or a **straight line** (15 stations: fast and costly) | A real choice between space, cost and speed |

That last row is the most useful thing in the research. It is the Factorio feeling (too slow, so build more) inside a single recipe.

---

## 2. Our four tools

### Tool 1. The Armoury is a pattern grid
- The Armoury is a large machine with a visible grid of slots, one per part: barrel here, body there.
- Each slot has its own feed. Ten parts means ten lines arriving at one building from all over the yard. That is your puzzle.
- When every slot is full, the parts slide together and the weapon comes out.
- A wrong part is refused at the slot. Nothing is lost.
- It suits the new build camera: from straight above you read the grid like a drawing of the weapon.
- Different weapons use different patterns in the same Armoury.

**One point needs your call.** In Create, players fill the grid by hand for the first one. Your rule is "no hand can craft it". My reading: the **parts** can only be made by machines, but you may carry them to the Armoury and place them yourself for the first weapon. After that you want the feeds. Question 1.

### Tool 2. Many passes, with no chance
- A part starts as a blank and goes through stations: forge, bore, grind, fit.
- The item shows its progress as a bar, and it can be carried half-made.
- Loop or straight line is your choice, as in Create.
- **In place of the random failure: the number of passes sets the grade.** For example 3 passes make a grade 1 barrel, 6 a grade 2, 9 a grade 3. Higher grade means more damage or range.
- So nothing is ever lost to luck. You decide how deep to go, and a better weapon is a longer line.
- It also gives weapon progress inside one tier without new art for every step.

### Tool 3. Quench in the cold (ours alone)
- Some parts must be heated at a Tap-fed forge and then cooled fast.
- The cooling is the world itself: the hot part rides a belt out over ground that is not thawed and comes back hardened.
- So the weapon line has to leave your warm ground and come back. It uses the one thing no other factory game has, and it puts a piece of your factory where the enemy can reach it.
- The risk: as your warm ground grows, the cold moves away from the forge. That may be a good pressure or an annoying one. It needs a test.

### Tool 4. Run it in at the Engine
- Only for weapons the Engine drives (the ones you rev to reload).
- A new one is mounted at the Engine once and revved through its bands. A good run-in gives it a small lasting bonus.
- Once per weapon, never repeated. A short ceremony for the thing you worked hardest for, and one more place where revving pays.

---

## 3. One weapon, start to finish (example only)

| Slot | Part | Made how |
|---|---|---|
| 1 | Barrel | Steel blank, many passes (Tool 2), then quenched (Tool 3) |
| 2 | Body | Cast steel, pressed |
| 3 | Feed | Fitter, from plates and springs |
| 4 | Spring set | Copper wire, many passes |
| 5 | Sight | Fitter |
| 6 | Heat core | Heat cell and copper, quenched |
| 7 | Drive unit | Machine-only part from tier 2 (already in the tree) |
| 8 | Control plate | From the copper chain |
| 9 | Grip | Fitter |
| 10 | Pins | Bulk small part |

Then: the Armoury joins them, you run it in at the Engine if it is Engine-driven, and you fit attachments by hand at the bench.

What it does to the factory: the weapon touches the iron line, the copper line, the steel line, the fuel chain and the cold edge of the yard. That is why it is the hardest thing of the tier.

---

## 4. The rest of the fight gear

| Thing | Uses | Note |
|---|---|---|
| **Expendables** (ammunition, grenades, blasting charges, capsules, heat cells) | Plain recipes, mass-produced | No grid and no passes. They must be simple, because the volume is the challenge. From the fight loop page: a carried load is about 30 seconds of fire, and an expedition burns several |
| **Attachments** | Fitter, then the hand bench | Three slots to start |
| **Heated suit** | The Armoury, a suit pattern | Slots filled by hand |
| **Vehicles** | A bigger grid (a Works) | The dearest thing of their tier |
| **Capsules** | Plain recipes, then loaded into the Engine | The limit is your stock (decided) |

---

## 5. What can go wrong
- **Art cost.** Every part is a model and an icon. Start with one weapon, ten parts, three grades, three attachments.
- **Too many tools at once.** I would bring them in one per tier: the grid with the first Armoury weapon, passes and grades next, the quench after that.
- **Hand loading turning into a chore.** Fine for the first weapon, wrong for the tenth. The feeds must be the natural next step.
- **Grades making old lines worthless.** A longer line should extend the old one, not replace it.

---

## 6. What I need from you
1. The Armoury as a pattern grid, with the first weapon loaded by hand from machine-made parts: yes, or must even the loading be by machine?
2. Grades by number of passes, in place of the random failure: yes?
3. Quench in the cold: worth a test?
4. Run-in at the Engine, once per Engine-driven weapon: yes, or too much?
