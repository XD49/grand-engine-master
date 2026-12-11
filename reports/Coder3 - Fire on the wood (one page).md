# Fire lives on the wood: the smallest model (for the director's decision)

Coder 3, 12-12. No code; nothing built. Answers the Lead's seven questions.

## 1. The model

Every piece, trunk and tree is a row of segments, each about 0.3-0.5 m long. A twig is 1 segment, a log 1-2, a pole 3, a 5 m trunk about 12, a standing tree about 8.

Each segment holds five values:
- kg of wood left
- water
- heat (one number, 0 = cold, 1 = ignition)
- burning (yes / no)
- embers (kg)

Each tick, a burning segment:
- burns wood at a rate set by its thickness, so thin wood goes fast;
- gives off heat;
- passes heat to its neighbours in its own row, and to any segment of another piece within a short reach (touching gets the most; it falls off with distance and is pushed downwind);
- dries wet wood first, which uses up the heat.

A segment whose heat reaches 1 starts burning, as long as its water is under the smother line.

A "campfire" is only a group of burning segments close together. The game finds the groups each tick, for X, the warmth and the view.

Where your reading needs a change:
- **No separate Forest Burning Threshold rule is needed.** Heat falls off with distance and is spent on drying, so wood beside a small fire only dries and never reaches 1. Beside a big group, the heat at the same distance passes 1 and the wood catches, downwind first. The "threshold" is the size of a group whose heat reaches 1 at about 1 m. That is one number to tune, and it comes out of the rule.
- **Segments need kg left and embers, not just a "burnt" flag.** Without them a log cannot burn down slowly, and embers cannot outlast the flame.
- **"One threshold" needs a second number.** The wind takes heat off embers (as the director asked), so embers need their own lifetime. That is two numbers, not one.
- **The game still needs to name the fire.** X ("into the fire"), the warmth on the HUD and Coder 4's flames all need a group to point at. The grouping is about 60 lines and no rule.

## 2. What survives, what goes, how many settings

| Survives (reworked) | Goes |
|---|---|
| The wood pieces and their sizes (FuelPiece.Wood, the pieces you pick up in FirePieces) | Burn.cs's fire-place model: size classes as rules, the keep rule, catch curve, Need, the soaked oil bed, coal pool, pit sinking, PitInShelter |
| Matches (counted, need dry wood) | The side-fire rule, the brand model as a separate thing, the growing feed reach, the spread rule (OilAndSpread spread part), the L "new fire place" key |
| TrunkRig: drag, cut, bury in snow; it gains segments | FireRigTrunksAndOil's trunk-in-fire glue (a trunk burns like any piece) |
| Oil patches on the ground (reworked as poured liquid, step 5) | The fire's own pit / base-of-stones rules |
| The hurt, the heat field, "feels like" | Most of BurnSettings (82) and the fire half of FireSceneSettings (71) |
| FireView (Coder 4), fed per group instead of per fire place | |

Lines: Burn.cs (340) and about half of FireRig.cs (1,183) go, about 1,200 lines in all. The new model is about 500-700 lines.

Settings drop from 153 to about 22:
- ignition heat
- heat per kg
- burn rate by thickness
- heat out per kg
- pass rate touching
- reach
- falloff
- wind push
- drying cost
- smother water
- ember life
- wind on embers
- snow smother depth
- snow melt per kW
- oil burn rate
- oil flow
- the burn speed
- segment length
- hurt per kW
- flame size per kW
- the "awake" heat
- cold step rate

## 3. The burn clock

Drop x48 and burn on real time with one burnSpeed of about x3. In real life:
- a 2 kg log in an open fire lasts 45-60 min;
- a stick lasts about 10 min;
- a twig lasts about 1 min.

