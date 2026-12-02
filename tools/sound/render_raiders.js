// Sound: Siphon, Knocker, nest and raid-warning mockup clips, pure synth on the CPU (no samples, so no licence issue).
// Usage: node tools/sound/render_raiders.js <out dir>
// PROPOSED sounds for the director to hear (World Book 05 and 08). Seeded, so every render is the same.
"use strict";
const fs = require("fs"), path = require("path");
const outDir = process.argv[2] || "raiders_out";
const SR = 44100;
// Knocker: charge 6 m/s (locked); charge tell 0.6 s, three knocks (C4 locked: fight_knocker_charge_tell_s).
const KNOCK_TELL_S = 0.6;

let seed = 4242;
const rnd = () => { seed = (seed * 1664525 + 1013904223) >>> 0; return seed / 4294967296; };
const noise = () => rnd() * 2 - 1;

// RBJ biquad, coefficients can change per sample (f, q)
function biquad(type) {
  let x1 = 0, x2 = 0, y1 = 0, y2 = 0;
  return (x, f, q) => {
    const w = 2 * Math.PI * Math.min(f, SR * 0.45) / SR, c = Math.cos(w), al = Math.sin(w) / (2 * q);
    let b0, b1, b2; const a0 = 1 + al, a1 = -2 * c, a2 = 1 - al;
    if (type === "bp") { b0 = al; b1 = 0; b2 = -al; }
    else if (type === "lp") { b0 = (1 - c) / 2; b1 = 1 - c; b2 = (1 - c) / 2; }
    else { b0 = (1 + c) / 2; b1 = -(1 + c); b2 = (1 + c) / 2; }
    const y = (b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2) / a0;
    x2 = x1; x1 = x; y2 = y1; y1 = y; return y;
  };
}
const stereo = s => ({ L: new Float32Array(Math.ceil(s * SR)), R: new Float32Array(Math.ceil(s * SR)) });
function put(buf, t0, mono, pan = 0, gain = 1) { // equal-power pan, -1 left .. 1 right; pan can be a function of i
  const o = Math.round(t0 * SR);
  for (let i = 0; i < mono.length && o + i < buf.L.length; i++) {
    const p = typeof pan === "function" ? pan(i / mono.length) : pan, a = (p + 1) * Math.PI / 4;
    buf.L[o + i] += mono[i] * Math.cos(a) * gain; buf.R[o + i] += mono[i] * Math.sin(a) * gain;
  }
}
const env = (t, a, d) => Math.min(1, t / a) * Math.exp(-t / d);

// ---- pieces ----
function click(len = 0.006, f = 3500) { // short tight click
  const n = Math.round(len * SR), y = new Float32Array(n), bp = biquad("bp");
  for (let i = 0; i < n; i++) y[i] = bp(noise(), f, 2) * Math.exp(-i / (n / 4)) * 3; return y;
}
const monoToStereo = y => { const b = stereo(y.length / SR); put(b, 0, y, 0, 1); return b; };

// ---- output ----
function finish(b, targetRms = -20) { // gated RMS to -20 dBFS, peak cap -1 dBFS (same as the A/B clips)
  let ss = 0, c = 0; for (const ch of [b.L, b.R]) for (const v of ch) if (Math.abs(v) > 1e-3) { ss += v * v; c++; }
  let g = Math.pow(10, targetRms / 20) / Math.sqrt(ss / Math.max(1, c)), pk = 0;
  for (const ch of [b.L, b.R]) for (const v of ch) pk = Math.max(pk, Math.abs(v));
  g = Math.min(g, Math.pow(10, -1 / 20) / pk);
  for (const ch of [b.L, b.R]) for (let i = 0; i < ch.length; i++) ch[i] *= g;
  return b;
}
function writeWav(file, b) {
  const n = b.L.length, buf = Buffer.alloc(44 + n * 4);
  buf.write("RIFF", 0); buf.writeUInt32LE(36 + n * 4, 4); buf.write("WAVE", 8); buf.write("fmt ", 12); buf.writeUInt32LE(16, 16);
  buf.writeUInt16LE(1, 20); buf.writeUInt16LE(2, 22); buf.writeUInt32LE(SR, 24); buf.writeUInt32LE(SR * 4, 28); buf.writeUInt16LE(4, 32); buf.writeUInt16LE(16, 34);
  buf.write("data", 36); buf.writeUInt32LE(n * 4, 40);
  const q = v => Math.max(-32767, Math.min(32767, Math.round(v * 32767)));
  for (let i = 0; i < n; i++) { buf.writeInt16LE(q(b.L[i]), 44 + i * 4); buf.writeInt16LE(q(b.R[i]), 46 + i * 4); }
  fs.writeFileSync(file, buf);
  console.log(path.basename(file), (n / SR).toFixed(2) + " s");
}


