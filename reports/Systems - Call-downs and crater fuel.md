# Systems: crater fuel, the strike arc, and the call-down roster

Systems Designer, 2026-12-01. This page follows the director's pick on `sys-nest`: **The Warm Crater**. **Locked 2026-12-01 (card `sys-calldowns`, A):** crater fuel unlocks in late tier 2, and the second call-down (the Service Crate) also arrives in late tier 2.
Picture: `ArtSource/Board/Nest/calldowns_v1.png` (source `make_calldowns_v1.py`).
Names are GM drafts (Loop names v0, section 5b); they go to the director with the loop-names card.

**12-03: the play times in §2 and §3 are STALE** (they come from the old hours-long curve). The new times are in **§3b, re-timed (PROPOSED)**. §4's Crater Bore and Hot Bulbs are replaced by **Clinker** (DECIDED, tier 3 plan).

**The director's ask, in short:**
- The cleared nest's crater becomes a new fuel, "instead of coal". It is unlocked later ("second or third phase"), so you go back to the old nest you killed.
- The nest has very high health. Guns can chip it, but it is where you **first learn the airstrike**: rare, precious, saved for the nest.
- Late in the game, enemies are "so large and so often" that you call strikes all the time.
- There should be many call-downs: airstrike, Magneto, Service Crate and more.

## 1. The airstrike is the Power Stroke
- **One system, not two.** The Power Stroke is already the revved call-down from the engine (SD-016, SD-017). It becomes the airstrike: the engine throws a stroke from the sky where you aim.
- **What changes:** the player no longer has it from minute 1. **It unlocks at the first nest.**
  - When the first nest is spotted, the engine "learns to strike". This is a free tech, with a one-line tell.
  - From then on, ships fill a **stroke charge**. A full charge = 1 stored stroke.
- **The rule "every call-down is revved" (SD-017) holds.** The stroke is aimed, then called with Q rev + E shift. The shift grade sets how well it lands.
- **The cost for Milestone 1:** with no stroke before the nest, the first Knocker cannot be the 0:27 peak. **Proposal:** the herald Knocker **guards the first nest** instead. Peak 1 moves to about 0:50 and becomes "the first nest, the first Knocker, the first strike". Tier 0 ends on the Automation door as its high point. This changes one approved line in Loop v3. The Lead decides whether the director needs to see it.

### The nest's numbers (draft)
| Knob | Start value | Why |
|---|---|---|
| `nest_hp` | 45 | 2 perfect strokes (about 20 each at ship power 1.4) take it close, and the gun finishes it |
| `nest_gun_mult` | 0.2 | the gun does a fifth of its damage to scrap. Gun only = about 225 hits under a swarm: possible, but slow and costly |
| `nest_spawn` | 3 Siphons every 10 s while it is being hit | the gun-only route is a real fight |
| `nest_regen` | 2 hp/s after 8 s without a hit | you can't chip it over two visits |
| guard | the herald Knocker at the first nest; later nests get 1–2 Knockers | |

## 2. The strike arc: from precious to constant
Rarity comes from **how fast ships fill the stroke charge** and **how many strokes you can hold**. Both grow with tiers through research ("Stroke charge I–V", GM draft; **PROPOSED future tech-tree item, not M1**, see §3b). Enemies grow faster still: Knocker packs at tier 4, flyers at tier 5, the Backdraught at tier 6.

| Tier (play time, rough) | Ships per stroke | Stored (max) | Floor between strikes | Strokes per raid, typical | Feel |
|---|---|---|---|---|---|
| 1, after the first nest (0:50–2:15) | 10 | 2 | 15 s | 0–1 | **Precious:** save it for the nest or a Knocker |
| 2 (2:15–4:45) | 6 | 3 | 15 s | 1 | a tool for the worst moment |
| 3 (4:45–8:00) | 4 | 4 | 12 s | 1–2 | |
| 4 (8:00–11:30) | 2 | 5 | 10 s | 2–4 | part of every raid |
| 5 (11:30–15:30) | 1 | 6 | 8 s | 4–6 | |
| 6 (15:30–20:00) | 1 | 8 | 5 s | as many as you have | **Constant:** you are calling strikes non-stop against the Backdraught |

