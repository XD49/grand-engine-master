using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace GE.Survival.Core
{
    // TABLE-READER-1 (home 12-29, director approved): tables as data, beside the balance sheet's reader (SheetRows), not inside it.
    // One csv per table in StreamingAssets/Tables (<name>.csv); the first line names the columns, the first column is id; each line after
    // it is a row, and a new row needs no code line. Each column has a kind (text, number, whole number, list) and limits, written once in
    // code by the area that owns the table (a class named by [assembly: TablesFrom]). One bad row refuses the whole file: the last good copy
    // of this PC is used instead (Application.persistentDataPath/Tables/<name>_last_good.csv, kept on each clean load), as the sheet does.
    // Every message names the file, the line and the column. Every scene loads the tables as Play starts. Page: reports/office/table-reader-1.
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class TablesFromAttribute : Attribute { public readonly Type Tables; public TablesFromAttribute(Type tables) { Tables = tables; } }

    public enum CellKind { Text, Number, Whole, List, Pairs }

    public sealed class TableColumn
    {
        public string Name; public CellKind Kind; public float Lo = float.NegativeInfinity, Hi = float.PositiveInfinity; public int MaxLen = 200, MaxItems = 16;
        public bool MayBeEmpty; public string Default = ""; public bool WholeAmounts = true; // Pairs: Lo/Hi limit each amount
        public bool EmptyIsUnset; // Optional: an empty cell is "not set" (TableRow.Has false), never a default and never 0
        public string[] Words; // Text: when set, the cell must be one of these words
    }

    /// <summary>A table's columns and their limits (the code side); the rows are the file's</summary>
    public sealed class TableSpec
    {
        public readonly string Name; public readonly List<TableColumn> Columns = new List<TableColumn>();
        public TableSpec(string name) { Name = name; }
        TableSpec Add(TableColumn c)
        {
            if (c.Name == "id" || Columns.Any(x => x.Name == c.Name)) throw new ArgumentException($"TABLE {Name}: column {c.Name} twice");
            Columns.Add(c); return this;
        }
        public TableSpec Text(string name, int maxLen = 200, bool mayBeEmpty = false, string dflt = "") => Add(new TableColumn { Name = name, Kind = CellKind.Text, MaxLen = maxLen, MayBeEmpty = mayBeEmpty, Default = dflt });
        public TableSpec Number(string name, float lo, float hi, bool mayBeEmpty = false, float dflt = 0f) => Add(new TableColumn { Name = name, Kind = CellKind.Number, Lo = lo, Hi = hi, MayBeEmpty = mayBeEmpty, Default = dflt.ToString(CultureInfo.InvariantCulture) });
        public TableSpec Whole(string name, int lo, int hi, bool mayBeEmpty = false, int dflt = 0) => Add(new TableColumn { Name = name, Kind = CellKind.Whole, Lo = lo, Hi = hi, MayBeEmpty = mayBeEmpty, Default = dflt.ToString(CultureInfo.InvariantCulture) });
        public TableSpec List(string name, int maxItems = 16, bool mayBeEmpty = true, int maxLen = 60) => Add(new TableColumn { Name = name, Kind = CellKind.List, MaxItems = maxItems, MayBeEmpty = mayBeEmpty, MaxLen = maxLen });
        /// <summary>A number that may be left empty, and empty means NOT SET (TableRow.Has(col) is false; Number(col) refuses), never 0:
        /// a 0 harm share would mean "cannot be harmed" (REWORK-1, the materials principle 12-29)</summary>
        public TableSpec Optional(string name, float lo, float hi, bool whole = false) => Add(new TableColumn { Name = name, Kind = whole ? CellKind.Whole : CellKind.Number, Lo = lo, Hi = hi, MayBeEmpty = true, EmptyIsUnset = true });
        /// <summary>Text that may be left empty, and empty means NOT SET (TableRow.Has(col) is false), like Optional</summary>
        public TableSpec OptionalText(string name, int maxLen = 200) => Add(new TableColumn { Name = name, Kind = CellKind.Text, MaxLen = maxLen, MayBeEmpty = true, EmptyIsUnset = true });
        /// <summary>One word out of a fixed list, or empty = NOT SET (TableRow.Has false); any other word is refused</summary>
        public TableSpec OptionalWord(string name, params string[] words) => Add(new TableColumn { Name = name, Kind = CellKind.Text, MaxLen = 200, MayBeEmpty = true, EmptyIsUnset = true, Words = words });
        /// <summary>id:amount pairs split by ; (a recipe's parts: stick:4;cloth:1). The ids are not checked against another table</summary>
        public TableSpec Pairs(string name, float lo, float hi, int maxItems = 16, bool mayBeEmpty = true, bool whole = true) => Add(new TableColumn { Name = name, Kind = CellKind.Pairs, Lo = lo, Hi = hi, MaxItems = maxItems, MayBeEmpty = mayBeEmpty, WholeAmounts = whole });
    }

    public sealed class TableRow
    {
        public string Id; public int Line; readonly Dictionary<string, string> text = new Dictionary<string, string>(); readonly Dictionary<string, float> num = new Dictionary<string, float>();
        readonly Dictionary<string, string[]> list = new Dictionary<string, string[]>(); readonly Dictionary<string, KeyValuePair<string, float>[]> pairs = new Dictionary<string, KeyValuePair<string, float>[]>();
        internal void SetPairs(string c, KeyValuePair<string, float>[] v) => pairs[c] = v;
        public IReadOnlyList<KeyValuePair<string, float>> Pairs(string col) => pairs.TryGetValue(col, out var v) ? v : throw new KeyNotFoundException($"TABLE row {Id}: no pairs column {col}");
        internal void SetText(string c, string v) => text[c] = v; internal void SetNum(string c, float v) => num[c] = v; internal void SetList(string c, string[] v) => list[c] = v;
        public string Text(string col) => text.TryGetValue(col, out var v) ? v : throw new KeyNotFoundException($"TABLE row {Id}: no text column {col}");
        public float Number(string col) => num.TryGetValue(col, out var v) ? v : throw new KeyNotFoundException(unset.Contains(col) ? $"TABLE row {Id}: {col} is not set (ask Has first)" : $"TABLE row {Id}: no number column {col}");
        /// <summary>Is this cell set: false only for an Optional column left empty</summary>
        public bool Has(string col) => !unset.Contains(col) && (num.ContainsKey(col) || text.ContainsKey(col) || list.ContainsKey(col) || pairs.ContainsKey(col));
        readonly HashSet<string> unset = new HashSet<string>(); internal void SetUnset(string c) => unset.Add(c);
        public int Whole(string col) => Mathf.RoundToInt(Number(col));
        public IReadOnlyList<string> List(string col) => list.TryGetValue(col, out var v) ? v : throw new KeyNotFoundException($"TABLE row {Id}: no list column {col}");
    }

    public sealed class Table
    {
        public string Name, From; public bool Refused, LastGood; public string Why = "";
        public readonly List<string> Faults = new List<string>(); public readonly List<TableRow> Rows = new List<TableRow>();
        readonly Dictionary<string, TableRow> byId = new Dictionary<string, TableRow>();
        internal void Add(TableRow r) { Rows.Add(r); byId[r.Id] = r; }
        public TableRow this[string id] => byId.TryGetValue(id, out var r) ? r : null;
        public bool Has(string id) => byId.ContainsKey(id);
        internal void Clear() { Rows.Clear(); byId.Clear(); }
    }

    public static class TableReader
    {
        static readonly Dictionary<string, TableSpec> specs = new Dictionary<string, TableSpec>();
        static readonly Dictionary<string, Table> loaded = new Dictionary<string, Table>();
        static bool defined;
        /// <summary>An area's table: its columns and limits. Called from a class named by [assembly: TablesFrom]</summary>
        public static void Define(TableSpec spec)
        {
            if (specs.ContainsKey(spec.Name)) throw new InvalidOperationException($"TABLE {spec.Name}: defined twice");
            specs[spec.Name] = spec;
        }
        static void DefineAll()
        {
            if (defined) return; defined = true;
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("GE.", StringComparison.Ordinal)).OrderBy(a => a.GetName().Name, StringComparer.Ordinal))
                foreach (var at in a.GetCustomAttributes(typeof(TablesFromAttribute), false).Cast<TablesFromAttribute>().OrderBy(x => x.Tables.FullName, StringComparer.Ordinal))
                    at.Tables.GetMethod("Tables", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null).Invoke(null, null);
        }
        public static IEnumerable<string> Names { get { DefineAll(); return specs.Keys.OrderBy(k => k, StringComparer.Ordinal); } }
        public static TableSpec Spec(string name) { DefineAll(); return specs.TryGetValue(name, out var s) ? s : null; }

        public static string Dir => Arg("-tableDir") ?? Path.Combine(Application.streamingAssetsPath, "Tables");
        public static string KeepDir => Arg("-tableLast") ?? Path.Combine(Application.persistentDataPath, "Tables");

        /// <summary>A table as loaded this Play (loaded now if not yet)</summary>
        public static Table Get(string name)
        {
            if (loaded.TryGetValue(name, out var t)) return t;
            var s = Spec(name); if (s == null) throw new KeyNotFoundException($"TABLE {name}: no area defines it");
            return loaded[name] = Load(s, Path.Combine(Dir, name + ".csv"), Path.Combine(KeepDir, name + "_last_good.csv"));
        }

        // every scene: the crash world and every playground (before the first scene's Awakes)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => loaded.Clear();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void LoadAll() { foreach (var n in Names) Get(n); }

        /// <summary>Reads a file against its spec. Refused: the last good copy instead (if it fits), else no rows. Clean: kept as the last good copy</summary>
        public static Table Load(TableSpec spec, string path, string keep)
        {
            string file = Path.GetFileName(path); Table t;
            if (!File.Exists(path)) { t = new Table { Name = spec.Name, Refused = true }; t.Faults.Add($"TABLE {file} refused: there is no file at {path}"); }
            else try { t = Parse(spec, File.ReadAllText(path), file); } catch (Exception e) { t = new Table { Name = spec.Name, Refused = true }; t.Faults.Add($"TABLE {file} refused: it cannot be read: {e.Message}"); }
            t.From = path;
            if (!t.Refused)
            {
                if (keep != null) try { Directory.CreateDirectory(Path.GetDirectoryName(keep)); File.Copy(path, keep, true); } catch (Exception e) { Debug.LogWarning($"TABLE {file}: the last good copy could not be kept: {e.Message}"); }
                Debug.Log($"TABLE {file} loaded: {t.Rows.Count} rows"); return t;
            }
            foreach (var f in t.Faults) Debug.LogError(f);
            Table old = null; string why = "there is none on this PC yet";
            if (keep != null && File.Exists(keep))
                try { old = Parse(spec, File.ReadAllText(keep), Path.GetFileName(keep)); if (old.Refused) { why = "it does not fit this game any more: " + old.Faults[0]; old = null; } }
                catch (Exception e) { old = null; why = "it cannot be read: " + e.Message; }
            if (old != null)
            {
                t.Clear(); foreach (var r in old.Rows) t.Add(r); t.LastGood = true;
                Debug.LogWarning($"TABLE {file}: the last good copy is used instead ({t.Rows.Count} rows): {keep}");
            }
            else { t.Clear(); t.Why = why; Debug.LogWarning($"TABLE {file}: no last good copy ({why}): the table is empty"); }
            return t;
        }

        /// <summary>Reads and judges the text; any fault refuses the whole table (no rows)</summary>
        public static Table Parse(TableSpec spec, string text, string file)
        {
            var t = new Table { Name = spec.Name };
            void Fault(string where, string what) { t.Faults.Add($"TABLE {file} refused: {where}{what}"); }
            var lines = Lines(text.TrimStart('\uFEFF'));
            int first = lines.FindIndex(l => l.Text.Trim().Length > 0);
            if (first < 0) { Fault("", "the file is empty"); t.Refused = true; return t; }
            var head = Split(lines[first].Text, out string bad); if (bad != null) { Fault($"line {lines[first].No}: ", bad); t.Refused = true; return t; }
            for (int i = 0; i < head.Count; i++) head[i] = head[i].Trim();
            if (head[0] != "id") Fault($"line {lines[first].No}, column 1: ", $"the first column must be id, not \"{head[0]}\"");
            var at = new Dictionary<string, int>();
            for (int i = 0; i < head.Count; i++)
            {
                if (i > 0 && !spec.Columns.Any(c => c.Name == head[i])) Fault($"line {lines[first].No}, column {head[i]}: ", $"the table {spec.Name} has no such column");
                if (at.ContainsKey(head[i])) Fault($"line {lines[first].No}, column {head[i]}: ", "named twice");
                at[head[i]] = i;
            }
            foreach (var c in spec.Columns) if (!at.ContainsKey(c.Name)) Fault($"line {lines[first].No}, column {c.Name}: ", "missing");
            if (t.Faults.Count > 0) { t.Refused = true; return t; }
            var ids = new Dictionary<string, int>();
            for (int li = first + 1; li < lines.Count; li++)
            {
                var ln = lines[li]; if (ln.Text.Trim().Length == 0) continue;
                var cells = Split(ln.Text, out bad); if (bad != null) { Fault($"line {ln.No}: ", bad); continue; }
                string id = cells.Count > 0 ? cells[0].Trim() : "", where = $"line {ln.No} (id {id})";
                if (cells.Count != head.Count) { Fault(where + ": ", $"{cells.Count} cells, the table has {head.Count} columns{(cells.Count > head.Count ? " (a comma in a number or in text without quotes?)" : "")}"); continue; }
                if (!IdOk(id)) { Fault(where + ", column id: ", $"\"{id}\" is not an id (small letters, digits and _)"); continue; }
                if (ids.TryGetValue(id, out int was)) { Fault(where + ", column id: ", $"the id {id} is also on line {was}"); continue; }
                ids[id] = ln.No; var row = new TableRow { Id = id, Line = ln.No }; bool ok = true;
                foreach (var c in spec.Columns)
                {
                    string v = cells[at[c.Name]].Trim(), wc = $"{where}, column {c.Name}: ";
                    if (v.Length == 0 && c.EmptyIsUnset) { row.SetUnset(c.Name); continue; }
                    if (v.Length == 0 && c.Kind != CellKind.List && c.Kind != CellKind.Pairs) { if (!c.MayBeEmpty) { Fault(wc, "empty"); ok = false; continue; } v = c.Default; }
                    switch (c.Kind)
                    {
                        case CellKind.Text:
                            if (v.Length > c.MaxLen) { Fault(wc, $"{v.Length} letters, at most {c.MaxLen}"); ok = false; }
                            else if (c.Words != null && System.Array.IndexOf(c.Words, v) < 0) { Fault(wc, $"\"{v}\" is not one of {string.Join(", ", c.Words)}"); ok = false; }
                            else row.SetText(c.Name, v); break;
                        case CellKind.Number: case CellKind.Whole:
                            if (!Num(v, out float f)) { Fault(wc, $"\"{v}\" is not a number{(v.Contains(',') ? $" (use a point: {v.Replace(',', '.')})" : "")}"); ok = false; break; }
                            if (c.Kind == CellKind.Whole && f != Mathf.Round(f)) { Fault(wc, $"{v} is not a whole number"); ok = false; break; }
                            if (f < c.Lo || f > c.Hi) { Fault(wc, $"{v} is outside {N(c.Lo)} to {N(c.Hi)}"); ok = false; break; }
                            row.SetNum(c.Name, f); break;
                        case CellKind.List:
                            var items = v.Length == 0 ? new string[0] : v.Split(';').Select(x => x.Trim()).ToArray();
                            if (items.Length == 0 && !c.MayBeEmpty) { Fault(wc, "empty"); ok = false; break; }
                            if (items.Length > c.MaxItems) { Fault(wc, $"{items.Length} items, at most {c.MaxItems}"); ok = false; break; }
                            if (items.Any(x => x.Length == 0)) { Fault(wc, "an empty item (two ; together?)"); ok = false; break; }
                            if (items.Any(x => x.Length > c.MaxLen)) { Fault(wc, $"an item longer than {c.MaxLen} letters"); ok = false; break; }
                            row.SetList(c.Name, items); break;
                        case CellKind.Pairs:
                            var ps = new List<KeyValuePair<string, float>>(); var got = new HashSet<string>(); string pf = null;
                            foreach (var raw in v.Length == 0 ? new string[0] : v.Split(';'))
                            {
                                var x = raw.Trim(); int k = x.IndexOf(':'); string pid = k < 0 ? x : x.Substring(0, k).Trim(), am = k < 0 ? "" : x.Substring(k + 1).Trim();
                                if (x.Length == 0) { pf = "an empty pair (two ; together?)"; break; }
                                if (!IdOk(pid)) { pf = $"\"{pid}\" is not an id"; break; }
                                if (am.Length == 0) { pf = $"{pid} has no amount (write {pid}:1)"; break; }
                                if (!Num(am, out float a)) { pf = $"{pid}: \"{am}\" is not a number"; break; }
                                if (c.WholeAmounts && a != Mathf.Round(a)) { pf = $"{pid}: {am} is not a whole number"; break; }
                                if (a < c.Lo || a > c.Hi) { pf = $"{pid}: {am} is outside {N(c.Lo)} to {N(c.Hi)}"; break; }
                                if (!got.Add(pid)) { pf = $"{pid} is named twice"; break; }
                                ps.Add(new KeyValuePair<string, float>(pid, a));
                            }
                            if (pf == null && ps.Count == 0 && !c.MayBeEmpty) pf = "empty";
                            if (pf == null && ps.Count > c.MaxItems) pf = $"{ps.Count} pairs, at most {c.MaxItems}";
                            if (pf != null) { Fault(wc, pf); ok = false; break; }
                            row.SetPairs(c.Name, ps.ToArray()); break;
                    }
                }
                if (ok) t.Add(row);
            }
            if (t.Faults.Count > 0) { t.Refused = true; t.Clear(); }
            return t;
        }

        // numbers: always a point, whatever the Windows region (InvariantCulture, no thousands sign)
        public static bool Num(string s, out float v) => float.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out v) && !float.IsNaN(v) && !float.IsInfinity(v);
        static string N(float f) => float.IsInfinity(f) ? (f > 0 ? "any" : "any") : f.ToString(CultureInfo.InvariantCulture);
        static bool IdOk(string id) { if (id.Length == 0 || id.Length > 64) return false; foreach (char ch in id) if (!(ch >= 'a' && ch <= 'z' || ch >= '0' && ch <= '9' || ch == '_')) return false; return true; }

        struct Ln { public int No; public string Text; }
        // the file's lines, a quoted cell may hold a line end; No: the line it starts on (1 = the first line)
        static List<Ln> Lines(string text)
        {
            var l = new List<Ln>(); var sb = new StringBuilder(); bool q = false; int no = 1, start = 1;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (ch == '"') q = !q;
                if (!q && (ch == '\n' || ch == '\r')) { if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++; l.Add(new Ln { No = start, Text = sb.ToString() }); sb.Clear(); no++; start = no; continue; }
                if (ch == '\n') no++;
                sb.Append(ch);
            }
            if (sb.Length > 0) l.Add(new Ln { No = start, Text = sb.ToString() });
            return l;
        }
        // one line into cells: commas split, "..." quotes (a "" inside is one "); bad: why it cannot be read
        static List<string> Split(string line, out string bad)
        {
            var c = new List<string>(); var sb = new StringBuilder(); bad = null; int i = 0;
            while (true)
            {
                sb.Clear();
                while (i < line.Length && line[i] == ' ') i++;
                if (i < line.Length && line[i] == '"')
                {
                    i++; bool closed = false;
                    while (i < line.Length) { if (line[i] == '"') { if (i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i += 2; continue; } closed = true; i++; break; } sb.Append(line[i++]); }
                    if (!closed) { bad = $"a quote opened in cell {c.Count + 1} is never closed"; return c; }
                    while (i < line.Length && line[i] == ' ') i++;
                    if (i < line.Length && line[i] != ',') { bad = $"text after the closing quote in cell {c.Count + 1}"; return c; }
                }
                else while (i < line.Length && line[i] != ',') { if (line[i] == '"') { bad = $"a quote inside cell {c.Count + 1} (put the whole cell in quotes and write \"\" for a quote)"; return c; } sb.Append(line[i++]); }
                c.Add(sb.ToString());
                if (i >= line.Length) return c;
                i++; // the comma
            }
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs(); int k = Array.IndexOf(a, name);
            return k >= 0 && k + 1 < a.Length ? a[k + 1] : null;
        }
    }
}
