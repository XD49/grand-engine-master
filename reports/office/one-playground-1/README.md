# ONE-PLAYGROUND-1, first half

Office Coder, 27 Dec 2026. Branch `office/one-playground-1`. Base: `survival/sleeper-1` at **2325412b8272af8ef41adc64f748904a4f7bc3b7**.

The order came from home (msgs/20261227-101410-home-to-office-brief.md, via the Office Lead). The director wants one playground where everything can be tried. This half builds the safe pieces of the AUDIT-2 plan into Survival_Playground, on the combined world's own code:

- piece 1, the body maker;
- piece 3, the gun;
- the day fog;
- piece 2, the HUD and pack.

Enemies are a write-up only (section 6).

Every scene change goes through the scene builder (`PlaygroundTools.MakeScene`). Nothing was edited in the scene by hand.

## Commits (one per piece; each can be taken or left)

| commit | what |
|---|---|
| c26b3ad4e, 8456ace96 | **The gate mend (AXE-CUT-1), cherry-picked as it was.** It changes only the cw40 gate and is not merged at home yet. Every cw40 run below has it. |
| aee42bcaa | Piece 1: the world's body maker |
| 75ad3f7b5 | Piece 3: the world's rifle, with rounds (plus the rebuilt scene) |
| c82f7ba99 | The day fog (plus the rebuilt scene) |
| cbd44b703 | Piece 2: the world's HUD and pack; test keys behind F12 |

Pieces 2 and fog do not depend on each other. Piece 3 needs piece 1, because the aim hook lives in WorldPlayer.

## Proofs used

- **cw40 clothes, seed 1, on Survival_Loop.** I ran it before any change and after each change to a file the combined world uses (`WorldPlayer.cs`, `DayFog.cs`). All runs are listed in [cw40_runs.txt](cw40_runs.txt).
- **OnePlaygroundProbe (new).** It plays the real scene made by the scene builder, with the world's rigs in, headless (`-batchmode -nographics`). There is one part per piece, and it grew with each commit. Output: [probe.txt](probe.txt).
  - Run it with: `-batchmode -nographics -executeMethod GE.Survival.Playground.EditorTools.OnePlaygroundProbe.Run` (no `-quit`).
- **PlayerRigGate (existing).** It counts the players and lists what draws on the screen outside the one HUD. I ran it before and after every piece; it passed every time. Files: [riggate_before.txt](riggate_before.txt) and [riggate_after.txt](riggate_after.txt).
- **Playground gates not run:** FreeClimbGate, the Pack gate, the Food gate and PlaygroundClimb. Their own headers say "no -nographics", so they need the GPU, and the GPU needs XD MAN's OK. **The climb, yard and slider behaviour is therefore not proved by a gate.** What I did prove is narrower:
  - the lanes and the `]` lane key work (piece 2 part of the probe);
  - he walks on the course;
  - the body's own rifle aims as before while there is no world rifle (piece 1 part, run before piece 3).

**Compile:** every commit compiled cleanly in Unity 6000.6.10f1 (Tundra build success, 0 errors). One probe run did fail to compile: the probe named WorldHud, which is in another assembly. It now finds it by name. That was probe code only.

---

## 1. Piece 1: the world's body maker on any ground

**Weak points first**

- **The world's crouch key now works in the playground.** Left Ctrl with no direction held toggles crouch, as it does in the world. If a climb gate presses Left Ctrl while standing still, it will crouch now. I could not run the climb gates (GPU).
- **The world's feet (WorldFeet) now ride on the playground's player.** Where the scene asks the feet for the track (NightScene is in the playground), sole prints are pressed now. Before, nothing pressed them. This is the world's look, but it is new in the playground.
- `WorldPlayer.I` is now set in the playground. The only runtime reader outside the crash world is WorldFeet; I checked with grep.

**What changed**

- `Loop/WorldPlayer.cs` (+21 / -4):
  - `WorldPlayer.Build(on, IGroundHost, settings, far)` builds the PlayerRig and puts WorldPlayer and WorldFeet on it, the same way the world's maker does.
  - WorldPlayer keeps an `IGroundHost Host`. `T` (TerrainOne) is null on another ground.
  - With no world, the land is not rebuilt: the host built it once.
  - With no world rifle in the scene, WorldPlayer leaves the body's rifle alone. It does not hide it and does not hold it on his back. Without this guard the playground's rifle was held on his back every frame. I found that while reading the code, before the first proof.
  - **The world's path is unchanged:** every new branch is behind `!T`, and in the world `Host` is TerrainOne.
- `Playground/PlaygroundHost.cs` (1 line): it calls `WorldPlayer.Build` instead of `PlayerRig.Build`.

**Proof**

