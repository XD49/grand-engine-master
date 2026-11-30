# Report: slice 2, fight-mode prototype

Date: 2026-11-30. Branch `night/v8-casino`. `main`, v7.4.1 and v7.5 are untouched.
Plan: `reports/Plan - slice 2 fight mode prototype.md`.

## What's in
- **The switch (H):** the camera swoops from the isometric view to over the Diver's right shoulder in 0.6 s, and back.
  - The mouse turns the view; WASD moves relative to it.
  - The camera pulls in near buildings instead of clipping.
  - In fight mode, building is off. E still mines, scoops and takes.
- **Moving and aiming:** hold Shift to run (1.5x). Hold right-click to aim (closer camera, narrower view, slower turning).
- **The gun:** hold left-click. 5 shots/s, 1 damage, 35 m. It has a tracer, a muzzle flash, shell casings, recoil, a hit flash on the target, a "tick" sound and a hit marker.
- **Gleaners:** small, fast, lantern-headed. 3 hits to kill.
  - They go for jackpot piles first, then chests, then drill buffers, then the engine's bar tray at an open side.
  - Each one carries up to 6 ore and runs home. If it escapes, the ore is gone. A loaded one is slower.
  - They bite the Diver (5 damage) and chew through anything in their way: walls, chests, drills, machines.
- **Brutes:** from minute 10. Big, slow, 12 hits. They smash anything in their path (15 damage to you).
- **Every kill is a spin (odds shown when it pays):**

| Drop roll | Gleaner | Brute |
|---|---|---|
| +2 ore (Brute: +4) | 1 in 4 | 1 in 2 |
| mini jackpot, 6 ore (Brute: 12) | 1 in 40 | 1 in 10 |

