"""Sound 2026-12-06: mp3 previews of the ColdSet for a board card, made in Blender's Python (no installs, no sound device):
blender.exe -b --factory-startup --python tools/sound/cut_cold_previews.py -- <ColdSet dir> <EngineSet dir> <out dir>
Levels follow the README ladder (file x volume), then one common makeup of +9 dB so they are audible; the bed preview is boosted +18 dB more (it is meant to be nearly inaudible)."""
import sys, os, numpy as np, aud
cold, eng, out = sys.argv[sys.argv.index("--") + 1:][:3]; os.makedirs(out, exist_ok=True); SR = 44100
r = np.random.default_rng(5)
def L(d, n): return aud.Sound(os.path.join(d, n + ".wav")).data()[:, 0].astype(float)
def put(b, x, t, v=1.0):
    a = int(t * SR); n = min(len(x), len(b) - a)
    if n > 0: b[a:a + n] += x[:n] * v
def save(name, y, boost_db=9.0):
    y = y * 10 ** (boost_db / 20); pk = np.abs(y).max()
    if pk > 0.95: y = y / pk * 0.95
    aud.Sound.buffer(y.astype(np.float32).reshape(-1, 1), SR).write(os.path.join(out, name + ".mp3"), SR, 1, aud.FORMAT_S16, aud.CONTAINER_MP3, aud.CODEC_MP3, 128000)
    print("wrote", name, round(len(y) / SR, 2), "s")
V = {"lamp": .12, "fire": .32, "cough": 1.0, "fa": .16, "fb": .16, "thaw": .12, "full": .63, "jump": .79, "ign": 1.0, "bed": .03}
y = np.zeros(int(1.6 * SR)); put(y, L(cold, "lamp_off"), .2, V["lamp"]); put(y, L(cold, "lamp_on"), .9, V["lamp"]); save("snd-cold_lamp_off_on", y, 12)
y = np.zeros(int(2.4 * SR)); put(y, L(eng, "eng_cold_cough"), .1, V["cough"]); put(y, L(cold, "cold_fire_out"), .1, V["fire"]); save("snd-cold_fire_out", y)
for k, nm in (("fa", "freeze_a"), ("fb", "freeze_b")):   # the 10-in-a-row test: ten buildings freezing 0.35 s apart, variants rotating
    y = np.zeros(int(5.0 * SR)); last = -1
    for i in range(10):
        v = int(r.integers(1, 4));  v = v if v != last else v % 3 + 1; last = v
        put(y, L(cold, f"{nm}_{v:02d}"), .2 + .35 * i, V[k] * float(r.uniform(.85, 1.0)))
    put(y, L(cold, "thaw_01"), 4.1, V["thaw"]) if False else None
    save(f"snd-cold_{nm}_x10", y, 12)
y = np.zeros(int(4.0 * SR))
for i in range(3): put(y, L(cold, f"thaw_{i + 1:02d}"), .2 + 1.2 * i, V["thaw"])
save("snd-cold_thaw", y, 12)
y = np.zeros(int(4.2 * SR)); put(y, L(cold, "full_freeze"), .2, V["full"]); save("snd-cold_full_freeze", y)
y = np.zeros(int(3.0 * SR)); put(y, L(cold, "jump_start_catch"), .2, V["jump"]); put(y, L(eng, "eng_ignite_rumble"), .75, V["ign"] * .5); save("snd-cold_jump_catch", y)
b = L(cold, "cold_air_bed_loop"); y = np.concatenate([b, b[: 2 * SR]]) * V["bed"]; save("snd-cold_air_bed", y, 9 + 18)
