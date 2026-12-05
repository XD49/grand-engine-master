# Sat 5 Dec: home GE check-up (Lead)
The director was at the home desktop from ~11:45, going through his waiting list one by one in chat.

## Decided today (all mailed to the PA)
- **Smelter LOCKED:** rev = charge, ship = release. Spec: `reports/explore/Systems - Continuous smelter spec v02 (LOCKED).md` (29f77268). Engine objectives page updated.
  - Cycle: ship -> BONUS timer 150 s x m (m = 1..2 by red depth) -> BASE 60% for 300 s -> COLD (smelting stops; needs the A2 hand crank).
  - A re-ship during the bonus replaces the timer only if it's longer.
  - Melt = the hot load is lost, a crack, then a 45 s no-rev cool-down.
  - Long burn I-III research.
  - Ship = the camera glides out to the centre light, then rev mode ends by itself; Esc always exits.
- **OPEN (asked, no answer yet):** the bonus ladder, Lead proposal:
  - cold ship (<~40% heat) = no bonus, straight to base
  - safe ship = 80% speed, 2.5 min
  - red ship = 100% speed, time and bars x m
  - Then Systems writes it into v02.
- **Fight:**
  - Evolution A.
  - Factorio numbers first, except clips = 1 iron bar -> 1 clip. He understood the reason and keeps 1 for now.
  - Swarmlings in raid 1: he tries it first (Fight Gym F4).
- **Turret split:** Coder 1 places, Coder 2 fires, the LD does the grey box + pads (pad spots still a proposal; card in ArtSource/Buildings/Turret/).
- **C4 + C6 + D3 confirmed**, starred picks.
  - The make tab = Factorio packed rows, no labels, big category tabs (v04, 4932b636, approved).
  - 9 item icons 13bfec4f.
- **Coder 1 order:** turret placing -> smelter build (+A2 crank + ship glide) -> C4 + D3.

## Merged / committed
- A1 rev/cool merged to main 77c75621: needle at the heat (cold 0), idle cool 0.5/s, stall at 0 after 4 s, idle 700.
- LD turret grey box 5757b008.
- UI C4 v02/v03/v04 mockups.

## In flight
- Coder 1: bot clip-craft rule + turret placing, on top of coder2/turret-fire dca6efb3 (waiting on a bot run). Then I merge the stack: evo-ammo 91481f08 -> turret-fire -> Coder 1 placing.
- Coder 2 (PC1): the Caller raider (coder2/caller, Gym only, knob-gated).

## Still waiting on him
Bonus ladder; Swarmlings try; new way to plan (3 questions); game plan starred questions; GM picks; LD picks; turret pads; C5 dolly try.
