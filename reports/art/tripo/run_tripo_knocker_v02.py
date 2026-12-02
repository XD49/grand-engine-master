"""v02: Tripo multiview on the SAME three Codex v02 views Meshy got (front, left/claw side, back), two topology tries.
Run from wt-art:  python reports/art/tripo/run_tripo_knocker_v02.py <stage> [--dry]
  c_smart  H3.1 multiview + smart_low_poly (Tripo "Smart Mesh"), face_limit 4000, texture on, PBR off   ~40 credits
  c_quad   P2 multiview + quad (native quad topology), face_limit 4000, texture on, PBR off            ~35-40 credits
Wallet: API (SDK). Same safety as v01: exists-check, ONE balance check (stops at 0), meta without URLs, key never printed.
The model file keeps the extension Tripo returns (quad may come back as FBX).
"""
import os, sys, json, asyncio, time

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
MV = os.path.join(HERE, "..", "meshy", "multiview", "codex_knocker_a_mv_%s_v02.png")
STAGES = {
    "c_smart": dict(dir="testC-v02", name="knocker_a_tripo_C_mv_smart_v02", call="multiview_to_model",
                    args=dict(images=[MV % "front", MV % "side", MV % "back", None], model_version="v3.1-20260211",
                              smart_low_poly=True, face_limit=4000, texture=True, pbr=False)),
    "c_quad": dict(dir="testC-v02", name="knocker_a_tripo_C_mv_quad_v02", call="multiview_to_model",
                   args=dict(images=[MV % "front", MV % "side", MV % "back", None], model_version="P2-20260801",
                             quad=True, face_limit=4000, texture=True, pbr=False)),
}

def plan(stage, task_id):
    s = json.loads(json.dumps(STAGES[stage]))
    if stage == "seg":
        if not task_id: sys.exit("seg needs the task id of a finished model task")
        src = next((m for m in (os.path.join(HERE, d, f) for d in ("testA-v01", "testB-v01") if os.path.isdir(os.path.join(HERE, d))
                                for f in os.listdir(os.path.join(HERE, d)) if f.endswith("_meta.json"))
                    if json.load(open(m)).get("task_id") == task_id), None)
        if not src: sys.exit("no local meta for that task id")
        s["dir"] = os.path.basename(os.path.dirname(src))
        s["name"] = json.load(open(src))["name"] + "_seg"
        s["args"] = dict(original_model_task_id=task_id, **s["args"])
    return s


async def run(stage, task_id, dry):
    s = plan(stage, task_id)
    jd = os.path.join(HERE, s["dir"]); out = os.path.join(jd, s["name"])
    for p in [out + e for e in (".glb", ".fbx", ".obj", "_meta.json")]:
        if os.path.exists(p): sys.exit("exists: " + p)
    for k in ("image",):
        if k in s["args"] and not os.path.exists(s["args"][k]): sys.exit("missing input " + s["args"][k])
    for p in s["args"].get("images", []) or []:
        if p and not os.path.exists(p): sys.exit("missing input " + p)
    show = {k: ([os.path.basename(x) if x else None for x in v] if isinstance(v, list) else (os.path.basename(v) if k == "image" else v))
            for k, v in s["args"].items()}
    print("STAGE", stage, "->", os.path.relpath(out, HERE), s["call"], json.dumps(show))
    if dry:
        print("DRY RUN: nothing sent"); return
    from tripo_common import client
    from tripo3d import TaskStatus
    os.makedirs(jd, exist_ok=True)
    async with client() as c:
        b0 = (await c.get_balance()).balance
        print("BALANCE before", b0)
        if b0 <= 0: sys.exit("balance is 0: stop and report")
        t0 = time.time()
        tid = await getattr(c, s["call"])(**s["args"])
        print("SUBMITTED", tid)
        meta = dict(wallet="API (SDK)", stage=stage, name=s["name"], task_id=tid, call=s["call"], settings=show, balance_before=b0)
        json.dump(meta, open(out + "_meta.json", "w"), indent=1)
        task = await c.wait_for_task(tid, timeout=1800)
        meta.update(status=task.status.value, seconds=round(time.time() - t0))
        if task.status == TaskStatus.SUCCESS:
            o = task.output
            url = o.model_url or o.model or o.pbr_model or o.base_model
            ext = os.path.splitext(url.split("?")[0])[1].lower() or ".glb"
            await c.download_file(url, out + ext); meta.update(model_file=os.path.basename(out + ext))
            if o.rendered_image:
                ext = os.path.splitext(o.rendered_image.split("?")[0])[1] or ".webp"
                await c.download_file(o.rendered_image, out + "_preview" + ext)
        b1 = (await c.get_balance()).balance
        meta.update(balance_after=b1, credits_used=round(b0 - b1, 2))
        json.dump(meta, open(out + "_meta.json", "w"), indent=1)
        print("DONE", meta["status"], "credits", meta["credits_used"], "seconds", meta["seconds"], "balance", b1)


if __name__ == "__main__":
    a = [x for x in sys.argv[1:] if x != "--dry"]
    if not a or a[0] not in STAGES: sys.exit(__doc__)
    asyncio.run(run(a[0], a[1] if len(a) > 1 else None, "--dry" in sys.argv))
