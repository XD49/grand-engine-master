"""Sound 2026-12-06: mp3 previews of the FactorySet. Blender's Python, no installs, no sound device:
blender.exe -b --factory-startup --python tools/sound/cut_factory_previews.py -- <FactorySet dir> <out dir>
Levels = file x README volume, one common makeup of +12 dB."""
import sys, os, numpy as np, aud
d, out = sys.argv[sys.argv.index("--") + 1:][:2]; os.makedirs(out, exist_ok=True); SR = 44100; r = np.random.default_rng(9)
def L(n): return aud.Sound(os.path.join(d, n + ".wav")).data()[:, 0].astype(float)
def mix(sec): return np.zeros(int(sec * SR))
def put(b, x, t, v):
    a = int(t * SR); n = min(len(x), len(b) - a)
    if n > 0: b[a:a + n] += x[:n] * v
def save(name, y, db=12.0):
    y = y * 10 ** (db / 20); pk = np.abs(y).max(); y = y / pk * .95 if pk > .95 else y
    aud.Sound.buffer(y.astype(np.float32).reshape(-1, 1), SR).write(os.path.join(out, name + ".mp3"), SR, 1, aud.FORMAT_S16, aud.CONTAINER_MP3, aud.CODEC_MP3, 128000); print("wrote", name)
# 30 seconds of work: 10 picks (a chip swing, then the ore klink 0.25 s later), 2 bars, a ship
y = mix(30); t = 1.0; last = -1
for i in range(10):
    c = int(r.integers(1, 4)); c = c if c != last else c % 3 + 1; last = c
    put(y, L(f"pick_chip_{c:02d}"), t, .16); put(y, L(f"ore_klink_{int(r.integers(1, 4)):02d}"), t + .25, .25); t += float(r.uniform(1.6, 2.4))
    if i == 4: put(y, L("bar_drop_01"), t + .3, .16); put(y, L("bar_drop_02"), t + .62, .16)
put(y, L("ore_klink_twin"), 20.0, .25); put(y, L("craft_snip"), 22.0, .16); put(y, L("ship_load"), 25.0, .32)
save("snd-factory_30s_of_work", y)
# the rare ones, one after another
y = mix(14); put(y, L("research_relay"), .4, .20); put(y, L("milestone_bolt"), 2.0, .25); put(y, L("stage_lock"), 4.2, .32); put(y, L("ore_surge"), 7.0, .25); put(y, L("boom_big"), 9.4, .63)
save("snd-factory_big_moments", y)
y = mix(3.6); put(y, L("hurt_01"), .3, .40); put(y, L("bite_01"), 1.0, .25); put(y, L("hurt_02"), 1.8, .40); put(y, L("bite_02"), 2.6, .25)
save("snd-factory_hurt_bite", y)
