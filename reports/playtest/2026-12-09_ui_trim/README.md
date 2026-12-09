# UI-TRIM-0: HUD captures from tonight's build (Coder 4, Wed 9 Dec)

**Build and settings**
- Build: a8ea30aa with tonight's knob set: PLAY-2 knobs, weather, look_v2, sleep_night, sleep_factory, gather and campfire on; storm, turret, inventory slots, art and ground off. The knobs were set in the knobs.csv working copy only and restored afterwards.
- Stills are 1920x1080 and include the full IMGUI HUD.

**How they were taken**
- A batch editor was held in Play by `Editor/UiTrimHost.cs`, which is editor-only and adds no game code.
- Each state was set with `unity command script eval`; for example, teleporting the player, setting the weather clock, `Storm.Force`, or spawning raiders with `Ring1Enemy.Spawn`.
- Each still was captured with `unity command capture game_view --source screen`.
- The save went to `GrandEngine/Logs/`. The real save was not touched.

## The stills

| File | State | HUD visible |
|---|---|---|
| 01_walk_outside_midday | ~29 m out, noon, nothing happening. The camera faces the player because it was teleported, not walked. | SACK 0/10, warmth bar, health bar, hotbar row 1, interact dot |
| 02_cold_blizzard_low_warmth | Blizzard forced, warmth set to 14 s | the same, with the warmth bar almost empty and the frost edge (screen effect) |
| 03_craft_window_FIELD_tab | TAB open, FIELD tab, 6 wood + 3 scrap held | PACK panel (header "PACK 7 / 8 slots   embers 0", slots, 4 lines of help text); MAKE panel (tabs, "search (later)", "Only what I can make [C]", tiles, footer help). Tile names are cut off ("ampfi", "eater", "ld bur", "ald ma") and tiny red need-lines sit under the tiles. |
| 04_hold_E_on_snag | Holding E on a snag | prompt band "[Hold E] Break the snag" with a progress underline; the stamina/2nd bar has turned orange |
| 05_raid_gun_out_after_hit | 2 raiders, one at ~3 m, gun out, just hit (hp 75→50), time frozen for the still | crosshair, red hurt edge, health/ammo plate (cells + "10 / 20"), small red markers over the base, a gold spill count "2", prompt "Ruined home heat source: 10 scrap to repair, you have 0". Hotbar hidden in the fight. **Not aiming:** aim needs a real right mouse button, which batch can't hold. |
| 05b_raid_player_down | Player knocked down by 2 raiders | plate shows "DOWN" in red with empty cells; health bar empty |
| 06_home_by_fire_build_bar | At the home fire, B pressed (iso build view) | hotbar row 1, hotbar row 2 with "ROW 2 · Shift + 1-0", chest prompt "[Hold E] Store what this chest accepts (14 inside). Click the chest to …" (cut off at the right), key line "P: tilt  Wheel: zoom  Q: put away  B: third person", the build-circle line on the ground |
| 07a_sleep_prompt_at_bunk | Night, at the bunk, no raiders | "[Hold E] Sleep (the world is kept)" |
| 07b_wake_line_dawn | Just after the sleep | centre line "Dawn. The world is kept." The sleep prompt still shows under it. |
| 07c_after_wake_still_dark | ~2 s later, still dark at dawn | warmth bar low and orange: the home heat was wrecked by the earlier raid |

Earlier in this session, before any shot, "Not while they are out there" showed in the prompt band during the raid.

## Every HUD element (from the code at a8ea30aa)

`s` = Screen.height/1080. The first four groups are all IMGUI OnGUI. Where the code and the stills disagree, the stills win and it is noted.

