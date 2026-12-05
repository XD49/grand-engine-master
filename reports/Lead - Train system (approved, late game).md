# Train system: approved design, built late (Lead, 5 Dec 2026)

**Status:** approved by the director on 2026-12-05 as the train system we will build. It is a LATE-GAME feature: nothing gets built or briefed to coders until the director schedules it. It already shapes the world map design.

## The rules
1. **Track anywhere.** Heavy track can be laid freely (Factorio style). The arms and the crater give natural main routes and bottlenecks.
2. **Signals are placed by the game.** Factorio-style rail and chain signals, placed and re-placed automatically after every track edit: a chain signal before each junction, a rail signal after it, spacing to fit the longest train. Stations default to 2 platforms.
3. **Manual override (optional).** A player can place, move or change any signal. An edited signal is "manual"; the game never touches it, and a "reset area to auto" button puts it back. Manual areas show "manual: jams possible". A rule checker warns about risky edits, and a run-time jam check names the stuck trains.
4. **Safety in auto areas.** No train stops inside a junction. A train is refused a schedule if a loop would hold too many trains, and the game says why. On two-way single track, the stretch between passing sidings is one block, so only one train at a time runs between sidings.
5. **Enemies and track.** Enemies never target track. Trains run over enemies (impact ~ mass x speed); a big wave can stop a train.
6. **Raids and trains (option A).** Raiders don't hunt trains. A train stopped near a fight, or right after running over a pack, can be hit.
7. **Players riding.** Enemies notice a train with players on it from farther away (about 1.5x) and attack the **wagon the players ride**, not the rest of the train.
8. **Gun wagon.** A buildable wagon with gun seats (co-op friends too) and armour slots; better armour for farther zones. Riding out and mowing down hordes is part of the fight half.
9. **Losing the gun wagon.** Only the gun wagon is lost. The rest of the train and its cargo are kept. The wreck lies on the track: the players fight on foot, then clear or repair it to free the line.
10. **Wrecks and spares.** Any wrecked wagon blocks its block until it is cleared or repaired.

## Build notes (Coder 1, advice)
- Order: block core first -> auto signals -> manual override last, and only if a playtest shows players want it.
- Cost: about 6-7.5 weeks in total (manual signals alone 4.5-6; the auto-placer +1-1.5; the override +0.5-1; about 1 week of it is UI: signal look, block colour view, wait reasons).
- Co-op: the host runs the auto-placer; signals sync as normal entities, with an owner flag. Far away, the rate model treats blocks as simple events.

## What it means for the map now
- Leave room for track: flat corridors along the arms, rim gaps, Head lifts, arm tunnels.
- Put natural junction spots (Heads, rim gaps) where the player can defend a station.
- Far zones are reached by train, so ride-out fights happen along the routes.

Sources of the discussion: session log 2026-12-05-home-check-up.md (20:00-21:50); pictures in reports/explore/ (Rail two tiers, Rail free and signals, Rail hoop token, hoop_v02, Factorio trains vs hoops).
