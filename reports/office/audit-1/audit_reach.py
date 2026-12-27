# OFFICE-AUDIT-1: counts GrandEngine/Assets/_Survival and follows what the combined world reaches.
# Read only. Run from the repo root:  python reports/office/audit-1/audit_reach.py  > (prints a summary; writes reach.tsv next to it)
# How "reached" is decided (an over-reach on purpose, so "not reached" is a strong claim):
#   roots = the scripts in Survival_Loop.unity + the scripts of every asset it references (followed through .asset/.prefab GUIDs)
#         + the scene-load boots ([RuntimeInitializeOnLoadMethod] AfterSceneLoad/BeforeSceneLoad) whose guard passes there
#         + the four SleeperStart switch types
#   edge A -> B  when A's code (comments stripped, strings kept, so reflection by name counts) names a type declared in B,
#                and B's assembly is A's own or one A's asmdef references; a type declared in several files (partial) reaches all.
#   Resources.Load("x") in a reached file reaches the scripts of the asset at Resources/x.
#   Static resets ([RuntimeInitializeOnLoadMethod] SubsystemRegistration) run in every Play but only reset fields: not roots.
import os, re, json, sys, collections
ROOT = os.path.join("GrandEngine", "Assets")
SURV = os.path.join(ROOT, "_Survival")
SCENE = os.path.join(SURV, "LoopScene", "Scenes", "Survival_Loop.unity")
HERE = os.path.dirname(os.path.abspath(__file__))

def rd(p):
    with open(p, encoding="utf-8", errors="replace") as f: return f.read()

# ---- the files ----
cs = []
for d, _, fs in os.walk(SURV):
    for f in fs:
        if f.endswith(".cs"): cs.append(os.path.join(d, f).replace("\\", "/"))
cs.sort()
src = {p: rd(p) for p in cs}
lines = {p: src[p].count("\n") + (0 if src[p].endswith("\n") else 1) for p in cs}

def strip(t):
    t = re.sub(r"/\*.*?\*/", " ", t, flags=re.S)
    return re.sub(r"(?m)//.*$", "", t)  # a // inside a string is rare here; it only drops words, never adds an edge
code = {p: strip(src[p]) for p in cs}
words = {p: set(re.findall(r"\b[A-Za-z_]\w*\b", code[p])) for p in cs}

# ---- assemblies ----
asmdefs = {}  # dir -> (name, refs, editorOnly, test)
guid2asm = {}
for d, _, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith(".asmdef"):
            p = os.path.join(d, f); j = json.loads(rd(p))
            meta = rd(p + ".meta") if os.path.exists(p + ".meta") else ""
            g = re.search(r"guid: (\w+)", meta)
            if g: guid2asm[g.group(1)] = j["name"]
            asmdefs[d.replace("\\", "/")] = (j["name"], j.get("references", []), j.get("includePlatforms", []) == ["Editor"],
                                            "UNITY_INCLUDE_TESTS" in j.get("defineConstraints", []) or "Tests" in j["name"])
def asm_of(p):
    d = os.path.dirname(p)
    while d.startswith(ROOT.replace("\\", "/")):
        if d in asmdefs: return asmdefs[d]
        d = os.path.dirname(d)
    return ("Assembly-CSharp", [], "/Editor/" in p, False)
asm = {p: asm_of(p) for p in cs}
def refs_of(p):
    r = set()
    for x in asm[p][1]: r.add(guid2asm.get(x[5:], x) if x.startswith("GUID:") else x)
    return r

def kind(p):
    a = asm[p]
    if a[3] or "/Tests/" in p: return "test"
    if a[2] or "/Editor/" in p: return "editor"
    n = os.path.basename(p)
    if re.search(r"Probe|Gate|Bot|Test|Meter|Grabber|Measure|Trace|Check", n): return "gate-runtime"
    return "game"

# ---- declared types ----
decl = collections.defaultdict(set)
for p in cs:
    for m in re.finditer(r"\b(?:class|struct|interface|enum|record)\s+([A-Za-z_]\w*)", code[p]): decl[m.group(1)].add(p)
    for m in re.finditer(r"\bdelegate\s+[\w<>\[\],\s]+?\s([A-Za-z_]\w*)\s*[<(]", code[p]): decl[m.group(1)].add(p)
# members a file declares (methods, fields, properties): for the parts of one partial class, which call each other by member name
MEM = re.compile(r"\b(?:void|bool|int|float|double|string|var|IEnumerator|static|readonly|const|public|private|internal|protected|override|[A-Z]\w*(?:<[^>]*>)?(?:\[\])?)\s+([A-Za-z_]\w*)\s*(?:\(|=|;|\{|=>)")
members = {p: set(MEM.findall(code[p])) for p in cs}
mytypes = collections.defaultdict(set)  # the partial types a file holds a part of (same assembly = the same type)
for p in cs:
    for m in re.finditer(r"\bpartial\s+(?:class|struct|interface|record)\s+([A-Za-z_]\w*)", code[p]): mytypes[p].add(m.group(1))
