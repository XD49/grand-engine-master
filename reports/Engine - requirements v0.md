# Engine: requirements v0 (the Grand Engine redesign)

Grand Mechanist, 2026-12-01. **Purpose:** everything the game needs from the relic, gathered in one place, so the Grand Mechanist (engine truth and lore) and the Art Director (shape and grey box) can design 2 to 4 new options.

**Sources:**
- The code in `GrandEngine/Assets/_Game/Scripts/`.
- Memories: engine-draft-1, engine-camera-cutaway, relic-build-state, hand-crank-progression, core-loop-direction.
- Reports: `Coder - state of the build`, `Relic engine - rigging guide`, `Plan - relic swap-in`, `Plan - ignition sequence…`, `Mechanist - Relic accuracy note`, `Mechanist - Research v1`.

**Tags:**
- **[G]** game function: the code or the loop needs it.
- **[L]** lore.
- **[A]** look.

**Status:**
- **Built:** in the game today.
- **Approved:** the director said yes, not built yet.
- **Planned:** in a plan, not yet approved.
- **Open:** a question.

**Hard limits for the grey box** are marked ⚠. Changing one means a code change, so flag it.

---

## 1. Footprint and placement
- ⚠ **[G] Built.** The square is **31 × 31 m**, centred on the origin (−15.5..+15.5), with ground at 0. Tiles are 1 m. The ring of tiles touching the engine is ±16.
- ⚠ **[G] Built.** There are **four sides**: N (+Z), E (+X), S (−Z), W (−X).
  - Opening order in code: **S, N, E, W**. The tier doc says S, E, W, N. **Open:** which is right?
- **[G] Approved.** The four sides are **identical**, so the same view and controls work from any side. The relic is **always there; the player learns it, never builds it.**
- ⚠ **[G] Built.** **Collision** is one box, 31 × 3 × 31 m. The player and enemies walk around it, not on it.
  - Known bug: the bot gets stuck at it 3 times in 20 min.
  - The redesign can propose a walkable deck, but that's a code change.
- **[G] Built.** **Reach:** the player can use the engine from up to 1.6 m outside the edge.
  - Player capsule: 1.8 m tall, radius 0.35. Steps up to 0.35 m.
- **[A] Built.** Arm size today (south arm):
  - Block ~5 × 10.4 × 7 m, deck 2.9 m high.
  - Crank axis ~3.8 m up, flywheel 4.5 m (at the inner end), bore 1.5 m.
  - Stack tops at 12.1 m; flames reach 14.4 m.
  - Pipes fill the corners.
- **[A] Planned.** The corners are free for exhaust towers.

## 2. Mouths (factory input and output)
- ⚠ **[G] Built.** An **open side** takes coal, raw ore (into the hopper) and parts (which mend the engine), and gives out bars, all **through inserters** (Factorio style). Belts don't feed it directly.
  - The rule covers the whole side: any tile of an open side's outer ring works.
  - Hand-feeding works at every side, open or sealed.
- ⚠ **[A]→[G] Built.** Mouth size rule:
  - At least 1.0 m wide and 1.2 m tall, floor at 0 to 0.12 m.
  - Centred on a whole tile column, at least one empty column between mouths.
  - Named `Mouth_<side>_<n>`.
  - Today there are 20 per side; the code reads them but doesn't use them for gameplay yet. **Open:** 20 or fewer?
- **[L] Approved.** The mouths are where fuel and ore go in and smelted metal comes out: an **offering and a blessing**.
- **[L/A] Idea (GM).** **Engine-true smelting:** the exhaust heat smelts the ore. Real engines do recover waste heat. So the mouths could sit at exhaust-heated crucibles under the corner pipes.

## 3. The burn: what a side does
- **[G] Built.**
  - **States:** idle, burning, spooling (a 0.6 s heat ramp after a shift), report.
  - **Keys:** hold F to ignite, hold Q for gas, E to shift, hold F to ship, V to vent, C to socket a charge, Y for the burn camera.
