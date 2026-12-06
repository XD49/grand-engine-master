# Fight, cold and weapons v01 (Lead)
Mon 7 Dec 2026. **PROPOSAL for the director. No department works from this yet.**
It gathers what the director decided on 6 and 7 Dec and fills the gaps with my proposals. Every line is marked **Decided** (his words) or **Proposal** (mine).

Data: `reports/explore/research/Factorio base tech tree data.md`, section 5 (enemy system).

---

## 1. The story in four lines
- **Decided (director, 7 Dec, as a direction):** they are waiting for the Grand Engine to wake again. We force it awake our own way, with our own fire, and they do not like it.
- **Proposal:** so they do not come to get warm. They come to put our fire out.
- **Proposal:** there is no God Engine that is the whole map, and no big ending. The world tells its story through ruins and landmarks, Elden Ring style. The story pass comes after the mechanics.
- Still fits: every enemy, the engine-worship ruins, the landmarks, "the yard is a false altar" from the enemy rule book.

## 2. What draws the enemy: warmth
**Decided:** the mechanic is Factorio's. **Proposal:** the thing is warmth, with the reason above (your answer was "that could be true").

| Factorio (from the data) | Ours |
|---|---|
| Working machines make smoke: boiler 30 a minute, burner drill 12, smelter 2 | Working machines give off warmth. Heat plants give the most |
| Smoke spreads from map square to map square; ground and trees soak it up | Warmth spreads; deep frost soaks it up. **The ground thaws where it reaches**, so you can see how far they can feel you |
| A nest that smoke reaches spends it to send attackers: 4 for a small one, 20 medium, 80 big | Same. A nest pays warmth to send a Siphon, more for a Knocker |
| No smoke reaching a nest = no attack. No peace timer; the start area just has no nests | Same. **This replaces the raid clock** (the lock "first raid by minute 12") |
| Attackers go for what smokes, hit what blocks them, turn on turrets and the player when near | Decided 6 Dec: every enemy attacks buildings. Siphons steal first, then wreck |
| The enemy grows stronger from time (1.4% an hour), from smoke made, and from each nest destroyed (0.2%) | Same three. **Proposal: a fourth, each piece of the Engine you wake.** It is our fire they hate most, and it puts the big difficulty steps in your hands |
| Nests spread to new ground by themselves | Keep; it is why you must go out |

Needs two different words on screen: the heat you supply to machines, and the warmth the enemy feels. Naming comes later.

## 3. The cold
- **Decided:** no storms. The map is so cold that going out is hard. Near home the heat lets you walk freely. The further from home, the colder.
- **Decided:** a warmth meter that drains faster with distance.
- **Decided:** vehicles, armour and weapons are heat-themed; they let you stay out longer and go further.

**Proposal for how it works:**
| Part | Rule |
|---|---|
| The meter | Full inside any warm ground. Outside it drains; when empty you take damage, not before |
| Bands | The map has cold bands by distance from home. Each band drains faster and holds stronger nests |
| Refill | Any warm source refills it fast: a heat plant, an outpost, your vehicle, a heat cell from your pack |
| Outposts | A heat plant and a few shafts at a far ore field make new warm ground. This is the Factorio outpost |
| Gates | Each tier's suit and vehicle opens one more band. The tree decides how far you can go |

The cold damage outside warm ground is already in the code; the meter and bands are new.

## 4. Weapons, armour, vehicles: the deep crafting
**Decided (director, 7 Dec):**
1. The weapon is always the hardest thing of its tier. Its cost is on the scale of about 100 science packs of that tier, so you choose between the factory and the gun.
2. It takes around ten materials, fed into one dedicated machine from many lines. It cannot be made by hand. Building that line is the puzzle.
3. The machine makes the gun and its parts; fitting and swapping attachments is done by hand at a bench. To be confirmed by a play test.
4. The factory must make a large volume of expendables: ammunition, capsules, grenades.

**Proposal for the shape:**
| Layer | What | Made how |
|---|---|---|
| Expendables | Ammunition types, grenades, heat cells, capsules, repair kits, vehicle fuel | Mass-produced on belts, all game. This is what keeps the factory needed by the fight |
| Parts | Body, barrel, feed, sight, heat core; each in tiers | Each part is its own small line |
| The weapon | Around ten inputs into an **Armoury** (a large machine with room for many feeds) | Machine only |
| Attachments | Swapped by hand at the bench | Hand |
| Armour | A heated suit with slots (Factorio's modular armour is the model) | Suit by machine, slots filled by hand |
| Vehicles | A moving warm spot; later ones carry a gun | Machine only, the dearest thing of their tier |

A scale check from the data: 100 of the first science pack is about 300 metal bars. One stone smelter makes a bar every 3.2 seconds, so that is 16 minutes of one smelter, or under a minute of a row of twenty. The weapon is a real choice early and a small one later, which is why each tier needs its own.

**Start small:** one gun, three attachment slots, three tiers. Every part needs art and balance.

## 5. The Engine
**Decided:** the Engine is the long order (C) and the great gun (D). It can be upgraded. No Engine smelting, no storms.

**Proposal:**
| Role | How |
|---|---|
| The long order | The Engine sleeps in pieces. Each piece wants one huge delivery. Waking a piece gives a new big weapon or a new kind of call-in, and makes the enemy stronger (section 2) |
| The great gun | A gun on the Engine that you climb on. Rev keeps it firing: in the right band it fires fast, too hard and it overheats |
| Rev to reload | On Engine-driven weapons only: hit the shift point for an instant reload and a damage bonus; miss and it is slow. Plain guns stay plain |
| Call-ins | Capsules the factory made are stored in the Engine. The rev is the call |
| The ladder | First you must stand at the Engine. Then a field unit you carry. Then "long-range rev": call from anywhere (your idea) |

## 6. What this changes in what we have
| Area | Was | Becomes |
|---|---|---|
| Raids | A clock | Warmth reaching nests |
| Cold | The Engine goes cold, the ring shrinks, full freeze | A heat shortage slows the yard; the cold is out in the world, by distance |
| Engine | Smelter, stages, final push | Long order, great gun, call-ins |
| Siphon work, pack behaviour, wreckers | | Carries over unchanged |
| Enemy rule book | | Carries over; one new line: why they come |
| Ending (God Engine is the map) | Approved 6 Dec | Parked |

## 7. What only a play test can answer
- Is the warmth meter a tension or a chore?
- Is revving on the great gun fun, or does it pull you out of the fight?
- Does one weapon costing "100 packs" feel earned or just slow?
- Does the hand bench add anything once the machine makes the gun?

## 8. What I need from you
1. Section 2: each Engine piece you wake makes the enemy stronger. Yes?
2. Section 3: the bands, refill and outpost rules. Right direction?
3. Section 4: the four layers and the Armoury. Right direction?
