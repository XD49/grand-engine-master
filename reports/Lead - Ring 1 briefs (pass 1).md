# Ring 1, pass 1 "whole and ugly": briefs for Coder 1, Coder 2 and QA

Written by the Lead, Wed 9 Dec 2026. The director approved the start on 9 Dec 00:09 ("yes start"). This page turns the approved week plan into jobs. It serves ROADMAP item: the ring 1 exploration (week plan 11-18 Dec, started two days early).

## Read first, everyone
1. `reports/Lead - Week plan 11-18 Dec (draft).md` (APPROVED): the ten steps, the jobs table, the cut list.
2. `reports/Lead - Ring 1 mechanics (draft).md`: every number. It wins where numbers differ. Section 8 = the enemy rules, section 14 = the feedback table (job F1).
3. `reports/Lead - Ring 1 player walkthrough (draft).md`: the 28 player actions; jobs R10 to R14 come from it.

## Where the work lives
- Trunk for this work: branch `explore/frontier-ring1`, cut from main at tag `pre-ring1-main`. **Main is not touched. Nothing merges to main.**
- Each coder works on its own job branches cut from `explore/frontier-ring1`: `coder1/ring1-<job>`, `coder2/ring1-<job>`. Push, report the tip with `git rev-parse`; the Lead merges into `explore/frontier-ring1`. Pull the explore branch before each new job.
- Everything new sits behind one knob, `ring1_on` (1 on this branch), and every number is a knob in knobs.csv with the value from the mechanics sheet. No number typed in code.

## Rules for pass 1
- **Whole before good.** Each job at its smallest working size: grey boxes, today's models and sounds, placeholder text. No polish, no refactors, no speed work, no new art or sound, nothing outside the ten steps.
- **Cap:** one job = one working session and about 300 added lines. Over the cap: stop, push what works, report what is cut. A job is cut smaller, never extended.
- **Build rule 1 (approved):** no behaviour may ask what a thing is; only what it gives off and what it reacts to. Heat lives in ONE shared field over the world (use and extend the existing Warmth/Heat field; do not add a second one). The player's warmth, the enemies and the visits all read that field. An enemy has no list of machine kinds: it reads heat and "is a building".
- **Build rule 2 (approved by the director, Wed 9 Dec):** every thing that can fight or be hit has a side (a small `Side` value: ours, raiders; more later). Choosing a target and dealing damage go through ONE shared routine for all: the player, the turret, the enemy and buildings. Nothing is written as "raider hits player". Ring 1 has two sides only. Coder 2 builds the routine in R6 (the enemy job); the pistol and the turret are moved onto it there, at the smallest size that works. Coder 1: buildings carry the side of who placed them.
- **F1 feedback** rides with each job: the row of the feedback table for your mechanic, at mockup level (a bar, a number, a plain shape, a reused sound).
- Each job: compile, the suite stays green (tests that assert old M1 rules may be switched by `ring1_on`, never deleted), one new test per mechanic rule, a Play check, a short hand-over in `reports/session-log/`, screenshots in `reports/playtest/`.
- Coder 1 on the home PC: check isPlaying before any recompile; hands off the editor while the director plays. Run tests with the craft-tile cache fix in mind (PF-6/7 note).
- Files: Coder 1 owns the shared files (Factory, Builder, Hud*, GameState, Grid, OrePatches, Craft, knobs layout). Coder 2 owns Fight.cs, Warmth.cs, the enemy and turret files, and new files for its jobs. Need a change in the other's file: ask the Lead, or keep it to a few lines and name it in the hand-over.

