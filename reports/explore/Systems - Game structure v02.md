# Game structure v02: the Full Turn, free side order, trains (Systems)
office-Systems, 2026-12-03. **PROPOSED.** This follows the director's comments on v01 (given to GM in chat). The lore and names come from GM: `wt-gm/reports/explore/GM - Structure notes v01.md`. Systems owns the rules and numbers below.
> **Words (director, 12-03):** "sortie" is dropped. **raid** = the Master goes out; **base raid** = raiders come to you.
**Picture:** `reports/board/img/Systems - Game structure v02.png`. **Raid side:** `Systems - Factory and raid numbers v01.md` (the separate proposal the director asked for).

**Director-agreed (12-03):** far gods are the post-game · side 3 the Settlement as written · raids mainly give the Master's gear and upgrades · each side = one stroke.

## 1. The shape (v01's frame kept: 4 sides × 3 tiers, ~18 h)
| Chapter (stroke) | Hours | Tiers | Opened by | What load means for this face |
|---|---|---|---|---|
| **1 Intake** (the start face) | 0–3 | T1–T3 | — | Fuel + ore taken in by line |
| **2 Compression** | 3–8 | T4 shafts · T5 coolant · T6 throughput | **A breach raid to any sealed face** (Pressure 2), then the pry | Shaft power sent out |
| **3 Power** (the Settlement) | 8–13 | T7 the Hands · **T8 the Line: first trains** · T9 goods | A breach raid (Pressure 3) | Rations + Lamp oil kept up while the face ships |
| **4 Exhaust** | 13–17 | T10–T11 heavy trains, deep raids · T12 the Vigil | A breach raid (Pressure 4) | Side 4 pick: relics restored (A, the Deep ★) or far ore hauled (B) |
| **The Full Turn** | ~17–18 | the rite + push ladder | All 4 faces at load | — |
| **After** | 18 h + | far gods by train (redline bronze keys), NG+ | | |

- **Opening side 4 is no longer the end.** The end is **all four faces at load at once** (§2). That forces the rebuild the director wants.
- **The stroke follows the chapter, not the face** (GM). Pacing and tiers count sides opened, so free order costs nothing in pacing.

