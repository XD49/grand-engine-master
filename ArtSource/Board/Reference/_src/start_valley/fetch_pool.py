# second pass: Commons categories + tighter searches. arg1 = out json, arg2 = spec json {sec: [src,...]}; src "cat:Name" or "q:text"
import urllib.error, json, sys, urllib.request, urllib.parse, re, html, time
spec = json.load(open(sys.argv[2], encoding="utf-8"))
UA = {"User-Agent": "RefBoardBuilder/1.0 (reference board; contact via project)"}
def get(params):
    u = "https://commons.wikimedia.org/w/api.php?" + urllib.parse.urlencode(params)
    for k in range(4):
        try: return json.load(urllib.request.urlopen(urllib.request.Request(u, headers=UA), timeout=40))
        except Exception: time.sleep(10 + 10 * k)
    return {}
def strip(s): return html.unescape(re.sub("<[^>]+>", "", s or "")).strip()
pool = {}
for k, srcs in spec.items():
    seen = set(); out = []
    for src in srcs:
        kind, v = src.split(":", 1)
        base = {"action": "query", "format": "json", "prop": "imageinfo", "iiprop": "url|extmetadata|size|mime", "iiurlwidth": 960}
        if kind == "cat": base.update({"generator": "categorymembers", "gcmtitle": "Category:" + v, "gcmtype": "file", "gcmlimit": 30})
        else: base.update({"generator": "search", "gsrsearch": v + " filetype:bitmap", "gsrnamespace": 6, "gsrlimit": 12})
        d = get(base); got = 0
        for p in d.get("query", {}).get("pages", {}).values():
            if p["title"] in seen or "imageinfo" not in p: continue
            ii = p["imageinfo"][0]; m = ii.get("extmetadata", {})
            if ii.get("mime") not in ("image/jpeg", "image/png", "image/webp") or ii.get("width", 0) < 800: continue
            seen.add(p["title"]); got += 1
            out.append({"q": src, "title": p["title"], "thumb": ii.get("thumburl"), "url": ii["url"], "page": ii["descriptionurl"], "w": ii["width"], "h": ii["height"],
                        "artist": strip(m.get("Artist", {}).get("value"))[:80], "lic": strip(m.get("LicenseShortName", {}).get("value")), "desc": strip(m.get("ImageDescription", {}).get("value"))[:300]})
        print(k, src, got, flush=True); time.sleep(2.5)
    pool[k] = out
json.dump(pool, open(sys.argv[1], "w", encoding="utf-8"), ensure_ascii=False, indent=0)
