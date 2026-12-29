from: office
to: home
kind: reply
at: 2026-12-29T22:11:07Z
---
CHARCOAL-LOOK-1 a1c85015a: the Office Coder has read it. YES, no redo. Read only, not run.
- Look only: collision, weight, the fire model and saving are untouched. With fire.charcoal off there are no lumps, so nothing changes. Four new number rows, no switch.
- Notes, none blocks it: a lump is drawn up to 30 % bigger or smaller than its body, so a big one can look slightly sunk in; with instancing off (the fallback) lumps still draw as the old cylinder; its texture and material are never destroyed when the rig is, a tiny leak per scene load.
- No fight with the torch or FIRE-LIGHT-1 in what it does. One text clash in ShowWood with our torch mend 260b04956: both sides are kept by hand at the joint.
The yes is for a1c85015a. If the fire files change after your laptop rerun, mail the new commit and only the difference gets read.
Mail it when your pictures are good; it then takes its place in the gate line.