// ---- pieces ----
function crack(len = 0.12, body = 70) { // hard crack: noise burst + low thump
  const n = Math.round(len * SR), y = new Float32Array(n), hp = biquad("hp"); let ph = 0;
  for (let i = 0; i < n; i++) { const t = i / SR; ph += (body * (1 + 2 * Math.exp(-t / 0.01))) / SR;
    y[i] = hp(noise(), 900, 0.7) * Math.exp(-t / 0.012) * 1.4 + Math.sin(2 * Math.PI * ph) * Math.exp(-t / 0.05) * 0.9; }
  return y;
}
// Size B (director, 2026-12-02): the Knocker is ~5 m (was ~1.9). Body pitch -8 semitones (pitch x size^-0.5, 08 §5.7-5.8); game files use it.
const KNOCKER_PITCH_B = Math.pow(2, -8 / 12);
function knock(gain = 1, ragged = 0, pk = 1) { // deep metal knock: pitch-dropping thump + inharmonic iron modes + a dull click; pk < 1 = bigger body
  const n = Math.round(0.7 * SR), y = new Float32Array(n), lp = biquad("lp"); let ph = 0;
  const big = pk < 1, dk = d => big ? Math.min(0.25, d * 1.6) : d; // bigger: longer decays, capped so the tell knocks stay apart
  const modes = [[118, 0.5, 0.18], [267, 0.35, 0.12], [431, 0.22, 0.08], [689, 0.12, 0.05]].map(([f, a, d]) => [f * pk * (1 + (rnd() - 0.5) * 0.04), a, dk(d), rnd() * 6]);
  for (let i = 0; i < n; i++) { const t = i / SR; ph += (Math.max(40, 48 * pk) + 70 * pk * Math.exp(-t / 0.02)) / SR;
    let v = (Math.sin(2 * Math.PI * ph) + (big ? 0.45 * Math.sin(4 * Math.PI * ph) : 0)) * Math.exp(-t / dk(0.16)) * 1.1 + lp(noise(), 900, 0.7) * Math.exp(-t / 0.008) * 1.2;
    for (const [f, a, d, p0] of modes) v += Math.sin(2 * Math.PI * f * t + p0) * a * Math.exp(-t / d) * (1 + ragged * noise() * 0.6);
    y[i] = v * gain; }
  return y;
}
function rattle(len, rate, f = 3200) { // lantern on a stalk: small glass and tin ticks + a squeak now and then
  const n = Math.round(len * SR), y = new Float32Array(n);
  for (let t = rnd() * 0.05; t < len; t += (1 / rate) * (0.6 + rnd() * 0.8)) {
    const c = click(0.005 + rnd() * 0.004, f * (0.8 + rnd() * 0.5)), o = Math.round(t * SR);
    for (let i = 0; i < c.length && o + i < n; i++) y[o + i] += c[i] * (0.25 + rnd() * 0.3);
    if (rnd() < 0.18) { const m = Math.round(0.09 * SR), f0 = 1400 + rnd() * 900; let ph = 0; // squeak
      for (let i = 0; i < m && o + i < n; i++) { ph += (f0 * (1 + 0.15 * Math.sin(Math.PI * i / m))) / SR; y[o + i] += Math.sin(2 * Math.PI * ph) * Math.sin(Math.PI * i / m) * 0.12; } }
  }
  return y;
}
function scurry(len, rate) { // scrap feet on frozen dirt
  const n = Math.round(len * SR), y = new Float32Array(n);
  for (let t = 0; t < len; t += (1 / rate) * (0.7 + rnd() * 0.6)) { const o = Math.round(t * SR), m = Math.round(0.03 * SR), bp = biquad("bp"), f = 900 + rnd() * 800;
    for (let i = 0; i < m && o + i < n; i++) y[o + i] += bp(noise(), f, 1.5) * Math.exp(-i / (m / 5)) * 0.9; }
  return y;
}
function suck(len) { // wet hose suck + gurgle: low band noise with bubbly AM, then slugs of liquid
  const n = Math.round(len * SR), y = new Float32Array(n), bp = biquad("bp"), bp2 = biquad("bp"); let bub = 0, bf = 300;
  for (let i = 0; i < n; i++) { const t = i / SR, u = i / n, a = Math.min(1, t / 0.15) * Math.min(1, (len - t) / 0.2);
    if (rnd() < 18 / SR) { bub = 1; bf = 180 + rnd() * 350; } bub *= Math.exp(-1 / (0.04 * SR));
    const air = bp(noise(), 500 + 300 * Math.sin(2 * Math.PI * 1.3 * t), 2.5) * (0.5 + 0.5 * Math.sin(2 * Math.PI * 7 * t));
    const gurg = bp2(noise(), bf * (1 + bub), 12) * bub * 3;
    y[i] = (air * (0.9 - 0.4 * u) + gurg * (0.4 + 0.8 * u)) * a; }
  return y;
}
function hiss(len, f = 4000, d = 0.2) { const n = Math.round(len * SR), y = new Float32Array(n), bp = biquad("bp");
  for (let i = 0; i < n; i++) y[i] = bp(noise(), f, 0.8) * env(i / SR, 0.005, d); return y; }
