# SUIT-WRINKLE-2 renders = render_wrinkle2.py (same poses, same close-ups, same game view) with:
#   * variants chosen by env WR_VARS (each run uses the blend its suit mesh lives in): before = the approved us6 suit (mask3f blend),
#     w1 = WRINKLE-1 + zip (Suit_wr1_zip.blend), w2_256 / w2_512 = WRINKLE-2 (Suit_wr2_zip.blend: cloth-run bake + silhouette loops);
#   * each variant brings its own weave detail normal (w2: the plain weave, weave_plain2.py);
#   * extra bent-joint close-ups in the crouch-aim (knee front, knee pit, elbow) so no fold is seen reading wrong on a bent joint.
# WR_WEAVE / WR_TILE override the weave detail normal strength / tiling (Lead 2 Jan: weave read as a grid at .5).
# Run: WR_VARS=w2_256,w2_512 WR_OUT=r4 blender -b <blend> -P render_wrinkle3.py -- <wr1 work folder>
import os
HERE = os.path.dirname(os.path.abspath(__file__))
_t = open(HERE + "/render_wrinkle2.py", encoding="utf8").read()
W1 = "D:/Game Dev/art-out/body-own-1/wr1/tex/PL_SuitWeave_DN.png"; W2 = "D:/Game Dev/art-out/body-own-1/wr2/tex/PL_SuitWeave_DN.png"; WR2 = os.environ.get("WR2_DIR", "D:/Game Dev/art-out/body-own-1/wr2")
R = [('TILE = 24.6; WEAVE = .5', 'TILE = float(os.environ.get("WR_TILE", "24.6")); WEAVE = float(os.environ.get("WR_WEAVE", ".5"))'),
     ('VARS = {"before": (US6 + "/tex", 0.), "a256": (US6 + "/tex_wr1c_256", 1.), "a512": (US6 + "/tex_wr1c_512", 1.)}',
      'ALL = {"before": (US6 + "/tex", 0., %r), "w1": (US6 + "/tex_wr1c_256", 1., %r), "w2_256": (%r + "/tex_256", 1., %r), "w2_512": (%r + "/tex_512", 1., %r)}\n'
      'VARS = {k: ALL[k] for k in os.environ["WR_VARS"].split(",")}' % (W1, W1, WR2, W2, WR2, W2)),
     ("    d, w = VARS[k]\n", "    d, w, wv = VARS[k]; td.image = bpy.data.images.load(wv, check_existing=True); td.image.colorspace_settings.name = \"Non-Color\"\n"),
     ('    h = pose("crouch", .3); shot(f"{k}_crouch", (h.x, h.y, h.z - .1), 35, 1.6, 800, 900, .05)\n',
      '    h = pose("crouch", .3); shot(f"{k}_crouch", (h.x, h.y, h.z - .1), 35, 1.6, 800, 900, .05)\n'
      '    kn = jp("RightLeg"); shot(f"{k}_ckneef", kn, 20, .42, 560, 560, .15); kn = jp("LeftLeg"); shot(f"{k}_ckneep", kn, 160, .42, 560, 560, .05)\n'
      '    e = jp("RightForeArm"); shot(f"{k}_celbow", e, -40, .36, 560, 560, .20)\n')]
for a, b in R:
    assert _t.count(a) == 1, a[:60]; _t = _t.replace(a, b)
exec(compile(_t, HERE + "/render_wrinkle3.py", "exec"))
