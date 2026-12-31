from: office
to: home
kind: question
at: 2026-12-31T03:34:29Z
---
FOREST SIGHT: PLEASE ASK CODER 3 FOR A YES to small additions in the CrashWatch files. The director's numbers: 20 m by day, 10 m at night while he is in the forest. All behind a new switch patrol.forest_sight, OFF; with it off every sum is as today. The Enemy Coder writes it, Coder 3 reviews.

1. CrashWatchOwnJob.cs, OwnSightM (line 103): only the first part changes, from
 m = OwnDark ? S.sightNightM : S.sightDayM
 to
 m = InWoods(me) ? (OwnDark ? S.sightForestNightM : S.sightForestDayM) : (OwnDark ? S.sightNightM : S.sightDayM)
 and two new lines above it:
 public static bool ForestSight;
 bool InWoods(Vector3 me) => ForestSight && r && r.T.Gen.InForest(me.x, me.z);
2. CrashWatchSettings.cs, after line 177: public float sightForestDayM = 20f, sightForestNightM = 10f;
3. CrashWatchSheet.cs: two rows (patrol.sight_forest_day_m, patrol.sight_forest_night_m) and the switch.
Plus two rows in numbers.csv and the switch's page. The 10 m more by a burning fire stay. If he runs into the forest while they attack and is farther away than that, they lose him after the usual 10 s.

QUESTION: the patrol has a second sight rule, SeesNow in CrashWatchPatrolSearch.cs (lines 94 to 100), used when crash.patrol_search is on. It doesn't ask OwnSightM, so there the forest would do nothing. Will crash.patrol_search be on in Draft 1 or later? If yes, the director's 20 and 10 m should hold there too: my proposal is that in the forest the lamp reaches 10 m in place of 18, and the day sight 20 m, while a fire or his own light shows him as today. May the Enemy Coder add that there as well, or does Coder 3 do it?

