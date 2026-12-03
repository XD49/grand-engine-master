"""Sound (office), 2026-12-04: game files from the DECIDED raider redo (director, listening round 2: "New is right, keep it").
These are the same recipes as the page clips in render_raiders_v2.py, cut into one-shots and loops the game can trigger. They are
dry, or have only the recipe's own short tail; the game adds 3D space. Mono, 44.1 kHz, 16-bit, baked to -1 dBFS peak (the game
sets the level from the RaiderSet README). Sources: Freesound CC0 and Sonniss GDC 2017 cuts already in the licence log. No downloads.
Usage: python tools/sound/render_raider_game.py <decoded source dir> <out dir> [--force]
An existing file is never overwritten unless --force is given.
"""
import os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_raiders_v2 as R
from render_raiders_v2 import SR, hit, seg, fade, pk, pitch, glide, lp, hp, sat, db, sub, sumx, mix, put, write, knock, debris, breath

def loopable(x, xf=0.4):  # crossfade the tail into the head so the file loops without a click
    n = int(xf * SR); a = x[:n] * np.linspace(0, 1, n) + x[-n:] * np.linspace(1, 0, n)
    return np.concatenate([a, x[n:-n]])

# ---- Siphon ----
def siphon_move_loop():  # 4 s loop: the scurry and the lantern rattle, the hidden breath under it
    R.rng = np.random.default_rng(101)
    y = R.scurry(4.4) + R.lantern(4.4, -12); y += np.resize(breath("fs257858", 1.2, 3.5, st=-9, cut=800, g=-20), len(y))
    return loopable(y)

def siphon_steal():  # the key sound: the hose sucks fuel out, then a deep gurgle in the tank (the recipe without the outdoor tail)
    R.rng = np.random.default_rng(102)
    y = mix(3.2)
    suck = sumx(pitch(hit("fs344593", 0.61, 1.5), -5), 0.8 * pitch(hit("fs414694", 0.14, 1.2), -4))
    put(y, fade(lp(suck, 6000), 0.03, 0.2), 0.05, 0); put(y, pitch(hit("m_suck", 0.01, 0.45), -7), 0.1, -4)
    gur = sumx(pitch(hit("fs529300", 0.02, 2.4), -4), 0.7 * pitch(seg("burst_gurgle", 0.5, 2.0), -3) * db(14))
    put(y, fade(gur, 0.02, 0.3), 0.9, 2)
    put(y, fade(lp(seg("fs189314", 4.0, 3.0), 700), 0.2, 0.5), 0.0, -12)
    put(y, breath("fs257858", 3.27, 3.0, st=-10, cut=700, g=-17), 0.0)
    return fade(y, 0.002, 0.3)

def siphon_strike():  # the spray jet, the pressure hiss and the hose whip (without the scrape back)
    y = mix(0.9)
    put(y, fade(hp(seg("burst_spray", 0.0, 0.6), 600), 0.002, 0.2) * db(10), 0.01)
    put(y, fade(seg("fs457294", 5.85, 0.5), 0.002, 0.2), 0.01, -6)
    put(y, pitch(hit("m_squish", 0.17, 0.5), -6), 0.01, -2); put(y, pitch(hit("fs530075", 0.01, 0.5), -3), 0.04, -8)
    put(y, hp(pitch(hit("chainmail", 0.05, 0.4), -4), 200), 0.08, -4)
    return fade(y, 0.002, 0.15)

def siphon_death(st=0):  # the 3-layer kill: impact (wet splat + thump), body (the tank gushes out), debris (the lantern glass)
    y = mix(3.0)
    splat = sumx(pitch(hit("m_chomp", 0.03, 1.0), -6 + st), pitch(hit("m_squish", 0.17, 0.8), -8 + st))
    put(y, sat(splat * 1.5, 1.4), 0.01); put(y, sub(70, 0.3, 0.5, 0.08) * 0.5, 0.01)
    put(y, fade(pitch(seg("fs202094", 0.0, 2.2), -5 + st), 0.01, 0.6), 0.11, -2)
    put(y, fade(seg("burst_gurgle", 0.9, 2.2), 0.05, 0.5) * db(14), 0.26, -2)
    put(y, hp(pitch(hit("shards", 0.21, 1.5), st), 500) * db(6), 0.71, -2)
    return fade(R.verb(y, 0.5, 0.08), 0.002, 0.4)