function wind(len) { // two independent channels of slow gusty low wind
  const b = stereo(len); for (const [ch, s] of [[b.L, 11], [b.R, 29]]) { const lp = biquad("lp"), bp = biquad("bp");
    for (let i = 0; i < ch.length; i++) { const t = i / SR, g = 0.6 + 0.25 * Math.sin(2 * Math.PI * 0.13 * t + s) + 0.15 * Math.sin(2 * Math.PI * 0.37 * t + s * 2);
      ch[i] = (lp(noise(), 350 + 250 * g, 0.7) * 1.4 + bp(noise(), 900 + 500 * g, 3) * 0.15) * g; } }
  return b;
}
function lowpassBuf(y, f) { const a = biquad("lp"), c = biquad("lp"), o = new Float32Array(y.length);
  for (let i = 0; i < y.length; i++) { const ff = typeof f === "function" ? f(i / y.length) : f; o[i] = c(a(y[i], ff, 0.7), ff, 0.7); } return o; }
function whip() { const n = Math.round(0.18 * SR), y = new Float32Array(n), bp = biquad("bp");
  for (let i = 0; i < n; i++) { const u = i / n; y[i] = bp(noise(), 600 + 3500 * u * u, 2) * Math.sin(Math.PI * u) * 1.5; }
  const c = crack(0.05, 140); for (let i = 0; i < c.length; i++) y[n - c.length + i] += c[i] * 0.5; return y; }

// ---- Siphon ----
function siphonMove() { const b = stereo(3); put(b, 0, scurry(3, 9), u => -0.8 + 1.6 * u, 0.7); put(b, 0, rattle(3, 7), u => -0.8 + 1.6 * u, 1); return b; }
function siphonSteal() { const b = stereo(3); put(b, 0, rattle(3, 3), 0.2, 0.5); put(b, 0.25, suck(2.4), 0.1, 1.2); return b; }
function siphonStrike() { const b = stereo(1.2); // hose whip, spray hiss, a scrape back
  put(b, 0, whip(), 0.1, 1); put(b, 0.06, hiss(0.4, 5000, 0.12), 0.1, 0.6); put(b, 0.5, scurry(0.5, 14), u => 0.1 + 0.5 * u, 0.6); return b; }
function siphonDeath() { const b = stereo(1.6); // wet splat, tank gush, lantern glass breaks last
  const s = new Float32Array(Math.round(0.35 * SR)), lp = biquad("lp");
  for (let i = 0; i < s.length; i++) { const t = i / SR; s[i] = lp(noise(), 700, 0.9) * Math.exp(-t / 0.06) * 1.8 + Math.sin(2 * Math.PI * 70 * t) * Math.exp(-t / 0.05); }
  put(b, 0, s, 0, 1); put(b, 0.08, suck(0.9), 0, 0.8);
  const glass = new Float32Array(Math.round(0.5 * SR));
  for (let k = 0; k < 14; k++) { const c = click(0.01, 4000 + rnd() * 4000), o = Math.round((0.02 + rnd() * 0.25) * SR);
    for (let i = 0; i < c.length && o + i < glass.length; i++) glass[o + i] += c[i] * 0.6 * Math.exp(-o / SR / 0.15); }
  put(b, 0.45, glass, 0.15, 0.9); return b; }
