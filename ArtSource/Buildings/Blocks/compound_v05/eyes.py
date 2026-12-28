# Eye views of the fourth version. The camera is a man's eyes, 1.7 m over the ground
EYE.update({(1, "breach"): ((55, -13, 2.0), (86, 12, 9), 62, (64.5, -4.5, 2.4))})      # the same spot for all three states: outside the south wall, the stack behind
EYE.update({(3, "yard"): ((44.5, 92.5, 1.7), (30, 117.5, 8), 62, (39.6, 100.5, .4)),          # the cast hall and the melt house behind it
            (3, "gate"): ((72.5, -56, 1.7), (100, -40, 7.5), 62, (81, -52.5, 1.9)),            # just through the main gate
            (12, "yard"): ((40.5, 36.5, 1.7), (68, 52, 7), 62, (49.5, 40, 1.9)),               # out of the loading yard: joining, wake house behind
            (12, "melt"): ((-83.5, 104.5, 1.7), (-56, 120, 12), 66, (-74, 108.5, .5))})
EYE.update({(s, "rail"): ((42.6, -3.6, 1.7), (15, 8, 5.4), 70, (35.5, -2.2, 0)) for s in (2, 12, 22)})      # fifth version: the same spot by the rail in three daughters, three loading yards
EYE.update({(2, "melt"): ((9.5, 180.5, 1.7), (-1, 217, 18), 66, (6.5, 187, 0)), (22, "melt"): ((36.5, 21.5, 1.7), (81, 20.5, 13), 62, (45, 20, 0)), (12, "melt"): ((39.5, 111.5, 1.7), (60, 162, 17), 58, (42.5, 120.5, 0))})      # the melt house from outside: finned, stepped, round
EYE.update({(12, "boss"): ((50.5, 151, -6.3), (60, 166, -3.4), 78, (54, 158.5, 0, -8))})      # down in the boss's room: the furnace's foot, the ceiling and its beams
def _y(x, y, w, t=8, f=66): import math; a = math.radians(w); c = lambda d, o=0: (x+.5+d*math.cos(a)+o*math.sin(a), y+.5+d*math.sin(a)-o*math.cos(a)); return ((*c(0), 1.7), (*c(30), t), f, (*c(7, 2.2), 0))
EYE.update({(2, "yard2"): _y(-48, 84, 60), (12, "yard2"): _y(-104, 84, 300), (22, "yard2"): _y(-48, 48, 90), (2, "yard3"): _y(16, 72, 330), (12, "yard3"): _y(84, 100, 150), (22, "yard3"): _y(24, -4, 60)})      # seventh version: the new variants standing in a daughter, places from find_view.py
