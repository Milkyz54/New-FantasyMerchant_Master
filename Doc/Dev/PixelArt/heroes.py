"""The heroes, large: head and shoulders of the six who can be drawn, of Zincrae, and of the merchant in travelling clothes (one picture
for every haircut, in numbered colours like the wedding couple). Same people, brushes and size as couple.py. Two poses side by side:

    eyes open | eyes shut

    python3 heroes.py [HR001 HR002 HR003 HR004 HR005 HR006 zincrae trip]"""
import math, os, sys
from multiprocessing import Pool
from PIL import Image
import couple, folk, hands, kit, merchant, seer
from couple import GEM, GOLD, K, LACE, LOW, MH, MW, OX, OY, PEARL, SH, SHEET, SW, Body, Head, Look, coded, curve, ease, face, hand, head, lock, reach
from forge import Fine, Light, folds, hide, plates, strands, weave
from kit import mix

DEST = os.path.join(kit.OUT, 'Heroes')
tones = folk.tones
STEEL = '232a3c 465268 7888a0 aebcca dfe9ef ffffff'.split(); IRON = '16141e 2c2a38 4a4858 706e80 a0a0b0 dcdce4'.split(); BONE = '5c4434 96785a ccb088 ecdcb4 fcf4d8 ffffff'.split(); LEATHER = tones('7a4326'); WOOD = '2a1410 4c2a1a 7a4526 a86a38 d29a58 f4cc8c'.split()
CHAR = '0c0a14 1a1826 2c2a3c 444256 66647c 9896ac'.split(); ORB = '0e4a5c 1c8494 3cc0bc 86ecd4 d4fff0 ffffff'.split(); LINEN = 'a08c78 c4b098 e2d2b8 f4ead6 fffaee ffffff'.split(); EMBER = '6a1410 b02c14 ec6420 fca438 ffe07c fffbe0'.split()
DAY = Light(rim='ffd49a', side=(.86, -.30), strength=1.0, key=.84, amb=.36, brush=.035)


# ---- pieces of clothing ----------------------------------------------------------------------------------------------------------------
def cape(g, ramp, wide=1.0, z=-14, foot=224):
    g.g(z, soft=8, flat=.4, gain=.8, tex=folds(.9, 90, 9, 60, 3)).slab(ramp, [(82 - 34 * wide, 112), (70, 101), (94, 101), (82 + 30 * wide, 112), (82 + 48 * wide, foot), (82 - 54 * wide, foot)], rise=6, wide=12)


def trunk(g, ramp, tex=None, z=0): g.g(z, soft=7, flat=.5, tex=tex or folds(.5, 86, 7, 40, 2), gain=.84).slab(ramp, [(62, 105), (73, 100), (92, 100), (102, 105), (108, 122), (103, 148), (112, 224), (51, 224), (60, 148), (56, 122)], rise=6, wide=15)


def neck(f, q, h):
    X, Y, _ = h.at(-7, 18); f.lump(z=-14, flat=.7, soft=3, lit=.35).limb(q.skin, (X, Y, 8.6), (OX + 82, OY + 104, 9.4))


def band(g, z, pts, ramp=GOLD, r=1.2, gloss=.7): g.g(z, gloss=gloss, flat=.7).limb(ramp, *curve(*[(x, y, r) for x, y in pts]))


def breastplate(g, metal, trim=GOLD, jewel=None):
    g.g(5, soft=5, flat=.7, gloss=.75, gain=.9).slab(metal, [(63, 108), (73, 103), (82, 106), (92, 103), (102, 108), (106, 124), (99, 141), (82, 148), (65, 141), (58, 124)], rise=6, wide=17, belly=3)
    [g.g(9.4, soft=4, flat=.6, gloss=.6).ball(metal, x, 121, 11, 10) for x in (72, 94)]; g.g(13, gloss=.8, flat=.6).limb(metal, (83, 107, 1.6), (84, 124, 2.0), (83, 146, 1.4))
    band(g, 15, [(63, 108.6), (73, 104), (83, 107.4), (93, 104), (102, 108.6)], trim, 1.7); band(g, 15, [(59.4, 126), (66, 140), (83, 147), (99, 140), (105.6, 126)], trim, 1.5)
    if jewel: g.g(18, gloss=.8).ball(trim, 83.4, 113, 4.0); g.g(21, gloss=1.7).ball(jewel, 83.4, 112.8, 2.7)


def tassets(g, metal, cloth, trim=GOLD):
    g.g(3, tex=folds(.8, 90, 6, 40, 5), flat=.5).slab(cloth, [(62, 146), (104, 146), (114, 224), (50, 224)], rise=4, wide=10)
    for r in range(3):
        for i, x in enumerate((60, 71, 95, 106)): g.g(8 + r * -.8, gloss=.6, flat=.6).slab(metal, [(x - 6, 148 + r * 9), (x + 6, 148 + r * 9), (x + 7 + (x > 82) * 2, 158 + r * 9), (x, 161 + r * 9), (x - 7 - (x < 82) * 2, 158 + r * 9)], rise=2)
    g.g(13, tex=hide(.4, 6, 9), flat=.7).limb(LEATHER, *curve((61, 147, 3.8), (82, 152, 4.2), (104, 147, 3.8))); g.g(17, gloss=.9).slab(trim, [(77, 147), (90, 147), (90, 157), (77, 157)], rise=2); g.g(19).slab(LEATHER, [(80, 150), (87, 150), (87, 154), (80, 154)], rise=.6)


