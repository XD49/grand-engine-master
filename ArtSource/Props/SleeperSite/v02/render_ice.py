# blender -b --factory-startup -P render_ice.py -- <out> <still ...>      ART-SLEEPER-ICE-1 stills: s1-s4 (15 m, fire lit), c1-c4 (close), b1 b4 back, f100 f200 n100 n200, count. Blender, not the game
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); AV = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HV, HV+"/../v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AV[0]]
from render_site import *; import sleeper_ice as S4
IC = {k: own((.46, .55, .62), .2, .62-.42*(k-1)/3*.8, bump=.35) for k in (1, 2, 3, 4)}; COR = {1: own((.16, .075, .03), .6, glow_=.25), 2: own((.4, .16, .05), .5, glow_=1.1), 3: own((.5, .2, .06), .5, glow_=3.), 4: own((.5, .2, .06), .5, glow_=6.)}; IFAR = own((.40, .46, .50), .4)
def put4(k, lit=True, trees=True, farm=False, things=True, turn=0.):
    clear(); RW.ground_(); OBJ[-1].scale = (1.7, 1.7, 1); n0 = len(OBJ)
    if farm:
        L = sc.collection.objects.link; OBJ.append(S4.obj(S4.far(), "Sleeper1_Far", MT, L)); OBJ.append(S4.smooth(S4.obj(S4.ball(), "core", [COR[k]], L)))
        if k < 3: OBJ.append(S4.obj(S4.far_ice(), "Sleeper1_Far_Ice", [IFAR], L))
    else: OBJ.extend(S4.make4(k, MT, IC[k], COR[k], sc.collection.objects.link).values())
    if turn:
        for o in OBJ[n0:]: o.matrix_world = Matrix.Rotation(math.radians(turn), 4, "Z") @ o.matrix_world
    if things: fire_place(lit); bring("LogPile/d0_256_A/LogPileA_d0_256.fbx", "LogPile/d0_256_A/LogPileA_d0_atlas_256.png", Matrix.Translation((*SS.PILE, -.06)) @ Matrix.Rotation(1.2, 4, "Z") @ Matrix.Scale(.62, 4))
    for x, y, h, t in ((-13, 9, 1.75, 0), (17, 21, 1.95, 2), (24, 4, 1.5, 4), (-34, 30, 1.8, 1), (8, 44, 1.9, 3)) if trees else (): bring("DeadTree/d0_256/DeadTreeA_d0_256.fbx", "DeadTree/d0_256/DeadTreeA_d0_atlas_256.png", Matrix.Translation((x, y, -.15)) @ Matrix.Rotation(t, 4, "Z") @ Matrix.Scale(h, 4))
    bpy.context.view_layer.update()
def change(a, b):
    """the worst 8 x 8 pixel patch, the same measure as for the other far models"""
    d = px(a)-px(b); h, w = d.shape; return float(np.abs(d[:h//8*8, :w//8*8].reshape(h//8, 8, w//8, 8).mean((1, 3))).max())
def lamp(on): fl.color = (1, .5, .2); RW.lampon((*SS.FIRE, .7) if on else (0, 0, 0), 90 if on else 0)
for q in AV[1:]:
    k = int(q[1]) if q[1:].isdigit() else 0
    if q[0] == "s" and k: put4(k); body(1.6, -4.6, .3); air2("game"); t = math.radians(-20); aim((math.sin(t)*15, -math.cos(t)*15, 1.75), (0, 0, 1.3), 35); lamp(True)
    elif q[0] == "c" and k: put4(k, trees=False); body(2.3, -4.1, .4); air2("clear"); aim((-2.7, -7.4, 1.75), (.1, -.6, 1.1), 56); lamp(True)
    elif q[0] == "b": put4(k, False, False); body(3.6, 3.4, .4); air2("clear"); aim((5.5, 6.6, 2.2), (0, 0, .9), 58); lamp(False)
    elif q[0] in "nf": d = int(q[1:]); put4(1, False, farm=q[0] == "f"); air2("game"); t = math.radians(-20); aim((math.sin(t)*d, -math.cos(t)*d, 1.75), (0, 0, 2.6), 70); lamp(False)
    elif q == "pairs":                                               # near and far model side by side at 100 m, each stage
        lamp(False)
        for st in (1, 2, 3, 4):
            for f in (0, 1): put4(st, False, False, bool(f), False, 0); air2("game"); aim((0, -100, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/z{st}{f}.png")
        continue
    elif q == "count":
        lamp(False); ds = (100, 120, 130, 140, 200)
        for st in [int(x) for x in os.environ.get('ST_', '1234')]:
            W_ = {d: [] for d in ds}
            for i in range(16):
                for f in (0, 1):
                    put4(st, False, False, bool(f), False, 22.5*i); air2("game")
                    for d in ds: aim((0, -d, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/k_{d}_{f}.png")
                for d in ds:
                    W_[d].append(change(f"{OUT}/k_{d}_0.png", f"{OUT}/k_{d}_1.png"))
            for d in ds: print("FAR stage", st, d, "m: worst %.1f" % max(W_[d]), "over 3:", sum(x > 3 for x in W_[d]), "of 16")
        continue
    shoot(f"{OUT}/{q}.png")
