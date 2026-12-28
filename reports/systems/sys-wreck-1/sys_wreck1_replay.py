# SYS-WRECK-1: the Level Designer's two routes, walked again step for step, with my items in his hands.
# Same walks and same hand times. Only warmth and refill change. He leaves each fire when the bar is full.
# Finds lie on the bodies he already searches: first body = coat, hold crewman = tin, nose pilot = tin.
import sys
from sys_wreck1_sim import world, run, K, TIN_C, TIN_S
HX = 1.5                                         # LoopNight.asset healthDrainX: health a second = 1.5 x the warmth loss
G = world(); base, gm, hm = G["loss"], G["gm"], G["hm"]

def replay(route, coatC, tin_on, fight_at=None):
    s, w, coat, hp, tins, hot = 0.0, 100.0, 0.0, 0.0, 0, False; out = []
    for n, (names, end, dur) in enumerate(route):
        t = float(dur); t0 = -99.0
        if hot and tins and dur >= 20: t0, tins, hot = s, tins - 1, False
        ate = t0 == s; f = fight_at == n
        if f: t += 20                            # the patrol: 20 s more in the open (the Level Designer's guess)
        S, W, H = s, w, 0.0; x = 0.0; shiver = 0.0; got = False
        while x < t:
            if not coat and coatC and any("coat" in a for a in names) and x > t * 0.6: coat = coatC
            l = max(0.0, base(s + x) - K * coat - (K * TIN_C if t0 <= s + x < t0 + TIN_S else 0))
            if w <= 0: H += HX * l * 0.1
            else: w = max(0.0, w - l * 0.1)
            shiver += 0.1 * (w < 45); x += 0.1
        if tin_on: tins += sum(a == "hold: crewman, coat" for a in names[:1]) + sum("pilot" in a for a in names)
        l = max(0.01, base(s + t) - K * coat); spare = (w - 45) / l
        r = G["REFILL"] + K * coat; ref = (100 - w) / r
        out.append(dict(t=hm(gm(s)), names=names, open=round(t), start=round(W), back=round(w), shiver=round(shiver), hp=round(H, 1), to45=round(spare), to0=round(w / l), refill=round(ref), tin=ate, fight=f))
        hot = tins > 0 and ref >= 20; hp += H; w = 100.0; s += t + ref
    return out, hp, s

if __name__ == "__main__":
    for who, lim, fi in (("careful", 45.0, 3), ("greedy", -10.0, 2)):
        r = run(lim, 0, 0); route = [(l[1], l[2], l[3]) for l in r["log"] if l[1]]
        for nm, c, t, f in (("BARE", 0, 0, None), ("COAT +3", 3, 0, None), ("COAT +3 + TINS", 3, 1, None), ("COAT +6 + TINS", 6, 1, None), ("BARE + PATROL", 0, 0, fi), ("COAT +3 + TINS + PATROL", 3, 1, fi)):
            o, hp, s = replay(route, c, t, f)
            print(f"\n== {who} {nm}: wood {r['wood']} finds {r['finds']} health lost {hp:.1f} open {sum(q['open'] for q in o)} s, shiver {sum(q['shiver'] for q in o)} s, all done at {hm(gm(s)) if s<240 else s}")
            for q in o: print("  ", q["t"], ", ".join(q["names"])[:60], "| open", q["open"], "| back", q["back"], "| shiver", q["shiver"], "| hp", q["hp"], "| more s to 45/0:", q["to45"], q["to0"], "| refill", q["refill"], "TIN" if q["tin"] else "", "FIGHT" if q["fight"] else "")
