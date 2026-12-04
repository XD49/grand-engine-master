// Check "sound12" (brief 12c step 12): the raider sound hooks on set B. Spawns 9 Siphons (brains paused) and moves them, so the
// move-loop cap should leave 6 playing; walks a Knocker so its steps fire; plays a Glowplug tell and reads the 4 dB dip; plays the
// Knocker wall break. Sets SoundSet.B for the run only (by reflection; nothing saved). Run in Play mode.
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000);
GrandEngine.Tutorial.Off();
var sb = new System.Text.StringBuilder();
var bProp = typeof(GrandEngine.SoundSet).GetProperty("B");
bool wasB = GrandEngine.SoundSet.B; bProp.SetValue(null, true);
var en = GrandEngine.Engineer.I; en.enabled = false;
var p0 = en.transform.position + new UnityEngine.Vector3(0, 0, 8f);
var sip = new System.Collections.Generic.List<GrandEngine.Gleaner>();
for (int i = 0; i < 9; i++) { var g = GrandEngine.Gleaner.Make(p0 + new UnityEngine.Vector3(i * 1.5f - 6f, 0, i * 2f), 0, false, false, false); g.enabled = false; sip.Add(g); }
var kn = GrandEngine.Gleaner.Make(p0 + new UnityEngine.Vector3(6f, 0, 0), 0, true, false, false); kn.enabled = false;
int steps = 0; UnityEngine.AudioClip lastStep = null;
for (int f = 0; f < 120; f++)
{
    foreach (var g in sip) g.transform.position += UnityEngine.Vector3.right * 2f * 0.02f * (f < 60 ? 1 : -1);
    kn.transform.position += UnityEngine.Vector3.forward * 3f * 0.02f;
    var ks = kn.GetComponent<UnityEngine.AudioSource>();
    if (ks && ks.isPlaying && ks.time < 0.05f && ks.clip != null && ks.clip.name.StartsWith("knocker_step")) { if (lastStep != ks.clip || ks.time < 0.03f) steps++; lastStep = ks.clip; }
    await System.Threading.Tasks.Task.Delay(20);
}
int playing = 0, paused = 0;
foreach (var g in sip) { var s = g.GetComponent<UnityEngine.AudioSource>(); if (s && s.isPlaying) playing++; else paused++; }
sb.Append($"siphon move loops: {playing} playing, {paused} quiet (cap 6 of 9 moving)\n");
var kSrc = kn.GetComponent<UnityEngine.AudioSource>();
sb.Append($"knocker steps: source clip {(kSrc && kSrc.clip ? kSrc.clip.name : "none")}, step starts seen ~{steps} over ~7 m (stride {GrandEngine.Knobs.Get("knocker_step_m", 2.6f)} m)\n");
float before = GrandEngine.Sfx.Dip;
GrandEngine.Sfx.GlowplugTell(sip[0].gameObject);
await System.Threading.Tasks.Task.Delay(100);
float during = GrandEngine.Sfx.Dip;
await System.Threading.Tasks.Task.Delay(900);
float after = GrandEngine.Sfx.Dip;
sb.Append($"tell dip: before {before:0.000}, 0.1 s into the tell {during:0.000} (want 0.631 = -4 dB), 0.4 s after it ends {after:0.000}\n");
GrandEngine.RaiderVoice.WallBreak(kn.transform.position);
await System.Threading.Tasks.Task.Delay(100);
var wb = UnityEngine.GameObject.Find("KnockerWallBreak"); var wbs = wb ? wb.GetComponent<UnityEngine.AudioSource>() : null;
sb.Append($"wall break: {(wbs && wbs.isPlaying ? $"playing from {wbs.time:0.00} s (starts at the 0.8 s punch)" : "NOT playing")}\n");
foreach (var g in sip) g.Kill(false); kn.Kill(false);
bProp.SetValue(null, wasB); en.enabled = true;
bool pass = playing == 6 && during < 0.7f && after > 0.95f && wbs && kSrc && kSrc.clip;
return $"SOUND12 {(pass ? "PASS" : "FAIL")}\n" + sb;
