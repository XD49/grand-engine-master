# Art: story picture prompt template v01 (2026-12-05)

These are the story board pictures for the **Prologue and Side 1**: one picture per player moment, for the scenes the GM's match (`reports/explore/GM - Story pictures match v01.md`) has no approved image for. Method: the office gallery's (see `reports/Art - source log.md`, top). The home pipeline was tested on 2026-12-05 (source log, Prompt ST0).

## Pipeline (home PC)
1. **Codex CLI:** the Store app ships it at `C:\Program Files\WindowsApps\OpenAI.Codex_<version>\app\resources\codex.exe` (not on PATH). It is signed in through `~/.codex`. Nothing was installed.
2. **Raw folder:** `_codex/` at the repo root, locally excluded (`.git/info/exclude`), never committed. Inputs, prompts, logs and raw images live there.
3. **Run** (PowerShell, from `_codex/`): `Get-Content <prompt.txt> -Raw | & $codex exec --skip-git-repo-check -C <_codex> -s workspace-write [-i <input.png>] -o <last_msg.txt> -`. About 75 s an image.
4. **Input:** whenever the engine is in frame, use `-i` with a v03b grey box render from the nearest camera, so its shape stays true. Candidates: `ArtSource/Environment/EngineGreyBox/renders/ART_EngineV03b_{strip1,strip2,strip3,summit}_v03.png` and `ART_EngineRuinV04_OpenBore_{far,close}_{e,s}_v02.png` (the ruin state). If no render matches the framing, ask the Lead for one: renders come from home Blender (Eevee + ray tracing).
5. **Art pass:** `python tools/art2d/codex_scene_artpass_v01.py _codex/<raw>.png reports/art/codex/story/codex_story_<NN>_<slug>_artpass_v01.png --hold F2B226` (16 colours, held lights, 1 texel = 3 px; hold the yellow so the stripe band stays true). Label it "Codex base + Art pass".
6. **Check:** each picture goes to the GM for a look check before the director sees it. Log every kept image in the source log (date, tool, files, prompt as sent, Art pass, use).
7. **Don't commit.** Send the Lead the paths.

## The template
One paragraph, in this order. `{...}` = per scene, from the GM's brief. The fixed blocks are word for word.

> {OPENER: "Repaint the attached grey-box render as a finished concept painting of the same view and the same shapes: keep the engine's outline, the stepped pyramid of stone stairs, the open bore cut down its middle with the stacked cylinder heads, and the cylinders on top exactly where they are." (with `-i`) / or "A concept painting of {VIEW}." (no engine in frame)}
> {MOMENT: what happens, in one or two plain sentences: who, doing what, where, at what time of day; the camera (third person behind the Master at eye height, or iso for building).}
> **ENGINE** (if in frame): The Grand Engine is a giant ancient machine of plain grey stone and dark cast iron, heavy and plain like a monument, a stepped pyramid with stone stairs up its faces and an open bore cut down the middle, cylinder heads stepping up inside it; {STATE: asleep and cold, no smoke or light / waking: heat and a little smoke at the top / running: smoke, heat shimmer, warm light only from its heat and its top}.
> **MASTER** (if in frame): one person, {POSE}: a long dark charcoal-grey quilted padded coat, the deep hood up, a thick dark scarf, flat steel shoulder plates, and one black and yellow stripe band {across the chest / across the back}; the coat is dark, never yellow; the face is hidden in the hood.
> {WORLD: cold salt desert, grey snow with rock showing, frozen pale-green lakes, or Home's warm ring, from the GM brief.}
> **COLOUR:** muted greys, browns and dark iron; the only strong colours are black and yellow (#F2B226), and they appear only on the Master's stripe band {and on {OTHER "yours" items the brief names}}. Warm light comes only from heat and from the top of the engine.
> **STYLE:** concept art painting for a 2000s PlayStation 2 era game, hard-edged painted shapes, flat colour planes, crisp edges, low-poly chunky forms, a limited palette. Not photoreal, no soft airbrush, no blur, no text, no letters, no numbers, no labels, no frame, no border.
> **NOWHERE:** no Victorian clothes or buildings, no round crater city, no glowing orange rings on the ground, no ornate or shiny gold brass trim, no filigree, no decorative gears or clockwork; the ancient builders' only holy shapes are the circle and the plus sign, no carved faces or figures on the engine; nothing glows from below the engine.
> **OUTPUT:** Output exactly one PNG file, exactly 1536 x 1024 pixels; save it in the current folder as codex_story_{NN}_{slug}_v01.png. Do not edit, crop or resize the file after saving, and make no other files.

## Rules for every prompt
- **No personal details, studio or real names, or paths** in a prompt (input files are attached with `-i`, never named by path).
- Player-facing words are never shown in the picture (no text at all), so the casino-word rule can't be broken.
- One moment per picture. Keep the engine state, time of day and the Master's stripe side consistent with the GM's brief.
- If the engine came out "too clean" (the director's note on the engine 20), add: "old and weathered: chipped stone edges, soot streaks, frost in the joints, dull iron", and keep the `-i` render.

## Files
- Kept, Art-passed: `reports/art/codex/story/codex_story_<NN>_<slug>_artpass_v01.png` (raw stays in `_codex/`).
- Test picture (not kept, raw only): `_codex/codex_story_test_v01.png`.
