# Coder 1 - Turret placing v01 (2026-12-05)

Branch `coder1/turret-place` (from main 77c75621). The gun turret can be researched, crafted, placed and loaded. **No firing yet:** Coder 2 adds that through two hooks.

## What's in
- **Building:** `BKind.Turret` ("Gun turret"), 2x2. It's appended at the end of the enum (`GameState.Kinds` is now 14).
  - Hit points: `turret_hp` (60).
  - It needs heat to place but no power to run (`Power.Needs` is false).
  - The HUD state reads "no input" while it has no rounds.
- **Placing:** the 2x2 ghost centres on the cursor. All four tiles must be free, inside a build zone and in the heat.
  - Refusals seen in testing: "Too cold...", "The turret needs 2x2 free tiles", and the bar-shelf "Only low parts..." zone.
- **Research:** the `turrets` node ("Gun turrets"), column 1 row 6, needs `labs`. Cost: Gear*6 IronBar*30 CopperBar*15, 0 embers, 120 s (Systems E3 §9). Added to techs.csv and to the built-in nodes.
- **Recipe:** 10 iron bar + 4 gear + 5 copper bar, 5 s. It's in the Logistics tab next to the wall. Short name GUN, red-brown kind colour.
- **Loading clips:** hold E near a turret. It sends the new `CmdKind.FeedTurret` command (appended at the end of the enum), one clip per beat.
  - The sim takes the clips through `Turret.TakeHeldClips` and refuses when the turret is full, too far, or there are no clips.
  - One clip = `clip_rounds` rounds (10). The turret holds `turret_clips_max` clips (10), so 100 rounds.
  - Hint text: "Hold E: load clips (n/100 rounds)" or "Gun turret: full". Before the hook exists, the hint shows the round count only.
- **Look:** `PH_Turret_s0_v01.fbx` is copied into `Assets/_Game/Art/Layout` (LayoutModels.Source picks the highest _vNN). There's one 2x2x1.8 box collider. If the file is missing, a grey-cube stand-in is built.
  - The head turns about TUR_Pivot to the record's `yaw` (0 = north +Z, 90 = east +X).

## The record (for Coder 2)
```
class Turret : Building          // Turret.cs, static List<Turret> All
  int rounds                     // 0..RoundsMax (ClipRounds * ClipsMax)
  float yaw                      // world yaw of the head, degrees; Coder 2 writes it
  int targetId                   // Coder 2's target id, 0 = none
  bool UseRound()                // false when empty
  bool Empty, Full; int ClipRoom; void Load(clips)
  static Action<Turret,float> FireTick        // every sim tick per live turret (it never sleeps); null = idle
  static Func<int,int,int> TakeHeldClips      // (player, most clips) -> clips taken; null = nothing to load
TurretView.Muzzle / AmmoIn (Transforms) // find the view with Views.Get(turret.id) as TurretView
```

## Grey box notes (LD)
- **v01 imports turned 180°:** the barrel points -Z and the ammo hatch faces -X. The code turns the model back, so in game the hatch is east (+X) and the barrel rests north, as drawn.
- **TUR_Muzzle exports at the foot of the pivot** (world 0,0,0); its parent offset is lost. The code puts a muzzle at the far end of the barrel instead: 1.85 m out, 1.3 m up.
- A v02 export with the muzzle empty fixed would let the code fix be dropped. It's harmless if left in.

## Open
- **Tier 1 is now 18 techs:** column 1 is in the tier-1 set that earns the first pry bar (`Fight.Tier1Cols`), so the turret research is now needed to breach. RuleTests is updated to 18.
  - If tier 1 must stay at 17, move `turrets` to column 3 in techs.csv. That's a data-only change.
- The bot's research wishlist doesn't include turrets, so the bot never researches it.
- Picking a turret up loses its loaded rounds (clips aren't items yet). A ruin keeps the 2x2 kind and rebuilds through Place.
- Inserter feed comes later, once a clip is an item.
- There's no hotbar icon yet (`ICON_hotbar_Turret_v01`). The slot shows the kind colour and name, with a PLACEHOLDER log line.

## Checks
- Editor tests: 50 pass, 1 known skip. New `TurretTests` covers 2x2 placing, the overlap refusal, feeding through the hook, the full refusal, FireTick every tick, and pick-up.
- Play-mode script: placed two turrets near the south apron, checked the four tiles, hp 60, yaw at 0/90/180/270 against the muzzle, feeding 3 clips (30 rounds), FireTick, damage, Alt info, and pick-up.
- Tutorial run: PASS.
- Bot 20: see below.
