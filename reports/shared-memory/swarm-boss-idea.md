---
name: swarm-boss-idea
description: 12-09 director idea, not decided - boss made of many small pieces that form a shape (snake), scatter to attack, re-form; shoot pieces and it shrinks
metadata:
  type: project
---

Director, Wed 9 Dec 2026 ~22:10, an idea to keep for the enemy ecosystem talk ([[enemy-ai-method]]), not approved, nothing to build yet.

Boss made of many small pieces, procedurally animated: the pieces come together into a shape such as a snake, spread out when it attacks, then come back and re-form. The player kills it by shooting individual pieces; the shape gets smaller and dies at the end.

Lead's view given: feasible and a good fit (rigid pieces = [[art-method-rigid-machines]], one small model reused, no skeleton; fits [[systemic-game]]). Cheap way: pieces follow slots along a moving spine path; scatter = release slots, re-form = seek slots. Risks: aiming at small pieces in fog with the current gun, and the end fight turning into a chore when few pieces are left. Suggested first test: a 30-piece bench snake.

**How to apply:** bring it up when the enemy redesign starts; do not brief it before then.

**Second idea, same evening (22:40), not decided:** a combiner boss: five separate enemies that walk in on their own and lock together into one giant (he showed a toy combining robot as the principle only; our own design, our own look). Lead's view: feasible with code animation because parts are rigid: each unit has a "docked" pose and a socket on the giant; combining = move to socket + fold. The hard and costly part is the GIANT's walking and attacks (needs leg IK and weight), not the combining. Strong rule it gives: kill units before they meet and the giant is weaker or never forms. Needs designed art (units must read as both a creature and a limb), so it is an art job first.

**Refinement 22:50:** he wants the pieces to FLOW like a fluid or boids particles while still holding the snake shape (not pieces locked in fixed slots). Lead's answer: yes: flocking rules (keep apart, match neighbours, stay together) plus a pull toward a moving tube along the spine and a push along its length, so pieces stream through the body like a school of fish in the shape of a snake. One "tightness" value: high = solid snake, low = cloud; attack = drop tightness. Hits: pieces shot leave gaps the flow closes, body gets thinner/shorter.
