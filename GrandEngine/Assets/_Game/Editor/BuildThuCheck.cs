using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine
{
    // BUILD-THU (Coder 3, 12-09): a scripted fresh-world session of the Thursday build, batch only. Logs "BTHU ...".
    //   Unity -batchmode -projectPath ... -executeMethod GrandEngine.BuildThuCheck.Run -logFile x.log   (exits itself)
    // Set the knobs in the knobs.csv working copy first (Bootstrap reloads it at Play). The save path is moved to Logs/ on the
    // first frame (the real ring1_save.json is never touched).
    // Walks START-1 steps 1-7 with the player's own input (In.FakeMove walks, In.FakeHeld E gathers / chops / mines / feeds,
    // In.FakeLeft shoots) and the windows' own calls (Cmds.CraftAdd, Cmds.Apply SetDown / Place, Cmds.Put, Cmds.Collect).
    // Every change of on-screen text (the prompt band as the lean HUD shows it, and every string field of the Hud* classes:
    // flashes, pops, cold prompt, window lines) is logged as "BTHU TEXT". At each step the game pauses (timeScale 0) and writes
    // Logs/bthu/ready (the still's name); an outside watcher captures the game view with the HUD and writes Logs/bthu/go.
    [InitializeOnLoad]
    public static partial class BuildThuCheck
    {
        const string Flag = "bthu_run"; const string Dir = "Logs/bthu";
        static double t0; static int errors; static readonly List<string> errs = new List<string>();
        static int step; static float st, lastProg; static Vector3 lastPos; static string stepName = "boot";
        static readonly Dictionary<string, string> seen = new Dictionary<string, string>();
        static readonly List<FieldInfo> textFields = new List<FieldInfo>(); static Object hudObj;
        static readonly HashSet<int> skip = new HashSet<int>(); static int target = -1;
        static string pausedFor; static double pauseT; static float pausedScale = 1f;
        static int raids, deaths; static bool raidOn, wasDead; static float minWarm = 999f, minHp = 999f, playStart = -1f;
        static Campfire myFire; static Building smelter; static int pass;

        static BuildThuCheck()
        {
            if (!SessionState.GetBool(Flag, false)) return;
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors++; if (errs.Count < 10 && !errs.Contains(m)) errs.Add(m.Length > 240 ? m.Substring(0, 240) : m); } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }

        public static void Run()
        {
            Directory.CreateDirectory(Dir); foreach (var f in Directory.GetFiles(Dir)) File.Delete(f);
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetBool(Flag, true); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static void Log(string s) => Debug.Log($"BTHU [{GameMin():0.00} min] [{stepName}] " + s);
        static float GameMin() => playStart < 0f ? 0f : (Time.time - playStart) / 60f;
        static float Flat(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }
        static PlayerState P => Players.Get(0);
        static Engineer En => Engineer.I;
        static string Inv(Engineer en) => $"slots {(Inv1.On ? Inv1.SlotsUsed(en) + "/" + Inv1.Slots : "off")} wood {en.CountOf(OreType.Wood)} scrap {en.CountOf(OreType.Scrap)} coal {en.CountOf(OreType.Coal)} iron {en.CountOf(OreType.Iron)} bars {en.CountOf(OreType.IronBar)} axe {en.CountOf(OreType.Axe)} pick {en.CountOf(OreType.Pick)} clips {Fight.Clips} ammo {Fight.Ammo}";

        // ---- on-screen text: the prompt band (lean form) + every string field of the Hud* classes
        static void WatchText()
        {
            var en = En; if (!en) return;
            string raw = en.Hint ?? "";
            Seen("prompt", HudLean.On ? HudLean.Prompt(raw) : raw, raw);
            if (textFields.Count == 0)
            {
                foreach (var t in typeof(Hud).Assembly.GetTypes())
                {
                    if (!t.Name.StartsWith("Hud") && t.Name != "SleepFade" && t.Name != "Ring1SleepFade") continue;
                    foreach (var f in t.GetFields(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                        if (f.FieldType == typeof(string) && !f.IsLiteral) textFields.Add(f);
                }
                hudObj = Object.FindAnyObjectByType<Hud>();
            }
            foreach (var f in textFields)
            {
                object o = f.IsStatic ? null : f.DeclaringType == typeof(Hud) ? hudObj : null;
                if (!f.IsStatic && o == null) continue;
                Seen(f.DeclaringType.Name + "." + f.Name, f.GetValue(o) as string ?? "", null);
            }
        }
        static void Seen(string key, string v, string raw)
        {
            seen.TryGetValue(key, out var was); if (was == v) return; seen[key] = v;
            if (string.IsNullOrEmpty(v)) return;
            Log($"TEXT {key}: \"{v}\"" + (raw != null && raw != v ? $"   (full: \"{raw}\")" : ""));
        }

        // ---- stills: pause, ask the watcher, go on
        static readonly HashSet<string> stillsDone = new HashSet<string>();
        static bool Still(string name)
        {
            if (stillsDone.Contains(name)) return true;
            if (pausedFor == null)
            {
                pausedFor = name; pauseT = EditorApplication.timeSinceStartup; pausedScale = Time.timeScale; Time.timeScale = 0f;
                In.FakeMove = Vector2.zero;
                if (File.Exists(Dir + "/go")) File.Delete(Dir + "/go");
                File.WriteAllText(Dir + "/ready", $"{name}");
                Log($"STILL {name}: prompt \"{(En ? HudLean.Prompt(En.Hint) : "")}\" warmth {P.warm:0} s, {Inv(En)}");
                return false;
            }
            if (File.Exists(Dir + "/go") || EditorApplication.timeSinceStartup - pauseT > 120)
            {
                if (!File.Exists(Dir + "/go")) Log($"still {name}: no watcher, went on");
                if (File.Exists(Dir + "/go")) File.Delete(Dir + "/go");
                stillsDone.Add(name); pausedFor = null; Time.timeScale = pausedScale; return true;
            }
            return false;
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
        // walk to p; true once within r. START-1b: like a player, a blocked walk side-steps (1.2 s with no progress: 1 s sideways,
        // alternating sides) and logs what blocked it once; it logs and teleports (STUCK) only after 20 s with no progress.
        static float sideT, blockLogT = -99f; static int sideSign = 1, blocks; static Vector3 goal = new Vector3(1e6f, 0f, 0f); static float smeltFrom;
        static bool Go(Vector3 p, float r)
        {
            var en = En; if (Flat(en.transform.position, p) <= r) { In.FakeMove = Vector2.zero; sideT = 0f; return true; }
            if (Flat(goal, p) > 1f || en.Dead) { goal = p; lastProg = st; lastPos = en.transform.position; sideT = 0f; if (en.Dead) return false; } // a new goal (or down): the stuck clock starts again
            In.FakeHeld.Remove(K.Interact);
            if (sideT > 0f)
            {
                sideT -= Time.deltaTime; var d = p - en.transform.position; d.y = 0f; var side = Vector3.Cross(Vector3.up, d.normalized) * sideSign;
                Steer(en, en.transform.position + side * 2f + d.normalized * 0.4f);
            }
            else Steer(en, p);
            if (Flat(en.transform.position, lastPos) > 0.5f) { lastPos = en.transform.position; lastProg = st; }
            else if (st - lastProg > 1.2f && sideT <= 0f && st - lastProg < 20f)
            {
                sideT = 1f; sideSign = -sideSign; blocks++;
                if (Time.time - blockLogT > 5f)
                {
                    blockLogT = Time.time; var names = new List<string>();
                    foreach (var c in Physics.OverlapSphere(en.transform.position + Vector3.up * 0.9f, 1.1f)) if (c.transform.root != en.transform.root && !c.isTrigger) names.Add(c.name + "@" + c.transform.parent?.name);
                    Log($"  BLOCKED walking ({Flat(en.transform.position, p):0.0} m short): {(names.Count == 0 ? "nothing solid within 1.1 m" : string.Join(", ", names))}; side-stepping");
                }
            }
            if (st - lastProg > 20f)
            {
                Log($"STUCK walking to {Flat(p, Ring1.HomeHeatPos):0} m from home ({Flat(en.transform.position, p):0.0} m short): TELEPORTED");
                var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false; en.transform.position = p + (en.transform.position - p).normalized * (r * 0.7f); if (cc) cc.enabled = true;
                lastProg = st;
            }
            return false;
        }

        static int Nearest(Vector3 from, params Gather.Kind[] ks)
        {
            int best = -1; float bd = 1e9f;
            for (int i = 0; i < Gather.Spots.Count; i++)
            {
                var s = Gather.Spots[i]; if (s.Taken || skip.Contains(i) || System.Array.IndexOf(ks, s.kind) < 0) continue;
                float d = Flat(s.pos, from); if (d < bd) { bd = d; best = i; }
            }
            return best;
        }
        // gather spots of these kinds until the sack holds n of item; true when done (or nothing left)
        static bool GatherTo(OreType item, int n, params Gather.Kind[] ks)
        {
            var en = En;
            if (en.CountOf(item) >= n) { In.FakeHeld.Remove(K.Interact); target = -1; return true; }
            if (target < 0 || Gather.Spots[target].Taken)
            {
                if (target >= 0) Log($"  took {Gather.Spots[target].kind} ({st:0.0} s): {Inv(en)}; warmth {P.warm:0}");
                In.FakeHeld.Remove(K.Interact);
                target = Nearest(en.transform.position, ks); st = 0f; lastProg = 0f; lastPos = en.transform.position;
                if (target < 0) { Log($"  NO MORE {string.Join("/", ks)} spots: {item} {en.CountOf(item)}/{n}"); return true; }
                Log($"  -> {Gather.Spots[target].kind} {Flat(Gather.Spots[target].pos, en.transform.position):0} m away ({Flat(Gather.Spots[target].pos, Ring1.HomeHeatPos):0} m from home)");
            }
            var s = Gather.Spots[target];
            if (Inv1.On && Inv1.FullNow(en) && Inv1.Room(item, en) == 0 && Time.frameCount % 10 == 0) // sack full: G drops a stack it does not need now, like a player
            {
                OreType? junk = null; int most = 0;
                foreach (var t in new[] { OreType.Wood, OreType.Scrap, OreType.Coal, OreType.Iron })
                { if (t == item) continue; int c = en.CountOf(t) - (t == OreType.Wood ? 2 : 0) + (t == OreType.Wood ? 100 : 0); if (en.CountOf(t) > (t == OreType.Wood ? 2 : 0) && c > most) { most = c; junk = t; } }
                if (junk != null) { Quick.Hold(Item.Of(junk.Value)); In.FakeTap(K.Tree); Log($"  SACK FULL for {item}: G drops {junk.Value}; {Inv(en)}"); return false; }
            }
            else if (Quick.HeldItem != Item.None && Item.IsOre(Quick.HeldItem) && !Inv1.FullNow(en)) Quick.HeldItem = Item.None;
            if (!Go(s.pos, Gather.ReachM - 0.5f)) return false;
            In.FakeHeld.Add(K.Interact);
            if (st > 40f) { Log($"  STUCK at {s.kind}: hint \"{en.Hint}\", fits {Gather.Fits(s, en)}, tool {Start1.ToolWhy(s.kind, en)}: skip"); skip.Add(target); target = -1; In.FakeHeld.Remove(K.Interact); }
            return false;
        }

        static Craft.Recipe Row(string id) { foreach (var r in Craft.Builds) if (r.id == id) return r; foreach (var r in Craft.Parts) if (r.id == id) return r; return null; }
        static bool asked; static int before;
        // SET-1: a clip goes to Fight.Clips (the clip slots), not the sack: count both, so a clip counts the moment it is made
        static int Have(Craft.Recipe r) => r.building ? GameState.Stock[(int)r.kind] : r.item == OreType.Clip ? Fight.Clips + En.CountOf(OreType.Clip) : En.CountOf(r.item);
        static float clipMin = -1f;
        // the recipe window's own call; true when made (or refused / timed out, logged)
        static bool Make(string id)
        {
            var r = Row(id);
            if (r == null) { Log($"MAKE {id}: NO SUCH ROW"); return true; }
            if (!asked)
            {
                before = Have(r);
                Log($"MAKE {id}: {string.Join("+", System.Array.ConvertAll(r.ins, t => t.ToString()))}; shows {Ring1Make.Shows(r)}; can make {Craft.CanMake(r)}; bench why \"{Inv1.BenchWhy(r, En)}\"; {Inv(En)}");
                Cmds.CraftAdd(r, 1); asked = true; st = 0f; return false;
            }
            bool stove = id == "stove_r1" && HomeHeat.I != null;
            if (Have(r) > before || stove)
            {
                Log($"  made {id} in {st:0.0} s");
                if (r.item == OreType.Clip && !r.building && clipMin < 0f) { clipMin = GameMin(); Log($"CLIP MADE at game min {clipMin:0.0}: clips {Fight.Clips}, ammo {Fight.Ammo}"); }
                asked = false; return true;
            }
            if (st > 30f) { Log($"  {id} NOT MADE after 30 s: queue {Craft.Queue.Count}, denied \"{Craft.Denied}\""); asked = false; return true; }
            return false;
        }
        static bool SetDownNear(OreType t, Vector3 near)
        {
            var en = En; var me = Grid.ToTile(near);
            foreach (var o in new[] { new Vector2Int(3, 0), new Vector2Int(-3, 0), new Vector2Int(0, 3), new Vector2Int(0, -3), new Vector2Int(3, 3), new Vector2Int(-3, 3), new Vector2Int(4, -2) })
            {
                var res = Cmds.Apply(new Cmd { kind = CmdKind.SetDown, tile = me + o, a = (int)t });
                if (res.Ok) { Log($"SET DOWN {t} at {Flat(new Vector3(me.x + o.x, 0, me.y + o.y), Ring1.HomeHeatPos):0} m from home"); return true; }
                Log($"  set down {t} at {me + o}: REFUSED \"{res.why}\"");
            }
            return false;
        }

        static void Step()
        {
            if (!EditorApplication.isPlaying)
            {
                if (EditorApplication.timeSinceStartup - t0 > 180) { Debug.Log("BTHU FAILED: no Play in 180 s"); Done(3); }
                return;
            }
            if (EditorApplication.timeSinceStartup - t0 > 3000) { Log("FAILED: out of real time (50 min)"); Finish(); return; }
            var en = En;
            if (!en) { if (Time.time > 30f) { Log("FAILED: no engineer after 30 s"); Done(3); } return; }
            if (playStart < 0f) playStart = Time.time;
            WatchText();
            if (pausedFor != null) { Still(pausedFor); return; }
            if (P.warm >= 0f) minWarm = Mathf.Min(minWarm, P.warm);
            if (!en.Dead) minHp = Mathf.Min(minHp, en.hp);
            if (en.Dead && !wasDead) { deaths++; Log($"DEATH #{deaths}: {Flat(en.transform.position, Ring1.HomeHeatPos):0} m from home, warmth {P.warm:0}, hp {en.hp:0}, raiders {Raider.All.Count}; {Inv(en)}"); }
            if (!en.Dead && wasDead)
            {
                Stove nf = null; float nd = 1e9f; foreach (var s in Stove.Stoves) { if (s == null || !s.Lit) continue; float d = Flat(s.Centre, en.transform.position); if (d < nd) { nd = d; nf = s; } }
                Log($"WOKE {Flat(en.transform.position, Ring1.HomeHeatPos):0} m from home, nearest lit fire {(nf == null ? "none" : $"{nf.PointName} {nd:0.0} m (fuel {nf.FuelS:0} s)")}, warm here {Heat.WarmAt(en.transform.position)}; kept: {Inv(en)}; drops on the ground {Sack.Drops.Count}");
            }
            wasDead = en.Dead;
            if (lastAmmo >= 0 && Fight.Ammo < lastAmmo) fired += lastAmmo - Fight.Ammo; lastAmmo = Fight.Ammo; // SET-1: every shot, the bot's or the game's own trigger
            bool r = Raider.All.Count > 0; if (r && !raidOn) { raids++; Log($"RAID #{raids}: {Raider.All.Count} raider(s), {Flat(Raider.All[0].pos, Ring1.HomeHeatPos):0} m from home"); } if (!r && raidOn) Log($"raid over: ruins {Ruin.All.Count}, stove {(HomeHeat.I == null ? "GONE" : HomeHeat.I.Lit ? "lit" : "out")}"); raidOn = r;
            st += Time.deltaTime;
            if (raidOn && step >= 6 && step < 90) { if (!en.Dead && WarmUp(en)) { In.FakeLeft = false; return; } Fightback(en); return; }
            if (!raidOn && Fight.On && !en.Dead && Time.frameCount % 30 == 0) { In.FakeTap(K.Fight); In.FakeLeft = false; Log("raid over: holster (fight mode off)"); } // the old bot left fight mode on: no hints, no mining after a raid
            if (Zero) { ZeroScript(en); return; } // ZERO-1: the fire-only run (BTHU_ZERO=1), Editor/BuildThuCheck.Zero1.cs
            if (!en.Dead && WarmUp(en)) return;
            Script(en);
        }

        // what a player does: warmth low and cold here -> back to the nearest lit fire (feed it if low), stay till nearly full
        static bool warming; static float warmFrom;
        // the warmth to turn back at: the walk to the nearest lit fire (3 m/s) at the drain now (WarmthMeter's own: weather, ration, tune), + 15 s
        static float NeedWarm(Vector3 p)
        {
            float drain = Weather.ColdMult * Gather.DrainK * WarmthMeter.DrainK;
            float d = 1e9f; foreach (var s in Stove.Stoves) if (s != null && s.Lit) d = Mathf.Min(d, Flat(s.Centre, p));
            if (d > 1e8f) d = Flat(Ring1.HomeHeatPos, p);
            return Mathf.Max(Knobs.Get("bthu_warm_low_s", 30f), 15f + d / 3f * drain);
        }
        static bool WarmUp(Engineer en)
        {
            var p = en.transform.position;
            if (!warming)
            {
                if (P.warm < 0f || Heat.WarmAt(p) || P.warm > NeedWarm(p)) return false;
                warming = true; warmFrom = Time.time; In.FakeHeld.Clear(); Log($"WARM UP: warmth {P.warm:0} s at {Flat(p, Ring1.HomeHeatPos):0} m from home");
            }
            Campfire best = null; float bd = 1e9f;
            foreach (var f in Campfire.Fires) { float d = Flat(f.Centre, p) + (f.Lit ? 0f : 1000f); if (d < bd) { bd = d; best = f; } }
            Vector3 to; bool lit;
            if (HomeHeat.I != null && HomeHeat.I.Lit && (best == null || !best.Lit || Flat(HomeHeat.I.Centre, p) < Flat(best.Centre, p))) { to = HomeHeat.I.Centre; lit = true; best = null; }
            else if (best != null) { to = best.Centre; lit = best.Lit; }
            else { Log("WARM UP: no fire at all"); warming = false; return false; }
            if (!Go(to, 1.6f)) return true;
            if (best != null && (!best.Lit || best.FuelS < 30f) && en.CountOf(OreType.Wood) > 0 && Time.frameCount % 30 == 0) { Cmds.Put(best.id, OreType.Wood, 1); Log($"  fed a fire 1 wood: lit {best.Lit} fuel {best.FuelS:0} s"); }
            if (!lit && en.CountOf(OreType.Wood) == 0 && Time.time - warmFrom > 20f) { Log("WARM UP: fire out and no wood: give up"); warming = false; st = 0f; return false; }
            if (P.warm >= Knobs.Get("bthu_warm_full_s", 85f) || Time.time - warmFrom > 120f) { Log($"  warmed in {Time.time - warmFrom:0} s: warmth {P.warm:0}"); warming = false; st = 0f; lastProg = 0f; return false; }
            return true;
        }

        // SET-1 item 4: every drawn thing in front of the wake view within 30 m (name, path, size, distance), to name the plain dark box
        static void DumpNear(Engineer en)
        {
            var me = en.transform.position; var fwd = Fight.Blend > 0.5f ? Quaternion.Euler(0, Fight.Yaw, 0) * Vector3.forward : en.transform.forward; fwd.y = 0f; fwd.Normalize();
            var list = new List<(float d, string s)>();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                if (!r.enabled || r is ParticleSystemRenderer || r.transform.root == en.transform.root) continue;
                var b = r.bounds; var v = b.center - me; v.y = 0f; float d = v.magnitude;
                if (d > 30f || d < 0.5f || Vector3.Dot(v.normalized, fwd) < 0.5f || b.size.y > 20f) continue;
                string path = r.name; for (var t = r.transform.parent; t != null; t = t.parent) path = t.name + "/" + path;
                var mat = r.sharedMaterial; string col = mat && mat.HasProperty("_BaseColor") ? ((Color)mat.GetColor("_BaseColor")).ToString("F2") : mat ? mat.name : "-";
                list.Add((d, $"{d:0.0} m  {path}  size {b.size.x:0.0}x{b.size.y:0.0}x{b.size.z:0.0}  at {b.center.x:0.0},{b.center.z:0.0}  mat {col}"));
            }
            list.Sort((a, b) => a.d.CompareTo(b.d));
            Log($"WAKE VIEW DUMP: {list.Count} renderers ahead within 30 m (player {me.x:0.0},{me.z:0.0}; pod {Engineer.PodPos.x:0.0},{Engineer.PodPos.z:0.0}; home spot {Ring1.HomeHeatPos.x:0.0},{Ring1.HomeHeatPos.z:0.0})");
            for (int i = 0; i < list.Count && i < 60; i++) Log("  " + list[i].s);
        }

        static void Next(string name) { step++; st = 0f; target = -1; skip.Clear(); stepName = name; In.FakeHeld.Clear(); In.FakeLeft = false; Log("---- " + name); }

        static void Script(Engineer en)
        {
            switch (step)
            {
                case 0:
                    if (Time.time - playStart < 3f) return;
                    Ring1Save.PathForTest = Path.GetFullPath("Logs/bthu_save.json");
                    Log($"knobs: start_zero {Knobs.GetI("ring1_start_zero", 0)} art_props {Knobs.GetI("ring1_art_props", 0)} hud_lean {Knobs.GetI("ring1_hud_lean", 0)} weather {Knobs.GetI("ring1_weather_on", 0)} look_v2 {Knobs.GetI("ring1_look_v2", 0)} sleep_night {Knobs.GetI("ring1_sleep_night", 0)} sleep_factory {Knobs.GetI("ring1_sleep_factory", 0)} | auto_take {Knobs.GetI("ring1_auto_take", 0)} raider5 {Knobs.GetI("ring1_raider5", 0)} inv {Knobs.GetI("ring1_inv_slots", 0)} turret {Knobs.GetI("turret", 0)} storm {Knobs.GetI("ring1_storm_on", 0)} save_load {Knobs.GetI("ring1_save_load", 1)}");
                    var f0 = Campfire.Fires.Count > 0 ? Campfire.Fires[0] : null;
                    Log($"start: zero {Start1.On}, fire {(f0 == null ? "none" : $"lit {f0.Lit} fuel {f0.FuelS:0} s {Flat(f0.Centre, en.transform.position):0.0} m away")}, warm here {Heat.WarmAt(en.transform.position)}, warmth {P.warm:0} s, {Inv(en)}, spots {Gather.Spots.Count}, weather t {Weather.T:0} s (day {Weather.DayS:0} s), light {Weather.Light:0.00}");
                    stepName = "1_wake"; step = 1; st = 0f; Log("---- 1_wake"); return;
                case 1: if (st > 2f && pass == 0) { if (System.Environment.GetEnvironmentVariable("BTHU_PROBE") == "1") DumpNear(en); pass = 1; } if (st > 2f && Still("1_wake")) { pass = 0; if (System.Environment.GetEnvironmentVariable("BTHU_PROBE") == "1") { Log("PROBE done"); Done(0); return; } Next("2_bare_hands"); } return;
                case 2: // bare hands: the nearest log piles until 5 wood, with a still at the first pile
                    if (target >= 0 && !Gather.Spots[target].Taken && Flat(en.transform.position, Gather.Spots[target].pos) < Gather.ReachM && pass == 0) { if (Still("2a_log_pile")) pass = 1; return; }
                    if (GatherTo(OreType.Wood, 5, Gather.Kind.Logs)) { pass = 0; step = 3; st = 0f; }
                    return;
                case 3: // feed the dying fire 2 wood (the fire you woke by)
                    {
                        var f = Campfire.Fires.Count > 0 ? Campfire.Fires[0] : null;
                        if (f == null) { Log("no fire to feed"); step = 4; return; }
                        if (!Go(f.Centre, 1.8f)) return;
                        Log($"fire before: lit {f.Lit} fuel {f.FuelS:0} s"); Cmds.Put(f.id, OreType.Wood, 2);
                        Log($"fed the fire 2 wood: lit {f.Lit} fuel {f.FuelS:0} s; {Inv(en)}"); step = 4; st = 0f; return;
                    }
                case 4: // bare hands: scrap until 5 (axe 2 + pick 3), then a tree without the axe (its prompt)
                    if (GatherTo(OreType.Scrap, 5, Gather.Kind.Scrap)) { step = 5; st = 0f; target = Nearest(en.transform.position, Gather.Kind.Snag); }
                    return;
                case 5:
                    if (target < 0) { step = 6; return; }
                    if (!Go(Gather.Spots[target].pos, Gather.ReachM - 0.5f)) return;
                    In.FakeHeld.Add(K.Interact);
                    if (st > 1.5f && Still("2b_tree_no_axe")) { Log($"tree without the axe: hint \"{en.Hint}\" tool why \"{Start1.ToolWhy(Gather.Kind.Snag, en)}\""); Next("3_campfire"); }
                    return;
                case 6: // more logs for the campfire (3), then make it, set it down, feed it
                    if (GatherTo(OreType.Wood, 3, Gather.Kind.Logs)) { step = 7; st = 0f; }
                    return;
                case 7: if (Make("campfire")) { step = 8; st = 0f; } return;
                case 8:
                    if (en.CountOf(OreType.Campfire) == 0) { Log("no campfire item"); Next("4_tools"); step = 11; return; }
                    if (SetDownNear(OreType.Campfire, en.transform.position)) myFire = Campfire.Fires[Campfire.Fires.Count - 1];
                    step = 9; st = 0f; return;
                case 9:
                    if (myFire != null && en.CountOf(OreType.Wood) > 0 && !myFire.Lit) { if (!Go(myFire.Centre, 1.8f)) return; Cmds.Put(myFire.id, OreType.Wood, 1); }
                    if (myFire != null) Log($"my campfire: lit {myFire.Lit} fuel {myFire.FuelS:0} s, warm by it {Heat.WarmAt(en.transform.position)}");
                    step = 10; st = 0f; return;
                case 10: if (st > 1f && Still("3_campfire")) { Next("4_tools"); } return;
                case 11: // tools: logs for the axe (2) + pick (2), make the axe, fell a tree, make the pick
                    if (GatherTo(OreType.Wood, 2, Gather.Kind.Logs)) { step = 12; st = 0f; }
                    return;
                case 12: if (Make("axe_r1")) { step = 13; st = 0f; } return;
                case 13:
                    {
                        if (target >= 0 && Gather.Spots[target].kind == Gather.Kind.Snag && en.MineProgress > 0.3f && pass == 0) { if (Still("4a_chopping")) pass = 1; return; }
                        if (GatherTo(OreType.Wood, 6, Gather.Kind.Snag)) { pass = 0; step = 14; st = 0f; }
                        return;
                    }
                case 14: if (st > 0.5f && Still("4b_tree_felled")) { step = 15; st = 0f; } return;
                case 15: if (Make("pick")) Next("5_stove"); return;
                case 16: // coal (pick) to 5, scrap to 6, make the stove, feed it
                    if (target >= 0 && Gather.Spots[target].kind == Gather.Kind.Coal && en.MineProgress > 0.3f && pass == 0) { if (Still("5a_coal")) pass = 1; return; }
                    if (GatherTo(OreType.Coal, 5, Gather.Kind.Coal)) { pass = 0; step = 17; st = 0f; }
                    return;
                case 17: if (GatherTo(OreType.Scrap, 6, Gather.Kind.Scrap, Gather.Kind.Crate)) { step = 18; st = 0f; } return;
                case 18: if (Make("stove_r1")) { step = 19; st = 0f; } return;
                case 19:
                    if (HomeHeat.I == null && en.CountOf(OreType.HomeStove) > 0) // SET-1: the stove waits in the sack; set it down by the start fire
                    {
                        if (!Go(Ring1.HomeHeatPos, 2.5f)) return;
                        Log($"stove in the sack: prompt \"{HudLean.Prompt(en.Hint)}\" (set-down prompt \"{SetDown.Prompt(en)}\")");
                        SetDownNear(OreType.HomeStove, en.transform.position); return;
                    }
                    if (HomeHeat.I == null) { if (st > 5f) { Log("the stove never stood"); Next("6_raid"); step = 26; } return; }
                    if (!Go(HomeHeat.I.Centre, 1.6f)) return;
                    if (st < 0.2f) return;
                    if (!In.FakeHeld.Contains(K.Interact)) { In.FakePress(K.Interact); Log($"at the stove: hint \"{en.Hint}\""); }
                    if (HomeHeat.I.Lit || st > 12f) { In.FakeHeld.Clear(); Log($"stove: lit {HomeHeat.I.Lit} fuel {HomeHeat.I.FuelS:0} s, LitT {Start1.LitT:0.0}, {Inv(en)}; bench row shows {Ring1Make.Shows(Row("bench_r1"))}"); step = 20; st = 0f; }
                    return;
                case 20: if (st > 1f && Still("5b_stove_lit")) { step = 21; st = 0f; } return;
                case 21: if (GatherTo(OreType.Scrap, 6, Gather.Kind.Scrap, Gather.Kind.Crate)) { step = 22; st = 0f; } return;
                case 22: if (Make("bench_r1")) { step = 23; st = 0f; } return;
                case 23:
                    if (en.CountOf(OreType.Bench) > 0) { if (!Go(HomeHeat.I != null ? HomeHeat.I.Centre : Ring1.HomeHeatPos, 2.5f)) return; SetDownNear(OreType.Bench, en.transform.position); }
                    else Log("no bench item to set down");
                    Next("6_raid_and_ore"); step = 39; return;
                case 39: if (GatherTo(OreType.Scrap, 6, Gather.Kind.Scrap, Gather.Kind.Crate)) { step = 40; st = 0f; packT = -1f; } return; // the smelter's scrap
                case 40: // pack for the trip: E at the stove feeds it (coal first, then wood), then G drops the wood left (TUNE-1)
                    {
                        if (HomeHeat.I == null) { step = 41; return; }
                        if (!Go(HomeHeat.I.Centre, 1.6f)) return;
                        if (packT < 0f) { packT = 0f; packWood = en.CountOf(OreType.Wood); Log($"PACK at the stove: hint \"{en.Hint}\" (lean \"{HudLean.Prompt(en.Hint)}\"); {Inv(en)}"); In.FakePress(K.Interact); }
                        packT += Time.deltaTime;
                        if (packT < 8f) return;
                        In.FakeHeld.Clear();
                        if (packT < 8.2f) Log($"  E at the stove for 8 s: {Inv(en)}; stove fuel {HomeHeat.I.FuelS:0} s ({HomeHeat.I.Coal}/{HomeHeat.I.Limit})");
                        if (en.CountOf(OreType.Wood) > 4 && Time.frameCount % 10 == 0) { Quick.Hold(Item.Of(OreType.Wood)); In.FakeTap(K.Tree); } // G drops wood stacks, keeps 4 for an ore camp
                        if (en.CountOf(OreType.Wood) <= 4 || packT > 14f) { Quick.HeldItem = Item.None; Log($"  dropped wood with G (kept {en.CountOf(OreType.Wood)} for an ore camp): {Inv(en)}; piles on the ground {Sack.Drops.Count}"); oreGoal = 10; oreNext = 25; step = 44; st = 0f; }
                        return;
                    }
                case 24: // while the raid clock runs: iron ore from the nearest field (pick) to oreGoal (smelter 10, then 4 to smelt)
                    {
                        if (oreTile == null) { oreTile = NearestOre(en.transform.position); if (oreTile == null) { Log("no iron patch"); step = 25; return; } Log($"  -> iron field {Flat(oreTile.Value, Ring1.HomeHeatPos):0} m from home; LitT {Start1.LitT:0}"); st = 0f; }
                        if (en.CountOf(OreType.Iron) >= oreGoal) { In.FakeHeld.Clear(); Log($"iron done ({oreGoal}): {Inv(en)}; warmth {P.warm:0}"); oreTile = null; step = oreNext; st = 0f; return; }
                        if (dumpT >= 0f) // sack full: G drops what the trip does not need (not iron, scrap, coal), right here
                        {
                            OreType? junk = null; foreach (var t in new[] { OreType.Wood, OreType.Ration }) if (en.CountOf(t) > (t == OreType.Wood ? 2 : 0)) { junk = t; break; } // keep 2 wood for the ore camp
                            if (junk == null) { Log($"  SACK FULL with nothing to drop: {Inv(en)}"); dumpT = -1f; oreGoal = en.CountOf(OreType.Iron); return; }
                            if (Time.frameCount % 10 == 0) { Quick.Hold(Item.Of(junk.Value)); In.FakeTap(K.Tree); }
                            dumpT += Time.deltaTime; if (dumpT > 3f) { Quick.HeldItem = Item.None; dumpT = -1f; Log($"  dropped {junk} with G: {Inv(en)}"); st = 0f; lastProg = 0f; }
                            return;
                        }
                        if (OreCamp(en, oreTile.Value)) return;
                        if (!Go(oreTile.Value, 1.2f)) return;
                        { var v = oreTile.Value - en.transform.position; v.y = 0f; if (v.sqrMagnitude > 0.04f) Fight.Yaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; Fight.Pitch = Mathf.Max(Fight.RestPitch, 40f); } // look at the ore (the crosshair picks the tile; a raid left the view level)
                        if (en.MineProgress > 0.3f && pass == 0) { if (Still("6a_mining_iron")) pass = 1; return; }
                        In.FakeHeld.Add(K.Interact);
                        int c = en.CountOf(OreType.Iron); if (c != lastIron) { lastIron = c; lastProg = st; }
                        if (st - lastProg > 4f && (en.Hint ?? "").StartsWith("Sack full")) { Log($"  SACK FULL at iron {c}: \"{en.Hint}\"; {Inv(en)}"); dumpT = 0f; In.FakeHeld.Clear(); lastProg = st; return; }
                        if (st - lastProg > 15f) { Log($"  mining stalled: hint \"{en.Hint}\", iron {c}; next tile"); var t = Grid.ToTile(oreTile.Value); depleted.Add(t); oreTile = null; In.FakeHeld.Clear(); }
                        return;
                    }
                case 25: if (Go(HomeHeat.I != null ? HomeHeat.I.Centre : Ring1.HomeHeatPos, 3f)) { Log($"home with ore: {Inv(en)}, warmth {P.warm:0}, LitT {Start1.LitT:0}, raids {raids}"); pass = 0; Next("7_smelter"); step = 27; } return;
                case 44: if (GatherTo(OreType.Wood, 4, Gather.Kind.Logs, Gather.Kind.Snag)) { step = 24; st = 0f; } return; // wood for the ore camp
                case 42: if (GatherTo(OreType.Coal, 2, Gather.Kind.Coal, Gather.Kind.Crate)) { oreGoal = 4; oreNext = 43; step = 24; st = 0f; } return; // the smelter's fuel, then 4 iron for one clip
                case 43: if (smelter == null || Go(smelter.Centre, 2.2f)) { step = 29; st = 0f; } return;
                case 26: Next("7_smelter"); return;
                case 27: if (Bench.All.Count > 0 && !asked && !Go(Bench.All[0].Centre, 2f)) return; if (Make("smelter_r1")) { step = 28; st = 0f; } return; // the bench gate: stand at the bench
                case 28:
                    {
                        if (GameState.Stock[(int)BKind.Smelter] == 0) { Log("no smelter in hand"); step = 31; return; }
                        var home = Grid.ToTile(HomeHeat.I != null ? HomeHeat.I.Centre : Ring1.HomeHeatPos);
                        foreach (var o in new[] { new Vector2Int(-5, 0), new Vector2Int(5, 0), new Vector2Int(0, -5), new Vector2Int(-5, -3), new Vector2Int(5, 3) })
                        {
                            var res = Cmds.Apply(new Cmd { kind = CmdKind.Place, tile = home + o, dir = 0, bkind = BKind.Smelter });
                            if (res.Ok) { smelter = Grid.At(home + o); Log($"placed the smelter at {o}"); break; }
                            Log($"  place smelter at {o}: REFUSED \"{res.why}\"");
                        }
                        step = 42; st = 0f; target = -1; return;
                    }
                case 29:
                    if (smelter == null) { step = 31; return; }
                    if (!Go(smelter.Centre, 2.2f)) return;
                    Cmds.Put(smelter.id, OreType.Iron, 4); Cmds.Put(smelter.id, OreType.Coal, 2);
                    Log($"fed the smelter iron 4 + coal 2: {Inv(en)}"); step = 30; st = 0f; pass = 0; smeltFrom = Time.time; return;
                case 30:
                    if (st > 2f && pass == 0) { if (Still("7a_smelter")) pass = 1; return; }
                    {
                        if (smelter != null && !smelter.wrecked && !Go(smelter.Centre, 2.2f)) return; // back in reach after a warm-up
                        var sm = smelter as Smelter; int outN = sm != null ? sm.outN : 0;
                        float sw = Time.time - smeltFrom; // its own clock: a warm-up resets st
                        if (outN > 0 && Time.frameCount % 15 == 0) Cmds.TakeOut(smelter.id, OreType.IronBar, outN, Via.Hand, 2); // the bars out (Collect is the engine-charge command)
                        if (Time.frameCount % 600 == 0 && sm != null) Log($"  smelter: ore {sm.oreN} coal {sm.fuelN} out {outN} burn {sm.BurnLeft:0.00}; bars in hand {en.CountOf(OreType.IronBar)}");
                        if (en.CountOf(OreType.IronBar) >= 4 || sw > 120f) { Log($"bars: {en.CountOf(OreType.IronBar)} (smelter out {outN}); {Inv(en)}"); pass = 0; step = 31; st = 0f; }
                    }
                    return;
                case 31: if (Bench.All.Count > 0 && !asked && !Go(Bench.All[0].Centre, 2f)) return; if (Make("clip")) { step = 32; st = 0f; } return;
                case 32: if (st > 0.5f && Still("7b_clip")) { Next("8_drill"); step = 33; } return;
                // ---- SET-1: the one placing rule at the ore field: a drill there runs only with a lit field burner beside it
                case 33: if (GatherTo(OreType.Scrap, 9, Gather.Kind.Scrap, Gather.Kind.Crate)) { step = 34; st = 0f; } return; // drill 4 + burner 5
                case 34: if (GatherTo(OreType.Coal, 8, Gather.Kind.Coal, Gather.Kind.Crate)) { oreGoal = 8; oreNext = 35; step = 24; st = 0f; } return; // smelt 4, drill 2, burner 2; then 8 iron
                case 35:
                    if (smelter == null || smelter.wrecked) { Log("no smelter for the drill's bars"); Next("soak"); step = 90; return; }
                    if (!Go(smelter.Centre, 2.2f)) return;
                    Cmds.Put(smelter.id, OreType.Iron, 8); Cmds.Put(smelter.id, OreType.Coal, 4);
                    Log($"fed the smelter iron 8 + coal 4 (the drill and burner bars): {Inv(en)}"); step = 49; st = 0f; smeltFrom = Time.time; return;
                case 49: // run5: after the long ore trip the home stove was out, so the smelter stood cold (ring1_place_cold) and made 0 bars: log it
                    {
                        var hh = HomeHeat.I;
                        if (hh == null || hh.wrecked) { Log("no home stove to keep the smelter warm"); step = 36; st = 0f; smeltFrom = Time.time; return; }
                        if (!Go(hh.Centre, 1.6f)) return;
                        // (run6: Cmds.Put of wood into the out stove did nothing; E feeds coal first, which the drill and burner need. Left as a reading for now.)
                        Log($"stove before the smelt: lit {hh.Lit} fuel {hh.FuelS:0} s; smelter cold-stopped {ColdRule.Stopped(smelter)}; {Inv(en)}");
                        step = 36; st = 0f; smeltFrom = Time.time; return;
                    }
                case 36:
                    {
                        if (smelter != null && !smelter.wrecked && !Go(smelter.Centre, 2.2f)) return;
                        var sm = smelter as Smelter; int outN = sm != null ? sm.outN : 0;
                        if (outN > 0 && Time.frameCount % 15 == 0) Cmds.TakeOut(smelter.id, OreType.IronBar, outN, Via.Hand, 2);
                        if (en.CountOf(OreType.IronBar) >= 8 || Time.time - smeltFrom > 240f) { Log($"bars for the drill: {en.CountOf(OreType.IronBar)}; {Inv(en)}"); step = 37; st = 0f; }
                        return;
                    }
                case 37: if (Bench.All.Count > 0 && !asked && !Go(Bench.All[0].Centre, 2f)) return; if (Make("drill_r1")) { step = 38; st = 0f; } return;
                case 38: if (Bench.All.Count > 0 && !asked && !Go(Bench.All[0].Centre, 2f)) return; if (Make("field_burner")) { step = 45; st = 0f; oreTile = null; } return;
                case 45: // walk to the field, put the drill on ore, fuel it: cold = stopped
                    {
                        if (GameState.Stock[(int)BKind.Drill] <= 0) { Log($"no drill in hand ({Inv(en)})"); Next("soak"); step = 90; return; }
                        if (oreTile == null) { oreTile = NearestOre(Ring1.HomeHeatPos); if (oreTile == null) { Log("no iron patch"); Next("soak"); step = 90; return; } }
                        if (!Go(oreTile.Value, 2.5f)) return;
                        var at = Grid.ToTile(oreTile.Value);
                        foreach (var o in new[] { new Vector2Int(0, 0), new Vector2Int(2, 0), new Vector2Int(-2, 0), new Vector2Int(0, 2), new Vector2Int(0, -2), new Vector2Int(2, 2), new Vector2Int(-2, -2) })
                        {
                            var res = Cmds.Apply(new Cmd { kind = CmdKind.Place, tile = at + o, dir = 0, bkind = BKind.Drill });
                            if (res.Ok) { drill = Grid.At(at + o); break; }
                            Log($"  place drill at {at + o}: REFUSED \"{res.why}\"");
                        }
                        if (drill == null) { Log("the drill would not go down"); Next("soak"); step = 90; return; }
                        Cmds.Put(drill.id, OreType.Coal, 2);
                        nearFire = false; foreach (var f in Stove.Stoves) if (f != null && f.Lit && Flat(f.Centre, drill.Centre) < f.StoveWarmM) nearFire = true;
                        Log($"DRILL at the field {Flat(drill.Centre, Ring1.HomeHeatPos):0} m from home: stopped {ColdRule.Stopped(drill)}, hot here {Heat.HotAt(drill.Centre)}, a lit fire already covers it {nearFire}; {Inv(en)}");
                        step = 46; st = 0f; return;
                    }
                case 46: // watch it stand cold, then the field burner beside it, fed and lit
                    {
                        if (drill == null || drill.wrecked) { Log("the drill is gone"); Next("soak"); step = 90; return; }
                        var bd = drill as BurnerDrill;
                        if (st < 10f) return;
                        if (fieldBurner == null)
                        {
                            if (!Go(drill.Centre, 1.8f)) return; // run4: 3 tiles from the drill was past the hand's reach ("Too far"): stand at it first
                            Log($"  10 s on: drill stopped {ColdRule.Stopped(drill)}, out {(bd != null ? bd.outN : -1)} (cold = nothing mined unless a fire covers it)");
                            if (SetDownNear(OreType.FieldBurner, en.transform.position)) fieldBurner = FieldBurner.Burners.Count > 0 ? FieldBurner.Burners[FieldBurner.Burners.Count - 1] : null;
                            if (fieldBurner == null) { Log("the field burner would not go down"); step = 47; st = 0f; return; }
                            st = 10f; return;
                        }
                        if (!Go(fieldBurner.Centre, 1.8f)) return;
                        if (!fieldBurner.Lit && Time.frameCount % 20 == 0) { if (!fieldBurner.on) fieldBurner.Switch(true); Cmds.Put(fieldBurner.id, OreType.Coal, 2); }
                        if (fieldBurner.Lit) { Log($"FIELD BURNER lit {Flat(fieldBurner.Centre, drill.Centre):0.0} m from the drill: drill stopped {ColdRule.Stopped(drill)}, hot {Heat.HotAt(drill.Centre)}"); step = 47; st = 0f; }
                        else if (st > 40f) { Log($"the field burner never lit: coal {fieldBurner.Coal}, on {fieldBurner.on}; {Inv(en)}"); step = 47; st = 0f; }
                        return;
                    }
                case 47:
                    {
                        var bd = drill as BurnerDrill;
                        if (st < 45f && !(bd != null && bd.outN >= 3)) return;
                        Log($"DRILL after {st:0} s by the burner: running {(bd != null && bd.Running)}, stopped {ColdRule.Stopped(drill)}, out {(bd != null ? bd.outN : -1)}");
                        if (Still("8_drill_burner")) { step = 48; st = 0f; }
                        return;
                    }
                case 48: // one build-view still (B), then back to third person
                    if (st < 0.2f) return;
                    if (IsoCamera.Third && st < 1f) { In.FakeTap(K.Build); st = 1f; return; }
                    if (st < 2.5f) return;
                    if (Still("9_build_view")) { if (!IsoCamera.Third) In.FakeTap(K.Build); Next("soak"); step = 90; Time.timeScale = 4f; soakEnd = Mathf.Max(20f, GameMin() + 2f); }
                    return;
                case 91: Soak(en); return;
                default: if (step == 90 + 1) Soak(en); else if (step >= 90) { step = 91; } return;
            }
        }
        static float dumpT = -1f, packT = -1f; static int packWood, oreGoal = 14, oreNext = 25; static Vector3? oreTile; static int lastIron = -1; static readonly HashSet<Vector2Int> depleted = new HashSet<Vector2Int>();
        // START-1b: the iron field is ~70 m out, past a 90 s warmth round trip: like a player, make a campfire by it (3 wood) and feed it;
        // true while busy with that. Once per field; skipped when a lit fire is already within 12 m or there is no wood for it.
        static int campStage; static Campfire oreFire;
        static bool OreCamp(Engineer en, Vector3 ore)
        {
            if (campStage >= 3)
            {
                // a second trip: the camp fire went out; feed it back (a player does: wood in hand, the fire by the ore)
                if (oreFire == null || oreFire.wrecked || Flat(oreFire.Centre, ore) > 12f || Flat(en.transform.position, ore) > 15f) return false;
                if (oreFire.Lit && oreFire.FuelS > 20f) return false;
                if (en.CountOf(OreType.Wood) == 0) return false;
                if (!Go(oreFire.Centre, 1.8f)) return true;
                if (Time.frameCount % 20 == 0) { Cmds.Put(oreFire.id, OreType.Wood, 1); Log($"  ORE CAMP refuel: lit {oreFire.Lit} fuel {oreFire.FuelS:0} s; {Inv(en)}"); }
                return true;
            }
            foreach (var f in Campfire.Fires) if (f.Lit && Flat(f.Centre, ore) < 12f && f != oreFire) { campStage = 3; return false; }
            if (campStage == 0)
            {
                if (Flat(en.transform.position, ore) > 8f) return false; // walk there first (Go below)
                if (!asked && en.CountOf(OreType.Wood) < 4) { Log($"ORE CAMP: not enough wood ({en.CountOf(OreType.Wood)}), mining without one"); campStage = 3; return false; }
                if (Make("campfire")) { campStage = en.CountOf(OreType.Campfire) > 0 ? 1 : 3; st = 0f; }
                return true;
            }
            if (campStage == 1)
            {
                In.FakeMove = Vector2.zero;
                if (SetDownNear(OreType.Campfire, en.transform.position)) { oreFire = Campfire.Fires[Campfire.Fires.Count - 1]; campStage = 2; st = 0f; } else campStage = 3;
                return true;
            }
            // 2: feed it till lit with some fuel
            if (oreFire == null || oreFire.wrecked || en.CountOf(OreType.Wood) == 0 || (oreFire.Lit && oreFire.FuelS > 60f) || st > 20f)
            { Log($"ORE CAMP: campfire {(oreFire == null ? "none" : $"lit {oreFire.Lit} fuel {oreFire.FuelS:0} s")} {Flat(oreFire != null ? oreFire.Centre : ore, ore):0} m from the ore; {Inv(en)}"); campStage = 3; if (Still("6c_ore_camp")) { } return true; }
            if (!Go(oreFire.Centre, 1.8f)) return true;
            if (Time.frameCount % 20 == 0) Cmds.Put(oreFire.id, OreType.Wood, 1);
            return true;
        }
        static Vector3? NearestOre(Vector3 from)
        {
            Vector3? best = null; float bd = 1e9f;
            foreach (var p in OrePatches.All)
            {
                if (p.type != OreType.Iron) continue;
                for (int y = 0; y < p.h; y++) for (int x = 0; x < p.w; x++)
                    {
                        if (p.amt[y * p.w + x] <= 0) continue; var t = new Vector2Int(p.x0 + x, p.y0 + y); if (depleted.Contains(t)) continue;
                        var w = new Vector3(t.x, 0f, t.y); float d = Flat(w, from); if (d < bd) { bd = d; best = w; }
                    }
            }
            return best;
        }

        static float soakLog, nextStill = 1f, soakEnd = 20f; static Building drill; static FieldBurner fieldBurner; static bool nearFire; static int fired, lastAmmo = -1;
        static void Soak(Engineer en)
        {
            // by the stove: keep it fed (E), log every 2 game minutes, stills at 12 and 18 min
            var h = HomeHeat.I; if (h != null && !en.Dead) { if (!Go(h.Centre, 1.6f)) return; if (!h.Lit || h.FuelS < 30f) In.FakePress(K.Interact); else In.FakeHeld.Clear(); }
            if (GameMin() - soakLog >= 2f) { soakLog = GameMin(); Log($"soak: warmth {P.warm:0}, hp {en.hp:0}, stove {(h == null ? "none" : h.Lit ? $"lit {h.FuelS:0} s" : "OUT")}, raiders {Raider.All.Count}, raids {raids}, deaths {deaths}, ruins {Ruin.All.Count}, wx t {Weather.T:0}, light {Weather.Light:0.00}, {Inv(en)}, errors {errors}"); }
            if (GameMin() >= soakEnd) Finish();
        }

        // a raid: turn to the nearest raider and shoot it (fight mode, left mouse), then go back to the script
        static void Fightback(Engineer en)
        {
            if (en.Dead) { In.FakeLeft = false; return; }
            Raider near = null; float nd = 1e9f; foreach (var rr in Raider.All) { float d = Flat(rr.pos, en.transform.position); if (d < nd) { nd = d; near = rr; } }
            if (near == null) return;
            if (nd > 30f) { In.FakeLeft = false; Steer(en, near.pos); return; }
            In.FakeMove = Vector2.zero;
            if (!Fight.On) { In.FakeTap(K.Fight); Log($"fight mode on, raider {nd:0} m"); }
            var v = near.pos - en.transform.position; Fight.Yaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; Fight.Pitch = 4f;
            // SET-1: hold fire until it is close (run1: a held trigger emptied the clip in a second at 29 m and hit nothing)
            if (nd > Knobs.Get("bthu_fire_m", 16f)) { In.FakeLeft = false; return; }
            In.FakeLeft = true;
            // a hidden batch editor is never focused, so Fight's own trigger (look needs Application.isFocused) never fires:
            // send the same command the trigger sends, from the chest at the raider's middle, at the gun's fire rate
            if (!Application.isFocused && Time.time >= shotT && Fight.Ammo > 0)
            {
                shotT = Time.time + 1f / Fight.FireRate; var chest = en.transform.position + Vector3.up * 1.3f; var aim = (near.pos + Vector3.up * 1.0f) - chest;
                Cmds.Shoot(chest, aim.normalized, chest + aim.normalized * 0.5f); shots++;
            }
            if (Time.frameCount % 120 == 0) Log($"  fighting: raider {nd:0.0} m, hp {near.hp:0}, ammo {Fight.Ammo} clips {Fight.Clips}, shots {shots}, my hp {en.hp:0}");
            if (!raidStill && nd < 14f) { raidStill = true; Still("6b_raider"); }
        }
        static bool raidStill; static float shotT; static int shots;

        static void Finish()
        {
            Time.timeScale = 1f;
            Log($"END at {GameMin():0.0} game min: clip at {(clipMin < 0f ? "never" : clipMin.ToString("0.0"))} min, raids {raids}, deaths {deaths}, shots fired {fired} (bot-sent {shots}), min hp {minHp:0}, min warmth {minWarm:0} s, errors {errors}");
            foreach (var e in errs) Log("  error: " + e);
            Done(0);
        }

        static void Done(int code) { In.FakeClear(); Ring1Save.PathForTest = null; SessionState.SetBool(Flag, false); EditorApplication.Exit(code); }
    }
}
