using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Move;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Swarm.EditorTools
{
    // CHARGER-BACK-1: the charger's weak point at the front and at the back, a bot each way, with the real rifle (WINDOWED):
    //   SWARM_GATE_ONLY=B Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.LifeGate -logFile <log>
    // Stand = he never moves and fires at its brow while it faces him. Dodge = he dives across each charge and fires at its back while the back is
    // to him. Rock = the same with a rock behind him for the first charge to crash into. FORCED: health and warmth held full, magazines endless (reloads real).
    public static partial class SwarmGate
    {
        static string BackDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/swarm/charger_back_1/raw"));
        static string backNote = "";
        sealed class BackNote : MonoBehaviour { void OnGUI() { if (backNote.Length == 0) return; var st = new GUIStyle(GUI.skin.box) { fontSize = Mathf.Max(13, Screen.height / 50), wordWrap = true, alignment = TextAnchor.MiddleCenter }; st.normal.textColor = Color.white; var c = new GUIContent(backNote); float w = Screen.width * 0.6f, h = st.CalcHeight(c, w); var box = new Rect((Screen.width - w) * 0.5f, 8f, w, h); GUI.color = new Color(0f, 0f, 0f, 0.8f); GUI.DrawTexture(box, Texture2D.whiteTexture); GUI.color = Color.white; GUI.Label(box, c, st); } }
        static IEnumerator BackShot(string name, string words, Vector3? at = null, Vector3? look = null)
        {
            var fc = R.Host.Camera; var cam = fc.GetComponent<Camera>(); backNote = words + "  [bot run, FORCED: health and warmth held full, endless magazines]"; float ts = Time.timeScale; Time.timeScale = 0f;
            if (at.HasValue) { fc.enabled = false; cam.transform.position = at.Value; cam.transform.LookAt(look.Value); }
            yield return null; ScreenCapture.CaptureScreenshot(Path.Combine(BackDir, name + ".png")); yield return null; yield return null;
            fc.enabled = true; backNote = ""; Time.timeScale = ts; Log($"still {name}.png");
        }
        static Vector3 backSpot, backAway;
        // the flattest place with a clear run 30 m each way, and round it (the charges after the first come from anywhere)
        static IEnumerator BackPlace(SwarmRig rig)
        {
            var row = GameObject.Find("wall row (SWARM-1b test)"); if (row) Object.Destroy(row); yield return Frames(3);
            var s0 = rig.Host.StartPoint; float best = 1e9f; string on = "";
            for (float x = -70f; x <= 70f; x += 7f) for (float z = -70f; z <= 70f; z += 7f)
            {
                var c = OnGround(rig, s0.x + x, s0.z + z); if (!rig.Host.Ground.Contains(c.x + 36f, c.z + 36f) || !rig.Host.Ground.Contains(c.x - 36f, c.z - 36f)) continue; float bad = 0f; string near = "";
                foreach (var h in Physics.OverlapSphere(c + Vector3.up * 1.4f, 38f, ~0, QueryTriggerInteraction.Ignore)) if (!(h is TerrainCollider) && !h.GetComponentInParent<GroundChunks>() && !h.GetComponentInParent<Walker>() && h.bounds.max.y > c.y + 0.5f && h.bounds.size.x < 20f) { bad += 1f; near = h.name; }
                foreach (float rr in new[] { 12f, 24f, 36f }) for (int a = 0; a < 12; a++) { var q = Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * rr; bad += Mathf.Max(0f, Mathf.Abs(OnGround(rig, c.x + q.x, c.z + q.z).y - c.y) - 0.6f); }
                if (bad < best) { best = bad; backSpot = c; on = near; }
                if (x % 21f == 0f) yield return null;
            }
            backAway = Vector3.forward; Log($"B place {backSpot.x:0},{backSpot.z:0}: badness {best:0.0} (things and slopes within 38 m{(on == "" ? "" : ", like " + on)}); the test wall row taken away");
        }
        sealed class BackRun { public bool Dead; public float FromFire, FromWind; public int Rounds, Vent, Shell, Hits, Charges, Crashes; public float WindS, ChargeS, RanM, Turned, RecoverS, Aim; }

        static IEnumerator BackFight(SwarmRig rig, LoopGun gun, ChargerWeak.Spot spotNow, string kind, int n, BackRun o, bool stills)
        {
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var act = pl.GetComponent<MoveAct>(); var body = pl.GetComponent<MoveBody>();
            rig.Clear(); foreach (var b0 in SwarmBreaker.All.ToArray()) Object.Destroy(b0.gameObject); yield return Frames(3);
            ChargerWeak.Now = spotNow; var spot = backSpot; var away = backAway; // every run on the same ground
            GameObject rock = null; if (kind == "rock") { var rf = spot - away * 6f; rock = Block("gate rock", OnGround(rig, rf.x, rf.z) - away, away, new Vector3(5f, 2.4f, 2f)); }
            body.ResetStamina(); pl.Place(spot + Vector3.up * 0.1f, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg); Physics.SyncTransforms(); gun.GateFill(); yield return Frames(4);
            var bAt = OnGround(rig, spot.x + away.x * 23f, spot.z + away.z * 23f); yield return GateInput.LookAt(fc, bAt + Vector3.up * 1.4f, 1f);
            var br = SwarmBreaker.Make(bAt, -away); yield return Frames(2);
            float t0 = Time.time, fire0 = -1f, wind0 = -1f, sw = -1f, sc = -1f, sr = -1f; int r0 = gun.RifleShots, side = n % 2 == 0 ? 1 : -1; var was = br.Now; float tr = 0f; bool trace = System.Environment.GetEnvironmentVariable("SWARM_GATE_TRACE") == "1"; bool dove = false, s1 = false, s2 = false, s3 = false, s4 = false;
            string tag = spotNow == ChargerWeak.Spot.Front ? "front" : spotNow == ChargerWeak.Spot.Back ? "back" : "backlong";
            string word = "Weak point " + ChargerWeak.Words + ". ";
            while (br && br.Now != SwarmBreaker.State.Dead && Time.time - t0 < 90f)
            {
                if (br.Now != was)
                {
                    if (was == SwarmBreaker.State.WindUp && sw > 0f && o.WindS == 0f) o.WindS = Time.time - sw;
                    if (was == SwarmBreaker.State.Charge && sc > 0f && o.ChargeS == 0f) { o.ChargeS = Time.time - sc; o.RanM = br.ChargeRan; o.Turned = br.ChargeTurned; }
                    if (was == SwarmBreaker.State.Recover && sr > 0f && o.RecoverS == 0f) o.RecoverS = Time.time - sr;
                    was = br.Now; if (was == SwarmBreaker.State.WindUp) { sw = Time.time; if (wind0 < 0f) wind0 = sw; } else if (was == SwarmBreaker.State.Charge) { sc = Time.time; o.Charges++; dove = false; } else if (was == SwarmBreaker.State.Recover) sr = Time.time;
                }
                var toHim = pl.transform.position - br.transform.position; toHim.y = 0f; float facing = Vector3.Dot(br.transform.forward, toHim.normalized);
                bool busy = act.Now != MoveAct.Act.None; bool front = kind == "stand" || kind == "wait"; bool canFire = !busy && !(kind == "wait" && br.Now != SwarmBreaker.State.WindUp) && (front ? facing > 0.2f : facing < -0.2f);
                var at = front ? br.BrowPoint : facing < 0f ? br.BackPoint : br.BrowPoint; yield return GateInput.LookAt(fc, at, 0.6f, 2); if (!br) break;
                var c = fc.transform; float off = Vector3.Angle(c.forward, at - c.position); LoopGun.GateHold = canFire && off < 2.5f;
                if (trace && Time.time - tr > (br.Now == SwarmBreaker.State.Charge && Flat(br.transform.position - pl.transform.position) < 9f ? 0.04f : 0.5f)) { tr = Time.time; var pp = pl.transform.position; Log($"trace {kind} {n + 1} t {Time.time - t0:0.0} {br.Now} hp {br.Hp:0} hits {br.PlayerHits} gap {Flat(br.transform.position - pl.transform.position):0.0} m | act {act.Now}, down for {MoveAct.KnockedUntil - Time.time:0.0} s, Busy {MoveAct.Busy}, walk share {pl.HeldSpeedShare:0.00}, Held {pl.Held}, walker on {pl.enabled}, stamina {body.Stamina:0}, dives {act.Dives} refused {act.Refusals} | mag {gun.InMag} reloading {gun.Reloading} frame {gun.FrameNow} | he {pp.x:0.0},{pp.y:0.0},{pp.z:0.0} it {br.transform.position.x:0.0},{br.transform.position.z:0.0} facing {facing:0.00} off {off:0.0} dove {dove} canFire {canFire} cam {fc.enabled}"); }
                if (gun.InMag == 0 && !gun.Reloading) LoopGun.GateReload = true;
                if (rock && br.Crashes > 0 && br.Now != SwarmBreaker.State.Stunned) { Object.Destroy(rock); rock = null; }
                if (LoopGun.GateHold && fire0 < 0f) fire0 = Time.time;
                if (stills && !s1 && br.Now == SwarmBreaker.State.WindUp && br.Glow > 0.8f) { s1 = true; yield return BackShot($"{kind}_{tag}_1_wind_up_his_view", word + "The wind-up, seen by him."); var bp = br.transform.position; yield return BackShot($"{kind}_{tag}_2_wind_up_side", word + "The wind-up from the side; its front is to the left.", bp + br.transform.right * -7f + Vector3.up * 2.2f, bp + Vector3.up * 1f); }
                if (stills && !s2 && br.Now == SwarmBreaker.State.Charge && facing < -0.5f) { s2 = true; yield return BackShot($"{kind}_{tag}_3_charge_gone_past", word + "The charge has gone past him."); }
                if (stills && !s3 && br.Now == SwarmBreaker.State.Recover && Time.time - sr > 0.8f && !busy) { s3 = true; yield return BackShot($"{kind}_{tag}_4_stop_after", word + "It stands after the charge, 0.8 s in, seen by him."); }
                if (stills && !s4 && br.Now == SwarmBreaker.State.Stunned && !busy) { s4 = true; yield return BackShot($"{kind}_{tag}_5_stunned", word + "Stunned after the crash into a rock, seen by him."); }
                if (!front && br.Now == SwarmBreaker.State.Charge && !dove && !busy && facing > 0.2f)
                {   // as M5: the dive, late, by the real keys, across the line
                    float d = Flat(br.transform.position - pl.transform.position) - br.settings.bodyM.z * 0.5f;
                    if (d < br.settings.chargeMs * (0.55f + 6f * Time.smoothDeltaTime))
                    {
                        dove = true; var across = br.transform.right * side; float best = -1f; var dk = Key.D; body.ResetStamina();
                        foreach (var kk in new[] { (Key.W, Vector3.forward), (Key.S, Vector3.back), (Key.A, Vector3.left), (Key.D, Vector3.right) }) { float dot = Vector3.Dot(Quaternion.Euler(0f, pl.Yaw, 0f) * kk.Item2, across); if (dot > best) { best = dot; dk = kk.Item1; } }
                        LoopGun.GateHold = false; GateInput.Hold(dk, true); yield return Frames(2); yield return GateInput.Tap(Key.LeftCtrl); GateInput.Hold(dk, false);
                    }
                }
                yield return null;
            }
            LoopGun.GateHold = false; o.Dead = br && br.Now == SwarmBreaker.State.Dead; o.FromFire = fire0 < 0f ? 0f : Time.time - fire0; o.FromWind = wind0 < 0f ? 0f : Time.time - wind0; o.Rounds = gun.RifleShots - r0;
            if (br) { o.Vent = br.VentHits; o.Shell = br.ShellHits; o.Hits = br.PlayerHits; o.Crashes = br.Crashes; }
            Log($"B run | {ChargerWeak.Now} | {kind} {n + 1} | {(o.Dead ? "DEAD" : "alive, health " + (br ? br.Hp.ToString("0") : "?"))} | {o.FromFire:0.0} s after his first round, {o.FromWind:0.0} s after its first wind-up | rounds {o.Rounds}, vent {o.Vent} [{(br ? br.VentIn : "")}], shell {o.Shell} | charges {o.Charges}, crashes {o.Crashes}, hit him {o.Hits} | first wind-up {o.WindS:0.00} s, charge {o.ChargeS:0.00} s {o.RanM:0.0} m turned {o.Turned:0.0} deg, stop {o.RecoverS:0.00} s");
            if (br) Object.Destroy(br.gameObject); if (rock) Object.Destroy(rock); yield return Seconds(1f);
        }

        static IEnumerator ChargerBack(SwarmRig rig, LoopGun gun)
        {
            Directory.CreateDirectory(BackDir); new GameObject("what the gate forced (CHARGER-BACK-1)").AddComponent<BackNote>(); holdCold = true; holdHealth = true; gun.SetAmmo(false); gun.ClearMods(); gun.SetFrame(GunFrame.Rifle); yield return Frames(5); yield return BackPlace(rig);
            var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>();
            // the keys: nothing before F12, three steps after it
            var s0 = ChargerWeak.Now; yield return GateInput.Tap(Key.Backslash); yield return GateInput.Tap(Key.PageUp); bool quiet = ChargerWeak.Now == s0 && SwarmBreaker.All.Count == 0;
            yield return GateInput.Tap(Key.F12); string steps = ""; for (int i = 0; i < 3; i++) { yield return GateInput.Tap(Key.Backslash); steps += ChargerWeak.Now + " "; }
            yield return GateInput.Tap(Key.PageUp); int made = SwarmBreaker.All.Count; yield return GateInput.Tap(Key.F12);
            Check(s0 == ChargerWeak.Spot.Front && quiet && steps == "Back BackLonger Front " && made == 1 && !ChargerWeak.Tests, $"B0: off at the start ({s0}); before F12 the keys do nothing {quiet}; after F12 the backslash steps {steps}; Page Up made {made} charger; F12 again: test keys on {ChargerWeak.Tests}");
            var res = new System.Collections.Generic.Dictionary<string, BackRun>();
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_TRACE") == "1") { for (int n = 0; n < 16; n++) { var o = new BackRun(); yield return BackFight(rig, gun, ChargerWeak.Spot.Front, "rock", n, o, false); if (!o.Dead) break; } holdHealth = false; yield break; } // only the case that did not end
            foreach (var m in new[] { ChargerWeak.Spot.Front, ChargerWeak.Spot.Back, ChargerWeak.Spot.BackLonger })
                foreach (var kind in new[] { "stand", "wait", "dodge", "rock" }) for (int n = 0; n < (kind == "dodge" ? 4 : 2); n++) { var o = new BackRun(); yield return BackFight(rig, gun, m, kind, n, o, n == 0); res[$"{m} {kind} {n}"] = o; }
            float T(string k) => Mathf.Max(res[k + " 0"].FromFire, res[k + " 1"].FromFire); bool D(string k) => res[k + " 0"].Dead && res[k + " 1"].Dead; float Min(string k) => Mathf.Min(res[k + " 0"].FromFire, res[k + " 1"].FromFire);
            Check(D("Front stand"), $"B1: as built, he stands and fires at the front: dead in {Min("Front stand"):0.0}-{T("Front stand"):0.0} s");
            foreach (var m in new[] { "Back", "BackLonger" })
            {
                Check(Min(m + " stand") > T("Front stand") * 2f && res[m + " stand 0"].Vent + res[m + " stand 1"].Vent == 0, $"B2 {m}: the same bot: {(D(m + " stand") ? "dead" : "not dead")} after {Min(m + " stand"):0.0}-{T(m + " stand"):0.0} s, vent hits {res[m + " stand 0"].Vent + res[m + " stand 1"].Vent}");
                Check(D(m + " rock") && res[m + " rock 0"].Vent > 0, $"B3 {m}: dodged into a rock, fired at the back: dead {D(m + " rock")} in {Min(m + " rock"):0.0}-{T(m + " rock"):0.0} s");
                string open = ""; bool all = true; for (int n = 0; n < 4; n++) { var o = res[$"{m} dodge {n}"]; all &= o.Dead; open += $" {o.FromFire:0.0} s ({o.Charges} charges, vent {o.Vent});"; }
                Check(all, $"B4 {m}: dodged in the open, fired at the back: all dead {all}:{open} as built {Min("Front dodge"):0.0}-{T("Front dodge"):0.0} s");
                Log($"B6 {m}: he stands and fires at the front only in the wind-up: dead {D(m + " wait")} in {Min(m + " wait"):0.0}-{T(m + " wait"):0.0} s (as built {Min("Front wait"):0.0}-{T("Front wait"):0.0} s)");
            }
            // the same machine: wind-up, charge, stop, the same with each setting (the dodge runs, that miss)
            float w0 = res["Front dodge 0"].WindS; bool same = true; string rows = ""; foreach (var m in new[] { "Front", "Back", "BackLonger" }) { var o = res[m + " dodge 0"]; rows += $" {m}: wind-up {o.WindS:0.00} s, {o.RanM:0.0} m in {o.ChargeS:0.00} s, turned {o.Turned:0.0};"; if (Mathf.Abs(o.WindS - w0) > 0.1f || o.Turned > 0.5f) same = false; if (o.RanM > 30f && Mathf.Abs(o.RanM / o.ChargeS - 12f) > 0.6f) same = false; }
            Check(same, "B5: it winds up, charges and turns as before:" + rows);
            // the look by night, with nobody shooting
            if (one && one.Clock != null)
            {
                one.Clock.Set(GE.Survival.One.DayClock.DayS(one.DaySettings.clock) * 0.97f); yield return Seconds(2f); var pl = rig.Host.Player; var fc = rig.Host.Camera; var spot = pl.transform.position;
                foreach (var m in new[] { ChargerWeak.Spot.Front, ChargerWeak.Spot.Back })
                {
                    ChargerWeak.Now = m; var f = Vector3.ProjectOnPlane(fc.transform.forward, Vector3.up).normalized; var br = SwarmBreaker.Make(OnGround(rig, spot.x + f.x * 18f, spot.z + f.z * 18f), -f); yield return Frames(3); br.Hit(0f, spot, false); float t = Time.time;
                    while (br && !(br.Now == SwarmBreaker.State.WindUp && br.Glow > 0.8f) && Time.time - t < 15f) yield return GateInput.LookAt(fc, br.BrowPoint, 1f, 2);
                    yield return BackShot($"night_{m}_wind_up_his_view", "FORCED: the clock set to night. Weak point " + ChargerWeak.Words + ". The wind-up, seen by him."); var p = br.transform.position; yield return BackShot($"night_{m}_wind_up_behind", "FORCED: the clock set to night. Weak point " + ChargerWeak.Words + ". The wind-up from behind it.", p - br.transform.forward * 8f + br.transform.right * 2f + Vector3.up * 1.8f, p + Vector3.up * 1f);
                    Object.Destroy(br.gameObject); yield return Seconds(0.5f);
                }
            }
            ChargerWeak.Now = ChargerWeak.Spot.Front; holdHealth = false;
        }
    }
}
