# GM: trays, the forecourt wall, smoke fronts (shape and lore side)
Grand Mechanist, 2026-12-02. Director's answers via the Lead: (1) every mouth becomes a tray: 2 intake + 1 output, or 5 (1 fuel + 1 ore intake, 3 output); Systems leads the layout. (2) A knee-high ruined forecourt wall, the same on every face. (3) Raids come as Smoke fronts. This note gives the shape and lore side only; Systems owns the positions and numbers.

## 1. Trays
**Rule: in and out must look different at a glance.**
| | **Intake tray** | **Output tray** |
|---|---|---|
| On screen | "fuel tray", "ore tray" | "bar tray" |
| Ancient name | **the Intake Basin**: where the god breathes in | **the Offering Plate**: what the god gives back |
| Shape | **Sunk** into the forecourt floor, a basin, with a dark carved **mouth** in the step-1 wall behind it that the load slides into | **Raised** on a short plinth (knee to waist high), a flat plate with a lip |
| Material | Carved stone with an iron rim | Cast brass, plus-stamped corners |
| Marks | The step 1 (intake) band: open-valve marks around the mouth | The plus on each plate |
| Shows its state | Its load pile shrinks as the engine eats; empty = that side starves | Bars pile up; full = the line backs up (a bottleneck you can see) |
| Where on the face | On the ground at the foot of step 1, **off centre**: fuel on the side without the stair, ore on the stair side, beyond the stair's foot (no-build apron) | **Centre, under the Stroke Pulpit**, where the Casting Wheel drops the bars |
- **The 3-output version:** three plates in a row under the Pulpit (the platform is 3 m wide, one plate per metre or tile). The Casting Wheel's ramp splits in three (a fork chute with a rocking gate that changes plate each bar). Lore: **"the three plates"**, one each for the people, the guardians and the road. In play it's three times the take-out rate.
- **The Pulpit above:** unchanged (3×3 m at the top of step 1, facing in, the stair on one side). The plates sit in its shade with ≥3 m clear, and inserters reach them from the front and the sides.
- **Lore line:** *"Fire and food go in at the basins, the offering comes out on the plates, and the Master stands above both."*
- **Rebuild stages:** in the ruin the basins are choked with frost and rubble, and the plates are toppled; restoring a side clears its basins and stands its plates up.

## 2. The forecourt wall: **the Gasket** (v1, for the Level Designer, ld-start-area)
Facts (Level Designer v1): a knee-high ruined foundation of a square court, **147 × 147 m, 49 m out from each face** (locked 2026-12-02; was 97 m / 25 m); a centre gate on each face and an opening at each corner (8 gaps). The player builds walls on it at half price; raiders come through the gaps.
| Name | Word | Why |
|---|---|---|
| **The Gasket** (GM pick) | the seal between an engine's block and its head | A plain engine word. A head gasket is a flat ring with **ports** cut through it, just like this wall. "Reseal the Gasket" is the build action |
| The old forecourt wall (draft) | — | Clear, but not an engine word |
| The Threshold / the Kneeling Wall | — | Lore words, not engine words |
- **What the Ancients built it for:** the court of the Grand Engine. The Gasket **sealed the temple from the world**: inside it was the god's, outside it was the people's. The people knelt along it (it's knee-high in its ruin, but it was once a full wall) and watched the Master climb.
- **Why 8 openings:** a gasket has ports. The **4 centre gates are the intake ports**: the offering roads ran straight in to each arm's basins. The **4 corner openings are the exhaust ports**: they line up with the corner towers (each side's great exhaust), and the procession left through them. **In at the centre, out at the corners**: the court itself breathes like a stroke.
- **Why it's ruined:** the Great Burnout's blast went outward from the engine and knocked the wall down to its footing. The footing still holds, which is why **building on it costs half**: you're resealing an old gasket, not laying a new one.
- **Why raiders use the gaps:** smoke leaks through a broken gasket. The ports were made to let things through, so the Cold Smoke and what lives in it come in the same way. Sealing the ports is the player's choice (the price is the factory's lanes).
- **Look:** big dressed blocks (Engine details lore list), a tick-ring line along its top, the 1-3-4-2 dots on each gate's posts; the corner openings frame the towers. Ruined: broken stretches, frost in the joints. The player's walls on top are bolted steel (their own work), so the old and the new read apart.
- **Stages:** only the south faces matter at the start; each side you wake shows its stretch more cleanly (rubble cleared), but the wall itself stays a footing until the player builds on it.

