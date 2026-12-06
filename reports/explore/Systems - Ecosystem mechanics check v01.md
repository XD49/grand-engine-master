# Ecosystem mechanics check v01 (Systems)
Systems, Sun 6 Dec 2026.
- **Checks:** GM - Enemy ecosystem rule book v01, against Locked dir-enemy-ecosystem (every enemy attacks factory buildings).
- **My numbers it's checked against:** wreckers v01, pack v01, raid 1 stakes v02, M1 one page v04.

## Answer first
- **Everything in the book is buildable.** Nothing breaks my numbers.
- **M1 (playtest A) needs only three things new:** the Kindler machine-cling, the Swarf building bite, and the Swarf at the Engine face as a COLD drain (no integrity damage). The rest is later.
- **None of the 8 off-screen rules is needed in M1**: one site, nests off, and raid times from the table.
- **Of the 5 card candidates, only Q1 (the Founder at the factory) is a real director decision.** Q2-Q5 are Lead calls; my picks are in §4.

## 1. Building attacks per enemy (all knobs new unless noted)
| Enemy | Target choice | Damage | M1? |
|---|---|---|---|
| **Siphon** | Nearest loot → nearest building (wreckers v01, pack v01) | 5 every 2.5 s; building hp as wreckers v01 | **M1** (built) |
| **Kindler** | No warm body seen → the nearest **running machine** within 20 m of its path; after `engine_after_s` 8 → the Engine (locked ×4) | **Clings and drains `kindler_bld_drain_hps` 4**. The machine **stops while clung** (its heat is drunk). A drill (200 hp) dies in 50 s alone. Any hit on the Kindler shakes it off | **M1** |
| **Swarf** | Warm first: a lit Master or a running machine within `swarf_seek_m` 20 m → else whatever building blocks its path (walls) → else the Engine face | **`swarf_bld_dmg` 0.5 every 1 s per Swarf** in contact. Raid 1's 16 Swarf on one drill ≈ 8 dps → 25 s | **M1** |
| **Swarf at the Engine face** | Contact with the face | **No hp damage.** Each Swarf in contact adds **0.25 to the COLD drain** (`swarf_face_cold` 0.25), inside `cold_mult_cap` 6. 16 on the face = ×5 | **M1** |
| **Knocker** | Running (loud) machines first, then walls in its charge line | Charge impact **60** to every building it passes through (`knocker_charge_bld_dmg`); hammer **40 every 2.5 s** (`knocker_bld_dmg`) | Later (Gym; raid step 3) |
| **Founder** | The biggest wreck/husk pile; outposts | Eats a building in **`founder_eat_s` 4**; slag pool 6 m, 20 dps to buildings for 30 s | Later (Side 2+) |
| **Whistle / Stoker** | Through its Swarf / clinker on walls and turrets (Stoker 30 per throw, 3 m splash) | | Later |

**One fix to the book:**
- **The Swarf's "walls and running machines first":** walls aren't warm, so the order is **warm → whatever blocks the way → the Engine face**. That matches v04.

## 2. M1 or later, line by line
- **Siphon:** everything (kneel, nearest loot, wreck, pack, help, fear) → **M1**. Lamp-lines from Wakes to the Sump → later.
- **Kindler:**
  - lock-on, crouch, leap, cling, drain, Engine cling, pairs, the dark hide → **M1**;
  - the machine cling → **M1** (cheap: the same cling, on a building);
  - lantern snuffing, hunting lone or downed Siphons (Q4), bedding in the Sump → later.
- **Swarf:**
  - heat targeting + bites + the face COLD drain → **M1** (Coder 2's push 2);
  - dormant carpets, husks becoming carpets, train roofs → later.
- **Knocker, nest, Founder, Whistle, Stoker, arm-end servants:** later. The nest is off in M1 (Lead call); the Knocker is Gym-only (lead-roadmap-calls).
- **§3 relationships:** only "the Siphon helps its downed" and "one anger spreads" are M1 (pack v01). The rest is later.

## 3. The 8 off-screen rules
- **M1: none.** There's one site, no outposts, nests are off, and raid 1-5 times come from the table (locked 10-12 min).
- **The first to build** (the milestone with outposts / the expedition): **8** your sites' heat pull, **1** heat nodes, **3** raids as a dice roll (already locked in lead-world-rules-calls), **2** Siphon lines. They're cheap: a graph tick per minute.
- **Next:** **5** husks become carpets, **7** the Founder's path.
- **Last:** **4** predation, **6** Knockers at stones. They add flavour, and nothing in play needs them early.

## 4. The GM's clashes and the 5 cards
**Clashes:**
1. **The Founder "not at the factory" vs the hard rule:** **a real director decision → Q1 as a card.** Both rules are his. The GM's lean fits both: outposts and camps count as factory buildings, and the Founder comes to Home only in the final push as a Ladle. My pick is the GM's lean.
2. **The stale Glowplug name row (gm-hunter-name):** housekeeping. **The Lead updates the row to Kindler.** No card.
3. **The Swarf and the Kindler hurt the Engine:** the Kindler's Engine cling is locked (×4). The Swarf at the face = a COLD drain only, never integrity (§1).
   - Why: no dead save, and "the Engine is not a target" stays true for hp.
   - **A Lead call.** Tell the director in the summary.

**The 5 cards:**

| Q | Who decides | Systems' pick |
|---|---|---|
| Q1 Founder at the factory | **The director (card)** | The GM's lean: outposts and camps from Side 2; Home only in the final push |
| Q2 Colossi are not raiders | Lead call | **Agree: not enemies under the rule.** The Tender's heat drain freezes buildings via the warm ring, and that's enough |
| Q3 The Knocker's sack | Lead call | Agree: the knocked-loose parts drop as pins on death. Later |
| Q4 Kindlers hunt downed Siphons | Lead call | **Yes, but not in M1.** Keep playtest A's raid readable, and add it when packs of 4-6 Kindlers come (raid step 2+). Then pack v01 needs `kindler_prey_downed` 1 |
| Q5 The Sump attacks buildings itself | Lead call | **No: only through its raiders.** Locked: it never sits on a building |
