using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Loop;
using UnityEngine;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.CrashWatch.BenchRows))]

namespace GE.Survival.CrashWatch
{
    // PLAY-FIX-17 (2): ANY NUMBER OF WORK BENCHES. The director, 2 Jan: "Please remove the rule of one work bench a world".
    // Switch bench.any_number. Off: a second bench is refused, as before. Only that refusal hangs on the switch: benches that a save
    // brings are all set either way, so turning it off never loses one.
    // WORLD STATE: every bench that stands (benches): its own lasting id, its place, its turn.
    // THIS PLAYER'S: which bench he is at (mine): the one under his crosshair, else the nearest one to him. The list, the prices and the
    // pieces lying near are asked at that one. A second player has his own "mine" on his own machine.
    // SAVED with the land page under it, beside the others of that page. The first bench of a page is written as the one bench was, so an
    // older build still reads it, and a save of an older build is read here.
    public static class BenchRule
    {
        public static bool AnyNumber;
    }

    static class BenchRows
    {
        static void Rows() => SheetRows.SwStatic("bench.any_number", () => BenchRule.AnyNumber, v => BenchRule.AnyNumber = v);
    }

    public sealed partial class CraftSlice
    {
        public sealed class BenchOne
        {
            public ulong Id;
            public Vector3 At;
            public float Yaw;
            public string Note = "";
            // set with the hammer or brought by a save: it is saved with its land (the one built by hand at the hull is not, as before)
            public bool Saved;
            public Transform Root;
            public Collider Solid;
            internal float GrowsFrom = -9f;
            internal bool StandsSaid;
        }

        readonly List<BenchOne> benches = new List<BenchOne>();
        // brought by a page or a load, not set yet: this world's things are not laid
        readonly List<BenchOne> waiting = new List<BenchOne>();
        // the land pages that left the window with a bench on them
        readonly HashSet<GroundData.Page> awayPages = new HashSet<GroundData.Page>();
        BenchOne mine;
        Vector3 spotAt;
        float spotYaw;
        string spotNote = "";

        /// <summary>Every bench that stands in this world now</summary>
        public IReadOnlyList<BenchOne> Benches => benches;
        /// <summary>The bench this machine's player is at: under the crosshair, else the nearest. Null: none stands</summary>
        public BenchOne AtBench => mine;
        Transform bench => mine != null ? mine.Root : null;
        public Vector3 BenchAt => mine != null ? mine.At : spotAt;
        public float BenchYaw => mine != null ? mine.Yaw : spotYaw;
        public string BenchNote => mine != null ? mine.Note : spotNote;
        public Collider BenchSolid => mine != null ? mine.Solid : null;
        public bool BenchBuilt => benches.Count > 0;
        /// <summary>No bench stands here, but one of this world is away with its land page (he walked far from it)</summary>
        public bool BenchAway => benches.Count == 0 && (waiting.Count > 0 || awayPages.Count > 0);
        bool AnyBench => benches.Count > 0 || waiting.Count > 0 || awayPages.Count > 0;
        bool AnySaved => waiting.Count > 0 || awayPages.Count > 0 || benches.Exists(b => b.Saved);

        // THE LASTING ID: who set it and where it was set. Made once, then saved; no counter is needed, which a page still away could clash with.
        // 12 bits maker (0 the world, 1 and up a player), 21 bits x and 21 bits z in steps of 10 cm, 10 bits height in steps of 0.5 m
        // the player of this machine, as the maker number of the kept things
        static int MakerHere => Players.MakerOf(Players.LocalId);
        static ulong BenchIdOf(int maker, Vector3 p)
        {
            ulong m = (ulong)(maker & 0xFFF);
            ulong x = (ulong)(Mathf.RoundToInt(p.x * 10f) + (1 << 20)) & 0x1FFFFF;
            ulong z = (ulong)(Mathf.RoundToInt(p.z * 10f) + (1 << 20)) & 0x1FFFFF;
            ulong y = (ulong)(Mathf.FloorToInt(p.y * 2f) & 0x3FF);
            return (m << 52) | (x << 31) | (z << 10) | y;
        }

