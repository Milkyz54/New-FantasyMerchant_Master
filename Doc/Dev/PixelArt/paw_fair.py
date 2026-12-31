"""The fair of Pawprint Harbor: a wheel of cups, a carousel of fish, the stage of the Tail-Up Plaza, the playground and the glasshouse with ears. What
turns is painted in parts; Pawprint/PawFair.cs puts them together and moves them, dot by dot.

    python3 paw_fair.py [out.png [name ...]]     a look at them
"""
import math, random, sys
from PIL import Image
import kit
from tudor import *
from tudor import GLOW
from paw_cakes import *
from paw_cakes import LINE, GLASS, TOAST, MATCHA, BLUEB
from paw_houses import EYE, MOON, IRON, ROPE, ball_, crescent, guest, print_, nose, cats

LEAF = ['1a3a24', '28582e', '3c7a38', '5a9c46', '84be5c', 'b4dc84', 'e4f6b8']; FLOWER = [PINKC, LEMON, LILAC, BERRY, CREAM, SKY]


def ring(cx, cy, r, w, ramp, other=None, parts=0, turn=0.0, k0=4.0):
    """A hoop of w dots, striped if other is given."""
    for y in range(int(cy - r - w), int(cy + r + w) + 1):
        for x in range(int(cx - r - w), int(cx + r + w) + 1):
            u, v = x + .5 - cx, y + .5 - cy; q = math.hypot(u, v) - r
            if abs(q) > w / 2 + 1: continue
            red = other and int(((math.atan2(v, u) + turn) / math.tau * parts) % parts) % 2; lit = -(u + v * 1.2) / r * .8; dot(x, y, [LINE] * 7 if abs(q) > w / 2 else other if red else ramp, k0 + lit * (1 if q > 0 else -1) * .6 - (.9 if q > w / 2 - 1.2 else 0) + (.6 if q < -w / 2 + 1.2 else 0))


def bulb(x, y, on, c_=None): o(x, y, 2.6, 2.6, LINE); o(x, y, 1.7, 1.7, (c_ or ('ffe89c', 'ffb0c0', 'b0f0e0')[on % 3]) if on >= 0 else 'a08060'); on >= 0 and b(x - 1, y - 1, 1, 1, 'ffffff')


# ---- the wheel -------------------------------------------------------------------------------------------------------------------------
WR, SPOKES, STEPS, HUB = 76, 20, 8, 135                                                       # how far the cups hang from the hub, its spokes, and the pictures from one spoke to the next; how high the hub is over the foot
def rim(f):
    """The wheel itself. All of its spokes look alike, so that eight pictures turn it for ever."""
    begin(176, 176); m = 88; turn = f * math.tau / SPOKES / STEPS
    for i in range(SPOKES): a = turn + i * math.tau / SPOKES; l([(m + 14 * math.cos(a), m + 14 * math.sin(a)), (m + 78 * math.cos(a), m + 78 * math.sin(a))], LINE, 3)
    for i in range(SPOKES): a = turn + i * math.tau / SPOKES; l([(m + 14 * math.cos(a), m + 14 * math.sin(a)), (m + 78 * math.cos(a), m + 78 * math.sin(a))], (LILAC[4], CREAM[4])[i % 2 if SPOKES % 4 == 0 else 0], 1)
    ring(m, m, 82, 6, PINKC, CREAM, SPOKES * 2, -turn); ring(m, m, 68, 3, LILAC); ring(m, m, 40, 3, SKY)
    for i in range(SPOKES): a = turn + i * math.tau / SPOKES; bulb(m + 82 * math.cos(a), m + 82 * math.sin(a), 0, 'fff0b0'); bulb(m + 40 * math.cos(a), m + 40 * math.sin(a), 0, 'ffd0e0')
    keep('pw_rim-%d' % f, m, m)


def legs():
    """Two canes that carry the hub, the cat on the hub, and the platform where one gets in."""
    begin(220, 246); G = 236; m = 110; cy = 102; low = G - 4
    for s in (-1, 1): cane(m + s * 12, cy + 6, m + s * 66, low - 20, 9, BERRY if s < 0 else PINKC)
    turned(m, low - 24, low, lambda y: 84, staves(CREAM, 26, PINKC)); top_(m, low - 24, 84, 9, CREAM); drip(m, low - 26, 84, 9, PINKC, 6, 3, 9, 12, 5); pearls_(m, low - 2, 85, 6, 3)
    [soft_ear(m + s * 13, cy - 8, 18, 20, LILAC, s, PINKC, thick=3) for s in (-1, 1)]; o(m, cy, 20, 20, LINE); [dot(m + i, cy + j, LILAC, 4.3 - (i + j) / 20 * 1.1 - (1.3 if math.hypot(i, j) > 16.6 else 0)) for j in range(-19, 20) for i in range(-19, 20) if math.hypot(i, j) <= 18.6]
    for s in (-1, 1): o(m + s * 7, cy - 1, 3, 4, LINE); b(m + s * 7 - 2, cy - 4, 2, 2, 'ffffff'); o(m + s * 12, cy + 6, 3, 1.8, 'f08c9c')
    nose(m, cy + 3, .8); [kit.d.arc((m + a * 4 - 4, cy + 6, m + a * 4 + 4, cy + 12), 20, 160, fill='#' + LINE, width=1) for a in (-1, 1)]
    # the box where tickets are, steps
    x = m - 58; turned(x, low - 46, low - 6, lambda y: 17, staves(LILAC, 10, CREAM)); scoop(x, low - 66, low - 42, 21, PINKC, 4); [soft_ear(x + s * 11, low - 56, 14, 17, PINKC, s, CREAM, thick=3) for s in (-1, 1)]; drip(x, low - 46, 20, 3, PINKC, 3, 2, 6, 8, 4); b(x - 9, low - 36, 18, 14, LINE); b(x - 8, low - 35, 16, 12, GLOW[2]); b(x - 8, low - 35, 16, 5, GLOW[3]); guest(lambda: cats.peek(cats.CATS['s1']), x, low - 21); b(x - 11, low - 22, 22, 3, LINE); b(x - 10, low - 22, 20, 2, WAFFLE[4]); lamp(x, low - 30, 34)
    steps(m + 4, low + 2, 40, 4); outline(); [lolly(m + a, G + 2, 7, q, 26) for a, q in ((-92, BERRY), (92, MINT))]; [flower(m + a, G - 2, 4, q) for a, q in ((-76, PINKC), (62, LEMON), (72, LILAC), (80, SKY))]; shade(m, G, 98, 8); keep('pw_legs', m, G + 1)


