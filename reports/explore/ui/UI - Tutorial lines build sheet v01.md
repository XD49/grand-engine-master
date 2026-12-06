# UI Designer: Tutorial lines build sheet v01 (for Coder 1)
This places the COLD steps (`Systems - Tutorial COLD step v01.md`, C1-C4) and the one-time hints on the lean HUD. Everything is drawn on the real 6 Dec captures. Script: `tools/ui-mockups/tutorial_lines_v01.py`.

## Files (`reports/explore/ui/`)
- `UI - Tutorial lines build sheet v01.png`: 4 frames plus a timeline of what waits for what.
- Clean frames: `- c1`, `- c2`, `- c4`, `- raid`.

## Three slots (px at 2048x960)
| Slot | Where | Look | Used by |
|---|---|---|---|
| **Title** | centre (1024,282), 50 %, 29.4 %; one line, max about 640 px wide | 48 px bold, 3 px drop shadow; ice #78B4EB (C1), frost white #F0F6FF (C4) | step titles, **and** the system flashes (ENGINE STALLED / FROZEN). It is one slot, so they can never overlap |
| **Objective** | top-left: tick 20,40-24,62 + line at x 36, y 51 | 26 px bold #ECECEC, amber tick; no bar, no number | the step's goal. It **replaces** "Stage N + bar + number" while the step runs; Stage returns when it is done |
| **Hint** | bottom centre (1024,772), on a pill: text width + 36 x 40 px, y 752-792 (78.3-82.5 %) | 24 px regular, bone #ECE4CE on the panel #22252C at alpha 215 | one-time hints: C2 "Get inside the warmth", C3 "The frost stopped it", "Make clips from bars" |

## The steps
- **C1, first COLD:**
  - **Title** "The fire is out" replaces the ENGINE STALLED flash the first time; later colds show the flash.
  - **Objective** "Crank the Engine awake" stays until a ship refills the timer.
  - The ring turns ice blue (the lean HUD), so no cost words are needed.
- **C2 / C3 (hints, once per save):** "Get inside the warmth" / "The frost stopped it", shown in the hint slot under the running C1 objective.
- **C4, first full freeze:**
  - **Title** "Everything froze" replaces the ENGINE FROZEN flash the first time.
  - **Objective** "Bring coal to the fire" has **no 0/8**: the 8 coal pips in the freeze steps panel count it (Lean HUD build sheet v01).
  - Done at 8 coal + a ship, then the Stage line returns.
- **"Make clips from bars":** the same hint slot and the same rules. It triggers on the first empty clip while you hold an iron bar (Systems may set the trigger).

## Times
| | Fade in | Hold | Fade out |
|---|---|---|---|
| Title | 0.2 s | 2.5 s | 0.4 s |
| Objective | 0.3 s (starts as the title begins to fade) | until done; then the tick flashes amber 0.6 s | 0.3 s, then Stage returns |
| Hint | 0.3 s | until done, max 8 s | 0.5 s |

## What waits for what (no overlap; at most title + objective, or objective + hint)
1. **Title before hint:** a hint never shows while a title is up. It waits for the title's fade-out to end.
2. **One title at a time:** titles and flashes queue in the one slot. On the first freeze or first cold, the step title **is** the flash (not both).
3. **Raid:** C1 and C4 titles and objectives wait while a raider is within 20 m, **max 10 s**; then they show anyway (Systems). Hints wait the same way. The COLD timer, frost and ring never wait.
4. **Prompts:** a hint hides while a key prompt (key cap + verb, y 812-860) is up, and comes back after it. The hint pill sits 20 px above the prompt row, so it never touches it.
5. **Revving screen:** no tutorial lines while it is open (the band and gauges own the bottom). Anything due waits until you leave the rev view.
6. **Two hints due:** the first one queued shows first. The second waits until the first fades.

## Checked against locks
- **lead-hud-less-info:** the objective is one short line; the hotbar stays low; no sentences.
- The **flash style** is the same as the lean HUD build sheet v01.
- **systems-warm-ring-v01:** 8 coal + crank + ship. C4 shows no number; the pips count.
- **Systems tutorial COLD v01:** words as written, sentence case, no "!".
- **#41:** no raid banner; the tutorial waits instead.
- **Engine/world words only; no casino words.**
- **Red:** none used.