## Coder 1 (home PC), in this order
| Job | Smallest working size |
|---|---|
| R1 | `ring1_on` start: a small warm base (bunk warm spot placeholder, home heat source, scrap pile inside the warm area); NO ore inside; one ore field with centre 80 m out, big enough for 4 to 6 drills, and a coal seam at the field (R11). Old four-side patches off under the knob. |
| R3 | Hand mining: hold 3 s for one ore; the sack holds 10; count on screen (7/10). On death the sack stays where you fell (Coder 2 calls your drop function from R2). |
| R12 | Hand making menu from the scrap pile: first tools, heater II recipe, sledge, field burner, belt, drill; a recipe appears when its material is first held; 8 pockets. Reuse the pack and craft grid, do not build a new window system. |
| R10 | The receiving hopper at the base: sack, sledge and belt all empty into it; a belt carries on to the smelter. |
| R4 | The sledge: 60 ore, 50% walk speed, no running, 1 s unhook, 2 s per ore to fill, costs 30 ore; gives no heat. Cut-list fallback: a bigger sack that slows the walk. |
| R11 | Fuel as the clock: the home heat source burns coal with a fuel needle; a coal drill at the seam feeds the ore drills by a short belt. |
| R7 | Many drills on the field; belts at half speed and 4 ore a tile, price shown while dragging. |
| R13 | Field mast: the build view works only inside its circle; the long belt can be laid past it by the simple rule (the circle moves with the belt's end). No spool. |
| R8 | The key part: one recipe that shows a dark unnamed part that cannot be found. Reaching it ends the slice (a plain end card). |

## Coder 2 (PC1), in this order
| Job | Smallest working size |
|---|---|
| R2 | Warmth meter: 90 s in the open, warnings at 30 and 10 s, refill in 10 s near any heat in the shared field, empty = health drains, dead in about 20 s; death = wake at the bunk, sack left where you fell; one bar. Heater II = 150 s when the item is made (R12 makes the item; you read "has heater II"). |
| R6 | Heat number on every machine (sheet section 7, knobs per kind). A site = machines close together; its heat is the sum. Visits by the section 7 formula (interval and size), for every site including home; clock raids and the Siphon raid off under `ring1_on`. ONE enemy kind by section 8: grey-box four-legged, destroys the nearest building (tie: more heat), all turn on the player within 12 m or when shot, speeds 6 / 5 / 3, 5 pistol hits, its 4 hits kill, building destroy times 8 s / 20 s / belt tile 2 s, a destroyed building explodes. Far call 20 s before a visit, no marker. Cut-list fallback: a fixed visit. |
| R5 | The field burner: placed by the player, warms 8 m, refills the meter, 1 fuel per 2 min, can be switched off, heat number 10. |
| R14 | Relight and repair (hold, a ring fills); the bunk's warm spot that cannot be destroyed; health creeps up while warmth is full. Wrecks giving scrap: only if inside the cap. |
Turret, walls, pistol and clips stay as they are on main.

## QA on PC1
- Q1: a bot run that walks the ten steps of the week plan on `explore/frontier-ring1`, grown step by step as jobs land (a step not built yet is reported as "not built", not as a failure). After every merge into the explore branch: compile + suite + the bot run; push the log to `reports/playtest/`. PC1 pushes with `pull --rebase --autostash`.
- The old M1 bot layouts are stale (PF-6 note); do not repair them, write the ring 1 walk fresh and small.

## Order and merges
- Coder 1 starts R1 now; Coder 2 starts R2 now (it needs only the shared heat field). R6 needs R1 merged (the field and the base as two sites).
- The Lead reads every diff and merges into the explore branch as jobs land. One paid review per coder at the end of pass 1, not per job (Lead call: this is an exploration branch, not main).
- Target (Lead's, the plan's dates moved two days forward): the director can play steps 1 to 10 on Fri 11 Dec. If a step is at risk, the cut list of the week plan applies in its order.

## Open with the director (do not assume)
Whether the decision day stays Fri 18 Dec; the Faith-and-War two sides idea (not in ring 1); which raider he models (no rig; pass 1 uses the grey box).

## Change, Wed 9 Dec (the director: "give to coder 1 first.. im using the laptop too")
PC1 is in use by the director, so Coder 2 and QA on PC1 are **stopped**. Coder 1 takes Coder 2's four jobs. Build rule 2 (sides, one shared target and damage routine) is now Coder 1's, inside R6. One queue, in this order (Lead's call: warmth and the enemy before the drills, because the walk out and the raid are what the director must feel first):

R1 (done), R3 (done), R12, **R2**, R10, R4, **R5**, **R6**, R11, R7, **R14**, R13, R8.

Eleven jobs are left for one coder before Fri 11 Dec, so the week plan's cut list is likely to apply: sledge → bigger sack, visits → a fixed visit, R14 wrecks out, R13 last. QA's Q1 waits until PC1 is free; until then the Lead reads every diff and Coder 1's suite is the gate.

## Added by the director, Wed 9 Dec (late): camera and snow
- **CAM-1, third-person framing (rides with R8, knobs first).** Walking: the whole character is on screen, feet to head, a little left of centre and low in the frame, with a wide view of the ground ahead (his references: two Helldivers 2 captures). Aiming (right mouse): the camera glides in over the right shoulder until about half the body shows. The aim camera exists (`fight_cam_aim_back_m` 0.9, `_right_m` 0.55, `_up_m` 1.6, `fight_ads_fov_mult` 0.75, `fight_ads_in_s` 0.15); the job is to pull the walking camera back and re-tune the aim one to waist-up, by knobs. Two screenshots: walking, aiming. No new camera system.
- **SNOW-1, falling snow (first job after pass 1 is whole).** One particle system that follows the camera; density and wind as knobs; no new art.
- **SNOW-2, snow floor (its own job, after the director's Friday play).** Flat version first: a trail map about 60 m around the player; feet, the sledge and enemy legs stamp darker flattened tracks; falling snow fills them back in; the ground reads the ONE heat field so snow melts around a burner or stove. Depth (pushed-down snow) only if the flat one feels thin. No tracks kept far from the player.
