"""Sound (office), 2026-12-04, PROPOSED: M1 sounds for the director's picks on listening page v15. Two takes each of:
the gun (Locked: 10 shots/s, 30-round magazine; 3 rotating variants; the last 5 rounds add a thin click), the hits (armour ping vs
weak-spot thud, ch8 5.7 rule 8), the Glowplug death (the redo had none), and build place / deny / remove.
Built only from logged recordings (Freesound CC0, Sonniss GDC 2017 Part 3) and synth. No downloads.
Usage: python tools/sound/render_m1_picks.py <decoded source dir> <out dir> [--force]
v01 names; an existing file is never overwritten unless --force. Page clips: gated RMS -20 dBFS, peaks <= -1, hp 30 Hz.
The one-shot functions (shot, ping, thud, glow_death, place, deny, remove) are what the game files get cut from after the pick.
"""
import os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_raiders_v2 as R
from render_raiders_v2 import SR, hit, seg, fade, pk, pitch, glide, lp, hp, bp, sat, db, sub, sumx, mix, put, verb, page_level, write, debris

def env(n, a, d):  # a fast attack (s) and an exponential decay (s)
    t = np.arange(n) / SR; return (1 - np.exp(-t / a)) * np.exp(-t / d)

def ring(f, dur, dec, glide_to=1.0):  # a struck metal partial
    t = np.arange(int(dur * SR)) / SR; fr = f * (1 + (glide_to - 1) * t / dur)
    return np.sin(2 * np.pi * np.cumsum(fr) / SR) * np.exp(-t / dec)

def noise(n, seed): return np.random.default_rng(seed).standard_normal(n)

def trim(x, dur, f=0.02):
    x = x[: int(dur * SR)].copy(); k = int(f * SR); x[-k:] *= np.linspace(1, 0, k); return x

def steam(dur, g, seed=7):
    n = int(dur * SR); return hp(lp(noise(n, seed), 7000), 1800) * env(n, 0.01, dur / 3) * db(g)

# ---------------- the gun: dry, punchy, an iron action; tail under 0.1 s ----------------
def shot(take, v, low=False):  # v = variant 0..2 (rotate each shot)
    st = [0, -0.7, 0.6][v]; n = int(0.12 * SR); y = np.zeros(n)
    if take == "A":   # "iron rattle": a tight crack, a bright iron tak, a short punch, the action cycling
        y += bp(noise(n, 11 + v) * env(n, 0.0008, 0.012), 700, 6000)
        tk = hp(pitch(hit("parry", 0.10, 0.05), st + 2), 1200) * 0.6; y[: len(tk)] += tk[:n]
        s = sub(110, 0.05, 0.6, 0.02) * 0.8; y[: len(s)] += s[:n]
        a = hp(pitch(hit("chainmail", 0.05, 0.04), st + 5), 2500) * 0.25; o = int(0.03 * SR); y[o: o + len(a)] += a[: n - o]
    else:             # "heavy bore": lower and thicker, a bigger thump, a heavier bolt
        y += bp(noise(n, 21 + v) * env(n, 0.001, 0.018), 400, 4000)
        b = pk(pitch(hit("fs814881", 0.05, 0.07), -3 + st)) * 0.7; y[: len(b)] += b[:n]
        s = sub(80, 0.07, 0.5, 0.03); y[: len(s)] += s[:n]
        a = hp(pitch(hit("plate_hard", 0.05, 0.03), st + 7), 2000) * 0.3; o = int(0.035 * SR); y[o: o + len(a)] += a[: n - o]
    if low:           # the last 5 rounds: a thinner click on top, so you hear the magazine running out
        c = hp(pitch(hit("parry", 0.10, 0.02), 10), 4000) * 0.35; o = int(0.045 * SR); y[o: o + len(c)] += c[: n - o]
    return trim(sat(y, 1.8), 0.095)

def empty_click():
    return trim(hp(pitch(hit("parry", 0.10, 0.03), 7), 3000) * 0.5, 0.05)

def gun_demo(take):  # three single shots (the 3 variants), then the end of a magazine at 10/s: 10 shots, 5 with the low click, empty
    y = mix(5.2)
    for k, t in enumerate([0.3, 0.9, 1.5]): put(y, shot(take, k), t)
    for k in range(15): put(y, shot(take, k % 3, low=k >= 10), 2.4 + 0.1 * k)
    put(y, empty_click(), 2.4 + 1.5 + 0.15); put(y, empty_click(), 2.4 + 1.5 + 0.45)
    return verb(y, 0.6, 0.06)

