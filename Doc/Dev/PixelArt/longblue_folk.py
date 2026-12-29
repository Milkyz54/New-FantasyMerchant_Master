"""Who one meets out on The Long Blue, drawn with the same hand as the people of the town (folk.py: the same heads, faces and flat shades, no outline):

    ink_<side>_run-0..7, ink_<side>-0..5   the dragon-horse Ink with Samut on his back, galloping over the water and standing on it; also _calm _glad _sad _munch _sneeze
    sam_-0..3, _calm, _glad                Samut alone, for the talk box
    margo, ditto, carry                    the crew of the tax office that floats; -0..3 is what each of them does at work (points, plays the accordion, drums)
    tully-0..3                             who tells one lie a day at Amberlake

<side> is r or l: shapes are mirrored, light is not, it always falls from the upper left.
Run from this folder with Pillow installed:  python3 longblue_folk.py [names]   shows them;   python3 longblue_folk.py pack   writes LongBlueFolk.png and .txt
"""
import math, os, sys, tempfile
from PIL import Image, ImageDraw
import folk, kit
import merfolk as sea
from folk import E, GOLD, P, Q, SKIN, tones
from kit import mix
from merfolk import run, wave

INK = ['070a16', '0d142a', '152040', '213459', '3a5f8c', '8cc4dc']                       # wet black that is blue where the light finds it
BELLY = ['2c5a78', '4a8aa4', '78b8c8', 'a4dcdc', 'd0f4ec', 'f4fffa']
MANE = ['0f4a52', '1c7a7c', '2ea8a0', '58d0bc', '9cecd4', 'e4fff0']
CORAL = ['7c2440', 'b83c58', 'e85e70', 'ff8c88', 'ffb8a4', 'ffe6d0']
CLOTH = ['5a1a3a', '98304e', 'd84c68', 'f4788a', 'ffa8a8', 'ffe0d4']
SEATS = dict(skin=1, hair='2c2236', style='bun', eyes='8a5a2a', top='2f9a94', legs='2f7a80', kind='vest', trim='f6d67c', scarf='f0708c')
MARGO = dict(skin=1, hair='a82c3c', style='long', eyes='5a9a4a', top='34264a', legs='4a2030', kind='coat', trim='e8b040', lady=True, cape='8a2434', build='her')
DITTO = dict(skin=2, hair='2a2a34', style='short', eyes='6a4a2a', top='e4dccc', legs='3a3044', kind='tunic', trim='a02c3c', beard='4a3432', hat='cap', hatc='a02c3c')
CARRY = dict(skin=0, hair='e0b85c', style='swept', eyes='4a8ab0', top='8a2438', legs='2a2438', kind='vest', trim='e4dccc', scarf='2c2440')
TULLY = dict(skin=2, hair='e08a3c', style='curly', eyes='5a9a4a', top='b8503c', legs='4a5a72', kind='vest', scarf='e8c050', hat='straw', hatc='3a8a90')


def at(ox, oy):
    """Where the point 0, 0 of a drawing lies on the picture."""
    sea.OX, sea.OY = ox, oy


shape, dot = folk.shape, folk.dot


def flip(im): return im.transpose(Image.FLIP_LEFT_RIGHT)


# ---- the dragon-horse ----------------------------------------------------------------------------------------------------------------------------
WIDE, HIGH, MIDX, GROUND = 178, 150, 84, 132                                              # the picture, and the point under his middle


class Ink:
    """Drawn from nose to tail in units of dots, x to the front. Mirrored by <side>, with the light left alone."""
    def __init__(s, side): s.k = side; kit.begin(WIDE, HIGH); at(0, 0)

    def X(s, x): return MIDX + s.k * x if s.k > 0 else WIDE - 1 - (MIDX + x) + (2 * MIDX - WIDE + 1)

    def pts(s, *q): return [(s.X(a), *r) for a, *r in q]

    def limb(s, ramp, base, *q, more=None, du=1.1, dv=1.1, n=10): shape(run(*s.pts(*q), n=n), ramp, base, du, dv, more)

    def ball(s, ramp, base, x, y, rx, ry, more=None, du=1.2, dv=1.2): shape(E(s.X(x), y, rx, ry), ramp, base, du, dv, more)

    def slab(s, ramp, base, *q, more=None, du=1.0, dv=1.0): shape(P(*s.pts(*q)), ramp, base, du, dv, more)

    def dot(s, x, y, col, w=1, h=1): X = s.X(x); dot(round(X if s.k > 0 else X - w + 1), round(y), col, w, h)


def scales(x, y):
    """Small scales that catch the light row by row."""
    row = int(y) // 3; return (.95 if (int(x) + (row % 2) * 2) % 5 == 0 and int(y) % 3 == 0 else -.35 if (int(x) + (row % 2) * 2) % 5 == 2 and int(y) % 3 == 1 else 0)


def leg(q, x, y, a, b_, far, lift=0.0):
    """One leg from the shoulder at x, y: a is how far the knee is ahead, b how far the hoof is, lift how high the hoof is off the water."""
    ramp = INK if not far else ['070a18', '0b1228', '121d3e', '1c2f58', '30507c', '5c8cb0']; base = 3.1 if not far else 2.7
    foot = GROUND - 5 - lift; knee = (x + a, (y + foot) / 2 + 1)
    q.limb(ramp, base, (x, y, 7.6 if not far else 6.8), (*knee, 5.0), (x + b_, foot - 2, 4.0), more=scales, n=9)
    # a small fin at the heel, as if every foot had just come out of a wave
    q.limb(MANE, 3.6 if not far else 2.9, (x + b_ - 2, foot - 6, 2.6), (x + b_ - 6.5, foot - 5.4, 1.8), (x + b_ - 10, foot - 9, .7), n=6)
    q.slab(GOLD, 3.7 if not far else 3.0, (x + b_ - 4.6, foot), (x + b_ + 4.0, foot), (x + b_ + 5.6, foot + 5), (x + b_ - 5.4, foot + 5)); q.dot(x + b_ - 3, foot, 'fff3b0' if not far else 'f9d56c', 5, 1)


