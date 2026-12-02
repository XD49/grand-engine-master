// Sound: Glowplug mockup clips, pure synth on the CPU (no samples, so no licence issue).
// Usage: node tools/sound/render_glowplug.js <out dir>
// Times follow the locked fight numbers: tell 0.5 s (hunter_pounce_tell_s), leap air 0.5 s, stuck 1.5 s (hunter_recover_s).
// Live knobs (GM 2026-12-02): flank dash 14 m/s, up to 2 pounce 0.35 s apart; the death streak is visual only (no heal), so its sound is sparks, not a repair.
// PROPOSED sounds for the director to hear (World Book 05a). Seeded, so every render is the same.
"use strict";
const fs = require("fs"), path = require("path");
const outDir = process.argv[2] || "glowplug_out";
const SR = 44100;
const TELL_S = 0.5, AIR_S = 0.5, STUCK_S = 1.5;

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
function tell(semis = 0) { // glow plug heating: whine 600 -> 2000 Hz + rising sizzle, ends in a click; semis = pitch up (2nd pouncer)
  const k = Math.pow(2, semis / 12), n = Math.round(TELL_S * SR), y = new Float32Array(n + Math.round(0.03 * SR)), bp = biquad("bp"), hp = biquad("hp");
  let ph = 0, ph2 = 0;
  for (let i = 0; i < n; i++) {
    const u = i / n, f = k * 600 * Math.pow(2000 / 600, u * u * 0.6 + u * 0.4);
    ph += f / SR; ph2 += f * 2.01 / SR;
    const whine = Math.sin(2 * Math.PI * ph + 0.8 * Math.sin(2 * Math.PI * ph2)) * (0.25 + 0.55 * u);
    // the sizzle climbs in 3 steps, one per heat-collar ring lighting (Art sync), each step eased in over 15 ms
    const st = Math.min(2, Math.floor(u * 3)), into = (u - st / 3) * TELL_S, lv = [0.45, 0.9, 1.5], prev = st ? lv[st - 1] : 0.2;
    const sizzle = bp(noise() * (1 + 0.6 * Math.sin(2 * Math.PI * 37 * i / SR)), 3500 + 4000 * u, 1.2) * (prev + (lv[st] - prev) * Math.min(1, into / 0.015));
    y[i] = (whine * 0.6 + hp(sizzle, 1500, 0.7)) * Math.min(1, i / (0.03 * SR));
  }
  for (const k3 of [0, 1, 2]) { const o = Math.round(k3 * n / 3), t3 = click(0.004, 5200); for (let i = 0; i < t3.length; i++) y[o + i] += t3[i] * 0.3; } // a small tick as each ring lights
  const c = click(0.008, 4200); for (let i = 0; i < c.length; i++) y[n + i] += c[i] * 0.9;
  return y;
}
function crack(len = 0.12, body = 70) { // hard crack: noise burst + low thump
  const n = Math.round(len * SR), y = new Float32Array(n), hp = biquad("hp"); let ph = 0;
  for (let i = 0; i < n; i++) { const t = i / SR; ph += (body * (1 + 2 * Math.exp(-t / 0.01))) / SR;
    y[i] = hp(noise(), 900, 0.7) * Math.exp(-t / 0.012) * 1.4 + Math.sin(2 * Math.PI * ph) * Math.exp(-t / 0.05) * 0.9; }
  return y;
}
function whoosh(len) { // air past you: band noise sweeping up then down
  const n = Math.round(len * SR), y = new Float32Array(n), bp = biquad("bp");
  for (let i = 0; i < n; i++) { const u = i / n, a = Math.sin(Math.PI * Math.pow(u, 0.7));
    y[i] = bp(noise(), 400 + 2200 * Math.sin(Math.PI * u), 1.5) * a * a * 1.6; }
  return y;
}
function pounce() { const b = stereo(AIR_S + 0.25); put(b, 0, crack(0.15, 60), 0, 0.9); put(b, 0.03, whoosh(AIR_S), u => -0.6 + 1.2 * u, 0.9); return b; }
function hitYou() { // body thud + hot sizzle
  const n = Math.round(0.45 * SR), y = new Float32Array(n), bp = biquad("bp"), lp = biquad("lp"); let ph = 0;
  for (let i = 0; i < n; i++) { const t = i / SR; ph += (55 + 60 * Math.exp(-t / 0.03)) / SR;
    y[i] = Math.sin(2 * Math.PI * ph) * Math.exp(-t / 0.09) + lp(noise(), 300, 0.7) * Math.exp(-t / 0.04) * 1.5 + bp(noise(), 6000, 1) * env(t, 0.01, 0.15) * 0.5; }
  return y;
}
function stuck() { // skid scrape, then a sputtering cold idle for exactly STUCK_S, then one catch
  const n = Math.round((STUCK_S + 0.25) * SR), y = new Float32Array(n), bp = biquad("bp"), lp = biquad("lp");
  const scr = Math.round(0.3 * SR);
  for (let i = 0; i < scr; i++) { const t = i / SR; y[i] += bp(noise(), 1400 + 500 * Math.sin(2 * Math.PI * 23 * t) * rnd(), 3) * Math.exp(-t / 0.15) * (0.6 + 0.4 * rnd()) * 2.2; }
  let t = 0.18; const end = STUCK_S;
  while (t < end - 0.05) { // irregular pops, some missed, slowly getting stronger toward the end
    const gap = 0.07 + 0.07 * rnd(); if (rnd() > 0.25) {
      const o = Math.round(t * SR), m = Math.round(0.06 * SR), f = 70 + 50 * rnd(), lvl = 0.5 + 0.5 * (t / end); let ph = 0;
      for (let i = 0; i < m && o + i < n; i++) { const s = i / SR; ph += f / SR;
        y[o + i] += (Math.sin(2 * Math.PI * ph) * 0.8 + lp(noise(), 900, 0.7) * 1.2) * Math.exp(-s / 0.018) * lvl; } }
    t += gap; }
  const c = crack(0.2, 80), o = Math.round(end * SR); for (let i = 0; i < c.length && o + i < n; i++) y[o + i] += c[i] * 0.8; // it frees itself
  return y;
}
function death() { // plug shorting out: crack + metal ring, fizz, spark streak toward the engine (right)
  const b = stereo(1.4);
  const n = Math.round(0.4 * SR), ring = new Float32Array(n), parts = [1230, 2910, 4720, 6100];
  for (let i = 0; i < n; i++) { const t = i / SR; for (let k = 0; k < parts.length; k++) ring[i] += Math.sin(2 * Math.PI * parts[k] * t) * Math.exp(-t / (0.12 / (k + 1))) * 0.25; }
  put(b, 0, crack(0.1, 90), 0, 1); put(b, 0, ring, 0, 0.8);
  const fz = new Float32Array(Math.round(0.5 * SR)), hp = biquad("hp");
  for (let i = 0; i < fz.length; i++) { const t = i / SR; const crackle = rnd() < 0.004 ? noise() * 4 : 0;
    fz[i] = (hp(noise(), 5000, 0.7) * 0.5 + crackle) * Math.exp(-t / 0.18); }
  put(b, 0.04, fz, 0, 0.7);
  const st = new Float32Array(Math.round(0.7 * SR)); let ph = 0; const bp = biquad("bp");
  for (let i = 0; i < st.length; i++) { const u = i / st.length, f = 900 * Math.pow(3.5, u); ph += f / SR;
    // mostly spark crackle, only a faint tone: it must not read as a repair/heal chime (streak is visual only)
    const sp = rnd() < 0.01 ? noise() * 2.5 : 0;
    st[i] = (Math.sin(2 * Math.PI * ph) * 0.08 + bp(noise(), f * 2, 4) * 0.6 + sp) * Math.sin(Math.PI * u) * (1 - 0.5 * u); }
  put(b, 0.35, st, u => -0.1 + 1.0 * u, 0.6);
  return b;
}
function shriek(pan) { // dry metallic valve scream, 2 voices a little apart
  const b = stereo(1.0);
  for (const [off, f0, p] of [[0, 900, pan], [0.07, 1010, pan * 0.7]]) {
    const n = Math.round(0.6 * SR), y = new Float32Array(n), f1 = biquad("bp"), f2 = biquad("bp"); let ph = 0;
    for (let i = 0; i < n; i++) { const u = i / n, f = f0 * (1 + 0.5 * Math.sin(Math.PI * u * 0.8)) * (1 + 0.01 * noise()); ph += f / SR;
      const saw = 2 * (ph % 1) - 1 + noise() * 0.3;
      y[i] = (f1(saw, 2400, 6) + f2(saw, 3700, 8) * 0.8) * Math.min(1, u / 0.05) * Math.pow(1 - u, 1.2) * 2; }
    put(b, off, y, p, 0.8);
  }
  return b;
}
function chatter(sec, pan) { // tappet chatter: metal-on-stone ticks that speed up as it circles; pan moves around you
  const b = stereo(sec); let t = 0;
  while (t < sec) { const u = t / sec, rate = 7 + 11 * u; put(b, t, click(0.005, 2600 + 1200 * rnd()), pan(u), 0.35 + 0.25 * u); t += (1 / rate) * (0.8 + 0.4 * rnd()); }
  const purr = new Float32Array(Math.round(sec * SR)), lp = biquad("lp"); // low ticking idle under it
  for (let i = 0; i < purr.length; i++) { const s = i / SR; purr[i] = lp(noise(), 180, 1) * (0.5 + 0.5 * Math.sin(2 * Math.PI * 14 * s)) * 1.2; }
  put(b, 0, purr, pan, 0.6);
  return b;
}
function dash(fromPan, toPan) { // flank dash at 14 m/s: short fast low whoosh + foot scrabble, moving across you
  const b = stereo(0.45), n = Math.round(0.3 * SR), y = new Float32Array(n), bp = biquad("bp");
  for (let i = 0; i < n; i++) { const u = i / n; y[i] = bp(noise(), 250 + 900 * Math.sin(Math.PI * u), 1.2) * Math.sin(Math.PI * u) * 2.2; }
  put(b, 0, y, u => fromPan + (toPan - fromPan) * u, 1);
  let t = 0; while (t < 0.28) { put(b, t, click(0.004, 2200 + 1500 * rnd()), fromPan + (toPan - fromPan) * t / 0.3, 0.3); t += 0.025 + 0.02 * rnd(); }
  return b;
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

fs.mkdirSync(outDir, { recursive: true });
const clips = {
  glowplug_1_shriek: () => shriek(-0.7),
  glowplug_2_circling: () => chatter(3, u => Math.sin(2 * Math.PI * u * 0.75)),
  glowplug_3_tell: () => monoToStereo(tell()),
  glowplug_4_pounce: () => pounce(),
  glowplug_5_hit_you: () => monoToStereo(hitYou()),
  glowplug_6_stuck: () => monoToStereo(stuck()),
  glowplug_7_death: () => death(),
  glowplug_9_dash: () => dash(-0.2, 0.95),
  glowplug_10_two_tells: () => { // two pounce 0.35 s apart (live knob): 2nd is +3 semitones and from the other side, both play in full
    const b = stereo(TELL_S + 0.35 + 0.15); put(b, 0, tell(0), -0.6, 1); put(b, 0.35, tell(3), 0.6, 1); return b; },
};
for (const [id, f] of Object.entries(clips)) { seed = 4242; writeWav(path.join(outDir, id + ".wav"), finish(f())); }

// the whole fight beat in one clip, at the game's relative levels (shriek -10, chatter -16, tell -6, pounce -8, stuck -12, death -8)
seed = 99;
const db = x => Math.pow(10, x / 20), seq = stereo(9.5);
put(seq, 0.2, shriek(-0.7).L, -0.7, db(-10) * 2); // reuse left channel as mono source
const ch = chatter(3, u => -0.7 + 1.0 * u); put(seq, 1.0, ch.L, -0.3, db(-16) * 2);
put(seq, 3.45, dash(-0.3, 0.4).L, u => -0.3 + 0.7 * u, db(-12) * 2); // flank dash out of your aim
put(seq, 4.0, tell(), 0.2, db(-6) * 2);
const p = pounce(); put(seq, 4.0 + TELL_S + 0.03, p.L, -0.2, db(-8) * 2);
put(seq, 5.2, stuck(), 0.3, db(-12) * 2);
const d = death(); put(seq, 5.2 + STUCK_S + 0.45, d.L, 0.3, db(-8) * 2); // frees itself, then is shot
writeWav(path.join(outDir, "glowplug_8_whole_beat.wav"), finish(seq, -18));

// ---- game-ready files: the Glowplug tell (mono 44.1 kHz 16-bit, baked at -1 dBFS peak; the game sets the level) ----
// glowplug_tell.wav = the first pouncer; glowplug_tell_b.wav = the second pouncer, +3 semitones (baked, not pitched in Unity,
// because a pitched AudioSource would shorten the 0.5 s tell). Usage: node tools/sound/render_glowplug.js <out dir> --game <game dir>
function monoWav(y) {
  const fade = Math.round(0.005 * SR); for (let i = 0; i < fade; i++) y[y.length - 1 - i] *= i / fade; // end on silence
  let pk = 0; for (const v of y) pk = Math.max(pk, Math.abs(v)); const g = Math.pow(10, -1 / 20) / pk, n = y.length, buf = Buffer.alloc(44 + n * 2);
  buf.write("RIFF", 0); buf.writeUInt32LE(36 + n * 2, 4); buf.write("WAVE", 8); buf.write("fmt ", 12); buf.writeUInt32LE(16, 16);
  buf.writeUInt16LE(1, 20); buf.writeUInt16LE(1, 22); buf.writeUInt32LE(SR, 24); buf.writeUInt32LE(SR * 2, 28); buf.writeUInt16LE(2, 32); buf.writeUInt16LE(16, 34);
  buf.write("data", 36); buf.writeUInt32LE(n * 2, 40);
  for (let i = 0; i < n; i++) buf.writeInt16LE(Math.max(-32767, Math.min(32767, Math.round(y[i] * g * 32767))), 44 + i * 2);
  return buf;
}
const gi = process.argv.indexOf("--game");
if (gi > 0) { const gd = process.argv[gi + 1]; fs.mkdirSync(gd, { recursive: true });
  for (const [f, semis] of [["glowplug_tell.wav", 0], ["glowplug_tell_b.wav", 3]]) { seed = 4242; const y = tell(semis);
    fs.writeFileSync(path.join(gd, f), monoWav(y)); console.log("game:", f, (y.length / SR).toFixed(3) + " s mono"); } }
