---
name: park-12-06-afternoon
description: State on Sun 6 Dec 2026 ~14:35 - no pause; background mode from 16:00; who has which job; what waits on the director
metadata:
  type: project
---

Sun 6 Dec 2026 ~14:35. The planned pause was CANCELLED: home chats work in the background from 16:00 under the quiet rules in [[home-pc-shared-background]] (no bot/Play-mode runs, no sound, no heavy CPU on the home PC; tests go to Playtester PC1).

**Jobs out (un-parked 14:30):** Coder 1 (branch coder1/m0-2-rest: reach check on window puts, bot baseline before 16:00 or PC1, lean HUD with ring colours, 1.0 min bot meltdown, then M1-04); Systems ("M1 on one page" v02: COLD timer, going dark, heat = build area, first-timer raid-1 maths); Art Director (Swarf target v02 for 150-400 tris); Coder 2 on the laptop (M1-P1 stress test, 3 Gym fixes, M0-3). GM and Level Designer have no job (director told).

**Lead art:** Siphon v03, Kindler rig v01, Swarf too heavy: see [[art-method-rigid-machines]].

**Waits on the director:** board cards `ui-rev-screen-v02` and `snd-m1-picks`; the look of Siphon / Kindler / Swarf (not judged).

**Owed by the Lead:** review + merge coder branches after PC1 QA; roadmap page section 9 still shows the six leans as open (they are locked); reviews of Systems retune v02, UI Windows after v01, Level report; the office Lead's Tripo process mail.

**UPDATE 15:00 (Sun 6 Dec):** main a1897b48. Director locked the "scope style" in chat (row in reports/Studio - Locked.md: one glow colour = the UI's bluish white, no text, iron bezel + rivets, needles stay; first use = revving band + map only). UI delivered Revving screen v03 + Map scope v01; card `ui-rev-screen-v03` is open (b / a / taller band / revise), v02 closed. Open cards now: ui-rev-screen-v03, snd-m1-picks, lead-enemy-look-v01, systems-cold-shrink. Still waiting: PC1 QA of coder1/m0-2-rest 6cf99d7d then coder1/m1-cold-rules 4bca120e (merge only on pass); Coder 2 not yet told that M1-08 cling must set EngineCore.Clings; three old Unity editors still open (asked the director, no answer); from 16:00 Arm uses the PC ([[home-pc-shared-background]]). Board live version 1796543750-aa0b.

**UPDATE 15:40 (Sun 6 Dec, real clock) - state at the handoff. This replaces the 15:00 lists above.**
- **main** 8975c316. Merged today after PC1 passes: coder1/m0-2-rest + coder1/m1-cold-rules (5e6317fe). Old Unity editors are closed.
- **Board:** live version 1796545692-142f. ONE open card: `snd-m1-hits-v02` (ok / armour_more / weak_more / own); on the answer, tell Sound to cut the hit game files. Everything else is decided and in reports/Studio - Locked.md (rev screen v04 = T1 three scopes; Master look A; enemy looks + attacks; cold shrink + warm ring numbers; sound picks gun B / Kindler death B / build A).
- **PC1 QA queue, in order (merge only on a pass + my own diff review):** 1 coder2/stress-test 16edc177; 2 coder1/m1-warm-ring 2b650f66 (uncompiled; needs the scripted go-cold proof run); 3 coder2/drill-fixes bc53ed85; 4 coder1/rev-screen 78fa0624 (uncompiled; 9 screenshots, I compare them with reports/explore/ui/UI - Revving screen build sheet v01); 5 coder2/m0-3 a756c6c4 (gun/Power Stroke as host commands; hit stop is now a view-only flash + camera kick with no time freeze: the director should judge that feel when he plays; no lock on hit stop exists).
- **Coders next:** Coder 1 imports ArtSource/Sound/M1Set build_a_* WAVs. Coder 2: M1-08 Kindler cling (must set EngineCore.Clings, follow lead-enemy-attacks-v01; imports gun + Kindler WAVs).
- **Home PC from 16:00:** Arm uses it for Ableton. No Unity, no Blender renders, no sound, no heavy CPU here; compiles and tests go to PC1; cloud (Tripo), writing and git are fine.
- **Lead art, waits for a free PC slot (needs Blender check renders):** Master rig from ArtSource/Creatures/Master/tripo_v01 (9 parts, 6,016 tris; legs to a true 1.8 m, elbow/knee cuts, coat skirt as rigid flaps, one atlas, walk/run/crank, FBX to the Coder); Siphons sink into the ground in third person + kneel leg crossing; Kindler run polish + fin-tip glow; Swarf to ~300 tris + spin rig.
- **Owed by the Lead:** line-by-line review of Systems M1 on one page v03 and M1-11 no gifts v01; the Roadmap page still shows old open leans (needs today's decisions); Level report; the office Lead's Tripo mail.
- **Quiet for tokens (director told, no objection):** UI, Systems, Art Director, GM, Level Designer; Sound until the hits answer. Weekly tokens were 44% used at 24% of the week (14:32): over pace.
