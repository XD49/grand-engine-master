# World Book 5a: the Glowplug (sample creature entry)
**Lead:** GM. **Joint with:** Art, Sound. **Cross-check:** UI, Systems. Sample entry, 2026-12-02.
This sample shows every layer an entry in chapter 5 carries: name, lore, look, sound, on-screen words, play rule, gaps. Tags: Locked / PROPOSED / DRAFT / GAP, as in chapter 1.

---

## 1. Locked
| What | Decision | Locked by |
|---|---|---|
| Name | **the Glowplug** (pl. Glowplugs), on screen too | 12-01 gm-hunter-name |
| Role | The first raid's second enemy: it **tries to kill you**, while the Siphon steals. The first raid alone must be a good fight before the Knocker | 12-01 (director) "enemies feel weak" |
| Mechanic | Hunter + pounce + player dash; first raid taught in waves that **must not feel like waves**; enemies can break the base; combat is hardcore | 12-01 sys-first-raid |
| Numbers | hp **10** (M1 target, of-sys-raider-size B; code still 6 until home bot runs), pounce 25 from 10 m; 3–4 hits down the player; fights at 5–15 m | 12-02 sys-fight-numbers-v1 |
| Raids | Arrive inside the Blow-by (smoke fronts, dark rolling bank) | 12-02 ld-raid-routes R3, art-blowby-look A |

## 2. The name
- **The word:** a glow plug is the hot tip that lights a cold diesel. It glows first, then the engine fires.
- **The name teaches the tell:** its head glows, then it leaps.
- **The pair line:** *"Siphons want your fuel. Glowplugs want your heat."*

## 3. Lore (the frame is Locked; these details are DRAFT from `Mechanist - Hunter name v0.md`)
- The Siphons steal fuel to keep their own small fires going out in the Cold Smoke. **The Glowplugs are the Siphons' hounds**: lean scrap beasts that run on stolen heat and are always hungry for more.
- In a dead, cold world the warmest things that move are the Grand Engine (too big to bite) and **the Grand Engine Master** (just right). So they hunt you, not your ore.
- That is why, once you are down, they turn back to guard the Siphons' loot (Systems' rule: hunters go for the nearest Siphon target while you're down).
- **On death** the heat it stole cracks out of its head and runs back toward your engine as a spark streak.
  - This is **visual only**, like the K1 kill reward (12-01 gm-kill-reward). It must not read as healing the engine.
  - Its only game effect is the small Power Stroke charge (section 4).
- **PROPOSED (new):** the Ancients had a saying, *"a cold engine needs a hot plug"*. The Siphons took the saying and the trick: they light their hounds the way a mechanic lights a diesel, from a stolen ember. So every Glowplug carries a spark of your own engine's fire.

## 4. Game function (Systems' rules; Locked numbers win)
| Behaviour | Value | Source |
|---|---|---|
| Wants | Only the player; never touches ore | sys-first-raid |
| Pack | 2–3, spawning 30–60° apart | Systems - First raid fight |
| Circling | At **5.5 m**; it flank-dashes (14 m/s) to land about 120° off your aim | Live knob `fight_orbit_m` (was 7) |
| Pounce turns | Up to **2** may pounce, never on the same beat (0.35 s stagger) | Live knobs `fight_pounce_tokens` 2 |
| The tell | Crouches, head glows, hiss, 0.5 s; then a straight-line leap | same |
| Pounce | **25 damage from up to 10 m**, leap 0.5 s | Locked 12-02 sys-fight-numbers-v1 |
| Close bite | 20 dps (a claw of 12 every 0.6 s) | Fight numbers (approved card) |
| Counter | A sidestep or dash dodges it; a missed pounce leaves it **stuck 1.5 s**, the moment to shoot | sys-first-raid |
| Health | **6** (about a 0.5 s burst up close) | Locked 12-02 |
| Speed | 6 m/s, just under your sprint | Fight numbers |
| While you're down | Guards the Siphons' loot | First raid fight |
| On death | Fills the Power Stroke charge a little (`hunter_kill_charge` 0.03; a ship gives about 0.1) | Built under 12-01 sys-first-raid ("all numbers as knobs") |
| First raid | 10 Siphons + 3 Glowplugs; Glowplug damage ×0.75 in that raid only. Enters with a shriek from the side; reads as something happening, never as "wave 2" | sys-first-raid; Fight numbers |

## 5. Art (2D)
- **Written:** `05a - Glowplug - Art.md` (Art Director, in wt-art): palette, materials, the s1 sheet plan.
- **Eyes** (PROPOSED by Art, GM agrees): a dim ember `#B8452E`, not red. Danger red `#FF3B2E` belongs to the Knocker alone. This replaces "two small red eyes" below.
- **Bite** (PROPOSED by Art, GM agrees): the forelegs end in hooked con-rod ends (answers GAP 5).
- My earlier brief is kept below for reference.

**Existing picture:** `board/img/Art - Glowplug v0.png` (from the gm-hunter-name card).

