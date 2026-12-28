using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;

namespace GE.Survival.Craft
{
    // CRAFT-WEIGHT-1 (Lead 12-29): ONE processing rule, built for later automation (director: "all process need to be design for later automation too").
    //  - WHAT a place does: it takes kg of an input from a carrier at its input point, runs for a time, and gives kg of an output to a carrier at its output point, with a loss share.
    //    Sawing, heating at a fire and hammering at the bench are three rows; a smelter or a charcoal kiln later is one more row, not new code.
    //  - WHO does the work is apart from that: a worker only STARTS a batch (Start). The player is one kind of worker; a machine later calls the same Start. No step needs an act only hands can do.
    //  - The carrier is the stock (ground within reach, pile, sledge today; a belt or a chest later answers the same calls).
    //  - Places sleep: only running batches are held, each with the time it ends. An idle place costs nothing; the host asks Next and calls Tick when that time has come.
    public sealed class ProcessRow
    {
        public string Id, Name, In, Out, InWord, OutWord; public bool NeedsFire, Self; // Self: the place works by itself as long as its input lies there (the fire is the worker)
        public float BatchKg => CraftNumbers.Get($"craftw.{Id}.batch_kg"); public float Share => CraftNumbers.Get($"craftw.{Id}.share"); public float SecondsPerKg => CraftNumbers.Get($"craftw.{Id}.s_per_kg");
        public float Reach(float bench) { float r = CraftNumbers.Get($"craftw.{Id}.reach_m"); return r > 0f ? r : bench; }
        public float OutKg(float inKg) => inKg * Share; public float Seconds(float inKg) => inKg * SecondsPerKg;
    }

    // a place in the world: one row, a fixed input point (pieces are taken from within its reach) and a fixed output point (pieces are set down there)
    public sealed class ProcessPlace { public ProcessRow Row; public string Name; public Vector3 InAt, OutAt; public ProcessRun Run; public bool Idle => Run == null; }

    public sealed class ProcessRun { public ProcessPlace Place; public string Worker; public float InKg, Began, Ends; public bool Taken; public float Share(float now) => Ends <= Began ? 1f : Mathf.Clamp01((now - Began) / (Ends - Began)); }

    public sealed class CraftProcess
    {
        public readonly List<ProcessRow> Rows = new List<ProcessRow>(); public readonly List<ProcessPlace> Places = new List<ProcessPlace>(); readonly List<ProcessRun> runs = new List<ProcessRun>(); readonly ICraftStock stock;
        public System.Func<Vector3, float, bool> FireBurnsNear = (at, r) => false; // asked of the fire, never written to it
        public System.Action<ProcessRun> Started, Stopped; public System.Action<ProcessRun, float> Done; // Done: the kg that came out
        public float BenchReach => CraftNumbers.Get("craftw.reach_m");
        public int Running => runs.Count; public int Ticks { get; private set; } // Ticks: how many runs were looked at, for the gate (idle places must cost none)
        public float Next { get { float t = float.MaxValue; foreach (var r in runs) t = Mathf.Min(t, r.Place.Row.NeedsFire ? r.Began : r.Ends); return t; } } // a batch at a fire is looked at on each call: the fire may die

