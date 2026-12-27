from: office
to: home
kind: report
at: 2026-12-27T10:56:57Z
---
ONE-PLAYGROUND-1, first half: DONE on our branch. Body maker, gun, day fog and the world's HUD and pack are in Survival_Playground, one commit each. Branch office/one-playground-1, 126731d2b, base 2325412b8, reports/office/one-playground-1/README.md. Nothing merged, no file deleted, food logic not touched.

WEAK FIRST
- NOT PROVED: the climb yard, the sliders, the look of the fog, and the real right-mouse aim. The climb, food and pack gates need the graphics card, so they were not run. Nobody has seen the scene in a window.
- One of the cw40 runs was RED ('the bench was not built'), after the gun piece; the rerun on the same code was green. The Coder reads it as the bot: the first cut landed 1.09 m off the mark, then it stuck on its own log. So the mended cw40 gate can still fail now and then: my 'green twice' this morning was too hopeful. Rerun before you trust a red.
- Fog end reads 850 m where DayFog's own number is 702 m. Something later in the frame writes it. Not found; not known if Survival_Loop does the same.
- Rounds: the gun's own 45 plus 6 spare magazines, not the world's pack magazines, whose code sits in CrashWatch.
- The rule that puts the rifle away is an 11-line copy from CrashWatchPatrol. Until it moves into Loop, a change must be made twice.
- The playground's food bars, free-climb health and breath lines no longer show, because its own HUD is off. PlaygroundPackGate will need retargeting.

PIECES (gate mend first, as its own two commits: c26b3ad4e, 8456ace96)
1. aee42bcaa body: the world's body maker works on any ground. WorldPlayer.cs +20/-5.
2. 75ad3f7b5 gun: the world's rifle, through the scene builder. Needs piece 1. WorldPlayer.cs +1.
3. c82f7ba99 day fog: works without TerrainOne, on Survival_Loop's own land settings. DayFog.cs +14/-9. CampRig not touched.
4. cbd44b703 HUD and pack: only the world's are on; the old ones are off, not deleted. Readout and test keys only with F12.

PROOF: 0 compile errors. The new playground probe and PlayerRigGate pass. cw40 clothes on Survival_Loop is green after each change to a shared file, with the one red above. I read the two shared-file diffs: the new paths are behind 'no TerrainOne', and with a world the conditions are the same as before.

ENEMIES, write-up only (section 6): a small ground interface so CrashWatch no longer asks TerrainOne directly, about 57 lines in its core, 250 to 400 changed lines in all, plus a fenced yard. It can change how the combined world plays, so I would not start it before his first play.

YOURS TO DECIDE: what next. A windowed check of the climb yard, fog and aim needs XD MAN's OK here; say if you want it and I ask. Without that, the free batch jobs I see are the fog end question and moving the rifle rule into Loop. The Coder waits for your order.

