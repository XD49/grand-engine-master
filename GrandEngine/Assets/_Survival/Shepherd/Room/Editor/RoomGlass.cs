using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // The lamp beside the glass (shepherd.lamp_off_port, the director 3 Jan: "make sure it is not too obvious.. make it natural"). The cowl is off. Each mood from his own view and from beside, before and after; then a 2 minute fight on the same way both times: how much of the glass the lamp and its neck hide from his eyes
    static partial class RoomGate
    {
        static IEnumerator Twenty()
        {
            float had = N.lampOffPort; int lampHit = 0; RaycastHit[] hits = new RaycastHit[64]; CraneBody C = F.Crane; Renderer glass = null; var half = new float[2]; var any = new float[2]; var longest = new float[2]; /* ROOM_GLASS=fight: no moods */ bool moods = Environment.GetEnvironmentVariable("ROOM_GLASS") != "fight";
            void Bare() { Q.HitShepherd(0, R.Me, "shepherd_hood", 99999f); C = F.Crane; C.Broke("shepherd_hood", R.Me); Q.Search.Stop(); /* a lost plate gives him away: not here */ glass = C.GetComponentsInChildren<Renderer>(true).First(r => r.name == "Brain_Glass"); }
            // of 9 places on the glass as he sees it, those with the lamp or its neck before them, and those with other iron
            (float lamp, float iron) Hidden()
            {
                var eye = Camera.main.transform; var mid = glass.bounds.center; float r = 0.2f; int l = 0, o = 0; for (int i = 0; i < 9; i++) { var p = i == 8 ? mid : mid + (eye.right * Mathf.Cos(i * Mathf.PI / 4f) + eye.up * Mathf.Sin(i * Mathf.PI / 4f)) * r; var d = p - eye.position; int k = Physics.RaycastNonAlloc(eye.position, d.normalized, hits, d.magnitude - 0.25f, ~0, QueryTriggerInteraction.Ignore); bool lamp = false, iron = false; for (int j = 0; j < k; j++) { var c = hits[j].collider; if (!c.transform.IsChildOf(C.transform)) continue; var q = c.GetComponentInParent<CranePart>(); if ((q && q.Id == "shepherd_lamp") || c.name.StartsWith("Lamp_")) lamp = true; else if (q && !q.Canister) iron = true; } var h = Q.LampHead; for (int j = 0; j < 4 && !lamp; j++) if (LampHead.Apart(eye.position, p, C.Swing.JointAt(j), C.Swing.JointAt(j + 1), out _) < 0.13f) lamp = true; /* the neck itself has no body to hit */ if (lamp) { l++; lampHit++; } if (iron) o++; }
                return (l / 9f, o / 9f);
            }
            IEnumerator Go(float s, Func<bool> stop = null) { float t = Time.time + s; while (Time.time < t && !(stop != null && stop())) { C = F.Crane; KeepOn(); Fit(); Aim(C.PortAt); yield return null; } }
            IEnumerator Both(string name) { for (int i = 0; i < 12; i++) { KeepOn(); Aim(C.PortAt); yield return null; } var h = Hidden(); Debug.Log($"ROOMGATE still {name}: mood {Q.Mood.Kind}, the lamp hides {h.lamp * 100f:0} % of the glass, other iron {h.iron * 100f:0} %; its head {Q.LampHead.Joint(4)}, side {Q.LampHead.Side}"); yield return Pic(name + "_his_view"); yield return Look(name, By(-6.5f, 4.2f, 8.5f), By(0f, 4.2f, 1f)); }
            for (int v = 0; v < 2 && moods; v++)
            {
                N.lampOffPort = v; string a = v == 0 ? "k_before_" : "k_after_"; R.GateHidden = true; yield return Fresh(-R.Forward * 14f, v == 0 ? "its moods with the cowl off, as before" : "the same with the lamp beside the glass"); Bare(); Front(12f); Q.Path.Stand(99f); yield return Go(8f, () => Q.State == ShepherdState.Looks && Q.LampUp > 0.95f); yield return Go(4f); yield return Go(6f, () => Q.Mood.Kind == LampMood.Searching && Q.Mood.Stares && Q.Mood.S > 2.5f); yield return Both(a + "1_searching");
                R.GateHidden = false; yield return Go(20f, () => Q.Mood.Kind == LampMood.Curious); yield return Go(3f, () => Q.LampHead.Tilt > N.lampCuriousTiltDeg * 0.9f); yield return Both(a + "2_curious"); yield return Go(12f, () => Q.Mood.Kind == LampMood.Watch && Q.State == ShepherdState.Stands); yield return Go(2f); yield return Both(a + "3_watch");
                for (float t = Time.time + 20f; Time.time < t && Q.Mood.Kind != LampMood.Angry;) { Q.HitShepherd(0, R.Me, "shepherd_head", 14f); yield return Go(0.3f); } Check(Q.Mood.Kind == LampMood.Angry, "a round in it: it is angry"); yield return Go(N.lampAngryRearS * 0.95f - 0.4f); yield return Both(a + "4_angry_rears"); yield return Go(2f); yield return Both(a + "5_angry_stares");
            }
            foreach (bool near in new[] { false, true }) for (int v = 0; v < 2; v++)
            {
                float far = near ? 5.5f : 10f, more = near ? 1.5f : 2f, round = near ? 60f : 35f; half[v] = any[v] = longest[v] = 0f; N.lampOffPort = v; R.GateHidden = false; yield return Fresh(-R.Forward * 14f, v == 0 ? "2 minutes of fight, as before" : "2 minutes of fight, the lamp beside the glass"); Front(10f); yield return Go(40f, () => Q.State == ShepherdState.Stands && Q.LampUp > 0.95f); Bare(); yield return Go(3f); var w0 = Flat3(Q.BodyFace); float t0 = Time.time, from = t0; var by = new float[4]; var of = new float[4]; float run = 0f, hid = 0f, all = 0f, iron = 0f, free = 9f, fast = 0f, off = 0f; int shots = 0, sides = 0, side = 0; var was = Q.LampHead.Joint(4);
                string dir = Path.Combine(outDir, (near ? "near_" : "far_") + (v == 0 ? "glass_before" : "glass_after")); var eyes = new WalkFilm(dir + "_eyes") { Soft = 1000f, Fov = Camera.main.fieldOfView }; var beside = new WalkFilm(dir + "_side") { Fov = 38f }; bool film = true; int states = 0; var st = Q.State;
                while (Time.time - t0 < 120f && !Q.Life.Dead)
                {
                    float t = Time.time - t0, dt = Time.deltaTime; KeepOn(); Fit(); var p = Q.At + Quaternion.Euler(0f, round * Mathf.Sin(t * 0.25f), 0f) * w0 * (far + more * Mathf.Sin(t * 0.4f)); p.y = R.T.Ground.SurfaceHeight(p.x, p.z); R.One.Move.Place(p, Quaternion.LookRotation(Flat3(Q.At - p)).eulerAngles.y); Aim(C.PortAt); if (t > shots * 15f + 5f) { shots++; Q.HitShepherd(0, R.Me, "shepherd_head", 14f); }
                    yield return null; if (film) { var c = Camera.main.transform; eyes.Tick(c.position, c.position + c.forward * 10f); beside.Tick(By(-9.5f, 3.4f, 8.5f), By(0f, 4.4f, 1f)); if (t > 40f) { film = false; eyes.End(); beside.End(); } }
                    if (Q.State != st) { st = Q.State; states++; } if (Q.LampUp < 1f) { was = Q.LampHead.Joint(4); continue; } var h = Hidden(); int m = (int)Q.Mood.Kind; of[m] += dt; all += dt; hid += h.lamp * dt; iron += h.iron * dt; if (h.lamp > 0f) any[v] += dt; if (h.lamp >= 0.5f) { half[v] += dt; by[m] += dt; run += dt; longest[v] = Mathf.Max(longest[v], run); } else run = 0f; free = Mathf.Min(free, C.Swing.Free()); fast = Mathf.Max(fast, (Q.LampHead.Joint(4) - was).magnitude / Mathf.Max(0.005f, dt)); was = Q.LampHead.Joint(4); off = Mathf.Max(off, Vector3.Angle(C.Swing.Looks, R.Me + Vector3.up * 1.1f - C.PlaceOf("shepherd_lamp"))); if (Q.LampHead.Side != side) { side = Q.LampHead.Side; sides++; }
                }
                if (film) { eyes.End(); beside.End(); } all = Mathf.Max(0.01f, all); half[v] /= all; any[v] /= all; string M(int k) => of[k] > 0f ? $"{by[k] / of[k] * 100f:0} % of {of[k]:0} s" : "never"; Debug.Log($"ROOMGATE measured, {far - more:0} to {far + more:0} m off it, {round:0} degrees to each side, {(v == 0 ? "BEFORE" : "AFTER")}: {all:0} s with the neck up of {Time.time - t0:0} s, {states} changes of state; the lamp hides half the glass or more {half[v] * 100f:0.0} % of the time (watch {M(0)}, searching {M(1)}, curious {M(2)}, angry {M(3)}), any of it {any[v] * 100f:0.0} %, on average {hid / all * 100f:0.0} % of it; its longest {longest[v]:0.0} s; its other iron hides {iron / all * 100f:0.0} %; the head moves {fast:0.0} m/s at most, {free * 100f:0} cm from the iron at the least, {off:0} degrees off him at most, sides taken {sides}");
                if (v == 1) { Check(free > -0.05f, "the lamp keeps out of its own iron"); Check(half[1] < 0.05f, $"the lamp hides the glass {half[1] * 100f:0.0} % of the time"); Check(longest[1] <= 1.5f, $"never for longer than {longest[1]:0.0} s"); Check(half[1] <= half[0], "no more than before"); }
            }
            Check(lampHit > 0, "the count can see the lamp at all"); N.lampOffPort = had;
        }
    }
}
