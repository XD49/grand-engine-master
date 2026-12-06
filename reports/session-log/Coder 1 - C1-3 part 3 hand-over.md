# Coder 1 - C1-3 part 3 hand-over (Mon 7 Dec)

Branch coder1/m1v2-belts, code commit ca8dd8eb (on 48c96c97). Not compiled here (home PC, no Unity): PC1 compiles and runs the tests.

| Done-list line | Proof |
|---|---|
| Placing/removing a belt rebuilds only the lines it touches | Belts.cs:291 Dirty(b), :409 RebuildLocal; Grid Register/Unregister/Turn/Wreck/Repair call Dirty(b). Tests: Part3Tests:51, :102 (same lines as a full rebuild, far line same object, 0 fallbacks) |
| Belt tiles instanced, not one object each | BeltDraw.cs:58 (16x16 chunks, rebuilt only where marked); BeltTile.Make spawns no view. Test Part3Tests:132 |
| One central view pass for awake, on-screen machines | BeltDraw.cs:10 ViewCull; Views.cs:125 DrawAll skips out-of-sight views, asleep ones looked at every 8th frame; EngineView Always. Grid.cs:218 frame order. Test Part3Tests:168 |
| Items in three distance tiers, only lines near the view | Belts.cs:495 Put, :514 Collect (near item_near_m 20 cube+shadow, mid flat quad no shadow, far none; lines out of view skipped). Test Part3Tests:196 |
| fog_far_m 60 = fog + far tier; build view own value | IsoCamera.cs:50 FogFar, :57 Fog (linear render fog, background colour, farClip = end+5); knobs fog_far_m 60, fog_far_build_m 90, fog_start_frac 0.35. Test Part3Tests:225 |
| build_cam_pitch presets 90/60/35 on a key, default 90 | P key (K.Tilt), IsoCamera.cs:42 NextPitch, :239; yaw still quarter turns. In.GroundUnder (cursor, placement, ore label all use it). Test Part3Tests:244 |
| Old tests updated, not deleted | SimTests view test uses a chest (belts have no view); FreshStatics turns ViewCull off |

Not verified (needs PC1 / play):
- compile + all tests; the 20x map target (step < 4 ms, 60 fps) - run StressRun.
- URP fog in builds: fog shader variants may be stripped (Graphics settings) - not my file.
- Asleep views refresh every 8th frame: a lerping animation on an asleep machine runs slower; a change the sim makes without a wake shows within 8 frames.
- WallView (Coder 2) untouched; it is culled like any view.