GM look brief (DRAFT, Hunter v0), for Art's sheet:
- **Family:** the Siphon's kin. Scrap-built, rust red (enemy colour `#6A2E28` family), lean where the Siphon is hunched. No sack, no lantern.
- **Shape:** low and long, about 2.8 m from the plug tip to the rear legs (3.3 m with the tail), back line about 1.2 m, fin tips about 1.65 m (size ladder B, DECIDED; Art's Glowplug A build guide). Was 1.8 m by 0.9 m (old ladder). Four legs folded like coiled pistons, a tail like a cut cable.
  - Silhouette rule: **Siphon = tall hunch; Glowplug = flat arrow.**
- **Head:** a blunt armoured nose shaped like a glow-plug tip (a narrow cylinder with a cap), and two small red eyes.
- **The tell is its only bright light:** dull → orange-white in the crouch, dark again on landing. This keeps the "light only from heat" rule; there is no glow from below.
- **Deep night** (palette v2, locked): its eyes read; its head stays dark until the tell, so the tell is the scariest light in the dark.
- **Sheet asks:**
  - Side view next to a Siphon and the Master.
  - 3-frame pounce strip: crouch and glow, leap, stuck.
  - A pack of 3 circling from the iso camera.
  - Death: the crack and the spark streak.

## 6. Sound
- **Written:** `05a - Glowplug - Sound.md` (Sound, in wt-sound).
- It sets a sound for every moment: spawn shriek, circling chatter, the 0.5 s rising whine + hiss tell, crack on pounce, stuck sputter, death crack and streak. **The tell always wins the mix.**
- My earlier hooks are kept below for reference.

GM hooks for Sound (PROPOSED unless marked):
- **The tell sound is the rule:** a rising **hiss** with the glow (in Systems' tell, locked as a mechanic). Every Glowplug must be heard before the leap, even off-screen.
- **Movement:** light, quick, metal-on-stone ticks; a "tappet chatter" that speeds up as it circles.
- **Shriek on first sight:** a dry, metallic, valve-like scream from the side it comes from (the first raid's world tell).
- **Death:** a hard **crack** (a plug shorting out), then a short spark fizz running toward the engine.
- **Engine and steel only:** no animal roar layers that sound organic and cute. (Exception, director 2026-12-03: a hidden, pitched-down animal breath layer is allowed inside the metal, felt but never heard as an animal; see ch5 family rules.)
- **Loudness:** per the locked rule (12-01 snd-rule-audio); the hiss must stay above the fight mix.

## 7. On-screen words (UI cross-checked; full notes in `05a - Glowplug - UI.md`, wt-ui)
- **Name:** Glowplug / Glowplugs (Locked).
- **Raid banner: none** (UI, per HUD v1 §6, locked Blow-by beats):
  - far: the Noise ring glows and the edge hazes;
  - near: "H  To arms" in the prompt band;
  - here: spiked markers. No other text.
  - The old line "RAID! 10 Siphons and 3 Glowplugs ..." reads as a wave tally. It stays **codex/lore text only**, never on the HUD.
- **Hint** (PROPOSED, UI wording; L4 hint slot under the objective; once, after the first pounce hit): "Glowplugs hunt you. When a head glows, dash aside [dash key]."
  - Optional, once after the first dodged pounce: "It's stuck. Shoot now."
  - Sentence case, no shouting (replaces my DRAFT "GLOWPLUGS hunt YOU...").
- **Off-screen marker** (Locked, HUD v1 §4): the same red spiked 4-point star as every enemy. No head icon.
  - PROPOSED (UI, needs a card): during its 0.5 s tell the Glowplug's spike flares white-heat and grows 1.3×, in sync with the hiss. Until then, the plain spike.

## 8. GAPS
1. **Old numbers in Hunter v0.** It says hp 8, pounce 12 from 4 m. The locked fight numbers (12-02) say hp 6, pounce 25 from 10 m. **The Locked numbers win**; Hunter v0 needs a pointer to them.
2. ~~Power Stroke charge on death not in Locked~~. **Closed:** Systems confirms it was built under sys-first-raid (`hunter_kill_charge` 0.03).
3. **"Birds and dust rising"** (Systems' raid world tell) contradicts the dead world. Systems and Sound agree: no birds. Combined proposal:
   - the wind hushes for 2–3 s on that side;
   - dust and loose frost lift along the front;
   - Siphon lanterns show in the fog as it comes in.
   - It goes on a card with Art.
4. ~~Raid banner vs no countdown~~. **Closed (UI):** no banner; HUD v1 §6 beats only; the count line stays codex-only.
5. **The bite:** a Glowplug can claw at close range (20 dps) on top of the pounce, but its look brief had no claws. **Proposal (Art, GM agrees):** forelegs ending in hooked con-rod ends. This goes on the sheet card.
6. ~~Sound vs live knobs~~. **Closed (Sound, 2026-12-02):**
   - circling at 5.5 m, plus a flank-dash whoosh;
   - two tells 0.35 s apart both play, and the second is +3 semitones from its own direction;
   - the streak is spark crackle with no repair tone;
   - the first raid is 10 + 3.