def shoulder(g, metal, x, y, side, z, trim=GOLD, spike=False, big=1.0):
    """Three plates over one another, each edged with gold."""
    for i in range(3):
        a, e, r = x + side * i * 3.4 * big, y + i * 7.4 * big, (15.4 - i * 2.2) * big; g.g(z - i * 2.6, gloss=.8, flat=.72, soft=2, gain=.92).ball(metal, a, e, r, r * .74, a=side * 16)
        band(g, z - i * 2.6 + 9.6, [(a - r * .92, e + r * .22), (a - r * .5, e + r * .58), (a, e + r * .68), (a + r * .5, e + r * .58), (a + r * .92, e + r * .22)], trim, 1.05)
    g.g(z + 12, gloss=.9).ball(trim, x, y - 1, 2.4 * big)
    if spike: g.g(z + 6, gloss=.6).limb(BONE, (x + side * 4, y - 9, 4.4), (x + side * 11, y - 18, 3), (x + side * 14, y - 27, .5))


def arm(g, ramp, a, wrist, z, r=(9.4, 7.6, 5.8), up=(31, 29), cuff=None, tex=None):
    """A sleeve from the shoulder over the elbow to the wrist; the cuff can be a bracer of metal or leather."""
    e = reach(a, wrist, *up); g.g(z, soft=4, flat=.72, gain=.84, tex=tex or folds(.4, 40, 5, 12, 6)).limb(ramp, *curve((*a, r[0]), (*e, r[1]), (*wrist, r[2])))
    if cuff:
        m = lambda t: (e[0] + (wrist[0] - e[0]) * t, e[1] + (wrist[1] - e[1]) * t); g.g(z + 2.2, flat=.8, gloss=.6 if cuff is STEEL or cuff is IRON else .15).limb(cuff, (*m(.34), r[1] + .6), (*m(1), r[2] + .8))
        for t in (.34, .98): q = m(t); n = math.dist(e, wrist) or 1; u, v = -(wrist[1] - e[1]) / n, (wrist[0] - e[0]) / n; w = r[1] + (r[2] - r[1]) * t + .8; g.g(z + 5, gloss=.7).limb(GOLD, *[(q[0] + u * k * w, q[1] + v * k * w, .9, 5 * (1 - k * k)) for k in (-1, -.5, 0, .5, 1)])


def fist(g, ramp, x, y, z, lean=-90, size=1.0):
    """Fingers closed round a handle that runs along lean (degrees, -90 is upright), the thumb across them."""
    a = math.radians(lean); u, v = math.cos(a), math.sin(a); p = lambda t, s_: (x + (u * t - v * s_) * size, y + (v * t + u * s_) * size); g.g(z - 5, soft=3, flat=.7, lit=.35).ball(ramp, *p(0, -3.4), 7.0 * size, 6.2 * size, a=lean)
    for i in range(4): t = 5.6 - i * 3.7; w = (2.25, 2.35, 2.2, 1.95)[i] * size; g.g(z + .3 - i * .1, soft=1.2, flat=.8, lit=.35).limb(ramp, (*p(t, -5.6), w * .9, -3), (*p(t + .3, -2.4), w, .8), (*p(t + .2, 1.8), w, .8), (*p(t - .2, 4.8), w * .86, -3))
    g.g(z + 2, soft=1.6, flat=.75, lit=.35).limb(ramp, (*p(2.0, -6.0), 2.5 * size), (*p(7.4, -3.6), 2.3 * size), (*p(8.6, 1.2), 1.8 * size))


def scarf(g, ramp, z=20, tail=((60, 108), (44, 116), (30, 112), (14, 122), (2, 118))):
    for i, (dy, r) in enumerate(((6, 6.4), (1, 6.8), (-4, 5.6))): g.g(z + i, soft=2, flat=.7, tex=folds(.55, 8, 4, 16, i)).limb(ramp, *curve((62 - i, 98 + dy, r - 1), (72, 104 + dy, r), (84, 106 + dy, r), (96, 103 + dy, r - .4), (103, 97 + dy, r - 1.6)))
    if tail:
        for j, (d, w) in enumerate(((0, 6.2), (7, 4.6))): g.g(z - 16 + j, tex=folds(.5, 0, 3.6, 24, j), flat=.6).limb(ramp, *curve(*[(x + j * 2, y + d * (1 + i * .3) + 2 * math.sin(i * 1.7 + j), w * (1 + .16 * i) if i < len(tail) - 1 else 1.4) for i, (x, y) in enumerate(tail)]))


