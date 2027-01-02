# PH_ShepherdCrane_s0_v11_mecha_8plates (2 Jan 2027, Art 2, SHEPHERD-23)

The approved v06 body (same mesh, names, pivots and tree as v10; 33 objects, 10,134 triangles) with the HAMMER strikes built on the old clips.
v10's Ground_ clips (raise the whole staff and slam it) are NOT in this file: the director rejected that reading.

Built by `reports/art/enemy-concept-1/tools/crane_rig11.py`. Numbers for the game: `reports/art/enemy-concept-1/tools/crane_rig11_combo.json`.

| Clip | Frames | What |
|---|---|---|
| Stand .. WalkHeavy | 0 to 570 | unchanged from v06 / v10 |
| State1_PlantAttack | 571 to 760 | STATE 1 WALKING FORM attack. Old WindUp + SwingPlant. HIT on 711. The weight runs down the staff and lands on 730. Ends in state 2 |
| State2_DropLoop | 761 to 825 | STATE 2 WAKING FORM. One normal drop, loops. Let go 799, HIT 811 |
| State2_ChargeHaul | 826 to 904 | the weight is hauled to the top of the staff |
| State2_ChargeHold | 905 to 935 | held at the top, trembling. Loops, so the game can stretch the charge |
| State2_ChargeDrop | 936 to 1004 | let go 936, HIT 956 (the big blast), then stuck |
| State2_ChargeToLoop | 1005 to 1049 | the arm hauls the staff back up 42 cm; ends on the DropLoop pose |
| PullOut | 1050 to 1200 | from the DropLoop pose: wrenched out (free at 1086), swung onto the back (lands 1156), one step; ends on WalkHeavy's first frame |

Chain with no jump: WalkHeavy -> State1_PlantAttack -> State2_DropLoop (any number) -> ChargeHaul -> ChargeHold -> ChargeDrop -> ChargeToLoop -> DropLoop ... -> PullOut -> WalkHeavy.

The staff foot stands 1.56 m to the machine's right and 1.81 m forward of the root for every hit.
Not in the file: a cable from the winch to the weight. Not opened in Unity.