        BenchOne AddBench(ulong id, Vector3 foot, float yaw, string note, bool saved)
        {
            var b = new BenchOne { Id = id, At = foot, Yaw = yaw, Note = note, Saved = saved };
            benches.Add(b);
            MakeBench(b);
            return b;
        }
        bool HasBench(ulong id) => benches.Exists(b => b.Id == id) || waiting.Exists(b => b.Id == id);

        void ForgetBenches(bool withWaiting)
        {
            benches.Clear();
            mine = null;
            BenchAimed = false;
            if (!withWaiting && waiting.Count > 0) return;
            waiting.Clear();
            awayPages.Clear();
        }

        // which bench this player is at; while the list is open it stays the one he opened
        void PickBench(Vector3 me, bool mayAim)
        {
            BenchAimed = false;
            if (ListOpen && mine != null && benches.Contains(mine)) return;
            mine = null;
            float near = float.MaxValue;
            float along = float.MaxValue;
            BenchOne aimed = null;
            foreach (var b in benches)
            {
                float d = (b.At - me).sqrMagnitude;
                if (d < near)
                {
                    near = d;
                    mine = b;
                }
                if (mayAim && BenchUnderCross(b, me, out float far) && far < along)
                {
                    along = far;
                    aimed = b;
                }
            }
            if (aimed == null) return;
            mine = aimed;
            BenchAimed = true;
        }

        bool BenchUnderCross(BenchOne b, Vector3 me, out float far)
        {
            far = 0f;
            if (!b.Root || Flat(me - b.At).magnitude > BenchReachM || Mathf.Abs(me.y - b.At.y) > 2f) return false;
            var fc = one.Valley.Camera;
            var ray = fc ? fc.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            var inIt = new Ray(b.Root.InverseTransformPoint(ray.origin), b.Root.InverseTransformVector(ray.direction));
            return new Bounds(new Vector3(0f, 0.5f, 0f), new Vector3(BenchLongM + 0.3f, 1.2f, BenchDeepM + 0.3f)).IntersectRay(inIt, out far);
        }

        // a new bench grows from small; at its full size, once, wood rests on its top and machines and a bite meet a wall
        void GrowBenches()
        {
            foreach (var b in benches)
            {
                if (!b.Root) continue;
                if (b.GrowsFrom > 0f)
                {
                    float k = Mathf.Clamp01((Time.time - b.GrowsFrom) / 0.35f);
                    b.Root.localScale = Vector3.one * Mathf.Lerp(0.05f, 1f, k * (2f - k));
                    if (k >= 1f) b.GrowsFrom = -9f;
                }
                if (b.GrowsFrom > 0f || b.StandsSaid) continue;
                b.StandsSaid = true;
                Physics.SyncTransforms();
                CrashWatchRig.BenchStands(b.Solid);
            }
        }

        // ---------------- saved with the land ----------------
        // one page's benches as numbers: the version, then for each bench x, height, z (from the page's corner), turn and its id in four parts.
        // The first five numbers are what the one bench was written as
        const int BenchNumbers = 8;
        static float[] BenchesAsNumbers(List<BenchOne> on, Vector3 corner)
        {
            var a = new List<float> { BenchSaveVersion };
            foreach (var b in on)
            {
                a.Add(b.At.x - corner.x);
                a.Add(b.At.y);
                a.Add(b.At.z - corner.z);
                a.Add(b.Yaw);
                for (int k = 0; k < 4; k++) a.Add((b.Id >> (k * 16)) & 0xFFFF);
            }
            return a.ToArray();
        }
        void BenchesFromNumbers(float[] a, Vector3 corner)
        {
            for (int i = 1; i + 3 < a.Length; i += BenchNumbers)
            {
                var b = new BenchOne { At = new Vector3(corner.x + a[i], a[i + 1], corner.z + a[i + 2]), Yaw = a[i + 3], Saved = true };
                if (i + BenchNumbers <= a.Length) for (int k = 0; k < 4; k++) b.Id |= (ulong)Mathf.RoundToInt(a[i + 4 + k]) << (k * 16);
                // a save of an older build has no id: made from its place, the same one every time
                else b.Id = BenchIdOf(0, b.At);
                if (!HasBench(b.Id)) waiting.Add(b);
            }
        }

