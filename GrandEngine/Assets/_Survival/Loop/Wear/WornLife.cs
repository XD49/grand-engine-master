using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Inventory;
using GE.Survival.Rig;
using UnityEngine;
using Bag = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop
{
    // WORN-BY-HAND-1: one player's worn things in the running game (gear.worn_by_hand; off: none of this is made). Its pack's owner,
    // LoopInventory, calls Tick each frame. It knows the devices that live below this assembly; the clothes and the gun tell it themselves.
    public sealed class WornLife
    {
        const string SaveKey = "worn";
        const int SaveVersion = 1;

        readonly LoopInventory owner;
        readonly int player;
        public WornGear Gear { get; private set; }
        Object lamp, shoes, heater;
        // states read from a save, until the whole save is read
        List<State> waiting;
        struct State { public int Place, Nth; public string Words; public float[] Numbers; }

        public WornLife(LoopInventory owner, int player)
        {
            this.owner = owner;
            this.player = player;
            WearRule.Has = Has;
            WearRule.Carries = Carries;
            WearRule.Gain = Gain;
            SaveParts.AddPlayer(SaveKey, (_, w) => Write(w), (_, r) => Read(r));
        }

        /// <summary>The switch went off: the devices keep what they do, and the old rule has no thing for it</summary>
        public void End()
        {
            SaveParts.Remove(SaveKey);
            Gear?.Release(Lay);
            var look = Players.PartsOf(player).Of<PlayerLook>();
            look.Hands = look.Feet = "";
        }

        bool Carries(string id) => owner.Inv.CountOf(id) > 0;
        public bool Has(string id) => Carries(id) || Gear != null && Gear.Wears(id);

        // ---- for the pack window ----
        /// <summary>This place holds a thing he can wear or take off</summary>
        public bool CanWear(int place) => Gear != null && Gear.Mine(place);
        /// <summary>The id of what he wears in a gear place; null: nothing</summary>
        public string InPlace(int g) => g >= 0 && g < owner.Inv.Gear.Length && !owner.Inv.Gear[g].Empty ? owner.Inv.Gear[g].Id : null;
        /// <summary>The worn things that warm him, in words</summary>
        public string Warm(System.Func<string, string> nameOf)
        {
            var names = new List<string>();
            foreach (var s in owner.Inv.Gear)
                if (!s.Empty && WearRow.Of(s.Id) is WearRow r && (r.Does == "warm" || r.WarmC > 0f)) names.Add(nameOf(s.Id) + " on");
            return names.Count == 0 ? "none" : string.Join(", ", names);
        }

        public void Tick()
        {
            if (Gear == null || Gear.Pack != owner.Inv) Gear = new WornGear(player, owner.Inv, Places());
            Gear.HoldRule();
            if (HeadLamp.I != lamp && (lamp = HeadLamp.I)) WornGear.Device(new LampWear());
            if (Snowshoes.I != shoes && (shoes = Snowshoes.I)) WornGear.Device(new ShoesWear());
            if (Heater.I != heater && (heater = Heater.I)) WornGear.Device(new HeaterWear());
            bool quiet = waiting != null;
            if (waiting != null) FromSave();
            Gear.Look();
            Answer(quiet);
            Gear.Adopt(Lay);
            Worn(shown);
            var look = Players.PartsOf(player).Of<PlayerLook>(); // what his body shows on his hands and feet is what lies in those places
            look.Hands = Gear.LookIn("hands");
            look.Feet = Gear.LookIn("feet");
        }

        // his click or his drag put a thing on or took it off: he hears it and reads it. A load, a death and a drop speak for themselves
        readonly List<string> shown = new List<string>(), now = new List<string>();
        void Worn(List<string> into)
        {
            into.Clear();
            foreach (var s in Gear.Pack.Gear) if (!s.Empty) into.Add(s.Id);
        }
        void Answer(bool quiet)
        {
            Worn(now);
            if (quiet) return;
            string said = null;
            foreach (string id in shown) if (!now.Contains(id) && Carries(id)) said = WearRow.Of(id)?.SaidOff;
            foreach (string id in now) if (!shown.Contains(id)) said = WearRow.Of(id)?.SaidOn;
            if (!string.IsNullOrEmpty(said)) owner.WearSaid(said);
        }

        static List<string> Places()
        {
            var ids = new List<string>();
            foreach (var r in TableReader.Get("gear_slots").Rows) ids.Add(r.Id);
            return ids;
        }

        // ---- things that come to him ----
        bool Gain(string id) => Gain(id, id);
        /// <summary>Into the pack, never on him; no room: it lies before him</summary>
        public bool Gain(string id, object thing)
        {
            if (Gear.IntoPack(id, thing) >= 0) return true;
            Lay(thing);
            return false;
        }
        void Lay(object thing) => owner.DropThings(new List<object> { thing });

        // ---- the save: the pack's own block keeps names and places, this one what each thing keeps of its own ----
        static double Now()
        {
            var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>();
            return one && one.Valley != null && one.Valley.Ground != null ? one.Valley.Ground.PlayTime : 0.0;
        }

        void Write(BinaryWriter w)
        {
            var all = new List<State>();
            if (Gear != null)
            {
                Gear.Look();
                Gear.Sync();
                double now = Now();
                for (int p = 0; p < Moves.Places(Gear.Pack); p++)
                {
                    var s = Moves.At(Gear.Pack, p);
                    for (int i = 0; i < s.Count; i++)
                        if (s.Things[i] is GearThing && ThingState.Out(s.Things[i], now, out var words, out var n)) all.Add(new State { Place = p, Nth = i, Words = words, Numbers = n });
                }
            }
            w.Write(SaveVersion);
            w.Write(all.Count);
            foreach (var s in all)
            {
                w.Write(s.Place);
                w.Write(s.Nth);
                w.Write(s.Words);
                w.Write(s.Numbers.Length);
                foreach (float f in s.Numbers) w.Write(f);
            }
        }

        void Read(BinaryReader r)
        {
            int version = r.ReadInt32();
            if (version != SaveVersion) throw new InvalidDataException($"the worn things' block is version {version}, this build reads {SaveVersion}");
            var all = new List<State>();
            int count = r.ReadInt32();
            for (int k = 0; k < count; k++)
            {
                var s = new State { Place = r.ReadInt32(), Nth = r.ReadInt32(), Words = r.ReadString(), Numbers = new float[r.ReadInt32()] };
                for (int i = 0; i < s.Numbers.Length; i++) s.Numbers[i] = r.ReadSingle();
                all.Add(s);
            }
            waiting = all;
        }

        // one frame after the load: the pack's places are filled and the old blocks have set the devices
        void FromSave()
        {
            double now = Now();
            foreach (var s in waiting)
            {
                var at = Moves.At(Gear.Pack, s.Place);
                if (at != null && s.Nth < at.Count && at.Things[s.Nth] is string) at.Things[s.Nth] = ThingState.In(at.Id, s.Words, s.Numbers, now);
                else Debug.LogWarning($"SAVE: the state of a worn thing (place {s.Place}) found no thing there");
            }
            waiting = null;
            Gear.RestUnworn();
        }
    }

    // the head light: its cell, its charge and its switch go with it
    sealed class LampWear : IWearEffect
    {
        public string Does => "light";
        public string Works => HeadLamp.I && HeadLamp.I.Worn ? HeadLamp.ThingId : null;
        public void On(WornGear who, WearRow row, GearThing t)
        {
            if (HeadLamp.I) HeadLamp.I.Put(new HeadLamp.Kept { worn = true, on = t.On, cell = new CellPower.Kept { kind = t.Cell ?? "", charge = t.Charge } });
        }
        public void Off(WornGear who, WearRow row, GearThing t)
        {
            Sync(who, row, t);
            if (HeadLamp.I) HeadLamp.I.TakeOff();
        }
        public void Sync(WornGear who, WearRow row, GearThing t)
        {
            if (!HeadLamp.I) return;
            var k = HeadLamp.I.Keep();
            t.On = k.on;
            t.Cell = string.IsNullOrEmpty(k.cell.kind) ? null : k.cell.kind;
            t.Charge = k.cell.charge;
        }
    }

    sealed class ShoesWear : IWearEffect
    {
        public string Does => "shoes";
        public string Works => Snowshoes.I && Snowshoes.I.Worn ? Snowshoes.ThingId : null;
        public void On(WornGear who, WearRow row, GearThing t) { if (Snowshoes.I) Snowshoes.I.Wear(); }
        public void Off(WornGear who, WearRow row, GearThing t) { if (Snowshoes.I) Snowshoes.I.TakeOff(); }
        public void Sync(WornGear who, WearRow row, GearThing t) { }
    }

    // the heater: the hot things in it go with it, and cool in there by their own clocks
    sealed class HeaterWear : IWearEffect
    {
        public string Does => "heater";
        public string Works => Heater.I && Heater.I.Worn ? Heater.ThingId : null;
        public void On(WornGear who, WearRow row, GearThing t)
        {
            if (!Heater.I) return;
            HotCarry.Heater = null;
            foreach (var h in t.Hot) HotCarry.PutIn(h);
            Heater.I.WornFromSave(true);
        }
        public void Off(WornGear who, WearRow row, GearThing t)
        {
            Sync(who, row, t);
            HotCarry.Heater = null;
            if (Heater.I) Heater.I.WornFromSave(false);
        }
        public void Sync(WornGear who, WearRow row, GearThing t)
        {
            t.Hot.Clear();
            t.Hot.AddRange(HotCarry.InHeater);
        }
    }
}
