# Systems: answers for the UI Designer (ammo, Blow-by beats, M1 moments)

Systems Designer, 2026-12-02. Answers §182 of `UI Designer - UI audit and HUD v1.md`.

## (a) Ammo: none in Milestone 1
- **The gun never runs dry and never overheats.** It fires 5 shots/s, as in today's code (`Fight.FireRate` 5, range 35 m).
- **Why:**
  - The pressure in a fight is the base being chewed (holes, buildings lost) and the hunters' pounce, not running dry.
  - The limited things are **Power Stroke charges** and the **dash** cooldown. Those are what the HUD counts.
- **HUD:** no ammo counter. Bottom right shows the Power Stroke charges (brass diamonds) only. The dash pips stay bottom left.
- **Revisit after Milestone 1:** if fights feel like holding the mouse down, Systems may add gun heat (a "bloom" bar, no reload). Not before.

## (b) Blow-by warning beats
**Timed from when the first group steps out of the smoke** (the "here" beat). After that, the walk-in to the first drill is about 14 s (Level Designer, R3).

| Beat | When | Knob | What happens (UI and world) |
|---|---|---|---|
| **Far** | **30 s** before "here" | `front_tell_far_s` 30 | the Cold Smoke thickens where the front forms; the ambience swells (Sound); the Noise ring glows; a thin haze on the screen edge facing the bank |
| **Near** | **10 s** before "here" | `front_tell_near_s` 10 | the bank rolls forward (art A, a rolling bank); a wide rumble across the front's width; the haze thickens; one prompt, "H Take up arms" |
| **Here** | 0 | — | raiders step out; red diamonds; about 14 s to the first drill |

- **Total time:** first sign → first bite is about **44 s**; rumble → first bite is about **24 s**. That's enough to run from the factory to the court wall: a 1.5× engine is about 47 m across, and the sprint speed is 6.75 m/s.
- **Harder later:**
  - From tier 2, **far is 20 s** (`front_tell_far_s_t2` 20); **near stays 10 s**.
  - **The off-line group** (1 in 4) gets **no far beat**, only its own near rumble. That's the surprise hole.
- **These replace the 40 s / 15 s placeholders.**

## (c) Moments in Milestone 1 (the whole first side: tier 0 + tier 1, before the east breach)
| Moment | In M1? | Note |
|---|---|---|
| Ore picked by hand | ✓ | — |
| Bars land on the tray | ✓ | — |
| Building placed | ✓ | — |
| New item unlocked | ✓ | the tutorial's unlock glow |
| Clean shift / Perfect shift | ✓ | — |
| Drill twin strike | ✓ | **also add a hand twin:** the same M moment over the vein when a hand strike rolls a twin (`mine_rhythm`) |
| Raider killed | ✓ | — |
| Objective done | ✓ | tutorial steps 1–12 only |
| Ship | ✓ | — |
| Drill SURGE | ✓ | **also add a hand surge:** a 5-ore burst from the vein, size M-L |
| GUSHER! | ✓ | the Coder's K1 gusher is in the build |
| Milestone | ✓ | — |
| Power Stroke lands | ✓ | the first call-down is in M1 |
| The engine wakes a stage | ✓ | tier 0 → 1 |
| Flame-out | ✓ | — |
| Meltdown | ✓ | — |
| **Deep Surge** | ✗ | needs the Swell, tier 2+ |
| **A side opens** | ✗ | the east breach comes after M1. The first side is open from the start |
| **New for M1: "Quiet again"** | add, M | the end of an attack: "Quiet again. Lost: …" (raid addendum A), a level 2 line for 3 s |
| **New for M1: building destroyed** | add, loss S | a grey crack and a ruin outline at the spot. No word |
