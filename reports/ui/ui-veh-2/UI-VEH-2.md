# UI-VEH-2: the engine shows its heat and fuel on the vehicle

**A proposal.** It answers the director's note on UI-VEH-1: something like the heater, on the vehicle itself, at the place where he refuels.

![On the vehicle](1_on_the_vehicle.png)

## Cons first
- **Not in the game today:** the firebox, fuel for the engine, and the three small signs. I show no new key.
- **He sees it only while the camera looks at the back.** When he turns the camera, it is gone.
- **A loaded sledge behind hides it.** With two layers of logs the lower slots are gone. With three layers I expect all of them gone. I did not draw that.
- It is a new part. Art has to build it, and the sled gets 16 cm longer.
- Logs and coal glow alike. He does not see which one burns.
- **At riding distance he cannot tell 4 slots from 5.** Full, half and last are easy to tell.
- When the engine is cold, all is black. Then he must walk up and look in at the door to see the fuel.

## My pick: a firebox at the tail
- **Place:** at the back of the sled, under the log rack, over the hitch. The camera rides behind him, so it is nearly always in the picture.
- **Five slots, as on the home heater.** They mean the same there: fuel.

| On the box | What it says |
|---|---|
| Number of glowing slots, from below | How full it is |
| Dull red, thick smoke | It is starting |
| Amber, thin smoke | It runs |
| One dull red slot | The last load |
| Black | Cold. No machine notices it |

- **He refuels there.** He gets off, takes a log from the rack or from his pack, and lays it in by hand, as at every fire today. The "F feed" key of my first version did not exist, so it is gone.
- **The door** stands open while he is there with wood in his hands. That is my proposal.
- The ring on his back stays his own warmth.
- The crawler has the same box, 1.7 times as large, between the tracks.

## How it reads while he rides
- The lit slots are 62 px wide and 25 px high on a 1080p screen.
- Contrast to the plate round them: running 6.2 by day and 7.5 at night. Starting 3.1 and 3.5. Last load 3.9 and 4.6, but it is only 2 px high.
- **So the last load is easy to miss.** It needs a sign on the screen as well.

## What is still on the screen
| Sign | When |
|---|---|
| **A machine has noticed the engine** (approved) | Only then |
| **Engine with a red bar** (approved) | Only when it is nearly broken |
| **The last load** (my addition) | Only when the last load burns. The same place, next to the gun |

- At all other times there is nothing new on the screen. The block of three from UI-VEH-1 goes.
- The count of what he carries goes too. He sees it on the rack.
- If it is nearly broken and on its last load at the same time, the red bar wins.

## The other look: a ring, as on his back
It is closer to the director's words. But then two rings stand one above the other, and he must learn which is which.

## Questions for the director
1. **The place: at the tail, under the rack?** My pick: yes.
2. **Slots or a ring?** My pick: slots, as on the home heater.
3. **A sign on the screen for the last load?** My pick: yes. Without it, a loaded sledge can hide the end of the fuel.

## What is real, and what is mine
- Real: Art's grey hulls and body. The riding camera of the vehicle test: 5.5 m behind, 2 m up, 7 m behind when towing. The view angle is 74 degrees, between its 70 at rest and 80 at top speed.
- Mine: the scene, the snow, the colours and rust on the hulls, the firebox, the smoke, his small pack with the ring, the loaded sledge. The crawler's camera, 8 m behind and 3 m up, is my guess.
- **Not a game picture and not seen moving.** At speed the snow will jump and blur, and the last slot will be harder to see.
- In the pictures of him feeding, the camera stands farther off than it does in play.
- Five loads in the box is my example. Systems has not set the size of the tank.
- The heavy pack on his back does not fit the crawler's seat (Art's note). There I left it off.
- Not drawn: a cold box with the door open.

Whole screens: [day](2_day_1080p.png), [night](2_night_1080p.png), [last load](2_last_load_1080p.png), [feeding](2_feeding_1080p.png). Scripts: `tools/ui-mockups/ui_veh_2_render.py`, then `ui_veh_2.py`.