# ---- on the head -----------------------------------------------------------------------------------------------------------------------
def cap(h, ramp, r, ball, front, back, z=1.5, y0=-5, tex=None, gloss=0, f0=-3):
    """A dome over the hair: front and back say how many degrees it reaches down from the crown."""
    g = h.c.lump(z=z, flat=.85, soft=6, tex=tex, gloss=gloss, gain=.86)
    for i in range(14):
        p = 3 + i * 8.5; n = max(1, round(math.sin(math.radians(p)) * 26))
        for j in range(n):
            a = j / n * 360 - 180; edge = front + (back - front) * ease(abs(a) / 130)
            if p <= edge: h.ball(g, ramp, f0 + r * math.sin(math.radians(p)) * math.cos(math.radians(a)), y0 - r * math.cos(math.radians(p)), r * math.sin(math.radians(p)) * math.sin(math.radians(a)), ball)
    return g


def ring_(h, ramp, R, y, r, z=3, tilt=0.0, gloss=.7, f0=-3, tex=None, wave=0, arc=(-180, 181)):
    """A ring round the head at a height; tilt lifts the front."""
    pts = []
    for a in range(*arc, 6): u, v = math.cos(math.radians(a)), math.sin(math.radians(a)); pts.append((f0 + R * u, y - tilt * u + wave * math.sin(math.radians(a * 3)), R * v, r))
    h.tube(h.c.lump(z=z, gloss=gloss, flat=.8, tex=tex), ramp, pts)


def feather(h, f, y, s, ramp, long=46, lean=-1, z=10, tip=None):
    X, Y, Z = h.at(f, y, s); g = h.c; pts = [(X + lean * long * .55 * t ** 1.5, Y - long * t + 6 * t * t) for t in (i / 10 for i in range(11))]
    for i, (x, e) in enumerate(pts[1:], 1):
        w = 7.4 * math.sin(math.pi * min(1, .16 + i / 11.4)) ** .8
        for d in (-1, 1): g.lump(z=Z + z + i * .1, tex=strands(.7, 4, 9, i), flat=.5).limb(tip if tip and i > 7 else ramp, (x, e + 2, 2.0), (x + d * w * .6 + lean * 1, e - 2.4, 2.1), (x + d * w + lean * 2, e - 5.0 + 1.2, .6))
    g.lump(z=Z + z + 4).limb(PEARL, *[(x, e, .8) for x, e in pts])


def horn(h, side, ramp=BONE):
    pts = curve((-2, -15, side * 35, 7.4), (-3, -20, side * 47, 7.0), (-1, -33, side * 55, 5.6), (3, -47, side * 53, 3.8), (6, -59, side * 47, .7), n=7); h.tube(h.c.lump(z=3, tex=plates(.55, 30, 3.4, 90), flat=.85, gloss=.25), ramp, pts)
    h.tube(h.c.lump(z=5, gloss=.8), GOLD, [(-2 + 7.6 * math.cos(t), -16.5 + 7.6 * math.sin(t), side * 40, 1.5) for t in (i / 12 * math.tau for i in range(13))])


# ---- in the hand -----------------------------------------------------------------------------------------------------------------------
def staff(g, x0, y0, x1, y1, z): g.g(z, tex=hide(.5, 4, 14), flat=.9).limb(WOOD, (x0, y0, 2.9), ((x0 + x1) / 2 + .6, (y0 + y1) / 2, 2.7), (x1, y1, 2.9))


def orb(g, x, y, r, ramp, z):
    for i in range(3): a = -1.2 + i * 1.2; g.g(z + (3 if i == 1 else -2), gloss=.6).limb(GOLD, *curve((x + math.sin(a) * 3, y + r + 6, 2.0), (x + math.sin(a) * (r + 3), y + r * .5, 1.9), (x + math.sin(a) * (r + 1.6), y - r * .5, 1.5), (x + math.sin(a) * (r - 3), y - r * .9, .5)))
    g.g(z, gloss=1.9, lit=.7, soft=3).ball(ramp, x, y, r); g.g(z + 1, gloss=.9).ball(GOLD, x, y + r + 6, 3.8, 3.2)


def blade(g, x0, y0, x1, y1, wide, z, metal=STEEL, tip=9):
    """A two-edged blade with a groove; it catches the light on one side."""
    n = math.dist((x0, y0), (x1, y1)); u, v = (x1 - x0) / n, (y1 - y0) / n; p = lambda a, b_: (x0 + u * a - v * b_, y0 + v * a + u * b_)
    g.g(z, gloss=.5).slab(metal[:5], [p(0, -wide), p(n - tip, -wide), p(n, 0), p(0, 0)], rise=1.6, tilt=(0, 0)); g.g(z, gloss=1.1, lit=.6).slab(metal[1:], [p(0, 0), p(n, 0), p(n - tip, wide), p(0, wide)], rise=1.6); g.g(z + 2.2).limb(metal[1:3] * 3, (*p(2, 0), .8), (*p(n * .72, 0), .5))


