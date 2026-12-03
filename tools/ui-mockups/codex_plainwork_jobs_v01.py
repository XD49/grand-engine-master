"""Codex Plainwork test job v01 (director GO via the Office Lead, 2026-12-03).
Plainwork = the director's new look for everything the Master builds: a worn, about-100-years-old version of a
Rams / Braun / Teenage-Engineering-like design language (flat keys, printed labels, one round dial).
4 images (cap 10): HUD in the third-person view, iso build menu, D1 cast plate as a nameplate strip, and the
Ancients' "Old Plainwork" glyph panel for contrast.
Inputs: the two director refs (style only) plus a layout frame where there is one. Raw output stays in _codex/.
No names, paths or personal details in prompts. Prompts are printed with --dry so they can be logged as sent.
Run: python tools/ui-mockups/codex_plainwork_jobs_v01.py <job-id|all> [--dry]
"""
import os
import shutil
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from codex_ui_jobs_v01 import CODEX, RAW  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
REFS = os.path.join(ROOT, "reports", "ui", "refs", "ui-director-refs")
REF_A = "316a02cf7dd3bcbe88119e786bec3bb8.png"   # grid of small appliances: flat panels, round dials, printed labels
REF_B = "4c3db4d1b7d14b93496476f232d29f73.png"   # key grid: flat square keys, printed labels, one round knob

LOOK = ("The look is called Plainwork: the industrial design language of the reference images (flat square keys "
        "in a tidy grid, small printed sans-serif labels, one round dial, plain rectangles, generous even margins, "
        "no decoration), but made about 100 years ago from enamelled sheet steel and cast iron and used hard "
        "ever since: chipped enamel showing dark iron underneath, faded printed labels, a little frost on the top "
        "edges, soot in the corners. Enamel colours: warm grey #8F887A, dark slate #474C54, bone #E6DDC8 for the "
        "printing. No white plastic, no clean new surfaces, and no orange anywhere. The one accent colour is "
        "yellow #F2B226, used ONLY on the single control that is in use right now; everything else is grey, "
        "slate and bone. Rivets, where a plate has them, are small square steel-grey rivets, never gold or brass. "
        "It must read as a 2000s PlayStation 2 era game: chunky, hard-edged, crisp visible pixels, a small colour "
        "palette, flat colour planes with two or three tones each, no soft glow, no blur, no photo texture. "
        "Diagonal hazard stripes in dull yellow and black are allowed on one small edge strip only. ")

COMMON = ("Use your image generation tool once to paint one new image. Do not write code and do not edit pixels "
          "with scripts; save the generated image unchanged. The reference images that show appliances and a "
          "key grid are for style only: do not copy any product, logo, brand name or text from them. ")

TAIL = ("Keep every word exactly as written; if a word cannot be painted cleanly, leave its label blank instead of "
        "inventing letters. Output exactly one PNG file in landscape format; save it in the current folder as "
        "{out}. Do not edit or crop the file after saving.")

JOBS = {
    "hud": (["ui_hud.png", REF_B, REF_A], "plainwork_hud_v01.png",
            "The first attached image is the layout: an in-game screen with a 3D game scene seen from behind a "
            "small figure, third-person view, with a heads-up display on top. Repaint the whole screen. Keep the "
            "3D game scene as it is: do not add creatures, objects or lights. Repaint the heads-up display in "
            "Plainwork: in the bottom middle a single row of eight flat worn square keys printed 1 to 8, the third "
            "key is the one in use and is the only yellow thing; top right one round dial with a needle and a "
            "thick red #E8553C redline segment for heat, the red is the only red on screen, printed ENGINE under "
            "it; top left a flat label strip printed FUEL and ORE with two plain bar meters; above the keys a thin "
            "printed text line reading: A second pry bar. The north seal will give. Small square steel rivets on "
            "the corners of each plate. "),
    "build": (["ui_build.png", REF_B, REF_A], "plainwork_build_v01.png",
              "The first attached image is the layout: a build menu over a dimmed isometric game scene seen from "
              "above at an angle. Repaint the whole screen. Keep the scene behind dimmed and unchanged. Repaint the "
              "build menu in Plainwork as one flat worn control panel: a row of flat printed tab keys along the top "
              "reading MAKE, POWER, WALLS, the MAKE key in use; below it a 4 by 2 grid of flat square keys, each "
              "with a simple printed line pictogram of a machine, the selected key framed in yellow; on the right a "
              "printed label column reading COST, SIZE, HEAT with plain numbers. One diagonal hazard stripe strip "
              "along the bottom edge of the panel. Small square steel rivets on the panel corners. "),
    "plate": (["ui_cast_hud_v01.png", REF_B, REF_A], "plainwork_plate_v01.png",
              "The first attached image shows the old heavy cast-plate interface; take only its dark iron and "
              "light edge wear. Paint, centred on a plain dark slate background, a set of three long horizontal "
              "Plainwork nameplate strips of the same family as flat worn keys, stacked with even gaps, like "
              "maker's nameplates screwed onto a machine: the top strip printed SMELTER, the middle strip printed "
              "FUEL TRAY with a small round dial window at its right end, the bottom strip printed STAGE 2 with a "
              "thin yellow tick at its left end (the only yellow). Each strip has a small square steel rivet at "
              "each end. Flat front view, no perspective. "),
    "ancient": ([REF_B, REF_A], "plainwork_ancient_v01.png",
                "Paint, centred on a plain dark background, one ancient glyph panel seen straight on: the same "
                "tidy grid of square keys and one round dial as Plainwork, but made by a vanished people thousands "
                "of years before: keys of pale worn stone and cracked off-white ceramic, set in a frame of dark "
                "bronze #6E5236 with a soft greenish patina, everything worn smooth and rounded by time. The keys "
                "carry carved glyph marks only: simple geometric lines, circles and notches, with no letters, no "
                "numbers and no words anywhere. No yellow, no red, no hazard stripes. Faint frost in the carved "
                "lines. "),
}


def jobs():
    for jid, (refs, out, body) in JOBS.items():
        yield jid, refs, out, COMMON + body + LOOK + TAIL.format(out=out)


def run(job):
    jid, refs, out, prompt = job
    if os.path.exists(os.path.join(RAW, out)):
        return jid, "exists"
    args = [CODEX, "exec", "--skip-git-repo-check", "-s", "workspace-write", "-C", RAW]
    for r in refs:
        if r in (REF_A, REF_B) and not os.path.exists(os.path.join(RAW, r)):
            shutil.copy(os.path.join(REFS, r), os.path.join(RAW, r))
        args += ["-i", os.path.join(RAW, r)]
    r = subprocess.run(args + ["-"], input=prompt, capture_output=True, text=True,
                       encoding="utf-8", errors="replace", timeout=900)
    with open(os.path.join(RAW, "pw01_" + jid + ".log"), "w", encoding="utf-8") as fh:
        fh.write(r.stdout + "\n---\n" + r.stderr)
    return jid, "ok" if os.path.exists(os.path.join(RAW, out)) else "missing (rc %d)" % r.returncode


if __name__ == "__main__":
    want = sys.argv[1]
    sel = [j for j in jobs() if want == "all" or j[0] == want]
    if "--dry" in sys.argv:
        for j in sel:
            print(j[0], "|", j[1], "|", j[2], "|", j[3], "\n")
        sys.exit()
    with ThreadPoolExecutor(4) as ex:
        for jid, st in ex.map(run, sel):
            print(jid, st, flush=True)
