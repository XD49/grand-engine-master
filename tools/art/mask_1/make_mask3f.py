# MASK-3f (director on MASK-3e: "Yes grainy crust."): the spiky frost fingers go (they read as flames or grass). The glass gets a GRAINY
# CRUST instead: granular, speckled rime, dense and almost opaque at the bottom edge and the outer low corner, thinning through scattered
# grains into clear dark glass; thin or none under the brow; left and right lens differ; a few grains gathered along the one scratch.
# No spikes, no ferns. Breath fog on his right lens made clearly visible (a soft dull patch, lighter than the glass).
# Goggles texture only: everything else is make_mask3e.py as it was (run through exec with the frost block swapped).
# Run: blender -b us7/UnderSuit_v07_uv.blend -P make_mask3f.py -- <work dir>
import os
_here = os.path.dirname(os.path.abspath(__file__))
_t = open(os.path.join(_here, "make_mask3e.py"), encoding="utf8").read()
a = _t.index("    reach = np.zeros((TS, TS))\n"); b = _t.index("    col[pid == 6] = [.46, .46, .45]")
NEW = """    cover = np.zeros((TS, TS))
    for L in (0, 1):                                                                             # own seed per lens: not mirrored
        m = lens & (lid == L); a_ = ang[m]
        low = np.clip(-np.sin(a_), 0, 1) ** 1.2                                                  # bottom edge: coldest
        cor = np.clip(np.cos(a_ - (-.55 if L == 0 else -.30)), 0, 1) ** 4                         # outer low (windward) corner
        brow = np.clip(np.sin(a_), 0, 1) ** .6                                                   # under the brow: face warmth keeps it clear
        side = (.05 + (.46 if L == 0 else .34) * low + (.36 if L == 0 else .48) * cor) * (1 - .92 * brow)
        r_ = np.random.default_rng(53 + 11 * L); wob = .5 + sum(r_.uniform(.15, .3) * np.sin(a_ * k + r_.random() * 6.3) for k in (2, 3, 5))   # uneven front by angle only: no islands, no fingers
        wob = wob + .12 * (noise(p, 900, 40 + L)[m] - .5)                                        # slightly ragged edge
        reach_ = np.minimum(side * (.55 + .9 * np.clip(wob, 0, 1.2)), .55)
        cover[m] = np.clip(1 - dd[m] / (reach_ + 1e-4), 0, 1)                                    # 1 at the rim, 0 where the crust ends
    cover = np.clip(cover * 1.15, 0, 1) ** 1.1
    rng = np.random.default_rng(91); wn = rng.random((TS, TS)); gn = .55 * wn + .45 * noise(p, 2200, 7)   # grain field: texel-fine + a little clumping
    thr = 1 - cover ** .6                                                                        # near the rim almost every grain, further in only a few
    grain = lens & (cover > 0) & (gn > thr + .02)
    sline = (np.abs(.8 * xl + .6 * zl - .15) < .026) & (xl > -.60) & (xl < .20) & (lid == 0) & lens # a few grains gather along the one scratch
    grain |= sline & (wn > .72)
    haze = .95 * cover ** 1.5                                                                    # the bottom crust closes up: dense, almost opaque
    dens = np.where(grain, np.clip(.55 + .45 * cover + .25 * (wn - .5), 0, 1), 0)
    dens = np.clip(np.maximum(dens, haze * (.85 + .3 * (wn - .5))), 0, 1) * lens
    fcol = np.array([.66, .70, .76]) * (.9 + .2 * wn)[..., None]; k_ = (.93 * dens)[..., None]
    col = col * (1 - k_) + fcol * k_; rough = np.where(dens > .02, .45 + .4 * dens, rough); metal = metal * (1 - dens)
    fog = lens & (lid == 1); fg = np.exp(-(((xl + .40) / .36) ** 2 + ((zl + .45) / .28) ** 2)) * (.85 + .15 * noise(p, 700, 6))   # breath fog, low toward the nose, one lens
    fk = (.78 * fg * fog)[..., None]; col = col * (1 - fk) + np.array([.46, .49, .52]) * fk; rough = np.where(fog, np.maximum(rough, .25 + .55 * fg), rough); metal = np.where(fog, metal * (1 - fg), metal)
"""
_t = _t[:a] + NEW + _t[b:]
_t = _t.replace("Mask3e_head_cover.blend", "Mask3f_head_cover.blend").replace('print("MASK3e BUILT"', 'print("MASK3f BUILT"')
assert "Mask3f_head_cover.blend" in _t
exec(compile(_t, os.path.join(_here, "make_mask3e.py"), "exec"))
