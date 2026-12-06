# Coder 2 - M0-3 fight commands v01

Recode audit item M0-3, the fight part. Branch `coder2/m0-3`.

## What changed

- **The gun is a command.** The trigger (player `Fight.ShootFromCamera`, the bot `Fight.BotFire`) checks `Fight.CanFire()` and sends `Cmds.Shoot(from, dir, muzzle)`. The host applies it in `Cmds.ApplyShoot` (new `CmdFight.cs`): player alive, sane aim, `Fight.TakeRound()`, then `Fight.HostShoot` (spread, raycast, damage). Recoil and camera kick stay local to the shooter.
- **The Power Stroke is a command.** The rev and its grade stay local (like Shift). `StrikeCall.Call` now only checks and sends `Cmds.Strike(at, grade)`; the host runs the old body, renamed `StrikeCall.Land`. Two calls in one frame: only one lands (the host's recovery floor refuses the second).
- **The view reacts to the applied command** (`Cmds.OnResult` hook `FightView`): tracer, shot/hit sounds, hit marker, sparks and hit stop from `Fight.LastShot`; the stroke's shift tone.
- **Hit stop is view-only.** It never touches `Time.timeScale`. It is a short white flash (HudFight) + a camera kick, run on unscaled time. The host sim keeps its speed.
- A `Cmd` has no vector fields yet, so a shot's/strike's points wait in a small dictionary in `CmdFight.cs` keyed by the command id. Networking will move them into the command.

## Every line touched in Coder 1's files

**Cmd.cs**
- `CmdKind` enum, at the end (after `CraftClip`): `Shoot,` and `Strike,` (with comments).
- `Apply` switch, after the `Mine` case: `case CmdKind.Shoot: return ApplyShoot(c);` and `case CmdKind.Strike: return ApplyStrike(c);`.

**StrikeCall.cs**
- `Call(Vector3 at, int r)` is now a one-line sender: `if (!Unlocked || Stored.Count == 0 || FloorLeft > 0f) return false; Cmds.Strike(at, r); return true;` (comment line above updated).
- The old `Call` body is unchanged but renamed `public static bool Land(Vector3 at, int r)`.
- In that body, `Sfx.Shift(r, 0);` was removed (the view plays it now); a comment was added on the `dmg` line.

**BotPlayer.cs**
- Line 1223: `if (r >= 0) { shots++; hits += r; }` → `if (r >= 0) shots++; hits = Fight.BotHits;` (BotFire now returns 0; the host counts the bot's hits).

**tools/bot/fight.cs**
- Line 29: added `hits0 = GrandEngine.Fight.BotHits` to the start.
- Line 40: `if (r >= 0) shots++; hits = GrandEngine.Fight.BotHits - hits0;`.

## Knobs (appended)

- `fight_hitstop_kick,0.12` — camera kick on a big kill.
- `fight_hitstop_flash,0.18` — white flash alpha during the hit stop.
- `fight_hitstop_scale` is now **unused** (nothing slows time). Systems can delete the row.

## Not done / notes

- No new SimCues were needed.
- Bash (the wrench) is not a command yet; it was not in the M0-3 brief.
- The player's own gun was not tested by hand; it uses the same command path as the bot.

## Checks

- Tests: 79 pass, 0 fail, 1 skipped. New `Editor/Tests/CmdFightTests.cs` (4 tests: Strike is a command; two calls → one lands; Shoot refused with no player takes no round; hit stop never changes timeScale).
- Tutorial bot: PASS.
- Fight bot: FIGHT PASS, shots 40, hits 19, ammo 45 → 5.
- Play check: a sent Shoot took one round on apply (45 → 44), `LastShot` was set, no refusal, `FightView` registered on `OnResult`.
