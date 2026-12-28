# Path of Exile enemy scaling, player power and co-op: study for the siege shooter

Written 2026-12-19. Companion to `poe-loops-and-builds-study.md` (that one covers chains and builds; nothing from it is repeated here).

## Summary (15 lines)

1. PoE enemies sit on one smooth exponential curve by level. Life grows about 15% a level early and 6.5% a level late. Damage grows slower: 10% early, 5% late.
2. From level 1 to 80, base monster life grows 581 times and base damage 136 times. Enemies get tankier faster than they get deadlier.
3. Player power arrives in steps: a gem level (about +32% spell damage every ~4 levels), a new weapon base, a new support, a resistance fix. Steps on top of a smooth curve give the sawtooth feel.
4. Base weapon damage grows only about 9 times from level 1 to 62. Everything else comes from stacked multipliers. That is why one good weapon is a jump.
5. A naked character dies in about 10 base hits at level 1 and 1.5 at level 80. Gear must close that gap. Defence is a second treadmill, with planned cliffs (resistance penalty -30% twice in PoE1, -10% per act in PoE2).
6. Rarity is a fixed ladder. PoE1: magic 2.48x life, rare 4.9x, unique 7.98x. Damage only 1.3x / 1.5x / 1.7x. Rewards rise much faster than danger.
7. Nothing scales to the player. Area level is fixed. Experience and currency penalties push the player back to the right level instead.
8. Experience has a safe band of 3 to 9 levels. Outside it the multiplier falls fast (level 24 player: 95% at 5 levels under, 20% at 9 under).
9. Co-op adds life only. PoE1 and PoE2: +50% (normal), +60% (magic), +80% (rare), +100% (unique) per extra player. No damage increase.
10. So trash gets easier per head in a party, bosses stay equal per head. Stun and freeze use the solo life value.
11. A high-level player in a low area: the area does not change. PoE1 offers optional down-scaling of the strong player (areas up to level 67) so the weak player keeps full rewards.
12. Endgame difficulty is chosen by the player: 16 map tiers, random danger mods that pay more loot, and in PoE2 each mod removes one revive.
13. GGG's own method (2011 dev diary): every stat has a cost, player budget grows exponentially with level, an average monster gets 16% of the player's budget.
14. For our game: keep 40 hp swarm bodies fixed across party size, scale count and heavy-enemy life instead, make danger a property of the place, and let gun tiers arrive in steps bigger than one enemy tier.
15. Do not copy: 500x number growth, six stacked multiplier layers, experience loss on death, random dodge, hidden penalties.

## 0. How to read this

- **[S n]** = SOURCED. I read it today in source n (list in section 11).
- **[I]** = INFERRED. My own calculation or reading from sourced numbers. The calculation is shown.
- **[I-mem]** = from general knowledge of the game, not checked today.
- **[not found]** = I looked and found no public number.
- PoE1 = Path of Exile 1 (wiki at patch 3.30). PoE2 = Path of Exile 2 (wiki at 1.0.0).
- Wiki pages were read as wikitext through the wikis' public API. Number tables came from the same API's data tables.

---

# Part A. The enemy side

## 1. Monster level and area level

### 1.1 The rule

- Every area has one fixed monster level. All monsters in it use that level. [S1]
- PoE1 campaign runs level 1 to 67. Maps run 68 to 84. [S1]
- PoE2 maps run level 65 (tier 1) to 80 (tier 16), plus up to +2 from modifiers. [S18]
- PoE2 says the area level is "a guide as to what level a character should be". [S18]
- The level sets base life, damage, accuracy, evasion, armour and experience. [S1]
- Each monster type then multiplies the base by its own life and damage factor. [S1]

### 1.2 PoE1 base table (exact wiki data) [S1]

| Level | Life | Damage | Accuracy | Evasion | Armour | Base XP |
|---|---|---|---|---|---|---|
| 1 | 22 | 5.0 | 14 | 67 | 16 | 20 |
| 10 | 78 | 11.6 | 23 | 259 | 115 | 173 |
| 20 | 207 | 24.5 | 37 | 563 | 402 | 748 |
| 30 | 467 | 46.7 | 59 | 994 | 1,120 | 1,812 |
| 40 | 972 | 84.3 | 92 | 1,597 | 2,811 | 3,407 |
| 50 | 1,927 | 146.5 | 140 | 2,426 | 6,656 | 5,561 |
| 60 | 3,698 | 248.4 | 211 | 3,556 | 15,178 | 8,265 |
| 68 | 6,127 | 373.5 | 290 | 4,739 | 28,790 | 10,255 |
| 75 | 9,436 | 529.5 | 381 | 6,029 | 49,865 | 11,804 |
| 80 | 12,787 | 676.8 | 462 | 7,124 | 73,441 | 12,712 |
| 83 | 15,319 | 782.9 | 518 | 7,860 | 92,477 | 13,132 |
| 84 | 16,265 | 821.7 | 538 | 8,120 | 99,834 | 13,250 |

- Caveat on armour: the wiki notes monsters may not use this table and may use (10 + 2 x level) x 1.067^level instead. Unconfirmed. [S8]

### 1.3 How fast the curve is [I, from the table]

| Level span | Life growth per level | Damage growth per level |
|---|---|---|
| 1 to 10 | +15.1% | +9.8% |
| 10 to 20 | +10.3% | +7.8% |
| 20 to 40 | +8.0% | +6.4% |
| 40 to 60 | +6.9% | +5.6% |
| 60 to 80 | +6.4% | +5.1% |

- Life doubles every 5 levels at the start and every 11 levels at the end. [I]
- Level 1 to 80: life x581, damage x136. [I]
- The curve is steep where levels come fast and gentle where levels come slow. So the growth per hour of play is closer to even. [I]
- Damage grows at about 0.77 of the life rate (ln 136 / ln 581). [I]

### 1.4 Monster types: the second multiplier [S1, data table `monsters`]

| PoE1 monster | Life factor | Damage factor | Role |
|---|---|---|---|
| Sand Spitter | 0.7 | 1.2 | weak ranged |
| Cannibal | 1.0 | 1.0 | baseline body |
| Goatman | 1.1 | 1.65 | leaper |
| Devourer | 2.0 | 2.4 | ambusher |
| Hulking Miscreation | 3.75 | 1.5 | big body |
| Stone Golem | 7.25 | 2.7 | heavy |
| Brutus (act 1 boss) | 7.2 | 3.5 | boss, before the unique-rarity bonus |

- So inside one level, a heavy has 4 to 7 times the life of a body and 1.5 to 2.7 times the damage. [I]
- Life spreads far wider than damage. A heavy takes long to kill. It does not one-shot. [I]

### 1.5 Maps add a second curve on top [S1]

| Level (tier) | Extra monster life | Extra monster damage | Extra boss life |
|---|---|---|---|
| 68 (T1) | +5% | 0% | +54% |
| 70 (T3) | +13% | +2% | +58% |
| 75 (T8) | +43% | +7% | +68% |
| 80 (T13) | +77% | +12% | +78% |
| 83 (T16) | +109% | +15% | +84% |
| 84 | +117% | +16% | +86% |

