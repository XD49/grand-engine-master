# the eye-height places: eye, look at, height of the view in degrees, then men (x, y, turn). All on seed 2
EYE.update({(2, "yard"): ((18.5, 50.5, 1.7), (33, 73, 6.5), 60, (24.6, 62, .4)),
            (2, "way"): ((68.5, 69.2, 1.7), (68.45, 56, .75), 66, (69.2, 61.5, .2)),
            (2, "gate"): ((160, 196, 1.7), (112, 192, 9), 42, (136, 189, 1.6))})
EYE[2, "boss"] = (95.4, 9.6, -6.3), (81, 15.5, -5.0), 70, (84, 7.5, -.9, -8)      # in the closed room under the melt hall
EYE.update({("F", "below"): ((46, -58, -27.6), (34, 50, 40), 64, (40, -47, 2.9)),            # on the slope below the bench, looking up
            ("F", "bench"): ((-44, -13, 1.8), (26, 24, 21), 60, (-27, -9.5, .9))})            # on the bench, where the rail comes in