## 2. The load and the Vigil [NUMBER, PROPOSED; bot-tuned]
- **Each face has a load gauge.** It's at load when both rates hold for 60 s:
  - **in:** `face_load_in` **600/min** (ore + fuel on the trays, by line only; hand-feeding doesn't count);
  - **out:** `face_load_out` **240/min** (bars off the shelf by jibs).
  - Faces 2–4 swap in their own stroke measure (shaft power, Settlement upkeep at 100%, relics or far ore). Sizes are set so each is about as hard as face 1's.
- **The rule that forces the rebuild:** a face's own ground (its ring veins) can feed at most **~40%** of `face_load_in`. **≥60% has to come in by train from outposts.** So the early spaghetti can't reach load, and the main line plus outposts are the endgame.
  - Bot check L1: a face fed only by its own ground stays under 45%.
  - Bot check L2: a good train build reaches load on face 1 by ~15 h.
- **The Vigil (T12):** all 4 faces at load together for `vigil_hold_s` **300 s**. A face dropping under 90% load pauses the count; it doesn't reset it. Base raids come at full strength, at the camp too. When it fills, the rite opens.
- **The rite** (endgame v01 §2): a `rite_burn_s` 180 s burn, then **the final turn**, `turn_s` 30 s, where the push ladder counts.

## 3. The push ladder (the final turn)
| Mark | Mult on the final rate | Risk while held (ticks in the 30 s turn) |
|---|---|---|
| Stop in time (red line) | ×1 | None. **The thaw always works at ×1** |
| First mark | **×1.25** | Every 5 s, a **10%** chance a random face drops under load (it counts at half until refed) |
| Second mark | **×1.5** | The above, plus a base raid surge on every face and the camp (base raid points ×2) |
| Third mark | **×2** | The above, plus **one face goes dark every 8 s** unless its tray is full. **3 dark faces = the turn fails:** the stockpile is spent, no ending, rebuild and retry (no game over) |
| Past the last mark, held `greed_hold_s` 10 s | — | **The greed ending** (the most bronze, no thaw, NG+ colder) |

- **What the multiplier buys: redline bronze** (GM; it replaces "cores").
  - The pour = final rate × the mark.
  - A **far-god key costs 100 bronze**. A factory that's exactly at load pours **~80 at ×1**, so the first key is **"a little short"**. Hit it by pushing to ×1.25, or by building past load (an over-load face counts up to 150%). **Optimise or gamble**, which is the director's greed temptation with a safe road beside it.
  - Each mark reached also gives one top Master gear piece (GM).
- **The 1-3-4-2 easter egg:** a free first mark (×1.25 with no risk) plus the hidden codex page. It's never hinted.

### 3b. Bronze after the Turnover (director's loophole worry, 12-03; GM Structure notes §6)
- **No second pour:** the Turnover is **once per save** (a god turns over once), so "do it twice for 160" can't happen. The one pour (~80 × the mark) is the **first** bronze.
- **After it, every ship at load pours a little.** The mark is the needle at the ship moment, and its risk is today's heat model (cracks, meltdown) plus Noise, so no new risk code is needed:

| Mark at the ship | Bronze per ship | Per hour (~48 ships/h at load, ~75 s each) | Time to a key |
|---|---|---|---|
| ×1, stop in time | **2** | ~96 | **~2.6 h** ("one evening") |
| First mark | 3 | ~144 | ~1.7 h |
| Second mark | 4 | ~190 | ~1.3 h (more cracks; base raids come sooner) |
| Third mark | 6 | ~290 | ~0.9 h on paper; meltdowns and dark time eat into it |

- **Key costs climb:** key 1 = 100 (the Turnover pour plus a little), key 2 = **250**, key 3 = 300, key 4 = 350. The table above uses 250.
- **The Governor** (post-game upgrade): runs ×1 ships without the Master, at **1.5 per ship** (75%). It's a safe idle trickle, but **only the Master's hand can push**, so pushing always beats idling.
- **The Ancient metal era** (the director's post-game idea): building with bronze goes against lore truth 3 (the Master never builds with Ancient metal), so it needs a **director exception**. Systems is fine with it: bronze becomes a build material, and the Governor trickle feeds it.

## 4. My calls on GM's questions
1. **Shafts vs free side order:** **shafts (T4) belong to chapter 2, so to whichever face you open second.** Every sealed face has an old trench of bearing blocks. **The Drive End (west) has 7, the others 3** (salvage check numbers). So the Drive End second is the easy road (a free first shaft), and another face second costs ~4 more built bearings. **Coolant (T5):** springs lie on every face's ground, with the most in the west. **Each sealed face's ground is richest in one rare ore** (GM: Nickel, Graphite, Mica). Thin seams sit everywhere, so no order dead-ends. **Your open order decides what comes easily first:** a real choice, not a lock.
2. **Hot bricks vs raid length:** in the numbers page §3. In short: there's no timer on warm spots (craters, halts, the tractor, trains). The frost timer only runs between them. 2 bricks cover a 6 min Pressure 1 raid; a 12 min Pressure 5 raid needs 4 plus a coat. No timer before T3: hour 1's nests sit on warm craters.
3. **Trains at T8** (director's question): yes. The first train at T8 links base, camp and outposts. T10 heavy trains are **required for load** (the 60% rule). T11 armoured train deep raids. The post-game crosses the barrier. **The tractor (side 2) is the warm vehicle before rail.** This changes DECIDED "trains later" from "after the Turnover" to T8, so the decision card needs updating.

## 5. Cost and risk
- **Build:** load gauges and the Vigil (small), the ladder (a mode on the rite), breach raids (reuse raids), and trains (**big**: rail, halts, semaphores, schedules). Trains are now on the main path, not the post-game, so they're the biggest new system in the game.
- **Free order adds test cases:** 3! = 6 open orders. Bot check: each order reaches T6 within ±15% of the others.
- **Hours stay ~18 h:** load-building fills T10–T12. The rebuild is the play.
