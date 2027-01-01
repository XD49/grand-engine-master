using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Loop;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WALK-UNARMED-1 (Coder 5): with no rifle in his hands, how far his shoulders and hips are turned from the way he goes, and how far a limb goes in one frame.
    // -cw31 -cw38 -cwPlain -cwSeed 1, with anim.plain_walk,1 or 0 in the -mySwitches file (the same lines for both). -cwPlainFilm <folder> = the film's frames too; -cwPlainClip <folder> = the director's short clip, from behind and from the side.
    // FORCED and said in the lines: noon, calm, no machines, the flat place, the axe and the rifle given by the gate. The keys are real keys.
    public static partial class CwProbe
    {
        static bool CwPlain => Arg("-cwPlain");
        sealed class PlainRow { public float Slide, GaitSum, Sh, Hp, ShLo = 999f, ShHi = -999f, HandLo = 9f, HandHi = -9f, Limb, Speed, Plain; public int N; public string Limbs = ""; public bool Back; public readonly List<float[]> Moves = new List<float[]>(); public int Worst, Limb0; public float Knee => Mathf.Max(Most(4), Most(5)); float Most(int i) { float m = 0f; foreach (var v in Moves) m = Mathf.Max(m, v[i]); return m; } }
        static readonly Dictionary<string, PlainRow> plainRows = new Dictionary<string, PlainRow>();
        static string plainFilm; static int plainFrame;

        static IEnumerator PlainRun()
        {
            bool on = MixBody.PlainWalkOn; Say($"=== WALK-UNARMED, seed {T.Seed}, anim.plain_walk {(on ? "ON" : "OFF")} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-cwPlainFilm"); plainFilm = i >= 0 && i + 1 < a.Length ? a[i + 1] : null; if (plainFilm != null) Directory.CreateDirectory(plainFilm); plainFrame = 0; }
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); Time.captureFramerate = 30; In5.Begin(); yield return SnowGo(2f);
            var mix = UnityEngine.Object.FindAnyObjectByType<MixBody>(); var pat = CrashWatchPatrol.I; var inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>(); var wp = WorldPlayer.I; var fc = T.Camera; var r = CrashWatchRig.I;
            var room = new TightRoom { Name = "the walking place", File = "plain", Nx = 9, Nz = 14 }; bool ok = mix && mix.Anim && pat && inv && wp && TightFind(room, r.WakeAt, r.HullFireAt, new List<Vector3>());
            Check22(ok, "his body, the pack and a flat free place"); if (!ok) { In5.End(); yield break; }
            Say($"  FORCED: noon, calm, no machines; set down on a flat place (the ground's spread there {room.Spread * 100f:0} cm); 30 frames a second. clips in the set: {mix.Settings.plainClips}, crouch speed {mix.Settings.crouchSpeed:0.000} m/s");
            Transform B(HumanBodyBones b) => mix.Anim.GetBoneTransform(b); var sl = B(HumanBodyBones.LeftUpperArm); var sr = B(HumanBodyBones.RightUpperArm); var hl = B(HumanBodyBones.LeftUpperLeg); var hr = B(HumanBodyBones.RightUpperLeg);
            var limbs = new[] { B(HumanBodyBones.LeftToes), B(HumanBodyBones.RightToes), B(HumanBodyBones.LeftHand), B(HumanBodyBones.RightHand), B(HumanBodyBones.LeftLowerLeg), B(HumanBodyBones.RightLowerLeg), B(HumanBodyBones.Head) }; var names = new[] { "left toe", "right toe", "left hand", "right hand", "left knee", "right knee", "head" }; var was = new Vector3[limbs.Length]; bool have = false;
            Vector3 Loc(Transform t) => mix.transform.InverseTransformPoint(t.position);
            void See(PlainRow w, bool moving)
            {
                var mv = new float[limbs.Length + 1]; mv[limbs.Length] = mix.HipDrop; for (int i = 0; i < limbs.Length; i++) { var p = Loc(limbs[i]); if (have) { float d = mv[i] = (p - was[i]).magnitude; if (d > w.Limb) { w.Limb = d; w.Limbs = names[i]; w.Worst = w.Moves.Count; w.Limb0 = i; } } was[i] = p; } w.Moves.Add(mv); have = true;
                if (Arg("-cwPlainTrace") && moving) { var rf = B(HumanBodyBones.RightFoot); var ru = B(HumanBodyBones.RightUpperLeg); Say($"TR {w.Moves.Count} ph {mix.Anim.GetCurrentAnimatorStateInfo(0).normalizedTime:0.000} hipj {Loc(ru):F3} knee {Loc(limbs[5]):F3} foot {Loc(rf):F3} toe {Loc(limbs[1]):F3} rel {mix.Releases} lift {mix.RelLift} fast {mix.RelFast} pull {mix.PullReleases} bodyY {mix.transform.position.y:0.000} v {T.Player.FlatVelocity.magnitude:0.00} drop {mix.HipDrop:0.000} dt {Time.deltaTime:0.0000} len {mix.Anim.GetCurrentAnimatorStateInfo(0).length:0.000} rate {mix.Rate:0.000} gait {mix.Gait:0.00} nat {mix.Natural:0.00} spd {mix.Anim.speed:0.00} sm {mix.Anim.GetCurrentAnimatorStateInfo(0).speedMultiplier:0.000} dir {mix.DirDeg:0.0000} tr {mix.Anim.IsInTransition(0)} clips {string.Join(",", System.Linq.Enumerable.Select(mix.Anim.GetCurrentAnimatorClipInfo(0), c => $"{c.clip.name}:{c.weight:0.000}"))}"); }
                var v = T.Player.FlatVelocity; v.y = 0f; var go = moving && v.sqrMagnitude > 0.16f ? v.normalized : Flat(mix.transform.forward).normalized; if (w.Back) go = -go; /* walking backward: against the way he should face, so the mean is not taken across 180 */ var right = Vector3.Cross(Vector3.up, go);
                float a = Vector3.SignedAngle(right, Flat(sr.position - sl.position), Vector3.up), b = Vector3.SignedAngle(right, Flat(hr.position - hl.position), Vector3.up); w.N++; { float hz = Loc(limbs[2]).z; w.HandLo = Mathf.Min(w.HandLo, hz); w.HandHi = Mathf.Max(w.HandHi, hz); } w.Sh += a; w.Hp += b; w.ShLo = Mathf.Min(w.ShLo, a); w.ShHi = Mathf.Max(w.ShHi, a); w.Speed += v.magnitude; w.Plain += mix.PlainW; w.GaitSum += mix.Gait; if (moving && v.magnitude > 0.5f) w.Slide = Mathf.Max(w.Slide, Mathf.Abs(mix.Natural * mix.Rate / v.magnitude - 1f));
            }
            void Film() { if (plainFilm != null) LookShot(960, 540, Path.Combine(plainFilm, $"f{plainFrame++:0000}.png")); }
            IEnumerator Row(string tag, string what, Key[] keys, float lead, float s, float x, float z, float turn = 0f, bool film = false)
            {
                if (x > -5f) { T.Player.Teleport(room.At(x, z) + Vector3.up * 0.3f, room.Yaw + turn); fc.Yaw = room.Yaw + turn; fc.Pitch = 10f; fc.ResetClip(); yield return SnowGo(1.6f); }
                foreach (var k in keys) In5.Hold(k, true); yield return SnowGo(lead); var w = new PlainRow { Back = Array.IndexOf(keys, Key.S) >= 0 }; have = false; float until = Time.time + s; while (Time.time < until) { TightKeep(); In5.Tick(); yield return null; See(w, keys.Length > 0); if (film) Film(); }
                foreach (var k in keys) In5.Hold(k, false); plainRows[tag] = w; if (mix.Dead) Check22(false, $"{what}: he is alive");
                Say($"  {what,-46} {w.Speed / w.N:0.00} m/s  shoulders {w.Sh / w.N:+0;-0;0} deg off {(w.Back ? "his straight back" : "the way he goes")} ({w.ShLo:+0;-0;0} to {w.ShHi:+0;-0;0})  hips {w.Hp / w.N:+0;-0;0}  plain {w.Plain / w.N:0.00}  a limb moved at most {w.Limb * 100f:0} cm in a frame against his body ({w.Limbs}), a knee {w.Knee * 100f:0}; gait {w.GaitSum / w.N:0.00} (0 walk, 1 run), his legs' pace at most {w.Slide * 100f:0}% off his speed, his left hand goes {(w.HandHi - w.HandLo) * 100f:0} cm fore and aft  state {mix.State}");
                if (w.Limb > 0.2f) { string near = ""; for (int i = Mathf.Max(0, w.Worst - 3); i <= Mathf.Min(w.Moves.Count - 1, w.Worst + 3); i++) near += $" {(i == w.Worst ? "[" : "")}{w.Moves[i][w.Limb0] * 100f:0}{(i == w.Worst ? "]" : "")} (hips {w.Moves[i][limbs.Length] * 100f:0.0})"; Say($"    the {w.Limbs} in the frames round it, cm, and how far his hips are let down:{near}; frame {w.Worst} of {w.Moves.Count}"); }
                yield return SnowGo(0.5f);
            }
            void Bar(string id) { int at = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (id == null ? inv.Inv.Slots[i].Count == 0 : inv.Inv.Slots[i].Id == id) { at = i; break; } inv.Inv.Selected = at; }
            var W = new[] { Key.W }; var None = new Key[0];

            // ---- no rifle at all: as the game begins ----
            Check22(!pat.HasRifle && !wp.RifleOut, "the game begins with no rifle on him"); inv.Inv.Selected = -1; yield return SnowGo(1.5f);
            yield return Row("idle", "no rifle, standing", None, 0f, 2f, 4f, 2f); LookShot(1280, 720, PlainPic("stand", on));
            yield return Row("walk", "no rifle, walking", W, 1f, 2f, 4f, 1f); yield return PlainStill(W, room, "walk", on, 4f, 1f);
            yield return Row("jog", "no rifle, running (Shift)", new[] { Key.W, Key.LeftShift }, 1f, 2f, 4f, 0.5f); yield return PlainStill(new[] { Key.W, Key.LeftShift }, room, "run", on, 4f, 0.5f);
            yield return Row("right", "no rifle, side step right", new[] { Key.D }, 1f, 1.5f, 1f, 6f); yield return Row("left", "no rifle, side step left", new[] { Key.A }, 1f, 1.5f, 7f, 6f);
            yield return Row("fr", "no rifle, forward and right", new[] { Key.W, Key.D }, 1f, 1.5f, 1f, 2f); yield return Row("fl", "no rifle, forward and left", new[] { Key.W, Key.A }, 1f, 1.5f, 7f, 2f);
            yield return Row("back", "no rifle, backward", new[] { Key.S }, 1f, 2f, 4f, 9f); yield return Row("backrun", "no rifle, backward with Shift", new[] { Key.S, Key.LeftShift }, 1f, 1.5f, 4f, 11f);

            // ---- WALK-HEAVY-1: the same walk and run with the clips' whole swing, then the sheet's share taken away ----
            {
                float less = mix.Settings.swingLess; Say($"  swing taken away by the sheet: {less:0.00}"); mix.Settings.swingLess = 0f;
                yield return Row("walkfull", "no rifle, walking, the clip's whole swing", W, 1f, 2f, 4f, 1f); yield return Row("jogfull", "no rifle, running, the clip's whole swing", new[] { Key.W, Key.LeftShift }, 1f, 2f, 4f, 0.5f); mix.Settings.swingLess = less;
                if (on && less > 0.05f) foreach (var (a, b) in new[] { ("walk", "walkfull"), ("jog", "jogfull") })
                {
                    var p = plainRows[a]; var q = plainRows[b]; float h0 = q.HandHi - q.HandLo, h1 = p.HandHi - p.HandLo, s0 = q.ShHi - q.ShLo, s1 = p.ShHi - p.ShLo;
                    Check22(h1 < h0 * (1f - 0.5f * less) && s1 < s0 * (1f - 0.5f * less), $"{a}: he swings less (hand {h0 * 100f:0} to {h1 * 100f:0} cm, shoulders {s0:0} to {s1:0} deg; at least half of the share asked, my own limit)");
                }
            }

            // ---- up and down a slope, as steep as the land near here has it between 10 and 20 deg ----
            {
                bool got = false; Vector3 low = default; float up = 0f, deg = 0f;
                for (float rad = 20f; rad <= 200f && !got; rad += 8f) for (float a = 0f; a < 360f && !got; a += 15f)
                {
                    var c = r.WakeAt + Quaternion.Euler(0f, a, 0f) * Vector3.forward * rad; if (Flat(c - r.HullFireAt).magnitude < 30f) continue;
                    for (float y = 0f; y < 360f && !got; y += 45f)
                    {
                        var d = Quaternion.Euler(0f, y, 0f) * Vector3.forward; float y0 = TightY(c.x, c.z), y1 = TightY(c.x + d.x * 10f, c.z + d.z * 10f), g = Mathf.Atan2(y1 - y0, 10f) * Mathf.Rad2Deg; if (g < 10f || g > 20f) continue;
                        bool even = true; for (float m = 1f; m < 10f && even; m += 1f) even = Mathf.Abs(TightY(c.x + d.x * m, c.z + d.z * m) - Mathf.Lerp(y0, y1, m / 10f)) < 0.2f; if (!even) continue;
                        var n = new Vector3(-d.x * Mathf.Sin(g * Mathf.Deg2Rad), Mathf.Cos(g * Mathf.Deg2Rad), -d.z * Mathf.Sin(g * Mathf.Deg2Rad)); var lo = new Vector3(c.x, y0, c.z); var hi = new Vector3(c.x + d.x * 10f, y1, c.z + d.z * 10f);
                        if (CamLine(lo + n * 1f, hi + n * 1f, T.Player, out _, 0f)) continue; got = true; low = lo; up = y; deg = g;
                    }
                }
                Say($"  a slope to walk: {(got ? $"{deg:0} deg, 10 m long" : "NOT found near here, no slope rows")}");
                if (got) foreach (bool climb in new[] { true, false })
                {
                    var at = low + Quaternion.Euler(0f, up, 0f) * Vector3.forward * (climb ? 1f : 9f); at.y = TightY(at.x, at.z); float yaw = climb ? up : up + 180f; string tag = climb ? "uphill" : "downhill";
                    T.Player.Teleport(at + Vector3.up * 0.3f, yaw); fc.Yaw = yaw; fc.Pitch = 10f; fc.ResetClip(); yield return SnowGo(1.6f);
                    yield return Row(tag, $"no rifle, walking {tag}, {deg:0} deg", W, 1f, 2f, -9f, 0f); var w = plainRows[tag]; if (on) Check22(Mathf.Abs(w.Sh / w.N) < 15f && Mathf.Abs(w.Hp / w.N) < 15f, $"{tag} he is square to the way he goes (shoulders {w.Sh / w.N:+0;-0;0}, hips {w.Hp / w.N:+0;-0;0} deg; limit 15, my own)");
                    LookShot(1280, 720, PlainPic(tag, on));
                }
            }

            // ---- the director's clip: standing, walking, running (Shift, his top speed), from behind by the game's camera and from his right side; once for each lean in -cwPlainLean (deg, HUNCH-1) ----
            // the sheet's own lean reaches him: nothing here sets it (1 Jan: it did not, the sheet was read before he had a body)
            {
                float want = CrashWatchSheet.I != null && CrashWatchSheet.I.Data != null && CrashWatchSheet.I.Data.Numbers.TryGetValue("anim.hunch_deg", out var row) ? row.Value : float.NaN;
                for (int i = 0; i < 90; i++) yield return null;
                Check22(mix.Settings.hunchDeg == want && Mathf.Abs(mix.HunchNow - (MixBody.PlainWalkOn ? want : 0f)) < 0.5f, $"the sheet's lean is on him: the sheet {want:0.#} deg, his settings {mix.Settings.hunchDeg:0.#}, standing without the rifle he leans {mix.HunchNow:0.0} (the switch {(MixBody.PlainWalkOn ? "on" : "off")})");
            }
            string clip = ArgAfter("-cwPlainClip"); float lean0 = mix.Settings.hunchDeg, share0 = mix.Settings.hunchWithRifle; var leans = new List<float>();
            foreach (var t in (ArgAfter("-cwPlainLean") ?? "").Split(';')) if (float.TryParse(t, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float d)) leans.Add(d);
            if (leans.Count == 0) leans.Add(lean0);
            var hipsB = B(HumanBodyBones.Hips); var neckB = B(HumanBodyBones.Neck); var headT = B(HumanBodyBones.Head);
            float Torso() { var v = mix.transform.InverseTransformDirection(neckB.position - hipsB.position); return Mathf.Atan2(v.z, v.y) * Mathf.Rad2Deg; }
            if (clip != null)
            {
                var standLean = new List<float>(); var walkStride = new List<float>(); var walkLean = new List<float>();
                foreach (float lean in leans)
                {
                    mix.Settings.hunchDeg = lean; string dir = Path.Combine(clip, $"lean{lean:0}"); Directory.CreateDirectory(dir); int shot = 0;
                    foreach (bool side in new[] { false, true })
                    {
                        T.Player.Teleport(room.At(4f, 0f) + Vector3.up * 0.3f, room.Yaw); fc.Yaw = room.Yaw; fc.Pitch = 10f; fc.ResetClip(); yield return SnowGo(2f);
                        float sum = 0f, lo = 0f, hi = 0f; int n = 0;
                        IEnumerator Go(int frames) { sum = 0f; n = 0; lo = 9f; hi = -9f; for (int i = 0; i < frames; i++) { TightKeep(); In5.Tick(); yield return null; PlainClipShot(side, Path.Combine(dir, $"c{shot++:0000}.png")); if (i >= frames - 45) { sum += Torso(); n++; float z = Loc(limbs[0]).z; lo = Mathf.Min(lo, z); hi = Mathf.Max(hi, z); } } }
                        yield return Go(20); float st = sum / n; In5.Hold(Key.W, true); yield return Go(75); float walkMs = Flat(T.Player.FlatVelocity).magnitude, wl = sum / n, ws = hi - lo;
                        In5.Hold(Key.LeftShift, true); yield return Go(75); float runMs = Flat(T.Player.FlatVelocity).magnitude, rl = sum / n, rs = hi - lo; In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false); yield return Go(20);
                        Say($"  clip, lean {lean:0} deg, {(side ? "from his right side" : "from behind, the game's camera")}: hips to neck stands {st:0.0} deg forward, walking {wl:0.0} ({walkMs:0.00} m/s, a toe goes {ws * 100f:0} cm fore and aft), running {rl:0.0} ({runMs:0.00} m/s, {rs * 100f:0} cm); {shot} frames so far"); Check22(runMs > walkMs * 1.5f, "he runs in the clip");
                        if (side) { standLean.Add(st); walkLean.Add(wl); walkStride.Add(ws); }
                    }
                }
                mix.Settings.hunchDeg = lean0;
                if (leans.Count > 1)
                {
                    int z = leans.Count - 1; Check22(standLean[z] - standLean[0] > 0.3f * (leans[z] - leans[0]) && walkLean[z] - walkLean[0] > 0.3f * (leans[z] - leans[0]), $"the number leans him: {leans[0]:0} to {leans[z]:0} deg tips hips to neck by {standLean[z] - standLean[0]:0.0} deg standing and {walkLean[z] - walkLean[0]:0.0} walking");
                    Check22(Mathf.Abs(walkStride[z] - walkStride[0]) < 0.03f, $"his stride stays: a toe goes {walkStride[0] * 100f:0} and {walkStride[z] * 100f:0} cm (3 cm allowed, my own)");
                }
            }

            // ---- turning on the spot ----
            foreach (int sign in new[] { 1, -1 })
            {
                T.Player.Teleport(room.At(4f, 6f) + Vector3.up * 0.3f, room.Yaw); fc.Yaw = room.Yaw; fc.ResetClip(); yield return SnowGo(2f); var w = new PlainRow(); have = false; string st = ""; float y0 = mix.transform.eulerAngles.y;
                for (int i = 0; i < 75; i++) { if (i < 20) fc.Yaw += sign * 5f; TightKeep(); In5.Tick(); yield return null; See(w, false); if (!st.Contains(mix.State)) st += mix.State + " "; }
                float got = Mathf.DeltaAngle(y0, mix.transform.eulerAngles.y); plainRows[sign > 0 ? "turnR" : "turnL"] = w; Say($"  no rifle, the view turned 100 deg {(sign > 0 ? "right" : "left")} on the spot: his body came {got:0} deg; a limb moved at most {w.Limb * 100f:0} cm in a frame ({w.Limbs}); states {st}"); Check22(Mathf.Abs(got - sign * 100f) < 35f && st.Contains("Turn"), $"he turns on the spot after his view ({got:0} deg of {sign * 100})");
            }

            // ---- the film: walking, then running, then turning, as he is seen in the game ----
            if (plainFilm != null)
            {
                T.Player.Teleport(room.At(1f, 0f) + Vector3.up * 0.3f, room.Yaw); fc.Yaw = room.Yaw; fc.Pitch = 10f; fc.ResetClip(); yield return SnowGo(2f);
                IEnumerator Go(int frames, float yawRate) { for (int i = 0; i < frames; i++) { fc.Yaw += yawRate; TightKeep(); In5.Tick(); yield return null; Film(); } }
                yield return Go(20, 0f); In5.Hold(Key.W, true); yield return Go(110, 0f); In5.Hold(Key.LeftShift, true); yield return Go(45, 0f); yield return Go(60, 3f); yield return Go(75, 0f); In5.Hold(Key.LeftShift, false); yield return Go(45, 0f);
                In5.Hold(Key.W, false); yield return Go(30, 0f); yield return Go(30, 3f); yield return Go(35, 0f); yield return Go(30, -3f); yield return Go(35, 0f); Say($"  film: {plainFrame} frames in {plainFilm}");
            }

            // ---- the axe in his hand ----
            if (inv.Inv.CountOf("axe") == 0) inv.Inv.Add("axe", LoopCraft.NewAxe()); var lc = UnityEngine.Object.FindAnyObjectByType<LoopCraft>(); Bar("axe"); yield return SnowGo(1.5f); Check22(lc && lc.AxeInHand, "the axe is in his hand");
            yield return Row("axeidle", "the axe in his hand, standing", None, 0f, 1.5f, 4f, 2f); yield return Row("axewalk", "the axe in his hand, walking", W, 1f, 2f, 4f, 1f); yield return PlainStill(W, room, "axe", on, 4f, 1f);
            yield return Row("axejog", "the axe in his hand, running", new[] { Key.W, Key.LeftShift }, 1f, 2f, 4f, 0.5f);

            // ---- the other tools, FORCED into the bar: the shovel and the hammer ----
            foreach (string tool in new[] { "shovel", "hammer" })
            {
                if (inv.Inv.CountOf(tool) == 0) inv.Inv.AddToBar(tool, tool); Bar(tool); yield return SnowGo(1.5f); Say($"  the {tool} picked in the bar: his hand holds it {mix.HandHolds}");
                yield return Row(tool + "walk", $"the {tool} picked, walking", W, 1f, 2f, 4f, 1f); yield return Row(tool + "jog", $"the {tool} picked, running", new[] { Key.W, Key.LeftShift }, 1f, 2f, 4f, 0.5f); LookShot(1280, 720, PlainPic(tool, on));
            }

            // ---- the rifle: in his hands, put away while he walks, taken again while he walks ----
            inv.Inv.Selected = -1; T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, 0f); yield return SnowGo(0.6f); bool took = pat.TakeRifle(); Check22(took, "FORCED: set down at the lying rifle, the game's own TakeRifle"); yield return SnowGo(2f);
            yield return Row("gunidle", "the rifle in his hands, standing", None, 0f, 1.5f, 4f, 2f); bool outNow = wp.RifleOut; Check22(outNow && !mix.RifleStowed, $"the rifle is in his hands (out {outNow}, on his back {mix.RifleStowed})");
            yield return Row("gunwalk", "the rifle in his hands, walking", W, 1f, 2f, 4f, 1f); Check22(plainRows["gunwalk"].Plain < 0.01f, "with the rifle in his hands the rifle set plays, as before");
            // HUNCH-1: the same lean with the rifle in his hands: standing, walking, then aimed. Does the gun still point where he looks?
            if (clip != null && leans.Count > 1)
            {
                var gunErr = new List<float>(); mix.Settings.hunchWithRifle = 1f;
                foreach (float lean in new[] { 0f, leans[leans.Count - 1] })
                {
                    mix.Settings.hunchDeg = lean; string dir = Path.Combine(clip, $"rifle{lean:0}"); Directory.CreateDirectory(dir); int shot = 0;
                    T.Player.Teleport(room.At(4f, 0f) + Vector3.up * 0.3f, room.Yaw); fc.Yaw = room.Yaw; fc.Pitch = 10f; fc.ResetClip(); yield return SnowGo(2f);
                    float Gun() { var g = mix.Rifle.forward; return Mathf.Asin(Mathf.Clamp(g.y, -1f, 1f)) * Mathf.Rad2Deg; }
                    IEnumerator Go(int frames) { for (int i = 0; i < frames; i++) { TightKeep(); In5.Tick(); yield return null; PlainClipShot(true, Path.Combine(dir, $"c{shot++:0000}.png")); } }
                    yield return Go(20); float gs = Gun(), ts = Torso(); In5.Hold(Key.W, true); yield return Go(60); float gw = Gun(), tw = Torso(); In5.Hold(Key.W, false); yield return Go(20);
                    GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return Go(45); float ga = Gun(), ta = Torso(), hn = mix.HunchNow; GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; yield return Go(25); gunErr.Add(ga);
                    Say($"  the rifle in his hands, lean {lean:0} deg: gun {gs:+0;-0;0} deg up standing (hips to neck {ts:0} forward), {gw:+0;-0;0} walking ({tw:0}), {ga:+0.0;-0.0;0} aimed ({ta:0}, the lean then {hn:0.0})");
                }
                Check22(Mathf.Abs(gunErr[1] - gunErr[0]) < 1f, $"aimed, the lean moves the gun by {Mathf.Abs(gunErr[1] - gunErr[0]):0.0} deg (1 allowed, my own)"); mix.Settings.hunchDeg = lean0; mix.Settings.hunchWithRifle = share0;
            }
            foreach (bool away in new[] { true, false })
            {
                if (away) { T.Player.Teleport(room.At(4f, 0f) + Vector3.up * 0.3f, room.Yaw); fc.Yaw = room.Yaw; fc.ResetClip(); yield return SnowGo(1.6f); In5.Hold(Key.W, true); yield return SnowGo(1f); }
                if (away) Bar("axe"); else inv.Inv.Selected = -1; var w = new PlainRow(); have = false; for (int i = 0; i < 66; i++) { TightKeep(); In5.Tick(); yield return null; See(w, true); }
                plainRows[away ? "away" : "taken"] = w; Say($"  walking, the rifle {(away ? "put on his back" : "taken again")}: a limb moved at most {w.Limb * 100f:0} cm in a frame ({w.Limbs}); at the end plain {mix.PlainW:0.00}, on his back {mix.RifleStowed}");
            }
            In5.Hold(Key.W, false); yield return SnowGo(0.5f);

            if (on)
            {
                foreach (var (tag, what, lim) in new[] { ("idle", "standing", 10f), ("walk", "walking", 10f), ("jog", "running", 10f), ("back", "backing off", 15f), ("axewalk", "walking with the axe", 10f), ("axejog", "running with the axe", 10f) })
                { var w = plainRows[tag]; float s = w.Sh / w.N, h = w.Hp / w.N; Check22(Mathf.Abs(s) < lim && Mathf.Abs(h) < lim, $"{what} he is square to the way he goes (shoulders {s:+0;-0;0}, hips {h:+0;-0;0} deg; limit {lim:0}, my own)"); }
                { string off = ""; foreach (var kv in plainRows) if (kv.Value.Slide > 0.2f) off += $" {kv.Key} {kv.Value.Slide * 100f:0}%"; Check22(off == "", $"his legs go at the pace he moves in every row (at most 20% off, my own limit){off}"); Check22(plainRows["walk"].GaitSum / plainRows["walk"].N < 0.5f && plainRows["jog"].GaitSum / plainRows["jog"].N > 0.5f, $"he walks when he walks and runs when he runs (gait {plainRows["walk"].GaitSum / plainRows["walk"].N:0.00} and {plainRows["jog"].GaitSum / plainRows["jog"].N:0.00})"); }
                { string bad = ""; foreach (var kv in plainRows) if (kv.Value.Knee > 0.25f) bad += $" {kv.Key} {kv.Value.Knee * 100f:0} cm"; Check22(bad == "", $"no knee flicks aside: 25 cm in a frame at most in every row (my own limit; today's set stays under 20){bad}"); }
                float walking = Mathf.Max(plainRows["walk"].Limb, plainRows["gunwalk"].Limb); foreach (var tag in new[] { "away", "taken", "turnR", "turnL" }) Check22(plainRows[tag].Limb <= Mathf.Max(0.30f, walking * 1.5f), $"no jump at '{tag}': {plainRows[tag].Limb * 100f:0} cm in a frame at most ({plainRows[tag].Limbs}); plain walking moves one {walking * 100f:0} (limit 30 or half as much again, my own)");
            }
            else Check22(plainRows["walk"].Plain < 0.01f && plainRows["idle"].Plain < 0.01f && plainRows["axewalk"].Plain < 0.01f, "off: the rifle set plays, as before");
            In5.End(); Time.captureFramerate = 0;
        }
        static string ArgAfter(string name) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        // a frame of the clip: as the game's camera stands, or from 1.7 m to his right, going along with him
        static void PlainClipShot(bool side, string file)
        {
            var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation;
            if (side)
            {
                var me = T.Player.transform; var right = Quaternion.Euler(0f, T.Camera.Yaw, 0f) * Vector3.right; var at = me.position + right * 1.7f + Vector3.up * 1.05f;
                cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(me.position + Vector3.up * 0.95f - at));
            }
            LookShot(1280, 720, file); cam.transform.SetPositionAndRotation(p0, r0);
        }
        static string PlainPic(string tag, bool on) { const string dir = "../reports/anim/walk-unarmed-1/"; Directory.CreateDirectory(dir); return Path.GetFullPath(dir + $"{(on ? "new" : "today")}_{tag}.png"); }
        static IEnumerator PlainStill(Key[] keys, TightRoom room, string tag, bool on, float x, float z)
        {
            T.Player.Teleport(room.At(x, z) + Vector3.up * 0.3f, room.Yaw); T.Camera.Yaw = room.Yaw; T.Camera.Pitch = 10f; T.Camera.ResetClip(); yield return SnowGo(1.8f);
            foreach (var k in keys) In5.Hold(k, true); yield return SnowGo(1.2f); for (int i = 0; i < 4; i++) { LookShot(1280, 720, PlainPic($"{tag}_{i}", on)); yield return SnowGo(0.13f); } foreach (var k in keys) In5.Hold(k, false); yield return SnowGo(0.5f);
        }
    }
}