UNITY_MSG = {"Awake","Start","Update","LateUpdate","FixedUpdate","OnEnable","OnDisable","OnDestroy","OnGUI","OnValidate","OnTriggerEnter","OnCollisionEnter","OnControllerColliderHit","OnRenderObject","OnDrawGizmos"}
def parts(t, p): return [q for q in decl[t] if q != p and t in mytypes[q] and asm[q][0] == asm[p][0]]
edges = {}
for p in cs:
    mine, rs = asm[p][0], refs_of(p); out = set()
    for w in words[p]:
        for q in decl.get(w, ()):
            if q == p or not (asm[q][0] == mine or asm[q][0] in rs or mine == "Assembly-CSharp"): continue
            if w in mytypes[q]:  # one part of a partial type, named from outside: reached when p uses Type.Member for a member it declares, or it holds a Unity message
                used = set(re.findall(r"\b" + w + r"\s*\.\s*([A-Za-z_]\w*)", code[p]))
                if (used & members[q]) or UNITY_MSG & members[q]: out.add(q)
                continue
            out.add(q)
    for t in mytypes[p]:
        for q in parts(t, p):
            if words[p] & (members[q] - members[p]) or UNITY_MSG & members[q]: out.add(q)
    edges[p] = out

# ---- GUIDs: scripts and assets ----
guid2path = {}
for d, _, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith(".meta"):
            g = re.search(r"guid: (\w+)", rd(os.path.join(d, f)))
            if g: guid2path[g.group(1)] = os.path.join(d, f[:-5]).replace("\\", "/")
YAML = (".unity", ".prefab", ".asset", ".mat", ".controller", ".overrideController", ".playable", ".mask")
def scripts_from_asset(start, seen=None):
    seen = seen if seen is not None else set(); found = set(); stack = [start]
    while stack:
        a = stack.pop()
        if a in seen or not os.path.exists(a): continue
        seen.add(a)
        if a.endswith(".cs"): found.add(a); continue
        if not a.endswith(YAML): continue
        try: t = rd(a)
        except Exception: continue
        if not t.startswith("%YAML"): continue
        for g in set(re.findall(r"guid: ([0-9a-f]{32})", t)):
            q = guid2path.get(g)
            if q: stack.append(q)
    return found

roots = {p: "in the scene Survival_Loop (or an asset it holds)" for p in scripts_from_asset(SCENE.replace("\\", "/")) if p in src}
for p in cs:
    if p.endswith("/Loop/Editor/SleeperStart.cs"): pass
for t in ("WorldPlayer", "CrashWatchRig", "WatchBeamRig", "GazeRig"):
    for p in decl[t]: roots.setdefault(p, "a SleeperStart switch")

# scene-load boots: guard read by hand (see README); value = the type whose presence lets the boot act, or None = always, or "NO" = bails out in Survival_Loop
BOOTS = {
    "CrashWatch/CrashWatchRig.cs": None, "CrashWatch/CrashWatchRestart.cs": None, "WatchBeam/WatchBeamRig.cs": None,
    "WatchGaze/GazeRig.cs": None, "Loop/WorldPlayer.cs": None, "Items/ItemsRig.cs": "TerrainOne", "Hud/World/WorldHud.cs": "LoopInventory",
    "Loop/Siege/FloorTune.cs": None, "FireScene/Structures/BuildRig.cs": "WoodFireRig", "Weather/Look/DayLook.cs": "OneRig", "Weather/Look/SnowIntensity.cs": "OneRig",
    "FireScene/LookTest.cs": "NO", "FireScene/Tools/ToolBar.cs": "NO", "Haul/TrunkRig.cs": "NO", "Swarm/FirstRaid.cs": "NO",
    "Playground/Food/PlaygroundFood.cs": "PlaygroundHost", "Playground/Pack/PlaygroundPack.cs": "PlaygroundHost",
    "Playground/PlaygroundFreeClimb.cs": "PlaygroundHost", "Playground/PlaygroundHud.cs": "PlaygroundHost",
}
boot_files = {p for p in cs if re.search(r"RuntimeInitializeLoadType\.(AfterSceneLoad|BeforeSceneLoad)", code[p]) and "/Editor/" not in p and "/Tests/" not in p}
unread = [p for p in boot_files if p[len(SURV) + 1:] not in BOOTS]

