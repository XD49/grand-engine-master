# Design: the core loop (first loop)

Status: **the director's direction, 2026-11-30. Approved and built on `night/v8-casino` (v8.1).**

## In one line
**Factorio's loop, plus an engine you have to tend.** You build, build, build. While you build, you keep the engine lit, rev it and ship it, so the ore and bars keep coming. Then the Dark attacks without warning, and you drop into third person to defend.

## The calm: build, and tend the engine
- **Build mode (from above), like Factorio:** plan, place, expand and fix bottlenecks.
- **Tend the engine at the same time:** ignite, rev and ship.
  - A lit engine keeps the output flowing: bars, and the ore that comes out of it.
  - A cold engine stops that output. It never dies; it just waits for you to light it again.
  - **Combos** are the reward for tending well: chain good shifts for a better payout.
- **The feel:** "build, and watch for the right moment to rev and ship." The engine is a heartbeat you keep an ear on while you build.

## The raid: a surprise attack
- **Raids come on a rough interval, but you never know exactly when,** like Factorio.
  - No countdown timer.
  - Attention (your winnings) makes them bigger and more frequent. This stays honest and visible.
- **When the raid hits, you switch to third person** (Fight mode) and defend the factory, like defending a Factorio base.
- **The engine strike:** in the fight you call air strikes from the engine.
  - Ships charge the strikes.
  - You call one with **rev and shift**, the same skill as shipping the engine.
  - The damage depends on how well you shift: over, short, clean or perfect.
  - You throw a marker to aim it, and it lands after a short delay.

## Later, not now: exploration and raid missions
- Go out into the world and attack the Dark's dens, like Factorio's nest clearing.
- The shooting is in third person, inspired by Helldivers.
- See `Design - fight progression.md`. **This is noted for later.** The first loop comes first.

## What v8.1 built
| Before | v8.1 |
|---|---|
| Raids every 3 minutes, with a 20-second countdown | **Surprise raids.** The first comes at 5–7 minutes. After that the gap is 4 minutes when Attention is 0 and 2 minutes at 100, ±35%. An alarm sounds and a "RAID!" banner names the side as they arrive. |
| You switch to Fight mode yourself (H) | **The game swoops you into Fight mode** when a raid lands (after any open window closes). H takes you back to Build mode. |
| The strike fires by itself on every ship | **Stored strikes.** A ship with at least one shift stores one (up to 3; better ships store stronger ones). In Fight mode, **hold Q** to rev and aim; a marker shows where it lands. Release in the window. It lands 2 seconds later. |
| | **Damage by shift:** short 4 damage in 3.5 m, clean 8 in 5 m, perfect 14 in 6.5 m, over-rev 8 in 5 m but 3.5 s late and 4–7 m off. All of it is multiplied by the ship's power (1.0–1.8). |
| The engine only lost its hot bonus when idle | **A cold engine.** Once it has been lit, 40 seconds with no burn and no smelting makes it go cold: machines run at half speed until you ignite it. It never breaks. The HUD shows "engine cold in Ns" and "ENGINE COLD". |

Numbers are first guesses, to tune after playtests.
