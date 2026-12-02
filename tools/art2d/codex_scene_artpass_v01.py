"""Scene Art pass for ONE Codex image (motif paint-overs, page pictures). 2D only (Pillow), no GPU.

The same scene pass as codex_concepts_batch_v01.py (its own 16 colours per picture, held lights, 1 texel = 3 px,
chunky lines), for files that are not numbered concepts.
Run: python tools/art2d/codex_scene_artpass_v01.py <in.png> <out.png> [--hold FFB04A A86CFF ...] [--points FFB04A ...] [--shrink 2] [--nomode] [--keep-box x0 y0 x1 y1 ...]
--hold:   colours kept exactly where the picture already has them (tight match), e.g. lights.
--points: lights only a few raw pixels big, found at full size first (far lanterns).
--shrink: texel size (default 3, as the concepts); 2 keeps small marks such as rivets and motif plates.
--nomode: no 3x3 mode filter (it wipes out rivets a few texels wide).
--keep-box: raw-pixel boxes (4 numbers each, any count) where the texels keep their own colour instead of the
            16-colour palette: for small colour marks the palette would merge (the temper band's purple and blue).
            Same texel size as the rest, so the pixels still match. Use --hold only for lights (it is global).
Exits if the output exists (keep every version).
"""
import os
import sys

from PIL import Image

sys.path.insert(0, os.path.dirname(__file__))
import codex_concepts_batch_v01 as cb  # noqa: E402


def hexes(args, flag):
    if flag not in args:
        return []
    i = args.index(flag); out = []
    for a in args[i + 1:]:
        if a.startswith("--"):
            break
        out.append(tuple(int(a[k:k + 2], 16) for k in (0, 2, 4)))
    return out


if __name__ == "__main__":
    a = sys.argv[1:]
    src, dst = a[0], a[1]
    if os.path.exists(dst):
        sys.exit("exists: " + dst)
    os.makedirs(os.path.dirname(os.path.abspath(dst)), exist_ok=True)
    if "--shrink" in a:
        cb.SHRINK = int(a[a.index("--shrink") + 1])
    if "--nomode" in a:
        cb.MODE = 1
    raw = Image.open(src).convert("RGB")
    res = cb.scene_pass(raw, hexes(a, "--hold"), hexes(a, "--points"))
    if "--keep-box" in a:
        i = a.index("--keep-box") + 1; nums = []
        while i < len(a) and not a[i].startswith("--"):
            nums.append(int(a[i])); i += 1
        k = cb.SHRINK
        block = raw.resize((raw.width // k, raw.height // k), Image.BOX).resize((raw.width // k * k, raw.height // k * k), Image.NEAREST)
        for b in range(0, len(nums), 4):
            x0, y0, x1, y1 = (v // k * k for v in nums[b:b + 4])
            res.paste(block.crop((x0, y0, x1, y1)), (x0, y0))
    res.save(dst)
    print("wrote", dst)
