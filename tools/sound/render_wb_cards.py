"""Sound (office), 2026-12-03: play-button clips for World Book cards (PROPOSED).
ch5 card 9 "How they sound": a 14 s montage of the rule "metal only, no open roar, a breath felt inside the metal",
using the DECIDED raider redo sounds (render_raiders_v2.py, director round 2 "New is right, keep it") and the nest's engine missing beats.
Usage: python tools/sound/render_wb_cards.py <decoded source dir> <out dir>
Page level: gated RMS -20 dBFS, peaks <= -1 dBFS (mono WAV; convert to mp3 with ffmpeg).
"""
import os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import render_raiders_v2 as R
from render_raiders_v2 import SR, fade, hp, mix, put, page_level, write

def wb5_card9_how_they_sound():  # 14 s
    n = 14.0; y = mix(n)
    nest = R.nest()                                                            # the nest: a stolen engine that never finds its beat
    put(y, fade(nest[: int(4.6 * SR)], 0.6, 1.2), 0.0, 0)
    put(y, R.knocker_tell_charge_hit(), 3.4, 0)                                # the Knocker: three knocks, the charge, iron on iron
    put(y, R.glowplug_tell_pounce(), 8.3, -1)                                  # the Glowplug: torch whine, the click, fire and iron
    tail = nest[int(5.0 * SR): int(8.6 * SR)]                                  # back to the nest: missing beats, the breath felt under the metal
    put(y, fade(tail, 0.8, 1.6), 10.4, -2)
    return y

CLIPS = [("snd-wb5_card9_how_they_sound", wb5_card9_how_they_sound)]

if __name__ == "__main__":
    out = sys.argv[2]; os.makedirs(out, exist_ok=True)
    for name, fn in CLIPS:
        write(os.path.join(out, name + ".wav"), page_level(hp(fn(), 30)))