def people(looks, mood=None):
    """Somebody of the town's kind in every pose the heroes have (folk.py: -0..2 standing and stepping, _work-n with the hands at a tool). A mood changes only the face."""
    at(0, 0); kept = dict(kit.parts); face_ = folk.face; keep_ = folk.spirit; folk.spirit = lambda *a: None
    if mood: folk.face = lambda skin, eyes, dy, brow, beard=None, bare=False, _=None, lady=False, build=None: face_(skin, eyes, dy, brow, beard, bare, mood, lady, build)
    try: folk.figure('hero', **looks)
    finally: folk.face, folk.spirit = face_, keep_
    out = {k[4:]: v[0].copy() for k, v in kit.parts.items() if k.startswith('hero')}; kit.parts.clear(); kit.parts.update(kept); return out


def rider(mood=None): return people(SEATS, mood)['_work-1']


def ink(side, tag, t, gait=None, mood=None, sam=None):
    """t runs from 0 to 1 through the round of the picture. gait: the eight steps of his gallop, or None while he stands."""
    q = Ink(side); w = lambda late=0.0, k=1.0: k * math.sin(t * math.tau - late); go = gait is not None
    up = (4.4 * abs(math.sin(t * math.tau)) if go else .9 * math.sin(t * math.tau)); by = 84 - up                                    # the middle of his body
    lean = 2.6 * math.sin(t * math.tau * 1 + .6) if go else 0.0                            # he rocks a little at the gallop
    fy, hy = by - lean * .6, by + lean * .6                                                # shoulders and hips
    # ---- the tail of a seahorse, curled, with a fan at the turn
    s = w(.8, 2.0 if go else 1.4); T = [(-30, hy - 2, 11.5), (-44, hy - 7 + s * .3, 9.4), (-56, hy - 1 + s * .7, 7.4), (-61, hy + 12 + s, 5.8), (-55, hy + 23 + s, 4.6), (-45.5, hy + 23 + s, 3.7), (-42, hy + 15.5 + s, 3.0), (-46.5, hy + 11.5 + s, 2.3), (-50, hy + 14.6 + s, 1.6)]
    fan = lambda x, y: 1.0 if int(math.degrees(math.atan2(y - (hy + 3 + s), x - q.X(-50))) + 360) % 15 < 6 else -.35
    pix = P(*q.pts((-55, hy - 6 + s * .6), (-62, hy - 19 + s), (-68, hy - 21 + s * 1.3), (-70, hy - 11 + s * 1.3), (-77, hy - 9 + s * 1.4), (-74, hy + 1 + s * 1.3), (-80, hy + 6 + s * 1.4), (-73, hy + 12 + s * 1.2), (-74, hy + 20 + s * 1.2), (-64, hy + 17 + s))); shape(pix, MANE, 3.2, .8, .8, fan)
    edge = {(x, y) for x, y in pix if (x - side * 1.0, y) not in pix or (x - side * 2, y) not in pix or (x, y - 1) not in pix}; shape({(int(x), y) for x, y in edge}, ['2ea8a0', '58d0bc', '9cecd4', 'c8fae4', 'f0fff8', 'ffffff'], 3.6, .4, .4)
    # ---- the two far legs, then the body, then the near ones
    if go:
        g = lambda late: (t + late) % 1.0
        def step(late):                                                                    # how far ahead a hoof is, and how high
            u = g(late); return (16 * math.cos(u * math.tau), 12.0 * max(0.0, math.sin(u * math.tau)))
        (a1, l1), (a2, l2), (b1, m1), (b2, m2) = step(.04), step(.14), step(.50), step(.60)
        leg(q, 15, fy + 9, a1 * .75 + 4, a1 * 1.15 + 2, True, l1); leg(q, -23, hy + 8, b1 * .35 - 3, b1 * 1.1, True, m1)
    else:
        leg(q, 17, by + 9, 3, 4, True); leg(q, -22, by + 8, -1, 1, True)
    if go: q.limb(INK, 3.0, (24, fy - 1, 13.5), (6, by + 1.4, 14.8), (-16, by + .6, 14.4), (-29, hy - 1, 12.8), more=scales, n=12)
    else: q.limb(INK, 3.0, (24, by - 1, 13.5), (6, by + 1.6, 15), (-16, by + 1, 14.6), (-29, by - 1, 12.8), more=scales, n=12)
    q.limb(INK, 3.0, *T, more=scales, n=9)
    for i, (x, y, r) in enumerate(T[:4]):                                                    # small fins along his back, as on a seahorse
        a = math.radians((100, 118, 150, 185)[i] if True else 0); u, v = math.cos(a), -math.sin(a); X_, Y_ = x + u * r * .86, y + v * r * .86
        q.slab(MANE, 3.7, (X_ + 3.6 * v, Y_ - 3.6 * u), (X_ + u * 7 - 2.4 * abs(v), Y_ + v * 7), (X_ - 3.6 * v, Y_ + 3.6 * u))
    for i, (x, y, r) in enumerate(T[1:6]): q.dot(x + r * .55 * (1 if i < 2 else -.2), y + r * (.75 if i < 2 else .2), 'a4dcdc', 2, 1)
    # the lighter plates of a dragon along his belly
    belly = {(x, y) for x, y in run(*q.pts((25, fy + 8.5, 5.0), (6, by + 11.6, 4.8), (-10, by + 11.4, 4.4), (-19, hy + 10, 3.2)), n=12)}; shape(belly, BELLY, 3.1, .8, .8, lambda x, y: -1.3 if int(abs(x - q.X(0))) % 6 == 0 else .1)
    if go: leg(q, 21, fy + 9, a2 * .75 + 4, a2 * 1.15 + 2, False, l2); leg(q, -18, hy + 8, b2 * .35 - 3, b2 * 1.1, False, m2)
    else: leg(q, 23, by + 9, 2, 2, False); leg(q, -17, by + 8, -2, -1, False)
    # ---- neck and head
    hx, hyd = 44 + (2.4 if go else 0), by - 36.5 + (w(.5, 1.6) if go else w(.4, 1.0)) + (3 if go else 0) + (9 if mood == 'munch' else 5 if mood == 'sad' else 0)
    if mood == 'sneeze': hx += 4; hyd += 6
    m = w(1.2, 2.2 if go else 1.3); back = 1.9 if go else 1.0                                 # the mane streams behind him while he runs
    lock = lambda x, y: .9 * math.sin(x * .9 + y * .5) + .2 * math.sin(x * 2.3)
    for i, (x, y, L, a) in enumerate(((hx - 6, hyd - 9, 24, -22), (hx - 11, hyd - 3, 27, -12), (hx - 13, hyd + 6, 27, -2), (hx - 16, hyd + 15, 25, 6), (hx - 20, hyd + 24, 22, 13))):
        a_ = math.radians(180 - a + m * (3 + i)); L *= .80 + .16 * back; u, v = math.cos(a_), -math.sin(a_)
        q.limb(MANE, 3.0 - i * .05, (x, y, 5.2), (x + u * L * .42, y + v * L * .42 + 1.5, 4.8), (x + u * L * .78, y + v * L * .78 + (3.4 if not go else .8) + m * .5, 3.0), (x + u * L * 1.06, y + v * L * 1.06 + (2.0 if not go else -1.0) + m, .8), more=lock, n=8)
    q.limb(INK, 3.05, (21, fy - 5, 13.0), (29, fy - 15, 11.0), (hx - 9, hyd + 9, 10.0), (hx - 4, hyd + 1, 9.6), more=scales, n=10)
    throat = run(*q.pts((31, fy + 2, 4.6), (37.5, fy - 9, 4.0), (hx - 1, hyd + 13, 3.2)), n=10); shape(throat, BELLY, 3.1, .8, .8, lambda x, y: -1.3 if (y - int(fy)) % 5 == 0 else .1)
    # short locks on the near side of the neck
    for i, (x, y) in enumerate(((hx - 9, hyd + 1), (hx - 13, hyd + 10), (hx - 17, hyd + 19))): q.limb(MANE, 3.7, (x, y - 2, 4.0), (x - 4.5 - back, y + 6 + m * .4, 3.6), (x - 9 - back * 2.4, y + 9 - back * 1.6 + m * .8, .9), more=lock, n=7)
    horn(q, hx + 2, hyd - 13, True); ear(q, hx - 11, hyd - 5, m)
    skull = E(q.X(hx), hyd, 15.6, 14.4) | run(*q.pts((hx + 5, hyd + 4.0, 10.4), (hx + 14, hyd + 7.4, 8.0), (hx + 18.4, hyd + 8.6, 6.4)), n=6); shape(skull, INK, 3.0, 1.2, 1.2, lambda x, y: scales(x, y) if (x - q.X(hx)) * side < 1 and y < hyd + 1 else 0)
    muzzle = run(*q.pts((hx + 7, hyd + 11.8, 4.0), (hx + 13, hyd + 12.6, 4.8), (hx + 18.4, hyd + 11.6, 4.4)), n=6); shape(muzzle, BELLY, 3.3, .9, .8)
    q.ball(INK, 3.6, hx + 19.4, hyd + 5.4, 4.6, 3.6); q.dot(hx + 20.6, hyd + 4.6, '050812', 2, 2); q.dot(hx + 20.6, hyd + 4.6, '18264e')
    face(q, hx, hyd, mood)
    horn(q, hx - 4, hyd - 13.5, False)
    for i, (x, y, L) in enumerate(((hx - 1, hyd - 13, 15), (hx + 6, hyd - 12, 11))): q.limb(MANE, 3.9, (x, y, 3.8), (x - 5 - back, y - 2.6 + m * .3, 3.4), (x - L - back * 2, y + 1.4 + m * .6, .9), more=lock, n=7)    # the forelock
    s_ = w(.9, 1.5); far_, trail = w(1.7, 1.3), 6 if go else 0
    for road in (((hx + 21, hyd + 9), (hx + 26, hyd + 10 + far_ * .4), (hx + 29, hyd + 14.6 + far_), (hx + 28, hyd + 20 + far_ * 1.3), (hx + 31, hyd + 24 + far_ * 1.2)),
                 ((hx + 15, hyd + 11), (hx + 18, hyd + 17 + s_ * .4), (hx + 13 - trail * .4, hyd + 22 + s_ - trail * .5), (hx + 6 - trail, hyd + 22 + s_ - trail * .8), (hx + 1 - trail * 1.5, hyd + 26 + s_ * 1.4 - trail))):
        for x, y in run(*q.pts(*((*one, .6) for one in road)), n=14): dot(x, y, 'f9d56c' if (x + y) % 3 else 'fff3b0')
    # ---- collar with a small bell, and a cloth for the one who sits
    for i in range(9): u = i / 8; x, y = 18.5 + u * 20, fy - 11.5 + u * 14 + 3.4 * math.sin(u * math.pi) - 1; q.dot(x, y, ('fffaf4', 'e8d8e8')[i % 2], 2, 2)
    bx, by_ = 34.6, fy + 5.0 + (w(1.6, .9) if go else 0); q.ball(GOLD, 3.8, bx, by_ + 3.4, 4.2, 4.2); q.dot(bx - 2, by_ + 1.4, 'fff3b0', 2, 2); q.dot(bx - 3.4, by_ + 5, '8a4f16', 7, 1); q.dot(bx - .4, by_ + 6.0, '4a2410', 1, 2)
    y0 = by - 14.4; q.slab(CLOTH, 3.3, (10, y0), (-15, y0 + .4), (-17.5, y0 + 19), (-2.5, y0 + 23), (12.5, y0 + 18.4), more=lambda x, y: .5 if (x + y) % 6 == 0 else 0)
    hem = run(*q.pts((-17.0, y0 + 18.2, 1.2), (-2.5, y0 + 22.0, 1.2), (12.2, y0 + 17.6, 1.2)), n=10); shape(hem, GOLD, 3.7, .8, .4)
    for x, y in ((-12.5, y0 + 20.6), (-7, y0 + 23), (-1.5, y0 + 24), (4, y0 + 22.4), (9, y0 + 20)): q.dot(x, y, 'fffaf4', 2, 2); q.dot(x + 1, y + 1, 'b8a8cc')
    if sam is not None:
        who = sam if side > 0 else flip(sam); g = kit.im; low = round(y0 + 3 + (w(1.0, 1.0) if go else 0)); cut = who.crop((0, 0, who.width, 37)); X = round(q.X(-3)) - 17 + (0 if side > 0 else 1)
        g.alpha_composite(cut, (X, low - 43))
        thigh = run(*q.pts((-5.0, y0 + .5, 3.4), (3.0, y0 + 2.8, 3.8), (5.0, y0 + 11, 3.2)), n=8); shape(thigh, '2f7a80', 3.3)
        for a in (0, 1):                                                                    # reins of gold cord from the hands to the corner of his mouth
            hand, bit = (9.5, low - 16), (hx + 11, hyd + 12)
            for i in range(41): u = i / 40; q.dot(hand[0] + (bit[0] - hand[0]) * u, hand[1] + (bit[1] - hand[1]) * u + math.sin(u * math.pi) * (9 + a * 3 + w(.6, 1.2)), 'f9d56c' if i % 4 else 'c2822a'); q.slab(tones('8a5230'), 3.4, (1.6, y0 + 13), (8, y0 + 13), (11.6, y0 + 18), (11.6, y0 + 20), (1.6, y0 + 20))
    if mood == 'sneeze':
        for i, (x, y, r) in enumerate(((hx + 26, hyd + 7, 2.4), (hx + 32, hyd + 4, 1.8), (hx + 31, hyd + 11, 1.6), (hx + 38, hyd + 8, 1.2))): q.ball(['88b8c8', 'a8d8e0', 'c8f0f0', 'e4fff8', 'ffffff', 'ffffff'], 4, x, y, r, r)
    if mood == 'munch': [q.dot(hx + 20 + a, hyd + 10 + e, c, 2, 1) for a, e, c in ((2, -3, 'ffe0d4'), (5, 1, 'ffb8a4'), (1, 4, 'fff6ec'))]
    kit.keep(f'ink_{"r" if side > 0 else "l"}{tag}', round(q.X(0)), GROUND)