def back_legs():
    """What stands behind the wheel."""
    begin(180, 160); m = 90; cy = 16; [cane(m + s * 8, cy, m + s * 50, 150, 7, LILAC) for s in (-1, 1)]; im = kit.im; px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            if px[x, y][3]: px[x, y] = tuple(round(v * q) for v, q in zip(px[x, y][:3], (.74, .70, .84))) + (255,)
    keep('pw_backlegs', m, cy)


CUPS = ((PINKC, CREAM, 's0'), (MINT, CREAM, 's3'), (LEMON, PINKC, 's2'), (LILAC, CREAM, 's5'), (SKY, LEMON, 's8'), (BERRY, CREAM, 's1'), (CARAMEL, CREAM, 's6'), (BLUEB, PINKC, 's4'), (MATCHA, CREAM, 's10'), (CHOCO, CREAM, 's14'))
def cup(n):
    """A tea cup to sit in, under a little roof of its own. It hangs from where the picture has its pivot."""
    body, roof, who = CUPS[n]; begin(46, 56); m = 23; l([(m, 2), (m, 12)], LINE, 3); l([(m, 2), (m, 12)], MOON[3]); [l([(m + s * 14, 16), (m + s * 14, 38)], LINE, 3) for s in (-1, 1)]
    n and guest(lambda: cats.peek(cats.CATS[who]), m, 41); [l([(m + s * 14, 16), (m + s * 14, 38)], CREAM[4]) for s in (-1, 1)]; turned(m, 36, 53, lambda y: 18 - max(0, y - 42) ** 1.4 * .32, plain(body, .2)); turned(m, 35, 38, lambda y: 19.4, plain(MOON, 0)); turned(m, 8, 20, lambda y: 19 * math.sqrt(max(0, 1 - ((19 - y) / 11.5) ** 2)), staves(body, 10, roof)); [soft_ear(m + s * 11, 13, 9, 11, body, s, PINKC, thick=2) for s in (-1, 1)]; print_(m, 45, 1.0, body[6]); outline(); ball(m, 6, 2.4, MOON); keep('pw_cup%d' % n, m, 3)