def grip(g, x0, y0, x1, y1, guard, z, jewel=None):
    """Handle from the pommel to the guard."""
    n = math.dist((x0, y0), (x1, y1)); u, v = (x1 - x0) / n, (y1 - y0) / n; g.g(z, tex=plates(.7, 20, 2.6, math.degrees(math.atan2(v, u))), flat=.9).limb(LEATHER, (x0, y0, 2.6), (x1, y1, 2.6)); g.g(z + 1, gloss=.9).ball(GOLD, x0 - u * 2, y0 - v * 2, 4.2)
    g.g(z + 2, gloss=.9).limb(GOLD, *curve((x1 + v * guard + u * 4, y1 - u * guard + v * 4, 1.6), (x1 + v * guard * .5, y1 - u * guard * .5, 2.7), (x1, y1, 3.4), (x1 - v * guard * .5, y1 + u * guard * .5, 2.7), (x1 - v * guard + u * 4, y1 + u * guard + v * 4, 1.6)))
    if jewel: g.g(z + 6, gloss=1.8).ball(jewel, x1, y1, 2.7)


# ---- the people ------------------------------------------------------------------------------------------------------------------------
def warrior(f, g, q):
    red = tones('a8342e'); cape(g, red, 1.06); trunk(g, tones('9a3a30')); breastplate(g, STEEL, GOLD, EMBER); tassets(g, STEEL, tones('9a3a30')); g.g(12, gloss=.5, flat=.7).limb(STEEL, *curve((69, 101, 4), (83, 106, 4.6), (97, 101, 4)))
    arm(g, tones('9a3a30'), (103, 114), (126, 138), 2, cuff=LEATHER); shoulder(g, STEEL, 105, 111, 1, 6, spike=True); grip(g, 121, 154, 131, 119, 15, 46, EMBER); blade(g, 131, 119, 156, 14, 8.6, 45); fist(g, LEATHER, 126, 137, 50, -74)
    e = (66, 146); arm(g, tones('9a3a30'), (58, 116), e, 20, cuff=LEATHER, up=(27, 27)); fist(g, LEATHER, 71, 147, 40, -30); shoulder(g, STEEL, 57, 112, -1, 26, spike=True)


def archer(f, g, q):
    green, dark = tones('3f7a42'), tones('2f6038'); cape(g, dark, .92); trunk(g, green); g.g(6, soft=4, flat=.6, tex=hide(.5, 6, 11)).slab(tones('8a5630'), [(65, 112), (80, 118), (96, 112), (101, 126), (97, 146), (66, 146), (62, 126)], rise=4, wide=12)
    for i in range(4): y = 121 + i * 6; band(g, 14, [(77, y), (88, y + 4)], LINEN, .8, .1); band(g, 14, [(88, y), (77, y + 4)], LINEN, .8, .1)
    g.g(8, flat=.6, tex=folds(.7, 10, 4, 14)).limb(green, *curve((66, 101, 5), (82, 108, 6), (98, 101, 5))); g.g(16, tex=hide(.4, 6, 9), flat=.7).limb(LEATHER, (62, 107, 2.8), (82, 126, 3.0), (101, 146, 2.8)); g.g(19, gloss=.9).ball(GOLD, 82, 126, 3.2)
    g.g(13, tex=hide(.4, 6, 9), flat=.7).limb(LEATHER, *curve((61, 147, 3.8), (82, 151, 4.2), (103, 147, 3.8))); g.g(17, gloss=.9).ball(GOLD, 84, 151, 4)
    for i in range(4):                                                     # arrows over the near shoulder
        x, y = 40 - i * 4.4, 74 - (i % 2) * 6 + i * 2; g.g(-22 + i, flat=.8).limb(WOOD, (54 - i * 2, 118, 1), (x, y, 1)); [g.g(-20 + i, flat=.4, tex=strands(.6, 3, 7, i)).limb((LINEN, tones('c8463c'))[i % 2], (x + 2.4 + d * .4, y + 11, 1.4), (x + .8 + d * 4, y + 5, 2.0), (x + d * 3.8 - .6, y - 4, .8)) for d in (-1, 1)]
    g.g(-19, tex=hide(.5, 6, 12), flat=.8).limb(LEATHER, (44, 102, 9), (58, 140, 9)); band(g, -8, [(36, 104), (44, 107), (53, 101)], GOLD, 1.8)
    arm(g, green, (102, 114), (127, 132), 2, cuff=LEATHER); bow_ = curve((146, 20, 1.2), (150, 32, 2.6), (142, 56, 3.8), (133, 92, 3.8), (132, 128, 4.2), (138, 158, 3.8), (152, 186, 3)); f.lump(z=26, tex=hide(.5, 4, 16), flat=.9, gloss=.3).limb(WOOD, *[(x + OX, y + OY, r) for x, y, r in bow_]); f.lump(z=24).limb(LINEN, (146 + OX, 20 + OY, .55), (152 + OX, 186 + OY, .55))
    for y in (118, 138): f.lump(z=29, gloss=.8).limb(GOLD, (128 + OX, y + OY, 1.4), (138 + OX, y + OY - 1, 1.4))
    fist(g, tones('7a4326'), 132, 128, 52); arm(g, green, (60, 115), (72, 144), 20, cuff=LEATHER, up=(27, 27)); hand(g, q.skin, 76, 143, -20, z=38, bend=.6); g.g(26, soft=3, flat=.7, tex=folds(.7, 80, 5, 16)).ball(dark, 60, 112, 13, 11)