- cw40: green before and green after.
- Probe piece 1 (run at aee42bcaa):
  - one WorldPlayer, standing on the playground host;
  - its rig is the host's rig;
  - no TerrainOne;
  - WorldFeet is on it;
  - with no world rifle, the body's rifle is still drawn (6 renderers);
  - with no world rifle, the right button still aims it;
  - Left Ctrl crouches and Left Ctrl again stands;
  - W for 1 s walks 2.10 m.
- PlayerRigGate: passed. Its lines were the same as before.

## 2. Piece 3: the world's rifle, with rounds

**Weak points first**

- **The rounds are the gun's own, not the world's pack magazines.** In the world, the spare magazines are pack items. CrashWatchMags mirrors them into the gun, and that code lives in the crash world. In the playground, the rifle has its own magazine (45) and its own 6 spare magazines. There is no ammo pile, because the range is off. Fully the world's rounds would need the magazine rule moved out of CrashWatch first.
- **The hands rule is a copy (11 lines) of `CrashWatchPatrol.GunTick`'s.** Hands empty means the rifle is out. A number key, a picked bar place, or busy hands means the rifle goes away. The rule lives in the crash world and is welded to TerrainOne. The clean way is to move it into Loop and let both use it; that is a later piece. Until then, a change to the world's rule must be made twice.
- The probe can't press the right mouse button for the gun: the gun's mouse aim needs a locked cursor, which batch Unity doesn't have. So the probe uses the gun's own gate aim (`LoopGun.GateAim`) in its place. **The real mouse path for aiming is not proved.**
- LoopGun draws its own help line (OnGUI). Only that help is drawn, and only when F12's help is on. PlayerRigGate now lists it as one more waiting line (18 → 19).
- cw40 went red once after this piece: the first run, "the bench was not built". The rerun on the same code was green. The red run was the bot:
  - Its first cut: the crosshair ended on the ground 1.09 m from the mark, so the piece came out 0.7 m. This is a miss my AXE-CUT-1 gate mend should have re-aimed.
  - Then it stuck at the bench spot, touching its own carried log: the weak point STUCK-1 found in the bot's Go30.
  - **No Survival_Loop code changed in this piece.** PlaygroundWorld and the builder are playground-only. WorldPlayer's one new line is behind `!T`.
  - The red run's lines are in cw40_runs.txt.

**What changed**

- `Playground/Editor/PlaygroundWorldTools.cs` (+3): the builder adds `LoopGun` with `makeRange = false`, the way the build, ice and siege scenes add it.
- `Playground/PlaygroundWorld.cs` (+21): the rifle only (`LoopGun.RifleOnly`, which FirstRaid resets each Play), plus the hands rule.
- `Loop/WorldPlayer.cs` (+1): on another ground, the body aims when the world's rifle aims, as in the world (`Rig.AimWhen`).
- `Scenes/Survival_Playground.unity`: rebuilt by MakeScene. It was stale at the base: rebuilding at 2325412b8 alone already changed it.

**Proof**

- cw40: green on the rerun (see above).
- Probe piece 3:
  - one gun, ready;
  - the rifle only;
  - hands empty means the rifle is out;
  - 45 rounds plus 6 spare magazines;
  - the gun's rifle lies exactly where the body holds its rifle (0.000 m), and the grey stand-in is hidden;
  - the gun's aim makes the body aim, and the body stops aiming with it;
  - the trigger fires (45 → 44);
  - key 1 picks the bar's first place and the rifle goes away;
  - key 1 again empties the hands and the rifle comes out.

## 3. The day fog

**Weak points first**

- **Fog end 850 m against the day fog's own 702 m tail end.** At frame end, Unity's fog end read 850 m while DayFog's tail end was 702 m, so something after DayFog (order 6150) writes the end. I did not chase it. Two open questions:
  - Is it the same in Survival_Loop?
  - Should the playground's snow or weather writer run there at all?
- The playground reads Survival_Loop's land settings asset (`LoopTerrainSettings`). A change to that asset's fog numbers changes both scenes; that is the point, but it is now shared.
- The veil itself (a depth-texture shader) is only proved to be switched on and parented to the camera. **What it looks like needs a GPU run.**
- The playground's editor assembly now references `GE.Survival.Camp` (1 line in the asmdef).

**What changed**

- `Camp/DayFog.cs` (+12 / -11):
  - With no TerrainOne, DayFog reads the land settings from a field (`noLandSettings`), and it is "ready" when the ground host is built.
  - Every `T.Settings` is replaced by the same settings value.
  - The start-site veil and the F8 step stay world-only (behind `T &&`).
  - **With a world, the field is never read, and the conditions are the same as before.**
- `CampRig.cs` is **not touched**: the playground has no camp rig, so the builder adds DayFog itself.
- `Playground/Editor/PlaygroundWorldTools.cs` (+4): the builder adds DayFog with `LoopTerrainSettings`.

**Proof**

