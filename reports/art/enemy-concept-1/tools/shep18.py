"""SHEPHERD-18: one picture of the v09 WEIGHT combo on A mecha: weak points, the beat, the weight moments, the turning ring, the numbers per swing, the frames, the changes for the game.
  python shep18.py <frames_dir> <rig9 json> <waist_dir> "<checks sentence>"     (frames p_, t_ from look10.py mode combo; waist_dir holds oldf_0607.png and newf_0647.png)"""
import sys, os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, F
from shep4 import fit, row
D, J, WD = sys.argv[1:4]; CHECK = sys.argv[4] if len(sys.argv) > 4 else ''; J = json.load(open(J)); C = {c['name']: (c['first'], c['last']) for c in J['clips']}; K = J['combo']; OFF = K['combo_frame_of']; DK = (30, 32, 36); GREY = (120, 124, 132); BR = (120, 80, 60)
def big(im, t, col, sz=40):
    d = ImageDraw.Draw(im); f = F(sz, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 28, sz * 1.36), fill=col); d.text((14, sz * 0.12), t, font=f, fill=(255, 255, 255)); return im
def pl(f, t, col): return big(Image.open(os.path.join(D, 'p_%04d.png' % f)).convert('RGB').crop((160, 0, 1120, 700)), t, col)
def tp(f, t, col): return big(Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB').crop((0, 60, 640, 560)), t, col)
def cf(n, k): return OFF[n] + k                       # file frame of a combo frame
s1, s2, s3 = K['swings']
def beat():
    im = Image.new('RGB', (W, 250), (233, 231, 225)); d = ImageDraw.Draw(im); sc = (W - 100) / 382.0; x0 = 50
    for a, b, col, t in ((0, 76, GREY, 'wind-up 3.2 s'), (76, 94, RED, ''), (94, 114, BR, ''), (114, 146, GREY, '1.3 s'), (146, 164, RED, ''), (164, 184, BR, ''), (184, 294, GREY, 'wind-up 4.6 s, held'), (294, 306, RED, ''), (306, 346, BR, 'stuck'), (346, 382, DK, 'rest')):
        d.rectangle((x0 + a * sc, 70, x0 + b * sc - 2, 170), fill=col)
        if t: d.text((x0 + a * sc + 10, 100), t, font=F(32, True), fill=(255, 255, 255))
    for a, t in ((85, 'SWEEP 1'), (155, 'SWEEP 2'), (300, 'SLAM')): tw = d.textlength(t, font=F(34, True)); d.text((x0 + a * sc - tw / 2, 20), t, font=F(34, True), fill=RED)
    for s_ in range(0, 16, 2): d.line((x0 + s_ * 24 * sc, 170, x0 + s_ * 24 * sc, 190), fill=DK, width=3); d.text((x0 + s_ * 24 * sc + 6, 190), '%d s' % s_, font=F(28), fill=DK)
    return im
p = Page(24000)
p.title('CRANE COMBO v09: WEIGHT', 'Slow where the mass needs it. The feet step. The staff sticks. A turning ring at the waist. Bone plates on black steel.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('One round is now 15.9 s, was 7.8 s', 'Wind-ups 3.2 s, 1.3 s and 4.6 s. The player waits a long time between hits. That is the price of the weight; whether it is too slow to fight is for the game to show.'),
           ('No snow answers yet', 'The model has no snow. Feet sinking, the snow burst and the staff biting in are game effects. The clips give the frames for them (json: steps, thuds, hit frames). In the clip only the body drops.'),
           ('The steps are short', 'Brace and catching steps are 0.3 to 0.45 m, fore and aft only. The feet cannot turn out, so the body turns over feet that point forward. The game turning the whole machine (60 degrees a second) still slides the feet.'),
           ('The staff is one rigid bar', 'It cannot bend or whip. The lag is shown by the body turning first and the arm folding. This is the rig limit that costs the most weight; see the end.'),
           ('Reach grew', 'The staff end meets the ground 6.0 m out on the sweeps and 6.4 m on the slam (v08: 5.7 and 5.9). In passing it is out to 6.9 m.'),
           ('The waist now reads thin', 'The body sits on a drum 0.7 m wide with a gap under it. It turns clean, but from the side the body can look perched.'),
           ('Arm and lamp still cut into the shoulder', 'Forearm through the shoulder guard on 56 frames. Lamp through the arm drive on 149 frames (the clips are longer).'),
           ('Blender only', CHECK or 'Not seen in the game.')])
