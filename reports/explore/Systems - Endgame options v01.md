# Endgame: what comes after tier 4 (Systems structure, v01)

> **⚠ FLAG FOR THE DIRECTOR (put this on the card):** Locked says **16–24 h to wake the engine**. At the decided Middle pace, the Turnover (A, and B's midpoint) lands at **~8.5 h**. Only B's far gods reach 16–24 h. **Pick one:** count "turnover + the open world after" toward 16–24 h, **or** re-time the turnover (that's ~10–14 more tiers before it).
office-Systems, 2026-12-03. **Options only, for the director's morning pick** (gap list item 1).
- **Story and lore:** GM, `wt-gm/reports/explore/GM - Endgame options v01.md` (A The Turnover, B The Long Line, C The Cycle). This page gives the rules for the same three.
- **Picture:** `reports/board/img/Systems - Endgame options timeline v01.png` (when things happen, in hours). GM's art briefs are the concept art for each option.
- **Today's end:** tier 4 at ~215 min, content ends at ~280–300 (Middle pacing, DECIDED).

**The pacing flag that hangs over all three:**
- Locked (director, 11-30): **"16–24 h to wake the engine, then one long open world"**.
- tiers.csv's plan is 8–12 h. At Middle pace, each new tier takes ~70–80 min, so the turnover (waking the Sleeper) lands at **~8.5 h after tier 7**.
- Reaching 16–24 h before the turnover would take **~10–14 more tiers**: too much content for now.
- **So each option says where the hours come from.** B is the only one that reaches the 16–24 h band without padding, because its far gods come after the turnover.

---

## 1. The three options
| | **A. The Turnover** ★ (+ B's road later) | B. The Long Line | C. The Cycle |
|---|---|---|---|
| **Tier 5+ content** | T5 **Coolant** (the west springs; Quench, Cooled bearings, Quenched steel; drafted) · T6 **Throughput** (the old plan's tier 5: speed parts, top belts) · T7 **The Last Ignition**: the Vigil, a stockpile of final goods from all four arms, then the rite | T5–T7 as A, but the Sleeper's turnover is a **midpoint**. Then **trains and far outposts** (the "later" tier from the tier 4 card) cross the barrier: one region per far god | One game ≈ tiers 1–6 plus a short turnover rite. Each of the 4 games changes the start (first raider, ground, ore mix). No trains |
| **The barrier** | Opens **after** the ending (the Sleeper's heat; its form waits on D5). Past it, the open world goes on: B's road, built later | The **core loop** after the midpoint: each crossing needs a train line plus a held outpost | Game 4 ends **at** the barrier. It's never crossed in-game |
| **End condition** | Ship the last ignition **below the red after its long burn = the thaw** (the good ending). Push past on purpose = the **greed ending** (a small Burnout) | Soft: the farthest god turns over and the Cold Smoke falls back past the horizon. Credits, then play on | Each game ends at its own turnover. Four make a cycle |
| **Run or campaign** | **Campaign** (one long save). After either ending: keep playing the open world, **or** start a new game on harder ground (NG+) carrying cores | **Campaign**, one world, no reset | **Runs**: each game is a fresh map, with codex, rites, the Master's tally and cores kept. This is today's code's shape (cores and relics already carry between runs) |
| **Replay value** | Two endings (thaw / greed), NG+ on harder ground (the existing `threat` and `richness` pace knobs), map seeds | Long, not replayed: seeds change which far gods are near; 4 Fault families with their own raiders | Highest: four different starts, carry-over, a cycle to finish |
| **Build size (Coder)** | **Medium.** 2 content tiers (like tiers 3–4: small each) + the rite (a long-burn mode of `EngineCore`) + 2 ending scenes (reuse the frost roll-out as the thaw) + NG+ (knob presets) | **Very big.** All of A's tiers, plus trains (rail, stations, vehicle, routing), a much bigger map or region scenes, outpost defence, 4 new raider families, 4 rites | **Medium–big.** 4 start variants, 4 grounds (Art), save between games; carry-over mostly exists (`EngineTree`) |
| **Pacing line (Middle)** | T5 ~4.8–6 h · T6 ~6–7.3 h · T7 rite ~7.3–8.7 h · **ending ~8.5–9 h** (in the 8–12 h plan, **under** Locked's 16–24) | Sleeper ~8.7 h · 4 far gods ~3.5 h each · **soft end ~22–23 h** (inside Locked's 16–24) | ~6–7 h per game · **cycle ~25 h** · each game is short of 16 h |
| **Clashes** | Locked 16–24 h (ends early, unless the open world after counts) | Size, and the story has no clear finale | The director's "one long open world"; GM's "different face first" breaks the fixed 1-3-4-2 play order |

**Systems' pick: A now, B's road later** (agrees with GM):
- A gives the run a shape with a medium build.
- B's road becomes the post-ending open world when trains are built: the decided "later" tier, so nothing is wasted.
- C's best part (carry-over) lives on as A's NG+.
- **The 16–24 h line needs a director word:** keep it as "turnover plus the open world after" (A+B), or re-time the turnover itself.

## 2. Rules for A's last ignition (the part that's new)
- **The Vigil (T7):**
  - research the rite;
  - stockpile `rite_goods` of the top goods, one kind from each arm (e.g. 20 heat cores, 20 quenched steel, plus T6's top parts).
  - The goods are offered at the four mouths.
- **The rite:** one long burn (`rite_burn_s` ~180 s) with the normal rev and shift. The heat climbs well past today's ceilings, and the redline sits on the gauge as always.
  - **Raids come at full strength** while it burns. Noise is maxed, so it's a final defence.
- **The thaw:** ship below the red after the full burn. The ending scene plays, the barrier opens, and the game goes on (or NG+).
- **The greed ending:** keep pushing **past** the red and hold it for `greed_hold_s` ~10 s with a deliberate input (a held shift, never a miss). That gives the small Burnout ending scene, then NG+ on harder ground.
- **A normal meltdown in the rite** is not an ending. It cracks as usual, the stockpile is spent, and you rebuild the goods and try again. At 0% the failure spec's dark state and crank apply.

## 3. Answers to GM's questions
1. **Can the greed ending "lose" a game?** It ends the game, but only **by choice**, never by accident. Cracking to 0% never ends a game now (failure spec v01: dark, then crank). A meltdown in the rite just costs the stockpile. Greed needs a held push past the red, so it's an ending the player picks. After it, NG+ carries cores, so it's a different ending, not a fail.
2. **Does tier 5+ fit B?** Yes, if trains and far outposts come **after** the Sleeper's turnover, as GM wrote. That's the tier 4 card's "shafts now, trains later". Note: shafts (tier 4) stay inside Home; trains are what cross the barrier.
3. **Run or campaign (C):** today's code is run-shaped (cores and relics carry between runs; dark used to end the run). Systems' view: a **campaign with NG+** (A) keeps the director's "one long open world" and still uses that carry-over. A pure 4-game cycle (C) is the best for replay, but it fights the open world.

## 4. Ties to other work
- **Failure spec v01 §6:** cores (GM renames them after the pick, since they clash with "Heat core") get their trigger from **an ending** (thaw or greed), plus a manual restart. Under C, the end of each game.
- **Tier 5 Coolant** (held) becomes A's T5. **Trains** become B's road.
- **Call-downs 6–7** (Long Stroke, Waking Stroke) land in T6–T7 (A). The Waking Stroke is the rite's own blow.
- **New enemies past the Seizer** ("the Faults") are needed for T5–T7 in all options. That's a later Systems + GM + Art job.
