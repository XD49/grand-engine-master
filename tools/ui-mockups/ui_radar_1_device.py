# UI-RADAR-1: a grey-box hand device for look 1 (mine, no design). Wears Art's frosted plate, reads it only.
# blender -b --factory-startup -P ui_radar_1_device.py -- <out folder>
import bpy, sys, os, math, json
from mathutils import Vector as V
from bpy_extras.object_utils import world_to_camera_view as w2c
OUT = sys.argv[-1]
TX = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../ArtSource/Materials/MaterialMakerTrial/v2_frontier/512')) + '/IndustrialPlate_'
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene


def plate(name, kind, scale, dark=1.0):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    N, L = m.node_tree.nodes, m.node_tree.links
    b, c, mp = N['Principled BSDF'], N.new('ShaderNodeTexCoord'), N.new('ShaderNodeMapping')
    mp.inputs['Scale'].default_value = (scale,) * 3
    L.new(c.outputs['Object'], mp.inputs[0])

    def tex(k, col):
        t = N.new('ShaderNodeTexImage')
        t.image = bpy.data.images.load(f'{TX}{kind}_{k}.png')
        t.image.colorspace_settings.name = 'sRGB' if col else 'Non-Color'
        t.projection, t.projection_blend = 'BOX', .2
        L.new(mp.outputs[0], t.inputs[0])
        return t.outputs[0]
    mix = N.new('ShaderNodeMix')
    mix.data_type, mix.blend_type = 'RGBA', 'MULTIPLY'
    mix.inputs[0].default_value = 1
    mix.inputs[7].default_value = (dark, dark, dark, 1)
    L.new(tex('colour', True), mix.inputs[6])
    L.new(mix.outputs[2], b.inputs['Base Color'])
    L.new(tex('rough', False), b.inputs['Roughness'])
    L.new(tex('metal', False), b.inputs['Metallic'])
    nm = N.new('ShaderNodeNormalMap')
    nm.inputs[0].default_value = .8
    L.new(tex('normal', False), nm.inputs[1])
    L.new(nm.outputs[0], b.inputs['Normal'])
    return m


def flat(n, c, r, e=0):
    m = bpy.data.materials.new(n)
    m.use_nodes = True
    b = m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value, b.inputs['Roughness'].default_value = (*c, 1), r
    return m


STEEL, OLD, RUB, GL = plate('steel', 'Frosted', 1.6), plate('old', 'Dry', 2.2, .8), flat('rub', (.018, .019, .021), .8), flat('glass', (.004, .006, .008), .12)
root = bpy.data.objects.new('root', None)
sc.collection.objects.link(root)


def box(at, size, m, bev=.02, seg=2, rot=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=at)
    o = bpy.context.object
    o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.rotation_euler[2] = rot
    q = o.modifiers.new('b', 'BEVEL')
    q.width, q.segments = bev, seg
    o.data.materials.append(m)
    o.parent = root
    return o


def cyl(at, r, d, m, n=16, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(radius=r, depth=d, vertices=n, location=at, rotation=rot)
    o = bpy.context.object
    q = o.modifiers.new('b', 'BEVEL')
    q.width, q.segments = min(r, d) * .15, 2
    o.data.materials.append(m)
    o.parent = root
    return o


W, H = 1.64, 1.24                                                # the glass
box((0, 0, -.12), (2.16, 1.62, .30), OLD, .07, 3)
F = .15
box((0, H / 2 + F / 2, .06), (W + 2 * F + .10, F, .16), STEEL, .025)
box((0, -H / 2 - F / 2, .06), (W + 2 * F + .10, F, .16), STEEL, .025)
box((-W / 2 - F / 2, 0, .06), (F, H, .15), STEEL, .025)
box((W / 2 + F / 2, 0, .06), (F, H, .15), STEEL, .025)
box((0, 0, .005), (W, H, .03), GL, .001)
for x in (-1, 1):
    for y in (-1, 1):
        cyl((x * (W / 2 + F / 2), y * (H / 2 + F / 2), .145), .035, .03, OLD, 6)
    box((x * 1.16, -.05, -.10), (.20, 1.05, .24), RUB, .06, 3)       # grips
    for k in range(5):
        box((x * 1.265, -.40 + .17 * k, -.10), (.02, .07, .20), RUB, .008)
cyl((.62, .91, -.08), .035, .34, RUB, 12, (math.pi / 2, 0, 0))       # a stub aerial, bent
cyl((.66, 1.22, -.08), .016, .42, OLD, 8, (math.pi / 2, .18, 0))
cyl((-.70, .86, -.05), .09, .14, OLD, 14, (math.pi / 2, 0, 0))       # the wheel that sets the reach
box((-.30, .85, -.08), (.34, .10, .14), STEEL, .02)
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c'))
sc.collection.objects.link(cam)
sc.camera = cam
cam.location, cam.data.lens = (0, 0, 5.2), 58
root.rotation_euler = (math.radians(-16), math.radians(-13), math.radians(-3))
for loc, e, s, col in (((-3, 4, 4), 260, 3, (.86, .93, 1)), ((3.5, -1.5, 3), 60, 2, (.8, .9, 1)), ((-2.5, -3, 1.5), 45, 1, (1, .55, .25))):
    l = bpy.data.objects.new('l', bpy.data.lights.new('l', 'AREA'))
    l.data.energy, l.data.size, l.data.color, l.location = e, s, col, loc
    l.rotation_euler = (-V(loc)).to_track_quat('-Z', 'Y').to_euler()
    sc.collection.objects.link(l)
wd = bpy.data.worlds.new('w')
sc.world = wd
wd.use_nodes = True
wd.node_tree.nodes['Background'].inputs[0].default_value = (.42, .47, .52, 1)
wd.node_tree.nodes['Background'].inputs[1].default_value = .5
sc.render.engine = 'BLENDER_EEVEE'
sc.eevee.taa_render_samples, sc.eevee.use_raytracing = 64, True
sc.render.film_transparent, sc.view_settings.view_transform = True, 'Standard'
sc.render.resolution_x, sc.render.resolution_y = 1000, 860
sc.render.image_settings.color_mode = 'RGBA'
sc.render.filepath = OUT + '/device.png'
bpy.context.view_layer.update()
c = [w2c(sc, cam, root.matrix_world @ V((x * W / 2, y * H / 2, .021))) for x, y in ((-1, 1), (1, 1), (1, -1), (-1, -1))]
json.dump([[p.x * 1000, (1 - p.y) * 860] for p in c], open(OUT + '/device.json', 'w'))
bpy.ops.render.render(write_still=True)
