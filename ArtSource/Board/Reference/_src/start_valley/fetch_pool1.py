# Commons search -> pool json (per section, candidates with thumb, page, artist, licence)
import json, sys, urllib.request, urllib.parse, re, html, time
Q = {
 "s1": ["taiga river valley winter aerial", "glacial valley winter aerial Alaska", "U-shaped valley snow winter", "Kolyma valley winter", "Lapland river valley winter fell", "Brooks Range valley winter", "Yakutia valley winter mountains"],
 "s2": ["burned forest winter snow", "forest fire aftermath snow trees", "burnt forest snow Alaska", "dead standing trees snow burn", "Yellowstone burned forest snow", "burned spruce snow"],
 "s3": ["frozen river winter gravel bar", "frozen braided river winter", "oxbow lake frozen", "log jam river winter", "driftwood frozen river", "frozen river Yakutia", "frozen river Alaska winter"],
 "s4": ["frozen bog winter trees", "muskeg winter", "bog winter pine snow", "glacial erratic boulder snow", "erratic boulder winter", "peat bog snow Finland"],
 "s5": ["ice fog", "ice fog Fairbanks", "valley fog winter", "freezing fog river winter", "frost fog dusk winter", "sea smoke river cold"],
 "s6": ["birch bark close up", "birch bark winter", "Fomes fomentarius birch winter", "tinder fungus birch", "pine resin trunk", "fatwood", "lingonberry snow", "cranberry snow winter", "rowan berries snow"],
 "s7": ["tree line mountain winter", "krummholz snow", "timberline winter", "tundra winter mountains", "scree slope snow", "cliffs winter mountain snow", "glacier winter mountain Alaska", "mountain birch winter Lapland"],
 "s8": ["hanging valley winter", "cirque lake winter", "tarn winter snow", "frozen waterfall", "ice fall frozen waterfall winter", "corrie snow winter lake"],
 "s9": ["beaver lodge winter", "beaver dam winter", "animal tracks snow", "wolf tracks snow", "moose tracks snow", "hare tracks snow", "fox tracks snow"],
}
UA = {"User-Agent": "RefBoardBuilder/1.0 (reference board; contact via project)"}
def get(params):
    u = "https://commons.wikimedia.org/w/api.php?" + urllib.parse.urlencode(params)
    for k in range(3):
        try:
            return json.load(urllib.request.urlopen(urllib.request.Request(u, headers=UA), timeout=40))
        except Exception as e:
            time.sleep(2)
    return {}
def strip(s): return html.unescape(re.sub("<[^>]+>", "", s or "")).strip()
pool = {}
for k, qs in Q.items():
    seen = set(); out = []
    for q in qs:
        d = get({"action": "query", "format": "json", "generator": "search", "gsrsearch": q + " filetype:bitmap", "gsrnamespace": 6, "gsrlimit": 14,
                 "prop": "imageinfo", "iiprop": "url|extmetadata|size|mime", "iiurlwidth": 960})
        for p in sorted(d.get("query", {}).get("pages", {}).values(), key=lambda p: p.get("index", 0)):
            if p["title"] in seen or "imageinfo" not in p: continue
            ii = p["imageinfo"][0]; m = ii.get("extmetadata", {})
            if ii.get("mime") not in ("image/jpeg", "image/png", "image/webp"): continue
            if ii.get("width", 0) < 900: continue
            seen.add(p["title"])
            out.append({"q": q, "title": p["title"], "thumb": ii.get("thumburl"), "url": ii["url"], "page": ii["descriptionurl"],
                        "w": ii["width"], "h": ii["height"], "artist": strip(m.get("Artist", {}).get("value"))[:80],
                        "lic": strip(m.get("LicenseShortName", {}).get("value")), "desc": strip(m.get("ImageDescription", {}).get("value"))[:300]})
        time.sleep(0.3)
    pool[k] = out; print(k, len(out), flush=True)
json.dump(pool, open(sys.argv[1], "w", encoding="utf-8"), ensure_ascii=False, indent=0)
