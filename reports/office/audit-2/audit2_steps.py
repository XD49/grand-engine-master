# OFFICE-AUDIT-2: the old-scene delete list in steps (read only). Run from the repo root.
# Reuses audit-1's name graph (audit_reach.py). Keeps Survival_Loop, Survival_Playground, CwBlackStart.
import runpy, io, contextlib, os, re, collections, sys, json
here = os.path.dirname(os.path.abspath(__file__))
with contextlib.redirect_stdout(io.StringIO()):
    g = runpy.run_path(os.path.join(here, "..", "audit-1", "audit_reach.py"))
cs, src, code, lines, edges, kind, decl = g["cs"], g["src"], g["code"], g["lines"], g["edges"], g["kind"], g["decl"]
SURV = g["SURV"].replace("\\", "/"); ROOT = g["ROOT"].replace("\\", "/")
sfa, guid2path, resload = g["scripts_from_asset"], g["guid2path"], g["resload"]
rel = lambda p: p[len(SURV) + 1:]
scenes = {}
for d, _, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith(".unity"): scenes[f[:-6]] = (d.replace("\\", "/") + "/" + f)
KEEP = ["Survival_Loop", "Survival_Playground", "CwBlackStart"]
STEPS = [("1 body and animation", ["Survival_WalkPlay", "Survival_Move", "Survival_Anim", "Survival_AnimMix"]),
         ("2 digging", ["Survival_Dig", "Survival_Dig2", "Survival_Dig3"]),
         ("3 loop side scenes", ["Survival_LoopC", "Survival_SiegePlay", "Survival_GunPlay", "Survival_IcePlay", "Survival_BuildPlay", "Survival_GridPlay", "Survival_Swarm"]),
         ("4 terrain and world", ["Survival_Terrain1", "Survival_Terrain1b", "Survival_Terrain1bWood", "Survival_Valley", "Survival_World"]),
         ("5 fire, cold and the first scenes", ["Survival_Fire", "Survival_Fire2", "Survival_Night1", "Survival_Cold1", "Survival_Snow", "Survival_Hud", "Survival_Hold", "Survival_One"])]
allold = [s for _, ss in STEPS for s in ss]
assert sorted(allold + KEEP) == sorted(scenes), set(scenes) ^ set(allold + KEEP)
KEEPRX = re.compile(r"SleeperStart|Survival_Loop(?!\w)|LoopSceneTools\.ScenePath|Survival_Playground(?!\w)|PlaygroundTools\.(?:ScenePath|MakeScene)|CwBlackStart")
NEVER = ("AssemblyInfo.cs",)  # InternalsVisibleTo for tests: named by nothing, needed all the same
BOOT = dict(g["BOOTS"]); BOOT["Haul/TrunkRig.cs"] = None  # acts in every scene but Survival_Loop: the playground keeps it
SCENEBOOT = {"FireScene/LookTest.cs": "Survival_Fire2", "Swarm/FirstRaid.cs": "Survival_SiegePlay", "FireScene/Tools/ToolBar.cs": "Survival_Night1"}
def state(gone):
    live = [s for s in scenes if s not in gone]
    roots = {}
    for s in live:
        for p in sfa(scenes[s]):
            if p in src: roots.setdefault(p, "scene " + s)
    for t in ("WorldPlayer", "CrashWatchRig", "WatchBeamRig", "GazeRig"):
        for p in decl[t]: roots.setdefault(p, "switch")
    for f, s in SCENEBOOT.items():
        if s in live: roots.setdefault(SURV + "/" + f, "boot of " + s)
    gonerx = re.compile("|".join(re.escape(s) + r"(?:\.unity)?\"" for s in gone)) if gone else None  # the scene as a whole string or a path
    te = [p for p in cs if kind(p) in ("editor", "test")]
    tied = {p for p in te if gonerx and gonerx.search(code[p])}
    prot = {p for p in tied if KEEPRX.search(code[p])}
    tied -= prot
    while True:
        more = {p for p in te if p not in tied and p not in prot and any(q in tied for q in edges[p]) and not KEEPRX.search(code[p])}
        if not more: break
        tied |= more
    for p in te:
        if p not in tied: roots.setdefault(p, "editor/test kept")
    g["BOOTS"].clear(); g["BOOTS"].update({k: v for k, v in BOOT.items() if k not in SCENEBOOT})
    for p in cs:
        if p.endswith(NEVER): roots.setdefault(p, "never")
    got = g["reach"](roots)
    return set(cs) - set(got), prot, {p for p in tied if p in got}
prev = set(); gone = []; out = []
mscript = {}
for d, _, fs in os.walk(ROOT):
    for f in fs:
        if f.endswith((".asset", ".prefab")):
            a = d.replace("\\", "/") + "/" + f
            m = re.search(r"m_Script: \{fileID: \d+, guid: (\w{32})", g["rd"](a))
            if m: mscript[a] = guid2path.get(m.group(1))
for name, ss in STEPS:
    gone += ss
    dead, prot, keptTied = state(gone)
    step = sorted(dead - prev); prev = dead
    assets = sorted(a for a, s in mscript.items() if s in step)
    out.append({"step": name, "scenes": [scenes[s] for s in ss], "files": step, "assets": assets,
                "lines": sum(lines[p] for p in step), "game": sum(lines[p] for p in step if kind(p) in ("game", "gate-runtime")),
                "kept_tied": sorted(rel(p) for p in keptTied), "multi_scene_tools": sorted(rel(p) for p in prot)})
json.dump(out, open(os.path.join(here, "steps.json"), "w"), indent=1)
for o in out:
    print(f"STEP {o['step']}: {len(o['scenes'])} scenes, {len(o['files'])} files, {o['lines']} lines ({o['game']} game), {len(o['assets'])} script assets")
    print("   kept though tied (named by kept code):", o["kept_tied"][:8])
    print("   tools naming a gone scene AND a kept one (kept, need an edit):", o["multi_scene_tools"][:10])
