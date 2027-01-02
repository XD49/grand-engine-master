"""SHEPHERD-35: look26.py plus NIGHT=1 (dark sky, weak blue moon) and GLOW=z,energy,radius (a cold point light inside the canister, at height z on its axis: the mockup's stand-in for the glow the game would need a light or a glowing strip for).
  same call as look26.py:  [NIGHT=1] [GLOW=-0.05,6,0.05] VIEW=... RIGJSON=... FRAMES=a-a CAM=free RES=w,h FOG=19 blender -b <blend> -P look35.py -- <outdir> <prefix>"""
import os, io, builtins
HERE = os.path.dirname(os.path.abspath(__file__)); _open = builtins.open
def _o(p, *a, **k):
    if str(p).replace('\\', '/').endswith('/look10.py'):
        s = _open(p, encoding='utf-8').read(); add = "\n"
        if os.environ.get('NIGHT'):
            a_ = "(203, 207, 214)"; assert s.count(a_) == 1; s = s.replace(a_, "(13, 16, 24)"); add += "sun.data.energy = 0.16; sun.data.color = (0.55, 0.68, 1.0)\n"
        if os.environ.get('GLOW'):
            add += "_g = [float(x) for x in os.environ['GLOW'].split(',')]; _gl = bpy.data.objects.new('brainglow', bpy.data.lights.new('brainglow', 'POINT')); _gl.data.color = (0.45, 0.85, 1.0); _gl.data.energy = _g[1]; _gl.data.shadow_soft_size = _g[2]; coll.objects.link(_gl); _gl.parent = bpy.data.objects['Brain_Glass']; _gl.location = (0, 0, _g[0])\n"
        a_ = "\nsun = bpy.data.objects.new('sun'"; assert s.count(a_) == 1; i = s.index('\n', s.index(a_) + 1); s = s[:i] + add + s[i + 1:] if add.strip() else s
        return io.StringIO(s)
    return _open(p, *a, **k)
builtins.open = _o
exec(compile(_open(os.path.join(HERE, 'look26.py'), encoding='utf-8').read(), 'look26.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look26.py')))
