// Grand Engine — phase 0 balance sim.
// Question: is "ship or push" ever an obvious choice? And is "how much fuel" ever obvious?
//
// Model (legible luck: everything the player sees is the true odds):
//   Fill F fuel units. Starting heat h0 = HEAT_BASE + FILL_PRESSURE * F.
//   Each overdrive cycle: payout multiplier ×MULT, heat += U[incLo, incHi] (scaled by growth^n).
//   Heat > 100 → meltdown: fuel lost, repair cost REPAIR * F.
//   Ship after n cycles pays F * MULT^n. Redline: if the NEXT cycle would have melted
//   (black box rolls it after you ship), payout ×REDLINE.
//   Player sees p = chance the next cycle melts.
// Usage: node sim.js [--runs 200000] [--md path]

const fs = require("fs");
const args = process.argv.slice(2);
const arg = (k, d) => { const i = args.indexOf(k); return i >= 0 ? args[i + 1] : d; };
const RUNS = +arg("--runs", 200000);
const MD = arg("--md", null);

const OVR = JSON.parse(arg("--set", "{}"));
const BASE0 = {
  name: "Base engine",
  HEAT_BASE: 5, FILL_PRESSURE: 0.1, // heat per fuel unit
  MULT: 2, REDLINE: 1.5, REPAIR: 2,
  incLo: 4, incHi: 30, growth: 1.12,
  FILL_RATE: 10, // fuel units per minute
  CYCLE_MIN: 0.15, RUN_OVERHEAD: 3, // minutes per overdrive cycle
};
const BASE = { ...BASE0, ...OVR };
const CONFIGS = [
  BASE,
  { ...BASE, name: "Redline ×3 (plan v1 value)", REDLINE: 3 },
  { ...BASE, name: "Coolant module (inc ×0.8)", incLo: 3.2, incHi: 24 },
  { ...BASE, name: "Overclock stake (×3, inc ×1.3)", MULT: 3, incLo: 5.2, incHi: 39, REPAIR: 4 },
  { ...BASE, name: "Heavy fill pressure (0.3/unit)", FILL_PRESSURE: 0.3 },
];

const H = 1001; // heat grid 0..100 in 0.1 steps
const NMAX = 30;
const idx = h => Math.min(H - 1, Math.max(0, Math.round(h * 10)));

function incRange(c, n) { const g = Math.pow(c.growth, n); return [c.incLo * g, c.incHi * g]; }
function pMelt(c, h, n) { const [a, b] = incRange(c, n); if (h + b <= 100) return 0; if (h + a > 100) return 1; return (h + b - 100) / (b - a); }

// DP over (cycle n, heat h). Values in units of F (payout per fuel unit, gross; repair negative).
function solve(c) {
  const V = Array.from({ length: NMAX + 2 }, () => new Float64Array(H));
  const act = Array.from({ length: NMAX + 2 }, () => new Uint8Array(H)); // 1 = push
  const gap = Array.from({ length: NMAX + 2 }, () => new Float64Array(H)); // (push-ship)/max
  for (let i = 0; i < H; i++) { const p = pMelt(c, i / 10, NMAX); V[NMAX + 1][i] = Math.pow(c.MULT, NMAX) * (1 + (c.REDLINE - 1) * p); }
  for (let n = NMAX; n >= 0; n--) {
    const [a, b] = incRange(c, n);
    const steps = 60;
    for (let i = 0; i < H; i++) {
      const h = i / 10, p = pMelt(c, h, n);
      const ship = Math.pow(c.MULT, n) * (1 + (c.REDLINE - 1) * p);
      let push = 0;
      for (let s = 0; s < steps; s++) {
        const hn = h + a + (b - a) * (s + 0.5) / steps;
        push += hn > 100 ? -c.REPAIR : V[Math.min(n + 1, NMAX + 1)][idx(hn)];
      }
      push /= steps;
      act[n][i] = push > ship ? 1 : 0;
      V[n][i] = Math.max(ship, push);
      gap[n][i] = (push - ship) / Math.max(Math.abs(ship), Math.abs(push), 1e-9);
    }
  }
  return { V, act, gap };
}

function rng(seed) { let s = seed >>> 0; return () => { s = (s + 0x6D2B79F5) >>> 0; let t = s; t = Math.imul(t ^ (t >>> 15), t | 1); t ^= t + Math.imul(t ^ (t >>> 7), t | 61); return ((t ^ (t >>> 14)) >>> 0) / 4294967296; }; }

// Play one run with a policy. policy(n, h, p) → true to push.
function play(c, F, policy, r) {
  let h = c.HEAT_BASE + c.FILL_PRESSURE * F, n = 0;
  const decisions = [];
  while (true) {
    if (h > 100) return { pay: -c.REPAIR * F, n, melt: true, decisions };
    const p = pMelt(c, h, n);
    const push = n < NMAX && policy(n, h, p);
    decisions.push({ n, h });
    if (!push) {
      const [a, b] = incRange(c, n);
      const redline = h + a + (b - a) * r() > 100;
      return { pay: F * Math.pow(c.MULT, n) * (redline ? c.REDLINE : 1), n, melt: false, redline, decisions };
    }
    const [a, b] = incRange(c, n);
    h += a + (b - a) * r();
    n++;
  }
}

