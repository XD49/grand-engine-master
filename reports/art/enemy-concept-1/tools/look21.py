"""SHEPHERD-21: look10.py + a free camera.  VIEWS="name:az,dist,aimx,aimy,aimz,height,lens;..." FRAME=0 RES=w,h FOG=... blender -b <blend> -P look21.py -- <outdir> <prefix>
If PRELOOK is set in the caller's globals (armour21.py does that), it runs first: the model is changed in memory before the look is set up."""
import bpy, sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); argv = sys.argv[sys.argv.index('--') + 1:]
src = open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read(); a = "elif MODE == 'stills':"; assert src.count(a) == 1
src = src.replace(a, """elif MODE == 'free':
    scene.render.resolution_x, scene.render.resolution_y = [int(x) for x in os.environ.get('RES', '1100,1100').split(',')]; man.location = (3.0, 1.5, 0); scene.frame_set(int(os.environ.get('FRAME', 0))); fx_still(False)
    for _n, _o in bpy.data.objects.items(): _o.hide_render = _o.hide_render or _n in _HIDE
    for _v in os.environ['VIEWS'].split(';'):
        _n, _p = _v.split(':'); _p = [float(x) for x in _p.split(',')]; view(_p[0], _p[1], tuple(_p[2:5]), _p[5], lens=_p[6])
        scene.render.filepath = os.path.join(OUT, '%s_%s.png' % (PRE, _n)); bpy.ops.render.render(write_still=True)
""" + a)
sys.argv = sys.argv[:sys.argv.index('--') + 1] + [argv[0], argv[1], 'free']
exec(compile(src, 'look10.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look10.py')))
