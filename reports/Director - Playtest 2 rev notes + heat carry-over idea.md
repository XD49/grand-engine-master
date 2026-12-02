# Director playtest 2 (2026-12-03): rev notes + the heat carry-over idea

The director's own words are kept as close as possible. The idea is to EXPLORE; nothing is locked.

## 1. Rev feel (bug/feel, for Coder 1)
"I like the revving test more now." But:
- The pistons don't move the way they do in the Mechanic Lab. A rev should be **more responsive**.
- On a gear shift, the piston speed should **drop the way the needle drops**.
- Overall, the piston speed can be **faster**.

## 2. The idea to explore: heat carries over
**What felt wrong today:**
- The pistons suddenly slow down right when the rev ends.
- Press F and play again right away, and the heat starts from 0 and the pistons start from still again.

**The idea:**
1. **After the ship, the heat stays.** The pistons keep moving fast, at a speed set by the heat level, and the heat slowly fades over time.
2. **The buff follows the heat.** The production boost (and the "luck", the stage-reward odds) come from this heat. A hot engine pays more; as it cools, the bonus shrinks.
3. **Base heat.** Eventually the heat settles to a base level with no bonus. The engine still runs and the pistons turn normally.
4. **The engine goes cold.** After a while more, even the base heat dies. The pistons stop, power to the factory is cut, and the cold creeps back in.
5. **Coming back.** Press F and ignite again, and the engine is in whatever state it's in at that moment: still hot, at base, or cold.
6. **Back-to-back ignition risk.** Ignite again right after a rev, while it's still hot, and you might **overheat** the engine.
7. **Upgrades.** Later upgrades make the engine run more at standard heat and a steady piston cycle. After a rev, the heat falls back faster to normal running, so you can ignite again sooner.

8. **Engine on-time as a slider or graph** (director, added later): "we have to have the engine timer as a slider or graph too, for how long it stays on, because if it ends too early it would become annoying." So the player sees how long the engine stays on (heat to base to cold) as a bar or graph, and we can tune that time with a slider so it never ends too soon.

**The director wants:** every office department's answer, **separately** (not one merged answer), plus Coder 1's view.

## Questions for each answer (use what fits your department)
- Does it work? What's good about it, and what's the risk?
- How does it sit with what's Locked today? (heat bands, the Power Stroke, the stage rewards, the after-ship lift that is now speed-only, integrity 0 = dark, the warm edge that never shrinks, the cold.)
- Your department's part: numbers and curves (Systems), engine truth and lore (GM), how heat and state read on screen (UI), the sound of a hot, base and cooling engine (Sound), how the heat and glow look (Art).
- One or two options with a recommendation; a sketch or a curve is welcome.

---
## Answers

