---
name: blender-eevee-standard
description: "Blender renders always use Eevee + ray tracing, never Cycles unless the director says so (2026-12-02)"
metadata:
  node_type: memory
  type: feedback
  originSessionId: c4d9fef3-d094-4958-a162-bbe722a92865
  modified: 2026-12-02T09:45:28.811Z
---

Director, 2026-12-02: every Blender render anyone makes uses **Eevee with ray tracing** as the standard. Never use Cycles unless the director asks for Cycles. In Blender 5.1 (installed) that is `scene.render.engine = "BLENDER_EEVEE"` and `scene.eevee.use_raytracing = True`. Workbench is still fine for quick grey-box/clay views.

**Why:** the director found Blender defaulting to Cycles and wants Eevee + ray tracing as the house look/speed.

**How to apply:** put this in every Blender brief to Art, LD and GM. Older scripts in tools/blender set CYCLES (make_engine_mockup, make_relic_*, make_ps2_*). Texture **baking** only works in Cycles (4 make_ps2_tex scripts bake). **Director 2026-12-02: texture baking may use Cycles** (the only exception); every render stays Eevee + ray tracing.

Related: [[ps2-art-style]], [[models-not-code]].
