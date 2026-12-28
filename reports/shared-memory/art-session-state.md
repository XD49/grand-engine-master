---
name: art-session-state
description: "Art session handover (27 Dec 2026): what is delivered, what is on hold, what waits on whom, how to make Codex pictures and block-kit renders"
metadata:
  type: project
---

State of the Art session on 27 Dec 2026. Reports are in `reports/art/<task>/`.

**PAUSED 27 Dec 2026 (Lead, from the director: tokens are short this week).** Stopped after ART-COMPOUND-1 v7: fortress and variants are both finished and pushed, nothing half done. Start nothing, no Codex or Blender runs, until Art is restarted. First on restart: the Checker's notes on v6 and v7.

**One exception, done 28 Dec 2026: ART-HAULER-PIECES-1** (ordered by the Lead for the procedural crash site): 3 walk-in hulls + 5 scatter pieces with COL_ solids, `ArtSource/Vehicles/HaulerPieces/v01/`, page `reports/art/art-hauler-pieces-1/`. Waits for the Lead's look; Coder 3 imports after that. The pause goes on for everything else.

**Second exception, done 28 Dec 2026: ART-COLOUR-1** (director: colour only on human things, loot, machines; important natural loot carries colour too). Three directions A/B/C, `reports/art/art-colour-1/`, `f76984a21`. My pick A (army red, brass, ice blue). DECIDED by the director 28 Dec: hull = yellow warning marks first, red unit marks fewer; loot keeps its grade colours; machines glow ice blue only; ore colour not decided.

**Delivered**
- ART-COMPOUND-1: v6 = fortress on the foundation block (`8db7862d5`), v7 = three variants of all eleven stations (`82fe9856f`, blocks in `compound_v05/`). Not yet checked by the Checker. Not started: the fortress using the new variants, new pictures of the crippled and dead states, a way up in the watch house, a faster pipe search.
- ART-SHIFT-1, mended after the Checker's notes (`6e35ef02f`), all met.
- ART-SCOUT-1, checked (`967872e1a`), then ON HOLD: the director approved towers but NOT the look (27 Dec). Do not redo the pictures. Next version = sniper tower, see [[one-building-kit]].

**Waiting for an answer (not decided)**
- The look of the foundation block (field stones in dark concrete) is only a proposal.
- Did the human rebels attack the foundry, and does the breach picture (C6) stay? 16 old pictures wait.
- The toothed groove on the machine's cradle (S2, S3): allowed or not?
- No daughter has a station for the place of transfer (Systems).

**Why:** the chat was compacted; these facts are spread over several reports.

**How to apply:**
- Codex pictures: `python -B run.py <out_root> <name[:tries]>` in `ArtSource/Concepts/ScoutTower/v01/`. Never touch the Codex account.
- Scout tower blocks: `ArtSource/Buildings/Blocks/scout_v02/` (`tower.py` = support and climb test, `tower_scene.py` = Blender, `sheet.py` = labels).
- Open every picture full size before sending. Weak points first. Deliver to the Checker and the Lead together.
- Related: [[story-holy-foundry]], [[concept-art-leads]], [[one-building-kit]], [[checker-session]].

**28 Dec, ART-HAULER-TEX-1 (hull texture): FINISHED, all eight pieces.** The director approved the Nose skin, then the rest was done the same way. Nose, Mid and Tail have a 2048 set each; the five small pieces share one 2048 x 1024 set; about 56 MB in total (calculated). FBX in `ArtSource/Vehicles/HaulerPieces/v02_skin/fbx/`, page `reports/art/art-hauler-tex-1/`. Waits for: the Lead's look at Mid, Tail and the small pieces, and the coder's UV0 switch in the WallPlate shader. Nothing tested in the game. Art is back on the pause after this. See [[hull-texture-real-aircraft]].

**Third exception, done 28 Dec 2026: the marks painted into all eight hauler skins.** `paint.py` (`marks_out`, `marks_in`, `marks_floor`, `MK` = which hatch gets which colour). Only the four `_colour` maps changed. Weak: Tail still more red than yellow, wing end shows almost none. Waits for the Lead's look; nothing tested in the game. Back on the pause.

**Fourth exception, done 29 Dec 2026, two jobs from the director's words.** (1) All hull marks are yellow now, on darker steel, stronger (`1d0217c71`); no red marks. (2) ART-HAULER-SIDE-1, a study: Nose, Mid, Tail and hull slice can lie on either side, roll 80 to 110 degrees, sunk 30 to 60 cm, the snow inside is the floor, way in = the open end; page `reports/art/art-hauler-side-1/`. The wake Nose stays upright. My proposal B = one more FBX each for Nose, Mid, Tail without crates and step plates, same skins. NOT built: waits for the director's yes on the cost, through the Lead. Nothing tested in the game. Art is back on the pause.

**Fifth exception, done 29 Dec 2026: fewer warning bars on the hull skins.** Director: yellow = the unit mark, warning bars only in a few places. Now about 1/8 of the painted area is barred (side doors, roof hatches, engine front, door sills, step plates), the rest plain yellow. Only the four `_colour` maps changed. Waits for the Lead's look; nothing tested in the game. Art is back on the pause; side-lying hulls A/B/C still wait for the director's pick.

**Sixth exception, done 29 Dec 2026: ART-HAULER-SIDE-2, way B built after the director picked B.** `Hauler_{Nose,Mid,Tail}_Side.fbx` = upright piece without crates and step plates, same skins; the hull slice needs nothing. Page `reports/art/art-hauler-side-2/` has roll, sink, slope, points and wing ground boxes for the coder. Proposal waiting for the Lead: leave the high inside doorways open as windows, not ways in. Nothing tested in the game. Art is back on the pause.
