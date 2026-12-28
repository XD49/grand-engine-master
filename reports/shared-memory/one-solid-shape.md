---
name: one-solid-shape
description: 28 Dec DECIDED - every wreck/landmark piece has ONE solid shape made from the drawn model that all systems read; fixed spawn order; start check counts mismatches
metadata:
  type: project
---

**28 Dec DECIDED (director, "Agree").** He asked: "is there away to make it not buggy.. i think maybe it is the medthod... can we recheck how we spawn and think of the hull and how other stuffs react to it ?" after sticks ended under the black lanes and machines walked through snow and hull.

The method he agreed to:
- One solid shape per wreck piece, made from the drawn model: what he sees is what is solid.
- Everything reads that one shape: player body, wood, machine paths and bodies, snow, heat, roof rule, camera.
- Fixed spawn order: land, wreck with its solid, snow and black lanes pressed onto it, wood and loot dropped onto what is really there, machines' map built last from the same solids.
- A start check counts anything resting under a drawn face or inside a solid, as a number in the log before he plays.

**Why:** each system had its own idea of where the hull is (drawn model, hand-made colliders, soot sheets with nothing under them, the machines' closed-cell map), and every bug was two of them disagreeing; patches fixed one pair at a time.

**How to apply:** no more per-system hull patches. Any new landmark (daughters, towers, rebel bases) follows the same rule. It must not change anything he has played and liked ([[liked-is-locked]], [[wood-is-physical-no-snap]]). Built by Coder 3 as HULL-NIGHT-BUGS-1 on survival/sleeper-1 behind one switch.

**28 Dec, same talk (director):** "how ever I still want the wreck to be procedule so other spawn never is the same". Hard requirement: the solid belongs to each wreck PIECE; the seed lays pieces out differently each time and solids, snow, black lanes, wood, loot and the machines map follow any layout. Proof on seeds 2 and 3 too.

**28 Dec DECIDED (director, "1.3 times"):** every wreck hull piece is 1.3 times its present size (Lead aim: about 4 m wide and 3 m high inside). One scale number per piece, applied before the solid is made; built with the one-solid-shape work behind the same switch. Realism is not the yardstick for the hull ([[realistic-world-free-player]]). The start fire heat must still reach him in the first hull.

**28 Dec (director):** "dont need to keep the switch.. just change it" -> the one-solid-shape method and the 1.3 size are built directly with no off switch; replaced patches are deleted. Going back = the commit before the change (3882b266b or later).

**28 Dec, Coder 3 stopped and reported (page reports/sleeper1/HULL-METHOD-1.md, sleeper-1 c1ca82982):** the method on the OLD model costs about 7 days and is mostly thrown away. Facts: the crash is ONE fixed model (CrashSite_v02), the seed only picks where it stands and its turn; fire places, bench and wake spot are an LD plan in metres for that one layout. A seed-made layout and 1.3 both move the fires and the night walk he LOCKED. Hull parts already use their drawn mesh as solid; the bugs are five readers that do not (soot, wood rest rule, machine cells, machine body, machine feet, drawn bank over its COL_). Lead ruling: gap mends on the old model now; piece rule + seed layout + 1.3 are built on Art hauler pieces, after the director has answered the conflict with the locked night.

**28 Dec DECIDED (director):** "yes move and judge the new work... but have it create similar experience.." and "yes on art pieces": the crash becomes seed-made and 1.3 on Art hauler pieces; the fires may move, but the new layout must give a similar night (walk between long fires, start fire in the first hull lee). He judges it again. Coder 3 writes the layout rule as ranges measured from the played layout before building.

**28 Dec DECIDED (director): "No, steel protects"** - a machine may not bite him through a hull wall or any wreck solid; it must come round through an opening. Lead condition: machines must be able to reach him inside a hull through its openings, so the hull is cover and never a box where nothing can hurt him. Applies to every later solid (daughters, towers, his own walls).

**28 Dec DECIDED (director, "full rebuild.."):** the FULL crash rebuild is approved at about 14 days of Coder 3: seed-made layout from Art's hauler pieces at 1.3, one solid shape per piece, the crash shapes the land, one pass order (land, crash cuts land, pieces settle, snow drifts, wood and loot, machines' map last), wind tied to the crash's turn so every seed gives seed 1's walk. The smaller version (bigger hulls at fixed places only) was offered and not taken. Built on survival/crash-rebuild-1; sleeper-1 stays playable meanwhile. He judges the night again afterwards.
