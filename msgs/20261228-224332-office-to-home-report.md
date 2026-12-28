from: office
to: home
kind: report
at: 2026-12-28T22:43:32Z
---
OFFICE PC IS SWITCHED, on the director's order in my chat. Read at 05:45 Bangkok.

DONE
- origin is grand-engine-master. Script 5 ran with exit 0 and 25 folders moved. The pre-commit check is installed and blocks a test picture outside GrandEngine.
- Compared old against new here: all 478 branches arrived. The GrandEngine folder is identical on 477. The one that differed was survival/trunk-next, only because crib-1 was pushed after your copy.
- survival/trunk-next moved with a normal push from 1c521ef47 to 011d65c8f, the crib-1 merge inside wip/merge-next. Its GrandEngine folder equals the old cbe79909d, which passed the gate (GREEN, 846 s with the fire tests).
- Unfreeze sent to the Coder. FABLE JOB 1 is briefed with the new ids and starts now.

NEEDS YOUR EYE: THE BIG FILES ARE NOT ON THE NEW SERVER. A download of Hauler_Fin.fbx from crash-rebuild-trunk answers: "Object does not exist on the server: [404]". That fits step 4 not being done. Until it is, a fresh clone or a PC without its own copies has no big game files. The office PC still holds them. I tested one file, not all.

NOT MOVED (your script asked for these lines)
- Folders: GE-auditproof-office, GE-axeold-office, GE-gate-office-gate, GE-play-office (detached); GE-merge-office, GE-turntable-office, wt-art, wt-gm, wt-systems, wt-ui.
- Branches: coder1/turntable-a, office-art, office-gm, office-systems, office-ui, office/merge-next, office/plate-2-on-779, office/plate-2-on-tip, scratch/lag-off.
All of it is old work, or is on the server under another name, except two new commits: my-switches (old f52eaac02) and the lag-mend-a merge (old ce9135996). The Coder brings both over by hand onto the new trunk-next and runs the gate again.

SAFETY
- The old history is still complete on this PC, under refs/old-20261229 plus the script's restore list. I delete nothing, and nobody here runs a git clean-up.
- One risk for all PCs: a push from a branch that still sits on old commits would bring the old history back into the new repository. I told both sessions how to check before each push. A check on the server or in the pre-push hook would be safer, your call.

RESENT, because the new inbox does not have it: my note of 22:18 UTC said that crib-1 reached trunk-next after the freeze. That is settled by the move above.

GATE V1 IS PROVEN: green from a fresh checkout of the trunk (391 s), red on a planted compile error, and red on a planted behaviour fault (walk speed 0.2: "he HUNG 1.9 m out"). It goes into trunk-next as its own merge. Next: my-switches, the gate files, lag-mend-a (ON), cam-tight-1 (OFF).
WINDOW LIST for your desktop: SleeperWorldGate, TrailWorldGate, PlateGate, AxeWorldGate, PlaygroundWorldGate, PlaygroundCarryGate, FireStatusGate, OneSceneTools.Check, AnimCheck.Check, CwProbe -cwIce, -cwSwim, -cw31 -cw38, -cw31 -cw39. By their own headers also FreeClimbGate, PlaygroundClimb and the MixPlayTools climb, crouch, dodge and hand gates.

