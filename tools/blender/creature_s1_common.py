"""Shared bits for the raider stage 1 models (Siphon A, Glowplug A, ...). Same look as make_knocker_a_s1_v01.py:
flat palette colours with stepped noise (painted PS2 feel), Eevee + ray tracing (never Cycles), AgX, ortho views,
the Master (1.8 m, bolted steel, round helmet, plain worn yellow chest band with rivet rows, no stripes, no gun) for scale. Writes stats.txt beside the renders.
"""
import bpy, math, os, random
from mathutils import Vector, Matrix
import make_relic_options as R

MASTER_PAL = dict(m_steel="#6B6E78", m_steel_hi="#8E9199", m_dark="#4C4F57", m_yours="#F2B226", floor="#383838")


def finish_materials(emit, metal, shiny=()):
    for key, m in R.MATS.items():
        m.use_nodes = True; nt = m.node_tree; ns = nt.nodes; bsdf = ns.get("Principled BSDF")
        col = list(m.diffuse_color)
        bsdf.inputs["Roughness"].default_value = 0.4 if key in shiny else 0.8
        if key in metal: bsdf.inputs["Metallic"].default_value = 0.55
        if key == "floor":  # no shine: at these low camera angles a shiny floor washes out to near white
            bsdf.inputs["Roughness"].default_value = 1.0; bsdf.inputs["Specular IOR Level"].default_value = 0.0
        if key in emit:
            bsdf.inputs["Base Color"].default_value = col; bsdf.inputs["Emission Color"].default_value = col
            bsdf.inputs["Emission Strength"].default_value = emit[key]; continue
        noise = ns.new("ShaderNodeTexNoise"); noise.inputs["Scale"].default_value = 3.0; noise.inputs["Detail"].default_value = 2.0
        ramp = ns.new("ShaderNodeValToRGB"); ramp.color_ramp.interpolation = "CONSTANT"
        ramp.color_ramp.elements[0].color = [c * 0.82 for c in col[:3]] + [1]
        ramp.color_ramp.elements[1].color = [min(1, c * 1.12) for c in col[:3]] + [1]
        nt.links.new(noise.outputs["Fac"], ramp.inputs["Fac"]); nt.links.new(ramp.outputs["Color"], bsdf.inputs["Base Color"])


def group(name, loc=(0, 0, 0)):
    g = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(g); g.location = loc; return g
def add(g, nm, parts, key):
    o = R.obj(g.name + "_" + nm, parts, key); o.parent = g; o.matrix_parent_inverse = Matrix.Identity(4); return o
def cyl(a, b, r, n=8, r2=None): return R.p_cyl(a, b, r, n, r2)
def cone(a, b, r, n=6): return R.p_cyl(a, b, r, n, r2=0.01)
def box(a, b): return R.p_box(a, b)
def ring(c, axis, ro, ri, w, n=12): return R.p_ring(c, axis, ro, ri, w, n)


def ellipsoid(c, rx, ry, rz, nu=10, nv=6, lump=0.0, seed=1):
    rnd = random.Random(seed)
    v = [(c[0], c[1], c[2] - rz)]
    for j in range(1, nv):
        ph = math.pi * j / nv - math.pi / 2
        for i in range(nu):
            th = 2 * math.pi * i / nu; k = 1 + rnd.uniform(-lump, lump)
            v.append((c[0] + k * rx * math.cos(ph) * math.cos(th), c[1] + k * ry * math.cos(ph) * math.sin(th), c[2] + k * rz * math.sin(ph)))
    v.append((c[0], c[1], c[2] + rz)); top = len(v) - 1
    f = [(0, 1 + (i + 1) % nu, 1 + i) for i in range(nu)]
    for j in range(nv - 2):
        a, b = 1 + j * nu, 1 + (j + 1) * nu
        f += [(a + i, a + (i + 1) % nu, b + (i + 1) % nu, b + i) for i in range(nu)]
    a = 1 + (nv - 2) * nu
    f += [(a + i, a + (i + 1) % nu, top) for i in range(nu)]
    return v, f


