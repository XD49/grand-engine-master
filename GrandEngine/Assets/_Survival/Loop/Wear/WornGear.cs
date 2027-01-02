using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Inventory;
using UnityEngine;
using Bag = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop
{
    // A device that works while its thing is worn (the head light, the heater, the gun). It is told; it never looks in the pack by itself.
    // Its thing carries the state: On reads it from there, Off and Sync write it back.
    public interface IWearEffect
    {
        string Does { get; }
        /// <summary>The id of the thing it works for now; null: it is off</summary>
        string Works { get; }
        void On(WornGear who, WearRow row, GearThing thing);
        void Off(WornGear who, WearRow row, GearThing thing);
        /// <summary>Still worn: write what the device holds now into its thing (before a save)</summary>
        void Sync(WornGear who, WearRow row, GearThing thing);
    }

    // WORN-BY-HAND-1: what ONE player wears. It is worn because it lies in one of that player's gear places, and for no other reason; a thing
    // comes there and leaves only by his own act. Look compares the places with what works now and tells the devices.
    // Co-op: one of these for each player's pack, found by the player's id.
    public sealed class WornGear
    {
        /// <summary>gear.worn_by_hand, off: each thing is worn its own old way</summary>
        public static bool ByHand { get => WearRule.ByHand; set => WearRule.ByHand = value; }

        static readonly Dictionary<int, WornGear> players = new Dictionary<int, WornGear>();
        static readonly Dictionary<string, IWearEffect> effects = new Dictionary<string, IWearEffect>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            players.Clear();
            effects.Clear();
            WearRow.All = null;
            offBar = null; Swept = 0;
        }
        // WEAPONS-OFF-BAR (the director 3 Jan): from the sheets, a wear row with a gear place of a key > 0 in gear_slots (weapon 1, 2, pistol, grenades) and its ammo
        static HashSet<string> offBar; public static int Swept; // Swept: the net moved things off the bar (an old save, or a way past the rule)
        public static bool OffBar(string id) { if (!ByHand || id == null) return false; if (offBar == null) { offBar = new HashSet<string>(); var keyed = new HashSet<string>(); foreach (var r in TableReader.Get("gear_slots").Rows) if (r.Has("key") && r.Number("key") > 0f) keyed.Add(r.Id); foreach (var w in WearRow.All.Values) foreach (var pl in w.Places) if (keyed.Contains(pl)) { offBar.Add(w.Id); if (w.Ammo != null) offBar.Add(w.Ammo); break; } } return offBar.Contains(id); }
        /// <summary>null: that player has no pack in this world</summary>
        public static WornGear Of(int player) => players.TryGetValue(player, out var w) ? w : null;
        /// <summary>A device says it is there; one that comes later (a new scene) takes the place of the one before</summary>
        public static void Device(IWearEffect e) => effects[e.Does] = e;

        public readonly int Player;
        public readonly Bag Pack;
        readonly string[] places;
        readonly Func<int, string, bool> rule;
        readonly HashSet<IWearEffect> known = new HashSet<IWearEffect>();
        // what works now, by gear place
        readonly Worked[] works;
        struct Worked { public object Thing; public WearRow Row; public IWearEffect Effect; }

        /// <summary>slots: the ids of gear_slots.csv in the order of the pack's gear places</summary>
        public WornGear(int player, Bag pack, IReadOnlyList<string> slots)
        {
            Player = player;
            Pack = pack;
            places = new string[slots.Count];
            for (int i = 0; i < places.Length; i++) places[i] = slots[i];
            works = new Worked[places.Length];
            if (pack.Gear.Length != places.Length) pack.SetGear(places.Length);
            var before = pack.Takes;
            WearRule.OffBar = OffBar;
            rule = (place, id) => place < pack.BarSlots && OffBar(id) ? false : place < pack.Size ? before == null || before(place, id) : MayLie(place - pack.Size, id);
            windows = before;
            pack.Takes = rule;
            players[player] = this;
        }

        /// <summary>The pack window sets its own rule for the gear places when it is first made; this one counts</summary>
        public void HoldRule()
        {
            if (Pack.Takes == rule) return;
            windows = Pack.Takes;
            Pack.Takes = rule;
        }
        Func<int, string, bool> windows;
        /// <summary>The switch went off: a device goes on as it is and its thing is gone with its place; a worn thing without one goes to the pack</summary>
        public void Release(Action<object> lay)
        {
            Sync();
            for (int g = 0; g < works.Length; g++)
            {
                var s = Pack.Gear[g];
                if (s.Empty || WearRow.Of(s.Id) == null) continue;
                string id = s.Id;
                object t = s.Things[0];
                bool runs = works[g].Effect != null;
                s.Things.Clear();
                s.Id = null;
                if (!runs && IntoPack(id, t) < 0) lay(t);
            }
            Forget();
            Pack.Takes = windows;
            Pack.Touch();
        }

        bool MayLie(int g, string id)
        {
            var row = WearRow.Of(id);
            if (row == null || g < 0 || g >= places.Length || !Lists(row, places[g])) return false;
            int worn = PlaceOf(id);
            return worn < 0 || worn == g; // never two of one kind
        }
        static bool Lists(WearRow row, string place)
        {
            foreach (var p in row.Places) if (p == place) return true;
            return false;
        }

        // ---- what he wears ----
        /// <summary>The gear place a kind is worn in; -1: it is not worn</summary>
        public int PlaceOf(string id)
        {
            for (int g = 0; g < Pack.Gear.Length; g++) if (!Pack.Gear[g].Empty && Pack.Gear[g].Id == id) return g;
            return -1;
        }
        public bool Wears(string id) => PlaceOf(id) >= 0;
        /// <summary>The worn thing of a kind, with its state; null: not worn, or a kind that keeps nothing</summary>
        public GearThing Thing(string id) { int g = PlaceOf(id); return g < 0 ? null : Pack.Gear[g].Things[0] as GearThing; }
        /// <summary>Degrees warmer by all he wears</summary>
        public float WarmC => Sum(r => r.WarmC);
        /// <summary>His weight on the snow by what is on his feet, kPa, and how much wider his print; 0: as in boots</summary>
        public float SinkKPa => Most(r => r.SinkKPa);
        public float TrackX => Most(r => r.TrackX);
        /// <summary>What his worn things weigh on him</summary>
        public float Kg(Func<string, float> kgOf)
        {
            float kg = 0f;
            foreach (var s in Pack.Gear) if (!s.Empty) kg += kgOf(s.Id) * s.Count;
            return kg * WearSettings.Live.wornWeighs;
        }
        float Sum(Func<WearRow, float> of)
        {
            float n = 0f;
            foreach (var s in Pack.Gear) if (!s.Empty && WearRow.Of(s.Id) is WearRow r) n += of(r);
            return n;
        }
        float Most(Func<WearRow, float> of)
        {
            float n = 0f;
            foreach (var s in Pack.Gear) if (!s.Empty && WearRow.Of(s.Id) is WearRow r) n = Mathf.Max(n, of(r));
            return n;
        }

        // ---- his own act: shift click or right click ----
        /// <summary>Can this place's thing be worn, or is it worn: then the click is his act of wearing. Else the window's own click counts</summary>
        public bool Mine(int place) => Moves.IsGear(Pack, place) || Moves.At(Pack, place) is Slot s && !s.Empty && WearRow.Of(s.Id) != null;

        /// <summary>From the bar or the pack: he wears it, and the piece it replaces goes where it came from. From a gear place: into the pack.
        /// False: nothing has moved. said: his words, either way</summary>
        public bool Act(int place, out string said) => Moves.IsGear(Pack, place) ? TakeOff(place - Pack.Size, out said) : Wear(place, out said);

        bool Wear(int from, out string said)
        {
            said = "";
            var a = Moves.At(Pack, from);
            if (a == null || a.Empty) return false;
            string id = a.Id;
            var row = WearRow.Of(id);
            if (row == null) return false;
            int to = PlaceOf(id);
            for (int g = 0; g < places.Length && to < 0; g++) if (Pack.Gear[g].Empty && Lists(row, places[g])) to = g;
            for (int g = 0; g < places.Length && to < 0; g++) if (Lists(row, places[g])) to = g;
            if (to < 0) { said = "there is no place to wear it"; return false; }

            var b = Pack.Gear[to];
            object thing = a.Things[a.Count - 1];
            a.Things.RemoveAt(a.Count - 1);
            if (a.Count == 0) a.Id = null;
            if (!b.Empty)
            {
                string oldId = b.Id;
                object old = b.Things[0];
                if (a.Empty) { a.Id = oldId; a.Things.Add(old); }
                else if (IntoPack(oldId, old) < 0)
                {
                    a.Things.Add(thing);
                    said = "the pack is full";
                    return false;
                }
                b.Things.Clear();
            }
            b.Id = id;
            b.Things.Add(thing);
            Pack.Touch();
            Look();
            said = row.SaidOn;
            return true;
        }

        bool TakeOff(int g, out string said)
        {
            said = "";
            var b = Pack.Gear[g];
            if (b.Empty) return false;
            string id = b.Id;
            if (IntoPack(id, b.Things[0]) < 0) { said = "the pack is full"; return false; }
            b.Things.Clear();
            b.Id = null;
            Pack.Touch();
            Look();
            said = WearRow.Of(id)?.SaidOff ?? "";
            return true;
        }

        /// <summary>WEAR-BAR-FIRST (the director 3 Jan): a thing that comes to him where Pack.Add lays it: with pack.pickups_to_pack off a stack of its kind,
        /// else the first empty bar place, else the pack; on: the pack first. Not for what he takes off (IntoPack)</summary>
        public int IntoBar(string id, object thing) => Pack.Add(id, thing);

        // what he takes off goes to the pack, never to an empty place of the bar
        public int IntoPack(string id, object thing)
        {
            bool was = Pack.PackFirst;
            Pack.PackFirst = true;
            try { return Pack.Add(id, thing); }
            finally { Pack.PackFirst = was; }
        }

        /// <summary>Death: all he wears, out of its places and with its state, for the caller to lay on the ground</summary>
        public List<object> TakeAll()
        {
            var all = new List<object>();
            foreach (var s in Pack.Gear)
            {
                all.AddRange(s.Things);
                s.Things.Clear();
                s.Id = null;
            }
            Pack.Touch();
            Look();
            return all;
        }

        // ---- the places against what works ----
        /// <summary>Called when the pack has changed, by whatever hand: a drag, a drop, a load. What left its place stops working and keeps its
        /// state; what came starts</summary>
        public void Look()
        {
            // first all that stops, then what starts: a second lamp must not be put out by the first one's end
            for (int g = 0; g < works.Length; g++)
            {
                var w = works[g];
                if (w.Row == null) continue;
                var s = Pack.Gear[g];
                bool same = !s.Empty && ReferenceEquals(s.Things[0], w.Thing) && w.Row.Id == s.Id;
                if (same && w.Effect == EffectOf(w.Row)) continue;
                w.Effect?.Off(this, w.Row, w.Thing as GearThing);
                works[g] = default;
            }
            for (int g = 0; g < works.Length; g++)
            {
                var s = Pack.Gear[g];
                if (s.Empty || works[g].Row != null) continue;
                var row = WearRow.Of(s.Id);
                if (row == null) continue;
                // it came as a bare name (made, looted): from now on it keeps its own state
                if (row.Keeps != null && !(s.Things[0] is GearThing)) s.Things[0] = new GearThing(s.Id);
                var e = EffectOf(row);
                works[g] = new Worked { Thing = s.Things[0], Row = row, Effect = e };
                e?.On(this, row, s.Things[0] as GearThing);
            }
        }
        /// <summary>A device that works without a thing. Seen for the first time, or after a load (an older save, a test's start): its thing comes to
        /// be in its place on him. Later: some maker put it on him the old way, and nothing is worn by itself, so the device stops and the thing
        /// goes to the pack, or to the ground by lay</summary>
        public void Adopt(Action<object> lay)
        {
            for (int i = 0; i < Pack.BarSlots; i++) { var s = Pack.Slots[i]; if (s.Empty || !OffBar(s.Id)) continue; string id = s.Id; var ts = new List<object>(s.Things); s.Things.Clear(); s.Id = null; Pack.Touch(); int laid = 0; foreach (var t in ts) { Swept++; if (IntoPack(id, t) < 0) { lay(t); laid++; } } Debug.Log($"WEAR NET: {ts.Count} {id} off bar place {i + 1}: {ts.Count - laid} to the pack, {laid} laid before him"); } // WEAPONS-OFF-BAR: the net, not the rule
            foreach (var e in effects.Values)
            {
                bool first = !known.Contains(e);
                known.Add(e);
                string id = e.Works;
                var row = WearRow.Of(id);
                if (row == null || PlaceOf(id) >= 0) continue;
                var state = new GearThing(id);
                object thing = row.Keeps != null ? state : (object)id;
                int to = -1;
                for (int g = 0; first && g < places.Length && to < 0; g++) if (Pack.Gear[g].Empty && Lists(row, places[g])) to = g;
                if (to < 0)
                {
                    e.Off(this, row, state);
                    if (IntoPack(id, thing) < 0) lay(thing);
                    continue;
                }
                e.Sync(this, row, state);
                Pack.Gear[to].Id = id;
                Pack.Gear[to].Things.Add(thing);
                works[to] = new Worked { Thing = thing, Row = row, Effect = e };
                Pack.Touch();
            }
        }

        /// <summary>A load fills the places anew: what worked before is forgotten, and no old thing is written to</summary>
        public void Forget()
        {
            for (int g = 0; g < works.Length; g++) works[g] = default;
            known.Clear();
        }
        /// <summary>After a load: a device whose thing is not worn in the save is off</summary>
        public void RestUnworn()
        {
            foreach (var e in effects.Values)
            {
                string id = e.Works;
                if (id != null && WearRow.Of(id) is WearRow row && PlaceOf(id) < 0) e.Off(this, row, new GearThing(id));
            }
        }

        static IWearEffect EffectOf(WearRow row) => row.Does != null && effects.TryGetValue(row.Does, out var e) ? e : null;

        /// <summary>Before a save: every worn thing holds what its device holds now</summary>
        public void Sync()
        {
            foreach (var w in works) w.Effect?.Sync(this, w.Row, w.Thing as GearThing);
        }
    }
}
