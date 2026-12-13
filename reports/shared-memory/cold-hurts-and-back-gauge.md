---
name: cold-hurts-and-back-gauge
description: "12-12 director mostly agrees with the cold-hurts sketch; wants warmth clearly readable as a bar/gauge, maybe on the character's back; exploring options"
metadata:
  type: project
---

Sat 12 Dec 2026 ~18:30. Coder 3's cold-hurts sketch (hidden warmth 0-100 driven by "feels like", warming 3x faster than cooling, stages cold/shivering/freezing/collapse; notes file Coder3-cold-hurts-sketch.md) was presented.

Director: "I agree mostly." But he wants to SEE the cold meter easily: the frost overlay is nice, yet there should be a bar or gauge that reads clearly, "maybe it's on our back? Can we explore this?"

This relaxes [[no-comic-gauges]] for the player's own body state: the rejected thing was a comic dial with a needle on a machine; a clear diegetic meter on the character is wanted.

Lead mock-up sent: ArtSource/Board/Reference/_src/cold_gauge/cold_gauge_options_v01.png (A spine bar segments, B heater core glow, C ring arc, D frost only). Lead's pick: A + frost overlay kept; warm orange is allowed because warmth = fire colour ([[washed-out-look]]). Waiting for his pick. Still open from the sketch: death rule (Lead: respawn at camp, carried things dropped where you fell), go-ahead for test scene Survival_Cold1, Lead's change (calm-day walking holds warmth steady).

Related: [[survive-one-night-goal]], [[modular-character-equipment]], [[dark-world-light-is-the-tool]].

**Decision ~18:40:** "Let's try without any gauge first. Only cold overlay. And see how it felt." Back meter PARKED (not rejected). COLD-1 build approved by that: Coder 3, survival/cold-1, scene Survival_Cold1, before CUT-1. Lead's calm-day change included. Death = placeholder (wake at camp fire, warmth 30, carried things dropped where you fell) until he rules.

**Director played Survival_Cold1 (12-12 ~20:00, home PC):** "I think the looks is right" (night step C in play). Likes the shake. Ice overlay needs new artwork. Key design point from him: two things must read SEPARATELY: (1) how cold this place is (instant feedback on entering a colder area, like Subnautica depth) and (2) how close I am to dying (a different gauge). Asked the Lead which signal carries which. Lead's proposal (NOT yet approved): frost/breath/air = the place ("feels like", reacts in 1-2 s, thin rim only); body = you (shake, stumble, colour drain, and the back spine bar as the exact read). Other notes: flashlight cone wider + follow crosshair up/down; lighthouse cone vanishes when it shines at you (fog rendering) but he wants that scene later: a giant enemy locking a spotlight on you; uphill walking slows a little too much.

**DECIDED Sun 13 Dec 2026 ~01:50 (sheet ArtSource/Board/Cold/body_state_v01.png):** frost on the body ALWAYS, whatever UI is chosen. He likes A (gauge glass in the pack tank) and D (edge body figure). Try **A + F first** (A = pack glass; F = body frost always + the edge mark only near death); if that fails, **D + F** later. Lead's caution told to him: A is the option closest to Dead Space, so it must be one plain tube, no segments. Briefed to Coder 3 as the last cold-1 item, grey-box.

**13 Dec, played Survival_Cold1 (cold-1 e3efee8c) on the laptop:** "The rest is nice, overall okay for now" (torch, rays, pack tube, overlay). Two faults: (1) body frost: timing is right as a signal, but it looks like a noise overlay; he wants real textures or models on the player (Art briefed: rime texture set + growth mask + mockup sheet). (2) lighthouse beam pops in and out far away, even when only turning the camera; wants a fade-in transition, no clipping, and light visible from further if possible (Coder 3). Also: Ctrl+O is Unity's open-scene shortcut; scene keys must avoid editor shortcuts (plain keys, no Ctrl).
- Same play, his follow-up: overlay softness NOT judged (Ctrl+O clash kept him from switching); the overlay looks a bit better with more particles but the final overlay is not approved yet. Pack tube (he did not know the name; call it "the warmth tube on the back"): seen, works for now, visual still needs work. Flashlight (say "flashlight", not "torch"): cone is small and feels claustrophobic, which may be the right feeling; approved as it is for now.
- 13 Dec evening, body frost sheets (ArtSource/Characters/Frost/v01, v02): director on v02: "Art is on the right direction. I think the 60% look is the maximum we could have." = surface rime that follows the body is right; the end state is v02's 60 % (about 40 % cover), never a white body. Lead's own open fault: 5-10 cm patches read as camouflage (v03 asked: fine grain, settle by shape).
- **Body frost DECIDED 13 Dec:** "I like first pass. And make 60% the cap. The rest can follow your comment, slowly readable since 10%." = v01 crisp patch look (ArtSource/Characters/Frost/v01 textures), coldest state = v01's 60 % panel (FMAX 0.60, about 68 % cover), frost readable from 10 % and building steadily. The Lead's softer v02/v03 were the wrong way (he prefers the crisp crust). Art makes v05 remap sheet + recipe, then Coder 3 puts it into Cold1.
- 13 Dec, on the v05 frost sheet: "Just have it as it is for now. We need to design the new character anyway so we fine tune it then." = build v05 once, no more frost polish rounds; a NEW CHARACTER DESIGN is coming (not started, no brief), frost and the warmth tube visual get tuned with it.
