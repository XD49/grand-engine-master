# Lead session log, 2026-12-03: heat A1 built, office mail, train ride answer

## Done (all on night/engine-draft1-unity, pushed)
- Piston feel: fix 58a81dc, sliders 751c28e (12/18 quick buttons), defaults top 6 / follow 30 (fdf81de).
- Heat carry-over A1, fully built: step 1 ba2bbca (one heat H, cooling, cold 0.5 power, heat panel, HUD ColdIn); steps 2-4 16e97ae (Power.Lift replaces the 40 s Surge, keep-hot, carried re-ignite start, luck_per_heat 0.01 → bigger stage pack).
- Playtest 3 notes f842d07 (idle hold until first Q, after-ship voice −6.9 dB, F entry at base rpm, third tuning panel).
- Knocker A test scene c74e81a (KnockerTest.unity only; screenshots in reports/art/tripo/prod-v01/unity-test/).
- Raid warning 7f7c276 + cdafa2b: Sfx.RaidWarning(side) at the raid CALL, 3D, −6 dB, never ducked; the Squeal is removed (Glowplug spawn shriek kept); Sfx.WindDip is a hook only.
- Office branches merged (systems, gm, ui, sound, art); many office decisions logged in Studio - Locked.md as "Not applied yet (office)".
- Train ride / 3 km: Coder 1 tech answer in reports/explore/Coder 1 - Train ride and 3 km world (tech answer).md; summary mailed to the office.

## Waiting on the director
1. Train ride: yes, doable. Blockers: save/load (~1-2 wk) + fight built around one base. Proof A ride test map ~3-4 days. Feel: the Deep at 1.2-1.8 km, 60-90 s at 18-20 m/s. Growing the locked 240 m map is their call; nothing starts until then.
2. Their playtest of heat A1. Luck: 0.01 makes every offer the bigger pack; Coder 1 suggests 0.003 (the director said playtest first).
3. AudioListener: move it onto the Driver, or leave it on the iso camera?
4. Office requests held for their word: P1/P2/P3 bot runs, tier 2 pry bar bug (Fight.cs ~573), Pacing Middle build + M-1..5 bots, Tier 3/Grow, HUD accent #F2B226 (HudV1.cs:11), Inspection Port bronze, first-hour minute logging, Knocker A open calls (hammer sinks 0.48 m; reach 1.2-1.7 vs 2.3 m; wind-up 1.0 s vs 0.45; walk 1.8 vs 2.4 m/s).
5. Lead card lead-playtest-2 on the Approval Board is still open.

## Parked
Pyramid z-fighting on F glide (overlapping cut-away meshes), point 9 near-engine shake/loudness by heat, HUD heat ring (UI pixel redo), Coder 2 stopped. Sound not checked by ear (base voice now 750 rpm).

## Notes
- Coder 1 session: local_34151e61-5289-4f54-851c-2bd3ada03a46. Only the Lead commits; leave _Recovery and Art's untracked ore v05/v06 alone.
- Use they/them for the director.
