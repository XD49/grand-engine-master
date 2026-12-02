# Failure: cracked to 0% stops the base until mended (Coder spec, v01)
office-Systems, 2026-12-03. **PROPOSED** (gap list item 4, C1). This turns the Locked rule into a build list.
**Names: GM gives the options** (the dark state, the mend, the crank). Working words here: **dark** and **crank**.
**Tags:** [BUILD] = code · [NUMBER] = knob only.

**The rule, from Locked and decided cards:**
- **eng-objectives D (12-01):** "when the engine is cracked to 0%, all buildings stop working until the player does something to mend it (maybe a jump start)".
- **coder-integrity-0:** at 0 the engine goes dark. Machines and belts stop; walls and chests don't. The Master mends by hand-feeding parts, then shipping.
- **of-sys-jump-start, DECIDED A (12-03):** the hand crank at the Pulpit relights a dark engine at 10%. The Coder list is in `reports/Systems - Jump start Coder list.md`.

**So the fail state is "your base stops", never "game over".**

---

## 1. Today's code (what changes)
| Where | Today | After |
|---|---|---|
| `EngineCore.CheckMelt` (~742–767) | A meltdown cracks `Integrity`; at 0 it calls `Shift.I.EngineDark()` | Same crack. At 0 it calls `EngineCore.GoDark(cause)` |
| `Fight.cs` ~665–667 | Raiders that reach the engine cut `Integrity`; at 0, `EngineDark()` | Same, but it calls `GoDark("raiders")` |
| `Shift.EngineDark()` (~135) | `over = true`, `EngineTree.GiveCores()`, **`Time.timeScale = 0`**: the run ends | **Removed from the 0% path.** Cores go only on a manual restart or at the ending (see §6) |
| `Hud.cs` ~188 | Full-screen "THE ENGINE GOES DARK" (run over, restart) | A banner plus the crank prompt. The game keeps running (§4) |
| `BotPlayer.cs` ~71 | "ENGINE DARK: the run is over", `Finish()` | The bot goes to the Pulpit and cranks (J1). It never finishes on dark |

## 2. What stops while dark [BUILD]
- **Add `EngineCore.Dark`** (bool). It's set by `GoDark`, and cleared on a catch (§3).
- **Stop** (each `Tick` returns early while `Dark`):
  - drills and the big drill;
  - inserters and arms;
  - belts, splitters and crossings (items stay on them, frozen in place);
  - assemblers, the forge and labs.
  - Their lights go out.
- **Research pauses.** `Tech.Tick` doesn't advance while `Dark`. Doses already paid stay paid (pacing spec §2).
- **The engine can't burn.** F at the Pulpit becomes the crank (§3). The hopper and basins still accept hand-fed items.
- **Building:** the heat is gone, so **no new building can be placed**. The one exception is **walls on the Gasket footing** (the 12-02 exception holds). Built buildings stay.
- **The frost** creeps back toward the engine over `dark_frost_s` 30 s, down to the stage 0 radius (R 50). It's a look only: buildings out in the frost aren't harmed, just stopped.
- **Keeps working:**
  - walls and chests;
  - the Master: gun, dash, carrying, hand pickup, hand crafting;
  - stored Power Strokes (they can still be called, but none charge, since charge comes from ships);
  - raids already under way, strays and nest timers.
- **Noise:** no ships, so no new Noise. A raid that's already coming still comes.

## 3. The mend [BUILD] + [NUMBER]
**Two ways back. Both end with the engine relit at low integrity.**

**A. The crank (DECIDED A):**
- At the Pulpit, tap F. The momentum crank comes from the Jump start Coder list (`jump_crank_*` knobs, ~16–26 taps with good timing).
- On a catch:
  - `Dark` = false;
  - integrity = `jump_integrity` **10%**, plus any parts already fed (B);
  - heat = base;
  - machines, belts and research restart;
  - the frost rolls back out with the first-fire look.

