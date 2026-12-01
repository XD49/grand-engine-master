# Mechanist: relic accuracy note

Grand Mechanist, 2026-12-01. Checked against `reports/Relic engine - rigging guide.md` and `GrandEngine/Assets/_Game/Scripts/RelicRig.cs`. Verdicts: **Right** (true to real engines), **Fantasy, keep** (not real, but worth it), **Fix or decide** (worth a look).

## Right
- **Straight 4 with vertical pistons.** The most common engine layout there is; upright cylinders above one crank is textbook.
- **Crank pins at 0°, 180°, 180°, 0°** (a flat-plane crank): pistons 1 and 4 rise together, 2 and 3 fall. Correct.
- **Firing order 1-3-4-2.** The standard inline-4 order. The code also gets the subtle part right: `FirePhase = {0, 540, 180, 360}` fires each cylinder **once every two turns** (720°), one firing every 180°. Cylinders 1 and 4 reach the top together, but only one of them is on its power stroke. Good.
- **Slider-crank maths, rod 1.6 m vs throw 0.5 m** (ratio 3.2): inside the real range (3 to 3.5). Stroke = 1 m.
- **Size and speed.** A 1 m stroke is huge but real: the largest marine diesels have 2.5 to 3.5 m strokes and run at about 80 to 100 rpm. So a relic that turns slowly and heavily is believable; one that screams at 6,000 rpm is not (see below).
- **Layout of the arm:** pulleys and belts at the front (toward the pit), flywheel and bellhousing at the back, gearbox and lever box beside it. That's where they are on a real engine.
- **Over-revving raises the risk of failure.** True: valve float, thrown rods, seizure. Meltdown can borrow those images (see the Lexicon's fault words).
- **Stalls.** Real: an engine dies when the load is more than it can pull at low revs.

## Fantasy, keep
- **Hand-cranking an engine this size.** No human can crank a 1 m stroke engine; real giants start on compressed air. Keep it: it's the core pillar. Lore covers it (the relic is balanced, the Rite of Turning). **Bonus:** real big engines have a **barring gear**, a hand-turned gear on the flywheel ring, exactly at the outer end where our player stands. Calling the crank a "barring bar" makes our placement correct.
- **Air start as a starter tier.** Not a fiction problem, a gift: hand crank → air start (a hiss and a bang) → electric → factory restart. Suggest it for the starter techs.
- **Gear shifts as the push.** A gearbox only matters when it drives a load, and shifting doesn't add danger on its own. Keep it: it's the rev-and-shift skill. To keep it feeling real: on each upshift the revs **drop** by the ratio and climb again (the sawtooth on a tachometer). Lugging a high gear at low revs and over-revving a low gear are both real ways to hurt an engine.
- **Fast revs on screen.** A real engine this big turns slowly. Keep the visual speed for fun, but the **sound** can lean heavy and slow (see below).
- **All 16 stacks firing at once on ship.** Impossible in a real engine; a perfect finale. Keep.
- **Power to the centre through the front pulleys.** Real main power leaves through the flywheel; front pulleys drive accessories. Keep: lore can call the centre drive a "power take-off" the Ancients built.
- **Idle sides stall.** Real engines idle forever. Keep as a rule; lore: the relic only runs while tended.

## Fix or decide
1. **Which stacks carry the fire?** Tall stacks on top of the head read as **intake** trumpets (velocity stacks), and fire out of an intake means a backfire. For honest exhaust flames, the four stacks should come off the **exhaust side** of the head (like a tractor's or a ship's upright exhaust). Ask the director which side of the head they are on in the model. Either is fine if we say so: "backfire stacks" is a fantasy choice we can keep on purpose.
2. **Flame timing.** In a real engine the exhaust flame shows when the exhaust valve opens, about 40 to 60° before the bottom of the power stroke, i.e. about 120 to 140° **after** the firing point, not at the top. The code fires the flame at the firing point. Recommend keeping it (it reads better), or try a small delay to test the feel. Fantasy, keep, unless the director wants the extra truth.
3. **Hand-crank kickback.** On real cranked engines a badly timed start kicks the handle back (broken thumbs). It's a natural fail state for rhythm cranking: crank off-beat and the handle kicks. Proposal for the Systems Designer.
4. **Sound (for the Sound Designer).** A four-stroke four fires twice per turn: firing frequency = rpm ÷ 60 × 2. At 300 rpm that's 10 pulses per second, at 1,200 rpm it's 40. A slow, heavy pulse at idle sells the size.

## Added after research (see `Mechanist - Research v1.md`, part A)
- **The relic's believable rev band** for a 1 m stroke: idle 40 to 80 rpm, cruise 150 to 250, redline about 300 to 400, mechanical death about 600 to 750.
- **Four-cylinder buzz.** A real straight 4 shakes up and down at twice crank speed. Big ones carry twin balance shafts turning at double speed, a nice part to show in the x-ray.
- **Compression release (decompressor).** Real big engines are spun up with compression off, then it's snapped on. That's the honest version of rhythm cranking.
- **Stalls.** Hot-bulb engines really die when they idle too long, because the bulb cools. That makes "idle sides stall" true, not fantasy.
- **Four arms, one sound.** Fire the arms 45° apart and they sound like one smooth 16-cylinder; fire them in step and they sound like one giant four-cylinder.

## Summary
The mechanics in the code are correct. The fantasy choices (hand crank, gear push, fast revs, 16-stack finale) are all worth keeping and can be dressed in real details (barring gear, air start, rev sawtooth, kickback). The one thing to check is whether the fire stacks are exhaust or intake.
