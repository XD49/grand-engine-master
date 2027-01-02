"""SHEPHERD-25: read the real motion out of a Crane .blend, for the sheet's two charts.   blender -b <blend> -P measure25.py -- <out.json>
Frames 402 to 1200: heights of feet, hips, shoulder end of the body, staff grip, weight; body lean; stack rock; spinner angle."""
import bpy, sys, json, math
out = sys.argv[sys.argv.index('--') + 1]; sc = bpy.context.scene; O = bpy.data.objects; R = {}
def z(n): return round(O[n].matrix_world.translation.z, 4)
for f in range(402, 1201):
    sc.frame_set(f); bpy.context.view_layer.update()
    r = dict(footL=z('Foot_L'), footR=z('Foot_R'), hips=z('Hips'), arm=z('UpperArm'), grip=z('Staff'), weight=z('Weight'), lean=round(math.degrees(O['Body'].matrix_world.to_euler().x), 3), stack=round(math.degrees(O['Stack_WalkDrive'].rotation_euler.x), 3), staff=round(math.degrees(O['Staff'].matrix_world.to_euler().x), 3))
    if 'Weight_Spinner' in O: r['spin'] = round(math.degrees(O['Weight_Spinner'].rotation_euler.y), 2)
    R[f] = r
json.dump(R, open(out, 'w'))
