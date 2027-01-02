"""SHEPHERD-26: look25.py plus CAM=free with VIEW="az,dist,aimx,aimy,aimz,height,lens" (any camera on any frame of the clips), for the clash pictures and the play-model sheet.
  VIEW=-120,9,0,-0.5,3.4,4.5,40 RIGJSON=<json> FRAMES=402-402 CAM=free RES=800,800 FOG=200 blender -b <blend> -P look26.py -- <outdir> <prefix>"""
import os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'look25.py'), encoding='utf-8').read()
if os.environ.get('CAM') == 'free':
    v = [float(x) for x in os.environ['VIEW'].split(',')]
    a = "exec(compile(src, 'look20.py', 'exec')"; assert src.count(a) == 1
    src = src.replace(a, "src = src.replace(\"open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read()\", \"open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read().replace(\\\"elif CAMN == 'side': view(\\\", \\\"elif CAMN == 'free': view(%r, %r, (%r, %r, %r), %r, lens=%r)\\\\n        elif CAMN == 'side': view(\\\")\"); assert \"CAMN == 'free'\" in src\n" % tuple(v) + a)
exec(compile(src, 'look25.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look25.py')))
