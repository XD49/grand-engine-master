# BASE-BODY-REF-1: find and fetch reference pictures from Wikimedia Commons (for the director's eyes only).
# python -I ref_commons.py search "<words>" [n]       -> lists file titles
# python -I ref_commons.py get <outdir> "<File:title>" [...]   -> saves a 1400 px copy + credit line
import sys, json, time, os, hashlib, urllib.parse, urllib.request
sys.stdout.reconfigure(encoding="utf-8")
API = "https://commons.wikimedia.org/w/api.php"
if len(sys.argv) > 1 and sys.argv[1].startswith("en-"): API = "https://en.wikipedia.org/w/api.php"; sys.argv[1] = sys.argv[1][3:]  # ENWIKI: game screenshots live on en.wikipedia
if sys.argv[1] == "images":
    pass
UA = {"User-Agent": "art-reference-board/1.0 (personal study)"}
def call(**p):
    p["format"] = "json"
    for i in range(8):
        try:
            r = json.load(urllib.request.urlopen(urllib.request.Request(API + "?" + urllib.parse.urlencode(p), headers=UA), timeout=30))
            if "error" in r: raise RuntimeError(r["error"].get("code"))
            return r
        except Exception as e:
            time.sleep(5 + i * 5)
    raise SystemExit("api failed")
if sys.argv[1] == "images":
    for t in sys.argv[2:]:
        d = call(action="query", titles=t, prop="images", imlimit=50)
        for pg in d["query"]["pages"].values():
            for im in pg.get("images", []):
                if im["title"].lower().endswith((".jpg", ".jpeg", ".png")): print(t, "|", im["title"])
elif sys.argv[1] == "search":
    n = int(sys.argv[3]) if len(sys.argv) > 3 else 15
    d = call(action="query", list="search", srnamespace=6, srlimit=n, srsearch=sys.argv[2])
    for r in d.get("query", {}).get("search", []):
        if r["title"].lower().endswith((".jpg", ".jpeg", ".png", ".tif", ".tiff")): print(r["title"])
else:
    out = sys.argv[2]; os.makedirs(out, exist_ok=True)
    for t in sys.argv[3:]:
        d = call(action="query", titles=t, prop="imageinfo", iiprop="url|extmetadata", iiurlwidth=1400)
        pg = next(iter(d["query"]["pages"].values()))
        if "imageinfo" not in pg: print("MISSING", t); continue
        ii = pg["imageinfo"][0]; url = ii.get("thumburl") or ii["url"]
        name = "".join(ch if ch.isalnum() else "_" for ch in t[5:])[:48] + "_" + hashlib.md5(t.encode()).hexdigest()[:6] + ".jpg"
        req = urllib.request.Request(url, headers=UA)
        for i in range(5):
            try:
                open(os.path.join(out, name), "wb").write(urllib.request.urlopen(req, timeout=60).read()); break
            except Exception: time.sleep(4 + i * 4)
        md = ii.get("extmetadata", {})
        lic = md.get("LicenseShortName", {}).get("value", "?")
        with open(os.path.join(out, "credits.txt"), "a", encoding="utf8") as f: f.write(f"{name}\t{t}\t{lic}\n")
        print("ok", name, lic); time.sleep(1.5)
