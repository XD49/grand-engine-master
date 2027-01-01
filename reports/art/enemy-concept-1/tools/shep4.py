"""SHEPHERD-4: the phone sheets for the CROSS CARRIER, built from the renders of carrier.py (in ../work)
and the two Codex paint-overs (in ../concept). Run: python shep4.py [look|wall|plates|plan|all]"""
import os, sys, json
from PIL import Image, ImageDraw
from sheets import Page, F, W, GREY, RED, HIT, ROOT, WORK, INK
ORANGE, BLUE = (225, 110, 0), (0, 110, 190)
def R_(n): return Image.open(os.path.join(WORK, n + '.png')).convert('RGB')
def fit(im, w): return im.resize((w, int(im.height * w / im.width)), Image.LANCZOS)
def tag(im, t, col=(30, 32, 36), sz=40):
    d = ImageDraw.Draw(im); tw = d.textlength(t, font=F(sz, True)); d.rectangle((0, 0, tw + 40, sz + 24), fill=col); d.text((20, 10), t, font=F(sz, True), fill=(245, 245, 240)); return im
def row(ims, gap=8):
    w = (W - gap * (len(ims) - 1)) // len(ims); ims = [fit(i, w) for i in ims]; h = min(i.height for i in ims)
    out = Image.new('RGB', (W, h), (233, 231, 225))
    for k, i in enumerate(ims): out.paste(i.crop((0, (i.height - h) // 2, w, (i.height - h) // 2 + h)), (k * (w + gap), 0))
    return out
def concept(n):
    p = os.path.join(ROOT, 'concept', n); return Image.open(p).convert('RGB') if os.path.exists(p) else None
HAND = 'MY OWN 3D BLOCK MODEL (no AI)'; CODEX = 'CODEX PAINT-OVER of my own render (AI)'

def look():
    p = Page(30000)
    p.title('SHEPHERD-4: THE CROSS CARRIER, REAL LOOK', 'Dark frosted steel, snow load, chains, rags. The censer is the only warm light. Side, front, three-quarter.')
    p.bar('WEAK POINTS FIRST', RED)
    p.bullets([('From the FRONT it is thin', 'Head on it is a narrow post on a wide trestle with one light. It does not read as a man, but it also loses the cross and the stoop. The dread comes from the side and three-quarter views. See the front pictures below.'),
               ('The block model is rough', 'It is built from boxes and rods to test shape, light and fog. Surfaces are a first pass: no casting seams, no rivets, no real cloth. The paint-overs show the target surface.'),
               ('The paint-overs are AI and drift', 'Codex repainted my render from my own text. It made the man too big (he should reach only to the axle), the plates too tidy and new, and it dropped most rags. The block model is the truth for shape and size; the paint-over is only mood and surface.'),
               ('The painted three-quarter view is more "cool robot" than "dreadful"', 'It reads as a strong walker. The dread needs more age: bent plates, missing plates, heavier snow, longer rags, a slower and lower stoop. Not there yet.'),
               ('At 30 m the snow load and rags are gone', 'Only the stoop, the rail line and the one light survive the fog. That is enough to know it, but the "real look" work only pays inside 15 m.')], sz=38)
    p.bar('THE LOOK: walking, three-quarter, 8 m')
    p.paste(tag(fit(R_('c4_look_walk_tq'), W), HAND))
    for n, t in (('carrier_tq_v01.jpg', 'three-quarter'), ):
        c = concept(n)
        if c: p.bar('TARGET SURFACE: ' + t); p.paste(tag(fit(c, W), CODEX, col=(150, 60, 0)))
    p.bar('A MACHINE, NOT A MAN CARRYING A BEAM: what I changed')
    p.paste(row([tag(R_('c4_ids_walk_side').crop((200, 500, 1400, 1420)), 'SIDE, flat', sz=30), tag(R_('c4_ids_walk_front').crop((200, 500, 1400, 1420)), 'FRONT, flat', sz=30)]))
    p.bullets([('LEGS: a trestle, knees backwards', 'Two thin iron legs on a bare axle 1.6 m wide, far wider than the body. Knees bend backwards with open pistons. Feet are 1 m sled runners. No hips, no thighs, no boots.'),
               ('HOOD: an empty iron cover, no head', 'No neck, no skull, no eyes. One drooping cast wedge, 1.3 m long, like an upside-down plough blade, with a row of dark slots. It hangs and swings a little; it does not look around.'),
               ('NO ARMS, NO HANDS', 'The rail is hinged on its back like a crane boom, on two cheek plates and a pin. A strut pushes it upright. Nothing holds it.'),
               ('PROPORTIONS: long and narrow', 'Body frame 0.66 m wide and 1.7 m long: narrower than a man, and you can see through the ribs. The rail is 5.1 m: three times the body. Top of the machine 4.2 m walking, 5.5 m planted.'),
               ('THE LIGHT IS NOT A FACE', 'The censer hangs from a jib on the rail tip, on two chains, out in front of the hood. The core is a dull glow deep in the frame, not a chest lamp.')], sz=36)
    p.bar('IN OUR FOG, 10 m: side, front, three-quarter (20 rollers)')
    for v, t in (('side', 'SIDE'), ('front', 'FRONT'), ('tq', 'THREE-QUARTER')): p.paste(tag(fit(R_('c4_fog_walk_%s_10' % v).crop((0, 250, 1920, 1250)), W), t + ', 10 m  |  ' + HAND, sz=34))
    c = concept('carrier_front_v01.jpg')
    if c:
        p.bar('TARGET SURFACE: front view'); im = fit(c, 1100); bg = Image.new('RGB', (W, im.height), (233, 231, 225)); bg.paste(im, (0, 0)); p.paste(tag(bg, CODEX, col=(150, 60, 0)))
        p.text('Front view, painted. Judge here whether it still reads as a machine when it walks straight at him.', sz=36)
    p.bar('IN OUR FOG, 30 m: side, front, three-quarter')
    p.paste(row([tag(R_('c4_fog_walk_%s_30' % v).crop((560, 180, 1360, 780)), t, sz=30) for v, t in (('side', 'SIDE'), ('front', 'FRONT'), ('tq', '3/4'))]))
    p.text('At 30 m: the side view keeps the stoop and the long rail line. The front view is one post with one warm point. Rollers are grey lumps; their eyes show only when open.', sz=36)
    p.bar('MY VIEW')
    p.bullets([('Side and three-quarter work', 'Stooped, faceless, dragging, one light. It reads lonely and it reads as a machine.'),
               ('The front needs one more idea', 'Options: (a) splay the two guard plates at the rail top wider, like a yoke, so the top has a shape head on; (b) let the rail lean to one side so the front view is a slanted line, not a post; (c) accept it: he mostly meets it from the side because it walks past, not at him. I would try (a) and (b) in the next pass.')], sz=36)
    p.save('SHEPHERD4_look.jpg')

def wall():
    p = Page(20000)
    p.title('SHEPHERD-4: PLANTED POSE AND THE GUARD WALL', '6 rollers, 3-2-1, on the side the shots come from, eyes turned out. The fire stays above the wall.')
    p.bar('WEAK POINTS FIRST', RED)
    p.bullets([('The wall is 2.6 m high and 3 m wide at the foot', 'Six 0.9 m rollers stacked 3-2-1 give that size. It is a triangle: it covers the body frame and core from straight on, but a shot from 1.5 m to either side passes the top roller.'),
               ('The wall stands 2.3 m from the machine', 'Placed by eye so the legs and sleds are clear. Closer is better cover but rollers would clip the legs.'),
               ('Planted, the rail hides the stoop', 'With the rail upright the machine reads as a post with a bent frame leaning on it. Less "cross carrier", more "gallows". The walking pose carries the look.'),
               ('Stacking is not tested', 'How rollers climb each other (magnets, one at a time) is drawn as a result only.')], sz=38)
    p.bar('PLANTED, no wall: three-quarter and front')
    p.paste(row([tag(R_('c4_look_plant_tq'), HAND, sz=30), tag(R_('c4_look_plant_front').crop((0, 0, 1200, 1275)), 'FRONT', sz=30)]))
    p.text('Rail upright, 5.5 m to the top. Hammer locked high, about to drop. The censer is pulled up short: the fire sits at 4.2 m. The core is at 2.5 m inside the frame.', sz=36)
    p.bar('THE WALL FROM THE SHOOTER, 10 m')
    p.paste(tag(fit(R_('c4_wall_side_10').crop((0, 300, 1920, 1400)), W), 'HE SHOT FROM HERE  |  ' + HAND, sz=34))
    p.text('Six eyes look at him. The frame and core are behind the pile. Above the wall: the hood tip, the hammer, the winch and the fire. The hammer keeps falling.', sz=36)
    p.bar('THE WALL FROM THE FLANK, 10 m')
    p.paste(tag(fit(R_('c4_wall_flank_10').crop((0, 300, 1920, 1400)), W), 'FROM THE FLANK (the machine faces us)  |  ' + HAND, sz=34))
    p.text('The wall is one roller thick. From the flank the whole machine is open. So the answer to the wall is to move, and the 14 other rollers are there to stop him moving.', sz=36)
    p.bar('30 m: from the shooter, from the flank')
    p.paste(row([tag(R_('c4_wall_side_30').crop((480, 200, 1440, 840)), 'SHOOTER SIDE', sz=30), tag(R_('c4_wall_flank_30').crop((480, 200, 1440, 840)), 'FLANK', sz=30)]))
    p.text('At 30 m the wall is a dark heap with points of light and the fire stands clear above it. He can still find the Shepherd by its fire.', sz=36)
    p.save('SHEPHERD4_guard_wall.jpg')

PL = [('1', 'P_hood', 'Hood', 'nothing (empty cover)'), ('2', 'P_back_3', 'Back plate, upper', 'pump'), ('3', 'P_back_2', 'Back plate, middle', 'CORE (from behind)'), ('4', 'P_back_1', 'Back plate, lower', 'coil'),
      ('5', 'P_chest_2', 'Chest plate, upper', 'pump'), ('6', 'P_chest_1', 'Chest plate, lower', 'coil'), ('7', 'P_flank_L', 'Flank plate, left', 'CORE (from the left)'), ('8', 'P_flank_R', 'Flank plate, right', 'CORE (from the right)'),
      ('9', 'P_hip_L', 'Hip plate, left', 'walk drive'), ('10', 'P_hip_R', 'Hip plate, right', 'walk drive'), ('11', 'P_shin_L', 'Shin plate, left', 'leg piston'), ('12', 'P_shin_R', 'Shin plate, right', 'leg piston'),
      ('13', 'P_guard_L', 'Winch guard, left', 'hoist motor, hammer catch'), ('14', 'P_guard_R', 'Winch guard, right', 'hoist motor, hammer catch')]
CO = [('A', 'C_core', 'CORE'), ('B', 'C_coil', 'Coil'), ('C', 'C_pump', 'Pump'), ('D', 'C_walkdrive', 'Walk drive'), ('E', 'C_hoistmotor', 'Hoist motor'), ('F', 'C_catch', 'Hammer catch'), ('G', 'hammer', 'Hammer block'), ('H', 'censerfire', 'Censer fire')]
def boxes(pose): return json.load(open(os.path.join(WORK, 'c4_boxes_%s.json' % pose)))
def overlay(pose, view):
    im = R_('c4_ids_%s_%s' % (pose, view)); d = ImageDraw.Draw(im); b = boxes(pose)
    def rect(k, lab, col, wd):
        v = b[k]; cx = 800 + (v['fwd'] if view == 'side' else v['side']) * 200; hw = (v['d'] if view == 'side' else v['w']) * 100; cy = 800 - (v['cz'] - 2.9) * 200; hh = v['h'] * 100
        d.rectangle((cx - hw, cy - hh, cx + hw, cy + hh), outline=col, width=wd); tw = d.textlength(lab, font=F(30, True))
        d.rectangle((cx - hw, cy - hh - 34, cx - hw + tw + 12, cy - hh), fill=col); d.text((cx - hw + 6, cy - hh - 34), lab, font=F(30, True), fill='white')
    for n, k, nm, u in PL:
        if view == 'side' and k.endswith('_R'): continue
        rect(k, n, BLUE, 4)
    for n, k, nm in CO:
        if view == 'side': rect(k, n, ORANGE, 4)
    y1 = 800 + 2.9 * 200; d.line((0, y1, 1600, y1), fill=INK, width=3)
    if pose == 'walk': return im.crop((250, 520, 1250, 1420)) if view == 'side' else im.crop((300, 520, 1300, 1420))
    return im.crop((400, 240, 1600, 1420)) if view == 'side' else im.crop((200, 240, 1400, 1420))
def md_table(pose):
    b = boxes(pose); out = ['| # | Box | Under it | Centre height | Width | Height | Depth | Front/back | Left/right |', '|---|---|---|---|---|---|---|---|---|']
    for n, k, nm, u in PL: v = b[k]; out.append('| %s | %s | %s | %.2f | %.2f | %.2f | %.2f | %+.2f | %+.2f |' % (n, nm, u, v['cz'], v['w'], v['h'], v['d'], v['fwd'], v['side']))
    for n, k, nm in CO: v = b[k]; out.append('| %s | %s | component | %.2f | %.2f | %.2f | %.2f | %+.2f | %+.2f |' % (n, nm, v['cz'], v['w'], v['h'], v['d'], v['fwd'], v['side']))
    a = b['_all']; out.append('| - | WHOLE MACHINE (rough) | | %.2f | %.2f | %.2f | %.2f | %+.2f | 0 |' % (a['z1'] / 2, a['y1'] - a['y0'], a['z1'], a['x1'] - a['x0'], (a['x0'] + a['x1']) / 2))
    return '\n'.join(out)
def plates():
    p = Page(26000)
    p.title('SHEPHERD-4: 14 PLATES, HIT BOXES, COMPONENTS', 'Blue = plate box (1 to 14). Orange = what is under it (A to H, side view only). Measured from my block model. No AI.')
    p.bar('WEAK POINTS FIRST', RED)
    p.bullets([('Boxes are upright boxes around tilted plates', 'The back and chest plates lie at 42 degrees when walking. An upright box around a tilted plate is bigger than the plate. The Coder may want tilted boxes for those seven.'),
               ('Two sets, because the body moves', 'Walking and planted are different: the frame rises 22 degrees and everything on the rail moves up to 2 m. Boxes that follow the bones would be one set. That is the Coder\'s call.'),
               ('Thin plates, thin boxes', 'Flank, hip, shin and guard plates are 5 cm thick. From straight ahead they are almost impossible to hit. That is honest, but check it is wanted.'),
               ('The hood covers nothing', 'It is the biggest plate and the one he will shoot first. Shooting it off gains nothing. I like that as a trap; it is my proposal, not a decision.'),
               ('Component list is my plan', 'Core, coil, pump, walk drive, hoist motor, hammer catch. What each one does when broken is not decided.')], sz=36)
    for pose, t in (('walk', 'WALKING'), ('plant', 'PLANTED (rail upright, hammer up)')):
        p.bar(t + ': side and front'); p.paste(row([tag(overlay(pose, 'side'), 'SIDE (left plates shown)', sz=30), tag(overlay(pose, 'front'), 'FRONT', sz=30)]))
        b = boxes(pose); rows = [['#', 'Plate', 'Under it', 'Centre h', 'W', 'H', 'D', 'Fwd', 'Side']]
        for n, k, nm, u in PL: v = b[k]; rows.append([n, nm, u, '%.2f' % v['cz'], '%.2f' % v['w'], '%.2f' % v['h'], '%.2f' % v['d'], '%+.2f' % v['fwd'], '%+.2f' % v['side']])
        for n, k, nm in CO: v = b[k]; rows.append([n, nm, '', '%.2f' % v['cz'], '%.2f' % v['w'], '%.2f' % v['h'], '%.2f' % v['d'], '%+.2f' % v['fwd'], '%+.2f' % v['side']])
        p.table(rows, [80, 400, 500, 180, 130, 130, 130, 140, 150], sz=30)
    p.text('Metres. Centre height from the feet; width left-right, height, depth front-back; Fwd = centre in front (+) or behind (-) of the axle; Side = left (+) or right (-).', sz=32, col=GREY)
    p.bar('WHAT SITS UNDER WHAT')
    p.bullets([('CORE (A): 3 plates guard it', 'Back middle (3) and the two flank plates (7, 8). From the front it is open between the chest plates through the ribs, a gap about 10 cm. Core box 0.30 m, at 2.3 m walking and 2.5 m planted.'),
               ('Coil (B) and pump (C)', 'Under the lower and upper plates, back and chest. Two plates each.'),
               ('Walk drive (D)', 'On the axle behind the hip plates (9, 10). Shin plates (11, 12) cover the leg pistons.'),
               ('Hoist motor (E) and hammer catch (F)', 'At the rail top behind the winch guards (13, 14). At 3.6 m walking, 5 m planted: the hardest to reach.'),
               ('Hammer (G) and censer fire (H)', 'No plates. Always open. Whether shooting them does anything is not decided.')], sz=36)
    p.save('SHEPHERD4_plates_boxes.jpg')
    open(os.path.join(WORK, 'c4_hit_tables.md'), 'w').write('### Walking\n\n' + md_table('walk') + '\n\n### Planted\n\n' + md_table('plant') + '\n')

BONES = [('root', 0.0, 0.05), ('axle', 0.0, 1.75), ('thigh', -0.2, 1.4), ('shin', -0.1, 0.75), ('cannon', 0.6, 0.3), ('sled', 0.65, 0.03), ('spine', 0.6, 2.3), ('hood', 1.35, 2.9), ('rail', -0.4, 2.1), ('hammer', 0.33, 2.86), ('drum', 1.22, 3.85), ('censer chain', 1.84, 3.2), ('censer', 1.84, 2.12), ('chains x4', -1.3, 0.8), ('rags x2', 0.55, 1.35)]
def plan():
    p = Page(20000)
    p.title('SHEPHERD-4: LOW-POLY PLAN', 'Triangle budget, which parts move, bones. A plan on paper: numbers are my estimates, not measured in Unity.')
    p.bar('WEAK POINTS FIRST', RED)
    p.bullets([('All numbers are estimates', 'The block model has 1,430 triangles and no bevels. The budgets below are what I expect the real mesh to need. Nothing was tested in the engine.'),
               ('The lattice rail is the cost risk', 'Real zigzag rungs are many thin parts. Plan: model the two rails, put the rungs on flat cards with a cut-out texture at distance. Cut-out cards in fog can shimmer; needs a test.'),
               ('Chains and rags need a cheap sway', 'Real cloth or chain physics on one enemy is affordable, but I plan one or two bones each with a delayed sway. It will look stiffer than the paint-over.'),
               ('The walk is not proven', 'Backward knees on sled feet with a dragged rail: the gait exists only as two key poses. It needs an animation blockout before the mesh is built.')], sz=38)
    p.bar('WHICH PARTS MOVE: the bones')
    im = R_('c4_ids_walk_side'); d = ImageDraw.Draw(im)
    for i, (nm, x, z) in enumerate(BONES):
        cx, cy = 800 + x * 200, 800 - (z - 2.9) * 200; d.ellipse((cx - 13, cy - 13, cx + 13, cy + 13), fill=RED, outline='white', width=3)
        lab = '%d %s' % (i + 1, nm); tw = d.textlength(lab, font=F(28, True)); lx = cx + 20 if cx + 30 + tw < 1590 else cx - 26 - tw
        d.rectangle((lx - 4, cy - 18, lx + tw + 6, cy + 16), fill=(255, 255, 255)); d.text((lx, cy - 18), lab, font=F(28, True), fill=RED)
    p.paste(fit(im.crop((150, 560, 1600, 1500)), W))
    p.table([['Bone', 'Count', 'What it does'],
             ['root, axle', '2', 'Place and body height; the axle rocks a little with each step.'],
             ['thigh, shin, cannon, sled', '8', 'Four per leg, both legs. Backward knee. The sled stays flat on the snow.'],
             ['spine', '1', 'The whole frame is one rigid piece. It tips from 42 to 64 degrees when it plants. All body plates ride on it.'],
             ['hood', '1', 'Hangs on a hinge, swings a beat late. Jolts at each hammer blow.'],
             ['rail', '1', 'Swings on the back pin from 48 degrees (dragging) to upright (striking). Strut follows by aim.'],
             ['hammer, drum', '2', 'Hammer slides on the rail: up slow in 1.6 s, down in 0.4 s. Drum spins with it.'],
             ['censer chain, censer', '2', 'Pendulum. Chain gets short when planted.'],
             ['chains, rags', '6', 'One bone each: four rail chains, two rag bunches. Delayed sway, not physics.'],
             ['TOTAL', '22', 'No skin blending needed: every part is rigid on one bone. Cheap.']], [480, 160, 1200], sz=32)
    p.bar('TRIANGLE BUDGET (estimate)')
    p.table([['Part', 'Near (under 15 m)', 'Note'],
             ['Legs, axle, sleds, pistons', '1,300', 'Six-sided tubes, real knee pins.'],
             ['Spine frame and ribs', '900', 'Open girders; the see-through look matters.'],
             ['14 plates', '900', 'About 60 each, thick edge, chipped corners. Each one is its own piece so it can be shot off.'],
             ['Hood', '250', 'The one part with a careful outline.'],
             ['Rail: 2 beams, shoe, rungs', '900', 'Rungs real near; cards far.'],
             ['Hammer, drum, motor, jib', '550', ''],
             ['Censer and chains', '400', 'Cage bars real; fire is one glowing card plus a light.'],
             ['Chains and rags', '300', 'Flat cards with cut-out texture.'],
             ['6 components under plates', '450', 'Seen only after a plate is gone.'],
             ['TOTAL near', '5,950', 'One Shepherd per flock, so this is affordable.'],
             ['Middle (15 to 30 m)', '2,200', 'Rungs, ribs and chains to cards; plates merged with the frame until hit.'],
             ['Far (30 m and more, in fog)', '600', 'Silhouette only: frame, rail, legs, hood, fire.']], [620, 380, 840], sz=32)
    p.bullets([('Textures', 'One 1024 sheet for the machine at about 128 px per metre on plates and hood, less on the rail; one small cut-out sheet for chains, rags and rungs. Frost and snow load by a shader on upward faces, as in my render, so it is not painted in.'),
               ('Plates that come off', 'A plate is its own mesh piece on the spine or leg bone. When shot off, it is swapped for a falling piece. No extra bones.'),
               ('Lights', 'One real light: the censer. The core is a glow without a light. At far range the censer is a glowing card only.'),
               ('Order of work I suggest', '1 animation blockout with this block model (walk, plant, blow). 2 fix the front view. 3 build the near mesh. 4 cut the middle and far versions.')], sz=36)
    p.save('SHEPHERD4_lowpoly_plan.jpg')

if __name__ == '__main__':
    a = sys.argv[1] if len(sys.argv) > 1 else 'all'
    for n, fn in (('look', look), ('wall', wall), ('plates', plates), ('plan', plan)):
        if a in (n, 'all'): fn()
