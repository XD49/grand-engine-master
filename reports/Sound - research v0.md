# Sound research v0 (Sound Designer, 2026-12-01)

Phase 1 research only. No sounds made. Web facts come from search results (snippets, not full-page reads); items marked **verify** need a check on the official page before we rely on them.

## 1. What we already have
- **Engine voice:** exhaust-pulse synth in the Lab (`studio-board/studio.html`: `synthVoice`, `synthBlock`) and ported to Unity (`EngineVoice.cs`, `EngineHum.cs`, `MasterLimiter`). Engine Draft 1 values are locked. This is the strongest asset: all engine sounds can come from it, for free.
- **Synth one-shots in the Lab:** `tone`, `noiseBurst`, `metal` (struck steel), `clunk`, `bang`, `thud`. Enough to build most cues offline.
- **7 recorded WAVs** in `Resources/Sfx` (gear-1..3, bell, bonus-2, bonus-3, fail). **Origin unknown**, so license unknown. Biggest risk found.
- **Not yet:** Unity audio mixer, ambience, music, UI, factory, monster or weapon sounds.

## 2. How real engines sound (what the synth already models, and what to add)
- Engine sound is a train of **exhaust pressure pulses** at the firing order, shaped by pipe resonance and muffler, not a sustained tone ([arXiv 2026 paper](https://arxiv.org/abs/2603.09391); our synth already works this way).
- **Few cylinders sound "chunky"**, because pulses never blend, however high the revs ([forum discussion via BeamNG](https://beamng.com/goto/post?id=1586690)). Good for our old relic: four straight-4s in a plus will blend into one rough, lumpy voice, with the four arms detuned slightly.
- **Load changes pulse shape; rpm changes pulse spacing.** So a shift or rev under load should change the character (more bang, more crackle), not only the pitch.
- Extra layers real engines have, which we can add: intake/blower whine, valvetrain and chain clatter, starter whine, ratcheting crank, exhaust crackle on overrun, gearbox clunk, cooldown "tick".
- Free real recordings exist as a **reference for tuning our synth**, not as ship files: [muted.io performance cars (CC0, 68 field recordings, 96 kHz)](https://muted.io/performance-cars), OpenGameArt [racing car engine loops](https://opengameart.org/content/racing-car-engine-sound-loops), [some sounds 0](https://opengameart.org/content/some-sounds-0) (motor and gear). **Verify** each file's license page.

## 3. Reference games: what to learn
- **Factorio** ([FFF-396 sound improvements](https://factorio.com/blog/post/fff-396), [FFF-406 music](https://factorio.com/blog/post/fff-406)): machines are the real soundscape; ambient sound is generated for a procedural map (no hand-painted trigger zones); abstract things (speed module) get synth sounds; music (Petr Wajsar, Daniel James Taylor) is ambient and describes the landscape rather than the action, because the engine cannot tell music what is happening; separate ambient volume slider. **Take:** an always-readable factory hum, procedural ambience for our big map, music that stays out of the way.
- **Helldivers 2** ([A Sound Effect interview](https://www.asoundeffect.com/helldivers-2-game-sound-design/), [Dolby podcast](https://www.dolby.com/creator-lab/podcast/the-sound-of-helldivers-2/), [MPSE Wavelength](https://digital.copcomm.com/i/1524863-fall-2024/106)): "movie-trailer" feel with risers, pre-hits and larger-than-life impacts; weapons are individually distinct, ballistic ones kept true to life, energy ones over the top; Wwise mixing. **Take:** hits with a pre-hit and tail, every weapon recognisable by ear. **Warning:** big enemies without sound cues frustrate players ([N4G](https://n4g.com/articles/helldivers-2-silent-and-deadly-some-big-enemies-really-need-sound-cues/)), so every dangerous monster needs a signature sound that is audible in the mix.
- **Warhammer 40,000: Mechanicus** (composer Guillaume David; real church organ, choir, synths, heavy beats; [Epic store listing](https://store.epicgames.com/p/warhammer-mechanicus-original-soundtrack-f766f0), [vinyl release note](https://warhammer-skulls-2023-neonhive.prezly.com/warhammer-40000-mechanicus-releases-new-vinyl-as-part-of-warhammer-skulls)): closest to our "machine priests worship an engine" tone. Production workflow not found.
- Others to study when we write the music brief (no research done): Dune (2021) score, Frostpunk, Death Stranding ambience.

## 4. Reward sounds that do not sound like a casino
Findings ([Hicks et al., CHI PLAY](https://eprints.staffs.ac.uk/8527/1/3677084.pdf), [Midas Merge on Wwise](https://www.audiokinetic.com/en/blog/midas-merge), [Designing Sound "juicy"](https://designingsound.org/2017/11/19/sunday-sound-thought-96-juicy/)):
- Give very juicy feedback to only about **10%** of interactions so the big ones stand out.
- Small random pitch variation per play avoids repetition. A **semitone per step** is a natural rising step for chains (our shift ladder already does this).
- Long chains feel better when pitch rises **and the layers grow** (more instruments).
- Rewards should be tied to a meaningful accomplishment.
- Search found nothing directly on avoiding a slot-machine feel; that part is my inference. **Casino tells to avoid:** coin and chime runs, arpeggio jingles, crowd cheers, bright bell "dings", cascading counters. **Engine-only replacements:** a catching bang, struck steel (`metal()`), a gear-whine swell, relay ticks, the engine note itself rising. Escalate by *adding engine layers*, not melodic notes.

## 5. Free sources and their license facts
| Source | License facts | Use |
|---|---|---|
| [Kenney Interface Sounds](https://kenney.nl/assets/interface-sounds) and [UI Audio](https://kenney.nl/assets/ui-audio) | CC0 1.0, no credit needed (Kenney's own pages) | UI clicks; consider only the dry/mechanical ones |
| [Freesound](https://www.freesound.org/help/faq) | License chosen per sound: CC0, BY (credit, commercial OK), BY-NC (not allowed for a sold game) | Foley, impacts; filter CC0 only, BY only with credits |
| [OpenGameArt](https://opengameart.org/content/racing-car-engine-sound-loops) | Mix of CC0, CC-BY, GPL, CC-BY-SA per file | CC0 only; avoid -SA and GPL |
| [Sonniss GDC bundles](https://80.lv/articles/the-gameaudiogdc-bundle-by-sonniss) | Royalty-free, commercial use, no credit (third-party summaries); not for AI training; single-user, no redistribution of the raw files. **Verify** the official license PDF of the exact year | Large pro libraries: explosions, metal, monsters, foley. Our best bulk source if the license checks out |
| [muted.io cars](https://muted.io/performance-cars) | CC0 (per site) | Engine reference |
| Paid packs (e.g. Magic Sound Effects car engines) | Own license, often "personal / one commercial project" | Avoid unless the director buys |
| mixkit, Zapsplat free tier, ElevenLabs/AI-generated | Own terms, attribution or platform limits, or unclear training/commercial terms | Skip unless the exact terms are read |

Rule for the license log: no file enters the project without a row. Keep the download page saved as proof.

## 6. Unity audio mixer
From the [Unity manual](https://docs.unity.com/en-us/engine/current/manual/audio/mixer/overview): groups in a hierarchy under Master; **ducking** per group (one group lowers another) via send/return; **snapshots** switch whole moods (calm, raid, meltdown); parameters exposed to script by name; distance attenuation is applied on the AudioSource before the mixer. Our plan: Master → Engine / Factory / Combat / UI / Reward / Ambience / Music; snapshots Calm, Raid, Meltdown, X-ray; Reward and Raid duck Factory and Music; keep `MasterLimiter` at the end. The existing `EngineVoice` and `EngineHum` carriers need their AudioSource routed to the Engine group.

## 7. Findings that change the plan
1. **The 7 WAVs may be unusable.** Find their origin or replace them (they are also the casino-sounding ones).
2. **Almost everything can be synth.** The synth already covers the engine and impacts, so the only downloads we really need are monster, foley, ambience and maybe music, which is where Sonniss and Freesound CC0 come in.
3. **Raid readability:** every threat needs an audible signature; plan the mix so the engine voice and monster cues never mask each other.
4. **Music should be reactive to the engine, not to the screen:** tie layers to rpm and raid state; Factorio's lesson is that music cannot see the game, so we must feed it.

## 8. Next steps, if the Lead approves
1. Director picks the direction in `Sound - direction options.md`.
2. Find or replace the 7 WAVs; start filling the license log.
3. Read the official Sonniss license; pick 3 to 5 CC0 monster/foley candidates and log them, without importing.
4. Lab prototype of 3 to 4 key sounds (crank, beam, meltdown) for the director to judge, only once the Lead allows sound making.