p.bar('1. THE BEAT: one round, 15.9 seconds. Three different rhythms.')
p.paste(beat())
p.text('Grey = wind-up. Red = strike. Brown = the mass carries on: follow-through, or stuck in the ground. Hits land at 3.8 s, 6.7 s and 12.8 s.', 36)
p.bar('2. WHERE THE WEIGHT SHOWS')
p.paste(fit(row([pl(cf('Combo1_WindUp', 8), 'BRACE STEP BACK', DK), pl(cf('Combo1_WindUp', 46), 'BODY LEANS AWAY TO LIFT', DK), pl(cf('Combo1_WindUp', 64), 'STAFF DROPS ON ITS RIGHT', DK)]), W))
p.paste(fit(row([pl(cf('Combo1_Strike', 84), 'BODY TURNS FIRST', RED), pl(s1['hit_frame'], 'SWEEP 1', RED), pl(cf('Combo1_Strike', 104), 'DRAGGED ROUND, FOOT CATCHES', BR)]), W))
p.paste(fit(row([pl(s2['windup'][1], 'CARRIED UP: THE REBOUND', DK), pl(s2['hit_frame'], 'SWEEP 2, COMING DOWN', RED), pl(cf('Combo2_Strike', 174), 'CATCHING STEP', BR)]), W))
p.paste(fit(row([pl(cf('Combo3_WindUp', 250), 'HAULED UP, BODY RISES', DK), pl(s3['windup'][1], 'HELD', DK), pl(cf('Combo3_Strike', 312), 'SLAM: BODY DROPS ON IT, STUCK', RED)]), W))
p.paste(fit(row([tp(s1['windup'][1], 'wind-up 1 from above', DK), tp(s2['windup'][1], 'wind-up 2 from above', DK), tp(s3['hit_frame'], 'slam from above', RED)]), W))
p.bar('3. THE TURNING RING AT THE WAIST')
p.paste(fit(row([big(Image.open(os.path.join(WD, 'oldf_0607.png')).convert('RGB'), 'BEFORE: BODY CUTS INTO THE HIPS', RED), big(Image.open(os.path.join(WD, 'newf_0647.png')).convert('RGB'), 'NOW: BODY TURNS ON A DRUM', DK)]), W))
p.text('Same pose, body turned 84 degrees. The body bottom is pushed up, the walk drive exhaust is cut to a stub, the rags hang from the front edge. Parts cutting into each other at the waist: 32 pairs before, 1 now (belly plate on the exhaust stub, 5 frames).', 34)
p.bar('4. THE NUMBERS PER SWING')
p.table([('', '1 Flat sweep', '2 Rebound', '3 Slam'),
         ('Wind-up', '3.17 s', '1.33 s', '4.58 s (held 1.2 s)'),
         ('Strike', '0.75 s, speeds up all the way', '0.75 s', '0.50 s, falling'),
         ('Arc', '178 degrees, its right to its left', '180 degrees, its left to its right', 'straight ahead, over the top'),
         ('Height of the staff end', '0.4 m to 0.3 m: along the ground', '5.8 m down to 0.3 m', '9.5 m down to the ground'),
         ('Reach on the ground', '6.0 m', '6.0 m', '6.4 m, a line'),
         ('Hit frame', '%d (passes straight ahead)' % s1['hit_frame'], '%d (passes straight ahead)' % s2['hit_frame'], '%d staff, %d weight' % (s3['hit_frame'], s3['weight_hits'])),
         ('After it', '0.8 s follow-through, catching step lands %d' % s1['catch_step_lands'], '0.8 s follow-through, catching step lands %d' % s2['catch_step_lands'], 'stuck to %d, one tug, then 1.5 s rest' % s3['stuck_to'])], [330, 500, 500, 490], sz=28)