function siphonSwarm() { const b = stereo(5);
  for (let k = 0; k < 8; k++) { const p0 = -0.9 + rnd() * 1.8, t0 = rnd() * 0.8;
    put(b, t0, scurry(4, 7), u => p0 * (1 - u * 0.5), 0.35); put(b, t0, rattle(4, 6, 2600 + k * 250), u => p0 * (1 - u * 0.5), 0.45); }
  put(b, 3.0, suck(1.8), -0.3, 0.5); return b; }

// ---- Knocker ----
function knockerApproach() { // far to near over 7 s: each step a knock; the low-pass opens and the level rises; an uneven gait
  const L = 7, b = stereo(L); let t = 0.1, k = 0;
  while (t < L - 0.7) { const u = t / L;
    put(b, t, lowpassBuf(knock(1, 0.15), 250 + 3000 * u * u), -0.5 + 0.5 * u, Math.pow(10, (-24 + 22 * u) / 20));
    t += (k++ % 2 ? 0.62 : 0.55) * (1 - 0.15 * u); }
  return b; }
function knockerTellCharge() { // three hard knocks on the spot (0.6 s), then the knock speeds up like an engine failing, then the hit
  const b = stereo(3.6); for (let k = 0; k < 3; k++) put(b, k * KNOCK_TELL_S / 3, knock(1.2), 0, 1);
  let t = KNOCK_TELL_S + 0.1, gap = 0.3; while (t < 2.7) { put(b, t, knock(0.9, 0.1), 0, 0.85); gap = Math.max(0.09, gap * 0.82); t += gap; }
  put(b, 2.75, crack(0.2, 45), 0, 1.4); put(b, 2.75, knock(1.4), 0, 1);
  const ring = new Float32Array(Math.round(0.8 * SR));
  for (let i = 0; i < ring.length; i++) { const tt = i / SR; ring[i] = (Math.sin(2 * Math.PI * 1310 * tt) * 0.15 + Math.sin(2 * Math.PI * 2035 * tt) * 0.1) * Math.exp(-tt / 0.25); }
  put(b, 2.76, ring, 0, 1); return b; }
function knockerWall() { const b = stereo(1.6); // pneumatic punch, then the Master's steel bending and snapping
  put(b, 0, hiss(0.15, 1800, 0.06), 0, 0.8); put(b, 0.08, knock(1.3), 0, 1);
  const n = Math.round(0.7 * SR), y = new Float32Array(n), bp = biquad("bp"); let ph = 0;
  for (let i = 0; i < n; i++) { const u = i / n; ph += (220 - 120 * u) / SR; y[i] = (Math.sin(2 * Math.PI * ph * 3) * 0.3 + bp(noise(), 1200 - 600 * u, 6) * 0.8) * Math.sin(Math.PI * Math.min(1, u * 1.4)); }
  put(b, 0.25, y, 0.1, 0.7); put(b, 0.9, crack(0.15, 90), 0.2, 1); put(b, 0.95, rattle(0.5, 30, 2400), 0.3, 0.8); return b; }
function knockerDeath() { const b = stereo(3.2); // ragged knocks, one last knock, pistons seize and grind, a long hiss
  put(b, 0, knock(1, 0.6), 0, 0.9); put(b, 0.45, knock(1, 0.8), 0, 0.8); put(b, 1.0, knock(1.3, 0.3), 0, 1);
  const n = Math.round(1.1 * SR), y = new Float32Array(n), bp = biquad("bp");
  for (let i = 0; i < n; i++) { const u = i / n, r = 30 * (1 - u) + 4; y[i] = bp(noise(), 300 + 200 * (1 - u), 4) * (0.6 + 0.4 * Math.sign(Math.sin(2 * Math.PI * r * i / SR))) * (1 - u) * 1.2; }
  put(b, 1.15, y, 0, 0.9); put(b, 1.9, hiss(1.3, 3000, 0.5), 0, 0.5); return b; }

