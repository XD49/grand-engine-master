using System.Collections;
using System.Collections.Generic;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WORLD-CW-20: the search of the wreck and of the frozen soldiers. Run with -cw19 -cw22 -cwSeed N. Three Plays in one editor (no
    // domain reload between them): 1 = everything searched by a held F, full packs, the weight rule, the coat; 2 = the statics start
    // clean and the same seed gives the same contents; 3 = the switch off, the world as before.
    public static partial class CwProbe
    {
        static bool Cw22 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw22") >= 0;
        static bool stop22; static int play22 = 1, fails22; static string held22 = "";
        static void Next22() { play22++; set.searchOn = play22 != 3; jobs.Clear(); jobs.Push(Run22(play22)); EditorApplication.isPlaying = true; }
        static void Check22(bool ok, string what) { if (!ok) fails22++; Say($"  {(ok ? "ok  " : "FAIL")} {what}"); }
        // Systems' weights (reports/systems/sys-carry-1/weights.csv) for the things of this job
        static float Kg22(string id) => id == "matches" ? 0f : id == "scrap" ? 0.2f : id == "tin" || id == "blanket" ? 1f : id == "bar" ? 0.3f : id == "injector" || id == "flare" ? 0.5f : id == "metal" ? 4f : id == "powder tin" ? 0.2f : 1f;
        static float Weigh22(GE.Survival.Inventory.Inventory v) { float kg = 0f; foreach (var s in v.Slots) if (!s.Empty) kg += s.Count * Kg22(s.Id); return kg; }
        static string Pack22(GE.Survival.Inventory.Inventory v) { string p = ""; foreach (var s in v.Slots) if (!s.Empty) p += $"{s.Id} x{s.Count}, "; return p; }

        static IEnumerator Run22(int play)
        {
            if (play == 1) { pw0 = set.patrolAfterWakeS; pa0 = set.patrolAfterAxeS; }
            set.patrolAfterWakeS = set.patrolAfterAxeS = 1e7f; // no patrol in this run
            if (play > 1) Check22(FrozenDead.CoatC == 0f && !FrozenDead.ClothesOn && FrozenDead.SearchMove == null && CrashWatchSearch.PackTakes == null, $"Play {play} starts clean: no coat, no clothes, no search movement or weight rule left from the Play before");
            yield return Up6(); var r = CrashWatchRig.I; set.patrolAfterWakeS = set.patrolAfterAxeS = 1e7f; if (r != null) r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f;
            if (T == null || !T.Ready || r == null || !r.CrashLaid) { Say("the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 45f) yield return null; }
            var pt = O.Valley.Player.transform; var cb = Object.FindAnyObjectByType<ColdBody>(); var inv = Object.FindAnyObjectByType<LoopInventory>(); var sp = r.SpawnAt;
            { float tw = Time.time; while ((inv.Inv == null || FrozenDead.I == null || FrozenDead.I.Bodies.Count == 0) && Time.time - tw < 60f) yield return null; }
            var se = CrashWatchSearch.I; { float tw = Time.time; while (se != null && !se.Laid && Time.time - tw < 45f) yield return null; }
            var fd = FrozenDead.I; Say($"=== WORLD-CW-20 the search, seed {T.Seed}, Play {play}, the switch {(set.searchOn ? "on" : "OFF")} ===");
            Check22(fd && fd.Bodies.Count > 0, $"{(fd ? fd.Bodies.Count : 0)} frozen soldiers lie in the world");
            In5.Begin();
            void Keep() { cb.Warmth = 100f; cb.Health = 100f; }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); In5.Tick(); yield return null; } }
            IEnumerator HoldF(float s) { In5.Hold(Key.F, true); yield return Wait(s); In5.Hold(Key.F, false); yield return Wait(0.25f); }
            // stands him by a thing and turns the camera on it; ok: the game offers it
            bool aimed = false; string why = "";
            IEnumerator Aim(Vector3 at, float feetY, float dist, System.Func<bool> offered)
            {
                aimed = false; why = ""; int blocked = 0;
                // far off: he waits at the place until its ground is there (a player walks in; the probe jumps, and fell 20 m through ground not yet loaded)
                if (Flat(at - pt.position).magnitude > 40f)
                {
                    float t0 = Time.time, solid = -1f; var by = at + (Flat(sp - at).sqrMagnitude > 1f ? Flat(sp - at).normalized : Vector3.forward) * dist;
                    while (Time.time - t0 < 25f && (solid < 0f || Time.time - solid < 1f))
                    {
                        bool there = T.Ground != null && T.Ground.Contains(by.x, by.z); by.y = there ? T.Ground.SurfaceHeight(by.x, by.z) + 0.05f : feetY + 0.3f; O.Move.Place(by, 0f); Keep(); In5.Tick(); yield return null;
                        bool hit = there && Physics.Raycast(by + Vector3.up * 1.5f, Vector3.down, out var h, 2.2f, ~0, QueryTriggerInteraction.Ignore); if (!hit) solid = -1f; else if (solid < 0f) solid = Time.time;
                    }
                    float gy = T.Ground.SurfaceHeight(at.x, at.z); if (solid >= 0f) { yield return Wait(1.2f); at.y = gy + 0.3f; feetY = gy; }
                    if (solid < 0f) Say($"      the ground {Flat(at - sp).magnitude:0} m from the wake spot was not there after 25 s");
                }
                for (int a = 0; a < 12 && !aimed; a++)
                {
                    var from = at + Quaternion.Euler(0f, a * 30f, 0f) * (Flat(sp - at).sqrMagnitude > 1f ? Flat(sp - at).normalized : Vector3.forward) * dist; from.y = feetY;
                    if (T.Ground != null && T.Ground.Contains(from.x, from.z)) from.y = Mathf.Max(from.y, T.Ground.SurfaceHeight(from.x, from.z));
                    if (Physics.CheckCapsule(from + Vector3.up * 0.5f, from + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) { blocked++; if (why == "") foreach (var c in Physics.OverlapCapsule(from + Vector3.up * 0.5f, from + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) why += c.name + " "; continue; }
                    var to = Flat(at - from); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(from, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 35f; }
                    yield return Wait(0.6f);
                    for (int k = 0; k < 2 && !aimed; k++) { if (T.Camera) { var d3 = at - Cam().transform.position; T.Camera.Yaw = Mathf.Atan2(d3.x, d3.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-d3.normalized.y, -1f, 1f)) * Mathf.Rad2Deg; } yield return Wait(0.3f); aimed = offered(); }
                    if (!aimed) why += $"[stood {Flat(at - pt.position).magnitude:0.0} m off, feet {pt.position.y - at.y:+0.0;-0.0} m, camera {Vector3.Angle(Cam().transform.forward, at - Cam().transform.position):0} deg off] ";
                }
            }
            IEnumerator AtSpot(CrashWatchSearch.Spot s) => Aim(s.At, s.Root.position.y, 1.3f, () => se.Aimed == s);
            IEnumerator AtBody(FrozenDead.Body b) => Aim(b.At + Vector3.up * 0.3f, b.At.y, 1.4f, () => fd.Aimed == b);

            if (play == 3)
            {
                Check22(se == null && FrozenDead.Finds == null, "nothing at the crash can be searched, and the soldiers' search is the old one");
                var b3 = fd.Bodies[0]; yield return AtBody(b3); int c0 = inv.Inv.CountOf("scrap"), all0 = inv.Inv.Total; yield return HoldF(1.8f);
                Check22(aimed && b3.Searched && inv.Inv.CountOf("scrap") - c0 == b3.Scraps && inv.Inv.Total - all0 == b3.Scraps, $"a soldier gives his {b3.Scraps} cloth and nothing else, as before");
                End22(); yield break;
            }

            // ---- the contents, by the seed ----
            string list = ""; int wreckInj = 0, bags = 0; foreach (var s in se.Spots) { list += $"{s.Row.name} [{s.Holds}]; "; foreach (var x in s.Left) if (x.word == "injector") wreckInj += x.n; if (s.Row.model == CrashWatchSettings.FindModel.KitBag) bags++; }
            int nb = fd.Bodies.Count, si = 0, sb = 0; string far = ""; var lines = new List<string>();
            foreach (var b in fd.Bodies) { var l = se.HeldBy(b); bool i1 = l.Exists(x => x.word == "injector"), b1 = l.Exists(x => x.word == "bar"); if (i1) si++; if (b1) sb++; if (i1 || b1) lines.Add($"{b.At.x:0.0},{b.At.z:0.0} {(i1 ? "injector" : "bar")}"); if (i1) far += $"{Flat(b.At - sp).magnitude:0} m, "; }
            lines.Sort(); string now = list + string.Join(" | ", lines);
            if (play == 2)
            {
                Check22(now == held22, "the same seed gives the same contents in the same places in the second Play"); if (now != held22) { Say("      Play 1: " + held22); Say("      Play 2: " + now); }
                var s2 = se.Spots[0]; yield return AtSpot(s2); yield return HoldF(1.8f); Check22(aimed && s2.Searched && FrozenDead.CoatC == set.coatC, $"the second Play: {s2.Row.name} is searched and the coat is on"); yield return Wood22(r, cb); In5.End(); stop22 = true; EditorApplication.isPlaying = false; yield break;
            }
            held22 = now; Say("      the wreck: " + list); Say($"      soldiers with an injector lie {far}from the wake spot");
            Check22(se.Spots.Count == 8 && bags == 0 && wreckInj == set.wreckInjectors, $"{se.Spots.Count} places in the wreck, {bags} kit bags, {wreckInj} injector");
            Check22(si == Mathf.Max(1, Mathf.RoundToInt(nb * set.soldierInjector)) && sb == Mathf.RoundToInt(nb * set.soldierBar), $"of {nb} soldiers {si} have an injector and {sb} a ration bar");

            // ---- the search movement's one call site ----
            int begins = 0, stops = 0; float lastShare = 0f; FrozenDead.SearchMove = (at, sec, share) => { if (share == 0f) begins++; if (share < 0f) stops++; else lastShare = share; };
            // ---- full packs: places, weight, two injectors ----
            var V = inv.Inv; System.Func<GE.Survival.Inventory.Inventory, string, bool> rule = (v, id) => Weigh22(v) + Kg22(id) <= 150.001f;
            var injSpot = se.Spots.Find(x => x.Left.Exists(q => q.word == "injector")); var tinSpot = se.Spots.Find(x => x.Left.Exists(q => q.word == "tin") && x != injSpot) ?? se.Spots.Find(x => x.Left.Exists(q => q.word == "tin"));
            var injBody = fd.Bodies.Find(b => se.HeldBy(b).Exists(q => q.word == "injector")); var plain = fd.Bodies.Find(b => b != injBody && b.Scraps > 0);
            string Rest(CrashWatchSearch.Spot s) => string.Join(", ", s.Left.ConvertAll(q => $"{q.word} x{q.n}")); string RestB(FrozenDead.Body b) => string.Join(", ", se.HeldBy(b).ConvertAll(q => $"{q.word} x{q.n}"));
            void Fill() { V.Clear(); for (int i = 0; i < V.Size; i++) V.Add("junk" + i, "junk"); }
            void Heavy() { V.Clear(); for (int i = 0; i < 37; i++) V.Add("metal", "metal"); V.Add("tin", "tin"); V.Add("tin", "tin"); } // 150 kg
            yield return AtSpot(tinSpot); bool a1 = aimed; string r0 = Rest(tinSpot); Fill(); int t0n = V.Total; yield return HoldF(3.6f);
            Check22(a1 && Rest(tinSpot) == r0 && !tinSpot.Searched && V.Total == t0n, $"every place in the pack taken: {tinSpot.Row.name} keeps [{r0}] and can be searched again; the game said: {se.LastSaid}");
            Heavy(); float kg0 = Weigh22(V); int metal = V.CountOf("metal"); CrashWatchSearch.PackTakes = rule; yield return HoldF(1.8f);
            Check22(Rest(tinSpot) == r0 && !tinSpot.Searched && Mathf.Approximately(Weigh22(V), kg0) && metal == 37, $"a weight rule set from outside is obeyed (the gate's own rule of 150 kg, NOT the game's carry limit, which is 500 kg today): at {kg0:0.0} kg nothing more goes in: {tinSpot.Row.name} keeps [{r0}]; the game said: {se.LastSaid}");
            CrashWatchSearch.PackTakes = null; V.Clear();
            yield return AtBody(plain); bool a2 = aimed; string p0 = RestB(plain); Fill(); yield return HoldF(3.6f);
            Check22(a2 && RestB(plain) == p0 && !plain.Searched, $"every place in the pack taken: a soldier keeps [{p0}] and can be searched again");
            Heavy(); CrashWatchSearch.PackTakes = rule; yield return HoldF(1.8f); Check22(RestB(plain) == p0 && !plain.Searched, "the same for him under the gate's own 150 kg rule"); CrashWatchSearch.PackTakes = null; V.Clear();
            yield return AtBody(injBody); bool a3 = aimed; V.Add("injector", "injector"); V.Add("injector", "injector"); yield return HoldF(1.8f);
            Check22(a3 && !injBody.Searched && RestB(injBody) == "injector x1" && V.CountOf("injector") == 2, $"with two injectors on him the third stays on the soldier: [{RestB(injBody)}]");
            V.Clear();
            // ---- everything searched once by a held F ----
            var expect = new Dictionary<string, int>(); var took = new Dictionary<string, int>(); int coats = 0, mags = 0, bad = 0, done = 0;
            void Want(List<(string word, int n)> l) { foreach (var (w, n) in l) { if (w == "coat") { coats++; continue; } if (w == "magazine") { mags += n; continue; } string id = w == "matches" ? LoopInventory.Match : w == "cloth" ? "scrap" : w; expect[id] = (expect.TryGetValue(id, out int k) ? k : 0) + n; } }
            void Bank() { foreach (var s in V.Slots) if (!s.Empty) took[s.Id] = (took.TryGetValue(s.Id, out int k) ? k : 0) + s.Count; V.Clear(); }
            float felt;
            foreach (var s in se.Spots)
            {
                Want(s.Left); bool coat = s.Left.Exists(q => q.word == "coat"); yield return AtSpot(s); float c0 = SnowRig.ClothesC;
                // the 1 s hold, measured: the key is let go a frame or two late, and on slow frames that has run past 1.5 s (the one-off failures on a busy PC).
                // "early" = searched before the game itself had counted its full hold time
                var fdS = Object.FindAnyObjectByType<GE.Survival.Camp.FrozenDead>(); float gameFrom = -1f, gameHeld = -1f; In5.Hold(Key.F, true);
                void Seen() { if (!fdS) return; if (gameFrom < 0f && fdS.SearchT > 0f) gameFrom = Time.time - fdS.SearchT; if (gameHeld < 0f && s.Searched && gameFrom >= 0f) gameHeld = Time.time - gameFrom; }
                { float u = Time.time + 1.0f; while (Time.time < u) { Keep(); In5.Tick(); Seen(); yield return null; } }
                In5.Hold(Key.F, false); { float u = Time.time + 0.25f; while (Time.time < u) { Keep(); In5.Tick(); Seen(); yield return null; } }
                float needS = fdS ? fdS.settings.frozen.searchHoldS : 1.5f; bool early = s.Searched && !(gameHeld >= needS - 0.05f); if (s.Searched && !early) Say($"      (slow frames: the game itself counted a hold of {gameHeld:0.00} s on {s.Row.name} from the bot's 1 s hold, so it was searched rightly)"); yield return HoldF(1.8f);
                bool dark = s.Look.Length > 0 && s.Look[0].sharedMaterial && s.Look[0].sharedMaterial.name.Contains("searched");
                if (!aimed || early || !s.Searched || !dark) { bad++; Say($"      NOT right: {s.Row.name}: aimed {aimed}, gave way early {early}, searched {s.Searched}, dark {dark}"); } else done++;
                if (coat) { yield return Wait(0.3f); felt = SnowRig.ClothesC - c0; Check22(Mathf.Approximately(felt, set.coatC) && V.CountOf("coat") == 0, $"the coat goes on at once: clothes warmth {c0:0} -> {SnowRig.ClothesC:0} C, none in the pack"); }
                Say($"      {s.Row.name}: held [{s.Holds}], the game said: {se.LastSaid}"); Bank();
            }
            Check22(bad == 0 && done == se.Spots.Count, $"{done} of {se.Spots.Count} places in the wreck searched by a held F of 1.5 s, none by 1 s, each dark after it");
            int bdone = 0; float offG = 0f; var miss = new List<string>();
            foreach (var b in fd.Bodies) { Want(se.HeldBy(b)); yield return AtBody(b); bool ok = aimed; offG = Mathf.Max(offG, Mathf.Abs(T.Ground.SurfaceHeight(b.At.x, b.At.z) - b.At.y)); yield return HoldF(1.8f); if (ok && b.Searched) bdone++; else miss.Add($"{b.Cause} at {Flat(b.At - sp).magnitude:0} m from the wake spot: aimed {ok}, searched {b.Searched}; the snow top lies {T.Ground.SurfaceHeight(b.At.x, b.At.z) - b.At.y:+0.00;-0.00} m over him; {(why.Length > 260 ? why.Substring(0, 260) : why)}"); Bank(); }
            Check22(miss.Count == 0, $"{bdone} of {nb} soldiers searched by a held F"); foreach (var m in miss) Say("      missed: " + m); Check22(offG < 0.6f, $"every soldier lies on his ground (the worst {offG:0.00} m off; {fd.Grounded} moved there)");
            if (miss.Count == 0) { bool same = true; string t = ""; foreach (var kv in took) if (!expect.ContainsKey(kv.Key)) Say($"      (his F also picked up from the ground: {kv.Key} x{kv.Value})"); foreach (var kv in expect) { took.TryGetValue(kv.Key, out int g); if (g != kv.Value) same = false; t += $"{kv.Key} {g} of {kv.Value}, "; } Check22(same && coats == 1, $"everything came out once: {t}coats worn {coats}"); }
            { var s = se.Spots[0]; yield return AtSpot(s); float coat0 = FrozenDead.CoatC; bool offered = aimed; yield return HoldF(1.8f); Check22(!offered && s.Left.Count == 0 && V.CountOf("coat") == 0 && FrozenDead.CoatC == coat0, "a searched place is not offered again and gives nothing"); }
            Check22(begins > 0 && stops > 0 && lastShare > 0.9f, $"the search movement's call site: {begins} begun, {stops} let go early, the last share {lastShare:0.00}"); FrozenDead.SearchMove = null;
            // ---- the coat, the made clothes, a death ----
            { for (int i = 0; i < 3; i++) V.Add("scrap", "scrap"); bool made = fd.MakeClothes(); yield return Wait(0.3f); Check22(made && Mathf.Approximately(SnowRig.ClothesC, fd.settings.frozen.clothesC), $"the bench's clothes over the coat: +{SnowRig.ClothesC:0}, not both"); fd.SetClothes(false); FrozenDead.CoatC = set.coatC; yield return Wait(0.3f); }
            {
                int d0 = cb.Deaths; float t = Time.time; bool wore = Mathf.Approximately(SnowRig.ClothesC, set.coatC);
                while (Time.time - t < 60f && FrozenDead.CoatC > 0f) { if (cb.Deaths == d0) { cb.Warmth = 0f; cb.Health = Mathf.Min(cb.Health, 1f); } In5.Tick(); yield return null; } yield return Wait(0.3f);
                Check22(wore && cb.Deaths == d0 + 1 && FrozenDead.CoatC == 0f && SnowRig.ClothesC == 0f, $"he froze to death ({cb.Deaths - d0}): the coat is gone, clothes warmth {SnowRig.ClothesC:0} C, {Time.time - t:0} s after");
            }
            FrozenDead.CoatC = set.coatC; CrashWatchSearch.PackTakes = rule; FrozenDead.SearchMove = (a, b, c) => { }; // left on purpose: the next Play must not find them
            In5.End(); stop22 = true; EditorApplication.isPlaying = false;
        }
        // the words when wood is set down by a crash fire, by his own hand (Q): on flames, on embers, on a dead fire, and beside the fire
        static IEnumerator Wood22(CrashWatchRig r, ColdBody cb)
        {
            var wf = Object.FindAnyObjectByType<WoodFireRig>(); var pt = O.Valley.Player.transform; int f = -1; Vector3 stand = default; float yaw = 0f;
            for (int i = 0; i < r.FireWood.Count && f < 0; i++) // a crash fire with room for him
            {
                if (r.FireWood[i].Count == 0) continue; bool burning = false; foreach (var q in r.FireWood[i]) if (q.AnyBurning) burning = true; if (!burning) continue;
                for (int a = 0; a < 12 && f < 0; a++) { var q = r.FirePoints[i] + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 1.5f; q.y = T.Ground.SurfaceHeight(q.x, q.z); if (Mathf.Abs(q.y - r.FirePoints[i].y) > 0.4f || Physics.CheckCapsule(q + Vector3.up * 0.6f, q + Vector3.up * 1.5f, 0.35f, ~0, QueryTriggerInteraction.Ignore)) continue; f = i; stand = q; var to = Flat(r.FirePoints[i] - q); yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; }
            }
            if (f < 0) { Check22(false, "no crash fire with room for him: the wood words were not tried"); yield break; }
            var at0 = r.FirePoints[f]; Say($"      the wood words, at {r.FireName(f)}, by his own hand:");
            void Tick() { cb.Warmth = 100f; cb.Health = 100f; In5.Tick(); }
            void Look(Vector3 tgt) { var d3 = tgt - Cam().transform.position; T.Camera.Yaw = Mathf.Atan2(d3.x, d3.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-d3.normalized.y, -1f, 1f)) * Mathf.Rad2Deg; }
            void All(System.Func<WoodSeg, WoodSeg> to) { foreach (var q in wf.W.Pieces) if (!q.Held && Flat(q.Mid - at0).magnitude < 2.5f) for (int k = 0; k < q.S.Length; k++) q.S[k] = to(q.S[k]); }
            Vector3 Hot() { var m = at0; float bd = 9f; foreach (var q in wf.W.Pieces) if (!q.Held) foreach (var g in q.S) if ((g.S == SegState.Burning || g.S == SegState.Ember) && Flat(g.At - at0).magnitude < bd) { bd = Flat(g.At - at0).magnitude; m = g.At; } return m; }
            foreach (string kind in new[] { "flames", "beside", "embers", "dying", "dead" })
            {
                if (kind == "embers") yield return Armful22(r, cb, wf, stand, yaw, at0, q => Look(q + Vector3.up * 0.05f)); // after "beside": it stirs the fire
                if (kind == "embers") All(g => { if (g.S == SegState.Burning) { g.S = SegState.Ember; g.Kg = Mathf.Min(g.Kg, wf.W.Set.emberShare * g.Kg0); } return g; });
                if (kind == "dead") All(g => { if (g.S != SegState.Cold) { g.S = SegState.Ash; g.Kg = 0f; g.Kw = 0f; g.Heat = 0f; } return g; });
                O.Move.Place(stand, yaw); { float t = Time.time; while (Time.time - t < 0.5f) { Tick(); yield return null; } }
                var p = r.WreckWood(false, stand - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 0.7f, Quaternion.Euler(0f, yaw, 0f) * Vector3.right); { float t = Time.time; while (Time.time - t < 0.4f) { Tick(); yield return null; } }
                bool took = wf.TakeIntoHand(p); var tgt = kind == "dead" ? at0 : Hot(); float near = 9f, reach = 9f;
                if (kind == "beside")
                    for (int a = 0; a < 72; a++)
                    { // a point the old words called "on the fire" (within 1.6 m of its middle) with no hot wood within 0.9 m
                        var q = at0 + Quaternion.Euler(0f, a * 15f, 0f) * Vector3.forward * (1.35f - 0.1f * (a / 24)); q.y = T.Ground.SurfaceHeight(q.x, q.z); if (Flat(q - stand).magnitude < 0.8f) continue; for (int k = 0; k < 4; k++) { Look(q); Tick(); yield return null; }
                        near = r.HotNear(p, out _); reach = 9f; foreach (var g in wf.W.Groups) if (!g.Held && g.Kw > 0f) reach = Mathf.Min(reach, Flat(g.At - wf.AimPoint).magnitude); if (near > 0.9f && near < 3f && reach < ArmfulSettings.Live.feedReachM - 0.15f) { tgt = q; break; }
                    }
                { float t = Time.time; while (Time.time - t < 1.6f) { Look(tgt + Vector3.up * 0.05f); Tick(); yield return null; } }
                near = r.HotNear(p, out _); reach = 9f; foreach (var g in wf.W.Groups) if (!g.Held && g.Kw > 0f) reach = Mathf.Min(reach, Flat(g.At - wf.AimPoint).magnitude);
                if (kind == "dying") All(g => { if (g.S == SegState.Burning || g.S == SegState.Ember) { g.S = SegState.Ember; g.Kg = Mathf.Min(g.Kg, 0.022f * g.Kg0); g.Heat = Mathf.Min(g.Heat, 0.35f); } return g; }); // its last moment
                bool down = took && wf.SetDown(); string first = wf.LastSay; float t1 = Time.time, lit = -1f; string then = ""; float thenS = 0f; string was = r.CatchSaid;
                while (Time.time - t1 < (kind == "embers" || kind == "dying" ? 50f : kind == "flames" ? 15f : kind == "dead" && then == "" ? 12f : 6f) && !(lit >= 0f && Time.time - t1 > lit + 1f)) { if (lit < 0f && p.AnyBurning) lit = Time.time - t1; if (wf.LastSay != first && then == "") { then = wf.LastSay; thenS = Time.time - t1; } Tick(); yield return null; }
                string info = $"crosshair {(near > 8f ? "with no hot wood near" : $"{near * 100f:0} cm from hot wood")}, {(reach > 8f ? "no fire counted" : $"{reach:0.0} m from the fire's middle")}; the game said: \"{first}\"{(then != "" ? $", then after {thenS:0.0} s \"{then}\"" : "")}; {(lit >= 0f ? $"caught after {lit:0.0} s" : "did not catch")}"; bool onW = first.Contains("on the fire");
                if (kind == "flames") Check22(down && onW && lit >= 0f, "set on the flames: " + info);
                else if (kind == "beside") Check22(down && !onW && lit < 0f && near > 0.8f && reach < ArmfulSettings.Live.feedReachM, "set beside the fire, inside the old 1.6 m: " + info);
                else if (kind == "embers") Check22(down && onW && lit >= 0f, "set on embers with no flame: " + info);
                else if (kind == "dying") Check22(down && onW && lit >= 0f, "set on the last moment of the glow: " + info);
                else Check22(down && !onW && lit < 0f && then.Contains("the fire is out"), "set on a dead fire: " + info);
                if (wf.W.Pieces.Contains(p) && kind != "flames") wf.W.Pieces.Remove(p);
            }
        }
        static void End22() { In5.End(); Say($"RESULT cw22 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); }
    }
}