- A level 83 body has 15,319 x 2.09 = about 32,000 life. A level 68 body has about 6,400. [I]
- Across 15 map tiers: life x5, damage x2.4. [I]
- Again life much faster than damage. Late difficulty is mostly "takes longer", plus danger mods. [I]

### 1.6 PoE2

- A full base-stat table by level is not on the PoE2 wiki. [not found]
- One data point: a normal level 65 monster listed with 4,261 life and 138 damage. [S29]
- PoE2 patch notes show how GGG tunes the curve by level band. [S17]

| PoE2 patch | Change | What it shows |
|---|---|---|
| 0.1.0e | Monster crits deal 40% less bonus damage. | Spikes are tuned apart from average damage. |
| 0.2.0 | Armour on all monsters -30%. | One global knob per stat. |
| 0.2.0b | Non-unique life: 25% less between levels 15 and 46, tapering in from level 8 and out to level 64. | The curve is edited by level band. The patch names the "grindy feeling". |
| 0.2.0b | Life bonus of a rare's minions: 400% down to 94%. | Pack helpers are a separate knob. |
| 0.3.0 | Evasion growth lowered. Level 80 monsters have 30% less. | |
| 0.4.0 | Bosses take less damage when they first appear. It tapers off with time and movement. | Anti-burst: a floor on boss fight length. |

### 1.7 The curve versus expected player damage

- GGG has not published target kill times or hits-to-kill. [not found]
- GGG did publish the method, in a 2011 dev diary. [S16]
  - Every stat has an "effectiveness" cost. Fire damage costs 1.42 times physical. A damage mod off-weapon costs 2.08 times the same mod on a weapon.
  - Player effectiveness "grows on an exponential curve with level".
  - Expected loadout at level 3: about 1.6 gems, 2 passives, 3 item mods. At level 35: 9.75 gems, 34 passives, 28 item mods.
  - "An average monster has 16% of the player's effectiveness and scales at the same rates."
  - Tuning is done by changing a cost. Lower the cost of fire and all fire damage drops at once.
  - The very first balance pass (2007): a 30-life skeleton, a 5-10 short sword, about 4 hits to kill.
- So the enemy curve is not drawn by hand. It is a fixed share of the expected player budget. [I]
- 16% means roughly six average monsters equal one player. [I]

## 2. Rarity, modifiers, packs, bosses

### 2.1 The rarity ladder

PoE1, hidden innate modifiers [S3]:

| Rarity | Life | Damage | XP | Item quantity | Flask charges on death | Speed |
|---|---|---|---|---|---|---|
| Normal | x1 | x1 | x1 | x1 | x1 | |
| Magic | 148% more (x2.48) | 30% more | +250% | +600% | +250% | +10% move |
| Rare | 390% more (x4.9) | 50% more | +750% | +1700% | +500% | +25% move |
| Unique | 698% more (x7.98) | 70% more | +450% | +2850% | +1000% | |

- The data also lists a variant line per rarity: "20% (33%) more attack and cast speed, 20% (33%) less damage". When each line applies is not stated. [S3]
- A separate table adds life by level: magic +50% at level 1 rising to +75% at 68; rare +33% rising to +100% at 68. How it combines with the line above is not stated. [S1]
- Magic drops gear 1 level higher. Rare and unique drop 2 levels higher. [S2]

PoE2 [S28, S20]:

| Rarity | Life | XP multiplier |
|---|---|---|
| Normal | x1 | 1.0 |
| Magic | 148% more (x2.48) | 3.5 |
| Rare | 700% more (x8) | 5.0 |
| Unique | 2800% more (x29) | 8.5 |

- PoE2 damage bonuses by rarity are not shown in the public data. [not found]
- PoE2 bosses are 29 times a body before their own type factor. PoE2 leans on bosses much harder than PoE1. [I]

### 2.2 What the ladder teaches [I]

- Life jumps 2.5x, 5x, 8x. Damage only 1.3x, 1.5x, 1.7x.
- Reward jumps faster than both: 3.5x and 8.5x experience, 7x and 18x item quantity.
- So a rare is worth chasing. It is a longer fight, not a death sentence.
- Danger on rares comes from modifiers, not from raw damage.

### 2.3 Modifiers

- PoE1: magic monsters have 1 modifier. Rares have up to 4 (limit set in 0.8.0). [S2]
- PoE2: magic 1, rare 2 to 4. Each extra modifier adds item rarity and quantity. [S25]
- Some PoE2 modifier values [S25]:

| Modifier | Effect |
|---|---|
| Increased Life | 50% increased life |
| Extra Fire / Cold / Lightning / Chaos Damage | gains 40% of damage as extra of that type |
| Hasted | 30% increased attack, cast and move speed |
| Extra Crits | 300% increased crit chance |
| Accurate | 200% increased accuracy |
| Additional Projectiles | 4 more projectiles |
| Extra Energy Shield | 25% of life as added shield |
| Regenerates Life | 2% of life per second |
| Elemental Resistant | +50% to one resistance |
| Damage Taken From Minions First | half the damage goes to its pack |
| Magma Barrier | 90% absorb barrier that explodes |

- In PoE2, modifiers that "greatly increase difficulty" each pay +50% experience. Two of them double the experience. [S20]
- So the price list is explicit: more danger, more pay, per modifier. [I]
- Monster frenzy, power and endurance charges exist too: 4% more damage and 15% speed per frenzy charge, max 3. [S2]

### 2.4 Packs

- Normal monsters come in large packs. Magic packs are smaller. A rare comes alone or leads a pack. [S2]
- Exact base pack sizes per monster type are not in the pages read. [not found]
- Pack size is a reward stat on maps. Harder mods raise it. [S12]

### 2.5 Bosses

- Unique monsters: the rarity bonus above, times their own type factor (Brutus 7.2 life, 3.5 damage). [S1, S3]
- PoE2 experience "power": normal bosses 2.5, act-end bosses 3.0. [S20]
- PoE2 bosses: checkpoint before the arena, death resets the fight, no portal and no gear swap inside. [S17]
- PoE2 bosses telegraph unblockable attacks with a red flash and a sound. [S17]
- PoE2 anti-burst damage reduction at the start of the fight. [S17]
- PoE1 gave many bosses stun immunity windows in 3.11 because stunning had become too reliable. [S2]
- Pattern: bosses are protected from being skipped (burst, stun lock, portal spam), not just given more life. [I]

---

# Part B. The player side

## 3. Player damage and defence

### 3.1 The damage formula

- "Increased" modifiers add together. Two +10% make 120%. [S10]
- "More" modifiers multiply each other. Two 10% more make 121%. [S10]
- Shape: (base + flat added) x (1 + sum of increased) x product of each more x crit. [S10 for the two rules, shape I-mem]
- The wiki's own remark: more is usually better than increased, because increased stacks with falling returns. [S10]

### 3.2 Weapon base damage by level (PoE1 one-hand swords) [S14]