// ---- the nest: a stolen engine missing beats ----
function nest() { const L = 7, b = stereo(L), pat = [1, 1, 0, 1, 0, 0, 1, 1, 1, 0, 1, 0, 1, 1, 0, 0, 0, 1, 1, 0, 1, 1, 0, 1, 0, 1, 1, 0];
  let t = 0.1, k = 0;
  while (t < L - 0.4) { if (pat[k % pat.length]) { const n = Math.round(0.12 * SR), y = new Float32Array(n), lp = biquad("lp"); let ph = 0;
      for (let i = 0; i < n; i++) { const tt = i / SR; ph += (75 + rnd() * 6) / SR; y[i] = (Math.sin(2 * Math.PI * ph) + lp(noise(), 400, 0.8) * 0.8) * Math.exp(-tt / 0.04); }
      put(b, t, y, -0.1, 0.9 * (0.7 + rnd() * 0.5)); }
    t += 0.16 * (0.85 + rnd() * 0.35); k++; }
  put(b, 0.5, suck(6), 0.4, 0.35); put(b, 0, rattle(L, 10, 2800), u => 0.5 * Math.sin(u * 7), 0.4);
  for (let s = 0; s < 3; s++) put(b, 1 + s * 2.1, hiss(1.0, 2500, 0.35), -0.6 + s * 0.6, 0.3);
  return b; }

// ---- the raid warning: the wind hushes on one side, dust and frost lift, lanterns in the fog, then the Blow-by roar ----
function raidWarning() { const L = 11, b = wind(L), hushA = 2.0, hushB = 4.5; // the hush is on the LEFT; the right keeps blowing
  for (let i = 0; i < b.L.length; i++) { const t = i / SR; let g = 1;
    if (t > hushA) g = Math.max(0.12, 1 - (t - hushA) / 0.6); if (t > hushB) g = 0.12 + Math.min(1, (t - hushB) / 0.4) * 0.6; b.L[i] *= g; }
  put(b, hushB, hiss(1.2, 5500, 0.5), u => -0.8 + 0.3 * u, 0.6); // a gust lifts dust and loose frost
  put(b, 5.2, lowpassBuf(rattle(5.5, 9), 2200), u => -0.85 + 0.2 * u, 0.9); // lanterns show in the fog
  const n = Math.round(4.6 * SR), y = new Float32Array(n), lp = biquad("lp"), lp2 = biquad("lp"); // the Blow-by: a dark rolling bank
  for (let i = 0; i < n; i++) { const t = i / SR, u = i / n, roll = 0.7 + 0.3 * Math.sin(2 * Math.PI * 0.6 * t) * Math.sin(2 * Math.PI * 0.23 * t);
    y[i] = lp2(lp(noise(), 120 + 300 * u, 0.8), 140 + 350 * u, 0.7) * 4 * Math.min(1, u * 1.6) * roll; }
  put(b, 6.3, y, u => -0.9 + 0.5 * u, 1.1);
  for (let s = 0; s < 3; s++) put(b, 8.2 + s * 0.6, lowpassBuf(rattle(0.2, 40, 3500), 3000), -0.6, 0.6); // scrap inside the bank
  return b; }

fs.mkdirSync(outDir, { recursive: true });
const clips = {
  siphon_1_moving: siphonMove, siphon_2_stealing: siphonSteal, siphon_3_strike: siphonStrike, siphon_4_death: siphonDeath, siphon_5_swarm: siphonSwarm,
  knocker_1_approach: knockerApproach, knocker_2_tell_charge_hit: knockerTellCharge, knocker_3_wall_break: knockerWall, knocker_4_death: knockerDeath,
  nest_1_missing_beats: nest, raid_1_warning: raidWarning,
};
for (const [id, f] of Object.entries(clips)) { seed = 4242; writeWav(path.join(outDir, id + ".wav"), finish(f(), id === "knocker_1_approach" || id === "raid_1_warning" ? -22 : -20)); }