# ---- the carousel ----------------------------------------------------------------------------------------------------------------------
def carousel():
    begin(176, 60); m = 88; g = 50; turned(m, 20, g, lambda y: 78, staves(PINKC, 24, CREAM)); o(m, 22, 78, 19, LINE)                    # the floor, on which they go round
    for y in range(3, 42):
        for x in range(m - 78, m + 79):
            u, v = (x + .5 - m) / 77, (y + .5 - 22) / 18
            if u * u + v * v < 1: r = math.hypot(u, v); t = math.atan2(v, u); dot(x, y, CREAM if int(t / math.tau * 32) % 2 or r < .34 else WAFFLE, 4.4 - u * .7 - (1.6 if r > .95 or abs(r - .34) < .03 else 0))
    drip(m, 20, 78, 19, CREAM, 5, 3, 7, 11, 2); pearls_(m, g - 2, 79, 3, 3); outline(); shade(m, g + 2, 86, 7); keep('pw_floor', m, 22)
    # the pillar in the middle
    begin(64, 110); m = 32; turned(m, 6, 104, lambda y: 17 + 2 * math.sin(y * .12), staves(LILAC, 12, CREAM)); [turned(m, y, y + 5, lambda q: 21, plain(MOON, 0)) for y in (6, 54, 100)]; [o(m, y, 9, 12, LINE) or o(m, y, 8, 11, '8ec8e0') or o(m - 2, y - 3, 4, 5, 'd8f4fc') for y in (32, 80)]; [ball(m + s * 14, 57, 3, BERRY) for s in (-1, 1)]; outline(); [lamp(m + a, y, 30) for a, y in ((0, 32), (0, 80))]; keep('pw_pillar', m, 104)
    for f in range(4):                                                              # the roof; its stripes run
        begin(196, 104); m = 98; low = 76; [soft_ear(m + s * 52, 50, 40, 44, PINKC, s, CREAM) for s in (-1, 1)]
        for y in range(14, low):
            w = 14 + (y - 14) / (low - 14) * 74 + 5 * math.sin((y - 14) / (low - 14) * math.pi)
            for x in range(int(m - w), int(m + w) + 1):
                u = (x + .5 - m) / w
                if abs(u) < 1: a = math.asin(u) / math.pi * 16 - f / 2; dot(x, y + int(6 * math.sqrt(1 - u * u)), (PINKC, CREAM, MINT, CREAM)[int(a + 80) % 4], 4.5 - u * 1.3 - (1.3 if a % 1 < .1 else 0) - (.5 if y < 20 else 0))
        for i in range(-90, 91):                                                    # the edge hangs down in scallops
            u = i / 91; y = low - 3 + 12 * math.sqrt(1 - u * u); a = math.asin(u) / math.pi * 16 - f / 2; e = 8 + 7 * math.sqrt(max(0, 1 - (2 * (a % 1) - 1) ** 2)); [dot(m + i, y + j, [LINE] * 7 if j > e else MOON if j < 2 else (CREAM, PINKC, CREAM, MINT)[int(a + 80) % 4], 4.6 - u * 1.2 - j * .06) for j in range(-1, int(e) + 2)]
        [bulb(m + math.sin((i / 12 - .5) * math.pi * .96) * 88, low + 1 + 12 * math.cos((i / 12 - .5) * math.pi * .96), 0 if (i + f) % 2 else 1) for i in range(13)]
        turned(m, 4, 18, lambda y: 13, plain(MOON, 0)); [soft_ear(m + s * 8, 6, 9, 10 - (f % 2) * 0, MOON, s, PINKC, thick=2) if False else None for s in (-1, 1)]; ball(m, 9, 8, CREAM); [poly([(m + s * 7, 6), (m + s * 7, -1), (m + s * 1, 3)], CREAM[4]) for s in (-1, 1)]; b(m - 4, 8, 2, 2, LINE); b(m + 3, 8, 2, 2, LINE); nose(m, 11, .5); cat_face(m, 52, 19, 9, 'amber', 0, MOON, PINKC, 1.0, 1.0) if f < 9 else None
        outline(); [lamp(m + a, low + 8, 40) for a in (-60, 0, 60)]; keep('pw_roof-%d' % f, m, low)


