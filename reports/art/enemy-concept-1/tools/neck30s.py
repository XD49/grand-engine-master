"""SHEPHERD-30, check stage: neck29.py with the root moved to the machine's LEFT shoulder (director, 2 Jan: "i want to have it on left should instead. So it doesnt hit the staffs and the weight"). Held shapes for the check sheet.
  Same use as neck29.py (POSE=..., CHECK=1). The walk hang is a plumb hang from a point fixed to the body: the old hook's place at frame 402, mirrored to the left."""
import os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'neck29.py'), encoding='utf-8').read()
def rep(a, b):
    global src
    assert src.count(a) == 1, a; src = src.replace(a, b)
rep("ROOT_W = Vector((-0.5, -0.55, 3.60))", "ROOT_W = Vector((float(os.environ.get('RX', 0.5)), float(os.environ.get('RY', -0.55)), float(os.environ.get('RZ', 3.60))))")
rep("box(bf, (-0.09, -0.08, 0.0), (0.16, 0.08, 0.12))", "box(bf, (-0.16, -0.08, 0.0), (0.09, 0.08, 0.12))")
rep("sc.frame_set(790); VL.update(); ROOT_L =", "sc.frame_set(402); VL.update(); _h = BD.matrix_world.inverted() @ CW[402].translation; HOOK_L = Vector((-_h.x, _h.y, _h.z))\nsc.frame_set(790); VL.update(); ROOT_L =")
rep("hook = CW[f].translation;", "hook = Bm @ HOOK_L;")
rep("-(CW[f].to_3x3() @ Vector((0, 0, 1))).normalized()]", "Vector((0, 0, -1))]")
rep("m[nm] = CW[f].copy() if (walk and i == 2) else", "m[nm] = frame_of(R3 @ Vector((1, 0, 0)), Vector((0, 0, 1)), p) if (walk and i == 2) else")
rep("right=([(0, 95), (0, 60), (0, -55)], (-9, -1, 1.6))", "right=([(-10, 95), (-20, 60), (-30, -55)], (-9, -1, 1.6))")
exec(compile(src, 'neck29.py', 'exec'))
