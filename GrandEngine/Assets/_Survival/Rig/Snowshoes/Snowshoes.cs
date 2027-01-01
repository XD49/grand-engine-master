using System;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Rig
{
    // FOREST-ITEMS-A 1: snowshoes. Wide feet spread his weight, so he sinks less, and so he walks faster in deep snow and packs less of it at a pass.
    // One rule does all three: the ground pressure rule of Move (MoveSettings.bearing), which loads and sledges use already. He gives MoveBody the shoes' pressure; nothing else is changed.
    // Behind gear.snowshoes, OFF: nothing of this is made. ON: the bench makes a pair from sticks and cloth; he puts them on at once. Nothing on them wears or breaks.
    [DefaultExecutionOrder(30200)] // after everything that poses the body
    public sealed class Snowshoes : MonoBehaviour
    {
        /// <summary>gear.snowshoes</summary>
        public static bool SwitchOn;
        public static Snowshoes I { get; private set; }
        public const string ThingId = "snowshoes";
        public bool Worn { get; private set; }
        /// <summary>Read-outs for gates: the two shoes</summary>
        public Transform Left => shoe[0];
        public Transform Right => shoe[1];

        PlayerRig rig; readonly Transform[] foot = new Transform[2], shoe = new Transform[2]; readonly Quaternion[] bind = new Quaternion[2]; readonly float[] sole = new float[2]; Material wood, cord; MoveBody given;

        /// <summary>PlayerRig calls it once his body stands; with the switch off it does nothing</summary>
        public static void Begin(PlayerRig rig)
        {
            if (!SwitchOn || !rig || !rig.Mix || rig.GetComponent<Snowshoes>()) return;
            var s = rig.gameObject.AddComponent<Snowshoes>(); s.rig = rig; I = s;
            if (!s.Fit()) { Debug.LogError("SNOWSHOES: his body has no foot bones; no snowshoes"); Destroy(s); return; }
            s.Show();
            BenchMakes.Row row = null;
            BenchMakes.Add(row = new BenchMakes.Row
            {
                Id = ThingId, Name = "Snowshoes", Gives = WearRule.ByHand ? "to wear: you sink less in deep snow and walk faster" : "worn at once: he sinks less in deep snow and walks faster", Said = "made the snowshoes: worn",
                Shown = () => SwitchOn && I, Done = () => WearRule.ByHand ? WearRule.Has(ThingId) : I && I.Worn, Made = () => { if (WearRule.ByHand) row.Said = WearRule.Made(ThingId, "snowshoes"); else if (I) I.Wear(); },
                Parts = () => new[] { new BenchMakes.Part("stick", "sticks", SnowshoesSettings.Live.costStick), new BenchMakes.Part("scrap", "cloth", SnowshoesSettings.Live.costCloth) }
            });
        }
        void OnDestroy()
        {
            Give(false); if (I == this) I = null;
            foreach (var t in shoe) if (t) Destroy(t.gameObject); foreach (var m in new[] { wood, cord }) if (m) Destroy(m);
        }

        public void Wear() { Worn = true; Show(); }
        public void TakeOff() { Worn = false; Show(); }
        void Show() { foreach (var t in shoe) if (t) t.gameObject.SetActive(Worn); Give(Worn); }

        // the one thing they do: his weight on a wider foot
        void Give(bool on)
        {
            var b = rig ? rig.Body : null; if (given && given != b) { given.GearKPa = 0f; given.TrackMul = 1f; }
            given = b; if (!b) return; var s = SnowshoesSettings.Live;
            b.GearKPa = on ? s.kPa : 0f; b.TrackMul = on ? s.trackX : 1f;
        }
        void Update() { if (Worn || given) Give(Worn); }

        void LateUpdate()
        {
            if (!Worn) return; var p = rig.Player; bool stands = p.Grounded && !rig.Mix.Climbing && !rig.Mix.Rolling && !p.Swimming; float share = Mathf.Clamp01(SnowshoesSettings.Live.pitchShare);
            for (int i = 0; i < 2; i++)
            {
                var own = foot[i].rotation * bind[i]; var turn = own; var at = foot[i].position - own * Vector3.up * sole[i];
                if (stands)
                {   // it hangs from the toes: flat on the slope he stands on, with only a part of the foot's own tilt, so the tail stays low while he lifts his heel
                    var way = own * Vector3.forward; way.y = 0f;
                    if (way.sqrMagnitude > 0.05f)
                    {
                        way.Normalize(); var side = Vector3.Cross(Vector3.up, way); const float D = 0.3f; float H(Vector3 q) => p.SupportHeight(q.x, q.z);
                        var along = way * (2f * D) + Vector3.up * (H(at + way * D) - H(at - way * D)); var across = side * (2f * D) + Vector3.up * (H(at + side * D) - H(at - side * D));
                        var flat = Quaternion.LookRotation(along, Vector3.Cross(along, across)); turn = Quaternion.Slerp(flat, own, share);
                        var toe = own * new Vector3(0f, 0f, 0.14f); at = at + toe - turn * new Vector3(0f, 0f, 0.14f); // the hinge under the ball of the foot stays where the foot has it
                    }
                }
                shoe[i].SetPositionAndRotation(at, turn);
            }
        }

        // ---------------- the shoes: grey stand-ins in wood and cloth until Art has a model ----------------
        bool Fit()
        {
            var a = rig.Mix.GetComponentInChildren<Animator>(); if (!a || !a.isHuman) return false; var made = rig.Settings.mix.body.transform;
            var lit = Shader.Find("Universal Render Pipeline/Lit"); wood = new Material(lit) { name = "snowshoe wood" }; wood.SetColor("_BaseColor", new Color(0.27f, 0.22f, 0.17f)); wood.SetFloat("_Smoothness", 0.1f);
            cord = new Material(lit) { name = "snowshoe cloth" }; cord.SetColor("_BaseColor", new Color(0.33f, 0.32f, 0.29f)); cord.SetFloat("_Smoothness", 0.05f);
            for (int i = 0; i < 2; i++)
            {
                foot[i] = a.GetBoneTransform(i == 0 ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot); if (!foot[i]) return false;
                Transform m = null; foreach (var t in made.GetComponentsInChildren<Transform>(true)) if (t.name == foot[i].name) { m = t; break; } if (!m) return false;
                bind[i] = Quaternion.Inverse(m.rotation) * made.rotation; sole[i] = Mathf.Clamp(made.InverseTransformPoint(m.position).y, 0.04f, 0.16f); // as his body was made he stands on 0
                shoe[i] = Shoe(i == 0 ? "Snowshoe, left" : "Snowshoe, right");
            }
            return true;
        }
        Transform Shoe(string name)
        {
            var s = SnowshoesSettings.Live; var root = new GameObject(name).transform; root.SetParent(transform, false); float L = s.longM * 0.5f, W = s.wideM * 0.5f; const float Mid = 0.05f, Up = 0.012f; // a little longer ahead of the ankle than behind it
            const int N = 16; var rim = new Vector3[N];
            for (int i = 0; i < N; i++) { float g = i * Mathf.PI * 2f / N, z = Mathf.Cos(g); rim[i] = new Vector3(Mathf.Sin(g) * W * (z < 0f ? 1f + z * 0.35f : 1f), Up + (z > 0.7f ? (z - 0.7f) * 0.15f : 0f), Mid + z * L); } // a bent stick: round at the toe and turned up, narrow at the tail
            for (int i = 0; i < N; i++) Bar(root, rim[i], rim[(i + 1) % N], 0.02f, wood);
            foreach (float z in new[] { 0.2f, -0.08f }) { float w = W * 0.95f; Bar(root, new Vector3(-w, Up, Mid + z), new Vector3(w, Up, Mid + z), 0.018f, wood); }
            for (int k = -4; k <= 4; k++) { float z = k * 0.062f, w = W * Mathf.Sqrt(Mathf.Max(0f, 1f - z * z / (L * L))) * 0.92f; Bar(root, new Vector3(-w, Up, Mid + z - 0.04f), new Vector3(w, Up, Mid + z + 0.04f), 0.008f, cord); Bar(root, new Vector3(-w, Up, Mid + z + 0.04f), new Vector3(w, Up, Mid + z - 0.04f), 0.008f, cord); } // strips of cloth, crossed
            return root;
        }
        static void Bar(Transform parent, Vector3 a, Vector3 b, float thick, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "bar"; DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(parent, false);
            g.transform.localPosition = (a + b) * 0.5f; g.transform.localRotation = Quaternion.LookRotation(b - a); g.transform.localScale = new Vector3(thick, thick, (b - a).magnitude + thick * 0.5f); g.GetComponent<Renderer>().sharedMaterial = m;
        }
    }
}
