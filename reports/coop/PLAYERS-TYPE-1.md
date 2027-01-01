# PLAYERS-TYPE-1: one way to say "which player"

Coder 6, 1 Jan 2027. Read at `origin/office/joint-16-found` 276ea3144. Nothing is built and nothing was run.
Builds on `COOP-READINESS-joint-16-found.md` (the Lead's talk page of 1 Jan), sections 2c and 3.
The office answers section 6 before any code is written.

## In plain words

- Every player gets a number. The first one is 0, as in the save today.
- Every player gets an object of his own, on his body. The world is not that object.
- One list knows all players and which one this PC plays.
- What belongs to a player (his clothes, his heater, his open craft) is kept under his number, not in a static.
- The old names stay and point to the local player, so no reader has to change now.
- The director sees no difference. There is no new switch, because with one player all the answers are the same man.

Weak points:
- The proof cannot be "the whole Play is byte-equal": a Play is not the same twice. Section 2 says what can be compared exactly.
- Two parts of the type (aim and intent) are only agreed here. They are filled in steps 4 and 5.
- Seven old bench scenes make their own player and stay unregistered in step 1.

## 1. The type

Two new files in `Core/` (Coder 4 is gatekeeper). Core knows no other folder, so any part can use them.
The type is called `PlayerHandle`, not `Player`: `IGroundHost.Player`, `PlayerRig.Player` and `TerrainOne.Player` are Walkers already, and inside those classes the short name would mean the Walker.

```csharp
namespace GE.Survival.Core

// on his own body's object, beside the Walker
public sealed class PlayerHandle : MonoBehaviour
{
    public int Id { get; }              // his seat in this save, fixed for its life
    public Walker Body { get; }
    public bool IsLocal { get; }
    public PlayerParts Parts { get; }   // the same object as Players.PartsOf(Id)
    public PlayerView View { get; }     // null for a player of another PC
    public Ray Aim { get; }             // local: his camera's AimRay, read through; else the last one sent
    public PlayerIntent Intent;         // empty until step 5
}

// what he has. Kept under his number, so it is there before his body is and while the scene loads again
public sealed class PlayerParts
{
    public int Id { get; }
    public T Of<T>() where T : class, new();   // plain data: made at the first ask, never null
    public void Give<T>(T part) where T : class;   // a component made elsewhere (ColdBody, LoopInventory)
    public T Get<T>() where T : class;             // that component, or null
}

// only the local player has one. The HUD reads Players.Local and is not held here
public sealed class PlayerView
{
    public FollowCamera Cam;       // the audio listener sits on it
    public WalkerInput Keys;
}

public struct PlayerIntent
{
    public Vector2 Move, Look;
    public bool Sprint;
    public Verb Down, Held, Up;    // this frame
}
[System.Flags] public enum Verb { None = 0, Primary = 1, Aim = 2, Use = 4, Jump = 8, Low = 16, Reload = 32, Drop = 64, Pack = 128, Mode = 256 /* step 5 adds the rest */ }

public static class Players
{
    public static IReadOnlyList<PlayerHandle> All { get; }
    public static PlayerHandle Local { get; }      // null while no body stands
    public static int LocalId { get; }             // SaveParts.Me
    public static PlayerParts Mine { get; }        // PartsOf(LocalId), never null
    public static IReadOnlyList<int> Ids { get; }  // everyone with parts, lowest first; LocalId is always in it
    public static PlayerHandle ById(int id);       // null: he has no body here
    public static PlayerParts PartsOf(int id);     // never null
    public static PlayerHandle Nearest(Vector3 at, System.Predicate<PlayerHandle> who = null);
    public static void Near(Vector3 at, float metres, List<PlayerHandle> into, System.Predicate<PlayerHandle> who = null);
    public static int MakerOf(int id);             // id + 1, KeptId's maker
    public static PlayerHandle Add(int id, Walker body, PlayerView view);   // view null: not this PC's
    // his handle leaves the list in its OnDestroy; the parts stay until the static resets
}
```

Why it is this way:
- **Parts live under the number, not on the object.** Statics live through a scene load today and are cleared by the restart's own list of resets (`CrashWatchRestart.Run`). Parts on the body would be lost at another moment. Under the number, `Players` clears them in the same list.
- **No "nobody yet" case.** HUD rows, EditMode tests and save blocks touch these values before a body exists. `Players.Mine` always answers.
- **Aim is read through to the camera, not copied.** One more copy a frame could be a frame older than what the camera has.
- **`Nearest` does not know who is down.** That is ColdBody's word. The caller gives the rule (`who`).
- **The number is a seat, not a person.** A character that travels between worlds needs a lasting name of his own. That is a later field, and nothing here blocks it.

What belongs to `Local` only: the camera, the listener, the HUD, the key reader, the mouse lock. A player of another PC has a body and parts, and his `View` is null.

Today's aim is three different rays: the gun's through the middle of the camera (`LoopGun.cs:568`), the builder's `FollowCamera.AimRay`, and `FPick`'s from `Camera.main`. Step 1 touches none of them. Step 4 must show that each one hits the same after the move.

## 2. Step 1 exactly

| File | Owner | Change |
|---|---|---|
| `Core/PlayerHandle.cs`, `Core/Players.cs` | new, me; Coder 4's yes | the type above |
| `Rig/PlayerRig.cs` | Coder 5 | one line at the end of `Build`: `Players.Add(Players.LocalId, rig.Player, new PlayerView { Cam = rig.Cam, Keys = rig.Input });` |
| `Terrain/TerrainOne.cs` | Coder 4 | the same line at the end of its old path (the `else` that makes its own Walker). The new path comes through `PlayerRig.Build` and is registered there |
| `Rig/PlayerCount.cs` | Coder 5 | new red lines: not exactly 1 in `Players.All`; `Local` is null; `Local.Body` is not the walker the keys drive |
| `Core/Tests/PlayersTests.cs` | new, me | two players in a list: `ById`, `Nearest`, `Near`, parts kept apart, a reset clears all |
| `Core/Tests/PlayerDebtTests.cs`, `player_debt.csv` | new, me | the debt counter |

`SaveParts.cs`, `SwarmLife.cs` and `IGroundHost.cs` do not change in step 1. `PlayerCount` and `SwarmLife` have a member called `Players`, so they write `Core.Players`.

Not registered: `SurvivalValley`, `SurvivalWorld`, `SwarmHost`, `MixPlayHost`, `WalkPlayHost`, `BuildPlayHost`, `IceHost`. Each makes its own Walker. My pick: leave them until the first moved reader is needed there, one line each. If some are to be deleted, that line is never written.

**The debt counter.** `PlayerCount` runs in the game and cannot read source files, so the counting is an EditMode test beside it.
It counts hits, not lines, because many lines here hold several. Comments, `Editor/` and `Tests/` are left out.
Red when a total is over its ceiling, and it names the files that grew. A ceiling only ever goes down.
The numbers below are from a quick script today. The ceiling is written by the test itself on the final joint-16 commit.

| Pattern | Hits today | Files |
|---|---|---|
| `Valley.Player` | 307 | 74 |
| `.Player.transform` | 290 | 92 |
| find by type | 352 | 134 |
| of these, find `OneRig` | 84 | 72 |
| `Keyboard.current` / `Mouse.current` | 115 | 67 |
| `Camera.main` | 65 | 39 |
| `static X I` | 49 | 47 |
| changeable static fields | 495 | 188 |

The readiness page has other numbers because it counted lines, at an older commit. Its 681 static fields used another rule than my 495. Neither rule is exact; the same rule each time is what matters.

**Proof that one player is the same game**
1. Exact: all EditMode tests give the same result before and after.
2. Exact, for step 3: a test sets every moved value by its old name, writes the player part of the save to memory before and after the move, and compares the bytes.
3. Same verdict, line by line, before and after: `PlayerRigGate`, `SleeperWorldGate`, `PlaygroundWorldGate`, and two Plays in a row.
4. Alt+R and one death: clothes, coat, heater, craft, mode and rifle read as on the old code after each.
5. The checks must be able to fail: a second registered player turns `PlayerCount` red, and a file with one extra `Valley.Player` turns the debt test red. Both are taken out again.

## 3. Step 3: per-player state onto the player

Each row is one small class of plain data. The old static becomes a forward with the same name. "Readers" = runtime lines that use the old name, and they stay as they are.

| State | File | Readers | Who changes it | Part | The forward |
|---|---|---|---|---|---|
| `ClothesOn` | `Camp/FrozenDead.cs` | 17 | Coder 4. UNSURE: the office changed it on 31 Dec | `WornClothes` | `public static bool ClothesOn { get => Players.Mine.Of<WornClothes>().Made; private set => Players.Mine.Of<WornClothes>().Made = value; }` |
| `CoatC` | same | 6 | same | same | `public static float CoatC { get => Players.Mine.Of<WornClothes>().CoatC; set => Players.Mine.Of<WornClothes>().CoatC = value; }` |
| heater contents | `Loop/HotCarry.cs` | 26 in 3 files | me. UNSURE: PACK-SAVE-1 changed it on 31 Dec | `HeaterHeld` | `static List<HotThing> inHeater => Players.Mine.Of<HeaterHeld>().Things;` and the same for `inPack` |
| the open craft | `Core/CraftAsk.cs` | 32 | Coder 4 | `CraftOpen` | one per field: `public static bool Open { get => Players.Mine.Of<CraftOpen>().Open; set => Players.Mine.Of<CraftOpen>().Open = value; }` |
| work or weapon mode | `Loop/LoopModes.cs` | 45 (all of `LoopModes`) | me. UNSURE: the office may hold it for the window | `HandMode` | `static ModeRule rule => Players.Mine.Of<HandMode>().Rule;` |
| `HasWeapon` | same | 3 | same | same | `public static bool HasWeapon { get => Players.Mine.Of<HandMode>().HasWeapon; set => Players.Mine.Of<HandMode>().HasWeapon = value; }` |
| `KnockedUntil` | `Move/MoveAct.cs` | 12 | me | `KnockedDown` | `public static float KnockedUntil { get => Players.Mine.Of<KnockedDown>().Until; set => Players.Mine.Of<KnockedDown>().Until = value; }` |
| `HasRifle` | `CrashWatch/CrashWatchMags.cs:23` | 20 | Coder 3. UNSURE: the office changed this class on 31 Dec and 1 Jan | `HeldRifle`, new file in `Loop/` | `public bool HasRifle { get => Players.Mine.Of<HeldRifle>().Has; private set => Players.Mine.Of<HeldRifle>().Has = value; }` |
| F used or owned this frame, the core's words | `Core/FKey.cs` | 69 (all of `FKey`) | Coder 4. UNSURE: the office changed it on 29 Dec | `FUse` | `public static int ActedFrame { get => Players.Mine.Of<FUse>().Acted; set => Players.Mine.Of<FUse>().Acted = value; }` and the same for `ownFrame`, `CoreWord` |

Traps found by reading:
- **`-9` is the start value** of `KnockedUntil`, `ActedFrame` and `ownFrame`, and `-99` of two times in `CraftAsk`. A new part must start with the same numbers.
- **`HasRifle` belongs to one patrol object today.** A new patrol starts without the rifle. So `CrashWatchPatrol` must clear it in its `OnDestroy`, or it would outlive the patrol.
- **`HasRifle` must stay a property with that name.** Four editor checks reach it by name through reflection.
- **`FKey.CoreClaim` and `CrossHas` stay.** They are questions to the world ("is this F yours?"), not state of a player. They need "who asks" as an argument, which is step 4.
- `LoopModes.Active`, `Refusals` and the switches stay static. They are settings and check counters.

Per-player statics that are not on the order's list: `SnowRig.ClothesC` (the same clothes, handed on), `LoopInventory.DigitsTaken`, `FClaimed`, `QClaimed`, `LoopGun.TriggerTaken`, and `MoveAct.Busy`, which looks at every `MoveAct`. I would leave them for step 4 or 5.

## 4. What step 2 (the office, in the pack save) needs from this

- `WriteTail` walks `Players.Ids`. With one player that is `0`, so the bytes stay the same.
- A player block starts from `Players.PartsOf(player)`. Plain data comes from `Of<T>()`, components from `Get<T>()`.
- Somebody must `Give` the components: `ColdBody`, `LoopInventory`, `Heater`, `HeadLamp`, `Snowshoes`, `LoopGun`. My pick: one helper in `CarriedSave` that finds and gives them for the local player, so six files stay untouched.
- **`ReadTail` steps over every player that is not `Me`, and the next save then writes without him.** An absent player would lose his things. His blocks have to be kept as raw bytes and written back. This needs nothing from my type.
- **The maker as an argument is not free.** `KeptWorld.MakerNow` is 0 in Play, which means the world. With `MakerOf(0)` = 1 the ids of made things change when `kept.made` is on. The office decides who the maker is for each thing.

## 5. Hours, and what I could not judge

My own working time with the Unity runs, without waiting for a free Unity. These are guesses:

| Work | Hours |
|---|---|
| Step 1 | 1.5 to 2.5 |
| Step 3, my files (`HotCarry`, `LoopModes`, `MoveAct`) | 1 to 1.5 |
| Step 3, the others' files, if I am given them | 1.5 to 2.5 |

The readiness page says 8-12 and 12-18 for the same two steps. Most of my time is the runs before and after, not the writing.

Not judged:
- How long the three world gates take now. I did not time them.
- The cost of looking up a part. I expect it to be too small to measure, and step 1 measures it.
- Which of the seven old benches are still opened.
- What the office has in its hands that is not pushed. The UNSURE marks come from commit dates only.
- Whether a body without camera and keys stands and moves right. Nothing in steps 1 to 3 makes one.

## 6. Questions to the office

1. Is the type right as written: the names, and parts kept under the number instead of on the body?
2. Which of the UNSURE files are yours until joint-16 is in, and may I change them after it?
3. Who is the maker of a thing the player makes: the world (0, as today) or the player (1)? It changes ids only with `kept.made` on.
4. Will you take the helper in `CarriedSave` and the raw blocks of absent players into step 2?

## 7. The office's answers (1 Jan, through the Lead)

1. The type and the names: yes, with the state under the player's number. Condition: the reset of `Players` is a start-up reset method like the others, so `CrashWatchRestart`'s own list takes it up. Proof: two restarts in a row, with clothes, heater and rifle clean after each.
2. The UNSURE files are the office's until joint-16 is sent. After that I may change them. Step 3 starts on the joint-17 result, not before.
3. The maker is the player, id + 1, passed as an argument. What the world lays from the seed stays 0. `MakerNow` stays only as the world's default.
4. Step 2 is the office's. It takes the helper in `CarriedSave` and keeps the raw blocks of absent players.

Order: final joint-16, step 1, joint-17, step 2 (office), step 3. The Lead said yes to the step 1 lines in `TerrainOne.cs`, `PlayerRig.cs`, `PlayerCount.cs` and the two new files in `Core/`.

## 8. Step 1 in Unity (1 Jan, f75d7d914 on joint-16 276ea3144)

**Weak points first**
1. Two world gates are red. They are red on joint-16 without my change too, with the same five lines. I did not mend them.
2. I did not run the whole test list on joint-16 myself. The office's count there was 1373 passed and 8 skipped; mine is 1382 passed and 17 skipped, and I have not traced the difference. All 17 skipped are fire tests that are not part of the normal run; none is mine.
3. `player_debt.csv` must be counted again on joint-17, because other branches add places that know only one player.
4. The clothes, the heater and the rifle are still one each in the code. They come clean after a restart, but they move to the player only in step 3.
5. No second real player was played. The second one is a test entry in the list.

| Check | Result |
|---|---|
| All EditMode tests | 1382 passed, 0 failed, 17 skipped; my 17 new ones passed |
| `HudGate.OnePlayer` | passed (`reports/hud1/players.txt`) |
| `PlayerRigGate`, before and after | passes both times, same lines |
| `SleeperWorldGate`, before and after | red both times, same 1 line (left mouse does not fire) |
| `PlaygroundWorldGate`, before and after | red both times, same 4 lines (the climb with a log, the bench list, the slab twice) |

"Same lines" means the words are the same. Numbers move a little from run to run, and three lines of the sleeper gate list their turn samples at slightly different moments.

**Two restarts in a row (Alt+R), as the office asked.** Before each one he wore clothes, had one hot thing in the heater and had the rifle. After each one: one player, one camera, one set of keys; no clothes, an empty heater, no rifle, new parts. No "has a body already" in that log, and 0 errors.

**Cost:** one look at a part of a player took 41 ns in the editor, with other programs running beside it.
