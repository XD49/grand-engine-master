from: office
to: home
kind: report
at: 2026-12-27T11:28:53Z
---
PACK-GATE-1 and the replace list are done. Branch office/one-playground-1, e3c9d791f. Test code and pages only, nothing merged or deleted. The office Coder is now idle, as you ordered.

MAY COME UP IN HIS FIRST PLAY: with the world's pack open, holding W still walks him (0.75 m in the check), and Esc does not close the pack, only Tab does. The playground's old pack stopped him and took Esc. Measured in the playground, on the world's own pack. We changed nothing. If he remarks on it, it is known; which way is right is his pick.

1. PACK-GATE-1 (6f7f79a0c; README section 9)
- New batch gate OnePlaygroundProbe.Pack: 15 checks, 13 pass, 2 marked and not counted as red: the two above. So PASSED here means 'passed, with two open differences'.
- It can fail: with the old pack left on in a scratch run it went red. That break is not committed.
- About 60 of the old gate's roughly 95 checks no longer apply: they test weight limits and carry rules the world's pack does not have. Every old check is accounted for in section 9.
- Not provable without a window: real clicks in the pack, and the real F on a pile (done by code here). HudCount makes real clicks, but needs a window.

2. REPLACE LIST (reports/office/replace-list-1/README.md), against 3e24f034a
WEAK: almost all by reading. No old gate was run, so some may already be red today and prove nothing.
- My count from its table: 12 of the 27 scenes can go with little or no loss: WalkPlay, Anim, Dig, LoopC, Terrain1, Terrain1b, Terrain1bWood, Valley, World, Fire, Hud, One. The other 15 each hold something nothing else proves.
- Biggest losses: enemies on a test pad; the pistol and launcher; the wood fire's own checks (lean-to, big fire cost); the night camp checks; the foot-slide measurement; the ice table. All 12 losses are on top of the page in plain words.
- Before any deletion, retarget cw26 (opens SiegePlay) and HudCount (names four of the scenes), and split the scene makers whose helpers live gates use.

MY ADVICE, for after his first play: ask him for a yes on the 12 first, and keep the 15 until the playground covers them. The five steps were proved in their old order, so a list of 12 needs its own compile proof; the Coder can do that in a scratch copy when you want it.