function evaluate(c, sol, F, policy, runs, seed) {
  const r = rng(seed);
  let pay = 0, melts = 0, redlines = 0, close = 0, dec = 0;
  const stopHist = new Array(NMAX + 1).fill(0);
  for (let k = 0; k < runs; k++) {
    const o = play(c, F, policy, r);
    pay += o.pay; if (o.melt) melts++; if (o.redline) redlines++;
    if (!o.melt) stopHist[o.n]++;
    if (!o.melt && o.decisions.length) { const d = o.decisions[o.decisions.length - 1]; dec++; if (Math.abs(sol.gap[d.n][idx(d.h)]) < 0.15) close++; }
  }
  const minutes = F / c.FILL_RATE + 0; // fill time dominates; cycles added below
  return { ev: pay / runs, melt: melts / runs, redline: redlines / runs, closeShare: close / dec, stopHist, minutes };
}

const out = [];
const log = s => { console.log(s); out.push(s); };
log(`# Grand Engine balance sim v0\n`);
log(`Runs per row: ${RUNS.toLocaleString()}. Generated ${new Date().toISOString().slice(0, 10)}.\n`);
log(`"Close call" = share of shipped runs where, at the moment of shipping, pushing once more was within 15% EV of shipping. Higher is better: the choice is not obvious.\n`);

const summary = [];
for (const c of CONFIGS) {
  const sol = solve(c);
  const optimal = (n, h) => sol.act[n][idx(h)] === 1;
  log(`## ${c.name}\n`);
  // Fill sweep with the optimal stop policy; EV per minute includes fill time and cycle time.
  log(`| Fuel | Start heat | EV/fuel | Meltdown | Redline | Close calls | Payout/min |`);
  log(`|---|---|---|---|---|---|---|`);
  let best = null;
  const rows = [];
  for (const F of [20, 40, 60, 80, 120, 160, 200, 260, 320]) {
    const h0 = c.HEAT_BASE + c.FILL_PRESSURE * F;
    if (h0 >= 100) continue;
    const e = evaluate(c, sol, F, optimal, Math.max(20000, RUNS / 10), 1000 + F);
    const avgN = e.stopHist.reduce((s, v, i) => s + v * i, 0) / Math.max(1, e.stopHist.reduce((s, v) => s + v, 0));
    const perMin = e.ev / (F / c.FILL_RATE + avgN * c.CYCLE_MIN + c.RUN_OVERHEAD);
    rows.push({ F, perMin });
    if (!best || perMin > best.perMin) best = { F, perMin, e };
    log(`| ${F} | ${h0.toFixed(0)} | ${(e.ev / F).toFixed(2)} | ${(e.melt * 100).toFixed(1)}% | ${(e.redline * 100).toFixed(1)}% | ${(e.closeShare * 100).toFixed(0)}% | ${perMin.toFixed(1)} |`);
  }
  const nearBest = rows.filter(r => r.perMin >= best.perMin * 0.9).map(r => r.F);
  log(`\nBest fill ≈ ${best.F} fuel. Fills within 10% of best: ${nearBest.join(", ")}.\n`);

  // Stop-cycle spread at best fill, and simple heuristic players.
  const F = best.F;
  const e = evaluate(c, sol, F, optimal, RUNS, 7);
  const shipped = e.stopHist.reduce((s, v) => s + v, 0);
  const spread = e.stopHist.map((v, i) => [i, v / shipped]).filter(([, s]) => s >= 0.02).map(([i, s]) => `${i}:${(s * 100).toFixed(0)}%`).join("  ");
  log(`Optimal play at fill ${F}: meltdown ${(e.melt * 100).toFixed(1)}%, Redline ${(e.redline * 100).toFixed(1)}%, close calls ${(e.closeShare * 100).toFixed(0)}%.`);
  log(`Ship cycle spread (cycle:share): ${spread}\n`);
  log(`| Player | EV vs optimal | Meltdown |`);
  log(`|---|---|---|`);
  const heur = [
    ["Optimal", optimal],
    ["Ship at 2 cycles", n => n < 2], ["Ship at 3 cycles", n => n < 3], ["Ship at 4 cycles", n => n < 4], ["Ship at 5 cycles", n => n < 5],
    ["Push while meltdown odds < 25%", (n, h, p) => p < 0.25],
    ["Push while meltdown odds < 50%", (n, h, p) => p < 0.5],
    ["Ship when heat > 70", (n, h) => h <= 70],
  ];
  for (const [nm, pol] of heur) {
    const r = evaluate(c, sol, F, pol, RUNS, 7);
    log(`| ${nm} | ${(r.ev / e.ev * 100).toFixed(0)}% | ${(r.melt * 100).toFixed(1)}% |`);
  }
  log("");
  summary.push({ name: c.name, F, melt: e.melt, close: e.closeShare, spread });
}

log(`## Verdict\n`);
for (const s of summary) log(`- **${s.name}**: best fill ${s.F}, meltdown ${(s.melt * 100).toFixed(0)}%, close calls ${(s.close * 100).toFixed(0)}%, ships at ${s.spread}`);
if (MD) fs.writeFileSync(MD, out.join("\n") + "\n");
