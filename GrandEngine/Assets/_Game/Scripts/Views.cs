using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild step 1, day 2: views. A view draws one building from its sim data at frame rate and never writes to it; the sim
    // never touches a view. Views are found by the building's sim id. A building or view gone or missing changes nothing in the sim.
    // Plain-data base: Building is plain data, so each view has a GameObject of its own (Views.Spawn makes it where the building's
    // GameObject used to stand); Views.Despawn removes it when the building leaves the world.
    public abstract class View : MonoBehaviour
    {
        public Building b;
        public int Id => b != null ? b.id : 0;
        protected abstract void Build();          // make the meshes once
        protected abstract void Draw(float dt);   // follow the sim data, every frame
        public void Init(Building of) { b = of; shownDir = of.dir; radius = Mathf.Max(of.size.x, of.size.y) * 0.75f + 2f; Build(); Views.Add(this); }
        // C1-3 part 3: the central pass (Views.DrawAll) skips a view out of sight (ViewCull) and, most frames, an asleep one that
        // shows nothing new; Always = drawn every frame anyway (the engine: the rev game runs in its view)
        public virtual bool Always => false;
        internal float radius;
        // PF-3: how tall the building stands as seen (its meshes' top, particles left out), measured once, for the pick (Pick.Top)
        float top = -1f;
        public float Top
        {
            get
            {
                if (top >= 0f) return top;
                float y = 0f;
                foreach (var r in GetComponentsInChildren<Renderer>(true)) if (!(r is ParticleSystemRenderer)) y = Mathf.Max(y, r.bounds.max.y);
                return top = Mathf.Clamp(y, 0.2f, 6f);
            }
        }
        internal bool Idle => b != null && b.asleep && b.wrecked == shownWreck && b.dir == shownDir;
        // Brief 7 speed: no LateUpdate per view any more (1,300 script calls a frame cost as much as the views' own work).
        // Factory.LateUpdate draws every view in one loop (Views.DrawAll), then the belt items, still every frame.
        internal void Frame(float dt) { if (b == null) return; Pose(); Draw(dt); }
        internal int slot = -1; // where it sits in Views' draw list
        void OnDestroy() => Views.Remove(this);

        // Rebuild (views step): the sim only changes b.dir and b.wrecked; the view turns the building and shows a wreck
        // (squashed, charred, tilted a little) or its repair. Same look as Building.Wreck()/Repair() drew before.
        int shownDir; bool shownWreck;
        Renderer[] rends; Material[] saved;
        static Material charred;
        void Pose()
        {
            if (b.wrecked != shownWreck)
            {
                shownWreck = b.wrecked;
                top = -1f; // PF-3 review: a wreck is squashed to 0.35 of its height; measure the pick height again (and after a repair)
                if (shownWreck)
                {
                    rends = GetComponentsInChildren<Renderer>();
                    saved = new Material[rends.Length];
                    if (charred == null) charred = Prim.Mat(new Color(0.09f, 0.08f, 0.08f), 0.05f);
                    for (int i = 0; i < rends.Length; i++) { saved[i] = rends[i].sharedMaterial; rends[i].sharedMaterial = charred; }
                    transform.localScale = new Vector3(1f, 0.35f, 1f);
                    transform.rotation *= Tilt;
                }
                else
                {
                    if (rends != null) for (int i = 0; i < rends.Length; i++) if (rends[i]) rends[i].sharedMaterial = saved[i];
                    rends = null; saved = null;
                    transform.localScale = Vector3.one;
                    transform.rotation = Grid.Rot(b.dir);
                }
                shownDir = b.dir;
            }
            if (b.dir != shownDir) { shownDir = b.dir; transform.rotation = Grid.Rot(b.dir) * (shownWreck ? Tilt : Quaternion.identity); }
        }
        // a fixed small tilt per building (was Random.Range(-6, 6) on two axes in the sim)
        Quaternion Tilt => Quaternion.Euler(Id * 37 % 13 - 6, 0, Id * 53 % 13 - 6);

        // Remake a row of small item cubes only when the data changed (the sim bumps a version on every change).
        protected static void Remake(List<GameObject> vis, Transform parent, IList<OreType> show, System.Func<int, Vector3> at, float size, string name)
        {
            foreach (var g in vis) if (g) Destroy(g);
            vis.Clear();
            for (int i = 0; i < show.Count; i++) vis.Add(Prim.Shape(PrimitiveType.Cube, name, parent, Vector3.one * size, at(i), Ore.Color(show[i])));
        }
    }

    public static class Views
    {
        static readonly Dictionary<int, View> byId = new Dictionary<int, View>();
        public static int Count => byId.Count;
        // a view destroyed without OnDestroy (edit mode) is dropped here too
        public static View Get(int id) { if (id == 0 || !byId.TryGetValue(id, out var v)) return null; if (v) return v; byId.Remove(id); return null; }
        // the view's own GameObject, named, placed and turned as the building's GameObject was
        public static T Spawn<T>(Building b, string name, Vector3 pos, Quaternion rot) where T : View
        {
            var go = new GameObject(name);
            go.transform.SetPositionAndRotation(pos, rot);
            return Attach<T>(b, go);
        }
        public static T Spawn<T>(Building b, string name, Vector3 pos) where T : View => Spawn<T>(b, name, pos, Quaternion.identity);
        // a view on an existing GameObject (the engine's root: EngineView)
        public static T Attach<T>(Building b, GameObject go) where T : View { var v = go.AddComponent<T>(); v.Init(b); return v; }
        // where the building's look stands (the old building GameObject's position); its sim Centre if it has no view
        public static Vector3 PosOf(Building b) { var v = Get(b.id); return v ? v.transform.position : b.Centre; }
        // the building left the world: its view (and the GameObject) goes
        public static System.Func<Building, View, bool> Keep;
        public static void Despawn(Building b)
        {
            if (b == null) return;
            var v = Get(b.id);
            if (v != null) Remove(v);
            if (Keep != null && Keep(b, v)) return; // FEEL-1b: the feel layer is told of every building that goes; it may take a LOST one's view, drop it and destroy it itself
            if (v != null) Kill(v.gameObject);
        }
        static void Kill(GameObject go) { if (Application.isPlaying) Object.Destroy(go); else Object.DestroyImmediate(go); }
        // every view, drawn in one loop each frame (brief 7 speed); a view with no id is drawn too, as its own LateUpdate did
        static readonly List<View> list = new List<View>();
        internal static void Add(View v)
        {
            if (v.Id != 0) byId[v.Id] = v;
            if (v.slot < 0) { v.slot = list.Count; list.Add(v); }
        }
        internal static void Remove(View v)
        {
            if (v.Id != 0 && byId.TryGetValue(v.Id, out var x) && x == v) byId.Remove(v.Id);
            Unlist(v);
        }
        static void Unlist(View v)
        {
            int i = v.slot;
            if (i < 0 || i >= list.Count || !ReferenceEquals(list[i], v)) return;
            var last = list[list.Count - 1]; list[i] = last; last.slot = i;
            list.RemoveAt(list.Count - 1); v.slot = -1;
        }
        // Factory.LateUpdate, every frame: each view follows its building (was each view's own LateUpdate)
        // C1-3 part 3: only views in sight (ViewCull: the frustum and the fog) follow their building; an asleep one that shows
        // nothing new (Idle) is looked at every 8th frame only, so a change the sim made without a wake still shows soon
        public const int IdleEvery = 8;
        static int frame;
        public static int LastDrawn { get; private set; }
        public static int LastCulled { get; private set; }
        public static int LastIdle { get; private set; }
        public static void DrawAll(float dt)
        {
            frame++;
            int drawn = 0, culled = 0, idle = 0;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (i >= list.Count) continue;
                var v = list[i];
                if (!v) { Unlist(v); continue; } // destroyed without OnDestroy (edit mode)
                if (!v.Always)
                {
                    if (!ViewCull.Sees(v.transform.position, v.radius)) { culled++; continue; }
                    if (v.Idle && (frame + i) % IdleEvery != 0) { idle++; continue; }
                }
                v.Frame(dt); drawn++;
            }
            LastDrawn = drawn; LastCulled = culled; LastIdle = idle;
        }
        public static int Drawn => list.Count;
        // a new world: every view left goes with its building (views own their GameObjects now)
        public static void Clear()
        {
            var left = new List<View>(list);
            foreach (var v in byId.Values) if (!left.Contains(v)) left.Add(v);
            byId.Clear(); list.Clear();
            foreach (var v in left) { if (!v) continue; v.slot = -1; Kill(v.gameObject); }
        }
    }

    // ---------- day 2 views ----------

    public class ChestView : View
    {
        readonly List<GameObject> vis = new List<GameObject>();
        readonly List<OreType> kinds = new List<OreType>();
        int seen = -1;
        Chest C => (Chest)b;
        protected override void Build()
        {
            Prim.Box("Box", transform, new Vector3(0.86f, 0.6f, 0.86f), new Vector3(0, 0.3f, 0), new Color(0.45f, 0.32f, 0.2f));
            Prim.Box("Band", transform, new Vector3(0.9f, 0.08f, 0.9f), new Vector3(0, 0.45f, 0), new Color(0.35f, 0.36f, 0.4f), false);
        }
        // the top shows up to 4 of the kinds inside
        protected override void Draw(float dt)
        {
            if (seen == C.Version) return;
            seen = C.Version;
            kinds.Clear();
            foreach (var x in C.items) if (!kinds.Contains(x)) { kinds.Add(x); if (kinds.Count == 4) break; }
            Remake(vis, transform, kinds, i => new Vector3(-0.2f + (i % 2) * 0.4f, 0.62f, i < 2 ? 0.2f : -0.2f), 0.2f, "ChestItem");
        }
    }

    public class RackView : View
    {
        readonly List<GameObject> vis = new List<GameObject>();
        int seen = -1;
        Rack R => (Rack)b;
        protected override void Build()
        {
            Prim.Box("Shelf", transform, new Vector3(0.94f, 0.35f, 0.94f), new Vector3(0, 0.05f, 0), new Color(0.42f, 0.3f, 0.2f));
            Prim.Box("Lip", transform, new Vector3(0.94f, 0.12f, 0.08f), new Vector3(0, 0.28f, 0.44f), new Color(0.91f, 0.54f, 0.11f), false);
            Prim.Box("Lip", transform, new Vector3(0.94f, 0.12f, 0.08f), new Vector3(0, 0.28f, -0.44f), new Color(0.91f, 0.54f, 0.11f), false);
        }
        protected override void Draw(float dt)
        {
            if (seen == R.Version) return;
            seen = R.Version;
            Remake(vis, transform, R.items, i => new Vector3(-0.3f + (i % 4) * 0.2f, 0.33f, i < 4 ? 0.15f : -0.15f), 0.18f, "RackItem");
        }
    }

    public class InserterView : View
    {
        Transform boom;
        GameObject handVis, filterTag;
        OreType? shown;
        int seenFilter = -1;
        Inserter I => (Inserter)b;
        protected override void Build()
        {
            Prim.Box("Base", transform, new Vector3(0.6f, 0.2f, 0.6f), Vector3.zero, new Color(0.3f, 0.3f, 0.33f));
            boom = new GameObject("Boom").transform;
            boom.SetParent(transform, false);
            boom.localPosition = new Vector3(0, 0.3f, 0);
            boom.localRotation = Quaternion.Euler(0, 180, 0);
            bool lng = I.kind == BKind.LongArm; // PF-7: the long arm's boom reaches two tiles
            Prim.Box("Arm", boom, new Vector3(0.12f, 0.12f, lng ? 1.7f : 0.7f), new Vector3(0, 0, lng ? 0.8f : 0.3f), lng ? new Color(0.9f, 0.45f, 0.25f) : new Color(0.95f, 0.8f, 0.2f), false);
        }
        protected override void Draw(float dt)
        {
            var ins = I;
            // the boom swings back to pick up, forward to drop (at frame rate, so it is smooth whatever the sim rate)
            var want = ins.Hand == null ? Quaternion.Euler(0, 180, 0) : Quaternion.identity;
            if (!ins.wrecked) boom.localRotation = Quaternion.Slerp(boom.localRotation, want, 1f - Mathf.Exp(-10f * dt));
            if (shown != ins.Hand)
            {
                shown = ins.Hand;
                if (handVis) Destroy(handVis);
                if (shown != null)
                {
                    handVis = Prim.Shape(PrimitiveType.Cube, "Item", boom, Vector3.one * 0.25f, new Vector3(0, 0.12f, I.kind == BKind.LongArm ? 1.6f : 0.6f), Ore.Color(shown.Value));
                }
            }
            if (seenFilter != ins.FilterVersion)
            {
                seenFilter = ins.FilterVersion;
                if (filterTag) Destroy(filterTag);
                for (int i = 0; i < ins.Filter.Length; i++) if (ins.Filter[i]) { filterTag = Prim.Box("FilterTag", transform, new Vector3(0.36f, 0.1f, 0.36f), new Vector3(0, 0.25f, 0), Ore.Color((OreType)i), false); break; }
            }
        }
    }

    // ---------- day 3 views ----------

    // PF-2: cheap puffs (drill dust, smelter smoke): one small world-space particle system per machine, emitting only while it
    // works. Unity culls particle systems off screen; the views themselves are culled past the draw distance (ViewCull).
    public static class Puffs
    {
        static Material mat;
        public static ParticleSystem Make(Transform parent, Vector3 local, Color c, float size, float life, float speed)
        {
            var g = new GameObject("Puff"); g.transform.SetParent(parent, false); g.transform.localPosition = local;
            g.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f); // the cone points up
            var ps = g.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = ps.main; m.loop = true; m.playOnAwake = false; m.startLifetime = life; m.startSpeed = speed; m.startSize = size;
            m.startColor = c; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 40;
            var e = ps.emission; e.rateOverTime = 0f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 20f; sh.radius = 0.15f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.8f));
            if (!mat) { var spr = Shader.Find("Sprites/Default"); mat = spr ? new Material(spr) : Prim.Mat(Color.gray); } // PF-2 review: as Fronts.cs
            g.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
            ps.Play();
            return ps;
        }
    }

    // The body every machine shares: a block, an output lip on the front and a window that glows while it works.
    public abstract class MachineView : View
    {
        Material glowMat;
        protected abstract string BodyName { get; }
        protected abstract Color BodyColor { get; }
        protected abstract float Height { get; }
        protected abstract Color GlowColor { get; }
        bool lit; bool first = true;
        protected override void Build()
        {
            float h = Height, w = b.size.x - 0.06f, o = b.size.x == 2 ? -0.5f : 0f; // PF-4 item 13: 2 x 2 bodies; the mouth on the front-left tile
            Prim.Box(BodyName, transform, new Vector3(w, h, w), Vector3.zero, BodyColor);
            if (HasMouth) Prim.Box("Out", transform, new Vector3(0.4f, 0.25f, 0.12f), new Vector3(o, 0.1f, w * 0.5f), new Color(1f, 0.42f, 0.1f), false); // PF-6 item 2: only the old forge keeps one
            var g = Prim.Box("Window", transform, new Vector3(0.5f * b.size.x, 0.25f, 0.04f), new Vector3(0, h * 0.5f, -w * 0.5f - 0.01f), Color.black, false);
            glowMat = Prim.Emissive(new Color(0.1f, 0.05f, 0.02f));
            g.GetComponent<Renderer>().sharedMaterial = glowMat;
            BuildMore();
        }
        protected virtual void BuildMore() { }
        protected virtual bool HasMouth => false;
        protected override void Draw(float dt)
        {
            bool on = ((Machine)b).Running;
            if (first || on != lit) { first = false; lit = on; glowMat.SetColor("_EmissionColor", on ? GlowColor * 2f : Color.black); }
            DrawMore(dt);
        }
        protected virtual void DrawMore(float dt) { }
    }

    public class SmelterView : MachineView
    {
        protected override string BodyName => "Furnace";
        protected override Color BodyColor => new Color(0.35f, 0.25f, 0.22f);
        protected override float Height => 1.1f;
        protected override Color GlowColor => new Color(1f, 0.4f, 0.08f);
        // M1 v2 C1-1 play note: a tile of what it is making floats over it (grey box: the item's colour)
        GameObject makeTag; Renderer makeR; OreType? shownMake; bool madeOnce;
        protected override void BuildMore()
        {
            makeTag = Prim.Box("Making", transform, new Vector3(0.42f, 0.06f, 0.42f), new Vector3(0, 1.35f, 0), Color.white, false);
            makeR = makeTag.GetComponent<Renderer>(); // shared material per colour: no copy in edit mode, stays batchable
            makeTag.SetActive(false);
        }
        // PF-2: smoke from the top while it burns, none when idle or out of fuel (the mouth glow is the machine window)
        ParticleSystem smoke; bool smoking;
        protected override void DrawMore(float dt)
        {
            bool on = ((Machine)b).Running && !b.wrecked;
            if (!smoke && on) smoke = Puffs.Make(transform, new Vector3(0, Height + 0.1f, 0), new Color(0.3f, 0.3f, 0.32f, 0.55f), 0.45f, 2.2f, 0.7f);
            if (on != smoking && smoke) { smoking = on; var e = smoke.emission; e.rateOverTime = on ? Knobs.Get("smelter_smoke_per_s", 3f) : 0f; if (on && !smoke.isPlaying) smoke.Play(); }
            var m = ((Smelter)b).Making;
            if (madeOnce && m == shownMake) return;
            madeOnce = true; shownMake = m;
            makeTag.SetActive(m.HasValue);
            if (m.HasValue) makeR.sharedMaterial = Prim.Mat(Ore.Color(m.Value));
        }
    }

    public class ForgeView : MachineView
    {
        protected override bool HasMouth => true;
        readonly List<GameObject> shown = new List<GameObject>();
        int seen = -1;
        protected override string BodyName => "Forge";
        protected override Color BodyColor => new Color(0.3f, 0.22f, 0.4f);
        protected override float Height => 1.3f;
        protected override Color GlowColor => new Color(0.7f, 0.3f, 1f);
        protected override void DrawMore(float dt)
        {
            int n = ((Forge)b).Catalysts; // the charges waiting on top
            if (n == seen) return;
            seen = n;
            foreach (var g in shown) if (g) Destroy(g);
            shown.Clear();
            for (int i = 0; i < n; i++)
                shown.Add(Prim.Shape(PrimitiveType.Sphere, "Charge", transform, Vector3.one * 0.22f, new Vector3(-0.25f + 0.25f * i, 1.45f, 0), new Color(0.75f, 0.35f, 1f)));
        }
    }

    public class AssemblerView : MachineView
    {
        Renderer flag;
        int seen = -1;
        protected override string BodyName => "Assembler";
        protected override Color BodyColor => new Color(0.28f, 0.34f, 0.42f);
        protected override float Height => 0.9f;
        protected override Color GlowColor => new Color(0.4f, 0.9f, 1f);
        protected override void BuildMore() => flag = Prim.Box("Recipe", transform, new Vector3(0.4f, 0.12f, 0.4f), new Vector3(0, 0.95f, 0), Color.white, false).GetComponent<Renderer>();
        protected override void DrawMore(float dt)
        {
            var a = (Assembler)b;
            if (a.recipe == seen) return;
            seen = a.recipe;
            flag.sharedMaterial = Prim.Mat(a.HasRecipe ? Ore.Color(a.R.outT) : new Color(0.3f, 0.3f, 0.3f)); // the flag shows what it makes (grey: no recipe)
        }
    }

    public class LabView : MachineView
    {
        Transform dome;
        protected override string BodyName => "Lab";
        protected override Color BodyColor => new Color(0.3f, 0.32f, 0.4f);
        protected override float Height => 0.7f;
        protected override Color GlowColor => new Color(0.45f, 0.8f, 1f);
        protected override void BuildMore() => dome = Prim.Shape(PrimitiveType.Sphere, "Dome", transform, new Vector3(0.6f, 0.45f, 0.6f), new Vector3(0, 0.45f, 0), new Color(0.45f, 0.75f, 1f)).transform;
        protected override void DrawMore(float dt) { if (((Lab)b).Running && !b.wrecked) dome.Rotate(0, 90f * dt, 0, Space.Self); }
    }

    public class DrillView : View
    {
        Transform head;
        GameObject orb;
        int shownStrikes, shownTwins;
        const int MaxPops = 3; // day 14: at high time scale several strikes land in one frame; show a few, klink once
        Drill D => (Drill)b;
        protected override void Build()
        {
            float s = D.size.x;
            Prim.Box("Frame", transform, new Vector3(s - 0.2f, 0.4f, s - 0.2f), Vector3.zero, new Color(0.38f, 0.4f, 0.44f));
            Prim.Box("Tower", transform, new Vector3(s * 0.45f, 0.7f * s, s * 0.45f), new Vector3(0, 0.4f, 0), new Color(0.45f, 0.47f, 0.5f));
            head = Prim.Shape(PrimitiveType.Cylinder, "Head", transform, new Vector3(s * 0.3f, 0.15f, s * 0.3f), new Vector3(0, 0.4f + 0.7f * s + 0.15f, 0), Ore.Color(D.deposit.type)).transform;
        }
        protected override void Draw(float dt)
        {
            var d = D;
            if (d.Spinning && !d.wrecked) head.Rotate(0, 360f * dt * d.Mult, 0);
            if (d.StrikeNo != shownStrikes)
            {
                int strikes = d.StrikeNo - shownStrikes, twins = Mathf.Min(d.TwinNo - shownTwins, strikes);
                shownStrikes = d.StrikeNo; shownTwins = d.TwinNo;
                for (int i = 0; i < Mathf.Min(strikes, MaxPops); i++) StrikePop.Make(d, i < twins ? 2 : 1);
                Sfx.Klink(d.Note, twins > 0);
            }
            // a charge the drill turned up waits on top until it is taken (E)
            if (d.charges > 0 && !orb) orb = Prim.Shape(PrimitiveType.Sphere, "Charge", transform, Vector3.one * 0.45f, new Vector3(0, 0.6f + 0.7f * d.size.x + 0.6f, 0), new Color(0.8f, 0.35f, 1f));
            else if (d.charges == 0 && orb) { Destroy(orb); orb = null; }
        }
    }

    // An ore vein's look: the base, the ore bits and the frost crust. Deposit is not a Building, so this view is not in the id map.
    public class DepositView : MonoBehaviour
    {
        Deposit d;
        GameObject frost;
        public void Init(Deposit of)
        {
            d = of;
            int size = d.size;
            float bh = Layout.PatchBlob ? 0.06f : 0.5f; // patch_look 1: a flush base, the blob is the ground stain
            Prim.Box("Base", transform, new Vector3(size - 0.05f, bh, size - 0.05f), Vector3.zero, Layout.PatchBlob ? new Color(0.2f, 0.18f, 0.16f) : new Color(0.32f, 0.27f, 0.23f));
            int n = size * size * 2 + 2;
            for (int i = 0; i < n; i++)
            {
                float h = size * 0.42f;
                var p = new Vector3(Random.Range(-h, h), bh, Random.Range(-h, h));
                var bit = Prim.Box("Bit", transform, Vector3.one * Random.Range(0.2f, 0.32f + 0.06f * size), p, Ore.Color(d.type), false);
                bit.transform.localRotation = Random.rotation;
            }
        }
        public void MakeCrust()
        {
            int size = d.size;
            if (frost) Destroy(frost);
            frost = new GameObject("Frost"); frost.transform.SetParent(transform, false);
            Prim.Box("Crust", frost.transform, new Vector3(size + 0.3f, 0.32f, size + 0.3f), Vector3.zero, new Color(0.7f, 0.82f, 0.92f), false);
            for (int i = 0; i < size * 3; i++)
            {
                float h = size * 0.45f, s = Random.Range(0.12f, 0.22f);
                var c = Prim.Box("Ice", frost.transform, new Vector3(s, Random.Range(0.35f, 0.8f), s), new Vector3(Random.Range(-h, h), 0.3f, Random.Range(-h, h)), new Color(0.82f, 0.92f, 1f), false);
                c.transform.localRotation = Quaternion.Euler(Random.Range(-25f, 25f), Random.Range(0f, 360f), Random.Range(-25f, 25f));
            }
        }
        // Art's ore patch model (v08) brings its own Frost node: it replaces the Crust/Ice boxes and hides when the face opens
        public void UseModelFrost(GameObject f)
        {
            if (frost) Destroy(frost);
            frost = d.frozenFace >= 0 ? f : null; // an open-face pair just hides it
            if (f) f.SetActive(d.Frozen);
        }
        void LateUpdate()
        {
            if (frost && !d.Frozen) { if (frost.transform.parent == transform) Destroy(frost); else frost.SetActive(false); frost = null; }
        }
    }
}
