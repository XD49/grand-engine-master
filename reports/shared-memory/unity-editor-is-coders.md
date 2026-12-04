---
name: unity-editor-is-coders
description: Non-Coder roles must not write into GrandEngine/Assets or drive the Unity editor; send scripts to the Coder instead
metadata:
  node_type: memory
  type: feedback
  originSessionId: 9d623275-5f44-4a76-a5a1-2fb5e4a54ee9
  modified: 2026-12-01T21:24:34.837Z
---

Only the Coder session puts files into GrandEngine/Assets and drives the Unity editor (pipeline commands, script eval, recompile), especially during Play Mode. Other roles (Art, LD, ...) hand over their files and check scripts. The Coder runs them, or the Lead schedules an editor slot.

**Why:** on 2026-12-02, Art dropped a C# file into Assets while the Coder's editor was in Play Mode. Some errors appeared in that same minute, but they turned out to come from the Coder's own play-check script. The Lead kept the rule anyway: the editor and Assets are the Coder's workspace, and an unexpected recompile or import can spoil a run.

**How to apply:** put art outputs (FBX, shaders, textures) in ArtSource or tools/, then ask the Coder or the Lead to place them in Assets. Don't run `unity command ...` yourself. Related: [[models-not-code]], [[team-agents-proposal]].