def horn(q, x, y, far):
    """An antler of coral: a stem in a slow curve, and arms with light tips. The near one leans back, the far one ahead."""
    ramp = CORAL if not far else ['5a1a34', '8a2c48', 'b84458', 'd8646c', 'f08c84', 'ffc4a8']; k = -1 if not far else 1
    arms = (((0, 0), (3.6, -9), (2.4, -18), (7.6, -27), 2.7), ((3.4, -8), (8.0, -11.5), (12.6, -11), (15.6, -15.5), 2.0), ((3.0, -15), (-1.6, -18.5), (-4.6, -22), (-4.0, -26.5), 1.9), ((5.0, -21), (9.4, -21.6), (12.6, -23.6), (15.0, -27.6), 1.7))
    for *road, r in arms:
        q.limb(ramp, 3.3, *((x + k * a, y + e, max(1.0, r * (1 - .17 * i))) for i, (a, e) in enumerate(road)), n=6)
        a, e = road[-1]; q.dot(x + k * a - .5, y + e - 1, 'ffe6d0', 2, 2); a, e = road[2]; q.dot(x + k * a, y + e, 'ffb8a4')


def ear(q, x, y, m):
    fan = lambda a, e: .9 if (a + e) % 3 == 0 else -.3
    pix = P(*q.pts((x + 3, y + 3), (x + 1, y - 6), (x - 7, y - 10 + m * .5), (x - 7.6, y - 5 + m * .5), (x - 13, y - 4 + m * .8), (x - 9.6, y + 1 + m * .5), (x - 10.6, y + 5 + m * .5), (x - 2, y + 6))); shape(pix, MANE, 3.6, .8, .8, fan)


