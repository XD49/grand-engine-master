# 2026-12-09 Coder 1 - hand-over 2 (after PLAY-0, 0b, 0c)

Worktree `D:/Game Dev/GE-c5`. Last branch: coder1/play-0c, which is trunk aacd0073 plus the FeelTests fix 55b0a235. Suite 384/0/1 (385) after a domain reload.

## Play harness (AgentScripts/, untracked, outside Assets)

- `Play0.cs` is the driver. It provides:
  - `Begin`, `Walk(place, maxS, ts)` with places iron / coal / home / bunk / scrap / hopper;
  - `Mine`, `Watch(s, ts, fight)`, `Until`, `Face`, `FaceRaider`, `Knob`, `St`, `Fuel`, `BaseLine`, `Key`, `Speed`, `Freeze`.
- Probes:
  - `P0Warn.Watch`: timeline of call, horn, came and target changes.
  - `P0Clock`: raid clock read and save.
  - `P0Red.UntilRed`: freezes on a real hit, for red-edge stills.
  - `P0Spark.Hit`: one hit, freeze, sparks still.
  - `P0Feel`: frost and red levels.
  - `P0Gun.Spawn(d)`: raider d m away.
  - `P0Probe`: raider state.
- Gotchas:
  - Each `script run` compiles alone. Statics and event hooks do not carry over, and one file cannot see another AgentScripts class.
  - Most driver calls end with `timeScale = 0`. Call `Play0.Speed 1` before reading hints, frost or hp. A frozen game reads nothing new.
  - Play starts without a domain reload, so statics persist. Any static that must be fresh per session needs a `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` reset. That was the PLAY-0 held-E bug.
  - Aim matters for hints. With `Fight.Pitch` 15 the crosshair passes over a seam you stand on; look down (25-35) to get the mine hint.
  - Stills are LFS and the reports folder is a sparse checkout. A merge can drop files from the working tree. Read old stills with `git show HEAD:path | git lfs smudge`, and add new ones with `git add --sparse`.
  - knobs.csv: run `cut -d, -f1 GrandEngine/Assets/_Game/Resources/Data/knobs.csv | sort | uniq -d` before every push; it must print nothing.
  - Delete `C:/Users/User/AppData/LocalLow/DefaultCompany/Grand Engine (graybox)/ring1_save.json` after any run that saves, so the director starts fresh.

## Raid gate knobs gotcha

Lowering `ring1_first_visit_min_s`, `ring1_visit_base_s` and `ring1_visit_min_s` at runtime does not bring a raid. The site clock was already held back (`s.t` is clamped down while PlayT < FirstS and never jumps up). To force a raid in Play, set `Ring1Visits.Sites[i].t` near `interval - call_s`, or set the knobs in the csv before Play.

## Measured raid warning (feel_mute_old 1)

- -20 s: the call fires; the old Sfx is muted, so it is silent.
- -10 s: the Feel horn sounds.
- 0: they come.
- First building hit: the harder horn.

## Unchecked

- Sound loudness (nobody can hear).
- The right-mouse hopper guard by hand (code only).
- A new frost still after the latest trunk (the last one is p0-feel-01).
- The run-2 walk stall at (2,-60), not seen again in dry run 3.
- The raid clock after a load: it could not be reproduced. A real stop/start restored PlayT 500 → 511; the original note was wrong.