### Coder 1 (home), A: piston fix plan
The pistons lag the needle (catch-up time 0.33 s going up, 0.83 s going down; on a shift they're still 0.6 turns/s too fast 0.4 s later). The top speed is 2.5 turns/s against the Lab's 4. RelicRig uses Rev² plus a slew limit, so the middle of the rev is sluggish. Fix (~15 lines, FCamCut + RelicRig): piston speed = lerp(piston_idle_tps 0.6, piston_top_tps 4.0, Rev), even with the needle, one follow rate both ways (piston_follow 12, ~0.08 s). Check on the Rev Bench: worst gap under 0.1 turns/s, and the pistons back on the needle within 0.15 s of a shift. The after-ship spin is left for idea B.

### Coder 1 (home), B: view on the heat carry-over
Works: it fixes both of the director's complaints, and most of the pieces already exist. It touches:
- EngineCore.Heat: the ship stops resetting it, and a cooling curve takes over.
- Power.Level: today's three sources (running multiplier, after-ship Surge, Cold) fold into one value read from the heat. This changes the Locked after-ship rule, so it needs a GM/Systems ruling.
- The cold: becomes "heat reached 0" instead of the 40 s timer.
- Stage-reward luck: reads the live heat instead of being set at the ship.
- Overheat: back-to-back ignition reuses CheckMelt/RedStart, tied to the dark rule.

Risks: balance (heat stacking, odds wobbling); Locked rules (the after-ship lift, the cold timer); bots, the tutorial and the tests need new numbers; save/load.

Size: medium, ~1-1.5 days. Coder's pick, in two steps:
1. Heat carries over and cools; the pistons and voice follow it; cold = heat 0.
2. The buff and luck follow the heat, and the overheat risk comes in, once Systems has set the curves.

### Coder 1 (home), point 8: showing the on-time
Both:
1. **Tuning:** three sliders in the Gym tuning panel (F2 at the Rev Bench): hot-to-base minutes, base-to-cold minutes and the base level. A live heat curve is drawn under them (hot → base → cold) with a "now" marker, and it saves to knobs.csv. A floor knob, heat_min_on_min, stops any tune or upgrade from ending the engine too early.
2. **Player:** a thin heat band on the existing HUD gauge, filling hot → base → cold, with "cold in m:ss" once it's past base. The look is UI's call; a plain bar first.

Size: about +0.5 day on top of the 1-1.5 days.

---
## Office answers (kept in full, director: "I like every one's comments, please keep all notes")
Each department's full answer, including point 8, is kept as written (nothing is picked or locked yet):
- Systems: `reports/explore/Systems - Heat carry-over.md`. One heat curve (half-life 15 s, base 30). Point 8 times: hot ~60 s, running ~2 min, cooling 20 s, so cold ~3.5 min after a ship. Cooling pauses during a raid. `heat_time_scale` 0.5-2.0, a dev heat graph. Cold = half speed until the jump start exists. Luck is banked at the ship, giving a "better pick".
- GM: `reports/explore/GM - Heat carry-over.md`. Hot "fed" / base "breathes" / cold "gone cold". Two words: "warm ground" vs "running heat". Overheat = meltdown. Upgrades: water jackets and the Governor; no upgrade brings cold sooner.
- UI: `reports/explore/UI - Heat carry-over.md` + `img/UI Designer - Heat carry-over sketch.png`. The gauge ring is the heat, with a base tick. "F Ignite · running hot" plus a red arc. A time-left strip reading "until cold". No luck number. BLACKOUT stays for integrity 0.
- Sound: `reports/explore/Sound - Heat carry-over.md`. One continuous voice driven by heat. Silence = cold. A hot ignition has a knock and a hiss. A 60 s demo clip can be rendered.
- Art: `reports/explore/Art - Heat carry-over.md` + `reports/board/img/Art - Heat carry-over v01.png`. Five looks; frost is look-only. The mouths go dark 3-2-1 with a last-breath cough ~10 s before cold.

Director, 2026-12-03: likes all the answers and asked to keep every note. Coder 1 starts the piston fix (A) now; the heat carry-over is not built yet.

---
## Point 9 (director, PC1 playtest on build 7a34316, 2026-12-03, relayed by Playtester PC1)
- **Current rev feel: "for now I like it"** (said about the F2 short-shift bog, 0.35 s).
- **Near the engine in iso/3rd person:** while the engine runs, being near it gives **screen shake** and a **louder engine** the closer you get, scaled by the heat level. As the engine nears cold or stop, the sound reflects that and the shake fades. This adds to the heat carry-over idea (pistons keep running after the ship, so the engine feels alive).
Not built; part of the heat idea (explore).

---
## Bug, fix later (director, 2026-12-03)
- **Z-fighting on the pyramid mesh** when you press F and the camera glides in. The director thinks the cut-away has overlapping meshes. Parked: "we can fix later". For Coder 1 (FCamCut cut-away / x-ray section), and the model may need a check by LD/Art.

---
## Playtest 3 notes (director on PC1, build 4087b60, 2026-12-03, relayed word for word)
"I think the sound.. should not come from such a high pitch... during the hot make the sound stay on hot for abit.. and then slowly going down... and I think the pitch must not be that high above th base.. it sound too obvious.. and I think the sound is too loud too.. it can go to quite ambience... but when we press F if the engine still going then we here the engine louder then..

another thing is if the enigne still going .. I think when we press F and come int.. the piston must still be moving.. so I think we must never start from 0 rpm ... we can start at around 800 rpm.. so it's keep steady at base which is around 700 - 800 (hot can be higher) and we start pressing Q.. thats when we take controll of the needle and piston.."

Read as:
- **After-ship voice:** a smaller pitch rise above base (less obvious); hold the hot sound a while, then come down slowly; overall quieter, ambient. Louder only in the F view while the engine runs.
- **F entry:** if the engine is still running, the pistons are already moving when you come in. Never start from 0 rpm: base idle is ~700-800 rpm (hot higher). Pressing Q is when the player takes control of the needle and pistons.
