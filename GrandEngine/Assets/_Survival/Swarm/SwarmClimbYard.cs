using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-CLIMB-1 step 1, the swarm playground: four test buildings (a 3 m wall, a 6 m wall, a 3 m wall with a lip all round, a small hut with a flush roof) and their panel (Alt+T, on the left).
    // Nothing is built until the switch or a button is pressed: the playground is as it was.
    public sealed class SwarmClimbYard : MonoBehaviour
    {
        public const float PieceM = 1.5f, ThickM = 0.3f, LipOutM = 0.8f, YardZ = -42f; public const int SendN = 12;
        public static readonly string[] Names = { "3 m wall", "6 m wall", "3 m, a lip", "hut" };
        static readonly float[] X = { -34f, -12f, 12f, 34f }; static readonly int[] Side = { 11, 11, 11, 5 }; static readonly int[] High = { 2, 4, 2, 2 };
        public readonly List<SwarmWallCell>[] Pieces = { new List<SwarmWallCell>(), new List<SwarmWallCell>(), new List<SwarmWallCell>(), new List<SwarmWallCell>() };
        SwarmRig rig; SwarmPlay play; Transform root; GUIStyle st; public bool Built => root; public int At { get; private set; } = -1;
        void Awake() { rig = GetComponent<SwarmRig>(); play = GetComponent<SwarmPlay>(); }
        public static float TopM(int i) => High[i] * PieceM;
        public Vector3 Middle(int i) { var p = new Vector3(X[i] + 0.5f, 0f, YardZ + 0.5f); p.y = rig.Host.Ground.SurfaceHeight(p.x, p.z); return p; }
        public float HalfM(int i) => Side[i] * 0.5f;
        public void Build()
        {
            if (root || !(rig.Host is SwarmHost)) return; root = new GameObject("climb yard (SWARM-CLIMB-1 test)").transform; root.SetParent(transform, false);
            var wood = Mat(new Color(0.36f, 0.30f, 0.23f)); var top = Mat(new Color(0.25f, 0.27f, 0.30f));
            for (int i = 0; i < X.Length; i++)
            {
                var m = Middle(i); int h = Side[i] / 2; float out1 = h + ThickM * 0.5f;
                for (int a = -h; a <= h; a++) for (int s = 0; s < 4; s++)
                    {
                        if (s >= 2 && Mathf.Abs(a) == h) continue; bool alongX = s < 2; float off = s % 2 == 0 ? -h : h; // a corner's piece belongs to the north and the south side
                        for (int y = 0; y < High[i]; y++) Pieces[i].Add(Cube($"{Names[i]} {s} {a} {y}", m + new Vector3(alongX ? a : off, (y + 0.5f) * PieceM, alongX ? off : a), new Vector3(alongX ? 0.98f : ThickM, PieceM, alongX ? ThickM : 0.98f), wood).AddComponent<SwarmWallCell>());
                    }
                float t = TopM(i);
                if (i == 2) for (int s = 0; s < 4; s++) { float w = out1 + LipOutM, mid = out1 + LipOutM * 0.5f; bool ax = s < 2; float sg = s % 2 == 0 ? -1f : 1f; Cube($"lip {s}", m + new Vector3(ax ? 0f : sg * mid, t - 0.1f, ax ? sg * mid : 0f), new Vector3(ax ? w * 2f : LipOutM, 0.2f, ax ? LipOutM : w * 2f), top); }
                if (i == 3) Cube("roof", m + Vector3.up * (t + 0.1f), new Vector3((h + 0.5f) * 2f, 0.2f, out1 * 2f), top);
            }
            BreakCells.Changed();
        }
        static Material Mat(Color c) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f); return m; }
        GameObject Cube(string n, Vector3 at, Vector3 size, Material mat) { var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = n; go.transform.SetParent(root, false); go.transform.position = at; go.transform.localScale = size; go.GetComponent<MeshRenderer>().sharedMaterial = mat; return go; }
        // he stands in the middle of it, its walls whole again
        public void StandIn(int i) { Build(); if (!root) return; Mend(); At = i; rig.Host.Player.Place(Middle(i) + Vector3.up * 0.1f, 180f); }
        public void Mend() { foreach (var l in Pieces) foreach (var p in l) if (p) p.Mend(); }
        public int Send(int n) { var me = rig.Host.Player.transform.position; var at = new Vector3(me.x, 0f, Mathf.Max(me.z - 24f, YardZ - 24f)); at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z); return rig.SpawnGroup(at, me - at, n, SwarmRig.Shape.Clump); }

        void OnGUI()
        {
            if (!rig || !play || !play.Tune) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15 }; var S = rig.settings; float w = 430f, x = 20f, y = 60f;
            GUI.Box(new Rect(x - 8f, y - 8f, w + 16f, 276f), GUIContent.none); GUI.Box(new Rect(x - 8f, y - 8f, w + 16f, 276f), GUIContent.none);
            bool on = GUI.Toggle(new Rect(x, y, w, 24f), S.climbHigh, "  machines climb high walls (off = as before)", st); y += 28f; if (on != S.climbHigh) { S.climbHigh = on; if (on) Build(); }
            rig.ClimbCount(out int cl, out int gn, out int up); GUI.Label(new Rect(x, y, w, 24f), $"on a wall now {up} of {cl} climbers   gnawing now {(rig.TryGetComponent<SwarmLife>(out var lf) ? lf.GnawingNow : 0)} of {gn} gnawers", st); y += 28f;
            S.climbShare = Mathf.Round(Row(ref y, x, "share that climbs", S.climbShare, 0f, 1f, "0.00") * 20f) / 20f;
            S.climbSpeedMs = Mathf.Round(Row(ref y, x, "climb up, m/s", S.climbSpeedMs, 0.2f, 4f, "0.0") * 10f) / 10f;
            S.climbDownMs = Mathf.Round(Row(ref y, x, "climb down, m/s", S.climbDownMs, 0.2f, 6f, "0.0") * 10f) / 10f;
            S.climbLipM = Mathf.Round(Row(ref y, x, "a lip this wide stops them, m", S.climbLipM, 0.2f, 1.5f, "0.00") * 20f) / 20f;
            if (!(rig.Host is SwarmHost)) return;
            for (int i = 0; i < Names.Length; i++) if (GUI.Button(new Rect(x + i * 107f, y, 103f, 24f), Names[i])) StandIn(i); y += 30f;
            if (GUI.Button(new Rect(x, y, 210f, 24f), $"send {SendN} machines")) Send(SendN); if (GUI.Button(new Rect(x + 217f, y, 207f, 24f), "mend the walls")) Mend();
        }
        float Row(ref float y, float x, string name, float v, float min, float max, string fmt) { GUI.Label(new Rect(x, y, 200f, 24f), name, st); float nv = GUI.HorizontalSlider(new Rect(x + 205f, y + 8f, 160f, 20f), v, min, max); GUI.Label(new Rect(x + 375f, y, 60f, 24f), nv.ToString(fmt), st); y += 30f; return nv; }
    }
}
