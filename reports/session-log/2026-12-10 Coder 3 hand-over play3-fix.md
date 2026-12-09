# Coder 3 hand-over: play3-fix (2026-12-10)

Branch coder3/play3-fix. The work is in 0ba12861; this note sits on top of it. Off the trunk with START-1b. Not merged.

## Done
1. **Build view = third person sight** (`ring1_build_sight 1`). BuildSight.cs reads the live third-person fog (r0 = 40%, r1 = 95% fogged). In the build view a fog-coloured sheet (Resources/Ring1/SightCover.shader) covers everything past r1 from the player. The HudAlt icons and labels past r1 are hidden too.
   - Stills: reports/playtest/2026-12-10_play3fix/build0.png (before) and build1.png (after).
   - Note: with ring1_look_wash 1 the build view is nearly all fog anyway (exp2 fog counts from the camera, which sits 30 m back). That is a LOOK tuning job.
2. **Gun out: click opens a building** (`ring1_gun_click_open 1`). A left click on a building in reach opens its window when right mouse is not held and no raider is within `ring1_gun_open_raider_m` (10 m). On that frame the shot and the bash are swallowed. Otherwise left click fires as before.
3. **One placing rule** (`ring1_place_cold 1`, ships ON), in ColdRule.cs.
   - Anything can be placed anywhere: Builder.Check skips the circle, field and turret-home rules.
   - Machines (Machine, Inserter, Assembler, Lab) run only while Heat.HotAt their centre. Power.At returns 0, Running reads false, and they give no heat number.
   - Cold = stopped, not broken. ColdLook shows it on the machine: dark plus frost tint, no emission, lights, particles or smoke. Knobs: ring1_cold_dark, ring1_cold_frost.
   - Passive in the cold: chests, walls, belts (need no power today), turrets, stoves, burners.
4. **Stacks:** raw stack sizes ore/coal/wood/scrap 10, bars 20, behind a knob. `ring1_stacks_v2` (ships 0) switches to inv1_stack_*_v2: raw 10, bar 20, belt 20, clip 5, small 1, other 10. Recommend 1 for the play.
5. **down_clip_drop is OFF under the zero start (Lead call).**

## Tests
- Play3FixTests: 7 tests.
- 8 old-rule tests pin ring1_place_cold 0: Inv1, Play2 Item3, R11, three R13 mast tests, R6b, Tur1 home circle, and WeatherSleepFactory (in its SetUp).
- The affected classes pass 66/66. The full suite was not re-run after the pins (before them: 596/609, with the 12 failures all old-rule tests).

## Stills tool
`-executeMethod GrandEngine.Look.Play3Tools.Stills`, batch. It writes third/build0/build1/cold.png.

## START-1 assumptions that break under place_cold
- Ring1Visits.IsHome / HomeVisits (within BaseM of HomeHeatPos) gate the turret unlock and HEAVY-1. A base elsewhere gets neither.
- Ring1Heavy goes for HomeHeatPos.
- The home stove, bunk, dying fire and hopper are fixed at home.
- A field drill now needs a field burner: this changes the slice economy and the BuildThuCheck bot route. Do a QA run before the play.
