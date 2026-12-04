# First-hour sound beats (for Systems' first-hour script)
office-Sound, 2026-12-03. This answers Systems' request for the first-hour script (gap list item 2). Anything not marked otherwise is PROPOSED.

Each beat is marked with one of these:
- **BUILT:** in the build's `Sfx.cs` / `SoundSet.cs`. I checked the newest build commit I can see, bc2cba6 (12-02).
- **DECIDED:** the director approved it and the game file is made, but it is not in the build yet.
- **DRAFT:** rendered, but not picked yet.
- **SPEC:** written in ch8 or a note, with no clip yet.
- **NONE:** nothing exists yet; the sketch here is new.

Loudness ladder: ignition 0 dB, running -14, idle -18.

## (a) The first sounds (the opening)
I found no "D7" text in our files, so this follows ch8 §2.2 and the engine brief, rule 6 (ruin to rebuilt, heard).

| Time | Beat | Status |
|---|---|---|
| 0:00 | **Silence, then the wind.** About 2 s of near silence, then the wind fades in through the dead cylinders and the cracked flywheel, with a slow iron creak. There is no music. | SPEC (ch8 2.2 "Ruin"). The wind and frost bed is DECIDED (frost line place clip). |
| first crank | **The crank.** A slow, heavy ratchet and a groan as the flywheel turns, at -10. Each failed catch gets one cough. | SPEC. The cough is BUILT (`eng_cold_cough`). The ratchet is DRAFT (`fh_crank_ratchet_v01`). |
| catch | **The first catch.** The fires catch one by one in the 1-3-4-2 order, building into the roar. | SPEC (ch8 2.2). Today the build plays a single rumble. |
| ignition | **Ignition at 0 dB (Locked):** the start rumble, plus a hiss and crackle of sparks. It settles to idle (-18) in about 4 s, and the wind ducks under it. | BUILT (`eng_ignite_rumble`, Sfx.Ignite) |

## (b) First-time cues
| Beat | Cue | Status |
|---|---|---|
| First ship | Bars drop onto the P2 shelf, and the steam blows off as the heat drops (-8). There is no jingle. The world answers later, through the raid warning. | BUILT (Sfx.Ship). The ch8 2.2 version is SPEC. |
| First raid warning | The wind drops to near silence for 2-3 s on the raid side, then dust and frost lift, then lantern rattles come out of the smoke. **No horn, siren or countdown** (Locked: raids are not waves). | DECIDED (`raid_warning`, raider redo). The build still has Sfx.Alarm, which should be retired. |
| Raid start | The Blow-by roar grows, then Siphons pour in (scurry and lanterns). | DECIDED (raider redo set) |
| First Knocker | Heavy steps that shake the ground. Its tell is **3 knocks in 0.6 s, then the charge**, and the gun and enemies dip 4 dB under it. | DECIDED (`knocker_charge_tell_v2.wav`, RaiderSet; not in the build) |
| First nest spotted | A low wet churning from a hole in the ground, steam hissing, Siphon gurgles, and an engine that keeps missing beats. It is the only "alive" sound outside the warm ground. **Cleared:** silence, then a slow warm crackle (the Warm Crater). | DECIDED (nest clip in the raider redo). The cleared beat is SPEC. |
| First Power Stroke | A deep pressure intake (0.5 s), then one colossal combustion bang at **up to +2 dB**, the only thing louder than the ignition. The 1-3-4-2 echo rolls away, then debris rains down. | SPEC (ch8 §7). The build's Sfx.Boom is a stand-in. |
| First breach (pry bar) | An iron lever creaking under load, a lock giving with a hard snap, then a short steam vent. One per wave, each a little more strained. **No horn.** The old horn-per-wave idea is retired: it breaks the no-horn rule. | DRAFT (fh_*_v01) |
| Research done | The screen sound "Unlock": a bolt drawn back, plus a short steam hiss, at -14. No chime. | BUILT stand-in (Sfx.Research). The latch version is SPEC (ch8 §8). |
| Stage gift | One step up in the engine's own voice: a heavier clunk, plus one extra firing layer joining the idle. This gets the reward set (A or B) once the director picks it. | BUILT stand-in (Sfx.Stage / Milestone). The engine-voice version is DRAFT (`fh_stage_step_v01`). |

## (c) "Enemies feel weak": hit and kill sounds
- **What the build has today:** `hit_splat_01-03` and `enemy_die_01/02` (BUILT, set A), plus set B (F8) for gun, hit, die and pick. These are thin, single-layer sounds, and that is most of the "weak" feel.
- **The fix:** the DECIDED raider redo (real recordings, pitched down, with saturation, sub and an outdoor tail). Every kill gets three layers:
  - an impact;
  - a body sound: the Siphon's tank bursting with a gush of fuel, or the Glowplug's dry crack;
  - debris falling.
  The game files are not in the build yet.
- **Size to sound** (SPEC, ch8 5.7):
  - bigger enemies are lower in pitch and heard from farther away;
  - bullets on armour give a thin ping;
  - bullets on a weak spot give a deep thud, so the player hears where to shoot.
- **Seizer:** the hit is DECIDED. The death is DECIDED (`seizer_death_v2.wav`: a giant fall, set 4 dB over page level).
- **Suggestion:** a heavier kill tail on the first Knocker kill, so the first big enemy you kill feels earned.

## (d) Cracked, meltdown and mended
| Beat | Cue | Status |
|---|---|---|
| Cracked (stops until mended) | A hard metal crack on the engine body. Then the engine starts **missing beats** (the same trick as the nest and Seizer engines) and sags within 0.3 s. A cough, cooling ticks, then **the wind comes in**. Never ducked. | SPEC (ch8 "going cold" row). The missing-beat engine is DRAFT code. The cough is BUILT. |
| Meltdown | The pitch collapses, a metal shriek, a flat bang, the power hum drops, then cooling ticks (3 s). Factory loops cut out one by one. | SPEC (Loop sound list) |
| Mended | Hammer and wrench clanks on the cracked part, then one cough, then **a small catch in 1-3-4-2** (a mini ignition at about -6). The idle comes back whole and the wind ducks again. It should sound like relief, not a fanfare. | DRAFT (fh_*_v01) |

## Drafts rendered (12-03, DRAFT)
The Lead said go. The four NONE beats are now DRAFT, rendered by `tools/sound/render_first_hour.py` (v01 names; it never overwrites an existing file without `--force`). They use only logged recordings, our EngineSet cough and ignition, and synth. Page clips are at gated RMS -20 dBFS. They are on listening v14, Part 3, with notes key `firstHour` and picks `fhCrank`, `fhBreach`, `fhMended`, `fhStage`.
- `fh_crank_ratchet_v01` (15 s): three pulls on the flywheel (a groan, a ratcheting pawl, a heavy turn). The first two fail with a cough; on the third the fires catch in 1-3-4-2 and the ignition plays.
- `fh_breach_v01` (12 s): the lever creaks under load, then the lock snaps, steam vents and debris falls. Wave 2 is more strained.
- `fh_mended_v01` (14 s): cooling ticks, hammer blows, a wrench, one cough, then a small 1-3-4-2 catch at about -6 and the idle comes back.
- `fh_stage_step_v01` (11 s): the idle, then a heavy clunk and steam, then a deeper firing layer joins the idle (+3 dB) and stays.