def braid(h, q, side=-1):
    """Over the near shoulder and down, wound three ways, tied with a ribbon."""
    f = h.c; X, Y = OX + 52, OY + 92
    for i in range(9): r = 7.4 - i * .42; d = 1 if i % 2 else -1; x = X - 3 * math.sin(i * .35) + d * 2.4; y = Y + i * 7.4; f.lump(z=26 + i % 2, tex=strands(1.1, 4, 14, i, .4), flat=.8).limb(q.hair, (x + d * 3.4, y - 5, r * .5), (x, y, r), (x - d * 4.6, y + 6.4, r * .55))
    y = Y + 66; f.lump(z=30, gloss=.4).limb(tones('c8463c'), (X - 6, y, 2.6), (X + 4, y + 1, 2.6)); [f.lump(z=27, tex=strands(1.1, 4, 14, i, .4), flat=.8).limb(q.hair, (X - 1, y + 3, 3.4), (X - 3 + i * 3, y + 10, 3.4), (X - 5 + i * 5, y + 19, .6)) for i in range(3)]


def robe(g, main, lining, trim=GOLD):
    trunk(g, main, folds(.7, 88, 6, 60, 4)); g.g(8, flat=.6, tex=folds(.5, 90, 5, 40)).slab(lining, [(77, 104), (91, 104), (94, 224), (74, 224)], rise=1.6); [band(g, 14, pts, trim, 1.6) for pts in ([(76, 104), (76, 130), (73, 170)], [(92, 104), (92, 130), (95, 170)])]
    for s_ in (-1, 1): g.g(10, soft=3, flat=.6, tex=folds(.6, 80, 5, 20, s_)).slab(main, [(84 + s_ * 3, 107), (84 + s_ * 13, 100), (84 + s_ * 22, 105), (84 + s_ * 20, 119), (84 + s_ * 9, 117)], rise=3, wide=7); band(g, 17, [(84 + s_ * 3, 108), (84 + s_ * 9, 117), (84 + s_ * 20, 119)], trim, 1.3)
    g.g(13, flat=.7, gloss=.3).limb(trim, *curve((61, 142, 2.6), (83, 147, 3), (105, 142, 2.6)))


def wide_arm(g, main, lining, a, wrist, z, trim=GOLD, up=(29, 28)):
    """A sleeve that opens like a bell."""
    e = reach(a, wrist, *up); g.g(z, soft=5, flat=.7, gain=.84, tex=folds(.42, 60, 6, 24, 3)).limb(main, *curve((*a, 9.4), (*e, 10.4), (wrist[0] - 3, wrist[1] + 3, 12.4))); n = math.dist(e, wrist) or 1; u, v = (wrist[0] - e[0]) / n, (wrist[1] - e[1]) / n
    x, y = wrist[0] + u * 5 - 2, wrist[1] + v * 5 + 3; g.g(z + 3.6, flat=.4).ball(lining, x, y, 5.6, 11.4, a=math.degrees(math.atan2(v, u))); g.g(z + 4, gloss=.7).limb(trim, *[(x + u * 6 * math.cos(t) - v * 12 * math.sin(t), y + v * 6 * math.cos(t) + u * 12 * math.sin(t), 1.2, 1.4) for t in (i / 20 * math.tau for i in range(21))])


def mage(f, g, q):
    main, inner = tones('4a3a9a'), tones('8a5ac8'); cape(g, tones('3a2f7a'), .9); robe(g, main, inner); g.g(20, gloss=.9).ball(GOLD, 84, 112, 4.4); g.g(23, gloss=1.8).ball(ORB, 84, 111.8, 3.0)
    for x, y in ((66, 128), (101, 131), (64, 156), (104, 160), (70, 168)): [g.g(12, gloss=.9).limb(GOLD, (x - a, y - e, .5), (x + a, y + e, .5)) for a, e in ((2.6, 0), (0, 2.6))]
    wide_arm(g, main, inner, (103, 114), (125, 134), 4); staff(g, 140, 224, 131, 44, 44); orb(g, 130, 30, 11, ORB, 44); fist(g, q.skin, 135, 134, 52, -92); wide_arm(g, main, inner, (59, 115), (70, 144), 22, up=(26, 26)); hand(g, q.skin, 77, 145, -32, z=40, bend=.25, spread=.5)


