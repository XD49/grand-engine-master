"""Sound, 2026-12-06: cut the game files for the director's picks (gun B, Kindler death B, build A) out of the listening-page demos.
Run inside Blender's Python (no installs, no sound device): blender.exe -b --factory-startup --python tools/sound/cut_m1_picks.py -- <audio dir> <out dir>
<audio dir> = studio-board/listening/audio. The demos are lossy mp3 with a little room reverb (wet 0.05), so these are PROPOSED cuts;
the clean version comes from render_m1_picks.py on a PC that has the decoded source recordings and scipy.
Each cut is faded, DC-removed and baked mono 44.1 kHz 16-bit WAV at -1 dBFS peak."""
import sys, os, numpy as np, aud
a, out = sys.argv[sys.argv.index("--") + 1:][:2]
os.makedirs(out, exist_ok=True); SR = 44100
def load(n): return aud.Sound(os.path.join(a, n)).data()[:, 0].astype(float)
def cut(x, t0, dur, fi=0.002, fo=0.05):
    y = x[int(t0 * SR): int((t0 + dur) * SR)].copy(); y -= y.mean()
    i, o = int(fi * SR), min(len(y) // 2, int(fo * SR)); y[:i] *= np.linspace(0, 1, i); y[-o:] *= np.linspace(1, 0, o)
    return y / (np.abs(y).max() + 1e-12) * 0.891
def save(name, y):
    aud.Sound.buffer(y.astype(np.float32).reshape(-1, 1), SR).write(os.path.join(out, name + ".wav"), SR, 1, aud.FORMAT_S16, aud.CONTAINER_WAV, aud.CODEC_PCM)
    print("wrote", name, round(len(y) / SR, 3), "s")
g = load("m1_gun_B_v01.mp3")
for i, t in enumerate((0.3, 0.9, 1.5)): save(f"gun_b_shot_{i + 1:02d}", cut(g, t - 0.004, 0.2, 0.001, 0.08))
for i, k in enumerate((10, 11, 12)): save(f"gun_b_shot_low_{i + 1:02d}", cut(g, 2.4 + 0.1 * k - 0.004, 0.1, 0.001, 0.04))  # the last-5-rounds click, cut tight (10/s)
save("gun_b_empty", cut(g, 4.05 - 0.004, 0.12, 0.001, 0.05))
d = load("m1_glowplug_death_B_v01.mp3"); save("kindler_death_b", cut(d, 0.38, 3.3, 0.002, 0.9))
b = load("m1_build_A_v01.mp3")
for i, t in enumerate((0.3, 1.3, 2.4)): save(f"build_a_place_{'small mid big'.split()[i]}", cut(b, t - 0.01, 0.8, 0.002, 0.2))
save("build_a_deny", cut(b, 3.7 - 0.005, 0.4, 0.002, 0.15)); save("build_a_remove", cut(b, 5.4 - 0.01, 1.2, 0.002, 0.3))
