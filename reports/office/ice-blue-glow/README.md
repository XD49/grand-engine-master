# Ice blue glow on the machines (30 December 2026)

**Every warm glow on a machine can turn one ice blue, as bright as before.** It is behind `enemy.ice_blue_glow`, OFF. With it off nothing changes. How to turn it on: `reports/gate/SWITCHES.md`.

The colour is one stand-in for all of them, in `Swarm/SwarmGlow.cs` (0.25, 0.65, 1).

## What turns blue

| What | Note |
|---|---|
| The small machines' eyes, bite wind-up and hit flash | |
| The charger's vent and its two lights | |
| A sleeper's core, its light and its pulse ring | |

**What stays warm:** the core he carries on his back, and its light (the director, 29 December: final). With the switch on it is a small glow, 0.30 m wide, half sunk in his back, and its lamp is smaller and dimmer (0.5 strong to 1.5 m; today 8.4 to 6 m). One row sets it: `sleeper.carried_core_warm`, 1 = warm (default), 0 = blue like the machines.

## Proven

By `gate.txt`, in the crash world, no window. The gate makes a charger, takes the core by code and stops time while it reads.

- The switch is off by default. Off, all 10 glows it compares have the colours from before.
- On, 11 of 11 glows on machines are blue. The core on his back and its light keep their warm hue.
- On, 13 of 13 are as bright as before (within 2 %; the core on his back left out), and all 4 machine lights keep their strength and range.
- On, the ring is blue at 1, 3, 12 and 17 m in night fog, for the hunting eye, the calm eye, the charger's vent and a sleeper's core. At 1 and 3 m it is brighter than the glow outside it.
- On, 84 of 84 machines standing round him have a ring. The swarm's frame goes from 0.293 to 0.332 ms, all rings drawn in one call.
- On, with `sleeper.carried_core_warm` at 0, the core on his back and its light turn blue too.
- Off again, 13 of 13 are back.
- Planted fault (`gate_red.txt`): with the switch held off the gate fails 9 checks, 0 of 11 blue.

The first run failed on brightness. The glows fade by themselves, so its two readings were taken at different moments. The gate now stops time while it reads.

## The ring and the glow

A hunting eye is so bright that the picture clips it to white, warm or blue. So its middle stays white, and a blue ring and a blue glow lie round it.

**Far off** (from 9 m from the camera) it is the plain ring, as first built. **Up close** (3 m and nearer) the ring's edges are soft, the ring is full, and the glow reaches 1.7 eye radiuses, not 3. Between 3 and 9 m one becomes the other.

| Row | Now | What it does |
|---|---|---|
| `enemy.glow_ring_share` | 0.35 | how much of the eye is ring |
| `enemy.glow_size` | 3 | how far the glow reaches, far off |
| `enemy.glow_strength` | 3 | how strong the glow is |
| `enemy.glow_ring_bright` | 0.45 | how bright ring and glow are |
| `enemy.glow_near_m` | 3 | where "up close" begins; 0 = the plain ring everywhere |
| `enemy.glow_near_size` | 1.7 | how far the glow reaches up close |
| `enemy.glow_near_bright` | 1.8 | how much brighter it is up close |

## Not proven

- How it looks in motion. The pictures are still.
- A white day: at 25 m the glow is only a little brighter than the snow. That is a read-out, not a check.

## What the director should look at

- The bite, side by side: `2a_bite_wind_up_plain_ring_ON` (the first ring) and `2a_bite_wind_up_ON` (the new one). Which does he want? `enemy.glow_near_m,0` gives the first one.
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

## What the pictures show (30 December, 167 pictures on the graphics card)

- **The bite, today (OFF):** a plain white ball.
- **The bite, first ring:** a hard ring darker than the wide glow outside it. The glow washes over the rifle.
- **The bite, new ring:** a white middle, a full bright blue ring and a narrow soft edge. The rifle and the machine's body are clear of it. The ball itself still covers much of the machine's head, as today.
- **A group, by the fire and away from it:** small blue eyes with a ring; by the fire they stand out against the orange.
- **A waking sleeper:** a white middle with a ring, blue light on the snow. It is further off, so it has the plain ring. A frozen one is dark.
- **The core on his back,** from straight behind and from the side: warm orange, seated in his back, not a ball behind him.

Tool: `Swarm/Editor/IceBlueStills.cs`. The pictures are kept outside git, in `office-stills/ice-blue-2`.
