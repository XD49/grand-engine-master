# Design: the casino factory (v8 direction)

Date: 2026-11-30. Agreed in chat. This doc is the plan; each slice is built on its own branch, and `main`, v7.4.1 and v7.5 stay untouched.

**Pitch:** a casino factory around a gambling engine. Roll for ore, roll your weapons, and defend the winnings from the horde.

**Everything rolls:** the engine burn, every drill, every crafted part. Skill decides how big the rolls are; luck decides which way they land; the odds are always shown honestly.

## Pillars (unchanged, plus one rule)
- **Hand first, automation later:** your hands first (mining, scooping a jackpot, a gun), then drills, turrets and vehicles.
- **Master of the engine:** the burn stays the heart. A good ship makes the floor luckier and fires the engine strike, your biggest weapon.
- **Honest odds (new rule):** every roll shows its real odds where you can read them. No fake near-misses, no hidden pity tricks. A wonky result is funny, never useless.
- **Not Factorio:** no pollution clouds, no biter nests. Enemies come for your winnings.

## How the pieces connect
```
Drills (slots) --ore--> Engine burn --bars, power surge, STRIKE-->
    ^  jackpots ring and shine                          |
    |                                                   v
    +-- Attention rises -- the horde comes for the loot -- you, turrets, vehicles fight
Crafting rolls: ore + blueprints -> parts -> guns, turrets, vehicles
```

## Slices (each one playable on its own)

### Slice 1: drills as slot machines
- **Spins:** every ore a drill puts out is a spin. A symbol pops over the drill with a klink, and each drill has its own pitch. With many drills, the floor sounds like a casino.

| Result | Odds (start) | What you see and hear |
|---|---|---|
| 1 ore | the rest | small klink, ore symbol |
| Double (2 ore) | 1 in 12 | brighter klink, "x2" |
| Charge | 1 in 150 (as now) | purple chime |
| **Jackpot** | 1 in 250 | a light column, a coin-shower sound, a camera kick, and a pile of 10–25 ore spilled beside the drill |

- **Hot floor:** a ship makes the floor hot for 60 s. Jackpot odds rise with the multiplier and the fire tier, so a great burn makes every drill luckier. The HUD shows the current odds.
- **Hand first:** the jackpot pile is too big for the drill's buffer, so you run over and scoop it by hand (hold E). Inserters can't take from it.
- **Honest:** clicking a drill shows its odds and its last results.

### Slice 2: gun, horde, engine strike
- **Gun:** a starter gun, fired with the mouse, twin-stick style in our current camera. Third person comes later, if fighting needs it.
- **Gleaners:** scavengers from the dark edge that come for the loot. They go for jackpot piles, then chests and belts, grab ore and run back.
- **What brings them:** an **Attention** meter. Jackpots and big ships raise it, and it decays slowly. Raids come on a timer, and their size follows Attention. They come whatever you do, because everyone hits jackpots.
- **Killing one is a spin:** it drops what it stole plus a rolled bonus, sometimes a jackpot.
- **Engine strike:** every ship fires a strike on the field. It stuns and kills Gleaners inside a reach that grows with the multiplier and the fire tier, so the burn is the smart bomb. A meltdown's blast hits your own side too.
- **Overwhelming:** raids arrive as a pack from one edge, with a warning 20 s ahead and the side marked.

### Slice 3: roll-crafting (guns first)
- A gun is built from 3 parts: barrel, body and magazine. You craft a part with a **roll** that costs a blueprint charge plus ore.
- Each roll gives a part with a size or kind and a quality, for example a short or long barrel, or a drum magazine. Every part is good at something.
- **You keep every part** in a parts box and mix and match.
- **Pity:** a good-quality part is guaranteed every 8 rolls, and the counter is shown.
- **Rare finds:** blueprints are rare: jackpots, Gleaner drops, stage rewards.

### Slice 4: turrets from rolled parts (tower defense)
- **Overdrive turret:** fed coal or bars by inserter, like Factorio's ammo. Each volley is a spin: hit, double or jackpot volley.
- **Risk dial:** Safe, Hot or Redline. Hotter hits harder, but past a hidden limit the turret can melt down and wreck what's nearby (the engine's blast rule).

### Slice 5: vehicles from rolled parts
- Wheels, chassis and a weapon mount, all rolled. Wonky builds should be funny and still usable.
- Needs vehicle physics. It's the most work, so it comes last.

## Slagborn (from earlier tonight)
- **Where it is:** built and tested on branch `night/v8-slagborn`.
- **Bot result:** the bot scooped 63 of 64 puddles, and only 3 slagborn ever woke. As you said, it's mostly a chore and careful play avoids it.
- **Status:** parked. It may come back as a small meltdown leftover. It's not in the casino branch.

## Open questions (sent to you as they come up)
- **Camera:** twin-stick first, then third person only if fighting needs it. I chose twin-stick for now.
- **Odds numbers:** first guesses, to tune by bot and by your hands.
