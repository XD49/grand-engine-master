# PH_ShepherdCrane_s0_v12_mecha_8plates (2 Jan 2027, Art 2, SHEPHERD-25)

v12 = v11b with new ANIMATION. Same body mesh, same clip names, same frame numbers. Use this file, not v11b.
Built by `reports/art/enemy-concept-1/tools/crane_rig12.py`. Numbers for the game: `reports/art/enemy-concept-1/tools/crane_rig12_combo.json` (new key `v12`).

Changed since v11b:
- WALK SPEED. `WalkHeavy` (402 to 570) now covers 1.6 m a step (was 0.9 m), same 3.5 s a step. The clip has no root motion: move the root at **0.457 m/s** (was 0.257) or the feet slide.
- WEIGHT. In the walk the body starts down 0.45 s before the foot lands and is deepest 0.22 s after; body lean, arm and staff, smoke stack follow 0.09, 0.18 and 0.26 s behind the hips. On every hammer blow: staff at once, lean 0.05 s, hips 0.11 s, censer 0.12 s, stack 0.18 s, with a small rebound.
- HAMMER FOLLOW-THROUGH. Where the staff swings free (`State1_PlantAttack` from the wind-up to the hit, `PullOut` from frame 1086, the heave in `WalkHeavy`) the heavy end follows the old move on a soft spring (0.95 Hz, damping 0.22): late to start, fast to catch up. The body leans against it. HIT frames did not move (711, 811, 956).
- `Stack_WalkDrive` now has rotation keys (it rocks).
- CHARGED DROP. `State2_ChargeHaul` is one pull that gets slower toward the top; tremble and lean-back grow with height; `State2_ChargeHold` quivers (five shakes, still loops); let go and HIT frames unchanged (936, 956).
- TWO WAYS TO SHOW THE CHARGE, both in the file, both children of `Weight`. The director picks; delete the other (or keep both).
  - A: `Weight_Spinner` (72 triangles, material `M_Crane_Cable`). Spins round the staff: 0 to 2 turns a second over the haul, 2 turns a second in the hold, runs out after the hit. It turns 900 degrees in the hold; the shape repeats every 90, so the hold still loops. Rotation is keyed on every frame (Euler, many full turns).
  - B: `Weight_ChargeGlow` (96 triangles, eight slots), material `M_Crane_ChargeGlow` (emissive, colour as the core). The FBX does not carry the brightness: drive the emission from `v12.charge_show.b_glow.curve` in the json ([fbx frame, 0 to 1.8]; 1 = full charge, 1.8 = flash at the hit).
- 39 objects, 10,338 triangles (v11b: 37 and 10,170). Not opened in Unity.

Below: the v11b note, still true for everything else.

# PH_ShepherdCrane_s0_v11b_mecha_8plates (2 Jan 2027, SHEPHERD-23b)

v11b = v11 + what the Lead ordered after v11. SAME clip names and frame numbers as v11. Use this file, not v11.

Changed since v11:
- HOIST CABLE: three new objects, children of `Crane`: `Cable_Hoist_Run` (shoulder winch to the staff top), `Cable_Hoist_Drop_A` and `Cable_Hoist_Drop_B` (staff top to the weight, bent at the middle when slack). Each is a 1 m bar, 12 triangles; its SCALE Y is animated, so scale curves must be imported. Material `M_Crane_Cable` (plain dark, no texture).
- `FX_Staff_Ground`: new empty, child of `Staff`, where the planted staff meets the snow. Ground effects of all three hits go here.
- Normal drop: the staff is driven in 14 cm (was 8) and the body jolt is harder. The anvil presses into the snow.
- PullOut: one move from the ground to the back, slow to start and slow to stop; softer landing bounce. Same frames.
- 37 objects, 10,170 triangles (was 33 and 10,134). Not opened in Unity.

Below: the v11 note, still true for everything else.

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
