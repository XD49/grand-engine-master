using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // The director 12-29: "when we build new system we build it for the whole game". What the crash lays is a row of a table, read by one shared function: a new berm, or another wreck's, is a new row, no code.
    // The files are in the form of TABLE-READER-1 (reports/office/table-reader-1/HOW-TO-WRITE-A-TABLE.md): StreamingAssets/Tables/<table>.csv, first line the columns, first column id.
    // STAND-IN READER: Core/TableReader.cs is not on the trunk yet. When it is, Load below becomes TableReader.Get(table) and nothing else changes.
    // The land is cut before the crash world is switched on, so the crash asks for its tables itself, at every cut.
    public sealed class CrashTables
    {
        public sealed class Row
        {
            public string Id; public readonly Dictionary<string, float> Cells = new Dictionary<string, float>(); public readonly Dictionary<string, string> Texts = new Dictionary<string, string>();
            public string Word(string col) { if (Texts.TryGetValue(col, out var v)) return v; throw new KeyNotFoundException($"TABLE row {Id} has no text column {col}"); }
            public float this[string col] { get { if (Cells.TryGetValue(col, out float v)) return v; throw new KeyNotFoundException($"TABLE row {Id} has no column {col}"); } }
        }
        // the columns that are words, and the numbers that may be under 0, table by table (the shared reader's TableSpec will hold these)
        static readonly HashSet<string> words = new HashSet<string> { "crash_fires.name", "crash_fires.kind", "crash_fires.from" }, signed = new HashSet<string> { "crash_fires.bearing_deg", "crash_fires.up_m", "crash_fires.right_m" };
        static readonly Dictionary<string, Dictionary<string, Row>> tables = new Dictionary<string, Dictionary<string, Row>>(); static readonly Dictionary<string, string> texts = new Dictionary<string, string>();
        /// <summary>read every table again at its next use (a cut of the land, a new Play)</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] public static void Forget() { tables.Clear(); texts.Clear(); }
        /// <summary>the file as it reads now: part of what the kept land depends on</summary>
        public static string Text(string table) { Get(table); return texts[table]; }
        /// <summary>the rows by id. A file with one bad cell is refused whole: the table is empty and the Console says where</summary>
        public static Dictionary<string, Row> Get(string table)
        {
            if (tables.TryGetValue(table, out var t)) return t; string f = Path.Combine(Application.streamingAssetsPath, "Tables", table + ".csv"), text = "", why = null;
            { string alt = null; var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-tableDir"); if (i >= 0 && i + 1 < a.Length) alt = Path.Combine(a[i + 1], table + ".csv"); if (alt != null && File.Exists(alt)) f = alt; } // gates: a test copy
            try { text = File.ReadAllText(f); } catch (Exception e) { why = e.Message; }
            t = why == null ? Parse(table, text, out why) : new Dictionary<string, Row>(); if (why != null) { Debug.LogError($"TABLE {table}.csv refused: {why}"); t = new Dictionary<string, Row>(); }
            texts[table] = text; return tables[table] = t;
        }
        public static Dictionary<string, Row> Parse(string table, string text, out string why)
        {
            why = null; var t = new Dictionary<string, Row>(StringComparer.Ordinal); var lines = text.TrimStart('\uFEFF').Replace("\r", "").Split('\n'); var cols = lines[0].Split(',');
            if (cols[0] != "id") { why = "the first column is not id"; return t; }
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue; var c = lines[i].Split(','); if (c.Length != cols.Length) { why = $"line {i + 1} has {c.Length} cells, not {cols.Length}"; return t; }
                var r = new Row { Id = c[0].Trim() }; if (r.Id.Length == 0 || t.ContainsKey(r.Id)) { why = $"line {i + 1}: the id {r.Id} is empty or there twice"; return t; }
                for (int k = 1; k < c.Length; k++) { string at = table + "." + cols[k]; if (words.Contains(at)) { if (c[k].Trim().Length == 0) { why = $"line {i + 1} (id {r.Id}), column {cols[k]} is empty"; return t; } r.Texts[cols[k]] = c[k].Trim(); continue; } if (!float.TryParse(c[k], NumberStyles.Float, CultureInfo.InvariantCulture, out float v) || float.IsNaN(v) || float.IsInfinity(v) || (v < 0f && !signed.Contains(at))) { why = $"line {i + 1} (id {r.Id}), column {cols[k]}: \"{c[k]}\" is not a number{(signed.Contains(at) ? "" : " of 0 or more")} (use a point: 0.4)"; return t; } r.Cells[cols[k]] = v; }
                t[r.Id] = r;
            }
            if (t.Count == 0) why = "it has no rows"; return t;
        }
    }
}
