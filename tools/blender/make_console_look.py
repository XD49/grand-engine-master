# Console-era look for the first-look pictures (work list #18). Art Director, 2026-12-01.
# Takes a ComfyUI paint-over and shows it at the two candidate console looks, with sharp (nearest) pixels:
#   PS2: 500 x 282 internal picture, full colour, shown x2 -> 1000 px
#   PS1: 250 x 141 internal picture, 15-bit colour (5 bits per channel) with 4x4 ordered dither, shown x4 -> 1000 px
# (Still pictures cannot show PS1 texture warp and vertex wobble; those are in-engine effects.)
# Run: blender -b --factory-startup --python tools/blender/make_console_look.py -- <in.png> <name>
# Output: reports/board/img/Art - first look <name> PS2.png / PS1.png / PS2 vs PS1.png (never overwritten)
import bpy, os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V

IMG = os.path.join(V.ROOT, "reports", "board", "img")
BAYER = np.array([[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]], np.float32) / 16.0 - 0.5

def small(path, w, h):
    im = bpy.data.images.load(path, check_existing=False); im.scale(w, h)
    a = np.array(im.pixels[:], np.float32).reshape(h, w, 4)[::-1].copy(); bpy.data.images.remove(im)
    return a

def up(a, k):
    return np.repeat(np.repeat(a, k, axis=0), k, axis=1)

def ps2(path):
    return up(small(path, 500, 282), 2)

def ps1(path):
    a = small(path, 250, 141)
    h, w = a.shape[:2]
    d = np.tile(BAYER, (h // 4 + 1, w // 4 + 1))[:h, :w][..., None]
    a[..., :3] = np.clip(np.floor(a[..., :3] * 31 + 0.5 + d) / 31, 0, 1)
    return up(a, 4)

def out(a, name):
    p = os.path.join(IMG, name)
    if os.path.exists(p): print("EXISTS", p)
    else: V.write(a, p)

def main():
    src, name = sys.argv[sys.argv.index("--") + 1:][:2]
    a2, a1 = ps2(src), ps1(src)
    out(a2, "Art - first look %s PS2.png" % name)
    out(a1, "Art - first look %s PS1.png" % name)
    s = a2.copy(); s[:, 500:] = a1[:, 500:]; s[:, 498:502, :3] = 0.95    # left PS2, right PS1, thin divider
    out(s, "Art - first look %s PS2 vs PS1.png" % name)

if __name__ == "__main__":
    main()