def face(q, x, y, mood):
    """One large eye of gold, as kind as it is old, and a mouth that has just eaten."""
    lash, X, Y = '04060e', x + 3.0, y - 5.0
    if mood in ('glad', 'munch'): [q.dot(X + a, Y + e, 'c8ecf4', w_, 1) for a, e, w_ in ((-2, 5, 2), (-1, 4, 2), (0, 3, 2), (1, 2, 4), (4, 3, 2), (5, 4, 2), (6, 5, 2))]; [q.dot(X + a, Y + e, lash, w_, 1) for a, e, w_ in ((-2, 6, 2), (-1, 5, 2), (1, 3, 4), (5, 5, 2), (6, 6, 2))]
    elif mood in ('calm', 'sad', 'sneeze'): q.dot(X - 1, Y + 5, 'c8ecf4', 8, 1); q.dot(X - 2, Y + 4, 'c8ecf4'); q.dot(X + 7, Y + 4, 'c8ecf4'); q.dot(X - 1, Y + 6, lash, 8, 1)
    else:                                                                                  # tall and round, as the eyes in town are
        q.dot(X, Y - 1, lash, 6, 1); q.dot(X - 1, Y, lash, 8, 1); q.dot(X - 2, Y + 1, lash, 1, 6); q.dot(X + 7, Y + 1, lash, 1, 6); q.dot(X - 1, Y + 7, lash, 8, 1)
        for i, c in enumerate(('6a3a0c', 'a8641a', 'd8962a', 'f4bc3c', 'ffd860', 'fff0a0')): q.dot(X - 1, Y + 1 + i, c, 8, 1)
        q.dot(X + 1, Y + 1, lash, 4, 5); q.dot(X + 2, Y + 6, lash, 2, 1); (q.dot(X, Y + 1, 'ffffff', 3, 2), q.dot(X, Y + 3, 'ffffff', 2, 1)) if q.k > 0 else (q.dot(X + 3, Y + 1, 'ffffff', 3, 2), q.dot(X + 4, Y + 3, 'ffffff', 2, 1)); q.dot(X + 5, Y + 5, 'fff8d8', 1, 1)
        q.dot(X - 3, Y, lash); q.dot(X - 4, Y - 1, lash); q.dot(X - 3, Y + 2, lash)
    q.dot(X, Y - 5 + (mood == 'sad') * 2, '6ab0c8', 6, 1); q.dot(X + 6, Y - 4 + (mood == 'sad'), '6ab0c8', 2, 1)
    q.dot(X - 4, y + 5, 'd85a78', 5, 2); q.dot(X - 3, y + 5, 'ff8c9c', 3, 1)
    if mood == 'munch': q.dot(x + 12, y + 12, '2c5a78', 7, 2); q.dot(x + 13, y + 13, 'e85e70', 4, 1)
    elif mood == 'sad': q.dot(x + 13, y + 13, '2c5a78', 5, 1); q.dot(x + 12, y + 14, '2c5a78'); q.dot(x + 18, y + 14, '2c5a78')
    else: q.dot(x + 10, y + 11, '2c5a78'); q.dot(x + 11, y + 12, '2c5a78', 2, 1); q.dot(x + 13, y + 13, '2c5a78', 6, 1); q.dot(x + 19, y + 12, '2c5a78', 2, 1)


