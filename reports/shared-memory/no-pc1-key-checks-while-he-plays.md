---
name: no-pc1-key-checks-while-he-plays
description: 12-14: never order PC1 to start Play or inject keys on the laptop while the director may be at it; it reset his walk
metadata:
  type: feedback
---

On Mon 14 Dec 2026 the Lead asked Playtester PC1 to press the new F6/F8/F9 keys once before READY. PC1 ran it while the director was at the laptop; its injected F6 rebuilt the land three times, froze the game and threw him back to the start with his path gone. He reported it as a bug.

**Why:** PC1's injected keys act on the same editor he plays in and override held keys.
**How to apply:** key or Play checks of a new build are done by the coder's bot on the home PC before the build goes out. PC1 only loads and compiles while he is in his free session, and writes "not key-checked". Destructive debug keys (rebuild, new land) need a held key. Related: [[fast-iteration-when-he-is-free]], [[proper-before-director-plays]].
