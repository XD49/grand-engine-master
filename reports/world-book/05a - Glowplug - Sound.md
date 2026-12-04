# World Book 05a: the Glowplug, Sound part

Sound Designer (office), 2026-12-02. Sample for the director. Goes into the GM's Glowplug entry next to the lore, the Art sheet, the UI words and the play rules.
**Locked** = quoted from `reports/Studio - Locked.md`. **PROPOSED** = new. The director hears the clips before any of this is locked.

## Locked
- **Name: the Glowplug, on screen too** (gm-hunter-name, 2026-12-01). "Siphons want your fuel. Glowplugs want your heat."
- **What it does:** it hunts the Driver, not the ore; a pounce you can dodge; the first raid teaches it (sys-first-raid, "Build it", 2026-12-01).
- **Fight numbers** (sys-fight-numbers-v1, 2026-12-02): Glowplug **hp 6**, **pounce 25 damage from 10 m**. Gun 10 shots/s, 25 m range; fights at 5-15 m; 3-4 hits down the Driver.
- From the locked first-raid design (`Systems - First raid fight.md`): packs of 2-3 that circle at 6-8 m, one pounces at a time; **the tell is a 0.5 s crouch with the head glowing and a hiss**; a sidestep or dash dodges it; a missed pounce leaves it **stuck for 1.5 s**; speed 6 m/s, just under the Driver's sprint; a shriek when the pack appears.
- **Live knobs now (GM, 2026-12-02; these replace the design numbers above where they differ):** it circles at **5.5 m**; it flank-dashes at **14 m/s** to about **120° off your aim**; **up to 2 may pounce, 0.35 s apart**, never on the same beat. The first raid is **10 Siphons + 3 Glowplugs**.
- **The death streak is visual only.** It does not heal the engine. The kill still gives a small Power Stroke charge.
- Raids must not feel like waves; the raid warning is a world sound, not text (sys-first-raid, 2026-12-01).
- Loudness: gun and enemies about -8 dB against ignition 0 dB (snd-rule-audio, 2026-12-01).

## The sound idea in one line (PROPOSED)
**A glow plug heating up, then firing.** The name teaches the tell: it glows, then fires. The sound says the same thing: a rising electric-hot whine and a hiss (heating), then a hard crack and a lunge (firing). Players learn it in one raid, and can dodge with their eyes closed.

