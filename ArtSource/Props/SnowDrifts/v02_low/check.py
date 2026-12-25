# blender -b --factory-startup -P check.py      reads the two FBX files back: joints, how level the crest is, steepness, rock risk
import os, re; H_ = os.path.dirname(os.path.abspath(__file__)); s = open(H_+"/../v01/check.py", encoding="utf8").read(); __file__ = H_+"/check.py"
def r(a, b): global s; assert a in s, a; s = s.replace(a, b)
r('("SnowDrifts_v01.fbx", "SnowInside_v01.fbx")', '("SnowLow_v02.fbx", "WreckLining_v02.fbx")'); r('n.startswith("DRIFT")', 'n.startswith("LOW")')
r('["DRIFT_S_Join", "DRIFT_M_Join", "DRIFT_L_Join", "DRIFT_End_Left"]', '["LOW_Join_1", "LOW_Join_2", "LOW_Join_4", "LOW_End_Left"]'); r('["DRIFT_S_Join", "DRIFT_M_Join", "DRIFT_L_Join", "DRIFT_End_Right"]', '["LOW_Join_1", "LOW_Join_2", "LOW_Join_4", "LOW_End_Right"]')
r('facing_out=bool((e[wind][:, 2] > 0).all() and (e[back][:, 1] > 0).all())', 'facing_out=bool((e[:, 2] > 0).all()), crest_low_high=[round(float(q), 2) for q in (lambda z: (z.min(), z.max()))(np.array([v[np.abs(v[:, 0]-x) < 1e-4][:, 2].max() for x in np.unique(np.round(v[:, 0], 5)) if abs(x) < .3*np.ptp(v[:, 0]) or "Join" in n]))]')
exec(compile(s, "check.py", "exec"))
