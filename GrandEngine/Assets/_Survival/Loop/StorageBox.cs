using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;
using Bag = GE.Survival.Inventory.Inventory;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.StorageSheetRows))]

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-A 3: the storage box. A piece that stands in the world and holds things in places, as the pack does. The bench counts and
    // takes what is in a box within its reach (Core.BenchMakes.Stores). Behind gear.storage_box, OFF: this object does not exist.
    // The hammer will set it down (StorageBoxes.Build, the office's build system); until then Ctrl + Page Down does, for tests, free.
    // F with a place of the bar chosen puts that whole place in; F with nothing in hand takes the last kind out. Its window is the office's.
    public sealed class StorageSettings
    {
        public static readonly StorageSettings Live = new StorageSettings();
        // stand-ins for the director to tune
        public float slots = 12f, benchReachM = 5f, handReachM = 2.4f;
        public Vector3 size = new Vector3(1.1f, 0.7f, 0.65f);
    }

    static class StorageSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("gear.storage_box", () => StorageBoxes.SwitchOn, v => StorageBoxes.SwitchOn = v); // off: no box can be set down
            SheetRows.Where<StorageSettings>(() => new[] { StorageSettings.Live });
            SheetRows.H<StorageSettings>("box.slots", s => s.slots, (s, v) => s.slots = v);
            SheetRows.H<StorageSettings>("box.bench_reach_m", s => s.benchReachM, (s, v) => s.benchReachM = v);
            SheetRows.H<StorageSettings>("box.hand_reach_m", s => s.handReachM, (s, v) => s.handReachM = v);
        }
    }

    public sealed class StorageBox
    {
        public Transform Root;
        public Bag Inside;
        public Vector3 At => Root.position;
    }

    [DefaultExecutionOrder(8900)] // before LoopInventory (9000), so an F used here is marked before the pack looks
    public sealed class StorageBoxes : MonoBehaviour, BenchMakes.IStore
    {
        /// <summary>gear.storage_box</summary>
        public static bool SwitchOn;
        public static StorageBoxes I { get; private set; }
        public readonly List<StorageBox> All = new List<StorageBox>();
        public StorageBox Aimed { get; private set; }

        LoopInventory inv;
        WoodFireRig fire;
        OneRig one;
        Material wood;
        float settleAt;

        public static void Begin(GameObject on)
        {
            if (SwitchOn && !on.GetComponent<StorageBoxes>()) on.AddComponent<StorageBoxes>();
        }

        void Awake()
        {
            I = this;
            inv = GetComponent<LoopInventory>();
            fire = GetComponent<WoodFireRig>();
            BenchMakes.Stores.Add(this);
            FKey.CrossHas.Add(OnCross);
            FPick.Register(this, Offers);
            FPick.Lays["box"] = Lay;
        }
        void OnDestroy()
        {
            BenchMakes.Stores.Remove(this);
            FKey.CrossHas.Remove(OnCross);
            foreach (var b in All) if (b.Root) Destroy(b.Root.gameObject);
            if (wood) Destroy(wood);
            if (I == this) I = null;
        }

        // ---------------- the bench's question (moves to the office's Inventory/Make: IWorldNear.LyingNear and TakeLying) ----------------
        public int Count(string id, Vector3 at)
        {
            int n = 0;
            foreach (var b in All) if (Near(b, at)) n += b.Inside.CountOf(id);
            return n;
        }
        public bool TakeOne(string id, Vector3 at)
        {
            foreach (var b in All)
            {
                if (!Near(b, at)) continue;
                int i = LastOf(b.Inside, id);
                if (i >= 0) { b.Inside.TakeFrom(i); return true; }
            }
            return false;
        }
        static bool Near(StorageBox b, Vector3 at) => b.Root && Flat(b.At - at).magnitude <= StorageSettings.Live.benchReachM;
        static int LastOf(Bag bag, string id)
        {
            for (int i = bag.Size - 1; i >= 0; i--) if (!bag.Slots[i].Empty && (id == null || bag.Slots[i].Id == id)) return i;
            return -1;
        }

        // ---------------- in the world ----------------
        /// <summary>A box set down with its foot at this point: the hammer's call</summary>
        public StorageBox Build(Vector3 foot, float yaw)
        {
            var z = StorageSettings.Live.size;
            var root = new GameObject("Storage box").transform;
            root.SetPositionAndRotation(foot, Quaternion.Euler(0f, yaw, 0f));
            var hard = root.gameObject.AddComponent<BoxCollider>();
            hard.size = z;
            hard.center = Vector3.up * z.y * 0.5f;
            if (!wood)
            {
                wood = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "storage box planks" };
                wood.SetColor("_BaseColor", new Color(0.25f, 0.2f, 0.15f));
                wood.SetFloat("_Smoothness", 0.1f);
            }
            // grey stand-in until Art has a model: three planks a side, a lid that stands over them, two battens
            for (int k = 0; k < 3; k++)
            {
                float h = z.y * 0.28f, y = z.y * (0.16f + 0.3f * k);
                foreach (int s in new[] { -1, 1 })
                {
                    Plank(root, new Vector3(0f, y, s * (z.z * 0.5f - 0.02f)), new Vector3(z.x, h, 0.04f));
                    Plank(root, new Vector3(s * (z.x * 0.5f - 0.02f), y, 0f), new Vector3(0.04f, h, z.z - 0.08f));
                }
            }
            for (int k = -1; k <= 1; k++) Plank(root, new Vector3(0f, z.y - 0.02f, k * z.z * 0.34f), new Vector3(z.x + 0.06f, 0.04f, z.z * 0.32f));
            foreach (int s in new[] { -1, 1 }) Plank(root, new Vector3(s * z.x * 0.32f, z.y + 0.01f, 0f), new Vector3(0.09f, 0.03f, z.z + 0.02f));
            var made = new StorageBox { Root = root, Inside = new Bag(Mathf.Max(1, Mathf.RoundToInt(StorageSettings.Live.slots)), 0) { StackOf = inv.Inv.StackOf } };
            All.Add(made);
            return made;
        }
        void Plank(Transform root, Vector3 at, Vector3 size)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(g.GetComponent<Collider>());
            g.name = "Plank";
            g.transform.SetParent(root, false);
            g.transform.localPosition = at;
            g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = wood;
        }

        // LOOK-AT-1: what F could do here now (Core/FPick)
        void Offers(List<FPick.Offer> to)
        {
            if (Aimed != null && Aimed.Root && !inv.PackShown) to.Add(new FPick.Offer { Kind = "box", What = Aimed, Root = Aimed.Root });
        }
        // one with a thing in it, for the check
        FPick.Laid Lay(Vector3 at)
        {
            var b = Build(at, 0f);
            b.Inside.Add("cobble", "cobble");
            return new FPick.Laid
            {
                What = b,
                LookAt = () => b.At + Vector3.up * StorageSettings.Live.size.y * 0.5f,
                State = () => b.Inside.Total.ToString(),
                Away = () =>
                {
                    All.Remove(b);
                    if (b.Root) Destroy(b.Root.gameObject);
                }
            };
        }

        bool OnCross(Ray ray, float pad) => Aimed != null && FKey.Passes(ray, Aimed.At + Vector3.up * 0.35f, 0.55f + pad);

        void Update()
        {
            if (!inv || inv.Inv == null) return;
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!one || one.Valley == null || !one.Valley.Player || one.Valley.Ground == null) return;
            var kb = Keyboard.current;
            var me = one.Valley.Player.transform;
            var ground = one.Valley.Ground;
            if (kb != null && kb.ctrlKey.isPressed && kb.pageDownKey.wasPressedThisFrame) // for tests, until the hammer sets it down
            {
                var at = me.position + me.forward * 1.5f;
                at.y = ground.SurfaceHeight(at.x, at.z);
                Build(at, me.eulerAngles.y);
            }
            if (Time.time >= settleAt) // it comes down with the snow under it
            {
                settleAt = Time.time + 1f;
                foreach (var b in All)
                {
                    float y = ground.SurfaceHeight(b.At.x, b.At.z);
                    if (y < b.At.y - 0.02f) b.Root.position = new Vector3(b.At.x, y, b.At.z);
                }
            }
            Aim(me);
            if (Aimed == null || inv.PackShown) return;
            var box = FPick.On ? FPick.Wins(this) ? FPick.What as StorageBox : null : Aimed;
            if (FKey.CoreOwns) { Say(FKey.CoreWord); return; }
            if (box == null) return; // another thing has the outline
            bool holds = inv.Inv.Selected >= 0 && !inv.Inv.Slots[inv.Inv.Selected].Empty;
            if (FPick.Down(this))
            {
                FKey.Acted();
                WillAct.Did(WillAct.Key.F, this, box);
                if (holds) PutIn(box, inv.Inv.Selected);
                else TakeOut(box);
                return;
            }
            string what = holds ? $"F: put in the {inv.ShownName(inv.Inv.Slots[inv.Inv.Selected].Id)}" : LastOf(box.Inside, null) is int i && i >= 0 ? $"F: take the {inv.ShownName(box.Inside.Slots[i].Id)}" : "empty";
            Say($"storage box: {Holds(box)}{what}");
        }

        string Holds(StorageBox b)
        {
            var seen = new List<string>();
            foreach (var s in b.Inside.Slots)
            {
                if (s.Empty) continue;
                string one1 = $"{b.Inside.CountOf(s.Id)} {inv.ShownName(s.Id)}";
                if (!seen.Contains(one1)) seen.Add(one1);
            }
            return seen.Count == 0 ? "" : string.Join(", ", seen) + ".  ";
        }

        void Aim(Transform me)
        {
            Aimed = null;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main;
            if (!cam) return;
            float best = 25f; // deg, flat: the camera looks over his shoulder, so a box at his feet is under its line
            foreach (var b in All)
            {
                if (!b.Root || Flat(b.At - me.position).magnitude > StorageSettings.Live.handReachM) continue;
                float off = Vector3.Angle(Flat(cam.transform.forward), Flat(b.At - cam.transform.position));
                if (off < best) { best = off; Aimed = b; }
            }
        }

        /// <summary>All of a place of the pack into the box; what does not fit stays. The number moved</summary>
        public int PutIn(StorageBox b, int slot) => Move(inv.Inv, slot, b.Inside, "the box is full");
        /// <summary>The last place of the box into the pack</summary>
        public int TakeOut(StorageBox b)
        {
            int i = LastOf(b.Inside, null);
            return i < 0 ? 0 : Move(b.Inside, i, inv.Inv, "no room in the pack");
        }
        int Move(Bag from, int slot, Bag to, string full)
        {
            int n = 0;
            string id = from.Slots[slot].Id;
            while (!from.Slots[slot].Empty && to.HasRoom(id)) { to.Add(id, from.TakeFrom(slot)); n++; }
            if (n == 0) Say(full, 2f);
            return n;
        }

        void Say(string s, float sec = 0.3f) { if (fire) fire.Say(s, sec); }
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    }
}
