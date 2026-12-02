# Jump start (hand crank): Coder list and bot plan (for home)
office-Systems, 2026-12-03. The rule is `reports/explore/Systems - Jump start.md` §3b. The director picked A on of-sys-jump-start: *a realistic hand crank, many taps, the tap count found in testing, the same idea as the Mechanic Lab's hand crank.* Every number is a knob.

---

## Step 1. Port the Lab crank (`studio-board/studio.html`)
- Port `crankTap()`, the bleed in the update loop, and the chuff check (one chuff per 720° of shaft) into a small `JumpCrank` on the engine (next to `EngineCore`).
- Per tap: `spin += jump_crank_push × (inTime ? jump_crank_timing_mult : 1) × (1 − 0.4 × spin)`, where inTime means within `jump_crank_window_s` after the last chuff.
- Every frame: `spin −= dt × jump_crank_bleed × (1 + 2 × spin)`, never below 0. That is the Lab's 0.22 + 0.45 × spin, slowed down.
- At each chuff: if `spin ≥ jump_crank_catch`, roll `jump_crank_catch_odds`. A catch relights the engine; a miss is a sputter.

## Step 2. When it's offered, and what a catch does
- Offered only while integrity is 0 (dark). Prompt at the Pulpit: "Tap F: crank the engine" (UI sets the final words).
- A catch sets integrity to `jump_integrity` 10%, heat to base, and restarts machines and belts. Log `Telemetry "jump_start"` with taps, seconds and in-time taps.
- Leaving the Pulpit lets the spin bleed away. Raids keep coming (Noise rules unchanged).
- The locked line "no jump start for now (option c)" changes to: at 0, mend by parts and ship **or** crank it at the Pulpit.

## Step 3. Feel hooks (for Art and Sound, through the Office Lead)
- Each tap swings the Master's arm on a geared turning handle (a barring gear), synced to the chuffs, as hand-crank design point 7 says.
- The rev gauge needle shows the spin creeping toward the catch mark. No % and no odds on screen.
- A catch is the first full engine turn; a sputter is a cough and "keep cranking".

## Knobs (range, default)
`jump_crank_push` 0.02–0.2, 0.05 · `jump_crank_timing_mult` 1–2.5, 1.7 · `jump_crank_window_s` 0.08–0.3, 0.16 · `jump_crank_bleed` 0.02–0.22, 0.04 · `jump_crank_catch` 0.3–1, 0.6 · `jump_crank_catch_odds` 0.3–1, 0.65 · `jump_integrity` 5–25, 10 · `jump_at_cold_nofuel` 0/1, 0

**The tap-count dial is `jump_crank_push`.** At 0.05: ~16–26 taps with good timing, ~30–45 tapping blind.

## Bot plan (PC1, home)
| Batch | Runs | Measure | Pass |
|---|---|---|---|
| J1 | Force integrity 0 with no parts, 4 runs, seeds 0–3 | taps and seconds to relight, sputters | Relit within 60 s every time; never dark over 2 min |
| J2 | Push 0.03 / 0.05 / 0.08, bot tapping at 2.5/s, half in time | taps to relight | A table for the director's "how many taps feels good" test |
