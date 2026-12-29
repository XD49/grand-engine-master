# Ice blue glow on the machines (29 December 2026)

**Every warm glow on a machine can turn one ice blue, as bright as before.** It is behind `enemy.ice_blue_glow`, OFF. With it off nothing changes. How to turn it on: `reports/gate/SWITCHES.md`.

The colour is one stand-in for all of them, in `Swarm/SwarmGlow.cs` (0.25, 0.65, 1).

## What turns blue

| What | Note |
|---|---|
| The small machines' eyes, bite wind-up and hit flash | |
| The charger's vent and its two lights | |
| A sleeper's core, its light and its pulse ring | |
| **The core he carries on his back, and its light** | **Listed apart: this is loot in his hands, not a machine. The director may want it to stay warm.** |

## Proven

By `gate.txt`, in the crash world, no window. The gate makes a charger, takes the core by code and stops time while it reads.

- The switch is off by default. Off, all 10 glows it compares have the colours from before.
- On, 13 of 13 glows are blue, 13 of 13 as bright as before (within 2 %), and all 4 lights keep their strength and range.
- Off again, 13 of 13 are back.
- Planted fault (`gate_red.txt`): with the switch held off the gate fails, 0 of 13 blue.

The first run failed on brightness. The glows fade by themselves, so its two readings were taken at different moments. The gate now stops time while it reads.

## Not proven

How it looks. No picture was made and no window was open.

## What the director should look at

- Do the machines read as cold and dangerous in snow, fog and at night? Is it the right blue?
- Can he still see a bite coming, and the charger's vent, against snow?
- Should the core on his back be blue too, or stay warm?

## Lights this switch does not reach

They are outside `Swarm`, so nothing was changed.

| Light | File | Colour today | Owner |
|---|---|---|---|
| The crash watcher's eye and beam | `CrashWatch/CrashWatchRig.cs`, colours in `CrashWatchSettings.cs:71` and `:77` | near white | Coder 3 |
| The find light on a sleeper box | `CrashWatch/CrashWatchPatrol.cs:132` and `:147` | teal | Coder 3 |
| The search light | `WatchBeam/WatchBeamSettings.cs:14` | white | the Lead, until an owner is named |
| The lighthouse | `FireScene/Night/NightLighthouse.cs:16` | warm white | the Lead |

Fires keep their colour.
