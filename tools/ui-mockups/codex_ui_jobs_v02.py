"""Codex UI paint-over job v02: the director's mix (of-ui-codex-directions, REVISE, 12-02):
"I like the amount of clean + grime of cast plate.. but i like the details and color palate of field tags ...
the tag that attach to the edge looks like brass edging.. which I like .. ( however I dont like the actual hanging tag)".
So: D1 cast plate's clean/grime level + D2 field tags' details and palette + brass edge caps, no hanging tags.
2 edging options x 3 frames (HUD, Log entry, Build menu) = 6 images, plus 1 test (try 1: Codex added red creatures to the scene, so the scene line was added) = 7 (cap 10).
  M1 brass caps: edge caps in worn world brass, duller than the HUD's yellow accent.
  M2 copper caps (pick, after review): edge caps in the oxidised copper-brown D2 drew.
Each job attaches 3 images: the layout frame, the D1 cast repaint (grime level) and the D2 tag repaint (details, palette).
Raw output stays in _codex/ (not tracked). Prompts are printed so they can be logged as sent. No names, paths or personal details.
Run: python tools/ui-mockups/codex_ui_jobs_v02.py <job-id|all> [--dry]
"""
import os
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from codex_ui_jobs_v01 import CODEX, FRAMES, RAW  # noqa: E402

EDGE = {
    "m1": "worn brass: a dull dark-gold metal, darker and browner than the bright yellow used for bars and the "
          "selected slot, rubbed a little lighter only on the outer corner",
    "m2": "oxidised copper: a dull rust-brown metal with a few darker pits, exactly like the edge pieces in the third image",
}

COMMON = ("Use your image generation tool once to paint a new version of the whole first attached screen. Do not write "
          "code and do not edit pixels with scripts; save the generated image unchanged. The first image is the layout: "
          "it shows {what} Keep the exact layout of the first image: every panel, bar, gauge, icon slot and block of text "
          "stays in the same place and at the same size; do not add, remove or move any interface element. Keep the 3D game scene behind the interface as it is: do not add creatures, objects or lights to it. "
          "The second and third images are two earlier repaints of the same screen, for style only. "
          "Take the level of cleanness and grime from the second image: clean, solid plates with only light wear at the "
          "edges, no heavy rust spots, no blotchy dirt. Take the panel details and the colour palette from the third "
          "image: dark blue-grey riveted sheet steel, bone-white labels, small rivets, and small metal caps that clamp "
          "onto the panel edges and corners. Paint those edge caps in {edge}. "
          "Do not paint any hanging tags, labels on string or wire, leather tags or chalk tally marks; nothing hangs "
          "off a panel. "
          "It must read as the interface of a 2000s PlayStation 2 era game: chunky, hard-edged, crisp visible pixels, "
          "a small colour palette, flat colour planes with at most two or three tones, no soft glow, no blur, no "
          "photo texture. Avoid ornate thin gold filigree and hexagon frames. The only danger sign is a thick red "
          "redline arc segment on the round gauge, like on an engine rev gauge, in red #E8553C; use red nowhere else. "
          "Keep every word exactly as written in the same place; if a word cannot be kept cleanly, leave its plate "
          "blank instead of inventing letters. "
          "Output exactly one PNG file in landscape format; save it in the current folder as {out}. "
          "Do not edit or crop the file after saving.")


def jobs():
    for m in EDGE:
        for f, (src, what) in FRAMES.items():
            out = "ui_mix%s_%s_v02.png" % (m[1], f)
            refs = [src, "ui_cast_%s_v01.png" % f, "ui_tag_%s_v01.png" % f]
            yield "%s_%s" % (m, f), refs, out, COMMON.format(what=what, edge=EDGE[m], out=out)


def run(job):
    jid, refs, out, prompt = job
    if os.path.exists(os.path.join(RAW, out)):
        return jid, "exists"
    args = [CODEX, "exec", "--skip-git-repo-check", "-s", "workspace-write", "-C", RAW]
    for r in refs:
        args += ["-i", os.path.join(RAW, r)]
    r = subprocess.run(args + ["-"], input=prompt, capture_output=True, text=True,
                       encoding="utf-8", errors="replace", timeout=900)
    with open(os.path.join(RAW, "v02_" + jid + ".log"), "w", encoding="utf-8") as fh:
        fh.write(r.stdout + "\n---\n" + r.stderr)
    return jid, "ok" if os.path.exists(os.path.join(RAW, out)) else "missing (rc %d)" % r.returncode


if __name__ == "__main__":
    want = sys.argv[1]
    sel = [j for j in jobs() if want == "all" or j[0] == want]
    if "--dry" in sys.argv:
        for j in sel:
            print(j[0], "|", j[1], "|", j[3], "\n")
        sys.exit()
    with ThreadPoolExecutor(3) as ex:
        for jid, st in ex.map(run, sel):
            print(jid, st, flush=True)
