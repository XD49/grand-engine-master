"""SHEPHERD-6: the CROSS CARRIER on 8 large plates, 1 core, 2 kinetic modules (director's decision, Systems page
cross-carrier-req-1). Built from the renders of carrier_anim.py (sets ids_plates, plates_look, plates_fog). Run: python shep6.py"""
import os, json
from PIL import Image, ImageDraw
from sheets import Page, F, W, GREY, RED, ROOT, WORK, INK
from shep4 import R_, fit, tag, row
HAND = 'MY OWN 3D BLOCK MODEL (no AI)'
PLATES = [('P_hood', '1', 'Hood', 'nothing (false face)', 60, 'Systems'), ('P_chest_up', '2', 'Chest, upper', 'the core, from the front', 60, 'Systems'),
          ('P_chest_lo', '3', 'Chest, lower', 'the core, from the front', 60, 'Systems'), ('P_back_up', '4', 'Back, upper', 'the core, from behind', 30, 'Systems'),
          ('P_back_lo', '5', 'Back, lower', 'the core, from behind', 30, 'Systems'), ('P_hoist', '6', 'Hoist guard', 'the hoist motor (module 1)', 100, 'Systems'),
          ('P_hip_L', '7', 'Hip guard, left', 'the walk drive (module 2), left flywheel', 40, 'Systems'), ('P_hip_R', '8', 'Hip guard, right', 'the walk drive (module 2), right flywheel', 40, 'Systems')]
PCOL, MCOL, CCOL = (0, 110, 190), (0, 150, 130), (215, 40, 30)
PPM = 1500 / 8.5
def overlay(pose, view):
    im = R_('c6_flat_%s_%s' % (pose, view)); d = ImageDraw.Draw(im); bx = json.load(open(os.path.join(WORK, 'c6_boxes_%s.json' % pose))); X = json.load(open(os.path.join(WORK, 'c6_info_%s.json' % pose)))['X']
    def px(h, z): return 750 + h * PPM, 750 - (z - 3.45) * PPM
    items = [(k, n, PCOL) for k, n, *_ in PLATES] + [('M_hoist', 'M1', MCOL), ('M_walk', 'M2', MCOL), ('core', 'C', CCOL)]
    for k, n, col in items:
        b = bx[k]
        if view == 'side': h0, h1 = b[0] - X - 0.2, b[3] - X - 0.2
        elif view == 'front': h0, h1 = b[1], b[4]
        else: h0, h1 = -b[4], -b[1]
        if view != 'side':
            if k in ('P_back_up', 'P_back_lo') and view == 'front': continue
            if k in ('P_chest_up', 'P_chest_lo', 'P_hood') and view == 'back': continue
        x0, y0 = px(h0, b[5]); x1, y1 = px(h1, b[2]); d.rectangle((x0, y0, x1, y1), outline=col, width=5)
        if view == 'side' and k == 'P_hip_L': continue
        if view == 'side' and k == 'P_hip_R': n = '7+8'
        tw = d.textlength(n, font=F(34, True)); lx = x1 + 6 if col == PCOL else x0 - tw - 18
        if view != 'side' and k == 'P_hip_R': lx = x0 - tw - 18
        d.rectangle((lx, y0, lx + tw + 12, y0 + 42), fill=col); d.text((lx + 6, y0 + 2), n, font=F(34, True), fill=(255, 255, 255))
    return im
def boxes_table(pose):
    bx = json.load(open(os.path.join(WORK, 'c6_boxes_%s.json' % pose))); X = json.load(open(os.path.join(WORK, 'c6_info_%s.json' % pose)))['X']
    rows = [['Kind', 'Name', 'Centre height', 'Width', 'Height', 'Depth', 'Front + / back -', 'Side']]
    for k, n, name, kind in [(k, n, nm, 'Plate ' + n) for k, n, nm, *_ in PLATES] + [('M_hoist', '', 'Hoist motor', 'Module 1'), ('M_walk', '', 'Walk drive', 'Module 2'), ('core', '', 'Core', 'Core')]:
        b = bx[k]; f = lambda v: '%.2f' % v
        rows.append([kind, name, f((b[2] + b[5]) / 2), f(b[4] - b[1]), f(b[5] - b[2]), f(b[3] - b[0]), '%+.2f' % ((b[0] + b[3]) / 2 - X), '%+.2f' % ((b[1] + b[4]) / 2)])
    return rows
def sq(im, box): return im.crop(box)
p = Page(40000)
p.title('SHEPHERD-6: CROSS CARRIER, 8 PLATES, 1 CORE, 2 KINETIC MODULES', 'The counts are the director\'s. Which plate covers what is from the Systems page. Shapes, sizes and places are my proposal.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('At 30 m in our fog he cannot count eight plates', 'He sees the stoop, the rail, the big block at the top, the two round hip guards and two lights. The chest, back and hood merge into one dark body. Eight plates read inside about 15 m. See the fog pictures.'),
           ('The two chest plates and the two back plates do not read as two each', 'They lie in one line along the body, so each pair looks like one long plate. A clear gap or a step between them is needed in the real model.'),
           ('The hood and the chest hide each other', 'From the front the hood hangs over the upper chest plate. He may shoot the hood, which covers nothing, and think he is opening the chest.'),
           ('I changed the walk drive: ONE module, but a flywheel on EACH side', 'The Systems page has it "between the legs". There it was buried and could not be recognised. I put one flywheel under each hip guard on one shaft. Still one module, one hit shape. MY PROPOSAL, marked.'),
           ('The hoist height differs from the Systems page', 'Systems: 3.2 m walking, 4.8 m planted. My model: 4.6 m walking, 6.0 m planted, because the rail had to grow to 6.4 m for the raise to work. One of us must move.'),
           ('The core is higher than on the Systems page', 'Systems: about 2 m planted. Model: 2.2 m, walking and planted. It glows through the ribs from both sides and from behind only once a back plate is off; the ribs in the block model are thin bars.'),
           ('"Taken out" is only the part missing', 'An empty cradle is all the block model shows. The real model needs cut pipes and a dark hole.'),
           ('Block model', 'Boxes and rods. The plates are flat slabs with no thickness detail, cracks or bolts. The cracked state at half health is not drawn.')], sz=38)
