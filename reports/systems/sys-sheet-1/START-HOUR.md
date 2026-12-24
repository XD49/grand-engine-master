# The start hour: is `CrashWatchSettings.startHour` a safe home?

25 December 2026. For the loader coder and the Lead. Read from the code of `survival/sleeper-1` at 1f88dd04e and `survival/sheet-load-1` at 948b4c29f.

**Yes, at 20 it is safe. It is the right home. It is not safe at every hour: use 19 to 21 only.**

## Weak points first

- **I read the code. I did not run the game.** The hours below are worked out, without wind.
- **The sheet's limits are still 0 to 24.** So the sheet and the loader accept 12, and 12 breaks the crash fires. I was told to change no other number.
- **A new hour also fails the night gate.** cw34 wants a start between 19:54 and 20:36.

## The sums that use it

All are in `CrashWatchRig.cs`.

| Line | What it does | Safe at 20? | When it goes wrong |
|---|---|---|---|
| 217 | Sets the clock at each new start | Yes | Never. Every hour works |
| 906 | Picks how thick a crash fire's wood is, so its flame dies at its own hour | Yes | **Before 19:** it counts day hours as night hours, and a day hour is twice as long. **After 21:30:** the first fire's hour is already past |
| 429 | Puts a crash fire out when its hour has passed | Yes | **Before 12:** it reads the morning as the next day, so all nine fires go out at once |

One more thing follows the clock, though it does not read this setting: `CrashWatchPatrol.cs`, lines 344 to 353. At a start from 23:30 on, or in the morning, no patrol comes until the clock passes noon.

| Start | The crash fires | The patrols |
|---|---|---|
| 08:00 | All out at once | None until noon |
| 12:00 | Out between 16:45 and 18:00, not 21:30 to 24:00 | Come |
| 18:00 | One hour too early | Come |
| **19:00 to 21:00** | **At their own hours** | **Come** |
| 22:00 | Two are out at once | Come |
| 23:30 | Six of nine are out at once | None until the next noon |

If a day start is ever wanted from the sheet, line 906 needs the real time between the two hours: `HourToT` of the fire's hour less `HourToT` of the start. At 20 that gives the same wood as today.

## What the loader coder changes

1. **Take the new [numbers.csv](numbers.csv) first.** The loader branch still has the old one: `GrandEngine/Assets/StreamingAssets/Balance/numbers.csv`, line 6, says 12. Written into `startHour`, it breaks the fires.
2. **Write `world.start_hour` into `S.startHour`, the Play copy.** `CrashWatchSheet.Begin` runs before the start is laid, so it is in time.
3. **Do not write `DayStartHour` any more.** It is only the noon switch for tests now, and 0 means off. Take out `startWrote` and the line that puts it back.
4. **In the merge, keep the `DayStartHour` line of `survival/sleeper-1`.** Yours has `DayStartHour0 = 12f`, and that brings noon back as the default.
5. **Read back `S.startHour`.** With the noon switch on it still says 20 while the clock says 12. That is right, so the panel should not call it a fault.

**The noon switch still works**, because it sets the clock after line 217. The crash fires are then laid for 20:00 but burn from noon, so they are out by about 14:00. That is so today too.

**One trap for all numbers in `CrashWatchSettings`:** the test panel's button "back to defaults" (`CrashWatchPanel.cs`, line 88) copies the asset over the Play copy. The sheet's numbers there are lost without a sign.

## For the Lead

**Shall I set the sheet's limits for this number to 19 and 21?** My pick: yes. Then a wrong hour is refused, and no code changes.
