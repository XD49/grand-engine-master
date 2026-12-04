# Logistics mock-up v02 (director on v01: "very nice but it looks just like factorio")

Kept: the loop (ore → Jib 1 → 2×2 machine → Jib 2 → out), the Jib, the seamless 5 s loop at 1 tile = 1 m, and third person as the main view.
Removed the Factorio cues: flat belts in grey lanes, the drawn tile grid, and items riding in a row at floor level.
Added: a hooded Master, warm dusk light, rusted iron with brass trim, and an engine tower and rock spires in the distance.

Options (one GIF each, third person, 640×360, 15 fps, 5 s):
- **A buckets** (`logistics_mockup_v02_A.gif`): ore rides in buckets hung from an overhead cable on wooden towers with sheaves. The empty buckets return on the second cable. Output goes out the same way.
- **B carts** (`logistics_mockup_v02_B.gif`): small iron carts on rails with wooden sleepers. They come out of a rock tunnel portal and go into another.
- **C chutes** (`logistics_mockup_v02_C.gif`): ore pours from a bin on stilts down an iron chute onto a pick tray. Bars slide down an out-chute into a wagon. A yard crane slews behind with a hanging load.

Review sheet: `logistics_mockup_v02_sheet.png`, showing each option in third person at 0 s and 2.5 s plus the build-mode iso at 0 s.

Scripts:
- `logistics_mockup_v02.py -- <A|B|C>` (Blender 5.1, Eevee, never overwrites)
- `compose_v02.py` (the sheet)

Render time: about 25–50 s per option. The .blend files and frame folders stay out of git.