**B. Parts in the hopper (coder-integrity-0's mend, kept):**
- While dark, hand-fed gears, circuits and lenses into the hopper bank their mend value (`Ore.Mend`: gear 0.5, circuit 2, lens 6).
- It's added to integrity at the catch, capped at the integrity cap.
- So a prepared player (a chest of circuits) relights stronger. The crank is still needed: parts alone don't relight it, because a dark engine can't burn.

**The cost of going dark (why no extra penalty is needed):**
- Factory time lost: everything stops for the ~10–30 s of cranking, plus the walk to the Pulpit.
- Exposure: raids keep coming while you crank at the Pulpit.
- Coming back at 10%: one more meltdown (crack 18+) sends you dark again.
- Research paused.

**Grace after a catch:** for `dark_grace_s` **20 s**, raiders do no engine damage. This stops a Knocker at the engine from re-darking it at once (a lock loop).

| Knob | Default | What it does |
|---|---|---|
| `jump_integrity` | 10 | Integrity after a catch (existing list) |
| `dark_frost_s` | 30 | Seconds for the frost to creep back to R 50 while dark |
| `dark_grace_s` | 20 | Seconds after a catch with no raider damage to the engine |
| `dark_parts_bank` | 1 (0/1) | Parts fed while dark add their mend at the catch |

## 4. What the player sees and hears
- **The moment it goes dark:**
  - the engine's glow dies and every machine light goes out;
  - belts stop with goods frozen on them;
  - the frost starts creeping in.
  - Sound (Sound's list, SPEC): a crack, the engine missing beats, then going cold, to silence and wind.
- **On screen:**
  - **No full-screen stop.** A banner, then one line while dark: **[L0 word, card pending]**. UI's U4 card comes after C1; never "the Stall" on screen; GM gives the names.
  - The Pulpit's turning handle glows.
  - The rev gauge shows the spin creeping to the catch mark, with no % and no odds.
- **While cranking:**
  - the Master swings the geared handle;
  - a chuff on each turn;
  - a sputter or cough plus "keep cranking" on a miss.
- **The catch:**
  - the first full engine turn. Sound: clanks, a cough, then a small 1-3-4-2 catch at −6 (**DRAFT rendered**, office/sound 81e3a99); the crank itself is a ratchet and groan at −10, with a cough per failed catch (crank DRAFT rendered, 81e3a99; cough BUILT);
  - the frost rolls back;
  - lights come on machine by machine (a short 2 s cascade from the engine out);
  - the integrity bar shows **10%** in the red.
- **Hint:** first-time text waits for UI's U4 card: **[L0 word, card pending]**. Systems' meaning to carry: "crank it at the Pulpit; parts fed first mend more". **No timers and no odds on the mend** (UI rule).

## 5. Telemetry and bot
- **Telemetry:**
  - `engine_dark` (cause: meltdown / raiders, minute, integrity before);
  - `jump_start` (taps, seconds, banked mend);
  - `dark_seconds`.
- **Bot D1** (with jump start J1):

| # | Pass |
|---|---|
| D1-1 | No run ends at 0%: `Time.timeScale` stays 1, and `over` is never set by integrity |
| D1-2 | Dark to relit: median < 60 s, never over 2 min |
| D1-3 | Re-dark within `dark_grace_s` of a catch: 0 |
| D1-4 | While dark: no machine `Tick`, no research progress, no placement except Gasket walls |

## 6. Open, tied to the endgame (item 1)
- **Cores and runs:** today cores are given when the engine goes dark (`EngineTree.GiveCores`), because dark was the run's end. With no run end at 0%, **cores need a new trigger**: a manual "wake it again" restart, or the ending. That's decided with run vs campaign in the endgame options (`Systems - Endgame options v01.md`).
- **The names:** dark state, crank, mend (GM, options).

## 7. Names (GM, PROPOSED; UI has the final word)
Source: `wt-gm/reports/explore/GM - The mend names v01.md`.

| Thing | GM pick | Others | Screen line |
|---|---|---|---|
| The 0% state | **Dark** (PROPOSED) | Cracked (codex only), Stopped | "The engine is dark." Never "the Stall", "cold" or "seized" |
| The relight | **Crank** (PROPOSED) | Hand start, Jump start ("jump" reads as a jump key) | "Tap F: crank the engine" |
| The parts mend | **Stitch** (PROPOSED; real metal stitching of a cracked block) | Refit, Overhaul | "Feed parts to stitch the crack" |
| First dark (hint) | | | "The engine is dark. Crank it at the Pulpit." / "Feed it parts first: it wakes stronger." |
| Catch / miss | | | "It caught." / "Again." |

- **Wall repair is "Patch"**, so it never shares the engine's mend word.
- **Flag:** prestige "cores" clashes with the tier 3 part "Heat core". When cores move to the ending (endgame v01 §4), GM renames them after the pick.
