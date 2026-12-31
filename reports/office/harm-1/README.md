# HARM-1, first piece: harm by material (switch harm.materials, OFF)

Branch office/harm-1, from survival/trunk-next 923c1fb4a. Home's rulings of 30 Dec:
- way 1 (the hit names its kind; the target, which knows its material, does the sum);
- the old call without a kind means share 1;
- the core blast keeps its rings;
- about 4 h.

## The rule
- **damage taken = the hit's own number × the target material's share for that kind** (Items/Harm.cs, `Harm.Take`, `Harm.Share`).
  - The shares are the columns of Tables/materials.csv. This piece fills only `bullet` and `blast`, at 1 on every row; cut, crush and heat stay empty.
  - A missing row or cell is a share of 1, logged once.
- **Off (default):** nothing is read and every hit is as it came.
- **On, with today's shares of 1:** also exactly as today, since x × 1 is x for any number. HarmTests proves it to the bit on 2 000 hits plus every hit the game deals today.
- **No crash-site guesses:** each target reads its own material. Nothing counts sites or cores.

## The lines in others' files (home: the Office Coder writes these; Coder 4 and Coder 5 read them at the joint)
- **Core/IHit.cs (Coder 4):** one new member, `void Hit(float dmg, Vector3 point, bool weakPoint, string kind) => Hit(dmg, point, weakPoint);`.
  - It is a default method, so every target that does not know a material (GunDummy, the crash probe's target) behaves as before without a change.
- **Loop/GunPlay/LoopGun.cs (Coder 5), three lines, nothing else:**
  - 683 `Land`: pistol, rifle and their bounces name "bullet"; the axe through the playground gun names none (`FrameNow == GunFrame.Axe ? null : "bullet"`).
  - 739 `Blow`: every blast (the launcher, its second blasts, the burst mod) names "blast".
  - 790: the launcher shell passing through a body names "bullet".
- **Untouched:** the axe in the crash world (CrashWatch/CrashWatchPatrol.cs:263) keeps the old call: no kind, share 1. The axe names "cut" in its own later step.

## The targets (our files)
- **Swarm machines** (Swarm/SwarmRig.cs, `SwarmSettings.material` = "metal"): the share is taken before HitAgent. An eye hit still kills: the weak-point rule is not touched.
- **Charger** (Swarm/SwarmBreaker.cs, `BreakerSettings.material` = "metal"): the share is taken before its closed-shell share (armourX 0.08), which stays on top as its own multiplier.
- **Gun dummy:** not given a material. GunDummy.cs is Coder 5's and not one of the named lines, so it takes the whole hit as before.
- **The player:** no material, as today. Walls, trees, wreck and things take no gun damage today, and still don't.

## The core blast (Swarm/SwarmSleeper.cs Blast): rings kept, numbers now rows
- No damage number. Inside the kill ring every machine dies, and between the rings they are thrown and downed. Chargers are only thrown, and the player is not hurt.
- The four numbers are now rows of numbers.csv, holding today's values:
  - `core.blast_kill_m` 8;
  - `core.blast_throw_m` 16;
  - `core.blast_throw_dist_m` 6;
  - `core.blast_down_s` 2.
- They are read like every row, and because the values are the same nothing changes.
- Each sleeper blasts round itself only.

## Tests
Items/Tests/HarmTests.cs:
- every row takes the whole bullet and blast today;
- off, every hit is as it came;
- on, every hit is the same to the bit;
- a hit with no kind takes share 1.

## Not in this piece
cut (the axe), crush, heat; gun damage to walls, trees and wreck; enemy guns (none exist).
