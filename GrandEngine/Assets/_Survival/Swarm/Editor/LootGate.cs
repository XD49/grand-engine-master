using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.One;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // LOOT-1 step 2 gate, batch: add -lootGate to the quiet start of the crash world (see EnemyGroundGate for the line). Off, machines leave what
    // they left before; on, parts lie on the snow with their light and are taken by walking there. -lootRed: the switch is never turned on.
    [InitializeOnLoad]
    public static partial class LootGate
    {
        static bool Arg(string a) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), a) >= 0;
        static readonly bool on = Arg("-lootGate"), red = Arg("-lootRed"); static readonly List<string> lines = new List<string>(); static int fails, frame = -1; static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        static LootGate() { if (on) EditorApplication.update += Step; }
        static void Say(string s) { lines.Add(s); Debug.Log("LOOTGATE " + s); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "ok     " : "FAILED ") + s); }
        static void Step()
        {
            if (!EditorApplication.isPlaying || Time.frameCount == frame) return; frame = Time.frameCount;
            try { if (stack.Count == 0) stack.Push(Run()); while (stack.Count > 0) { var top = stack.Peek(); if (!top.MoveNext()) { stack.Pop(); continue; } if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return; } End(fails == 0 ? 0 : 1); }
            catch (System.Exception e) { Say("EXCEPTION " + e); End(3); }
        }
        static void End(int code)
        {
            Say($"RESULT LOOT-1 gate{(red ? " (RED RUN)" : "")}: {(code == 0 ? "PASSED" : code == 1 ? $"{fails} FAILED" : "EXCEPTION")}"); EditorApplication.update -= Step;
            try { var to = Path.GetFullPath(Path.Combine(Application.dataPath, Arg("-signalShots") ? "../../reports/office/signals-1" : "../../reports/office/loot-1")); Directory.CreateDirectory(to); File.WriteAllLines(Path.Combine(to, stills ? "stills.txt" : red ? "gate_red.txt" : "gate.txt"), lines); } catch { }
            EditorApplication.Exit(code);
        }
        static ColdBody body; static OneRig one; static SwarmRig rig; static SwarmLife life; static LoopInventory inv;
        static IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) { if (body) { body.Warmth = 100f; body.Health = 100f; } yield return null; } }
        static readonly MethodInfo died = typeof(SwarmLife).GetMethod("OnDied", BindingFlags.NonPublic | BindingFlags.Instance);
        static void Die(Vector3 at) => died.Invoke(life, new object[] { SwarmRig.Max - 1, at }); // FORCED: the kill's own call, for a slot no machine is in
        static int Lie() => GroundDrops.I ? GroundDrops.I.All.Count : 0;

        static IEnumerator Run()
        {
            Say($"=== LOOT-1 gate, batch {Application.isBatchMode}"); float up = Time.realtimeSinceStartup;
            while (!rig || !life || !inv || inv.Inv == null || !one || one.Valley == null || !one.Valley.Player || one.Move == null)
            {
                if (Time.realtimeSinceStartup - up > 900f) { Check(false, "the crash world and its patrol came up (waited 900 s)"); yield break; }
                foreach (var r in Object.FindObjectsByType<SwarmRig>(FindObjectsSortMode.None)) if (r.name.Contains("CW-17 patrol") && r.FlowReady && r.Host != null && r.Host.Player) { rig = r; life = r.GetComponent<SwarmLife>(); }
                inv = Object.FindAnyObjectByType<LoopInventory>(); one = Object.FindAnyObjectByType<OneRig>(); yield return null;
            }
            body = Object.FindAnyObjectByType<ColdBody>(); yield return Wait(5f); var me = one.Valley.Player.transform; var gr = rig.Host.Ground;
            Vector3 Spot(float right, float ahead) { var p = me.position + me.right * right + me.forward * ahead; p.y = gr.SurfaceHeight(p.x, p.z); return p; }
            if (stills) { yield return Stills(); yield break; }
            if (Arg("-signalShots")) { yield return SignalShots(); yield break; } // SIGNALS-1, alone
            if (Arg("-lootPlay")) { GroundDrops.On = true; GroundDrops.Lay("wire", 1, Spot(0f, 8f), rig.Host, Vector3.zero); yield return Cost(); yield return PatrolShot(); yield break; } // these two alone
            var far = Spot(0f, 8f); const int N = 300;

            // OFF = today
            Check(!GroundDrops.On, "the switch is OFF by default"); int s0 = life.ScrapsDropped; Random.InitState(77); for (int i = 0; i < N; i++) Die(far); int off = life.ScrapsDropped - s0;
            Random.InitState(77); int want = 0; for (int i = 0; i < N; i++) { if (Random.value >= life.settings.scrapChance || want + s0 >= life.settings.scrapsMax) continue; want++; Random.Range(0f, 1f); float a = Random.value; Random.Range(0f, 1f); }
            Check(off == want && off > 20 && !GroundDrops.I, $"OFF = today: {N} forced kills leave {off} machine scraps, the count the old rule gives for the same draws ({want}), and nothing new is made");

            if (!red) GroundDrops.On = true; int s1 = life.ScrapsDropped; GroundDrops.S.mostLying = 200; for (int i = 0; i < N; i++) Die(far); yield return null;
            Check(Lie() > 50 && life.ScrapsDropped == s1, $"ON: {N} forced kills leave {Lie()} drops and {life.ScrapsDropped - s1} machine scraps"); if (!GroundDrops.I) { Check(false, "nothing was laid: the rest cannot be read"); yield break; }
            var kinds = new SortedDictionary<string, int>(); foreach (var d in GroundDrops.I.All) { kinds.TryGetValue(d.Item, out int k); kinds[d.Item] = k + 1; } Check(!kinds.ContainsKey("component"), "ON: no machine leaves a component"); Say("  what lies there: " + string.Join(", ", System.Linq.Enumerable.Select(kinds, k => $"{k.Value} {k.Key}")));
            yield return Wait(3f); int low = 0, lit = 0, right = 0; var table = Resources.Load<ItemTable>("ItemTable");
            foreach (var d in GroundDrops.I.All)
            {
                var p = d.Root.position; if (d.Down && Mathf.Abs(p.y - gr.SurfaceHeight(p.x, p.z)) < 0.01f) low++; if (d.Lamp.enabled && d.Glint.enabled) lit++;
                if (Rarities.Colour(table.Row(d.Item).rarity, out var c) && d.Lamp.color == c && d.Colour == c) right++;
            }
            int all = Lie(); Check(low == all, $"{low} of {all} lie on the snow after 3 s"); Check(lit == all && right == all, $"{lit} of {all} have their light on, {right} in the colour of their rarity");
            GroundDrops.S.mostLying = 40; for (int i = 0; i < 40; i++) Die(far); Check(Lie() <= 40, $"at most 40 lie about ({Lie()})");
            foreach (var d in GroundDrops.I.All) Object.Destroy(d.Root.gameObject); GroundDrops.I.All.Clear();

            // the charger (the patrol in play and the cost: LootGatePlay, below)
            foreach (var d in GroundDrops.I.All) Object.Destroy(d.Root.gameObject); GroundDrops.I.All.Clear();
            var br = SwarmBreaker.Make(Spot(0f, 14f), -me.forward); yield return null; yield return null; br.Hit(1e7f, br.transform.position, true); br.Hit(1e7f, br.transform.position, true);
            Check(br.Now == SwarmBreaker.State.Dead && Lie() == 1 && (GroundDrops.I.All[0].Item == "chip" || GroundDrops.I.All[0].Item == "lens"), $"the charger killed leaves {Lie()} thing: {(Lie() > 0 ? GroundDrops.I.All[0].Item : "nothing")}");
            foreach (var d in GroundDrops.I.All) Object.Destroy(d.Root.gameObject); GroundDrops.I.All.Clear();

            // taken by walking there
            int w0 = inv.Inv.CountOf("wire"); var w = GroundDrops.Lay("wire", 3, Spot(0f, 4f), rig.Host, Vector3.zero); yield return Wait(1.5f); Check(inv.Inv.CountOf("wire") == w0 && Lie() == 1, "wire 4 m away stays there");
            one.Move.Place(w.Root.position, 0f); yield return Wait(0.5f); Check(inv.Inv.CountOf("wire") == w0 + 3 && Lie() == 0, $"FORCED: he stands on it: wire in the pack {w0} to {inv.Inv.CountOf("wire")}, {Lie()} left lying");
            int put = 0; while (put < 500 && inv.Inv.Add("gate_filler_" + put, "x") >= 0) put++; var full = GroundDrops.Lay("lens", 1, me.position, rig.Host, Vector3.zero); yield return Wait(1.5f);
            Check(Lie() == 1 && inv.Inv.CountOf("lens") == 0, $"FORCED: the pack full ({put} fillers): the lens stays on the snow"); for (int i = 0; i < put; i++) inv.Inv.TakeFrom(System.Array.FindIndex(inv.Inv.Slots, s => s.Id == "gate_filler_" + i));
            yield return Wait(0.5f); Check(Lie() == 0 && inv.Inv.CountOf("lens") == 1, "room again: it is taken");
            yield return Cost(); yield return PatrolShot(); GroundDrops.On = false; int s2 = life.ScrapsDropped, l2 = GroundDrops.I.Laid; for (int i = 0; i < N; i++) Die(far);
            Check(GroundDrops.I.Laid == l2, "OFF again: no more parts");
        }
    }
}
