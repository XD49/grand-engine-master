# Plan: slice 3 (was 2), gun + Gleaner horde + engine strike

Status: **waiting for your approval**. Nothing in this slice is built yet.
Part of: `reports/Design - casino factory.md`. Builds on slice 1 (drill slots), on branch `night/v8-casino`.

## The goal (the feeling)
Your winnings are worth stealing. Jackpots shine and ring, and that brings scavengers out of the dark. You grab the gun and defend the pile. Then the engine ships and its strike wipes the field, a smart bomb you earned by burning well.

## Pillars check
- **Hand first:** you fight with your own gun first. Turrets come in slice 4 and vehicles in slice 5.
- **Master of the engine:** the engine strike is your biggest weapon, and a better burn means a bigger strike.
- **Honest odds:** drops and raid sizes are shown, and the raid warning tells you the side and the size.
- **Not Factorio:** no pollution, no nests to clear. They come for your winnings, not your smoke.

## Design

### 1. The gun (starter)
- **Aim and fire:** aim with the mouse, hold left-click to fire. It's twin-stick in the current camera, and you can walk while shooting.
- **Building still works:** left-click on a building or with a build piece in hand still builds or opens windows. The gun fires only on open ground with nothing in hand.
- **Starter stats:** 4 shots/s, 1 damage, 14 m range, no ammo. Ammo and rolled parts come in slice 3.
- **Feel:** tracer, muzzle flash, a hit flash on the target, a small kick.

### 2. Gleaners (the enemy)
- **Who they are:** small, fast scavengers from the dark edge of the map, with a lantern glow so you see them coming. They steal; they don't break things.
- **Targets, in order:**
  1. Jackpot piles
  2. Chests
  3. Drill buffers
- **The theft:** a Gleaner grabs up to 6 ore, then runs back to the edge. If it gets out, the ore is gone.
- **Near you:** a Gleaner that gets close snatches 1 ore from your carry and runs.
- **Health:** 3 hits. A loaded one is slower, so you can chase it down.
- **Killing one is a spin (casino):** it drops everything it stole, plus a roll:

| Drop roll | Odds (to start) |
|---|---|
| nothing extra | the rest |
| +2 ore | 1 in 4 |
| a mini jackpot (6 ore pile) | 1 in 40 |

### 3. Attention (what brings them)
- **The meter:** an Attention meter from 0 to 100 on the HUD.
- **What raises it:**
  - a jackpot: +12
  - a GRAND jackpot: +35
  - a ship: +3 per multiplier step above x1
- **Decay:** it drops by 1 every 10 s.
- **Raids:** they come on a timer, every 3 minutes from about minute 6, so they come even if you play safe. The size follows Attention: 2 Gleaners at 0, up to about 12 at 100.
- **Warning:** 20 s ahead, a banner and an edge marker show the side and the size: "RAID in 20s: 7 Gleaners from the north".
- **Why this way:** no tactic stops raids, but a bigger casino draws a bigger raid. That ties the risk to the reward without punishing safe play.

### 4. Engine strike ("master of the engine")
- **When it fires:** every ship fires a shockwave ring out from the engine.
- **Reach:** 12 m at x1, plus 6 m per multiplier step and per fire tier, capped at about 45 m.
- **Effect:** it kills Gleaners inside the reach, and they drop their loot.
- **Meltdown:** the blast also hits your own drills nearby, as now. No change there.
- **The choice:** timing a ship when a raid lands is the skill moment. Hold the burn for the bigger strike, or ship now to save the pile?

### 5. HUD
- **Attention bar:** next to the floor strip, with the time to the next raid.
- **Raid marker:** an arrow at the screen edge while a raid is on.

## How I'll test it
- **The bot:** it shoots Gleaners near it and chases thieves. I'll run 3 bot runs of 40 minutes and count:
  - raids, Gleaners killed, ore stolen versus ore recovered
  - how many raids the strike stopped
  - stage pace against slice 1
- **The targets:**
  - The bot loses some ore but never more than ~15% of what it mines.
  - About a third of raids are ended by a well-timed strike.
  - Stage pace no more than ~15% slower than slice 1.
- **Screenshots:** a raid warning, a firefight, the strike ring, a Gleaner drop.

## Not in this slice
- No rolled gun parts or ammo (slice 3).
- No turrets (slice 4) and no vehicles (slice 5).
- No third-person camera. We'll judge after you play it.

## Risks and what I'd do
- **Too much of a chore** (like the Slagborn): if raids feel like a tax, make them rarer but bigger, with better drops.
- **Gun versus build clicks:** if they clash, move the gun to right-click or add a hold key. You'll need to try it.
- **Too easy with the strike:** if strikes end every raid, cut the reach.

## Decisions for you
1. **Approve:** approve this slice, or change the numbers or the feel.
2. **Gun button:** left-click on open ground (my pick), or right-click?
