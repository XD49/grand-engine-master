"""SHEPHERD-32: the three neck moods as held key poses. Each pose = the world direction (azimuth, elevation) of the three links, and the point the eye looks at.
Azimuth 0 = forward, plus = the machine's left. The player stands at (0, -11, 1.6). Used by neck32s.py (stills, checks) and neck32.py (clips)."""
P = (0, -11, 1.6)
MOODS = dict(
    search1=([(15, 95), (30, 62), (42, -50)], (17, -18, 1.0)),       # slow sweep, out to the left, far
    search2=([(0, 92), (0, 70), (0, -28)], (-3, -30, 0.5)),          # stop and stare: the neck stands tall, the head holds on something far off
    search3=([(-8, 95), (-18, 62), (-28, -52)], (-16, -16, 1.0)),    # move on: to the right (the neck only leans there, the head pans)
    curious1=([(0, 70), (0, 40), (0, -45)], P),                      # it has seen him: the neck starts to reach
    curious2=([(0, 55), (0, 18), (38, -42)], P),                     # cranes toward him, head cocked to its left
    curious3=([(0, 55), (0, 18), (-38, -42)], P),                    # ... then cocked to its right
    curious4=([(6, 42), (10, -2), (24, -50)], P),                    # closer and lower, still cocked
    angry1=([(12, 102), (22, 74), (50, -42)], (5, -9, 2.5)),        # the hit: head knocked aside, to its left (to the right the hammer arm is in the way)
    angry2=([(0, 103), (0, 82), (0, -38)], P),                       # rears up and back, looks down its length at him
    angry3=([(0, 32), (0, -30), (0, -70)], P),                       # head pushed low and forward at the attacker
    angry4=([(0, 30), (0, -36), (10, -76)], P))                      # the hard stare: lower still, square on, held
ORDER = ['search1', 'search2', 'search3', 'curious1', 'curious2', 'curious3', 'curious4', 'angry1', 'angry2', 'angry3', 'angry4']
STOPS = dict(bend_root=(-15, 60), bend_2=(20, 80), bend_3=(40, 140), pan=(-85, 85), tilt=(0, 86))
