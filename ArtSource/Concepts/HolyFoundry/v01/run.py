"""Codex concept runner. python run.py <out_root> <name[:tries]> ...   Prompts are prompts/<name>.txt (+ prompts/_world.txt). Tries run side by side, each in its own folder."""
import sys, os, subprocess, glob, shutil, time; from concurrent.futures import ThreadPoolExecutor as TP
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = sys.argv[1]
loc = subprocess.run(["powershell", "-NoProfile", "-Command", "(Get-AppxPackage -Name OpenAI.Codex).InstallLocation"], capture_output=True, text=True).stdout.strip(); EXE = loc+r"\app\resources\codex.exe"
rd = lambda n: open(os.path.join(HERE, "prompts", n+".txt"), encoding="utf-8").read().strip()
def one(job):
    name, k = job; d = os.path.join(OUT, f"{name}_{k}"); os.makedirs(d, exist_ok=True); png = os.path.join(d, "out.png")
    if os.path.exists(png): return f"HAVE {name}_{k}"
    body = rd(name); img = []
    if body.startswith("FROM "): src, body = body.split("\n", 1); img = ["--image="+os.path.join(OUT, src[5:].strip(), "out.png")]; body = body.strip()
    shape = "square 1:1" if body.startswith("SQUARE") else "landscape 16:9"; body = body.replace("SQUARE", "", 1).strip()
    p = f"Use your image generation tool to generate ONE image, {shape}, and save it as out.png in the current folder. Do not write code to draw it; generate it with the image model. Reply with the saved file path only.\n\n{body}\n\n{rd('_world')}\n"
    t = time.time()
    try: r = subprocess.run([EXE, "exec", "--skip-git-repo-check", "-s", "workspace-write", "-C", d]+img+["-"], input=p, capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=560)
    except subprocess.TimeoutExpired: return f"TIMEOUT {name}_{k}"
    ok = os.path.exists(png); open(os.path.join(d, "log.txt"), "w", encoding="utf-8").write(r.stdout+"\n----\n"+r.stderr)
    return f"{'OK' if ok else 'FAIL'} {name}_{k} {time.time()-t:.0f}s" + ("" if ok else " | "+(r.stdout+r.stderr)[-500:])
jobs = [(a.split(":")[0], k) for a in sys.argv[2:] for k in range(1, int((a.split(":")+["2"])[1])+1)]
with TP(8) as ex:
    for m in ex.map(one, jobs): print(m, flush=True)
