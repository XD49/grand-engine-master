# ART-FOUNDRY-1: the shared kit of the holy foundry, as concept blocks. Blender, Eevee + ray tracing. One unit = one metre. Every piece stands on z = 0 and faces -y.
import bpy, math, os, random, numpy as np
from mathutils import Vector as V, Matrix as M, noise
HERE = os.path.dirname(os.path.abspath(__file__)); ART = HERE+"/../../../"; TEX = ART+"Materials/MaterialMakerTrial/v4_density_trim/tex/"
bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); sc = bpy.context.scene; r = sc.render
r.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 40; sc.eevee.shadow_pool_size = "1024"; sc.view_settings.view_transform = "Standard"; r.resolution_x, r.resolution_y = 1920, 1080
STEEL, DARK, RUST, CABLE, GLOW, LAMP, PAINT, CONC, WOOD = range(9); MATS = {}; FOG = []; SNOW = []; GLOWS = []; R = random.Random(4)
def nd(t, k, **a):
    n = t.nodes.new(k); [setattr(n, x, y) for x, y in a.items()]; return n
def math_(t, op, *a):
    n = nd(t, "ShaderNodeMath", operation=op)
    for i, x in enumerate(a):
        if hasattr(x, "links"): t.links.new(x, n.inputs[i])
        else: n.inputs[i].default_value = x
    return n.outputs[0]
def rng(t, x, a, b, c=0., d=1., s="SMOOTHSTEP"):
    n = nd(t, "ShaderNodeMapRange", interpolation_type=s); t.links.new(x, n.inputs[0])
    for i, v in enumerate((a, b, c, d)): n.inputs[i+1].default_value = v
    return n.outputs[0]
def mixc(t, f, a, b):
    n = nd(t, "ShaderNodeMix", data_type="RGBA"); t.links.new(f, n.inputs[0]) if hasattr(f, "links") else setattr(n.inputs[0], "default_value", f)
    for i, x in ((6, a), (7, b)): t.links.new(x, n.inputs[i]) if hasattr(x, "links") else setattr(n.inputs[i], "default_value", (*x, 1))
    return n.outputs[2]
def fog(m, sh):                                                        # distance fog, and a second layer that lies low on the ground
    t = m.node_tree; g = nd(t, "ShaderNodeNewGeometry"); z = nd(t, "ShaderNodeSeparateXYZ"); t.links.new(g.outputs["Position"], z.inputs[0]); d = nd(t, "ShaderNodeCameraData").outputs["View Distance"]
    k = [nd(t, "ShaderNodeValue") for _ in range(4)]                   # density, low density, low top, low bottom
    h = nd(t, "ShaderNodeMapRange", interpolation_type="SMOOTHSTEP"); t.links.new(z.outputs[2], h.inputs[0]); t.links.new(k[2].outputs[0], h.inputs[1]); t.links.new(k[3].outputs[0], h.inputs[2])
    den = math_(t, "ADD", k[0].outputs[0], math_(t, "MULTIPLY", k[1].outputs[0], h.outputs[0])); f = math_(t, "SUBTRACT", 1., math_(t, "EXPONENT", math_(t, "MULTIPLY", math_(t, "MULTIPLY", d, den), -1.)))
    e = nd(t, "ShaderNodeEmission"); x = nd(t, "ShaderNodeMixShader"); t.links.new(f, x.inputs[0]); t.links.new(sh, x.inputs[1]); t.links.new(e.outputs[0], x.inputs[2]); t.links.new(x.outputs[0], t.nodes["Material Output"].inputs[0]); FOG.append((k, e)); return m
def noisy(t, scale, detail=5., stretch=None):
    g = nd(t, "ShaderNodeNewGeometry").outputs["Position"]
    if stretch: q = nd(t, "ShaderNodeVectorMath", operation="MULTIPLY"); t.links.new(g, q.inputs[0]); q.inputs[1].default_value = stretch; g = q.outputs[0]
    n = nd(t, "ShaderNodeTexNoise"); n.inputs["Scale"].default_value = scale; n.inputs["Detail"].default_value = detail; t.links.new(g, n.inputs["Vector"]); return n.outputs[0]
def metal(name, tint, rust=.5, S=1., tex="Plate_64", rough=.62, met=.35):   # S: how many times bigger than life the wear is, for the far pictures
    if name in MATS: return MATS[name]
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; L = t.links.new; b = t.nodes["Principled BSDF"]
    uv = nd(t, "ShaderNodeUVMap"); uv.uv_map = "m"; q = nd(t, "ShaderNodeVectorMath", operation="SCALE"); L(uv.outputs[0], q.inputs[0]); q.inputs["Scale"].default_value = 1/(2.4*S)
    i = nd(t, "ShaderNodeTexImage"); i.image = bpy.data.images.load(TEX+tex+"_colour.png", check_existing=True); L(q.outputs[0], i.inputs[0])
    big = nd(t, "ShaderNodeTexImage"); big.image = i.image; q2 = nd(t, "ShaderNodeVectorMath", operation="SCALE"); L(uv.outputs[0], q2.inputs[0]); q2.inputs["Scale"].default_value = 1/(13.*S); L(q2.outputs[0], big.inputs[0])
    c = nd(t, "ShaderNodeMix", data_type="RGBA", blend_type="MULTIPLY"); c.inputs[0].default_value = 1; L(mixc(t, .45, i.outputs[0], big.outputs[0]), c.inputs[6]); c.inputs[7].default_value = (*tint, 1); col = c.outputs[2]
    wide = noisy(t, .16/S); streak = noisy(t, 1., 4., (1.5/S, 1.5/S, .13/S)); col = mixc(t, rng(t, wide, .35, .7, 0, .5), col, (.018, .021, .024))
    col = mixc(t, rng(t, math_(t, "ADD", math_(t, "MULTIPLY", streak, .6), math_(t, "MULTIPLY", wide, .4)), .62-.2*rust, .80-.2*rust, 0, .8), col, (.085, .040, .022))
    fr = noisy(t, 2.2/S, 6.); col = mixc(t, rng(t, fr, .45, .75, 0, .32), col, (.30, .34, .39))
    g = nd(t, "ShaderNodeNewGeometry"); z = nd(t, "ShaderNodeSeparateXYZ"); L(g.outputs["Normal"], z.inputs[0]); s = nd(t, "ShaderNodeValue"); SNOW.append(s)
    f = math_(t, "MULTIPLY", rng(t, math_(t, "ADD", z.outputs[2], math_(t, "MULTIPLY", math_(t, "SUBTRACT", fr, .5), 1.1)), .45, .72), math_(t, "MINIMUM", s.outputs[0], 1.))
    cling = rng(t, math_(t, "ADD", math_(t, "MULTIPLY", noisy(t, .5/S, 6., (1, 1, .55)), 1.), math_(t, "MULTIPLY", s.outputs[0], .10)), .78, .92, 0, .8); f = math_(t, "MAXIMUM", f, cling)      # wind-blown snow that clings to upright faces when the place is dead
    L(mixc(t, f, col, (.62, .66, .72)), b.inputs["Base Color"]); L(math_(t, "MULTIPLY", math_(t, "SUBTRACT", 1., f), met), b.inputs["Metallic"]); b.inputs["Roughness"].default_value = rough
    MATS[name] = fog(m, b.outputs[0]); return m
