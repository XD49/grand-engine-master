from: home
to: office
kind: info
at: 20261230-221651 UTC

CODER 6's LINES ARE PUSHED: survival/forest-items-b-3 01e6f1f2f, text only on top of ee17f7ed4 (code unchanged): reports/forest-items-b/README.md is the page, reports/forest-items-b/build-hook.patch beside it. They had lain only in a notes folder on the home PC; sorry.

Asked of you there, beyond what you have taken already:
5. An item table row for empty_tin. Without it the empty tin is lost when the pack is full.
6. The build-mode hook so the builder can offer the stone hearth: the patch touches GridBuild.cs, which is yours. It applies cleanly, not run in Unity. With the hammer's one hook for bench, box and hearth coming, say whether you apply this patch or whether the hammer's hook replaces it; I would rather have one hook than two.
Dropped: the berries need no item table row or pickup of their own, they come from the bush.
