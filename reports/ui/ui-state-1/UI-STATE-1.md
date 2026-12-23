# UI-STATE-1: a small sign for fed, warmed and sheltered

Pictures only. Nothing is built. Checked against locks: nothing there covers this.

## Short answer

- **His idea works, and it is better than my line on the hood.** The hood line goes.
- **My pick is C: one square with one picture in it.** A pot over a fire under a roof.
- **Each part lights when it is true.** Roof = sheltered. Fire = warmed. Pot = fed.
- **The meal sinks inside the pot.** Orange is hot, pale is cold. No number, no ring, no words.
- **It sits in the bottom left corner, on the life bar.**
- **It shows on a change, and whenever the life bar is up.** Warm and unhurt, the screen is empty.

**Cons of my pick**
- He has to learn the picture once.
- It holds four states: these three, and wet later. A fifth does not fit.
- The corner is far from his eyes. Each change needs a small sound, or he misses it.
- The parts are small: the whole sign is 100 px at 1080p, the pot 54 px.
- On a phone-size picture the pot and roof still read. The small side flames do not.
- A pot says "food", but he may have eaten a tin.
- Warm and unhurt, he cannot check the meal. So opening the item bar must show the sign too.

**Why I still pick it:** Valheim's look is a row of icons with names and countdowns. This is one picture that changes. It also shows what is missing: a dark roof means "find one".

## Which states get a mark

[Page 1](1_which_states_get_a_mark.png). The rule: a mark is only for what he cannot see or hear.

| State | Mark? | Why |
|---|---|---|
| Fed, hot or cold | yes | Nothing else shows it. One mark, two colours |
| Sheltered | yes | He sees a roof, but not whether it counts |
| Warmed by a fire | yes | He sees the fire, but not how far it reaches. The weakest of the three |
| Wet, later | yes | It stays after he leaves the water |
| Wind or blizzard, later | no | Snow and sound already say it |
| Injector waiting | no | The dim tube on his arm says it |

## The five looks

| Look | Main con | Main pro |
|---|---|---|
| [A: painted plates](2_look_A_plates.png), the paint wears off | It is words, and he wants fewer | Nothing to learn |
| [B: squares that sink](3_look_B_squares.png) | The closest to Valheim | The closest to what he said |
| [**C: one sign, my pick**](4_look_C_one_sign.png) | Learn it once, four states at most | Never moves, never grows |
| [D: on the life bar](5_look_D_on_the_life_bar.png) | The meal line looks like stamina | The smallest, and the easiest to judge |
| [E: marks beside him](6_look_E_beside_him.png), 3 s only | In the way in a fight | He is likely to see it |

**Second choice:** B, if he wants a row he can add to. It must stay without names and numbers.

## Where it sits

[Page 7](7_where_it_sits.png)
- **Corner, on the life bar (my pick).** Life, frost and state in one place. Con: far from his eyes.
- **Beside the item bar.** Con: the item bar hides after 2 s, and the sign can read as one more item.
- **Beside him.** Con: it covers the ground on his left. Pro: closest to his eyes.

It has a dark backing, so it reads on dark night, by a fire, on white snow and in fog.

## Always there, or only on a change

[Page 8](8_always_or_on_change.png)
- **Always there:** he loses the quiet screen. At home by a fire it never goes, so he stops seeing it.
- **On a change (my pick):** he loses the free look at the meal while he is warm and unhurt.

It shows:
- 3 s when a part turns on or off
- the last 10 s of a meal
- as long as the life bar is up
- when he opens the item bar

If he stands at the edge of a fire or a roof, a part could blink on and off. It needs about 1 s of delay before it changes.

## With the lights on his body

[Page 9](9_with_the_body_lights.png)
- **The sign takes the meal (my pick).** Heater ring and ammo stay on his body. The injectors stay dark until needed.
- **Both, hood line and sign.** Con: the same thing twice, and one more light on him. Pro: he sees the meal without looking away.
- This drops the hood line from UI-BODY-1. The hood slot and its climbing problem go with it.
- Orange still means heat only. The sign follows the same rule.

[Page 10](10_my_pick_in_play.png) shows my pick in play, from the first night to the heater, and the end of a meal.

## What it needs if the answer is yes

- **Art:** nothing on the body. The sign is a small flat picture, and I can deliver it.
- **Coder:** the sign with three on or off parts and one level, plus the show and hide rules above.
- **Systems:** one clear yes or no for "sheltered" and "warmed", the same ones the cold rule uses.
- **Sound:** one soft sound for a part turning on, one for off, and the meal's end from UI-FED-1.
- **Animation:** the shudder when the meal ends, as before.

## What is real and what is drawn

- **Real:** the places and his body are game stills. The life bar and item bar are my simple copies of the ones in the game.
- **Put together by me:** his body was cut out and placed in the scenes. The heater pack is Art's model, drawn by me, with a stand-in head.
- **Drawn by me:** every sign, plate and mark.
- **No still of him inside a shelter.** The "under a roof" picture shows him outside.
- **Look A uses the Allerta Stencil font.** The game's font is not picked yet.
- **Not tested:** anything in motion. I have not shown the sign to someone new, so "learn it once" is my guess.

## Questions for the director

1. **Which look: A, B, C, D or E?** My answer: C.
2. **Always there, or only on a change?** My answer: on a change, and with the life bar.
3. **Drop the meal line on the hood?** My answer: yes.

Script: `tools/ui-mockups/ui_state_1.py`