| Base | Level | Damage | Attacks per s | Base DPS [I] |
|---|---|---|---|---|
| Rusted Sword | 1 | 4-9 | 1.55 | 10 |
| Copper Sword | 5 | 6-14 | 1.5 | 15 |
| Sabre | 10 | 5-22 | 1.55 | 21 |
| War Sword | 20 | 16-30 | 1.4 | 32 |
| Battle Sword | 44 | 38-70 | 1.2 | 65 |
| Legion Sword | 62 | 53-98 | 1.2 | 91 |
| Midnight Blade | 68 | 35-99 | 1.3 | 87 |

PoE2 bows for comparison: Crude Bow (level 1) 6-9, Recurve Bow (16) 15-31, Artillery Bow (45) 39-72, Obliterator Bow (78) 62-115. [S14]

- Base weapon DPS grows about 9 times from level 1 to 62. [I]
- Monster life grows about 190 times over the same span (22 to about 4,200). [I]
- So the white weapon covers under 5% of the needed growth. The rest is multipliers. [I]

### 3.3 The multiplier layers

Weapon modifiers, by required level [S14]:

| Tier | Level | % increased physical | Level | Flat added physical |
|---|---|---|---|---|
| 1 | 1 | 40-49% | 2 | 1 to 2-3 |
| 3 | 23 | 65-84% | 21 | 6-9 to 13-15 |
| 5 | 46 | 110-134% | 36 | 11-14 to 21-25 |
| 6 | 60 | 135-154% | 54 | 16-21 to 32-38 |
| 8 (top) | 83 | 170-179% | 77 | 22-29 to 45-52 |

- A Legion Sword with both top tiers: (53-98 plus about 26-49) x 2.75 x 1.2 = about 370 DPS. That is 4.1 times the white base. [I]
- So one weapon drop can be worth 4 times the same base without mods. This is the "new weapon clears everything" moment. [I]

Skill gems [S15]:

| Fireball gem level | Character level needed | Damage | Average |
|---|---|---|---|
| 1 | 1 | 9-14 | 11.5 |
| 5 | 11 | 28-43 | 35.5 |
| 10 | 32 | 157-236 | 196.5 |
| 15 | 52 | 611-917 | 764 |
| 20 | 70 | 1,883-2,825 | 2,354 |

- Level 1 to 20: x205. That is about +32% per gem level. [I]
- A gem level comes about every 4 character levels (requirements 1, 2, 4, 7, 11, 16, 20, 24 ... 70). [S15, poewiki Fireball]
- In 4 levels, monster life grows about 1.07^4 = +31%. [I]
- So a spell gem alone almost exactly tracks monster life. But it does it in jumps. [I]
- Just after a gem level, kills are about 24% faster. Four levels later they are back to normal. [I]
- Supports, passives and crit are the layers that put the player ahead of the curve. Exact values per support are in the first two studies.

An illustration of the stack at level 62 [I, round numbers, not a real build]:

| Layer | Factor |
|---|---|
| White weapon base versus level 1 | x9 |
| Weapon mods | x4 |
| Five supports at about 40% more each | x5.4 |
| Passives, +300% increased | x4 |
| Product | about x780 |

- Needed to keep pace: about x190. So a complete build is about 4 times ahead of the curve. An incomplete one is behind. [I]
- That gap, ahead or behind depending on what dropped, is the "sometimes easy, sometimes a struggle" feeling. [I]

### 3.4 Why it feels like a sawtooth [I]

1. The enemy curve is smooth. Each new area is 1 level, about +7% life.
2. Player power comes in lumps: +32% (gem level), x1.3 to x1.5 (a new support socket), x2 to x4 (a weapon with good mods), a cliff down (resistance penalty).
3. The lumps come at uneven times. Gem levels are on a clock. Weapons are luck or crafting.
4. Between lumps the player slides back toward the curve at about 7% a level.
5. Experience rules (section 4) stop the player from staying far ahead or far behind for long.
6. Result: the average stays near "right". The moment-to-moment swings by a factor of 2 to 4.

### 3.5 Player life

- PoE1 formula: (38 + level x life per level + strength / 2 + flat life) x (1 + increased life). [S11]
- PoE2: +12 life per level. [S18] PoE1 uses 12 too. [I-mem]
- Flat life on gear by item level (PoE1): +10-24 at level 5, +55-69 at 24, +100-114 at 44, +130-144 at 64, +175-189 at 86. [S14]
- PoE2: +10-19 at level 1, +60-69 at 33, +150-174 at 65, +200-214 at 80. [S14]

Naked hits-to-die against one base monster hit, no mitigation [I, life = 38 + 12 x level]:

| Level | Base life | Base monster hit | Hits to die |
|---|---|---|---|
| 1 | 50 | 5.0 | 10 |
| 10 | 158 | 11.6 | 13.6 |
| 20 | 278 | 24.5 | 11.3 |
| 40 | 518 | 84.3 | 6.1 |
| 60 | 758 | 248.4 | 3.1 |
| 68 | 854 | 373.5 | 2.3 |
| 80 | 998 | 676.8 | 1.5 |

- The base character goes from 10 hits to 1.5 hits. Gear life, % life and mitigation must fill the gap. [I]
- Example: 5,000 life and 50% mitigation at level 80 gives about 15 base hits again. [I]
- So defence is its own treadmill. A player who only buys damage hits a wall around level 40 to 60. [I]

### 3.6 Resistances and the planned cliffs

- Resistance caps at 75% by default. Hard cap 90%. [S21, S7]
- PoE1 penalty: -30% to all resistances after Part One (act 5), another -30% after Part Two (act 10). [S7]
- PoE2 penalty: -10% at the start of each act after the first, -60% in total by endgame. [S21]
- Resistance mods by item level (PoE1): +6-11% at level 1, +18-23% at 24, +30-35% at 48, +42-45% at 72. [S14]
- At 75% a hit does 25%. At 15% (after a -60% penalty with no fix) it does 85%. That is 3.4 times more damage taken. [I]
- So the penalty is a scheduled gear check. The player must rebuild gear at a known point. [I]
- PoE2 spreads the same total over six small steps. That is a softer version of the same idea. [I]
- Near the cap each point matters more: 60% to 70% cuts damage taken by 25%, not 10%. [S21]

### 3.7 Armour: built for small hits

- PoE1: reduction = armour / (armour + 5 x damage). Cap 90%. [S8]
- PoE2: reduction = armour / (armour + 10 x damage). Cap 90%. [S22]
- PoE1 rule of thumb: armour of 5 times the hit halves it. 15 times stops 75%. 45 times stops 90%. [S8]
- PoE2 doubles those: 10 times, 30 times, 90 times. [S22]
- Example with 1,000 armour in PoE1: a 50 hit loses 80%. A 1,000 hit loses 17%. [I]
- So armour makes swarms safe and leaves big hits dangerous. [S8 states this directly]
- Armour never reduces damage over time. [S8]

### 3.8 Evasion: chance without bad streaks

- PoE1: chance to hit = 1.25 x accuracy / (accuracy + (evasion / 5)^0.9). Floor 5%. [S9]
- PoE2: chance to hit = 1.25 x accuracy / (accuracy + 0.3 x evasion). Floor 5%. [S23]
- Both use "entropy", not dice. [S9, S23]
  - A counter starts at a random 0 to 99.
  - Each attack adds its hit chance.
  - At 100 or more it is a hit, and 100 is subtracted.
  - The counter resets after 3.33 s without attacks.
  - All attackers share one counter.
