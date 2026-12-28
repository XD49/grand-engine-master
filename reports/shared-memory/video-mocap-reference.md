---
name: video-mocap-reference
description: 12-18 director saved an Instagram story (alainbui): phone video -> "RGBMocap" tool -> motion in about 2 min -> Blender -> retarget to an existing model; might be useful for our character motion; not checked yet
metadata:
  type: reference
---

Director, 18 Dec 2026: "just saw this and think it might be useful." Instagram story by alainbui: footage + Blender camera go into a tool called RGBMocap (options seen: people count, motion correction, flat ground, foot lock), "Reconstruct 3D" gives the mocap in about 2 minutes, imported into Blender, retargeted to an existing model; locally run AI models detect joints and fingers to correct it; his own addon then deforms the mesh to fit the footage outline (that last step is for film VFX, not for games).

Lead's view given: the useful part for us is video -> motion -> retarget, for the heavy loaded walk, hauling, axe strike, cranking, searching a body ([[character-motion-heavy-loaded]], [[modular-character-equipment]]): the director or anyone can act a motion on a phone. NOT verified: the tool's real name/source, price, licence, quality on feet. Check after the 12-19 reset (Art), payment = ask first.

**12-19, one more screenshot from the same story:** the author now says "Sam3D" was suggested instead: it makes the mesh and the rig from the video itself, so no own model is needed, and RGBMocap may not be needed either (the caption is cut off after "although..."). Lead's reading (unchecked, names taken from the screenshot only): for us the mesh is not the value, we have our own character on a locked skeleton ([[modular-character-equipment]]); the value is the MOTION, retargeted onto our rig. Art's check should compare both tools on the same 10 s loaded walk and judge foot sliding and weight. Payment = ask first.