def make_ink():
    sam = rider()
    for side in (1, -1):
        for f in range(8): ink(side, f'_run-{f}', f / 8, f, sam=sam)
        for f in range(6): ink(side, f'-{f}', f / 6, sam=sam)
        for mood in ('calm', 'glad', 'sad', 'munch', 'sneeze'): ink(side, '_' + mood, 0, mood=mood, sam=sam)


def prints():
    """What his hooves leave on the water: ink that does not dissolve, and the small crown of foam of the step itself."""
    for f in range(4):
        kit.begin(22, 14); at(0, 0); k = 1 - f * .16
        for d in (-1, 1):
            half = E(11 + d * 3.6, 7, 3.4 * k + .4, 4.6 * k + .3) - Q(10, 0, 2, 14); shape(half, ['04060f', '0a1024', '122046', '1e3a6e', '3a68a4', '7ab8dc'], 2.6 - f * .1, 1.2, 1.2)
        for x, y in ((2, 4 + f % 2), (18, 9 - f % 2), (10, 1)): dot(x, y, '8ccce0', 2, 1)
        kit.keep(f'ink_print-{f}', 11, 7)
    for f in range(5):
        kit.begin(34, 22); at(0, 0); g = 17; r = 5 + f * 2.3; h = (5, 9, 9, 6, 2)[f]
        for i in range(11):
            a = math.pi * i / 10; x, y = 17 + math.cos(a) * r, g - 2 + abs(math.sin(a)) * 1.6; up = h * (.5 + .5 * ((i * 7 + f * 3) % 5) / 4)
            dot(round(x), round(y - up), 'ffffff' if i % 3 else 'c8f0f4', 2, max(1, round(up * (.7 - f * .12)))); dot(round(x), round(y - up - 2 - f), 'dcf6fa')
        for i in range(12): a = math.tau * i / 12; dot(round(17 + math.cos(a) * r * 1.15), round(g + math.sin(a) * r * .36), 'a8dce4' if f < 3 else '78bccc', 2, 1)
        kit.keep(f'ink_splash-{f}', 17, g)


# ---- who swims along beside the boat where the water is clean -----------------------------------------------------------------------------------
DOLPHIN = ['12263e', '1e3c5c', '2f5a80', '4a82a8', '7ab4d0', 'c0e6f0']; PALE = ['5c8098', '86aabc', 'b0ccd6', 'd6e8ec', 'f2fafa', 'ffffff']


def dolphins():
    """One leap in six pictures, nose up to nose down, for both sides; and the shadows of a shoal of small fish."""
    for side, k in (('r', 1), ('l', -1)):
        for f, turn in enumerate((50, 30, 9, -13, -36, -58)):
            kit.begin(64, 60); at(0, 0); a = math.radians(turn); bend = (1.6, 2.4, 3.0, 3.0, 2.4, 1.6)[f]

            def on(x, y, *r):                                                                  # nose to the front; the back is a bow over the leap
                y += bend * (x / 14) ** 2; X, Y = x * math.cos(a) + y * math.sin(a), -x * math.sin(a) + y * math.cos(a); return (32 + k * X, 30 + Y, *r)
            shape(P(on(-18, .5), on(-27, -5.5), on(-24, 1), on(-28, 6.5), on(-19, 2.4)), DOLPHIN, 2.3, 1.0, 1.0)            # flukes
            shape(P(on(-4, -5), on(-9, -14), on(-7.5, -14.4), on(4, -6)), DOLPHIN, 2.7, 1.0, 1.0)                            # the fin on the back
            shape(run(on(-20, 1, 1.6), on(-11, .4, 3.6), on(0, 0, 6.6), on(9, 0, 6.0), on(15, .6, 4.2), n=18), DOLPHIN, 2.9, 1.5, 2.0)
            shape(run(on(-13, 3.0, 1.0), on(-2, 4.2, 2.5), on(8, 4.0, 2.5), on(15, 3.0, 1.5), n=14), PALE, 2.9, .6, 1.0)     # the pale side
            shape(run(on(15, 1.4, 2.6), on(19, 2.2, 1.7), on(23.4, 2.4, 1.1), n=8), DOLPHIN, 3.2, .8, .9)
            shape(P(on(5, 4), on(0, 11.4), on(-2.4, 11.0), on(0, 3.6)), DOLPHIN, 2.4, .9, .9)                                # a hand
            x, y = on(14, -.6)[:2]; dot(round(x), round(y), '0a1020', 2, 2); dot(round(x), round(y) - 1, 'ffffff')
            x, y = on(18.6, 3.2)[:2]; dot(round(x) - 1, round(y), '1e3c5c', 3, 1)                                              # it smiles
            kit.keep(f'dolphin_{side}-{f}', 32, 30)
    for f in range(4):
        kit.begin(66, 34); at(0, 0)
        for i, (x, y, z) in enumerate(((14, 8, 1), (26, 5, .8), (22, 15, 1), (38, 11, 1), (34, 20, .9), (48, 16, .8), (12, 20, .8), (46, 26, .7))):
            w = math.sin(math.tau * f / 4 + i * 1.3) * 1.3
            for q in (E(x, y, 5 * z, 1.9 * z), P((x - 4 * z, y), (x - 8.6 * z, y - 2.4 * z + w), (x - 8.6 * z, y + 2.4 * z + w))): shape(q, ['0c2440'] * 6, 2.0, 0, 0)
        kit.keep(f'dolphin_shoal-{f}', 32, 16)
    for f in range(4):                                                                        # the water round somebody who looks out of it
        kit.begin(44, 16); at(0, 0)
        for i in range(46):
            a = math.tau * i / 46; w = 1 + .07 * math.sin(a * 3 + math.tau * f / 4)
            if (i + f * 3) % 11 > 1: dot(round(22 + math.cos(a) * 17 * w), round(8 + math.sin(a) * 5 * w), 'f4ffff' if math.sin(a) > -.2 else 'a8dce4', 2, 1)
            if (i * 5 + f) % 7 == 0: dot(round(22 + math.cos(a) * 20), round(8 + math.sin(a) * 6.6), '78c4cc', 2, 1)
        kit.keep(f'dolphin_ring-{f}', 22, 8)