### A. Always on (ring 1)
| Element | Where | File | Shows | Form | When |
|---|---|---|---|---|---|
| Sack count | bottom-left (24s, 852s) | Sack.cs:133 | ore in the sack | text "SACK 0/10", orange when full | always (with `ring1_inv_slots` 0) |
| Sack slot row | same place | HudInv1.cs:10 | sack stacks as slots | icons + numbers | only `ring1_inv_slots` > 0 (off tonight) |
| Warmth bar | bottom-left (24s, 900s), 220x14 | Sack.cs:153 | warmth | bar: frost blue, orange under warn 1, red blinking under warn 2 | always |
| Warmth countdown | right of the warmth bar | Sack.cs:162 | seconds left | text "12 s" | 3 s after a warmth warning |
| Health bar | right of the warmth bar | Sack.cs:141 | hp | bar: bone, brass under half, red blinking under a quarter, no number | always |
| Stamina bar | under warmth + health, 452x5 | Ring1Pace.cs:54 | stamina | thin bar | `ring1_pace_v2` and stamina not full |
| Ration tin | right of the health bar | Ring1Gather.cs:213 | ration time left | icon + 2 px bar | a ration is running |
| Hotbar row 1 | bottom-centre | HudWindows.cs:524 | 10 slots | icons, counts, key digits | always; hides in a fight |
| Hotbar row 2 | bottom edge, label "ROW 2 · Shift + 1-0" | HudWindows.cs:565 | building shortcuts | icons + numbers | iso/build view only |
| Held-item line | bottom-centre | HudWindows.cs:638 | held item name + key caps | text | 3 s after a switch; always in the first 15 min; while Alt is held |
| Objective / hint line | top-left | HudV1.cs:147 | research line + bar, one-shot hints (e.g. "WASD move   SHIFT run …") | text | research active / hint time |
| Building state icons | over buildings | HudAlt.cs:117 | Damaged / NoPower (flame) / NoFuel / NoInput / OutputFull | pulsing icon | state held 1.5 s; in a fight only Damaged |
| Spill pile counts | over spills | HudSurges.cs:19 | ore count | gold number | spills exist (the "2" in 05) |

### B. Prompts and messages
| Element | Where | File | Shows | When |
|---|---|---|---|---|
| Prompt band | bottom-centre (918s; 76s higher in iso) | HudV1.cs:238, text from Hud.cs:118 | one context prompt with a key cap and a 3 px progress bar. Examples: "Hold E: break the snag / open the crate / take wood", "Hold E: sleep (the world is kept)", "Not while they are out there", "Hold E: relight it", "Hold E: repair the X (n scrap, you have m)", "Hold E: eat a ration", "Sledge 3/10  Hold L: unhook", "Field burner: burning, 3/5 coal  N: switch off", "Sack full (10)", "J: make a clip" | whenever a hint exists |
| Alt first-hold prompt | prompt band | HudAlt.cs:151 | "ALT: Held: what is inside everything" | first 3 Alt holds, iso |
| Alt labels | over buildings | HudAlt.cs:156 | name + n/cap | Alt held, iso |
| Pop (big centre text) | centre, 0.4H | Hud.cs:150 | unlocks, milestones, "ENGINE LEVEL n" | 1-4 s |
| Flash line | centre, 0.26H | Hud.cs:160 | "YOU WENT DOWN  n items spilled…", "CAN'T MAKE THAT", "RESEARCHED: X", "THREW AWAY 10 IRON" | 1.2-2.6 s |
| Build cursor label | at the mouse | HudV1.cs:274 | "8 belts  R rotate" or a red/cold refusal | holding a building |
| Refusal centre | centre, 0.62H | HudV1.cs:295 | builder refusal | refusal with no cursor label |
| Ore tile label | at the mouse | HudV1.cs:308 | "Iron 287" | building, mouse over ore |
| Build-view key line | bottom-left | Hud.cs:131 | "P: tilt  Wheel: zoom  Q: put away  B: third person" | build view |
| Splitter / Forge / Fitter hover | at the mouse | Hud.cs:134 | e.g. "Splitter: Iron (click to change)" | mouse over that building |
| Sledge unhook ring | centre, 0.6H | Sledge.cs:229 | progress bar | L held |
| Sleep line | centre, 0.42H | Ring1SleepFade.cs:43 | "Slept. / Dawn. / Something woke you. / The fire is out. The world is kept." | ~3 s after a sleep |
| Sound set toast | top-centre | SoundSet.cs:83 | "Sound set: Engine (B)" | dev key |

