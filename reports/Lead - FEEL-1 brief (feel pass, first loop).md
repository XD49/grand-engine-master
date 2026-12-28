# FEEL-1: feel pass for the first loop

**For:** a home coder (the office order was cancelled by the director, 9 Dec: work account low on tokens). **From:** home Lead, Wed 9 Dec 2026.
**Branch:** cut `coder/feel-1` from `origin/explore/frontier-ring1` (tip 38759516 or newer). Commit only there. The home Lead reviews and merges. Do not touch `main`.

## Why

The ring 1 loop works (walk out for ore, carry it home, smelt, build, get raided), but it gives little back to the player. The director plays it twice a day from Wed evening to Fri evening. This job makes every main action answer the player: something to see, something to hear, something to feel.

## Rules

- New files where possible: `Scripts/Feel/`, knobs named `feel_*`. Every effect has an on/off knob and a strength knob, default on.
- Coder 1 owns the ring 1 game files and is changing them now (branch `coder1/ring1-w2`). **Do not edit ring 1 logic.** Hook in by events or by one-line calls, and list every line you add to a file you do not own in your note, so the merge is easy.
- No new art. Sounds: use what `Sfx` already has, or make short synthesised ones in code. No downloads.
- Player text stays in engine/world words. Icons over text.
- Check `isPlaying` before any recompile. Read `reports/Team - how we work.md` and `reports/Studio - Locked.md` first.
- Cap: about 400 lines. Tests for anything with logic. Run the full suite before the hand-in and report the counts.

## The list, in order (stop where the cap ends)

1. **Hit given:** when the player's shot lands: a 60 ms white flash on the target, a small spark burst, a short metal sound, 1 px of camera kick. A kill gets a stronger version.
2. **Hit taken:** red edge flash on the screen, camera shake scaled by damage, a low thud. Below 30% health a slow heartbeat sound.
3. **Raid warning:** a horn 10 s before raiders are in sight, from the direction they come from (stereo pan), and a second, harder note when the first building is hit.
4. **Building hit and lost:** a hit building shakes 5 cm and throws sparks; a lost one drops with a crash and a dust burst. The player must be able to hear a building dying from 60 m away.
5. **Ore:** each swing that takes ore gives a chip burst and a pitch that rises over the last three swings of a rock; pick-up gives a short tick and the item flies to the player.
6. **Cold:** when the player is losing heat: breath puffs, a rising wind sound, frost creeping in from the screen edges with the heat value. Coming back into warmth: the frost clears in about 2 s with a soft exhale.
7. **Build and smelt:** placing a building lands with a thump and a dust ring; a finished bar leaves the smelter with a glow and a clink.

## Hand-in

Push the branch. Write `reports/session-log/2026-12-09 FEEL-1.md` on it: what is in, what is not, every line added to files you do not own, knob list, suite counts, and what you could not check by playing. Message the Lead with the branch tip.
