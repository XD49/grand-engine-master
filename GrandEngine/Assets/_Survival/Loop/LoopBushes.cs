using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.One;
using UnityEngine;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.BushSheetRows))]

namespace GE.Survival.Loop
{
    static class BushSheetRows
    {
        static void Rows() => SheetRows.SwStatic("item.berry_bush", () => LoopBushes.On, v => LoopBushes.On = v);
    }

    // FOREST-ITEMS-B: bushes that give something by hand and come back. A bush is a row of Tables/bushes.csv. WHERE they stand is not
    // decided here: the placing calls LoopBushes.Put with the row's id, the spot, the turn, the placed thing's id and the days until the
    // berries are back. F with the bush aimed takes all of it; the bush stays, bare.
    // Behind item.berry_bush, off: this object does not exist and Put makes nothing.
    [DefaultExecutionOrder(-541)]
    public sealed class LoopBushes : MonoBehaviour
    {
        static bool on;
        public static bool On
        {
            get => on;
            set
            {
                on = value;
                if (Application.isPlaying) Match();
            }
        }
        public static LoopBushes I { get; private set; }

        public readonly BushPicks Picks = new BushPicks();
        public readonly List<BerryBush> All = new List<BerryBush>();
        public int Picked { get; private set; }

        List<BushKind> kinds;
        readonly Dictionary<string, Mesh[]> shapes = new Dictionary<string, Mesh[]>();
        Material twigGrey;
        // a paint for each colour of berries in the rows
        readonly Dictionary<Color, Material> berryPaints = new Dictionary<Color, Material>();
        LoopInventory bag;
        WoodFireRig rig;
        OneRig one;
        ItemsRig items;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Bushes", typeof(LoopBushes)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            kinds = BushKind.Read(TableReader.Get("bushes"));
        }

        void OnDestroy()
        {
            FKey.CrossHas.Remove(OnCross);
            foreach (var b in All)
            {
                if (b) Destroy(b.gameObject);
            }
            foreach (var pair in shapes.Values)
            {
                foreach (var m in pair) Destroy(m);
            }
            if (twigGrey) Destroy(twigGrey);
            foreach (var m in berryPaints.Values) Destroy(m);
            if (I == this) I = null;
        }

        // ---- the placing's side ----

        /// <summary>A bush at a spot of the ground (its height is found here). placedId: the placed thing's own id, the same each time its
        /// square is made. backDays: game days until picked berries are back, 0 = never. Null: the switch is off, no land yet, or no such row</summary>
        public static BerryBush Put(string id, Vector3 at, float yaw, string placedId, float backDays)
        {
            if (!on) return null;
            Match();
            return I.Make(id, at, yaw, placedId, backDays);
        }

        /// <summary>Its square goes. What was picked is remembered</summary>
        public static void TakeAway(BerryBush b)
        {
            if (!b) return;
            if (I) I.All.Remove(b);
            Destroy(b.gameObject);
        }

