"""SHEPHERD-16: one picture of the three-rhythm combo: the beat, the three wind-up poses, where each strike ends, the numbers per swing, the frames.
  python shep16.py <frames_dir> <rig8 json> "<checks sentence>"     (frames p_, k_, t_ from look10.py mode combo)"""
import sys, os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, F
from shep4 import fit, row
D, J = sys.argv[1:3]; CHECK = sys.argv[3] if len(sys.argv) > 3 else ''; J = json.load(open(J)); C = {c['name']: (c['first'], c['last']) for c in J['clips']}; K = J['combo']; DK = (30, 32, 36); GREY = (120, 124, 132)
def big(im, t, col, sz=40):
    d = ImageDraw.Draw(im); f = F(sz, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 28, sz * 1.36), fill=col); d.text((14, sz * 0.12), t, font=f, fill=(255, 255, 255)); return im
def pl(f, t, col, who='p'): return big(Image.open(os.path.join(D, '%s_%04d.png' % (who, f))).convert('RGB').crop((160, 0, 1120, 700)), t, col)
def tp(f, t, col): return big(Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB').crop((0, 60, 640, 560)), t, col)
s1, s2, s3 = K['swings']
def beat():
    im = Image.new('RGB', (W, 250), (233, 231, 225)); d = ImageDraw.Draw(im); sc = (W - 100) / 188.0; x0 = 50
    for a, b, col, t in ((0, 36, GREY, 'wind-up 1.5 s'), (36, 41, RED, ''), (41, 70, GREY, '0.9 s'), (70, 75, RED, ''), (75, 135, GREY, 'wind-up 2.2 s, held'), (135, 140, RED, ''), (140, 152, GREY, ''), (152, 188, DK, 'rest 1.5 s')):
        d.rectangle((x0 + a * sc, 70, x0 + b * sc - 2, 170), fill=col)
        if t: d.text((x0 + a * sc + 12, 100), t, font=F(34, True), fill=(255, 255, 255))
    for a, t in ((38.5, 'SWEEP 1'), (72.5, 'SWEEP 2'), (137.5, 'SLAM')): tw = d.textlength(t, font=F(34, True)); d.text((x0 + a * sc - tw / 2, 20), t, font=F(34, True), fill=RED)
    for s_ in range(0, 8): d.line((x0 + s_ * 24 * sc, 170, x0 + s_ * 24 * sc, 190), fill=DK, width=3); d.text((x0 + s_ * 24 * sc + 6, 190), '%d s' % s_, font=F(28), fill=DK)
    return im
p = Page(20000)
p.title('CRANE COMBO: THREE RHYTHMS', 'Long wind-up, strike in a fifth of a second, never the same beat. Sides are the machine\'s own.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('Reach is 5.7 m, not 5 m', 'The staff is 6.5 m long and held at its top. Held high and steep, its end meets the ground 5.6 to 5.9 m from the machine. In passing it is out to 6.6 m. Shorter needs a shorter staff or a lower grip. The game can count only the inner 5 m.'),
           ('The turned body cuts into the hips', 'The model has no turning ring at the waist. Mostly hidden between the hip guards. The fix is a model change, not done unasked.'),
           ('The arm folds into its own shoulder', 'With the hand held high by the shoulder, the forearm passes through the arm drive and the shoulder guard on some frames.'),
           ('The feet do not move', 'The combo is done standing. The turn toward the player (60 degrees a second) is the game turning the whole machine; it is not in the clips, so the feet will slide while it turns.'),
           ('Wind-up 1 from the carry is quick for this machine', 'The staff goes over the top in 1.5 s. It reads, but it is the least heavy moment.'),
           ('The core glow is a render here', 'Brighter through each wind-up, a flash on the strike, dim in the rest. The curve is in the json for the game; it is not in the model file.'),
           ('Blender only', CHECK or 'Not seen in the game.')])
