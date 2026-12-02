# Art - source log (images made with outside tools)

Every kept image made with an outside generator is listed here, with its prompt, date and tool.
- **Rule:** AI images are references and starting points only. Anything that goes to the director gets Art's PS2 pass (small palette, hard pixels, chunky lines) and is labelled "Codex base + Art pass".
- **File names:** they say where the image came from (`codex_...`).
- **Prompts:** never contain personal details, studio names or file paths.
- **Assets:** nothing from here goes into `GrandEngine/Assets`.
- **Where files go:** raw outputs stay in `wt-art/_codex/` (locally excluded, never committed) and in Codex's own folder. Kept, Art-passed images are copied to `reports/art/codex/` (bases and tiles) or `reports/board/img/` (board pictures), with "codex" in the name.
- **Prompts name the exact output:** size, whether it tiles, one file. Everything kept is graded to our palette.

| Date (UTC) | Tool | File(s) | Prompt (as sent) | Art pass | Use |
|---|---|---|---|---|---|
| 2026-12-02 ~18:30 | Codex CLI 0.173 (`codex exec`, built-in image_gen; model reported: gpt-6.2-sol) | Raw, in `_codex/` (not tracked): `codex_test_rusted_plate_raw_v01.png` (1254 x 1254), `codex_test_rusted_plate_v01.png` (128 x 128 tile Codex cut and edge-blended itself). Kept: `reports/art/codex/codex_test_rusted_plate_artpass16_v01.png` | "Generate one image and save it as a PNG file in the current folder named codex_test_rusted_plate_v01.png. The image: a square, seamless, flat front-on game texture of a rusted iron plate with a yellow and black diagonal hazard band across its lower third, a few round bolts, in the style of a 2000s PlayStation 2 game texture: low resolution look, small colour palette, hard visible pixels, no text, no lighting gradient, no perspective." | 16 colours (median cut, no dither), 128 px, point scale | Test only (the Lead's setup check). Not for the game. The rust is brighter orange than the raider palette (`#6A2E28`, worn `#8A4A3A`), so it would need grading to the palette before use. |
