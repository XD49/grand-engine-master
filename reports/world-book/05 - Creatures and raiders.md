# World Book 5: Creatures and raiders
**Lead:** GM. **Joint with:** Art, Sound. **Cross-check:** Systems, UI. Draft, 2026-12-02.
Tags as in chapter 1: **Locked** / **PROPOSED** / **DRAFT** / **GAP**. The full sample entry is **5a, the Glowplug** (`05a - Glowplug (sample entry).md`); this chapter holds the family rules and the other entries in the same layers.

---

## 1. Locked
| What | Decision | Locked by |
|---|---|---|
| Names | **Siphon**, **Knocker** (batch 1); **Glowplug** (on screen too) | 12-01 hm-renames, gm-names-v2-1, gm-hunter-name |
| Why raids come | **Engine shipping** (the **Noise** meter), not building or play time; slow builders get no calmer game; always a little overwhelmed | 12-01 (director) raid rate; gm-names-v2-1 |
| Raid shape | **Surges and rests**, each a little stronger; R3 **smoke fronts** (broad swarms from wide fog fronts) | 12-01 sys-pressure; 12-02 ld-raid-routes |
| The carrier | **The Blow-by**: A, one dense dark rolling bank | 12-02 art-blowby-look |
| Threat | Enemies must attack the player; a raid feels **overwhelming, like Helldivers**; the first raid has **one that steals and one that hunts**, and must be a good fight before the Knocker | 12-01 (director) "enemies feel weak" |
| First raid | Hunter, pounce, dash; taught in waves that **must not feel like waves**; enemies can **break your base**, rebuilding costs full price; combat is **hardcore** | 12-01 sys-first-raid |
| Numbers | Siphon hp 3, hit 25, attacks within 8 m (strike, back off, return); Glowplug hp **10**, pounce 25 from 10 m; Knocker hp **40** with a **front plate (gun damage ×0.25)**, hit 35, charge 30 at 6 m/s; 3–4 hits down you; fights at 5–15 m (**M1 target, of-sys-raider-size B 12-02, supersedes sys-fight-numbers-v1; code still 3/6/12 with no plate until home bot runs check fight length + Master downs**) | 12-02 sys-fight-numbers-v1 |
| Walls | All enemies break in (Factorio-like 4 m wall) | 12-01 sys-wall-v2 |
| The nest | A fight you choose from tier 1; very tough; where you first learn the airstrike; its twist is **the Warm Crater** | 12-01 sys-loop, sys-nest |
| Night | Enemies may carry lights; deep night = flashlight + enemy lanterns | 12-01 art-palette (palette v2) |
| Kill reward | **K1, visual only** | 12-01 gm-kill-reward |
| Colour | Enemies are rust red (`#6A2E28` family); danger red `#FF3B2E` is the Knocker's alone (Art, 12-02, agreed with GM) | Grey-box colour plan (12-01 art-colours); Art 05a |

## 2. Family rules (DRAFT unless marked)
- **They come out of the Cold Smoke, inside the Blow-by** (Locked). The Blow-by thins at the frost line, so they step out of the fog near your base.
- **They want heat** in a dead, cold world. Your engine is the only warm, loud thing, and every ship you send roars out across the desert (Noise, Locked).
- **Scrap, spikes, asymmetry** (ch1 truth 3): never Ancient stone or bronze, never the Master's bolted steel. Their parts are stolen: hoses, pistons, lantern glass, sacks.
- **Light only from heat:** their lanterns and eyes are the only light they carry. No glow from below.
- **Engine and steel sounds only:** no animal roars, nothing cute (ch1, Sound hooks).
  - **One exception (DECIDED, director, 2026-12-03):** Sound may hide a **pitched-down animal breath layer** inside a raider's metal sounds. It must be **felt, never heard as an animal**. The no-roar rule stays: no raider ever makes an open animal roar.
- **Each name is an engine word for what it does to you**: a siphon drains, a glow plug heats, a knock pounds.

