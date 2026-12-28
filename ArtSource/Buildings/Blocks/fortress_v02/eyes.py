# the eye-height places of the fortress on posts: eye, look at, height of the view in degrees, then men (x, y, turn)
_g = lambda x, y, h=1.7: (x, y, ft.out_(x, y)+h)
EYE.update({("F", "below"): (_g(12, -62), (32, 0, 2), 58, (24, -36, .7)),                # on the slope below, looking up at the posts and the gate steps
            ("F", "corner"): (_g(-34, -24), (22, 10, 3), 66, (-14, -14, .8)),            # beside the front corner: the trestle, the posts, the climbing side wall
            ("F", "under"): (_g(4.0, 38), (4.4, 2, -13), 62, (3.2, 28, .2))})             # among the posts under the second terrace, looking down the hill and out