- **[G] Built.**
  - **Rev and shift:** the rev climbs; shifting inside a moving window grades the shift short, clean, perfect or over-rev.
  - **Each shift is a push:** it costs coal, adds heat and raises the multiplier.
  - The **red zone** pays ×2. A **hidden limit** in the red means meltdown.
- **[G] Built.**
  - **Fuel:** coal, 1 every 1.5 s; an empty chamber is a flame-out.
  - **Vent:** twice per burn, cuts heat.
  - **Fire tiers:** 0 to 4, from perfect streaks.
- **[G] Built.** **Ship:**
  - Ore becomes bars (a smelting batch).
  - Also: embers, surges, Attention, a stored strike, and mending.
- **[G] Built.** **Cold engine:** after 40 s idle, machines run at half power. The engine never dies today.
- **[G] Approved, not built:**
  - **Per-side running:** F at a side's lever runs that side.
  - **Two sides at once**; later upgrades link sides.
  - **Idle sides stall.**
  - **Crank start**: today it's hold F.
- **[L] (GM).** The stall rule is engine-true: hot-bulb engines die when they idle too long.

## 4. The operator station (lever box)
- ⚠ **[G] Built.** One lever box per side at south-local (1.5, 0, −15.0). The player stands at z −16.2, which is also the bot's spot.
- **[A] Built.** It's made of primitives:
  - A throttle (−20° to 38° with the rev).
  - A gear lever that throws ±22° on each push.
  - A lamp: dark = sealed, amber pulse = open, hot = running.
- **[G] Approved.** The hand crank starts the engine from here; F starts the crank and the camera glide.
- **[G] Approved.** The starter path:
  1. hand crank
  2. pull cord or kick start
  3. electric
  4. the factory restarts it

  Big engines need a starter **machine**, so there's something to build.
- **[L] (GM), real ladder for the starter upgrades:**
  1. barring bar or hand crank
  2. cartridge starter (one shell per try)
  3. pony engine
  4. inertia starter
  5. air start (air bottles, ~12 starts)

  The station needs room for these upgrades to appear as real hardware.
- **[L] Engine truth (GM):**
  - A real hand crank goes into the **front** of the crankshaft (the starting dog on the crank nose).
  - A barring bar goes into the **flywheel** rim.
  - The gearbox sits **behind the flywheel**.

  So where the player stands decides which of these is honest (see section 9).

## 5. Moving parts the code drives
- ⚠ **[G] Built.** **RelicRig** drives plain names per arm: `Crank`, `Pin_1..4`, `Piston_1..4`, `Rod_1..4`, `Flame_1..4` (with a `FlameMesh` child).
  - The crank axis is the line through Pin_1 and Pin_4.
  - Pistons are solved exactly as a slider-crank. The rod length is measured from the rest pose.
  - Full rules: `Relic engine - rigging guide.md`.
  - **Note:** the code uses the plain names, not the guide's `Crank_S` form.
- ⚠ **[G] Built.**
  - **Straight 4, vertical pistons, firing order 1-3-4-2**, each cylinder every 720°.
  - Crank speed ~17 to 167 rpm, following the rev. That's inside the real big-engine band.
  - The four arms are phased 90° apart. GM suggests 45° for a smooth 16-cylinder sound.
- **[G] Built.** Flame size follows the rev and the fire tier; the colour goes from orange to blue with the tier.
- **[G] Planned (rigging guide).** All 16 stacks fire at once at the ship moment. Not built.
- **[L] Engine truth (GM):**
  - Cylinder 1 is at the **front**, the end away from the flywheel, by convention.
  - The model has piston 1 at the outer end; the guide says the pit end. Pick one per design.
