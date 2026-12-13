---
name: proper-before-director-plays
description: "12-11 feedback: do not hand the director a scene to judge until it is proper; the Lead gates it first (works, readable, known bugs fixed)"
metadata:
  type: feedback
---

Do not ask the director to playtest a scene while basic things block the judgement. The Lead gates every scene first and only then says "ready to judge".

**Why:** Fri 11 Dec 2026, Survival_Fire and Survival_One on the laptop: he could tend the fire only with wood, the shovel did not work in the fire scene, the snow was too pixelated to see where it was, walking was slow with no visible sink, a red screen was unexplained. His words: "there are many things blocking me judging the fire... maybe you can make it proper first before let me judge again." The Lead (me) had passed scenes on the coders' own checks and stills without a full play-through. That was my miss.

**How to apply:** before telling him a scene is ready: (1) a coder records an unedited play-through video of the whole intended loop with the real keys, and the Lead watches all of it; (2) every tool the scene shows on screen works in that scene; (3) what the rules do is visible (sink, depth, wind, why something failed); (4) known cons are fixed or stated as "ignore this"; (5) give him a short what-to-do / what-to-judge / what-to-ignore list ([[dig-feedback-12-10]]). Passing tests and a scripted check are not this gate. Related: [[always-frank]], [[first-30-minutes-plan]].

**13 Dec, director approved ("agree with the check proposal") after asking why loading takes so long:** when the exact sha passed suite + gates on the home PC, PC1 only loads it, checks compile + a clean start, and says READY. The full repeat on PC1 runs later while he is not waiting, and always before a real merge. The Lead still views stills and numbers first. **Why:** the repeat cost him 15-20 min per build and rarely finds anything. **How to apply:** write "home run clean" in the PC1 load message only when that is true for that sha.

**13 Dec evening, director set the line (his words):** "when you handing me a build and I call it too easy or unfair.. that is because that is my job to judge it.. I want you to make sure to not handing me a bug or build that doesnt work as the function I ask for." **How to apply:** the Lead's gate = no bugs + every function he asked for is in and works as asked. It is NOT a gate on fun, hardness or fairness; "too easy" from him is the process working, not a Lead failure. See [[bots-check-bugs-only]].

**13 Dec late, director ("since we only change abit.. do we really have to check every gate?"):** size the check to the change. A small change (a few numbers, one rule) = compile + the tests of that rule + a 60 s start. The full gate chain is for a trunk merge or a build that touches many systems. The Lead had made him wait over an hour of gate reruns for a cold-number change.
