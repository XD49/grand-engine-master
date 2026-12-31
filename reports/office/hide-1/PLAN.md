# HIDE-1: how far they see him, a plan page (Enemy Coder, 31 Dec 2026)

**Answered, 31 Dec: the director chose way c, shorter sight in the forest. It is built as `patrol.forest_sight` on `office/forest-sight-1`; nothing more is built from this page.**

No code is written. This page says what the game does today, what a check would measure, and what has to be decided first.
"Read" means read in the code of `office/place-2-forest` (it holds joint-11 and the new land). "Sum" means worked out on paper from the forest's sheet. Nothing here was measured in the running game.

## 1. What they do today (read)

| | Patrol, on its own job | Swarm | Watcher |
|---|---|---|---|
| In the open, day | 35 m, in a front cone of 110 degrees | 25 m, all round | The gaze's own rule; not part of this page |
| Night, or thick fog | 18 m | 25 m, no change | |
| By a burning fire (within 6 m) | 10 m farther | no change | |
| Something in between | Ground, or a solid thing at least 0.5 m high, on one thin line from its eye (0.6 m up) to his chest (1.1 m up), hides him | Hides nothing: within reach "seen or not", the director's own rule of 20 Dec | Three trees within 6 m hide him, only with `watch.poor_sight` on (it is OFF) |
| Still or walking | No difference | No difference | |
| Loses him | After 10 s unseen | 3 s after he is out of reach | |

The patrol's numbers are rows in `numbers.csv` (`patrol.sight_...`), all stand-ins. The swarm's 25 m is not a row there; it is a setting of the swarm itself.

## 2. What that means in the forest

- **Only the trees near him can hide him.** A tree becomes a solid thing within 18 m of him and stays one until 26 m. Farther trees are only drawn. So a machine 35 m away looks through every trunk on its own side.
- **A trunk hides him whole.** The line is one point wide. If it meets a trunk he is hidden, even when his shoulders would show at both sides.
- **The forest hides him little.** Share of directions in which a patrol machine has a clear line to him, when he stands in full forest (sum, 60 made-up forests from the row `dead_tree`):

| Machine at | Trees solid to 18 m (he has just arrived) | Solid to 26 m (the most) | If every trunk counted |
|---|---|---|---|
| 10 m | 87 % | 87 % | 87 % |
| 18 m | 79 % | 78 % | 78 % |
| 30 m | 79 % | 71 % | 67 % |
| 35 m | 79 % | 70 % | 62 % |

- It looks five times a second. With 7 or 8 clear directions of 10, one of the two has only to walk a few steps and it sees him. So I expect nearly the same distance in the forest as in the open. That is what the check should prove or refute.
- **10 m or 30 m deep makes no difference to the rule**: nothing asks how deep he stands. It only adds trunks if the machine is outside.

The sum leaves out stumps and lying trunks, leaning, the ground, rocks, and the smallest gap between trees.

## 3. What the check would measure

One run, seed 1, on the 12 km land, no graphics. It asks the game's own sight question and copies no rule.

1. Places: the open; behind one standing trunk; 10 m and 30 m inside the forest, found with the game's own forest question. Several of each, taken from the land by the seed, none of them fixed.
2. A machine in 36 directions at every 1 m out to 45 m, facing him. The result per place: the farthest distance at which it sees him, and the share of directions that are clear.
3. By day, at night, and by day in fog.
4. Walking: he walks 20 m at his normal speed, and the check counts the seconds until a machine at 15, 25 and 35 m has seen him.
5. The swarm: only the distance at which it takes him, in the open and in the forest, day and night. I expect 25 m everywhere.

It would be a check only, and no behaviour changes. The patrol's sight question sits in `CrashWatch/CrashWatchOwnJob.cs` and cannot be called from outside. The check needs one read-only door there, about 3 lines. **That file is not in my folder, so I need a yes from its owner through you.**

## 4. What has to be decided, and by whom

1. **You: run the check, or skip it?** The table in section 1 is certain from the code. The check only adds the forest share and the walking seconds. I would run it: the sum above is not proof.
2. **The director: should the forest hide him from the patrol at all?** Three ways, each a switch that is OFF:
   - a. Leave it. Trunks hide him only by luck.
   - b. Every drawn trunk counts, also beyond 18 m. Honest, but by the sum it takes 79 % clear only down to 62 %.
   - c. A shorter sight while he is in the forest, as one row in the sheet (metres, day and night). This is the only one of the three that he would clearly notice.
3. **The director: should standing still help?** Today it does not.
4. **The swarm stays as it is.** "Seen or not" is his own rule. I propose nothing there.

Nothing is built until you answer.
