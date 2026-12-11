# Evening play, Fri 11 Dec: Survival_Fire

Build: `explore/frontier-ring1` at `5e53176f` (sent Sat 12 Dec; the build before it was `f0985a67`). Pull, let Unity compile, open the scene **Survival_Fire**, press Play. **This build has NOT been run by real keys by us: you asked for it early. See "Sat 12 Dec build" at the bottom first.**

You start at 08:00 beside a big live fire. A dry pile lies 4.5 m from it: 6 twigs, 6 logs, 1 round.

## Keys

- **F tap:** pick up what the crosshair is on, or grab the trunk's thick end (empty hands only).
- **F hold:** the axe. Carrying a round: you set it down and split it. Empty hands at a trunk end: you cut a round off. At the standing tree: you fell it. Empty hands at a trunk's side, away from the ends: you cut it in two there. The box at the right names which before you hold.
- **X:** put what you carry into the fire.
- **Q:** lay down what you carry.
- **C:** strike a match.
- **H:** show all keys, the dig panel and the debug lines.

## What to do

1. **Feed the fire from the pile.** Logs first, then the round once the flame is big.
2. **Walk to the dead tree and hold F.** It falls after 6 blows.
3. **Cut a round.** At the trunk's thin end, with empty hands, hold F.
4. **Split it.** Tap F on the round to lift it, then hold F.
5. **Carry logs home and feed the fire.** If the fire is low, twigs first, logs once it flames.
6. **Put a round on a big flame.** A round only catches on a strong fire.
7. **Walk away for two minutes and come back.**
8. **Drag the trunk home.** Tap F at the thick end and walk. When "too heavy here: cut it down to about L m" shows, drop it, stand at its side at about that length and hold F to cut it in two. Drag each length home.

In the scripted run this took about 10 real minutes, 6 of them dragging.

## What to judge

- **The burn clock.** Does wood last a believable time? Left alone, the start fire is at about half strength after 4 minutes.
- **The round.** About 15 kg, catches only on a big flame. Is that a good rule or a chore?
- **The haul.** The trunk comes home as 3 or 4 lengths, about 6 minutes of dragging. Is that a job you would want a sledge for, or one you would quit over?
- **The flame and smoke look.**
- **F tap.** Does it take what you are looking at?

## Known faults, please ignore

- A length cut on the steep part of the slope slides downhill until it stops.
- Split logs can end up against the trunk where you cannot reach them; walk round to the other side.
- No sound.
- The body is the grey capsule.
- The snow-wall step in the fire check fails; it does not affect play.

## Not checked

- Nobody has played this build by hand. One scripted run with real key presses got through it.
- Whether the fire's glow shows from the tree at night.
- The "fire low, twigs first" case did not come up in the run.

## Deadtree Forest test (new in this build)

A stand of 25 dead trees now starts 12 m from the fire. The old tree is still there at 40 m.

- **Thin poles** fall in 2 blows and drag home whole. One pole keeps a steady fire for about 8.6 real minutes; a night needs about two.
- **Thick trunks** need cutting into lengths, as before.
- **Broken snags** fall fast and give one short length.
- **Where you stand decides the cut:** within 0.6 m of a trunk's end you take a round off; anywhere else along it you cut it in two there.
- **Blows follow thickness:** 1 for a thin pole, 4 for a thick trunk.

Known faults here: felled trees pass through standing ones; a tree can lie across the next one; no wind shelter or deeper snow among the trees yet.

## One thing to know before you start

**Feed the fire while it is still burning well.** A pole round only catches on a fire of about 7 kW or more. Put rounds on a fire that has dropped too far and they lie there unlit and smother it. "Small" on screen is not always too low, because the coals count; trust the warning line. The hands box now says "fire too low for this: twigs or logs first" when the next piece will not catch. If the fire is low, twigs or split logs first, rounds once it flames.

A big fire eats about one pole every 3 game minutes.

## After your first play (new in this build)

- **Take pieces back:** tap F on a side fire to take a piece out, burning, charred or unlit. A burning piece stays lit in your hands; X puts it into the fire still lit.
- **Side fires join:** one that touches the main fire burns into it. A burned-out one leaves only charred pieces, no black plate.
- **X is aimed:** it feeds the fire you look at. With two in reach the hands box says which.
- **Reach grows:** you toss wood into a big fire from up to 4.5 m.
- **Look down** goes to 70 degrees.

Known: a big fire still lights dry twigs up to 4 m away, so side fires still appear; an emptied side fire keeps a small glowing coal disc until it cools; seen from straight above, the flames look flat.

## Sat 12 Dec build (5e53176f): read this first

Sent early at your request. Tests pass on it; nobody has played it by real keys. Expect rough edges.

New since your play:
- **Twigs beside the fire no longer loop.** A piece that cannot stay alight never catches, it only dries. In calm air close pieces catch; in wind they mostly do not.
- **Wood stacks as a standing pile** with real-size sticks, and the flame grows with it. An upright pile burns faster (more air).
- **Carry the fire:** take a burning piece out with F. It dies after 30 game seconds; one line warns you. A burning round is too hot to carry.
- **Trunks burn:** push a trunk end into the fire, or lay a trunk across it; across, it burns through into two.
- **Oil: hold O.** Aim at the fire, a trunk, a piece of wood, or the ground. Walking while pouring lays a trail; C lights oil in reach.
- **Look down** further (70 degrees), X is aimed, and the reach grows with the fire.

Known faults in this build:
- **Oil on a big fire is far too strong and will burn you.** One litre makes a fireball. Fixed in the next build. Pour briefly, or from a trail.
- **The flame look is the one you rejected** (hard edge, not see-through). The soft-edge pass is in work.
- **"Fire too low" still blocks thick wood, and wind can still eat a match.** Both are removed in the next build.
- **No flame is drawn along a burning trunk yet.** It chars and burns through, but looks unlit.
- **Trunks do not catch from a nearby fire or from oil alone,** only where they lie in a fire.
- **A dug pit under 3 m across shows no walls.** Finer snow is in work.
- The forest does not burn yet.
