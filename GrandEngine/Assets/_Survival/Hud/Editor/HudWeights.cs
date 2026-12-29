using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // WEIGHTS-1: what each wood and stone piece is drawn as in the play world, its volume, the mass it has now, and how long it burns.
    // It only reads; no mass is changed.
    public static partial class HudGate
    {
        public static void Weights()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("weights.txt", RunWeights());
        }

        static IEnumerator RunWeights()
        {
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(5);
            keepWell = true;
            var rules = HaulRules.Live;
            float fatS = rules.fatStick, fatK = rules.fatKindling;
            Log($"SizeLook wood x{SizeLook.Wood}, rock x{SizeLook.Rock}; sheet: stick x{fatS}, kindling x{fatK}, stone x{rules.fatStone}; burn speed {Wood.W.Set.burnSpeed}, wood lasts x{Wood.W.Set.fuelLastsMul}");
            var rod = Tool(PrimitiveType.Cylinder);
            float rodV = SignedVolume(rod);
            Log($"the drawn rod's mesh holds {rodV:0.0000} against {Mathf.PI * 0.25f * 2f:0.0000} of a true round one");
            var kinds = WoodFire.Kinds.Select(k => (k.kind, k.cm, k.len)).ToList();
            kinds.Add(("stick", 2.5f, 1f));
            kinds.Add(("stick", 3f, 0.9f));
            foreach (float fat in new[] { 1f, 1.6f })
            {
                rules.fatStick = fat;
                rules.fatKindling = fat;
                yield return Wait(2);
                foreach (var k in kinds)
                {
                    var p = Wood.W.MakeOf(k.kind, k.cm, k.len, 0f, Vector3.zero, Vector3.right * k.len);
                    float r = WoodFireRig.VisR(p);
                    Line($"WOOD x{fat} {k.kind}", $"{k.cm} cm x {k.len} m", $"drawn {r * 200f:0.0} cm thick", rodV * r * r * 4f * k.len * 0.5f * 1000f, p.Kg);
                }
                var b = Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).FirstOrDefault(m => m.name.StartsWith("Kindling bundle"));
                if (b) Log($"  a kindling bundle in the world: scale {b.transform.lossyScale}, rods and their core together {Union(b.sharedMesh, b.transform.lossyScale) * 1000f:0.00} l");
                Things(fat);
            }
            var stone = WoodFireRig.StoneShape();
            float fill = SignedVolume(stone) / (stone.bounds.size.x * stone.bounds.size.y * stone.bounds.size.z);
            Log($"the hauled rock's model {stone.name} fills {fill:0.000} of its box (the mass rule counts {Mathf.PI / 6f:0.000})");
            foreach (var k in new[] { ("rock", 24.5f, 0.3f), ("ore", 20f, 0.24f) })
            {
                var p = Wood.W.MakeOf(k.Item1, k.Item2, k.Item3, 0f, Vector3.zero, Vector3.right * k.Item3);
                Line("HAULED " + k.Item1, $"{k.Item2} cm x {k.Item3} m", "drawn the same", fill * k.Item2 * k.Item2 * 1e-4f * k.Item3 * 1000f, p.Kg);
            }
            rules.fatStick = fatS;
            rules.fatKindling = fatK;
            yield return Wait(1);
            Log("BURN: dry, no wind; four side by side touching, and one alone; all lit at once; no snow");
            foreach (var v in new[] { ("today 2 cm", 2f, 1f), ("2 cm, kg x2.56", 2f, 2.56f), ("3.2 cm, kg follows", 3.2f, 1f), ("2 cm, kg of what is drawn", 2f, 10.24f), ("6.4 cm, kg follows", 6.4f, 1f), ("4 cm, kg follows", 4f, 1f) })
                foreach (int n in new[] { 4, 1 })
                    Burns(v.Item1, v.Item2, v.Item3, n);
            keepWell = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        static void Things(float fat)
        {
            var rig = Object.FindAnyObjectByType<ItemsRig>();
            var at = new Vector3(0f, -9000f, 0f);
            foreach (string id in new[] { "cobble", "flake", "twigs", "charred_bark", "boughs", "edge_rock", "boulder", "reeds", "grass" })
            {
                int i = rig.Table.rows.FindIndex(r => r.id == id);
                if (i < 0) continue;
                var row = rig.Table.rows[i];
                var go = ItemShapes.Make(row, new PlacedItem { Row = i, Id = id, Tree = Vector2.zero, HasTree = false }, 0f, at);
                float sum = 0f;
                int parts = 0;
                foreach (var m in go.GetComponentsInChildren<MeshFilter>())
                {
                    sum += Mathf.Abs(SignedVolume(m.sharedMesh) * m.transform.localToWorldMatrix.determinant);
                    parts++;
                }
                Line($"THING x{fat} {id}", $"{row.size.x} x {row.size.y} x {row.size.z} m", $"{parts} parts, scale {go.transform.localScale}, carry {row.carry}, gives {row.gives}", sum * 1000f, ItemShapes.MassKg(row));
                Object.Destroy(go);
            }
        }
        static void Line(string what, string sim, string drawn, float litres, float kg) =>
            Log($"{what} | {sim} | {drawn} | {litres:0.000} l | {kg:0.000} kg | {(litres > 0f ? kg / litres * 1000f : 0f):0} kg/m3 as drawn");

        static Mesh Tool(PrimitiveType t)
        {
            var go = GameObject.CreatePrimitive(t);
            var m = go.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(go);
            return m;
        }
        static float SignedVolume(Mesh m)
        {
            var v = m.vertices;
            var t = m.triangles;
            var c = m.bounds.center;
            double sum = 0;
            for (int i = 0; i < t.Length; i += 3) sum += Vector3.Dot(v[t[i]] - c, Vector3.Cross(v[t[i + 1]] - c, v[t[i + 2]] - c)) / 6f;
            return Mathf.Abs((float)sum);
        }
        // the rods overlap each other and the round core drawn with them: their cross-section counted on a fine grid (r = 1 core)
        static float Union(Mesh m, Vector3 scale)
        {
            var tris = m.triangles;
            var v = m.vertices;
            var flat = new List<(Vector2 a, Vector2 b, Vector2 c)>();
            for (int i = 0; i < tris.Length; i += 3)
            {
                Vector3 a = v[tris[i]], b = v[tris[i + 1]], c = v[tris[i + 2]];
                // the ends of the rods, seen from the end
                if (Mathf.Abs(a.z - b.z) < 1e-4f && Mathf.Abs(b.z - c.z) < 1e-4f && a.z > 0f) flat.Add((a, b, c));
            }
            int n = 400, hit = 0;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var p = new Vector2((x + 0.5f) / n - 0.5f, (y + 0.5f) / n - 0.5f) * 3f;
                    if (p.sqrMagnitude <= 1f || flat.Any(f => In(p, f.a, f.b, f.c))) hit++;
                }
            return hit * 9f / (n * n) * scale.x * scale.y * scale.z;
        }
        static bool In(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float S(Vector2 q, Vector2 u, Vector2 w) => (q.x - w.x) * (u.y - w.y) - (u.x - w.x) * (q.y - w.y);
            float d1 = S(p, a, b), d2 = S(p, b, c), d3 = S(p, c, a);
            return !((d1 < 0f || d2 < 0f || d3 < 0f) && (d1 > 0f || d2 > 0f || d3 > 0f));
        }

        static void Burns(string name, float cm, float times, int n)
        {
            var w = new WoodFire(Wood.W.Set);
            var ps = new List<WoodPiece>();
            for (int k = 0; k < n; k++)
            {
                var p = w.MakeOf("stick", cm, 0.7f, 0f, Vector3.zero, Vector3.right * 0.7f);
                // side by side, touching as drawn
                float gap = 2f * p.R * SizeLook.Wood + 2f * (WoodFire.ExtraR != null ? WoodFire.ExtraR(p) : 0f);
                p.A += Vector3.forward * gap * k;
                p.B += Vector3.forward * gap * k;
                for (int i = 0; i < p.S.Length; i++)
                {
                    var s = p.S[i];
                    s.Kg *= times;
                    s.Kg0 *= times;
                    s.S = SegState.Burning;
                    s.Heat = 1f;
                    s.Charred = true;
                    p.S[i] = s;
                }
                p.Layout();
                w.Pieces.Add(p);
                ps.Add(p);
            }
            float kg = ps.Sum(p => p.Kg), t = 0f, flame = 0f, kj = 0f, top = 0f, left = 0f;
            float dt = 0.1f;
            while (t < 40000f && ps.Any(p => p.AnyHot))
            {
                w.Step(dt, Vector2.up, 0f);
                t += dt;
                float kw = ps.Sum(p => p.S.Sum(s => s.Kw));
                kj += kw * dt;
                top = Mathf.Max(top, kw);
                if (ps.Any(p => p.S.Any(s => s.S == SegState.Burning))) flame = t;
            }
            left = ps.Sum(p => p.Kg);
            Log($"BURN {name} | {n} | {kg / n:0.000} kg each | flame {flame:0} s | hot {t:0} s | top {top / n:0.0} kW each | heat {kj / n:0} kJ each | wood left {left / Mathf.Max(1e-5f, kg):0.00}");
        }
    }
}
