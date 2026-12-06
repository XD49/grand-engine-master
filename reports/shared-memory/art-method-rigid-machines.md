---
name: art-method-rigid-machines
description: "Director's art feedback 6 Dec 2026 — Knocker outcome rejected, image-to-3D 9k model was best, decimation broke it; enemies need rigid mechanical animation; Lead may take art over if it can"
metadata:
  node_type: memory
  type: feedback
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T05:50:03.441Z
---

Director, Sun 6 Dec 2026, on enemy art (the Knocker went furthest and he does not like it):
- The process is OK in his view, but every approved step's result was still not good enough.
- The best version was his image-to-3D model (~9,000 vertices). Reducing the mesh broke it and nobody could fix it, which is why he said he would do the art himself. **If the Lead/Claude can do it, he does not want to do it** (this relaxes "no Claude art agents in M1" from [[week-plan-5-11-dec]], pending the Knocker test).
- Every enemy needs its own animation method. They are iron machines: **no normal weight-painted skinning, it looks elastic. Iron must stay rigid and mechanical.** Meshy/Mixamo stock animations cannot be used.

**Why:** the script-built Knocker lost the concept's shape; the 4 verts/m budget forced a destructive decimate.

**How to apply (Lead's proposed method, on the Roadmap page section 6, NOT yet approved or proven):**
- Keep the ~9k model for big enemies (only the swarm must be light); needs his yes because it changes the art density lock ([[art-density-and-stages]]).
- Cut into rigid parts first, clean/reduce per part, never change the silhouette; LODs automatic.
- Texture by projecting the approved picture, bake to PS2 size, no posterize; one shared material set.
- Rig: each iron part bound 100% to one bone; hinges, pistons, chains, wheels from one "motion kit"; only sack/straps/cloth bend; heavy hold-then-slam timing.
- The Lead compares every render to the target in the game camera before he sees it.
- First proof: the Knocker test (objectives M1-A1, M1-A2). Where his 9k model file lives was not located yet; ask or search ArtSource/Creatures/Knocker and reports/art/meshy.

Related: [[milestones-are-fun-checks]], [[ps2-art-style]], [[models-not-code]], [[enemy-redo]].

**UPDATE 6 Dec 13:10 (director's corrections):**
- The best Knocker was made with **Tripo3D** (not Meshy), with quad retopo + smart mesh; the office GE Lead has the process (asked by mail msgs/20261206-060244). He finds Tripo better than Meshy. He paid for both the Tripo API and MCP and wants the credits used before they expire. Tripo is NOT installed on the home desktop yet; he enters logins/keys himself.
- The file: ArtSource/Creatures/Knocker/tripo_v01/ (FBX + basecolor jpg; renders in check/). Measured: 5,881 verts / 9,323 tris ("9,000" = triangles), 256 separate parts (164 tiny rivets/links), no rig, colour map only.
- He does NOT want 9,000 as such: he wants everything light (PS2-like limits on a modern PC) so hordes, a full factory and the end battle run well. Lead's proposal (his call, unmeasured): budget by crowd size (giant <=3 on screen ~10k tris; raider 10-40 on screen 1.5-3k; swarm unit 150-400; belt items tiny), merge parts instead of decimating, generate small things small in Tripo, and a horde stress test (objective M1-P1).
- Tripo MCP = `uvx tripo-mcp` + the Tripo Blender addon running in Blender (alpha; README does not say where the key goes). uv/uvx are installed on the home PC.
- 6 Dec 13:12: the Tripo connector is registered for this project (`claude mcp add tripo-mcp -- uvx --with "mcp<2" tripo-mcp`; the plain command crashes on mcp 2.x). It needs Blender open with the Tripo add-on's MCP server started; the director installs the add-on and signs in himself. Tools appear after a chat restart.
- 6 Dec 13:25: **Tripo CLI installed on the home PC** (npm tripo-cli 0.11.5, `tripo`; the director logged in by browser, region ov, key in ~/.tripo/config.json, never print it). `tripo doctor` all OK; API balance 2,260 credits at install. This is the working route for generation from the terminal (the Blender MCP bridge is not needed). Spending credits = ask first (card) unless he gave a budget.

**UPDATE 6 Dec ~13:45 (director): the OLD KNOCKER DESIGN IS DROPPED.** He does not like it anymore and it does not fit the new direction (grey frozen iron, reports/explore/enemies/en_v02_*). Do NOT work on ArtSource/Creatures/Knocker/tripo_v01 or spend credits on it (he was annoyed the Lead started cutting it up). The method test moves to an M1 enemy in the new direction: Lead call = the Siphon (most numerous raider). Order: target picture first (single subject, game camera), his yes on a card, THEN Tripo generates it light (quad retopo + smart mesh at the crowd budget) and in parts; rigid rig after. Tripo wallets: CLI/API 2,260 credits; hosted connector 3,180 credits, expire 2027-01-01 (use these first). Never spend credits without his yes.

**UPDATE 6 Dec ~13:40 (director): the Lead makes its OWN target image and sends it to Tripo itself; spend Tripo credits freely (they expire; 24 days left). No card needed before spending.** Working recipe (first Siphon test, he has not judged it yet): crop the enemy from the accepted line-up -> `tripo generate image-to-image <crop> --model seedream_v5 --prompt ...` (5 credits; banana_pro came out cartoon) -> `tripo generate image-to-model target.png --model tripo-v3.1 -p smart_low_poly=true -p quad=true -p face_limit=1500` (45 credits) = 3,303 tris, one mesh, 2048 texture, silhouette holds. `generate_parts=true` gives clean parts but 1.4M tris and no texture; it cannot be combined with smart_low_poly. Files: ArtSource/Creatures/Siphon/tripo_v01, compare sheet reports/explore/enemies/target/siphon_tripo_v01_compare.jpg. Check script: model stats + Eevee renders (scratchpad model_check.py; rewrite if lost). Next: cut into rigid parts, rigid rig, walk/kneel/carry.
- 6 Dec 13:45: rigid-parts recipe that worked on Siphon v02 (ArtSource/Creatures/Siphon/tripo_v02): smart-low-poly output is ONE fused mesh, so run `tripo mesh segment @<task>` (40 credits; keeps the triangle count, gives ~11 parts, each with its own texture) -> Blender: set origins at joints, parent parts (no armature, no skinning), key rotations. Scripts: tools/art_siphon_rigid_walk_v01.py, tools/art_model_check.py. Still to do: elbow/knee cuts, sack as its own part, one texture atlas, Unity import. Director's pick between v01/v02 was still open; the Lead went on with v02.
- 6 Dec 14:10: Siphon rig v02 (rigid_v02/Siphon_rigid_s0_v02.blend, tools/art_siphon_rigid_v02.py): elbows + knees cut with bmesh bisect_plane + holes_fill and parented (15 parts, 3,541 tris); walk / kneel / carry on one timeline (1-25, 30-70, 76-100). Sent to the director, no verdict yet. Next: sack as its own part, one PS2-size atlas, game-camera + crowd check, Unity import via the Coder.
- 6 Dec 14:35: Siphon v03 (rigid_v03): sack cut as its own swaying part (16 parts, 3,727 tris); ONE atlas without baking (tiles + UV remap; tools/art_siphon_rigid_v03.py); crowd check 24 Siphons in a third-person camera (tools/art_siphon_crowd_check.py) reads fine; Lead call: 128 px sheet in game, 256 kept; FBX exported. Kindler (AD target A) through the same recipe: 2,988 tris, 24 parts with joints already separate; rig v01 = tools/art_kindler_rigid_v01.py (generic Z-order atlas packer, mirror a leg when Tripo copies the picture's pose), run/leap/cling keyed. Swarf A came out 1,981 tris at face_limit 1000: too heavy, AD is making a target built for 150-400 tris. Director has not judged any of the three looks yet.
