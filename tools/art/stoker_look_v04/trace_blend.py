# MOB-LOOK-4: build model G with the director's sketch loaded as reference image planes (front in XZ, side in YZ),
# scaled so his ground line to the 80 cm top tick = 0.8 m. Saves ArtSource/Characters/Stoker/G/stoker_G_trace.blend
import bpy, sys, os, math
sys.argv = ["x", "--", "none", "G", "C:/tmp"]
HERE = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v04"
src = open(HERE + "/stoker4.py", encoding="utf-8").read().split("# ------------------------------------------------------------------ scenes")[0]
__file__ = HERE + "/stoker4.py"; exec(src)
make("G", (0, 0, 0))
SK = "D:/Game Dev/Dopamine Factory/ArtSource/Board/Mob/director_sketch/stoker_director_sketch_front_side_2026-12-15.jpg"
img = bpy.data.images.load(SK); W, H = img.size
def ref(name, ppm, ax, gy, rot, off):
    e = bpy.data.objects.new(name, None); e.empty_display_type = "IMAGE"; e.data = img
    bpy.context.scene.collection.objects.link(e)
    size = max(W, H) / ppm; e.empty_display_size = size
    # image empty: centred by offset; place so sketch pixel (ax, gy) lands on world origin (ground, centre line)
    e.empty_image_offset = (-ax / W, -(H - gy) / H)
    e.rotation_euler = rot; e.location = off
    e.color[3] = 0.5; e.use_empty_image_alpha = True
    return e
# width in world = size (W >= H) ; image height world = size*H/W ; offset fractions are of width/height
ref("REF_front_sketch", 1200, 1258, 1245, (math.radians(90), 0, 0), (0, 0.6, 0))
ref("REF_side_sketch", 1235, 597, 1225, (math.radians(90), 0, math.radians(90)), (-0.6, 0, 0))
os.makedirs("D:/Game Dev/Dopamine Factory/ArtSource/Characters/Stoker/G", exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/Stoker/G/stoker_G_trace.blend")
print("TRACE SAVED")
