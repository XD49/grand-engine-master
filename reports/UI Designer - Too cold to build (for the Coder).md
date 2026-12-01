# UI Designer: "too cold to build" (for the Coder)

UI Designer, 2026-12-02. Small item. Build it after the lever box wiring.

Since 45e1172, nothing builds outside the heat, and before the first fire that means anywhere. Today, `Builder.Check` returns `ColdSays`, and `HudV1.BuildLabel` shows it at the cursor in danger red for 1.5 s. Systems wants the words to say what to do, and red is wrong here: cold is not danger.

## Where: the cursor label (not the toast line)
- **Keep `HudV1.BuildLabel`**: the label at the cursor (+20, +14), 18 px bold, haze plate 80%.
  - The player is looking at the cursor when the build is refused, so the reason goes there.
  - A toast up top would be missed, and it would stack on every mouse move.
- **Colour:** cold blue `#9CC8F0`, not `CDanger`. This applies to the two cold lines only; every other refusal stays danger red.
  - The label gets a 2 px left edge in cold blue.
  - A 16 px frost flake goes before the text. Use the No fuel state icon `ICO_State_NoFuel_v01` at 16 px, or just the flake if that is easier.
- **The ghost tint:** cold blue for a cold refusal, instead of the red ghost. The player sees "cold" before reading anything.
  - This only works if the ghost material takes a colour; skip it if not.

## The words (GM-checked)
| When | Line |
|---|---|
| Before the first fire (`!EngineCore.I.EverLit`) | **Too cold. Light the engine first** |
| After it, outside the heat | **Too cold here. Build in the heat** |

- **Code:** split `ColdSays` into two strings and pick by `EverLit` inside `Check`.
- Leave `Telemetry` and the bot alone; they don't read the text.

## On a refused click
Today, `TryPlace` returns silently when `Check` fails. When the refused reason is either cold line:
- The label does a quick nudge, ±4 px sideways over 0.15 s.
- The label's 1.5 s timer restarts.
- A dull "clunk" sound plays, or reuse the deny sound if one exists. No camera shake.

## Before the first fire: one hint, once
The first time a cold refusal happens before the first fire, the **prompt band** (918–958) shows **"Load the trays, then light the engine at the Pulpit"** for 4 s. Lighting needs a load first (`ignite_min_load`), so the hint names both steps and no key.
- Show it once per save, and only if the tutorial isn't already showing its own ignite step.
- After the first fire, never.

## Not in this item
- A visible edge of the heat on the ground. Art's radial frost already shows it (the art-frozen-ground redo).
