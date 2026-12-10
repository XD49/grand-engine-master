# Coder 3 - MOVE-LOAD (wind and carried load slow the walk) - 2026-12-11

Branch `survival/moveload`, cut from trunk 840748fb. Video: `reports/playtest/2026-12-11_moveload/moveload_wind_15ms_and_load.mp4` (one take per part, 10 frames a second of real time, plays at real speed, 71 s).

## Cons first
1. **The log and three branches weigh 3.2 kg, so the load does nothing in the video.** The fire pieces' masses (Coder 4's settings: log 2 kg, branch 0.4 kg, twig 0.05 kg, plus the water in them) are under the 10 kg free load. The hands hold 4 pieces, so the fire scene can never reach the load curve. The load rule is tested (40 kg gives x0.625 on the real body) but nothing in the game carries more than 10 kg yet. A real fire log is 3-10 kg; raising the masses is Coder 4's call or yours.
2. **No legs in the video.** Survival_Fire's body is the grey capsule, so the step cadence can't be seen there. The cadence reads the body's real speed (BodyRig `Walker.Speed`), the same path the snow slow uses, so wind and load feed it with no new code. I did not film it on the animated body.
3. **No lean into the wind.** The capsule and OneRig have nothing cheap to tilt, so I skipped it as the brief allowed.
4. **Only the player feels the wind.** `Walker.Wind` is set by SnowRig for the player only. Other walkers (the tall walker, raiders later) keep zero wind, so their old speeds stand.
5. **The wind at the body is not the weather number.** It grows with height and drops with shelter (Felt.Wind). On the 20 m test line, a steady 16 m/s open wind gave 11-15 m/s at the body, and the factor moved between x0.70 and x0.85 along the way. That is the real field, but the HUD's wind number and the weather name won't match it exactly.
6. **The floor never makes you faster than the snow alone.** The total is `max(snow x wind x load, min(snow, 0.12))`. With still air and no load the speed is exactly the old one, even in snow deep enough to go under x0.12. A 0.12 floor alone would have lifted the deepest-snow speeds, so I chose this; say if you wanted a plain floor.
7. **The HUD line sits on the existing top-right line** (after "snow here X cm on Y cm crust"). That line is getting long at 1280 px.
8. **Sprint blocks are hard cutoffs** at 18 m/s headwind and over 30 kg, as briefed. In a gusty wind, run can switch on and off near 18.

## What it does
- **Settings.** `MoveSettings.windLoad` (`WindLoadRules`) holds:
  - headwind points (5,1) (10,0.9) (15,0.7) (20,0.45) (25,0.3);
  - tailwind (5,1) (15,1.05);
  - load (10,1) (30,0.75) (50,0.5);
  - noRunHeadwindMs 18, noRunKg 30, floor 0.12.
  The curves go through every point. Wind uses a smooth monotone cubic (Fritsch-Carlson, no overshoot, flat past the ends); load uses straight lines, as briefed.
- **Wind.** Only the part along the walking direction counts. A crosswind gives x1.00, and the tailwind never goes over x1.05. The wind is the local wind at the body: SnowRig sets `Walker.Wind = WindToward * Now.WindMs` each frame. Shelter counts: `ShelterAt` casts rays upwind against the ground and the wall, so a snow wall or a pit already shelters you.
- **Load.** `Walker.SetLoad(key, kg)` and `Walker.CarriedKg` (the sum). Any system adds its own share. FireRig sets its hands' kg (wood plus the water in it) every frame.
- **Combined.** MoveBody multiplies snow x wind x load into the top speed, the effort and `SpeedShare`. Run is blocked at a headwind of 18 m/s or more, or with more than 30 kg.
- **HUD.** "snow x0.72 wind x0.71 load x1.00" on the snow HUD line, from `Walker.MoveNote`.

## Video (Survival_Fire, a line of 15-45 cm loose snow 15 m from the dead tree, 15.0 m/s at the body at the start)
- **Empty hands into the wind:** 0.80-0.91 m/s (snow x0.72, wind x0.71-0.80). **Back with it:** 1.39 m/s (snow x0.87 in its own track, wind x1.05).
- **Log + 3 branches (3.2 kg),** on fresh snow 3 m to the side: into the wind 0.90-1.05 m/s (snow x0.79-0.83, wind x0.71-0.85), back 1.44-1.47 m/s. Load x1.00 throughout (con 1).
- **Tool:** menu "Survival/MOVE-LOAD video (wind + load walk)" (`FireScene/Editor/MoveLoadVideo.cs`). It puts the fire scene's wind settings back when it ends.

## Tests (`Move/Tests/MoveLoadTests.cs`, 7)
- Each curve at its points; smooth (no kink) and never faster into a stronger wind.
- Tailwind never over x1.05.
- Headwind, tailwind, crosswind and 45 degrees.
- The load points and the cap.
- The product and the floor (and that the floor never lifts you over the snow alone).
- The real MoveBody on 30 cm of snow: still air and no load give exactly the snow speed; 15 m/s headwind and 40 kg give snow x 0.7 x 0.625; back to the old speed after.
- No run at 18 m/s headwind (still a run at 17.5 or with 18 behind) or over 30 kg.

CrustWalk tests are unchanged.
