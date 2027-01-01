using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // TREE-HARM, the stump (tree.stump, OFF; it needs tree.harm): what a felled tree leaves standing until he takes it out (the director 1 Jan).
    // It is a tree of the axe's own list (Standing.Stump), so all that reads the list knows it is there: a build refuses its square, the bar shows it.
    // It has the same one health, of fewer strokes (TreeHarm.StumpStrokes). The axe and the shovel take it out; bare fists do not. It leaves the wood it is made of.
    // A stump of the forest is kept by the forest (Camp/ForestWood, by its cell). Every other one (the wreck's, the camp's) is kept here, by its place: block "loose_stumps" of the save, the world's.
    // Co-op: a stump and its health are the world's; the harm says which player dealt it.
    public sealed partial class WoodAxe
    {
        static bool Stumps => TreeHarm.On && TreeHarm.StumpOn;
        Material burntBark; bool stumpsHung; int digSwings = -1, digStrikes, looseFor = -1; bool digWaits;

        /// <summary>A stump where a tree was: as thick as the tree, tree.stump_high_m over the snow</summary>
        public Standing PlantStump(Vector3 at, float buttCm, int treeStrokes, bool burnt)
        {
            var s = PlantAt(at, buttCm, buttCm * 0.96f, Mathf.Max(0.05f, TreeHarm.S.stumpHighM) / SizeLook.Tall, burnt ? "burnt stump" : "stump"); MakeStump(s, treeStrokes); s.Burnt = burnt;
            if (burnt) Paint(s, BurntBark); return s;
        }
        /// <summary>This standing thing is a stump from now on (the forest's old stumps, the wreck's burnt ones)</summary>
        public static void MakeStump(Standing s, int treeStrokes) { s.Stump = true; s.Full = TreeHarm.StumpStrokes(treeStrokes); }
        /// <summary>A burnt stump of the wreck, already standing. False = he took it out before this save, or the save laid it already: it goes</summary>
        public bool TakeBurnt(Standing s, int treeStrokes) { if (looseFor == Builds) return false; MakeStump(s, treeStrokes); s.Burnt = true; Trees.Add(s); return true; }
        static void Paint(Standing s, Material m) { if (m && s.Go) foreach (var r in s.Go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = m; }
        Material BurntBark { get { if (!burntBark) { burntBark = new Material(bark) { name = "Burnt stump" }; burntBark.SetColor("_BaseColor", new Color(0.045f, 0.04f, 0.038f)); burntBark.SetFloat("_Smoothness", 0.04f); } return burntBark; } }
        // a felled tree leaves one, in its own bark
        void LeaveStump(Standing t)
        {
            if (!Stumps || t.Stump || !t.Go || t.Name == "fallen tree") return; // a tree laid down at the start was never cut here
            var look = t.Go.GetComponentInChildren<MeshRenderer>(); var m = look ? look.sharedMaterial : null; t.Left = PlantStump(t.At, t.ButtCm, StrokesOf(t), t.Burnt); t.Left.Kept = t.Kept; Paint(t.Left, m);
        }
        // out: no fall, it comes loose where it stands, as a few short pieces of firewood
        void StumpOut(Standing t)
        {
            float kg = WoodCut.FrustumKg(Cut, t.ButtCm, t.TopCm, t.H * SizeLook.Tall), len = 0.33f; int n = Mathf.Clamp(Mathf.RoundToInt(kg / 2f), 1, 4); float cm = WoodCut.EqCm(Cut, kg / n, len);
            if (t.Go) Destroy(t.Go.gameObject); t.Go = null; Trees.Remove(t); if (GateTree == t) GateTree = null; if (OnTree == t) OnTree = null;
            for (int i = 0; i < n; i++)
            {
                float a = (i + 0.3f * (t.At.x - Mathf.Floor(t.At.x))) * Mathf.PI * 2f / n; var o = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); var d = new Vector3(-o.z, 0f, o.x); var at = t.At + o * (n == 1 ? 0f : 0.28f); at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z);
                var p = rig.W.MakeOf(WoodFire.KindOf(cm), cm, len, rig.startWet, at - d * len * 0.5f, at + d * len * 0.5f); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, d);
            }
            StumpsOut++; Spit(t.At + Vector3.up * 0.2f, 8); Sfx.Play("wood_crack", t.At + Vector3.up * 0.2f, 0.8f, 0.8f); Sfx.Play("log_drop_snow", t.At, 0.6f, 1f); rig.Say("the stump is out");
        }
        public int StumpsOut { get; private set; }

        // the shovel: each scoop that lands beside a stump loosens it (its landing is read from the dig rig, whose rules are as they were)
        void DigStumps()
        {
            var d = one.Dig; if (!Stumps || !d) return; if (d.Tool != Dig2Tool.Shovel || digSwings < 0) { digSwings = d.Swings; digWaits = false; return; }
            if (d.Swings != digSwings) { digSwings = d.Swings; digWaits = true; digStrikes = d.Strikes; }
            if (!digWaits || d.Strikes == digStrikes) return; digWaits = false; Standing near = null; float best = float.MaxValue;
            foreach (var t in Trees) if (t.Stump && t.Go) { float m = Flat(t.At - d.LastImpact).magnitude - TrunkR(t); if (m < 0.45f && m < best) { best = m; near = t; } }
            if (near == null) return; SwingsAll++; Spit(near.At + Vector3.up * 0.1f, 2); Sfx.Play("fist_thud_wood", near.At, 0.5f, 0.8f); Harm(near, TreeHarm.Dig(near.Gone), SaveParts.Me);
        }

        // ---- the stumps no forest cell keeps ----
        struct Loose { public Vector3 At; public float Cm, Gone; public int Full; public bool Burnt; }
        List<Loose> loadedLoose;
        void KeepStumps()
        {
            if (!Stumps) return;
            if (!stumpsHung) { stumpsHung = true; SaveParts.Add(SaveParts.World, "loose_stumps", WriteLoose, r => loadedLoose = ReadLoose(r)); }
            if (loadedLoose == null) return; var l = loadedLoose; loadedLoose = null; looseFor = Builds;
            for (int i = Trees.Count - 1; i >= 0; i--) if (Trees[i].Stump && !Trees[i].Kept) { if (Trees[i].Go) Destroy(Trees[i].Go.gameObject); Trees.RemoveAt(i); }
            foreach (var s in l) { var t = PlantStump(s.At, s.Cm, 1, s.Burnt); t.Full = s.Full; Put(t, s.Gone); }
        }
        void WriteLoose(System.IO.BinaryWriter w)
        {
            var l = Trees.FindAll(t => t.Stump && !t.Kept && t.Go); w.Write(1); w.Write(l.Count);
            foreach (var t in l) { w.Write(t.At.x); w.Write(t.At.y); w.Write(t.At.z); w.Write(t.ButtCm); w.Write(t.Gone); w.Write(t.Full); w.Write(t.Burnt); }
        }
        static List<Loose> ReadLoose(System.IO.BinaryReader r)
        {
            int v = r.ReadInt32(); if (v != 1) throw new System.IO.InvalidDataException($"the loose stumps' block is version {v}, this build reads 1");
            int n = r.ReadInt32(); if (n < 0 || n > 1000000) throw new System.IO.InvalidDataException($"the loose stumps' block says {n} stumps"); var l = new List<Loose>();
            for (int i = 0; i < n; i++) l.Add(new Loose { At = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()), Cm = r.ReadSingle(), Gone = r.ReadSingle(), Full = r.ReadInt32(), Burnt = r.ReadBoolean() });
            return l;
        }
        void DropStumps() { if (stumpsHung) SaveParts.Remove("loose_stumps"); stumpsHung = false; if (burntBark) Destroy(burntBark); }
    }
}
