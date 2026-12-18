"""Enumerate builds: every multiset of 0-6 mods that fits a frame (fixed order), and every slot order that matters (sequence mode)."""
from itertools import combinations_with_replacement, permutations

from sim import ORDERED, fits

FIVE = ["spread", "pierce", "bounce", "burst", "area"]
SHORT = {"spread": "Sp", "pierce": "Pi", "bounce": "Bo", "burst": "Bu", "area": "Ar", "kill_blast": "Kb", "heavy": "Hv", "rapid": "Rf",
         "focus": "Fo", "fork": "Fk", "point_blank": "Pb", "long_shot": "Ls", "cull": "Cu", "linger": "Li", "frenzy": "Fz"}


def name(slots, ordered=False):
    """'bounce2+burst' for a multiset; 'bounce>burst>bounce' for a slot order"""
    if not slots:
        return "bare"
    if ordered:
        return ">".join(slots)
    out, seen = [], []
    for m in slots:
        if m not in seen:
            seen.append(m)
    for m in seen:
        c = list(slots).count(m)
        out.append(m if c == 1 else f"{m}{c}")
    return "+".join(out)


def multisets(D, frame, mods, caps=None, max_slots=None):
    """every multiset of 0..slots mods from 'mods' that fits the frame; caps = {mod: max copies}"""
    caps = caps or {}
    top = max_slots or D["rules"]["slots"]
    out = []
    for k in range(top + 1):
        for c in combinations_with_replacement(mods, k):
            if any(c.count(m) > caps.get(m, top) for m in set(c)):
                continue
            if all(fits(D, frame, m, c) for m in set(c)):
                out.append(tuple(c))
    return out


def sequences(D, frame, mods):
    """Sequence mode: for every multiset, every order of the ordered mods (spread, pierce, bounce, burst) that can change the outcome.
    The other mods (bigger area) do the same in any slot, so they go last. Two orders that only differ inside the leading block of
    spreads and bursts (before the first pierce or bounce) are the same build at the muzzle, so only one is kept."""
    out, seen = [], set()
    for c in multisets(D, frame, mods):
        ordered = [m for m in c if m in ORDERED]
        rest = tuple(m for m in c if m not in ORDERED)
        for p in set(permutations(ordered)):
            i = 0
            while i < len(p) and p[i] in ("spread", "burst"):
                i += 1
            key = tuple(sorted(p[:i])) + p[i:] + rest
            if key not in seen:
                seen.add(key)
                out.append(key)
    return out
