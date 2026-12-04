// Sound: render the Mechanic Lab heat sound offline, with the game's Draft 1 engine settings.
// Usage: node tools/sound/render_heat.js <studio.html> <out dir>
// The synth code is cut from studio.html by its line markers and run as is (no edits), so the clips match the Lab.
// Draft 1 values come from GrandEngine/Assets/_Game/Scripts/EngineVoice.cs (DraftOne). Random numbers are seeded.
"use strict";
const fs = require("fs"), path = require("path");
const [, , htmlPath, outDir] = process.argv;
const L = fs.readFileSync(htmlPath, "utf8").split("\n");
const find = (re, from = 0) => { for (let i = from; i < L.length; i++) if (re.test(L[i])) return i; throw new Error("marker not found: " + re); };
const cut = (a, b) => L.slice(a, b).join("\n");
const g0 = find(/^const GAME=\{/), g1 = find(/^\};/, g0) + 1;
const p0 = find(/^const evenF=/), p1 = find(/^const NPTS=/);
const e0 = find(/^const EN=\{/), e1 = find(/^function rpmNow\(/) + 1;
const s0 = find(/^let AC=null/), s1 = find(/^function tone\(/);
const code = [
  "const clone=o=>JSON.parse(JSON.stringify(o)); const page='sound'; const SP=()=>true; const mixSync=()=>{};",
  cut(g0, g1), "const live={sound:clone(GAME.sound)};", cut(p0, p1), cut(e0, e1), cut(s0, s1),
  "SY.buf=[new Float32Array(16384),new Float32Array(16384)];",
  "return {GAME,live,EN,SND,SY,SY2,HV,HF,synthBlock,preset};"
].join("\n");

// seeded Math.random so every render is the same
let seed = 12345; Math.random = () => { seed = (seed * 1664525 + 1013904223) >>> 0; return seed / 4294967296; };
const M = new Function(code)();
Object.assign(M.live.sound, { preset: "i6", size: 30, fast: 0.7, pipe: 2.2, muffle: 750, rough: 0.1, misfire: 0, blast: 0.6, boomLvl: 0.1,
  carLayer: 1, revFade: 0.9, carBy: 0.45, chamber: 0.25, open: 0.15, shell: 0.5, verb: 0.3, space: 0.75, autoLvl: 1,
  engLvl: 0.85, eqBass: -2, eqTreble: -6, duck: 0.2, cueLvl: 1.6, weight: 0.8, gearDrop: 0.62, gears: 8 });

const SR = 44100, BLK = 1024;
// output stage like the Lab: engine level -> low shelf 140 Hz / high shelf 3200 Hz -> limiter at -4 dB
function shelf(type, f0, dB) { const A = Math.pow(10, dB / 40), w = 2 * Math.PI * f0 / SR, c = Math.cos(w), s = Math.sin(w), al = s / 2 * Math.SQRT2, sa = 2 * Math.sqrt(A) * al;
  let b0, b1, b2, a0, a1, a2;
  if (type === "low") { b0 = A * ((A + 1) - (A - 1) * c + sa); b1 = 2 * A * ((A - 1) - (A + 1) * c); b2 = A * ((A + 1) - (A - 1) * c - sa); a0 = (A + 1) + (A - 1) * c + sa; a1 = -2 * ((A - 1) + (A + 1) * c); a2 = (A + 1) + (A - 1) * c - sa; }
  else { b0 = A * ((A + 1) + (A - 1) * c + sa); b1 = -2 * A * ((A - 1) + (A + 1) * c); b2 = A * ((A + 1) + (A - 1) * c - sa); a0 = (A + 1) - (A - 1) * c + sa; a1 = 2 * ((A - 1) - (A + 1) * c); a2 = (A + 1) - (A - 1) * c - sa; }
  const k = { b0: b0 / a0, b1: b1 / a0, b2: b2 / a0, a1: a1 / a0, a2: a2 / a0, x1: 0, x2: 0, y1: 0, y2: 0 };
  return x => { const y = k.b0 * x + k.b1 * k.x1 + k.b2 * k.x2 - k.a1 * k.y1 - k.a2 * k.y2; k.x2 = k.x1; k.x1 = x; k.y2 = k.y1; k.y1 = y; return y; }; }

// a scenario is a function of time t (s) that sets EN; returns the rendered samples
function render(seconds, drive) {
  const EN = M.EN, s = M.live.sound, lo = shelf("low", 140, s.eqBass), hi = shelf("high", 3200, s.eqTreble), th = Math.pow(10, -4 / 20);
  let g = 1; const out = new Float32Array(Math.ceil(seconds * SR / BLK) * BLK), blk = new Float32Array(BLK);
  for (let b = 0; b * BLK < out.length; b++) {
    drive(b * BLK / SR, EN, M.HV);
    M.synthBlock(blk, SR);
    for (let i = 0; i < BLK; i++) {
      let y = hi(lo(blk[i] * s.engLvl));
      const a = Math.abs(y); const want = a > th ? th / a : 1; g = want < g ? want : g + (1 - g) * 0.0005; // fast attack, slow release
      out[b * BLK + i] = y * g;
    }
  }
  return out;
}
function writeWav(file, x) {
  const n = x.length, buf = Buffer.alloc(44 + n * 2);
  buf.write("RIFF", 0); buf.writeUInt32LE(36 + n * 2, 4); buf.write("WAVE", 8); buf.write("fmt ", 12); buf.writeUInt32LE(16, 16);
  buf.writeUInt16LE(1, 20); buf.writeUInt16LE(1, 22); buf.writeUInt32LE(SR, 24); buf.writeUInt32LE(SR * 2, 28); buf.writeUInt16LE(2, 32); buf.writeUInt16LE(16, 34);
  buf.write("data", 36); buf.writeUInt32LE(n * 2, 40);
  for (let i = 0; i < n; i++) buf.writeInt16LE(Math.max(-32767, Math.min(32767, Math.round(x[i] * 32767))), 44 + i * 2);
  fs.writeFileSync(file, buf);
  let ss = 0, pk = 0; for (const v of x) { ss += v * v; pk = Math.max(pk, Math.abs(v)); }
  console.log(path.basename(file), `${(n / SR).toFixed(1)} s  RMS ${(10 * Math.log10(ss / n)).toFixed(1)} dBFS  peak ${(20 * Math.log10(pk)).toFixed(1)} dBFS`);
}
function reset() { // fresh engine state for each clip
  const EN = M.EN; Object.assign(EN, { state: "run", x: 0, thr: 0, gas: false, lim: 0, crank: 0, holding: false, heat: 0, _shipped: 0 }); M.HV.vent = 0; M.HV.hs = 0;
}
// a few rev pulls on top of idle, so the clip sounds like an engine being worked: pull 1.2 s, let off
const pull = (t, period, start) => { const u = (t - start) % period; return t < start ? 0 : u < 1.2 ? u / 1.2 * 0.8 : Math.max(0, 0.8 - (u - 1.2) * 1.5); };
function steady(h, withPulls) { return (t, EN, HV) => { EN.heat = h; if (t === 0) HV.hs = h; const x = withPulls ? pull(t, 3.5, 1.0) : 0; EN.x = x; EN.thr = x > 0.02 ? 1 : 0; }; }

fs.mkdirSync(outDir, { recursive: true });
const ONLY_R3 = process.argv.includes("--round3"); // render only the round 3 near-red versions
const ONLY_R4 = process.argv.includes("--round4"); // render only the round 4 heat-tone versions
const ONLY_R6 = process.argv.includes("--round6"); // render only the round 6 (C into B blend) versions
const ONLY_R5 = process.argv.includes("--round5"); // render only the round 5 (half range) heat-tone versions
if (!ONLY_R3 && !ONLY_R4 && !ONLY_R5 && !ONLY_R6) {
const clips = [
  ["heat_0_cold", 6, 0, "cold (Draft 1 today)"], ["heat_1_warm", 6, 0.5, "warm"], ["heat_2_hot", 6, 0.7, "hot, near the red"],
  ["heat_3_red", 6, 0.85, "in the red: warning knock"], ["heat_4_limit", 6, 1.05, "past the limit: double knock, missed pulses"]
];
for (const [id, sec, h] of clips) { reset(); seed = 777; M.HV.seed = 0x2545F491; writeWav(path.join(outDir, id + ".wav"), render(sec, steady(h, true))); }

// ship and cool: in the red, ship (steam blow-off, heat drops to 40%), keep idling 3 s, then the engine stops and cools
reset(); seed = 778;
writeWav(path.join(outDir, "heat_5_ship_and_cool.wav"), render(11, (t, EN, HV) => {
  if (t === 0) { EN.heat = 0.9; HV.hs = 0.9; }
  if (t < 2) { EN.x = pull(t, 9, 0.3); EN.thr = EN.x > 0.02 ? 1 : 0; }
  else if (!EN._shipped) { EN._shipped = 1; HV.vent = Math.min(1, EN.heat * 1.3); EN.heat *= 0.4; EN.x = 0; EN.thr = 0; }
  else if (t >= 5 && EN.state === "run") { EN.state = "off"; EN.x = 0; }
}));

// the whole strip: 30 s from cold to past the limit while revving, then a ship
reset(); seed = 779;
writeWav(path.join(outDir, "heat_strip_30s.wav"), render(30, (t, EN, HV) => {
  if (t < 24) { EN.heat = Math.min(1.08, t / 22 * 1.08); EN.x = pull(t, 3.2, 0.8); EN.thr = EN.x > 0.02 ? 1 : 0; }
  else if (!EN._shipped) { EN._shipped = 1; HV.vent = Math.min(1, EN.heat * 1.3); EN.heat *= 0.4; EN.x = 0; EN.thr = 0; }
}));
// near-red push (director 12-03: "more intense and rising in the shift" near the red), before and after.
// "old" = heatPush 0 (the Lab before the push), "new" = heatPush 1. Below heat 0.8 the two are the same, sample for sample.
for (const [tag, pv] of [["old", 0], ["new", 1]]) {
  M.live.sound.heatPush = pv;
  reset(); seed = 781; M.HV.seed = 0x2545F491;
  writeWav(path.join(outDir, `heat_6_near_red_${tag}.wav`), render(7, steady(0.95, true)));
  reset(); seed = 782; M.HV.seed = 0x2545F491; // the climb into the red: heat 0.75 -> 1.02 over 12 s, revving to the shift point
  writeWav(path.join(outDir, `heat_7_climb_${tag}.wav`), render(14, (t, EN, HV) => {
    EN.heat = Math.min(1.02, 0.75 + t / 12 * 0.27); if (t === 0) HV.hs = 0.75; EN.x = pull(t, 2.6, 0.4); EN.thr = EN.x > 0.02 ? 1 : 0; }));
  reset(); seed = 779; M.HV.seed = 0x2545F491;
  writeWav(path.join(outDir, `heat_8_strip_${tag}.wav`), render(30, (t, EN, HV) => {
    if (t < 24) { EN.heat = Math.min(1.08, t / 22 * 1.08); EN.x = pull(t, 3.2, 0.8); EN.thr = EN.x > 0.02 ? 1 : 0; }
    else if (!EN._shipped) { EN._shipped = 1; HV.vent = Math.min(1, EN.heat * 1.3); EN.heat *= 0.4; EN.x = 0; EN.thr = 0; }
  }));
}
M.live.sound.heatPush = 1;
} // end of the rounds 1-2 clips

// round 3 (director, listening round 2: "The end near the red can be more intense and higher pitch"). PROPOSED versions:
// r2 = round 2 as heard (push 1); A = steeper climb that starts earlier; B = A + strain whine; C = B + faster pulse.
if (!ONLY_R4 && !ONLY_R5 && !ONLY_R6) {
const R3 = [
  ["r2", {}],
  ["A", { heatPushFrom: 0.7, heatClimb: 1.8 }],
  ["B", { heatPushFrom: 0.7, heatClimb: 1.8, heatWhine: 1 }],
  ["C", { heatPushFrom: 0.7, heatClimb: 1.8, heatWhine: 1, heatPulse: 1 }],
];
const base3 = { heatPush: 1, heatPushFrom: 0.8, heatClimb: 1, heatWhine: 0, heatPulse: 0 };
for (const [tag, kv] of R3) {
  Object.assign(M.live.sound, base3, kv);
  reset(); seed = 791; M.HV.seed = 0x2545F491; // the climb into the red: heat 0.62 -> 1.02 over 13 s, revving to the shift point
  writeWav(path.join(outDir, `heat_r3_climb_${tag}.wav`), render(15, (t, EN, HV) => {
    EN.heat = Math.min(1.02, 0.62 + t / 13 * 0.4); if (t === 0) HV.hs = 0.62; EN.x = pull(t, 2.6, 0.4); EN.thr = EN.x > 0.02 ? 1 : 0; }));
  reset(); seed = 792; M.HV.seed = 0x2545F491;
  writeWav(path.join(outDir, `heat_r3_near_red_${tag}.wav`), render(7, steady(0.95, true)));
}
Object.assign(M.live.sound, base3);
} // end of round 3

// round 4 (director, round 3 answer: "a long raising distorted square wave pitch ... synced to the heat level ... like the explosion is going off").
// PROPOSED: the round 2 sound (push 1) plus a square tone whose pitch rises with heat, 55 Hz cold to about 1 kHz at the red, steepest near the red.
// A = square + drive, B = square + bitcrush, C = two detuned squares beating faster near the red.
if (!ONLY_R3 && !ONLY_R5 && !ONLY_R6) {
const base4 = { heatPush: 1, heatPushFrom: 0.8, heatClimb: 1, heatWhine: 0, heatPulse: 0, heatSq: 0, heatSqMode: 1, heatSqRange: 1 };
for (const [tag, kv] of [["A", { heatSq: 1, heatSqMode: 1 }], ["B", { heatSq: 1, heatSqMode: 2 }], ["C", { heatSq: 1, heatSqMode: 3 }]]) {
  Object.assign(M.live.sound, base4, kv);
  reset(); seed = 779; M.HV.seed = 0x2545F491; // the whole strip: cold to past the limit while revving, then a ship
  writeWav(path.join(outDir, `heat_r4_strip_${tag}.wav`), render(30, (t, EN, HV) => {
    if (t < 24) { EN.heat = Math.min(1.08, t / 22 * 1.08); EN.x = pull(t, 3.2, 0.8); EN.thr = EN.x > 0.02 ? 1 : 0; }
    else if (!EN._shipped) { EN._shipped = 1; HV.vent = Math.min(1, EN.heat * 1.3); EN.heat *= 0.4; EN.x = 0; EN.thr = 0; }
  }));
  reset(); seed = 792; M.HV.seed = 0x2545F491;
  writeWav(path.join(outDir, `heat_r4_near_red_${tag}.wav`), render(7, steady(0.95, true)));
}
Object.assign(M.live.sound, base4);
}

// round 5 (director, v11 answer: "all A / B / C but with the range reduce 50% so it start higher and end lower").
// PROPOSED: round 4 with the pitch range halved around the same centre: about 116 Hz cold to about 514 Hz at the red.
if (!ONLY_R3 && !ONLY_R4 && !ONLY_R6) {
const base5 = { heatPush: 1, heatPushFrom: 0.8, heatClimb: 1, heatWhine: 0, heatPulse: 0, heatSq: 0, heatSqMode: 1, heatSqRange: 1 };
for (const [tag, kv] of [["A", { heatSq: 1, heatSqMode: 1, heatSqRange: 0.5 }], ["B", { heatSq: 1, heatSqMode: 2, heatSqRange: 0.5 }], ["C", { heatSq: 1, heatSqMode: 3, heatSqRange: 0.5 }]]) {
  Object.assign(M.live.sound, base5, kv);
  reset(); seed = 779; M.HV.seed = 0x2545F491; // the whole strip: cold to past the limit while revving, then a ship
  writeWav(path.join(outDir, `heat_r5_strip_${tag}.wav`), render(30, (t, EN, HV) => {
    if (t < 24) { EN.heat = Math.min(1.08, t / 22 * 1.08); EN.x = pull(t, 3.2, 0.8); EN.thr = EN.x > 0.02 ? 1 : 0; }
    else if (!EN._shipped) { EN._shipped = 1; HV.vent = Math.min(1, EN.heat * 1.3); EN.heat *= 0.4; EN.x = 0; EN.thr = 0; }
  }));
  reset(); seed = 792; M.HV.seed = 0x2545F491;
  writeWav(path.join(outDir, `heat_r5_near_red_${tag}.wav`), render(7, steady(0.95, true)));
}
Object.assign(M.live.sound, base5);
}

// round 6 (director, round 5 answer: "I like start of as C and end as B.. is it possible to mix two ?"). PROPOSED:
// half range (heatSqRange 0.5); the two detuned squares (C) when cool, crossfading into the bitcrushed square (B) around heatSqX.
if (!ONLY_R3 && !ONLY_R4 && !ONLY_R5) {
const base6 = { heatPush: 1, heatPushFrom: 0.8, heatClimb: 1, heatWhine: 0, heatPulse: 0, heatSq: 0, heatSqMode: 1, heatSqRange: 1, heatSqX: 0.55 };
for (const [tag, kv] of [["X40", { heatSq: 1, heatSqMode: 4, heatSqRange: 0.5, heatSqX: 0.4 }], ["X55", { heatSq: 1, heatSqMode: 4, heatSqRange: 0.5, heatSqX: 0.55 }], ["X70", { heatSq: 1, heatSqMode: 4, heatSqRange: 0.5, heatSqX: 0.7 }]]) {
  Object.assign(M.live.sound, base6, kv);
  reset(); seed = 779; M.HV.seed = 0x2545F491; // the whole strip: cold to past the limit while revving, then a ship
  writeWav(path.join(outDir, `heat_r6_strip_${tag}.wav`), render(30, (t, EN, HV) => {
    if (t < 24) { EN.heat = Math.min(1.08, t / 22 * 1.08); EN.x = pull(t, 3.2, 0.8); EN.thr = EN.x > 0.02 ? 1 : 0; }
    else if (!EN._shipped) { EN._shipped = 1; HV.vent = Math.min(1, EN.heat * 1.3); EN.heat *= 0.4; EN.x = 0; EN.thr = 0; }
  }));
  reset(); seed = 792; M.HV.seed = 0x2545F491;
  writeWav(path.join(outDir, `heat_r6_near_red_${tag}.wav`), render(7, steady(0.95, true)));
}
Object.assign(M.live.sound, base6);
}