        public CraftProcess(ICraftStock stock)
        {
            this.stock = stock;
            Rows.Add(new ProcessRow { Id = "sawing", Name = "Saw planks", In = "log", Out = "plank", InWord = "logs", OutWord = "planks" });
            Rows.Add(new ProcessRow { Id = "heating", Name = "Heat scrap", In = "metal", Out = "glow_scrap", InWord = "scrap metal", OutWord = "glowing scrap", NeedsFire = true, Self = true });
            Rows.Add(new ProcessRow { Id = "hammering", Name = "Hammer plate", In = "glow_scrap", Out = "plate", InWord = "glowing scrap", OutWord = "plate" });
        }
        public ProcessRow Find(string id) => Rows.Find(r => r.Id == id);
        public ProcessPlace AddPlace(ProcessRow row, string name, Vector3 inAt, Vector3 outAt) { var p = new ProcessPlace { Row = row, Name = name, InAt = inAt, OutAt = outAt }; Places.Add(p); return p; }
        public void RemovePlace(ProcessPlace p) { if (p.Run != null) runs.Remove(p.Run); p.Run = null; Places.Remove(p); }
        float Reach(ProcessPlace p) => p.Row.Reach(BenchReach);
        public float Have(ProcessPlace p) => stock.KgNear(p.Row.In, p.InAt, Reach(p));
        // "22 / 20 kg logs  gives 16 kg planks"
        public string Text(ProcessPlace p) { var row = p.Row; return $"{CraftBook.Kg(Have(p))} / {CraftBook.Kg(row.BatchKg)} kg {row.InWord}  gives {CraftBook.Kg(row.OutKg(row.BatchKg))} kg {row.OutWord}"; }

        public bool CanStart(ProcessPlace p, out string why)
        {
            why = ""; if (!p.Idle) { why = "working"; return false; }
            if (p.Row.NeedsFire && !FireBurnsNear(p.InAt, Reach(p))) { why = "needs a burning fire"; return false; }
            float h = Have(p); if (h + 1e-4f < p.Row.BatchKg) { why = $"needs {CraftBook.Kg(h)} / {CraftBook.Kg(p.Row.BatchKg)} kg {p.Row.InWord}"; return false; }
            return true;
        }
        // any worker starts a batch: "hands" today, a machine later. A worked row takes its input now; a place that works by itself leaves the pieces lying and swaps them at the end
        public bool Start(ProcessPlace p, string worker, float now, out string said)
        {
            if (!CanStart(p, out said)) return false; var row = p.Row; var run = new ProcessRun { Place = p, Worker = worker, InKg = row.BatchKg, Began = now };
            if (!row.Self) { float kg = stock.TakeKg(row.In, row.BatchKg, p.InAt, Reach(p)); if (kg + 1e-4f < row.BatchKg) { said = "could not take " + row.InWord; return false; } run.InKg = kg; run.Taken = true; }
            run.Ends = now + row.Seconds(run.InKg); p.Run = run; runs.Add(run); said = $"{row.Name}: {CraftBook.Kg(run.InKg)} kg {row.InWord}"; Started?.Invoke(run); return true;
        }
        // only running batches are looked at; with none running this returns at once
        public void Tick(float now)
        {
            for (int i = runs.Count - 1; i >= 0; i--)
            {
                var run = runs[i]; var p = run.Place; var row = p.Row; Ticks++;
                if (row.Self)
                {   // its pieces still lie there: the fire must still burn and he must not have carried them away, or the batch starts over
                    if ((row.NeedsFire && !FireBurnsNear(p.InAt, Reach(p))) || stock.KgNear(row.In, p.InAt, Reach(p)) + 1e-4f < run.InKg) { Drop(run, i); Stopped?.Invoke(run); continue; }
                }
                if (now < run.Ends) continue;
                if (!run.Taken) { float kg = stock.TakeKg(row.In, run.InKg, p.InAt, Reach(p)); if (kg <= 0f) { Drop(run, i); Stopped?.Invoke(run); continue; } run.InKg = kg; }
                float outKg = row.OutKg(run.InKg); stock.Put(row.Out, outKg, p.OutAt); Drop(run, i); Done?.Invoke(run, outKg);
            }
        }
        void Drop(ProcessRun run, int i) { runs.RemoveAt(i); run.Place.Run = null; }
        // a place that works by itself starts when its input lies there. The host calls this on an event (a piece set down near, the fire lit) or on a slow look, only for places near him
        public bool SelfLook(ProcessPlace p, float now) => p.Row.Self && p.Idle && CanStart(p, out _) && Start(p, p.Name, now, out _);
    }
}
