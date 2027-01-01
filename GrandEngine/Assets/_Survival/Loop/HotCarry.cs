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
                .Optional("full_c", 20f, 1200f)
                .Optional("spent_c", 0f, 1200f)
                .Optional("heater_c", 0f, 30f)
                .Optional("pack_c", 0f, 30f)
                .Optional("heater_min", 0.1f, 600f)
                .Optional("pack_min", 0.1f, 600f)
                .OptionalText("note", 200));
        }
    }

    // one row, read once
    public sealed class HotKind
    {
        public string Id;
        public string Name;
        public float Kg;
        float startC;
        float outC;
        // the hottest it is carried at. With gear.heater_2 the row's full_c, where it has one
        public float StartC
        {
            get => HotCarry.Two && FullC > 0f ? FullC : startC;
            set => startC = value;
        }
        // at this it is out, and becomes its cold thing. With gear.heater_2 the row's spent_c, where it has one
        public float OutC
        {
            get => HotCarry.Two && SpentC > 0f ? SpentC : outC;
            set => outC = value;
        }
        // read only with gear.heater_2: the two above, the whole degrees a full-hot one gives him from the heater and from the pack, and the
        // minutes a full-hot one lasts alone in each of them, in air of -10 C
        public float FullC;
        public float SpentC;
        public float HeaterC;
        public float PackC;
        public float HeaterMin;
        public float PackMin;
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
                    FullC = Or0(r, "full_c"),
                    SpentC = Or0(r, "spent_c"),
                    HeaterC = Or0(r, "heater_c"),
                    PackC = Or0(r, "pack_c"),
                    HeaterMin = Or0(r, "heater_min"),
                    PackMin = Or0(r, "pack_min"),
                    Material = r.Text("material"),
                    Heat = HeatRule.Of(r.Text("material")),
                });
            }
            return all;
        }
        static float Or0(TableRow r, string column) => r.Has(column) ? r.Number(column) : 0f;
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

        /// <summary>PACK-SAVE-1: back from a save: as hot as it was, its first heat kept, and so many seconds not cooled yet</summary>
        public HotThing(HotKind kind, float c, float firstC, double nowS, float behindS) : this(kind, c, nowS - behindS) { FirstC = firstC; }

        public bool Out => C <= Kind.OutC;
        // a thing tells its kind, as Worn and GearThing do: a dropped bundle asks it what it is when he takes it back
        public override string ToString() => Kind.Id;

        // any length of time in one step, so a night asleep costs the same as a night awake
        public void Cool(float airC, double nowS)
        {
            float dt = (float)Math.Max(0.0, nowS - at);
            C = HeatRule.Step(C, Kind.Heat, Kind.Kg, 0f, 0f, airC, dt);
            at = nowS;
        }

        // HotClock's: the seconds it has not cooled yet, and some of them cooled at the carried pace (by: so many times faster than in the open)
        public float BehindS(double nowS) => (float)Math.Max(0.0, nowS - at);
        public void CoolCarried(float airC, float dt, float by)
        {
            C = HeatRule.Step(C, Kind.Heat, Kind.Kg, 0f, 0f, airC, dt * by);
            at += dt;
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
        public static HotThing Heater
        {
            get => inHeater.Count > 0 ? inHeater[0] : null;
            set
            {
                inHeater.Clear();
                if (value != null) inHeater.Add(value);
            }
        }
        public static float HeaterShare = 1f;
        /// <summary>Called with a thing of the heater once it is out; it is no longer in there by then</summary>
        public static Action<HotThing> HeaterOut;

        /// <summary>gear.heater_2, off: the heater holds one thing, and carried things cool and warm as the heat rule says. On: the heater holds
        /// several, and the degrees and the minutes come from the rows of hot_carry.csv (HotClock)</summary>
        public static bool Two;
        static readonly List<HotThing> inHeater = new List<HotThing>();
        public static IReadOnlyList<HotThing> InHeater => inHeater;
        public static int Room => Two ? Mathf.Max(1, Mathf.RoundToInt(HotClockSettings.Live.slots)) : 1;
        /// <summary>Puts one more in; false: it is full</summary>
        public static bool PutIn(HotThing t)
        {
            if (t == null || inHeater.Contains(t) || inHeater.Count >= Room) return false;
            inHeater.Add(t);
            return true;
        }
        public static bool TakeOut(HotThing t) => inHeater.Remove(t);
        /// <summary>Seconds until the last thing in the heater is out (gear.heater_2)</summary>
        public static float HeaterLeftS(float airC) => HotClock.AllS(inHeater, airC);

        static List<HotKind> kinds;
        /// <summary>The rows of hot_carry.csv</summary>
        public static List<HotKind> Kinds
        {
            get => kinds ?? (kinds = HotKind.Read(TableReader.Get("hot_carry")));
            set => kinds = value;
        }
        /// <summary>THE CLOCK (gear.heater_2), 0 to 1: how full the heater's ring is. Full is the most the heater can hold, all places with the thing that
        /// lasts longest, so each one put in moves it up by what it adds. It is empty at the moment the heat ends</summary>
        public static float HeaterRing(float airC)
        {
            float most = HotClock.MostS(Kinds, Room, airC);
            return most <= 0f ? 0f : Mathf.Clamp01(HeaterLeftS(airC) / most);
        }
        /// <summary>It is about to end: the last item.hot_warn_s</summary>
        public static bool HeaterEnding(float airC) => inHeater.Count > 0 && HeaterLeftS(airC) <= HotClockSettings.Live.warnS;
        /// <summary>Seconds until the last hot thing of the pack is out, as Cool last found them (gear.heater_2)</summary>
        public static float PackLeftS(float airC) => HotClock.AllS(inPack, airC, true);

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
            inHeater.Clear();
            inPack.Clear();
            kinds = null;
            HeaterOut = null;
        }

        static float Felt(HotThing t, float share, float airC, float feltCPerKw) => feltCPerKw * t.Kw(airC) / (NearM * NearM) * share;

        /// <summary>The degrees one hot thing adds from the pack</summary>
        public static float FromPackC(HotThing t, float airC, float feltCPerKw) => Two ? HotClock.Degrees(t, t.Kind.PackC, airC) : Felt(t, PackShare, airC, feltCPerKw);
        /// <summary>The degrees one hot thing adds from the heater</summary>
        public static float FromHeaterC(HotThing t, float airC, float feltCPerKw) => Two ? HotClock.Degrees(t, t.Kind.HeaterC, airC) : Felt(t, HeaterShare, airC, feltCPerKw);

        /// <summary>The degrees his hot things add to what he feels: the best one of the heater, and the best one of the pack. More of them in the pack
        /// add nothing (Lead 12-31): a full pack of stones would beat the heater</summary>
        public static float FeltC(Bag bag, float airC, float feltCPerKw)
        {
            float heater = 0f;
            foreach (var t in inHeater) heater = Mathf.Max(heater, FromHeaterC(t, airC, feltCPerKw));
            float best = 0f;
            foreach (var slot in bag.Slots)
            {
                foreach (var o in slot.Things)
                {
                    if (o is HotThing t && !inHeater.Contains(t)) best = Mathf.Max(best, FromPackC(t, airC, feltCPerKw));
                }
            }
            return heater + best;
        }

        /// <summary>Cools the heater's to now. True as one goes out</summary>
        public static bool CoolHeater(float airC, double nowS)
        {
            if (inHeater.Count == 0) return false;
            if (Two) HotClock.Cool(inHeater, airC, nowS);
            else inHeater[0].Cool(airC, nowS);
            bool went = false;
            for (int i = inHeater.Count - 1; i >= 0; i--)
            {
                var t = inHeater[i];
                if (!t.Out) continue;
                inHeater.RemoveAt(i);
                HeaterOut?.Invoke(t);
                went = true;
            }
            return went;
        }

        static readonly List<HotThing> inPack = new List<HotThing>();

        /// <summary>Cools all of them to now. Those that went out are listed in gone and are still in the bag</summary>
        public static void Cool(Bag bag, float airC, double nowS, List<HotThing> gone)
        {
            gone.Clear();
            if (Two)
            {
                inPack.Clear();
                foreach (var slot in bag.Slots)
                {
                    foreach (var o in slot.Things) if (o is HotThing h && !inHeater.Contains(h)) inPack.Add(h);
                }
                HotClock.Cool(inPack, airC, nowS, true);
                foreach (var h in inPack) if (h.Out) gone.Add(h);
                return;
            }
            foreach (var slot in bag.Slots)
            {
                foreach (var o in slot.Things)
                {
                    if (!(o is HotThing t) || inHeater.Contains(t)) continue;
                    t.Cool(airC, nowS);
                    if (t.Out) gone.Add(t);
                }
            }
        }
    }
}
