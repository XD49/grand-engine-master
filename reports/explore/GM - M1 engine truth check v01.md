> **SUPERSEDED 12-04 (brief 11 C11):** the M1 engine is now Engine v03b Open Bore. See `GM - M1 engine truth check v02.md`.

# M1 engine truth check v01: World Book ch3 vs grey box v07

**Grand Mechanist, 2026-12-04.** This is the GM's NOW job (M1 road map da6417f).
- **The M1 engine** is grey box **v07** (director, 12-04).
- **The build file:** LD `LD_EngineGB_s0_row73_v07c.fbx`, made of outline v12, Gasket v07, trays v05c, lever box v02, Inspection Port v01 and the flywheel drive. It has 0 clashes.
- **Checked against:** World Book ch3 and the road map's M1 engine list.
- **Rule:** findings are flagged, not fixed silently. One ch3 note added (T2).

| # | Where | Finding | Who | Fix |
|---|---|---|---|---|
| **T1** | Road map §1 and §3 | The road map's M1 engine says **"grey box v05** (stairs 3.0 m, deck 7×3, Lectern 0.55 m back, flywheel 1.25×)". The director now says v07, and the LD build file is v07c. | Home Lead | Update the road map to v07c. Confirm the v05 changes (stairs 3.0, deck 7×3, Lectern back 0.55, flywheel 1.25×) are in v07c or still to do |
| **T2** | ch3 §4 "0. Ruin" | The row describes the **Open Bore** ruin (three cuts choked, the south engine frozen in its open cut). **v07 has no open cuts**, so the M1 ruin is shown by light, colour and sound only (road map §3: "G, emissive + light only"). | GM | **Done:** an M1 note added to the row. The Open Bore ruin stays the look target, pending the director's ruin v05 call |
| **T3** | ch3 §1 "Bar openings" | It says "as built in grey box **v08**", but M1 is v07. | LD / home Lead | Are the 3 openings at x −3/0/+3 in v07c? If not, M1 has which bar openings? |
| **T4** | ch3 §1 "Intake" | It says "trays **v06**", while v07c is built from **trays v05c**. | LD | Say which tray version is in M1. GM updates ch3 to match |
| **T5** | ch3 §3 corner towers | ch3 says "not in the grey box". Art's `ART_EngineGreyBox_v07` has tower height options (t195 / t213 / t232 / t251; t251 ties to the crown top at 25.075 m), but **LD v07c has no towers**. | Lead / LD | Do the towers ship in M1 (and at which height option), or are they after M1? |
| **T6** | ch3 §1 intake + shelf | Says "filled by hand, belt or inserter", "picked by inserter". | — | **Matches M1** (the Inserter stays; the Turntable comes after M1, director 12-04) |
| **T7** | ch3 Shipping, Lectern, REV view | Lever, needle = heat, the REV view and the beam at ~1.6 s. | — | Matches the road map's M1 engine list (Lectern lever box v02, REV camera R1 v2 and the x-ray) |

## Notes
- **T2 and ruin v05:** the director wants to see ruin v05 (Open Bore) before parking it. So for now **the Open Bore is the look target, not the M1 build**. If the director keeps it, the Open Bore becomes a post-M1 engine rebuild.
- **Names on the v07 parts** are all Locked (see `GM - M1 on-screen names v01.md` §4).