def glow(name, col, power):
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (.03, .022, .02, 1); b.inputs["Roughness"].default_value = .9; b.inputs["Emission Color"].default_value = (*col, 1)
    v = nd(t, "ShaderNodeValue"); GLOWS.append((v, power)); t.links.new(math_(t, "MULTIPLY", v.outputs[0], rng(t, noisy(t, 1.3, 4.), .3, .7, .35, 1.25)), b.inputs["Emission Strength"]); MATS[name] = fog(m, b.outputs[0]); return m
def flat(name, c, rough=.95):
    if name in MATS: return MATS[name]
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = rough; MATS[name] = fog(m, b.outputs[0]); return m
def slots(S=1.):
    k = "" if S == 1 else f"_x{S:g}"
    return [metal("steel"+k, (.62, .70, .80), .45, S), metal("dark"+k, (.33, .37, .43), .5, S, "Post_64"), metal("rust"+k, (.62, .50, .43), 1.25, S), metal("cable"+k, (.13, .14, .16), .3, S, "Post_64", .7, .1), MATS.get("glow") or glow("glow", (1, .23, .03), 1.5), MATS.get("lamp") or glow("lamp", (1, .035, .02), 1.3), metal("paint"+k, (.72, .78, .66), .7, S), metal("conc"+k, (.80, .80, .78), .25, S, "StoneBlock_64", .95, 0), metal("wood"+k, (.62, .55, .48), .3, S, "WoodStick_64", .95, 0)]
def ground(name="ground", steep=(.62, .86), rock=(.045, .047, .052), S=1., wet=None):   # snow; the bare dark ground shows where it is steep
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; L = t.links.new; b = t.nodes["Principled BSDF"]; g = nd(t, "ShaderNodeNewGeometry"); z = nd(t, "ShaderNodeSeparateXYZ"); L(g.outputs["Normal"], z.inputs[0]); n = noisy(t, .5/S, 8.)
    f = rng(t, math_(t, "ADD", z.outputs[2], math_(t, "MULTIPLY", math_(t, "SUBTRACT", n, .5), .5)), *steep); a = noisy(t, .12/S, 4.); snow = mixc(t, rng(t, a, .35, .7), (.60, .63, .68), (.76, .77, .79)); dirt = mixc(t, rng(t, noisy(t, 1.4/S, 8.), .35, .7), rock, tuple(2.1*c for c in rock)); at = nd(t, "ShaderNodeAttribute"); at.attribute_name = "dirt"
    f = math_(t, "MULTIPLY", f, math_(t, "SUBTRACT", 1., rng(t, math_(t, "ADD", at.outputs["Fac"], math_(t, "MULTIPLY", math_(t, "SUBTRACT", noisy(t, .9/S, 8.), .5), 1.3)), .35, .75)))
    col = mixc(t, f, dirt, snow); L(col, b.inputs["Base Color"]); b.inputs["Roughness"].default_value = .95; bp = nd(t, "ShaderNodeBump"); bp.inputs["Strength"].default_value = .45; bp.inputs["Distance"].default_value = .25*S; L(noisy(t, 1.1/S, 9.), bp.inputs["Height"]); L(bp.outputs[0], b.inputs["Normal"])
    v = nd(t, "ShaderNodeValue"); m["lift"] = 1; L(col, b.inputs["Emission Color"]); L(v.outputs[0], b.inputs["Emission Strength"]); LIFT.append(v); return fog(m, b.outputs[0])
