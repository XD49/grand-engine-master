---
name: coop-plan
description: Director wants co-op multiplayer (2026-12-03); host-authoritative; the factory rebuild is built co-op ready now, networking comes later
metadata:
  type: project
---

The director asked whether co-op would be hard, then said "yes plan for co op" (2026-12-03). Locked row `coop-plan`.

- **Model:** host-authoritative.
  - The host's PC runs the world sim.
  - Clients send commands and receive the zones near them.
  - No Factorio lockstep (float determinism in Unity is too hard).
- **Now:** the factory rebuild (see [[valheim-world-size]]) is built co-op ready, ~+1 week:
  - one command path for every player action
  - stable entity IDs
  - only the host sim writes
  - the view only reads
- **Later:** full co-op for 2-4 players, rough cost 2-3 months.
- Role idea: one player revs at the lever while the others defend or build. The rev timing stays local to that player and the host checks it.

**Why:** the game is half Helldivers (a co-op game). Adding co-op later without preparing would cost about double.

**How to apply:**
- Every new system (fight, raids, UI, save) should assume several players: enemies target the nearest player, the HUD is per player, the save lives on the host.
- Networking code is not built yet.

**31 Dec 2026, he asked "Is everything still consider coop ?" Lead's frank answer:** the DESIGN is (3 Dec plan, 19 Dec siege scaling, seed-made world, kept store with lasting ids). The survival CODE is not co-op ready: counted on office/window-rows-a, 72 files reach for the one player (Valley.Player), 71 read keyboard/mouse directly, 46 single-instance classes, 0 files carry a player id or a command path. The 3 Dec build rules were for the factory rebuild, stopped on 10 Dec; survival-first said only "co-op can be added later". The 2-3 months estimate no longer holds; real cost unknown. Lead's position: no retrofit now (first biome draft first), but stop adding to the debt: new systems take "which player"; the pack save is ordered in a world part + a per-player part (player 0). Proposed to him, awaiting his answer: a read-only co-op audit at the office after joint-16 (cost + the cheapest rules to follow from now).
**31 Dec DECIDED (director): "I think we should just prepare and make sure what we built allow for co op later. Im just asking since i thought you might forget already."** STANDING RULE for every order the Lead writes: new systems are co-op ready (take which player; per-player vs world state; lasting ids; one action path, input only in the input layer; seed-only world; enemies choose among players). No networking, no retrofit for its own sake. Sent to the office as a standing rule; a half-day read-only page on the old code's worst places is ordered for after joint-16. The Lead HAD let this slip since 10 Dec: put the co-op line into every new system order.
**31 Dec DECIDED (director): at a start the game ASKS ("It ask"): continue the last save or a new world (ordered for joint-16 after the pack save's first half). LATER, not ordered: "the player should be able to pick what they look like. Like character creation", for single player and co-op; the per-player save keeps room for a look record. Fits [[modular-character-equipment]].**

**1 Jan 2027 DECIDED (director, on the co-op readiness page `reports/lead/talk-pages-01-01/COOP-READINESS-joint-16-found.md`):** steps 1, 2 AND 3 approved ("Yes start and we should do step 3 too. Since every person loot is their"): 1 = player handle (id, player object, registry) + debt counter, 2 = save by player, 3 = per-player state onto the player. Steps 4+ are NOT a project; they ride with other work. Loot is per person.