- With a 1-in-N chance to be hit, the player is hit exactly once per N attacks. No lucky or unlucky runs. [S9]
- PoE2 player attacks lose accuracy with range: none within 2 m, 90% less beyond 9 m. Monsters have no such penalty. [S23]

### 3.9 Why big hits versus small hits matters [I]

- Armour, evasion, block, life-on-hit, regeneration and flasks all work better against many small hits.
- Maximum life and resistances are the answers to one big hit.
- So the game has two different exams. A swarm tests sustain. A boss slam tests the life pool.
- A character that passes one can fail the other. This gives variety with no extra enemy stats.
- PoE1 even adds a hidden rule to keep big elemental hits scary: converted physical damage gets up to 300% more at level 80+. [S2] It is a patch over a formula problem. Do not copy it.

---

# Part C. The rules that hold the player at the right level

## 4. Experience, loot and pacing

### 4.1 Experience penalty by level difference (PoE1) [S4]

- Safe zone = 3 + floor(player level / 16).

| Player level | Safe zone |
|---|---|
| 1-15 | 3 |
| 16-31 | 4 |
| 32-47 | 5 |
| 48-63 | 6 |
| 64-79 | 7 |
| 80-95 | 8 |

- Effective difference = max(|player level - monster level| - safe zone, 0).
- Multiplier = ((level + 5) / (level + 5 + difference^2.5))^1.5, floor 1%.
- It applies in both directions: too low and too high.
- Example, level 24 player: 95% at level 19 monsters, 52.5% at 17, 20% at 15.
- From level 95: an extra 1 / (1 + 0.1 x (level - 94)) and a further divisor of 1.065 to 1.4.
- Monster levels above 70 count as lower for this formula. Level 83 counts as 77.5. So maps always pay less and less experience.
- A level 99 player in tier 15 maps earns 4% of the raw experience.

### 4.2 PoE2 version [S20]

- Experience = level base x power x rarity x modifiers x effectiveness x player bonuses x level adjustment.
- Level difference penalty = ((level + 5) / (level + 5 + difference^2.5))^1.3, floor 1%.
- Player above the monster: the difference is the plain level gap. No safe band.
- Player below the monster: an "on-level range" of +3 (levels 1-15) up to +7 (64+) is free.
- So PoE2 is kind to players fighting upward and strict to players farming downward.
- The 1% floor is reached at about 25 levels under the player.
- High-level penalty: 0.985 per level above 65, x0.925 per level above 90, x0.53 per level above 95. Level 80: 0.80. Level 95: 0.43. Level 99: 0.023.
- Base kill experience as a share of a level: 3.2% at level 1, 0.49% at level 10, 0.16% at level 50, about 0.1% in endgame.
- So a level takes about 30 kills at level 1, 200 at level 10, 600 at level 50, 1,000 in endgame. [I]

### 4.3 Death

- PoE1: lose 0% of a level in acts 1-5, 5% in acts 6-10, 10% in maps. Never lose a level. [S4]
- PoE2: lose 10% in endgame areas only. An omen cuts it to 2.5% once per map. [S20]
- Pinnacle boss arenas in both games: no experience gain or loss. [S4, S20]
- So the penalty is zero while learning and real only in content the player chose. [I]

### 4.4 Drops

- Item level of a drop = monster level. Magic +1. Rare and unique +2. [S1, S2] PoE2: rare +1, unique +2. [S18]
- Item level decides which bases and which modifier tiers can appear. [S18]
- So an old area cannot drop current gear. No rule is needed to stop farming it. [I]
- PoE1 drop penalty: currency and divination cards drop 2.5% less per level, once the area is more than 2 levels under the character. [S6]
- The character counts as level 68 at most for this. So endgame players have no drop penalty in any map. [S6]
- Example: level 30 character in a level 20 area sees 20% less currency. [S6]
- No penalty for fighting above the character's level. [S6]
- A PoE2 drop penalty number was not found. [not found]

### 4.5 Catch-up

- PoE2 vendors sell items at the character's level, up to a cap per vendor. [S18]
- PoE2: every unique monster drops a rare item. In the campaign only on the first kill. [S17]
- PoE1 vendors, vendor recipes and the crafting bench give a floor when drops are bad. [I-mem]
- Currency items are the crafting material. So every kill moves the player toward the next upgrade even with no good drop. [I-mem]
- The effect: luck sets how far ahead the player gets. The floor sets how far behind he can fall. [I]

### 4.6 Flasks as pacing

- Flask charges come from kills, wells and checkpoints. [S13]
- Charges per kill depend on rarity: magic +250%, rare +500%, unique +1000%. [S3]
- PoE2: levelling up refills flasks. [S18]
- Party: nearby members also get charges from a kill. [S5]
- So healing is paid by killing. A pack refills the player. A boss does not. [I]
- This makes boss fights a budget of healing. It makes packs a place to recover. [I]
- GGG's 1.0.0 notes admit the failure case: players "running out of Life and Mana Flask charges during boss fights" with no option but to die. They raised flask power. [S13]

---

# Part D. Co-op

## 5. Party scaling

### 5.1 Monster life [S5 for PoE1, S19 for PoE2: the same table]

| Extra life with N players | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|
| Normal | +50% | +100% | +150% | +200% | +250% |
| Magic | +60% | +120% | +180% | +240% | +300% |
| Rare | +80% | +160% | +240% | +320% | +400% |
| Unique | +100% | +200% | +300% | +400% | +500% |

- Formula: life x (1 + k x (players - 1)), with k = 0.5, 0.6, 0.8, 1.0 by rarity. [I, from the table]
- Life per player [I]:

| | 1 player | 2 | 4 | 6 |
|---|---|---|---|---|
| Normal | 1.00 | 0.75 | 0.63 | 0.58 |
| Rare | 1.00 | 0.90 | 0.85 | 0.83 |
| Unique | 1.00 | 1.00 | 1.00 | 1.00 |

- Trash gets easier per head as the party grows. Bosses stay exactly as hard per head. [I]
- This fits how a party plays. Players overlap and waste damage on trash. They all hit the boss. [I]
- Stun and ailment length use the solo life. Monsters are not harder to stun or freeze in a party. [S5, S19]
- PoE1: the bonus seems to count nearby players, not players in the instance. Marked as a guess on the wiki. [S5]
- PoE2 adds: slows have 10% less effect per extra player, up to 50% at six. [S19]
- PoE2 0.2.0 made a rare's minions "scale far more appropriately in party-play". [S17]

### 5.2 Monster damage

- Neither wiki lists any damage increase for party size. Only life. [S5, S19]
- I found no GGG statement saying "damage never scales". The absence from both tables is the evidence. [I]

### 5.3 Loot

PoE1 since 3.26 [S5]:

| Bonus with N players | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|
| Currency, gold (valuable classes) | +100% | +200% | +300% | +400% | +500% |
| Plain equipment | +27% | +51% | +73% | +93% | +112% |
| Unique items, as quantity / rarity equivalent | 27% / 17% | 51% / 31% | 73% / 44% | 93% / 55% | 112% / 65% |

