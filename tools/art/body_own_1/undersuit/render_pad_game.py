# SHOULDER-PAD close-ups in the game's own exported poses (Coder 5's ArmatureAction from game_rifle_poses.blend on our armature).
# Plain Eevee studio (grey world, key sun, rim), 35 mm-ish perspective at ~0.55 m, both shoulders, front 3/4 like the Coder's
# lamp_front34_close still, plus a back 3/4. Textures = whatever the suit blend's materials point to.
# Run: blender -b <suit blend> -P render_pad_game.py -- <out dir> <prefix>
import bpy, os, sys, math
from mathutils import Vector as V, Matrix
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
OUT, PRE = sys.argv[sys.argv.index("--") + 1:][:2]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE_NEXT" if "BLENDER_EEVEE_NEXT" in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties["engine"].enum_items] else "BLENDER_EEVEE"
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.render.resolution_x = sc.render.resolution_y = 640; sc.render.film_transparent = False
w = bpy.data.worlds.new("pg"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.42, .44, .47, 1); w.node_tree.nodes["Background"].inputs[1].default_value = .9
for o in [o for o in bpy.data.objects if o.type in ("LIGHT", "CAMERA")]: bpy.data.objects.remove(o)
def light(kind, rot, e, col=(1, 1, 1)):
    l = bpy.data.lights.new(kind, "SUN"); l.energy = e; l.color = col; o = bpy.data.objects.new(kind, l); sc.collection.objects.link(o); o.rotation_euler = [math.radians(a) for a in rot]
light("key", (50, 0, -35), 3.2); light("rim", (60, 0, 160), 1.6, (.85, .9, 1)); light("fill", (80, 0, 60), .5)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 50
ARM = bpy.data.objects["Armature"]
for o in bpy.data.objects:
    if o.type == "MESH" and o.name.startswith("rifle"): o.hide_render = True
import shoulder_pad_poses as SP
with bpy.data.libraries.load(SP.GAME, link=False) as (src, dst): dst.actions = ["ArmatureAction"]
act = dst.actions[0]
def setf(f):
    SP.reset(ARM); ARM.animation_data_create(); ARM.animation_data.action = act; ARM.animation_data.action_slot = act.slots[0]; sc.frame_set(f); bpy.context.view_layer.update()
def shot(name, side, az, el, d=.62):
    pb = ARM.pose.bones[f"mixamorig:{side}Arm"]; p = ARM.matrix_world @ pb.head; p = V((p.x, p.y, p.z + .01))
    hips = ARM.matrix_world @ ARM.pose.bones["mixamorig:Hips"].head; spine = ARM.matrix_world @ ARM.pose.bones["mixamorig:Spine2"].matrix.col[1].xyz
    fwd = (ARM.matrix_world.to_3x3() @ ARM.pose.bones["mixamorig:Spine2"].matrix.to_3x3() @ V((0, 0, 1))); fwd.z = 0; fwd.normalize()
    a = math.radians(az); dirv = (Matrix.Rotation(a, 3, "Z") @ fwd); dirv = V((dirv.x, dirv.y, 0)).normalized() * math.cos(el) + V((0, 0, math.sin(el)))
    cam.location = p + dirv * d; cam.rotation_euler = (p - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = f"{OUT}/{PRE}_{name}.png"; bpy.ops.render.render(write_still=True)
for nm, f in (("stand", 11), ("aim", 1), ("jog2", 41)):
    setf(f)
    shot(f"{nm}_L34", "Left", 40, .18); shot(f"{nm}_R34", "Right", -40, .18); shot(f"{nm}_Lb", "Left", 145, .25)
print("PADGAME DONE")
