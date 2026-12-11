# Evening play, Fri 11 Dec: Survival_Fire

Build: `explore/frontier-ring1` at `fb03980b`. Pull, let Unity compile, open the scene **Survival_Fire**, press Play.

You start at 08:00 beside a big live fire. A dry pile lies 4.5 m from it: 6 twigs, 6 logs, 1 round.

## Keys

- **F tap:** pick up what the crosshair is on, or grab the trunk's thick end (empty hands only).
- **F hold:** the axe. Carrying a round: you set it down and split it. Empty hands at a trunk end: you cut a round off. At the standing tree: you fell it.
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
8. **Drag the trunk home.** Tap F at the thick end and walk. When "too heavy here" shows, drop it, cut the rounds it names at the thin end, and grab again.

In the scripted run this took about 10 real minutes, 6 of them dragging.

## What to judge

- **The burn clock.** Does wood last a believable time? Left alone, the start fire is at about half strength after 4 minutes.
- **The round.** About 15 kg, catches only on a big flame. Is that a good rule or a chore?
- **The haul.** The trunk only gets home cut down to about 2 m. Is that a job you would want a sledge for, or one you would quit over?
- **The flame and smoke look.**
- **F tap.** Does it take what you are looking at?

## Known faults, please ignore

- A small fire's smoke still shows a few round puffs.
- No sound.
- The body is the grey capsule.
- The snow-wall step in the fire check fails; it does not affect play.
- The trunk cannot yet be cut in the middle; that is being built now.

## Not checked

- Nobody has played this build by hand. One scripted run with real key presses got through it.
- Whether the fire's glow shows from the tree at night.
- The "fire low, twigs first" case did not come up in the run.
