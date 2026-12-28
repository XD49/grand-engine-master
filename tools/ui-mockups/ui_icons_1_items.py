"""UI-ICONS-1: item pictures from models Art already has. The camera, the light and the size of ui_frame_1_items.
   blender -b -P tools/ui-mockups/ui_icons_1_items.py [-- metal log ...]   -> reports/ui/ui-icons-1/_items/<item>.png"""
import os
import sys
import bpy
HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, 'ui_frame_1_items.py'), encoding='utf-8').read()
src = src.replace("reports/ui/ui-frame-1/_items", "reports/ui/ui-icons-1/_items")
a, b = src.split("\nITEMS = [", 1)
b = '# ---- one camera' + b.split('# ---- one camera', 1)[1]
exec(compile(a, 'items a', 'exec'))
from mathutils import Matrix, Vector


def pick():
    return load('Props/Pick/d0_256/Pick_d0_256.blend', ('PICK',)), (0, 0, 90), -42


def sledge():
    return load('Buildings/Sledge/d0_512_A/SledgeA_d0_512.blend', ('SledgeA_Body', 'SLED_TowBar')), (0, 0, 60), 0


def log():
    """one of the four cut logs that lie beside the fallen tree, 1.3 times as thick, or it is a stick"""
    o = load('Props/Pickups/LogPile/d0_256_A/LogPileA_d0_256.blend', ('LogPileA_Body',))[0]
    k = keep(o, lambda a, b: .7 < max(b - a) < 1)
    k.sort(key=lambda q: max(v.co.y for v in q.data.vertices) - min(v.co.y for v in q.data.vertices))
    for q in k[:-1]:
        bpy.data.objects.remove(q)
    q = k[-1]
    c = sum((v.co for v in q.data.vertices), Vector()) / len(q.data.vertices)
    for v in q.data.vertices:
        v.co.y, v.co.z = c.y + (v.co.y - c.y) * 1.3, c.z + (v.co.z - c.z) * 1.3
    return [q], (0, 0, 28), 0


def metal():
    return load('Props/Pickups/ScrapChunk/d0_256_A/ScrapChunkA_d0_256.blend', ('ScrapChunkA_Body',)), (0, 0, 0), 0


def part():
    return load('Props/Pickups/ScrapChunk/d0_256_B/ScrapChunkB_d0_256.blend', ('ScrapChunkB_Body',)), (0, 0, 0), 0


def part2():
    return load('Props/Pickups/ScrapChunk/d0_256_C/ScrapChunkC_d0_256.blend', ('ScrapChunkC_Body',)), (0, 0, 0), 0


def coal():
    """the middle of the heap, without the snow round it"""
    o = load('Props/Pickups/CoalHeap/d0_256_A/CoalHeapA_d0_256.blend', ('CoalHeapA_Body',))[0]
    import bmesh
    bm = bmesh.new()
    bm.from_mesh(o.data)
    top = max(v.co.z for v in bm.verts)
    mid = [v.co for v in bm.verts if v.co.z > top * .5]
    c = sum(mid, Vector()) / len(mid)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z < top * .16 or math.hypot(v.co.x - c.x, v.co.y - c.y) > .52], context='VERTS')
    bm.to_mesh(o.data)
    return [o], (0, 0, 0), 0


def kindling2():
    bpy.ops.import_scene.fbx(filepath=os.path.join(SRC, 'Props/Kindling/v01/Kindling_v01.fbx'))
    o = [q for q in bpy.context.selected_objects if q.name.startswith('Kindling_HeapA')]
    for q in [q for q in bpy.context.selected_objects if q not in o]:
        bpy.data.objects.remove(q)
    return o, (0, 0, 20), 0


ITEMS = [pick, sledge, log, metal, part, part2, coal, kindling2]  # part = scrap B, not used on the page
if '--' in sys.argv:
    ITEMS = [f for f in ITEMS if f.__name__ in sys.argv]
exec(compile(b, 'items b', 'exec'))
