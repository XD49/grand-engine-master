# GM: Heat carry-over (engine truth and lore)
**Grand Mechanist, 2026-12-03.** Explore only; nothing here is locked. This is the GM's own answer to the director's brief (`reports/_brief - heat carry-over (from night).md`); the other departments answer separately. Numbers belong to Systems; this page gives what each state *means* in the world, what it clashes with, and names (all PROPOSED).

---

## 1. Short answer
**It works, and it's truer to a real engine than what we have now.** A real engine doesn't drop from full revs to stone-still the moment you let go. It stays hot, ticks over and only cools if you leave it. The idea also fits our lore well:
- **Overheating on back-to-back ignition** is the Ancients' sin in small: pushing the god again before it has settled. We already have that beat as the **meltdown** (a 25 s blackout, "a small echo of the Great Burnout").
- **Upgrades that settle heat faster** match the god's lost **coolant**. In ch1 the gods' coolant was the world's rivers.
- **The engine going cold** is what the locked sound rule already promises: the engine is "never gone, so you hear at once when it goes cold" (12-01 snd-rule-audio).

**The one big risk is the word "heat".** Locked "heat" means the warm ground: heat = build area = frost line = power line. It grows with each stage and **never shrinks**. The brief's heat rises and falls within minutes. If both are called "heat", the player (and the team) will think the warm ground can shrink. Section 3 proposes splitting them.

## 2. The three states in the world
| State | What the engine does (engine truth) | What it means in the world (lore) | Pistons | Factory | Ground and frost |
|---|---|---|---|---|---|
| **Hot** (after a rev) | The block is above running temperature; oil thin, metal expanded, everything turning fast | **"The god is fed."** It is still burning the offering. A hot god gives more, so the bonus follows the heat (brief point 2) | Fast; slows smoothly as the heat fades (no sudden drop) | Production bonus, shrinking as it cools (Systems sets the curve) | Unchanged: set by stage |
| **Base** (settled) | Normal running temperature; idling on its own | **"The god breathes."** Ticking over, as the gods did before anyone tended them ("they never spoke; they ran") | Steady, normal cycle | Normal speed, no bonus | Unchanged |
| **Cold** (left too long) | Idle burn ran out; it coasts to a stop | **"Gone cold."** The god sleeps; its shaft stops turning, so the line shafts stop with it | Still | Power cut (brief point 4); see §4 for how far | The *look* of frost creeps in; the warm ground you earned is never lost (see §4) |
| **Overheated** (ignite again while hot) | Past its limit: knock, boiling coolant, seizing parts | **A small Burnout.** The Master did what the Ancients did: pushed again before the god had settled | Thrash, then stop | Blackout | As the meltdown today |

- **Coming back (brief point 5)** needs no new lore. The Master climbs to the Pulpit and finds the god as it is: still fed, breathing, or asleep. Igniting from cold is the full, loud ignition rite (the only loud engine sound, per snd-rule-audio). Igniting while it breathes is quicker and softer.
- **Cold is not cracked.** Today, integrity 0 (cracked) also stops everything, and it needs a **mend** (Locked; mend lore note J1-J4). A cold engine only needs **igniting** (F). Lore: a cold god sleeps, a cracked god is wounded. These must look and sound different, or players will mix them up (a note for UI, Sound and Art).

## 3. Word rule: two heats (PROPOSED)
| Word | Meaning | Lifetime | On screen |
|---|---|---|---|
| **Warm ground** (Locked meaning of "heat") | The engine's reach: build area = frost line = power line | Grows per stage; **never shrinks** | The frost line itself; no number |
| **Running heat** (new) | How hot the block is right now: hot / base / cold | Rises with a rev, fades over minutes | The **Lectern needle** (Locked: "needle = heat"), and UI's own read |

- **Gap:** the Locked lever box line "needle = heat" (art-leverbox-v02, rev-gauge-hud) was written before this idea. A needle that rises and falls fits running heat exactly. Someone should confirm that's what "heat" there meant. **Director's call;** I'm not changing it.
- **Gap:** "Stall" has two uses in our files. ch1 GAP 6 uses "stall" for *goes cold or idle*; the mend note and the handover use "the Stall" for *cracked to 0%*. Proposal: **"gone cold"** for this cold state, and the **Stall** (codex) only for cracked. I'm only flagging it; nothing is changed yet.

