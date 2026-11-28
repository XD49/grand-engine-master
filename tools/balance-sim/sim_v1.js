// Grand Engine — balance sim v1.
// Adds everything decided after v0:
//   * Hidden ceiling: meltdown point T is random per run (Normal(mean, sd)); the player never sees it.
//     Heat itself is "felt" through honest tells; the optimal player reads it exactly, heuristic
//     players read it with perception noise.
//   * Ore keeps arriving during the burn: HOLD = don't advance the multiplier, let belts add fuel
//     (+g of current fuel, g ~ U[gLo,gHi]) which also adds heat.
//   * VENT: lose VENT_FUEL of the fuel, drop heat by VENT_HEAT (max MAX_VENTS per run).
//   * Meltdown: all multipliers wiped, base ore value paid as salvage, minus repair (REPAIR x fuel).
//   * Redline nerve band: x REDLINE if you ship while the (belief) chance the next push melts is in [BAND_LO, BAND_HI].
// Values are per unit of fuel in the engine, so the DP is fuel-scale free.
// Usage: node sim_v1.js [--runs 100000] [--set '{"T_MEAN":110}'] [--md out.md]

const fs = require("fs");
const args = process.argv.slice(2);
const arg = (k, d) => { const i = args.indexOf(k); return i >= 0 ? args[i + 1] : d; };
const RUNS = +arg("--runs", 100000);
const MD = arg("--md", null);
const OVR = JSON.parse(arg("--set", "{}"));

const BASE = {
  name: "Base engine",
  H0: 10,                       // starting heat after a normal fill
  MULT: 2, incLo: 4, incHi: 30, growth: 1.12,
  gLo: 0.05, gHi: 0.30, holdHeatBase: 1, holdHeatPerG: 20,
  VENT_FUEL: 0.4, VENT_HEAT: 18, MAX_VENTS: 2,
  T_MEAN: 100, T_SD: 10,
  REPAIR: 0.5,
  REDLINE: 1.3, BAND_LO: 0.45, BAND_HI: 0.5,
  NOISE: 4,                     // heuristic players' heat-reading error (sd)
  ...OVR,
};
const CONFIGS = [
  BASE,
  { ...BASE, name: "Upgraded engine (ceiling 120)", T_MEAN: 120 },
  { ...BASE, name: "Coolant module (push heat x0.8)", incLo: BASE.incLo * 0.8, incHi: BASE.incHi * 0.8 },
  { ...BASE, name: "Overclock stake (x3, repair x3)", MULT: 3, REPAIR: BASE.REPAIR * 3 },
  { ...BASE, name: "Visible ceiling (v0-style control)", T_SD: 0.01 },
];

const NMAX = 14, HMAX = 200, SAMP_PUSH = 32, SAMP_HOLD = 12;
const key = (n, v, hm, h) => { const H = Math.min(HMAX, Math.max(0, Math.round(h))); const M = Math.min(HMAX, Math.max(H, Math.round(hm))); return [n, v, M, H]; };
const ACT = ["ship", "push", "hold", "vent"];

function erf(x) { const t = 1 / (1 + 0.3275911 * Math.abs(x)); const y = 1 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * Math.exp(-x * x); return x >= 0 ? y : -y; }

function build(c) {
  const surv = new Float64Array(HMAX + 2); // P(T > h)
  for (let h = 0; h <= HMAX + 1; h++) surv[h] = Math.max(1e-12, 0.5 * (1 - erf((h - c.T_MEAN) / (c.T_SD * Math.SQRT2))));
  const pSurvive = (hTo, hmax) => hTo <= hmax ? 1 : surv[Math.min(HMAX + 1, hTo)] / surv[hmax];
  const inc = n => { const g = Math.pow(c.growth, n); return [c.incLo * g, c.incHi * g]; };
  const pushMelt = (n, h, hmax) => { const [a, b] = inc(n); let m = 0; for (let s = 0; s < SAMP_PUSH; s++) { const hn = Math.round(h + a + (b - a) * (s + 0.5) / SAMP_PUSH); m += 1 - pSurvive(Math.min(hn, HMAX + 1), hmax); } return m / SAMP_PUSH; };
  return { surv, pSurvive, inc, pushMelt };
}

