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
| Numbers | hp 6, pounce 25 from 10 m; 3–4 hits down the player; fights at 5–15 m | 12-02 sys-fight-numbers-v1 |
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
- **PROPOSED (new):** the Ancients had a saying, *"a cold engine needs a hot plug"*. The Siphons took the saying and the trick: they light their hounds the way a mechanic lights a diesel, from a stolen ember. So every Glowplug carries a spark of your own engine's fire.

## 4. Game function (Systems' rules; Locked numbers win)
| Behaviour | Value | Source |
|---|---|---|
| Wants | Only the player; never touches ore | sys-first-raid |
| Pack | 2–3, spawning 30–60° apart, circling at 6–8 m, one pounces at a time | Systems - First raid fight |
| The tell | Crouches, head glows, hiss, 0.5 s; then a straight-line leap | same |
| Pounce | **25 damage from up to 10 m**, leap 0.5 s | Locked 12-02 sys-fight-numbers-v1 |
| Close bite | 20 dps (a claw of 12 every 0.6 s) | Fight numbers (approved card) |
| Counter | A sidestep or dash dodges it; a missed pounce leaves it **stuck 1.5 s**, the moment to shoot | sys-first-raid |
| Health | **6** (about a 0.5 s burst up close) | Locked 12-02 |
| Speed | 6 m/s, just under your sprint | Fight numbers |
| While you're down | Guards the Siphons' loot | First raid fight |
| On death | Fills the Power Stroke charge a little | First raid fight (Systems; **not in Locked**, see GAPS) |
| First raid | Enters with a shriek from the side; reads as something happening, never as "wave 2" | sys-first-raid note |

## 5. Art (2D): pending
Art isn't running yet. Section to come in `05a - Glowplug - Art.md`.

**Existing picture:** `board/img/Art - Glowplug v0.png` (from the gm-hunter-name card).

GM look brief (DRAFT, Hunter v0), for Art's sheet:
- **Family:** the Siphon's kin. Scrap-built, rust red (enemy colour `#6A2E28` family), lean where the Siphon is hunched. No sack, no lantern.
- **Shape:** low and long, about 1.8 m nose to tail and 0.9 m high. Four legs folded like coiled pistons, a tail like a cut cable.
  - Silhouette rule: **Siphon = tall hunch; Glowplug = flat arrow.**
- **Head:** a blunt armoured nose shaped like a glow-plug tip (a narrow cylinder with a cap), and two small red eyes.
- **The tell is its only bright light:** dull → orange-white in the crouch, dark again on landing. This keeps the "light only from heat" rule; there is no glow from below.
- **Deep night** (palette v2, locked): its eyes read; its head stays dark until the tell, so the tell is the scariest light in the dark.
- **Sheet asks:**
  - Side view next to a Siphon and the Master.
  - 3-frame pounce strip: crouch and glow, leap, stuck.
  - A pack of 3 circling from the iso camera.
  - Death: the crack and the spark streak.

## 6. Sound: pending
Sound writes `05a - Glowplug - Sound.md`.

GM hooks for Sound (PROPOSED unless marked):
- **The tell sound is the rule:** a rising **hiss** with the glow (in Systems' tell, locked as a mechanic). Every Glowplug must be heard before the leap, even off-screen.
- **Movement:** light, quick, metal-on-stone ticks; a "tappet chatter" that speeds up as it circles.
- **Shriek on first sight:** a dry, metallic, valve-like scream from the side it comes from (the first raid's world tell).
- **Death:** a hard **crack** (a plug shorting out), then a short spark fizz running toward the engine.
- **Engine and steel only:** no animal roar layers that sound organic and cute.
- **Loudness:** per the locked rule (12-01 snd-rule-audio); the hiss must stay above the fight mix.

## 7. On-screen words (UI cross-check)
- **Name:** Glowplug / Glowplugs (Locked).
- **Raid line** (DRAFT, Hunter v0): "RAID! 6 Siphons and 2 Glowplugs out of the Cold Smoke, south side".
  - This may clash with the "no countdown, world tell only" rule (sys-first-raid revision). **UI decides** whether a banner shows at all.
- **First-sight hint** (DRAFT): "GLOWPLUGS hunt YOU. Watch the head glow, then dodge." It shows once, only after the first time the player is hit by a pounce (hints only on trouble, sys-factorio-study).
- **Off-screen marker** (DRAFT): a small red head icon.

## 8. GAPS
1. **Old numbers in Hunter v0.** It says hp 8, pounce 12 from 4 m. The locked fight numbers (12-02) say hp 6, pounce 25 from 10 m. **The Locked numbers win**; Hunter v0 needs a pointer to them.
2. **Power Stroke charge on death** is Systems' proposal in First raid fight; no Locked row states it.
3. **"Birds and dust rising"** (Systems' world tell for raids) contradicts the dead world (no life outside the warm ring). Proposal: replace birds with **dust and loose frost lifting, and Siphon lanterns going out one by one**. Systems and Sound to agree.
4. **Raid banner vs no countdown** (see section 7): UI's call.
5. **The bite:** a Glowplug can claw at close range (20 dps) on top of the pounce, but its look brief has no claws. Art: add forelegs that read as claws, or show it as a ramming bite from the plug nose.
