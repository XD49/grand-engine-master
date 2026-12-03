# Logistics concepts v01

> **DECIDED 12-04 (director): the Turntable replaces the inserter completely; see `world-book/Turntable v01.md`.** The inserter rows (Jib, Quick jib, Rocker, Pushrod) are superseded; the belt and other rows stand.

**Grand Mechanist, 2026-12-03.** This answers the director's note on names batch 3 (answer **"b"**): *"we might need to come up with new concept for all of this logistic features … how other way can we transport item along the line? that fit the universe? also what can be our design of inserter which now called arm.. but still work similar with factorio"*.

**Options only; nothing is locked.** Art draws them once this list is in. **Systems checks that every option keeps today's throughput and rules** (see §4). This note changes looks, lore and names, never numbers.

**Every option keeps the world rules:**
- **Heat is life.** Logistics only runs inside the frost line (heat = build area).
- **Everything is an engine.** Each option is driven by the god's own turn. When the engine **goes cold**, the field runs at half speed; when it goes **dark**, it stops (heat carry-over note; failure spec).
- **The Master's work is bolted steel** (truth 3), with yellow `#F2B226` for "yours". No brass, no bronze. Ancient ideas may be copied, but never their materials.
- **Plain engine words on screen**, never casino words.

---

## 1. How items move along a line
| # | Name (screen) | Lore hook | How it looks | Top-down read | Notes |
|---|---|---|---|---|---|
| **A ★ GM pick** | **Drag chain** | The Ancients dragged coal to their gods in stone troughs with an endless chain. The Master builds the same thing in steel, driven off the engine's shaft. | A low open steel trough. An endless chain runs in it, with flat scraper bars every half metre pushing the items along. A sprocket box sits at each end. | **Clear.** A dark slot with bright cross bars moving one way, so the direction reads at a glance. Items sit in the trough between the bars. | It is the closest to a belt in play, so the factory logic stays Factorio-like. Its clanking rhythm suits Sound. It ties to tier 4 shafts (a chain drive off the shaft). |
| B | **Sled rail** | The god's heat makes steam; steam pushes. Small sleds ride a twin rail, nudged on by puffs from a hot pipe under it. | A pair of low rails over a steam pipe, with little iron sleds (one item each) and puffs of steam at each push. | **Good.** Sled boxes in a row show the direction, and the puffs show it is live. | The strongest "heat is life" look. Risk: a lot of moving parts on screen in a big factory (Art and performance to check). |
| C | **Hook line** | Like the Ancients' temple hoists: a cable on posts carries parts on hanging hooks. | Posts carry a running cable with hooks and small baskets, and the items hang below it. | **Weak.** From above, the cable hides the items and the posts look like fences. | Its rule could let lines cross over things for free, which changes the game (Systems). Good for frost ground at a later tier. |
| D | **Steam tube** | Parts are blown through a hot pipe by steam pressure. | A thick bolted steel pipe on cradles, with gauge glasses where items can be seen. | **Weak.** The items are hidden inside the pipe, which makes a factory hard to read and to fix. | It looks unique, but hidden items break the Factorio feel. Better saved for a late long-distance tier. |

