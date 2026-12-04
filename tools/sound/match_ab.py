# Sound: loudness-match set A and set B reward clips so neither wins by being louder.
# Usage: python tools/sound/match_ab.py <set A dir> <set B dir> <out dir>
# Each clip is scaled so its gated RMS (frames above -50 dBFS) is -20 dBFS, peak capped at -1 dBFS.
import sys, wave, numpy as np, os
A, B, OUT = sys.argv[1:4]
def read(p):
    w = wave.open(p); sr = w.getframerate(); ch = w.getnchannels(); sw = w.getsampwidth()
    x = np.frombuffer(w.readframes(w.getnframes()), np.int16 if sw == 2 else np.int32).astype(np.float64)
    x /= 32768 if sw == 2 else 2**31
    if ch > 1: x = x.reshape(-1, ch).mean(1)
    return x, sr
def gated_rms(x, sr):
    n = int(0.05 * sr); fr = [x[i:i+n] for i in range(0, len(x) - n, n)]
    e = np.array([np.mean(f**2) for f in fr]); e = e[e > 10**(-50/10)]
    return 10*np.log10(e.mean()) if len(e) else -99
for name in ["bell", "bonus-2", "bonus-3", "fail"]:
    for tag, d in (("A", A), ("B", B)):
        x, sr = read(os.path.join(d, name + ".wav")); r = gated_rms(x, sr)
        g = 10**((-20 - r)/20); pk = np.abs(x).max() * g
        if pk > 10**(-1/20): g *= 10**(-1/20) / pk
        y = np.clip(x * g, -1, 1)
        w = wave.open(os.path.join(OUT, f"{name}_{tag}.wav"), "wb"); w.setnchannels(1); w.setsampwidth(2); w.setframerate(sr)
        w.writeframes((y * 32767).astype(np.int16).tobytes()); w.close()
        print(f"{name}_{tag}: {len(x)/sr:.2f} s, gated RMS {r:.1f} -> {gated_rms(y, sr):.1f} dBFS, gain {20*np.log10(g):+.1f} dB")
