# REF-1: builds ArtSource/Board/Reference/cold_v01.html from picked Wikimedia Commons photos (hotlinked thumbnails, credited)
# + links to real videos. Usage: python -I tools/art/ref_cold_page.py ArtSource/Board/Reference/_src/pool.json ArtSource/Board/Reference/_src/picks.json ArtSource/Board/Reference/_src/vids.json
import json, sys, html
pool = json.load(open(sys.argv[1], encoding="utf-8")); picks = json.load(open(sys.argv[2], encoding="utf-8")); vids = json.load(open(sys.argv[3], encoding="utf-8"))["v"]
E = html.escape
S = [
 ("s1", "Silence and fresh snow", "True: fresh powder soaks up sound, so a snowy forest is very quiet and you hear your own breath and steps. Game: after a snowfall drop the ambient bed almost to nothing, so the player's own sounds and any far noise stand out.",
  [("Commons: one minute of snowfall (video)", "v:0"), ("Commons: 10 minutes of light snow (video)", "v:10")]),
 ("s2", "Deep cold: squeaking snow, breath, frost", "True: below about -10 °C snow stops melting under a boot and squeaks; breath turns to a cloud and freezes onto eyelashes, scarves and beards. Game: the step sound and visible breath are the cheapest honest thermometers we have; frost on the hood and mask can show the player's cold level with no HUD.",
  [("Montana State Acoustic Atlas: squeaky snow (recording + why)", "https://www.lib.montana.edu/acoustic-atlas/acoustic-atlas-blog/posts/squeaky-snow.html"),
   ("Scientific American: why snow squeaks", "https://www.scientificamerican.com/article/why-does-snow-squeak-when-stepped-on/")]),
 ("s3", "Wind: spindrift and blowing snow", "True: wind moves old snow along the ground in a knee-high river and off ridges as plumes, even under a clear sky (a 'ground blizzard'). Game: wind can blind the ground while the sky stays blue; the snow plume, smoke and flags tell the player which way the wind is going.",
  [("Commons: 10 minutes of near-blizzard before dawn (video)", "v:11"), ("AOL / The Weather Channel: what a ground blizzard is", "https://www.aol.com/news/ground-blizzard-think-nature-snow-184340424.html"),
   ("Wyoming road drifting video (news)", "https://kisscasper.com/video-shows-why-drifting-snow-causes-major-road-issues-in-wyoming/")]),
 ("s4", "Drifts and buried things", "True: snow piles up on the sheltered (lee) side of walls, fences, trees and vehicles, and long fences are built on purpose to make drifts land there. Game: every wall we place should grow a drift on its downwind side; old wrecks and cabins sit half-buried, which also hides loot.",
  [("Wikipedia: snow fence (wind drops its snow on the lee side)", "https://en.wikipedia.org/wiki/Snow_fence"), ("SHRP snow fence guide (drift shapes, PDF)", "https://www.maine.gov/mdot/mlrc/docs/technical/SnowFenceGuideSHRP-H-320.pdf")]),
 ("s5", "Whiteout and blizzard", "True: in a whiteout ground and sky are the same white, there are no shadows and no horizon, and people lose the road a few metres from it; roads are marked with tall poles and camps use ropes between huts. Game: whiteout should remove the horizon and the shadows, not just add particles; poles and ropes are real tools the player can build.",
  [("Domingo: whiteout while driving in Hokkaido (real footage)", "https://domingo.ne.jp/en/article/44478"), ("AccuWeather: a snow squall reaches zero visibility in 15 s (dashcam)", "https://www.accuweather.com/en/winter-weather/what-is-a-snow-squall/1146753")]),
 ("s6", "Winter forests", "True: snow-loaded spruce is very dark against white, dead standing trunks stay grey and bare, and bogs freeze into open white flats with stunted trees. Game: the forest is the dark band in a white world, which gives the eye shapes to read in fog; open bog = easy walking but no shelter.",
  []),
 ("s7", "Frozen lakes and rivers", "True: new clear ice looks black, it cracks and 'sings' with booming and pinging sounds, wind and current push it into pressure ridges, fast water stays open and steams in deep cold, and holes freeze over again within hours. Game: black ice = new and thin, white ice = old and thick; open water steaming is a danger sign you can see from far.",
  [("NPS Yellowstone: audio postcard of a singing lake", "https://home.nps.gov/yell/learn/photosmultimedia/audiopostcard-singinglake.htm"),
   ("PBS NewsHour: a skater makes thin ice sing (video)", "https://www.pbs.org/newshour/show/when-an-adventurous-skater-bends-thin-ice-this-frozen-lake-sings"),
   ("Commons: ice groaning in the morning on a lake (video)", "v:20"), ("Commons: air bubbles moving under thin ice (video)", "v:14")]),
 ("s8", "Tracks in snow", "True: fresh tracks are sharp-edged, old tracks are softened, filled and sometimes stand up as raised prints after the wind strips the snow around them. Game: tracks tell the player how long ago something passed; wind and new snow wipe them, so they are a timer.",
  []),
 ("s9", "Fire in snow", "True: a fire melts a ring down to the ground around it and sinks into the snow unless it sits on a base of logs; at night falling snow shows a small lit sphere around the flames and darkness right after. Game: a small light radius with snowflakes lit inside it is the whole mood; fires need a base or they drown themselves.",
  [("Beyond Clothing: building a platform fire in the snow", "https://beyondclothing.com/blogs/news/winter-fire-skills-part-2-building-a-platform-fire-in-the-snow"), ("Cottage Life: how to build a winter campfire", "https://cottagelife.com/design-diy/how-to-build-a-winter-campfire/")]),
 ("s10", "Valleys and terrain", "True: valleys carved by ice have one steep rocky side and one gentler side, gullies collect snow, and wind builds cornices (overhangs) on ridge tops that break off. Game: the steep side gives rock and danger (scree, cornice falls), the gentle side gives the walk; gullies are where snow is deepest.",
  [("Sierra Avalanche Center: observer video of a cornice breaking", "https://www.sierraavalanchecenter.org/node/7488"), ("Colorado Avalanche Information Center: cornice fall", "https://avalanche.state.co.us/cornice-fall")]),
 ("s11", "Light", "True: overcast snow light is flat and shadowless, dusk goes blue for a long time, in polar night the sun never rises and moonlit snow is bright enough to walk by. Game: we can make night very long and still playable if the moon lights the snow; the blue hour is our mood colour, warm light only from fire.",
  [("Vimeo: The Polar Night, time-lapse in Finnmark lit by snow (video)", "https://vimeo.com/95142152"), ("Visit Svalbard: the polar night (full moon = the polar night sun)", "https://en.visitsvalbard.com/inspiration/various/the-polar-night-in-svalbard")]),
 ("s12", "Winter survival shelters", "True: snow is mostly trapped air, so a shelter of snow walls holds body heat: people report about 0 °C (just below freezing) inside a snow cave or quinzhee while it is -30 to -40 °C outside, a difference of about 30-40 °C, with body heat and a candle only. Game: the first shelter can be made of snow; inside it should be near zero, so it is survival, not comfort.",
  [("Wikipedia: snow cave (0 °C inside at -40 °C outside)", "https://en.wikipedia.org/wiki/Snow_cave"), ("Backpacker: quinzhee tested, 32 °F inside at 9 °F outside", "https://www.backpacker.com/skills/beginner-skills/winter-camping/tested-the-best-shelters-for-winter-camping/"),
   ("YouTube: how to build a quinzhee (Instructables author)", "https://www.youtube.com/watch?v=dv5mw9pIcx8"), ("CBC: how to build a snow trench shelter (video)", "https://www.cbc.ca/life/video/surviving-in-the-wild-how-to-build-a-snow-trench-shelter-or-just-a-really-cool-snow-fort-1.5037975"),
   ("Wikipedia: igloo (-7 to 16 °C inside by body heat at -45 °C outside)", "https://en.wikipedia.org/wiki/Igloo")]),
]
HOW = {"s12": [
 ("Windbreak and lean-to with a long fire", "a sloped roof of poles and spruce boughs open toward a fire as long as the shelter; the fire's heat bounces off a back wall of logs onto the sleeper. Works because radiant heat reaches you even in moving air, and the roof keeps snow off."),
 ("Snow trench with a branch roof", "dig a body-length trench to the ground, roof it with branches or skis and snow blocks. Fast (under an hour) and out of the wind; cold air sinks out of the sleeping shelf if the floor steps down at the entrance."),
 ("Quinzhee", "pile mixed snow about 2 m high, let it settle 1-3 hours (it sinters hard), then hollow it out to walls about 30 cm thick (poke 30 cm sticks in as depth guides) and add an air hole."),
 ("Snow cave", "dug sideways into a deep drift, entrance lower than the sleeping bench so warm air stays in. Same insulation as a quinzhee with no piling."),
 ("Igloo", "cut blocks of wind-packed snow laid in a rising spiral that leans inward until it closes; needs hard, wind-packed snow and practice."),
 ("Tree-well shelter", "under a big spruce the snow is shallow around the trunk; dig down into that hollow and roof it with boughs. A real danger too: skiers fall into deep tree wells and suffocate."),
 ("Dugout / earth-sheltered hut", "half dug into a slope, roofed with logs and sod; the ground stays far warmer than the winter air and the slope blocks the wind."),
 ("Log cabin banked with snow", "settlers shovelled snow up against the walls as extra insulation and to stop wind through the gaps."),
]}
def link(t, u):
    if u.startswith("v:"):
        c = vids[int(u[2:])]; u = c["page"]; t += f" ({E(c['lic'])})"
    return f"<li><a href='{E(u)}' target='_blank' rel='noopener'>{E(t)}</a></li>"
