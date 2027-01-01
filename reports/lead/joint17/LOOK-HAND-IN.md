# Joint-17 look hand-in (Coder 7, 1 Jan)

Branch `survival/joint17-look-1` = joint-16 final `276ea3144` + one commit: the folder `GrandEngine/Assets/_Survival/Look` and nothing else. No shared file is edited. Every switch is OFF by default.

**`look.snow_blown` stays OFF in the game for joint-17** (agreed with the Lead, 1 Jan): it brings the whole wind system, which is not game-ready.

## Weak points first

1. **Off = today: proven, with one view explained by a control.** Seven of eight views are equal pixel for pixel. At the eighth (calm night, game camera) the two "today" pictures differ in about 13,000 of 2 million pixels, nearly all by 4 levels of 255 or less. A control (batch j17e, 16:51:47 to 16:54:28): two "today" pictures in a row with NO switch between differ in exactly the same way. So the game itself moves at that view while the bench holds game time; it is not the look. The first run's large difference was the bench taking its picture before the fire's light was back after a camera move; the bench now waits 5 s.
2. **`look.snow_blown` brings the whole wind system with it** (ground wind, streamers, far plumes, blockers). That system is not game-ready (the first map after a jump and a wind turn are too dear; see `WIND.md` on `survival/forest-look-1`). Leave `look.snow_blown` OFF in the game for joint-17. The other ten snow rows do not need it.
3. **Colour step 2 was not pictured in these three batches.** The day batches drew the hazy sun with the snow look; `look.day_colour` was last pictured on the look branch (accepted there). The code is the same.
4. **The looks work by swapping to my own copies of the ground and bark shaders** while a switch is on (about +0.3 ms fixed). The hooks below would remove that.
5. **Inside his 59 rows the day is a tone greyer** (`look.day_dim` is on there), so the hazy sun is weaker than in the pictures he accepted. Not mended; he should see it once.
6. Night, calm, eye height by the fire: the glow still lays a faint warm tone on the sky behind the fire. In the blizzard it is a ball. Shafts are not to be seen in a still. The fire's shadow is long and very black.
7. Cost was not measured here (no run was alone). The night numbers in `NIGHT-SET.md` and the day numbers in `HAZE*.md` (look branch) stand.

## The rows

Night set: `look.forest_airglow`, `look.forest_airshafts` (needs the glow), `look.forest_fireshadow`. `look.forest_airsnow` is left out: not proven in motion.

Hazy sun day (accepted; rays on by default, soft edge halved): `look.day_haze`.
Colour step 2 (accepted): `look.day_colour`.
Snow look pass 3d (accepted): `look.snow_form`, `look.snow_blue`, `look.snow_kinds`, `look.snow_contact`, `look.snow_tracks`, `look.snow_sparkle`, `look.snow_fire`, `look.snow_wells`, `look.snow_drifts`, `look.snow_relief`. Not `look.snow_blown` (point 2).

Every other row in `ForestLookSheetRows.cs` stays OFF: not accepted.

## The three batches (home PC, one other editor open each time)

| Batch | What | Time | Result |
|---|---|---|---|
| j17a | night set, calm and blizzard, two cameras | 16:32:40 to 16:36:54 | 0 compile or shader errors, all PASS, off = today 0 at three of four views (point 1) |
| j17b | day set, run as the game runs it (64 rows a draw) | 16:36:59 to 16:38:18 | 0 errors, all PASS, off = today 0, switches off leaves no look object and no swapped material |
| j17c | the same inside his 59 rows (`GE_START_SAVE` set to a missing file) | 16:38:20 to 16:40:00 | 0 errors, all PASS, off = today 0 |

The bench has a new option `-flRows 64`.

## Hooks in shared files (I edited none)

Unchanged from `NIGHT-SET.md`: `Core/Shaders/GroundVertexLit.shader` (fire shadow lines), `Settings/Mobile_RPAsset.asset` (depth texture off there: the air rows must stay off on it), `reports/gate/SWITCHES.md` (the rows above), `Loop/BuildKeep` (keep the shaders in `Look/Forest/Resources` in a build).
