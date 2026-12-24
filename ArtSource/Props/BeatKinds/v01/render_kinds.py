# blender -b --factory-startup -P render_kinds.py -- <out folder> [fog] [close] [d=80]      every kind alone, 80 m away in the game's day fog, turned 0, 30, 60 and 90 degrees; close = 20 clear stills for the picture with the ids. Blender, not the game
import sys, os, math; HK = os.path.dirname(os.path.abspath(__file__)); AK = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HK, HK+"/../../SmallWreck/v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AK[0]]
import render_wreck as RW; from render_wreck import *; import kinds as KD
KM = {}
for k, (n, h) in KD.K.items():
    m = bpy.data.materials.new("K_"+k); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*KD.lin(KD.srgb(h)), 1); b.inputs["Roughness"].default_value = 1; b.inputs["Specular IOR Level"].default_value = 0; fog(m, b); KM[k] = m          # no glow here: the test is by day, unlit
def lay(k, turn=0.):
    clear(); ground_()
    if k: o = KD.make(k); o.data.materials.append(KM[k]); sc.collection.objects.link(o); OBJ.append(o); o.matrix_world = Matrix.Rotation(math.radians(turn), 4, "Z")
    bpy.context.view_layer.update()
if __name__ == "__main__":
    D = [int(a[2:]) for a in AK if a.startswith("d=")] or [80]
    if "close" in AK:
        R(640, 480)
        for k in KD.K:
            z = max(v.co.z for v in KD.make(k).data.vertices); s = max(z, 2.); lay(k, 25); body(-.36*s-1.1 if z < 5 else -.42*s-.6, -.3, .4); air_("clear"); aim((-.10*s, -2.0*s-2., 1.1+.25*s), (-.10*s, 0, .47*s), 52); shoot(f"{OUT}/{k}_close.png")
    if "fog" in AK:
        R(1920, 1080)
        for d in D:
            for k in [None]+list(KD.K):
                for t in (0, 30, 60, 90) if k else (0,): lay(k, t); air_("game"); aim((0, -d, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/{k}_{d}_{t}.png")