- **[A] Engine truth (GM):** big slow engines are **long-stroke** (stroke longer than bore).
  - Today: bore 1.5 m, stroke 1 m, which reads like a fast car engine.
  - Taller cylinders (e.g. bore 1.2 m, stroke 1.6 to 2 m) look more ancient and more vertical.
  - That's a code-safe change: the rig measures the throw from the model.

## 6. The x-ray (F view) and camera
- ⚠ **[G] Built.** **X-ray:** a clip-plane shader cuts the **active side's** `Block`, `StackBases` and `Stack_*` through the bore centres. Cut faces show orange, with dark bore liners.
  - Pipes and the deck aren't cut.
  - The arm's long side must show the pistons clearly when cut.
- ⚠ **[G] Built.** **Camera glide:** 1.1 s into the director's "Camera ref" (14 mm, about 104° horizontal). It sits low at the outer-left corner of the arm and looks across its side; it is turned for each side.
  - The x-ray turns on during the glide.
  - **Approved intent:** the glide starts on F at crank start, not on walking up.
- **[A] Built (known bug).** The burn HUD covers the stack tops in this view.
  - **Approved: HUD B** (letterbox, big rev dial low-left, trace in the bottom bar).
- **[L/A] Idea (GM).** Real big four-cylinder engines carry **twin balance shafts turning at double speed**. A nice moving part to show in the x-ray.

## 7. The centre: pit, sockets, beam
- ⚠ **[G] Built.**
  - Pit glow: 5.6 m disc. Core light at (0, 4, 0).
  - **6 charge sockets** in a ring of radius 2.2 m around the pit; research opens 2, then 4, then 6.
- **[G] Approved, not built.** **Ship = a light beam rising from the centre gap + an explosion.**
  - Its size follows the gears pushed and the shift quality.
  - **A bigger beam draws more Attention and raids.**
  - Today a cargo pod rises and embers burst; there's no beam yet.
- **[G] Planned.** **The Awakening** (end goal):
  - **4 throats**, one per side, each wanting that side's top product, with a live rate shown on the HUD.
  - Hold all four during **the Vigil**, then ride the Awakening burn.
  - The relic must have a place for the throats.
- **[L] Engine truth (GM).** Four engines driving one output is real: **combining gearboxes** on ships join several engines into one shaft. A central combining gear in the pit is an engine-true way to feed the beam.
- **[L] Open: what is the beam?**
  - Option 1: the joined exhaust of all 16 cylinders, sent up the centre as a column of fire.
  - Option 2: the combining gear spins a central rotor that makes light.
  - Option 3: something purely holy.

## 8. Damage, meltdown, fights
- **[G] Built.**
  - **Meltdown:** heat passes the hidden limit.
  - **Blast** radius = (3.5 + 3.5 × sockets) × modifiers, from the engine's outer wall:
    - It wrecks buildings inside it.
    - It kills the player if the radius is over 3.6 m.
    - At 18 m or more it leaves a crater and may open a rich vein.
  - 25 s blackout. The engine itself is never wrecked.