p.bar('THE 8 PLATES, walking, side view (blue = plate, green = module, red = core)')
p.paste(tag(sq(overlay('walk', 'side'), (150, 330, 1500, 1420)).resize((W, int(1090 * W / 1350))), HAND))
p.bar('Front and back, walking')
p.paste(row([sq(overlay('walk', 'front'), (330, 330, 1170, 1420)), sq(overlay('walk', 'back'), (330, 330, 1170, 1420))]))
p.table([['No', 'Plate', 'Covers', 'Health', 'Whose'], *[[n, nm, cov, str(hp), who] for _, n, nm, cov, hp, who in PLATES]], [110, 380, 860, 200, 270], sz=36)
p.text('Each plate is one cast slab that falls off whole. Open body (not plate): the flanks between chest and back, and the belly. Solid iron (rounds do nothing): legs, sleds, rail, hammer.', sz=36)
p.bar('PLATES ON, walking: three-quarter front and back, 9.5 m')
p.paste(tag(row([R_('c6_walk_on_front34'), R_('c6_walk_on_back34')]), HAND))
p.bar('ALL PLATES OFF: the two machines under them')
p.paste(tag(row([R_('c6_walk_off_front34'), R_('c6_walk_off_back34')]), HAND))
p.text('Top of the rail: the winch drum and its finned motor. At the hip: a flywheel on each side on one shaft. Mid-body: the core fire between the ribs.', sz=36)
p.bar('PLANTED: plates on (front) and plates off (back)')
p.paste(tag(row([R_('c6_plant_on_front34'), R_('c6_plant_off_back34')]), HAND))
p.paste(sq(overlay('plant', 'side'), (330, 60, 1400, 1480)).resize((W // 2, int(1420 * (W // 2) / 1070))), x=W // 4)
p.bar('MODULE 1: THE HOIST MOTOR (kinetic). Working, burnt, taken out')
p.paste(tag(row([R_('c6_mod_hoist_ok'), R_('c6_mod_hoist_burnt'), R_('c6_mod_hoist_out')]), HAND))
p.bullets([('Working', 'The drum turns and the chain runs each time the hammer goes up. The three bolts on the flange show the turn.'), ('Burnt', 'Black, still on the rail. The hammer hangs.'), ('Taken out', 'Two empty brackets at the rail top.')], sz=36)
p.bar('MODULE 2: THE WALK DRIVE (kinetic). Working, burnt, taken out')
p.paste(tag(row([R_('c6_mod_walk_ok'), R_('c6_mod_walk_burnt'), R_('c6_mod_walk_out')]), HAND))
p.bullets([('Working', 'Both flywheels turn as it walks. Four bolts on each face show the turn. They stand still when it is planted.'), ('Burnt', 'Black and still. The legs lock.'), ('Taken out', 'Shaft and wheels gone, an empty cradle at the hip.')], sz=36)
p.bar('IN OUR FOG: 15 m walking, 15 m planted, 30 m walking')
p.paste(tag(row([R_('c6_fog15_walk'), R_('c6_fog15_plant')]), HAND)); p.paste(R_('c6_fog30_walk').resize((W, 1080)))
p.text('At 15 m: hoist guard, hip guards, hood and back read as pieces. At 30 m: shape and lights only.', sz=36)
md = ['## SHEPHERD-6: the CROSS CARRIER, 8 plates, 1 core, 2 modules (11 hit boxes)\n', 'Metres from the feet. Replaces the SHEPHERD-4 table of 14 plates. Shapes and places are Art 2\'s proposal; counts are the director\'s; cover and health are from `reports/lead/talk-pages-01-01/cross-carrier-req-1.html`.\n']
for pose, nm in (('walk', 'WALKING'), ('plant', 'PLANTED')):
    rows = boxes_table(pose); p.bar('HIT BOXES, %s (metres from the feet)' % nm); p.table(rows, [200, 330, 260, 180, 180, 180, 300, 190], sz=32)
    md += ['\n### %s\n' % nm, '| ' + ' | '.join(rows[0]) + ' |', '|' + '---|' * len(rows[0])] + ['| ' + ' | '.join(r) + ' |' for r in rows[1:]]
p.text('11 boxes: 8 plates, 2 modules, 1 core. Each box is the outside of that part in the block model; the hoist guard and hoist motor boxes move with the rail.', sz=34)
p.save('SHEPHERD6_plates_modules.jpg'); open(os.path.join(WORK, 'c6_hit_tables.md'), 'w', encoding='utf-8').write('\n'.join(md) + '\n')
