using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine
{
    // TONIGHT-CHECK (Coder 4, 12-09): a scripted fresh-start run of ring 1 in Graybox, batch only, logs only ("TCHK ...").
    //   Unity -batchmode -projectPath ... -executeMethod GrandEngine.TonightCheck.Run -logFile x.log   (exits itself)
    // Set the knobs in the knobs.csv working copy first (Knobs.Set is wiped at Play start), with ring1_save_load 0: the run never
    // reads the real save, and the save path is moved to Logs/ on the first frame, so the director's ring1_save.json is never touched.
    // Script: walk (In.FakeMove) to the nearest snag and scrap, hold E (In.FakeHeld) on each, make the pick and the campfire with the
    // recipe window's own call (Cmds.CraftAdd), set the campfire down outside the warm, feed it wood, eat a ration by it (hold E),
    // walk home, then stand by the bunk for ring1 minutes of game time at x4 and log raids, deaths and errors.
    [InitializeOnLoad]
    public static class TonightCheck
    {
        const string Flag = "tchk_run";
        static double t0; static int errors; static readonly List<string> errs = new List<string>();
        static int stage = -1; static float st, minWarm = 999f, lastProg; static Vector3 start, lastPos; static int target = -1;
        static readonly Queue<int> route = new Queue<int>();
        static bool stWarn, stOn, homeHot = true; static float soakStart; static int raids, deaths; static bool raidOn, wasDead; static float minHp = 999f;

        static TonightCheck()
        {
            if (!SessionState.GetBool(Flag, false)) return;
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception) { errors++; if (errs.Count < 6 && !errs.Contains(m)) errs.Add(m.Length > 200 ? m.Substring(0, 200) : m); } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }

        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetBool(Flag, true); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static void Log(string s) => Debug.Log($"TCHK [{Time.time:0.0}s] " + s);
        static float Flat(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }
        static PlayerState P => Players.Get(0);
        static string Inv(Engineer en) => $"scrap {en.CountOf(OreType.Scrap)} wood {en.CountOf(OreType.Wood)} coal {en.CountOf(OreType.Coal)} ration {en.CountOf(OreType.Ration)} pick {en.CountOf(OreType.Pick)} campfire {en.CountOf(OreType.Campfire)}";

        static int NearestOf(Gather.Kind k, Vector3 from, HashSet<int> skip)
        {
            int best = -1; float bd = 1e9f;
            for (int i = 0; i < Gather.Spots.Count; i++) { var s = Gather.Spots[i]; if (s.kind != k || s.Taken || skip.Contains(i)) continue; float d = Flat(s.pos, from); if (d < bd) { bd = d; best = i; } }
            return best;
        }

        static void Steer(Engineer en, Vector3 to)
        {
            var d = to - en.transform.position; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) { In.FakeMove = Vector2.zero; return; }
            d.Normalize();
            float yaw = Fight.Blend > 0.5f ? Fight.Yaw : IsoCamera.I ? IsoCamera.I.Yaw : 45f;
            var fwd = Quaternion.Euler(0, yaw, 0) * Vector3.forward; var right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            In.FakeMove = new Vector2(Vector3.Dot(d, right), Vector3.Dot(d, fwd));
        }

        static void Step()
        {
            if (!EditorApplication.isPlaying)
            {
                if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("TCHK FAILED: no Play in 150 s"); Done(3); }
                return;
            }
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Log("FAILED: out of real time (25 min)"); Finish(); return; }
            var en = Engineer.I;
            if (!en) { if (Time.time > 30f) { Log("FAILED: no engineer after 30 s"); Done(3); } return; }
            if (P.warm >= 0f) minWarm = Mathf.Min(minWarm, P.warm);
            if (en.Dead && !wasDead) { deaths++; Log($"DEATH #{deaths} at {Flat(en.transform.position, Ring1.Base):0} m from base, warmth {P.warm:0}, raiders {Raider.All.Count}"); }
            wasDead = en.Dead;
            bool r = Raider.All.Count > 0; if (r && !raidOn) { raids++; Log($"RAID #{raids}: {Raider.All.Count} raiders"); } if (!r && raidOn) Log("raid over"); raidOn = r;
            if (Storm.Warning != stWarn) { stWarn = Storm.Warning; if (stWarn) Log("blizzard WARNING"); }
            if (Storm.On != stOn) { stOn = Storm.On; Log(stOn ? $"BLIZZARD #{Storm.Count} (cold x{Storm.ColdMult}), player {Flat(en.transform.position, Ring1.Base):0} m from base, warmth {P.warm:0}" : "blizzard over"); }
            bool hl = Heat.HotAt(Ring1.BunkPos); if (hl != homeHot) { homeHot = hl; Log($"home heat at the bunk: {(hl ? "HOT" : "NOT HOT (out or wrecked)")}, ruins {Ruin.All.Count}"); }
            st += Time.deltaTime;
            switch (stage)
            {
                case -1: Begin(en); break;
                case 0: Walk(en); break;
                case 1: Make(en); break;
                case 2: Fire(en); break;
                case 3: Home(en); break;
                case 4: Soak(en); break;
            }
        }

        static void Begin(Engineer en)
        {
            if (Time.time < 3f) return;
            Ring1Save.PathForTest = System.IO.Path.Combine(Application.dataPath, "../Logs/tchk_save.json");
            start = en.transform.position;
            Log($"knobs: inv_slots {Knobs.GetI("ring1_inv_slots", 0)} gather {Knobs.GetI("ring1_gather_on", 0)} campfire {Knobs.GetI("ring1_campfire_on", 0)} pace_v2 {Knobs.GetI("ring1_pace_v2", 0)} weather {Knobs.GetI("ring1_weather_on", 0)} storm {Knobs.GetI("ring1_storm_on", 0)} turret {Knobs.GetI("turret", 0)} save_load {Knobs.GetI("ring1_save_load", 1)}; ore seed {OrePatches.Seed}");
            Log($"start {Flat(start, Ring1.Base):0.0} m from base; {Gather.Spots.Count} spots; warm at start {Heat.WarmAt(start)}; warmth {P.warm:0} s; carry: {Inv(en)}");
            var none = new HashSet<int>();
            foreach (Gather.Kind k in new[] { Gather.Kind.Snag, Gather.Kind.Scrap, Gather.Kind.Coal, Gather.Kind.Crate })
            {
                var ds = new List<float>(); foreach (var s in Gather.Spots) if (s.kind == k) ds.Add(Flat(s.pos, start)); ds.Sort();
                Log($"  {k}: {ds.Count}, nearest from the start {string.Join(", ", ds.GetRange(0, Mathf.Min(4, ds.Count)).ConvertAll(x => x.ToString("0")))} m");
            }
            // where the warm ends on the way to the nearest snag
            int sn = NearestOf(Gather.Kind.Snag, start, none);
            if (sn >= 0) { var p = Gather.Spots[sn].pos; float edge = -1f; for (float f = 0; f <= 1f; f += 0.01f) if (!Heat.WarmAt(Vector3.Lerp(start, p, f))) { edge = f * Flat(start, p); break; } Log($"  warm ends {edge:0} m out on the way to the nearest snag ({Flat(start, p):0} m)"); }
            // route: snags until 6 wood (pick 2 + campfire 3 + 1 to feed), scrap chunks until the pick's 3 (pile scrap counts too)
            var skip = new HashSet<int>(); var at = start; int wood = 0, scrap = en.CountOf(OreType.Scrap);
            while (wood < 6) { int i = NearestOf(Gather.Kind.Snag, at, skip); if (i < 0) break; route.Enqueue(i); skip.Add(i); at = Gather.Spots[i].pos; wood += 2; }
            while (scrap < 3) { int i = NearestOf(Gather.Kind.Scrap, at, skip); if (i < 0) break; route.Enqueue(i); skip.Add(i); at = Gather.Spots[i].pos; scrap++; }
            Log($"  route: {route.Count} stops, {string.Join(" > ", new List<int>(route).ConvertAll(i => Gather.Spots[i].kind + "@" + Flat(Gather.Spots[i].pos, start).ToString("0")))}");
            stage = 0; st = 0f; target = -1;
        }

        static void Walk(Engineer en)
        {
            if (en.Dead) { Log("dead on the gather walk: stop the script"); In.FakeHeld.Clear(); In.FakeMove = null; stage = 3; return; }
            if (target < 0)
            {
                if (route.Count == 0) { In.FakeMove = null; In.FakeHeld.Clear(); Log($"gather walk done: {Inv(en)}; min warmth {minWarm:0} s; {Flat(en.transform.position, Ring1.Base):0} m from base"); stage = 1; st = 0f; return; }
                target = route.Dequeue(); st = 0f; lastProg = 0f; lastPos = en.transform.position;
            }
            var s = Gather.Spots[target];
            float d = Flat(en.transform.position, s.pos);
            if (s.Taken) { In.FakeHeld.Remove(K.Interact); Log($"  took {s.kind} at {Flat(s.pos, start):0} m in {st:0.0} s; warmth {P.warm:0}; {Inv(en)}"); target = -1; return; }
            if (d > Gather.ReachM - 0.4f) { In.FakeHeld.Remove(K.Interact); Steer(en, s.pos); }
            else { In.FakeMove = Vector2.zero; In.FakeHeld.Add(K.Interact); }
            if (Flat(en.transform.position, lastPos) > 0.5f) { lastPos = en.transform.position; lastProg = st; }
            if (st - lastProg > 6f || st > 90f) { Log($"  STUCK at {s.kind} ({d:0.0} m away, near {Gather.Near(en.transform.position)}, target {target}): skip; fits {Gather.Fits(s, en)}, room scrap {Pack.Room(OreType.Scrap, en, 0, null)}, slots used {Inv1.SlotsUsed(en)}/{Inv1.Slots}, clips {Fight.Clips}, carry [{string.Join(",", en.carry)}], hint '{en.Hint}', window {Hud.WindowOpen}"); In.FakeHeld.Clear(); target = -1; }
        }

        static void Make(Engineer en)
        {
            if (st < 0.2f) return;
            if (en.CountOf(OreType.Pick) == 0 && !asked)
            {
                var pr = Craft.ForItem(OreType.Pick);
                Log($"pick recipe: {string.Join("+", System.Array.ConvertAll(pr.ins, t => t.ToString()))}; shows {Ring1Make.Shows(pr)}; can make {Craft.CanMake(pr)}; bench why '{Inv1.BenchWhy(pr, en)}'");
                Cmds.CraftAdd(pr, 1); asked = true; st = 0f; return;
            }
            if (!asked2 && (en.CountOf(OreType.Pick) > 0 || st > 15f))
            {
                Log($"after the pick order ({st:0.0} s): pick {en.CountOf(OreType.Pick)}; queue {Craft.Queue.Count}; {Inv(en)}");
                var cr = Craft.ForItem(OreType.Campfire);
                Log($"campfire recipe: {(cr == null ? "NONE" : string.Join("+", System.Array.ConvertAll(cr.ins, t => t.ToString())))}; shows {(cr != null && Ring1Make.Shows(cr))}; in the FIELD tab {Hud.InMakeList(OreType.Campfire)}; can make {(cr != null && Craft.CanMake(cr))}");
                if (cr != null) Cmds.CraftAdd(cr, 1);
                asked2 = true; st = 0f; return;
            }
            if (asked2 && (en.CountOf(OreType.Campfire) > 0 || st > 15f))
            {
                Log($"after the campfire order ({st:0.0} s): campfire {en.CountOf(OreType.Campfire)}; queue {Craft.Queue.Count}; {Inv(en)}");
                stage = 2; st = 0f;
            }
        }
        static bool asked, asked2, fed, ate, fedLog; static Campfire fire;

        static void Fire(Engineer en)
        {
            if (fire == null)
            {
                if (en.CountOf(OreType.Campfire) == 0) { Log("no campfire to set down: skip the fire"); stage = 3; st = 0f; return; }
                var me = Grid.ToTile(en.transform.position); Vector2Int t = me;
                foreach (var o in new[] { new Vector2Int(2, 0), new Vector2Int(-2, 0), new Vector2Int(0, 2), new Vector2Int(0, -2), new Vector2Int(3, 1) }) if (Grid.Free(me + o)) { t = me + o; break; }
                var res = Cmds.Apply(new Cmd { kind = CmdKind.SetDown, tile = t, a = (int)OreType.Campfire });
                Log($"set the campfire down at {Flat(new Vector3(t.x, 0, t.y), Ring1.Base):0} m from base, warm there before {Heat.WarmAt(new Vector3(t.x, 0, t.y))}: {(res.Ok ? "ok" : "REFUSED " + res.why)}");
                fire = Campfire.Fires.Count > 0 ? Campfire.Fires[Campfire.Fires.Count - 1] : null;
                if (fire == null) { stage = 3; st = 0f; }
                return;
            }
            if (!fed)
            {
                Steer(en, fire.Centre); if (Flat(en.transform.position, fire.Centre) > 1.8f) return; In.FakeMove = Vector2.zero;
                if (en.CountOf(OreType.Wood) == 0) { Log("no wood left to feed it"); fed = true; return; }
                Cmds.Put(fire.id, OreType.Wood, 4); fed = true; st = 0f; return;
            }
            if (st < 1f) return;
            if (!ate)
            {
                if (!fedLog) { fedLog = true; Log($"fed: lit {fire.Lit}, burn {fire.burnLeft:0} s, wood in it {fire.items.Count}, warm by it {Heat.WarmAt(en.transform.position)}; {Inv(en)}"); }
                if (en.CountOf(OreType.Ration) == 0 && Gather.RationLeft <= 0f) { en.Add(OreType.Ration); Log("no ration found on the route: GIVEN one by the script"); }
                In.FakeHeld.Add(K.Interact);
                if (Gather.RationLeft > 0f || st > 8f) { In.FakeHeld.Clear(); ate = true; Log($"eat by the fire (hold E): ration left {Gather.RationLeft:0} s, drain x{Gather.DrainK}; window open {Hud.WindowOpen}"); st = 0f; }
                return;
            }
            stage = 3; st = 0f;
        }

        static void Home(Engineer en)
        {
            if (en.Dead) { if (st > 30f) { Log("still dead after 30 s"); stage = 4; soakStart = Time.time; } return; }
            Steer(en, Ring1.BunkPos);
            if (Flat(en.transform.position, Ring1.BunkPos) < 1.5f || st > 120f)
            {
                In.FakeMove = null; Log($"home ({st:0} s): warmth {P.warm:0}, min warmth so far {minWarm:0} s, hp {en.hp:0}; {Inv(en)}; errors {errors}");
                stage = 4; soakStart = Time.time; Time.timeScale = 4f; st = 0f;
            }
        }

        static void Soak(Engineer en)
        {
            if (!en.Dead) minHp = Mathf.Min(minHp, en.hp);
            if (st > 120f) { st = 0f; Log($"  soak {(Time.time - soakStart) / 60f:0.0} min: warmth {P.warm:0}, hp {en.hp:0}, raiders {Raider.All.Count}, raids {raids}, deaths {deaths}, ruins {Ruin.All.Count}, errors {errors}"); }
            if (Time.time - soakStart >= Knobs.Get("tchk_soak_min", 20f) * 60f) Finish();
        }

        static void Finish()
        {
            Time.timeScale = 1f;
            Log($"END: raids {raids}, deaths {deaths}, min hp {minHp:0}, min warmth {minWarm:0} s, errors {errors}");
            foreach (var e in errs) Log("  error: " + e);
            Done(0);
        }

        static void Done(int code) { In.FakeHeld.Clear(); In.FakeMove = null; Ring1Save.PathForTest = null; SessionState.SetBool(Flag, false); EditorApplication.Exit(code); }
    }
}
