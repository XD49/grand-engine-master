using System;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;

namespace GE.Survival.Machines
{
    public enum PartKind
    {
        core,
        part,
        plate,
    }

    public sealed class PartRow
    {
        public string Id;
        public PartKind Kind;
        public float Health;
        public string Material;
        // a plate: the parts behind it
        public IReadOnlyList<string> Covers;
        // null: nothing to take
        public string Gives;
        public float Works;
    }

    public sealed class MachineRow
    {
        public string Id;
        public string Name;
        public float Health;
        public float TierX;
        public float StopS;
        public float RestS;
        public float PushM;
        public float StaggerS;
        public bool HitBreaksBite;
        public float Bite;
        public float BiteWindS;
        public float BiteEveryS;
        public float CoreSpoils;
        public float CoreBlast;
        public float CoreBlastM;
        public readonly List<PartRow> Parts = new List<PartRow>();

        public PartRow Part(string id) => Parts.FirstOrDefault(p => p.Id == id);
        /// <summary>The plates over a part. None: it lies open</summary>
        public IEnumerable<PartRow> Over(string part) => Parts.Where(p => p.Kind == PartKind.plate && p.Covers.Contains(part));
    }

    // All machines, read once: the world's, the same for every player. A row that names what is not there is left out and told
    public sealed class MachineBook
    {
        // what the bare body is made of
        public const string Body = "machine_body";

        public readonly Dictionary<string, MachineRow> Machines = new Dictionary<string, MachineRow>();
        public readonly List<string> Faults = new List<string>();
        readonly Table materials;

        public MachineBook(Func<string, Table> table)
        {
            materials = table("materials");
            foreach (var r in table("machines").Rows)
                Machines[r.Id] = new MachineRow
                {
                    Id = r.Id,
                    Name = r.Text("name"),
                    Health = r.Number("health"),
                    TierX = r.Number("tier_x"),
                    StopS = r.Number("stop_s"),
                    RestS = r.Number("rest_s"),
                    PushM = r.Number("push_m"),
                    StaggerS = r.Number("stagger_s"),
                    HitBreaksBite = r.Whole("hit_breaks_bite") == 1,
                    Bite = r.Number("bite"),
                    BiteWindS = r.Number("bite_wind_s"),
                    BiteEveryS = r.Number("bite_every_s"),
                    CoreSpoils = r.Number("core_spoils"),
                    CoreBlast = r.Number("core_blast"),
                    CoreBlastM = r.Number("core_blast_m"),
                };
            foreach (var r in table("machine_parts").Rows)
                ReadPart(r);
            foreach (var m in Machines.Values)
                foreach (var p in m.Parts)
                    foreach (var c in p.Covers)
                        if (m.Part(c) == null)
                            Faults.Add($"TABLE machine_parts.csv: {p.Id} covers {c}, which {m.Id} does not have");
        }

        void ReadPart(TableRow r)
        {
            if (!Machines.TryGetValue(r.Text("machine"), out var m))
            {
                Fault(r, $"no machine {r.Text("machine")}");
                return;
            }
            if (!Enum.TryParse(r.Text("kind"), false, out PartKind kind) || kind.ToString() != r.Text("kind"))
            {
                Fault(r, $"{r.Text("kind")} is not core, part or plate");
                return;
            }
            if (!materials.Has(r.Text("material")))
            {
                Fault(r, $"no material {r.Text("material")}");
                return;
            }
            if (kind != PartKind.core && r.Number("health") <= 0f)
            {
                Fault(r, "a part or a plate needs health");
                return;
            }
            m.Parts.Add(new PartRow
            {
                Id = r.Id,
                Kind = kind,
                Health = r.Number("health"),
                Material = r.Text("material"),
                Covers = r.List("covers"),
                Gives = r.Has("gives") ? r.Text("gives") : null,
                Works = r.Number("works"),
            });
        }

        void Fault(TableRow r, string what) => Faults.Add($"TABLE machine_parts.csv: {r.Id} is left out: {what}");

        /// <summary>The share of a kind of harm this material takes. A kind or a material without a cell: the whole hit, as Items/Harm.cs</summary>
        public float Share(string material, string harm)
        {
            var r = materials[material];
            return r != null && !string.IsNullOrEmpty(harm) && r.Has(harm) ? r.Number(harm) : 1f;
        }
    }
}
