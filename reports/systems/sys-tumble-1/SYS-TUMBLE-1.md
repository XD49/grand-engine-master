# SYS-TUMBLE-1: a drop hurts by height, a tumble hurts by speed

Version 2, 27 December 2026, Systems. Version 1 with its four ways is kept in [v1](v1/SYS-TUMBLE-1.md). Rules on paper. No code follows before he has played the combined world.

![The rule by speed](SYS-TUMBLE-1_sheet.png)

## What the director decided, 27 December

- He picked "Softer on gentle slopes: 6 m takes 25 to 35".
- **Hurt comes from two things:** a fall from a high place, and the tumble down the slope.
- **The tumble's hurt goes by his speed,** because a mountain has many slopes.
- A gentle slope should hurt only a little, and rise gently.
- A fall from high ground onto a slope can kill him.

**Decided is that sentence and the 25 to 35. Every other number here is my stand-in,** except the fall's "10 health at 2 m", which is his from before.

## Weak points first

1. **The game cannot do this yet.** In the code he gains speed the same way on every slope, up to 8 m/s. He has that after 4 m. So by speed every tumble longer than that would cost the same 23, steep or gentle. **The slope must set his speed first.**
2. **That changes how the tumble looks.** On a gentle slope he starts slower than today, and on a steep one he ends faster. The clips were tuned at today's speed. So the tumble needs a new look before he plays it.
3. **A tumble alone cannot kill him from full health on slopes up to 60 degrees.** The most it takes there is 70. What kills is the drop, or both together, or going in hurt.
4. **He cannot read his speed.** No number shows it. He must learn it from the sound, the shake and the snow. That is not designed.
5. **On a long slope of one steepness, more height costs nothing more.** Once he is at the top speed for that slope, 30 m hurts as much as 15 m.
6. **At known hang places the game holds him on a slope.** There he would lose health through no fault of his.
7. Nothing was run. All numbers are sums from [sums.py](sums.py).

## The rule

**1. A drop pays by its height.** This is the fall rule the game has. Nothing under 1.5 m, 10 at 2 m, 10 more for each further metre. 11 m kills. It is paid when he lands.

**2. A tumble pays by its highest speed.** It is paid once, when he stops. The price is the same as a straight drop that ends with that speed. So there is one scale to learn, not two.

| Highest speed | under 5.4 m/s | 6 | 7 | 8 | 10 | 12 | 12.5 | 14.7 |
|---|---|---|---|---|---|---|---|---|
| Health | 0 | 7 | 15 | 23 | 41 | 63 | 70 | 100, dead |

**3. The slope sets his speed.** Steeper ground makes him faster sooner, and lets him go faster.

| Slope | He gains, each second | The most he reaches | The most it can cost |
|---|---|---|---|
| 42 degrees | 2.9 m/s | 8 m/s | 23 |
| 50 degrees | 4.4 m/s | 10 m/s | 41 |
| 60 degrees | 6.0 m/s | 12.5 m/s | 70 |
| 75 degrees | 8.2 m/s | 16.2 m/s | dead |

- **When the slope gets gentler he slows down** to what that slope allows, by 8 m/s each second. When it gets steeper he speeds up again. The highest speed on the way counts.
- **Both are paid, and nothing twice.** A drop pays by height. The speed down the slope does not grow in the air. So today's subtraction is no longer needed.
- After a drop onto a slope the tumble starts from zero speed.
- **Loose snow over 0.3 m halves both,** as it does for a fall now. For the tumble the snow where he stops counts.
- **A tumble that ends in deep water costs nothing.** A free fall into deep water does not hurt today either.
- Ground he can walk on, under 42 degrees, starts no tumble. There he brakes as today.

## What it costs

Health lost, hard snow:

| Height lost | A straight drop | Tumble at 42 degrees | at 50 | at 60 |
|---|---|---|---|---|
| 2 m | 10 | 0 | 0 | 0 |
| 4 m | 30 | 6 | 13 | 18 |
| **6 m** | 50 | 17 | **25** | **33** |
| 8 m | 70 | 23 | 36 | 47 |
| 11 m | dead | 23 | 41 | 68 |
| 15 m and more | dead | 23 | 41 | 70 |

**The 25 to 35 he picked is met at 50 and 60 degrees.** I set the drag of the slope so that it does.

| Both together | Drop | Tumble | Sum |
|---|---|---|---|
| Falls 4 m, then 6 m down 45 degrees | 30 | 20 | 50 |
| Falls 6 m, then 8 m down 50 degrees | 50 | 36 | 86 |
| Falls 6 m, then 8 m down 60 degrees | 50 | 47 | 97 |
| Falls 8 m, then 11 m down 60 degrees | 70 | 68 | dead |

**A mountain with many slopes:** 6 m at 60 degrees, then 10 m at 45, then 5 m at 55. His highest speed is 11.2 m/s, at the bottom of the last part. That costs 55 for 21 m of height. The gentle middle slowed him down to 8.8.

## When he tumbles

As in the code today: no stamina left on a slope, a push off the slope, and a fall that ends on a slope. The same rule for all three.

- **The push is his own key.** The card told him that it counts too, and he did not object. So it costs.
- The code tumbles him on faces up to 75 degrees. The rule of 23 December says 42 to 60, and a free fall above that. With this rule it matters less: a face of 75 degrees already hurts nearly as much as a drop.

## At the known hang places

Seed 1, bare hands, from Coder 6's draft.

| Place | How he goes down | Costs today | By this rule |
|---|---|---|---|
| (20.2, -229.0) | Out of stamina, tumble of about 6 m. **A guess, not read** | 0 | 33 to 36; 17 or 18 in loose snow |
| (20.2, -229.0) | Left Ctrl, a drop of 6.2 to 6.4 m | 54, or 26 in loose snow | the same |
| (134.8, -78.2) | Tumble of 0.7 m | 0 | 0 |
| (19.9, -214.0) | Left Ctrl, a drop of 11.5 to 11.9 m | dead | the same |
| (20.1, -163.9) | Left Ctrl, a drop of 10.2 to 10.5 m | 92 to 95 | the same |

- The tumble at the first place is counted at 61 degrees, the face where he hangs. The slope below it is not known.
- **The cost is switched on only after that place is checked.** This was on the card he answered.

## For whoever builds it, later

1. Let the slope set the speed. In `FreeClimberDown.cs` it is `DownAccel` and `DownTopMs`, both fixed at 8 today.
2. Keep the highest `downV` of the tumble. Pay by it in `TumbleStep` (`FreeClimberSlope.cs`), in place of the height and of `tumblePaid`.
3. Let the world listen to `Tumbled`. Today `FallHurt.cs` hears only free falls.
4. No charge in deep water.
5. Test on slopes of 42, 50 and 60 degrees, on a changing one, and with a drop in the middle.

## Questions for the director

None. How it feels is his to judge when he plays it.

## Not verified

- Nothing was run in Unity. The speeds are sums on even slopes, without bumps or rocks.
- How often he tumbles in normal play is not known.
- Whether the clips still look right at 5 or at 12 m/s has not been tried.