def dust():
    """A wall that nobody has wiped for years, except in one place: two blades that cross and two rings for two fingers."""
    W, H, Z = 30, 26, 6; cut = Image.new('L', (W * Z, H * Z), 0); d = ImageDraw.Draw(cut)
    for s in (-1, 1):
        d.line([(15 * Z - s * 5 * Z, 3 * Z), (15 * Z + s * 3 * Z, 17 * Z)], fill=255, width=int(2.2 * Z))
        x, y = (15 + s * 4.4) * Z, 19.6 * Z; d.ellipse([x - 3.7 * Z, y - 3.6 * Z, x + 3.7 * Z, y + 3.6 * Z], outline=255, width=int(1.7 * Z))
    cut = cut.resize((W, H), Image.BOX); kit.begin(W, H); q = kit.im.load()
    for y in range(H):
        for x in range(W):
            far = ((x - 14.5) / 14.4) ** 2 + ((y - 12.5) / 12.6) ** 2 + .13 * math.sin(x * .9 + y * .7) + .08 * math.sin(x * 1.7 - y * 1.1)
            if cut.getpixel((x, y)) > 116: q[x, y] = (22, 12, 10, 120) if cut.getpixel((x, max(0, y - 1))) <= 116 else (22, 12, 10, 64)
            elif far < .60: q[x, y] = (214, 198, 172, 118 if (x * 7 + y * 13) % 11 else 150)
            elif far < .92 and (x + y) % 2 == 0: q[x, y] = (214, 198, 172, 96)
    kit.keep('wall_dust', W / 2, H / 2)


# ---- the crew of the tax office that floats, and who tells lies on the beach ---------------------------------------------------------------------
BLACK = ['0e0a14', '1a1424', '2a2236', '3e344c', '5c5070', '9084a8']


def hands(looks, near, far, sink=0, mood=None):
    """Somebody of the town's kind with both hands where they are wanted."""
    kept = folk.WORK, folk.FAR, folk.SINKS
    folk.WORK, folk.FAR, folk.SINKS = (near,) + folk.WORK[1:], (far,) + folk.FAR[1:], (sink,) + folk.SINKS[1:]
    try: return people(looks, mood)['_work-0']
    finally: folk.WORK, folk.FAR, folk.SINKS = kept


def stage(im, wide, high, ox, oy=None):
    """A larger sheet with the figure on it; returns where its corner lies."""
    oy = high - 46 if oy is None else oy; kit.begin(wide, high); at(0, 0); kit.im.alpha_composite(im, (ox, oy)); kit.d = kit.ImageDraw.Draw(kit.im); return ox, oy


def fist(x, y, skin): shape(E(x, y, 2.3, 2.3), SKIN[skin], 3.6)


def tricorn(x, y, sway=0):
    """Black felt with a gold edge, and a red quill where others wear a feather."""
    spine = [(x + 8 - 9 * u - 5 * u * u - sway * u, y + 7 - 21 * u + 4 * u * u) for u in (i / 24 for i in range(25))]
    vane = set().union(*(E(a, e, r, r) for i, (a, e) in enumerate(spine) for r in (.6 + 3.5 * math.sin(math.pi * min(1, i / 24 * 1.02) ** .8),) if i > 2)); shape(vane, CORAL, 3.3, .9, .9, lambda a, e: .8 if (a + e) % 4 == 0 else -.5 if (a + e) % 4 == 2 else 0); [dot(round(a), round(e), 'fff0e0') for a, e in spine]
    shape(E(x + 16, y + 8, 8.6, 7) - Q(0, y + 12, 80, 20), BLACK, 3.2, 1.4, 1.2)
    brim = P((x - 1, y + 13), (x + 3, y + 5), (x + 10, y + 6), (x + 16, y + 9), (x + 23, y + 5), (x + 30, y + 4), (x + 33, y + 12), (x + 24, y + 15), (x + 16, y + 13), (x + 8, y + 16)); shape(brim, BLACK, 2.8, 1.5, 1.0)
    [dot(a, e, 'f4c454' if a < x + 18 else 'c98f30') for a, e in sorted(brim) if (a, e - 1) not in brim]
    shape(E(x + 16, y + 9.5, 2.6, 2.6), 'c82c3c', 3.6); dot(x + 15, y + 9, 'ffd8d0', 1, 1); dot(x + 17, y + 10, 'ffd8d0', 1, 1)


def bill(x, y, long, t, stamp=True):
    """A long bill that the wind takes along, with its rows of figures and a red stamp."""
    for j in range(long):
        u = j / long; a = x + 2.4 * math.sin(t * math.tau - u * 4.4) * u + u * 1.5; e = y + j; curl = j > long - 4
        for i in range(11):
            c = 'fff8e6' if i < 7 else 'ece0c8'
            if i in (0, 10): c = 'd8c8ac'
            if curl: c = ('e4d4b4', 'c8b490', 'a89070', 'e4d4b4')[(j - long) % 4]
            elif j in (0, 1): c = 'c8b490'
            elif j % 3 == 0 and 1 < i < 9 and (i * 5 + j) % 7: c = '8a7a8c' if i < 6 else 'c03a48'
            dot(round(a) + i - 5, e, c)
    if stamp:
        j = int(long * .62); u = j / long; a = round(x + 2.4 * math.sin(t * math.tau - u * 4.4) * u + u * 1.5); [dot(a - 3 + i, y + j + q, 'd8283c') for q in range(5) for i in range(8) if q in (0, 4) or i in (0, 7) or (i + q) % 2]


def margo():
    for f in range(4):
        t = f / 4; b_ = (0, -1, 0, 0)[f]; im = hands({**MARGO, 'cape': MARGO['cape']}, (30, 17 + b_), (25, 37), 0); ox, oy = stage(im, 56, 66, 6); tricorn(ox - 1, oy + 2 + b_ * 0, (0, 1, 2, 1)[f]); bill(ox + 33, oy + 14 + b_, 34, t); fist(ox + 30, oy + 17 + b_, 1); kit.keep(f'margo-{f}', ox + 17, 64)
    for tag, near, far, mood in (('', (9, 37), (25, 37), None), ('_glad', (9, 37), (28, 26), 'glad'), ('_calm', (9, 37), (25, 37), 'calm')):
        im = hands(MARGO, near, far, 0, mood); ox, oy = stage(im, 56, 66, 6); tricorn(ox - 1, oy + 2); kit.keep('margo' + (tag or '_face'), ox + 17, 64)


