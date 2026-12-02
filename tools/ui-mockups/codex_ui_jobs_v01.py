"""Codex UI paint-over job v01 (try 2: the first cast_hud try patched pixels with code, so the prompt now asks for one generated image): 3 art directions x 3 frames (HUD, Log entry, Build menu) = 9 images.
Raw output stays in _codex/ (not tracked). Prompts are printed so they can be logged as sent.
Run: python tools/ui-mockups/codex_ui_jobs_v01.py <job-id|all> [--dry]
No names, paths or personal details go into the prompts.
"""
import os
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW = os.path.join(ROOT, "_codex")
CODEX = r"C:\Program Files\WindowsApps\OpenAI.Codex_26.1123.12889.0_x64__2p2nqsd0c76g0\app\resources\codex.exe"

FRAMES = {
    "hud": ("ui_hud.png", "an in-game screen: a 3D game scene with a small heads-up display on top of it: "
            "a round engine gauge at the top right with a small resource panel beside it, an objective line at the top left, "
            "a carry panel at the bottom left, a row of numbered building slots along the bottom, and a small prompt line. "
            "Keep the 3D game scene behind the display exactly as it is; repaint only the display pieces."),
    "log": ("ui_log.png", "a full-screen journal page: tabs along the top, a list of creatures on the left, "
            "a large creature portrait in the middle, and a block of short text rows on the right. "
            "Keep the creature portrait exactly as it is; repaint only the page, panels, tabs and frames."),
    "build": ("ui_build.png", "a build menu over a dimmed game scene: category tabs, a grid of building icons, "
              "a details panel for the selected building, and a row of numbered slots along the bottom. "
              "Keep the building icons as they are; repaint only the panels, tabs, frames and slots."),
}

DIRS = {
    "cast": "heavy cast-iron plates poured in a foundry: thick bevelled rims, raised cast lettering, soot-black iron "
            "with a dull oiled sheen, small brass inlays for gauges and highlights, bone-white enamel filled into the "
            "raised letters and chipped at the edges. Shapes are blunt and thick, like the door of a furnace.",
    "tag": "hand-made from scrap by a mechanic: riveted strips of dark blue-grey sheet steel and dull oxidised copper, "
           "labels in bone-white paint, stencilled or hand-brushed, small leather tags tied on with wire, chalk tally "
           "marks. Rough but tidy, like a workshop tool board.",
    "glass": "dark smoked-glass instruments in thin blackened-steel bezels; numbers and labels glow a warm orange-white "
             "like old valve-lit dials; gauges use a needle on a curved scale; panels are near-black and calm, "
             "with very few lines.",
}

COMMON = ("Use your image generation tool once to paint a new version of the whole attached screen, using the attached image as the reference for layout. Do not write code and do not edit pixels with scripts; save the generated image unchanged. Paint over the attached game interface mockup. It shows {what} "
          "Keep the exact layout: every panel, bar, gauge, icon slot and block of text stays in the same place and at "
          "the same size; do not add, remove or move any interface element. Redesign the look of the interface in "
          "this style: {style} "
          "It must read as the interface of a 2000s PlayStation 2 era game: chunky, hard-edged, crisp visible pixels, "
          "a small colour palette, flat colour planes with at most two or three tones, no soft glow, no blur, no "
          "photo texture. Avoid: black-and-yellow stripes or any hazard stripes, ornate thin gold filigree, "
          "hexagon frames. The only danger sign is a thick red redline arc segment, like on an engine rev gauge, in "
          "red #E8553C; use red nowhere else. Keep every word exactly as written in the same place; if a word cannot "
          "be kept cleanly, leave its plate blank instead of inventing letters. "
          "Output exactly one PNG file in landscape format; save it in the current folder as {out}. "
          "Do not edit or crop the file after saving.")


def jobs():
    for d in DIRS:
        for f, (src, what) in FRAMES.items():
            out = "ui_%s_%s_v01.png" % (d, f)
            yield "%s_%s" % (d, f), src, out, COMMON.format(what=what, style=DIRS[d], out=out)


def run(job):
    jid, src, out, prompt = job
    if os.path.exists(os.path.join(RAW, out)):
        return jid, "exists"
    r = subprocess.run([CODEX, "exec", "--skip-git-repo-check", "-s", "workspace-write", "-C", RAW,
                        "-i", os.path.join(RAW, src), "-"], input=prompt, capture_output=True, text=True,
                       encoding="utf-8", errors="replace", timeout=900)
    with open(os.path.join(RAW, jid + ".log"), "w", encoding="utf-8") as fh:
        fh.write(r.stdout + "\n---\n" + r.stderr)
    return jid, "ok" if os.path.exists(os.path.join(RAW, out)) else "missing (rc %d)" % r.returncode


if __name__ == "__main__":
    want = sys.argv[1]
    sel = [j for j in jobs() if want == "all" or j[0] == want]
    if "--dry" in sys.argv:
        for j in sel:
            print(j[0], "|", j[3], "\n")
        sys.exit()
    with ThreadPoolExecutor(3) as ex:
        for jid, st in ex.map(run, sel):
            print(jid, st, flush=True)