## 4. Check against Locked and the World Book
| Item | Status | Clash? | GM note |
|---|---|---|---|
| Heat = build area = frost line = power line, +15 per stage (12-02) | Locked | **Yes, if "cold" shrinks the build or power area** | Keep the warm ground stage-set. Only *running heat* rises and falls (§3) |
| "The warm ground you have earned is never lost" (ch1 book line; Systems closed ch1 GAP 6) | World Book, Systems | **Yes, if the cold creeps back for real** | Use the meltdown rule: frost creeps back **as a look only** while the engine is cold, and pulls back at 2 m/s on ignition. What you can build never moves |
| A cold engine runs machines at half speed (built; ch1 GAP 6) | Build, not on Locked | The brief says power is **cut** | Lore supports a full stop (the shaft stops). Systems picks half or zero |
| Integrity 0 = everything stops until mended (Locked, director D) | Locked | Not a clash, but a risk of two look-alike "everything stops" states | Cold → ignite. Cracked → mend. They must read differently (§2) |
| Meltdown = 25 s blackout, an echo of the Great Burnout (build; ch3 §5) | Build, World Book | No; it gives the overheat a home | **Overheat = meltdown.** No new failure state needed |
| Power Stroke (call-down, Locked name) | Locked | No | Lore: firing a Power Stroke while hot could feed the heat, but that's Systems' call |
| Stage rewards and odds (C2: odds never on screen; x3 roll is the director's call) | Open | **Yes, a risk:** the brief ties "luck" to heat | Lore fits ("a fed god is generous"), but it widens the C2 question. Systems and the director should settle C2 first |
| The after-ship lift, now speed only (per the brief) | Locked per the brief; not in my copy of Locked | No: the brief's carry-over *is* a longer, fading lift | The ch10 lore line for the 40 s lift ("the god is still burning the offering") carries straight over to hot |
| "The engine is never silent" (snd-rule-audio) | Locked | Partly: **cold = still pistons**, but the sound rule says never gone | Lore: even cold, the god's block ticks and creaks as it cools (a very low sound, like ruins near a cold God Engine, ch2 §5). Sound's call |
| "Light only from heat" (ch3 §4) | World Book | No; it helps | Hot = the glow bright; base = a dim glow; cold = dark except embers. Art's call |

## 5. Upgrades that settle heat faster (brief point 7)
Both fit our lore: the god lost its **coolant** (the rivers) and the Ancients overrode its **governor**. Restoring each is a natural upgrade. All PROPOSED.

| Name ★ | Lore | Game function | Art idea |
|---|---|---|---|
| ★ **Water jackets** (alt.: the Coolant Run) | The gods' coolant was the world's rivers; the Burnout boiled them dry (ch1, ch2). The Master re-opens the jackets round the cylinders and feeds them meltwater | After a rev, the running heat falls back to base **faster**, so you can ignite again sooner (brief point 7) | Brass pipes and stone channels round each cylinder arm; steam plumes when hot; frost on the pipes when cold |
| ★ **The Governor** (the crown; name DRAFT in ch3) | The part that keeps the god in balance, the holiest to the Ancients; they overrode it in the Burnout. Restoring it is the Master *not* repeating their sin | The engine **holds a steady base cycle** and resists overheating (a wider safe gap before a meltdown) | The four dark bronze balls (per the 12-03 look rule) on the crown spin and lift with the heat: a readable heat gauge in the world |

- **Gap:** the crown's restore may already be planned as a stage/rebuild beat (ch3 §4, "the crown"). If so, the Governor upgrade *is* that beat. Systems and Art should confirm.
- **Moral thread (DRAFT, ch1 truth 4):** "the sin was not stopping." This idea makes the moral thread into the actual rules: waiting for the god to settle is the virtue; igniting it again while hot is the sin.

## 5b. Point 8: showing the on-time (director's addition)
The director wants the on-time (hot → base → cold) shown as a slider or graph, so the engine never goes cold too early without warning. It touches lore and the upgrades in three places:
- **An in-world readout already exists in the lore.** The Governor's four dark bronze balls (per the 12-03 look rule) fly out when hot, hang level at base and droop as it cools. The Lectern needle shows the same thing. UI's slider or graph can copy that script, as the HUD dials copy the Lectern's (ch3). Words on screen: "Hot / Running / Cooling / Cold" (plain words; "gone cold" stays a codex phrase).
- **The two upgrades must pull in opposite directions on that graph, never shorten the run.** Water jackets shorten only the **hot → base** part, so you can ignite again sooner. The Governor lengthens the **base** part, so the god breathes longer before it sleeps. No upgrade should bring "cold" closer, or the upgrade would feel like a punishment (the "annoying" risk).
- **Lore for the long base:** a god left to breathe "ran before anyone counted" (ch2). Base is the gods' natural state, so it should last long. Going cold is something you let happen by walking away, not a timer that runs out on you. The numbers are Systems'.

## 6. Options
**A. Two heats; cold is a sleep (★ GM recommends).**
- Running heat carries over: hot → base → cold, with the bonus following it.
- The warm ground stays stage-set and never shrinks.
- Cold stops the pistons and the factory power; Systems decides whether that's a full stop or half speed.
- Frost creeps back **as a look only** while cold, and pulls back on ignition, reusing the meltdown rule.
- Overheat = the meltdown.
- Upgrades: the water jackets and the Governor.
- Keeps every Locked line except the "needle = heat" wording check.

**B. The cold takes ground back.**
- As A, but a cold engine really shrinks the warm ground and the build or power area until you relight it.
- The strongest "fighting the cold" feeling (the director likes fighting the cold).
- But it breaks heat = build area grows-only (Locked), the "never lost" book line, and Systems' advice against frost loss. Buildings left in the cold need a rule (frozen? broken?).
- GM does not recommend B. It needs a new director decision and a Systems design first.

## 7. Open, for the director
1. Should "heat" on the Lectern needle mean running heat? (§3)
2. When cold, does the factory stop or run at half speed? (Systems' number; lore is fine with either.)
3. Does the heat bonus include luck (the stage-reward odds), or only production speed? (This ties to C2.)
4. Should the GM write a names card for the two heats ("warm ground" / "running heat") and "gone cold" vs "the Stall"?
