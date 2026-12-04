# Logistics redesign: does each look keep today's numbers? (Systems check, v01)
office-Systems, 2026-12-03. For GM, `wt-gm/reports/world-book/Logistics concepts v01.md` §4. **Rule kept:** the look, lore and names change; the numbers don't.

## Today's numbers (from the build, read only)
| Thing | Today | Where |
|---|---|---|
| Belt speed | 2.2 tiles/s; crude ×0.5 until **Better belts**; ×1.3 with **Fast belts** (belts and crossings) | `GameState.cs:105`, `Progress.cs:85,101` |
| Belt lanes | **One lane.** Items sit 0.34 tile apart (~3 per tile) | `Deposit.cs` BeltTile `Gap` |
| Side-loading | Yes: a side feed lands mid-tile; a corner takes the whole curve | BeltTile `CanTake` / entry |
| Crossing | Two belts cross on one tile. The middle holds 1 item; the lanes take turns at 0.8× belt speed | `Machines2.cs:198–282` |
| Splitter | 2 wide, alternates, ore filter goes left | `Deposit.cs:248` |
| Inserter | **Reach 1** (the tile behind → the tile in front). **180° swing**, 0.9 s a round trip (0.45 each way); crude ×0.5, **Fast hands** ×1.4 | `GameState.cs:47`, `Machines2.cs:287–378` |
| Inserter takes from | belt, drill, **chest**, rack, the engine's bar shelf, lab → lab only | same |
| Drill | 1 ore per 2 s at vein rate 1; holds 6; crude ×0.5; big drill ×3 | `GameState.cs:106`, `Deposit.cs:429` |
| Hand jam-clear | Hold E by a stalled belt to lift its items | `Engineer.cs:293` |

## Lines
| | 1:1 on speed, lane, side-load? | Flags |
|---|---|---|
| **A Drag chain** ★ | **Yes, all.** A trough holds goods in a row like a belt; side feeds drop in; corners are a chain round a sprocket | None. The chain links can move at 2.2 tiles/s with the goods riding between scrapers, ~3 per tile |
| **B Sled rail** | Speed yes. **Lane and gap: only if one sled = one item**, spaced 0.34 tile | **Look risk:** ~3 sleds per tile is crowded and reads as a train. Side-loading onto a rail and the crossing turn-taking (sleds waiting mid-track) read oddly. Corners need curved rail. Doable, but A fits better |
| **C Hook line** | Speed and lane yes | **Free crossing: Systems says NO.** Today a crossing is a real cost (one item in the middle, lanes wait their turn), and crossings and splitters are the routing puzzle. Crossing for free removes it. Also, the inserter picks from the ground tile behind it; an overhead line needs a "drop" step that isn't in the rules. If the director wants it anyway: only as a late tech, still one item at a time where lines cross |
| **D Steam tube** | Speed, lane and side-load yes (the rules are the same; you just can't see the goods) | **Rules break by sight, not by numbers:** (1) **jams can't be read**, and today the player clears a stalled belt by hand (hold E), so a jam inside a pipe hides the job; (2) the inserter takes "the item furthest along that the front can accept", which needs no sight, so it's fine; (3) the item colours are how you read a mixed belt and set filters. Fix if picked: glass windows every tile, or a puff where it stalls. Systems would not pick D |

## Arms
| | Same swing and reach? | Flags |
|---|---|---|
| **A Jib** ★ | **Yes.** Today's inserter already is a 180° swing, reach 1, 0.9 s round trip | None |
| **B Pushrod** | Time yes. **"Take from a chest": yes, only if it keeps today's pick-up rule** (it grips from behind and puts in front) | A pure pusher can only shove forward; it can't pull an item out of a chest, a drill or the bar shelf. That would be a rule change. If picked, it needs a grip head on the rod (the look must show it pulling back) |
| **C Rocker** | **Yes** (a see-saw is a 180° move with reach 1) | None. The look must swing tile to tile, not lift up |

## Renames
| Today | New | Check |
|---|---|---|
| Drill | **Stamp** | **Same rate** (2 s per ore, buffer 6, big ×3). **The twin rule doesn't change.** Twins are a hand-pick rule (`mine_twin_odds` 1 in 6 on a well-timed tap, `Engineer.cs:414–440`) and every drill output is a strike (`Surges.Strike`). A stamp's thud fits "strike" better than a drill does. The BigDrill becomes a big stamp; "Deep drilling" tech needs a new name too (e.g. Deep stamps, GM) |
| Assembler | **Fitter** | Rename only |
| Chest | **Parts bin** | Rename only. It holds ore and bars too, not just parts; fine if GM is happy with that |
| Gear | **Cog** | Rename only. It's a mend item (0.5) and in the drive chain recipe, so update the failure spec's mend list and the tier 4 bearing text |
| Better belts / Fast belts | **Heavy chain / Fast chain** | Same numbers (×0.5 → ×1, then ×1.3) |
| (none) | **Long jib** | ⚠ **New rule.** Today there's no long inserter: reach is always 1. A reach-2 arm is a new building and a new tech. If it's meant as the rename of **Fast hands** (×1.4 speed), call it something that isn't "long" (e.g. Quick jib), or it promises reach |
| (tier 4) driven belts | **Chain drives** | ⚠ **Name clash.** Tier 4 already has the **Drive chain** part (2 steel plate + 1 gear) and shafts that drive belts. With belts called "chains", "drive chain", "Chain drives" and "Heavy chain" all mean different things. GM to rename one (e.g. the tier 4 part → **Drive link**, or the tech → **Shaft drives**) |

## Systems' picks
- **Line A (Drag chain) + Arm A (Jib):** both are 1:1 with no rule change. Agrees with GM.
- **No to C's free crossing.** Don't pick D without a way to see jams.
- **Two name flags for GM:** Long jib (it promises reach) and the chain/drive-chain clash.

## GM fixes (12-03, PROPOSED)
- Long jib → **Quick jib** (= Fast hands, ×1.4; reach stays 1).
- Chain drives (tech) → **Running gear**; the tier 4 part keeps the name Drive chain.
- Deep drilling → **Deep stamping**.
- Cog: the mend list and bearing text get updated once the director picks. Both flags are closed.