def witch_hat(h):
    cloth, dark = tones('4a3a9a'), tones('3a2f7a')
    for R, y, r in ((33, -21, 4.6), (39, -19.6, 4.2), (45, -18, 3.8), (50.5, -16.4, 3.2)): ring_(h, dark if R > 44 else cloth, R, y, r, 2, 3.5, 0, tex=folds(.4, 0, 5, 20), wave=1.6 * (R - 30) / 20)
    ring_(h, GOLD, 53.4, -15.6, 1.3, 3, 3.5, .7, wave=1.9)
    h.tube(h.c.lump(z=3, tex=folds(.5, 20, 8, 24, 3), flat=.86, soft=4), cloth, curve((-3, -23, 0, 32), (-4, -36, 0, 27), (-7, -48, -1, 20.5), (-12, -59, -3, 14.4), (-20, -68, -5, 9.6), (-31, -73, -8, 6.0), (-42, -70, -10, 3.2), (-47, -63, -11, 1.0)))
    ring_(h, GOLD, 32.6, -26, 3.4, 4, 2, .8); X, Y, Z = h.at(*h.on(-8, -24, 36)); h.c.lump(z=Z + 8, gloss=.9).ball(GOLD, X, Y, 6.2); h.c.lump(z=Z + 12, gloss=1.8).ball(ORB, X, Y - .4, 4.2)


def paladin(f, g, q):
    white, blue = tones('ece8e0'), tones('3a63ae'); cape(g, white, 1.06); trunk(g, blue); breastplate(g, STEEL, GOLD, GEM); tassets(g, STEEL, blue); g.g(12, gloss=.6, flat=.7).limb(STEEL, *curve((68, 100, 4.6), (83, 106, 5), (98, 100, 4.6)))
    arm(g, blue, (104, 114), (118, 142), 2, cuff=STEEL, up=(27, 27)); shoulder(g, STEEL, 106, 111, 1, 8, big=1.08)
    edge = [(94, 116), (122, 107), (150, 116), (149, 142), (140, 162), (122, 178), (104, 162), (95, 142)]; inner = [(122 + (x - 122) * .84, 140 + (y - 140) * .84) for x, y in edge]         # the shield, a sun on blue
    g.g(34, gloss=.9, soft=2).slab(GOLD, edge, rise=3.4, wide=6); g.g(37.4, gloss=.35, flat=.7).slab(blue, inner, rise=2, wide=22, belly=5); [g.g(46, gloss=.8).limb(GOLD, (122, 138, 2.4), (122 + math.cos(a) * (21 if i % 2 == 0 else 13), 138 + math.sin(a) * (24 if i % 2 == 0 else 14), .8)) for i in range(12) for a in (i * math.tau / 12 - math.pi / 2,)]; g.g(50, gloss=.9).ball(GOLD, 122, 138, 7.4); g.g(55, gloss=1.7).ball(GEM, 122, 137.8, 4.2)
    arm(g, blue, (59, 116), (70, 142), 20, cuff=STEEL, up=(26, 26)); hand(g, STEEL, 77, 139, -52, z=42, bend=.1, size=1.02, spread=.2); shoulder(g, STEEL, 57, 111, -1, 26, big=1.08)


def circlet(h):
    ring_(h, GOLD, 36.4, -14, 1.9, 4, 1.4); X, Y, Z = h.at(*h.on(0, -15, 38)); g = h.c; g.lump(z=Z + 4, gloss=.9).slab(GOLD, [(X - 7, Y), (X, Y - 9), (X + 7, Y), (X, Y + 6)], rise=2); g.lump(z=Z + 8, gloss=1.8).ball(ORB, X, Y - 1, 3.6, 4.2)


def assassin(f, g, q):
    dark, red = tones('3a3446'), tones('a83040'); cape(g, CHAR, .96); trunk(g, dark); g.g(6, soft=4, flat=.6, tex=hide(.5, 7, 10)).slab(CHAR, [(64, 110), (82, 118), (101, 110), (104, 128), (98, 148), (66, 148), (60, 128)], rise=4, wide=12)
    for a, e in (((62, 112), (100, 146)), ((102, 112), (64, 146))): g.g(13, tex=hide(.4, 6, 9), flat=.7).limb(LEATHER, (*a, 2.8), (*e, 2.8))
    g.g(18, gloss=.9).ball(red, 82.6, 129, 4.6); g.g(17, gloss=.9).ball(STEEL, 82.6, 129, 6); g.g(13, flat=.7).limb(CHAR, *curve((61, 149, 4), (82, 153, 4.2), (104, 149, 4))); [g.g(17, gloss=.8).slab(STEEL, [(x - 1.4, 146), (x + 1.4, 146), (x + 1.4, 156), (x, 161), (x - 1.4, 156)], rise=1) for x in (67, 72, 93, 98)]
    arm(g, dark, (102, 114), (124, 134), 2, cuff=CHAR); grip(g, 121, 146, 127, 126, 8, 46); blade(g, 127, 125, 141, 80, 4.6, 45, tip=12); fist(g, CHAR, 124, 136, 52, -73)
    scarf(g, red, 22); arm(g, dark, (59, 116), (76, 144), 24, cuff=CHAR, up=(28, 28)); grip(g, 92, 139, 74, 147, 8, 48); blade(g, 73, 147.4, 30, 164, 4.6, 47, tip=12); fist(g, CHAR, 83, 143, 54, 156); g.g(27, soft=3, flat=.7, tex=hide(.4, 6, 10)).ball(CHAR, 58, 113, 12, 10)


