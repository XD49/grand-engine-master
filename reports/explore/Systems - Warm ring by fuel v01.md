# Warm ring by fuel v01 (Systems)
Systems, Sun 6 Dec 2026. **Numbers for the director's locked rules** (Locked 2026-12-06 systems-cold-shrink, which replaces world rule 6). PROPOSAL until the Lead locks the numbers.

**His four rules:**
1. The fuel type sets the build area.
2. Two fuels mixed = their average.
3. Cold = the area drifts down by itself.
4. Cold long enough = zero, and the whole Engine freezes.

Coal stays inside the Engine, and hand-mined coal can always jump-start it.

## 1. Radius per fuel
**R = fuel radius × (1 + 0.3 × stage).** With coal this gives exactly the locked radial-heat ladder: 50 / 65 / 80 / 95 / 110 m.

| Fuel (tier) | Fuel radius (stage 0) | When |
|---|---|---|
| **Coal** (1) | **50 m** | M1 (the only fuel) |
| Pressed coal (2) | 80 m | Side 1 ~3:00 (M2) |
| Pitch blend (3) | 110 m | Side 2 |
| Crater fuel (4) | 140 m | Later (Locked sys-nest, the Warm Crater) |

- In M1 you only ever see coal's 50-80 m. The rule shows in the tooltip on the fuel glass: "Coal: warmth 50 m".
- **Knobs:** `fuel_r_coal` 50, `fuel_r_pressed` 80, `fuel_r_pitch` 110, `fuel_r_crater` 140, `ring_stage_mult` 0.3.

## 2. What "average" means
The **target** and the **movement** are two separate parts.
- **Target** (rules 1 + 2) = the average fuel radius of what's **in the fuel chamber now**, by count. For example, 6 coal + 6 pressed coal = (50 + 80) / 2 = 65 m × the stage multiplier. **A cold Engine's target is 0.**
- **Movement** (rules 3 + 4): R rises toward the target at **2 m/s** (the locked roll-out speed; the first wake keeps its locked ~5 s roll-out). It falls at a fixed **R_full / 300 s**, so from COLD to zero always takes **5 min**, whatever the stage.
- **How this differs from the Lead's reading** (a pure time-average over a window, with cold counting as 0): that falls the same way, but it also *rises* over 5 min. Every wake and every recovery would crawl, and the locked 2 m/s roll-out would break. So the fall carries the director's "slowly moves down by itself", and the rise stays the locked look. The pain is in the fall, the coal and the raids (§4).

## 3. Cold: what freezes, and when
- **COLD** = the 300 s COLD timer hit 0 (no ship), or the chamber ran dry. The fire is out. **Coal left in the chamber stays there; it doesn't burn while cold.**
- **The ring falls** at R_full/300 per s (stage 0: 0.17 m/s). As the edge passes a building, that building **freezes**: it stops, keeps its items and hp, and is never destroyed. This includes drills, belts, inserters and **turrets**: a frozen turret doesn't fire. Nothing can be placed past the edge.
- **Inside the ring:** the factory runs at 50% (locked A1).
- **At zero, FULL FREEZE:**
  - every building stops: the factory at 0%, and the turrets and the wall's gates are dead;
  - the lever won't rev;
  - only an **ember zone of 4 m** round the Engine stays warm, while there is coal in the chamber.
- **"Everyone could die," in M1:** the Master is alone, so it's his body.
  - Outside the ring while COLD he loses **4 hp/s with no regen** (as coded).
  - At zero that means everywhere but the ember zone: 25 s outside = down.
  - The Hands come later (S3). When they do, a Hand outside the ring stops working and dies after 60 s of cold. That's for M5+, not M1.

## 4. The jump start from zero (always possible, always hurts)
- **You need:** ≥ **8 coal in the chamber** (`ignite_min_load` 8). Then a **hand crank of 15-20 s** from zero; a stall in the rhythm restarts it. A crank from COLD with the ring above 0 stays at today's 8-12 s. Then a ship.
- **Where the coal comes from:**
  - whatever is still in the chamber (Siphons never take from it: `siphon_skip_hopper`);
  - otherwise hand-mining at the **starter coal seam** (~15-25 m out): 0.8 s a strike, plus the walk.
