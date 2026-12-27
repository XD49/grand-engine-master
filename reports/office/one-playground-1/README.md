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
| 6604abafb | FOG-END-1: fog readers (probe only, section 7) |
| d03d5f9b8 | RIFLE-RULE-1: the world hands probe (`-cwHands1`), plus the cw40 switch for it and for `-cwFogEnd1` |
| 6026fc1f9 | RIFLE-RULE-1: the rule moves into Loop (section 8) |
| 6f7f79a0c | PACK-GATE-1: the pack gate retargeted (section 9) |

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
- **The hands rule was a copy of `CrashWatchPatrol.GunTick`'s: gone since RIFLE-RULE-1 (section 8).** Both scenes now call one place in Loop.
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

- **Fog end 850 m against the day fog's own 702 m tail end: explained in section 7.** DayFog writes the 850 m itself, on purpose. Nothing writes after it.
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

---

## 7. FOG-END-1: where the 850 m comes from (finding only, nothing changed in the game)

**Answer: DayFog itself.** The Lead's reading is right. 702 m and 850 m are two different numbers by design, and nothing writes the fog after DayFog, in either scene.

The last three lines of `DayFog.LateUpdate` (`Camp/DayFog.cs:79-81`, order 6150):

1. `en` starts from the tail end (TailEndM).
2. `if (s.startSiteOn) en = Max(en, s.siteHazeM.y)`: with the land's numbers, siteHazeM.y is 5200 m (PULL-1, the far ridges tint toward the sky).
3. `en = Min(en, s.farRadius * s.farFogShut)`: 1000 m × 0.85 = **850 m** (FAR-1, the haze closes before the far land's edge).

So whenever startSiteOn is set, the fog end is 850 m, whatever the tail end is.

**Logged values** ([fog_end.txt](fog_end.txt)). I read Unity's fog right after DayFog (a reader at order 6151) and at frame end (a reader at 32000, after the HUD). Noon, clock held:

| scene | TailEndM | right after DayFog | at frame end |
|---|---|---|---|
| Survival_Loop, seed 1 (6 samples over 30 s) | 214-227 m | 180-850 m | 180-850 m |
| Survival_Playground (3 samples) | 703-705 m | 180-850 m | 180-850 m |

- In all 9 samples the value right after DayFog equals the value at frame end.
- **Survival_Loop does the same:** fog 180-850 m at noon.
- Its tail end is much shorter (about 215 m against 703 m) only because the tail's drift is a noise field over the player's place: drift 0.06 at his wake spot in the world, 0.92 on the playground's course. The drift does not reach Unity's fog end, because the site haze line lifts it to 850 m either way.

**Should the site haze line count without TerrainOne?** My read: **yes, keep it.**

- Unlike the start-site veil, it is not tied to the crash site's place. The veil sits at heights and a ridge measured from the start site (`VeilH`, `VeilRidge`), which the playground does not have.
- The site haze line is a plain distance rule from the land's settings. With it, the playground's far fog matches the world's: 850 m in both.
- Without it, the playground's end would follow its tail end instead: 703 m now, and changing with the drift.

If the Lead or home wants it world-only anyway, the mend is one line, at `Camp/DayFog.cs:80`: `if (s.startSiteOn)` → `if (T && s.startSiteOn)`. **Not committed**, as ordered.

**Weak point:** the readers prove the numbers only, not the look (no GPU).

## 8. RIFLE-RULE-1: the rule that puts the rifle away, in one place

**Weak points first**

- **The two copies differed in one place: what "busy hands" means.**
  - The world (`CrashWatchPatrol.Carrying()`): any piece of wood held or carried, read again at most every 0.2 s.
  - The playground (`PlaygroundWorld.HandsBusy`): its own list. That is a held or dragged piece, a hand hold, the axe in his hand (its own craft), or a roped haul.
  - **I did not choose between them.** The shared rule takes "busy" from the caller, so each scene keeps exactly its own meaning. If both should mean the same, that is a decision for the Lead or home. It would be a change, not a move.
- The world asks "busy" lazily (only when the keys and the picked place have not already decided). The shared rule keeps that, so the 0.2 s carry reading is made exactly as often as before.
- **In the world the rifle shows on his back when it is away.** The probe sees "held shown True" after the rifle goes away: WorldPlayer puts it on his back after the rule hides it, as before. SleeperWorldGate checks that part, but it needs a window and was not run.
- **The probe's carry and picked place are set by code, and it says so.** It marks a stick `Carried` and sets the bar place directly. The bar keys are real taps through the input system.
- **No batch gate tested this rule in the combined world before.** cw40 never presses a bar key with the rifle out, and SleeperWorldGate needs a window. So I added a short probe (`-cw40 -cwHands1`).
- cw40 after the move counted 1 stuck (earlier runs: 0). It happened in "searching for cloth", against the crash's seats, a crate and the hull. That is the bot's walk, not the hands. The run was green.

**What changed** (the move commit: 4 files, +32 / -20, including the .meta)

- `Loop/GunPlay/RifleHands.cs` (new, 28 lines; the GE.Survival.Loop assembly, beside LoopGun):
  - `Tick(gun, inv, busy)` holds the rule, word for word as it was in GunTick.
  - `Away(gun)` and `DigitKey(i)` moved from the patrol.
- `CrashWatch/CrashWatchPatrol.cs`:
  - The 9 lines of the hands rule become one call.
  - `RifleAway()` now calls `RifleHands.Away`; it keeps its callers (the hull, `ProbeHands`).
  - `DigitKey` goes.
  - **Everything about the patrol and the crash stays in GunTick:** the arming, the hull's rifle, the magazines, the F hold, the axe hook, and the "no rifle in his hands" return.
- `Playground/PlaygroundWorld.cs`: the copy becomes one call with its own busy hands; the InputSystem using goes.

**Proof**

- **The world's hands, Survival_Loop seed 1, headless** ([hands_world.txt](hands_world.txt)). The same probe, run before and after the move, gave the same 7 green lines:
  - the rifle is out at the start;
  - key 1 picks place 0 and the rifle goes away;
  - key 1 again empties the hands and the rifle comes out;
  - a carried stick puts it away and putting the stick down brings it back;
  - a picked place puts it away and letting go brings it back.
- **cw40 clothes:** green (CLOTHES ON, 0 FAILED, 1 stuck, see above).
- **Playground probe:** passed. It includes key 1 away and key 1 back on the playground's rifle.
- **PlayerRigGate:** passed, with the same 19 waiting lines.

## 9. PACK-GATE-1: the pack gate, retargeted to the one pack

**Weak points first**

- **Two old checks fail on the world's pack.** These are game differences, not test faults. Both are **MARKED** in the gate (shown, not red), and the game was not changed:
  1. **He keeps walking with the pack open.** With W held, he moved 0.75 m in 40 frames after Tab. LoopInventory does not stop the walk keys; the old pack did.
  2. **Esc does not close the pack.** Only Tab does.
  - Whether the one pack should do either is for home or the director.
- **Most of the old gate does not apply to the world's pack.** About 60 of its ~95 checks test the playground pack's own carry rules: the weight limit, slow/no run/no jump when over it, climbing with weight, the "F held takes everything" switch and its saved choice. The world's pack has none of those rules. WorldHud shows a weight number, and with F12 a stand-in limit, but nothing acts on it. Those checks stay in the old gate, which still tests the old pack in the bare playground (`PG_BARE=1`, in a window).
- **No real clicks in batch.** The world pack's places are drawn and hit-tested by the one HUD (`WorldHud` → `view.Press`). The batch gate calls `LoopInventory.Click` by code (said FORCED). Where the clicks land needs drawing. **Real clicks on the world's pack in the playground already have a gate:** `HudCount` → `WorldClicks` (`Hud/Editor/HudClicks.cs`: made by hand, moved, halved, dropped). It runs in a Game view, so it was not run here.
- **No real F take in batch.** F takes what the crosshair is on, and I did not aim him at a pile. The take is `Store` by code (said FORCED). Q (put down) and the bar keys are real taps.
- **The world's pack does not start empty: 18 things.** That is its own start kit. The old "empty when new" check is kept only as "closed, hands empty".
- The gate runs one Play. The old gate's second Play (statics, "nothing of the first Play listens too", domain reload off) is not retargeted yet. It is doable in batch, but not done.

**Why the old gate says "no -nographics":** its clicks go to the rects the old pack draws in `OnGUI` (`PlaceRect`, `PlateRect`), and `OnGUI` is not called under `-nographics`. Its stills need a GPU as well. I wrote that into its header.

**The split:**

- **The new batch gate, `OnePlaygroundProbe.Pack`** (new file `Playground/Editor/OnePlaygroundPackGate.cs`; it shares the probe's runner). Run it with `-batchmode -nographics -executeMethod GE.Survival.Playground.EditorTools.OnePlaygroundProbe.Pack`. Output: [pack_gate.txt](pack_gate.txt). Result: **PASSED, 13 ok, 2 MARKED.**
- **The old gate, `FreeClimbGate.Pack`,** stays for the playground's own pack. It now fails at once, with a clear line, when the world's rigs are in ("run it with PG_BARE=1"), instead of failing at its first check for no stated reason. That is test code only. Not run (window).

**It can fail.** In a scratch run I removed the stand-down call in `PlaygroundPack.Boot`, so the old pack stayed on beside the world's. The gate went red: "the playground's own pack is there but stood down and not drawn (on True, drawn True)" ([pack_gate_scratch_break.txt](pack_gate_scratch_break.txt)). The break was reverted with `git checkout` and is not committed.

**Every old check, by line in `PlaygroundPackGate.cs`.** "kept" means it is in the new batch gate.

| old line(s) | what it checked | now |
|---|---|---|
| 52 | domain reload off, for the second Play | old gate only (the new one runs one Play) |
| 110 | nothing lost or doubled (pack + ground) | **kept** for sticks, through take and put-down |
| 123 | the weight on the pack's title | not done. WorldHud writes a weight on the pack (`view.Aside`); retargetable by reading it, not done |
| 172-192 | over the limit: slow walk, no stamina back, F held stops at the limit, taps up to the top weight, the metal out again | **no longer applies**: no carry rules in the world's pack |
| 228-237 | over the limit: no jump, no dodge, the refusal shown; under it both work | **no longer applies** |
| 312-331 | climbing with weight: the cost ×, the 90° face, the 50° slope | **no longer applies** |
| 340-366 | the "F held takes everything" switch, its saved choice | **no longer applies**: the world's F hold is its own gather rule (`GatherAll`) |
| 371-461 | the weight table, limit, the rules slow / no run / nothing, 400 kg, stones | **no longer applies** |
| 472 | on when new, closed, empty, hands empty | **kept** as one world pack, ready, closed, hands empty (not empty: its start kit) |
| 473 | stack sizes from the game's numbers | not done (the world's own stack sizes); retargetable |
| 478 | the test things are not buried in a block | **no longer applies** (the old pack's test things) |
| 480, 521 | backquote closes or opens the test panel | **no longer applies**: backquote is off with the world's rigs (piece 2) |
| 482, 484 | panel closed: 1 picks the first place, no lane jump; 1 again empties | **kept** (real taps) |
| 487 | panel open: 6 jumps to a lane | **kept, the other way by design**: with F12 on, 6 is still the bar; lanes are `[ ]` and Home (piece 2) |
| 509 | Tab opens it, the walk keys go off | **kept**: Tab opens it and frees the mouse. The walk-keys part is check 510 |
| 510 | W held with it open: he stands | **MARKED**: the world's pack does not stop the walk |
| 511 | with it open, the right button does not aim and Space does not jump | not done; likely differs like 510 |
| 514 | Tab closes it and he walks on | **kept** |
| 518 | Esc closes it too | **MARKED**: Tab only |
| 526, 537 | the hint by the sticks; F with nothing there | not done: needs aiming at a pile |
| 528 | F takes one | **kept, by code** (`Store`, FORCED); the real F needs aiming |
| 534, 535 | F held takes the rest; the bar shows both stacks | not done: needs aiming; the bar's text is the one HUD's |
| 543 | ten kindling (the old test things) | **no longer applies** |
| 549-554 | a click picks, a click moves, two kinds change places | **kept, by code** (`Click`, FORCED); the real click needs drawing (**window**) |
| 556-570 | right click picks half, half onto another kind, topping up, closing with a stack picked | **window**: the right click goes through the one HUD's drawn places |
| 577 | Q puts one down | **kept** (real Q, from his hand) |
| 579, 599 | F takes it or the stack back | not done: needs aiming |
| 583, 587, 593 | a click outside drops the stack; clicks on the plate or the list's room drop nothing | **window** |
| 597 | what was dropped lies on the snow | not done; retargetable |
| 614, 625 | a full pack takes nothing; a kind he carries 2 of at most | not done; retargetable by code |
| 636-649 | F on the climb wall, he hangs on, a stack dropped from the wall, he climbs on | **window** (the free climb's gates need drawing) |
| 670, 671 | drawn where the clicks find them; the list's room | **window** |
| 683, 684 | the pack switch off: no bar | **no longer applies** (the old pack's own switch) |
| 692, 694 | second Play: the limit and rule kept; the saved file | **no longer applies** |
| 700 | stood down for the world's pack | **kept** |
| 705-717 | second Play: an empty pack, F, Tab, a click; nothing of the first Play listens too | not done (a second Play); doable in batch |
| 791-800 | pictures, the title gap, Esc in a window | **window** (the old pack's look) |

Counts: the new gate has 15 checks (13 ok, 2 MARKED); no longer applies about 60; window only 6 rows; not done but retargetable 9 rows.

**Commit:** see the table at the top. Test code only; no game file changed.
