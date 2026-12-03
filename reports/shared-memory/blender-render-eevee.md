---
name: blender-render-eevee
description: "Director rule (2026-12-02) - Blender renders use Eevee + ray tracing, never Cycles unless asked; Workbench OK for quick grey box"
metadata:
  node_type: memory
  type: feedback
  originSessionId: aad5c362-5986-467f-9678-3ab64c0eb346
  modified: 2026-12-02T09:45:51.456Z
---

Blender renders: Eevee with ray tracing is the standard. Never Cycles unless the director asks. Workbench is still fine for quick grey-box views.
In Blender 5.1: `scene.render.engine = "BLENDER_EEVEE"`; `scene.eevee.use_raytracing = True`.

**Why:** director rule, relayed by the Lead on 2026-12-02.
**How to apply:** any non-grey-box render script (mockups, art, hero shots) sets Eevee + ray tracing; GM cylinder mockups (Workbench grey box) are fine as is. See [[ps2-art-style]].