## 3. The Siphon (Locked name; entry in the 5a layers)
| Layer | Content | Source |
|---|---|---|
| **Name** | To siphon = to suck fuel out of a tank. On screen too | Locked 12-01 |
| **Lore** | Scavengers who live in the Cold Smoke and steal fire and metal to survive the cold | Lore v0 §3 (approved frame) |
| **Game** | The swarm enemy; comes for your fuel and ore; grabs from belts, chests and **the bar shelf** and runs, or swarms the engine. **Fights back when you come close** (hit 25 within 8 m: strike, back off, return); hp 3 | Loop names v2 §1; Locked numbers |
| **Look** (**A DECIDED**, of-art-siphon-design A, then of-art-siphon-a-refined yes; Art's build guide `Art - Siphon A refined v01.png`) | **A gorilla hunch that knuckle-walks** on long thick arms with big fists, short bent legs tucked under, the shoulders highest; no face, a ribbed **hose snout** hanging under a torn rag cape; a riveted back plate with an **ore sack** on top; about 1.25 m to the back plate, the lantern at ~1.5 m. One light only: the amber lantern on a bent stalk. Scrap only, no stone or brass. Earlier DRAFT words: rust-red scrap critter, a **lantern on a stalk**, a hose snout (the siphon) it pushes into belts and tanks, a sack on its back. In a swarm the lanterns read as a moving string of lights at night | Loop names v2 §1; Art grey box s0 (`PH_Siphon`, capsule 0.45 × 1.3 m, lantern top 1.43 m) |
| **Sound** (DRAFT hooks) | A wet suck through the hose; lantern rattle; a scrap scurry. Its lantern squeak is part of the raid tell (Sound, ch1) | Sound ch1 part |
| **On screen** | "Siphon". No banner (UI, HUD v1 §6); off-screen = the red spiked marker | UI 05a notes |
| **Codex** (PROPOSED, GM 12-03, G5) | **The Siphon.** *"They walk out of the Cold Smoke with their lanterns lit, wanting fuel, ore and the bars on your shelf. A hose goes in, a sack fills, and they are gone. Corner one and it turns: come within eight metres and it strikes, backs off and comes again. Alone it is nothing. They are never alone."* | ch1 GAP 2; ch5 GAP 2; Locked numbers |

## 4. The Glowplug (Locked name) → full entry in **5a**
- The hunter: it wants **you**, the warmest thing outside the engine. *"Siphons want your fuel. Glowplugs want your heat."*
- Glow tell 0.5 s, pounce 25 from 10 m, stuck 1.5 s after a miss; circles at 5.5 m; up to 2 pounce 0.35 s apart; hp **10** (**M1 target, of-sys-raider-size B 12-02, supersedes sys-fight-numbers-v1; code still 3/6/12 with no plate until home bot runs check fight length + Master downs**). Look, sound and UI layers are all in 5a. **Look A DECIDED** (of-art-glowplug-design A; Art's build guide `Art - Glowplug A refined v01.png`): a low wolf with a saw of 5-6 bent fins along the spine, the head one spark plug held low like a lance (ringed collar, pale ceramic band, threaded tip), four coiled-spring legs, a cable tail; ~2.8 m plug tip to rear legs; one light only, the plug tip. 5a's shape line now says ~2.8 m (fixed 12-03, size ladder B).

## 5. The Knocker (Locked name)
| Layer | Content | Source |
|---|---|---|
| **Name** | Engine knock = the heavy metal-on-metal pounding of a sick engine. On screen too | Locked 12-01 gm-names-v2-1 |
| **Lore** (DRAFT) | The Siphons' big ones, **built round stolen pistons**. You hear them before you see them | Loop names v2 §2 |
| **Game** | The heavy enemy; **comes with the first nest** (one herald Knocker guards it; then every 2nd raid from +10 min, every raid from +30 min). It heads for the nearest open engine face and **breaks through anything in its way to reach the engine** (walls and buildings alike, 5 per hit vs a Siphon's 1). Hit it and it **charges the Master** for 3 s at 6 m/s (30 damage); hp **40** + front plate (×0.25 gun damage), hit 35 (**M1 target, of-sys-raider-size B 12-02, supersedes sys-fight-numbers-v1; code still 3/6/12 with no plate until home bot runs check fight length + Master downs**). Peak raids are built round them | Locked numbers; First raid fight |
| **Look** (**A DECIDED**, of-art-knocker-design A 12-02, then of-art-knocker-a-refined yes; Art's build guide `Art - Knocker A refined v01.png`) | **One giant hammer arm** on its right, as tall as the body, ending in a spiked block ~1.4 m across, and a small claw arm on its left; a round dark head with one narrow **red slit** (~3.1 m up), a tall riveted front plate from head to knees, an open back (the weak side) with the loot sack; ~5.3 m to the shoulder spikes. Earlier DRAFT words: a big two-legged block with a glowing slit; one **piston arm** (the knocking ram) that pounds walls; a sack on its back like the Siphon. Its glow is **danger red `#FF3B2E`**, the only creature allowed that colour | Loop names v2 §2; Art grey box s0 (`PH_Knocker`, box 1.6 × 2 × 1.4 m, fists ±1.18 m; grows to ~5 m under size option B) |
| **Sound** (DRAFT hooks) | **Every step is a deep knock**: the sound is its warning, heard off-screen first. Its charge = the knock speeding up like an engine about to fail | Loop names v2 §2 |
| **On screen** | "Knocker"; the red spiked marker | UI HUD v1 §4 |

- **Model (12-03, not final):** the AI model route is being tested through production on the director's own Tripo Knocker (clean-up, Blender rig, animations, Unity check). The model pick is not final; the look rows above stand.

## 5b. The Deadblock (was the Seizer; giant rung; name DECIDED 12-03 of-gm-seizer-rename; look v1 DECIDED 12-03)
- **Director direction 12-03 (chat to GM): a three-meeting arc, not an end-of-side-1 boss.** (1) Met on exploration raids in the Wilds while too weak: leave it, or fight and die at once. (2) Later (GM: side 3), hunt it with gadgets made from its own drops, Bile Titan style. (3) Side 4: it comes with the raid, in the Vigil. Working-out PROPOSED in explore/GM - The Deadblock arc v01. **This replaces "a nest guard from the second nest on" (D17 B); size, look and name stay.** The built nest-2 Deadblock beat (~42 min) must move (Systems).
- **Decided (size card, option B, 2026-12-02):** a giant nest guard **from the second nest on**. The first nest keeps its herald Knocker.
- **Look: v1, the low crawler (DECIDED, director, 12-03):** a four-legged crawler like a dragon, with crab claws raised like a scorpion's. Art's refined sheet is on the board as of-art-seizer-v1-refined (still open): ~9 m long, back ~3.5 m high, claws raised to 8-10 m, ~5 m wide; the firebox door low in the chest (~2.3 m up), with a climb from the tail along the back of cylinder heads.
- **Shape (GM, Systems and Art agree):** 8-10 m tall, ~5 m wide, ~9 m long side-on; a walking engine block with a high hump of dead cylinder heads; never a cube. **GAP (12-03, not fixed):** "8-10 m tall" and "a high hump" were written for the old upright block. With v1 the 8-10 m is the raised claws and the back is ~3.5 m (Art's sheet). The engine-block lore (dead cylinder heads along the back) still fits. Art and Systems confirm when the refined sheet is decided.
- **Lore:**
  - a dead Ancient engine block the Siphons feed with stolen fire;
  - lying at the nest, it is the nest's heart, so the "missing beats" sound (P5-3) is this engine;
  - when it dies, the fed warmth stays as the Warm Crater (P5-2).
- **Game:**
  - it seizes buildings it grabs (they stop until it is driven off);
  - it is slow and heard first;
  - it smashes through building gaps;
  - its weak spot is the **firebox door**, at chest height or lower and the brightest thing on its body.
- **Name: "the Deadblock" is DECIDED** (director, of-gm-seizer-rename, 12-03): a dead Ancient engine block that walks. It replaces "the Seizer" (of-gm-names-4, 12-02), which no longer fit the crab-claw look. Its grab still **seizes** a face. Code names (`seizer_*`) are Home's.
- **Still PROPOSED:**
  - the violet firebox `#A86CFF` waits for the colours card (it changes art-colours).
- Full working page: `05b - Giant rung (PROPOSED).md`.

## 6. The nest: the Sump (Locked as a fight; name DECIDED 12-03)
- **Game (Locked):** a fight you choose from tier 1; very tough; the place you first learn the airstrike (rare and ultimate early). Once cleared, its crater becomes **the Warm Crater**: a new resource, likely a fuel beyond coal, in a later phase.
- **Lore (PROPOSED):** the Siphons' camp, built from what they stole, round a fire they have kept burning for generations. Their fires burned so long that **the ground under them holds the heat**: that is why a cleared nest becomes the Warm Crater (ch4 GAP 1).
- **Look (DRAFT, World environment §3b):** lanterns, patched tents on scrap, heat glow; reads at night.
- **Sound (PROPOSED hook):** the nest has its own small engine sound: a stolen, badly tuned engine missing beats, the opposite of your clean 1-3-4-2.
- **Name: the Sump** (DECIDED 12-03, of-gm-nest-name A). Where an engine's drained oil pools: the Siphons drain your fuel, and it runs down to them. On screen "Sump", "Sump cleared"; codex "The Sump". "Burrow" never goes on screen.

## 7. The Blow-by (Locked look): how they arrive
- The Cold Smoke leaking in, the way burnt gas leaks past piston rings. One dense dark rolling bank (A). Siphons and Glowplugs travel inside it.
- **The raid tell** (PROPOSED, ch1 GAP 7): the wind hushes on that side for 2–3 s; a gust lifts dust and loose frost; Siphon lanterns show and rattle in the fog; then the Blow-by roar. No birds.
- **On screen** (UI, locked HUD v1 §6): far = the Noise ring glows and the edge hazes; near = "H  To arms" in the prompt band; here = spiked markers. No wave words; a raid ends with "Quiet again".

## 8. Not in the game yet (DRAFT ideas, kept for later)
- **The Governors:** the Ancients' guardians, built to stop anyone over-revving the God Engines again; they wake as you do; friend or foe depends on how you burn (Lore v0 §3; Lore Bible §6). Not designed, no card. "Governor" stays with the crown (ch6 GAP 2, UI agrees), so the guardians need a new name if they come back.
- **The Faults:** a bestiary family named after engine failures (Knock, Misfire, Seizure, Backfire, Sludge) (Lore Bible §6). The Knocker already took "knock"; the rest are free for later enemies.
- **The Backdraught:** the final rush at the Awakening, the old smoke rolling back in (DRAFT name, Lore v0).

## 9. Art (2D)
- **Written:** `05 - Creatures and raiders - Art.md` + sheet v02 (Art Director, office/art 337d7a5).
- **Three silhouettes, confirmed:**
  - **Siphon** = tall hunch, lantern on a stalk; **A (DECIDED): a knuckle-walking gorilla hunch**;
  - **Glowplug** = flat arrow; **A (DECIDED): a low finned wolf with a plug head**;
  - **Knocker** = block; **A (DECIDED): one giant hammer arm**.
- **Raiders get no stripes** (Art rule, engine list L22, 12-03; PROPOSED in the book until confirmed: the stripe is the Master's).
- **Size ladder: DECIDED, option B** (director, size card, 2026-12-02): **Siphon 1.3 m < Master 1.8 m < Glowplug ~3 m long < Knocker ~5 m < Deadblock 8-10 m.** The old ladder (Glowplug 0.9 / Knocker 2.0) is replaced. Systems sets the toughness for each rung; Art updates the sheets. The shapes (hunch / arrow / block / hump) are unchanged.
- **One light each, one colour each:**
  - Siphon lantern amber `#FFB04A`;
  - Glowplug tell tip orange `#FF7040` (eyes dim ember `#B8452E`);
  - Knocker slit danger red `#FF3B2E`;
  - the Master's yellow `#F2B226` is never on an enemy.
- **PROPOSED (Art):**
  - at night nothing else in the world is amber, so a lantern always means a Siphon;
  - wall plates get 2 dent states for the Knocker's ram;
  - Art backs P5-2: the cleared nest shows heat the way the engine does (thawed ground, soft frost edge, no glow from below).
- **The nest look (DRAFT):**
  - by day, patched tents round a crater rim with a smoke column you can see from the court;
  - by night, a ring of lanterns;
  - scrap kit only, no Ancient shapes until GAP 3 is settled.
- My earlier brief is kept below for reference.

Art writes `05 - Creatures and raiders - Art.md` (notes to Art through the Office Lead); the Glowplug's is `05a - Glowplug - Art.md` (done).

GM brief for Art's page:
- **One line-up:** Siphon, Glowplug, Knocker and the Master side by side, same scale, with silhouettes that differ at a glance (see GAP 1).
- **The swarm at night:** a string of Siphon lanterns in the Blow-by.
- **The Knocker's piston arm** hitting a wall, three frames.
- **The nest:** day and night, and the Warm Crater after it's cleared.

## 10. Sound: pending
Sound writes `05 - Creatures and raiders - Sound.md`; the Glowplug's is `05a - Glowplug - Sound.md` (done). Hooks are in each entry above.

## 11. Cross-check asks
- **Systems (done, 2026-12-02):** rows right. The Knocker comes with the first nest: one herald Knocker guards it (your first sight of one); from 10 min after the nest is spotted a Knocker comes every 2nd raid, from 30 min every raid. Knocker hit tell 0.45 s wind-up; its pre-raid tell is 8 s (vs 5–7 s). Sound's 3-knock charge tell (~0.6 s): yes in principle, needs a Coder knob later. Siphons fight within 8 m and steal from belts, chests and the bar shelf. Nest: hp 45, gun ×0.2, spawns 3 Siphons every 10 s while hit; the next nest comes 15 min after a kill.
- **UI (done, 2026-12-02):** on-screen words: Siphon, Glowplug, Knocker, **nest** (never "burrow" on screen; **superseded 12-03: the nest is "Sump" on screen**, of-gm-nest-name), "H  To arms", "Quiet again", **"Get to / Hold the east seal"**, **"SEAL CRACKS"**.
- **Two reds, on purpose:** the Knocker's world glow is danger red `#FF3B2E` (Art); the HUD's enemy marker red `#E8553C` (Locked, all enemies) is a different red. They are two on purpose: one lives in the world, one on the HUD.

## 12. PROPOSED (new, for cards)
- **P5-1. Family rule "each name is an engine word for what it does to you"** (§2) as the naming rule for every future enemy.
- **P5-2. The nest's lore:** generations of stolen fire warmed the ground, so a cleared nest becomes the Warm Crater (§6).
- **P5-3. The nest's sound:** a stolen engine missing beats (§6).

## 13. GAPS
1. ~~Silhouettes clash~~. **Closed (Art confirms, sheet v02):** Loop names v2 now says "a hunched scrap thing with a lantern on a stalk". Was: The Siphon is "a low four-legged scrap critter" (Loop names v2) but a **tall capsule with a lantern stalk** in Art's grey box. The Glowplug brief says "Siphon = tall hunch; Glowplug = flat arrow". If the Siphon is low and four-legged, it reads like the Glowplug. Proposal: the Siphon is the **tall hunch** (grey box), the Glowplug the **flat arrow**, the Knocker the **block**. Art to confirm.
2. **The Siphon used to never attack** (sys-first-raid card); the locked numbers make it fight within 8 m. Old texts ("they grab and run") need the line "and they fight back when you come close".
3. **Who the Siphons are** (descendants of the Ancients, or made by the blast) is open (Lore v0). The Glowplugs and Knockers are "the Siphons' hounds" and "the Siphons' big ones", which says the Siphons make or keep them. Is that right?
4. ~~The nest has no engine-word name~~. **Closed: the Sump** (DECIDED 12-03).
5. ~~The Knocker's arrival~~. **Closed (Systems, the build):** it comes with the first nest (a herald Knocker), then every 2nd raid, then every raid. Loop names v2 "tier 1's second half" is old.
6. **An old concept file** (`Design - enemy concepts.md`) says "not like Factorio's biters (nests you clear out)". The locked nest overrides it; the file needs a STALE note.
7. **The raid banner text** ("RAID! 6 Siphons, south side") still sits in Loop names v2 and the Lexicon. UI's ruling: no banner, codex only.
