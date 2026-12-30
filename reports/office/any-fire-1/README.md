# A patrol visits any fire (`signals.any_fire`)

For Coder 3's review. Built on `office/patrol-signals-1` `c3b5b0d21`. A switch of its own, OFF. No new number row.

## What it does

Today the old patrol (`crash.patrol_search` off) walks up to the crash's fires only. With the switch on it also walks up to a fire that is not the crash's, such as one he lit elsewhere. It gives them a place to visit and nothing else: he is seen from no farther beside such a fire than before. With `crash.patrol_search` on the switch does nothing, because that patrol already comes to any fire.

## Nearest fire wins, and what that means

The patrol looks for a fire at every second point of its route, within 60 m, and walks to the nearest. That rule is as it was and stays.

**So while the crash still burns, his own fire will seldom draw them.** On seed 1, with all nine crash fires burning and four other fires laid on the patrol's route, the patrol looked four times and went to a crash fire each time: it stood 3 to 6 m from one whenever it looked. The switch matters mostly once the crash has burnt out.

Whether he should be able to draw them while the crash still burns is home's to decide. Nothing was changed for it.

## What changed

| Where | Change |
|---|---|
| `CrashWatchOwnJob.cs`, `Burning()` | a new branch for the old patrol: any other fire over half a kW that is in no hand is raised as a place to visit. It is not put among the burning fires, which are what lengthens their sight. The new patrol's loop got braces, nothing else |
| `Signals/Signals.cs`, `FireScene/FireSignals.cs` | the switch |
| `CwProbeAnyFire.cs` | the check, new (`-cwAnyFire`) |
| `CwProbeSignals.cs` | the shots check now reads the old patrol too |

## Proven

In the game on seed 1, a whole night, `-cw38 -cwFireNight -cwOwnJob -cwAtHull -cwAnyFire`, on `feb1a0b09`. Forced: the crash's nine fires held out, and one fire of three logs held burning at a point of the route, 40 m from the crash's middle.

| | ON | OFF | ON, with `signals.list` ON |
|---|---|---|---|
| Visits to the fire | 4 | 0 | 3 |
| Route points the patrol passed | 9 | 13 | 8 |
| The fire was among their places to visit | 1894 of 1894 times asked | 0 of 1895 | 1894 of 1894 |
| His sight distance beside it differed from far off any fire | 0 of 1894 times | 0 of 1895 | 0 of 1894 |

- With the list on, the old patrol also took the shots fired with machines out, 3 of 3, once each and walked to them. Turning the list was not heard as a shot, 0 of 3. The fires never differed from the old reading for longer than 1.6 s (2.5 s allowed). This closes the first point under "Not proven" on the `patrol-signals-1` page.
- Unit tests of the signals: 15 of 15. No refused sheet and no exception in any run.

## A fault of ours, found and mended

The first version of the switch did nothing. Its branch hung on the inner `if` of the new patrol's loop for want of braces, so it never ran with the old patrol. The runs showed 0 visits. Mended in `849e249e8`; every number in the table is from after that.

## Not proven

- One seed. The fire was laid on their route; one up to 60 m off it was not tried.
- OFF equals today is read from the code (off, the new branch is not entered) and from 0 of 1895 above, not from two runs laid side by side.
- The logs were held burning by the check and he was held by the hull. A fire he builds and feeds himself was not tried.
- A shot fired before the first machine is out is not counted by the old patrol. That is how it is without the list too.
- The full gate was not run.

## What the director should look at

With `signals.any_fire,1`: let the crash burn out, light a fire some 40 m off and step away from it. The patrol should walk up to it.
