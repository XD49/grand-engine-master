using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R4: the sledge (mechanics sheet section 5, our own design). Behind ring1_on. Plain sim data; Sack.Step
    // calls Step. A cold ore sledge on runners: it is not a building, gives no heat, and visitors never see it.
    //   Place: L with a sledge item (OreType.Sledge, made in the FIELD tab) and nothing hooked sets it down behind you, hooked.
    //   Hook: L next to a sledge (within ring1_sledge_reach_m). Unhook: hold L for ring1_sledge_unhook_s (1 s); it stays there.
    //   Pulling: x ring1_sledge_speed_mult (0.5) walk speed, no running and no dodge (Engineer.Move / Dash read Pulling).
    //   Filling (the one way): standing within reach, one sack ore moves onto it every ring1_sledge_fill_s (2 s), up to
    //   ring1_sledge_cap (60). Hooked, it trails ring1_sledge_tow_m behind you, so ore mined by hand at the field (3 s each)
    //   rides on into the sledge as you mine. Emptying: within ring1_sledge_tip_m of the hopper for ring1_sledge_tip_s, the
    //   load tips through Hopper.Pour (the one way in); what does not fit stays on the sledge.
    public static class Sledge
    {
        public sealed class Sled { public Vector3 pos; public int hookedBy = -1; public readonly List<OreType> load = new List<OreType>(); public float fillT, tipT; }
        public static readonly List<Sled> All = new List<Sled>();
        public static int Version; // moves when a sledge is placed, hooked, unhooked or its load changes (the view redraws)

        public static int Cap => Mathf.Max(1, Knobs.GetI("ring1_sledge_cap", 60));
        public static float SpeedMult => Knobs.Get("ring1_sledge_speed_mult", 0.5f);
        public static float ReachM => Knobs.Get("ring1_sledge_reach_m", 3f);
        public static float TowM => Knobs.Get("ring1_sledge_tow_m", 2.2f);
        public static float UnhookS => Knobs.Get("ring1_sledge_unhook_s", 1f);
        public static float FillS => Mathf.Max(0.05f, Knobs.Get("ring1_sledge_fill_s", 2f));

        public static void Reset() { All.Clear(); unhookT = 0f; Version++; }

        // INV-1: under ring1_inv_slots the sledge holds inv1_sledge_slots slots of the sack's stack sizes (raw 2 a slot), not 60 ore
        public static int Used(Sled s)
        {
            if (!Inv1.On) return s.load.Count;
            var n = new Dictionary<int, int>(); foreach (var t in s.load) { int id = Inv1.IdOf(t); n.TryGetValue(id, out int c); n[id] = c + 1; }
            int used = 0; foreach (var kv in n) { if (Item.IsBuilding(kv.Key) && Inv1.IsBig((BKind)kv.Key)) { used += kv.Value * Inv1.SledgeBig; continue; } int st = Mathf.Max(1, Inv1.Stack(kv.Key)); used += (kv.Value + st - 1) / st; } // a big machine: inv1_sledge_big slots
            return used;
        }
        public static int Max => Inv1.On ? Inv1.SledgeSlots : Cap;
        public static bool HasRoom(Sled s, OreType t)
        {
            if (!Inv1.On) return s.load.Count < Cap;
            int id = Inv1.IdOf(t), st = Mathf.Max(1, Inv1.Stack(id)), have = 0; foreach (var u in s.load) if (Inv1.IdOf(u) == id) have++;
            return have % st != 0 || Used(s) < Inv1.SledgeSlots;
        }

        public static Sled HookedTo(int player) { foreach (var s in All) if (s.hookedBy == player) return s; return null; }
        public static bool Pulling(int player) => Ring1.On && HookedTo(player) != null;
        static float D2(Vector3 a, Vector3 b) { var v = a - b; v.y = 0f; return v.sqrMagnitude; }

        public static Sled Nearest(Vector3 p, float reach)
        {
            Sled best = null; float bd = reach * reach;
            foreach (var s in All) { float d = D2(s.pos, p); if (s.hookedBy < 0 && d <= bd) { bd = d; best = s; } }
            return best;
        }

        // L pressed: hook the nearest sledge, or set one down from the pockets. Returns what happened (for the hint and the tests).
        public static Sled Press(Engineer en)
        {
            if (!Ring1.On || !en || en.Dead || HookedTo(en.id) != null) return null;
            var s = Nearest(en.transform.position, ReachM);
            if (s == null)
            {
                int i = en.carry.LastIndexOf(OreType.Sledge);
                if (i < 0) return null;
                en.RemoveAt(i);
                s = new Sled { pos = Behind(en.transform.position, en.transform.position - Vector3.forward) };
                All.Add(s);
                Telemetry.Log("sledge_place", "x", Mathf.Round(s.pos.x), "z", Mathf.Round(s.pos.z));
            }
            s.hookedBy = en.id; unhookT = 0f; Version++;
            Telemetry.Log("sledge_hook", "load", s.load.Count);
            return s;
        }

        // W2 F4: the player fell: let go where it stands (Sack.Step skips the dead, so Step never saw the fall)
        public static void Unhook(int player)
        {
            var s = HookedTo(player);
            if (s == null) return;
            s.hookedBy = -1; unhookT = 0f; Version++;
            Telemetry.Log("sledge_unhook", "load", s.load.Count, "why", "down");
        }

        // L held: unhook after ring1_sledge_unhook_s; letting go starts it again. Returns true on the step it comes off.
        static float unhookT;
        public static float UnhookK => Mathf.Clamp01(unhookT / Mathf.Max(0.01f, UnhookS));
        public static bool HoldUnhook(Engineer en, bool held, float dt)
        {
            var s = en ? HookedTo(en.id) : null;
            if (s == null || !held) { unhookT = 0f; return false; }
            unhookT += dt;
            if (unhookT < UnhookS) return false;
            unhookT = 0f; s.hookedBy = -1; Version++;
            Telemetry.Log("sledge_unhook", "load", s.load.Count);
            return true;
        }

        static Vector3 Behind(Vector3 me, Vector3 from)
        {
            var v = from - me; v.y = 0f;
            if (v.sqrMagnitude < 0.0001f) v = Vector3.back;
            return new Vector3(me.x, 0f, me.z) + v.normalized * TowM;
        }

        // every sim step: the hooked sledge trails you; standing by it fills it from the sack; by the hopper it tips
        public static void Step(Engineer en, float dt)
        {
            if (!Ring1.On || All.Count == 0) return;
            foreach (var s in All)
            {
                if (s.hookedBy >= 0 && (!en || en.Dead || s.hookedBy != en.id)) { if (!en || en.Dead) { s.hookedBy = -1; Version++; } continue; } // a fall drops the harness
                if (!en) continue;
                var me = en.transform.position;
                if (s.hookedBy == en.id && D2(s.pos, me) > TowM * TowM) s.pos = Behind(me, s.pos);
                Fill(s, en, dt);
                Tip(s, dt);
            }
        }

        static void Fill(Sled s, Engineer en, float dt)
        {
            if (!Ring1Take.Go(Ring1Take.What.Sledge) || D2(s.pos, en.transform.position) > ReachM * ReachM || OreIn(en) == 0 || /* TUNE-1: only after E */ Used(s) >= Max && !AnyFits(s, en)) { s.fillT = 0f; return; }
            s.fillT += dt;
            while (s.fillT >= FillS)
            {
                s.fillT -= FillS;
                bool moved = false;
                for (int i = en.carry.Count - 1; i >= 0; i--)
                    if (Hopper.IsHopperOre(en.carry[i]) && HasRoom(s, en.carry[i])) { s.load.Add(en.carry[i]); en.RemoveAt(i); moved = true; break; }
                if (!moved) { s.fillT = 0f; break; }
                Version++; Filled?.Invoke();
                if (OreIn(en) == 0) { s.fillT = 0f; break; }
            }
        }
        // W2: the sledge takes what the hopper takes (ore); coal stays in the sack
        public static bool AnyFits(Sled s, Engineer en) { foreach (var t in en.carry) if (Hopper.IsHopperOre(t) && HasRoom(s, t)) return true; return false; }
        public static int OreIn(Engineer en) { int n = 0; foreach (var t in en.carry) if (Hopper.IsHopperOre(t)) n++; return n; }

        // TUNE-1: a sledge with a load sits within ring1_sledge_tip_m of the hopper (E at the hopper tips it)
        public static bool TipReady(Hopper h)
        {
            if (!Building.Live(h) || h.wrecked || h.Room == 0) return false;
            float m = Knobs.Get("ring1_sledge_tip_m", 4f);
            foreach (var s in All) if (s.load.Count > 0 && D2(s.pos, h.Centre) <= m * m) return true;
            return false;
        }

        static void Tip(Sled s, float dt)
        {
            var h = Hopper.I;
            float m = Knobs.Get("ring1_sledge_tip_m", 4f);
            if (!Ring1Take.Go(Ring1Take.What.Hopper) || !Building.Live(h) || h.wrecked || s.load.Count == 0 || /* TUNE-1: only after E at the hopper */ h.Room == 0 || D2(s.pos, h.Centre) > m * m) { s.tipT = 0f; return; }
            s.tipT += dt;
            if (s.tipT < Knobs.Get("ring1_sledge_tip_s", 5f)) return;
            s.tipT = 0f;
            int n = h.Pour(s.load);
            if (n > 0) { Version++; Tipped?.Invoke(n); }
        }

        public static string HintFor(Engineer en)
        {
            if (!Ring1.On || !en) return null;
            var s = HookedTo(en.id);
            if (s != null) return $"Sledge {Used(s)}/{Max}   Hold L: unhook";
            var n = Nearest(en.transform.position, ReachM);
            if (n != null) return $"L: hook the sledge ({Used(n)}/{Max})";
            return en.CountOf(OreType.Sledge) > 0 ? "L: set down the sledge" : null;
        }

        public static System.Action Filled; public static System.Action<int> Tipped; // the view: sounds
    }

    // the view: a grey-box sledge on runners with its load as a heap, a tow line while hooked; the L key and the unhook ring
    public class SledgeView : MonoBehaviour
    {
        readonly Dictionary<Sledge.Sled, Transform> shown = new Dictionary<Sledge.Sled, Transform>();
        readonly Dictionary<Sledge.Sled, Transform> heaps = new Dictionary<Sledge.Sled, Transform>();
        readonly Dictionary<Sledge.Sled, Vector3> load0 = new Dictionary<Sledge.Sled, Vector3>(); // IMPORT-1: SLED_Load's own scale
        LineRenderer tow;
        int seen = -1;

        public static SledgeView Make(Transform parent)
        {
            var g = new GameObject("SledgeView"); g.transform.SetParent(parent, false);
            Sledge.Filled = () => Sfx.Klink(1.2f, false);
            Sledge.Tipped = n => Sfx.Klink(0.7f, true);
            return g.AddComponent<SledgeView>();
        }

        void Update()
        {
            var en = Engineer.I;
            if (!Ring1.On || !en || en.Dead) return;
            if (In.Down(K.Tree) && Ring1Take.DropKey && !Hud.Typing && Ring1Take.DropHeld(en) > 0) Sfx.Klink(0.7f, false); // TUNE-1: G drops the held stack
            if (In.Down(K.Hitch) && Sledge.Press(en) != null) Sfx.Klink(0.9f, false);
            else if (Sledge.HoldUnhook(en, In.Held(K.Hitch) && !In.Down(K.Hitch), Time.deltaTime)) Sfx.Klink(0.6f, false);
        }

        void LateUpdate()
        {
            if (seen != Sledge.Version)
            {
                seen = Sledge.Version;
                var gone = new List<Sledge.Sled>();
                foreach (var kv in shown) if (!Sledge.All.Contains(kv.Key)) gone.Add(kv.Key);
                foreach (var s in gone) { if (shown[s]) Prim.Kill(shown[s].gameObject); shown.Remove(s); heaps.Remove(s); }
                foreach (var s in Sledge.All)
                {
                    if (!shown.ContainsKey(s)) Build(s);
                    float f = Mathf.Clamp01(Sledge.Used(s) / (float)Sledge.Max); var hp = heaps[s];
                    hp.gameObject.SetActive(s.load.Count > 0);
                    if (load0.TryGetValue(s, out var l0)) { hp.localScale = new Vector3(l0.x * (0.6f + 0.4f * f), l0.y * (0.6f + 0.4f * f), l0.z * Mathf.Max(0.05f, f)); continue; } // IMPORT-1: SLED_Load (Z = up inside the model)
                    hp.localScale = new Vector3(1.1f, 0.1f + 0.6f * f, 1.7f); hp.localPosition = new Vector3(0f, 0.45f + 0.3f * f, 0f);
                }
            }
            // the sim moves the sledge each step; the view follows every frame
            Sledge.Sled pulled = null; var en = Engineer.I;
            foreach (var s in Sledge.All)
            {
                var t = shown[s]; t.position = s.pos;
                var look = en ? en.transform.position - s.pos : Vector3.zero; look.y = 0f;
                if (s.hookedBy >= 0 && look.sqrMagnitude > 0.01f) { t.rotation = Quaternion.LookRotation(look); pulled = s; }
            }
            if (!tow) { tow = new GameObject("TowLine").AddComponent<LineRenderer>(); tow.transform.SetParent(transform, false); tow.widthMultiplier = 0.05f; tow.material = new Material(Shader.Find("Sprites/Default")); tow.startColor = tow.endColor = new Color(0.15f, 0.12f, 0.1f); }
            tow.enabled = pulled != null && en;
            if (tow.enabled) { tow.SetPosition(0, pulled.pos + Vector3.up * 0.5f); tow.SetPosition(1, en.transform.position + Vector3.up * 0.9f); }
        }

        void Build(Sledge.Sled s)
        {
            var root = new GameObject("Sledge").transform; root.SetParent(transform, false);
            var art = PropArt.Make(PropArt.Sledge, "SledgeA", root); // IMPORT-1: Art's sledge, the hitch toward the puller (+Z); SLED_Load is the heap
            var ld = art ? BaseArt.Node(art.transform, "SLED_Load") : null;
            if (ld) { PropArt.Face(art, "SLED_Hitch", 1f); shown[s] = root; heaps[s] = ld; load0[s] = ld.localScale; return; }
            if (art) Destroy(art);
            var wood = new Color(0.42f, 0.3f, 0.18f); var iron = new Color(0.3f, 0.3f, 0.32f);
            Prim.Box("Bed", root, new Vector3(1.3f, 0.25f, 2.0f), new Vector3(0f, 0.35f, 0f), wood, false);
            Prim.Box("RunnerL", root, new Vector3(0.1f, 0.12f, 2.3f), new Vector3(-0.55f, 0.06f, 0f), iron, false);
            Prim.Box("RunnerR", root, new Vector3(0.1f, 0.12f, 2.3f), new Vector3(0.55f, 0.06f, 0f), iron, false);
            var heap = Prim.Shape(PrimitiveType.Sphere, "Load", root, Vector3.one, new Vector3(0f, 0.5f, 0f), Ore.Color(OreType.Iron), false);
            shown[s] = root; heaps[s] = heap.transform;
        }

        void OnGUI() // F1 feedback: the unhook ring fills while L is held (a bar under the sack count in pass 1)
        {
            if (!Ring1.On || Sledge.UnhookK <= 0f) return;
            var r = new Rect(Screen.width * 0.5f - 60f, Screen.height * 0.6f, 120f, 10f);
            var old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = new Color(0.9f, 0.75f, 0.4f); GUI.DrawTexture(new Rect(r.x + 1, r.y + 1, (r.width - 2) * Sledge.UnhookK, r.height - 2), Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