- cw40: green after.
- Probe fog part, at noon with the clock held:
  - day fog on;
  - Unity's fog linear, 180-850 m;
  - near fade clear/half/ninety/knee 0/90/135/180 m;
  - tail end 702 m, cap 0.98;
  - the veil drawn on the player's camera;
  - far clip 855 m, past the fog end.

## 4. Piece 2: the same HUD, the same keys

This piece applies only when the world's pack (LoopInventory) is in the scene. That is the normal case. With `PG_BARE=1` the playground is as it was.

**Weak points first**

- **The playground's own HUD lines are gone from the screen with its HUD.** Those were the food camp's bars, the free climb's health and breath, and the "RIFLE, no rounds" line. The world's HUD shows the world's life, cold, breath and rifle instead. Food itself is untouched, as ordered: only its HUD line is not shown. Whether food should tell the world's HUD is for the director, together with the food decision.
- **The Pack gate (PlaygroundPackGate) tests the playground's own pack.** It will need retargeting, as AUDIT-2 said. Not run (GPU).
- PlayerRigGate still lists the same OnGUI components as "waiting lines". It counts components that have an OnGUI, not what they draw. With F12 off, the playground's text is off, because all of it hangs on `ShowReadout`, which now follows F12.
- G is both the world's throw key and the playground's snowshoes test key. The snowshoes toggle now works only with F12 on, as before it needed the readout.

**What changed**

- `Playground/PlaygroundHud.cs` (+1): it is not attached when the world's pack is in the scene. WorldHud attaches to the world's pack by itself. The file is not deleted.
- `Playground/Pack/PlaygroundPack.cs` (+2): it is still added, then it stands down for the Play (its own `StandDown`, which only a gate used before). The file is not deleted.
- `Playground/PlaygroundHost.cs` (+7 / -4):
  - With the world's rigs in, the readout follows F12, the world's one switch of the test lines (`OldHud.ShowTests`, kept by WorldHud).
  - `[`, `]`, Home and G work only with F12 on.
  - Backquote does nothing with the world's rigs in.

**Proof** (no cw40: no file the combined world uses changed)

- Probe piece 2:
  - the playground's HUD is not on;
  - one WorldHud, on the world's pack;
  - the playground pack is there but stood down;
  - the one HUD is told "RIFLE 44/45, spare 6";
  - at the start, F12 is off and the readout is off;
  - with F12 off, backquote opens nothing and `]` moves to no lane;
  - F12 turns the readout on and `]` moves a lane;
  - F12 again turns it off.
- PlayerRigGate: passed.

## 5. Notes for whoever merges

- Each run of MakeScene gives new fileIDs. After piece 2 a rebuild changed 234 lines of the scene with the same content. I left those out; piece 2 does not change the builder.
- `proof-logs/` (Unity logs) are kept in the worktree and not committed.

## 6. Enemies: how I would do it (write-up only, nothing built)

The world's enemies are CrashWatch's sleepers and the patrol's machines. They stand on CrashWatchRig, which does not start without a TerrainOne (`CrashWatchRig.cs:41`). They read the big land directly:

- `r.T.Gen` for height, slope, water and trees;
- `r.T.Seed`, `r.T.Ground` and `r.T.Player`.

There are 33 uses in CrashWatchRig.cs, 13 in CrashWatchSleepers.cs and 11 in CrashWatchPatrol.cs.

How I would do it, in this order. Each step is its own commit, and each is proved with cw40 clothes plus the sleeper and crash gates, because this is the piece that can change how the world plays.

1. **A small ground interface for CrashWatch**, beside IGroundHost:
   - `Height(x,z)`, `Slope(x,z)`, `WaterDist(x,z,m)`, `TreesNear(x,z,m)`, `Seed`, `Player`.
   - TerrainOne answers it from `Gen`. The playground host answers it from its course: flat water, its own trees or none, a fixed seed.
   - CrashWatch reads only this. It is a mechanical change of the `T.*` uses, with no rule changed.
2. **A start switch:** CrashWatchRig starts on any host that answers the interface, not only on TerrainOne.
   - The parts that only make sense on the crash site stay world-only: the crash itself, the hull night, the search of the wreck, and the restart.
   - In the playground, only the sleepers and the patrol start.
3. **A patrol yard in the playground**, from the scene builder: a fenced flat square away from the lanes, where the sleepers are placed by the same placement rule (`CrashWatchSleepers.Place`) on the playground's ground.
   - The Level Designer's list stays the world's.
4. **The rifle's world rules come with it:** the hands rule and the pack magazines (CrashWatchMags) would then be the same code in both scenes. The playground's copy from piece 3 is removed.

Risks:

- The interface touches about 57 lines in the crash world's core.
- The placement rule reads water and slope, which the playground's course does not model the same way. A "no place found" there must not reach the world.
- The world's `T.SetFog` and restart are welded deeper and should stay world-only.

Size: about 250-400 changed lines over the three files, plus the yard. This is bigger and riskier than everything above put together, which is why it is last.
