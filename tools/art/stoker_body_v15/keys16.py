# SLIM-1: give the slim rig the exact v15g animation (grip15 ran on v15g: stick slide + finger curls). Every object's action is replaced by the
# v15g object's action of the same name, so poses match the locked look frame for frame.
# usage: blender -b <slim.blend> --python keys16.py -- <v15g_rig.blend> <out.blend>
import bpy, sys
A = sys.argv[sys.argv.index("--") + 1:]; SRC, OUTB = A[0], A[1]
with bpy.data.libraries.load(SRC, link=False) as (src, dst):
    dst.objects = [n for n in src.objects]
n = 0
for so in dst.objects:
    o = bpy.data.objects.get(so.name.rsplit(".", 1)[0]) if so.name not in bpy.context.scene.objects else None
    tgt = bpy.data.objects.get(so.name.rsplit(".", 1)[0])
    if tgt is None or tgt is so: continue
    if so.animation_data and so.animation_data.action:
        tgt.animation_data_create(); tgt.animation_data.action = so.animation_data.action
        try: tgt.animation_data.action_slot = so.animation_data.action_slot
        except Exception: pass
        n += 1
    tgt.matrix_basis = so.matrix_basis.copy() if not (so.animation_data and so.animation_data.action) else tgt.matrix_basis
for so in dst.objects:
    if so.users == 0 or so.name not in bpy.context.scene.objects: bpy.data.objects.remove(so)
bpy.context.scene.frame_set(1); print("ACTIONS", n)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True); print("SAVED", OUTB)