# ---------------- hits: armour pings (little damage) vs weak-spot thuds (the player hears where to shoot) ----------------
def ping(take, v):
    if take == "A":   # a thin ricochet: a high iron tick, a short bright ring that drops a little, a whizz
        y = sumx(hp(pitch(hit("parry", 0.10, 0.08), 6 + v), 2500) * 0.8, ring(2600 * (1 + 0.05 * v), 0.12, 0.05, 0.94) * 0.3,
                 hp(noise(int(0.06 * SR), 31 + v), 4000) * env(int(0.06 * SR), 0.001, 0.02) * 0.3)
        return trim(y, 0.12)
    y = sumx(hp(pitch(hit("plate_hard", 0.05, 0.18), 5 + v), 1800) * 0.8, ring(1900 * (1 + 0.04 * v), 0.2, 0.09) * 0.35)  # B: a longer "tang"
    return trim(y, 0.2)

def thud(take, v):
    if take == "A":   # dull and deep with a wet edge: it went in
        y = sumx(lp(pitch(hit("fs813053", 0.02, 0.25), -6 + v), 900), sub(65, 0.12, 0.5, 0.05) * 0.8,
                 lp(pitch(hit("m_squish", 0.17, 0.12), -8 + v), 1500) * 0.4)
        return trim(sat(y, 1.3), 0.22)
    y = sumx(lp(pitch(hit("fs430977", 1.10, 0.3), -5 + v), 700), sub(50, 0.15, 0.5, 0.07),   # B: deeper and hollower, like a drum of iron
             lp(pitch(hit("fs244394", 0.03, 0.25), -6 + v), 1200) * 0.5)
    return trim(sat(y, 1.3), 0.26)

def hits_demo(take):  # under gunfire at 10/s: 6 shots on the Knocker's front plate (pings), then 6 on its side (thuds), twice
    y = mix(5.4); k = 0
    for rep in range(2):
        t0 = 0.3 + rep * 2.6
        for j in range(12):
            t = t0 + 0.1 * j; put(y, shot("A", k % 3), t, -6); k += 1
            put(y, ping(take, j % 3) if j < 6 else thud(take, j % 3), t + 0.03, 0)
    return verb(y, 0.7, 0.08)

# ---------------- the Glowplug death (heat, pressure, a gas jet) ----------------
def glow_death(take):
    if take == "A":   # "gutters out": a pop, the torch falling away, the sizzle dying, a long hiss, bits of hot iron
        y = mix(3.0)
        put(y, sat(sumx(pk(hit("fs592572", 1.79, 0.6)) * 0.8, sub(60, 0.3, 0.5, 0.1) * 0.6), 1.4), 0.0)
        tor = glide(seg("fs453408", 5.0, 1.6), 2, -10); tor = bp(tor, 300, 6000) * env(len(tor), 0.005, 0.5) * 1.4
        put(y, tor, 0.02)
        put(y, fade(hp(seg("fs396240", 1.6, 2.0), 2000), 0.01, 1.2) * db(4), 0.1, -4)
        put(y, fade(lp(seg("fs457294", 0.0, 2.6), 5000), 0.05, 1.5), 0.2, -10)
        put(y, debris(-14, 1), 0.35)
        return y
    y = mix(3.4)      # "the tank bursts": a bigger bang, a whoomph of flame, a shower of sparks, debris
    put(y, sat(sumx(pk(hit("fs430977", 1.10, 1.0)), pk(hit("fs592572", 1.79, 1.2)), sub(45, 0.6, 0.5, 0.25) * 0.8), 1.6), 0.0)
    put(y, fade(lp(seg("fs490166", 0.97, 1.0), 3000), 0.01, 0.5), 0.02, -4)
    put(y, fade(hp(seg("fs396240", 0.2, 2.5), 2500), 0.01, 1.4) * db(6), 0.08, -4)
    for k in range(3): put(y, debris(-10 - 2 * k, k), 0.2 + 0.25 * k)
    put(y, fade(lp(seg("fs457294", 0.0, 2.4), 5000), 0.05, 1.4), 0.4, -12)
    return y

def glow_demo(take):
    y = mix(4.4); put(y, glow_death(take), 0.4); return verb(y, 1.0, 0.12)

