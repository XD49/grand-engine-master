using System.Collections.Generic;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // PATROL-SEARCH-1 (the director 12-30: "We came crashing down. So the patrol is checking the anomaly. And if they found us they have to fight for sure. Have them look around more, and circle the wreck").
    // Behind crash.patrol_search. One behaviour, every night and everywhere; nothing here knows the first night, the gun or the wreck:
    //   a signal    a point of interest (CrashWatchPatrol.Raise): a fire, a shot, the crash. It draws the patrol that walks its far route nearest by; how long that takes is distance over speed, no timer
    //   the search  each machine has its own place on a circle round the signal; it walks the circle, stops, turns inward and sweeps its light. One of them stops at a hull's open end and looks in
    //   seeing      in the dark the light IS the sight: he must be in it, in reach, on a clear line. By a fire they see him without it, from further and faster. By day as before (the front cone)
    //   noticing    fills while he is seen, drains while he is not. Full = it attacks, always. Lost = the circle again, round where he was last seen
    //   leaving     nothing found for searchForS: back to the far route, and out of the world once he cannot see it. A fire that burns the next night draws them again
    public sealed partial class CrashWatchPatrol
    {
        public static bool SearchOn; public static readonly Interest Crash = new Interest("crash", "the crash", "wreck searcher", false, s => new InterestN { strength = s.crashStrength, carryM = 500f, validS = 5f });
        enum Hunt : byte { Out, Walk, Ring, Home }
        Hunt hunt; Vector3 ringAt; Interest ringKind; float ringT, huntSayT; int partDone = int.MinValue; float dueT = -1f; string dueWhy = ""; bool partOpen, partFirst; Transform beamRoot; Material beamMat;
        readonly float[] fill = new float[SwarmRig.Max], ringDeg = new float[SwarmRig.Max], stopT = new float[SwarmRig.Max], goT = new float[SwarmRig.Max], beamYaw = new float[SwarmRig.Max], fullest = new float[SwarmRig.Max], sawFor = new float[SwarmRig.Max]; readonly int[] stops = new int[SwarmRig.Max]; readonly bool[] standing = new bool[SwarmRig.Max], atMouth = new bool[SwarmRig.Max], lineOk = new bool[SwarmRig.Max];
        sealed class Lamp { public Light L; public LineRenderer Ray; } readonly List<Lamp> lamps = new List<Lamp>();
        // read-outs (gates)
        public int SearchFound { get; private set; } public int SearchBroken { get; private set; } public int SearchLost { get; private set; } public int SearchStops { get; private set; } public int SearchMouth { get; private set; } public int SearchSkips { get; private set; } public int SearchEnds { get; private set; } public float SearchLastS { get; private set; } public string HuntNow => hunt.ToString();
        public float FillOf(int k) => fill[k]; public bool Attacks(int k) => own[k] == Own.Attack; public float BeamYawOf(int k) => beamYaw[k]; public bool Stands(int k) => standing[k]; public float FirstFoundAfterS { get; private set; } = -1f; public float SeenBeforeS { get; private set; } = -1f; public Vector3 RingAt => ringAt;
        /// <summary>the light a machine carries reaches this far, m</summary>
        public float BeamM => NightM(Me());

        void SearchBegin() { hunt = Hunt.Out; partDone = int.MinValue; dueT = -1f; partOpen = partFirst = false; ringKind = null; RuleBegin(); SearchFound = SearchBroken = SearchLost = SearchStops = SearchMouth = SearchSkips = SearchEnds = 0; SearchLastS = 0f; FirstFoundAfterS = SeenBeforeS = -1f; for (int k = 0; k < fill.Length; k++) { fill[k] = 0f; standing[k] = false; } LampsOff(); }
        void LampsOff() { foreach (var l in lamps) { if (l.L) l.L.enabled = false; if (l.Ray) l.Ray.enabled = false; } }

        // when a patrol sets out: each equal part of every night, if something draws it. The crash draws the one of the part he falls in
        void SearchDue(bool held)
        {
            float hn = Mathf.Repeat(one.Clock.HourNow - r.S.startHour, 24f); int parts = Mathf.Max(1, S.nightVisits); if (partDone == int.MinValue) { partDone = -1; if (!Rule) Raise(Crash, Wreck()); }
            int part = hn < 12f ? Mathf.Min(parts - 1, (int)(hn / (12f / parts))) : -1; Burning();
            // each part of the night holds one visit; it waits there until something draws it, and is lost with its part. A shot or a light far from any route counts from the wreck, as a fire does
            if (part != partDone) { if (partOpen) Debug.Log($"CW search: part {partDone + 1} of {parts} of the night is over (clock {one.Clock.Face}); nothing drew a patrol in it"); partFirst = partDone == -1 && Visits == 0; partDone = part; partOpen = part >= 0; }
            int shots = Gun ? ShotCount() : 0; bool shot = Gun && shotsWas >= 0 && shots > shotsWas; if (Gun && !Swarm) shotsWas = shots; var me = Me(); float lightM = OwnLight(me, out string lightBy); if (lightM > 0f && OwnDark) Raise(HisLight, me);
            if (Rule && shot && !Swarm) Raise(Shot, me); // PATROL-PLAYER-1 (once the swarm is made SearchTick raises it)
            if (partOpen && dueT < 0f)
            {
                string by = Rule ? RuleDraw(partFirst) : partFirst ? "the crash" : FireWithin(Wreck(), S.fireSeeM, out _) || FireWithin(me, S.sightFireNearM, out _) && Flat(me - Wreck()).magnitude < S.routeFarM ? "a fire" : shot && Flat(me - Wreck()).magnitude < S.hearShotM ? "a shot" : lightM > 0f && OwnDark && Flat(me - Wreck()).magnitude < S.routeFarM ? "his light (" + lightBy + ")" : null;
                if (by != null)
                {
                    // where it walks its route when the signal comes: by seed and turn, 0 to routeAlongM from the point nearest to the signal
                    float along = (float)new System.Random(r.T.Seed * 811 + Visits * 37 + 3).NextDouble() * S.routeAlongM, ms = Mathf.Max(0.5f, Swarm && Swarm.WalkMs > 0f ? Swarm.WalkMs : 2.3f); Visits++; partOpen = false;
                    dueT = Time.time + along / ms; dueWhy = by; Debug.Log($"CW search: {dueWhy} draws a patrol (clock {one.Clock.Face}, part {part + 1} of {parts}); it is {along:0} m along its route from the nearest point, {along / ms:0} s at {ms:0.0} m/s");
                }
            }
            if (dueT >= 0f && Time.time >= dueT && !held) { dueT = -1f; if (Patrol1AtS < 0f) Patrol1AtS = Time.time - WokeAt; SpawnPatrol(S.patrolN, (r.T.Seed + Visits) % Routes.Length); if (hunt == Hunt.Home && !Rule) hunt = Hunt.Out; }
        }
        public static readonly Interest HisLight = new Interest("light", "his light", "light searcher", true, s => new InterestN { strength = s.fireStrength * 0.9f, carryM = s.fireSeeM, validS = 1f });
        /// <summary>the light he carries: from how far it shows him in the dark, m (0 = none): the head light that is on, a burning stick in his hand</summary>
        float OwnLight(Vector3 me, out string by)
        {
            by = ""; float m = 0f; if (GE.Survival.Rig.HeadLamp.Shining().On) { m = S.sightLampM; by = "the head light"; }
            if (S.sightTorchM > m && fire && fire.W != null) foreach (var g in fire.W.Groups) if (g.Held && g.Kw > 0.1f && Flat(g.At - me).magnitude < 2f) { m = S.sightTorchM; by = "a burning stick in his hand"; break; }
            return m;
        }
        Vector3 Wreck() => r.PlaceNear(PlaceKind.HullFire, r.SiteAt, out var h) ? h.At : r.SiteAt;
        bool Mouth(Vector3 near, out Vector3 at, out Vector3 way) { bool any = r.PlaceNear(PlaceKind.Opening, near, out var o); at = o.At; way = o.Out; return any; } // CRASH-KINDS: the opening nearest to where they search

        void RingRound(Interest kind, Vector3 at, string why)
        {
            ringKind = kind; ringAt = at; hunt = Hunt.Walk; ringT = Time.time; points.RemoveAll(x => !x.kind.Seen && Flat(x.at - at).magnitude < 1f); int n = 0, i = 0; for (int k = 0; k < Swarm.Count; k++) if (Mine(k)) n++; if (n == 0) return;
            float a0 = -1f; for (int k = 0; k < Swarm.Count; k++) { if (!Mine(k)) continue; var o = Flat(Swarm.Pos[k] - at); if (a0 < 0f) a0 = Mathf.Repeat(Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg, 360f); ringDeg[k] = a0 + i++ * 360f / n; stops[k] = 0; standing[k] = false; goT[k] = Time.time; fullest[k] = 0f; }
            if (Rule) RuleMap();
            Debug.Log($"CW search: {n} machines go to {kind.Place} at ({at.x:0}, {at.z:0}): {why} (clock {one.Clock.Face})");
        }
        bool Mine(int k) => Swarm.IsAlive(k) && !Swarm.FromRaid[k];
        // its next place: on the circle, on the map, on open ground; every third stop of the first one: the open end of the hull
        Vector3 RingGoal(int k, bool mouth)
        {
            if (mouth && Mouth(ringAt, out var hull, out var way)) { var m = hull + way * S.searchMouthM; m.y = G(m.x, m.z); if (OnMap(m) && !Blocked(m)) return m; }
            for (int t = 0; t < 12; t++) { for (float m = 1f; m <= 1.31f; m += 0.15f) { var p = ringAt + Quaternion.Euler(0f, ringDeg[k], 0f) * Vector3.forward * S.searchCircleM * m; p.y = G(p.x, p.z); if (OnMap(p) && !Blocked(p)) return p; } ringDeg[k] += 30f; SearchSkips++; }
            var q = ringAt + Quaternion.Euler(0f, ringDeg[k], 0f) * Vector3.forward * S.searchCircleM; q.y = G(q.x, q.z); return q;
        }
        bool Blocked(Vector3 p) { quiet = true; bool b = RockAt(p.x, p.z); quiet = false; return b; }
        readonly Vector3[] movedAt = new Vector3[SwarmRig.Max]; readonly float[] movedT = new float[SwarmRig.Max]; // when it last got on, to see one that is held up
        readonly Vector3[] ringGoal = new Vector3[SwarmRig.Max]; readonly bool[] hasGoal = new bool[SwarmRig.Max];
        void NextPlace(int k, bool first) { atMouth[k] = !first && k == firstMine && Mouth(ringAt, out var hull, out _) && Flat(ringAt - hull).magnitude < S.searchCircleM && stops[k] % 3 == 1; if (!first && !atMouth[k]) ringDeg[k] += S.searchStepDeg; ringGoal[k] = RingGoal(k, atMouth[k]); hasGoal[k] = true; wayT[k] = 0f; goT[k] = movedT[k] = Time.time; movedAt[k] = Swarm.Pos[k]; standing[k] = false; Swarm.Leaving[k] = false; }
        int firstMine; readonly bool[] otherWay = new bool[SwarmRig.Max]; static readonly float[] wayDeg = { 30f, 20f, 45f, 10f, 60f }; readonly float[] wayT = new float[SwarmRig.Max]; readonly Vector3[] wayAt = new Vector3[SwarmRig.Max]; float now0 => Time.time;
        /// <summary>the next bit of its walk to a goal: out by the open end if it is in the hull, else round on the circle, never straight across the thing they search</summary>
        Vector3 Way(int k, Vector3 p, Vector3 goal)
        {
            if (Mouth(ringAt, out var hull, out var way) && Flat(p - hull).magnitude < S.searchMouthM * 0.75f && Flat(goal - hull).magnitude > S.searchMouthM * 0.75f) { var m = hull + way * S.searchMouthM; m.y = G(m.x, m.z); if (OnMap(m)) return m; }
            var a = Flat(p - ringAt); var b = Flat(goal - ringAt); if (a.magnitude > S.searchCircleM * 2f || a.sqrMagnitude < 0.01f || b.sqrMagnitude < 0.01f) return goal;
            // a blocked line hands the walk to the swarm's shared path, and that leads to the middle: each bit must be open from where it stands
            float turn = Vector3.SignedAngle(a, b, Vector3.up); bool Open(Vector3 q) => OnMap(q) && !Blocked(q) && LineClear(p + Vector3.up * 0.6f, q + Vector3.up * 0.6f);
            if (Mathf.Abs(turn) < 45f && !otherWay[k] && Open(goal)) return goal;
            if (now0 < wayT[k]) return wayAt[k]; wayT[k] = now0 + 0.5f; float side = (turn < 0f ? -1f : 1f) * (otherWay[k] ? -1f : 1f); 
            for (int q = 0; q < wayDeg.Length; q++) for (float m = 1f; m < 1.65f; m += 0.2f) { var w = ringAt + Quaternion.Euler(0f, side * wayDeg[q], 0f) * a.normalized * S.searchCircleM * m; w.y = G(w.x, w.z); if (Open(w)) return wayAt[k] = w; }
            return wayAt[k] = goal;
        }

        /// <summary>does it see him now? In the dark: he is in its light, or a fire or his own light shows him and he is in its front cone. By day the front cone</summary>
        bool SeesNow(int k, Vector3 me, bool dark, bool lit, float litM, bool attacking, out bool fast)
        {
            var p = Swarm.Pos[k]; var to = Flat(me - p); float d = to.magnitude; fast = lit || !dark; bool see = false;
            if (d < 1.2f || attacking) see = d <= (dark && !lit ? NightM(me) * 1.5f : Mathf.Max(DayM(me), litM));
            else { float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; if (dark && d <= NightM(me) && Mathf.Abs(Mathf.DeltaAngle(yaw, beamYaw[k])) <= S.beamDeg * 0.5f) see = true; if (!see && (lit || !dark) && d <= (dark ? litM : DayM(me)) && Mathf.Abs(Mathf.DeltaAngle(yaw, Swarm.Yaw(k))) <= S.sightConeDeg * 0.5f) see = true; }
            return see && LineClear(p + Vector3.up * 0.6f, me + Vector3.up * 1.1f);
        }

        void SearchTick()
        {
            var me = Me(); float now = Time.time, dt = Time.deltaTime; if (ownPendN > 0 && now >= ownPendT) OwnSpawn(ownPendN, ownPendRoute); Burning();
            if (Gun) { int shots = ShotCount(); if (shotsWas < 0 || shots < shotsWas) shotsWas = shots; else if (shots != shotsWas) { shotsWas = shots; Raise(Shot, me); } }
            bool dark = OwnDark, byFire = FireWithin(me, S.sightFireNearM, out _), down = cb && cb.Dying, fighting = false; float litM = Mathf.Max(byFire ? S.sightLitM : 0f, OwnLight(me, out string lightBy)); bool lit = litM > 0f; int alive = 0; var mid = Vector3.zero; firstMine = -1;
            for (int k = 0; k < Swarm.Count; k++)
            {
                if (!Mine(k)) continue; if (firstMine < 0) firstMine = k; var p = Swarm.Pos[k]; float d = Flat(p - me).magnitude;
                if (ownGen[k] != Swarm.Gen[k]) { ownGen[k] = Swarm.Gen[k]; own[k] = Own.Job; seenT[k] = -99f; sightT[k] = now + (k % 5) * 0.03f; nearT[k] = now; fill[k] = fullest[k] = 0f; standing[k] = hasGoal[k] = false; beamYaw[k] = Swarm.Yaw(k); if (hunt == Hunt.Ring || hunt == Hunt.Walk) { ringDeg[k] = k * 137f; goT[k] = now; } }
                if ((d <= S.removeFarM && hunt != Hunt.Home) || (hunt == Hunt.Home && Flat(p - ringAt).magnitude < S.routeFarM * 0.6f) || SeesAt(p) || (Rule && AtSearch(p, d))) nearT[k] = now;
                else if (now - nearT[k] >= (hunt == Hunt.Home ? 3f : S.removeUnseenS)) { Free(k); own[k] = Own.Job; Swarm.Remove(k); OwnRemoved++; continue; }
                alive++; mid += p; bool fast = false; if (now >= sightT[k]) { sightT[k] = now + 0.1f; lineOk[k] = !down && SeesNow(k, me, dark, lit, litM, own[k] == Own.Attack, out fast); if (lineOk[k]) seenT[k] = now; } fast = lit || !dark;
                bool sees = lineOk[k];
                if (own[k] == Own.Attack)
                {
                    fighting = true; if (sees) lastSeen = me; if (now - seenT[k] < Mathf.Max(0.5f, S.loseS - Life.settings.chaseS)) Life.Call(p, 0.05f);
                    if (now - seenT[k] >= S.loseS) { own[k] = Own.Job; fill[k] = 0f; OwnLost++; SearchLost++; Debug.Log($"CW search: machine {k} lost him, not seen for {S.loseS:0} s, {d:0} m off (clock {one.Clock.Face})"); bool any = false; for (int q = 0; q < Swarm.Count; q++) if (Mine(q) && own[q] == Own.Attack) any = true; if (!any) RingRound(LastSeen, lastSeen, "they lost him there"); }
                }
                else
                {
                    float was = fill[k]; fill[k] = Mathf.Clamp01(fill[k] + (sees ? dt / Mathf.Max(0.05f, fast ? S.noticeLitS : S.noticeS) : -dt / Mathf.Max(0.05f, S.noticeDrainS))); if (sees) sawFor[k] += dt; fullest[k] = Mathf.Max(fullest[k], fill[k]);
                    if (was <= 0f && fill[k] > 0f) { own[k] = Own.Notice; OwnSaw++; sawFor[k] = 0f; fullest[k] = 0f; noticeT[k] = now; GE.Survival.Core.Sfx.Play("core_whine_rise", p + Vector3.up * 0.5f, S.noticeVol, Random.Range(2.2f, 2.6f)); Debug.Log($"CW search: machine {k} begins to notice him at {d:0} m ({(byFire ? "lit by a fire" : lit ? "lit by " + lightBy : dark ? "in its light" : "by day")}) (clock {one.Clock.Face})"); }
                    if (own[k] == Own.Notice)
                    {
                        var to = Flat(me - p); to = to.sqrMagnitude > 0.01f ? to.normalized : Vector3.forward; if (sees) { Swarm.RunTo[k] = p + to * 0.5f; } Swarm.Leaving[k] = true; Swarm.HasRunTo[k] = 1; float want = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; if (sees) beamYaw[k] = Mathf.MoveTowardsAngle(beamYaw[k], want, S.beamFollowDegS * dt);
                        if (fill[k] >= 1f) { own[k] = Own.Attack; SearchFound++; lastSeen = me; if (FirstFoundAfterS < 0f) { FirstFoundAfterS = now - WokeAt; SeenBeforeS = now - noticeT[k]; } Free(k); seenT[k] = now; Life.Call(p, 0.05f); fighting = true; Debug.Log($"CW search: machine {k} FOUND him and attacks, {d:0} m off, {now - noticeT[k]:0.0} s after its first look (clock {one.Clock.Face})"); }
                        else if (fill[k] <= 0f) { own[k] = Own.Job; SearchBroken++; Free(k); if (hasGoal[k]) NextPlace(k, true); Debug.Log($"CW search: machine {k} did not make him out (it got to {fullest[k] * 100f:0} %) and searches on (clock {one.Clock.Face})"); }
                    }
                    else JobStep(k, p, now, dt);
                }
            }
            if (alive == 0) { hunt = Hunt.Out; LampsOff(); return; }
            mid /= alive;
            // what draws them now: the strongest signal. While they search, only a stronger or a newer one that is heard
            if (hunt == Hunt.Out && Rule) RuleOut(mid); else if (hunt == Hunt.Out) { if (Strongest(mid, true, -1f, out var kind, out var at)) RingRound(kind, at, "it draws them"); else RingRound(Crash, Wreck(), "the crash draws them"); }
            else if (!fighting && Strongest(mid, false, hunt == Hunt.Home ? -1f : ringKind.N(S).strength - 0.001f, out var hk, out var hat) && (hk != ringKind || Flat(hat - ringAt).magnitude > 3f)) RingRound(hk, hat, "it was heard");
            if (fighting) ringT = Mathf.Max(ringT, now - 1f);
            if (hunt == Hunt.Walk && NearestTo(ringAt) < S.searchCircleM * 1.4f) { hunt = Hunt.Ring; ringT = now; for (int k = 0; k < Swarm.Count; k++) if (Mine(k) && own[k] == Own.Job) NextPlace(k, true); Debug.Log($"CW search: they circle {ringKind.Place} (clock {one.Clock.Face}, {now - WokeAt:0} s after waking)"); }
            if (hunt == Hunt.Ring && !fighting && now - ringT >= S.searchForS) { hunt = Hunt.Home; SearchEnds++; SearchLastS = now - ringT; for (int k = 0; k < Swarm.Count; k++) if (Mine(k) && own[k] == Own.Job) { Free(k); hasGoal[k] = false; standing[k] = false; } Debug.Log($"CW search: nothing found for {S.searchForS:0} s; {alive} go back to their route (clock {one.Clock.Face})"); if (Rule) RuleEmpty(mid); }
            if (Rule) RuleTick(fighting, now);
            { var o = Flat(mid - ringAt); o = o.sqrMagnitude > 1f ? o.normalized : Vector3.forward; Swarm.Target = hunt == Hunt.Home ? ringAt + o * (S.routeFarM + 60f) : ringAt; if (hunt == Hunt.Home) for (int k = 0; k < Swarm.Count; k++) if (Mine(k) && own[k] == Own.Job) { Swarm.RunTo[k] = Way(k, Swarm.Pos[k], Swarm.Target); Swarm.HasRunTo[k] = 1; } }
            Lights(me, dark, now);
        }
        static readonly Interest LastSeen = new Interest("last seen", "where he was last seen", "searcher", false, s => new InterestN { strength = s.shotStrength, carryM = 0f, validS = 0f }); Vector3 lastSeen;
        void Free(int k) { Swarm.Leaving[k] = false; Swarm.HasRunTo[k] = 0; }
        // on the circle: walk to its place, stop, turn to the middle and sweep the light over it, then the next place
        void JobStep(int k, Vector3 p, float now, float dt)
        {
            float ahead = Swarm.Yaw(k);
            if (hunt == Hunt.Ring && hasGoal[k])
            {
                if (!standing[k])
                {
                    Swarm.RunTo[k] = Way(k, p, ringGoal[k]); Swarm.HasRunTo[k] = 1; Swarm.Leaving[k] = false; ahead += 35f * Mathf.Sin(now * 1.1f + k * 2f); if (Flat(p - movedAt[k]).magnitude > 0.8f) { movedAt[k] = p; movedT[k] = now; }
                    if (Flat(ringGoal[k] - p).magnitude < 1.6f) { standing[k] = true; otherWay[k] = false; stopT[k] = now; SearchStops++; if (atMouth[k]) SearchMouth++; stops[k]++; } else if (now - movedT[k] > S.searchHeldS && !otherWay[k]) { otherWay[k] = true; wayT[k] = 0f; movedT[k] = now; } else if (now - goT[k] > S.searchWalkS || now - movedT[k] > S.searchHeldS) { otherWay[k] = false; SearchSkips++; stops[k]++; NextPlace(k, false); }
                }
                else
                {
                    var look = atMouth[k] && Mouth(ringAt, out var hull, out _) ? hull : ringAt; var to = Flat(look - p).normalized; Swarm.RunTo[k] = p + to * 0.5f; if (Vector3.Angle(Quaternion.Euler(0f, ahead, 0f) * Vector3.forward, to) > 25f) { Swarm.HasRunTo[k] = 1; Swarm.Leaving[k] = true; } else { Swarm.RunTo[k] = p; Swarm.HasRunTo[k] = 1; Swarm.Leaving[k] = true; }
                    ahead = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg + S.huntSweepDeg * Mathf.Sin((now - stopT[k]) * Mathf.PI * 2f / Mathf.Max(1f, S.searchStopS)); if (now - stopT[k] >= S.searchStopS) NextPlace(k, false);
                }
            }
            else ahead += 30f * Mathf.Sin(now * 0.9f + k * 2f);
            beamYaw[k] = Mathf.MoveTowardsAngle(beamYaw[k], ahead, 90f * dt);
        }
        // the light is drawn as it is counted: the same angle, the same reach. The nearest few to him are true lights; every one has its ray in the fog, which ends on the first solid
        void Lights(Vector3 me, bool dark, float now)
        {
            if (!beamRoot) { beamRoot = new GameObject("Patrol lights (stand-in)").transform; beamRoot.SetParent(transform, false); beamMat = new Material(Shader.Find("Sprites/Default")) { name = "patrol light ray" }; var tx = new Texture2D(2, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < 32; y++) { float v = Mathf.Abs((y + 0.5f) / 32f - 0.5f) * 2f; for (int x = 0; x < 2; x++) tx.SetPixel(x, y, new Color(1f, 1f, 1f, (1f - v) * (1f - v))); } tx.Apply(); beamMat.mainTexture = tx; }
            int n = 0; if (dark) for (int k = 0; k < Swarm.Count; k++)
            {
                if (!Mine(k)) continue; if (n >= lamps.Count) { var go = new GameObject("patrol light"); go.transform.SetParent(beamRoot, false); var l = go.AddComponent<Light>(); l.type = LightType.Spot; l.shadows = LightShadows.None; var ln = go.AddComponent<LineRenderer>(); ln.useWorldSpace = true; ln.positionCount = 2; ln.sharedMaterial = beamMat; ln.textureMode = LineTextureMode.Stretch; ln.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; ln.receiveShadows = false; lamps.Add(new Lamp { L = l, Ray = ln }); }
                var q = lamps[n++]; var eye = Swarm.Pos[k] + Vector3.up * 0.75f; float near = Flat(me - eye).magnitude; float pitch = 4f; if (own[k] != Own.Job) { var to = me + Vector3.up - eye; pitch = -Mathf.Atan2(to.y, Flat(to).magnitude) * Mathf.Rad2Deg; }
                var rot = Quaternion.Euler(pitch, beamYaw[k], 0f); var fwd = rot * Vector3.forward; float len = BeamM; int hn = Physics.RaycastNonAlloc(eye, fwd, sightHits, len, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < hn; i++) { var c = sightHits[i].collider; if (!c || c.transform.IsChildOf(Swarm.transform) || c.transform.IsChildOf(one.Valley.Player.transform) || c.name == "body keep-out" || c.bounds.size.y < 0.5f) continue; len = Mathf.Min(len, sightHits[i].distance); }
                Color col = SwarmGlow.Lamp(Color.Lerp(new Color(1f, 0.86f, 0.62f), new Color(1f, 0.25f, 0.12f), own[k] == Own.Attack ? 1f : fill[k])); q.L.transform.SetPositionAndRotation(eye, rot); q.L.enabled = near < 45f; q.L.spotAngle = S.beamDeg; q.L.innerSpotAngle = S.beamDeg * 0.6f; q.L.range = BeamM * 1.15f; q.L.intensity = S.beamBright; q.L.color = col;
                q.Ray.enabled = true; q.Ray.SetPosition(0, eye + fwd * 0.3f); q.Ray.SetPosition(1, eye + fwd * len); q.Ray.startWidth = 0.16f; q.Ray.endWidth = 2f * len * Mathf.Tan(S.beamDeg * 0.5f * Mathf.Deg2Rad); col.a = S.beamHaze; q.Ray.startColor = col; col.a = S.beamHaze * 0.12f; q.Ray.endColor = col;
            }
            for (int i = n; i < lamps.Count; i++) { lamps[i].L.enabled = false; lamps[i].Ray.enabled = false; }
        }
    }
}