## 3. Raids: smoke fronts, the **Blow-by** (v1; sound and sight only, no text)
- **Name:** GM pick **the Blow-by**: in an engine, blow-by is the burnt gas that leaks *past* the piston rings into where it shouldn't be. It's the Cold Smoke leaking past the Gasket into your court. It's a plain engine word and pairs with the Gasket. Fallback: keep "smoke front" (plain, team-only).
- **Lore:** the Cold Smoke is the God Engines' last breath, and it still moves. Each surge pushes a bank of it in from the map edge, and the Siphons and Glowplugs travel inside it, because the smoke carries the cold they live in.
- **The warm ring pushes back:** the bank thins as it reaches the engine's warm ring, so the enemies step out of the fog near your base (the "here they come" beat), then pour in through the Gasket's ports.
- It moves each surge (R3), so the player learns to read where the next bank is building on the horizon. A bigger warm ring meets it further out.

## 4. The intake mouth arch (for Art, on PH_EngineOutline_s0_v02)
Systems' limits: one per basin, centred at x ±10.5, about 2 m wide, cut into the recess back wall only (o −2.0 and deeper), sill ≥ the 0.1 m basin rim, visual only (no collider).
- **Shape: an intake port, round-headed** (culture A, round like a bore; never pointed, which reads gothic). Opening **1.6 m wide × 1.8 m high**, semicircular head (radius 0.8 m), **sill at 0.15 m**.
- **Depth:** 0.6 m straight in, then the floor slopes down into darkness (the chute to the arm). The inside is painted dark, but not near-black.
- **Frame:** a carved ring band **0.2 m wide** round the head and down the sides (outer width 2.0 m), with **16 tick notches** on the band (16 fires) and the **open-valve mark** (a dot over an open notch) as the keystone at the top.
- **Optional detail:** a cast-iron **poppet valve head** (a mushroom disc, ~0.8 m across) hanging in the top of the opening, lifted open: the god breathing in. Static for now; later it could drop shut when that basin runs empty (a starving tell).
- **Ruin vs restored:** ruin = frost and rubble in the sill, the valve head missing or fallen; restored = clean, with a faint warm draught (heat shimmer) at the top of the opening.

