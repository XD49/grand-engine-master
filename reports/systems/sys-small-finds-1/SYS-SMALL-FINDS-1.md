# SYS-SMALL-FINDS-1: what each find gives

Systems, 24 Dec 2026, version 2, after the Checker's notes. A proposal, tier 1 only. **Counted, not played.** It answers the beat rule of 24 Dec: something in sight 60 to 70% of the time. The Level Designer places the finds (LD-BEAT-3). This page says what they hold. Sheet: `SYS-SMALL-FINDS-1_sheet.png`. Sums: `sums.py`.

![sheet](SYS-SMALL-FINDS-1_sheet.png)

## Weak points first

1. **He learns what each kind holds by the third one.** Without modifiers there is no surprise left. Then only the need brings him, not the curiosity.
2. **The crash already holds ammo for one raid:** 10 magazines, half of them as powder. So the ammo in the finds is for later, and he may not feel that he needs it.
3. **There is far more cloth than he needs.** The finds give 11 and the crash 4, so 15. He needs 6: 3 for the coat, 3 for the torn suit. The other 9 are only for new warm clothes after a death (6).
4. **I do not know how many finds there will be.** If the Level Designer needs 24 man-made finds, the same mix would give about 14 magazines, not 8. So nature must fill the land, not wreckage.
5. **In the crash world most of this does nothing yet.** By my reading a tin, a flare, powder and metal enter the pack and have no use there. Only magazines, matches and wood work. The cloth works by one price at a bench.
6. **I found no reeds and no loose stones in the crash world.** They exist in the camp scene. Without them the pond gives nothing to take.
7. **Powder is not ammo until he is at a bench.** I give powder and no whole magazines, see the first rule. So a find never fills his gun on the spot. And until the crash world has that recipe, the finds there give no ammo at all.

## The table

| Kind | The least it gives, always | Empty? | How many in tier 1 |
|---|---|---|---|
| **Torn aircraft piece** | 2 metal, and a bag tied to it with **1 powder, or 2 matches**, in turns | Never | About 4 |
| **Crate under a chute** | **1 powder, 1 tin,** and 3 cloth from the chute | Never | 2 |
| **Dead soldier, at his camp** | **1 powder, 2 matches,** 1 cloth | Never | 1 |
| **Dead soldier, alone** | 1 cloth, and one of these: **injector** (1 in 8), **ration bar** (1 in 4), else **1 powder or 1 tin**, in turns | Never | About 4 |
| **Mast, with the pilot** | **The flight suit** | Never | 1 |
| **Small wreck** | **Ten pieces of wood and the pistol,** and the rest as in SYS-FINDS-1 and 2 | Never | 1 |
| **Single burnt tree** | **12 sticks** when he cuts it, and kindling | Never | Many, but it is gone when he cuts it |
| **Rock lump** | **It hides him from the Watcher.** 3 loose stones at its foot, if any | 2 of 3 have no stones | Many |
| **Frozen pond** | **6 reeds** at the shore, seen from afar | Every second one has none. Then another find lies on it or beside it | As the land has them |

The pilot and the small wreck are as on the earlier pages. **The camp changes:** SYS-FINDS-1 has a rifle magazine there. The rest of the table is my proposal.

## The six rules

1. **No find holds a whole magazine. It holds powder.** He carries at most 6 spare magazines. He wakes with 1 and the crash holds 5, so he can be full before the first small find. Then a magazine is worth nothing to him. Powder goes in the pack, and 1 powder and 1 metal make a magazine at the bench (SYS-PRICE-1).
2. **What people made is never empty.** A plane, a crate or a dead man always gives one thing that he uses up. Metal alone, or cloth alone, is not enough. The pilot's suit is the one exception, because it opens the high ground.
3. **What nature made may be empty, but he must see it from afar.** Reeds stand above the snow, and stones lie dark on it. So he never walks to a pond for nothing.
4. **What he has taken looks taken.** The bag lies open, or the snow is brushed off. The game already makes a searched thing darker.
5. **The seed deals the finds out, by a rule. Nobody writes a list.** The land is new in each game. So the generator puts all finds of one kind in order, from the crash outward, and they take turns: powder, matches, powder, matches. The first one is picked by the seed. Two neighbours can still hold the same, if one lies on the other side of the crash.
   - **Dead soldiers keep the rule the game has:** 1 in 8 holds an injector and 1 in 4 a ration bar, picked by the seed, and all have cloth. New is only that the others get a powder or a tin. Today they have cloth alone.
   - The table `CrashWatchSettings.finds` stays for the crash itself.
6. **Nothing that he needs to live lies only in a small find.** The seeds are too uneven for that.

**How much is a find worth?** Going 60 m aside and back costs about 1.2 minutes, or 6% of the light. He could chop about 15 sticks in that time. A powder, two matches or a tin beats that, because he cannot chop them. 12 sticks do not beat it near home. Far from home they do.

**All of it together,** with 13 man-made finds: about 8 powder, so 8 magazines. By my earlier count one raid takes 8 to 10. **Ammo lies in at most 7 small finds and the wreck.** If more are placed, the others give matches or a tin.

**For LD-BEAT-3:** a rock or a pond with nothing to see on it does not count as "something in sight". Otherwise the 60 to 70% can be reached with empty rocks. My guess is 1 man-made find to 2 or 3 of nature.

## Not checked

- Guesses: 2 metal, 12 sticks, 6 reeds, 3 stones, every number in the last column, and "1 to 2 or 3".
- That a rock hides him is in the game and tested by its coder, with one red line on low rocks. It does not stop the wind there, by my reading: only walls and the hull are on that list.
- The 3 cloth in the chute come from SYS-CLOTHES-CRAFT-1. That page is not decided.
- That the pack has room for the powder. It weighs 1, and the pack has a weight limit.
- New for Art: a bag on each torn piece, and reeds or stones that show in the fog.

## For the director

1. **May a rock or a pond hold nothing, if he can see that from afar?** My pick: yes. You asked for empty nature too, and then every bag and every crate can keep its promise. The other choice: everything holds a little, also each rock. Then a find means less.