- ⚠ **[G] Built.** **Integrity:** each meltdown cracks it. Siphons (today's Gleaners) steal from the bar tray at an open side and crack it 0.5% per bite.
  - **At 0 the engine goes dark and the world restarts.** That's the only reset.
- **[G] Built.**
  - **Sealed sides are armour:** raids only hit open sides.
  - **Breach:** hold E for 1.5 s at a sealed side, then 3 waves; winning opens the side.
- **[G] Approved.** Crank under fire: a stall during a raid means sprinting back to crank it.
- **[A] Engine truth (GM), a real failure ladder the look can show:**
  - Knock (ping) → valve float (clatter) → rod knock → thrown rod (a window in the block) or a runaway.
  - The worst: a crankcase explosion, with a white-mist warning and the **relief doors on the crankcase** bursting.
  - Smoke colour tells the fault.
  - Temper-colour bands on the stacks show how hard an arm has been run; the glow climbs from dull red to white.
  - The block needs relief doors and visible stack steel for this.

## 9. Engine-truth choices the options should settle
1. **Which end faces the player?**
   - **Flywheel inward (today):** the outer end is the engine's **front**, where a real hand crank goes. That's honest for cranking. The gearbox would sit in the pit, so the lever box needs a remote shift linkage, like a rear-engined bus.
   - **Flywheel outward:** the player stands at the flywheel with a **barring bar** in its rim and the gearbox and clutch beside them. Power to the centre then comes off the crank's front end (a real front power take-off).
2. **Exhaust or intake stacks** (on the board): real fire comes from the exhaust, out of the side of the head; fire out of the trumpets on top is a backfire.
3. **Cylinder proportions:** long-stroke (ancient, tall, slow) vs today's short stroke.
4. **The power path to the beam:** a combining gear in the pit, or fantasy.
5. **Where the smelting happens:** exhaust-heat crucibles at the corners or under the arm, or a holy mouth.

## 10. Lore the shape must carry
- **[L] Approved.**
  - Ancient, **unbreakable, irreproducible old steel**: forged, never near-black, low poly, 128 px PBR (PS2 style).
  - **The plus is the holy sign**; there are firing-order dots and a four-stroke glyph (Art Style Guide v0).
- **[L] Open (on the board).** The god's name: GM recommends the Great Flywheel. If chosen, **the flywheels become the most sacred part**, which argues for showing them big.
- **[L] Planned.** The four arms map to the four strokes and four ages (Intake, Compression, Power, Exhaust), opened in the old order.
- **[L] Planned.** The sides **wake** one per stage; restoring the relic wakes the Governors (the guardians).

## 11. Known problems to fix in the redesign
- The pit is small and dark from the factory view. Should the pit and beam be the visual focus?
- The burn HUD covers the stacks.
- Stray lines in the Deck and Pipes meshes.
- Flat placeholder steel.
- The bot gets stuck at the collider.
- The open order doesn't match between the code and the tier doc.
- Leftover spawn points from the old block: the bar fly-out and the cargo pod.

## 11b. Agreed with the Art Director (stage 0 grey boxes)
Files: `ArtSource/Relic/Options/PH_RelicOpt<n>_s0_v01.blend`.

**Shared by all four options:**
- Bore 1.2 m, stroke 1.8 m (throw 0.9), rod 3.2 m, cylinder pitch 2.0 m, crank axis z 4.0.
- Long stroke throughout.
- 8 mouths per side.
- A flywheel pit wherever a flywheel dips below the 2.9 m deck.

**Exhaust:** on one side of each head only.
- Each corner tower serves one arm, with 4 lips = Flame_1..4.
- The south arm exhausts to +X, away from the camera ref.

**Arm phasing and rotation:**
- Arms phased 45° apart.
- In a combining gear, a per-arm rotation sign may be needed. That's a Coder note.

**The four options:**
1. **Front Crank:** cylinder 1 at the outer end. Starting dog at the outer nose. 5 m flywheels inward. Crown-bevel combining gear in the pit, with a vertical shaft up to the beam.
2. **Flywheel Throne:** 7 m flywheel at the outer end, set inward so it clears the ⚠ lever box, or the lever box moves (code change). Drop gearbox beside the lever box. Cylinder 1 inner. Front power take-off into the pit.
3. **Exhaust Spire:** a central chimney (r 1.6, 20 m) fed by all 16 exhausts. 16 flame ports ring its base. Corner crucibles.
4. **Old Iron:** an open crosshead engine on A-frames. The crosshead is named `Piston_n`, with the piston and piston rod as its children. The crank sits low in an open bed pit.

**Balance shafts:** at stage 1, in options 1 to 3.

## 12. What the grey-box options must show (for the board)
- The whole relic from the factory view (top-down and 3rd person).
- One arm from the director's camera, with the x-ray cut.
- The operator station close up.
- The centre with the sockets and the beam's origin.
- A note of which ⚠ hard limits each option keeps or breaks.
