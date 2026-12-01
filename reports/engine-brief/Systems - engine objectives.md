# Systems: engine objectives (engine brief, step 1)

Systems Designer, 2026-12-01. **This is about how the engine plays**, not its shape.
**The director asks:** "how it receives ore? How it spits ore back? How the engine works."

**Facts from today's code** (`EngineCore.cs`, `Fight.cs`), and what's locked:
- **Size:** 31 × 31 tiles. The GM brief locks 1.5× (about 47 × 47), made to grow to 2×.
- **Sides:** they open one per stage.
- **What goes in:** an open side takes coal, raw ore and parts. Belts are typed by side.
- **Storage:** hopper 24 + 12 per level; bar tray cap 40.
- **The burn** eats 1 item per 1.5 s.
- **Bars** pop out of the south face only. **[L]** One Casting Wheel per side: what goes in a side comes out on that same side.
- **Raids** crack the engine: 0.5% per bite.

## Objectives
| # | The engine must ... | Why | What breaks if we miss it |
|---|---|---|---|
| 1 | **...take coal and ore three ways on every open side: by hand (any item, any side), by belt, and by inserter.** All three use the same mouth tiles. | It's the climb from hand to machine, Factorio's ladder: hand first, then a machine takes over. | The first 10 minutes have no "relief" step, or automation feels like a different game from hand feeding. |
| 2 | **...line its mouths up with whole buildable tiles**, so an inserter on the tile next to the engine always reaches a mouth. No gap tiles and no hovering arms. | Playtest: inserters hovered over nothing at the engine's edge. | Players can't trust the grid at the most important building, and every layout around the engine needs a workaround. |
| 3 | **...sort for the player only by side and type** (one fuel lane plus one ore lane per side, wrong items stop the belt). It never needs a filter screen to work. | Factorio-style belts: a jam is a visible problem you fix by hand. | Mixed belts quietly poison the burn, or players are forced into menus in the first hour. |
| 4 | **...give bars out on the same side they went in**, onto one output tile per side that a belt or an inserter can pick from. Bars wait in a tray (cap 40), and a full tray pauses intake. | **[L]** One wheel per side. The director wants bars collected automatically later, and output by hand first. | Bars pile on the ground (today it's south only), output belts cross the input lines, and a 4-side base can't be laid out cleanly. |
| 5 | **...hand back what it can't use**: wrong ore on a hand feed, and spills when it's broken. Both come out as items at the output tile, never deleted. | "Spits ore back" means nothing is lost to a mistake, only time. | Mistakes feel like theft, players fear hand feeding, and the hand-feeding sorter skill dies. |
| 6 | **...have a throughput number per side that the player can read and grow.** Draft: stage 1 side ≈ 0.7 items/s (today's 1.5 s burn), each upgrade +50%, a late side ≈ 3 items/s. Four sides late ≈ 12 items/s, about one fast belt. | The factory needs a target to build toward: "feed this side fully". | No ratio puzzle (the core of a factory game), and over-built or under-built lines look the same. |
| 7 | **...need the rev-and-shift skill to turn ore into bars at a good rate, but never to stay alive.** A belt-fed burn with no shifting still smelts at ×0.5; a clean shift raises it toward ×1+. | It's our extra skill on top of Factorio, and the hidden ceiling stays risky. | If the skill is required, a missed shift stalls the factory. If it's useless, the engine is just a furnace. |
| 8 | **...ignite in one clear action with a safe first time** (a minimum load, and the first burn can't melt down). After that, ignition costs a little fuel, so letting it go cold matters. | First 10 min v1: 11 flameouts and 0 ships in stage 1 killed the opening. | The first 10 minutes stay "really bad" and new players quit before the first raid. |
| 9 | **...turn heat into a choice:** hot (batches chained within CoolGrace) gives bonus bars and a field at full speed; cold halves the field but never breaks anything. Heat shows on the model from any side. | Heat is what makes you come back to the engine between fights. | Either players babysit it every 20 s (a chore), or they ignore it and heat means nothing. |
| 10 | **...be the thing raids want and the place you defend.** Raiders go for it last but always reach it. Bites crack it; cracks lower its output and are mended with parts, at full price. | Hardcore, Factorio-style: the base can be hurt (director, round 7). | Raids are a side show: the engine is never at risk, so walls and turrets around it have no point. |
| 11 | **...help in a fight only when it's paid for:** a revved shift fires a strike (call-down) sized by gears, and the ship's Noise draws raids. It never has a free turret. | Core loop: strike by rev-and-shift. Ships are the only noise. | A free engine turret makes walls pointless; with no strike, the engine is idle during raids. |
| 12 | **...grow across 16–24 h without moving:** sides open (1 → 4), sockets, a higher throughput per side, heat levels, and footprint 1.5× → 2× at set milestones. Each step adds a new mouth to feed, never a rebuild of the whole base. | Game length: 8–12 h factory + 8–12 h fighting to wake it. One long world. | Either the growth flattens after hour 3, or a growth step breaks the player's layout (rage quit). |

## Open questions
1. **Growth 1.5× → 2×:** does the footprint really grow, and swallow tiles the player built on? Or is the 2× space reserved and empty from the start? Systems pick: reserve it, keeping the ring around the engine clear of building.
2. **Mouths per side:** every edge tile, or a few fixed mouths (say 3 in + 1 out)? Fixed mouths are easier to read and give a ratio puzzle. Systems pick: fixed.
3. **Mixed lanes:** may one belt carry coal and ore together (Factorio's two-lane belt), or is it one item type per belt? It changes objective 3.
4. **When a side is cracked to 0%:** does that side close until it's mended, or does the whole engine stop? (Hardcore says the side closes.)
5. **Bars in the strike:** does a call-down spend bars or fuel, or only cost the shift risk? It sets how much the factory feeds the fight.
