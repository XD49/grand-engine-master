# UI-FED-1: how to show "fed", and the injectors

Pictures only. Nothing is built. Checked against locks: nothing here goes against them.

## Short answer

**My pick is b: a wick on his left shoulder blade that burns down.** Orange with an ember when hot, pale when cold. When it ends it goes dark, he shudders, and there is one clear sound (the ending from c).
**Injectors:** two tubes on his right upper arm, each with a pale line.

**Cons of my pick**
- It is a fourth set of lights on his body. That is close to the limit.
- It is orange like the ammo lines. Place and the ember are all that keep them apart.
- It is small: 43 px tall, 5 px wide at 1080p.
- It is still a timer, only without numbers or an icon.
- A line does not say "food". He has to learn it once, by seeing it light when he eats.

**Why I still pick it:** it is the only one of the six that shows all four things: fed, hot or cold, how much is left, and the end.

## The pages

| Page | Fed or not | Hot or cold | How much left | The end | Main con |
|---|---|---|---|---|---|
| [a: stamina line](a_stamina_line.png) | only when the line is up | yes | poor | yes | Red (tired) hides the food colour |
| [b: wick, my pick](b_wick.png) | yes | yes | yes | yes | One more orange line |
| [c: breath](c_breath.png) | poor in the dark | poor | no | yes, by sound and body | Fast breath already means tired |
| [d: the tin](d_tin.png) | yes | poor at night | poor | the best: it falls | Only fits tins, and shares the hip with magazines |
| [e: frost edge](e_frost_edge.png) | hot only | cold cannot show | yes | no | Frost already means cold |
| [f: the coat thaws, my idea](f_coat_thaws.png) | hot only | cold cannot show | yes | no | A fire would melt it too |

- [g: injectors](g_injectors.png): how many are left, and one being used.
- [h: my pick in play](h_my_pick_in_play.png): from the meal to the end, and everything on him at once.

**Second choice:** d, if you want a story more than a clear read. The falling tin is the best ending of the six.

## Injectors

- **Con:** the arm moves, so the count is hard to read while he runs.
- **Con:** cold food is also pale. Only the place tells them apart.
- Two tubes, from the newest food numbers (carry 2). A third would fit.
- He presses one to his neck. Its line runs out in 2.5 s while the life bar fills by half.
- The other tube stays dim until he may use it, 15 s later.
- None left: he slaps the empty band and it clicks.

## What it needs if you say yes

- **Art:** a dark slot on the left shoulder blade, and an arm band with two tubes.
- **Coder:** the wick length follows the meal's time. The last 10 s flicker.
- **Animation:** the shudder, and the injector to the neck. Neither exists.
- **Sound:** wick lights, wick dies, injector, empty band.
- The slot must stay clear of a future pack. If the pack covers the shoulder, the wick moves onto the pack.

## What is real and what is drawn

- **Real:** the scenes, his body and the aiming pose are game stills. The climbing pose is a game still too, with its own camera.
- **Put together by me:** his body was cut out and placed in the four scenes. The climbing still was recoloured for the four lights, and it is enlarged, so it looks blocky.
- **Drawn by me:** every line, the tin, the breath, the frost, the injectors, and the magazines on his hip.
- **Not drawn:** the shudder and the hand on the injector.
- **Not tested:** anything in motion. Whether he notices the wick in a fight can only be seen in the game.
- The warmth line on his back is switched off in the game today, so it is not in the pictures. If it returns, it would be a second orange line next to the wick, and one of them must move.

## Not covered

The food numbers also ask to show "healing now, or waiting after a hurt". That was not in this job. I would not add a light for it.

## Questions for the director

1. **Which way: a, b, c, d, e or f?** My answer: b, with the ending from c.
2. **Injectors on the right arm?** My answer: yes.

Script: `tools/ui-mockups/ui_fed_1.py`