**Why A:** it reads best from the iso camera, it keeps belt play exactly, and it is plainly *ours*: chains, sprockets and scrapers, not a rubber belt. Its tiers would be **Drag chain**, then **Heavy chain** and **Fast chain** (Systems: today's ×1, then ×1.3). B is the runner-up if the director wants more heat on screen.

## 2. The arm (what the inserter is)
It must work like a Factorio inserter: **pick up from one side and put down on the other**.

| # | Name (screen) | Lore hook | How it looks | Top-down read | Notes |
|---|---|---|---|---|---|
| **A ★ GM pick** | **Jib** (tier 2: **Quick jib**) | The Ancients lifted offerings into their gods with small swing cranes. The Master builds them in steel. | A squat steel post with a crank housing. A short horizontal boom with a hook swings 180° from one side to the other. | **Best.** The boom swings flat across the screen, the same motion as Factorio's inserter, so pick-up and drop-off read at once. | The swing is horizontal, so it reads from above with no tricks. |
| B | **Pushrod** | A pushrod passes a cam's push along a line. This one passes a part across. | A low steel box with a cylinder. Its rod shoots out and shoves the part across to the far side, then pulls back. | **Good, but stiff.** A straight in-out stroke reads clearly, but it looks like a shove, not a lift. | Pick-up from a chest is hard to show: it pushes, it doesn't grab. |
| C | **Rocker** (my v03 pick) | A rocker arm tips on its pin to open a valve; this one tips a part from one side to the other. | A beam on a pivot post, with a scoop at each end that tips end over end. | **Weak.** The flip is vertical, so from above the beam just shrinks and grows. | It is a better engine word than it is a picture. |

**Rejected: a little walking tender.** It would look like the Siphons, especially if D4 option C (the Ancients' small tending engines) is picked, and a figure-like machine fights "the Ancients never made figures".

**Flag on "arm" (not fixed):** the director calls it the **arm** today. But **"arm" is lore only** (DECIDED of-gm-names-3: the engine's four arms), and the combo arm was already flagged for this. A building called "Arm" on screen would clash with the engine's arms. So GM proposes **Jib** for the screen and keeps "arm" for the engine. If the director wants "arm" anyway, the engine's arms would need another lore word. That is a director call.

## 3. Batch 3 with "b": the near-matches renamed too (PROPOSED)
These follow from the picks above. The exact matches are as in v03, with Logistics and inserters updated to fit A and A.
| Now | New (GM pick) | Other | Lore / look | Note |
|---|---|---|---|---|
| Belt | **Drag chain** | Sled rail (§1 B) | §1 A | Techs: Better belts → **Heavy chain**; Fast belts → **Fast chain** |
| Inserter | ~~**Jib**~~ → **Turntable** (12-04) | Pushrod | §2 A | Fast hands (×1.4 speed) → **Quick jib** (was "Long jib": reach is always 1, Systems 12-03) |
| Splitter | **Manifold** (as v03) | Chain fork | One flow in, two out | Fits a chain trough with a sprocket gate |
| Assembler | **Fitter** | Machine bench | Fitters put engine parts together: a steel frame with clamps, a press and a turning chuck | "Machine shop" (the Automation tech) unlocks it |
| Chest | **Parts bin** | Locker | A bolted steel bin with a hinged lid and a yellow stencil | "Crate" is out: it would blur with the **Service Crate** call-down |
| Drill / Big drill | **Stamp / Big stamp** | Auger / Big auger | A steam **stamp** hammers the vein and breaks the ore loose (a real ore-mill machine) | Better drills → **Better stamps**; Deep drilling → **Deep stamping** (Systems: it needs a new name too). The hammer rhythm fits the twin-strike mining and Sound |
| Gear | **Cog** | keep Gear | A cast steel cog | Short and plain. If picked, the mend list and the bearing text say "cog" too |
| Circuit | **Coil** (as v02) | — | — | — |
| Logistics (tech) | **Running gear** | Chain drives (clashes) | The moving parts that carry a turn along: chains, sprockets, Turntables | Replaces "Belt drives" (v03). "Chain drives" is out: it clashes with tier 4's **Drive chain** part and with Heavy chain (Systems 12-03) |
| Lab, Automation, Electronics, Optics | Test bench, Machine shop, Coil winding, Lens grinding | as v03 | — | Unchanged |
| Wall, Iron, Copper, Coal | **Kept** | — | Plain things, not Factorio's own words | The director can still ask for an ore pass (R8) |

**Lengths:** every building name fits UI's 11 (the longest is "Drag chain" and "Big stamp" at 10 and 9), and every tech fits 24. UI should check the pixel widths.

## 4. For Systems (asked 12-03): the same throughput and rules?
- **A (Drag chain) and B (Sled rail):** can each tier map 1:1 to today's belt speeds, lanes and side-loading?
- **C (Hook line):** a raised line would cross things for free. That is a new rule; say no or yes.
- **D (Steam tube):** items are hidden, but are any rules affected (pick-up from the tube)?
- **Arm A/B/C:** the same swing time and reach as today's inserter? (Pushrod: can it take from a chest?)
- **Stamp:** the same mining rate as the drill. Does it change any hand-mining twin-strike rule?

## 5. Gaps (not fixed)
- **"Arm" on screen vs lore** (§2): a director call.
- **"Manifold"** may later be wanted for Steam lines (tier 3 pipes).
- **The v03 card** is superseded for Inserter (Rocker → Jib) and Logistics (Belt drives → Running gear). The batch 3 explore note updates after the director's pick.
- **Art:** one concept sheet per list (4 lines, 3 arms) at the iso camera, plus the Stamp, the Fitter and the Parts bin.

## 6. Systems' check (12-03): the numbers hold
Systems' table: `wt-systems/reports/explore/Systems - Logistics redesign check v01.md`. **Drag chain + Jib keep every number 1:1.**
- **A Drag chain:** yes on all counts (one lane, ~3 items per tile, side feeds land mid-tile).
- **B Sled rail:** keeps the numbers only at one sled per item, 0.34 tile apart. It looks crowded and reads like a train. This weakens B as runner-up.
- **C Hook line:** free crossing is a **no**. A crossing holds one item and the lanes take turns; that is the routing puzzle. C is out unless it keeps that rule.
- **D Steam tube:** keeps the numbers but hides jams (a stalled belt is cleared by hand with E) and item colours. It would need windows, or a puff where it stalls.
- **Arms:** today's inserter is a 180° swing, reach 1, 0.9 s round trip, so **Jib** and Rocker are 1:1. **Pushrod** takes from a chest only with a grip head (the grip-from-behind rule).
- **Stamp:** same rate (2 s per ore, holds 6, big ×3). The twin rule is unchanged.
- **Fitter, Parts bin** (it also holds ore and bars) **and Cog** are renames only.
- **Fixed from Systems' 2 flags (PROPOSED):** Long jib → **Quick jib**; the tech "Chain drives" → **Running gear**. Also Deep drilling → **Deep stamping**.
