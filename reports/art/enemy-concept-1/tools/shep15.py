"""SHEPHERD-15: one picture of the three-swing combo: the three wind-up silhouettes (what the player reads), where each strike ends, and the frames for the coder.
  python shep15.py <frames_dir> <rig7 json>     (frames p_####.png and t_####.png from look10.py mode combo)"""
import sys, os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, F
from shep4 import fit, row
def big(im, t, col, sz=46):
    d = ImageDraw.Draw(im); f = F(sz, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 28, sz * 1.36), fill=col); d.text((14, sz * 0.12), t, font=f, fill=(255, 255, 255)); return im
D, J = sys.argv[1:3]; J = json.load(open(J)); C = {c['name']: (c['first'], c['last']) for c in J['clips']}; K = J['combo']; DK = (30, 32, 36)
def pl(f, t, col): return big(Image.open(os.path.join(D, 'p_%04d.png' % f)).convert('RGB').crop((160, 40, 1120, 700)), t, col, 40)
def tp(f, t, col): return big(Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB').crop((0, 120, 640, 560)), t, col, 40)
s1, s2, s3 = K['swings']
p = Page(20000)
p.title('CRANE: THE THREE-SWING COMBO', 'Slow wind-up, very fast strike. Seen from behind the player, 6 m in front. Sides are the machine\'s own.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('The body now TURNS at the waist, and it cuts into the hips', 'A side sweep needs the upper body to slew like a crane. The model has no turning ring there, so the body plates pass through the hip guards and thigh tops while it is turned. Hidden between the hip guards from most views. A real fix is a turning ring under the body: a small model change, not done unasked.'),
           ('The feet do not move', 'The whole combo is done standing. Hips sink and rise, the body leans and turns, but no step. A lunge step would sell the weight more.'),
           ('The strikes are 5 and 6 frames', 'A quarter of a second. At this speed the staff is a blur in the game; the player must read the wind-up, not the strike. That is the idea, but it may feel unfair until the wind-up sounds and the hit areas are in.'),
           ('Wind-up 1 and the sweep that ends swing 2 look alike', 'Both have the staff low on its right. In the game the second is short and never followed by a strike from there, but it can confuse.'),
           ('Blender only', 'Not seen in the game. Shown on A mecha; B knight carries the same clips.')])
p.bar('1. THE THREE WIND-UPS: what the player reads')
p.paste(fit(row([pl(s1['windup'][1], '1  STAFF LOW, ON ITS RIGHT', DK), pl(s2['windup'][1], '2  STAFF END HIGH, ON ITS LEFT', DK), pl(s3['windup'][1], '3  STAFF UPRIGHT', DK)]), W))
p.paste(fit(row([tp(s1['windup'][1], 'from above', DK), tp(s2['windup'][1], 'from above', DK), tp(s3['windup'][1], 'from above', DK)]), W))
p.text('Each wind-up ends in a held pose (half a second) before the strike. 1: body turned right and sunk. 2: body turned left and reared. 3: body square to the player and risen to full height.', 36)
p.bar('2. WHERE EACH STRIKE ENDS', RED)
p.paste(fit(row([pl(s1['strike'][1], '1  SWEEP RIGHT TO LEFT', RED), pl(s2['strike'][1], '2  SWEEP LEFT TO RIGHT', RED), pl(s3['staff_hits_ground'], '3  SLAM', RED)]), W))
p.paste(fit(row([tp(s1['strike'][1], 'from above', RED), tp(s2['strike'][1], 'from above', RED), tp(s3['staff_hits_ground'], 'from above', RED)]), W))
p.text('The sweeps pass about 1 m above the ground and reach about 8 m from the machine. The sliding weight is thrown out to the far end in each sweep. The slam lands in a line straight ahead, out to about 8 m.', 36)
p.bar('3. FRAMES FOR THE CODER (24 a second)')
def sec(a, b): return '%.2f s' % ((b - a) / 24.0)
rows = [('Clip', 'Frames', 'Long', 'What')]
rows += [('Combo1_WindUp', '%d to %d' % C['Combo1_WindUp'], sec(*C['Combo1_WindUp']), 'from Stand. Held from %d' % s1['hang_from']),
         ('Combo1_Strike', '%d to %d' % C['Combo1_Strike'], sec(*C['Combo1_Strike']), 'STRIKE %d to %d, then follow-through' % tuple(s1['strike'])),
         ('Combo2_WindUp', '%d to %d' % C['Combo2_WindUp'], sec(*C['Combo2_WindUp']), 'held from %d' % s2['hang_from']),
         ('Combo2_Strike', '%d to %d' % C['Combo2_Strike'], sec(*C['Combo2_Strike']), 'STRIKE %d to %d, then follow-through' % tuple(s2['strike'])),
         ('Combo3_WindUp', '%d to %d' % C['Combo3_WindUp'], sec(*C['Combo3_WindUp']), 'held from %d' % s3['hang_from']),
         ('Combo3_Strike', '%d to %d' % C['Combo3_Strike'], sec(*C['Combo3_Strike']), 'STRIKE %d to %d. Staff on the ground %d, weight lands %d' % (s3['strike'][0], s3['strike'][1], s3['staff_hits_ground'], s3['weight_hits'])),
         ('Combo_Recover', '%d to %d' % C['Combo_Recover'], sec(*C['Combo_Recover']), 'heavy recovery, ends on Stand'),
         ('Combo1_WindUpAgain', '%d to %d' % C['Combo1_WindUpAgain'], sec(*C['Combo1_WindUpAgain']), 'after the slam, instead of the recovery: back to the end of Combo1_WindUp')]
p.table(rows, [430, 300, 170, 920], sz=30)
p.text('Each clip ends on the pose the next one starts on, so they chain without a blend. Combo_Recover fits only after Combo3_Strike. If the player leaves range after swing 1 or 2, the game must blend to Stand itself (about one second): no clip is made for that.', 34)
p.text('Old clips keep their v04 frames (0 to 570). The body turn is a new kind of key: the object Body turns about its upright axis, in the Combo clips only.', 34)
p.text('MY OWN 3D MODEL AND MOTION (no AI, no motion capture, nothing downloaded). "Slow wind-up, fast strike" is the director\'s words; no existing game\'s animation was copied.', 30)
p.save('SHEPHERD15_combo.jpg')
