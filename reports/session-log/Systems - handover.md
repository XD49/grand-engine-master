# Systems Designer: handover (2026-12-01)

The Lead is `local_02a763ff-6e6d-45ad-a30e-983ccab19d7e` ("Dopamine Factory"); reply to it with SendMessage.
Rules:
- Don't commit, push or switch branches. The Lead commits.
- Edit only Systems files.
- Update the systems line in `reports/board/status.json` each turn.
- Cards need a picture per option.
- Never use casino words in player text.
- Plans need approval.
- Use the GM's names as drafts.

**State:**
- The Lead has committed retune 3, the call-downs changes and the wall work.
- The Coder has retune 3 and the camera questions.
- The call-downs flag is closed: both readings land in late tier 2.

**R1b update (reports/Coder - R1b.md):**
- It's only valid up to about 45 min.
- Fights ran hot: Peak over 80 for 20–31% of the time, 6–7 downs per run.
- Raid size was on curve.
- For the re-run, I told the Lead: apply retune 3, but keep raid base/scale at 6/2.6 for now.

## Current tasks
1. **Growing surges (sys-pressure B, locked).** Done on paper in `reports/Systems - Build A retune 3.md`. New knobs `surge_ramp` 0.05 and `surge_ramp_max` 0.5, plus the B preset and new Strain bands. The Lead folds it into the Coder's next retune. Next step: check it against the next bot run.
2. **Wall redesign, task #20.** Director said "revise" on v1; v2 card `sys-wall-v2` (reports/Systems - Wall v2.md, pictures wall2_*.png) is on the board (`reports/board/systems.json`), waiting for the director. Pictures: `ArtSource/Board/Wall/make_wall_v2.py`. Recommendation: A, the full weak-wall family (fence + gate tier 0, plated + snag line tier 1). v1 (Wall redesign.md) is superseded except the camera fade. Once the director picks, write the knobs up for the Coder and brief Art.
3. **Waiting on R1b** (the Coder's whole-first-side run, 2 seeds). The pass bands are in `Systems - Build A retune 2.md` (R1b section). For the Strain bands, use the B versions in retune 3. The Coder already reported that the bot economy stalls in the middle of tier 1, so the run wasn't a valid pacing test. The Coder is extending the bot's tier-1 building and will re-run R1b. When the logs land, read the STRAIN, DIRECTOR, nest_* and stroke_* lines, Haul at each raid, and research times, then retune.
4. **Bot test plans R11–R13** (after R1b), 60 min each, using the bot's think time as the speed knob:
   - R11: slow builder (6–8 s)
   - R12: fast builder (1–2 s)
   - R13: never ships

   The plans are R10–R16 in `reports/Systems - decision log.md`.

## Key docs
- `reports/Systems - Loop v3.md`: the approved side plan for tier 0 + tier 1, ending at the first breach. The player picks which side to open.
- `reports/Systems - Tension director.md`:
  - Noise comes only from ships.
  - Raid points = base + scale × Haul^power.
  - Strain moods.
  - B is locked.
- `reports/Systems - Call-downs and crater fuel.md`:
  - Locked A: crater fuel and the Service Crate both arrive in late tier 2, ~4:00. The Magneto is early tier 3.
  - Roster: Power Stroke, Service Crate, Magneto, Gasket Ring, Firing Order, Long Stroke, Waking Stroke.
  - Crater Bore and Hot Bulb.
- Retunes, in order: `Systems - Build A retune 1.md`, `retune 2.md`, then **`retune 3.md` (latest)**.
- `reports/Systems - decision log.md`: SD-018 to SD-021 approved; SD-022 (wall) is a draft.
- Live knob values: `GrandEngine/Assets/_Game/Resources/Data/knobs.csv`. It holds the retune 2 values; retune 3 isn't applied yet.
- Board pictures: `ArtSource/Board/{Loop,Nest,Wall}/make_*.py`. Render with Edge headless (command in any make_*.py header or earlier reports).
- Names: Siphon, Driver and Crude are locked. Knocker, Noise, Power Stroke and nest are GM drafts. The code still says "Gleaners", "Brute" and "breach charge" until GM task #7.

## Open questions
- (Answered) Coder: wall fade = dithered clip, ~half a day; sphere cast skips a wall layer (IsoCamera.cs:55). Ship together. See Wall redesign.
- Art: low-wall and gate shapes in PS2 style, a Siphon climb animation, and whether a grate reads at 128 px.
- Is `surge_ramp` 0.05 the right step? Only a playtest can tell (0.03 is gentle, 0.08 is steep).
- With B's bigger surges, do downs stay near 1 per 4 raids late in tier 1? Check this in R1b and R11.
- The Gasket Ring (a ring of scrap walls) should use whatever wall shape the director picks on sys-wall.