def dragon(f, g, q):
    scale, red = tones('7a2430'), tones('b03a34'); cape(g, scale, 1.1); trunk(g, red); breastplate(g, STEEL, GOLD, EMBER); [g.g(11 - i * .1, gloss=.4, tex=plates(.7, 5, 4, 0, i), flat=.6).ball(scale, 83, 131 + i * 3.4, 10 - i * 1.6, 4) for i in range(4)]; tassets(g, STEEL, scale)
    for i in range(7): x = 64 + i * 6.2; g.g(17 + (3 - abs(i - 3)), gloss=.4).limb(BONE, (x, 100 + 4.4 * math.sin(i / 6 * math.pi), 2.6), (x + (i - 3) * .6, 110 + 4 * math.sin(i / 6 * math.pi), .5))                              # a collar of claws
    arm(g, red, (104, 114), (143, 137), 2, cuff=STEEL, up=(27, 25)); shoulder(g, tones('8a2c34'), 106, 111, 1, 8, spike=True, big=1.05); staff(g, 148, 224, 152, 46, 44); fist(g, tones('5a2a28'), 150, 137, 52, -88)
    g.g(46, gloss=.9).ball(GOLD, 152, 46, 5); [g.g(45, gloss=.8).limb(GOLD, *curve((152, 48, 2.4), (152 + s_ * 9, 44, 2.6), (152 + s_ * 12, 34, .6))) for s_ in (-1, 1)]; g.g(45, gloss=1.1, lit=.5).slab(STEEL, [(152, 2), (159, 24), (156, 44), (148, 44), (145, 24)], rise=3, wide=4); g.g(49).limb(EMBER, (152, 12, .8), (152, 30, 1.6), (152, 42, .8))
    arm(g, red, (58, 116), (68, 146), 20, cuff=STEEL, up=(26, 26)); fist(g, tones('5a2a28'), 73, 148, 40, -30); shoulder(g, tones('8a2c34'), 57, 111, -1, 26, spike=True, big=1.05)


def horned(h):
    cap(h, IRON, 34.6, 9.4, 64, 96, tex=hide(.35, 7, 9), gloss=.7); ring_(h, GOLD, 43.4, -13.4, 3.0, 4, 1.4, .9); h.tube(h.c.lump(z=5, gloss=.8), GOLD, [(-3 + 44.4 * math.cos(p), -5 - 44.4 * math.sin(p), 0, 2.6) for p in (math.radians(v) for v in range(14, 140, 6))])
    X, Y, Z = h.at(*h.on(0, -15, 45)); h.c.lump(z=Z + 5, gloss=.9).slab(GOLD, [(X - 7, Y - 1), (X, Y - 10), (X + 7, Y - 1), (X, Y + 8)], rise=2); h.c.lump(z=Z + 9, gloss=1.8).ball(EMBER, X, Y - 1, 3.8, 4.6); [horn(h, s_) for s_ in (-1, 1)]


def night(f, g, q):
    """Zincrae's clothes; her hood, and her hands that hold what is given to her, are in seer.py."""
    seer.cloak(f, g, q); seer.bell(g, (105, 116), (125, 142), (113, 142), 1, 12); seer.bell(g, (60, 116), (39, 143), (53, 142), -1, 13); seer.mantle(g)


