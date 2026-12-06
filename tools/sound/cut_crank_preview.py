"""Sound 2026-12-06: one mp3 preview of the CrankSet (taps, a good tap, a slip, four catches, the die + cold cough) for a board card. Blender's Python, no installs, no sound device:
blender.exe -b --factory-startup --python tools/sound/cut_crank_preview.py -- <CrankSet dir> <EngineSet dir> <out dir>"""
import sys, os, numpy as np, aud
crank, eng, out = sys.argv[sys.argv.index("--") + 1:][:3]; os.makedirs(out, exist_ok=True); SR = 44100
def L(d, n): return aud.Sound(os.path.join(d, n + ".wav")).data()[:, 0].astype(float)
y = np.zeros(int(15.5 * SR))
def put(x, t, v):
    a = int(t * SR); n = min(len(x), len(y) - a); y[a:a + n] += x[:n] * v
# pulls at an uneven human rhythm, rotating the four taps, one good tap on the beat, one slip
tt = [.3, .95, 1.55, 2.2, 2.8, 3.45, 4.05]; seq = ["01", "02", "03", "04", "01", "good", "02"]
for t, s in zip(tt, seq): put(L(crank, "crank_tap_good" if s == "good" else f"crank_tap_{s}"), t, .40 if s == "good" else .32)
put(L(crank, "crank_slip"), 4.8, .25)
for t, s in zip((5.8, 6.4, 7.0, 7.55, 8.1), ("03", "04", "good", "01", "02")): put(L(crank, "crank_tap_good" if s == "good" else f"crank_tap_{s}"), t, .40 if s == "good" else .32)
for k, t in enumerate((6.0, 7.2, 8.3, 9.2)): put(L(crank, f"crank_catch_{k + 1:02d}"), t, .5)   # cylinders catching one after another
put(L(eng, "eng_ignite_rumble"), 9.9, 1.0)                                                       # it lives
# then a failed restart: taps, catch, catch, the die and the cold cough
for t in (11.3, 11.9, 12.5): put(L(crank, "crank_tap_02"), t, .32)
put(L(crank, "crank_catch_01"), 11.6, .5); put(L(crank, "crank_die"), 12.9, .40); put(L(eng, "eng_cold_cough"), 14.0, 1.0)
y *= 10 ** (9 / 20); pk = np.abs(y).max(); y = y / pk * .95 if pk > .95 else y
aud.Sound.buffer(y.astype(np.float32).reshape(-1, 1), SR).write(os.path.join(out, "snd-crank_sequence.mp3"), SR, 1, aud.FORMAT_S16, aud.CONTAINER_MP3, aud.CODEC_MP3, 128000)
print("wrote snd-crank_sequence", round(len(y) / SR, 1), "s peak", round(float(np.abs(y).max()), 2))
