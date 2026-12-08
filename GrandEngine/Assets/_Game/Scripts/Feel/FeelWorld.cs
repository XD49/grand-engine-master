using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine.Feel
{
    // FEEL-1, second hand-in: the world answers. Building hit and lost (4), ore (5), build and smelt (7). Like Feel it only reads:
    // it watches building health and smelter output, and listens to the mining strike, the sack pick-up and the command results.
    public class FeelWorld : MonoBehaviour
    {
        static float K(string k, float d) => Knobs.Get("feel_" + k, d);
        public readonly FeelCore.Watch<Building> Hp = new FeelCore.Watch<Building>();
        readonly HashSet<Building> hurt = new HashSet<Building>(); readonly Dictionary<Building, Vector3> where = new Dictionary<Building, Vector3>();
        readonly Dictionary<Smelter, int> outN = new Dictionary<Smelter, int>(); readonly List<Smelter> smelters = new List<Smelter>();
        readonly List<(Transform t, Vector3 home, float left)> shaking = new List<(Transform, Vector3, float)>();
        readonly List<(Transform t, float left)> flying = new List<(Transform, float)>();
        public int Shakes, Lost, Bars, Placed, Flown; public float LastPitch; // tests
        ParticleSystem sparks, dust, glow; Vector3 dropAt; bool hasDrop;

        void OnEnable() { Cmds.OnResult += OnResult; }
        void OnDisable() { Cmds.OnResult -= OnResult; HandMine.Struck -= OnStruck; Sack.PickedUp -= OnPicked; }
        void Update() => Step(Time.deltaTime);

        public void Step(float dt)
        {
            if (!Ring1.On || K("on", 1f) < 0.5f) return;
            // the game SETS these two hooks (not adds), so mine is put back each frame; taking it off first keeps it single
            HandMine.Struck -= OnStruck; HandMine.Struck += OnStruck; Sack.PickedUp -= OnPicked; Sack.PickedUp += OnPicked;
            Buildings(); Smelters(); Motion(dt);
            var en = Engineer.I; hasDrop = false; float best = 1e9f; // the sack nearest you: where a pick-up flies from
            if (en) foreach (var d in Sack.Drops) { float m = (d.pos - en.transform.position).sqrMagnitude; if (m < best) { best = m; dropAt = d.pos; hasDrop = true; } }
        }

        void Buildings()
        {
            // NOTE: reads every building every frame (here and in Smelters). Fine for ring 1; must move to events before the scale work.
            Hp.Begin(); foreach (var b in Grid.all) { Hp.See(b, b.hp < 0f ? b.MaxHp : b.hp, b.wrecked); where[b] = b.Centre; }
            Hp.End(b => hurt.Contains(b)); // gone after it was hit = lost (picked back up unhurt = not)
            bool on = FeelCore.On("build"); float s = K("build_str", 1f);
            foreach (var (b, _) in Hp.Hits)
            {
                hurt.Add(b); if (!on || Hp.Kills.Contains(b)) continue;
                Shakes++; FeelSound.At(FeelSound.Clang, b.Centre, 0.6f * s, 0.8f);
                if (!Application.isPlaying) continue;
                Emit(ref sparks, "Feel build sparks", new Color(1f, 0.8f, 0.45f), 0.06f, 0.3f, 4f, 1.5f, 0f, b.Centre + Vector3.up * 0.8f, Mathf.RoundToInt(6 * s));
                var v = Views.Get(b.id); if (v) { bool has = false; foreach (var q in shaking) if (q.t == v.transform) has = true; if (!has) shaking.Add((v.transform, v.transform.localPosition, K("build_shake_s", 0.18f))); }
            }
            foreach (var b in Hp.Kills)
            {
                hurt.Remove(b); where.TryGetValue(b, out var at); where.Remove(b); if (!on) continue;
                Lost++; FeelSound.At(FeelSound.Crash, at, s);
                if (Application.isPlaying) Emit(ref dust, "Feel dust", new Color(0.72f, 0.74f, 0.78f, 0.5f), 0.5f, 1.2f, 2.2f, 0.1f, 2.4f, at + Vector3.up * 0.3f, Mathf.RoundToInt(14 * s));
            }
        }

        void Smelters()
        {
            smelters.Clear(); foreach (var b in Grid.all) if (b is Smelter sm) smelters.Add(sm);
            foreach (var sm in smelters)
            {
                bool had = outN.TryGetValue(sm, out int was); outN[sm] = sm.outN;
                if (!had || sm.outN <= was || !FeelCore.On("make")) continue;
                Bars++; float s = K("make_str", 1f); FeelSound.At(FeelSound.Clink, sm.Centre, 0.7f * s, Random.Range(0.96f, 1.05f));
                if (Application.isPlaying) Emit(ref glow, "Feel bar glow", new Color(1f, 0.55f, 0.15f, 0.7f), 0.35f, 0.6f, 0.4f, -0.1f, 1.6f, sm.Centre + Vector3.up * 0.9f, Mathf.RoundToInt(4 * s));
            }
            if (outN.Count > smelters.Count + 8) outN.Clear(); // removed smelters: start again
        }

        public void OnResult(Cmd c, CmdResult r)
        {
            if (c.kind != CmdKind.Place || !r.Ok || !Ring1.On || !FeelCore.On("make")) return;
            Placed++; float s = K("make_str", 1f); var at = Grid.ToWorld(c.tile); FeelSound.At(FeelSound.Thud, at, 0.8f * s, 1.15f);
            if (!Application.isPlaying) return;
            Emit(ref dust, "Feel dust", new Color(0.72f, 0.74f, 0.78f, 0.5f), 0.5f, 1.2f, 2.2f, 0.1f, 2.4f, at + Vector3.up * 0.1f, 0);
            for (int i = 0; i < 12; i++) { float a = i / 12f * Mathf.PI * 2f; var dir = new Vector3(Mathf.Cos(a), 0.15f, Mathf.Sin(a)); dust.Emit(new ParticleSystem.EmitParams { position = at + dir * 0.4f, velocity = dir * 1.8f * s }, 1); } // a ring
        }

        public void OnStruck(int player, string kind, int n, Vector2Int tile)
        {
            if (n <= 0 || !Engineer.I || player != Engineer.I.id || !FeelCore.On("ore")) return;
            LastPitch = FeelCore.OrePitch(OrePatches.Amount(tile)); // the chips and the pick's own sound are the game's; the climb is mine
            if (LastPitch > 1.001f) FeelSound.Play(FeelSound.Ting, 0.45f * K("ore_str", 1f), LastPitch);
        }
        public void OnPicked(int n)
        {
            if (n <= 0 || !FeelCore.On("ore")) return;
            Flown++; FeelSound.Play(FeelSound.Tick, 0.6f * K("ore_str", 1f), 1.2f);
            if (!Application.isPlaying || !hasDrop) return;
            for (int i = 0; i < Mathf.Min(n, 4); i++)
            {
                var g = Prim.Shape(PrimitiveType.Cube, "Feel ore", transform, Vector3.one * 0.12f, dropAt + Vector3.up * 0.2f + Random.insideUnitSphere * 0.2f, new Color(0.45f, 0.47f, 0.5f));
                var col = g.GetComponent<Collider>(); if (col) Destroy(col); flying.Add((g.transform, K("fly_s", 0.25f) * (1f + 0.25f * i)));
            }
        }

        void Motion(float dt)
        {
            float amp = K("build_shake_m", 0.05f) * K("build_str", 1f);
            for (int i = shaking.Count - 1; i >= 0; i--)
            {
                var (t, home, left) = shaking[i]; left -= dt;
                if (!t) { shaking.RemoveAt(i); continue; }
                if (left <= 0f) { t.localPosition = home; shaking.RemoveAt(i); continue; }
                var o = Random.insideUnitSphere * amp; o.y = 0f; t.localPosition = home + o; shaking[i] = (t, home, left);
            }
            var en = Engineer.I;
            for (int i = flying.Count - 1; i >= 0; i--)
            {
                var (t, left) = flying[i]; left -= dt;
                if (!t || !en || left <= 0f) { if (t) Destroy(t.gameObject); flying.RemoveAt(i); continue; }
                var to = en.transform.position + Vector3.up * 1.1f; t.position = Vector3.Lerp(t.position, to, Mathf.Clamp01(dt / left)); t.localScale = Vector3.one * Mathf.Min(0.12f, left * 0.6f); flying[i] = (t, left);
            }
        }

        void Emit(ref ParticleSystem ps, string name, Color c, float size, float life, float speed, float gravity, float grow, Vector3 at, int n)
        {
            if (!ps) ps = Feel.Bits(transform, name, c, size, life, speed, gravity, grow);
            ps.transform.position = at; if (n > 0) ps.Emit(n);
        }
    }
}
