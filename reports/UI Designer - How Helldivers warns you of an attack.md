# How Helldivers warns you of an attack (1-page study)
**UI Designer**, 2026-12-02. This study is for the director's note on card of-ui-wb-hud-items: *"I also dont like the flare tell. Please see how hell diver did it. They dont have this kind of stuffs."* The marker flare is dropped. This page says what Helldivers 2 does instead and what that means for us.
**Sources:** three web searches, plus common knowledge of the game. The game changes with patches, so treat details as "how it works today", not as rules.

## What Helldivers 2 does
1. **The tell is on the creature.** A Charger lowers its head and runs straight at you. A Hunter closes to about 15-20 m and then leaps (Helldivers wiki, *Hunter*). Bile spewers and bot gunners wind up before they fire. You read the body, not an icon.
2. **The call for help is in the world.** A bug screams and calls a breach; a bot fires a **red flare** into the sky and dropships come (Steam forum threads; Hunters can also trigger a breach with pheromones). The warning is a thing you can see from far away, and you can kill the caller before it happens.
3. **Sound and rumble do the off-screen work.** Players notice big attacks from behind by sound and controller rumble. Where a big enemy has **no** sound cue, players complain: "silent and deadly" is a known grievance (n4g article on missing sound cues). So when there's no HUD marker, the sound has to be good.
4. **The HUD stays almost empty.** The settings are mostly reticle, HUD scale and health visibility (Dot Esports HUD guide). The radar shows nearby enemies, but nothing flashes on a marker before an attack. Arrowhead even planned helmet-only HUD extras like enemy outlines, then cut them (PC Gamer). Less HUD is the style, not an accident.
5. **Readable shapes and light carry the rest.** Enemies are silhouettes you learn; bots have glowing red eyes and lights; bugs come out of dust and holes. Danger is learned from the enemy, not taught by the interface.

## What it means for us
- **Same as Helldivers: the tell lives on the creature and in sound.** Our locked pieces already fit this:
  - the Glowplug's **0.5 s head glow** and hiss (ch 5a);
  - the Knocker's **0.6 s charge tell with three knocks** (home lock C4);
  - the Siphons' **lantern rattle**;
  - the **Blow-by** bank as the world's "they are coming" (like the bot flare).
- **The HUD only says where, never "now".** The locked spiked star in danger red stays as it is: on the raider, or at the screen edge when off-screen. It never flares, pulses or grows on an attack beat. The C4 event that fires for UI goes **unused by the HUD**. It can drive the camera (below) or nothing.
- **Off-screen is Sound's job.** Like the "silent and deadly" complaint, an off-screen pounce with no sound is unfair. Ask for: the hiss and the three knocks **panned to the attacker's side** and loud enough to cut through the engine. (Note to Sound via the Office Lead.)
- **PROPOSED, only if the first playtest shows unfair off-screen hits:** a small camera kick or rumble on the knock beats. That's not a HUD item; it's Coder/Systems, and a card only if needed.
- **Hints still wait for the first playtest** (director). If players miss the Glowplug tell, the fix is first a stronger glow and sound, then the L4 hint. Never a HUD flare.

## For the record
- Card of-ui-wb-hud-items: decided **"wait"**. Only the can't-build ghost goes in now (dim grey, hatched; HUD v1 spec §10A).
- ch 9 GAP "spike flare": closed as **dropped**.

Sources:
- [Helldivers wiki: Hunter](https://helldivers.wiki.gg/Hunter)
- [n4g: Silent and deadly, some big Helldivers 2 enemies really need sound cues](https://n4g.com/articles/helldivers-2-silent-and-deadly-some-big-enemies-really-need-sound-cues/)
- [Steam discussion: breaches and bot flares](https://steamcommunity.com/app/553850/discussions/1/4843147950367548461)
- [Dot Esports: Helldivers 2 HUD settings](https://dotesports.com/helldivers-2/news/helldivers-2-best-gameplay-graphics-and-hud-settings)
- [PC Gamer: cut helmet HUD elements](https://www.pcgamer.com/games/third-person-shooter/arrowhead-ceo-says-helldivers-2-was-going-to-have-helmets-with-bespoke-hud-elements-like-enemy-outlinesbut-they-were-cut-due-to-well-having-to-ship-the-game)
