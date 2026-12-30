using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // HARM-1 in a running game (Lead 12-30): the gun's own hits (a bullet, a blast, an axe blow) on a machine and on a charger, harm.materials
    // OFF and then ON; the damage must be the same to the bit, as every share is 1 today. Batch:
    //   Unity -batchmode -nographics -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.HarmGate -logFile <log>
    public static partial class SwarmGate
    {
        public static void HarmGate()
        {
            SwarmTools.Make(); EditorSceneManager.OpenScene(SwarmTools.ScenePath);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunHarm()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator RunHarm()
        {
            float t = Time.time; SwarmRig rig = null; LoopGun gun = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || Time.time - t < 3f)
            { if (Time.time - t > 120f) { Check(false, "H0: the playground never got ready"); yield break; } yield return null; }
            holdHealth = true; var pl = rig.Host.Player.transform; var slp = Object.FindAnyObjectByType<SwarmSleeper>(); if (slp) slp.enabled = false;
            var land = typeof(LoopGun).GetMethod("Land", BindingFlags.Instance | BindingFlags.NonPublic); var blow = typeof(LoopGun).GetMethod("Blow", BindingFlags.Instance | BindingFlags.NonPublic);
            if (land == null || blow == null) { Check(false, "H0: the gun's Land or Blow is gone"); yield break; }
            bool was = GE.Survival.Items.Harm.On; var got = new Dictionary<string, float>[2];
            for (int m = 0; m < 2; m++)
            {
                GE.Survival.Items.Harm.On = m == 1; var d = got[m] = new Dictionary<string, float>(); rig.Clear(); yield return Frames(3);
                var fwd = pl.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
                var mAt = OnGround(rig, pl.position.x + fwd.x * 6f + side.x * 6f, pl.position.z + fwd.z * 6f + side.z * 6f);
                var bAt = OnGround(rig, pl.position.x + fwd.x * 6f - side.x * 9f, pl.position.z + fwd.z * 6f - side.z * 9f);
                int k = rig.Spawn(mAt, 0f); var br = SwarmBreaker.Make(bAt, -fwd); float wt = Time.time;
                while (!rig.HasCollider(k) && Time.time - wt < 5f) yield return null;
                IHit mh = null; Collider mc = null; foreach (var c in rig.GetComponentsInChildren<Collider>()) if (c.name != "eye" && SwarmRig.AgentOf(c) == k) { mc = c; mh = c.GetComponentInParent<IHit>(); break; }
                yield return Frames(2); IHit bh = br; if (mh == null || !br) { Check(false, $"H{m + 1}: no machine collider ({mh != null}) or charger ({(bool)br})"); continue; }
                float dmg = Mathf.Max(1f, rig.settings.hp) * 0.1f;
                foreach (var (name, h, c, cur) in new (string, IHit, Collider, System.Func<float>)[] { ("machine", mh, mc, () => rig.Hp[k]), ("charger", bh, null, () => br.Hp) })
                {
                    var p = name == "machine" ? rig.Pos[k] + Vector3.up * 0.5f : br.transform.position + Vector3.up * 0.6f;
                    gun.SetFrame(GunFrame.Pistol, true); float h0 = cur(); land.Invoke(gun, new object[] { h, c, p, Vector3.up, 0, dmg, 0 }); d[name + " bullet"] = h0 - cur();
                    h0 = cur(); blow.Invoke(gun, new object[] { p, 1.2f, dmg, false, 1f, null, -1 }); d[name + " blast"] = h0 - cur();
                    gun.SetFrame(GunFrame.Axe, true); h0 = cur(); land.Invoke(gun, new object[] { h, c, p, Vector3.up, 0, dmg, 0 }); d[name + " axe"] = h0 - cur();
                    gun.SetFrame(GunFrame.Pistol, true); yield return Frames(2);
                }
                Log($"H{m + 1}: harm.materials {(m == 1 ? "ON" : "OFF")}, hit {dmg:R}: " + string.Join(", ", System.Linq.Enumerable.Select(d, e => $"{e.Key} {e.Value:R}")));
                rig.Clear(); if (br) Object.Destroy(br.gameObject); yield return Frames(3);
            }
            GE.Survival.Items.Harm.On = was; holdHealth = false;
            if (got[0] == null || got[1] == null) yield break;
            int same = 0, n = 0; string diff = ""; foreach (var e in got[0]) { n++; if (got[1].TryGetValue(e.Key, out float v) && v == e.Value && e.Value > 0f) same++; else diff += $" {e.Key} {e.Value:R}/{(got[1].TryGetValue(e.Key, out float w) ? w.ToString("R") : "none")}"; }
            Check(n == 6 && same == 6, $"H3: off and on the same to the bit, and each hit did harm: {same} of {n}{diff}");
        }
    }
}