resload = collections.defaultdict(set)  # Resources name -> scripts
for d, _, fs in os.walk(ROOT):
    dd = d.replace("\\", "/")
    if "/Resources" not in dd: continue
    for f in fs:
        if f.endswith(".meta"): continue
        full = dd + "/" + f; rel = full.split("/Resources/", 1)[1].rsplit(".", 1)[0]
        resload[rel] |= scripts_from_asset(full)

def reach(start):
    got = dict(start); q = list(start)
    while True:
        while q:
            p = q.pop()
            nxt = set(edges[p])
            for m in re.finditer(r"Resources\.Load(?:All)?\s*(?:<\w+>)?\s*\(\s*\"([^\"]+)\"", src[p]):
                nxt |= {s for s in resload.get(m.group(1), ()) if s in src}
            for n in nxt:
                if n not in got: got[n] = "named by " + p[len(SURV) + 1:]; q.append(n)
        added = False
        for rel, need in BOOTS.items():
            p = SURV.replace("\\", "/") + "/" + rel
            if p in got or p not in src or need == "NO": continue
            if need is None or any(x in got for x in decl.get(need, ())):
                got[p] = "scene-load boot" + ("" if need is None else f" (acts when {need} is there)"); q.append(p); added = True
        if not added: return got

game = reach(roots)
# gates that guard the combined world: editor files that open Survival_Loop or start SleeperStart, and what they reach
NOT_GATES = ("Playground/Editor/PlaygroundWorldTools.cs", "Loop/Editor/BuildPlayTools.cs", "LoopScene/Editor/LoopSceneTools.cs")  # name Survival_Loop but open another scene (read by hand)
gates = {p: "a gate of the combined world" for p in cs if kind(p) in ("editor", "test") and re.search(r"SleeperStart|Survival_Loop\b|LoopSceneTools\.ScenePath", code[p])
         and not p.endswith(NOT_GATES)}
gate_reach = reach({**gates, **game})

rows = []
for p in cs:
    rel = p[len(SURV) + 1:]; top = rel.split("/")[0]
    st = "game" if p in game else ("gate-only" if p in gate_reach else "not-reached")
    rows.append((top, rel, lines[p], kind(p), st, game.get(p) or gate_reach.get(p) or ""))
with open(os.path.join(HERE, "reach.tsv"), "w", encoding="utf-8") as f:
    f.write("folder\tfile\tlines\tkind\treach\twhy\n")
    for r in rows: f.write("\t".join(map(str, r)) + "\n")

tot = collections.Counter(); print(f"files {len(cs)}  lines {sum(lines.values())}")
for k in ("game", "gate-runtime", "editor", "test"): print(f"  kind {k}: {sum(1 for r in rows if r[3]==k)} files, {sum(r[2] for r in rows if r[3]==k)} lines")
for k in ("game", "gate-only", "not-reached"): print(f"  reach {k}: {sum(1 for r in rows if r[4]==k)} files, {sum(r[2] for r in rows if r[4]==k)} lines")
if unread: print("BOOTS NOT READ BY HAND:", unread)

# ---- the not-reached files: who still holds them by GUID (scenes, prefabs, assets anywhere under Assets) ----
holders = collections.defaultdict(set)
want = {}
for p in cs:
    m = p + ".meta"
    if os.path.exists(m):
        g = re.search(r"guid: (\w+)", rd(m))
        if g: want[g.group(1)] = p
for d, _, fs in os.walk(ROOT):
    for f in fs:
        if not f.endswith(YAML): continue
        a = os.path.join(d, f).replace("\\", "/")
        try: t = rd(a)
        except Exception: continue
        for g in set(re.findall(r"guid: ([0-9a-f]{32})", t)):
            if g in want: holders[want[g]].add(a[len(ROOT) + 1:])
with open(os.path.join(HERE, "not_reached.tsv"), "w", encoding="utf-8") as f:
    f.write("file\tlines\tkind\tlive files it names\tscenes it names\theld by (scenes/assets)\n")
    for r in rows:
        if r[4] != "not-reached": continue
        p = SURV.replace("\\", "/") + "/" + r[1]
        live = sorted(q[len(SURV) + 1:] for q in edges[p] if q in game)
        scenes = sorted(set(re.findall(r"Survival_\w+", src[p])))
        f.write(f"{r[1]}\t{r[2]}\t{r[3]}\t{len(live)}\t{' '.join(scenes)}\t{'; '.join(sorted(holders.get(p, ())))}\n")
held_live = [r[1] for r in rows if r[4] == "not-reached" and any("Survival_Loop" in h for h in holders.get(SURV.replace("\\", "/") + "/" + r[1], ()))]
print("not-reached but held by the Loop scene:", held_live)
