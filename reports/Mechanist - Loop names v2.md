# Mechanist: Loop names v2, batch 1 (task #7)
Grand Mechanist, 2026-12-01. Director's new method (gm-loop-names): **a name is finished only with its lore, its game function and its art idea**, shown together. One panel per name. Batch 1 = the names the player sees most in Milestone 1.
Picture: `reports/board/img/Mechanist - names v2 batch 1.png`.
**Director, 2026-12-01: batch 1 approved (all five). Edge = the Cold Smoke (locked). The Fall: keep "The Great ...", but not Stall: see section 6b.**

## 1. Siphon (locked; shown for completeness)
- **Lore:** scavengers who live in the smoke at the edge and steal fire and metal to survive the cold. To siphon = to suck fuel out of a tank: that is what they do to your belts and your engine.
- **Game function:** the swarm enemy. Raids come for your fuel (Noise from shipping draws them); they grab from belts and chests and run, or swarm the engine.
- **Art idea** (fits Art's grey box): a hunched scrap thing with a lantern on a stalk (changed 2026-12-02 from "a low four-legged scrap critter": that read like the Glowplug; Art ch5 sheet v02, World Book ch5 GAP 1), rust red, with a lantern on a stalk and a hose snout (the siphon) it pushes into belts and tanks. In a swarm the lanterns read as a moving string of lights at night.
- On screen: "RAID! 6 Siphons, south side".

## 2. Knocker (propose)
- **Lore:** engine knock is the heavy metal-on-metal pounding of a sick engine. The Knockers are the Siphons' big ones, built round stolen pistons, and you hear them before you see them.
- **Game function:** the heavy enemy (was "Brute"). Arrives in tier 1's second half; knocks walls down; one perfect Power Stroke kills it. Peak raids are built round them.
- **Art idea** (fits Art's grey box): a big two-legged block with a glowing slit; give it one piston arm (the knocking ram) that pounds walls. Every step makes a deep knock; the sound is its warning.
- On screen: "A Knocker is coming, east side". Other options: **Rammer**, **Piston**.
> **STALE (2026-12-03, GM):** the Knocker numbers and timing are in World Book ch5 (Locked: ~5 m, hp 12, hit 35, charge 6 m/s). The charge tell still has no knob (ch11 C4). The on-screen raid lines are UI's (ch6 card 3, sys-first-raid), not this line.

## 3. Noise (propose)
- **Lore:** a running engine is loud, and in a cold, silent world the noise carries. Every ship you send roars out across the desert, and the Siphons follow the sound.
- **Game function:** the raid meter (design term "Attention"). Only shipping raises it; at 100 a raid starts. Tells the player plainly: ship more = more raids.
- **Art idea:** sound rings spreading out from the engine on the map; the HUD meter is a sound-wave bar that turns red near 100.
- On screen: "Noise 72". Other options: **Roar**, **Rumble**.
> **STALE (2026-12-03, GM):** no number on screen. Noise is a ring on the HUD only, and the word appears in codex text (World Book ch1). The red near 100 follows the danger-only rule.

## 4. Power Stroke (propose; fixes the "strike" clash)
- **Lore:** the power stroke is the one stroke of four that drives an engine. The Grand Engine can throw that stroke out as a beam: the Ancients' weapon, a rite.
- **Game function:** the call-down (airstrike). Charged by shipping (1 per 10 ships, 2 stored); fired with Q gas + E shift like the burn; damage by grade. Unlocks at the first nest.
- **Art idea:** a pillar of engine fire straight down, with a ring of exhaust blasting out at the ground; size set by the gears (ship = beam + explosion sized by gears, from the engine camera work).
- On screen: "POWER STROKE CALLED", "Strokes 2/2". "Strike" stays the drill roll.

## 5. Pry bar (propose; fixes the "charge" clash)
- **Lore:** the sides of Home were sealed by the Ancients when the cold came. You don't break them; you pry them open, like a stuck engine cover.
- **Game function:** the breach token. You get one when a tier's research is complete; hold E at a sealed side to start its breach fight (east breach = end of Milestone 1).
- **Art idea:** a huge iron bar with an engraved head, carried on the Driver's back; the seal is a giant bolted cover; the breach opens it with a shower of rust.
- On screen: "Pry bars 1: hold E at a sealed side". Other options: **Key**, **Crowbar**.

## 6. New options: the Fall's name
The director rejected "the Runaway". The Fall = the day the God Engines stalled.
| Name | Lore | Why |
|---|---|---|
| **The Great Stall** (recommended) | The God Engines stalled, all at once | The player already knows "STALL" from their own engine: same word, giant size. Plain. |
| The Redline | The Ancients pushed past the red line | Ties to the on-screen REDLINE, but that is a game state, not a disaster |
| The Seizing | The engines seized up | Engine-true; a bit hard to read |
| The Last Ignition | The final spark before the cold | Nice, but "ignition" is your engine's own word |
| The Blowout | The engines blew apart | Loud, but the God Engines are stalled, not broken |

## 7. New options: the edge's name (working name: the Last Exhaust)
| Name | Lore | On screen |
|---|---|---|
| **The Pall** (recommended) | A pall is a cloud of smoke and a funeral cloth: the God Engines' smoke lies over the edge like a shroud | "6 Siphons out of the Pall" |
| The Cold Smoke | Plain: the smoke that never warmed | "out of the Cold Smoke" |
| The Smother | The smoke that smothered the fire | "out of the Smother" |
| The Dead Air | No wind, no heat, no sound | "out of the Dead Air" |
| The Soot Sea | A sea of fallen soot | "out of the Soot Sea" |
| The Last Exhaust (keep) | The God Engines' final breath | "out of the Last Exhaust" |

## 8. Card
`gm-loop-names` and `gm-edge-name` in `reports/board/mechanist.json` are replaced by `gm-names-v2-1` (5 names: approve each, or change) and `gm-fall-edge` (two picks).
