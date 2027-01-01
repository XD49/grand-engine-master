# BODY-2K-1 pass D: phone pictures for the two director orders (neck-to-chest weld, one-mesh hand). args: render_dir out_dir
import sys, os, importlib
sys.argv = sys.argv[:1] + sys.argv[1:3]
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
os.environ.setdefault("VER", "none")
src = open(os.path.join(HERE, "compose_2k.py"), encoding="utf8").read().split("HT, HA =")[0]
exec(src)
HT, HA, V = os.environ["HEAD_TRIS"], os.environ["HAND_TRIS"], os.environ.get("VER_D", "d")
sheet("BODY-2K-1  NECK INTO CHEST (grey, v03)", ["Head + neck + upper torso = one welded mesh, %s tris" % HT,
      "Trapezius, collarbones, throat pit  |  neck ring kept as a loop  |  arms, belly still v03"],
      [[("head_tq34.png", "Front 3/4 - wire"), ("head_tq34_smooth.png", "Front 3/4 - smooth")],
       [("head_tfront_smooth.png", "Front - smooth"), ("head_tside_smooth.png", "Side - smooth (arms hidden)")],
       [("head_tback_smooth.png", "Behind - smooth"), ("head_game.png", "Behind at game camera")]],
      os.path.join(O, "BODY_2K_1_neck_%s.jpg" % V))
sheet("BODY-2K-1  HAND = ONE MESH (left, grey)", ["Hand + forearm %s tris  |  fingers grow out of the palm, no hard edge at the roots" % HA,
      "Webbing closes the roots  |  thumb grows from its mound  |  wrist runs loop into loop"],
      [[("hand_roots.png", "Finger roots, back - wire close-up"), ("hand_roots_palm.png", "Finger roots, palm - wire close-up")],
       [("hand_open_back.png", "Open back - wire"), ("hand_open_palm_smooth.png", "Open palm - smooth")],
       [("hand_grip_q_smooth.png", "Grip, finger side - smooth"), ("hand_grip_side_smooth.png", "Grip side - smooth")]],
      os.path.join(O, "BODY_2K_1_hand_%s.jpg" % V))
