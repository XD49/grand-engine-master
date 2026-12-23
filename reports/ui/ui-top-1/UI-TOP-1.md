# UI-TOP-1: the Watcher's eye, feels-like and the wind

UI Designer, 24 Dec 2026. For the director, through the Lead. Pictures only. Nothing on the approved screen is changed.

**My pick: eye B (a lid of metal blades), temperature E (the worn dial), and the cloth for the wind.**

| Sheet | What it shows |
|---|---|
| [1](1_eye_three_ways.png) | **Question 1:** the eye, A B C, all states |
| [4](4_temperature_A_to_E.png) | **Question 2:** the temperature, A B C D E |
| [5](5_wind.png) | **Question 3:** the wind, cloth or needle |
| [2](2_eye_in_four_lights.png) | The eye in four lights, true size |
| [3](3_lock_on_white_or_orange.png) | Lock-on: white or orange |
| [4b](4b_temperature_in_four_lights.png) | The five temperatures in four lights, true size |
| [6](6_frost_on_the_glass.png) | Frost at 0, -10 and -30 |
| [7](7_my_pick_in_four_lights.png) | My pick on the whole screen, in four lights |
| [8](8_grid.png) | Grid lines, and the open pack |

Whole screens at true size: [day](screen_1_white_day.png), [dusk](screen_2_dusk.png), [night](screen_3_night.png), [night blizzard](screen_4_night_blizzard.png).

## New in this version

- **The dial is added as E.** My old rule "no needle" is gone: dials are fine, comicky looks are not.
- **The letters.** The old numbers 1, 2, 3, 4 are now A, B, C, D.
- **My pick changed** from the lying glass to the dial.

## Cons first

**The eye**
- **It gives the mystery away.** You decided that he first sees only the beam, and the face only by climbing. This eye is on the screen from the first raid.
- **It repeats what he already gets** from the beam, the sound and the machines. What it adds is how much wanted is left while he hides.
- **It pulls his look to the top** while machines come at him.
- **80 and 100 look nearly the same** at true size.
- **B is a human eye.** The Watcher's own eye is one small round light. A is closer to it, but A reads as a camera.

**The dial**
- **It is the biggest and lightest thing in the corner,** 144 x 150 px.
- **With the pack open, the state list covers its upper half.** The number stays in sight.
- **At true size he reads the direction of the needle, not the marks.** The printed 20 and 40 are hard to read. The number does that job.

**The cloth**
- **It always blows to the right.** It does not tell where the wind comes from.

**The frost**
- **On the amber bar, frost already means lost warmth.** So the new frost stays on its top edge there.

## The temperature

| | Good | Bad |
|---|---|---|
| **E Worn dial** (my pick) | Zero is straight up: left = he loses warmth, right = he gains. From -40 to +40 | The largest and lightest. Half covered by the open pack |
| **A Standing thermometer** (the Lead's pick) | Everybody knows it. From -40 to +20 | 231 px tall. The open pack covers its glass |
| **B Lying glass** | Low, in line with the amber bar. In sight with the pack open | Ends at -30. Looks like a third bar |
| **C Only the number** | Smallest and fastest | Least like an instrument |
| **D Storm glass** (my own idea) | Ice needles grow in it as it gets colder | Slowest to read. As tall as A |

- **Why the dial is not comicky:** no coloured zones, no bold white needle, no clean face. It has old enamel, thin marks, a thin dark needle, dull brass, and the same paint, rust and snow as the frame.
- **A at the left end** is drawn too. There the approved life block and signs must move 81 px to the right, so that needs the director's yes.

## How to read the eye

- **How far it is open = the wanted level,** 0 to 100.
- **Light in it = the beam is on you.** Wanted rises.
- **No light in it = it has lost you.** Wanted falls.
- **Blind from a flash:** no light and no pupil, only a grey stain.
- **Nothing at all** when it does not know you, and again when you are free.

**One thing differs from the first order.** It said locked on = wide open. But SYS-WATCH-1 sets wanted to 60 when he is found. So the eye opens to 60 and lights up, and is wide open only at 100.

**Searching** has no wanted number yet, so the slit there is a fixed small opening.

**White or orange on lock-on:** I would keep white. On this screen orange means warmth.

## The wind

- **A Cloth** (my pick): hanging = still air, straight out = storm. In the game it would move.
- **B Small dial:** the same family as E, but its needle is thin at true size, and two dials side by side look alike.
- **Sheltered:** the cloth hangs, and the approved roof sign is on. So no new sign is needed.

## What I measured

| | Lowest contrast | Floor |
|---|---|---|
| The feels-like number, all five, all four lights, with frost | 7.7 | 4.5 |
| The dial's needle against its face | 3.4 | 3 |
| The rounds number with the new frost at -34 | 6.0 | 4.5 |
| Eye A / B / C: the lit opening against the lid | 3.5 / 3.2 / 3.8 | 3 |

At night the dial's face is dimmed less than the metal, as the approved bars already are.

## What is real and what is mine

- **The dials are modelled and rendered by me,** with Art's own metal tool and Art's own light. They are mock-ups, not Art's work. Art's folder is not changed.
- **Cut from Art's approved render:** the plates, the wells, the glass and the liquid of A to D, and the plate of the eye.
- **Drawn by me:** the eyes, the cloth, the ice needles, the bottle of the storm glass and the new frost.
- **The scenes** are old stills. Dusk and the night blizzard are older stills that I darkened.
- **Not drawn:** the world going dark while the gaze is on him, and every movement.
- **The three state signs are the usual examples.** "Heated" and "sheltered" do not fit every temperature shown.
- **Not tested** in the game.

## Checked against the decisions

- Dials are allowed when they are well made (12-24).
- Red is not used. The words are plain.
- Feels-like 0 is the balance: under it warmth drains, over it warmth fills (12-13).
- The beam is white (12-23).
- The places and lines of the approved screen are kept.

## For the director

1. **The eye:** B, A, C, or none? My pick: B.
2. **The temperature:** E, A, B, C or D? My pick: E.
3. **The wind:** cloth or needle? My pick: cloth.

Tools: `tools/ui-mockups/ui_top_1.py`, `tools/ui-mockups/dial_v01/`
