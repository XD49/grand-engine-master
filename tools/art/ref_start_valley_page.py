# REF-2: builds ArtSource/Board/Reference/start_valley_v01.html from picked Wikimedia Commons photos (hotlinked thumbnails, credited).
# Usage (from the repo root): python -I tools/art/ref_start_valley_page.py
# Sources: ArtSource/Board/Reference/_src/start_valley/ (pool1-4.json = Commons search results, picks.json = chosen ids "pN.section.index")
import json, html
SRC = "ArtSource/Board/Reference/_src/start_valley/"
P = {f"p{i}": json.load(open(SRC + (f"pool{i}.json"), encoding="utf-8")) for i in (1, 2, 3, 4)}
picks = json.load(open(SRC + "picks.json", encoding="utf-8"))
E = html.escape
S = [
 ("s1", "The whole valley", "A wide flat floor of snow and thin spruce, then walls that rise steeply and suddenly. From the floor the mountains fill the sky on every side.",
  ["Junjik River valley, Brooks Range, Alaska: flat white floor, steep walls, dark spruce only along the bottom.",
   "Verkhoyansk Range, Yakutia, from the air: a frozen river winding across a wide valley floor between ridges.",
   "Sukakpak Mountain, Alaska: from the floor, a flat spruce plain and a wall that goes straight up.",
   "Same place, black spruce: how thin and far apart the trees stand on the cold valley floor.",
   "Høyanger, Norway, from above: the valley floor is a narrow white strip, the walls are most of the view.",
   "Saana fell, Kilpisjärvi, Finland: flat ground with low birch, then one big hill rising over it."]),
 ("s2", "Burned forest in snow", "After a fire the trunks stay standing for years: black or silver-grey poles with no branches, fallen logs crossing underneath, snow white between them.",
  ["Lassen, California, first snow on a burn: black standing trunks on a white slope, a few fallen ones across.",
   "Swan Lake Fire burn, Alaska (2019), under snow: thin dead black spruce leaning every way, fog behind.",
   "Mount Lemmon after the Aspen Fire: burned pines and light snow around a cabin; how far apart the dead trunks stand.",
   "Portage, Alaska: a 'ghost forest' of dead grey spruce killed by flooding, not fire, but the same look in winter.",
   "Beetle-killed forest (no snow): how many trunks fall and cross each other once the trees die.",
   "Burned conifers, Oregon (no snow): density of black trunks on a slope, a few green trees left."]),
 ("s3", "Frozen river, ponds, gravel bars, log jams", "Rivers freeze from the edges in; fast water stays open and dark. Gravel bars and piled driftwood stick up through the snow.",
  ["Wenatchee River, half frozen: ice shelves at the banks, open dark water in the fast middle.",
   "Frozen creek, Czech Republic: snow-covered ice with dark open patches where the water still runs.",
   "Frozen pond: flat grey ice, grass tufts frozen in, snow at the edges.",
   "Shōgawa River, Japan: wide grey gravel bars with snow on them, the channel narrow between them.",
   "Log jam, Nooksack River (no snow): whole trunks with root balls piled across a channel.",
   "Kamloops Lake shore: driftwood frozen into the edge ice, ice built up on the sticks."]),
 ("s4", "Frozen bog and lone boulders", "A bog freezes into a flat open white plain with small thin trees leaning every way. Big lone boulders left by the ice sit on the ground with nothing else around them.",
  ["Kuresoo bog, Estonia, in winter: flat white plain, small thin pines spread out.",
   "Marimetsa bog, Estonia: low crooked pines and open snow; easy to see far.",
   "Viru bog, Estonia, in winter: frozen pools and stunted pines.",
   "Pilpasuo bog, Finland: thin dead trees standing in the open snow at dusk.",
   "Erratic boulder, Sweden (no snow): one huge rock resting on small stones in a forest.",
   "Glacial erratic, Wales (no snow): a lone boulder on bare rock, the ice left it there."]),
 ("s5", "Ice fog and valley fog", "In deep cold (below about -35 °C) the moisture from rivers, smoke and breath freezes in the air and fills the valley bottom. Above it the sky is clear.",
  ["Fairbanks, Alaska: ice fog fills the valley floor, mountains clear above it.",
   "Fairbanks at about -34 °C: a flat layer of ice fog lying over the town.",
   "The sun as a weak disc through ice fog, Fairbanks: no shadows, everything grey-white.",
   "Yukon River: sun dogs (bright spots beside the sun) and ice fog over open water.",
   "Above the fog, Tanana River: a sea of fog filling the valley at dusk, pink sky.",
   "Mackenzie River: ice fog lying low over the frozen river at sunrise."]),
 ("s6", "Useful things up close", "What a survivor really uses: birch bark lights when wet, pine resin burns hot, tinder fungus holds an ember, berries stay on the plant under the snow.",
  ["Birch bark: white papery layers that peel off in strips (real fire starter, burns even damp).",
   "Tinder fungus on a birch: hoof-shaped, grey; the inside holds an ember for hours.",
   "Pine trunk cut for resin (no snow): the sticky amber resin running from the wound.",
   "Lingonberries: small red berries on low evergreen plants.",
   "Lingonberry plants in the snow, northern Siberia: the leaves stay green all winter.",
   "Rowan berries frozen in ice: red clusters stay on the tree all winter."]),
 ("s7", "Going up: tree line to ice", "Climbing out of the valley the trees get smaller and further apart, then only twisted bushes, then open snow, rock and finally ice that never melts.",
  ["Dalton Highway, Alaska: spruce near the tree line plastered with rime and snow into white figures.",
   "Krummholz ('crooked wood') on Mount Mansfield (no snow): trees bent flat by wind at the tree line.",
   "Kovddoskaisi, Finland, in winter: last birch scrub below, bare white fell above.",
   "Jorba Čierti, Finland: open tundra hilltop, no trees, snow with rocks showing through.",
   "Nunavut fjord: scree slopes and cliffs with patches of old snow.",
   "Bondhusbreen, Norway: a glacier tongue (permanent ice) coming down between cliffs."]),
 ("s8", "Hanging valleys, cirques, frozen waterfalls", "Side valleys end high up in the wall, so their streams fall down as waterfalls that freeze into ice columns in winter. Bowls (cirques) at the top hold small lakes.",
  ["Hanging valley, French Alps (summer): a side valley ending high in the wall, its stream falling down.",
   "Alpe di Lago, Switzerland: a small lake in a rock bowl (cirque) high above the valley.",
   "Alam Kuh, Iran: a glacial lake under a cliff wall, snow down to the water.",
   "Piz Lagrev, Switzerland: rock bowls and snowfields above the valley.",
   "Khur waterfall, Iran: a waterfall frozen into blue ice columns.",
   "Cascade de la Ribeyrette, France: icicles hanging from a rock lip, water still running behind."]),
 ("s9", "Signs of animals", "Beavers dam streams into ponds, build a mound lodge and cut trees to pointed stumps. Animals leave tracks in snow that show where they go.",
  ["Beaver dam in winter: a dam of sticks holding back a pond, dead trees standing in the water.",
   "Beaver lodge (no snow): a dome of sticks and mud in the pond, the beavers live inside.",
   "Beaver work in winter: trunks chewed to an hourglass, chips on the snow.",
   "Wolf track in snow with a hand for scale: bigger than a large dog's.",
   "Wolf trail in snow: five wolves walked in one line, so it looks like one animal.",
   "Fox tracks in snow: a single neat line of prints across a meadow."]),
]
out = ["""<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"><title>The start valley - REF-2 v01</title>
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>body{margin:0;background:#1d1f22;color:#d9dce0;font:15px/1.45 system-ui,Segoe UI,sans-serif}main{max-width:1400px;margin:auto;padding:24px}
h1{font-size:26px;margin:0 0 6px}h2{font-size:20px;margin:34px 0 4px;border-top:1px solid #3a3d42;padding-top:18px}.lead{color:#aab0b8;max-width:900px}
.say{max-width:1000px;margin:6px 0 12px}.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(300px,1fr));gap:12px}
figure{margin:0;background:#26292d;border-radius:4px;overflow:hidden}figure img{display:block;width:100%;height:220px;object-fit:cover}
figcaption{font-size:12px;color:#9aa1a9;padding:6px 8px}figcaption .n{color:#e3e6ea;font-size:13px}a{color:#9cc3ea}.note{font-size:13px;color:#8d939a}</style></head><body><main>
<h1>The start valley: a burned northern river valley</h1><p class="lead">REF-2 v01, Mon 14 Dec 2026. Real photographs only, from Wikimedia Commons (free licences, credited under each picture; click a picture for the source page). Taiga valley floor in winter, a frozen river and ponds, a burned forest of standing dead trunks, ice fog, mountains rising all around. One line under each photo says what to look at.</p>
<p class="note">Pictures load from Wikimedia's servers (an internet connection is needed). A few photos are not in winter; their line says so.</p>"""]
for i, (k, title, say, caps) in enumerate(S, 1):
    out.append(f"<section id='{k}'><h2>{i}. {E(title)}</h2><p class='say'>{E(say)}</p><div class='grid'>")
    for ref, cap in zip(picks[k], caps):
        p, sec, j = ref.split("."); c = P[p][sec][int(j)]
        name = c["title"][5:].rsplit(".", 1)[0]; who = c["artist"] or "unknown"
        out.append(f"<figure><a href='{E(c['page'])}' target='_blank' rel='noopener'><img loading='lazy' src='{E(c['thumb'])}' alt='{E(name)}'></a>"
                   f"<figcaption><span class='n'>{E(cap)}</span><br>Photo: {E(who[:60])}, {E(c['lic'])}, via <a href='{E(c['page'])}' target='_blank' rel='noopener'>Wikimedia Commons</a></figcaption></figure>")
    out.append("</div></section>")
out.append("</main></body></html>")
open("ArtSource/Board/Reference/start_valley_v01.html", "w", encoding="utf-8", newline="\n").write("\n".join(out)); print("written")
