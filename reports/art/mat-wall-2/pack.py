# MAT-WALL-2: Art's 128 px pictures -> the trial's textures.  python pack.py <.../v2_frontier/128> <.../MatTrial>
# mask = R metal, G ledge snow mask (the plate only), B snow rim noise, A smoothness (1 - rough)
import sys, os; from PIL import Image, ImageOps
S, D = sys.argv[1:3]; g = lambda n: Image.open(os.path.join(S, n + ".png")).convert("RGB").getchannel(0)
for kind in ("Plate", "Post"):
    for st in ("Dry", "Frosted"):
        a = f"Industrial{kind}_{st}_"; o = os.path.join(D, f"{kind}_{st}_")
        for t in ("colour", "normal"): Image.open(os.path.join(S, a + t + ".png")).convert("RGB").save(o + t + ".png")
        ledge = g("IndustrialPlate_Frosted_snowledge") if kind == "Plate" and st == "Frosted" else Image.new("L", (128, 128))
        Image.merge("RGBA", (g(a + "metal"), ledge, g(a + "snowtop"), ImageOps.invert(g(a + "rough")))).save(o + "mask.png")
Image.open(os.path.join(S, "IndustrialWall_macro.png")).convert("RGB").save(os.path.join(D, "Wall_macro.png"))