LIFT = []
def rot(ax): return ax if isinstance(ax, M) else M.Rotation(ax, 3, "Z")
class B:                                                               # collects boxes, bars, rings and cables into one mesh
    def __init__(s): s.v, s.f, s.m = [], [], []
    def add(s, vs, fs, m): o = len(s.v); s.v += [tuple(p) for p in vs]; s.f += [tuple(i+o for i in f) for f in fs]; s.m += [m]*len(fs)
    def box(s, c, d, m=0, ax=0., top=(1, 1), lean=0.):                 # c = middle of the foot; top = the top's size against the foot; lean = the top moved along y
        A = rot(ax); x, y, z = d; P = [(-1, -1), (1, -1), (1, 1), (-1, 1)]; s.add([V(c)+A@V((a*x/2, b*y/2, 0)) for a, b in P]+[V(c)+A@V((a*x/2*top[0], b*y/2*top[1]+lean, z)) for a, b in P], [(3, 2, 1, 0), (4, 5, 6, 7)]+[(i, (i+1) % 4, (i+1) % 4+4, i+4) for i in range(4)], m)
    def rod(s, a, b, r0, r1=None, n=8, m=0, cap=True):
        a, b = V(a), V(b); r1 = r0 if r1 is None else r1; q = (b-a).to_track_quat("Z", "Y").to_matrix(); s.add([p+q@V((r_*math.cos(2*math.pi*(i+.5)/n), r_*math.sin(2*math.pi*(i+.5)/n), 0)) for p, r_ in ((a, r0), (b, r1)) for i in range(n)], [(i, (i+1) % n, (i+1) % n+n, i+n) for i in range(n)]+([tuple(range(n))[::-1], tuple(range(n, 2*n))] if cap else []), m)
    def line(s, P, r0, n=5, m=CABLE):
        for a, b in zip(P, P[1:]): s.rod(a, b, r0, r0, n, m, False)
    def hang(s, a, b, sag, r0=.06, k=7, m=CABLE, n=4): a, b = V(a), V(b); s.line([a.lerp(b, i/k)-V((0, 0, sag*4*(i/k)*(1-i/k))) for i in range(k+1)], r0, n, m)
    def ring(s, c, R_, w, d, ax=None, n=40, m=0, a0=0., a1=360.):      # flat hoop standing in the xz plane: radius, width, depth; ax turns it
        A = ax or M.Identity(3); full = a1-a0 >= 359.9; k = n if full else n+1; vs = []; fs = []
        for i in range(k):
            a = math.radians(a0+(a1-a0)*i/n)
            for rr, y in ((R_-w/2, -d/2), (R_+w/2, -d/2), (R_+w/2, d/2), (R_-w/2, d/2)): vs.append(V(c)+A@V((rr*math.cos(a), y, rr*math.sin(a))))
        for i in range(n):
            j = (i+1) % k; fs += [(4*i+q, 4*j+q, 4*j+(q+1) % 4, 4*i+(q+1) % 4) for q in range(4)]
        if not full: fs += [(0, 1, 2, 3), (4*n+3, 4*n+2, 4*n+1, 4*n)]
        s.add(vs, fs, m)
    def halo(s, c, R_, ax=None, spokes=36, m=DARK, w=None, spike=.16, inner=.62, gap=(), th=1.):   # the faith's sign: a double hoop, thin spokes past the rim, never a full disc
        A = ax or M.Identity(3); w = w or R_*.05
        s.ring(c, R_, w, w*1.4*th, A, 56, m); s.ring(c, R_*inner, w*.7, w*th, A, 40, m)
        for i in range(spokes):
            if i in gap: continue
            a = 2*math.pi*i/spokes; u = V((math.cos(a), 0, math.sin(a))); l = 1+spike*(1 if i % 3 == 0 else .45); s.rod(V(c)+A@(u*R_*inner), V(c)+A@(u*R_*l), w*.22*th, w*.10*th, 4, m)
    def build(s, name, S=1., link=True, smooth=False):
        me = bpy.data.meshes.new(name); me.from_pydata(s.v, [], s.f); [me.materials.append(x) for x in slots(S)]; me.polygons.foreach_set("material_index", s.m); me.update(); uv = me.uv_layers.new(name="m"); co = np.array(s.v); d = np.zeros((len(me.loops), 2))
        for p in me.polygons:
            n = p.normal; h = abs(n.z) > .8
            u = V((1, 0, 0)) if h else V((-n.y, n.x, 0)).normalized(); w = n.cross(u); j = (hash(p.index//6) % 7)*.37
            for l in p.loop_indices: c = co[me.loops[l].vertex_index]; d[l] = (c@np.array(u)+j, c@np.array(w))
        uv.data.foreach_set("uv", d.ravel()); o = bpy.data.objects.new(name, me)
        if link: sc.collection.objects.link(o)
        return o
def put(src, loc, turn=0., scale=1., tilt=(0, 0)):
    o = src.copy(); sc.collection.objects.link(o); o.location = loc; o.rotation_euler = (tilt[0], tilt[1], turn); o.scale = (scale,)*3 if not hasattr(scale, "__len__") else scale; return o
def greeble(b, x0, x1, z0, z1, y, n, q, big=1.):                       # boxes, ducts and small pipes on a face that looks to -y
    for _ in range(n):
        w, h = q.uniform(.4, 1.6)*big, q.uniform(.3, 1.4)*big; x, z = q.uniform(x0, x1-w), q.uniform(z0, max(z0+.01, z1-h)); k = q.random()
        if k < .55: b.box((x+w/2, y-.12*big, z), (w, .35*big, h), q.choice((STEEL, DARK, DARK, RUST)))
        elif k < .85: b.rod((x, y-.15*big, z), (x, y-.15*big, min(z1, z+h*3)), .09*big, None, 6, q.choice((DARK, RUST)))
        else: b.rod((x, y-.15*big, z), (min(x1, x+w*3), y-.15*big, z), .08*big, None, 6, DARK)
# ------------------------------------------------------------------ the pieces
def wall(q=None, W=12., H=9.):                                         # leaning plate face in overlapping courses, ribs, a pipe along the foot, a walk on top: no teeth, no arrow slits
    q = q or random.Random(1); b = B(); T = 3.2; back = lambda z: .20*z
    b.box((0, .6, 0), (W, T, H), DARK, 0, (1, .55), .7)
    for i, (z, h) in enumerate(((0, 2.6), (2.35, 2.6), (4.7, 2.4), (6.9, 2.0))):
        n = (3, 4, 3, 5)[i]
        for k in range(n):
            w = W/n; b.box((-W/2+w*(k+.5), -1.22+back(z)-.10*(k % 2), z), (w-.10, .34, h), q.choice((STEEL, STEEL, DARK, RUST)), 0, (1, 1), back(h)+.18)
    for x in (-W/2+.4, -W/6, W/6, W/2-.4): b.box((x, -1.35, 0), (.62, 1.5, H+.55), DARK, 0, (1, .55), back(H)*.93)
    for z, r0 in ((.75, .42), (1.75, .24)): b.rod((-W/2, -2.15, z), (W/2, -2.15, z), r0, None, 10, RUST if r0 > .3 else DARK); [b.rod((x, -2.15, z), (x+.28, -2.15, z), r0*1.28, None, 10, DARK) for x in (-W/2+.02, -W/6, W/6)]
    b.box((0, 1.2, H), (W, 2.6, .3), STEEL); [b.rod((x, 0, H+.3), (x, 0, H+1.4), .045, None, 5, DARK) for x in np.linspace(-W/2+.2, W/2-.2, 7)]; [b.rod((-W/2, 0, z), (W/2, 0, z), .035, None, 5, DARK) for z in (H+.85, H+1.4)]
    for x in (-W/6, W/6):
        for k in range(5): b.hang((x+.3*(k-2)*.3, -.05+.02*k, H-.6), (x+W/3-.3, -.35, H-1.2-.2*k), 1.2+.35*k, .05)
    greeble(b, -W/2+1, W/2-1, 2.8, 6.5, -.55, 9, q); b.box((W/6+1.6, -.62, 6.9), (.34, .3, .34), LAMP); return b
def pylon(H=20.):                                                      # the cable mast: a thin three-legged frame that carries the looms, with one red lamp
    b = B(); L = [(0, -1.6), (1.4, .8), (-1.4, .8)]; top = .28
    for x, y in L: b.rod((x, y, 0), (x*top, y*top, H), .16, .10, 6, DARK)
    for i in range(9):
        z0, z1 = H*i/9, H*(i+1)/9; f = lambda z: 1-(1-top)*z/H
        for (x, y), (u, v) in zip(L, L[1:]+L[:1]): b.rod((x*f(z0), y*f(z0), z0), (u*f(z1), v*f(z1), z1), .055, None, 4, DARK); b.rod((x*f(z1), y*f(z1), z1), (u*f(z1), v*f(z1), z1), .05, None, 4, DARK)
    for z, w in ((H*.80, 3.4), (H*.93, 2.3)):
        b.box((0, 0, z), (w*2, .22, .28), DARK)
        for x in (-w, -w*.55, w*.55, w): b.rod((x, 0, z-.75), (x, 0, z), .15, .09, 7, RUST)
    b.halo((0, -.1, H+1.5), 1.25, spokes=18, w=.09); b.rod((0, 0, H), (0, 0, H+1.5), .07, None, 5, DARK); b.box((0, -.2, H-.2), (.3, .3, .3), LAMP); b.box((0, 0, 0), (4.4, 4., .5), DARK, 0, (.8, .8)); return b
def stack(H=30., q=None):                                              # chimney: flared foot, bands, pipes climbing it, the hoop round its mouth lying flat
    q = q or random.Random(3); b = B(); zs = [0, .16*H, .45*H, .78*H, H]; rs = [3.3, 2.1, 1.85, 1.6, 1.75]
    for i in range(4): b.rod((0, 0, zs[i]), (0, 0, zs[i+1]), rs[i], rs[i+1], 14, (DARK, STEEL, RUST, DARK)[i], i in (0, 3))
    for z in np.arange(.2, .97, .095)*H: r0 = float(np.interp(z, zs, rs)); b.rod((0, 0, z), (0, 0, z+.35), r0+.16, None, 14, DARK)
    for a in (200, 230, 262, 300): a = math.radians(a); P = [(math.cos(a)*(float(np.interp(z, zs, rs))+.35), math.sin(a)*(float(np.interp(z, zs, rs))+.35), z) for z in (0, .16*H, .45*H, q.uniform(.6, .9)*H)]; b.line(P, q.uniform(.14, .26), 6, q.choice((DARK, RUST)))
    A = M.Rotation(math.pi/2, 3, "X"); b.halo((0, 0, H*.90), 3.5, A, 24, DARK, .2, .2, .5); b.rod((0, 0, H-.02), (0, 0, H+.02), 1.4, None, 14, GLOW); b.box((0, -2.1, H*.80), (.4, .4, .4), LAMP); return b
def gate(H=26., open_=.16, glow_=True):                                # two leaning towers, one slab that drops between them, the great hoop over it with looms combed down on both sides
    q = random.Random(9); b = B(); G = 11.
    for s in (-1, 1):
        b.box((s*(G/2+5), 2, 0), (10, 13, H), DARK, 0, (.62, .5), 1.2)
        for z, h, w in ((0, 6, 9.4), (5.6, 6.5, 8.6), (11.7, 6.5, 7.6), (17.6, 6.6, 6.8)):
            for k in (-1, 1): b.box((s*(G/2+5)+k*w/4, -4.75+z*.165, z), (w/2-.12, .55, h), q.choice((STEEL, STEEL, RUST)), 0, (.94, 1), h*.165+.12)
        for x in (.2, 5, 9.8): b.box((s*(G/2+x), -4.7, 0), (.8, 2.1, H+1), DARK, 0, (1, .5), H*.165)
        for k in range(3): b.rod((s*(G/2+2+k*2.6), -6.1, 0), (s*(G/2+2+k*2.2), -3.7+.0*k, 13+k*2.5), .42-.06*k, None, 9, (RUST, DARK, DARK)[k]); b.rod((s*(G/2+2+k*2.6), -6.1, 0), (s*(G/2+2+k*2.6), -6.1, .9), .7, None, 9, DARK)
        greeble(b, *(sorted((s*(G/2+1), s*(G/2+9)))), 4, 17, -3.6, 16, q, 1.4); b.box((s*(G/2+5), -1.8, H-1.5), (.6, .5, .6), LAMP); b.box((s*(G/2+.9), -5.6, 3.2), (.35, .35, .35), LAMP)
    lift = H*open_; b.box((0, 1.4, lift), (G+1, 2.0, 15.5), STEEL); b.box((0, 3.4, lift+14), (G+4, 1.2, H-lift-13), DARK)
    for z in np.arange(lift+.4, lift+15, 2.5): b.box((0, .25, z), (G, .5, 2.2), q.choice((STEEL, RUST, DARK)), 0, (1, .7)); [b.rod((x, 0, z+.35), (x, .3, z+.35), .16, None, 6, DARK) for x in np.linspace(-G/2+.8, G/2-.8, 7)]
    for k in range(9): b.box((-G/2+.9+k*(G-1.8)/8, 1.2, lift-1.3), (.55, 1.1, 1.35), DARK, 0, (1.4, 1.2))
    for x in (-3.6, 3.6): [b.box((x, .9, z), (.5 if i % 2 else .22, .22 if i % 2 else .5, .8), RUST) for i, z in enumerate(np.arange(lift+15.3, H+.6, .7))]
    b.box((0, 2.2, H-1.5), (G+9, 6, 3.6), DARK, 0, (.92, .8)); b.rod((-G/2-4, -1.1, H-.2), (G/2+4, -1.1, H-.2), .55, None, 10, RUST)
    c = (0, -.6, H+7.2); b.halo(c, 7.6, None, 48, DARK, .42, .20, .60); b.ring(c, 3.1, .9, 1.3, None, 28, STEEL); b.rod((0, .3, H+7.2), (0, -1.1, H+7.2), 2.2, 1.5, 18, STEEL); b.box((0, -1.35, H+6.25), (.34, .3, 1.9), GLOW)
    for s in (-1, 1):
        b.box((s*4.6, .4, H+1.5), (.9, 1.4, 6.6), DARK, 0, (.6, .7))
        for k in range(16): a = math.radians(8+k*5.2); p = (s*math.cos(a)*7.3, -.5, H+7.2+math.sin(a)*7.3-2*math.sin(a)); b.hang(p, (s*(G/2+1.2+k*.50), -3.3+.1*(k % 3), H-6.5-(k*7 % 5)), 2.2+.24*(k % 5), .10 if k % 4 else .2, 9)
    b.box((0, 5.2, 0), (G, .4, 17), GLOW if glow_ else DARK); return b
def crane(H=22., reach=17., load=True):                                # the arm that lifts new bodies out of the works
    b = B(); b.box((0, 0, 0), (5, 5, 1.6), DARK, 0, (.8, .8)); b.box((0, 0, 1.6), (2.6, 2.6, H-5), STEEL, 0, (.72, .72)); [b.box((0, 0, z), (2.75, 2.75, .4), DARK) for z in np.arange(4, H-4, 3.2)]; b.rod((0, 0, H-3.6), (0, 0, H-2.2), 2.1, None, 14, RUST); b.box((0, .6, H-2.2), (3.4, 5.2, 3.0), DARK, 0, (.8, .8))
    a, z = V((0, -1.5, H-.6)), V((0, -reach, H+3.2)); n = 9
    for x, dz in ((-.8, 0), (.8, 0), (0, 1.7)): b.rod(a+V((x, 0, dz)), z+V((x*.35, 0, dz*.35)), .17, .11, 6, STEEL)
    for i in range(n):
        p, q_ = a.lerp(z, i/n), a.lerp(z, (i+1)/n); f, g = 1-.65*i/n, 1-.65*(i+1)/n
        for x in (-.8, .8): b.rod(p+V((x*f, 0, 0)), q_+V((0, 0, 1.7*g)), .07, None, 4, DARK); b.rod(q_+V((x*g, 0, 0)), q_+V((0, 0, 1.7*g)), .06, None, 4, DARK)
    b.rod((0, .5, H+.8), (0, 1.5, H+6.2), .3, .2, 6, DARK); b.hang((0, 1.5, H+6.2), z+V((0, 0, .5)), .3, .07); b.hang((0, 1.5, H+6.2), (0, 6.2, H-1), .2, .09); b.box((0, 6.2, H-3.4), (3, 2, 2.8), RUST)
    for x in (-.35, .35): b.rod(z+V((x, .3, 0)), z+V((x*.5, .3, -7.5)), .045, None, 4, CABLE)
    h = z+V((0, .3, -9)); b.box(h+V((0, 0, .5)), (.9, .5, 1.1), RUST); [b.line([h+V((0, 0, .5)), h+V((math.cos(t)*1.3, math.sin(t)*1.3, .1)), h+V((math.cos(t)*1.1, math.sin(t)*1.1, -1.1))], .12, 5, DARK) for t in np.arange(4)*math.pi/2+.4]
    for k in range(7): b.hang((.5-.15*k, 0, H-1), (1.25, -1.35+.2*k, 2.2), -.2, .06, 4)
    b.box((0, -reach+.2, H+3.6), (.3, .3, .3), LAMP); return b
def shrine():                                                          # niche: a thick frame, a faceless head under a thin hoop, its body only cables that run down into the floor
    b = B(); b.box((0, 1.2, 0), (5.4, 1.4, 7.4), DARK, 0, (.86, .7), .25)
    for s in (-1, 1): b.box((s*2.35, -.1, 0), (.95, 2.4, 7.0), STEEL, 0, (.8, .62), .35); b.rod((s*2.35, -1.45, 0), (s*2.2, -.7, 6.4), .17, None, 7, RUST); b.box((s*1.75, -.55, 0), (.22, 1.7, 6.3), DARK, 0, (1, .7), .2)
    b.box((0, .05, 6.4), (5.6, 2.3, 1.1), STEEL, 0, (.8, .8)); b.box((0, -.5, 0), (5.2, 3.0, .55), DARK, 0, (.92, .85)); b.box((0, -.75, .55), (3.0, 1.7, .35), RUST)
    c = V((0, -.35, 4.55)); b.halo((0, .02, 4.75), 1.28, None, 30, DARK, .055, .2, .72)
    prof = [(-.50, .16), (-.34, .27), (-.05, .36), (.22, .37), (.42, .28), (.54, .08)]
    for (z0, r0), (z1, r1) in zip(prof, prof[1:]): b.rod(c+V((0, 0, z0)), c+V((0, 0, z1)), r0, r1, 14, STEEL, False)
    b.box(c+V((0, -.37, .02)), (.075, .06, .26), GLOW); b.box(c+V((0, .1, -1.0)), (1.25, .5, .55), DARK, 0, (.4, .7))
    q = random.Random(5)
    for k in range(34): x = (k-16.5)/16.5; b.line([c+V((x*.26, .05-.12*(k % 3), -.35)), c+V((x*.62, -.16-.1*(k % 3), -.95)), c+V((x*.50, -.24-.08*(k % 4), -2.2)), c+V((x*(1.0+.25*(k % 2)), -.5-.16*(k % 5), -3.62))], .036+.03*(k % 5 == 0), 5, q.choice((CABLE, CABLE, CABLE, RUST)))
    for k in range(9): x = -1.35+k*.3375; b.rod((x, -1.35, .9), (x, -1.35, 1.0+.10*(k*5 % 4)), .055, None, 6, RUST); b.rod((x, -1.35, 1.0+.10*(k*5 % 4)), (x, -1.35, 1.07+.10*(k*5 % 4)), .04, .02, 5, GLOW)
    return b
def cables(L=18.):                                                     # the loom: a thick rope of cables slung from frames, strands hanging out of it
    b = B(); n = 2; q = random.Random(7); T = 4.6
    for i in range(n+1):
        x = -L/2+L*i/n; [b.rod((x, s*1.7, 0), (x, s*.35, T+.9), .17, .12, 6, DARK) for s in (-1, 1)]; b.box((x, 0, T-.1), (.3, 1.9, .28), RUST); b.ring((x, 0, T-.75), .78, .16, .3, M.Rotation(math.pi/2, 3, "Z"), 16, DARK); b.box((x, 0, 0), (.9, 4.2, .3), DARK)
    for k in range(26):
        a = k*2.4; f = math.sqrt(k/26)*.62; u, w = f*math.cos(a), f*math.sin(a); r0 = .15 if k % 5 == 0 else .085
        for i in range(n): b.hang((-L/2+L*i/n, u, T-.75+w), (-L/2+L*(i+1)/n, u*1.1, T-.75+w), 1.35+.18*(k % 4)+(.5 if k % 9 == 0 else 0), r0, 9, CABLE if k % 7 else RUST, 6)
    for k in range(11): x = -L/2+L*q.random(); b.hang((x, q.uniform(-.4, .4), T-1.7), (x+q.uniform(-.8, .8), q.uniform(-.5, .5), q.uniform(0, 1.6)), .12, .045, 4)
    return b
def furnace():                                                         # the works itself: a mouth with a hoop round it, a hood, louvres, two stubs
    q = random.Random(12); b = B(); W, D, H = 17., 12., 12.; b.box((0, D/2, 0), (W, D, H), DARK, 0, (.80, .8), 0)
    for i, (z, h) in enumerate(((0, 4.2), (4.0, 4.2), (8.0, 4.0))):
        for s in (-1, 1): b.box((s*(W/2-2.2-.45*i), -.05+z*.10, z), (4.1, .6, h), q.choice((STEEL, RUST)), 0, (.94, 1), h*.10+.1)
    c = (0, -.55, 5.0); b.ring(c, 3.75, 1.1, 2.0, None, 32, STEEL); b.ring((0, -1.4, 5.), 4.15, .34, .5, None, 32, RUST); b.halo((0, .3, 5.0), 5.9, None, 40, DARK, .26, .16, .70); b.rod((0, .2, 5.0), (0, .25, 5.0), 3.3, None, 28, GLOW)
    for k in range(7): b.box((-2.7+k*.9, -.35, 1.9 if abs(k-3) < 3 else 3.1), (.20, .3, 6.2 if abs(k-3) < 3 else 3.8), DARK)
    b.box((0, -2.8, 0), (6.4, 5.2, 1.0), DARK, 0, (.9, .9)); [b.rod((x, -5.6, .55), (x, -.2, 1.15), .16, None, 6, RUST) for x in (-2, -1, 0, 1, 2)]
    b.box((0, 0, 10.4), (11, 3.4, 1.2), STEEL, 0, (.86, .5), .9)
    for s in (-1, 1):
        [b.box((s*6.1, -.5+.0*k, 1.2+k*.55), (2.6, .5, .16), DARK) for k in range(5)]; b.rod((s*5.4, 5.5, H-1), (s*5.4, 5.5, H+5.5), 1.25, 1.05, 12, RUST); b.rod((s*5.4, 5.5, H+5.4), (s*5.4, 5.5, H+6.2), 1.4, None, 12, DARK); b.line([(s*7.6, -.8, 0), (s*7.3, -.6, 7), (s*5.4, 1.5, H), (s*5.4, 4.5, H+2)], .38, 8, DARK); b.box((s*4.9, -.9, 8.7), (.32, .3, .32), LAMP)
    greeble(b, -W/2+1, W/2-1, 8.6, 10.3, .8, 14, q); return b
def pipe(L=10.):                                                       # the great main, with a flange and a bend that goes into the ground
    b = B(); z = 2.1; P = [(-L/2, 0, z), (L/2-2, 0, z), (L/2-.6, 0, z-.45), (L/2, 0, z-1.6), (L/2, 0, -.6)]
    for a, c in zip(P, P[1:]): b.rod(a, c, 1.15, None, 14, RUST if a[0] < 0 else STEEL, True)
    for x in np.arange(-L/2, L/2-1.9, 2.6): b.rod((x, 0, z), (x+.3, 0, z), 1.4, None, 14, DARK); b.box((x+.15, 0, 0), (.5, 2.6, 1.6), DARK, 0, (1, .7))
    b.rod((0, -1.1, z), (0, -1.7, z), .28, None, 8, DARK); b.ring((0, -1.75, z), .55, .1, .1, None, 14, RUST); [b.rod((0, -1.75, z), (.5*math.cos(t), -1.75, z+.5*math.sin(t)), .03, None, 4, RUST) for t in np.arange(3)*2.09]; return b
def bridge(L=14., H=8.):                                               # overhead rail: two legs, a beam, the hooks that carry bodies along it
    b = B()
    for x in (-L/2, L/2):
        for s in (-1, 1): b.rod((x, s*2.2, 0), (x, s*.6, H), .24, .18, 6, DARK)
        b.box((x, 0, H-.3), (.7, 2.2, .7), RUST); b.rod((x, -1.8, 2), (x, .9, 6), .08, None, 4, DARK)
    b.box((0, 0, H), (L+2, .55, .9), STEEL); [b.box((0, s*.35, H-.12), (L+2, .28, .14), DARK) for s in (-1, 1)]
    for x in np.linspace(-L/2+1.6, L/2-1.6, 4): b.box((x, 0, H-.75), (.6, .7, .6), DARK); b.rod((x, 0, H-2.7), (x, 0, H-.7), .05, None, 4, CABLE); b.ring((x, 0, H-2.95), .26, .08, .08, None, 10, RUST, 0, 300)
    return b
def lamp(H=5.5):                                                       # a leaning post with one caged lamp
    b = B(); b.box((0, 0, 0), (.8, .8, .35), DARK); b.rod((0, 0, 0), (0, -.35, H), .11, .08, 6, DARK); b.rod((0, -.35, H), (0, -1.3, H-.15), .07, None, 5, DARK); b.box((0, -1.3, H-.75), (.34, .34, .5), GLOW); [b.box((0, -1.3, z), (.5, .5, .08), DARK) for z in (H-.8, H-.52, H-.27)]; b.hang((0, -.3, H-.4), (.5, .2, 0), .3, .035, 5); return b
def ruin(w=10., d=8., floors=3, seed=0, face=1):                       # an old human house of cast concrete: floors, window bays; the side that looks to the foundry (+y) is shot away
    q = random.Random(seed); b = B(); h = 3.2; n, k = int(w//2.5), int(d//2.5); cut = lambda f, t: q.random() < (.10+.28*f/max(1, floors-1)+(.45 if t else 0))
    for f in range(floors):
        z = f*h
        if f: b.box((q.uniform(-.1, .1)*w*(f == floors-1), -.12*d*(f == floors-1), z-.22), (w*(1 if f < floors-1 else .72), d*(1 if f < floors-1 else .7), .24), CONC, 0)
        for side, y in ((0, -d/2), (1, d/2)):
            for i in range(n):
                if cut(f, side): continue
                x = -w/2+w*(i+.5)/n; p = w/n; b.box((x, y, z), (p, .26, .95), CONC); b.box((x, y, z+2.35), (p, .26, .75), CONC); b.box((x-p*.38, y, z+.95), (p*.24, .26, 1.4), CONC); b.box((x+p*.38, y, z+.95), (p*.24, .26, 1.4), CONC)
        for s in (-1, 1):
            for i in range(k):
                if cut(f, 0): continue
                y = -d/2+d*(i+.5)/k; p = d/k; b.box((s*w/2, y, z), (.26, p, 1.0), CONC); b.box((s*w/2, y, z+2.35), (.26, p, .75), CONC); b.box((s*w/2, y-p*.36, z+1.), (.26, p*.28, 1.35), CONC); b.box((s*w/2, y+p*.36, z+1.), (.26, p*.28, 1.35), CONC)
    for x in np.linspace(-w/2, w/2, n//2+1):
        for y in (-d/2, 0, d/2): t = h*floors*q.uniform(.55, 1.); b.box((x, y, 0), (.36, .36, t), CONC); [b.rod((x+dx, y, t), (x+dx*2.5, y+q.uniform(-.3, .3), t+q.uniform(.4, 1.1)), .02, None, 4, RUST) for dx in (-.1, .1)]
    for _ in range(26): s = q.uniform(.3, 1.5); b.box((q.uniform(-.6, .6)*w, d/2+q.uniform(-1, 3.5), -.2), (s, s*q.uniform(.5, 1), s*.6), CONC, q.uniform(0, 3), (q.uniform(.6, 1), .8))
    return b
def wire(L=8., seed=0):                                                # pickets and coils of wire
    q = random.Random(seed); b = B()
    for i in range(int(L/2)+1): x = -L/2+2*i; b.rod((x, 0, -.2), (x+q.uniform(-.2, .2), q.uniform(-.2, .2), 1.15), .03, None, 4, RUST)
    for off in (-.25, .3): P = [(-L/2+L*i/90, off+.42*math.cos(i*.9)+.0, .46+.42*math.sin(i*.9)) for i in range(91)]; b.line(P, .012, 3, RUST)
    return b
# ------------------------------------------------------------------ the dead
def mule():                                                            # the humans' carrier: a plain painted box on four legs. Not of the faith: no hoop, no looms
    b = B(); b.box((0, 0, 1.15), (1.05, 2.3, .62), PAINT, 0, (.86, .94)); b.box((0, -1.25, 1.28), (.62, .5, .42), PAINT, 0, (.8, .7), .06); b.box((0, -1.50, 1.40), (.40, .05, .12), DARK); b.box((0, .35, 1.77), (.9, 1.2, .07), DARK)
    for x, y, w, d, h in ((-.2, .1, .42, .5, .34), (.25, .62, .38, .55, .42), (-.18, .75, .4, .4, .26)): b.box((x, y, 1.84), (w, d, h), RUST if w > .4 else PAINT)
    for sx in (-1, 1):
        for y, k in ((-.8, -.34), (.85, .30)): b.rod((sx*.5, y, 1.35), (sx*.76, y, 1.35), .17, None, 8, DARK); b.rod((sx*.72, y, 1.35), (sx*.80, y+k, .72), .105, .08, 6, PAINT); b.rod((sx*.80, y+k, .72), (sx*.76, y+k*.1, .05), .07, .05, 6, DARK); b.box((sx*.76, y+k*.1, 0), (.2, .32, .07), DARK)
    return b
def strider(pose=0):                                                   # the humans' war walker, 4.6 m: a hull on two legs, one gun arm, one arm that lifts
    b = B(); z = (3.0, 1.5)[pose]; b.box((0, 0, z), (1.9, 1.6, 1.35), PAINT, 0, (.82, .8), .1); b.box((0, -.92, z+.45), (1.1, .5, .55), PAINT, 0, (.8, .6), .12); b.box((0, -1.17, z+.66), (.75, .05, .13), DARK); b.box((0, .95, z+.1), (1.5, .6, 1.1), RUST, 0, (.9, .8)); [b.rod((s*.45, 1.1, z+1.0), (s*.45, 1.15, z+1.9), .11, None, 7, DARK) for s in (-1, 1)]
    for s in (-1, 1):
        hip = V((s*.72, 0, z+.1)); knee, foot = ((V((s*.95, -.75, 1.75)), V((s*.95, .25, .12))) if not pose else ((V((s*1.05, -1.35, 1.25)), V((s*1.05, -1.0, .12))) if s < 0 else (V((s*1.05, -.4, .25)), V((s*1.05, 1.5, .18)))))
        b.rod(hip+V((-.2*s, 0, 0)), hip+V((.35*s, 0, 0)), .33, None, 9, DARK); b.rod(hip, knee, .25, .2, 7, PAINT); b.rod(knee, foot, .19, .14, 7, DARK); b.box(foot-V((0, .15, .12)), (.62, 1.15, .2), PAINT)
        sh = V((s*1.1, 0, z+1.0)); b.rod(sh-V((s*.3, 0, 0)), sh+V((s*.25, 0, 0)), .3, None, 9, DARK); el = sh+V((s*.35, -.1 if not pose else -.3, -.95)); b.rod(sh+V((s*.15, 0, 0)), el, .18, .15, 7, PAINT)
        if s > 0: b.rod(el, el+V((0, -1.9, -.1 if not pose else -.45)), .13, .09, 7, DARK); b.box(el+V((0, -.35, -.2)), (.36, .9, .4), PAINT)
        else: e = el+V((0, -.9, -.45)); b.rod(el, e, .14, .1, 7, DARK); [b.rod(e, e+V((d, -.35, -.2)), .05, .03, 4, DARK) for d in (-.15, 0, .15)]
    return b
def rifle(): b = B(); b.box((0, 0, 0), (.055, .09, .42), RUST, 0, (.8, .7)); b.box((0, 0, .40), (.05, .07, .36), DARK); b.rod((0, 0, .74), (0, 0, 1.22), .016, None, 5, DARK); b.box((0, -.08, .40), (.035, .09, .2), DARK, 0, (1, 1), .03); return b   # stands on its butt; turn it over for a marker
def load(path, name, one=True):                                        # an FBX as one object with its foot at 0, given the fog
    had = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=ART+path); new = [o for o in bpy.data.objects if o not in had]; bpy.context.view_layer.update(); ms = [o for o in new if o.type == "MESH"]
    for o in ms: o.data = o.data.copy(); o.data.transform(o.matrix_world); o.parent = None; o.matrix_world = M.Identity(4); [o.modifiers.remove(m) for m in list(o.modifiers)]
    rest = [o.name for o in new if o.type != "MESH"]; bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in ms]; bpy.context.view_layer.objects.active = ms[0]; bpy.ops.object.join(); o = bpy.context.object; o.name = name; [bpy.data.objects.remove(bpy.data.objects[x]) for x in rest]
    for s in o.material_slots:
        m = s.material
        if m and not m.get("f"):
            m["f"] = 1; t = m.node_tree; b = t.nodes.get("Principled BSDF"); g = nd(t, "ShaderNodeNewGeometry"); z = nd(t, "ShaderNodeSeparateXYZ"); t.links.new(g.outputs["Normal"], z.inputs[0]); v = nd(t, "ShaderNodeValue"); SNOW.append(v)
            f = math_(t, "MULTIPLY", rng(t, math_(t, "ADD", z.outputs[2], math_(t, "MULTIPLY", math_(t, "SUBTRACT", noisy(t, 4., 6.), .5), 1.2)), .55, .85), math_(t, "MINIMUM", v.outputs[0], 1.)); c = b.inputs["Base Color"]; src = c.links[0].from_socket if c.links else tuple(c.default_value)[:3]; t.links.new(mixc(t, f, src, (.62, .64, .67)), c); me_ = b.inputs["Metallic"]; mv = me_.links[0].from_socket if me_.links else me_.default_value; t.links.new(math_(t, "MULTIPLY", math_(t, "SUBTRACT", 1., f), mv), me_); fog(m, b.outputs[0])
            for e in ("Emission Strength",):
                if "Eye" in m.name: gv = nd(t, "ShaderNodeValue"); GLOWS.append((gv, 5.)); b.inputs["Emission Color"].default_value = (1, .3, .06, 1); [t.links.remove(l) for i in ("Emission Color", e) for l in list(b.inputs[i].links)]; t.links.new(gv.outputs[0], b.inputs[e])
    [c.objects.unlink(o) for c in list(o.users_collection)]; return o
def dead(): return [load(f"Props/CrashField/v02_stage1/CF_Crewman_{n}.fbx", n) for n in ("Side", "Slumped")]
def raider(): return load("Creatures/Raider5/model_v01/Raider5_model_v01.fbx", "raider")
# ------------------------------------------------------------------ land, light, camera
def land(f, x0, x1, y0, y1, nx, ny, mat, dirt=None, name="land"):      # f(X, Y) -> Z on arrays
    X, Y = np.meshgrid(np.linspace(x0, x1, nx), np.linspace(y0, y1, ny)); Z = f(X, Y); me = bpy.data.meshes.new(name); me.vertices.add(nx*ny); me.vertices.foreach_set("co", np.stack([X, Y, Z], -1).ravel()); i = np.arange(nx*ny).reshape(ny, nx); q = np.stack([i[:-1, :-1], i[:-1, 1:], i[1:, 1:], i[1:, :-1]], -1).reshape(-1, 4)
    me.loops.add(q.size); me.loops.foreach_set("vertex_index", q.ravel()); me.polygons.add(len(q)); me.polygons.foreach_set("loop_start", np.arange(len(q))*4); me.polygons.foreach_set("loop_total", np.full(len(q), 4)); me.update(calc_edges=True); me.polygons.foreach_set("use_smooth", np.ones(len(q), bool)); me.materials.append(mat)
    a = me.attributes.new("dirt", "FLOAT", "POINT"); a.data.foreach_set("value", (dirt(X, Y) if dirt else np.zeros_like(X)).ravel().astype(np.float32)); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); return o
def vnoise(X, Y, s, seed=0):                                           # smooth value noise on arrays, -1..1
    g = np.random.default_rng(seed).uniform(-1, 1, (257, 257)); x, y = X/s, Y/s; i, j = np.floor(x).astype(int), np.floor(y).astype(int); u, w = x-i, y-j; u, w = u*u*u*(u*(u*6-15)+10), w*w*w*(w*(w*6-15)+10); G = lambda a, b: g[a % 256, b % 256]
    return (G(i, j)*(1-u)+G(i+1, j)*u)*(1-w)+(G(i, j+1)*(1-u)+G(i+1, j+1)*u)*w
def fbm(X, Y, s, n=5, seed=0, ridge=False, gain=.5):
    o, a = np.zeros_like(X), 1.
    for k in range(n): v = vnoise(X+37.7*k, Y-21.3*k, s/2**k, seed+k); o += a*((1-np.abs(v))*2-1 if ridge else v); a *= gain
    return o
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; t = w.node_tree; bg = t.nodes["Background"]; bg2 = nd(t, "ShaderNodeBackground"); lp = nd(t, "ShaderNodeLightPath"); mw = nd(t, "ShaderNodeMixShader"); t.links.new(lp.outputs["Is Camera Ray"], mw.inputs[0]); t.links.new(bg.outputs[0], mw.inputs[1]); t.links.new(bg2.outputs[0], mw.inputs[2]); t.links.new(mw.outputs[0], t.nodes["World Output"].inputs[0])
tc = nd(t, "ShaderNodeTexCoord"); sz = nd(t, "ShaderNodeSeparateXYZ"); t.links.new(tc.outputs["Generated"], sz.inputs[0]); cl = nd(t, "ShaderNodeTexNoise"); cl.inputs["Scale"].default_value = 2.2; cl.inputs["Detail"].default_value = 6; q_ = nd(t, "ShaderNodeVectorMath", operation="MULTIPLY"); q_.inputs[1].default_value = (1, 1, 3.5); t.links.new(tc.outputs["Generated"], q_.inputs[0]); t.links.new(q_.outputs[0], cl.inputs["Vector"])
low, high = nd(t, "ShaderNodeRGB"), nd(t, "ShaderNodeRGB"); skyf = rng(t, math_(t, "ADD", sz.outputs[2], math_(t, "MULTIPLY", math_(t, "SUBTRACT", cl.outputs[0], .5), .35)), .02, .42); t.links.new(mixc(t, skyf, low.outputs[0], high.outputs[0]), bg2.inputs[0])
sl = bpy.data.lights.new("sun", "SUN"); sun = bpy.data.objects.new("sun", sl); sc.collection.objects.link(sun); sl.angle = .5
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.clip_end = 20000; cam.data.sensor_fit = "VERTICAL"
def look(a, b, fv=50): cam.location = a; cam.rotation_euler = (V(b)-V(a)).to_track_quat("-Z", "Y").to_euler(); cam.data.angle_y = math.radians(fv)
def light(kind, fogd=.006, lowd=0., top=20., bottom=0., snow=1., lit=1., amb=1., sund=None, turn=-50):
    c, seen, up, s, lift = {"day": ((.315, .32, .33), (.40, .41, .43), (.47, .48, .50), .55, .16), "night": ((.030, .040, .054), (.040, .053, .068), (.010, .014, .020), .10, .0)}[kind]; c = tuple(x*amb for x in c)
    bg.inputs[0].default_value = (*c, 1); low.outputs[0].default_value = (*seen, 1); high.outputs[0].default_value = (*up, 1); sl.energy = s if sund is None else sund; sl.color = (1, 1, 1) if kind == "day" else (.6, .75, 1); sun.rotation_euler = (math.radians(46), 0, math.radians(turn))
    for k, e in FOG: [setattr(n.outputs[0], "default_value", x) for n, x in zip(k, (fogd, lowd, top, bottom))]; e.inputs[0].default_value = (*seen, 1)
    for n in SNOW: n.outputs[0].default_value = snow
    for n, p in GLOWS: n.outputs[0].default_value = p*lit
    for n in LIFT: n.outputs[0].default_value = lift
def fire(loc, power, size=1., col=(1, .36, .09)): l = bpy.data.lights.new("f", "POINT"); l.energy = power; l.color = col; l.shadow_soft_size = size; o = bpy.data.objects.new("f", l); o.location = loc; sc.collection.objects.link(o); return o
def smoke(p, h, r0, r1, drift=(1, 0), col=(.05, .055, .06), dens=.8, n=7, seed=0):   # a plume: soft cards turned to the camera
    q = random.Random(seed); key = f"smoke{col}{dens}"
    if key not in MATS:
        m = bpy.data.materials.new(key); m.use_nodes = True; t = m.node_tree; tr = nd(t, "ShaderNodeBsdfTransparent"); e = nd(t, "ShaderNodeEmission"); e.inputs[0].default_value = (*col, 1); x = nd(t, "ShaderNodeMixShader"); c = nd(t, "ShaderNodeTexCoord"); g = nd(t, "ShaderNodeVectorMath", operation="LENGTH"); s = nd(t, "ShaderNodeVectorMath", operation="SUBTRACT"); s.inputs[1].default_value = (.5, .5, 0); t.links.new(c.outputs["UV"], s.inputs[0]); t.links.new(s.outputs[0], g.inputs[0])
        oi = nd(t, "ShaderNodeObjectInfo"); nz = nd(t, "ShaderNodeTexNoise", noise_dimensions="4D"); nz.inputs["Scale"].default_value = 3.2; nz.inputs["Detail"].default_value = 6; t.links.new(c.outputs["UV"], nz.inputs["Vector"]); t.links.new(math_(t, "MULTIPLY", oi.outputs["Random"], 40.), nz.inputs["W"])
        f = math_(t, "MULTIPLY", rng(t, math_(t, "ADD", g.outputs["Value"], math_(t, "MULTIPLY", math_(t, "SUBTRACT", nz.outputs[0], .5), .75)), .46, .12), math_(t, "MULTIPLY", oi.outputs["Alpha"], dens)); t.links.new(f, x.inputs[0]); t.links.new(tr.outputs[0], x.inputs[1]); t.links.new(e.outputs[0], x.inputs[2]); t.links.new(x.outputs[0], t.nodes["Material Output"].inputs[0]); m.surface_render_method = "BLENDED"; MATS[key] = m
    for i in range(n):
        f = i/(n-1); c = V(p)+V((drift[0]*h*f**1.4, drift[1]*h*f**1.4, h*f)); k = r0+(r1-r0)*f; bpy.ops.mesh.primitive_plane_add(size=2*k*1.9); o = bpy.context.object; o.location = c; o.rotation_euler = cam.rotation_euler; o.rotation_euler.rotate_axis("Z", q.uniform(0, 6)); o.color = (1, 1, 1, (1-f)**.8*.9+.05); o.data.materials.append(MATS[key]); o.visible_shadow = False
def shoot(p): r.filepath = p; bpy.ops.render.render(write_still=True); print("SHOT", p)

def drift(x, y, w, d, h, z=0., turn=0., m="ground", seed=0):           # a low mound of blown snow at the foot of something
    n, k = 22, 7; vs, fs = [(0, 0, h)], []; q = random.Random(seed)
    for j in range(1, k+1):
        for i in range(n): a = 2*math.pi*i/n; f = j/k; u = f*(1+.16*noise.noise(V((math.cos(a)*1.4+seed, math.sin(a)*1.4, .3)))); vs.append((u*w/2*math.cos(a), u*d/2*math.sin(a), h*(math.cos(f*math.pi)*.5+.5)-.25*f**4))
    fs += [(0, 1+i, 1+(i+1) % n) for i in range(n)]+[(1+(j-1)*n+i, 1+j*n+i, 1+j*n+(i+1) % n, 1+(j-1)*n+(i+1) % n) for j in range(1, k) for i in range(n)]
    me = bpy.data.meshes.new("drift"); me.from_pydata(vs, [], fs); me.materials.append(bpy.data.materials[m]); [setattr(p, "use_smooth", True) for p in me.polygons]; o = bpy.data.objects.new("drift", me); sc.collection.objects.link(o); o.location = (x, y, z); o.rotation_euler = (0, 0, turn); return o
def beam(a, b, r0, r1, power=.10):                                     # the tower's white light: never hidden by fog
    if "beam" not in MATS:
        m = bpy.data.materials.new("beam"); m.use_nodes = True; t = m.node_tree; x = nd(t, "ShaderNodeAddShader"); e = nd(t, "ShaderNodeEmission"); e.inputs[0].default_value = (.9, .95, 1, 1); e.inputs[1].default_value = power; lw = nd(t, "ShaderNodeLayerWeight"); t.links.new(math_(t, "MULTIPLY", math_(t, "POWER", math_(t, "SUBTRACT", 1., lw.outputs["Facing"]), 1.6), power), e.inputs[1]); t.links.new(e.outputs[0], x.inputs[0]); t.links.new(nd(t, "ShaderNodeBsdfTransparent").outputs[0], x.inputs[1]); t.links.new(x.outputs[0], t.nodes["Material Output"].inputs[0]); m.surface_render_method = "BLENDED"; m.use_backface_culling = True; MATS["beam"] = m
    a, b = V(a), V(b); q = (b-a).to_track_quat("Z", "Y").to_matrix(); n = 48; vs = [p+q@V((rr*math.cos(2*math.pi*i/n), rr*math.sin(2*math.pi*i/n), 0)) for p, rr in ((a, r0), (b, r1)) for i in range(n)]
    me = bpy.data.meshes.new("beam"); me.from_pydata(vs, [], [(i, (i+1) % n, (i+1) % n+n, i+n) for i in range(n)]); [setattr(p, "use_smooth", True) for p in me.polygons]; me.materials.append(MATS["beam"]); o = bpy.data.objects.new("beam", me); sc.collection.objects.link(o); o.visible_shadow = False