        // each frame: listen to the land he stands on (the seeded world's moving window); set the benches a page or a load brought
        void BenchSaveTick()
        {
            var g = BenchByHammer && one && one.Valley is IWindowSave ws && ws.Windowed ? one.Valley.Ground : null;
            if (g != saveData && (g != null || !AnySaved))
            {
                UnhookSave();
                saveData = g;
                if (g != null)
                {
                    g.PageExported += OnPageOut;
                    g.PageImported += OnPageIn;
                    g.Reloading += OnReloading;
                }
            }
            if (waiting.Count == 0 || !laid) return;
            foreach (var w in waiting)
            {
                AddBench(w.Id, w.At, w.Yaw, "set with the hammer (from the save or back with its land)", true);
                BenchLoads++;
                BuildExtras.SayPlaced(GE.Survival.Loop.Grid.GridBuild.BenchId, w.At, w.Yaw);
            }
            waiting.Clear();
        }
        void UnhookSave()
        {
            if (saveData != null)
            {
                saveData.PageExported -= OnPageOut;
                saveData.PageImported -= OnPageIn;
                saveData.Reloading -= OnReloading;
            }
            saveData = null;
        }
        void OnPageOut(GroundData.Page page, int i0, int j0)
        {
            var g = saveData;
            if (g == null) return;
            var corner = new Vector3(g.Origin.x + i0 * g.Cell, 0f, g.Origin.y + j0 * g.Cell);
            float x1 = corner.x + page.W * g.Cell;
            float z1 = corner.z + page.H * g.Cell;
            bool On(BenchOne b) => b.Saved && b.At.x >= corner.x && b.At.x < x1 && b.At.z >= corner.z && b.At.z < z1;
            var on = benches.FindAll(On);
            on.AddRange(waiting.FindAll(On));
            if (on.Count > 0)
            {
                (page.Extra ??= new Dictionary<string, float[]>())[BenchKey] = BenchesAsNumbers(on, corner);
                page.Changed = true;
            }
            // a save reads the page: a copy, nothing taken away; a bench an older save left in this page goes
            else if (g.SaveExport) page.Extra?.Remove(BenchKey);
            if (g.SaveExport || on.Count == 0) return;
            awayPages.Add(page);
            if (mine != null && on.Contains(mine)) CloseList();
            foreach (var b in on)
            {
                if (benches.Remove(b)) BuildExtras.SayGone(GE.Survival.Loop.Grid.GridBuild.BenchId, b.At);
                waiting.Remove(b);
                if (b.Root) Destroy(b.Root.gameObject);
                if (mine != b) continue;
                mine = null;
                BenchAimed = false;
            }
        }
        void OnPageIn(GroundData.Page page, int i0, int j0)
        {
            var g = saveData;
            if (g == null || !BenchByHammer || page.Extra == null || !page.Extra.TryGetValue(BenchKey, out var a)) return;
            page.Extra.Remove(BenchKey);
            awayPages.Remove(page);
            if (a == null || a.Length < 5 || Mathf.RoundToInt(a[0]) != BenchSaveVersion)
            {
                Debug.LogWarning("CRAFT bench in the save not set: written by another version");
                return;
            }
            BenchesFromNumbers(a, new Vector3(g.Origin.x + i0 * g.Cell, 0f, g.Origin.y + j0 * g.Cell));
        }
        // a load is about to replace the whole window: the benches that stand go, the save's benches come with their pages
        void OnReloading()
        {
            if (benches.Count > 0) CloseList();
            foreach (var b in benches) if (b.Root) Destroy(b.Root.gameObject);
            ForgetBenches(true);
        }
    }
}
