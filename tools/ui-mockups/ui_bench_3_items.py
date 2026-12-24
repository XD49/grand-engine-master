"""UI-BENCH-3: 156 item pictures to fill a late bench. Art's models where there is one, the rest are my plain stand-ins.
   blender -b -P tools/ui-mockups/ui_bench_3_items.py [-- name ...]   -> reports/ui/ui-bench-3/_items/<item>.png"""
import os
import sys
import random
import bpy
HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, 'ui_frame_1_items.py'), encoding='utf-8').read().replace("reports/ui/ui-frame-1/_items", "reports/ui/ui-bench-3/_items")
a, b = src.split("\nITEMS = [", 1)
b = '# ---- one camera' + b.split('# ---- one camera', 1)[1]
exec(compile(a, 'items a', 'exec'))
C = dict(steel=((.34, .36, .39), .42, .85), dark=((.06, .065, .072), .5, .5), rust=((.20, .105, .055), .85, .3), brass=((.42, .29, .10), .4, .9), wood=((.30, .20, .11), .9, 0), cloth=((.23, .22, .19), .95, 0),
         olive=((.13, .14, .10), .9, 0), leather=((.15, .09, .05), .8, 0), blue=((.09, .13, .17), .7, .2), pale=((.55, .55, .52), .8, 0), amber=((.62, .27, .05), .6, .1), rope=((.40, .33, .21), .95, 0), rubber=((.03, .03, .033), .8, 0), copper=((.45, .20, .10), .4, .9))
_m = {}


def M(k):
    """a worn material: noise in the colour, or everything looks new"""
    if k in _m:
        return _m[k]
    c, r, me = C[k]
    m = mat(k, c, r, me)
    nt = m.node_tree
    n, q = nt.nodes.new('ShaderNodeTexNoise'), nt.nodes.new('ShaderNodeValToRGB')
    n.inputs['Scale'].default_value, n.inputs['Detail'].default_value = 7, 8
    q.color_ramp.elements[0].position, q.color_ramp.elements[1].position = .38, .66
    q.color_ramp.elements[0].color = (*[v * .45 for v in c], 1)
    q.color_ramp.elements[1].color = (*[min(1, v * 1.25) for v in c], 1)
    t = nt.nodes.new('ShaderNodeTexCoord')
    nt.links.new(t.outputs['Object'], n.inputs['Vector'])
    nt.links.new(n.outputs['Fac'], q.inputs['Fac'])
    nt.links.new(q.outputs['Color'], nt.nodes['Principled BSDF'].inputs['Base Color'])
    _m[k] = m
    return m


rd = math.radians
X_ = (0, 90, 0)                                                    # a cylinder along x


def B(k, at, s, rot=(0, 0, 0), bv=.03):
    return prim('box', M(k), at, s, tuple(map(rd, rot)), bevel=bv)


def Y(k, at, r, l, rot=X_, r2=None, n=20):
    return prim('cyl', M(k), at, (r, r if r2 is None else r2, l), tuple(map(rd, rot)), n, .02)