        BerryBush Make(string id, Vector3 at, float yaw, string placedId, float backDays)
        {
            var kind = kinds.Find(k => k.Id == id);
            if (kind == null)
            {
                Debug.LogError($"BUSHES: no row {id} in Tables/bushes.csv");
                return null;
            }
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!one || one.Valley.Ground == null) return null;
            var ground = one.Valley.Ground;
            at.y = kind.FootY(ground.GroundHeight(at.x, at.z), ground.SurfaceHeight(at.x, at.z));
            var go = new GameObject(id);
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            var b = go.AddComponent<BerryBush>();
            b.Kind = kind;
            b.PlacedId = placedId;
            b.BackDays = backDays;
            Look(b);
            All.Add(b);
            Tend(b);
            return b;
        }

        void Look(BerryBush b)
        {
            if (!twigGrey) twigGrey = Paint(new Color(0.3f, 0.3f, 0.3f));
            if (!berryPaints.TryGetValue(b.Kind.BerryColour, out var berryPaint)) berryPaints[b.Kind.BerryColour] = berryPaint = Paint(b.Kind.BerryColour);
            if (!shapes.TryGetValue(b.Kind.Id, out var pair))
            {
                BushShape.Make(b.Kind, out var twigs, out var berries);
                shapes[b.Kind.Id] = pair = new[] { twigs, berries };
            }
            Part(b, "twigs", pair[0], twigGrey);
            b.Berries = Part(b, "berries", pair[1], berryPaint);
        }

        static GameObject Part(BerryBush b, string name, Mesh mesh, Material grey)
        {
            var g = new GameObject(name);
            g.transform.SetParent(b.transform, false);
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            g.AddComponent<MeshRenderer>().sharedMaterial = grey;
            return g;
        }

        static Material Paint(Color c)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "bush" };
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", 0.08f);
            return m;
        }

        // ---- picking and coming back ----

        double Now => one.Valley.Ground.PlayTime;
        float DayS => DayClock.CycleS(one.DaySettings.clock);

        void Tend(BerryBush b)
        {
            b.Full = Picks.Full(b.PlacedId, b.BackDays, Now, DayS);
            if (b.Berries.activeSelf != b.Full) b.Berries.SetActive(b.Full);
        }

        bool Ready()
        {
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!items) items = FindAnyObjectByType<ItemsRig>();
            if (!bag)
            {
                bag = FindAnyObjectByType<LoopInventory>();
                if (!bag) return false;
                rig = bag.GetComponent<WoodFireRig>();
                FTake.Join(this, () => Aimed(out float cost) ? cost : float.MaxValue);
                // LOOK-AT-1: every bush with berries in his reach is offered to the one arbiter of F
                FPick.Register(this, to =>
                {
                    if (All.Count == 0 || !bag.Ready || !one || bag.PackShown || rig.Dragged != null) return;
                    var aim = new Aim(one);
                    foreach (var b in All) if (b && b.Full && aim.Metres(b.transform.position) <= ReachM) to.Add(new FPick.Offer { Kind = "bush", What = b, Root = b.transform });
                });
                FPick.Lays["bush"] = at =>
                {
                    var b = kinds.Count > 0 ? Make(kinds[0].Id, at, 0f, "laid for the check " + All.Count, 0f) : null;
                    return new FPick.Laid { What = b, LookAt = () => b ? b.Top : at, State = () => b ? b.Full.ToString() : "gone", Away = () => { if (!b) return; Picks.Full(b.PlacedId, 1f, double.MaxValue, 1f); All.Remove(b); Destroy(b.gameObject); } }; // Full with the time far on: its pick is forgotten
                };
                if (!FKey.CrossHas.Contains(OnCross)) FKey.CrossHas.Add(OnCross);
            }
            return bag.Ready && one && one.Valley.Ground != null && rig.W != null;
        }

        void Update()
        {
            if (!Ready()) return;
            Picks.Time(Now);
            All.RemoveAll(b => !b);
            foreach (var b in All) Tend(b);
            if (FTake.Pressed(this))
            {
                var b = FPick.On ? FPick.What as BerryBush : Aimed(out _);
                if (b && b.Full)
                {
                    WillAct.Did(WillAct.Key.F, this, b);
                    Pick(b);
                }
            }
        }

        float ReachM => items ? items.reachM : 2f;

        // the bush with something on it that F is for: nearer the aim than any wood or thing lying there
        BerryBush Aimed(out float cost)
        {
            cost = float.MaxValue;
            if (All.Count == 0 || !bag || !bag.Ready || !one || bag.PackShown || rig.Dragged != null) return null;
            var aim = new Aim(one);
            BerryBush best = null;
            foreach (var b in All)
            {
                if (!b || !b.Full || aim.Metres(b.transform.position) > ReachM) continue;
                float c = aim.Cost(b.transform.position);
                if (c >= cost) continue;
                cost = c;
                best = b;
            }
            if (!best) return null;
            if (aim.Wood(rig) <= cost) return null;
            return bag.ItemAimed(out float thing) && thing <= cost ? null : best;
        }

        bool OnCross(Ray ray, float pad)
        {
            foreach (var b in All)
            {
                if (!b || !b.Full || !one) continue;
                if (new Aim(one).Metres(b.transform.position) <= ReachM && FKey.Passes(ray, b.Top, b.Kind.WideM * 0.5f + pad)) return true;
            }
            return false;
        }

        // all of it or nothing: a half picked bush would be one more thing to keep
        void Pick(BerryBush b)
        {
            var at = b.Top;
            var places = new List<int>();
            for (int n = 0; n < b.Kind.Count; n++)
            {
                int place = bag.Inv.Add(b.Kind.Gives, b.Kind.Gives);
                if (place < 0) break;
                places.Add(place);
            }
            if (places.Count < b.Kind.Count)
            {
                for (int n = places.Count - 1; n >= 0; n--) bag.Inv.TakeFrom(places[n]);
                rig.Say($"no room in the pack for {b.Kind.Count} {b.Kind.Gives}");
                LoopSound.Play(LoopSound.Refused, at);
                return;
            }
            Picks.Set(b.PlacedId, Now);
            Tend(b);
            Picked++;
            LoopSound.Play(LoopSound.PickUp, at);
            rig.Say($"{b.Kind.Count} {b.Kind.Gives} into the pack ({bag.Inv.CountOf(b.Kind.Gives)})");
        }
    }
}