- Currency per head stays constant. Equipment per head falls. [I]
- GGG's reason: "you see less non-unique equipment, and more things you actually want". [S5]
- Drops count players within about 13 m (one screen), not players in the instance. [S5]
- They use the lower of the count at the start and at the end of the fight. Dead players do not count. [S5]
- Map drops are not raised by party size. [S5]
- The item-rarity stat of the player who lands the kill is the one used. Hence the "magic find culler" role. [S5, S19]
- PoE2: the wiki table shows +11% items per extra player, while its text says about 100% more currency per member. The page is flagged as lacking sources. Treat PoE2 loot numbers as uncertain. [S19]
- PoE2 0.2.1: the party bonus to uniques was "significantly higher than we intended" and was cut, to remove the "significant advantage that party play had over solo play for wealth". [S19]

### 5.4 Loot allocation [S5, S19]

- Three modes, set by the leader: free for all, short allocation (reserved for a few seconds), permanent allocation.
- Allocation ends if the owner leaves the area.
- PoE2: gold is never shared. Each member gets the same amount. Waystones go to the map owner.

### 5.5 Experience in a party (PoE1) [S4]

- A kill grants party size x solo experience, then splits it by share = (level + 10)^2.71.
- Each player's result is capped at the solo amount.
- Formula: multiplier = min(1, party size x own share / sum of shares).
- Equal levels: everyone gets 100%. No loss for grouping. [I]
- The wiki's example, level 10 with level 30: the low player gets 26.4%, the high player 100%.
- More examples [I, from the wiki share table]:

| Pair | Low player's experience |
|---|---|
| 28 with 30 | 93% |
| 25 with 30 | 82% |
| 20 with 30 | 63% |
| 10 with 30 | 26% |
| 60 with 80 | 67% |

- The low player also pays the normal area penalty if the area is too high or too low. Both stack. [S4]
- Since 0.9.13e experience is not divided by head count. It is given to all nearby members. [S5]
- PoE2 party experience rules: the wiki section is empty. [not found]

### 5.6 High level joins low level, and the reverse

| Case | What PoE does | Source |
|---|---|---|
| Area strength | Never changes. Area level is fixed. | [S1] |
| Strong player enters a weak area | He kills everything. He earns near 1% experience and less currency (PoE1: 2.5% per level under). | [S4, S6] |
| Weak player next to a strong one | His experience is cut by the share formula. Before 3.4 his currency was cut too. | [S4, S5] |
| Fix offered (PoE1 3.4.0) | Optional "Level Downscaling". Strong members are scaled down to the lowest member. The weak player gets full experience and currency. The scaled player gets no experience penalty. Only in areas up to level 67. | [S5] |
| Weak player enters a strong area | No protection. Monsters are full strength. PoE2 pays full experience up to 3-7 levels above him, then less. | [S20] |
| Dead in a party (PoE2) | A member revives by channelling 2.5 s, plus 1.5 s per earlier death there. In a boss fight only the map owner can respawn the whole party. | [S19] |
| PoE2 down-scaling | Players report the same option exists in PoE2. I could not confirm it in the wiki or patch notes. | [not confirmed] |

- GGG's own words for 3.4.0: down-scaling makes "the area more challenging" and lets low players "get an appropriate amount of experience and currency". [S5]
- So PoE's order of tools is: 1 do not scale the world, 2 penalise rewards, 3 only then offer to scale the strong player down, as a choice. [I]

### 5.7 PoE1 versus PoE2 in co-op

| Topic | PoE1 | PoE2 |
|---|---|---|
| Party size | 6 | 6, plus couch co-op for 2 [S19] |
| Monster life per extra player | 50 / 60 / 80 / 100% | same table |
| Monster damage | no change | no change |
| Loot | +100% currency, +27% gear per player | uncertain, see 5.3 |
| Gold | n/a | each player gets the full amount |
| Revive | none, respawn at checkpoint or town [I-mem] | channelled revive, slower each time |
| Boss wipe | portals are the lives [I-mem] | map owner respawns all, costs each a revive |
| Down-scaling | optional since 3.4, areas up to 67 | not confirmed |
| Stacking party buffs | aura stacking is a known party strategy | 0.5.0 stopped "allies in your presence" mods from stacking across members [S19] |

## 6. Difficulty the player sets himself

### 6.1 Map tiers

- PoE1: 16 tiers, area level 68 to 83. Magic and rare monsters can drop +1 tier, bosses +2. [S12]
- So the player climbs only as fast as he can kill. [I]
- PoE2: waystone tier 1 to 16, area level 65 to 80. Three waystones of one tier combine into the next. [S24, S18]

### 6.2 Map modifiers

- A map is an item. It can be rolled with up to 3 prefixes and 3 suffixes, like gear. [S12, S24]
- Modifiers make monsters more dangerous and raise item rarity, pack size and special drops. [S12]
- PoE2 0.5.0 sorted them: prefixes change what monsters do to the player, suffixes the other things. [S24]
- An unidentified PoE1 map gives +30% item quantity. The player accepts unknown dangers for pay. [S12]
- PoE2: revives in a map = 6 minus the number of modifiers, down to 0 at six. [S24]
- That last rule is a clean risk dial. More reward, fewer mistakes allowed. [I]

### 6.3 Boss difficulty and pinnacle fights

- PoE2 had a 0 to 4 difficulty picker for pinnacle bosses, with a rising entry cost (50, 100, 150 splinters). [S26]
- Higher difficulty raised area level, life and damage, added skills and cut respawns. [S26]
- Difficulty 0 had unlimited respawns since 0.2.0f. [S26]
- The picker was removed in 0.5.0. [S26]

### 6.4 League mechanics as opt-in spikes

- Side encounters (breach, ritual, delirium, expedition and others) sit inside areas. The player chooses to start them. [I-mem]
- Each is a short spike in monster count or danger with its own reward. [I-mem]
- PoE2 example of the reward price: ritual-revived monsters give 40-60% less experience. A re-attempted map gives 50% less. [S20]
- So the spike is fenced: it pays in its own currency, and the general reward is cut so it cannot be farmed. [I]

---

# Part E. Other games and principles

## 7. How other games handle co-op and the level gap

