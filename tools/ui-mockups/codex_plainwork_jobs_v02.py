"""Codex Plainwork test job v02 (director, via the Office Lead, 2026-12-03): "another pass... replicate Dieter Rams
more closely... just use our accent color only". New refs: the Braun wall unit and a Rams/TE panels board.
v02 vs v01: light warm-grey panels, pin-hole grilles, thin scale lines, rounded-square keys in a strict grid, small knobs,
a short slider, LED dots, modules side by side like the wall unit. Accent ONLY #F2B226. No orange, red or blue anywhere
(the heat dial shows overheat with a #F2B226 band and grey ticks). Light wear only. Same 4 parts as v01.
4 images (cap 10). Raw output stays in _codex/. No names, paths or personal details in prompts.
Run: python tools/ui-mockups/codex_plainwork_jobs_v02.py <job-id|all> [--dry]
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
WALL, PANELS = "rams-braun-wall-unit.png", "rams-te-panels.png"

COMMON = ("Use your image generation tool once to paint one new image. Do not write code and do not edit pixels "
          "with scripts; save the generated image unchanged. The reference images of a wall audio system and of "
          "audio devices and key grids are for style only: do not copy any product, logo, brand name or text "
          "from them, and do not use their orange, red or blue. ")

LOOK = ("Style: follow the 1960s functional industrial design in the reference images closely: light warm-grey "
        "panels (#B8B2A6 with #9A958A shade), fields of fine pin-hole speaker grille, thin printed scale lines and "
        "tick marks, small precise sans-serif labels printed in dark grey #3A3D42, rounded-square keys in a strict "
        "grid, small round knobs, one short slider, and tiny round LED dots for state. Generous empty space, every "
        "element aligned to one grid, separate modules set side by side like the wall unit. Seams between modules "
        "and small square steel-grey rivets at module corners, never gold or brass. "
        "The ONLY colour is yellow #F2B226, used only on the one control in use or a lit LED; everything else is "
        "warm grey, dark grey and steel. No orange, no red, no blue, no green anywhere in the interface. "
        "Light wear, as on a well-used object about 100 years old, not a ruin: slightly faded print, a few small "
        "chipped edges showing dark metal, a little grime in the seams, a thin line of frost on top edges. "
        "It must read as a 2000s PlayStation 2 era game: chunky, hard-edged, crisp visible pixels, a small colour "
        "palette, flat colour planes with two or three tones each, no soft glow, no blur, no photo texture. ")

TAIL = ("Keep every word exactly as written; if a word cannot be painted cleanly, leave its label blank instead of "
        "inventing letters. Output exactly one PNG file in landscape format; save it in the current folder as "
        "{out}. Do not edit or crop the file after saving.")

JOBS = {
    "hud": (["ui_hud.png", WALL, PANELS], "plainwork_hud_v02.png",
            "The first attached image is the layout: an in-game screen with a 3D game scene and a heads-up display "
            "on top. Repaint the whole screen as a third-person view. Keep the 3D scene's buildings and ground; do "
            "not add creatures, lights or other objects, except one figure: in the lower middle, seen from behind "
            "and slightly above, the player character, a hooded figure in a long padded coat with a scarf, steel "
            "shoulder plates and one plain stripe band around the arm, in dull dark colours. Repaint the heads-up "
            "display in the style below as a few small separate modules: bottom middle a module with one strict row "
            "of eight rounded-square keys printed 1 to 8, the third key is the one in use and is the only yellow key, "
            "with a tiny yellow LED dot above it; top right a small module with one round dial for heat: thin grey "
            "tick marks around it, a needle, a short yellow #F2B226 band on the last part of the scale for "
            "overheat, printed HEAT under it; top left a module printed FUEL and ORE with two thin scale-line meters "
            "and a small pin-hole grille field at its end; above the keys one line of small printed text reading: "
            "A second pry bar. The north seal will give. "),
    "build": (["ui_build.png", WALL, PANELS], "plainwork_build_v02.png",
              "The first attached image is the layout: a build menu over a dimmed isometric game scene. Repaint the "
              "whole screen. Keep the scene behind dimmed and unchanged, and remove the small icon bar at the bottom "
              "of the screen. Repaint the build menu in the style below as one wide unit made of three modules side "
              "by side like the wall unit: on the left a narrow module with three small rounded keys stacked, printed "
              "MAKE, POWER, WALLS, a yellow LED dot next to MAKE; in the middle a module with a strict 4 by 2 grid of "
              "rounded-square keys, each with a small simple line pictogram of a machine printed in dark grey, the "
              "selected key printed in yellow; on the right a module with a pin-hole grille field on top and printed "
              "labels COST, SIZE, HEAT with plain numbers and thin scale lines, and one short slider. "),
    "plate": (["ui_cast_hud_v01.png", WALL, PANELS], "plainwork_plate_v02.png",
              "The first attached image shows an older heavy interface; take only its small square steel rivets. "
              "Paint, centred on a plain dark slate background, three long horizontal nameplate strips stacked with "
              "even gaps, made in the style below like the label strips on the wall unit's modules: the top strip "
              "printed SMELTER with a thin scale line under the word, the middle strip printed FUEL TRAY with a "
              "small pin-hole grille field at its right end, the bottom strip printed STAGE 2 with one tiny yellow "
              "LED dot at its left end (the only yellow). Each strip has a small square steel rivet at each end. "
              "Flat front view, no perspective. "),
    "ancient": ([WALL, PANELS], "plainwork_ancient_v02.png",
                "Paint, centred on a plain dark background, one ancient glyph panel seen straight on that follows the "
                "same layout ideas as the style below (a strict grid of rounded-square keys, one round dial, a field "
                "of small round holes, modules side by side) but was made by a vanished people thousands of years "
                "earlier: keys of pale worn stone and cracked off-white ceramic, a frame of dark bronze #6E5236 with a "
                "soft greenish patina, everything worn smooth and rounded. The keys carry carved glyph marks only: "
                "simple lines, circles and notches, with no letters, no numbers and no words anywhere. No yellow, no "
                "red, no hazard stripes. Faint frost in the carved lines. Ignore the colour rule below for this "
                "panel: it uses only stone, ceramic and bronze colours. "),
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
        if r in (WALL, PANELS) and not os.path.exists(os.path.join(RAW, r)):
            shutil.copy(os.path.join(REFS, r), os.path.join(RAW, r))
        args += ["-i", os.path.join(RAW, r)]
    r = subprocess.run(args + ["-"], input=prompt, capture_output=True, text=True,
                       encoding="utf-8", errors="replace", timeout=900)
    with open(os.path.join(RAW, "pw02_" + jid + ".log"), "w", encoding="utf-8") as fh:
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