# ---------------- build mode: place, deny, remove ----------------
def place(take, size):  # size 0 small, 1 mid, 2 big: lower and heavier
    if take == "A":   # a heavy clunk, then grit settling
        y = mix(0.6)
        put(y, sat(sumx(pk(pitch(hit("plate_hard", 0.05, 0.4), -8 - 2 * size)), 0.7 * pk(lp(pitch(hit("fs813053", 0.02, 0.4), -4 - 2 * size), 1500)),
                        0.6 * sub(60 - 8 * size, 0.25, 0.5, 0.1)), 1.3), 0.0)
        put(y, debris(-18, size), 0.04)
        return trim(lp(y, 2200 - 500 * size), 0.55, 0.1)   # bigger = darker
    y = mix(0.7)      # B "bolted down": a lighter clunk, two quick wrench clicks, a breath of steam
    put(y, sat(sumx(pk(pitch(hit("plate_hard", 0.05, 0.3), -6 - 2 * size)), 0.5 * sub(70 - 8 * size, 0.2, 0.5, 0.08)), 1.3), 0.0)
    for t in (0.18, 0.28): put(y, hp(pitch(hit("parry", 0.10, 0.03), 4 - size), 2500) * 0.5, t)
    put(y, steam(0.3, -16), 0.32)
    return trim(sumx(lp(y, 2600 - 500 * size), 0.5 * hp(y, 2600)), 0.68, 0.1)   # keep the clicks bright, the clunk darker for bigger

def deny(take):  # ch8: error = a dull dead knock (never a buzz or a chime)
    def k(st):
        x = lp(pitch(hit("plate_hard", 0.05, 0.25), st), 500); x = x * env(len(x), 0.001, 0.05)
        return trim(sumx(x, sub(90, 0.08, 0.6, 0.03) * 0.5), 0.15)
    if take == "A": return k(-14)
    y = mix(0.32); put(y, k(-12), 0.0); put(y, k(-15), 0.12); return y   # B: knock-knock, the second lower

def remove(take):
    y = mix(0.9)
    if take == "A":   # unbolt (three quick clicks), the part lifts with a creak, a light clank
        for k, t in enumerate((0.0, 0.07, 0.14)): put(y, hp(pitch(hit("parry", 0.10, 0.03), 5 - k), 2500) * 0.45, t)
        put(y, fade(lp(glide(seg("fs675486", 10.0, 0.5), -4, 0), 2500), 0.05, 0.15), 0.2, 0)
        put(y, pk(pitch(hit("plate_hard", 0.05, 0.2), -2)) * 0.4, 0.68)
        return trim(y, 0.88, 0.1)
    put(y, steam(0.45, -8), 0.0)   # B: steam lets go, a chain rattle as it lifts, a lighter thunk
    put(y, hp(pitch(hit("chainmail", 0.05, 0.3), -3), 300) * 0.5, 0.2)
    put(y, sat(sumx(pk(pitch(hit("plate_hard", 0.05, 0.25), -10)) * 0.6, sub(80, 0.12, 0.5, 0.05) * 0.4), 1.2), 0.62)
    return trim(y, 0.88, 0.1)

def build_demo(take):  # place small, mid, big; deny twice; remove
    y = mix(7.0)
    for s, t in enumerate((0.3, 1.3, 2.4)): put(y, place(take, s), t)
    put(y, deny(take), 3.7); put(y, deny(take), 4.4); put(y, remove(take), 5.4)
    return verb(y, 0.5, 0.05)

CLIPS = [(f"m1_gun_{t}_v01", lambda t=t: gun_demo(t)) for t in "AB"] + [(f"m1_hits_{t}_v01", lambda t=t: hits_demo(t)) for t in "AB"] + \
        [(f"m1_glowplug_death_{t}_v01", lambda t=t: glow_demo(t)) for t in "AB"] + [(f"m1_build_{t}_v01", lambda t=t: build_demo(t)) for t in "AB"]

if __name__ == "__main__":
    out = sys.argv[2]; os.makedirs(out, exist_ok=True); force = "--force" in sys.argv
    for name, fn in CLIPS:
        p = os.path.join(out, name + ".wav")
        if os.path.exists(p) and not force: print(f"{name}: exists, skipped"); continue
        R.rng = np.random.default_rng(sum(map(ord, name)))
        write(p, page_level(hp(fn(), 30)))
