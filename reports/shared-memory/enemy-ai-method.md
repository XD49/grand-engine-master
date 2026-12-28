---
name: enemy-ai-method
description: "12-09 director - enemy AI will be built on weighed hidden drives (The Forest logic, not fear/anger), but only after the whole enemy ecosystem + story motive is designed; ranger idea liked, not locked"
metadata:
  node_type: memory
  type: project
  originSessionId: fbdc3e53-c488-491d-a4bb-0098d222fd33
  modified: 2026-12-09T11:49:25.859Z
---

Director, Wed 9 Dec 2026 ~21:00, after the Lead's research on The Forest's enemy AI and a "ranger" proposal (patrolling heat seeker that notices, weighs, calls a pack; killing it in time prevents that night's raid).

**Decided as the METHOD:** "this will be the method that we are going to build the AI": enemies act from a few hidden values weighed against each other, so behaviour reads as intent, not script. The complexity of the ranger proposal "matched what I want".

**Not decided / his corrections:**
- The values are NOT fear and anger. Machines do not fear a robot corpse. Same logic, different drives that fit what these machines are and want.
- Before designing any of it we go back to the big picture: the motive of the AI and the world, tied to the story. "We have to think of the whole ecosystem of the enemy first."
- Spawning needs no visible nests (the player has no map): a spawn rule tied to progression is fine.
- Do the redesign only when we agree it is the next thing. Do not start it on our own.

**Why:** his standing objective is that everything an enemy does makes sense and has character ([[first-minutes-zero-start]], [[enemy-must-be-aggressive]], [[enemy-redo]], [[two-sides-war]], [[systemic-game]]).

**How to apply:** when the enemy redesign comes up, start from the ecosystem and motives (who they are, what each wants, how they relate to each other and to the story), then pick the drives, then behaviours. Bring it with pictures. Until then only fix what is broken in the current raid (12-09: raiders arrive in a single line, overlap each other, and the attack animation flips the body; fix job RAID-FIX-1). Research summary is in the session log of 2026-12-09 (scout "report back" in The Forest is folklore, not documented).

**28 Dec (director, before approving the spawn distance rule), verbatim:** "before build it.. I think the enemy spawn and have it own behaviour.. now all come to us.. but some just to what they need to do.. patrol or walk to fire and observe fire.. and if they see us they try to kill us". So: machines in the wild have their own job (patrol a route, walk to a fire and observe it) and attack only once they SEE him. Not all home in on the player. Lead proposed three jobs (patrol, fire watcher, hunter for raids only) + sight rule; NOT approved, NOT built. Spawn distance rule (60-120 m appear, 150 m remove, picture reports/lead/spawn-rule/spawn_rule_v1.png) waits on this.

**28 Dec DECIDED (director):** "I think just have them come as it's own behaviour.. and let the player choose if they want to fight or not". Lead reading: machines do their job (patrol route, walk to a fire and watch, then leave; never put the fire out), attack only on sight, so he chooses to fight or slip away. Ordered as OWN-JOB-1 from Coder 3 with the spawn distance rule (60-120 appear, 150 remove) and stand-in sight numbers; raid hunters unchanged. Not played yet.

**28 Dec (director), on the fire watcher:** "the enemy check the fire and check area around it.. like curious and looking around .. curious of what happen". So it walks up to the fire, looks, then searches points around it and looks about; not a stand-off watcher. Sent to Coder 3 as a change to OWN-JOB-1.

**28 Dec DECIDED (director):** "yes at curious search at the gunshot spot". A machine drawn by a shot searches around that spot the same curious way as at a fire. Added to OWN-JOB-1 as a second commit.

**28 Dec DECIDED (director):** "should it be that it is a search behaviour.. and we code where we have this search behaviour... which currently it is at the fire, at the gunshot... we might have other in the future". ONE search behaviour; sources in the world raise a point of interest that triggers it (today fire + gunshot). New sources later = a few lines at the source. Sent to Coder 3. Fits [[systemic-game]].

**28 Dec (director):** "I think every enemy should have a behaviour specialize for their behaviour.. some will try to eat the fire or something.. like a collosus". Rule: every enemy type has its own signature behaviour on top of the shared base (jobs, sight, one search behaviour). Example of his: a colossus that eats fire. Lead proposed base + one signature per type, signatures designed with the enemy redo, nothing ordered. Note: fire-eater differs from the rejected 12-08 Drinker because losing the fire at night is real loss.

**28 Dec DECIDED (director):** signature behaviours per enemy type are designed "After this play" (of OWN-JOB-1), not now. Do not start them before he has played the base behaviour.

**28 Dec DECIDED (director, "Yes, add more"):** later patrol visits still bring new machines even though none are removed; each visit brings 3, cap 6 alive (patrol.alive_max, Lead stand-in). Sent to Coder 3.

**28 Dec (director, after play on fb8bc17c5):** "the enemy walked right through the snow... I think the enemy need to path find and sink in snow the same as player... so every thing slow movement player have enemy should have something similar". RULE: every slow-movement rule the player has, enemies have too (snow depth, sinking, slope, snow solids), and their way-finding costs it. Ordered as ENEMY-GROUND-1 from Coder 3 after HULL-SOLID-1. He had not yet seen the own-job behaviour when he said this.

**28 Dec DECIDED (director):** "yes machine go round banks for now". Banks near the hull fire stay open to them so they can reach him (Lead condition).

**28 Dec DECIDED (director):** "partrl can be more than six.. if it spawn quite far then lets do around 9 first" -> patrol.alive_max 9 (stand-in), on condition that machines appear far from him; Coder 3 reports the spawn distances.
