# SYS-CLOTHES-CRAFT-1: which warm clothes he finds, and which he makes

Systems, 24 Dec 2026. Sheet: `SYS-CLOTHES-CRAFT-1_sheet.png`. Sums: `sums.py`, `sums_out.txt`.
**Counted, not played. Tier 1 only. Nothing here changes the first sleeper play.** Heights are metres above the crash.

The director's note: "The progression should still consider crafting too. So not all cloths are given but many some are crafts".

**My answer, one rule: what he finds is half a piece, and the bench makes it whole.**
- The coat already works like that: found it gives +3, and the bench makes it warm clothes, +6.
- **New: the pilot's flight suit is torn.** It is warm, but the wind comes in. The bench mends it with cloth. Only then does it open the high ground.

## Weak points first

1. **It adds a walk home to the approved trip up.** Pilot, home, then the wreck takes 1 to 9.3 minutes longer, 3.1 on a middle seed. On seeds 1 to 3 it is 4.7, 1.8 and 5.2.
2. **It makes the day tight.** He still gets to the wreck before dark on 36 of 40 seeds. On 19, 24, 32 and 38 he does not. If he walks 30% slower, he is too late on all 40, and must go the next morning.
3. **A player can miss that the suit is torn.** If he goes straight on, it should fail him on the way. The game must show the tear on the suit, and say it in words.
4. **I could not count that straight walk well.** I have only the two ends of each way, not the ground between. The Level Designer must count it.
5. **Both made pieces cost only cloth.** That is simple, but the second time is no new kind of work.
6. **Who searches many soldiers can make a suit without the pilot.** I let him, but see the rule in the price table.
7. **It is still only two made pieces in tier 1.** The rest of this page says why not three.

## The pieces

| Piece | Found or made | Warmth | Keeps out wind | Up and back by day |
|---|---|---|---|---|
| Dead man's coat | **Found** | +3 | nothing | **25 m** |
| **Warm clothes** | **Made** | +6 | 2 m/s | **50 m** |
| Torn flight suit | **Found**, on the pilot | +9 | 2 m/s, the tear lets the rest in | 70 m |
| **Mended flight suit** | **Made** | +9 | 4 m/s | **125 m** |

The heights are for a slope of 1 in 4, a calm day, one minute there, no fire. On a windy day they are 15, 40, 55 and 110 m.

**What is already decided:** the coat, that the bench makes it full clothes, +6, and the wind numbers 2 and 4. **What is new:** the tear. The +9 is still only my number.

## What they cost

| At the bench | Price | Where it comes from |
|---|---|---|
| **Warm clothes** | **The coat + 3 cloth** | 4 cloth lie at the crash |
| Warm clothes, no coat | 6 cloth | Frozen soldiers, 1 or 2 each |
| **Mended suit** | **The torn suit + 3 cloth** | The parachute on the dead tree gives 3 cloth. Or two or three soldiers |
| A suit, no torn one | 12 cloth | About 8 soldiers. The bench shows it only after he has seen the pilot |

- **No new material.** Everything is cloth. It weighs 1, so the price is walking and searching, not carrying.
- **The clothes price is the one from SYS-PRICE-1.** The others are guesses to try.
- **The parachute giving cloth is new.** It is an approved find, and until now only its crate held something. It should lie at 25 to 45 m, where made clothes reach.
- **He keeps the warm clothes** when he puts on the suit. They can wait at home.
- **After a death all worn things are lost.** Then 6 and 12 cloth are the way back, because there is only one pilot.
- **He can also mend it on the way.** A bench is 12 sticks and stands anywhere. Who carries 3 cloth and the sticks saves the walk home.

## How it sits on the heights

| Height | What he needs | What lies there |
|---|---|---|
| 0 to 25 m | The coat | Soldiers, cloth |
| 25 to 45 m | **Warm clothes, made** | The pilot in the torn suit, the parachute |
| 50 to 75 m | The torn suit | Nothing he must have |
| **80 to 110 m** | **The mended suit, made** | The small wreck |

- **So each new height needs something he made.** Finding alone gets him to 25 m, or to 70 with the torn suit.
- **On a steep way (1 in 2) the torn suit gets to 80 m and back.** There the wreck must stand at 100 m or more, as SYS-COLD-GATE-1 already says.
- **What a whole suit is worth at 80 m:** he stays warm 8.9 minutes, not 2.1.

**The walk home also helps him.** He starts the second way warm. On seeds 1 to 3 he comes to the wreck at minute 16, 18 and 18.1 of the 20 minutes of light, with 87, 80 and 60 warmth. On all 40 seeds he gets there alive on a calm day, and on 37 on a windy one. This takes an even slope from the crash to the wreck. The real ground differs.

## Why not more pieces

- **A storm cape between the clothes and the suit.** If it keeps out 2.5 m/s, he gets 10 m higher and only 5 m on a windy day. He would not feel it. If it keeps out 3, he gets to 95 m on a steep way, and the suit is no ticket any more.
- **Scarf, gloves and goggles are cut for now** (23 Dec).
- **Later tiers can hold more made pieces,** and found clothes with random strengths. Both wait for the sleeper verdict.

## Not verified

- Nothing is in the game: no coat, no suit, no parachute that gives cloth. Today the bench makes +6 from 3 cloth.
- **Machine scrap still counts as cloth in the play branch,** unless the fix from `survival/raid-fix-1` is merged. Until then killed machines pay for clothes.
- That a player notices the tear, and that the walk home feels like a reward and not a chore.
- Not counted: the way past the parachute, the time to search for cloth, and the bad mornings.

## For the others, only if it is approved

- **Level Designer:** the trip with the walk home, the torn suit straight on, and the parachute at 25 to 45 m.
- **Art:** a tear on the approved suit, and the same suit mended.
- **SYS-FINDS-2:** he comes to the wreck later, so the wood must be counted again.

## One question for the director

**Is the pilot's suit torn, so that he must mend it at the bench before it opens the high ground?**
- **Yes (my pick).** Then the ticket to the high ground is something he made. The price is a walk home of about 3 minutes.
- **No, the suit is whole.** The trip stays as approved. Then the warm clothes are the only made piece in tier 1.