- A ship about every 40 s in tier 1 gives a stroke about every 7 minutes. That is about 1 per raid at most, and saving 2 for the nest takes about 15 minutes.
- It is all tied to shipping, so the factory arms the fight. A greedy ship can also add charge (the charge per ship follows the same "this ship vs your average" rule as Noise, capped at ×2).

## 3. The call-down roster (draft; the GM names them)
- **Every call-down is revved** (SD-017): pick it (number keys or a wheel), aim, rev and shift.
- **Only the Power Stroke charges from ships.** All the others are **made in the factory** as shells (assembler items) and loaded at the engine, as SD-016 already says ("factory-made call-downs are stored as items"). This is how the late game gets "use it all the time": you mass-produce them.

| # | Call-down (GM draft name) | What it does | Unlocks (tier, play time) | How you get it | In M1 |
|---|---|---|---|---|---|
| 1 | **Power Stroke** (the airstrike) | a heavy blow where you aim; kills a Knocker, cracks nests | first nest, tier 1, ~0:50 | stroke charge from ships | **yes** |
| 2 | **Service Crate** | a crate: Driver health, a fast-mend kit, 1 stroke charge | **late tier 2, ~4:00** (locked) | shell, assembler | no |
| 3 | **Magneto** | a sentry that fires for 45 s, then runs dry | early tier 3, ~5:00 | shell | no |
| 4 | **Gasket Ring** | a ring of scrap walls lands around a spot | tier 3, ~5:30 | shell | no |
| 5 | **Firing Order** | 4 strokes land along a line in the order 1-3-4-2, like an engine's firing order | tier 4, ~9:00 | shell | no |
| 6 | **Long Stroke** | a deep strike for tall stack nests and armoured enemies | tier 5, ~12:00 | shell | no |
| 7 | **The Waking Stroke** | the engine's full blow across a whole front; one per Awakening burn | tier 6, ~16:00 | from the Awakening burn | no |

- The **Relief Driver** (respawn) is not on this list. It is automatic, not called.
- **Turrets check:** SD-015 turned down permanent "turrets anywhere". A timed Magneto that runs dry is a call-down, not a building, so it keeps that rule.
- **The Service Crate's stroke charge** is a deliberate link: in the mid game, factory shells can top up the precious strike.

## 3b. Re-timed to the current pacing (PROPOSED, 12-03)
**LOCKED to the Middle column (12-03):** the director picked **Middle** on of-sys-pacing. The times stay **PROPOSED until the bot runs** check them (pacing spec: `Systems - Pacing Middle Coder spec.md`). The Fast column is kept only for reference; it's today's build before the pacing change.

**Tier windows (minutes, estimates):**

| Tier | **Middle (decided)** | Fast (reference) |
|---|---|---|
| 1 Automation | 25–100 | 25–100 |
| 2 Steel and the east | 100–140 | 100–125 |
| 3 Clinker and the north | 140–215 | 125–175 |
| 4 Shafts and the west | 215–~290 (content ends) | 175–~220 (content ends) |
| 5, 6 | not in content yet | not in content yet |

