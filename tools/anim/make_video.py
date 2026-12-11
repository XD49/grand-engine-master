# Turns a folder of JPG frames (f00000.jpg ...) + captions.txt ("frame<TAB>text" lines) into an H.264 mp4 with the captions
# burnt in. Blender's sequence editor does the encoding (no ffmpeg on the machine).
#   blender -b --factory-startup -P tools/anim/make_video.py -- <frames folder> <out.mp4> [fps] [max MB] [font] [first frame] [last frame]
# The video takes the size of the frames. Frames taller than 16:9 (a game grab on top of a black band, e.g. 1280x920) get their
# captions in the band under the picture, so nothing covers the HUD. first/last cut one part out of a long take (captions follow).
# The file is kept under max MB (default 22; the director's phone takes 25 MB at most): the bitrate is set from the length.
import bpy, os, sys
argv = sys.argv[sys.argv.index("--") + 1:]
folder, out = os.path.abspath(argv[0]), os.path.abspath(argv[1]);  # Blender 5.1 crashes on relative frame paths
fps = int(argv[2]) if len(argv) > 2 else 30
max_mb = float(argv[3]) if len(argv) > 3 else 22.0
font = int(argv[4]) if len(argv) > 4 else 44  # caption size in px of the frame height (64+ reads on a phone at 720p)
frames = sorted(f for f in os.listdir(folder) if f.lower().endswith(".jpg"))
first = int(argv[5]) if len(argv) > 5 else 0
last = int(argv[6]) if len(argv) > 6 else len(frames) - 1
frames = frames[first:last + 1]
caps = []
cp = os.path.join(folder, "captions.txt")
if os.path.exists(cp):
    for line in open(cp, encoding="utf-8"):
        if "\t" in line:
            a, b = line.rstrip("\n").split("\t", 1); caps.append((int(a), b.replace("\\n", "\n")))  # a written \n in a caption = a line break
# a part: the caption showing at its first frame starts it, the rest shift down
before = [c for c in caps if c[0] <= first]
caps = ([(0, before[-1][1])] if before else []) + [(a - first, b) for a, b in caps if first < a <= last]
im0 = bpy.data.images.load(os.path.join(folder, frames[0])); W, H = im0.size; bpy.data.images.remove(im0)
band = H - W * 9 // 16 if H > W * 9 // 16 else 0  # a game grab on top of a black band: the captions go in the band

sc = bpy.context.scene
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = W, H, 100
sc.render.fps = fps; sc.frame_start = 1; sc.frame_end = len(frames)
sc.sequence_editor_create(); ed = sc.sequence_editor
strips = ed.strips if hasattr(ed, "strips") else ed.sequences
img = strips.new_image("frames", os.path.join(folder, frames[0]), channel=1, frame_start=1)
for f in frames[1:]: img.elements.append(f)
img.frame_final_duration = len(frames)
for k, (start, text) in enumerate(caps):
    end = caps[k + 1][0] if k + 1 < len(caps) else len(frames)
    t = strips.new_effect(f"cap{k}", "TEXT", channel=2, frame_start=start + 1, length=max(1, end - start)) if bpy.app.version >= (4, 4, 0) else strips.new_effect(f"cap{k}", "TEXT", channel=2, frame_start=start + 1, frame_end=end + 1)
    t.text = text; t.font_size = font; t.use_shadow = True; t.anchor_x = "LEFT"
    if band: t.location = (0.03, (band - 14) / H); t.anchor_y = "TOP"   # in the black band under the picture
    else:
        t.location = (0.04, 0.08)
        if hasattr(t, "use_box"): t.use_box = True; t.box_color = (0, 0, 0, 0.55)
    if hasattr(t, "wrap_width"): t.wrap_width = 0.94  # long captions wrap instead of running off the frame
r = sc.render
if hasattr(r.image_settings, "media_type"): r.image_settings.media_type = "VIDEO"  # Blender 5: pick video first, then the container
r.image_settings.file_format = "FFMPEG"
r.ffmpeg.format = "MPEG4"; r.ffmpeg.codec = "H264"; r.ffmpeg.ffmpeg_preset = "GOOD"
# a bitrate that fits max MB over the clip's length (with a little room for the container), at most 6 Mbit/s
seconds = max(1.0, len(frames) / fps)
kbps = int(min(6000, max_mb * 8 * 1000 * 0.92 / seconds))
r.ffmpeg.constant_rate_factor = "NONE"; r.ffmpeg.video_bitrate = kbps; r.ffmpeg.maxrate = int(kbps * 1.5); r.ffmpeg.minrate = 0
r.ffmpeg.buffersize = int(kbps * 2); r.ffmpeg.gopsize = fps * 2
print("VIDEO bitrate", kbps, "kbit/s for", round(seconds, 1), "s, under", max_mb, "MB")
r.filepath = out; sc.render.use_sequencer = True
bpy.ops.render.render(animation=True)
print("VIDEO written", out, len(frames), "frames")