def squeeze(x, y, wide, sink):
    """An accordion as wide as it is just now: two boards of red wood, and the folds between them."""
    n = max(4, int(wide / 2.6)); left, right = x - wide / 2, x + wide / 2
    for i in range(int(left) + 4, int(right) - 3): k = (i - int(left)) % 3; hump = 1 if abs(i - x) < wide * .28 else 0; [dot(i, y - 6 - hump + j, ('fff0d0', 'e0503c', '8a2434')[k] if 0 < j < 12 + hump * 2 else 'c98f30') for j in range(13 + hump * 2)]
    for X, c in ((left, 3.5), (right - 4, 2.8)): shape(Q(round(X), y - 7, 5, 15), 'a83440', c, 1.2, .8); dot(round(X), y - 7, 'f4c454', 5, 1); dot(round(X), y + 7, 'b07c30', 5, 1); [dot(round(X) + 1 + (j % 2) * 2, y - 5 + j * 2, 'fffaf0') for j in range(6)]


def ditto():
    for f in range(4):
        w = (14, 20, 26, 20)[f]; b_ = (0, -1, 0, -1)[f]; im = hands(DITTO, (17 - w // 2, 33), (17 + w // 2, 33), b_, 'glad' if f == 2 else None); ox, oy = stage(im, 52, 54, 9); squeeze(ox + 17, oy + 36 + b_, w, 0); chin = im.crop((11, 24, 27, 33 + b_)); kit.im.alpha_composite(chin, (ox + 11, oy + 24)); fist(ox + 17 - w // 2 + 1, oy + 36 + b_, 2); fist(ox + 17 + w // 2 - 1, oy + 36 + b_, 2); kit.keep(f'ditto-{f}', ox + 17, 52)
    for tag, mood in (('_face', None), ('_calm', 'calm'), ('_glad', 'glad')):
        im = hands(DITTO, (9, 36), (25, 36), 0, mood); ox, oy = stage(im, 52, 54, 9); kit.keep('ditto' + tag, ox + 17, 52)


def quill(x, y):
    shape(P((x, y), (x - 6, y - 9), (x - 9, y - 11), (x - 8, y - 6), (x - 2, y + 1)), 'f0e8f4', 3.5, .8, .8, lambda a, e: -.7 if (a + e) % 3 == 0 else .2); [dot(x + 3 - i, y + 3 - i, 'c98f30') for i in range(3)]


def drum(x, y):
    shape(Q(x - 8, y, 17, 10) | E(x, y + 10, 8.4, 2.8), 'b83440', 3.2, 1.6, .5); [dot(x - 7 + i, y + 2 + abs((i % 6) - 3) * 2, 'ffe0a0') for i in range(15)]; shape(E(x, y + 10, 8.6, 2.8) - E(x, y + 8.6, 8.6, 2.8), GOLD, 3.0)
    shape(E(x, y, 8.6, 3.0), GOLD, 3.4); shape(E(x, y - .4, 7.2, 2.1), 'f8ecd4', 3.8)


def carry():
    for f in range(4):
        a, e = ((26, 21), (21, 26), (26, 21), (21, 26))[f]; b_ = (0, 1, 0, 1)[f]; im = hands(CARRY, (9, a + 8), (27, e + 8), 0); ox, oy = stage(im, 52, 54, 9); X, Y = ox + 18, oy + 35; quill(ox + 25, oy + 17); drum(X, Y); [dot(ox + 12 + i, oy + 29 + i // 2, '2c2440', 1, 2) for i in range(5)]
        for hx_, hy_, tip in ((9, a + 8, -2), (27, e + 8, 3)):                                 # one stick on the skin, the other in the air
            gx, gy = (X + tip, Y - 1) if hy_ > 31 else (X + tip * 2.6, Y - 12); [dot(round(ox + hx_ + (gx - ox - hx_) * i / 11), round(oy + hy_ + (gy - oy - hy_) * i / 11), '8a5230') for i in range(12)]; dot(round(gx) - 1, round(gy) - 1, 'fff6e0', 2, 2); fist(ox + hx_, oy + hy_, 0)
        kit.keep(f'carry-{f}', ox + 17, 52)
    for tag, mood in (('_face', None), ('_calm', 'calm'), ('_glad', 'glad')):                 # with the ledger that never adds up
        im = hands(CARRY, (14, 35), (25, 34), 0, mood); ox, oy = stage(im, 52, 54, 9); quill(ox + 25, oy + 17); shape(P((ox + 11, oy + 30), (ox + 19, oy + 32), (ox + 19, oy + 41), (ox + 11, oy + 39)), 'f4e8d0', 3.8, .6, .4); shape(P((ox + 19, oy + 32), (ox + 27, oy + 30), (ox + 27, oy + 39), (ox + 19, oy + 41)), 'f4e8d0', 3.2, .6, .4)
        for i in range(3): dot(ox + 13, oy + 33 + i * 2, '9a8a98', 4, 1); dot(ox + 21, oy + 33 + i * 2, 'c03a48', 4, 1)
        dot(ox + 11, oy + 40, '8a2438', 8, 1); dot(ox + 19, oy + 41, '6a1828', 8, 1); fist(ox + 12, oy + 37, 0); fist(ox + 27, oy + 36, 0); kit.keep('carry' + tag, ox + 17, 52)


def tully():
    for f in range(2): stage(people(TULLY)[f'-{f}'] if not f else hands(TULLY, (10, 36), (24, 36), -1), 52, 56, 9); kit.keep(f'tully-{f}', 26, 54)
    for f in range(4):                                                                        # "it was this long": every time a little longer
        w = (8, 14, 20, 25)[f]; b_ = (0, 0, -1, -1)[f]; im = hands(TULLY, (max(2, 17 - w // 2 - 2), 30), (min(31, 17 + w // 2 + 2), 30), b_, 'glad' if f > 1 else None); ox, oy = stage(im, 62, 56, 14)
        if f == 3: fist(ox + 1, oy + 29, 2); fist(ox + 33, oy + 29, 2)
        kit.keep(f'tully_tell-{f}', ox + 17, 54)
    for tag, mood in (('_calm', 'calm'), ('_glad', 'glad')): stage(people(TULLY, mood)['-0'], 52, 56, 9); kit.keep('tully' + tag, 26, 54)


def soft(top):
    """What was drawn in the colour of a shadow becomes one."""
    q = kit.im.load()
    for y in range(top, kit.im.height):
        for x in range(kit.im.width):
            if q[x, y][:3] == (28, 16, 20): q[x, y] = (28, 16, 20, 92)


def beach():
    """Where Tully sits all day: a boat that has not been in the water since the last story about it, a rod, and a bucket with one fish that is not the big one."""
    kit.begin(100, 52); at(0, 0); [dot(x, y, '1c1014', 1, 1) for y in range(41, 50) for x in range(4, 99) if ((x - 51) / 47) ** 2 + ((y - 44.6) / 4.6) ** 2 < 1]      # keel up, three planks deep, patched twice
    hull = P((4, 44), (6, 32), (14, 20), (28, 12), (46, 9), (66, 11), (80, 19), (88, 32), (90, 44)); shape(hull, 'a8584a', 2.7, 1.0, 1.7, lambda a, e: -.9 if (e - round(3.4 * math.sin(math.pi * (a - 4) / 86) * -1)) % 8 == 0 else .25 if noise_(a, e) else 0)
    shape(P((4, 44), (5, 37), (89, 37), (90, 44)), '2f8f8c', 2.8, 1.0, .8, lambda a, e: -.6 if e == 43 else 0); shape(P((10, 21), (26, 11), (46, 7), (66, 9), (82, 18), (80, 21), (64, 13), (46, 11), (28, 14), (14, 23)), 'e8c890', 3.0, .8, 1.4)
    for x, y, c, d in ((24, 23, 'f4d8b0', 'c88c5c'), (62, 21, 'f0a0a0', 'b85c64')):
        shape(Q(x, y, 13, 11), c, 3.2, .7, .7); [dot(x + 1 + i * 3, y + e, d) for i in range(4) for e in (0, 10)]; [dot(x + a, y + 2 + i * 3, d) for i in range(3) for a in (0, 12)]
    [dot(x, y, 'ffffff') for x, y in ((30, 27), (31, 28), (32, 29), (32, 27), (30, 29))]        # a cross of two stitches on the first patch
    [dot(8 + i, 45, '000000', 1, 1) for i in range(0)]; soft(41); kit.keep('tully_boat', 46, 45)
    for f in range(2):                                                                        # a tin bucket; the fish in it waves
        kit.begin(26, 30); at(0, 0); shape(P((5, 11), (21, 11), (19, 27), (7, 27)), '8ca4b4', 3.0, 1.6, .5, lambda a, e: -.8 if e in (16, 23) else 0); shape(E(13, 11, 8.4, 2.8), 'b8ccd4', 3.6, .8, .5); shape(E(13, 11, 6.6, 1.9), '3a88a4', 3.0, .6, .4)
        t = 1 if f else -1; shape(P((13, 11), (12 + t, 5), (8 + t * 2, 1), (13 + t, 3), (18 + t * 2, 1), (15 + t, 5), (15, 11)), 'f0a048', 3.4, .9, .5); dot(11, 11, 'c8f0f4', 5, 1); kit.keep(f'tully_bucket-{f}', 13, 27)
    kit.begin(46, 60); at(0, 0); shape(run((6, 57, 1.1), (14, 34, 1.0), (24, 14, .8), (34, 4, .6), n=30), '9a6a3c', 3.4, .7, .7); [dot(round(34 + i * .22), 4 + i, 'e8f0f4') for i in range(0, 44)]; shape(E(43.6, 49, 2, 2.4), 'e85040', 3.4, .8, .8); dot(43, 50, 'fff6e0', 2, 1); shape(E(7, 57, 5, 1.8), 'd8b070', 2.6, .8, .4); kit.keep('tully_rod', 7, 58)


def noise_(a, e): return (a * 7 + e * 13 + (a * e) % 5) % 11 == 0


def samut():
    for f in range(4): stage(hands(SEATS, (9, 36), (25, 36), (0, 0, -1, -1)[f]) if f != 1 else people(SEATS, 'calm')['-0'], 46, 52, 6); kit.keep(f'sam-{f}', 23, 50)
    for f in range(2): stage(hands(SEATS, (10, 36), ((30, 19), (31, 23))[f], -f, 'glad'), 46, 52, 6); kit.keep(f'sam_wave-{f}', 23, 50)
    for tag, mood in (('_calm', 'calm'), ('_glad', 'glad')): stage(people(SEATS, mood)['-0'], 46, 52, 6); kit.keep('sam' + tag, 23, 50)


ALL = {'ink': make_ink, 'prints': prints, 'dolphins': dolphins, 'margo': margo, 'ditto': ditto, 'carry': carry, 'tully': tully, 'beach': beach, 'dust': dust, 'samut': samut}


def look(names, path, z=3):
    kit.parts.clear(); [ALL[n]() for n in names]; items = [(n, p[0]) for n, p in kit.parts.items()]; w = max(i.width for _, i in items); h = max(i.height for _, i in items); per = max(1, 1900 // (w * z))
    out = Image.new('RGBA', (per * w * z, h * z * math.ceil(len(items) / per)), '#3a7a9c')
    for i, (n, im) in enumerate(items): out.alpha_composite(im.resize((im.width * z, im.height * z), 0), (i % per * w * z, i // per * h * z))
    out.save(path); print(path, out.size, len(items))


ON_LAND = ['tully', 'beach', 'dust']


def pack():
    """The sea's own people go onto the sheet that is read when the boat sails; Tully lives at the beach and has a sheet the game keeps."""
    import longblue
    for file, names, size in (('LongBlueFolk', [n for n in ALL if n not in ON_LAND], 1024), ('LongBlueBeach', ON_LAND, 512)):
        kit.parts.clear(); kit.lamps.clear(); [ALL[n]() for n in names]; longblue.pack(longblue.crop(kit.parts), file, size)


if __name__ == '__main__':
    if 'pack' in sys.argv: pack(); sys.exit()
    names = [a for a in sys.argv[1:] if a in ALL] or list(ALL); look(names, os.path.join(os.environ.get('S', tempfile.gettempdir()), 'r7c', 'folk_look.png'))