| Game | Method | Numbers | Pro | Con |
|---|---|---|---|---|
| Path of Exile 1 and 2 | Fixed area level. Party adds life only. Reward penalties. Optional down-scale of the strong player (PoE1). | +50% to +100% life per extra player. [S5] | The world stays real. Power always shows. | A strong friend makes the weak player's game trivial unless down-scaling is on. |
| Diablo 3 | Life per extra player. Co-op damage scaling was removed in a 2012 hotfix. Player picks a difficulty tier. | Sources give +70% or +75% per extra player in 2012 and a planned cut to +50%. They differ by patch. [S33, search summary] | Simple. | Life-only scaling makes fights longer, not different. |
| Diablo 4 | After the 2024 expansion: player picks one of eight difficulty tiers. Monster level follows the tier. | Normal to Penitent, then Torment 1-4. [S36] | Everyone can always play together. | The world has no fixed danger. Power gain is less visible. Launch-era per-player level scaling: [I-mem]. |
| Borderlands 3 | Two modes. "Cooperation": enemy level and loot are set per player. "Coopetition": host's level, shared loot. | A level 25 enemy shows as level 15 for a level 10 guest. [S34] | Any two friends can play at once, each at fair difficulty with own loot. | Two players see different numbers for one enemy. Heavy to build. |
| Helldivers 2 | No enemy levels. Host picks a mission difficulty. Enemy spawns scale with player count. | Dev intent: one player gets 1/4 of the patrols of four. [S31] Difficulty 1 to 10. [I-mem] | No level gap at all. Rank only unlocks tools. | Needs a mission structure. A new player on a high difficulty is carried. |
| Deep Rock Galactic | Hazard level x player count table. Small enemies keep their toughness. Count and big-enemy toughness scale. | Hazard 3, players 1/2/3/4: enemy count 0.50 / 0.50 / 0.80 / 1.10. Big-enemy toughness 0.50 to 1.20. Small-enemy toughness 1.10 for all. Damage 1.20 to 1.50. [S30] | Weapons feel the same solo and in a group. The swarm gets bigger, not spongier. | A table per hazard to tune. |
| Valheim | Fixed world, danger by biome. Nearby players add enemy health and a little damage. | +30% health and +4% damage per extra player within range, cap 5 players. [S32, community source] | Very simple. Fits a persistent world. | Strong player in a weak biome is unchecked. Scaling flickers as players come and go. |

- The closest match to our game is Valheim's structure with Deep Rock Galactic's scaling table and PoE's reward rules. [I]

## 8. The design principles behind the feel

Each line is my reading [I] unless marked.

1. **The enemy curve is smooth and exponential.** One table, one number per level. [S1]
2. **The enemy is a fixed share of the expected player.** 16% in GGG's first system. [S16]
3. **Player power comes in steps.** Gem levels, sockets, weapons, the fix after a resistance cliff.
4. **Steps on a smooth curve make a sawtooth.** The average is "right". The moment swings by 2 to 4 times.
5. **Life grows faster than damage.** x581 against x136. Later enemies take longer. They do not kill faster at the same rate.
6. **Rarity raises life a lot, damage a little, reward the most.** 4.9x life, 1.5x damage, 8.5x experience for a rare.
7. **Danger comes from modifiers, not from raw numbers.** Speed, extra projectiles, auras, ground effects.
8. **Defence is measured in hits, in two exams.** Many small hits and one big hit need different answers.
9. **Chance defences are made even.** The entropy counter removes streaks. [S9]
10. **The world does not scale to the player.** Rewards do. Penalties in both directions keep him in a band of 3 to 9 levels.
11. **Loot level equals area level.** Old areas become useless by themselves.
12. **Healing is earned by killing.** Packs refill, bosses drain.
13. **Punishment starts at zero and rises only in chosen content.** 0%, 5%, 10% experience loss.
14. **Co-op adds life, by rarity, never damage.** Per-head work falls on trash and holds on bosses.
15. **Control effects ignore the party life bonus.** A build that freezes still freezes.
16. **The player chooses the top difficulty.** Tiers, risk modifiers with pay, fewer revives.
17. **Bosses are protected from being skipped.** Anti-burst, stun immunity windows, no portals.
18. **Tuning knobs are global and by band.** "25% less life from level 15 to 46" is one edit.

- Time-to-kill bands and hits-to-die targets from GGG: no public numbers. [not found]

---

# Part F. For our game

Everything in this part is my recommendation, not a finding. All numbers are example starting values to test.

Our case: third-person survival shooter. Siege of machine enemies. Swarm bodies about 40 hp, a few heavy chargers. Guns built from parts and mods. Co-op planned. One long persistent world. Danger rises with height and distance from home.

## 9. Transferable rules

### Rule 1. One danger tier per place, one multiplier per tier

- The danger tier belongs to the place (height band, distance ring). Never to the player.
- One table drives all enemies. Each enemy type has its own life and damage factor on top.
- Grow life faster than damage, like PoE (damage at about 0.6 to 0.8 of the life rate).
- Use far fewer tiers and far less growth than PoE. A shooter cannot read 500x.

| Tier | Where | Life factor | Damage factor | Swarm body hp (x1) | Charger hp (x6) | Swarm hit | Charger hit |
|---|---|---|---|---|---|---|---|
| 0 | home bowl | 1.0 | 1.0 | 40 | 240 | 8 | 35 |
| 1 | first climb | 1.5 | 1.2 | 60 | 360 | 10 | 42 |
| 2 | | 2.25 | 1.45 | 90 | 540 | 12 | 50 |
| 3 | | 3.4 | 1.75 | 135 | 810 | 14 | 60 |
| 4 | | 5.0 | 2.1 | 200 | 1,200 | 17 | 73 |
| 5 | | 7.6 | 2.5 | 300 | 1,800 | 20 | 87 |
| 6 | the giants | 11.4 | 3.0 | 450 | 2,700 | 24 | 105 |

- Life x1.5 per tier. Damage x1.2 per tier. Total range 11x and 3x.
- The charger at 6x life and about 4.4x damage copies PoE's heavy types (4-7x life, 1.5-2.7x damage), with more damage because we have few of them.

### Rule 2. Balance to hits, not percentages

Targets for a player with on-tier gear:

| Enemy | Hits (or time) to kill | Hits to die, player at 100 hp plus on-tier armour |
|---|---|---|
| Swarm body | 1 to 3 shots, 0.3 to 0.8 s | 8 to 12 |
| Charger | 5 to 8 s of fire, or 2 to 3 weak-point hits | 2 to 3 |
| Elite (rule 6) | 2 to 4 s | 5 to 8 |
| Champion | 10 to 20 s | 3 to 5 |

- One tier behind: swarm 2 to 4 shots, charger 8 to 12 s. A struggle, still possible.
- One tier ahead: swarm always 1 shot, charger 3 to 5 s. The "clears everything" state.
- Two tiers behind should feel like a wall. Two ahead should feel like a walk.
- Write these bands down as the spec. Tune numbers to hit them. PoE never published its bands. We should.

### Rule 3. Player power in steps bigger than one tier

- PoE: +32% per gem step against +7% per enemy level. One step covers about four enemy levels.
- Ours: a new gun frame = about +70% damage (1.3 enemy tiers). A new armour set = about -30% damage taken.
- Space frames about 1.5 tiers apart in the world. The player is ahead after the find and behind before the next.
- Keep small smooth gains (part quality, +5 to +10%) weak. They must not flatten the sawtooth.
- Every big step should be a thing the player finds, builds or carries home. It is the reward for going up.

### Rule 4. Three damage buckets, with caps

- Bucket A, base: the gun frame. Tiered. This is the only bucket that grows without limit.
- Bucket B, "increased": all parts add into one sum. Cap about +150%.
- Bucket C, "more": mods multiply. At most 3 slots, each 1.15 to 1.3.
- Ceiling at one frame tier: 2.5 x about 2.0 = 5x the bare frame.
- Enemy life over all tiers is 11x. So mods alone can carry a player about 3 to 4 tiers, never 6. He must go up for frames.
- PoE has six or more multiplying layers. That is where its million-fold numbers and its balance pain come from.

