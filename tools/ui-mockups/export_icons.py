from icons import *
from PIL import Image

# Export the M1 hotbar icons (card ui-hotbar-icons-m1: A flat steel; Rack + Combo arm out) as 64x64 transparent PNGs.
# Renders one transparent strip in headless Edge, then cuts it into tiles. The slot (flat steel) is drawn by the HUD, not baked in.
M1 = ["Belt", "Splitter", "Inserter", "Chest", "Drill", "Big drill", "Smelter", "Forge", "Assembler", "Lab", "Wall"]
DST = os.path.normpath(os.path.join(HERE, "export", "hotbar-m1-64px"))

def main():
    os.makedirs(DST, exist_ok=True)
    w, h = 64 * len(M1), 64
    cells = "".join(f'<div style="width:64px;height:64px">{svg(IC[n][1], 64)}</div>' for n in M1)
    html = ('<!doctype html><html><head><meta charset="utf-8"><style>html,body{margin:0;background:transparent}</style></head>'
            f'<body><div style="display:flex">{cells}</div></body></html>')
    p = os.path.join(HERE, "_export_icons.html")
    strip = os.path.join(HERE, "_export_icons.png")
    open(p, "w", encoding="utf-8").write(html)
    exe = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
    for _ in range(3):  # headless Edge sometimes writes nothing on its first run; retry
        subprocess.run([exe, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=1",
                        "--default-background-color=00000000", f"--window-size={max(w, 800)},{max(h, 600)}",
                        f"--screenshot={strip}", "file:///" + p.replace("\\", "/")],
                       stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=60)
        if os.path.exists(strip):
            break
    im = Image.open(strip).convert("RGBA")
    for i, n in enumerate(M1):
        out = os.path.join(DST, f"ICON_hotbar_{n.title().replace(' ', '')}_v01.png")
        im.crop((i * 64, 0, i * 64 + 64, 64)).save(out)
        print("wrote", out)
    os.remove(p); os.remove(strip)

if __name__ == "__main__":
    main()
