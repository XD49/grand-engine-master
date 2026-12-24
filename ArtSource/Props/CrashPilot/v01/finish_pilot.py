# ART-PILOT-1: one material per prop, FBX at the origin, the .blend.   blender -b <work>/stage.blend -P finish_pilot.py -- <work folder>
import os; P_ = os.path.dirname(os.path.abspath(__file__)); s = open(P_+"/../../CrashField/v02_stage1/finish_crashfield_s1.py", encoding="utf8").read()
s = s.replace('HERE = os.path.dirname(os.path.abspath(__file__))', 'HERE = P_').replace("CrashField_v02_stage1.blend", "CrashPilot_v01.blend").replace("(i-5)*1.7", "(i-3)*1.7").replace("{HERE}/{n}.fbx", "{HERE}/fbx/{n}.fbx"); os.makedirs(P_+"/fbx", exist_ok=True); exec(s)