At x3 that becomes:
- a log about 15-20 real min;
- a stick held as a torch about 3 real min (the director's "a few minutes");
- a twig about 20 s, still long enough to see it catch.

The day/night budget: a day is 30 real min (20 day + 10 night).
- A Steady fire burns about 1 kg per 4 real min, so a 10 min night needs about 3 logs fed one at a time.
- That gives a night's fuel of about 6-8 kg, two or three loads. That is a budget the player can feel, which x48 lost: there a log was gone in about a minute.

It is one number. If the director wants hungrier nights, raise it.

## 4. Cost

Today, 25 fires cost 1.27 ms, about 10 pieces each.

2,000 trees × 8 segments = 16,000 segments. Stepping them all every frame would be about 1-2 ms plus the neighbour search, too much. Only step what is warm:
- **Awake list:** a segment joins it when it is burning, has embers, or its heat is over 0.05. Everything else is not touched at all.
- **Spatial hash:** a 1 m grid of burning segments. A warm segment looks only at its own cell and the 8 around it.
- **Rates:** burning and nearby segments step at 10 Hz, not every frame. A fire needs no 60 Hz.

A camp fire is about 50 awake segments, about 0.05 ms. A real forest fire of 300 trees burning at once is about 2,400 burning plus about 3,000 warm segments at 10 Hz, about 0.3-0.5 ms.

The cost is the view, not the rules. One flame per segment will not fit. Coder 4 has to draw per group, or per few segments.

## 5. Physics wood

What exists:
- TrunkRig: a trunk is two ends with a custom drag model, not a Unity rigidbody. It handles friction on snow, a taut pull, a running trunk shoving the body, ploughing a groove, and cutting in two.
- Loose pieces are only transforms laid on the surface, with no physics. They can be picked up, laid down and tossed (the toss is looks only).

What "push with the shovel" needs:
- **Loose pieces:** a shove. The shovel's swing gives each piece in its arc a push. A piece then slides on the snow with friction, stops against snow banks, and can roll a little if round. A small custom slide, like the trunk's, with no Unity rigidbody, which keeps the fire's state host-owned for co-op.
- **Trunks:** the same push applied at the hit point, through the drag rules that exist. A shove at one end swings it.
- **Snow:** a piece pushed into a pile gets buried, and the snow model already buries trunks.
- **The view:** a burning piece pushed off a group simply becomes its own group.

## 6. Steps (smallest first, each one playable)

1. **Segments for loose wood (2 days).** The pile is segments, a match lights a twig, heat passes, the fire grows slowly, X targets the nearest group, x3 burn speed. Burn.cs's fire place goes. Playable: light, feed, watch it grow, burn down.
2. **Carry it and weather (1 day).** Pick up a burning stick as a torch; it burns down. Lay it on wood and it lights it. Embers fade by wind. Falling snow smothers unless a wall shelters.
3. **Trunks and logs burn where they touch (1.5 days).** TrunkRig gets segments, a log catches at the touching end, you carry the cold end, the flame spreads along.
4. **Snow buries (1 day).** Shovel-thrown or fallen snow deep over a segment smothers it. The fire melts the snow in reach (the grid melt exists) and is not lifted by it.
5. **Oil poured for real (1.5 days).** The can pours a stream of patches that flow a little downhill and join. A lit patch heats the segments it touches. A trail lit at the far end runs to the fire.
6. **Trees and the forest fire (2 days).** Standing trees are segment rows, a big group's heat catches them downwind first, the awake-list cost, PerfCheck with 300 trees burning.
7. **Shovel push (1.5-2 days).** Push loose pieces and trunks, as in section 5.

Total: about 10.5-11 working days for one coder, plus Coder 4's view work alongside (flames per group, char per segment). Each step ends with the Fire check rewritten for it and a real-keys gate, which is included in the days.

## 7. Cons, and what I would not do

Cons:
- **Emergent is harder to tune.** "A camp fire stays controllable but a big one runs away" now comes from distance, wind and wood laid out, not a rule. It will take play time to make the camp safe by default. Expect the forest to burn the camp a few times while we tune it.
- **Much of today goes.** The Fire check, about 60 fire tests and the gate get rewritten. Today's tuned numbers (oil table, catch table, pole = 3.5 game min) do not carry over.
- **The view grows.** Flame along logs and trunks, char per segment and many small groups are a bigger job for Coder 4 than one fire place.
- **Save and co-op state grows,** from a few fires to every awake segment. The cold ones need no saving.
- **Pits and bases of stones go.** The snow-pit sinking was director-asked earlier. With "snow smothers", a fire on deep snow melts its way down. I would bring back sinking only if he asks.

What I would not do:
- a temperature grid or air simulation (heat between segments is enough);
- a Unity rigidbody per piece (cost, and co-op);
- a flame per segment in the view;
- stepping cold trees;
- a second "forest" rule on top of the heat rule.