// ---- game-ready file: the Knocker charge tell (C4 locked: fight_knocker_charge_tell_s = 0.6, three knocks) ----
// Mono 44.1 kHz 16-bit, exactly KNOCK_TELL_S long, baked at -1 dBFS peak (the game sets the level). Knocks at 0, 0.2, 0.4 s,
// each a little harder, so the third reads as "now". The last knock's tail is faded out by the end of the 0.6 s.
// Usage: node tools/sound/render_raiders.js <out dir> --game <game dir>
function knockerStepGame(v) { // one 5 m Knocker footfall: the knock body, a hard tak, then grit and scrap settling; 3 variants
  seed = 4242 + v * 101;
  const n = Math.round(0.9 * SR), y = new Float32Array(n), k = knock(0.9 + 0.05 * v, 0.15, KNOCKER_PITCH_B * (1 + (v - 2) * 0.03));
  for (let i = 0; i < k.length && i < n; i++) y[i] += k[i];
  const tk = click(0.012, 2000 + v * 150); for (let i = 0; i < tk.length; i++) y[i] += tk[i] * 0.5;
  const bp = biquad("bp"); for (let i = Math.round(0.03 * SR); i < n; i++) { const t = i / SR - 0.03; y[i] += bp(noise(), 1800, 0.9) * env(t, 0.02, 0.18) * 0.35; } // grit
  for (let c = 0; c < 7; c++) { const cl = click(0.006, 2500 + rnd() * 3000), o = Math.round((0.08 + rnd() * 0.45) * SR); for (let i = 0; i < cl.length && o + i < n; i++) y[o + i] += cl[i] * 0.18; } // scrap settling
  const fade = Math.round(0.08 * SR); for (let i = 0; i < fade; i++) y[n - 1 - i] *= i / fade;
  return monoWav(y);
}
function monoWav(y) { let pk = 0; for (const v of y) pk = Math.max(pk, Math.abs(v)); const g = Math.pow(10, -1 / 20) / pk, n = y.length, buf = Buffer.alloc(44 + n * 2);
  buf.write("RIFF", 0); buf.writeUInt32LE(36 + n * 2, 4); buf.write("WAVE", 8); buf.write("fmt ", 12); buf.writeUInt32LE(16, 16);
  buf.writeUInt16LE(1, 20); buf.writeUInt16LE(1, 22); buf.writeUInt32LE(SR, 24); buf.writeUInt32LE(SR * 2, 28); buf.writeUInt16LE(2, 32); buf.writeUInt16LE(16, 34);
  buf.write("data", 36); buf.writeUInt32LE(n * 2, 40);
  for (let i = 0; i < n; i++) buf.writeInt16LE(Math.max(-32767, Math.min(32767, Math.round(y[i] * g * 32767))), 44 + i * 2);
  return buf; }
function knockerChargeTellGame() {
  seed = 4242;
  const n = Math.round(KNOCK_TELL_S * SR), y = new Float32Array(n);
  [[0, 0.62], [KNOCK_TELL_S / 3, 0.85], [2 * KNOCK_TELL_S / 3, 1.15]].forEach(([t, g]) => {
    const k = knock(g, 0, KNOCKER_PITCH_B), o = Math.round(t * SR);
    for (let i = 0; i < k.length && o + i < n; i++) y[o + i] += k[i];
    // a hard iron "tak" on top (1.8-2.6 kHz), so the knock cuts through gunfire and the Blow-by roar (no HUD flare: the sound is the warning)
    const tk = click(0.012, 2200); for (let i = 0; i < tk.length && o + i < n; i++) y[o + i] += tk[i] * 0.69 * g; // +2 dB vs the 1.9 m version, to make up for the lower body
  });
  const fade = Math.round(0.06 * SR); for (let i = 0; i < fade; i++) y[n - 1 - i] *= i / fade; // end on silence, no click
  let pk = 0; for (const v of y) pk = Math.max(pk, Math.abs(v)); const g = Math.pow(10, -1 / 20) / pk;
  const buf = Buffer.alloc(44 + n * 2);
  buf.write("RIFF", 0); buf.writeUInt32LE(36 + n * 2, 4); buf.write("WAVE", 8); buf.write("fmt ", 12); buf.writeUInt32LE(16, 16);
  buf.writeUInt16LE(1, 20); buf.writeUInt16LE(1, 22); buf.writeUInt32LE(SR, 24); buf.writeUInt32LE(SR * 2, 28); buf.writeUInt16LE(2, 32); buf.writeUInt16LE(16, 34);
  buf.write("data", 36); buf.writeUInt32LE(n * 2, 40);
  for (let i = 0; i < n; i++) buf.writeInt16LE(Math.max(-32767, Math.min(32767, Math.round(y[i] * g * 32767))), 44 + i * 2);
  return buf;
}
const gi = process.argv.indexOf("--game");
if (gi > 0) { const gd = process.argv[gi + 1]; fs.mkdirSync(gd, { recursive: true });
  const f = path.join(gd, "knocker_charge_tell.wav"); fs.writeFileSync(f, knockerChargeTellGame()); console.log("game:", f, KNOCK_TELL_S + " s mono");
  for (let v = 1; v <= 3; v++) { const g = path.join(gd, "knocker_step_0" + v + ".wav"); fs.writeFileSync(g, knockerStepGame(v)); console.log("game:", g); } }
