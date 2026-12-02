# Grand Mechanist (GM): handover to the office PC
2026-12-02, written by the home GM. Read this first, then `reports/Team - how we work.md`, `reports/Studio - Locked.md` and `reports/session-log/Mechanist - handover.md` (the long history).

**What the GM owns:** engine truth (does the machine make sense as a real engine?), lore, and every name on screen (the Lexicon).

**Rules:**
- Only the Lead commits. Leave your files uncommitted and send the Lead the paths.
- Rule 9: no talk or reviews across departments unless the director asks, or the change is engine-level gameplay. Report to the Lead only.
- Never touch game code, `GrandEngine/Assets`, or the Unity editor (it belongs to the Coder).
- Names: no casino words in player text (list in `Mechanist - Loop names v0.md` s5). On screen, use "wave"/"lull", never "surge".
- A name is finished only when it has its **lore + game function + art idea**, one panel per name, with a picture.
- Board cards need pictures, not text only.
- Blender renders use Eevee with ray tracing, never Cycles (texture baking may use Cycles). Workbench is fine for grey-box views.

## 1. Open GM tasks
| Task (work list #) | Status | Files | Done looks like |
|---|---|---|---|
| **F camera: cylinders, x-ray, REV view** (no #) | **Done.** v0 locked (A, 1.5× plus crest), v1 locked (R1), v2 approved (R1 v2). The Coder builds it. GM only answers questions | `reports/Grand Mechanist - Cylinder x-ray camera mockup.md` (v2 section = the Coder's numbers); images in `reports/board/img/GM cylinder camera mockup*/` | It is in the game and matches the v2 hero image. On the director's say, check the Coder's build against the v2 numbers |
| **Lexicon catch-up** (#7 knock-on) | **Open; quick, can be done at the office.** Locked names that are missing or thin in the Lexicon/lore: Offering Table ("bar shelf" on screen), Inspection Port, Casting Wheel lore, Gasket, Blow-by, Glowplug (in the lore), Sleeper, the Great Burnout (only in the Lexicon), the REV view, the rev gauge | `reports/Mechanist - Lexicon v0.md`, `Mechanist - Lore whole picture v0.md`, `Mechanist - Lore Bible outline.md`, `Studio - Locked.md` (source of truth) | Every name locked in `Studio - Locked.md` has a Lexicon row (on-screen word, lore line, where it shows) |
| **#7 Names v2** | Batch 1 approved (Siphon, Knocker, Noise, Power Stroke, Pry bar). Fall = **the Great Burnout** (locked). Edge zone = **the Cold Smoke** (locked 2026-12-01, gm-edge-name; replaces the Last Exhaust). Batch 2 not started | `Mechanist - Loop names v2.md`, `board/mechanist.json` (gm-edge-name), `Mechanist - God name and edge zone options.md` | Batch 2 of the most-used on-screen names (pick from the HUD v1 spec and the Rename list batch 1), as one card |
| **#31 Engine P1 revise** (GM owns, Art helps) | Mostly overtaken by the engine brief and the grey box (v07c/v08 approved). GM's part left: **the lore for why the engine looks like this, plus the crown (Governor) and north-face wear for the shape step.** The shape step comes after the engine play test | `reports/engine-brief/GM - engine objectives.md`, `GM - Engine details lore list.md` (s1 open: are the step motifs readable at 128 px/m?), `Mechanist - Grand Engine design v1.md` | A lore-per-part list, ready for Art's shape pass; the crown with a machine reason (a governor that spins on a ship) |
| **#33 Kill reward** | **Decided** 12-01: K1, visual only ("try it and see"). The work list still says "now", so the Lead can close it | `Mechanist - Playtest 1 engine and rewards v0.md` | Nothing more unless the director comes back after a play test |
| **Cracked-engine mend** (no #) | Ideas only (J1 jump start, J2 bump start, J3 hand restart, J4 hot plug). **J4 now fits**, because the Glowplug is locked. Pick one with Systems when the Lead opens it | `Mechanist - Cracked engine mend lore v0.md` | A card with one mend (lore, feel, steps) agreed with Systems |
| **#22 Environment v2** | **Parked.** Cold world locked; phase-0 clock and points-of-interest list written; the card waits on Art's paintings | `Mechanist - World environment v0.md` (s3 clock, s3b POIs) | The gm-environment v2 card with Art's pictures |
| **#29 God Engine look and reveal** | **Parked.** R1 (shadow past the barrier) + R2 (the God Engine under Home) locked; **the Sleeper needs more explanation**, and R2 is to be explored later | `Mechanist - God Engine look and reveal v0.md` | A Sleeper + R2 write-up with mockups, when unparked |
| **#27 Land before/after** | Art owns, GM helps. Parked behind #22 | — | — |
| **Gasket/Blow-by names card** | Only if the Lead wants one | Lexicon | A card with pictures |

## 2. Decisions held in the home GM's head (not fully written up yet)
- **Face frame** used in all GM engine numbers: a = along the face (+ east), o = out from the face line (23.5 m from the centre; minus = into the engine), h = height. South face in Unity: **(a, h, −(23.5 + o))**. Example: the REV view at a −9.5, o −9.7, h 5.0 is Unity (−9.5, 5.0, −13.8). In Blender, after the FBX import, x = −a and y = 23.5 + o. The other faces turn with `RelicBuild.Turn(side)`.
- **REV camera, things the report says only briefly:**
  - Revving always goes to the same REV view, from the iso view or 3rd person, and goes back to the view you came from.
  - The rev gauge is **on screen only** (no picture-in-picture). The lever-box needle stays **heat**.
  - No player movement during a rev.
  - The x-ray must be fully open before the camera reaches the step 2 stone (open over the first 0.6 s of the glide).
  - The beam needs the B2 view: that is why the ship glide exists.
- **Engine truth:**
  - The relic is a straight-4 per face (not a V8). Cylinders sit in a row from the flywheel inward; firing order 1-3-4-2; 45° phasing between arms.
  - The four-stroke glyph reads **clockwise**: intake top left → squeeze → power bottom right → breathe.
  - Bars drop onto the P2 shelf; the ignition fountain is sparks only.
- **Lore hooks:**
  - World = the Grand Engine's land; gods = many God Engines; player = the Grand Engine Master.
  - Siphons want your fuel; Glowplugs want your **heat** (the warmest thing outside the engine). The Glowplug's head could be the J4 hot plug.
  - A cracked engine is "the Stall" (the small word); the Great Burnout was the world's own stall.
  - Frost is the engine's heat made visible: the heat line = the build line = the frost line.
- **(Settled: the edge zone is the Cold Smoke, locked 12-01. Old idea list, for reference only:)** the Cold Smoke, the Pall, the Smother, the Dead Air, the Soot Sea. (The Blow-by look was locked as a dark rolling bank, so names that fit smoke or a wall are strongest.)

## 3. What stays on the home PC
- **Blender mockups:** `tools/blender/gm_cylinder_camera_mockup.py` has `ROOT = "D:/Game Dev/Dopamine Factory"` hard-coded. It needs Blender 5.1 plus the FBX files at `GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v12.fbx` and `ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v07c.fbx`. Run it with `GM_V1=1 GM_V2=1`. Re-renders of the camera sheets stay home, unless the office installs Blender 5.1 and changes ROOT.
- **Unity:** none for the GM (it is the Coder's).
- **Old scratchpad scripts** (lore.ps1, env.ps1, names_sheet.py, fall_edge.py, cards*.py) were in temp folders on this PC and may already be gone. Rebuild picture sheets fresh at the office.
- **Fine at the office:** everything in section 1 except camera re-renders. That covers the Lexicon catch-up, the names cards (text plus simple pictures), the mend card and lore writing.
