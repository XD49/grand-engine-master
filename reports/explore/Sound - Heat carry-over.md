# Heat carry-over: the Sound answer (EXPLORE, nothing locked)
Sound (office), 2026-12-03. Answers the director's brief `reports/_brief - heat carry-over (from night).md`, section 2. Sound's part only. All of it is PROPOSED.

## Short answer
**It works, and it helps sound a lot.** Today the engine has two states by ear: revving, and idle/off. Carry-over gives it a whole life you can hear: **hot, then base, then cooling, then cold**. Without looking, the player can tell when to come back and whether it is safe to ignite. Most of the parts already exist in the Mechanic Lab heat sound (v36 plus the near-red push of 12-03). They now play after the ship, not only during the rev.

## How it sits with what is Locked
- **snd-rule-audio (the engine is loud only at the ignition, otherwise behind everything, never gone):** fits. A hot engine after the ship stays at the running level (-14) and settles to idle (-18). Nothing gets louder than the ignition. "Never gone" now has a clear end: when it goes cold, the engine stops, and **the silence is the warning** (the rule's own reason: "you hear at once when it goes cold").
- **The after-ship lift is speed-only:** fits. Sound follows the piston speed (pitch = speed), so a hot engine sounds faster with no extra loudness.
- **Heat bands and the red zone on the lever box:** the sound bands follow the same numbers (cold, warm, hot, red), so the dial and the ear agree.
- **The Power Stroke and the ignition** keep their sounds. Only the moment after them changes.

## The four states by ear (both options use these)
| State | What you hear | Level (ignition = 0 dB) |
|---|---|---|
| **Hot** (just shipped, heat high) | Fast, bright, a little rough; hot iron ticking; steam weeping; the knock near the red (Lab v36). It slows as the heat falls, the way the needle does | Running, -14 |
| **Base** (heat at base, no bonus) | Draft 1 exactly as today: the steady idle, no ticks, no steam. "Normal" has one sound you learn | Idle, -18 |
| **Cooling** (base heat dying) | The idle sags and gets uneven, with a missed beat now and then; the hot-iron ticks come back, slower, as the metal shrinks | -18, falling to -24 |
| **Cold** (engine stopped, power cut) | A last cough, then the engine stops; the factory winds down (belts slow, a hum drops away); then the world bed alone: wind, frost crackle at the edge | Silence where the engine was |

## Overheat risk (back-to-back ignition)
The risk must be **heard before it bites**, because the player's eyes are on the gauge.
- **Still hot when you press F:** the ignition plays over the hot engine with a **warning knock already running** (the Lab red-zone knock) and a hiss as steam spits. "You lit it hot" is clear at once.
- **Getting close to the overheat:** the near-red push (12-03) is the build: the pitch climbs, grit, valve clatter, the intake roar.
- **The overheat itself (if Systems makes it a real fail):** a hard bang, steam blowing off, then the engine coughs and dies into the cooling sound. It's never louder than the ignition (about -2 dB) and never a "fail" jingle; it's the engine's own failure, like a Fault.

## Options
**A. One continuous voice (recommended).** The engine sound is driven by one number, the carry-over heat, from ignition to cold. The game feeds the same heat value it uses for the buff, and every sound in the table above is a function of it. Pros: no seams, and one knob for Systems (the fade time) tunes both the buff and the sound. The ear reads the bonus shrinking because the brightness and speed fall with it. Most of it is built already (`studio-board/studio.html`: `heatShape`, `heatLayer`). Cost: the Unity port of the Lab heat layer (already waiting for the director's yes on the heat sound).

**B. Event cues on top of today's voice.** Keep today's engine and add cues at the state changes: a "settle" sigh when the heat reaches base, a cough when cooling starts, the stop and wind-down at cold. Pros: cheaper and quick to try. Cons: the player hears steps, not a fading engine; the bonus shrinking between cues has no sound; and the director's main complaint ("the pistons suddenly slow down right when the rev ends") is about a missing smooth fade, which B doesn't fix.

**Recommendation: A**, with B's three state-change cues kept as small accents (base reached, cooling starts, stopped) so the moment is still marked.

## The curve (sketch)
```
heat  1.0 |\_  ship                     hot: fast, bright, ticks, steam
          |   \__
 base 0.3 |      \________________      base: Draft 1 idle (no bonus)
          |                       \__   cooling: sagging idle, missed beats, slow ticks
  cold  0 |                          \_ stop -> silence, factory winds down
          +------------------------------------> time
      F again here = hot ignition (warning knock + hiss = overheat risk)
```
Upgrades (point 7) need no new sound: a faster fall back to base just plays the same curve faster.

## Point 8: warning before it cools (PROPOSED, matched to Art's "last breath")
Yes, sound can warn before the end gets annoying, and it can match Art beat for beat.
- **Mouths 3, 2, 1:** each time a mouth goes dark during cooling, the idle **drops one step** (a little slower and lower, one cylinder's note gone). The player hears three steps down without looking.
- **Last breath (about 10 s before cold):** one **cough** (a missed beat plus a hard pop) as the last mouth sputters and the smoke puffs, then a short sigh of steam. It's quiet, at the idle level (-18), with no alarm sound.
- **The last 10 s:** the idle runs **uneven, with misses**, so "come back now" is clear, then the engine stops at cold (as above).
- The timing follows the same on-time slider Systems tunes: the sound has no timer of its own, so if the on-time is made longer, the warning moves with it.

**With Systems' proposed times (Hot 60 s, Running 2 min, Cooling 20 s):**
| Time after the ship | Art | Sound |
|---|---|---|
| 0-60 s (Hot) | 3 mouths lit, hot glow | Hot sound fading smoothly to base over the 60 s |
| 60 s-3:00 (Running) | 3 mouths lit | Draft 1 idle, steady; nothing new |
| 3:00 (Cooling starts, 20 s left) | first mouth goes dark (3 to 2) | idle drops one step; slow hot-iron ticks start |
| 3:10 (10 s left) | **last breath**: second mouth goes dark (2 to 1), the last mouth sputters, the pistons cough, smoke puffs | one cough and a pop, a steam sigh; then the idle runs uneven with missed beats |
| 3:20 (cold) | last mouth goes dark | last cough, the engine stops, the factory winds down, silence |

- **Raids pause cooling:** the sound holds where it is (same step, same unevenness) and carries on after the raid; nothing new plays at the pause. The raid's own sounds sit on top as usual.
- 20 s of cooling is short for three steps, so the steps are 10 s apart (3 to 2 at the start, 2 to 1 at the last breath). If Art wants three even steps, they'd fall at 20/13/7 s left; the sound follows either one.

## Gaps (for the others)
1. **Systems:** the fade times (hot to base, base to cold) and whether the overheat is a real fail. The sound follows those numbers and needs no numbers of its own.
2. **UI:** the cold moment should not get a UI "power off" sound on top; the engine stopping and the world going quiet is the cue.
3. **Coder 1:** the heat value must reach the engine voice every frame, including after the ship and with the engine off (for the cooling ticks).
4. **Listening:** I can render a 60 s "ship, then fade to cold" clip from the Lab synth (no downloads) for the listening page if the director wants to hear it before deciding.