### Rule 5. Armour that eats swarm hits and lets heavy hits through

- Use PoE's shape: reduction = armour / (armour + 5 x hit).
- With armour 100: a swarm hit of 10 loses 67%. A charger hit of 60 loses 25%.
- One stat now creates the two exams: sustain against the swarm, health pool against the charger.
- Scale armour by tier so the percentages hold: about x1.2 per tier, the same as enemy damage.
- If any chance-based defence is added (deflect, dodge plate), use the entropy counter, not dice.

### Rule 6. A fixed rarity ladder with reward steeper than danger

| Rank | Life | Damage | Mods | Drop value | Heal charges on kill |
|---|---|---|---|---|---|
| Body | x1 | x1 | 0 | x1 | 1 |
| Elite | x2.5 | x1.3 | 1 | x4 | 3 |
| Champion | x5 | x1.5 | 2 to 3 | x10 | 6 |
| Boss or giant | x10 or more, hand-set | x1.7 | hand-made moves | fixed drop | full refill |

- These are PoE1's numbers almost unchanged (2.48 / 4.9 / 7.98 life, 1.3 / 1.5 / 1.7 damage).
- Give mods a visible body part or glow. Our rule is no player-facing jargon and no gauges.
- Each mod adds drop value. The player learns "that one is worse, and worth more".

### Rule 7. Keep the player in his band with rewards, not with scaling

- Part and material tier = the place's tier. A tier 1 place cannot drop tier 3 parts.
- This alone handles most over-levelled farming. PoE needs no other rule for gear.
- Safe band: the player's gear tier, plus or minus 1.
- Below the band: salvage from enemies drops 25% less per tier. Floor 10%.
- Above the band: full reward. Going up is the objective. Never tax it.
- Catch-up floor: a home bench that can always build an on-tier basic frame from common salvage. Luck sets the ceiling. The bench sets the floor.

### Rule 8. Co-op scaling: more bodies, tougher heavies, same damage

| Players | Swarm body hp | Swarm count | Charger hp | Champion and boss hp | Enemy damage |
|---|---|---|---|---|---|
| 1 | 40 | x1.0 | x1.0 | x1.0 | x1.0 |
| 2 | 40 | x1.6 | x1.75 | x2.0 | x1.0 |
| 3 | 40 | x2.2 | x2.5 | x3.0 | x1.0 |
| 4 | 40 | x2.8 | x3.25 | x4.0 | x1.0 |

- Formulas: count = 1 + 0.6 x (n - 1). Charger hp = 1 + 0.75 x (n - 1). Boss hp = 1 + 1.0 x (n - 1).
- Swarm body hp never changes with party size. Hits-to-kill breakpoints are the feel of the gun. PoE breaks them in a party. Deep Rock Galactic keeps them. Follow Deep Rock here.
- Count grows slower than head count (0.6), like PoE's 0.5 on trash. Players overlap.
- Bosses scale 1.0 per head, like PoE uniques. Everyone shoots the boss.
- No damage scaling. PoE has none. Diablo 3 removed it in its first year.
- Stagger, knock-down and other control thresholds use the solo hp, like PoE.
- Count players within range of the fight (PoE uses about one screen), not players in the world. This matters in a persistent world where one player is home and one is on the mountain.
- Take the lower of the count at the start and at the end, like PoE drops. Then joining late or leaving early cannot be gamed.
- Siege size at home: scale by players present at home, and by the base's own threat, not by the strongest player's gear.

### Rule 9. Strong player in a weak player's area

In order, like PoE:

1. **Do not scale the area.** Tier 1 stays tier 1. The strong friend is strong. That is the fantasy, and the world stays honest.
2. **Rewards are per player.** Each player's salvage is his own. The strong player's is cut by rule 7. The weak player's is not cut.
3. **The weak player is not taxed for having help.** PoE1 cuts the weak player's experience (26% for a 10 with a 30). We have no reason to copy that. Our risk is boredom, not levelling speed.
4. **Offer an optional "lend-down".** The strong player may take a tier-matched loadout from the weak player's bench for the visit. This is PoE's Level Downscaling, made physical. It is a choice, never forced.
5. **Weak player in a strong area: no protection.** Full danger. He can be carried. Parts above his means need materials he cannot yet get, so the carry gives him a look, not a skip. Add a revive that slows each time (PoE2: 2.5 s plus 1.5 s per earlier death).

### Rule 10. Let the player turn the dial

- The mountain is the main dial. Higher = harder = better parts. This is PoE's map tier, already in the design.
- Add opt-in risk at a site: wake a second nest, cut the lights, start the siege early. Each raises drop value by a stated step.
- PoE2's cleanest rule: each risk taken removes one revive (6 minus the number of mods). Use the same for expeditions.
- Fence the spikes: a spike pays its own special material. It does not multiply common salvage.

### Rule 11. Healing is earned by killing

- Heal charges come from kills: 1 per body, 3 per elite, 6 per champion (PoE1: +250% / +500% / +1000%).
- Nearby party members also gain them (PoE).
- A swarm then refills the player who fights well. A charger or a giant drains him.
- Check the failure PoE hit: no charges left in a long boss fight. Give bosses adds, or weak points that drop a charge.

### Rule 12. Build the knobs first

- One table for tier factors. One factor pair per enemy type. One row per rank. One row per party size.
- Then "bodies in tiers 2 to 4 have 25% less life" is a one-line change, as in PoE2 0.2.0b.
- Add a boss anti-burst rule early: bosses take reduced damage for the first seconds, or have phase gates. A gun-mod game will produce burst builds.
- Log real hits-to-kill and hits-to-die per tier from the bots. Compare them to the bands in rule 2. Bots check bugs only, so this is a number report, not a balance verdict.

## 10. What not to copy, and why

| PoE thing | Why not for us |
|---|---|
| 500x life growth and million-size numbers | A shooter is read in hits. 40 hp must stay a meaningful number. Keep the whole range near 10x. |
| Six or more multiplying layers | It forces "one-shot or be one-shot" at the top end and makes every new mod a balance risk. Three buckets are enough. |
| Experience loss on death | We have no experience bar. Death already costs the walk and the carried load. |
| Experience tax on the weak player in a party | It punishes playing with a friend. PoE itself added down-scaling to soften it. |
| Party life on swarm bodies | It changes shots-to-kill. The gun feels worse with friends. Scale count instead. |
| Resistance penalty as a silent cliff | PoE1's -30% is a known newcomer trap. If we gate by defence, the place should show it (cold, heat, visible enemy type). |
| Random dodge without the entropy rule | Streaks feel unfair in third person, where the player can see the hit land. |
| Hidden correction multipliers (the 300% conversion rule) | It is a patch for a formula. Fix the formula. |
| Rewards far steeper for groups | PoE2 had to cut it in 0.2.1. In a shared world it pushes solo players out. Keep per-head reward flat. |
| Screen-clearing speed as the goal | PoE's top builds kill off-screen. Our siege needs the enemy to arrive. Hold the 1 to 3 shot band. |
| Opaque risk modifiers | PoE map mods need a wiki. Ours must be readable in the world, with no casino words. |
| Scaling the world to the player (not PoE, but Diablo 4 and Borderlands 3) | It removes the meaning of height and distance. Our danger is the place. |