p.bar('5. CLIPS AND FRAMES (24 a second)')
def sec(n): a, b = C[n]; return '%.2f s' % ((b - a) / 24.0)
def fr(n): return '%d to %d' % C[n]
p.table([('Clip', 'Frames', 'Long', 'What'),
         ('Combo1_WindUp', fr('Combo1_WindUp'), sec('Combo1_WindUp'), 'from Stand; right foot braces back'),
         ('Combo1_Strike', fr('Combo1_Strike'), sec('Combo1_Strike'), 'strike %d to %d, then follow-through' % tuple(s1['strike'])),
         ('Combo2_WindUp', fr('Combo2_WindUp'), sec('Combo2_WindUp'), 'left foot braces back'),
         ('Combo2_Strike', fr('Combo2_Strike'), sec('Combo2_Strike'), 'strike %d to %d, then follow-through' % tuple(s2['strike'])),
         ('Combo3_WindUp', fr('Combo3_WindUp'), sec('Combo3_WindUp'), 'feet square up; at the top from %d, held to %d' % (s3['held_from'], s3['windup'][1])),
         ('Combo3_Strike', fr('Combo3_Strike'), sec('Combo3_Strike'), 'strike %d to %d, weight lands %d, stuck to %d' % (s3['strike'][0], s3['strike'][1], s3['weight_hits'], s3['stuck_to'])),
         ('Combo_Rest', fr('Combo_Rest'), sec('Combo_Rest'), 'sagged on the stuck staff, open to attack'),
         ('Combo1_WindUpAgain', fr('Combo1_WindUpAgain'), sec('Combo1_WindUpAgain'), 'player in range: staff dragged round through the snow, ends on the last pose of Combo1_WindUp'),
         ('Combo_Recover', fr('Combo_Recover'), sec('Combo_Recover'), 'player gone: wrenched free, ends on Stand')], [430, 300, 170, 920], sz=30)
p.text('Same clip names as v08, new frames from 571 on. Old clips keep frames 0 to 570. Each clip ends on the pose the next one starts on.', 34)
p.bar('6. WHAT CHANGED FOR THE GAME')
p.bullets([('One new object: SlewRing', 'Child of Hips, parent of Body. 34 objects now (was 33), 10,454 triangles (was 10,134). Its pivot is the Body pivot.'),
           ('The combo turn is on SlewRing now', 'Rotation about its upright axis, in the Combo clips only. Body keeps its pitch only. v08 had the turn on Body.'),
           ('Moved parts', 'Emit_WalkDrive is 0.78 m lower (the exhaust is a stub). Core and Emit_Core are 0.07 m higher. Body bottom, belly plate, flank plates and rags changed shape. All other names, pivots and old frames are the same.'),
           ('New in the json', 'steps (which foot lifts and lands, by combo frame) and thuds (frames where the ground should answer).')])
p.bar('DOES THE RIG LIMIT THE WEIGHT? YES, IN ONE PLACE', RED)
p.text('The one change that would buy the most: ONE JOINT IN THE STAFF, just above the heavy end, bending a few degrees. Then the head visibly lags when the swing starts and whips past when it stops. That is the picture of mass this rigid bar cannot give. A spine would buy less: the turning ring and the hip lean already do most of its work. Bigger than both: snow burst, sinking feet and camera shake in the game.', 34)
p.text('MY OWN 3D MODEL AND MOTION, keyed by hand in code (no AI, no motion capture, nothing downloaded). No existing game\'s animation was copied.', 30)
p.save('SHEPHERD18_combo_weight.jpg')