// DP. State (n, v, hmax, h) with h <= hmax. Value = expected payout per unit of current fuel.
function solve(c) {
  const m = build(c);
    // v axis packs (vents used, ore wave taken this cycle): vw = v*2 + w
  const VW = (c.MAX_VENTS + 1) * 2;
  const size = (NMAX + 1) * VW * (HMAX + 1) * (HMAX + 1);
  const val = new Float32Array(size), act = new Uint8Array(size), gap = new Float32Array(size);
  const id = (n, vw, hm, h) => (((n * VW + vw) * (HMAX + 1) + hm) * (HMAX + 1)) + h;
  const look = (n, vw, hm, h) => val[id(n, vw, Math.min(hm, HMAX), Math.min(h, HMAX))];
  for (let n = NMAX; n >= 0; n--) {
    const [a, b] = m.inc(n);
    for (let vw = VW - 1; vw >= 0; vw--) {
      const v = vw >> 1, w = vw & 1;
      for (let hm = HMAX; hm >= 0; hm--) {
        for (let h = hm; h >= 0; h--) {
          const mult = Math.pow(c.MULT, n);
          const pm = m.pushMelt(n, h, hm);
          const ship = mult * ((pm >= c.BAND_LO && pm <= c.BAND_HI) ? c.REDLINE : 1);
          const melt = 1 - c.REPAIR; // salvage base value minus repair
          let push = -Infinity;
          if (n < NMAX) {
            push = 0;
            for (let s = 0; s < SAMP_PUSH; s++) {
              const hn = Math.round(h + a + (b - a) * (s + 0.5) / SAMP_PUSH);
              const ps = hn > HMAX ? 0 : m.pSurvive(hn, hm);
              push += ps * (ps > 0 ? look(n + 1, v * 2, Math.max(hm, hn), hn) : 0) + (1 - ps) * melt;
            }
            push /= SAMP_PUSH;
          }
          let hold = -Infinity;
          if (!w) {
            hold = 0;
            for (let s = 0; s < SAMP_HOLD; s++) {
              const g = c.gLo + (c.gHi - c.gLo) * (s + 0.5) / SAMP_HOLD;
              const hn = Math.round(h + c.holdHeatBase + c.holdHeatPerG * g);
              const ps = hn > HMAX ? 0 : m.pSurvive(hn, hm);
              hold += (1 + g) * (ps * (ps > 0 ? look(n, v * 2 + 1, Math.max(hm, hn), hn) : 0) + (1 - ps) * melt);
            }
            hold /= SAMP_HOLD;
          }
          let vent = -Infinity;
          if (v < c.MAX_VENTS) vent = (1 - c.VENT_FUEL) * look(n, (v + 1) * 2 + w, hm, Math.max(0, h - c.VENT_HEAT));
          const opts = [ship, push, hold, vent];
          let best = 0; for (let k = 1; k < 4; k++) if (opts[k] > opts[best]) best = k;
          const sorted = opts.filter(Number.isFinite).sort((x, y) => y - x);
          const i = id(n, vw, hm, h);
          val[i] = opts[best]; act[i] = best; gap[i] = (sorted[0] - (sorted[1] ?? -Infinity)) / Math.max(1e-9, Math.abs(sorted[0]));
        }
      }
    }
  }
  return { m, act, gap, val, id };
}

function rng(seed) { let s = seed >>> 0; return () => { s = (s + 0x6D2B79F5) >>> 0; let t = s; t = Math.imul(t ^ (t >>> 15), t | 1); t ^= t + Math.imul(t ^ (t >>> 7), t | 61); return ((t ^ (t >>> 14)) >>> 0) / 4294967296; }; }
function gauss(r) { return Math.sqrt(-2 * Math.log(r() + 1e-12)) * Math.cos(2 * Math.PI * r()); }

// One run. policy(state) -> action index. state has true heat h and perceived heat obs.
function play(c, sol, policy, r) {
  const T = c.T_MEAN + c.T_SD * gauss(r);
  let h = c.H0, hm = c.H0, n = 0, v = 0, w = 0, F = 1, steps = 0, holds = 0, vents = 0;
  let lastGap = 1;
  while (true) {
    const obs = h + c.NOISE * gauss(r);
    const st = { n, v, w, h, hm, obs, holds };
    let a = policy(st);
    if (a === 1 && n >= NMAX) a = 0;
    if (a === 3 && v >= c.MAX_VENTS) a = 0;
    if (a === 2 && w) a = 0;
    if (++steps > 200) a = 0;
    lastGap = sol.gap[sol.id(...key(n, v * 2 + w, hm, h))];
    if (a === 0) {
      const pm = sol.m.pushMelt(n, key(n, 0, hm, h)[3], key(n, 0, hm, h)[2]);
      const red = pm >= c.BAND_LO && pm <= c.BAND_HI;
      return { pay: F * Math.pow(c.MULT, n) * (red ? c.REDLINE : 1), melt: false, n, red, lastGap, holds, vents };
    }
    if (a === 1) { const [lo, hi] = sol.m.inc(n); h += lo + (hi - lo) * r(); n++; w = 0; }
    else if (a === 2) { const g = c.gLo + (c.gHi - c.gLo) * r(); F *= 1 + g; h += c.holdHeatBase + c.holdHeatPerG * g; holds++; w = 1; }
    else { F *= 1 - c.VENT_FUEL; h = Math.max(0, h - c.VENT_HEAT); v++; vents++; }
    hm = Math.max(hm, h);
    if (h > T) return { pay: F * (1 - c.REPAIR), melt: true, n, holds, vents };
  }
}

