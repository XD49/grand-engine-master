# Level Designer: handover (PARKED 2026-12-07, for the Art and Layout seat)

The seat is parked for the new Milestone 1 (ROADMAP.md, re-plan of 6-7 Dec). Layout work moves to the Art Director chat. The older rounds are in git history (this file before 2026-12-07).

**Superseded:** the Engine is no longer a smelter, so all of the Engine face layout is out of date. That covers the Z2 trays and hoppers (v04-v06b), the P2 bar shelf, the stairs-in, the deck D-in, the lever box placement, grey box v05-v08 and the clash checks. They live in `ArtSource/Environment/{Trays,EngineGreyBox}/` and the `tools/blender/make_ld_trays_*`, `make_ld_engine_greybox_s0.py` and `ld_greybox_clash.py` scripts. Use them only as a reference.

**May still be useful (all stage 0, check against the new ROADMAP first):**
- **Ground Shaft kit s0 v01** (committed 62606f99): `ArtSource/Buildings/GroundShaft/` (5 FBX + blend + sheet + `log.md`).
  - Scripts: `tools/blender/make_ld_groundshaft_s0.py`, `tools/level/ld_groundshaft_sheet.py`.
  - Origin = tile centre; tops at 0.6 m (hop); COL_ boxes; chaining empties.
  - Open in log.md: the face sockets (pick B, two per face at ±18..20; it was tied to the old trays), the Bevel height, the Shaft Tunnel / Long Shaft gantry, and the Workbench stills.
  - The log.md socket section is **uncommitted**.
- **Playtest A yard check v01** (committed): `reports/explore/level/LD - Playtest A yard check v01.{png,md}`, script `tools/level/ld_yard_check_a.py`. It is based on the old start layout, but the method (distances and walk seconds from code positions) can be reused.
- **Gun turret s0 v01 + pads:** `ArtSource/Buildings/Turret/`, `reports/explore/LD - Gun turret s0 + pads v01.md`. Turrets are now weapon + mount, so recheck it.
- **Caller + ranged raider s0 v01:** `ArtSource/Creatures/{Caller,Ranged}/`. The enemy redo is pending.
- **Gym sketches v01:** `ArtSource/Environment/Gyms/`, `reports/explore/LD - Gym sketches v01.md`.
- **Landmarks v1 / World map v03 + Final push arena v01:** `reports/Level Designer - Landmarks v1.md`, `reports/explore/level/`. Both predate the direction rethink.

**How the LD worked:**
- Blender 5.1 runs headless (`"C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python <script>`).
- FBX export: axis_forward -Z, up Y, FBX_SCALE_ALL. Blender +Y = Unity +Z.
- When you parent, set `matrix_parent_inverse = parent.matrix_world.inverted()`.
- Sheets are made with matplotlib in `tools/level/`.
- Code facts: `Grid.ToTile` rounds (tile centres on whole metres); see `Layout.cs`, `Fight.EdgeFar`, `Data/knobs.csv`.

**Rules that held:** files go to ArtSource only (never GrandEngine/Assets); the Lead commits; Workbench or Eevee, never Cycles; no Blender on the home PC until the Lead says it is free.

**State:** parked. Nothing is in flight. The only uncommitted LD edits are this file, the LD line in `reports/board/status.json` and the socket section of `ArtSource/Buildings/GroundShaft/log.md`.