**Roster unlocks** (names: GM's G2 card, **DECIDED** A: Piston Ring, Full Cycle):

| # | Call-down | Old time | Rule kept | **Middle (decided)** | Fast (reference) |
|---|---|---|---|---|---|
| 1 | Power Stroke | ~0:50 | first nest (nest 1 spotted) | **~35** | ~35 |
| 2 | Service Crate | ~4:00 | late tier 2 (locked) | **~130** | ~118 |
| 3 | Magneto | ~5:00 | early tier 3 | **~150** | ~132 |
| 4 | Piston Ring (was Gasket Ring) | ~5:30 | mid tier 3 | **~175** | ~150 |
| 5 | Full Cycle (was Firing Order) | ~9:00 | tier 4, when the west wakes | **~225** | ~185 |
| 6 | Long Stroke | ~12:00 | tier 5 | held: needs tier 5 | held |
| 7 | The Waking Stroke | ~16:00 | tier 6 | held: needs tier 6 | held |

- **Full Cycle on the west:** the west breach is when "all four cylinders fire in order" (GM's shared lore). A call-down that lands four strokes in order fits there well.
- **Long Stroke and Waking Stroke** stay on the roster. They wait for tiers 5–6, which come with the pacing pick, since both Fast and Middle need more tiers.
- **The strike arc (§2)** moves the same way:
  - tier 1 runs 35–100: 10 ships per stroke, 2 stored;
  - tier 2: 6 ships per stroke, 3 stored;
  - tier 3: 4 ships, 4 stored;
  - tier 4: 2 ships, 5 stored.
  - The "constant" rows (tiers 5–6) wait for those tiers.
  - At a ship every ~40 s in tier 1, a stroke still comes about every 7 min, so the rarity feel holds.
- **Stroke charge I–V: PROPOSED future tech-tree item, not M1.** It was never briefed and isn't in the build. Today the charge comes from ships (`StrikeCall.OnShip`, `stroke_ship_cap` 2) and hunter kills (`hunter_kill_charge` 0.03), and the store size is fixed in `StrikeCall`. Nothing gets built until the director says so. (Home Lead, 12-03.)
- **Spacing check (Middle):** the call-downs land ~20–25 min apart in 130–225, so each one is a beat of its own and never doubles up with a pry bar.
  - Fast squeezes 118–185 to ~15–20 min apart: still fine.

## 4. Crater fuel (from the director's Warm Crater pick)
**In Milestone 1:**
- A destroyed nest leaves a **warm crater**. It has a map marker, steam, and a glow at night (GM lore: the god's burst cylinder still leaks heat).
- Walking up to it shows one line: "The heat runs deep. You need a way to tap it." There is no Crater Bore yet. It is a promise.

**When it unlocks:** this is the card's choice.
- **Recommended: late tier 2, about 4:00–4:45 of play.** The research "Crater Bore" needs engine plate (tier 2's new material), so it comes "after many upgrades", as the director said. It lands just before tier 3 brings Crude, so the two new resources don't crowd one tier.
- Other options: tier 3, alongside Crude (two new resources at once); or tier 4 (a long wait, about 8 h).

**The return beat ("back to our old nest"):**
1. Research Crater Bore. The south crater's marker pings: the first nest you killed, about 3 h ago.
2. Walk back. A small **cold nest** has squatted on it (a few Siphons).
3. **One stroke breaks it.** What took 2 precious strokes and a minute of gunfire at 0:50 now takes one. The strike arc, shown in one moment.
4. Build the **Crater Bore** on the crater.
5. The first crater-fuelled ship is big, and a raid follows soon (below).

**How crater fuel works:**
- The Crater Bore makes **Hot Bulbs** slowly: about 1 every 8 s per crater.
- In the engine, a Hot Bulb **replaces coal**. It burns 4× as long and gives **+25% ship power** (more bars per ship).
- Coal stays useful (the forge, engine plate, early game). Crater fuel outclasses it in the engine.
- **One Crater Bore per crater.** More fuel means more craters, which means clearing nests on the other sides. Crater fuel pulls the player out to fight.

**How it ties to Noise (the raid rule stays "from engine shipping"):**
- **Bigger ships, more Haul:** raid size grows with Haul, so raids grow faster once you burn crater fuel.
- **The switch spike:** Noise per ship compares each ship with your last 5. The first crater-fuelled ships are much bigger than your average, so Noise jumps and a raid comes soon after the switch. "They smelled the god's heat."
- **The glow:** each working Crater Bore adds **+1 Noise per minute** to the floor. Tapping more craters means a faster raid clock. It is the player's own power-for-pressure choice.

## 5. Bot checks (added to the #10 plan)
| Run | Setup | Pass band |
|---|---|---|
| **R14 First nest** | defender, tier 1, the first nest with 2 stored strokes | cleared in 60–150 s; gun-only clear takes over 3 min and costs a down about half the time |
| **R15 Strike arc** | stroke charge per tier from the table, a simulated 20 h | strokes used per raid follow the table within ±50% |
| **R16 Crater switch** | late tier 2, switch from coal to crater fuel | a raid within 3 min of the first crater-fuelled ship; Strain stays in the band after the first raid |

## Not in Milestone 1
Call-downs 2–7, Crater Bores and Hot Bulbs, the cold-nest return. Milestone 1 has the Power Stroke from the first nest, and the warm crater marker.