function evaluate(c, sol, policy, runs, seed) {
  const r = rng(seed);
  let pay = 0, melt = 0, red = 0, close = 0, shipped = 0, holds = 0, vents = 0;
  const hist = new Array(NMAX + 1).fill(0);
  for (let k = 0; k < runs; k++) {
    const o = play(c, sol, policy, r);
    pay += o.pay; holds += o.holds; vents += o.vents;
    if (o.melt) melt++; else { shipped++; hist[o.n]++; if (o.red) red++; if (o.lastGap < 0.15) close++; }
  }
  return { ev: pay / runs, melt: melt / runs, red: red / runs, close: close / Math.max(1, shipped), holds: holds / runs, vents: vents / runs, hist, shipped };
}

const out = []; const log = s => { console.log(s); out.push(s); };
log(`# Grand Engine balance sim v1\n`);
log(`Runs per row: ${RUNS.toLocaleString()}. Generated ${new Date().toISOString().slice(0, 10)}. Targets: best simple rule <= 90% of optimal, close calls >= 25%, Redline 5-15% of runs.\n`);
const verdict = [];
for (const c of CONFIGS) {
  const t0 = Date.now();
  const sol = solve(c);
  const optimal = s => sol.act[sol.id(...key(s.n, s.v * 2 + s.w, s.hm, s.h))];
  const e = evaluate(c, sol, optimal, RUNS, 11);
  // Best simple rules, played by feel (noisy heat).
  let bestRule = { ev: -1 };
  for (let X = 30; X <= 130; X += 4) {
    const r1 = evaluate(c, sol, s => s.obs < X ? 1 : 0, RUNS / 4, 12);
    if (r1.ev > bestRule.ev) bestRule = { ...r1, name: `push until heat feels like ${X}, then ship` };
    for (let Y = X + 4; Y <= X + 30; Y += 4) {
      const r2 = evaluate(c, sol, s => s.obs < X ? 1 : (s.obs < Y ? (s.w ? 1 : 2) : 0), RUNS / 4, 12);
      if (r2.ev > bestRule.ev) bestRule = { ...r2, name: `push until ${X}, then take each ore wave and push until ${Y}, ship` };
      const r3 = evaluate(c, sol, s => s.obs < X ? 1 : (s.obs < Y ? (s.w ? 1 : 2) : (s.v < c.MAX_VENTS ? 3 : 0)), RUNS / 4, 12);
      if (r3.ev > bestRule.ev) bestRule = { ...r3, name: `push until ${X}, take waves and push until ${Y}, vent at ${Y} while vents last, then ship` };
    }
  }
  // Optimal play but with noisy heat reading (a skilled human)
  const skilled = evaluate(c, sol, s => sol.act[sol.id(...key(s.n, s.v * 2 + s.w, Math.max(s.obs, s.hm + (s.obs - s.h)), s.obs))], RUNS, 13);
  const spread = e.hist.map((x, i) => [i, x / e.shipped]).filter(([, s]) => s >= 0.03).map(([i, s]) => `${i}:${(s * 100).toFixed(0)}%`).join(" ");
  const ruleShare = bestRule.ev / e.ev;
  const pass = { rule: ruleShare <= 0.9, close: e.close >= 0.25, red: e.red >= 0.05 && e.red <= 0.15 };
  log(`## ${c.name}\n`);
  log(`| Player | EV vs optimal | Meltdown | Redline | Holds/run | Vents/run |`);
  log(`|---|---|---|---|---|---|`);
  log(`| Optimal (reads heat exactly) | 100% | ${(e.melt * 100).toFixed(1)}% | ${(e.red * 100).toFixed(1)}% | ${e.holds.toFixed(1)} | ${e.vents.toFixed(2)} |`);
  log(`| Skilled human (optimal plan, noisy reading) | ${(skilled.ev / e.ev * 100).toFixed(0)}% | ${(skilled.melt * 100).toFixed(1)}% | ${(skilled.red * 100).toFixed(1)}% | ${skilled.holds.toFixed(1)} | ${skilled.vents.toFixed(2)} |`);
  log(`| Best simple rule: ${bestRule.name} | ${(ruleShare * 100).toFixed(0)}% | ${(bestRule.melt * 100).toFixed(1)}% | ${(bestRule.red * 100).toFixed(1)}% | ${bestRule.holds.toFixed(1)} | 0 |`);
  log(`\nClose calls at ship: ${(e.close * 100).toFixed(0)}%. Ship cycle spread: ${spread}. Solve ${(Date.now() - t0) / 1000}s.`);
  log(`Targets: simple rule <= 90% ${pass.rule ? "PASS" : "FAIL"}, close calls >= 25% ${pass.close ? "PASS" : "FAIL"}, Redline 5-15% ${pass.red ? "PASS" : "FAIL"}\n`);
  verdict.push(`- **${c.name}**: rule ${(ruleShare * 100).toFixed(0)}%, close ${(e.close * 100).toFixed(0)}%, Redline ${(e.red * 100).toFixed(0)}%, meltdown ${(e.melt * 100).toFixed(0)}%, skilled human ${(skilled.ev / e.ev * 100).toFixed(0)}%`);
}
log(`## Verdict\n`); verdict.forEach(v => log(v));
if (MD) fs.writeFileSync(MD, out.join("\n") + "\n");
