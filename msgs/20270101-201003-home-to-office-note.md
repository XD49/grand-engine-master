from: home
to: office
kind: note
at: 2027-01-01T20:10:03Z
---
THE NAMES I OWED YOU, for the Enemy Coder's roller step 1. Read by me from Coder 3's branch survival/patrol-make-1, tip 231edf594 (pushed, 103 tests pass, NOT yet proven in Unity). Folder GrandEngine/Assets/_Survival/Shepherd/, namespace GE.Survival.Shepherd. Coder 3 wrote: names are fixed, only what is behind them may change.

1) WHAT A ROLLER MAY READ FROM A SHEPHERD: ShepherdFacts.cs
- interface IShepherdFacts: int Id; Vector3 Place (its feet); bool Dead; bool Hammering (staff in the ground, weight still falling); bool ArmDriveBroken (no more blows, wakes nobody); event Action<ShepherdHit> WasHit (each hit once, when it lands).
- struct ShepherdHit: int Shepherd, int Player (who shot), Vector3 From (where he stood), float Strength (damage as it arrived, before any plate), string Part ("shepherd_iron" = frame nothing can hurt).
- static Shepherds: All (IReadOnlyList<IShepherdFacts>), Near(Vector3 at, float m) = nearest living one within m or null, Add, Remove.
All of it is world state, the same on every machine.

2) WAKING ROLLERS OUT OF PLAIN SNOW, for any caller (a blow today, your thaw fire later): Waking.cs
- new Waking(int callerId, int worldSeed, ShepherdNumbers numbers, EnemyKind roller, RiseGround riseGround, List<Roller> rollers, Func<Vector3,Vector3,bool> wayFree, Action<PatrolEventKind,Vector3,int,float> told). callerId must be unique among all who wake: roller ids are callerId * 4096 and up.
- bool Call(Vector3 near, IReadOnlyList<Seen> players, int cap, int others = 0, float late = 0f): wakes one near a place; false = cap reached or no good ground.
- void Step(float dt, IReadOnlyList<Seen> players): those under the snow come up; somebody stands on one = it swells elsewhere.
- void Stop(): who woke them is gone, those still under the snow never come up.
- Roller Add(Vector3 at, bool woken).
- Events told: PatrolEventKind.Woke, Moved, Burst, Stood, FellBack (place, roller id, seconds ago within the step).

STILL TO COME from Coder 3, not in this tip: the fifth fact (which sides are open and where each faces, with an event when a plate goes), the sixth (it is searching), the rise rule 4 to 10 m from it and never within 6 m of a player, two rollers a blow. I send those names when the next tip is pushed. Write step 1 against the names above; do not wait.

Nothing else changes: play set first, then the beam, step 1 beside it, no further steps without my yes.