def Tor(k, at, R, r, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_torus_add(location=at, major_radius=R, minor_radius=r, rotation=tuple(map(rd, rot)))
    bpy.context.object.data.materials.append(M(k))
    return bpy.context.object


def Sp(k, at, s):
    bpy.ops.mesh.primitive_uv_sphere_add(location=at, segments=20, ring_count=12)
    o = bpy.context.object
    o.scale = s
    bpy.ops.object.transform_apply(location=False, rotation=False)
    bpy.ops.object.shade_smooth()
    o.data.materials.append(M(k))
    return o


def tubeline(k, pts, r):
    c = bpy.data.curves.new('c', 'CURVE')
    c.dimensions, c.bevel_depth, c.bevel_resolution = '3D', r, 3
    s = c.splines.new('NURBS')
    s.points.add(len(pts) - 1)
    for p, q in zip(s.points, pts):
        p.co = (*q, 1)
    s.use_endpoint_u = True
    o = bpy.data.objects.new('c', c)
    sc.collection.objects.link(o)
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.convert(target='MESH')
    o = bpy.context.object
    o.data.materials.append(M(k))
    return o


I = {}


def item(name, parts, turn=0, roll=0):
    I[name] = (parts, turn, roll)


# ---------------- guns: length, body, stock, drum, sight
def gun(L, body='dark', stock='wood', bar=1, mag=.5, sight=0, thick=.05, drum=0, grip2=0):
    def f():
        o = [B(body, (0, 0, 0), (1.3, .2, .34)), B(stock, (-1.15, 0, -.12), (1.0, .18, .38), (0, 6, 0)), B(stock, (-.45, 0, -.42), (.22, .16, .5), (0, 18, 0))]
        o += [Y('steel', (.6 + L / 2, 0, .06 + .13 * i), thick * 1.4, L) for i in range(bar)] + [B(body, (.6 + L * .3, 0, -.02), (L * .6, .19, .2))]
        if mag:
            o.append(B('dark', (.25, 0, -.2 - mag / 2), (.24, .13, mag), (0, -8, 0)))
        if drum:
            o.append(Y('dark', (.25, 0, -.42), .34, .2, (90, 0, 0)))
        if sight:
            o += [Y('dark', (.05, 0, .34), .1, .3 + .3 * sight), B('steel', (.05, 0, .22), (.2, .1, .1))]
        if grip2:
            o.append(B(stock, (.6 + L * .45, 0, -.3), (.14, .13, .4)))
        return o
    return f


for n, a_ in (('rifle1', dict(L=1.2)), ('rifle2', dict(L=1.3, body='steel', sight=.4)), ('rifle3', dict(L=1.4, body='olive', stock='dark', sight=1, grip2=1)),
              ('smg1', dict(L=.5, stock='dark', mag=.8)), ('smg2', dict(L=.6, body='steel', stock='dark', drum=1, mag=0)), ('smg3', dict(L=.7, body='olive', stock='dark', mag=.9, grip2=1, sight=.3)),
              ('shot1', dict(L=1.4, bar=2, mag=0, thick=.07)), ('shot2', dict(L=1.2, bar=2, mag=0, thick=.09, body='steel')), ('shot3', dict(L=1.1, drum=1, mag=0, thick=.1, stock='dark')),
              ('long1', dict(L=2.1, mag=.25, sight=1)), ('long2', dict(L=2.4, mag=.3, sight=1.6, body='olive', stock='dark')),
              ('heavy1', dict(L=1.6, drum=1, mag=0, thick=.11, body='steel', stock='dark', grip2=1)), ('heavy2', dict(L=1.3, bar=3, drum=1, mag=0, thick=.08, stock='dark', grip2=1))):
    item(n, gun(**a_), 0, 28)
item('pistol', lambda: [q for q in load_all('Props/Pistol/d0_256_A/PistolA_d0_256.blend')], 0, 0)


def mag(h, w=.32, k='dark', tip='brass', drum=0):
    return lambda: ([Y(k, (0, 0, 0), .5, .35, (90, 0, 0)), B(k, (.1, 0, .55), (.3, .28, .4))] if drum else [B(k, (0, 0, 0), (w, .2, h), (0, -8, 0)), B(k, (-.1, 0, -h * .52), (w * 1.05, .22, h * .2), (0, -20, 0))]) + [Y(tip, (.1 + i * .1, 0, h * .55 if not drum else .8), .045, .2, (0, 80, 0)) for i in range(2)]


item('mag1', mag(1), 15), item('mag2', mag(1.5, k='steel'), 15), item('mag3', mag(1, drum=1), 15)


def shells(k, n=3, r=.16, h=.7, tip=None):
    return lambda: [q for i in range(n) for q in ([Y('brass', (i * r * 2.3, (i % 2) * .2, 0), r, h * .3, (0, 0, 0)), Y(k, (i * r * 2.3, (i % 2) * .2, h * .6), r * .96, h, (0, 0, 0), r if not tip else r * .15)])]


item('shell1', shells('amber'), 15), item('shell2', shells('blue'), 15), item('round1', shells('copper', 4, .11, .8, 1), 15), item('round2', shells('dark', 3, .15, 1.1, 1), 15)
item('flash', lambda: [Y('dark', (0, 0, 0), .28, .9, (0, 0, 0)), Y('steel', (0, 0, .52), .2, .2, (0, 0, 0)), B('steel', (.22, 0, .3), (.06, .14, .7), (0, 12, 0)), Tor('steel', (-.3, 0, .6), .14, .025, (90, 0, 0)), Y('pale', (0, 0, 0), .285, .12, (0, 0, 0))])
item('firebomb', lambda: [Y('olive', (0, 0, 0), .32, .8, (0, 0, 0)), Y('olive', (0, 0, .62), .3, .45, (0, 0, 0), .1), Y('cloth', (0, 0, .95), .09, .3, (0, 12, 0)), Y('amber', (0, 0, 0), .325, .16, (0, 0, 0))])
item('mine', lambda: [Y('olive', (0, 0, 0), .8, .28, (0, 0, 0)), Y('steel', (0, 0, .2), .3, .16, (0, 0, 0)), *[Y('steel', (.6 * math.cos(t), .6 * math.sin(t), .2), .05, .2, (0, 0, 0)) for t in (0, 1.57, 3.14, 4.71)]])
item('scope', lambda: [Y('dark', (0, 0, 0), .2, 1.4), Y('dark', (.8, 0, 0), .2, .4, X_, .32), Y('dark', (-.75, 0, 0), .26, .3), Y('steel', (0, 0, .25), .1, .15, (0, 0, 0)), B('steel', (0, 0, -.27), (.8, .16, .16))], 0, 22)
item('muzzle', lambda: [Y('dark', (0, 0, 0), .28, 1.3), Y('steel', (-.8, 0, 0), .17, .3), *[B('steel', (-.3 + i * .3, -.27, 0), (.1, .06, .3)) for i in range(3)]], 0, 30)
item('longbarrel', lambda: [Y('steel', (0, 0, 0), .1, 2.6), Y('dark', (-1.2, 0, 0), .19, .5), Y('dark', (1.2, 0, 0), .15, .2)], 0, 38)
item('foregrip', lambda: [B('dark', (0, 0, .4), (1, .25, .16)), Y('leather', (0, 0, -.1), .17, .9, (0, 8, 0))], 15)


def load_all(path, skip=('ground', 'snow', 'plane', 'cam', 'light', 'col', 'ref')):
    p = os.path.join(SRC, path)
    with bpy.data.libraries.load(p) as (a, b_):
        b_.objects = [n for n in a.objects if not any(k in n.lower() for k in skip)]
    out = []
    for o in b_.objects:
        if o.type != 'MESH' or o.hide_render:
            continue
        sc.collection.objects.link(o)
        out.append(o)
    bpy.context.view_layer.update()
    return out


# ---------------- wear, food, climbing
def coat_(k):
    def f():
        o, _, _ = coat()
        if k:
            for q in o:
                q.data.materials.clear()
                q.data.materials.append(M(k))
        return o
    return f


for i, k in enumerate((None, 'leather', 'olive', 'blue', 'pale')):
    item(f'coat{i + 1}', coat_(k), 18)


def boots(k, spikes=0, h=.8):
    def one(x, y):
        o = [B(k, (x, y, .15), (1.0, .36, .3), bv=.1), B(k, (x - .28, y, .15 + h / 2), (.42, .36, h), bv=.1), B('rubber', (x, y, -.04), (1.08, .4, .12))]
        return o + [Y('steel', (x + d, y, -.18), .05, .2, (180, 0, 0), .005) for d in (-.4, -.1, .2, .45) if spikes]
    return lambda: one(0, 0) + one(.15, .55)


item('boot1', boots('leather'), 20), item('boot2', boots('leather', 1), 20), item('boot3', boots('dark', 1, 1.1), 20)


def packs(k, h, roll=0, tank=0):
    return lambda: [B(k, (0, 0, 0), (.9, .5, h), bv=.12), B(k, (0, -.3, -.15), (.6, .2, h * .5), bv=.06), B('leather', (-.25, -.28, .3), (.08, .08, h * .7)), B('leather', (.25, -.28, .3), (.08, .08, h * .7))] + ([Y('cloth', (0, 0, h / 2 + .2), .2, 1.1)] if roll else []) + ([Y('steel', (.62, 0, 0), .2, h * .9, (0, 0, 0))] if tank else [])


item('pack1', packs('cloth', 1), 15), item('pack2', packs('leather', 1.2, 1), 15), item('pack3', packs('olive', 1.4, 1, 1), 15)
item('blanket', lambda: [Y('cloth', (0, 0, 0), .34, 1.5), Y('leather', (-.4, 0, 0), .355, .1), Y('leather', (.4, 0, 0), .355, .1)], 0, 15)
item('backheater1', lambda: [Y('steel', (0, 0, 0), .4, 1.3, (0, 0, 0)), *[B('amber', (0, -.39, -.4 + i * .2), (.4, .06, .08)) for i in range(5)], Y('rust', (.3, .1, .9), .09, .7, (0, 0, 0))], 10)
item('backheater2', lambda: [Y('dark', (-.35, 0, 0), .34, 1.4, (0, 0, 0)), Y('dark', (.35, 0, 0), .34, 1.4, (0, 0, 0)), *[B('amber', (0, -.3, -.4 + i * .2), (.4, .1, .08)) for i in range(5)], Y('steel', (0, .1, 1), .1, .7, (0, 0, 0))], 10)
for i, (k, t) in enumerate((('pale', 1), ('steel', 1), ('dark', 2))):
    item(f'inj{i + 1}', lambda k=k, t=t: [q for j in range(t) for q in (Y(k, (0, 0, j * .5), .2, 1.1), Y('amber' if t > 1 else 'dark', (.1, 0, j * .5), .205, .3), Y('steel', (.7, 0, j * .5), .04, .5), Y('dark', (-.75, 0, j * .5), .17, .12), Y('steel', (-.62, 0, j * .5), .07, .25))], 0, 38)


def tin_(k, h=.6, n=1):
    return lambda: [q for i in range(n) for q in (Y(k, (i * .5, i * .35, h * .5 * 0), .45, h, (0, 0, 0)), Y('steel', (i * .5, i * .35, h / 2), .47, .06, (0, 0, 0)), Y('steel', (i * .5, i * .35, -h / 2), .47, .06, (0, 0, 0)))]


item('food1', tin_('rust')), item('food2', tin_('blue', .9)), item('food3', tin_('amber', .5, 2))
item('bowl', lambda: [Y('steel', (0, 0, 0), .4, .4, (0, 0, 0), .75), Y('rust', (0, 0, .17), .7, .06, (0, 0, 0)), Y('wood', (.5, 0, .5), .05, 1.0, (0, 35, 0))])
item('flask', lambda: [Y('olive', (0, 0, 0), .34, 1.2, (0, 0, 0)), Y('steel', (0, 0, .75), .24, .3, (0, 0, 0)), Tor('leather', (.42, 0, .1), .26, .04, (90, 0, 0))])
item('ropecoil', lambda: [Tor('rope', (0, 0, i * .1), .7 + .04 * (i % 2), .075) for i in range(5)] + [Y('rope', (.8, -.2, -.1), .06, .7, (0, 60, 30))])
item('hook', lambda: [Y('steel', (0, 0, 0), .08, 1.4), *[tubeline('steel', [(.6, 0, 0), (1.0, .0, 0), (1.05, .45 * math.cos(t), .45 * math.sin(t)), (.6, .6 * math.cos(t), .6 * math.sin(t))], .06) for t in (.5, 2.6, 4.7)], Tor('rope', (-.8, 0, 0), .16, .05, (90, 0, 0))], 0, 35)
item('piton', lambda: [Y('steel', (x, 0, 0), .1, 1.2, (0, 0, 0), .02) for x in (0, .35, .7)] + [Tor('steel', (x, 0, .5), .15, .04, (90, 0, 0)) for x in (0, .35, .7)])
# ---------------- tools
item('axe2', lambda: [Y('wood', (0, 0, 0), .07, 2.2), B('steel', (.85, 0, .1), (.35, .16, .8)), B('steel', (.9, 0, -.45), (.55, .06, .4))], 0, 40)
item('axe3', lambda: [Y('dark', (0, 0, 0), .08, 2.2), B('steel', (.85, 0, 0), (.35, .16, .4)), B('steel', (.9, 0, -.4), (.6, .06, .5)), B('steel', (.9, 0, .4), (.6, .06, .5))], 0, 40)
item('pick2', lambda: [Y('wood', (0, 0, 0), .08, 2.1), tubeline('steel', [(.5, 0, 1), (1, 0, .4), (1.05, 0, 0), (1, 0, -.4), (.5, 0, -1)], .1)], 0, 40)
item('pick3', lambda: [Y('dark', (-.2, 0, 0), .13, 1.5), Y('steel', (.7, 0, 0), .26, .6), Y('steel', (1.25, 0, 0), .2, .7, X_, .02), B('rust', (-.7, 0, -.25), (.2, .16, .6))], 0, 40)
item('hammer', lambda: [Y('wood', (0, 0, 0), .08, 1.8), B('steel', (.85, 0, 0), (.36, .36, .95))], 0, 40)
item('crowbar', lambda: [tubeline('rust', [(-1.2, 0, 0), (-.4, 0, 0), (.4, 0, 0), (1, 0, 0), (1.35, 0, .1), (1.3, 0, .45), (1.0, 0, .5)], .075)], 0, 40)
item('shovel', lambda: [Y('wood', (0, 0, 0), .07, 1.8), B('steel', (1.2, 0, 0), (.8, .06, .6), bv=.02), B('wood', (-.95, 0, 0), (.1, .1, .45))], 0, 40)
item('saw', lambda: [B('steel', (.3, 0, 0), (1.7, .03, .4), (0, 5, 0), .005), B('wood', (-.75, 0, .02), (.4, .14, .5)), *[B('steel', (-.4 + i * .16, 0, -.24), (.1, .03, .1), (0, 45, 0), .002) for i in range(10)]], 0, 30)
item('wrench', lambda: [B('steel', (0, 0, 0), (1.6, .1, .2)), Tor('steel', (-.9, 0, 0), .2, .08, (90, 0, 0)), B('steel', (.9, 0, .2), (.4, .12, .12), (0, -25, 0)), B('steel', (.9, 0, -.2), (.4, .12, .12), (0, 25, 0)), B('steel', (.75, 0, 0), (.15, .12, .5))], 0, 40)
item('knife', lambda: [B('steel', (.5, 0, 0), (1.1, .03, .22), bv=.005), B('dark', (-.05, 0, 0), (.06, .12, .4)), Y('leather', (-.4, 0, 0), .1, .65)], 0, 40)
item('drill', lambda: [B('rust', (-.3, 0, 0), (.9, .4, .5)), Y('dark', (.3, 0, 0), .16, .4), Y('steel', (.9, 0, 0), .08, .9, X_, .03), B('dark', (-.5, 0, -.5), (.24, .2, .6), (0, 12, 0))], 0, 20)
item('cutter', lambda: [Y('dark', (0, 0, 0), .09, 1.5), Y('brass', (.9, 0, .1), .06, .5, (0, 60, 0)), Y('blue', (-.6, 0, -.5), .24, .9, (0, 0, 0)), tubeline('rubber', [(-.7, 0, 0), (-1.0, 0, .1), (-1.0, 0, -.1), (-.6, 0, .05)], .04)], 0, 0)
item('lamp1', lambda: [Y('rust', (0, 0, -.5), .42, .2, (0, 0, 0)), Y('amber', (0, 0, 0), .25, .75, (0, 0, 0)), Y('rust', (0, 0, .5), .42, .25, (0, 0, 0), .15), *[Y('steel', (.36 * math.cos(t), .36 * math.sin(t), 0), .03, .9, (0, 0, 0)) for t in (.5, 2, 3.6, 5.1)], Tor('steel', (0, 0, .8), .2, .03, (90, 0, 0))])
item('lamp2', lambda: [Y('dark', (0, 0, 0), .3, .9), Y('dark', (.6, 0, 0), .32, .4, X_, .5), Y('pale', (.81, 0, 0), .44, .04), B('dark', (0, 0, .4), (.7, .1, .1))], 30)
item('torch', lambda: [Y('wood', (0, 0, 0), .09, 1.8), Y('cloth', (.9, 0, 0), .2, .6), Y('rope', (.65, 0, 0), .21, .08)], 0, 40)
item('horn', lambda: [Y('brass', (0, 0, 0), .08, 1.3, X_, .5), Y('dark', (-.75, 0, 0), .13, .2)], 0, 20)
item('compass', lambda: [Y('brass', (0, 0, 0), .7, .25, (0, 0, 0)), Y('dark', (0, 0, .13), .58, .03, (0, 0, 0)), B('pale', (0, 0, .16), (.9, .08, .03), (0, 0, 35))])
item('bucket', lambda: [Y('steel', (0, 0, 0), .45, .9, (0, 0, 0), .62), Y('dark', (0, 0, .44), .56, .04, (0, 0, 0)), Tor('steel', (0, 0, .45), .6, .03, (75, 0, 0))])
# ---------------- camp


def box_(k, s=(1.4, .8, .8), lid='steel'):
    return lambda: [B(k, (0, 0, 0), s), *[B(lid, (x * s[0] * .36, 0, 0), (.1, s[1] * 1.03, s[2] * 1.03)) for x in (-1, 1)], B('steel', (0, -s[1] / 2, s[2] * .15), (.2, .06, .2))]


item('box1', box_('wood'), 25), item('box2', box_('olive', (1.6, .8, .7)), 25), item('box3', box_('steel', (1.6, 1, 1.1), 'dark'), 25)
item('stove1', lambda: [B('rust', (0, 0, 0), (1, .8, .9)), Y('dark', (.25, .1, .9), .12, 1, (0, 0, 0)), B('amber', (0, -.41, -.05), (.5, .04, .3)), *[Y('dark', (x, y, -.55), .05, .25, (0, 0, 0)) for x in (-.4, .4) for y in (-.3, .3)]], 20)
item('stove2', lambda: [Y('dark', (0, 0, 0), .55, 1.2, (0, 0, 0)), Y('dark', (0, 0, 1), .13, 1, (0, 0, 0)), *[B('amber', (0, -.54, -.35 + i * .18), (.5, .06, .07)) for i in range(4)], Y('steel', (0, 0, .62), .62, .08, (0, 0, 0))])
item('pot', lambda: [Y('dark', (0, 0, 0), .55, .6, (0, 0, 0), .62), Tor('steel', (0, 0, .35), .6, .035, (80, 0, 0)), Y('steel', (0, 0, .32), .64, .06, (0, 0, 0))])
item('tent', lambda: [B('cloth', (-.4, 0, 0), (.05, 1.8, 1.4), (0, 35, 0)), B('cloth', (.4, 0, 0), (.05, 1.8, 1.4), (0, -35, 0)), Y('wood', (0, 0, .6), .05, 2, (90, 0, 0))], 40)
item('trap', lambda: [Tor('rust', (0, 0, 0), .8, .06), *[Y('steel', (.8 * math.cos(t), .8 * math.sin(t), .16), .09, .3, (0, 0, 0), .005) for t in [i * .45 for i in range(14)]], Y('steel', (0, 0, 0), .25, .1, (0, 0, 0)), B('steel', (0, 0, -.02), (1.6, .12, .05))])
item('alarm', lambda: [Y('steel', (x, 0, 0), .2, .5, (0, 0, 0)) for x in (-.6, 0, .6)] + [Y('rope', (0, 0, .4), .025, 2.2)] + [Y('rope', (x, 0, .3), .015, .25, (0, 0, 0)) for x in (-.6, 0, .6)])
item('table', lambda: [B('wood', (0, 0, 0), (1.8, .9, .12)), *[B('wood', (x, y, -.45), (.12, .12, .8)) for x in (-.75, .75) for y in (-.35, .35)]], 25)
item('rackw', lambda: [B('wood', (x, 0, 0), (.1, .4, 1.6)) for x in (-.8, .8)] + [B('wood', (0, 0, z), (1.6, .4, .08)) for z in (-.6, 0, .6)], 25)
item('doorw', lambda: [B('wood', (i * .22, 0, 0), (.2, .08, 1.7)) for i in range(5)] + [B('rust', (.44, -.06, z), (1.1, .05, .12)) for z in (-.5, .5)] + [B('steel', (.85, -.1, 0), (.08, .1, .2))], 15)
item('barrel', lambda: [Y('rust', (0, 0, 0), .5, 1.4, (0, 0, 0)), *[Tor('steel', (0, 0, z), .5, .03) for z in (-.65, -.2, .25, .67)]])
# ---------------- parts


def gear(k, n, R_, hole=.2, th=.25):
    return lambda: [Y(k, (0, 0, 0), R_, th, (0, 0, 0), n=32), Y('dark', (0, 0, .02), hole, th, (0, 0, 0))] + [B(k, ((R_ + .06) * math.cos(2 * math.pi * i / n), (R_ + .06) * math.sin(2 * math.pi * i / n), 0), (.2, 2.6 * R_ / n, th), (0, 0, 360 * i / n), .01) for i in range(n)]


item('gear1', gear('rust', 10, .6)), item('gear2', gear('steel', 14, .7)), item('gear3', gear('brass', 18, .75, .3))
item('spring1', lambda: [tubeline('steel', [(-1 + i * .05, .3 * math.cos(i * .8), .3 * math.sin(i * .8)) for i in range(41)], .055)], 0, 30)
item('spring2', lambda: [tubeline('rust', [(-.8 + i * .04, .45 * math.cos(i * .8), .45 * math.sin(i * .8)) for i in range(41)], .1)], 0, 30)
item('plate1', lambda: [B('rust', (0, 0, i * .12), (1.4, 1, .09), (0, 0, i * 6)) for i in range(3)])
item('plate2', lambda: [B('steel', (0, 0, i * .12), (1.4, 1, .09), (0, 0, i * 6)) for i in range(4)])
item('plate3', lambda: [B('blue', (0, 0, 0), (1.3, .2, 1.3), bv=.08)] + [Y('steel', (x, -.12, z), .06, .06, (90, 0, 0)) for x in (-.5, .5) for z in (-.5, .5)], 20)
item('pipe1', lambda: [Y('rust', (0, y, z), .16, 1.8) for y, z in ((0, 0), (.33, 0), (.16, .28))], 25)
item('pipe2', lambda: [tubeline('copper', [(-1, 0, -.4), (-.3, 0, -.4), (.2, 0, -.4), (.2, 0, .1), (.2, 0, .8)], .15), Y('steel', (-1, 0, -.4), .22, .14), Y('steel', (.2, 0, .8), .22, .14, (0, 0, 0))])
item('bolts', lambda: [q for x, y, t in ((0, 0, 20), (.5, .2, 100), (.2, -.4, 160)) for q in (Y('steel', (x, y, 0), .08, .7, (0, 90, t)), Y('steel', (x + .35 * math.cos(rd(t)), y + .35 * math.sin(rd(t)), 0), .18, .16, (0, 90, t), n=6))])
item('wire1', lambda: [Y('wood', (0, 0, z), .55, .08, (0, 0, 0)) for z in (-.35, .35)] + [Tor('copper', (0, 0, -.27 + i * .077), .32, .05) for i in range(8)])
item('wire2', lambda: [Tor('rubber', (0, 0, i * .11), .6 + .05 * (i % 2), .07) for i in range(4)] + [Y('copper', (.7, -.35, 0), .05, .5, (0, 90, -30))])
item('valve', lambda: [Y('brass', (0, 0, 0), .24, 1.2), Y('brass', (0, 0, .3), .14, .6, (0, 0, 0)), Tor('rust', (0, 0, .65), .4, .06), B('rust', (0, 0, .65), (.8, .06, .06)), B('rust', (0, 0, .65), (.06, .8, .06))])
item('gauge', lambda: [Y('brass', (0, 0, 0), .6, .3, (90, 0, 0)), Y('pale', (0, -.16, 0), .5, .02, (90, 0, 0)), B('dark', (.12, -.19, .12), (.5, .02, .05), (0, -45, 0)), Y('brass', (0, 0, -.75), .12, .4, (0, 0, 0))])
item('core1', lambda: [Y('dark', (0, 0, 0), .6, .7, (90, 0, 0)), Y('amber', (0, -.36, 0), .4, .03, (90, 0, 0)), *[B('steel', (0, -.4, 0), (1.1, .05, .1), (0, t, 0)) for t in (0, 60, 120)]])
item('core2', lambda: [Y('steel', (0, 0, 0), .7, .9, (90, 0, 0)), Y('amber', (0, -.46, 0), .5, .03, (90, 0, 0)), *[B('dark', (0, -.5, 0), (1.3, .05, .08), (0, t, 0)) for t in (0, 36, 72, 108, 144)]])
item('piston', lambda: [Y('steel', (0, 0, .5), .42, .5, (0, 0, 0)), B('dark', (0, 0, -.2), (.18, .14, 1)), Tor('steel', (0, 0, -.8), .2, .08, (90, 0, 0)), Tor('dark', (0, 0, .6), .42, .025)])
item('bearing', lambda: [Tor('steel', (0, 0, 0), .7, .12), Tor('steel', (0, 0, 0), .36, .1)] + [Sp('pale', (.53 * math.cos(i * .785), .53 * math.sin(i * .785), 0), (.12, .12, .12)) for i in range(8)])
item('chain', lambda: [Tor('rust', (i * .42 - 1, 0, 0), .26, .065, (90 * (i % 2), 0, 0)) for i in range(6)], 0, 25)
item('battery', lambda: [B('dark', (0, 0, 0), (1.3, .7, .8)), B('blue', (0, 0, .35), (1.32, .72, .15)), Y('copper', (-.4, 0, .5), .1, .2, (0, 0, 0)), Y('steel', (.4, 0, .5), .1, .2, (0, 0, 0))], 22)
item('tube', lambda: [Y('pale', (0, 0, .1), .32, .9, (0, 0, 0)), Sp('pale', (0, 0, .55), (.32, .32, .3)), Y('dark', (0, 0, -.45), .36, .3, (0, 0, 0)), *[Y('steel', (x, 0, -.7), .035, .3, (0, 0, 0)) for x in (-.18, 0, .18)], B('amber', (0, -.3, .15), (.12, .06, .4))])
item('board', lambda: [B('olive', (0, 0, 0), (1.5, .08, 1), bv=.01), *[B('dark', (x, -.08, z), (.25, .1, .2), bv=.01) for x, z in ((-.4, .2), (.1, .25), (.45, -.1), (-.2, -.25))], *[Y('copper', (x, -.07, -.42), .03, .1, (90, 0, 0)) for x in (-.6, -.4, -.2, 0, .2, .4)]], 20)
item('magnet', lambda: [tubeline('rust', [(-.5, 0, -.7), (-.5, 0, .2), (-.45, 0, .8), (.45, 0, .8), (.5, 0, .2), (.5, 0, -.7)], .19), Y('steel', (-.5, 0, -.72), .2, .25, (0, 0, 0)), Y('steel', (.5, 0, -.72), .2, .25, (0, 0, 0))])
item('oil', lambda: [B('rust', (0, 0, 0), (.9, .4, 1.1)), B('dark', (0, 0, .7), (.5, .1, .1)), Y('dark', (.3, 0, .68), .09, .3, (0, 20, 0))], 20)
item('glass', lambda: [Y('steel', (0, 0, 0), .7, .12, (90, 0, 0)), Sp('blue', (0, -.05, 0), (.62, .16, .62))], 15)
item('brick', lambda: [B('rust', p, (.9, .42, .3), (0, 0, r_)) for p, r_ in (((0, 0, 0), 0), ((.2, .5, 0), 4), ((.1, .2, .32), 12))])
# ---------------- machines and vehicle parts
item('engine1', lambda: [B('rust', (0, 0, 0), (1.1, .7, .6)), Y('steel', (-.25, 0, .5), .2, .5, (0, 0, 0)), Y('steel', (.25, 0, .5), .2, .5, (0, 0, 0)), Y('dark', (.65, 0, 0), .32, .15), Y('dark', (-.3, -.4, .1), .07, .9)], 20)
item('engine2', lambda: [B('steel', (0, 0, 0), (1.5, .8, .6)), *[Y('dark', (x, 0, .5), .19, .5, (0, 0, 0)) for x in (-.55, -.18, .18, .55)], Y('dark', (.85, 0, 0), .36, .16), tubeline('rust', [(-.6, -.45, .1), (0, -.5, .1), (.6, -.5, .1), (.9, -.5, .6)], .07)], 20)
item('track1', lambda: [Tor('rubber', (0, 0, 0), .8, .18, (90, 0, 0)), *[Y('rust', (x, 0, z), .22, .3, (90, 0, 0)) for x, z in ((-.35, -.3), (.35, -.3), (0, .3))]] + [B('rubber', (.98 * math.cos(i * .39), 0, .98 * math.sin(i * .39)), (.1, .4, .1), (0, -i * 22.5, 0)) for i in range(16)], 25)
item('ski', lambda: [tubeline('wood', [(-1.3, y, 0), (-.4, y, 0), (.6, y, 0), (1.2, y, .05), (1.5, y, .5)], .09) for y in (0, .5)] + [B('steel', (0, .25, .15), (.12, .7, .08))], 25)
item('seat', lambda: [B('leather', (0, 0, 0), (.9, .8, .22), bv=.09), B('leather', (0, .4, .55), (.9, .2, 1), (-8, 0, 0), .09), B('dark', (0, 0, -.25), (.6, .6, .2))], 25)
item('wheel', lambda: [Tor('rubber', (0, 0, 0), .7, .22, (90, 0, 0)), Y('rust', (0, 0, 0), .5, .25, (90, 0, 0)), Y('steel', (0, -.12, 0), .14, .15, (90, 0, 0))], 25)
item('tank1', lambda: [Y('rust', (0, 0, 0), .5, 1.5), Y('dark', (.2, 0, .5), .14, .15, (0, 0, 0)), *[Y('steel', (x, 0, 0), .515, .08) for x in (-.4, .4)]], 20)
item('tank2', lambda: [Y('steel', (0, y, 0), .36, 1.7) for y in (0, .74)] + [Y('dark', (.1, .37, .45), .14, .2, (0, 0, 0)), *[B('dark', (x, .37, 0), (.09, 1.5, .5)) for x in (-.5, .5)]], 20)
item('mount1', lambda: [Y('dark', (0, 0, -.4), .5, .15, (0, 0, 0)), Y('steel', (0, 0, -.1), .12, .6, (0, 0, 0)), B('rust', (0, 0, .3), (.9, .3, .3)), Y('steel', (.8, 0, .35), .07, .9)], 0, 0)
item('plough', lambda: [B('rust', (-.45, 0, 0), (.1, 1.2, .9), (0, 15, 35)), B('rust', (.35, -.15, 0), (.1, 1.2, .9), (0, -15, -35)), B('steel', (0, .3, 0), (.6, .1, .2))])
item('radiator', lambda: [B('dark', (0, 0, 0), (1.4, .16, 1.1))] + [B('steel', (-.6 + i * .15, -.08, 0), (.05, .1, .95)) for i in range(9)] + [Y('rust', (0, 0, .6), .12, 1.5)], 18)
item('winch', lambda: [Y('rope', (0, 0, 0), .35, .9), Y('steel', (-.5, 0, 0), .5, .08), Y('steel', (.5, 0, 0), .5, .08), Y('dark', (.8, 0, 0), .16, .5), B('dark', (0, 0, -.5), (1.3, .7, .1))], 25)
item('fan', lambda: [Tor('dark', (0, 0, 0), .75, .1, (90, 0, 0)), Y('steel', (0, 0, 0), .16, .3, (90, 0, 0)), *[B('steel', (.38 * math.cos(rd(t)), 0, .38 * math.sin(rd(t))), (.6, .05, .28), (25, -t, 0)) for t in range(0, 360, 60)]], 15)
item('tesla', lambda: [Y('dark', (0, 0, -.7), .5, .2, (0, 0, 0)), Y('wood', (0, 0, 0), .16, 1.2, (0, 0, 0)), *[Tor('copper', (0, 0, -.5 + i * .11), .22, .05) for i in range(9)], Sp('steel', (0, 0, .75), (.3, .3, .2))])
item('radio', lambda: [B('olive', (0, 0, 0), (1.2, .5, .8)), Y('steel', (.45, 0, .9), .02, 1.2, (0, 0, 0)), Y('dark', (-.25, -.26, .05), .24, .05, (90, 0, 0)), Y('pale', (.3, -.26, .2), .09, .05, (90, 0, 0)), Y('pale', (.3, -.26, -.1), .09, .05, (90, 0, 0))], 18)
item('ladder', lambda: [Y('wood', (x, 0, 0), .06, 2.2, (0, 0, 0)) for x in (-.35, .35)] + [Y('wood', (0, 0, -.9 + i * .36), .045, .7) for i in range(6)], 20)
item('candle', lambda: [Y('pale', (0, 0, 0), .22, .8, (0, 0, 0)), Y('steel', (0, 0, -.45), .5, .08, (0, 0, 0)), Y('dark', (0, 0, .45), .02, .15, (0, 0, 0))])
item('bell', lambda: [Y('brass', (0, 0, 0), .6, .8, (0, 0, 0), .28), Y('brass', (0, 0, -.42), .66, .1, (0, 0, 0)), Tor('steel', (0, 0, .52), .14, .04, (90, 0, 0)), Sp('dark', (0, 0, -.5), (.13, .13, .13))])
item('anvil', lambda: [B('dark', (0, 0, .3), (1.2, .5, .35)), Y('dark', (.85, 0, .33), .17, .6, X_, .03), B('dark', (0, 0, -.05), (.5, .35, .5)), B('dark', (0, 0, -.4), (1, .55, .2))], 18)
item('funnel', lambda: [Y('rust', (0, 0, .3), .15, .7, (0, 0, 0), .75), Y('rust', (0, 0, -.35), .14, .7, (0, 0, 0)), Tor('steel', (0, 0, .65), .75, .035)])
item('pulley', lambda: [Tor('rust', (0, 0, 0), .5, .12, (90, 0, 0)), Y('steel', (0, 0, 0), .45, .15, (90, 0, 0)), B('dark', (0, -.2, .15), (.25, .06, 1.2)), tubeline('steel', [(0, 0, .75), (0, 0, 1), (.3, 0, 1.2), (.3, 0, 1.5), (-.1, 0, 1.55)], .07)], 25)
# ---------------- Art's own models, only read
for n, p, t in (('a_pick', 'Props/Pick/d0_256/Pick_d0_256.blend', 0), ('a_crate', 'Props/Pickups/SupplyCrate/d0_256_A/SupplyCrateA_d0_256.blend', 20), ('a_bunk', 'Buildings/Bunk/d0_512/Bunk_d0_512.blend', 20), ('a_burner', 'Buildings/FieldBurner/d0_512_A/FieldBurnerA_d0_512.blend', 20),
                ('a_homeheat', 'Buildings/HomeHeat/d0_512/HomeHeat_d0_512.blend', 20), ('a_hopper', 'Buildings/Hopper/d0_512/Hopper_d0_512.blend', 20), ('a_sledge', 'Buildings/Sledge/d0_512_A/SledgeA_d0_512.blend', 60), ('a_smelter', 'Buildings/Smelter/d0_512_A/SmelterA_d0_512.blend', 20),
                ('a_drill', 'Buildings/Drill/d0_512_A/DrillA_d0_512.blend', 20), ('a_turret', 'Buildings/Turret/s1_v01d/Turret_s1_v01d.blend', 30), ('a_belt', 'Buildings/Belt/PH_Belt_s0_v01.blend', 25), ('a_inserter', 'Buildings/Inserter/PH_Inserter_s0_v01.blend', 25), ('a_assembler', 'Buildings/Assembler/PH_Assembler_s0_v01.blend', 25),
                ('a_forge', 'Buildings/Forge/PH_Forge_s0_v01.blend', 25), ('a_lab', 'Buildings/Lab/PH_Lab_s0_v01.blend', 25), ('a_chest', 'Buildings/Chest/PH_Chest_s0_v01.blend', 25), ('a_splitter', 'Buildings/Splitter/PH_Splitter_s0_v01.blend', 25), ('a_campfire', 'Buildings/Campfire/d0_256_A/CampfireA_d0_256.blend', 20)):
    item(n, lambda p=p: load_all(p), t)


def as_fn(n):
    parts, turn, roll = I[n]

    def f():
        return parts(), (0, 0, turn), roll
    f.__name__ = n
    return f


want = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else list(I)
ITEMS = [as_fn(n) for n in want]
b = b.replace("    parts, first, roll = fn()\n", "    try:\n        parts, first, roll = fn()\n        assert parts\n    except Exception as e:\n        print('# FAIL', fn.__name__, repr(e)[:200])\n        continue\n")
exec(compile(b, 'items b', 'exec'))