- **You can be hurt:** 100 health, healing 5/s after 6 s out of combat. At 0 you go down: your carry spills as a pile, and after 8 s a drop pod brings you back at the engine.
- **Your base can be wrecked:** buildings have 10 hp, walls 30. A wrecked building stops and smokes, as after a meltdown. It mends for free as you walk past (see deviations).
- **Walls:** a new 1x1 building for 2 iron bars, in Logistics and on the quickbar (it takes the combo arm's slot).
- **Attention and raids:** Attention rises with jackpots (+12), GRANDs (+35) and ships (+3 per multiplier step), and cools 1 every 10 s.
  - Raids come every 3 minutes from minute 6, with 2 Gleaners at 0 Attention up to 12 at 100.
  - They come only at open sides, leaning toward the side with the most loot.
  - A banner and an edge arrow give 20 s warning with the side and size.
- **The heart:** a Gleaner at the engine steals 2 bars from the tray and cracks integrity 0.5% per bite. It leaves after 4 bites. Below 30% the HUD warns you.
- **Front lines and breach raids:**
  - Only the south side is open at the start. Each stage clear gives a breach charge.
  - Hold E at a sealed side of the engine to start a breach.
  - After a 20 s warning come 3 waves over 60 s, about 1.5x a raid, with a Brute in the last wave from stage 2.
  - **Win:** the side opens, its power goes live, and a breach spin pays 12–24 of that side's ore (1 in 10 triples). Raids then pause for 60 s.
  - **Fail:** go down and the seal shuts. You keep the charge and can retry after 2 minutes.
  - Normal raids pause during a breach.
- **The engine strike:** every ship sends a wall of light out from the engine (12 m + 6 m per multiplier step and fire tier, up to 45 m). It kills every Gleaner it passes, and they drop their loot.
- **HUD:** an Attention bar with the raid timer, breach charges and cooldown, raid and breach banners, an edge arrow, "!" markers with loot counts over Gleaners, the crosshair and hit marker, and a health bar.
- **Closed sides got richer veins:** 4 per sealed side, so opening one is worth it.

## Checked by hand in the Editor
- **The switch and camera** (`Screenshots/f_fight1.png`): over the shoulder, crosshair, health bar and raid banner all show.
- **Gleaners steal:** 3 of them took an 8-ore pile and escaped in about 10 s, and bit the Diver from 100 down to 20.
- **The strike from the ground** (`Screenshots/f_strike.png`): a wall of light rolls past the Diver and killed all 6 raiders. One kill rolled a mini jackpot.
- **A failed breach:** downed mid-breach → seal shut, charge kept, 120 s cooldown, the breachers went home, and the pod brought the Diver back at full health.
- **A won breach:** east open, power live there, breach spin paid, raids paused for 60 s.
- **Console:** no errors.

## Bot numbers (3 runs of 40 game minutes at x4)
The bot plays in Build mode. It shoots any Gleaner within 14 m from the hip, chases thieves between jobs, and starts a breach as soon as it has a charge and no raid is due within 60 s.

| | Run 1 | Run 2 | Run 3 | Slice 1 re-test |
|---|---|---|---|---|
| Raids | 11 | 11 | 10 | — |
| Breaches won / failed | 3 / 0 | 3 / 0 | 3 / 0 | — |
| Kills | 145 | 187 | 146 | — |
| Ore stolen (of strikes) | 259 of 2,911 (8.9%) | 13 of 3,762 (0.3%) | 125 of 2,943 (4.2%) | — |
| Downs | 0 | 0 | 0 | — |
| Buildings wrecked | 16 | 12 | 12 | — |
| Engine bites / cracks | 0 / 0% | 0 / 0% | 0 / 0% | — |
| Stage 1 cleared | 6.4 min | 6.8 | 6.3 | 8.9 / 7.5 / 6.3 |
| Stage 3 cleared | 24.1 | 23.2 | 25.5 | 16.5 / 16.3 / 15.0 |
| Stage 4 cleared | 34.6 | 34.6 | 39.5 | 20.8 / 21.2 / 19.7 |
| Stage 5 cleared | — | — | — | 30.8 / 28.9 / 26.6 |

**Against the plan's checks:**
- **Nothing broke:** no console errors in any run. ✅
- **Raids happen, and the strike stops some:** 10–11 raids per run. ✅
- **Ore lost under 15% of mined:** 0.3–8.9%. ✅
- **Buildings wrecked per raid:** about 1–1.5, never the whole floor. ✅
- **Engine integrity stays above 50%:** no raid reached the engine at all. ✅ (maybe too safe)
- **Every breach runs:** 9 of 9, each one won in about 1.5 minutes. ✅ But **0 fails and 0 downs** means the bot's perfect aim makes breaches too easy. Your hands will tell us the real difficulty.
- **Stage pace within 15% of slice 1:** ❌ **Not met.**
  - Stage 1 is on pace.
  - From stage 3, the bot is **40–75% slower** and doesn't clear stage 5 in 40 minutes.
  - **Likely causes, not yet proven:**
    1. Wrecked buildings stay broken until the bot happens to walk past.
    2. Gleaners empty chests and drill buffers mid-line.
    3. Each breach costs about 1.5 minutes.
  - **Not tuning this (your call, 2026-11-30):** today's 40-minute stage pacing will be replaced by the 16–24 hour tier plan (`Design - progression and tech tree.md`), so matching slice 1 no longer matters. Pace gets tuned once the tree is in its data table. For now the question is only whether the loop is fun.

## Casino words removed (your rule, 2026-11-30)
- **Everything players can see or dig up uses engine words.** That covers in-game text, class and field names, file names, telemetry keys and code comments:
  - Slots → Surges
  - JackpotPile → Spill
  - jackpot → Surge, GRAND → Deep Surge, pot → the Swell
  - hot floor → Resonance, spin → strike, double → twin
  - Gleaner mini jackpot → hoard, breach spin → bounty, triple → x3
- **Checked in the Editor** (`Screenshots/f_words.png`): "SURGE! … (hold E to gather it)" and "RESONANCE 58s  Surge 1 in 120  SWELL 25".
- **Still in casino words:** only the design docs in `reports/`, which stay out of builds. Also the branch name `night/v8-casino`, and the project folder "Dopamine Factory", which is outside the Unity project and not in builds.

## Deviations from the plan
- **Repair** stays the free walk-past mend from v7, instead of "hold E, half the recipe". It's simpler, and we can add a cost if repairs feel free.
- **On a failed breach** the leftover breach Gleaners go home instead of fighting on as a raid. Fighting on felt like piling on after a loss.
- **The breach spin** is a fixed roll (12–24 ore, 1 in 10 triples), not based on kills, because winning already needs every wave cleared.
- **No extra ship mend:** the engine mends through the parts you feed it, as now.
- **Engine bites crack 0.5%,** not about 1%, and a Gleaner leaves after 4 bites, so one bad raid can't end a world.
- **Breach waves** are 30 s apart (60 s of waves after the 20 s warning) rather than over about 90 s. The last wave usually takes another 20–30 s to clear.

## For your hands (the real test)
The bot can't judge feel. Please try:
1. **The switch:** is H plus the 0.6 s swoop right? Is the shoulder camera too close or too far?
2. **Aim:** mouse speed, right-click zoom, how hits feel.
3. **Raids:** scary or annoying? Do walls feel worth building?
4. **A breach:** does opening a side feel like a big moment?
5. **The strike from the ground:** does it feel like an orbital strike?