out = ["""<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"><title>What real cold is like - REF-1 v01</title>
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>body{margin:0;background:#1d1f22;color:#d9dce0;font:15px/1.45 system-ui,Segoe UI,sans-serif}main{max-width:1400px;margin:auto;padding:24px}
h1{font-size:26px;margin:0 0 6px}h2{font-size:20px;margin:34px 0 4px;border-top:1px solid #3a3d42;padding-top:18px}.lead{color:#aab0b8;max-width:900px}
.say{max-width:1000px;margin:6px 0 12px}.say b{color:#f0c98a}.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(300px,1fr));gap:12px}
figure{margin:0;background:#26292d;border-radius:4px;overflow:hidden}figure img{display:block;width:100%;height:220px;object-fit:cover}
figcaption{font-size:12px;color:#9aa1a9;padding:6px 8px}figcaption .n{color:#e3e6ea}a{color:#9cc3ea}ul{margin:8px 0 0;padding-left:20px}.note{font-size:13px;color:#8d939a}</style></head><body><main>
<h1>What real cold is like</h1><p class="lead">REF-1 v01, Thu 10 Dec 2026. Real photographs from Wikimedia Commons (free licences, credited under each picture; click a picture for the source page) and links to real videos and recordings. One plain sentence per section: what is true, and what it means for the game.</p>
<p class="note">Pictures load from Wikimedia's servers (an internet connection is needed); no copies are stored beside the page yet.</p>"""]
for i, (k, title, say, links) in enumerate(S, 1):
    t, g = say.split(" Game: ")
    out.append(f"<section id='{k}'><h2>{i}. {E(title)}</h2><p class='say'><b>True:</b> {E(t[6:])}<br><b>For the game:</b> {E(g)}</p><div class='grid'>")
    for idx in picks.get(k, []):
        sec, j = (idx.split(".") if isinstance(idx, str) else (k, idx)); c = pool[sec][int(j)]
        name = c["title"][5:].rsplit(".", 1)[0]; who = c["artist"] or "unknown"
        out.append(f"<figure><a href='{E(c['page'])}' target='_blank' rel='noopener'><img loading='lazy' src='{E(c['thumb'])}' alt='{E(name)}'></a>"
                   f"<figcaption><span class='n'>{E(c['desc'][:110] or name)}</span><br>Photo: {E(who[:60])}, {E(c['lic'])}, via <a href='{E(c['page'])}' target='_blank' rel='noopener'>Wikimedia Commons</a></figcaption></figure>")
    out.append("</div>")
    if k in HOW: out.append("<ul>" + "".join(f"<li><b>{E(a)}:</b> {E(b)}</li>" for a, b in HOW[k]) + "</ul><p class='note'>No free-licence photo found for the lean-to and the tree-well shelter in this pass.</p>")
    if links: out.append("<ul>" + "".join(link(t_, u) for t_, u in links) + "</ul>")
    out.append("</section>")
out.append("</main></body></html>")
open("ArtSource/Board/Reference/cold_v01.html", "w", encoding="utf-8").write("\n".join(out)); print("written")
