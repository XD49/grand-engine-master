using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // HARM-2 in a running game (Lead 12-30, "the same running-game check as harm-1, on a wall"): harm.materials OFF and then ON, every share 1,
    // so each must be the same to the bit:
    //   the axe's blow (now named "cut") on a machine and on a charger;
    //   gnawing (named "crush") on the playground's wall row: the damage of the first gnawing frame (a fixed frame of 0.02 s);
    //   the cascade ("crush") through SwarmLife's own cascade, on a grid wall piece (plank) resting on a broken one;
    //   the charger's smash ("crush", still a sure break) on a grid wall piece (plank) in front of the row.
    // Batch: Unity -batchmode -nographics -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.HarmWallGate -logFile <log>
    public static partial class SwarmGate
    {
        public static void HarmWallGate()
        {
            SwarmTools.Make(); EditorSceneManager.OpenScene(SwarmTools.ScenePath);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunHarmWall()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static GridWall Piece(Vector3 at, int level, bool above)
        {
            var w = GridWall.Make(null, at + Vector3.up * (level * GridWall.LevelH), 0f, null, null, null);
            w.Level = level; w.Shape(new bool[4], above); return w;
        }

        static IEnumerator RunHarmWall()
        {
            float t = Time.time; SwarmRig rig = null; LoopGun gun = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || Time.time - t < 3f)
            { if (Time.time - t > 120f) { Check(false, "W0: the playground never got ready"); yield break; } yield return null; }
            holdHealth = true; var pl = rig.Host.Player; var life = rig.GetComponent<SwarmLife>(); var slp = Object.FindAnyObjectByType<SwarmSleeper>(); if (slp) slp.enabled = false;
            var land = typeof(LoopGun).GetMethod("Land", BindingFlags.Instance | BindingFlags.NonPublic);
            var breakAbove = typeof(SwarmLife).GetMethod("BreakAbove", BindingFlags.Instance | BindingFlags.NonPublic);
            if (land == null || breakAbove == null || life == null) { Check(false, $"W0: the gun's Land ({land != null}), SwarmLife ({life != null}) or its BreakAbove ({breakAbove != null}) is gone"); yield break; }
            bool was = GE.Survival.Items.Harm.On; var got = new Dictionary<string, float>[2]; float climb0 = rig.settings.climbWallM; var openB = rig.Blocked;
            for (int m = 0; m < 2; m++)
            {
                GE.Survival.Items.Harm.On = m == 1; var d = got[m] = new Dictionary<string, float>(); rig.Clear(); MendWalls(); yield return Frames(3);

                // 1. the axe on a machine and a charger
                var plt = pl.transform; var fwd = plt.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
                int k = rig.Spawn(OnGround(rig, plt.position.x + fwd.x * 6f + side.x * 6f, plt.position.z + fwd.z * 6f + side.z * 6f), 0f);
                var br = SwarmBreaker.Make(OnGround(rig, plt.position.x + fwd.x * 6f - side.x * 9f, plt.position.z + fwd.z * 6f - side.z * 9f), -fwd); float wt = Time.time;
                while (!rig.HasCollider(k) && Time.time - wt < 5f) yield return null;
                IHit mh = null; Collider mc = null; foreach (var c in rig.GetComponentsInChildren<Collider>()) if (c.name != "eye" && SwarmRig.AgentOf(c) == k) { mc = c; mh = c.GetComponentInParent<IHit>(); break; }
                yield return Frames(2);
                if (mh == null || !br) { Check(false, $"W{m + 1}: no machine collider ({mh != null}) or charger ({(bool)br})"); continue; }
                float dmg = Mathf.Max(1f, rig.settings.hp) * 0.1f; gun.SetFrame(GunFrame.Axe, true);
                float h0 = rig.Hp[k]; land.Invoke(gun, new object[] { mh, mc, rig.Pos[k] + Vector3.up * 0.5f, Vector3.up, 0, dmg, 0 }); d["machine cut"] = h0 - rig.Hp[k];
                h0 = br.Hp; land.Invoke(gun, new object[] { (IHit)br, null, br.transform.position + Vector3.up * 0.6f, Vector3.up, 0, dmg, 0 }); d["charger cut"] = h0 - br.Hp;
                gun.SetFrame(GunFrame.Pistol, true); rig.Clear(); Object.Destroy(br.gameObject); yield return Frames(3);

                // 2. gnawing: the row closed at its ends and too high to climb (as the swarm gate's step 5), one machine, a fixed frame
                var start = OnGround(rig, 0f, -8f); pl.Place(start + Vector3.up * 0.1f, 180f); yield return Frames(5);
                rig.Blocked = (x, z) => (Mathf.Abs(x) > 19.6f && z > -16.6f && z < -15.4f) || (openB != null && openB(x, z)); rig.ReadGround(); rig.settings.climbWallM = 0f;
                var cells = Object.FindObjectsByType<SwarmWallCell>(FindObjectsSortMode.None); var hp = new float[cells.Length];
                Time.captureDeltaTime = 0.02f; yield return Frames(2);
                int g0 = life.Gnaws; rig.Spawn(OnGround(rig, 0f, -30f), 0f); float tg = Time.time; float gnaw = -1f;
                while (Time.time - tg < 30f)
                {
                    for (int i = 0; i < cells.Length; i++) hp[i] = cells[i].hp;
                    yield return null;
                    if (life.Gnaws > g0) { gnaw = 0f; for (int i = 0; i < cells.Length; i++) gnaw += hp[i] - cells[i].hp; break; }
                }
                Time.captureDeltaTime = 0f; rig.settings.climbWallM = climb0; rig.Blocked = openB; rig.ReadGround();
                d["gnaw (the row)"] = gnaw; d["gnaw frames"] = life.Gnaws - g0;
                rig.Clear(); MendWalls(); yield return Frames(3);

                // 3. the cascade on plank: a grid wall piece on a broken one, through SwarmLife's own cascade
                var spot = OnGround(rig, -12f, -4f); var low = Piece(spot, 0, true); var top = Piece(spot, 1, false); yield return Frames(3);
                low.Damage(1e6f); breakAbove.Invoke(life, new object[] { low, low.Mid }); yield return Frames(2);
                d["cascade (plank)"] = top.DamageTaken; d["cascade broke it"] = top.Stage >= 3 ? 1f : 0f;
                Object.Destroy(low.gameObject); Object.Destroy(top.gameObject); yield return Frames(2);

                // 4. the smash on plank: a grid wall piece in front of a row cell, him behind the row (as the swarm gate's D3)
                IBreakCell cell = null; foreach (var c in BreakCells.All) if (c is SwarmWallCell && c.Blocking && Mathf.Abs(c.Bounds.center.x - 6f) < 3f) { cell = c; break; }
                float wx = cell != null ? cell.Bounds.center.x : 6f, wz = cell != null ? cell.Bounds.center.z : -16f;
                var plank = Piece(OnGround(rig, wx, wz + 1.2f), 0, false); pl.Place(OnGround(rig, wx, wz - 5f) + Vector3.up * 0.1f, 0f); yield return Frames(3);
                br = SwarmBreaker.Make(OnGround(rig, wx, wz + 18f), Vector3.back); yield return null; yield return null;
                { const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public; var ty = typeof(SwarmBreaker); // a charge along the row's way, no wind-up (as EnemyGroundGate.Launch): left to hunt him it never charged in 25 s
                  ty.GetField("yaw", Any).SetValue(br, 180f); ty.GetMethod("Go", Any).Invoke(br, new object[] { SwarmBreaker.State.Charge }); }
                t = Time.time;
                while (br && br.Smashed == 0 && Time.time - t < 25f) yield return null;
                yield return Frames(2);
                d["smash (plank)"] = plank.DamageTaken; d["smash broke it"] = plank.Stage >= 3 ? 1f : 0f;
                Log($"W{m + 1}: the charger smashed {(br ? br.Smashed : -1)} cell(s); the plank piece {(plank.Stage >= 3 ? "broke" : "STANDS")}");
                if (br) Object.Destroy(br.gameObject); Object.Destroy(plank.gameObject); rig.Clear(); MendWalls(); yield return Frames(3);

                Log($"W{m + 1}: harm.materials {(m == 1 ? "ON" : "OFF")}: " + string.Join(", ", System.Linq.Enumerable.Select(d, e => $"{e.Key} {e.Value:R}")));
            }
            GE.Survival.Items.Harm.On = was; holdHealth = false; Time.captureDeltaTime = 0f;
            if (got[0] == null || got[1] == null) yield break;
            int same = 0, n = 0; string diff = "";
            foreach (var e in got[0]) { n++; if (got[1].TryGetValue(e.Key, out float v) && v == e.Value && e.Value > 0f) same++; else diff += $" {e.Key} {e.Value:R}/{(got[1].TryGetValue(e.Key, out float v2) ? v2.ToString("R") : "-")}"; }
            Check(n == 8 && same == 8, $"W3: off and on the same to the bit, and each did harm: {same} of {n}{diff}");
        }
    }
}