# ---- Knocker (size B, 5 m) ----
def knocker_step(i):  # 0.9 s: the deep knock, the iron tak, grit and scrap settling
    s = knock(0.75 + 0.1 * i); y = mix(0.9); put(y, s, 0.0); put(y, debris(-14, i), 0.05)
    return fade(y, 0.002, 0.15)

def knocker_charge_hit():  # the charge lands: a giant impact, debris, and the iron ring after the blow
    y = mix(2.2)
    hitv = sumx(pk(hit("fs430977", 1.10, 1.6)), 0.7 * pk(pitch(hit("fs244394", 0.03, 1.5), -3)), 0.6 * sub(38, 0.8, 0.5, 0.3))
    put(y, sat(hitv, 1.6), 0.0, 2); put(y, debris(-6, 1), 0.05)
    put(y, lp(pitch(seg("mr_drum", 6.6, 1.6), -5), 2500) * db(-6), 0.05)
    return fade(y, 0.002, 0.4)

def knocker_wall_break():  # the ram, the punch, steel tearing, debris
    y = mix(3.4)
    put(y, fade(glide(seg("fs790822", 0.21, 1.0), -4, 0), 0.02, 0.1), 0.0, -4)
    put(y, sat(sumx(pk(pitch(hit("fs814881", 0.05, 2.0), -6)), 0.8 * sub(40, 0.7, 0.5, 0.25)), 1.5), 0.8, 1)
    put(y, fade(pitch(seg("fs675486", 16.6, 2.2), -3), 0.01, 0.4), 0.85, -3)
    put(y, debris(-4, 0), 0.95); put(y, debris(-6, 2), 1.3); put(y, hp(hit("cans_tape", 0.0, 2.0), 300) * db(-12), 1.5)
    return fade(y, 0.002, 0.4)

def knocker_death():  # the same recipe as the decided page clip (ragged knocks, pistons seize, the long hiss, the last breath)
    return fade(R.knocker_death(), 0.002, 0.5)

# ---- Glowplug ----
def glowplug_pounce():  # fires at the pounce (the tell is its own file): fire and iron, then the sparks trailing
    y = mix(1.8)
    burst = sumx(pk(hit("fs592572", 1.79, 1.2)), 0.6 * pk(lp(seg("fs490166", 0.97, 0.8), 6000)), 0.5 * sub(60, 0.4, 0.5, 0.12))
    put(y, sat(burst, 1.5), 0.0, -1); put(y, hp(hit("parry", 0.10, 0.2), 900), 0.01, -6)
    put(y, fade(hp(seg("fs396240", 1.6, 1.4), 2000), 0.01, 0.5) * db(6), 0.28, -4)
    return fade(y, 0.002, 0.3)

CLIPS = [("siphon_move_loop", siphon_move_loop), ("siphon_steal", siphon_steal), ("siphon_strike", siphon_strike),
         ("siphon_death_01", lambda: siphon_death(0)), ("siphon_death_02", lambda: siphon_death(-1.5)),
         ("knocker_step_v2_01", lambda: knocker_step(0)), ("knocker_step_v2_02", lambda: knocker_step(1)),
         ("knocker_step_v2_03", lambda: knocker_step(2)), ("knocker_charge_hit", knocker_charge_hit),
         ("knocker_wall_break", knocker_wall_break), ("knocker_death_v2", knocker_death), ("glowplug_pounce", glowplug_pounce)]

if __name__ == "__main__":
    out = sys.argv[2]; os.makedirs(out, exist_ok=True); force = "--force" in sys.argv
    for name, fn in CLIPS:
        p = os.path.join(out, name + ".wav")
        if os.path.exists(p) and not force: print(f"{name}: exists, skipped"); continue
        R.rng = np.random.default_rng(sum(map(ord, name)))  # a fixed seed per clip, so each render is the same
        write(p, hp(fn(), 30), True)
