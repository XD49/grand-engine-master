---
name: check-play-before-recompile
description: "Coder — always check EditorApplication.isPlaying before a recompile, script reload, branch switch or test run in a shared editor"
metadata:
  node_type: memory
  type: feedback
  originSessionId: e7870ab1-972b-41f0-9456-7602c2a1c209
  modified: 2026-12-07T08:49:13.437Z
---

Before any recompile, script reload, branch switch or test run in the Unity editor, check `UnityEditor.EditorApplication.isPlaying` first. If it is true, someone (the director) may be playing: read or save the state they need, then stop Play deliberately.

**Why:** 2026-12-07, PF-2: I recompiled while the director's Play was still running. That wiped his live state, which the Lead then asked me to read (why the drill could not be crafted). It also made the test run hang, because tests can't run in Play.

**How to apply:** make it the first eval of every job that takes the editor over. Related: [[unity-editor-is-coders]].
