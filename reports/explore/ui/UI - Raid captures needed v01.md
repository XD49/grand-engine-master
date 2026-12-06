# UI Designer: raid captures needed (for Coder 1, via the Lead), 6 Dec
**Why:** the raid after-frame (Normal HUD after v01, frame 3) only covers "no raider in view yet". To make the keep/cut call for the real fight I need the moments below on real captures. I will not invent them.

**Format:** same as the 03-01 set: 2048x960, the main third-person view, engine lit, and a state line per frame in the .txt. To that state line, please add: `hp`, `ammo/carried`, `raiders in view`, `nearest raider m`, `threat side`, `power stroke state`, `knocked down`.

Please capture each moment once, as the game shows it today, even if it shows nothing. A frame showing nothing is a useful answer too.

| # | Moment | Why I need it |
|---|---|---|
| R1 | Raid starts, raiders still off screen, **one from the side** and **one from behind** | The threat edge arrow: where it sits, its size, and whether it hits the hotbar band or the ring |
| R2 | Raiders **in view at about 20 m** (before firing) | How raiders read against the HUD; any marker over them |
| R3 | **Firing and hitting** a raider at 10-15 m (the frame of the hit) | The hit marker at the crosshair and any damage numbers |
| R4 | A **kill** | Any kill feedback |
| R5 | **The player is hit** (health cells drop) | Damage flash / vignette; which side the hit came from |
| R6 | **Knocked down** (the knockdown is merged, 162d2b3f) | What the knockdown shows, and how you get up |
| R7 | **Low ammo**, **reloading**, **out of ammo** (3 frames) | The ammo plate states |
| R8 | **Break-in**: a raider reaches a building, tray or the engine and does damage or steals (Knocker sack) | What warns the player that the base is being hit while they look elsewhere |
| R9 | **Power Stroke**: ready / in use / cooling down (3 frames) | Where its state lives today |
| R10 | **Knocker charge tell** (0.6 s, three knocks) | To check there is **no** HUD flare on it (lock of-ui-wb-hud-items), only sound + body |
| R11 | **Raid with the engine starving** (coal low during the fight) | Whether the small ring + starving alert reads in a fight |
| R12 | **Raid ends** (last raider down) | What the end shows; the hint and banner rules (#41: no raid banner) |

**Nice to have:** a 10-20 s screen recording of one full raid. That would let me check timing: how long each part stays up, and whether anything flickers.

Checked against locks: #41 (no raid banner), of-ui-wb-hud-items (no flare on the Knocker tell), sys-fight-numbers-v1 (fight ranges 5-15 m, used for the R2/R3 distances), main POV third person.