def traveller(f, g, q):
    """The merchant on the road: a coat in the player's own colour, a red scarf, a pack and a purse."""
    shirt = q.accent; pack = tones('9a6a3a'); g.g(-26, soft=5, flat=.7, tex=hide(.5, 8, 12)).ball(pack, 50, 128, 26, 32); g.g(-15, tex=folds(.6, 0, 5, 20), flat=.8).limb(LINEN, (26, 98, 8.6), (62, 92, 8.6)); [g.g(-9, flat=.8).limb(LEATHER, (x, 87, 2), (x + 1, 106, 2)) for x in (34, 50)]
    trunk(g, shirt); g.g(6, flat=.6, tex=folds(.4, 88, 5, 30)).slab(LINEN, [(75, 104), (93, 104), (96, 126), (92, 224), (76, 224), (73, 126)], rise=2.4, wide=8); [g.g(12, gloss=.8).ball(GOLD, 84.6, 130 + i * 10, 1.9) for i in range(3)]
    for s_, x in ((-1, 74), (1, 95)): band(g, 12, [(x - s_ * 1, 104), (x, 126), (x + s_ * 1, 168)], GOLD, 1.0); g.g(9, soft=3, flat=.6).slab(shirt, [(x, 106), (x + s_ * 10, 101), (x + s_ * 14, 114), (x + s_ * 3, 126)], rise=2.4, wide=5)
    g.g(16, tex=hide(.4, 6, 9), flat=.7).limb(LEATHER, (62, 106, 3), (80, 130, 3), (103, 152, 3)); g.g(18, gloss=.9).ball(GOLD, 80, 130, 3.2)
    scarf(g, tones('c8463c'), 20, None); g.g(19, tex=folds(.8, 90, 4, 20), flat=.7).limb(tones('c8463c'), (70, 108, 5.4), (67, 122, 6), (69, 137, 2.4))
    arm(g, shirt, (103, 114), (121, 138), 2, cuff=LEATHER, up=(27, 26)); g.g(38, soft=4, flat=.8, tex=folds(.7, 90, 5, 18)).ball(pack, 126, 152, 14, 14.6); g.g(40, flat=.8, tex=folds(.8, 90, 3, 9)).limb(pack, (126, 141, 5), (126, 134, 7.4), (126, 131, 6)); g.g(48, gloss=.3).limb(tones('c8463c'), (120, 139, 2), (132, 139, 2)); g.g(52, gloss=.9).ball(GOLD, 126, 153, 6.4); g.g(55, gloss=.5).ball(GOLD[:4], 126, 153, 3.8); fist(g, q.skin, 126, 133, 56, 0)
    arm(g, shirt, (60, 115), (70, 144), 22, cuff=LEATHER, up=(26, 26)); hand(g, q.skin, 76, 146, 8, z=40, bend=.5)


def feather_hat(h):
    green, dark = tones('3f7a42'), tones('2f6038'); cap(h, green, 35.5, 9.4, 54, 92, tex=hide(.3, 8, 10)); h.tube(h.c.lump(z=4, flat=.85, soft=3), green, curve((20, -40, 0, 7), (0, -49, 0, 12), (-22, -48, 0, 13), (-38, -34, 0, 11)))
    for R, r in ((44, 4.6), (48.6, 3.4)): h.tube(h.c.lump(z=4, flat=.8, tex=folds(.3, 0, 5, 18)), dark, [(-3 + (R + 7 * max(0, math.cos(a)) ** 3) * math.cos(a), -14 + 3.5 * math.cos(a) - 6 * max(0, -math.cos(a)), R * .94 * math.sin(a), r) for a in (math.radians(v) for v in range(-180, 181, 6))])
    ring_(h, GOLD, 44.6, -19.6, 1.7, 6, 1.4); feather(h, -8, -22, -43, LINEN, 50, -1, 12, tones('c8463c'))


def NONE(h): pass
WHO = {'HR001': (1, 'b83a2c', 'spiky', 'c07a28', '9a3a30', 0, warrior, NONE), 'HR002': (2, 'e0b04a', 'bob', '3f9a5e', '3f7a42', 1, archer, feather_hat), 'HR003': (0, '8a5ad0', 'long', '8a4ad0', '4a3a9a', 1, mage, witch_hat), 'HR004': (2, 'f0d070', 'part', '3f7fc8', '3a63ae', 0, paladin, circlet),
       'HR005': (0, '3c4458', 'swept', 'd04a5a', '3a3446', 0, assassin, NONE), 'HR006': (3, '8a2430', 'long', 'e8a030', '7a2430', 1, dragon, horned), 'zincrae': (*seer.LOOK, night, NONE)}


def figure(q, clothes, hat, shut, extra=None, k=K, light=DAY, after=None):
    f = Fine(SW, SH, k); g = Body(f, OX, OY); clothes(f, g, q); f.pose(0, 0, 0); h = Head(f, OX, OY, couple.TURN, 1, -1, eyes=0 if shut else 1); neck(f, q, h); on = head(f, q, h, garland=False); hat(h); extra and extra(h, q); f.fire(light); face(h, q, on); after and after(kit.im, k, q, shut); return kit.im


def paint(job):
    name, args, clothes, hat, extra = job; q = Look(*args); sheet = Image.new('RGBA', SHEET)
    for i in range(2): sheet.paste(coded(figure(q, clothes, hat, i == 1, extra)), (i * MW, 0))
    sheet.save(os.path.join(DEST, name + '.png'), optimize=True); return name


def jobs(): return [(n, q[:6], q[6], q[7], braid if n == 'HR002' else None) for n, q in WHO.items()] + [(f'trip_{i}{"gd"[lady]}', (0, 'b0582c', cut, '4a7ac0' if lady else '3f9a5e', '2f5f8f', lady, True), traveller, NONE, None) for i, cut in enumerate(merchant.CUTS) for lady in (0, 1)]


if __name__ == '__main__':
    os.makedirs(DEST, exist_ok=True); only = sys.argv[1:]
    with Pool(4) as pool: print(pool.map(paint, [j for j in jobs() if not only or j[0] in only or 'trip' in only and j[0].startswith('trip')], chunksize=1))
