# Art: state (office PC)

Updated 2026-12-02 by the Office Art Director. Keep this current so the move back home (after the home weekly reset, 2026-12-04 15:00 UTC) is easy.

## Setup
- Worktree `D:/Game Dev/Grand Engine Master/wt-art`, branch `office-art`, cut from `origin/night/engine-draft1-unity` (83203ee). The Office Lead commits as `office/art`. Art never commits or pushes.
- Report to the Office Lead (session "Grand Engine Office Lead setup"). Copy it on every note to GM or Sound.
- Scope: **2D + 3D** (the brief 5 change from e7d330b, confirmed by the Office Lead). **GPU:** cleared by the XD49 lead for two jobs only, (a) ch 1 key image and (b) Glowplug s1 sheet, window until 08:00 UTC 3 Dec. Both done 2026-12-02; Blender and ComfyUI closed; "GPU free" sent. Any new GPU job needs a new clearance. Rules: one job at a time, never Blender + ComfyUI together, Eevee + ray tracing (or Workbench grey box), never Cycles, ComfyUI only with models already on `D:\ComfyUI-models`, never touch `D:\XD49\`.
- ComfyUI headless start (desktop install): `Documents/ComfyUI/.venv/Scripts/python.exe <Programs>/ComfyUI/resources/ComfyUI/main.py --listen 127.0.0.1 --port 8188` plus the desktop's `--user/--input/--output-directory`, `--front-end-root ...web_custom_versions/desktop_app`, `--base-directory Documents/ComfyUI`, `--extra-model-paths-config AppData/Roaming/ComfyUI/extra_models_config.yaml`. On D: there is only the SDXL **depth** ControlNet (no union model), so use `tools/comfy/comfy_sdxl_cn_v02.py`.
- Same-page check: **passed** (Office Lead OK, 2026-12-02).

## Jobs, in order
| # | Job | Status | Files |
|---|---|---|---|
| 1 | This state file | done | `reports/handover/Art - state.md` |
| 2 | Offering Table picture for GM's names batch 2 (DRAFT name; "bar shelf" on screen) | **v02 done** (2D sheet, Python/PIL, no GPU). v02 = Inspection Port bronze `#A57A3E` from its game model + GM's pillar lore (one row = one arm's 4 inline cylinders). v01 kept | `reports/board/img/Art - Offering Table v02.png` (v01 beside it); scripts `tools/art2d/draw_offering_table_v0{1,2}.py` |
| 3 | World Book art layer: ch 1 (world in one page) | **v0 written** (PROPOSED parts marked) | `reports/world-book/01 - The world in one page - Art.md` |
| 4 | World Book art layer: Glowplug sample entry | **v0 written**, points to the s1 sheet | `reports/world-book/05a - Glowplug - Art.md` |
| 5 | World palette board (ch 1 sheet 1-B) | **v01 done** (2D) | `reports/board/img/Art - World palette v01.png`; `tools/art2d/draw_world_palette_v01.py` |
| 6 | Glowplug s1 sheet (GPU job b) | **v02 done** (Eevee + ray tracing; v01 kept). Deep night frame still very dark (gap) | `reports/board/img/Art - Glowplug s1 v02.png`; `tools/blender/make_glowplug_sheet_s1_v0{1,2}.py`; `tools/art2d/compose_glowplug_sheet_s1_v02.py`; `ArtSource/Creatures/Glowplug/PH_Glowplug_s1_v0{1,2}.blend` + `renders/s1_v0{1,2}/` |
| 7 | Ch 1 key image (GPU job a, sheet 1-A) | **v01 DRAFT done**: Eevee base v04 + depth v04 + ComfyUI paint-overs (pick v02 s11). AI = reference only; breaks listed on the sheet | `reports/board/img/Art - Ch1 key image v01.png`; `ArtSource/KeyArt/ch1_home_dusk/`; `tools/blender/make_keyimage_ch1_v0{1..4}.py`, `make_keyimage_ch1_depth_v04.py`; `tools/comfy/comfy_sdxl_cn_v02.py`; `tools/art2d/compose_keyimage_ch1_v01.py` |
| 8 | World Book ch 2 Art | **written** (sheet v02; v01 kept) | `reports/world-book/02 - History and the Ancients - Art.md`; `img/Art - Ch2 history and the Ancients v02.png`; `tools/art2d/draw_ch2_history_v0{1,2}.py` |
| 9 | World Book ch 3 Art | **written** (sheet v02 over LD's v07 renders; v01 kept). Leans no brass gutter | `reports/world-book/03 - The Grand Engine - Art.md`; `img/Art - Ch3 the Grand Engine v02.png`; `tools/art2d/draw_ch3_engine_v0{1,2}.py` |
| 10 | World Book ch 4 Art | **written** (sheet v02: rings measured from the face; v01 drew them from the centre, kept). Night frost: drop. Barrier: leans chasm | `reports/world-book/04 - Places - Art.md`; `img/Art - Ch4 places v02.png`; `tools/art2d/draw_ch4_places_v0{1,2}.py` |
| 11 | World Book ch 5 Art | **written** (sheet v02; v01 kept). GAP 1 answered: Siphon tall hunch / Glowplug flat arrow / Knocker block | `reports/world-book/05 - Creatures and raiders - Art.md`; `img/Art - Ch5 creatures v02.png`; `tools/art2d/draw_ch5_creatures_v0{1,2}.py` |
| 12 | World Book ch 7 Look | **written** (sheet v01: value check, materials, PS2 method, sheet index) | `reports/world-book/07 - Look - Art.md`; `img/Art - Ch7 look at a glance v01.png`; `tools/art2d/draw_ch7_look_v01.py` |
| 13 | World Book ch 7b workflow | **written** (sheet v01 on the real ch 1 job) | `reports/world-book/07b - How Art makes pictures - Art.md`; `img/Art - Ch7b how Art makes pictures v01.png`; `tools/art2d/draw_ch7b_workflow_v01.py` |
| 14 | Raider size chart (2D) | **v01 done**: today / option A / option B rows on a metre grid with the Master, wall, building, engine face; Seizer drawn ~9 x 9 m (GM wide vs Systems tall: flagged) | `reports/board/img/Art - Raider size chart v01.png`; `tools/art2d/draw_raider_size_chart_v01.py` |
| 15 | Final-look sheets (GPU job c; job b folded in) | **v01 done, GPU free** (2026-12-02 ~16:45Z). Eevee RT iso + dusk hero + depth, ComfyUI paint-over (RealVisXL + depth CN, seeds 11/23, pick s11 each). Paint drift marked on each sheet | `reports/board/img/Art - {Glowplug,Siphon,Knocker,Nest} final look v01.png`; `ArtSource/Creatures/{Glowplug,Siphon}/final_v02/`, `{Knocker,Nest}/final_v03/` (v01/v02 kept); `tools/blender/make_final_look_v01.py` (VER v01-v03); `tools/comfy/comfy_sdxl_cn_v03.py` (adds --neg); `tools/art2d/compose_final_look_v01.py` |
| 16 | Colour card (2 questions) | **written, uncommitted**: body lift #7A3A30 (rec.) and amber lanterns #FFB04A (rec.); picture = ch 7 sheet | `reports/board/of-art-colour-fixes.json` (cards `of-art-colour-fixes-body`, `-lantern`) |
| 17 | Option B sheets (director picked B) | **done, GPU free** (~17:00Z 12-02). Knocker v02 at 5 m (paint pick s23), Seizer v01 (~9.5 m, long body + hump, violet firebox at chest height, pick s11; v04 head-on hero kept), Glowplug v02 = 2D note (B = 3 m, x1.2; no re-render) | `img/Art - Knocker final look v02.png`, `Art - Seizer final look v01.png`, `Art - Glowplug final look v02.png`; `ArtSource/Creatures/Knocker/final_v04/`, `Seizer/final_v04/`, `final_v05/`; `make_final_look_v01.py` VER v05 |
| 18 | Option B pass 2 | **done** (last GPU run ended 16:49Z 12-02, before the Lead's 'no GPU tonight' arrived). Glowplug v03 at 3 m (re-rendered, pick s23); Knocker v03 = new paint try (denoise 0.6) still lost the red slit, plus Systems' ram answer; ch 5 page: ram wanted, nest frost look only, option B table, Seizer settled + wider arms | `img/Art - Glowplug final look v03.png`, `Art - Knocker final look v03.png`; `ArtSource/Creatures/Glowplug/final_v06/`, `Knocker/final_v04/paint/*_v02_*`; ch 5 page §4, §5, §5b |
| 19 | Heat carry-over explore (2D only, no GPU) | **written, uncommitted**: 5 states (hot fading, base, cooling, cold, overheat warning) + cold frost options A look-only (rec.) / B frost line moves; new overheat core #FFF6DE needs a yes | `reports/explore/Art - Heat carry-over.md`; `img/Art - Heat carry-over v01.png`; `tools/art2d/draw_heat_carryover_v01.py` |
| 20 | Director's answers 12-02 + PS2 pixel note | **written, uncommitted**: GAP 7-1 DECIDED (floor lowered to #383838, raider body stays #6A2E28); lanterns amber #FFB04A DECIDED (ch 5 + ch 7); ch 7 §4b PS2 note (director 12-02 DECIDED 'sharp': full-res screen, PS2 in textures/models only, UI copies the texture pixels; 480/540 screen not chosen); heat carry-over point 8 (time left) added; Sound spacing answer (a) | `reports/world-book/07 - Look - Art.md`, `05 - Creatures and raiders - Art.md`; `img/Art - Ch7 look at a glance v02.png` (v01 kept), `img/Art - PS2 pixel test v01.png`; `tools/art2d/draw_ch7_look_v02.py`, `draw_ps2_pixel_test_v01.py` |
| 21 | World Book samples (GM plan ch 1 + ch 5), items 1, 3, 4, 7 | **done, uncommitted** (2D, no GPU; shapes drawn low-res and point-scaled, text sharp). Items 2 (key image PS2 pass), 5 (nest night + Warm Crater), 6 (Master at the Lectern) wait for GPU time | `img/Art - WB ch5 size ladder B v01.png`, `Art - WB ch1 three materials v01.png`, `Art - WB ch5 four lights v01.png`, `Art - WB ch1 Great Burnout v01.png`; `tools/art2d/draw_wb_samples_v01.py` |

## Waiting on
- Settled (Lead, 2026-12-02): bar mouth FINAL = 3 openings (office/systems e82f3d6); Sound's 3-step hiss is in office/sound c7837b3.
- Office Lead: commit the World Book files written after bb108e8 (ch 2-5, 7, 7b Art pages + sheets, status/state edits). bb108e8 pushed; "GPU free" passed on by the Lead.
- Bar openings: **FINAL (Office Lead, 2026-12-02; Locked updated):** 3 openings at x −3 / 0 / +3 as built in grey box v08: sides 0.6 × 0.4, sill 1.1; the centre one is the Casting Wheel notch (x ±1.2, y 1.3–2.2). Outline v13: KEEP the ±3 holes, ADD the centre. Brass gutter behind them optional (Art + GM). Take changes to this only from the Office Lead. The v13 fix is **paused** (World Book first).
- Sound answered (2026-12-02): tell sizzle in 3 steps at 0 / 0.167 / 0.333 s with a tick per ring, click at 0.5 s = dodge cue; death crack 0–0.1 s, fizz to ~0.45 s, spark-streak sound 0.35–1.05 s (Art's streak: start ~0.35 s, end ~1 s); heat shimmer over the south mouths only: yes.
- **Director's order (~16:00Z 12-02): World Book first.** Art writes the art part of GM ch 2–5 (read from wt-gm), ch 7 (the look of everything) and the Blender + ComfyUI workflow chapter. Other art tasks paused.
- Director: a look at the key image v01 (camera, the breaks) before a hand paint-over.
- Director: the Offering Table brass-vs-"yours"-yellow question (see the sheet).

## Known gaps (listed, not fixed)
- ~~Ch 7 GAP 7-1~~ DECIDED 12-02: floor lowered to `#383838`; raider body stays `#6A2E28`; recess `#4A2620` cracks only.
- ~~Lantern colour~~ DECIDED 12-02: amber `#FFB04A`. Older sheets that show #FF7040 lanterns get fixed when next touched.
- World Book samples: director picked "a". GM plan is on office/gm; items 1, 3, 4, 7 done (job 21); items 2, 5, 6 need GPU time.
- Missing sheets: the Master (only a stand-in in the final-look scenes), Siphon/Knocker real s1 models (final-look builds are primitives), points of interest, the Cold Smoke edge (all need a GPU clearance).
- Old pictures that still say "Waking Engine" / "Grand Ignition" / "Driver": listed in `01 - The world in one page - Art.md` §6. Not redrawn yet (Office Lead's order).
- Key image v01: the glow comes from the stair (rule: fire only in the mouths), the figure isn't yellow, and the forecourt post blocks the face. Fix in the next pass.
- Glowplug s1 v02 deep-night frame: the bodies barely read.
- Final-look paint-overs drift on colour: Siphon sacks went yellow, Knocker slit went green, nest Siphons became people. Eevee renders hold the true colours.
- Open for Systems: the Knocker's one-sided ram gives it a safe side; does a nest melt the frost? Seizer arms: Systems says WIDER (~4 m out from the body = the seize reach), not lower; do it in the next Seizer pass.
- Seizer settled (GM + Systems via Lead): 8-10 m tall, ~5 m wide, ~9 m long, long body + high hump, never a cube; violet #A86CFF firebox door at chest height or lower, brightest thing on it. Names: say "gate", not "port", for the Gasket openings.
- Glowplug renders are still option A (2.5 m); option B (3 m) rescale pending.
- `Art - Glowplug v0.png` uses old numbers (leap 4 m; locked pounce is from up to 10 m) and the old player name "Driver".

## Old Art handover (still valid for history)
`reports/handover/Art - handover to office.md`, `reports/session-log/Art - handover.md`.
