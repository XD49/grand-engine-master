using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;
using Bag = GE.Survival.Inventory.Inventory;

[assembly: TablesFrom(typeof(GE.Survival.Loop.HotCarryTables))]

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-B: a hot thing he carries warms him and cools with time. The one heat rule (Fire/HeatRule) and nothing beside it: the
    // thing's material row says how much heat it holds and how fast it gives it off, and what it gives off is felt by the fire's own law.
    // What can be carried hot is a row of Tables/hot_carry.csv, never a name here. The embers tin is the first row.
    // The thing in its place in the pack is a HotThing, so it keeps its own temperature; a bare id in that place counts as cold.
    static class HotCarryTables
    {
        static void Tables()
        {
            TableReader.Define(new TableSpec("hot_carry")
                .Text("name", 30)
                .Text("material", 40)
                .Number("kg", 0.05f, 50f)
                .Number("start_c", 20f, 1200f)
                .Number("out_c", 0f, 1200f)
                .OptionalText("filled_from", 40)
                .Text("cold", 40)
                .OptionalText("note", 200));
        }
    }

    // one row, read once
    public sealed class HotKind
    {
        public string Id;
        public string Name;
        public float Kg;
        public float StartC;
        // at this it is out, and becomes its cold thing
        public float OutC;
        // what takes the embers (null: it is not filled, it comes hot some other way)
        public string FilledFrom;
        public string Cold;
        public string Material;
        public MaterialHeat Heat;

        public static List<HotKind> Read(Table table)
        {
            var all = new List<HotKind>();
            foreach (var r in table.Rows)
            {
                all.Add(new HotKind
                {
                    Id = r.Id,
                    Name = r.Text("name"),
                    Kg = r.Number("kg"),
                    StartC = r.Number("start_c"),
                    OutC = r.Number("out_c"),
                    FilledFrom = r.Has("filled_from") ? r.Text("filled_from") : null,
                    Cold = r.Text("cold"),
                    Material = r.Text("material"),
                    Heat = HeatRule.Of(r.Text("material")),
                });
            }
            return all;
        }
    }

    // one hot thing, in the pack or in the heater
    public sealed class HotThing
    {
        public readonly HotKind Kind;
        /// <summary>Its temperature now, and when it was made or last refilled</summary>
        public float C { get; private set; }
        public float FirstC { get; private set; }
        double at;

        public HotThing(HotKind kind, float c, double nowS)
        {
            Kind = kind;
            C = c;
            FirstC = c;
            at = nowS;
        }

        public bool Out => C <= Kind.OutC;

        // any length of time in one step, so a night asleep costs the same as a night awake
        public void Cool(float airC, double nowS)
        {
            float dt = (float)Math.Max(0.0, nowS - at);
            C = HeatRule.Step(C, Kind.Heat, Kind.Kg, 0f, 0f, airC, dt);
            at = nowS;
        }

        public void Refill(double nowS)
        {
            C = Kind.StartC;
            FirstC = C;
            at = nowS;
        }

        // what it gives off, kW
        public float Kw(float airC) => Mathf.Max(0f, C - airC) * Kind.Heat.LosesWm2K * HeatRule.AreaM2(Kind.Kg, Kind.Heat.KgM3) * 0.001f;
    }

    public static class HotCarry
    {
        // the nearest the fire's own law counts, m
        const float NearM = 0.5f;

        /// <summary>The share of a hot thing's warmth he feels from the pack (numbers.csv item.hot_pack_share)</summary>
        public static float PackShare = 0.5f;
        /// <summary>The heater's side (FOREST-ITEMS-A): the hot thing in it, outside the bag (null: empty), and the share of it he feels</summary>
        public static HotThing Heater;
        public static float HeaterShare = 1f;
        /// <summary>Called with the heater's thing once it is out; Heater is null by then</summary>
        public static Action<HotThing> HeaterOut;

        // who needs the cooling and the warmth: the embers tin's switch, the heater's. Nobody: nothing runs
        static readonly HashSet<string> needs = new HashSet<string>();
        public static bool On => needs.Count > 0;
        public static void Need(string who, bool on)
        {
            if (on) needs.Add(who);
            else needs.Remove(who);
            if (Application.isPlaying) LoopHot.Match();
        }

        // the needs stay: the switches are set before this runs or after it, by their own files
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Heater = null;
            HeaterOut = null;
        }

        static float Felt(HotThing t, float share, float airC, float feltCPerKw) => feltCPerKw * t.Kw(airC) / (NearM * NearM) * share;

        /// <summary>The degrees one hot thing adds from the pack</summary>
        public static float FromPackC(HotThing t, float airC, float feltCPerKw) => Felt(t, PackShare, airC, feltCPerKw);

        /// <summary>The degrees his hot things add to what he feels: the heater's, and the best one of the pack. More of them in the pack
        /// add nothing (Lead 12-31): a full pack of stones would beat the heater</summary>
        public static float FeltC(Bag bag, float airC, float feltCPerKw)
        {
            float heater = Heater != null ? Felt(Heater, HeaterShare, airC, feltCPerKw) : 0f;
            float best = 0f;
            foreach (var slot in bag.Slots)
            {
                foreach (var o in slot.Things)
                {
                    if (o is HotThing t && t != Heater) best = Mathf.Max(best, Felt(t, PackShare, airC, feltCPerKw));
                }
            }
            return heater + best;
        }

        /// <summary>Cools the heater's to now. True once, as it goes out</summary>
        public static bool CoolHeater(float airC, double nowS)
        {
            var t = Heater;
            if (t == null) return false;
            t.Cool(airC, nowS);
            if (!t.Out) return false;
            Heater = null;
            HeaterOut?.Invoke(t);
            return true;
        }

        /// <summary>Cools all of them to now. Those that went out are listed in gone and are still in the bag</summary>
        public static void Cool(Bag bag, float airC, double nowS, List<HotThing> gone)
        {
            gone.Clear();
            foreach (var slot in bag.Slots)
            {
                foreach (var o in slot.Things)
                {
                    if (!(o is HotThing t) || t == Heater) continue;
                    t.Cool(airC, nowS);
                    if (t.Out) gone.Add(t);
                }
            }
        }
    }
}
