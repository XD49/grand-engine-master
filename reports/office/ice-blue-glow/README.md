# Ice blue glow on the machines (29 December 2026)

**Every warm glow on a machine can turn one ice blue, as bright as before.** It is behind `enemy.ice_blue_glow`, OFF. With it off nothing changes. How to turn it on: `reports/gate/SWITCHES.md`.

The colour is one stand-in for all of them, in `Swarm/SwarmGlow.cs` (0.25, 0.65, 1).

## What turns blue

| What | Note |
|---|---|
| The small machines' eyes, bite wind-up and hit flash | |
| The charger's vent and its two lights | |
| A sleeper's core, its light and its pulse ring | |

**What stays warm:** the core he carries on his back, and its light (the director, 29 December: final). One row sets it: `sleeper.carried_core_warm`, 1 = warm (default), 0 = blue like the machines.

## Proven

By `gate.txt`, in the crash world, no window. The gate makes a charger, takes the core by code and stops time while it reads.

- The switch is off by default. Off, all 10 glows it compares have the colours from before.
- On, 11 of 11 glows on machines are blue. The core on his back and its light stay exactly as they were.
- On, 13 of 13 are as bright as before (within 2 %), and all 4 lights keep their strength and range.
- On, with `sleeper.carried_core_warm` at 0, the core on his back and its light turn blue too.
- Off again, 13 of 13 are back.
- Planted fault (`gate_red.txt`): with the switch held off the gate fails, 0 of 11 blue.

The first run failed on brightness. The glows fade by themselves, so its two readings were taken at different moments. The gate now stops time while it reads.

## Not proven

How it looks. No picture was made and no window was open.

## What the director should look at

- Do the machines read as cold and dangerous in snow, fog and at night? Is it the right blue?
- Can he still see a bite coming, and the charger's vent, against snow?

## Lights this switch does not reach

They are outside `Swarm`, so nothing was changed.

| Light | File | Colour today | Owner |
|---|---|---|---|
| The crash watcher's eye and beam | `CrashWatch/CrashWatchRig.cs`, colours in `CrashWatchSettings.cs:71` and `:77` | near white | Coder 3 |
| The find light on a sleeper box | `CrashWatch/CrashWatchPatrol.cs:132` and `:147` | teal | Coder 3 |
| The search light | `WatchBeam/WatchBeamSettings.cs:14` | white | the Lead, until an owner is named |
| The lighthouse | `FireScene/Night/NightLighthouse.cs:16` | warm white | the Lead |

Fires keep their colour.

## What the pictures show (29 December, one run on the graphics card)

**Close up, the switch changes nothing he can see.** A hunting machine's eye is so bright that the picture clips it to white, warm or blue. The bite pictures and the white day picture are the same, pixel for pixel, OFF and ON. The blue shows only from about 12 m at night, where the fog dims the eye.

Why: the hunting eye is (9, 4.5, 1.6) in `Swarm/SwarmRig.cs:1011`. At the same brightness the blue is about (2.2, 5.8, 8.9), and everything over 1 becomes white. The calm eye, about (0.5, 1.2, 1.9), should keep its blue, by the numbers; no picture shows it.

So "as bright as before" and "blue up close" cannot both hold for the hunting eye. To be blue it must be about 7 times weaker, or have a white middle with a blue ring. That is for the director. Nothing was changed.

Tool: `Swarm/Editor/IceBlueStills.cs`. The pictures are kept outside git.