## 11. Sources

All read on 2026-12-19. Wiki pages were read as wikitext and data tables through each wiki's public API (`/w/api.php`).

| # | Source | Link |
|---|---|---|
| S1 | PoE1 wiki, Monster level (base stats, rarity life scaling and map multiplier tables; `monsters` data table) | https://www.poewiki.net/wiki/Monster_level |
| S2 | PoE1 wiki, Monster | https://www.poewiki.net/wiki/Monster |
| S3 | PoE1 wiki, Monster modifiers (innate magic, rare, unique modifiers) | https://www.poewiki.net/wiki/Monster_modifiers |
| S4 | PoE1 wiki, Experience | https://www.poewiki.net/wiki/Experience |
| S5 | PoE1 wiki, Party | https://www.poewiki.net/wiki/Party |
| S6 | PoE1 wiki, Drop rate / Item quantity | https://www.poewiki.net/wiki/Drop_rate |
| S7 | PoE1 wiki, Resistance | https://www.poewiki.net/wiki/Resistance |
| S8 | PoE1 wiki, Armour | https://www.poewiki.net/wiki/Armour |
| S9 | PoE1 wiki, Evasion | https://www.poewiki.net/wiki/Evasion |
| S10 | PoE1 wiki, Damage | https://www.poewiki.net/wiki/Damage |
| S11 | PoE1 wiki, Life | https://www.poewiki.net/wiki/Life |
| S12 | PoE1 wiki, Map | https://www.poewiki.net/wiki/Map |
| S13 | PoE1 wiki, Flask | https://www.poewiki.net/wiki/Flask |
| S14 | PoE1 and PoE2 wiki data tables `items`, `weapons`, `mods` (sword and bow bases, modifier tiers) | https://www.poewiki.net/w/api.php and https://www.poe2wiki.net/w/api.php |
| S15 | poedb, Fireball (gem level table); PoE1 wiki, Fireball (level requirements) | https://poedb.tw/us/Fireball and https://www.poewiki.net/wiki/Fireball |
| S16 | GGG, "Dev Diary: Balancing Path of Exile", official forum (read through an automatic summary) | https://www.pathofexile.com/forum/view-thread/55099 |
| S17 | PoE2 wiki, Monster | https://www.poe2wiki.net/wiki/Monster |
| S18 | PoE2 wiki, Level (monster level, item level, character level) | https://www.poe2wiki.net/wiki/Level |
| S19 | PoE2 wiki, Party | https://www.poe2wiki.net/wiki/Party |
| S20 | PoE2 wiki, Experience | https://www.poe2wiki.net/wiki/Experience |
| S21 | PoE2 wiki, Resistance | https://www.poe2wiki.net/wiki/Resistance |
| S22 | PoE2 wiki, Armour | https://www.poe2wiki.net/wiki/Armour |
| S23 | PoE2 wiki, Evasion and Accuracy | https://www.poe2wiki.net/wiki/Evasion and https://www.poe2wiki.net/wiki/Accuracy |
| S24 | PoE2 wiki, Waystone | https://www.poe2wiki.net/wiki/Waystone |
| S25 | PoE2 wiki, Monster modifiers | https://www.poe2wiki.net/wiki/Monster_modifiers |
| S26 | PoE2 wiki, Difficulty (historical) | https://www.poe2wiki.net/wiki/Difficulty |
| S27 | PoE2 wiki, Cruel difficulty (historical; background only) | https://www.poe2wiki.net/wiki/Cruel_difficulty |
| S28 | PoE2 wiki data table `mods` (MonsterMagic2, MonsterRare2, MonsterUnique2) | https://www.poe2wiki.net/w/api.php |
| S29 | poe2db, area monster table with a level 65 normal monster | https://poe2db.tw/us/The_Ziggurat_Refuge |
| S30 | Deep Rock Galactic wiki, Hazard Level | https://deeprockgalactic.wiki.gg/wiki/Hazard_Level |
| S31 | PC Gamer, Helldivers 2 patrol scaling (headline and search summary only) | https://www.pcgamer.com/games/third-person-shooter/helldivers-2-devs-explain-why-solo-missions-have-more-patrols-now-the-intention-is-that-one-player-has-14th-of-the-patrols-they-had-16th |
| S32 | gamever.io, Valheim enemy scaling (community source, search summary) | https://gamever.io/knowledge-base/stars-and-the-hidden-group-penalty-how-valheim-scales-enemies |
| S33 | PC Gamer, Diablo 3 hotfix removes co-op monster damage boost (search summary) | https://pcgamer.com/diablo-3-hotfix-removes-monster-damage-boost-in-co-op-inferno-teams-breathe-sigh-of-relief |
| S34 | Windows Central, Borderlands 3 co-op level scaling (search summary) | https://www.windowscentral.com/how-does-co-op-level-scaling-work-borderlands-3 |
| S35 | Shacknews, Borderlands 3 loot instancing (search summary) | https://shacknews.com/article/111531/how-loot-instancing-works-in-borderlands-3 |
| S36 | game8, Diablo 4 difficulty tiers (search summary) | https://game8.co/games/Diablo-4/archives/402960 |

## 12. What could not be verified

- **GGG's target kill times and hits-to-die.** No public number found. The bands in rule 2 are mine.
- **PoE2 base monster stats by level.** Not on the PoE2 wiki. One level 65 data point only.
- **PoE2 damage bonus by rarity.** Hidden in the public data.
- **PoE2 party experience rules and PoE2 level down-scaling.** The wiki section is empty. Players report a down-scaling option. Not confirmed.
- **PoE2 party loot numbers.** The wiki page contradicts itself and is flagged.
- **PoE2 drop penalty for low areas.** Not found.
- **How PoE1's two rarity-life sources combine** (148% / 390% more, and the by-level +50-75% / +33-100% table), and when the "more speed, less damage" variant lines apply.
- **PoE1 monster armour.** The wiki flags that the table may not be what the game uses.
- **Base pack sizes** per monster type.
- **PoE1 life per level (12)** and the general damage formula shape: from memory. The "increased adds, more multiplies" rules are sourced.
- **PoE1 vendor, recipe and bench catch-up, PoE1 party respawn rules, league mechanics as opt-in:** from memory.
- **The GDC talk "Designing Path of Exile to Be Played Forever".** Only the session description was readable. Nothing from it is used.
- **The dev diary (S16)** was read through an automatic summary. The 16% figure and the effectiveness examples come from that summary.
- **Diablo 3 life per extra player.** Sources give 70%, 75% and 50% for different patches. The removal of co-op damage scaling is consistent across them.
- **Diablo 4 per-player level scaling at launch, Helldivers 2 difficulty count:** from memory.
- **Valheim numbers** are from one community site, not the game's code or the developer.
- **Helldivers 2:** only the headline statement was readable. Later patches partly reverted the change.