## 5. Intake basins that stick out (director, after seeing the engine; Systems leads the layout)
Director: the intake trays are too small. Fuel-in and ore-in should each be **at least 2×2 tiles**, **sticking out of the engine outline** so inserters can feed from the sides too.
**Shape (one per input, so two per side):**
- **The Intake Basin becomes a "lip"**: a low stone block jutting out from the face into the court, with a **sunk 2×2 basin** in it. Its rim is at ground level +0.1 m (as now) and it has **no walls above 0.1 m on three sides**, so inserters reach it from the front, the left and the right. Keep one clear tile round its three open sides (Systems sets the exact lanes).
- **From the basin to the mouth:** a **sunk stone channel** under a brass grate (rim height, walkable, nothing at 0.1–1.0 m) runs from the basin's back edge to the face. The **mouth arch stays in the face wall** right behind it (same arch as v04, centred on the channel). The load slides down the channel and into the dark mouth, so the player sees offering → channel → mouth → engine.
- **Fuel vs ore at a glance:** the **fuel basin** has a soot-darkened iron rim and the power-stroke glyph on its front lip; the **ore basin** has an ore-stained rim and the open-valve mark. Both get the lit brass lip (the fill-state tell stays).
- **Bar plates stay** under the Pulpit in the centre recess (raised brass, unchanged), so the face still reads: **two stone lips reaching out, the brass plates tucked under the Master's Pulpit.**
**Lore: the people's offering place.**
- The Intake Basins are the only part of the god that **reaches out past its own wall line into the court**, the people's ground inside the Gasket. **"The god leans out to take, and gives from within."** The people never climbed; they brought fuel and ore to the lips at their own level. The Master stood above, at the Pulpit.
- That's why they're low and open on three sides: anyone could come to them from any direction. The Ancients called them **the Lips** (Ancient register; on screen still "fuel tray" / "ore tray").
- **Ruin vs restored:** ruin = the lip cracked, its channel choked with frost and the grate gone; restored = a clean basin, an open channel, the brass lip lit.
- **v2 (with Systems' twin pick):** one shared lip per side holding two 2×2 basins (fuel inside, ore outside, iron divider). It's a lighter cast stone apron at +0.1 m, 0.3 m wider than the basins all round, with a carved edge. A **hood** projects as a brow round each mouth arch, up to ~1.8 m, over the back 0.3 m strip only (never over a basin). If the basins touch the face, drop the grated channel.

## 6. Bar plates out of the outline (director picked the Lips; Systems P1)
- Three brass dishes (2×2, 3×2, 2×2) 2 m out in front of the face, under the Pulpit and the two flights; the plate recess is filled.
- **Look:** brass dishes on short round plinths (top 0.5 m, lip 5–10 cm, plus-stamped), never stone, so they contrast with the stone Lips. The face gutter becomes a brass channel with a short spout over each plate's back edge.
- **Lore (replaces "tucked under the Master"):** **"Every bar passes under the Master's feet."** The god leans out at the Lips to take and gives at the centre, beneath the Pulpit; the Master stands over the giving, never on it.
- **Check passed (Systems):** at the iso pitch the sight line from a plate is ~1.7 m up at the deck edge, under the deck (3.6 m), so the bars stay visible.

## 7. P2, the director's pick: one 9×2 brass shelf (replaces §6's three plates)
- **On screen:** "bar shelf". **Ancient name: the Offering Table**: one long table under the Master where the people came to take the god's gift.
- **Look:** a brass top 9×2 m, top at 0.5 m, with a 5–10 cm raised lip all round, resting on **four round cast-iron pillars** with tick-ring collars (low, so inserters reach it from the front and both ends). The front edge carries the **1-3-4-2 dot row**; the top has three faint inlaid plus marks, one per third (they become the sorting zones later: brass dividers drop in at the marks).
- **The gutter:** one brass channel along the face with **three spouts** over the shelf's back edge (one per third); the rocking gate picks the spout. Bars spread along the table rather than heap in one place.
- **Lore:** "Every bar passes under the Master's feet" still holds: the table runs under the Pulpit. **"The god takes at the Lips and lays its gift on the Table."**
- **Contrast kept:** stone Lips at the ends, one long brass Table in the middle, the Pulpit above.

### The stair move (director: "the stairs come in 1 tile so they don't sit over the shelf")
- GM preference: **cut the stairs into the face** rather than standing them in front of it. Today they run at o 0.45..1.65; moving them in 1 tile puts them at about o −0.55..0.65. That's the director's ask, and it reads as an Ancient stair carved into step 1 (the v2 lore: "a stair cut into the step face"). If the step allows, go **fully in (outer edge flush at o 0)**, which is cleaner still: nothing stands over the Table but the Pulpit deck.
- Keep the head room (2.0 m over each tread) and the 35° pitch; the landing still meets the deck at x ±2..3.18. Systems and the LD set the exact numbers.

### GM read of Systems' "P2 shelf and the stairs moved in" (agreed)
- **Stairs in a slot cut into the face, open to the sky:** yes. It's the Ancient stair carved into step 1. The slot walls carry the step-edge **tick-ring line** down each flight; the treads are worn stone, hollowed in the middle.
- **Deck moved in (o −2.25..0):** yes. The Master now stands *inside* the god's face, which is closer to the v2 lore ("climbed one step into the god").
- **The deck's centre grate (x ±1.2): the Inspection Port.** It's a plain engine word: the hatch a mechanic looks through at the working parts. It's **cast bronze** (an Ancient holy part, not iron and not the player's steel), its bars cut as the **four-stroke glyph** in four panels, and it's framed by a tick ring. The four-stroke glyph moves from the deck floor to this grate. Lore: the Master reads the god through it, watching the wheel's gate while giving the rhythm.
- **Shelf zones iron · any · copper with low brass ribs:** yes. Each rib is a **plus** in profile at its ends. The end zones get a small inlaid dot mark (iron 1 dot, copper 2 dots); the centre "any" zone keeps the big plus. No words on the table.
- **Name:** **the Offering Table** (Ancient), "bar shelf" on screen. "Offering Plates" is retired with P1.