def mounts():
    """Six to ride on: a carp, a mouse of sugar, a swan, a shrimp, a snail and a whale. Their pole goes through them; the pivot is on the floor."""
    for n in range(6):
        begin(60, 96); m, y = 30, 56; b(m - 2, 0, 5, 90, LINE); [b(m - 1, q, 3, 3, (CREAM if q // 3 % 2 else (PINKC, MINT, LILAC, LEMON, SKY, BERRY)[n])[4]) for q in range(0, 88, 3)]
        if n == 0: R_ = CARAMEL; o(m, y, 21, 12, LINE); poly([(m - 16, y), (m - 29, y - 12), (m - 25, y), (m - 29, y + 12)], LINE); poly([(m - 16, y), (m - 27, y - 9), (m - 23, y), (m - 27, y + 9)], R_[4]); ball(m, y, 20, R_, 11); [kit.d.arc((m - 12 + i * 7, y - 7, m - 4 + i * 7, y + 7), 270, 90, fill='#' + R_[2]) for i in range(3)]; poly([(m - 4, y - 10), (m + 4, y - 18), (m + 8, y - 9)], R_[3]); o(m + 13, y - 2, 2.4, 2.8, LINE); b(m + 12, y - 4, 1, 1, 'ffffff'); o(m + 11, y + 4, 2.6, 1.5, 'f08c9c')
        elif n == 1: R_ = PINKC; pipe([(m - 14, y + 6, 1.6), (m - 24, y + 2, 1.6), (m - 26, y - 8, 1.6), (m - 20, y - 14, 1.4)], BERRY); ball(m, y, 18, R_, 12); [ball(m + a, y - 11, 6, R_) or o(m + a, y - 10, 3.4, 3.4, BERRY[4]) for a in (5, 13)]; o(m + 12, y - 2, 2, 2.6, LINE); b(m + 11, y - 4, 1, 1, 'ffffff'); ball(m + 19, y + 2, 2.2, BERRY)
        elif n == 2: R_ = CHINA; ball(m - 3, y + 3, 18, R_, 11); pipe([(m + 8, y + 2, 5), (m + 18, y - 6, 4.4), (m + 14, y - 18, 4), (m + 18, y - 23, 5)], R_); poly([(m + 22, y - 24), (m + 30, y - 21), (m + 22, y - 19)], LINE); poly([(m + 22, y - 23), (m + 28, y - 21), (m + 22, y - 20)], CARAMEL[4]); b(m + 18, y - 25, 2, 2, LINE); poly([(m - 16, y - 2), (m - 24, y - 12), (m - 2, y - 7), (m + 6, y + 4), (m - 8, y + 6)], CHINA[2]); poly([(m - 15, y - 3), (m - 22, y - 11), (m - 3, y - 7), (m + 3, y + 2), (m - 8, y + 4)], CHINA[5])
        elif n == 3:
            for i in range(6): a = math.radians(200 - i * 34); ball(m + math.cos(a) * 14, y + 4 - math.sin(a) * 12, 9 - abs(i - 3) * .8, BERRY if i % 2 else PINKC)
            [poly([(m - 16, y + 6), (m - 28, y + 1 + e), (m - 25, y + 8 + e)], LINE) or poly([(m - 16, y + 6), (m - 26, y + 3 + e), (m - 24, y + 7 + e)], BERRY[4]) for e in (0, 7)]; o(m + 14, y, 2, 2.6, LINE); b(m + 13, y - 2, 1, 1, 'ffffff'); l([(m + 17, y - 3), (m + 24, y - 14), (m + 20, y - 22)], LINE, 2)
        elif n == 4: ball(m + 6, y + 8, 18, CUSTARD, 6); ball(m - 3, y - 3, 14, LILAC); [kit.d.arc((m - 3 - r, y - 3 - r, m - 3 + r, y - 3 + r), 0, 300, fill='#' + LILAC[1], width=1) for r in (4, 8)]; [l([(m + 20, y + 4), (m + 20 + a, y - 8)], LINE, 3) or l([(m + 20, y + 4), (m + 20 + a, y - 8)], CUSTARD[3]) or ball(m + 20 + a, y - 9, 2.4, CUSTARD) for a in (-3, 4)]; o(m + 21, y + 6, 1.4, 1.8, LINE)
        else: R_ = SKY; poly([(m - 14, y + 1), (m - 28, y - 11), (m - 22, y), (m - 25, y - 2)], LINE); ball(m - 24, y - 8, 5, R_, 3); ball(m + 2, y, 20, R_, 13); [dot(m + 2 + i, y + 3 + j, CREAM, 4.6 - j * .15) for j in range(0, 9) for i in range(-16, 18) if (i / 18) ** 2 + ((j + 3) / 12) ** 2 < .9]; o(m + 13, y - 2, 2, 2.6, LINE); b(m + 12, y - 4, 1, 1, 'ffffff'); [l([(m + 2, y - 13), (m + 2 + a, y - 20), (m + 2 + a * 2, y - 17)], 'd8f4fc', 2) for a in (-3, 3)]
        poly([(m - 8, y - 12), (m + 7, y - 12), (m + 9, y - 1), (m - 10, y - 1)], LINE); poly([(m - 7, y - 11), (m + 6, y - 11), (m + 8, y - 2), (m - 9, y - 2)], (MINT, LEMON, BERRY, SKY, PINKC, LEMON)[n][3]); b(m - 9, y - 3, 17, 1, MOON[4]); outline(); keep('pw_mount%d' % n, m, 90)


# ---- plaza and park --------------------------------------------------------------------------------------------------------------------
def stage():
    """The stage of the plaza: half a scallop shell of icing over boards of wafer."""
    begin(170, 146); random.seed(3); m = 85; g = 136; [soft_ear(m + s * 40, 48, 32, 40, PINKC, s, CREAM) for s in (-1, 1)]
    for y in range(22, 108):
        w = 62 * math.sqrt(max(0, 1 - ((84 - y) / 62) ** 2)) if y < 84 else 62
        for x in range(int(m - w), int(m + w) + 1):
            u, v = (x + .5 - m) / 62, (108 - y) / 86; t = math.atan2(max(.02, v * 1.4), u); ribs = (t / math.pi * 11) % 1; deep = math.hypot(u, v * .9); edge = deep > .93 or w - abs(x - m) < 4; dot(x, y, CREAM if edge else (PINKC, LILAC)[int(t / math.pi * 11) % 2], (4.6 if edge else 4.2 - deep * -.3 - (1 - deep) * 1.6) - abs(ribs - .5) * 1.8 - u * .5)
    turned(m, 104, g - 3, lambda y: 74, staves(CREAM, 24, MINT)); o(m, 106, 74, 9, LINE); [dot(m + i, 106 + j, WAFFLE, 4.3 - (1.4 if (i + 80) % 9 == 0 else 0) - i / 150) for j in range(-8, 9) for i in range(-73, 74) if (i / 73) ** 2 + (j / 8.4) ** 2 < 1]; drip(m, 106, 74, 9, PINKC, 6, 3, 8, 11, 2); pearls_(m, g - 5, 75, 4, 3)
    [bulb(m + math.cos(a) * 60, 84 - math.sin(a) * 60, i) for i, a in enumerate(math.pi * q / 12 for q in range(13))]; crescent(m, 14, 9); print_(m, 56, 3.4, LILAC[1]); outline(); [lantern_(m + s * 66, 96) for s in (-1, 1)]; lamp(m, 84, 70); steps(m, g, 40, 3); [flower(m + s * (70 + a), g - 1 + e, 5, q) for s in (-1, 1) for a, e, q in ((0, 0, LEMON), (7, 2, PINKC))]; shade(m, g, 80, 7); keep('pw_stage', m, g + 1)


def balloons(f=0):
    begin(66, 104); g = 98; m = 33; shade(m, g, 13, 3); k = (0, 1, 0, -1)[f]
    for i, (x, y, ramp) in enumerate(((18, 34, PINKC), (46, 30, SKY), (32, 18, LEMON), (24, 50, MINT), (43, 48, LILAC))):
        x += k * (1 + i % 2); y += (i + f) % 2; l([(x, y + 11), (m, g - 16)], LINE); ball(x, y, 10, ramp, 11.4); [soft_ear(x + s * 6, y - 7, 7, 8, ramp, s, PINKC, thick=1) for s in (-1, 1)]; o(x - 4, y - 5, 2.4, 3, 'ffffff'); b(x - 3, y, 1, 2, LINE); b(x + 3, y, 1, 2, LINE); b(x, y + 3, 1, 1, BERRY[2])
    turned(m, g - 20, g, lambda y: 11 - (y - g + 20) * .1, wafer(5)); outline(); keep('pw_balloons-%d' % f, m, g)


def slide():
    """A cat of nougat that puts its tongue out, and the tongue is the slide."""
    begin(140, 134); g = 124; m = 48; low = g - 3; [cane(m + a, 60, m + a, low, 5, BERRY) for a in (-24, 24)]; [b(m - 24, y, 48, 4, LINE) or b(m - 24, y + 1, 48, 2, WAFFLE[4]) for y in range(72, low, 11)]
    [soft_ear(m + s * 23, 32, 26, 32, CUSTARD, s, PINKC) for s in (-1, 1)]; o(m, 48, 40, 31, LINE); ball(m, 48, 39, CUSTARD, 30, 0, False)
    pts = [(m + 10, 62, 11), (m + 34, 72, 11), (m + 56, 96, 11), (m + 80, 110, 11)]; pipe(pts, PINKC); pipe([(x, y - 2, 6) for x, y, _ in pts], BERRY, False); [big_eye(m + s * 17, 40, 8, 'green', 0, CARAMEL, CUSTARD) for s in (-1, 1)]; nose(m, 49, 1.1); [kit.d.arc((m + a * 7 - 7, 50, m + a * 7 + 7, 63), 20, 160, fill='#' + LINE, width=2) for a in (-1, 1)]; [o(m + s * 28, 54, 5, 3, 'f08c9c') for s in (-1, 1)]; [l([(m + a, 21), (m + a * .8, 29)], CARAMEL[3], 3) for a in (-8, 0, 8)]
    outline(); shade(m + 26, g, 58, 6); keep('pw_slide', m + 16, g)


def swing(f):
    """Two swings under a bar with ears; on one of them somebody."""
    begin(108, 92); g = 82; shade(54, g, 46, 5); a = (0, .32, .44, .32, 0, -.32, -.44, -.32)[f]
    for x in (10, 98): cane(x, 12, x - (6 if x < 50 else -6), g, 4, MINT); cane(x, 12, x + (6 if x < 50 else -6), g - 6, 4, MINT)
    cane(8, 12, 100, 12, 5, PINKC); [soft_ear(x, 10, 10, 11, PINKC, s, CREAM, thick=2) for x, s in ((16, -1), (92, 1))]
    for x, who, a_ in ((34, 'r_kid0', a), (72, 'r_kid1', (0, .32, .44, .32, 0, -.32, -.44, -.32)[(f + 1) % 8])):
        ex, ey = x + math.sin(a_) * 46, 14 + math.cos(a_) * 46; [l([(x + q, 14), (ex + q, ey)], LINE, 3) for q in (-7, 7)]; [l([(x + q, 14), (ex + q, ey)], ROPE[4]) for q in (-7, 7)]; guest(lambda: cats.sit(cats.CATS[who], 0, 'glad', 'open'), ex, ey + 2); b(ex - 10, ey, 20, 4, LINE); b(ex - 9, ey + 1, 18, 2, WAFFLE[4])
    outline(); keep('pw_swing-%d' % f, 54, g)


def seesaw(f):
    begin(92, 56); g = 48; shade(46, g, 38, 4); a = (.20, 0, -.20, 0)[f]; m = 46; dx, dy = math.cos(a) * 36, math.sin(a) * 36; turned(m, g - 16, g, lambda y: 5 + (y - g + 16) * .5, staves(PINKC, 6, CREAM))
    for s, who in ((-1, 's9'), (1, 's0')): guest(lambda: cats.sit(cats.Look('white', 'white', 'glad', size=.7) if s < 0 else cats.Look('orange', 'cream', 'glad', size=.7), 0), m + s * dx * .86, g - 17 + s * dy * .86)
    cane(m - dx, g - 16 - dy, m + dx, g - 16 + dy, 5, LEMON); outline(); keep('pw_seesaw-%d' % f, m, g)


def flats():
    """What lies on the lawn: sand to dig in, a cloth with a picnic on it."""
    begin(108, 70); m, y = 54, 36; kit.d.rounded_rectangle((3, 5, 105, 67), 16, fill='#' + LINE); kit.d.rounded_rectangle((4, 6, 104, 66), 15, fill='#' + WAFFLE[4]); kit.d.rounded_rectangle((4, 6, 104, 62), 15, fill='#' + WAFFLE[5]); kit.d.rounded_rectangle((10, 12, 98, 59), 10, fill='#c89a58'); kit.d.rounded_rectangle((11, 14, 97, 59), 10, fill='#f2dca4')
    dice = random.Random(4); [b(dice.randint(14, 94), dice.randint(18, 56), 2, 1, dice.choice(('dcbc7c', 'fff2c8', 'e4c88c'))) for _ in range(120)]; [print_(x, e, 1.1, 'd4b070') for x, e in ((28, 24), (40, 30), (52, 26))]
    for x, h, w in ((70, 22, 9), (84, 16, 7), (58, 14, 7)): turned(x, 50 - h, 50, lambda q, w=w, h=h: w - (50 - q) * .12, plain(['7a5426', 'a87c40', 'd0a660', 'e8c888', 'f6e0ac', 'fff4d0', 'ffffff'], .6)); [b(x + a, 48 - h, 3, 3, 'f6e0ac') for a in (-w + 1, -1, w - 4)]; l([(x, 48 - h), (x, 39 - h)], LINE); poly([(x, 39 - h), (x + 6, 41 - h), (x, 43 - h)], BERRY[3])
    ball(24, 48, 6, SKY, 6); b(18, 43, 12, 2, SKY[5]); kit.d.arc((18, 36, 30, 50), 180, 360, fill='#' + LINE); l([(38, 52), (46, 44)], LINE, 3); l([(38, 52), (46, 44)], BERRY[3]); keep('pw_sandbox', m, y)
    begin(92, 66); m, y = 46, 34
    for j in range(4, 62):
        for i in range(4 + (j % 6 == 0), 88): dot(i, j, (BERRY if (i // 8 + j // 7) % 2 else CREAM), 4.2 - (.9 if (i // 8) % 2 and not (i // 8 + j // 7) % 2 else 0) - (1.4 if i in (4, 87) or j in (4, 61) else 0))
    ball(26, 24, 10, CHINA, 7); [ball(26 + a, 21 + e, 3.4, q) for a, e, q in ((-5, 1, BERRY), (0, -2, LEMON), (5, 1, MINT))]; turned(64, 14, 32, lambda q: 8, plain(CHINA, .1)); pipe([(72, 18, 1.4), (76, 23, 1.4), (72, 28, 1.4)], CHINA); o(64, 15, 6, 2, CHOCO[2]); o(62, 48, 13, 6, LINE); o(62, 47, 12, 5, CHINA[4]); [ball(62 + a, 45, 4, q, 3) for a, q in ((-6, PINKC), (1, MINT), (7, LILAC))]; turned(26, 40, 54, lambda q: 10, wafer(4)); kit.d.arc((17, 30, 35, 52), 180, 360, fill='#' + WAFFLE[1], width=2); keep('pw_picnic', m, y)


def park_things():
    begin(64, 62); g = 54; shade(32, g, 24, 5); ball_(32, g - 22, 23, 'f27c8c'); pipe([(50, g - 6, 1.8), (58, g - 1, 1.8), (62, g + 2, 1.6)], PINKC); [b(24 + a, g - 27, 3, 4, LINE) for a in (0, 12)]; [b(24 + a, g - 27, 1, 2, 'ffffff') for a in (0, 12)]; nose(32, g - 21, .8); [soft_ear(32 + s * 13, g - 38, 13, 14, PINKC, s, CREAM, thick=3) for s in (-1, 1)]; keep('pw_yarn', 32, g)
    begin(72, 58); g = 50; shade(36, g, 32, 4)                                      # a row of doughnuts to crawl through
    for i, ramp in enumerate((MINT, PINKC, LEMON)):
        x = 18 + i * 18; o(x, g - 19, 19, 20, LINE)
        for j in range(-19, 20):
            for k in range(-18, 19):
                q = math.hypot(k / 18, j / 19)
                if .50 < q <= 1: s = (q - .75) / .25; dot(x + k, g - 19 + j, ramp if q < .93 else BUN, 2.2 + 3.1 * lit_(k / 18 / q * s, j / 19 / q * s, math.sqrt(max(0, 1 - s * s))))
        o(x, g - 19, 9, 9.4, LINE)
    sprinkle([(54 + 13 * math.cos(t), g - 19 + 14 * math.sin(t)) for t in (q * .7 for q in range(9))], 7); keep('pw_tunnel', 36, g)
    for n, ramp in enumerate((BERRY, SKY)):                                          # a parasol, two stools and a cake
        begin(76, 86); g = 78; m = 38; shade(m, g, 28, 5); [ball(m + s * 25, g - 9, 8, ramp, 5) or b(m + s * 25 - 2, g - 6, 4, 6, LINE) for s in (-1, 1)]; turned(m, g - 20, g - 16, lambda y: 17, plain(CHINA, 0)); b(m - 2, g - 17, 4, 17, LINE); b(m - 1, g - 17, 2, 16, CREAM[3]); b(m - 1, 20, 3, 40, LINE); b(m, 20, 1, 40, CREAM[4]); ball(m - 8, g - 23, 4, PINKC); ball(m + 8, g - 23, 4, MINT)
        for x in range(m - 33, m + 34): u = (x + .5 - m) / 33.5; y0 = 34 - 26 * math.sqrt(1 - u * u) ** .9; e = 34 + 4 * math.sqrt(1 - u * u) + 3 * abs(math.sin((u + 1) * 4 * math.pi)); a = math.asin(u) / math.pi * 8; [dot(x, y, ramp if int(a + 40) % 2 else CREAM, 4.8 - u * 1.2 - (y - y0) * .03 - (1.5 if a % 1 < .06 else 0)) for y in range(int(y0), int(e) + 1)]
        [soft_ear(m + s * 17, 15, 14, 15, ramp, s, PINKC, thick=3) for s in (-1, 1)]; ball(m, 7, 3, LEMON); outline(); keep('pw_parasol%d' % n, m, g)
    for n, (ramp, h) in enumerate(((PINKC, 40), (MINT, 46), (LILAC, 42))):          # posts of the bridges: a stick of rock, a macaron with ears, a light in it
        begin(30, h + 20); g = h + 14; m = 15; cane(m, g - h + 12, m, g, 5, ramp if n else BERRY); [soft_ear(m + s * 6, g - h + 3, 8, 9, ramp, s, CREAM, thick=2) for s in (-1, 1)]; ball(m, g - h + 8, 9, ramp, 8); o(m, g - h + 8, 5, 5, LINE); o(m, g - h + 8, 4, 4, GLOW[3]); o(m - 1, g - h + 7, 2, 2, GLOW[5]); turned(m, g - 5, g, lambda y: 6, plain(CREAM, 0)); outline(); lamp(m, g - h + 8, 40); shade(m, g, 8, 3); keep('pt_rail%d' % n, m, g)
    begin(44, 60); g = 54; shade(22, g, 14, 3); [cane(x, 14, x, g, 4, MINT) for x in (6, 38)]; kit.d.rounded_rectangle((5, 13, 39, 40), 4, fill='#' + LINE); kit.d.rounded_rectangle((6, 14, 38, 39), 3, fill='#' + WAFFLE[4]); [b(x, y, w, h, q) or b(x, y, w, 1, 'ffffff') for x, y, w, h, q in ((9, 17, 11, 9, 'ffd0d8'), (23, 18, 12, 8, 'd0f0e4'), (11, 28, 10, 8, 'fff0b8'), (24, 29, 11, 7, 'dcd0f4'))]; print_(29, 22, 1.0, BERRY[2]); [soft_ear(22 + s * 11, 14, 11, 12, PINKC, s, CREAM, thick=2) for s in (-1, 1)]; outline(); keep('pw_board', 22, g)


def bits():
    """What the wind carries, and what a fiddle leaves in the air."""
    for n, (lit_c, mid, dark) in enumerate((('ffe4ec', 'f8b4c8', 'e08aa8'), ('fffaf0', 'f8e0d8', 'e0b8b8'), ('f0e4ff', 'd0b8f0', 'a88cd0'))):
        for q, rows_ in enumerate((('.ab.', 'abbc', '.bc.'), ('.a..', '.bb.', '..c.'), ('....', 'abbc', '....'), ('..a.', '.bb.', '.c..'))): begin(6, 5); [b(1 + i, 1 + j, 1, 1, dict(a=lit_c, b=mid, c=dark)[v]) for j, row in enumerate(rows_) for i, v in enumerate(row) if v != '.']; keep('pw_petal%d-%d' % (n, q), 3, 3)
    for q in range(2): begin(5, 5); [b(1 + i, 1 + j, 1, 1, c_) for i, j, c_ in (((0, 0, '8a8088'), (1, 0, '5a5058'), (1, 1, '3a3238'), (2, 1, '5a5058')), ((1, 0, '8a8088'), (0, 1, '5a5058'), (1, 1, '3a3238'), (1, 2, '4a4048')))[q]]; keep('pw_ash-%d' % q, 2, 2)
    for n, c_ in enumerate((LILAC, PINKC, LEMON)): begin(14, 16); o(5, 12, 3.6, 3, LINE); o(5, 12, 2.6, 2, c_[4]); b(7, 2, 2, 11, LINE); b(8, 3, 1, 9, c_[3]); n and (b(8, 2, 5, 3, LINE), b(8, 3, 4, 1, c_[4])); b(4, 11, 1, 1, 'ffffff'); keep('pw_note%d' % n, 7, 14)
    for q in range(3): begin(9, 9); r = (1, 3, 4)[q]; [b(4 + i, 4 + j, 1, 1, 'ffffff' if q < 2 else 'e8f4ff') for i, j in ((0, 0), (r, 0), (-r, 0), (0, r), (0, -r))]; keep('pw_twinkle-%d' % q, 4, 4)


def glasshouse():
    """The glasshouse: a cat of glass and sugar, and what is green in it one sees through its cheeks."""
    begin(208, 200); random.seed(15); G = 188; m = 98; low = G - 4; W = 80; top = 58; base = low - 26; dice = random.Random(9); half = lambda y: W * math.sqrt(max(0, 1 - max(0, (112 - y) / 78) ** 2.3)); inside = []
    def ear_glass(s):
        x0 = m + s * 47
        for j in range(0, 60):
            t = j / 60; mid = x0 + s * t * 9; hw = 23 * (1 - t ** 1.5) ** .72
            for i in range(int(mid - hw), int(mid + hw) + 1): u = (i + .5 - mid) / max(1, hw); edge = abs(u) > .84 or hw < 4; dot(i, 74 - j, MOON if edge else GLASS, (3.8 - u) if edge else 3.4 - u * 1.1 + (1.0 if (i + j) % 17 < 3 else 0) - ((j % 15) < 1) * 1.6)
    tail(m + 72, G - 16, 84, GLASS, 1, 12, MINT, .9); ear_glass(-1); ear_glass(1)
    # inside: dark green, palms, flowers, fruit
    for y in range(int(34), base + 2):
        h = half(y)
        for x in range(int(m - h), int(m + h) + 1): dot(x, y, LEAF, .7 + (y - 40) / 90 + (noise(x / 9, y / 9, 3) - .5) * 1.6); inside.append((x, y))
    ok = set(inside)
    def leaf(x, y, a, long, k): 
        for i in range(int(long)): t = i / long; e = y + math.sin(a) * i + t * t * long * .55; q = x + math.cos(a) * i; [(round(q), round(e + j)) in ok and dot(q, e + j, LEAF, k + (.9 if j < 0 else -.5) - t * .6) for j in range(-int(3 * (1 - abs(2 * t - .8))) - 1, int(3 * (1 - abs(2 * t - .8))) + 2)]
    for x, y, r in ((m - 54, 96, 30), (m + 50, 90, 32), (m, 74, 30), (m - 28, 116, 22), (m + 26, 118, 22)):
        [(round(x + math.sin(j * .1) * 2) + i, j) in ok and dot(x + math.sin(j * .1) * 2 + i, j, WAFFLE, 2.6 - i * .6) for j in range(int(y), base) for i in (-1, 0, 1)]; [leaf(x, y, a, r, 3.2 + dice.random()) for a in (-2.7, -2.1, -1.5, -.9, -.3, .1, 3.0)]
    for _ in range(46): x, y = dice.uniform(m - 74, m + 74), dice.uniform(base - 26, base - 3); (round(x), round(y)) in ok and flower(x, y, dice.choice((3, 4, 5)), dice.choice(FLOWER))
    for _ in range(9): x, y = dice.uniform(m - 62, m + 62), dice.uniform(66, 116); (round(x), round(y)) in ok and ball(x, y, 3, CARAMEL)
    # the glass before it: ribs of sugar, panes that shine
    px = kit.im.load()
    for x, y in inside:
        u = (x + .5 - m) / max(1, half(y)); a = math.asin(max(-1, min(1, u))) / math.pi; p, q = (a * 9 + 40) % 1, ((y - 34) / 25) % 1; rib = p < .07 or q < .06
        if rib: dot(x, y, CREAM, 4.6 - u * 1.2)
        else: s = (x * .8 + y + 10) % 62; f = .46 if s < 9 else .34 if 13 < s < 17 else .12 + .10 * abs(u); c_ = (232, 250, 252); px[x, y] = tuple(round(v + (z - v) * f) for v, z in zip(px[x, y][:3], c_)) + (255,)
    turned(m, base, low, lambda y: W + 3, staves(PINKC, 26, CREAM)); drip(m, base - 1, W + 4, 7, CREAM, 6, 3, 9, 12, 5); pearls_(m, low - 2, W + 4, 4, 3); [pearls_(m, 36, 16, 2, 3, (MOON,))]
    for s in (-1, 1):                                                              # eyes: roses of coloured glass
        x, y = m + s * 29, 96; o(x, y, 17, 17, LINE); ring(x, y, 14.4, 3, MOON)
        for j in range(-12, 13):
            for i in range(-12, 13):
                r = math.hypot(i, j)
                if r <= 12.4: t = int(math.atan2(j, i) / math.tau * 8 + 8) % 8; dot(x + i, y + j, (SKY, MINT)[t % 2] if r > 7.4 else EYE['green'] if r > 6.4 else CHOCO, (3.9 - r * .05 - ((math.atan2(j, i) / math.tau * 8) % 1 < .08) * 2) if r > 6.4 else .3)
        o(x - 3, y - 4, 2.6, 2.6, 'ffffff'); b(x + 3, y + 4, 2, 2, 'ffffff'); lamp(x, y, 44); o(x + s * 14, y + 20, 6, 3.4, 'f4a0ac')
    nose(m, 108, 1.4); l([(m, 114), (m, 119)], LINE, 2); [kit.d.arc((m + a * 7 - 7, 112, m + a * 7 + 7, 124), 20, 160, fill='#' + LINE, width=2) for a in (-1, 1)]
    sweet_door(m, low + 1, 25, 42, MINT, ['1a4a44', '2c6c60', '4a9484', '74bca8', 'a4dcc8', 'd0f4e4', 'f4fff8']); steps(m, low + 1, 36, 3); board(m, 130, 'GLASS GARDEN', ['1c2c12', '30481e', '48662c', '6a8a40', '9ab464', 'cce094', 'f4fccc']); outline(); [(l([(m + s * 80, 104 + i * 6), (m + s * 94, 101 + i * 8)], LINE, 3), l([(m + s * 80, 103 + i * 6), (m + s * 93, 100 + i * 8)], MOON[4])) for s in (-1, 1) for i in range(3)]; paws_(m, G + 5, 36, CREAM); [lantern_(m + s * 22, low - 32) for s in (-1, 1)]; lamp(m, 74, 60); [pot(m + a, G + 4, q) for a, q in ((-70, 'ff9db0'), (-58, 'ffd860'), (60, 'c49ae8'), (72, 'ff9db0'))]; shade(m + 4, G + 2, 92, 7); finish('ph_glass', m, G)


def everything(): [rim(f) for f in range(STEPS)]; legs(); back_legs(); [cup(n) for n in range(10)]; carousel(); mounts(); stage(); [balloons(f) for f in range(4)]; slide(); [swing(f) for f in range(8)]; [seesaw(f) for f in range(4)]; flats(); park_things(); bits(); glasshouse()


if __name__ == '__main__':
    from paw_houses import look
    everything(); look(sys.argv[1] if len(sys.argv) > 1 else 'paw_fair.png', sys.argv[2:])
