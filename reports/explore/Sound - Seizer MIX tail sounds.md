# Seizer MIX: tail ramp and tail sweep sounds (Sound, explore)
office-Sound, 2026-12-03. **PROPOSED.** This covers the concept 13 + B body ("MIX") from Systems' `reports/explore/Systems - Seizer fight v2 (Bile Titan study).md` §8 and the Coder list (office/systems). There are two takes of each sound. Rules: metal only, no open roar, and the hidden breath is felt, never heard as an animal. The sounds come only from files we already have (Seizer set v2 sources, Freesound CC0 and Sonniss GDC 2017, all logged) plus synth. Script: `tools/sound/render_seizer_mix.py`.

## Listen
`studio-board/snd/`:
- `snd-seizer_mix_ramp_break_A.mp3`, `_B.mp3`
- `snd-seizer_mix_tail_sweep_A.mp3`, `_B.mp3`

Each sweep clip is 1 s of the engine, then the 1.0 s tell, then the swing. These are page clips at gated RMS -20 dBFS. The game files are in `ArtSource/Sound/SeizerSet/` (README rows).

## Where each one plays
| Sound | Plays when | Where | Mix rule |
|---|---|---|---|
| **Tail sweep tell** (exactly 1.0 s) | The tail starts to lift (`seizer_tail_tell_s` 1.0). Off if `seizer_tail_cd_s` = 0 | 3D at the tail tip, so it's loudest for the player camping behind | A warning: never ducked or capped. It must read even with the gun firing at the ramp. The pitch rises through the second, so "now" is the end |
| **Tail swing** (1.6 s) | Right as the tell ends, the 4 m arc behind | 3D at the tail | The hit on the player uses the normal knockback and damage sounds; this file is the swing only |
| **Tail ramp break** (about 4.5 s) | `seizer_ramp_hp` reaches 0 | 3D at the ramp (back of the hulk) | A reward: never capped. Siphons on the spine at that moment also play their fall, which is in the clip; the game can play the clip as one piece |

## What I assumed (the Systems notes don't say)
- The ramp is **scrap metal** (plank and ladder), not wood, so it fits the metal-only rule. Systems says "a hard metal snap" for every part break, so both takes start with one.
- **The ramp has no separate hit sound.** Shots on it use the normal metal hit on armour until it breaks. If Systems wants a "ramp damaged" stage (for example at 50% hp), a smaller snap from the same parts can do it.
- The tell is a **count, like the Knocker's**: A has 3 chain ticks (0 / 0.33 / 0.66 s), B has 2 (0 / 0.5 s). Both end with the rising lift, so the swing comes right after.
- Siphons knocked off the spine (`seizer_spine_fall_kill`) and dying alone use the falling-Siphon sound inside the ramp clip (lantern swing, scrabble, small iron thud). I can cut it out as its own file if the Coder wants it per Siphon.
- **Levels (PROPOSED):** the tell and the swing at -4 dB, the same as the Knocker tell. The ramp break at -2 dB, a reward just under the Seizer death.