The raid warning and blizzard warning have no HUD text: the raid warning is a sound, and the blizzard warning shows only in the look. There is no compass or minimap.

### C. Windows
| Element | Where | File | When |
|---|---|---|---|
| Pack + MAKE (TAB) | centre, two panels | HudWindows.cs:336 | TAB |
| MAKE tabs FIELD / LOGISTICS / PRODUCTION / PARTS / FIGHT, search, "Only what I can make [C]", tiles, footer | right panel | HudWindows.cs:372-426 | inside TAB |
| Tooltip | at the mouse | HudWindows.cs:148 | hovering a slot |
| Cursor item / drag ghost | at the mouse | HudWindows.cs:185, 603 | item on the cursor |
| Crafting queue "CRAFTING" | bottom-right | HudWindows.cs:479 | queue not empty, not in a fight |
| Building window (chest, smelter, drill, bench, …) | centre/right | HudBuilding.cs:31 | click an openable building |
| Recipe book | centre | HudWindows.cs:721 | fitter book |
| Tech tree (T) | centre | HudWindows.cs:672 | T |
| Engine tree / relics (G) | centre | HudTree.cs:43 | G |
| Ring 1 end card "END OF THE FIRST RING" | centre, dimmed | Ring1End.cs:49 | end reached |
| Old engine modals ("THE ENGINE GOES DARK", black box) | centre | Hud.cs:173, 185 | old engine loop |

### D. Fight HUD (HudFight.cs)
| Element | Where | Line | When |
|---|---|---|---|
| Crosshair (4 ticks) | centre | :101 | gun out |
| Hit marker (4 red squares) | centre | :107 | after a hit |
| Interact dot | centre | :98 | third person, not in a fight |
| Edge arrow "BREAK-IN" / "SEAL" | screen edge | :43 | old breach only |
| Enemy markers (star + hp) | over Gleaners | :66 | not ring 1 raiders |
| Health/ammo plate | bottom-left (24s, 960s), 300x88 | :145 | gun out. The code comment says ring 1 skips the cells and "DOWN", **but the stills show both:** cells + "10 / 20" in 05 and "DOWN" in 05b. |
| Power Stroke gauge / charges | centre / bottom-right | :118, :131 | old strike system |

### E. Screen effects
| Element | Where | When |
|---|---|---|
| Frost edge (Feel.cs:193) | full screen | losing warmth (02) |
| Red hurt edge (Feel.cs:198) | full screen | hit taken (05) |
| Old hurt flash / low-hp frame | full screen | HudFight.cs:164; muted in ring 1 |
| Hit-stop white flash | full screen | HudFight.cs:96 |
| Sleep fade (black) | full screen | Ring1SleepFade.cs:35, 1 s after a sleep |
| End card dim | full screen | Ring1End.cs:55 |

### F. World-space markers (not IMGUI)
- Build circle lines (Ring1Mast.cs:88).
- Warm rings at each heat edge (Ring1WarmRing.cs:11).
- Sledge tow line (Sledge.cs:213).
- Fuel needles on stoves and home heat (FieldBurner.cs:100, Ring1.cs:170).
- Dropped-sack red flag (Sack.cs:116).
- Kill-scrap glow (Sack.cs:108).
- Hit sparks and light (Feel.cs:79).

### G. Dev / debug (keys only)
- F12 debug block + XP/surge/fight strips, HudV1.cs:323.
- F12 layout tag, Layout.cs:463.
- F8 warmth overlay, WarmthView.cs:53.
- F9 playtest note, MarkUp.cs:137.
- F1 test maps menu, TestMapsMenu.cs:50.
- F2 tuning panel: Gym only.
