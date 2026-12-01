# Team working plan v3 (Lead, 2026-12-01). Waiting on the director's yes

## Milestone 1: First Playable Loop
**Update (director, 2026-12-01):** Milestone 1 = **the whole first side** (tier 0 + tier 1, everything before the east breach). The factory loop runs on its own (build → test → research → build more); raids **interrupt** it; later you can also choose to go raiding. New tech and bigger raids grow the first side. The first 30 minutes are only the first playtest window.

**Goal:** a polished loop that is fun to play. You build the factory, feed the engine, a raid comes, you drop into third person and defend the base, you repair and upgrade, and the next raid hits harder.
**Done when:** the director plays a 30-minute session, scores it, and says "this is fun, move on". Nothing else moves on until then.
We don't know how many rounds it takes. We plan for many tweaks and keep going until it's fun.

### Where we start
The current build (`night/engine-draft1-unity`, v8.2) already has:
- a working factory (13 buildings, belts, research);
- the engine burn (rev and shift);
- a rough raid fight (third person, Gleaners and Brutes, raids every 2–4 minutes).

Its weak points:
- Nobody has played v8.1 or newer by hand.
- The fight is a prototype, and the bot never fights.
- 2 bugs make the bot's numbers untrustworthy.

So we **polish what we have**. We don't build new systems.

## The steps (repeat 2 and 3 as often as needed)

| Step | What happens | Who leads | Ends with |
|---|---|---|---|
| **0. The loop on one page** | Minute by minute, what you do in the first 30 minutes: build → engine → raid → defend → reward. With a diagram. | Systems (GM for names) | Your yes on one card |
| **1. Rough loop, end to end** | Fix the 2 bugs. Connect the loop so every raid matters (the base can be hurt, defence pays off). Make sure a raid can be played start to finish. | Coder | Build A + your first playtest |
| **2. Feel pass** | Shooting and hits feel punchy. Enemies are easy to read. Building snaps cleanly. Placeholder sounds for the key moments. Clear grey-box colours. | Coder + Sound + Art | Build B + playtest |
| **3. Tune** | Raid timing, difficulty curve, rewards, numbers. The bot runs the long tests; you play the short ones. | Systems + Coder | Build C + playtest scores |
| **4. Polish** | The engine (your relic pick), key art, sound, UI, juice. | All | Your "it's fun" |

After every build you get one **Playtest card** on the board: 1–5 scores for factory, fight and "want one more round", your best and worst moment, and the top thing to fix. That card decides the next round.

## Each department during Milestone 1

| Department | Loop work (first) | Free lane (only when the loop work is done or blocked) |
|---|---|---|
| Systems | Loop page, raid and reward numbers, difficulty curve, bot test plans | Tech tree pacing for after the milestone |
| Coder | The builds: bugs, loop wiring, feel, tuning; runs the bot | Tests, save system groundwork |
| Sound | Sounds for the loop: raid alarm, gun, hits, enemy, engine under load, build placement | Music direction (paused until the loop is fun) |
| Art | Clear grey-box colours for the loop (player, enemies, buildings, damage); the chosen engine | Culture and palette **with mockups**, giants, texture tests |
| GM | Only the names the loop shows on screen (UI, enemies, buildings), and checking engine truth | Lore Bible, god lore |
| Lead | Card order, locked list, relays, commits, playtest cards | Board upgrades |

**Free-lane rule:** free-lane work never needs you, and it never jumps ahead of loop work. It reaches the board only when it needs your decision, marked **When you have time**.

## Foundation rules (director, 2026-12-01)
Questions that set rules for the whole game can come to the board at any time, marked `Rule:`. Examples: pixels or vertices per metre, palette, sound loudness and licences, naming. They don't expire.

## No double work (director, 2026-12-01)
`reports/Studio - Work list.md` has one owner per task. Check it, and the locked list, before starting anything. A task that isn't on the list goes to the Lead first.

## How we stay together
- **Locked list:** `reports/Studio - Locked.md`. Everyone reads it before starting a task.
- **Ripple notes:** after each of your answers, the Lead tells every department it affects.
- **One owner per joint task.** Helpers send their input to the owner through the Lead.
- **Status line:** each department ends a turn with a line in `reports/board/status.json`. The Lead shows it on the board.
- **Board order:** **Answer first** (blocks the loop) or **When you have time**.
- **Pictures rule:** cards about looks must show pictures.

## Board cleanup done today
Removed 9 cards that no longer fit this plan (backups in `reports/board/archive/2026-12-01/`):
- code-next, art-first-job: replaced by this plan;
- art-comfyui, art-giants, art-culture, art-palette: Art's free lane; they come back later, with mockups;
- snd-direction, snd-prototype, snd-wavs: music is paused; loop sounds go first; the license question comes back before release.

Still open:
- engine pick and collider fix;
- god name (waiting for your feedback);
- casino words in the game's text;
- reward sounds without bells.

## What I do once you say yes
1. Send each department its Milestone 1 role and the rules (also added to `reports/Team - how we work.md`).
2. Systems writes the loop page (step 0), and the Coder starts the 2 bug fixes at the same time.
3. Re-order the board and add the status line.
