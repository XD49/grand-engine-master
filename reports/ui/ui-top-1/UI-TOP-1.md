# UI-TOP-1: the Watcher's eye, feels-like and the wind

UI Designer, 24 Dec 2026. For the director, through the Lead. Pictures only. Nothing on the approved screen is changed.

**My pick: eye B (a lid of metal blades) and feels-like 2 (a lying glass in one line with the amber bar), with the cloth strip for the wind.**

| Sheet | What it shows |
|---|---|
| [1](1_eye_three_ways.png) | The eye, three ways, all states |
| [2](2_eye_in_four_lights.png) | The eye in four lights, true size |
| [3](3_lock_on_white_or_orange.png) | Lock-on: white or orange |
| [4](4_feels_like_four_ways.png) | Feels-like, four ways |
| [4b](4b_feels_like_in_four_lights.png) | The same four in four lights, true size |
| [5](5_wind.png) | The wind, and being sheltered |
| [6](6_frost_on_the_glass.png) | Frost at 0, -10 and -30 |
| [7](7_my_pick_in_four_lights.png) | My pick on the whole screen, in four lights |
| [8](8_grid.png) | Grid lines, and the open pack |

Whole screens at true size: [day](screen_1_white_day.png), [dusk](screen_2_dusk.png), [night](screen_3_night.png), [night blizzard](screen_4_night_blizzard.png).

## Cons first

**The eye**
- **It gives the mystery away.** You decided that he first sees only the beam, and the face only by climbing. This eye is on the screen from the first raid.
- **It repeats what he already gets.** The beam, the sound, the dark world and the machines tell most of it. What it adds is how much wanted is left while he hides.
- **It pulls his look to the top** while machines come at him.
- **80 and 100 look nearly the same** at true size. 0, 35, 60 and 100 are easy to tell apart.
- **B is a human eye.** The Watcher's own eye is one small round light. A is closer to it, but A reads as a camera.

**Feels-like**
- **More hardware in the lower left.** With 2, the metal runs almost without a gap from the left edge to the item bar.
- **2 ends at 30 under zero.** In a hard blizzard only the number still moves.
- **The liquid changes colour at zero.** A real thermometer does not. I chose it so the glass and the amber bar speak one language.

**The wind**
- **The cloth is small, and always blows to the right.** It does not tell where the wind comes from.

**The frost**
- **On the amber bar, frost already means lost warmth.** So the new frost stays on its top edge there.

## How to read the eye

- **How far it is open = the wanted level,** 0 to 100.
- **Light in it = the beam is on you.** Wanted rises.
- **No light in it = it has lost you.** Wanted falls.
- **Blind from a flash:** no light and no pupil, only a grey stain.
- **Nothing at all** when it does not know you, and again when you are free.

**One thing differs from the order.** The order says locked on = wide open. But SYS-WATCH-1 sets wanted to 60 when he is found. So the eye opens to 60 and lights up, and is wide open only at 100. Otherwise the opening would mean two things.

**Searching** has no wanted number yet, so the slit there is a fixed small opening.

**White or orange on lock-on:** I would keep white. On this screen orange means warmth.

## Feels-like

| | Good | Bad |
|---|---|---|
| **2 Lying glass** (my pick) | In line with the amber bar. Nothing approved moves. In sight with the pack open | Ends at -30 and +30 |
| **1 Standing thermometer** (the Lead's pick) | Everybody knows it. Shows -40 to +20 | 231 px tall. The state list of the open pack covers it |
| **3 Only the number** | Smallest and fastest | Least like an instrument |
| **4 Storm glass** (my own idea) | Ice needles grow in it as it gets colder. Nothing else looks like it | Slowest to read. As tall as 1 |

- **1 at the left end** is drawn too. There the life and warmth block and the state signs must move 81 px to the right. They are approved, so that needs the director's yes.
- **2 is beside the amber bar, not above it.** Above it is the row of state signs, so there is no room without moving them.
- **Zero** is the long white line in 1, 2 and 4. In 3 it is a small mark under the number.

## The wind

- Hanging = still air. Straight out = storm.
- **Sheltered:** the cloth hangs, and the approved roof sign is on. So no new sign is needed.

## What I measured

| | Lowest contrast | Floor |
|---|---|---|
| The feels-like number, all four ways, all four lights, with frost | 11.7 | 4.5 |
| The rounds number with the new frost at -34 | 6.0 | 4.5 |
| Eye A / B / C: the lit opening against the lid | 3.5 / 3.2 / 3.8, all on a white day | 3 |

The frost never grows over a number or over the middle of a bar.

## What is real and what is mine

- **Art's approved render:** the plates, the wells, the glass and the liquid are cut from it and put together anew. Art has not made these pieces.
- **Drawn by me:** the eyes, the cloth, the ice needles, the bottle of the storm glass and the new frost.
- **The scenes** are old stills. Dusk is the day still made darker, and the night blizzard is the blizzard still made darker.
- **Not drawn:** the world going dark while the gaze is on him, and every movement: the lid, the cloth and the frost growing.
- **The three state signs are the usual examples.** "Heated" and "sheltered" do not fit every temperature shown.
- **Not tested** in the game.

## Checked against the decisions

- No needle and no dial (12-09). Red is not used. The words are plain.
- Feels-like 0 is the balance: under it warmth drains, over it warmth fills (12-13).
- The beam is white (12-23). A mark for wanted was only a fallback (12-23); the director now asks for it himself.
- The places and lines of the approved screen are kept, and everything stands flush to the edge.

## For the director

1. **The eye:** B, A, C, or none? My pick: B.
2. **Feels-like:** 2, 1, 3 or 4? My pick: 2.

Tool: `tools/ui-mockups/ui_top_1.py`