def prism(poly, axis, a0, a1):
    """a flat plate: polygon in the plane across `axis` ('x': (y, z) points, 'y': (x, z) points), from a0 to a1 along it"""
    n = len(poly)
    if axis == "x":
        v = [(a0, p, q) for p, q in poly] + [(a1, p, q) for p, q in poly]
    else:
        v = [(p, a0, q) for p, q in poly] + [(p, a1, q) for p, q in poly]
    f = [tuple(range(n - 1, -1, -1)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    return v, f


def chain(pts, r, n=6, key=None):
    """a bent rod / hose through points (list of cyl parts)"""
    return [cyl(pts[i], pts[i + 1], r if not callable(r) else r(i), n) for i in range(len(pts) - 1)]


def master(loc, yaw=0.0):
    g = group("Master", loc); g.rotation_euler = (0, 0, math.radians(yaw))
    for s in (-1, 1):
        add(g, "Leg%d" % s, [box((-0.09, s * 0.08 - 0.07, 0.08), (0.07, s * 0.08 + 0.07, 0.86))], "m_dark")
        add(g, "Boot%d" % s, [box((-0.1, s * 0.08 - 0.08, 0), (0.14, s * 0.08 + 0.08, 0.1))], "m_steel")
        add(g, "Arm%d" % s, [cyl((0.0, s * 0.27, 1.42), (0.03, s * 0.29, 0.95), 0.055, 6)], "m_steel")
    add(g, "Hips", [box((-0.12, -0.17, 0.82), (0.1, 0.17, 0.98))], "m_dark")
    add(g, "Torso", [box((-0.14, -0.22, 0.96), (0.13, 0.22, 1.48))], "m_steel")
    add(g, "Band", [box((-0.145, -0.225, 1.2), (0.135, 0.225, 1.28))], "m_yours")
    # no hazard stripes (office rule 12-03): plain worn yellow band, a rivet row along each edge
    add(g, "BandRivets", [cyl((0.135, y, z), (0.16, y, z), 0.014, 6) for y in (-0.18, -0.09, 0.0, 0.09, 0.18) for z in (1.212, 1.268)], "m_steel_hi")
    add(g, "Neck", [cyl((0, 0, 1.48), (0, 0, 1.54), 0.07, 8)], "m_dark")
    add(g, "Helmet", [cyl((0, 0, 1.53), (0, 0, 1.75), 0.135, 8), cyl((0, 0, 1.75), (0, 0, 1.8), 0.11, 8)], "m_steel_hi")
    return g


def stats(root):
    v = t = 0; area = 0.0
    for o in root.children:
        if o.type == "MESH":
            v += len(o.data.vertices); t += sum(len(p.vertices) - 2 for p in o.data.polygons); area += sum(p.area for p in o.data.polygons)
    return v, t, area


def scene_setup():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64
    sc.view_settings.view_transform = "AgX"; sc.render.film_transparent = False
    R.obj("Floor", [box((-30, -30, -0.05), (30, 30, 0))], "floor")  # made here so finish_materials() reaches it
    return sc


def light_and_render(sc, creature, mst, rdir, prefix, ver, cen, ortho, master_at, lights, blend):
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    bg = w.node_tree.nodes["Background"]; bg.inputs["Color"].default_value = (*R.lin("#2C3650")[:3], 1); bg.inputs["Strength"].default_value = 0.9
    def sun(name, energy, elev, azim, color):
        l = bpy.data.lights.new(name, "SUN"); l.energy = energy; l.angle = math.radians(3); l.color = R.lin(color)[:3]
        o = bpy.data.objects.new(name, l); sc.collection.objects.link(o); o.rotation_euler = (math.radians(90 - elev), 0, math.radians(azim))
    sun("Key", 3.2, 40, 60, "#FFF1E0"); sun("Rim", 2.0, 25, 220, "#9FB4E0")
    for (name, col, energy, loc) in lights:  # the creature's own light (one only)
        l = bpy.data.lights.new(name, "POINT"); l.energy = energy; l.color = R.lin(col)[:3]; l.shadow_soft_size = 0.05
        lo = bpy.data.objects.new(name, l); sc.collection.objects.link(lo); lo.location = loc  # not parented: keeps it out of the creature FBX
    v, t, area = stats(creature)
    st = "%d verts, %d tris, %.1f m2 (density %.2f verts/m)" % (v, t, area, math.sqrt(v / area))
    open(os.path.join(rdir, "stats.txt"), "w", encoding="utf-8").write(st + "\n"); print("STATS", st)
    cen = Vector(cen)
    views = {"front": Vector((1, 0, 0)), "side": Vector((0, 1, 0)), "back": Vector((-1, 0, 0)), "threeq": Vector((1, -0.8, 0)).normalized()}
    sc.render.resolution_x, sc.render.resolution_y = 1200, 1200
    for name, d in views.items():
        mst.location = master_at[name]; mst.rotation_euler = (0, 0, math.atan2(d.y, d.x))
        pos = cen + d * 40 + Vector((0, 0, 4.0 * ortho / 7.6))
        c = R.cam("C_" + name, tuple(pos), look=tuple(cen), ortho=ortho); c.data.clip_end = 200
        sc.camera = c; sc.render.filepath = os.path.join(rdir, "%s_%s_%s.png" % (prefix, name, ver))
        bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    mst.location = master_at["front"]; mst.rotation_euler = (0, 0, 0)
    bpy.ops.wm.save_as_mainfile(filepath=blend)
    bpy.ops.object.select_all(action="DESELECT")
    for o in creature.children: o.select_set(True)
    creature.select_set(True)
    bpy.ops.export_scene.fbx(filepath=blend.replace(".blend", ".fbx"), use_selection=True, apply_unit_scale=True, bake_space_transform=True)
    print("DONE", blend)
