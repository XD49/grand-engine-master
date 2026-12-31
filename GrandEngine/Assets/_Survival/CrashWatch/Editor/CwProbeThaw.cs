using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.One;
using GE.Survival.Thaw;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // THAW-1: the thaw sites in the crash world. -cwThaw -cw19 -cwSeed N -mySwitches (thaw.sites on). With -cwThawOff it only reads that nothing is there.
    // The first site of each step: he is put beside it, a real fire is laid and lit beside the ice, the warmth and the speed are read. The first
    // step is thawed to the end by its fire; the others have their thaw set near the end after 40 s (said in the facts). Then the search, the
    // pack, and the coming back (the days are given to the thaw world by hand). He is kept alive and warm.
    public static partial class CwProbe
    {
        static bool CwThaw => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwThaw") >= 0;
        static IEnumerator RunThaw()
        {
            fails22 = 0; CrashWatchPatrol.ProbeOff = false; CrashWatchPatrol.ProbeHold = true; yield return Up6(); var r = CrashWatchRig.I; if (T == null || r == null || !r.CrashLaid) { Say("the crash world did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var inv = Object.FindAnyObjectByType<LoopInventory>(); pre = $"thaw_seed{seed}_"; var sp = r.SpawnAt;
            Vector3? look = null; // he looks at the site, as a player would
            void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } if (look.HasValue && T.Camera) { var d = look.Value - T.Player.transform.position; T.Camera.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; T.Camera.Pitch = 15f; } }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); yield return null; } }
            IEnumerator Until(System.Func<bool> ok, float max) { float until = Time.time + max; while (Time.time < until && !ok()) { Keep(); yield return null; } }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwThawOff") >= 0)
            {
                yield return Wait(25f); Check22(CrashWatchThaw.World == null && CrashWatchThaw.Shown.Count == 0 && !GameObject.Find("Thaw: soldier 1"), $"switch off: no thaw world (on {CrashWatchThaw.On})"); Say($"RESULT thaw off seed {T.Seed}: {fails22} FAILED"); Done(fails22 == 0 ? 0 : 1); yield break;
            }
            yield return Until(() => CrashWatchThaw.World != null && CrashWatchSearch.I && CrashWatchSearch.I.Laid && r.Fire && r.Fire.W != null, 90f); var w = CrashWatchThaw.World;
            Check22(w != null && CrashWatchSearch.I && inv != null && inv.Inv != null, "the thaw world, the search and the pack are up"); if (w == null || inv == null) { Done(1); yield break; }
            Say($"=== THAW-1, seed {T.Seed}: {w.Sites.Count} sites{(w.Short.Count > 0 ? "; SHORT " + string.Join(", ", w.Short) : "")} ===");
            void Places(string when)
            {
                float pair = 1e9f, low = 1e9f, far = 0f; int bad = 0; for (int i = 0; i < w.Sites.Count; i++) { var s = w.Sites[i]; float d = (s.At - new Vector2(sp.x, sp.z)).magnitude; low = Mathf.Min(low, d); far = Mathf.Max(far, d); if (!CrashWatchThaw.Ground(r, s.Kind, s.At)) bad++; for (int k = i + 1; k < w.Sites.Count; k++) pair = Mathf.Min(pair, (s.At - w.Sites[k].At).magnitude); }
                Say($"  {when}: {string.Join("; ", w.Sites.Select(s => $"{s.Kind.Id} {s.N + 1} at {s.At.x:0},{s.At.y:0} ({(s.At - new Vector2(sp.x, sp.z)).magnitude:0} m)"))}"); Check22(bad == 0, $"{when}: every site on even dry ground, off the sleepers ({bad} not)"); Check22(pair >= CrashWatchThaw.OthersM, $"{when}: the nearest two {pair:0} m apart; {low:0} to {far:0} m from the crash");
            }
            Places("as made"); int Want(ThawKind k) => GE.Survival.Place.Places.Wanted(k.Id); foreach (var k in CrashWatchThaw.Kinds) if (Want(k) > 0) Check22(w.Sites.Count(s => s.Kind == k) == Want(k) || w.Sites.Any(s => s.Kind == k) && w.Short.Any(x => x.StartsWith(k.Id + ":")), $"{k.Id}: {w.Sites.Count(s => s.Kind == k)} of {Want(k)} (places.csv)");
            var calls = new Dictionary<string, int>(); CrashWatchThaw.Calls = (s, at, much, dt) => { calls.TryGetValue(s.Kind.Id, out int n); calls[s.Kind.Id] = n + 1; };
            var W0 = r.Fire.W; var done = new List<ThawSite>();
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwThawFires") >= 0)
            {   // a small and a big fire, neither fed: the warmth at the ice, second by second; the time of every step is counted from it by the rule (the fire stands the same 0.9 m off the ice at all three)
                float night = DayClock.NightS(O.Clock.S); var sites = w.Sites.Where(x => x.Kind.Id == "machine").Take(2).Concat(w.Sites.Where(x => x.Kind.Id == "crate").Take(1)).ToList(); int fi = 0; Vector3 Gd(Vector3 p) { p.y = r.GroundY(p.x, p.z); return p; }
                foreach (var (what, twigs, sticks, logs, logM) in new[] { ("small", 6, 6, 2, 0.45f), ("middle", 6, 8, 5, 0.7f), ("biggest", 6, 10, 12, 1.1f) })
                {
                    var s = sites[fi++]; if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwThawMiddle") >= 0 && what != "middle") continue; /* the one fire alone */ var k = s.Kind; var side = Quaternion.Euler(0f, s.FaceDeg, 0f) * Vector3.right; var c0 = new Vector3(s.At.x, 0f, s.At.y); var stand = Gd(c0 + side * (0.5f * k.Size.x + 3.6f)); T.Player.Teleport(stand + Vector3.up * 0.5f, s.FaceDeg - 90f);
                    yield return Until(() => CrashWatchThaw.Shown.Any(x => x.Site == s), 40f); yield return Wait(3f); T.Player.Teleport(Gd(stand) + Vector3.up * 0.3f, s.FaceDeg - 90f); yield return Wait(1.5f); var l = CrashWatchThaw.Shown.FirstOrDefault(x => x.Site == s); if (l == null) { Check22(false, "the site stands"); continue; }
                    var fs = Gd(c0 + side * (0.5f * k.Size.x + 0.9f)); var tw = new List<GE.Survival.Fire.WoodPiece>(); float kg = 0f;
                    void Lay(string kind, float len, float deg, float off, float up) { var dir = new Vector3(Mathf.Cos(deg * Mathf.Deg2Rad), 0f, Mathf.Sin(deg * Mathf.Deg2Rad)); var p0 = fs + dir * off + Vector3.up * up; var p = W0.Make(kind, 0.02f, p0 - dir * len * 0.5f, p0 + dir * len * 0.5f); W0.Pieces.Add(p); r.Fire.PlaceAt(p, p0, dir, true); foreach (var g in p.S) kg += g.Kg0; if (kind == "twig") tw.Add(p); }
                    for (int i = 0; i < twigs; i++) Lay("twig", 0.5f, i * 60f + 20f, 0.12f, 0.05f); for (int i = 0; i < sticks; i++) Lay("stick", 0.7f, i * 360f / sticks + 50f, 0.18f, 0.1f); for (int i = 0; i < logs; i++) Lay("log", logM, i * 360f / logs, 0.3f, 0.14f + 0.05f * (i / 4));
                    foreach (var p in tw) W0.Light(p, p.A, false); var need = CrashWatchThaw.Kinds.ToDictionary(x => x.Id, _ => 0f); var took = CrashWatchThaw.Kinds.ToDictionary(x => x.Id, _ => -1f); float t0 = Time.time, note = 0f, sum = 0f, last = t0, live = 0f; string tr = ""; bool wentOut = false; float cap = what == "middle" ? 2700f : 640f; // each fire is watched until it is out or every kind is done; 400 s cut the middle one off as it burned (laptop, 31 Dec)
                    while (Time.time - t0 < cap && took.Values.Any(v => v < 0f))
                    {
                        Keep(); s.Thaw = 0f; float now = Time.time, dt = now - last; last = now; float ic = CrashWatchThaw.IceC(r.Fire, l), icS = CrashWatchThaw.FireC(W0, fs - side * 2.2f), kw = 0f; bool flame = false; foreach (var g in W0.Groups) if (!g.Held && Flat(g.At - fs).magnitude < 3f) { kw += g.Kw; if (g.Burning > 0) flame = true; } sum += ic * dt; if (flame) live = now - t0;
                        foreach (var x in CrashWatchThaw.Kinds) if (took[x.Id] < 0f) { need[x.Id] += ThawRule.Rate(x, x.Id == "sleeper" ? icS : ic, flame, night) * dt; if (need[x.Id] >= 1f) took[x.Id] = now - t0; }
                        if (now - t0 >= note) { note += now - t0 < 400f ? 15f : 60f; tr += $"{now - t0:0} s: {kw:0} kW {ic:0} C ({icS:0} at the sleeper's 2.2 m){(flame ? "" : " no flame")}; "; } if (!flame && now - t0 > 60f && now - t0 - live > 20f) { wentOut = true; break; } yield return null;
                    }
                    Say($"  FIRE {what} ({kg:0.0} kg of wood, {logs} logs of {logM:0.00} m, not fed), {Flat(fs - c0).magnitude - 0.5f * k.Size.x:0.0} m off the ice: {tr}mean {sum / Mathf.Max(1f, Time.time - t0):0} C; flames to {live:0} s"); foreach (var x in CrashWatchThaw.Kinds) Say($"  TIME {what} {x.Id}: {(took[x.Id] >= 0f ? $"{took[x.Id] / 60f:0.0} minutes" : $"not done, {100f * need[x.Id]:0} % when {(wentOut ? "it went out" : "THE TEST STOPPED, the fire still burned")}")}"); Check22(wentOut || took.Values.All(v => v >= 0f), $"{what}: watched to its end, or until every kind was done");
                }
                Say($"RESULT thaw fires seed {T.Seed}: {fails22} FAILED"); Done(fails22 == 0 ? 0 : 1); yield break;
            }
            foreach (var k in CrashWatchThaw.Kinds)
            {
                if (Want(k) == 0) continue;
                var s = w.Sites.First(x => x.Kind == k); var at = new Vector3(s.At.x, 0f, s.At.y); look = at; var side = Quaternion.Euler(0f, s.FaceDeg, 0f) * Vector3.right; float out1 = 0.5f * k.Size.x + 0.9f;
                Vector3 On(Vector3 p) { p.y = r.GroundY(p.x, p.z); return p; } var stand = On(at + side * (out1 + 1.7f)); T.Player.Teleport(stand + Vector3.up * 0.5f, s.FaceDeg - 90f);
                yield return Until(() => CrashWatchThaw.Shown.Any(x => x.Site == s), 40f); yield return Wait(3f); stand = On(stand); T.Player.Teleport(stand + Vector3.up * 0.3f, s.FaceDeg - 90f); yield return Wait(1.5f);
                var l = CrashWatchThaw.Shown.FirstOrDefault(x => x.Site == s); Check22(l != null, $"{k.Id}: stands when he is near"); if (l == null) continue; at = l.Root.position;
                float worst = -9f; for (int i = 0; i < 4; i++) { var c = l.Root.TransformPoint(new Vector3(((i & 1) == 0 ? 0.5f : -0.5f) * k.Size.x, 0f, ((i & 2) == 0 ? 0.5f : -0.5f) * k.Size.z)); worst = Mathf.Max(worst, c.y - 0.4f - r.GroundY(c.x, c.z)); }
                Check22(worst <= 0f, $"{k.Id}: no corner of the ice hangs ({worst:0.00} m against the snow)"); Check22(!CrashWatchSearch.I.Spots.Any(x => x.Word == k.Word), $"{k.Id}: nothing to search while it is in the ice");
                Say($"  {k.Id}: he reads \"{r.Fire.SayNow}\""); { var c = T.Camera.Cam.transform; Say($"  {k.Id}: the camera looks {Vector3.Angle(c.forward, at + Vector3.up * 0.5f * k.Size.y - c.position):0} degrees off its middle, {Vector3.Angle(Flat(c.forward), Flat(at - c.position)):0} sideways"); Check22(r.Fire.SayNow.Contains(k.Word), $"{k.Id}: he reads what it is"); } Shot($"{k.Id}_1_in_the_ice", at + side * 4.2f + l.Root.forward * 2.2f + Vector3.up * 1.9f, at + Vector3.up * 0.4f, "the site as found"); yield return Wait(0.5f);
                // ---- a real fire beside the ice ----
                var fs = On(at + side * out1); var mineP = new List<GE.Survival.Fire.WoodPiece>(); var tw = new List<GE.Survival.Fire.WoodPiece>();
                void Lay(string kind, float len, float deg, float off, float up) { var dir = new Vector3(Mathf.Cos(deg * Mathf.Deg2Rad), 0f, Mathf.Sin(deg * Mathf.Deg2Rad)); var p0 = fs + dir * off + Vector3.up * up; var p = W0.Make(kind, 0.02f, p0 - dir * len * 0.5f, p0 + dir * len * 0.5f); W0.Pieces.Add(p); r.Fire.PlaceAt(p, p0, dir, true); mineP.Add(p); if (kind == "twig") tw.Add(p); }
                for (int i = 0; i < 6; i++) Lay("twig", 0.5f, i * 60f + 20f, 0.12f, 0.05f); for (int i = 0; i < 6; i++) Lay("stick", 0.7f, i * 60f + 50f, 0.18f, 0.1f); for (int i = 0; i < 4; i++) Lay("log", 0.45f, i * 90f, 0.3f, 0.14f);
                string lit = string.Join(" ", tw.Select(p => W0.Light(p, p.A, false).ToString())); float t1 = Time.time, most = 0f, note = 0f, reachFull = -1f; string trace = ""; bool whole = k.Id == "soldier"; float limit = whole ? 420f : 40f; string word = "";
                while (Time.time - t1 < limit && !s.Thawed)
                {
                    Keep(); most = Mathf.Max(most, s.IceC); if (reachFull < 0f && s.IceC >= k.FullC) reachFull = Time.time - t1; if (s.Rate > 0f && r.Fire.SayNow.Contains(": the ice")) word = r.Fire.SayNow;
                    if (Time.time - t1 >= note) { note += whole ? 30f : 10f; trace += $"{Time.time - t1:0} s: {s.IceC:0} C, {100f * s.Thaw:0} %; "; } yield return null;
                }
                float share = s.Thaw, took = Time.time - t1; Say($"  {k.Id}: lit {lit}; {trace}warmest {most:0} C, full speed (from {k.FullC:0} C) after {reachFull:0} s"); Check22(share > 0f, $"{k.Id}: a small fire beside it melts it ({100f * share:0} % in {took:0} s; at full speed the whole takes {k.Nights * DayClock.NightS(O.Clock.S) / 60f:0.0} minutes)"); Check22(word.Length > 0 || s.Thawed, $"{k.Id}: he reads that it melts (\"{word}\")");
                if (whole) Check22(s.Thawed, $"{k.Id}: thawed to the end by its fire, no help ({took:0} s)");
                else { Shot($"{k.Id}_2_the_fire", at + side * 4.2f + l.Root.forward * 2.2f + Vector3.up * 1.9f, at + Vector3.up * 0.4f, "its fire after 40 s"); yield return Wait(0.5f); s.Thaw = 0.995f; Say($"  {k.Id}: FORCED: its thaw set to 99.5 %"); yield return Until(() => s.Thawed, 120f); Check22(s.Thawed, $"{k.Id}: the last of the ice goes by the fire"); }
                if (!s.Thawed) continue; yield return Wait(1.5f); Shot($"{k.Id}_3_thawed", at + side * 4.2f + l.Root.forward * 2.2f + Vector3.up * 1.9f, at + Vector3.up * 0.3f, "thawed"); yield return Wait(0.5f); Check22(!l.Ice, $"{k.Id}: the ice is gone");
                foreach (var p in mineP) W0.Pieces.Remove(p); yield return Wait(1f);
                var spot = CrashWatchSearch.I.Spots.FirstOrDefault(x => x.Word == k.Word); Check22(spot != null && s.Left.Count > 0, $"{k.Id}: now a place to search, holding {string.Join(", ", s.Left.Select(x => $"{x.word} x{x.n}"))}"); if (spot == null) continue;
                var near = On(at + side * (0.5f * k.Size.x + 0.8f)); T.Player.Teleport(near + Vector3.up * 0.3f, s.FaceDeg - 90f); yield return Wait(2f); { var c = T.Camera.Cam.transform; Say($"  {k.Id}: he is {Flat(spot.At - T.Player.transform.position).magnitude:0.00} m from it (reach {r.S.searchReachM:0.0}), the look {Vector3.Angle(c.forward, spot.At - c.position):0} degrees off it (limit {r.S.searchAimDeg:0})"); } Check22(Flat(spot.At - T.Player.transform.position).magnitude <= r.S.searchReachM, $"{k.Id}: within reach where he can stand beside it");
                string Pack() => string.Join(", ", new[] { "scrap", "lens", "wire", "core", "moving_part", "chip", "heater" }.Select(x => $"{x} {inv.Inv.CountOf(x)}")); string before = Pack(); string got = CrashWatchSearch.I.Search(spot); Say($"  {k.Id}: \"{CrashWatchSearch.I.LastSaid}\"; the pack {before} -> {Pack()}"); Check22(got.Length > 0, $"{k.Id}: the search gives something");
                if (s.Left.Count > 0) { Say($"  {k.Id}: left lying {string.Join(", ", s.Left.Select(x => $"{x.word} x{x.n}"))} (no room): the probe clears it"); s.Left.Clear(); CrashWatchSearch.I.Search(spot); } yield return Wait(1.5f); Check22(s.Emptied, $"{k.Id}: emptied, its days run"); if (s.Emptied) done.Add(s);
            }
            Say($"  calls for the patrol: {(calls.Count == 0 ? "none" : string.Join(", ", calls.Select(x => $"{x.Key} {x.Value}")))}"); Check22(calls.Count == 1 && calls.ContainsKey("machine"), "only the machine calls the patrol");
            // ---- the coming back ----
            look = null; var was = done.ToDictionary(s => s, s => s.At); T.Player.Teleport(sp + Vector3.up * 0.5f, 0f); yield return Wait(2f); var moved = new List<ThawSite>(); float day = DayClock.CycleS(O.Clock.S); var hp = T.Player.transform.position; var him = new Vector2(hp.x, hp.z);
            double early = 0.8 * done.Select(s => s.Kind.BackDays).DefaultIfEmpty(1f).Min(), late = done.Select(s => s.Kind.BackDays).DefaultIfEmpty(1f).Max() + 1.0; /* thaw_sites.csv back_days */ w.Step(early * day, him, 80f, moved); Check22(moved.Count == 0, $"after {early:0.#} days none is back ({moved.Count})"); w.Step((late - early) * day, him, 80f, moved); Check22(done.Count == 3 && moved.All(s => !s.Emptied && s.Thaw == 0f && (s.At - him).magnitude >= 80f), $"after {late:0.#} days {moved.Count} of {done.Count} are back, whole again: {string.Join("; ", moved.Select(s => $"{s.Kind.Id} {(s.At - was[s]).magnitude:0} m from its old place ({s.Back})"))}");
            // never the old place; an empty site is right only when no place is free: asked again here, not taken from the site's own word
            foreach (var s in done) { bool same = (s.At - was[s]).magnitude < 60f, other = w.OtherFree(s, him, 80f); Check22(s.Emptied ? !other : !same, $"{s.Kind.Id}: {(s.Emptied ? $"stays empty, a place free for it: {other}" : same ? "back at or beside its OLD place" : "lies elsewhere")}"); }
            Say($"  WAITING: {w.Waiting} of {w.Sites.Count} sites are emptied, their days are over and no place is free"); Check22(w.Waiting == done.Count - moved.Count, "the count of waiting sites is the count of those not back"); Places("after the coming back");
            yield return Wait(2f); var sv = w.Save(); var two = new ThawWorld(T.Seed, null); Check22(two.Load(sv, CrashWatchThaw.Kinds) && two.Save() == sv, $"the state as text ({sv.Length} letters) reads back the same");
            CrashWatchThaw.Calls = null; Say($"RESULT thaw seed {T.Seed}: {fails22} FAILED"); Done(fails22 == 0 ? 0 : 1);
        }
    }
}