- **The no-dead-save guard:** the starter seam never runs dry for hand-mining (`seam_hand_infinite` 1). Drills still empty it as normal.
- **What it costs:**
  - 8 coal ≈ 15 s out in the cold ≈ **60 hp**;
  - + the 15-20 s crank;
  - + the ship;
  - then the ring rolls out at 2 m/s (stage 0: 25 s to full), and the frozen buildings thaw as the edge passes;
  - all of it while the raid clock runs and the turrets are dead.
- **Total:** ~1:30 of nothing, plus everything stolen meanwhile. It hurts, and it never ends the game.

## 5. Against what's coded (coder1/m1-cold-rules) and the Ground Shaft
| Rule | Call |
|---|---|
| The 300 s COLD timer, running in raids | **KEEP** |
| ×4 drain under a Kindler cling | **KEEP** |
| 4 hp/s, no regen, outside the ring while COLD | **KEEP.** "The ring" is now the shrinking one; at zero it's everywhere but the 4 m ember zone |
| `cold_power` 0.5 inside the ring | **KEEP**; **0 at full freeze** |
| **Ground Shaft** | **CHANGE:** a shaft carries warmth along its length × (R / R_full), so it shrinks with the ring. At zero every shaft is frozen |

## 6. First-timer check: cold at ~15, recovers
| Min | What happens |
|---|---|
| 14:00 | The last ship. He walks out to put a drill at the iron (S1.8) |
| 19:00 | The COLD timer hits 0. He doesn't notice: the HUD ring turns ice blue. The ring starts falling at 0.17 m/s |
| 19:30 | The edge passes his drill line at ~45 m. It freezes |
| 20:00 | **Raid 2** hits a half-speed yard. He fights; ~40 coal is stolen from the heaps; 5 coal is still in the chamber |
| 21:30 | The raid ends. The ring is at ~35 m. He hand-mines 3 coal at the seam (inside the ring: no cold damage) |
| 21:50 | He cranks (12 s, one stall), then ships at 22:10. The COLD timer is full again, and the ring rolls back out to 50 m in ~8 s. The drills thaw |
| **Cost** | ~3 min at half speed, the drill line dead for 2.5 min, ~40 coal. **Hurt, not wiped** |
| *Worst case* | He ignores it until 24:00: **full freeze**. 8 coal from the seam out in the cold (−60 hp), a 15-20 s crank, the ring back in 25 s. Total ~1:30 dead, ~6 min of output lost. Still alive |

## 7. Clashes with locks
1. **Radial heat, option B** (50 / 65 / 80 / 95 / 110 by stage): **no clash in numbers.** R = fuel × (1 + 0.3 × stage) reproduces it for coal. But "stage sets R" becomes "fuel sets R, and the stage multiplies it". **Lead call: keep the stage multiplier?** My M1-11 uses the stage-end ring growth as the only stage reward.
2. **Heat carry-over A1** ("a cold engine = half-speed factory; a power cut only once the jump start exists"): the full freeze is that power cut, and §4 is that jump start. **Consistent**, as long as both ship together.
3. **coder-integrity-0** (integrity 0 = the engine goes dark, everything stops, mend by hand-feeding + a ship): a second "everything stops" state. **Not a clash.** Suggestion: the full freeze uses the same dark code path (`Power.Dark`) with an ice look, so there's one stop state to build.
4. **The frost look (art-frozen-ground v04):** first-fire roll-out ~5 s, faces at 2 m/s. **Kept.** The new part is only the fall, at 0.17 m/s (stage 0).
5. **World rule 6** (look-only frost): **replaced by the director 12-06.** Nothing left.

**No card needed**, unless the Lead wants the stage multiplier (clash 1) on the board. Everything else is the director's rules plus these numbers.
