# Art 3D seat: state and handover (2026-12-03, 05:10 Bangkok)

The outgoing Art 3D session wrote this for the fresh Art 3D session that has the Tripo Studio MCP. Worktree: `D:\Game Dev\Grand Engine Master\wt-art`, branch `office-art`. Only the Office Lead commits. Never touch `GrandEngine/Assets`.

## Where things stand
- **Knocker A 3D tests are done and waiting for the director's pick** on the Knocker board card. The Office Lead recommends meshy-fix; Tripo is an option. Stop until the director picks.
- Latest compare sheet: `reports/art/tripo/art-knocker-a-tripo-vs-meshy-v02.png`. Five rows (Blender s1 v02 / Meshy multi-view / Tripo A / Tripo C_smart / Tripo C_quad), all with the same s1 cameras, lights and 1.8 m Master.
- Earlier sheets:
  - `reports/art/tripo/art-knocker-a-tripo-vs-meshy-v01.png` (with the segmentation part-colour row)
  - `reports/art/meshy/art-knocker-a-meshy-vs-s1-v02.png`

## Results in one line each
| Model | Faces | Pieces (welded) / open edges | Read | Cost, wallet |
|---|---|---|---|---|
| Meshy multi-view v02 (+ remesh 4k) | 4,019 tris | 1 / 76 | clear hammer gap, open back cage | 35 Meshy credits |
| Tripo A: concept 3/4 image, P1 4k | 3,684 tris | 71 (58 floaters) / 45 | keeps the raised-hammer action pose; closed back | 50, API |
| Tripo A segmentation (simple) | 94 parts, 6 big | the hammer arm is fused to the torso | | 40, API |
| Tripo C_smart: same 3 views, H3.1 + smart_low_poly 4k | 4,268 tris | 1 / 87 | clean; back frame partly reads | 40, API |
| Tripo C_quad: same 3 views, P2 + quad 4k | 2,659 quads + 1,769 tris | 206 (168 floaters) / 1,465 | sharpest shapes, best AI back; arrives as FBX | 110, API |

- Every model still needs the same Blender work: cut the hammer arm off for the swing, repaint to the palette, and the PS2 pass.

## Credits by wallet
- **Tripo API wallet (SDK):** 240 used (50 + 40 + 40 + 110). Balance 2,500 → **2,260**. The soft cap before asking the Office Lead was about 300 total; that cap is now used up to 240.
- **Tripo Studio wallet (MCP, website credits):** 0 used. Rule: spend these FIRST from now on (they expire around 2027-01-03), the API wallet second. Log the wallet per job.
- **Meshy:** 65 credits used in all (job 1 15, job 2 15, multi-view 30, remesh 5). 1 reserve job left.

## Files (all under `reports/art/`)
- **Tripo** `tripo/`:
  - `Art 3D - Tripo best practice v01.md`: research, prices, settings, sources. Includes the measured P1 cost.
  - `tripo_common.py`: loads the key from env/winreg, never printed.
  - `tripo_balance.py`
  - `prep_knocker_a_tripo_input_v01.py`, which writes `input/`
  - `run_tripo_knocker_v01.py` (a_gen / b_gen / seg) and `run_tripo_knocker_v02.py` (c_smart / c_quad)
  - `make_knocker_a_tripo_compare_v01.py` and `_v02.py` (Blender; v02 adds FBX/OBJ import and quad/tri counts; the `parts` mode colours the segmentation parts)
  - `compose_knocker_a_tripo_vs_meshy_v01.py` and `_v02.py`
  - `notes_knocker_a_tripo_A_v01.json` and `notes_knocker_a_tripo_C_v02.json`
  - `renders/`
- **Out of git** (models, job meta with task ids, blends):
  - `tripo/testA-v01/`, `tripo/testC-v02/`
  - `tripo/PH_KnockerA_tripo_*.blend`
  - `meshy/job*/`
  - `meshy/PH_KnockerA_meshy_*.blend`
- **Meshy** `meshy/`:
  - `make_knocker_a_meshy_compare_v02.py`
  - `compose_knocker_a_meshy_vs_s1_v02.py`
  - `multiview/codex_knocker_a_mv_{front,side,back,threeq}_v02.png`: the Codex views, also used for Tripo C
- **Tripo task ids** (in the meta files):
  - A: `d40c2ebb-…`
  - seg: `d45529a0-…`
  - C_smart: `5b4aafca-…`
  - C_quad: `1e7a4555-…`
  - Segmentation or completion can only reuse a task from the last 7 days.

## How to run (from `wt-art`)
- Tripo job: `python reports/art/tripo/run_tripo_knocker_v02.py <stage> [--dry]`. Always `--dry` first. It does one balance check and stops at 0.
- Blender compare:
  - Command: `"C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b ArtSource/Creatures/Knocker/PH_KnockerA_s1_v02.blend --python reports/art/tripo/make_knocker_a_tripo_compare_v02.py -- <model> <tag> [rot|auto] [parts]`
  - The tag `dryrun` renders nothing and saves nothing.
  - It refuses a tag that already exists.

## Gotchas
- **Cost:** Tripo charges above the price list: P1 textured = 50 (list 30), P2 quad = 110. H3.1 smart low poly = 40, segmentation = 40. Check `credits_used` in the meta after each job.
- **Smart Mesh vs quads:** smart_low_poly exists on H3.1 only, and P2 gives native quads. Quad output comes as **FBX**, not GLB.
- **Facing:** Tripo models face +X in Blender (rot 0) for both the image and the multiview input. The auto slit-finder often misses Tripo's small salmon slit and falls back to ROT 90, which is wrong for Tripo. Pass `0` explicitly and check the 3/4 render.
- **Segmentation** splits by connectivity. It did NOT separate the Knocker's hammer arm. Splitting in Blender is free; smartsegment with a text hint costs 55 and needs a raw call outside the SDK.
- **GLB counts:** GLB stores only triangles, so quad counts must come from the FBX.
- **Version rule:** every new script version gets new output names plus an exists-check before its first run. The v01 sheet was once overwritten by a sed-made script.
- **Rules:**
  - The key lives in the User env (`TRIPO_API_KEY`): load it at runtime, never print or type it.
  - Send only images to outside services: no names, paths or personal text.
  - GPU/Eevee only with the Office Lead's OK, never Cycles. Close Blender afterwards and send "GPU free".
  - Hazard stripes are allowed again; nothing Frostpunk.

## Open threads
1. The director's pick on the Knocker card: meshy-fix / Tripo C_smart / C_quad / Blender s1. Wait.
2. Whichever is picked: cut the hammer arm off at the shoulder bracket in Blender, palette repaint, PS2 pass, then the rig test (Tripo `rig_check` is free).
3. Next Tripo jobs go through the **Studio MCP wallet first**. This session could not use it (MCP not loaded). Check both balances before a batch.
