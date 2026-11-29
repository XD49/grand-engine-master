# Plan: the combo burn, tech tree v3 and the new roadmap

Status: a proposal for the creative director, written 2026-11-29 after you played the combo toy ("I like it a lot"). Nothing is built in Unity yet. The tree is on the Design Studio page **"Tech tree v3 (proposal: combos)"**.

## Does it still fit the original objective?

| Pillar / rule | How the combo burn serves it |
|---|---|
| Hand first, automation later | You feed by hand in order from minute one. Belts give random combos (tier 1), and the Sequencer that writes the order comes at tier 5. |
| Self-authored risk | Combos add heat, so a hot streak also brings you closer to meltdown. You choose to keep chaining or ship. |
| Legible luck | Combos are fixed patterns you can learn. Wiring adds a combo preview, and the Codex lists what you've found. |
| Premium, never casino | Metallurgy names (Pure run, Bronze weave, Spark). The fire streak is flames and sparks: no cards, chips or reels. |
| The factory is the bankroll | Better goods (bars, parts) make better combos, so optimising the factory raises the combo ceiling too. |

**Drift to watch:** the burn now asks for two things at once, feeding in order and timing pushes. In the toy that felt good, but in Unity you also walk. If it feels busy, the fix is a short "feed window" after each push, not removing combos.

## What changed in tree v3 (from v2)

- **Tier 0:** the combo burn is core. Pure run and Bronze weave are known at the start. Full spectrum and Spark are hidden in the **Combo Codex** until you land them by chance (a discovery moment). The fire streak is +10% per combo in a row.
- **Tier 1, Haulage I:** our belt twists, momentum belts (a lane that stays full speeds up) and the thrower arm. Belts into the engine feed in arrival order, so combos happen by luck.
- **Tier 2, Smelting:** your first bar also teaches the **Refined chain** combo.
- **Tier 3, Ironworks:** the handful arm keeps the order of what it grabs, so a crate and an arm can drop a whole Pure run.
- **Tier 3, Wiring:** the old Streak counter is removed, because the fire streak is core now. It's replaced by the **combo preview**: the fuel line glows for the combo the next item would complete.
- **Tier 3, Overcharge:** Overdrive the line means more items per second, so more combos and more jams.
- **Tier 5 (new), Sequencer:** set a 5-slot order and it pulls from crates. Trigger it during a burn (Q) and keep pushing, and you can still hand-feed over it. This is your loop: start, push, trigger, watch combos climb, push, ship.
- **Tier 5, Fabrication I:** parts join the combos. For example, Clockwork is cog, relay, cog.
- **Tier 5, Engine fittings I:** adds **combo fittings**: Bellows (Pure run pays more) and Flux (Bronze weave also takes bars). These are the run-to-run variety, like jokers but parts of the machine, and a meltdown destroys them.
- **Tier 6:**
  - Mk II gets a longer fuel line (6).
  - **Sequencer II** (new): 8 slots, loop mode, and two sequencers can interleave.
  - Ore traits ride into combos.
- **Tier 7, Ember:** the kind of Ember now comes from the combos you landed.

## Roadmap (replaces the v6/v7/v8 rows in the exploration doc)

| Build | Contents |
|---|---|
| **v6: Combo burn** (next, in Unity) | The fuel line on the HUD, 5 combos, the Codex with hidden combos and discovery pop-ups, fire-streak tiers with flames and sparks on the engine, combos add heat, belt-fed random combos. Sandbox as today, so it tests the feel only. |
| v6.1 | Start by hand with tier 0–2 unlocks and the "Unlocked" moment (the progression-start card), plus the repair spec |
| v7 | Tier 3 metal discoveries, momentum belts, handful and thrower arms, Overdrive the line, combo preview |
| v8 | Decoding, the Archive and Insight, part combos, Sequencer I, Engine fittings I with combo fittings (destroyed on meltdown, salvage drops) |
| v9 | Mk II, Sequencer II, ore traits, Ember |

## v6 Unity spec (what I will build)

- **Fuel line:**
  - During a burn, every item that enters the chamber, by hand or by belt, joins a line of up to 4.
  - The line's tail is checked against the combos, and the first match wins.
  - If the line goes past 4 without a combo, the oldest item drops off and the streak breaks.
- **Combos** (placeholder numbers from the toy):

  | Combo | Pattern | Mult |
  |---|---|---|
  | Spark | 2 of a metal, then aurite | ×3 |
  | Full spectrum | 3 different metals | ×2.5 |
  | Bronze weave | I-C-I or C-I-C | ×2 |
  | Pure run | 3 of the same metal | ×1.5 |
  | Refined chain | ore, then bar of the same metal | ×1.8 |

  Parts (cog, circuit, lens) don't form combos until v8.
- **When a combo lands:**
  - The streak goes up by 1, and the mult is the combo mult × (1 + 0.1 × (streak − 1)), capped at ×6.
  - The combo's items pay (mult − 1) times their value again as bonus fuel.
  - Heat goes up by (mult − 1) × 4.
- **Fire tiers:**
  - Streak 2, "Heating up": orange.
  - Streak 4, "On fire": bigger flames on the engine and a flicker.
  - Streak 6 or more, "Blazing": blue flames.
  - A burst of sparks on every combo, and smoke when the streak breaks.
- **Codex:** a HUD list of the combos. Hidden ones show as "???" until landed, and the first landing pops "DISCOVERED: Spark".
- **The current ship streak** (ship within 60 s) is a second "streak" and would confuse players. I recommend removing it in v6 (card on the board).
- **Hand feeding:** hold E feeds the top of your stack, every 0.18 s. To choose the order you control your stack order (mine or pick up in the order you want), and **1–3 picks which metal to feed next** from what you carry. This replaces the toy's click-to-feed buttons.

## Agreed later the same day (supersedes the spec above where they differ)

- **If you push it, you feed it.** On any engine you ignite and push, only your hands and the combo arms you fire write to the fuel line.
- **Belt fuel is bulk fuel.** It keeps the burn alive and adds value, but it adds **no heat** and never enters the combo line. There are no random belt combos.
- **Heat shows live** during a burn (a trial; check after the playtest), and the ceiling stays hidden. Feeding by hand and landing combos both add heat, and a meltdown can come at any moment.
- **The combo arm is a tool you fire.** It loads a combo slowly, and **Q** drops it into the line when you choose. In the v6 graybox it's a built-in arm on the engine that assembles a known combo from the belt inflow, roughly every 8–10 s.
- **Sequencers and the governor only run engines you have fully automated.** The stage ladder (small, medium, large, Grand, maybe more) and how it fits the roguelite runs are left to explore later. **Focus now: make the first stage fun.**

## Decisions for you (on the Studio Board)

1. Adopt tree v3 as the main tree?
2. Remove the 60-second ship streak now that the fire streak exists?
3. Go ahead with v6 in Unity as specced?