## Every sound it makes (PROPOSED)
| Moment | Time | What you hear | Why | Mix |
|---|---|---|---|---|
| **The pack appears** | once per pack | A short, dry, metallic, valve-like shriek from the side they come from (GM hook), like a cold starter catching, 2-3 voices slightly apart | The locked "shriek on spawn": says *hunters, that side* | Combat, -10, clear direction |
| **Circling** (5.5 m) | loop, per Glowplug | Light, quick metal-on-stone ticks from the piston legs: a "tappet chatter" that speeds up as it circles and gets ready (GM hook). Under it a low ticking purr like a hot engine at idle, and the cable tail slapping | You can hear where each one is while you shoot something else | Combat, -16, 3D, max 3 voices |
| **Flank dash** (14 m/s, to about 120° off your aim) | about 0.3 s | A short, fast, low whoosh with a scrabble of feet, panned the way it goes, ending behind your shoulder | You hear it slip out of your aim, so you know which way to turn | Combat, -12, 3D |
| **The tell: crouch and glow** | **0.5 s** | A rising whine (about 600 Hz up to 2 kHz) with a sizzling hiss, like a glow plug heating, ending in a short tight click | **The most important sound it makes.** It must cut through a swarm and the gun. The pitch rise tells you how long you have | Combat, **-6**, never ducked, always plays (voice priority 1) |
| **The pounce (10 m leap)** | 0.5 s air time | A hard crack as it fires (a diesel catching), then a whoosh of air past you | "Fire!": the dodge window is the click before it | Combat, -8 |
| **It hits you** | on hit | A heavy body thud plus a hot sizzle; the Driver grunts; a short muffle of the mix (0.3 s) | 25 damage is a big hit (a quarter of your health); it must feel like one | Combat, -6 |
| **It misses: stuck (1.5 s)** | 1.5 s | A scrape as it skids into the ground, then a sputtering, choking idle like a cold engine that won't catch | **The "shoot it now" window.** The sputter lasts exactly the 1.5 s, so the ear knows when it ends | Combat, -12 |
| **Bite** (close) | per bite | Short wet metal snap | Up close, a different sound from the pounce | Combat, -10 |
| **Bullet hits** | per hit | A hot-metal tick and a small spark crackle (not the Siphon's wet splat) | Tells the two enemies apart by ear in a mixed raid | Combat, -12, max 8 voices |
| **Death** | 0.6 s | A hard crack, like a plug shorting out (GM hook), a fizz as the glow goes out, then a thin rising spark streak running toward the engine | It matches the visual streak and the small Power Stroke charge. It must **not** sound like a repair or a heal: no rising chord and no engine answer, just sparks fading away. Different from the Siphon's tank burst | Combat, -8 |

## Rules for the Coder (PROPOSED, for when it is built)
- **The tell is the only warning** (the director turned down the HUD flare): while it plays, the gun and other enemy sounds dip 4 dB (see 08 §1).
- **The tell always wins.** Voice priority 1, never culled by the voice limit, never ducked by the fight mix, never louder than -6 dB.
- **Two tells, 0.35 s apart (live knob), must both read clearly.** Both always play, and the second never ducks the first. The second Glowplug's whine starts **3 semitones higher**, so the two rises are heard as two, and each comes from its own direction. The click at each tell's end is the dodge cue, so two clicks mean two dodges. The 0.35 s gap is more than the click length, so the two clicks never merge.
- **The tell counts 3 like the eye does** (sync with Art's heat collar, 3 rings lighting one by one over the 0.5 s): the sizzle climbs in 3 steps at 0, 1/3 and 2/3 of the tell, with a small tick as each ring lights, while the whine keeps rising smoothly. Then comes the click, which is the dodge cue. The steps scale with `hunter_pounce_tell_s`.
- **Death timing for Art:** the crack lasts 0.1 s, the fizz is heard to about 0.45 s, and the spark streak sound runs from 0.35 s to 1.05 s.
- **Tell length = the knob.** The whine is stretched to `hunter_pounce_tell_s` (0.5 s today), so a tuned tell never goes out of sync with its sound. Same for the stuck sputter and `hunter_recover_s` (1.5 s).
- **Clear direction.** The tell and the spawn shriek must be clearly placed left/right and front/back, including off screen, matching the locked screen-edge marker.
- **Variation:** 3 variants of each one-shot, ±3% random pitch, never the same variant twice in a row.
- **First raid:** the same sounds. The softer first raid is in the damage only, so the player learns the real tell.

## How it fits the world (PROPOSED)
- Same family as the Siphon (scrap, rust, stolen fire) but **lean and hot** where the Siphon is wet and heavy: the Siphon sounds wet and gurgling, the Glowplug dry, hot and electric.
- It is a **fault** (Lexicon R3): it should sound like something wrong with an engine (a starter that won't stop, a plug that fires at the wrong time), not like an animal. It has no voice and no growl; all its sounds are mechanical.
- It runs on stolen heat, so near the frost line its idle purr gets louder and faster (it smells your heat). Optional, later.

## Open (for the director or Systems)
1. **The tell length:** the locked first-raid design says 0.5 s; the fight-numbers research proposed a longer 10 m pounce with 0.5 s air time, but no new tell length. If the tell grows, the sound grows with it (rule above).
2. **The death streak** is settled: it is visual only and gives no heal; the kill gives a small Power Stroke charge. The streak sound stays, but it must not sound like a repair (GM, 2026-12-02).
3. **Clips:** I make the tell, the pounce, the stuck sputter and the death as synth WAVs (scripts in `tools/sound/`) for the director to hear next to a Siphon, after the A/B and heat picks.
