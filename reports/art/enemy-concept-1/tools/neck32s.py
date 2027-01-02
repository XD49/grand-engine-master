"""SHEPHERD-32, held poses: neck30s.py (left root) with the mood poses of moods32.py added. Same use: POSE=search1 FRAME=1200 ... -- out.blend ; CHECK=1 ONLY=search1,... -- out.json
The .json beside the .blend also gets the joint angles for the Coder: root heading, bend and twist of each link, pan, tilt."""
import os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'neck30s.py'), encoding='utf-8').read(); ms = open(os.path.join(HERE, 'moods32.py'), encoding='utf-8').read()
a = "exec(compile(src, 'neck29.py', 'exec'))"; assert src.count(a) == 1
src = src.replace(a, r'''rep("walk=(None, None))", "walk=(None, None)); exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'moods32.py'), encoding='utf-8').read()); POSES.update(MOODS)")
rep("m, info = solve(BD.matrix_world.copy(), POSE, FRAME, tg); apply(m)", "m, info = solve(BD.matrix_world.copy(), POSE, FRAME, tg); apply(m); _b = BD.matrix_world.to_3x3().inverted(); _x = [(_b @ m[n].to_3x3().col[0]) for n in ('Neck_Root', 'Neck_1', 'Neck_2', 'Neck_3')]; _z = [(_b @ m[n].to_3x3().col[2]) for n in ('Neck_Root', 'Neck_1', 'Neck_2')]\n    info['heading'] = round(math.degrees(math.atan2(_x[0].y, _x[0].x)), 1); info['twist'] = [round(math.degrees(math.atan2(_x[i + 1].dot(_z[i].cross(_x[i])), _x[i + 1].dot(_x[i]))), 1) for i in range(3)]; bpy.context.view_layer.update(); info['local_quat_wxyz'] = {n: [round(x, 4) for x in bpy.data.objects[n].matrix_local.to_quaternion()] for n in ('Neck_Root', 'Neck_1', 'Neck_2', 'Neck_3', 'Lamp_Yoke', 'Lamp_Head')}")
''' + a)
__file__ = os.path.join(HERE, 'neck30s.py'); exec(compile(src, 'neck30s.py', 'exec'))