p.bar('1. THE BEAT: one round, 7.8 seconds')
p.paste(beat())
p.text('Swing 2 comes 1.3 s after swing 1: it catches whoever rolled early and stood still. Swing 3 is held a full second at the top: it catches whoever dodges on the old beat.', 36)
p.bar('2. THE THREE WIND-UP POSES: which swing is coming')
p.paste(fit(row([pl(s1['windup'][1], '1  END IN THE SNOW, ITS RIGHT', DK), pl(s2['windup'][1], '2  END HIGH, ITS LEFT', DK), pl(s3['windup'][1], '3  UPRIGHT, HELD', DK)]), W))
p.paste(fit(row([tp(s1['windup'][1], 'from above', DK), tp(s2['windup'][1], 'from above', DK), tp(s3['windup'][1], 'from above', DK)]), W))
p.bar('3. WHERE EACH STRIKE ENDS', RED)
p.paste(fit(row([pl(s1['strike'][1], '1  FLAT SWEEP', RED), pl(s2['strike'][1], '2  BACK-HAND, DOWN', RED), pl(s3['hit_frame'], '3  SLAM', RED)]), W))
p.paste(fit(row([tp(s1['strike'][1], 'from above', RED), tp(s2['strike'][1], 'from above', RED), tp(s3['hit_frame'], 'from above', RED)]), W))
p.bar('4. THE SAME ON B KNIGHT')
p.paste(fit(row([pl(s1['windup'][1], '1', DK, 'k'), pl(s2['windup'][1], '2', DK, 'k'), pl(s3['windup'][1], '3', DK, 'k')]), W))
p.bar('5. THE NUMBERS PER SWING')
p.table([('', '1 Flat sweep', '2 Back-hand', '3 Slam'),
         ('Wind-up', '1.50 s', '0.92 s', '2.21 s (held 0.96 s)'),
         ('Strike', '0.21 s', '0.21 s', '0.21 s'),
         ('Arc', '144 degrees, its right to its left', '137 degrees, its left to its right', 'straight ahead, over the top'),
         ('Height of the staff end', '0.4 m to 0.3 m: along the ground', '5.5 m down to 0.3 m', '9.5 m down to the ground'),
         ('Reach on the ground', '5.7 m', '5.7 m', '5.9 m, a line 0.6 m wide'),
         ('Hit frame', '%d (passes straight ahead)' % s1['hit_frame'], '%d (passes straight ahead)' % s2['hit_frame'], '%d staff, %d weight' % (s3['hit_frame'], s3['weight_hits'])),
         ('After it', '0.29 s follow-through, then wind-up 2', '0.29 s follow-through, then wind-up 3', '0.5 s settle, 1.5 s rest')], [330, 500, 500, 490], sz=28)
p.bar('6. CLIPS AND FRAMES (24 a second)')
def sec(n): a, b = C[n]; return '%.2f s' % ((b - a) / 24.0)
def fr(n): return '%d to %d' % C[n]
p.table([('Clip', 'Frames', 'Long', 'What'),
         ('Combo1_WindUp', fr('Combo1_WindUp'), sec('Combo1_WindUp'), 'from Stand'),
         ('Combo1_Strike', fr('Combo1_Strike'), sec('Combo1_Strike'), 'strike %d to %d, then follow-through' % tuple(s1['strike'])),
         ('Combo2_WindUp', fr('Combo2_WindUp'), sec('Combo2_WindUp'), ''),
         ('Combo2_Strike', fr('Combo2_Strike'), sec('Combo2_Strike'), 'strike %d to %d, then follow-through' % tuple(s2['strike'])),
         ('Combo3_WindUp', fr('Combo3_WindUp'), sec('Combo3_WindUp'), 'at the top from %d, held to %d' % (s3['held_from'], s3['windup'][1])),
         ('Combo3_Strike', fr('Combo3_Strike'), sec('Combo3_Strike'), 'strike %d to %d, weight lands %d, then settles' % (s3['strike'][0], s3['strike'][1], s3['weight_hits'])),
         ('Combo_Rest', fr('Combo_Rest'), sec('Combo_Rest'), 'sagged on the staff'),
         ('Combo1_WindUpAgain', fr('Combo1_WindUpAgain'), sec('Combo1_WindUpAgain'), 'after the rest, player in range: ends on the last pose of Combo1_WindUp'),
         ('Combo_Recover', fr('Combo_Recover'), sec('Combo_Recover'), 'after the rest, player gone: ends on Stand')], [430, 300, 170, 920], sz=30)
p.text('Each clip ends on the pose the next one starts on: they chain without a blend. Leaving the combo after swing 1 or 2 has no clip; the game must blend to Stand. Old clips keep their frames 0 to 570. v08 replaces v07.', 34)
p.text('MY OWN 3D MODEL AND MOTION, keyed by hand (no AI, no motion capture, nothing downloaded). No existing game\'s animation was copied.', 30)
p.save('SHEPHERD16_combo_rhythm.jpg')
