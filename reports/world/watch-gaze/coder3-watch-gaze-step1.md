# WATCH-GAZE step 1: the gaze (Coder 3, 24 Dec)

## Gaps first
- **The siege field is not tried.** The bare eye point for it is written, but no bot ran there. The wide search light is also not drawn there, because the search ribbon lives in the crash rig. Moving the ribbon out is a piece of its own.
- **All checks ran at night** (the crash world wakes at 20:00). So I did not see the day dimming. Coder 2 measured it.
- **During the 5 s on the lost spot the world stays dimmed.** Coder 2's `found` switches the pool and the dimming together. Systems wants the dimming in locked only.
- **The sliders are not on a test panel yet.** They are on the settings (Play copy). There is one read-out line and three test keys: Insert calls it to him, Delete is a flash, Page Down lets him go.
- "Seen poorly" (blizzard, trees) is a hook with nothing behind it. That is step 3.
- The seed 2 first-run failure of the crash check is not found yet. It did not come back in this run.
- The crash regression (cw22) and the soldier checks ran before I merged Coder 2's last sha. After the merge only the compile and the gaze check ran.
- Two faults showed in the first runs and are fixed: on rough ground the turn never arrived (seed 3), and the bot's walk passed behind something solid (seed 2, a fault of the bot's route).

## What is built
- New folder `_Survival/WatchGaze/`. One switch, off: `WatchGazeSettings.on`, or `-watchGaze`.
- States: wandering, turning, holding, locked, lost, searching, blind, returning.
- The crash rig hands over its eye and takes a landing point (`GazeAim`). With no gaze, its slow search is as before. Its search now lands on the real snow where the ground is loaded.
- The light is Coder 2's at `b0357f63d`, white only, called only for the lock.
- Wanted: 60 when found, +0.4 a second seen well, -2 not seen, +10 for a new lock, free at 0.
- The raid clock hooks for the raider coder are in `RAID_CLOCK_HOOKS.md`.
- Soldiers: a far soldier is not there until his ground is loaded, then he is placed once.

## Measured by the bot (seeds 1, 2, 3; all lines PASS; 0 exceptions)
| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Turn to him, 15 degrees a second | 1.3 s | 1.3 s | 1.2 s |
| Hold, then found at wanted 60 and locked | 5.0 s | 5.0 s | 5.0 s |
| Lands from his feet when locked | 0.00 m | 0.00 m | 0.00 m |
| Walk speed; lock kept for 15 s | 1.75 m/s, yes | 1.88, yes | 1.80, yes |
| Sprint speed; left the pool after | 2.68 m/s, 15.0 s | 2.99, 8.6 s | 2.80, 11.9 s |
| Standing in the open: locked again after | 8.0 s | 8.0 s | 8.0 s |
| Under the hull's roof: free after | 30.0 s | 30.0 s | 30.0 s |

- Systems expected the sprint to leave in about 5 s on firm snow and 12 s in ankle-deep snow. Near the crash the snow is deep, so it took 9 to 15 s.
- A flash blinds it for 10 s and wanted falls by 20. A second flash inside the rest is refused.
- A call taken back while it holds: it turns away and he is never found.
- Soldier checks after the change: PASS on seeds 1 to 3 in both worlds. Crash check (cw22): PASS on seeds 1 to 3.

Facts: `reports/world/crash-watcher/facts24_seed*.txt`.
