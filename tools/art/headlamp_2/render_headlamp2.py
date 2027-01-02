# HEADLAMP-2 sheet renders: render_wrinkle3.py (same studio, suit textures, weave, game view) with
#   * close-ups of the joined band + bigger lamp over the knit + M goggles (front, 3/4, side, back, back 3/4 high, top, lens lit);
#   * the game camera (3.9 m, 1.95 m high, 70 deg, 1920x1080) behind (180), behind-beside (150) and beside (115), unlit and lit by day,
#     plus lit at night from behind-beside: lens emission on and a spot light from the lens along its axis (the fog shows the beam).
# HL_CLOSE_ONLY=1 skips the game-camera views.
# Run: WR_TILE=49.2 WR_WEAVE=.25 WR2_DIR=<suit tex dir> WR_VARS=w2_256 WR_OUT=<sub> blender -b HeadLamp_v02_L2.blend -P render_headlamp2.py -- <art-out>/wr1
import os
HERE = os.path.dirname(os.path.abspath(__file__)); US = os.path.normpath(HERE + "/../body_own_1/undersuit")
SHOTS = '''    variant(k)
    rest(); idle(); H = (0, -.03, 1.72)
    for nm_, az, el in (("hl_front", 0, .05), ("hl_q", 35, .08), ("hl_side", 90, .05), ("hl_back", 180, .08), ("hl_qb", 135, .25), ("hl_top", 20, .9)):
        shot(f"{k}_{nm_}", H, az, .30, 600, 600, el)
    M_ = (0, -.085, 1.745)                                              # tight mount close-ups (v05): 3/4 low, 3/4 high, side-front
    for nm_, az, el in (("hl_mq", 38, .06), ("hl_mqh", 50, .45), ("hl_ms", 70, .1)):
        shot(f"{k}_{nm_}", M_, az, .13, 600, 600, el)
    lm = bpy.data.materials["PL_HeadLamp_01_Lens"].node_tree.nodes["Principled BSDF"]; lm.inputs["Emission Strength"].default_value = 12.0
    shot(f"{k}_hl_on", H, 25, .30, 600, 600, .05); lm.inputs["Emission Strength"].default_value = 0.0
'''
GAME = '''LM = bpy.data.materials["PL_HeadLamp_01_Lens"].node_tree.nodes["Principled BSDF"]; LO = bpy.data.objects["PL_HeadLamp_01"]
sp = bpy.data.objects.new("beam", bpy.data.lights.new("beam", "SPOT")); sc.collection.objects.link(sp); sp.data.spot_size = math.radians(42); sp.data.spot_blend = .35
sp.data.color = (1, .93, .8); sp.data.shadow_soft_size = .02; sp.hide_render = True
def lamp(on, e=60.):
    LM.inputs["Emission Strength"].default_value = 14.0 if on else 0.0; sp.hide_render = not on; sp.data.energy = e
    if on:
        dg = bpy.context.evaluated_depsgraph_get(); ev = LO.evaluated_get(dg); m = ev.to_mesh(); ps = [p for p in m.polygons if p.material_index == 1]
        c = LO.matrix_world @ ps[0].center; n = (LO.matrix_world.to_3x3() @ ps[0].normal).normalized(); ev.to_mesh_clear()
        sp.location = c + n * .004; sp.rotation_euler = n.to_track_quat("-Z", "Y").to_euler()
tint(ORANGE)
for k in ([] if os.environ.get('HL_CLOSE_ONLY') == '1' else VARS):
    variant(k)
    for pn, pf in (("idle", lambda: pose("idle")), ("run", lambda: pose("run", .25))):
        for az in (180, 150, 115):
            pf(); lamp(False); game(f"{k}_g{pn}{az}_off", az); pf(); lamp(True); game(f"{k}_g{pn}{az}_on", az)
    bgn.inputs[0].default_value = (.012, .015, .022, 1); l.data.energy = .04; vol.inputs["Emission Strength"].default_value = .0004
    for az in (150, 180):
        pose("idle"); lamp(True, 120.); game(f"{k}_gnight{az}_on", az)
    lamp(False)
print("HEADLAMP2 RENDER DONE")
'''
_t3 = open(US + "/render_wrinkle3.py", encoding="utf8").read()
EX = 'exec(compile(_t, HERE + "/render_wrinkle3.py", "exec"))'
assert _t3.count(EX) == 1
PATCH = ("_i0 = _t.index('for k in VARS:\\n') + len('for k in VARS:\\n'); _i1 = _t.index('# ---- game distance')\n"
         "_t = _t[:_i0] + %r + _t[_i1:]\n"
         "_g0 = _t.index('for cn, cc in ((\"or\", ORANGE)'); _g1 = _t.index('print(\"WRINKLE RENDER DONE\")') + len('print(\"WRINKLE RENDER DONE\")')\n"
         "_t = _t[:_g0] + %r + _t[_g1:]\n" % (SHOTS, GAME))
_t3 = _t3.replace(EX, PATCH + EX)
exec(compile(_t3, US + "/render_wrinkle3.py", "exec"), {"__file__": US + "/render_wrinkle3.py", "__name__": "__main__"})
