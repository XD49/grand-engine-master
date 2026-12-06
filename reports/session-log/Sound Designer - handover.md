# Sound Designer - handover, 2026-12-07 (seat parked; M1 v2 uses no new sound)
Nothing below is committed by Sound except what the Lead already committed. Nothing was ever played through the speakers; all levels come from meters and spectrum checks. Nobody has heard these files.

## Written, waiting for the Lead (not committed, no card seeded)
- `ArtSource/Sound/FactorySet/`: 21 mono WAVs + README.md (noise-and-impact replacements for the old tonal blips in `Sfx.cs`: klink, chip, bar, ship, craft, research, milestone, stage, surge, boom, hurt, bite). Previews in `preview/` (3 mp3). Card `snd-m1-factory-set` NOT seeded. ON HOLD.
- Scripts: `tools/sound/render_factory.py`, `tools/sound/cut_factory_previews.py`.

## Committed, cards on hold
- `ArtSource/Sound/ColdSet/` (lamp, fire out, freeze A/B, thaw, full freeze, jump start, cold bed). Card `snd-m1-cold-set` open (pick freeze A or B). Likely superseded by the new direction.
- `ArtSource/Sound/CrankSet/` (+ `preview/snd-crank_sequence.mp3`), `HitSet/` (hits v02, director approved), `M1Set/` (gun B, Kindler death B, build A).

## Known open items
- M1Set files are PROPOSED cuts from lossy mp3 demos with a little room reverb. Clean masters need the decoded source cache + scipy (home PC); the older `render_*.py` need both. Nothing was pip-installed.
- Not rendered: Hand tick and wall shot, Swarf rise and bite, Whistle call, 0.4 s Knocker scrape, Stoker.
- Coder-side, not Sound's: `KnockerTellClip` -> `knocker_charge_tell_v2`; import CrankSet/ColdSet/FactorySet/build_a_*/Knocker v2/Siphon files; 4 dB duck during a Kindler tell; skip `lamp_on` on shot relights; cold bed into `Sfx.WindDip`.
- PC1 LoudLog check of gun B, hits v02 and Kindler against the ladder was asked for; if numbers sit hot, adjust levels in the READMEs.
- Shift reward sounds (director picks 12-02) were left alone on purpose. No pitch: the director rejected tonal sounds (12-06).

## How to render (no installs, no sound device)
`"/c/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python script.py -- args` (uses `aud` + numpy). Numpy-only scripts: `python tools/sound/render_factory.py <dir> --force`.

## Docs
`reports/Sound - Build A mix sheet v01.md`, `reports/Sound - Coder import list M1.md`, per-folder READMEs in `ArtSource/Sound/*/`.
