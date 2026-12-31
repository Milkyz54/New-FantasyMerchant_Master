"""The houses of Pawprint Harbor from inside, painted as the rooms of the main town are (rooms.py, joinery.py): oak, plaster, lamplight, and everything cut
for cats. A picture is 384 x 216, sixteen units by nine, and is seen whole.

    python3 paw_inside.py                       writes Assets/Resources/PixelArt/Paw_In_*.png and PawRooms.txt
    python3 paw_inside.py look OUT.png [name …]  a look at them, nothing is written

PawRooms.txt is what PawRooms.cs reads: for each room its floor, what is hard in it, who lives there and where one can look closer, in units from the middle."""
import math, multiprocessing, os, random, sys
from PIL import Image, ImageDraw
import kit
from rooms import *
from rooms import table as board_table
from tudor import SHINGLE, chimney
import rooms, paw_cats as cats
from paw_houses import ball_, crescent, ear, eye, fish_sign, little_fish, net, nose, print_, whiskers

W, H, TOP, SIDE, LOW, MID = 384, 216, 84, 10, 204, 192
OUTP = {}
MOON = ['8a6a3c', 'c8965a', 'ecc888', 'f8dca4', 'ffecc0', 'fff8e0']; CARDB = ['5a3a1e', '86592e', 'b07c44', 'c9975a', 'dcb27a', 'f0d2a0']; NIGHTS = rooms.NIGHT; SEA = ['0c1c38', '14305a', '1e4878', '2e6494', '5490b4', 'a4d4dc']


class Inside:
    """One room while it is painted."""
    def __init__(s, name, dim=.40, cool=(.50, .44, .68), warm=(1.12, 1.01, .84), frame=OAK):
        s.name, s.dim, s.cool, s.warm, s.frame = name, dim, cool, warm, frame; s.lights = []; s.hard_ = []; s.cats = []; s.look = None; begin(W, H); rooms.glasses.clear()

    def light(s, x, y, r, k): s.lights.append((x, y, r, k))
    def lanterns(s, *xs, drop=8, reach=104, k=.62, size=1.2):
        for x in xs: a, e = lantern(x, 10, drop, size); s.light(a, e + 14, reach, k)
    def hard(s, x0, y0, x1, y1): s.hard_.append((x0, y0, x1, y1))
    def cat(s, x, y, how='sit'): s.cats.append((x, y, how))
    def closer(s, x, y): s.look = (x, y)

    def close(s):
        px = kit.im.load()
        for e in range(9):
            for x in range(SIDE, W - SIDE): k = 1 - .42 * (1 - e / 9) ** 1.4; px[x, TOP + e] = px[x, TOP + e] if s.on(x, TOP + e) else tuple(round(v * k) for v in px[x, TOP + e][:3]) + (255,)
        for x in (0, W - SIDE): timber(x, 0, SIDE, H, s.frame, -.7 if x else .1, False)
        timber(0, LOW, W, H - LOW, s.frame, -.2, True); wide = 52; x = MID - wide // 2
        face(x, LOW, wide, H - LOW, lambda a, e: tone(s.frame, .1) if a < 3 or a > wide - 4 else tone(STRAW, 3.6 - e * .12 + (noise(a * .2, e, 2) - .5))); print_(MID, LOW + 7, 1.3, '7a4a1c')
        for q in (-3, wide - 3): timber(x + q, LOW - 6, 6, H - LOW + 6, s.frame, .8, False); [kit.d.polygon([(x + q + a, LOW - 6), (x + q + a + 1, LOW - 11), (x + q + a + 2, LOW - 6)], fill='#' + s.frame[4]) for a in (0, 4)]
        s.light(MID, LOW + 4, 60, .30); shine(s.lights, s.dim, s.cool, s.warm); OUTP[s.name] = (kit.im.convert('RGB'), s.hard_, s.cats, s.look)

    def on(s, x, y): return any(a <= x <= c and b_ - 60 <= y <= d for a, b_, c, d in s.hard_)


# ---- what only cats have ---------------------------------------------------------------------------------------------------------------
def headed(cx, cy, r, grow=0):
    """Whether a place lies in the outline of a cat's head."""
    def at(x, y):
        u, v = x - cx, y - cy
        if (u / (r + grow)) ** 2 + (v / (r * .88 + grow)) ** 2 <= 1: return True
        q = abs(u); return v < 0 and r * .20 - grow < q < r * .98 + grow and -v < r * 1.42 + grow * 1.7 - abs(q - r * .72) * (1.7 if q < r * .72 else 2.6)
    return at


def catpane(cx, cy, r, view='sea', curtain=None, seed=1):
    """A window in the outline of a head; outside it is evening, always."""
    inner, mid, outer = headed(cx, cy, r), headed(cx, cy, r, 1.4), headed(cx, cy, r, 4.4); R_ = int(r * 1.7) + 6
    for y in range(int(cy - R_), int(cy + R_)):
        for x in range(int(cx - R_), int(cx + R_)):
            if not outer(x, y): continue
            if not mid(x, y): put(x, y, OAK, .4 if not headed(cx, cy, r, 3.4)(x, y) else 3.8 - (x - cx + y - cy) / R_ * 1.3 + (noise(x * .3, y * .3, 2) - .5)); continue
            if not inner(x, y): put(x, y, OAK, .4); continue
            h = (y - cy + r) / (2 * r)
            if view == 'sea' and h > .60: put(x, y, SEA, 2.2 + (1.8 if noise(x * .4, y * 1.7, seed) > .60 else -.3)); continue
            if view == 'hill' and h > .66 + .06 * math.sin(x * .2 + seed): put(x, y, ['0a1a2c', '10283c', '18384a', '24505a', '38705c', '5a9468'], 1.6 + (noise(x * .7, y * .9, 4) - .5) * 2); continue
            m = math.hypot(x - cx - r * .28, y - cy + r * .30) / r
            if m < .30: put(x, y, MOON, 4.6 if math.hypot(x - cx - r * .40, y - cy + r * .36) / r > .22 else 1.6 + 2 * h); continue
            put(x, y, MOON if noise(x * 3.1 + seed, y * 2.7, 9) > .94 else NIGHTS, 4.4 if noise(x * 3.1 + seed, y * 2.7, 9) > .94 else 1.4 + 3.4 * max(0, h) + max(0, .7 - m) * 2)
    b(cx - 1, cy - r * .85, 2, r * 1.7, OAK[2]); b(cx - r + 1, cy, r * 2 - 2, 2, OAK[2]); [seam([(cx + q * r * .5, cy + r * .2), (cx + q * r * .86, cy + r * .1 + i * 4)], OAK, 2) for q in (-1, 1) for i in range(2)]
    if curtain: [drape(cx + q * (r + 5) - 5, cy - r - 2, 11, r * 2.1, curtain, 3, .2, GOLD, -.4 * q, 2 + q) for q in (-1, 1)]; timber(cx - r - 14, cy - r * 1.05 - 5, r * 2 + 28, 4, BRASS, .4, True); [ball_(cx + q * (r + 15), cy - r * 1.05 - 3, 3, 'd05a6c') for q in (-1, 1)]
    timber(cx - r - 3, cy + r * .88 + 4, r * 2 + 6, 4, OAK, .9, True); lamp(cx, cy, 30, 'w')


def paws(cx, cy, k, ramp, two):
    """A rug that is a paw."""
    def at(a, e):
        u, v = a - 24 * k, e - 20 * k; best = 9
        for x, y, rx, ry in ((0, 6, 15, 11), (-17, -4, 6, 7), (-6.4, -12, 6, 7), (6.4, -12, 6, 7), (17, -4, 6, 7)): best = min(best, math.hypot((u / k - x) / rx, (v / k - y) / ry))
        if best > 1: return None
        return tone(ramp, .5) if best > .96 else tone(two, 3 + (a + e) % 2 * .4) if .80 < best < .90 else tone(ramp, 3 + (a + e) % 2 * .35 + (noise(a * .2, e * .3, 2) - .5) * .7 - v / k * .02)
    face(cx - 24 * k, cy - 20 * k, round(48 * k), round(38 * k), at)


def fishrug(cx, cy, w, h, ramp, two):
    def at(a, e):
        u, v = (a - w * .44) / (w * .42), (e - h / 2) / (h / 2); body = math.hypot(u, v); tail = a > w * .78 and abs(v) < (a / w - .74) * 3.6
        if body > 1 and not tail: return None
        if body > .95 and not tail: return tone(ramp, .5)
        if .84 < body < .92: return tone(two, 3.2)
        if math.hypot(u + .62, (v + .18) * h / w * 2) < .09: return tone(ramp, .2)
        scale = body < .8 and u > -.42 and (abs(((a + (e // 8 % 2) * 6) % 12) - 6) ** 2 / 9 + (e % 8) ** 2 / 9) ** .5; return tone(two if body < .8 and u > -.42 and 1.5 < scale < 2.1 else ramp, 3 + (a + e) % 2 * .35 - v * .3)
    face(cx - w // 2, cy - h // 2, w, h, at)


def headboard(cx, foot, w, h, ramp):
    face(cx - w / 2, foot - h, w, h, lambda a, e: None if e < 8 and (min(a, w - 1 - a) < 8 - math.sqrt(max(0, 64 - (8 - e) ** 2))) else tone(ramp, .3) if a in (0, w - 1) or e == 0 else tone(ramp, 3.4 - e / h + (noise(a * .4, e * .08, 3) - .5) * 1.2 + (.9 if e == 1 else 0))); [ear(cx + q * (w / 2 - 8), foot - h + 5, 13, 13, ramp, q) for q in (-1, 1)]


def bed(r, cx, g, w, ramp, pillow=LINEN, wood_=OAK, who='sleep', depth=34):
    """A cushion as large as a bed, with ears at its head."""
    headboard(cx, g - depth + 10, w, 24, wood_); cushion(cx - w / 2 + 2, g - depth, w - 4, depth, ramp, .1); drape(cx - w / 2 + 2, g - depth + 13, w - 4, depth - 13, ramp, 5, .4, GOLD, 0, 3); cushion(cx - w * .30, g - depth - 2, w * .6, 11, pillow, .4); print_(cx, g - 9, 1.4, light(ramp[4], .4)); timber(cx - w / 2, g - 2, w, 4, wood_, 0, True); r.hard(cx - w / 2, g - depth + 4, cx + w / 2, g + 1)
    if who: r.cat(cx, g - depth + 17, who)


def nest_(r, cx, g, ramp, who='sleep', k=1.0):
    """A round basket with a cushion, the edge of which is low in front."""
    ball(cx, g - 7 * k, 21 * k, 9 * k, STRAW, -.4, 1.4); ball(cx, g - 10 * k, 17 * k, 6.4 * k, ramp, .3); r.hard(cx - 20 * k, g - 15 * k, cx + 20 * k, g + 1)
    if who: r.cat(cx, g - 7 * k, who)


def scratcher(r, x, g, h=44, top=RED):
    b(x - 13, g - 5, 27, 6, OAK[0]); timber(x - 12, g - 5, 25, 5, OAK, .5, True)
    for y in range(g - h, g - 5): [put(x - 4 + i, y, STRAW, 4 - i * .28 - (1.8 if (y + i // 3) % 4 == 0 else 0)) for i in range(9)]
    b(x - 5, g - h, 1, h - 5, STRAW[0]); b(x + 5, g - h, 1, h - 5, STRAW[0]); cushion(x - 12, g - h - 7, 25, 8, top, .3); seam([(x + 9, g - h + 1), (x + 11, g - h + 12)], STRAW, 3); ball_(x + 11, g - h + 16, 4, 'd05a6c'); r.hard(x - 12, g - 7, x + 13, g + 1)


def tree(r, x, g):
    """A tower of boards and holes, for whoever likes to look down on others."""
    for a, h in ((-26, 70), (20, 92)):
        for y in range(g - h, g - 5): [put(x + a + i, y, STRAW, 4 - i * .3 - (1.8 if (y + i // 3) % 4 == 0 else 0)) for i in range(8)]
    timber(x - 36, g - 6, 72, 7, OAK, .3, True); planked(x - 14, g - 34, 30, 28, TEAL, 7, .2); ball(x + 1, g - 19, 8, 8, BLACK, -1); [ear(x + 1 + q * 10, g - 32, 12, 11, SHINGLE['teal'], q) for q in (-1, 1)]; cushion(x - 38, g - 42, 34, 8, ROSE, .2); timber(x - 38, g - 35, 34, 3, OAK, .8, True); cushion(x + 6, g - 60, 34, 8, GOLD, .2); timber(x + 6, g - 53, 34, 3, OAK, .8, True); cushion(x - 40, g - 76, 30, 8, BLUE, .2); cushion(x + 8, g - 98, 32, 8, VIOLET, .2); [seam([(x - 8, g - 40), (x - 8, g - 26)], STRAW, 3), ball_(x - 8, g - 23, 4, 'd05a6c')]; r.hard(x - 36, g - 9, x + 36, g + 2); r.cat(x - 21, g - 40, 'sleep')


def case(r, x, g, w, h, kinds, seed=1, ramp=OAK, rows=3, solid_=True):
    """A cupboard with ears, its boards full."""
    [ear(x + a, g - h + 3, 14, 14, SHINGLE['rust'] if ramp is OAK else ramp, q) for a, q in ((9, -1), (w - 9, 1))]; planked(x, g - h, w, h, ramp, 8, -1.2); timber(x - 2, g - h, w + 4, 6, ramp, .9, True); [timber(x + a, g - h + 5, 4, h - 5, ramp, .3, False) for a in (0, w - 4)]; gap = (h - 20) / rows; dice = random.Random(seed)
    for j in range(rows): y = round(g - h + 6 + gap * (j + 1)); stock(x + 5, x + w - 5, y, kinds, dice); timber(x + 3, y, w - 6, 3, ramp, .9, True)
    timber(x, g - 11, w, 11, ramp, 0, True); print_(x + w / 2, g - 5, 1.1, 'e0b060')
    if solid_: r.hard(x - 1, max(TOP, g - 14), x + w + 1, g + 1)


def bowl(x, g, ramp=BLUE, what=None): ball(x, g - 4, 8, 4.4, ramp, .3); face(x - 6, g - 8, 13, 5, lambda a, e: None if math.hypot((a - 6) / 6.4, (e - 2) / 2.4) > 1 else tone(LINEN if not what else what, 4.4 if e < 3 else 3.6)); print_(x, g - 2, .9, ramp[5])


def yarnbasket(r, x, g, seed=1): ball(x, g - 7, 13, 8, STRAW, -.3, 1.4); [ball_(x + a, g - 13 - e, 5, c_) for a, e, c_ in ((-7, 0, 'd05a6c'), (1, 3, '58ac9c'), (8, 0, 'e8b44c'), (-2, -2, '9a82d4'))]; r.hard(x - 13, g - 13, x + 13, g + 1)


def stool(r, x, g, ramp=RED): [timber(x + a, g - 11, 3, 11, OAK, 0, False) for a in (-7, 5)]; cushion(x - 9, g - 16, 19, 8, ramp, .3); r.hard(x - 9, g - 9, x + 10, g + 1)


def low_table(r, cx, g, w, h=20, cloth_=None, things_=None, seed=3):
    y = g - h; [timber(cx + a, y + 4, 5, h - 4, OAK, 0, False) for a in (-w / 2 + 4, w / 2 - 9)]; planked(cx - w / 2, y - 9, w, 12, PINE, 6, .4, True, seed); b(cx - w / 2, y + 3, w, 2, OAK[1]); cloth_ and drape(cx - w * .3, y - 9, w * .6, 19, cloth_, 5, .3, GOLD, 0, 2); things_ and things_(y - 2); r.hard(cx - w / 2, y - 3, cx + w / 2, g + 1)


def books_(x0, x1, g, seed): stock(x0, x1, g, ('books',), random.Random(seed))


def ropes(r): garland(SIDE + 4, W - SIDE - 4, 13, 5, ((lambda x, y: little_fish(x, y + 5, 'd87a3c'),), RED, (lambda x, y: ball_(x, y + 4, 3, '58ac9c'),), GOLD), 14)


def beamed(r, step=46): timber(SIDE, 0, W - SIDE * 2, 9, r.frame, .1, True); [(timber(x - 5, 5, 10, 9, r.frame, .5, False), b(x - 4, 14, 8, 2, r.frame[0])) for x in range(SIDE + step // 2, W - SIDE, step)]


# ---- the rooms ---------------------------------------------------------------------------------------------------------------------------
def tally():
    """The Tally House: shelves up to the ceiling, the moon in the gable, and one book on the table."""
    r = Inside('tally', .36, (.42, .40, .72)); papered(SIDE, W - SIDE, 0, 60, ['1e1c44', '2c2a5e', '40407e', '58589c', '7c7cbc', 'a8acdc'], 'star', MOON, -.2); wainscot(SIDE, W - SIDE, 56, TOP, DARK); [timber(x - 4, 0, 8, TOP, DARK, .6, False) for x in (74, 138, 246, 310)]
    # the round window with the moon
    face(158, 4, 68, 68, lambda a, e: None if math.hypot(a - 33.5, e - 33.5) > 33.5 else tone(BRASS, 3.8 - (a + e) / 50) if math.hypot(a - 33.5, e - 33.5) > 30 else tone(BRASS, .4) if math.hypot(a - 33.5, e - 33.5) > 28.6 else tone(MOON, 4.2 - (a + e) / 60 + (noise(a * .2, e * .2, 3) - .5) * 1.4) if math.hypot(a - 30, e - 34) < 20 and math.hypot(a - 38, e - 31) > 17 else tone(MOON, 4) if noise(a * 3.1, e * 2.7, 9) > .95 else tone(NIGHTS, 1 + 3 * e / 68 + max(0, 1 - math.hypot(a - 30, e - 34) / 34)))
    [b(191 + a, 6, 2, 64, DARK[2]) for a in (0,)]; b(160, 37, 64, 2, DARK[2]); r.light(192, 38, 90, .5)
    for x, sd in ((20, 1), (82, 2), (254, 5)): case(r, x, TOP + 6, 50, 82, ('books',), sd, DARK, 4)
    for x in (74, 310): sconce(x, 40); r.light(x, 38, 70, .5)
    # the nine hooks and eight bells
    timber(318, 22, 54, 4, DARK, .8, True); [(seam([(322 + i * 5.8, 26), (322 + i * 5.8, 30)], BRASS, 2), ball(322 + i * 5.8, 33, 2.2, 2.8, BRASS, .5)) if i < 8 else ball(322 + i * 5.8, 28, 1.4, 1.4, STEEL) for i in range(9)]
    checked(SIDE, W - SIDE, TOP, LOW, ['20203c', '2c2c50', '3c3c68', '505082', '6c6ca0', '9090c0'], ['484660', '64607c', '827c98', 'a29cb2', 'c2bccc', 'e0dce4'], 16, 3); rug(192, 148, 176, 84, VIOLET, GOLD, 'moon', True); [print_(192 + math.sin(i * math.pi / 4) * 72, 148 - math.cos(i * math.pi / 4) * 31, 1.1, 'f0c860') for i in range(8)]
    # the table and the book on it; its place is the one PawRooms.cs has
    [timber(x, 118, 9, 22, DARK, .4, False) for x in (149, 226)]; planked(142, 100, 100, 24, OAK, 8, .5, True, 3); b(142, 124, 100, 3, OAK[0]); drape(172, 100, 40, 30, VIOLET, 5, .3, GOLD, 0, 2)
    kit.d.polygon([(163, 118), (168, 101), (192, 104), (216, 101), (221, 118), (192, 122)], fill='#' + OAK[0]); kit.d.polygon([(166, 116), (170, 103), (191, 105), (191, 119)], fill='#fffaea'); kit.d.polygon([(218, 116), (214, 103), (193, 105), (193, 119)], fill='#f0e2c0'); [b(173, 107 + i * 3, 14, 1, '6a5a6a') for i in range(4)]; [b(197, 107 + i * 3, 13, 1, 'c0a488') for i in range(4)]; print_(181, 101, .8, '2b2f6a')
    wax(150, 112, random.Random(2)); lamp(153, 100, 40); r.light(153, 104, 100, .62); ball(231, 111, 4, 4, BLUE, .2); seam([(231, 108), (238, 95)], LINEN, 5)
    # the cupboard with the warm drawer
    case(r, 297, 101, 47, 62, ('jar', 'wax', 'books'), 7, DARK, 1, False); face(299, 62, 43, 30, lambda a, e: tone(DARK, 2)); [(timber(300, 63 + j * 10, 41, 9, OAK, .8 if j == 1 else .2, True), ball(320, 67 + j * 10, 1.6, 1.6, BRASS, .8)) for j in range(3)]; r.light(320, 78, 46, .5)
    scratcher(r, 40, 132, 40, VIOLET); nest_(r, 60, 178, VIOLET, 'sleep'); r.hard(142, 106, 242, 141); r.hard(296, 86, 345, 103); r.lanterns(108, 278, reach=120); r.light(192, 160, 150, .34); r.close()


def exchange():
    """The Sprat Exchange: a counter with scales, today's fish on ice, and a board with the prices."""
    r = Inside('exchange'); framed(SIDE, W - SIDE, 9, 62, 'cream', (14, 112, 272, 370)); wainscot(SIDE, W - SIDE, 60, TOP, BLUE)
    face(124, 14, 138, 46, lambda a, e: tone(OAK, 3.6 - e * .03) if a < 4 or a > 133 or e < 4 or e > 41 else tone(['16241e', '1e322a', '284238', '345448'], 1.4 + (noise(a * .3, e * .3, 4) - .5))); [(little_fish(140, 25 + i * 9, c_), b(152, 24 + i * 9, 40 - i * 6, 1, 'cfe0cc'), [b(214 + k * 8, 22 + i * 9, 5, 5, 'e8b44c') for k in range(4 - i)]) for i, c_ in enumerate(('5c88b4', 'd87a3c', 'e8b44c', 'a86ac0')[:4])]
    catpane(62, 36, 17, 'sea', BLUE, 2); catpane(322, 36, 17, 'sea', BLUE, 5); beamed(r); ropes(r); boarded(SIDE, W - SIDE, TOP, LOW, PINE, 13, 5, .1); fishrug(192, 178, 120, 40, BLUE, CREAM)
    # the counter
    planked(112, 104, 160, 30, BLUE, 12, .1); [ball(130 + i * 25, 119, 7, 7, BLUE, .9) or print_(130 + i * 25, 119, 1.3, 'fff4d0') for i in range(6)]; planked(108, 94, 168, 13, PINE, 7, .5, True, 4); b(108, 107, 168, 2, OAK[0]); r.hard(108, 100, 276, 135)
    b(180, 92, 25, 5, BRASS[1]); b(181, 92, 23, 3, BRASS[4]); b(191, 66, 3, 27, BRASS[3]); seam([(172, 72), (192, 68), (212, 72)], BRASS, 4, 2); [([seam([(172 + a, 72), (172 + a + q, 84)], BRASS, 2) for q in (-7, 7)], ball(172 + a, 86, 9, 3, BRASS, .4)) for a in (0, 40)]; [little_fish(168 + i * 4, 82 - i % 2 * 3, 'd87a3c') for i in range(3)]; ball(212, 82, 4, 4, STEEL, .3); [ear(193 + q * 5, 68, 7, 8, [BRASS[0], BRASS[1], BRASS[2], BRASS[3], BRASS[4], BRASS[5]], q) for q in (-1, 1)]
    coins(232, 97, random.Random(3), 3); coins(248, 99, random.Random(5), 2); books_(116, 148, 98, 3)
    # crates of fish on ice
    for x, g, c_ in ((36, 126, '5c88b4'), (36, 160, 'd87a3c'), (348, 126, 'e8b44c'), (348, 160, 'a86ac0')): timber(x - 22, g - 16, 44, 16, PINE, .1, True); face(x - 20, g - 22, 40, 9, lambda a, e: tone(GLASS, 3.6 + noise(a * .6, e * .8, 3) * 2)); [little_fish(x - 13 + i * 9, g - 19 + i % 2 * 3, c_) for i in range(4)]; r.hard(x - 22, g - 20, x + 22, g + 1)
    r.lanterns(108, 192, 276, reach=116); r.cat(152, 92, 'sit'); r.cat(86, 128, 'sleep'); r.closer(192, 138); r.light(192, 170, 150, .32); r.close()


def loft():
    """The Net Loft: hammocks of net, wool to the ceiling, and a loom on which somebody is always just finishing."""
    r = Inside('loft'); framed(SIDE, W - SIDE, 9, 62, 'cream', (14, 96, 288, 370)); wainscot(SIDE, W - SIDE, 60, TOP, OAK); catpane(192, 36, 19, 'sea', TEAL, 3); beamed(r)
    [net(x0, 12, x1, 12, 34, 'c8a878') for x0, x1 in ((20, 92), (292, 366))]; [ball_(x, y, 4, c_) for x, y, c_ in ((40, 40, 'd05a6c'), (62, 46, 'e8b44c'), (314, 41, '58ac9c'), (340, 46, '9a82d4'))]
    boarded(SIDE, W - SIDE, TOP, LOW, OAK, 14, 8, .3); paws(192, 156, 2.1, TEAL, CREAM); [case(r, x, TOP + 6, 48, 62, ('wool', 'rope', 'cloths'), sd, OAK, 3) for x, sd in ((104, 4), (232, 6))]
    for x0, x1, g, ramp in ((22, 92, 142, ROSE), (292, 362, 142, GOLD)):                                    # hammocks
        [timber(x - 3, g - 42, 6, 44, OAK, .4, False) for x in (x0, x1)]; net(x0, g - 36, x1, g - 36, 25, 'd8bc88'); cushion((x0 + x1) / 2 - 20, g - 22, 40, 13, ramp, .2); r.hard(x0 - 3, g - 6, x1 + 3, g + 2)
    r.cat(57, 126, 'sleep')
    # the loom
    [timber(x, 146, 5, 46, OAK, .4, False) for x in (302, 352)]; timber(298, 146, 63, 5, OAK, .9, True); timber(298, 178, 63, 6, OAK, .7, True); [b(309 + i * 3, 151, 1, 28, LINEN[4 - i % 2]) for i in range(14)]; face(309, 165, 41, 14, lambda a, e: tone((TEAL, GOLD, ROSE)[(e // 4) % 3], 3.4 + (a % 3 == 0) * .7)); print_(329, 171, 1.2, 'fff4dc'); r.hard(298, 182, 362, 193)
    yarnbasket(r, 40, 184); yarnbasket(r, 72, 192, 2); r.cat(262, 184, 'groom'); ball_(244, 188, 5, 'd05a6c'); seam([(249, 190), (262, 192), (280, 188)], ROSE, 3); r.closer(330, 196); r.lanterns(96, 288, reach=130); r.light(192, 150, 160, .36); r.close()


def kitchen():
    """Kettle's Galley: the stove is a cat, too, and purrs with soup."""
    r = Inside('kitchen'); papered(SIDE, W - SIDE, 0, 60, ['5c1c18', '86302a', 'b4503c', 'd47a54', 'eca878', 'fcd8a8'], 'dot', CREAM, .3); face(SIDE, 44, W - SIDE * 2, TOP - 44, lambda a, e: tone(CREAM if (a // 10 + e // 10) % 2 else TEAL, .8 if a % 10 == 0 or e % 10 == 0 else 3.6 + (noise(a // 10 * 3, e // 10 * 5, 2) - .5)))
    checked(SIDE, W - SIDE, TOP, LOW, CREAM, RED, 18, 5, -.2); beamed(r)
    # the stove: a round cat of iron
    ball(192, 74, 46, 40, STEEL, -.6, .5); [ear(192 + q * 30, 46, 26, 26, SHINGLE['slate'] if 'slate' in SHINGLE else STEEL, q) for q in (-1, 1)]; [eye(192 + q * 18, 58, 8, 'amber') for q in (-1, 1)]; nose(192, 68, 1.2); face(170, 76, 44, 24, lambda a, e: None if (a < 6 and e < 6 and (a - 6) ** 2 + (e - 6) ** 2 > 36) or (a > 37 and e < 6 and (a - 37) ** 2 + (e - 6) ** 2 > 36) else tone(STEEL, .3) if a < 2 or a > 41 or e < 2 else tone(['5a1808', 'a83410', 'e87020', 'f8b03c', 'ffe07c', 'fff8d0'], 1 + 4.4 * noise(a * .16, e * .22 + 3, 6) * (.5 + e / 34))); [b(174 + i * 9, 92, 2, 8, STEEL[1]) for i in range(5)]; timber(146, 100, 92, 6, STEEL, .3, True); r.hard(146, 84, 238, 107)
    tube(186, 0, 13, 36, STEEL, .2); r.light(192, 90, 130, .75); lamp(192, 88, 60)
    for x, ramp in ((158, COPPER), (226, BLUE)): ball(x, 28, 13, 10, ramp, .3, gloss=True); b(x - 14, 24, 28, 3, ramp[1]); b(x - 14, 24, 27, 1, ramp[5]); [seam([(x + a, 21), (x + a + 2, 15), (x + a - 1, 9)], LINEN, 4) for a in (-5, 3)]
    [bracket(x, 38, 52, ('jar', 'mug', 'bottle', 'milk'), sd) for x, sd in ((22, 3), (82, 9), (252, 5), (312, 7))]; [little_fish(x, 24 + i % 2 * 3, c_) or seam([(x, 12), (x, 20)], STRAW, 3) for i, (x, c_) in enumerate(((30, 'd87a3c'), (46, '5c88b4'), (62, 'd87a3c'), (322, '5c88b4'), (338, 'd87a3c'), (354, 'e8b44c')))]
    for cx, g, c_ in ((78, 156, RED), (306, 156, TEAL)):                                                   # tables with bowls
        low_table(r, cx, g, 74, 20, c_, lambda y, cx=cx: (bowl(cx - 22, y, BLUE, STRAW), bowl(cx + 22, y, ROSE), wax(cx - 2, y - 2, random.Random(3)), lamp(cx, y - 12, 34))); r.light(cx, 134, 74, .46); stool(r, cx - 24, g + 22, c_); stool(r, cx + 24, g + 22, c_)
    r.cat(54, 170, 'sit'); r.cat(330, 170, 'groom'); case(r, 16, TOP + 8, 40, 44, ('jar', 'eggs', 'loaf'), 4, OAK, 2); case(r, 328, TOP + 8, 40, 44, ('basket', 'sack', 'jar'), 6, OAK, 2); paws(192, 164, 1.5, RED, GOLD); r.closer(192, 112); r.lanterns(108, 276, reach=110); r.close()


def light_():
    """The Dry Lighthouse: a stair that goes round, the old lamp, and maps of water that is no longer there."""
    r = Inside('light', .34); face(SIDE, 0, W - SIDE * 2, TOP, rubble(['3a3c50', '50546a', '6c7088', '8c90a4', 'b0b2c0', 'd8d8e0'], W - SIDE * 2, TOP, .1, 9, 3)); flagged(SIDE, W - SIDE, TOP, LOW, ['3a3c50', '50546a', '6c7088', '8c90a4', 'b0b2c0', 'd8d8e0'], 22, 4)
    catpane(108, 38, 20, 'sea', None, 4); catpane(276, 38, 20, 'sea', None, 7); timber(SIDE, 0, W - SIDE * 2, 7, OAK, .2, True)
    for i in range(11): x = 20 + i * 6; timber(x, 78 - i * 8, 26, 5, OAK, .9 - i * .05, True); b(x, 83 - i * 8, 26, 1, OAK[0])                 # the stairs along the wall
    # the lamp in the middle, under glass
    ball(192, 116, 40, 13, STEEL, .2, .6); tube(168, 84, 48, 32, BRASS, .1); [b(168, y, 48, 2, BRASS[1]) for y in (90, 108)]; face(164, 24, 56, 62, lambda a, e: None if (abs(a - 27.5) / 28) ** 2.6 + (abs(e - 34) / 34) ** 2.6 > 1 else tone(BRASS, 1) if (abs(a - 27.5) / 28) ** 2.6 + (abs(e - 34) / 34) ** 2.6 > .90 else tone(MOON, 2.6 + 2.6 * max(0, 1 - math.hypot(a - 27.5, e - 38) / 30) + (.9 if (a - e) % 14 < 2 else 0) - (1.2 if e % 11 == 0 else 0))); tube(172, 12, 40, 14, BRASS, .3); [ear(192 + q * 15, 14, 14, 13, BRASS, q) for q in (-1, 1)]; [eye(192 + q * 12, 52, 7, 'amber', .5) for q in (-1, 1)]; nose(192, 62, 1); r.hard(154, 100, 230, 129); lamp(192, 54, 90, 'w'); r.light(192, 58, 170, .86)
    # charts and a glass to look through
    case(r, 318, TOP + 6, 48, 66, ('books', 'shell', 'orb'), 8, DARK, 3); low_table(r, 312, 158, 76, 20, None, lambda y: (face(280, y - 10, 62, 12, lambda a, e: tone(CREAM, 4.2 - e * .1) if not (noise(a * .16, e * .3, 5) > .62) else tone(BLUE, 4)), print_(330, y - 5, 1.1, '2b2f6a'), wax(344, y, random.Random(4)))); r.light(344, 128, 60, .4)
    nest_(r, 70, 146, VIOLET, 'sleep', 1.15); rug(192, 172, 112, 46, BLUE, GOLD, 'star', True); [seam([(72 + q, 192), (76, 172)], OAK, 3, 2) for q in (-10, 0, 12)]; seam([(60, 178), (92, 160)], BRASS, 3, 5); seam([(60, 177), (92, 159)], BRASS, 5, 1); r.hard(60, 184, 88, 194); r.cat(250, 182, 'sit'); r.closer(76, 200); r.close()


def sun():
    """A parlour for lying in the sun: a hearth, a window seat, a fish for a rug."""
    r = Inside('sun'); framed(SIDE, W - SIDE, 9, 62, 'cream', (14, 140, 244, 370)); wainscot(SIDE, W - SIDE, 60, TOP, PINE); hearth(192, TOP, 70, 68, mantel=('clock', 'vase', 'wax', 'koi'), seed=5); [ear(192 + q * 24, 22, 18, 17, SHINGLE['rust'], q) for q in (-1, 1)]; [kit.d.polygon([(192 + a - w, TOP - 6), (192 + a - w * .7, TOP - 6 - h * .5), (192 + a + 1, TOP - 6 - h), (192 + a + w * .8, TOP - 6 - h * .45), (192 + a + w, TOP - 6)], fill='#' + c_) for c_, w, h, a in (('b4400c', 13, 22, 0), ('e87020', 10, 18, -1), ('f8b03c', 7, 13, 1), ('ffe898', 4, 8, 0))]; lamp(192, TOP - 14, 54); [catpane(x, 34, 18, 'hill', GOLD, x) for x in (78, 306)]; beamed(r); ropes(r)
    boarded(SIDE, W - SIDE, TOP, LOW, PINE, 13, 21, .2); fishrug(192, 158, 140, 56, ORANGE, CREAM); [(cushion(x - 34, TOP - 6, 68, 16, GOLD, .3, True), r.hard(x - 34, TOP, x + 34, TOP + 12)) for x in (78, 306)]; r.cat(86, 90, 'sleep'); r.cat(192, 154, 'sleep')
    for x, s_ in ((104, 1), (280, -1)): cushion(x - 20, 132, 40, 32, RED, 0, True); cushion(x - 24, 144, 11, 22, RED, .4); cushion(x + 13, 144, 11, 22, RED, .2); cushion(x - 13, 150, 26, 11, ROSE, .5); [ear(x + q * 13, 135, 12, 12, SHINGLE['crimson'], q) for q in (-1, 1)]; r.hard(x - 24, 146, x + 24, 167)
    scratcher(r, 344, 150, 46, GOLD); case(r, 18, 128, 40, 60, ('books', 'toy', 'vase'), 3, OAK, 2); bowl(338, 186, BLUE); bowl(356, 189, RED, STRAW); yarnbasket(r, 40, 184); r.light(192, 78, 120, .7); r.lanterns(140, 244, reach=110); r.light(192, 160, 140, .36); r.closer(192, 98); r.close()


def moonroom():
    """A bedroom under the stars, with a bed as wide as the night."""
    r = Inside('moon', .34, (.42, .42, .74)); papered(SIDE, W - SIDE, 0, 62, ['1c1c48', '2a2c62', '3c4282', '5460a0', '7c8cc0', 'acbce0'], 'star', MOON, -.1); wainscot(SIDE, W - SIDE, 60, TOP, WHITEWOOD); catpane(192, 34, 22, 'sea', VIOLET, 6); [crescent(x, y, 6) for x, y in ((60, 24), (324, 24))]; [seam([(x, 0), (x, 18)], BRASS, 3) for x in (60, 324)]; garland(30, 160, 6, 9, ((lambda x, y: (o(x, y + 3, 2.4, 2.4, 'ffe898'), lamp(x, y + 3, 14)),),), 14); garland(224, 354, 6, 9, ((lambda x, y: (o(x, y + 3, 2.4, 2.4, 'ffe898'), lamp(x, y + 3, 14)),),), 14); [r.light(x, 20, 60, .42) for x in (60, 100, 280, 324)]
    boarded(SIDE, W - SIDE, TOP, LOW, WHITEWOOD, 14, 9, -.7); rug(192, 170, 150, 58, BLUE, GOLD, 'star', True); bed(r, 192, 138, 84, BLUE, LINEN, WHITEWOOD, 'sleep', 44); [(planked(x - 12, 104, 24, 20, WHITEWOOD, 8, 0), ball(x, 114, 1.6, 1.6, BRASS, .6), timber(x - 14, 101, 28, 4, WHITEWOOD, .6, True), wax(x - 3, 101, random.Random(x)), lamp(x, 88, 34), r.light(x, 90, 74, .5), r.hard(x - 14, 108, x + 14, 125)) for x in (128, 256)]
    case(r, 22, TOP + 8, 52, 60, ('books', 'toy', 'clock'), 11, WHITEWOOD, 3); case(r, 310, TOP + 8, 52, 60, ('cloths', 'vase', 'toy'), 12, WHITEWOOD, 3); scratcher(r, 52, 150, 38, VIOLET); nest_(r, 322, 152, ROSE, 'sleep'); [timber(x, 176, 3, 14, WHITEWOOD, 0, False) for x in (64, 92)]; cushion(58, 170, 40, 10, VIOLET, .3); r.hard(58, 178, 98, 191); ball_(120, 190, 5, 'e8b44c'); bowl(300, 190, BLUE); r.cat(270, 186, 'groom'); r.closer(192, 146); r.light(192, 120, 130, .40); r.close()


def garden():
    """A room of glass and leaves; the catnip grows in everything."""
    r = Inside('garden', .46, (.46, .56, .66), (1.10, 1.04, .84)); face(SIDE, 0, W - SIDE * 2, TOP, lambda a, e: tone(NIGHTS, 1.8 + 3 * e / TOP + (noise(a * .1, e * .3, 2) - .5)) if e < 52 + 4 * math.sin(a * .06) else tone(['0a1a2c', '10283c', '1c4048', '2c5c54', '44785c'], 1.6 + (noise(a * .5, e * .7, 4) - .5) * 2)); [ball(300, 22, 11, 11, MOON, .8, line=False)]; [timber(x - 3, 0, 6, TOP, WHITEWOOD, .2, False) for x in range(38, 372, 44)]; [timber(SIDE, y, W - SIDE * 2, 4, WHITEWOOD, .5, True) for y in (0, 34, 72)]
    for x in range(38, 348, 44): kit.d.arc((x, 8, x + 44, 60), 180, 360, fill=tone(WHITEWOOD, 3), width=2)
    flagged(SIDE, W - SIDE, TOP, LOW, ['3a3c40', '54564e', '74745f', '949074', 'b8b08c', 'd8d0ac'], 18, 6, True); dice = random.Random(4)
    for i, x in enumerate(range(30, 372, 30)):
        if 150 < x < 232: continue
        h = 20 + (i * 7) % 14; tube(x - 10, TOP - 4, 20, 17, (COPPER, BLUE, ROSE)[i % 3], .2, flare=lambda t: 1.08 - .3 * t); leaves(x, TOP - 8 - h / 2, 14, h / 2 + 3, 70, GREEN, i, ((VIOLET, ROSE, GOLD, None)[i % 4],) if i % 4 != 3 else None)
    r.hard(20, TOP, 154, TOP + 14); r.hard(230, TOP, 366, TOP + 14)
    [(seam([(x, 4), (x, 18)], STRAW, 3), ball(x, 22, 8, 5, COPPER, .2), leaves(x, 28, 11, 9, 46, GREEN, x, (c_,))) for x, c_ in ((70, VIOLET), (126, GOLD), (258, ROSE), (314, VIOLET))]
    # a pond with a fish that is only looked at
    face(148, 112, 88, 40, lambda a, e: None if math.hypot((a - 43.5) / 44, (e - 19.5) / 20) > 1 else tone(ROCK, 4.2 - e * .05 + (noise(a // 7, e // 5, 2) - .5) * 1.8 - (1.4 if a % 7 == 0 else 0)) if math.hypot((a - 43.5) / 44, (e - 19.5) / 20) > .80 else tone(SEA, 2.8 + (1.5 if noise(a * .2, e * .8, 3) > .62 else 0))); [little_fish(x, y, c_, s_) for x, y, c_, s_ in ((178, 128, 'e8743c', 1), (204, 136, 'f4ead0', -1), (192, 121, 'e8b44c', 1))]; [ball(x, y, 5, 2.4, GREEN, .8) for x, y in ((166, 137), (216, 124))]; r.hard(148, 116, 236, 152)
    [(planked(x - 34, 164, 68, 22, OAK, 8, .1, True, x), leaves(x, 160, 32, 8, 110, GREEN, x, (VIOLET, LINEN)), print_(x, 176, 1.2, 'e8c080'), r.hard(x - 34, 164, x + 34, 187)) for x in (68, 316)]
    nest_(r, 76, 134, GREEN, 'sleep'); r.cat(300, 134, 'groom'); r.cat(130, 142, 'sit'); r.closer(192, 158); r.lanterns(104, 280, reach=130); r.light(300, 24, 90, .35); r.light(192, 130, 150, .34); r.close()


def wool():
    """Whoever lives here collects balls of yarn, and books in which somebody is warm."""
    r = Inside('wool'); papered(SIDE, W - SIDE, 0, 62, ['4a1c30', '6e2e46', '98506a', 'c07c8c', 'e0acb0', 'f8dcd4'], 'damask', None, .1); wainscot(SIDE, W - SIDE, 60, TOP, REDWOOD); beamed(r); [case(r, x, TOP + 6, 56, 80, k_, sd, REDWOOD, 4) for x, k_, sd in ((18, ('wool',), 1), (80, ('books',), 2), (248, ('books',), 4), (310, ('wool', 'cloths'), 5))]; catpane(192, 38, 22, 'hill', RED, 8)
    boarded(SIDE, W - SIDE, TOP, LOW, REDWOOD, 14, 12, .1); rug(192, 160, 170, 72, ROSE, CREAM, 'heart', True); [ball_(x, y, r_, c_) for x, y, r_, c_ in ((38, 186, 12, 'd05a6c'), (62, 192, 8, 'e8b44c'), (350, 188, 11, '58ac9c'), (328, 194, 7, '9a82d4'), (122, 190, 5, '5c88b4'))]; r.hard(26, 180, 70, 199); r.hard(320, 180, 362, 199)
    x = 192; cushion(x - 40, 112, 80, 28, ROSE, 0, True); cushion(x - 44, 124, 12, 24, ROSE, .4); cushion(x + 32, 124, 12, 24, ROSE, .2); [cushion(x + a, 130, 32, 12, ROSE, .6) for a in (-32, 0)]; [ear(x + q * 32, 115, 14, 14, SHINGLE['crimson'], q) for q in (-1, 1)]; r.hard(x - 44, 126, x + 44, 149); r.cat(176, 138, 'sleep'); r.cat(208, 138, 'sleep')
    [(seam([(q, 118), (q, 158)], BRASS, 2, 2), ball(q, 116, 11, 8, GOLD, 1.2), lamp(q, 118, 50), r.light(q, 120, 92, .55), ball(q, 158, 8, 3, BRASS, 0), r.hard(q - 8, 154, q + 8, 161)) for q in (128, 256)]; scratcher(r, 70, 146, 34, ROSE); r.cat(316, 148, 'sit'); r.closer(192, 154); r.lanterns(148, 236, reach=96); r.light(192, 150, 150, .34); r.close()


def bread():
    """Under the thatch: an oven, loaves, and cats who have the same shape."""
    r = Inside('bread'); framed(SIDE, W - SIDE, 9, 62, 'cream', (14, 118, 266, 370)); wainscot(SIDE, W - SIDE, 60, TOP, OAK); beamed(r, 40)
    face(SIDE, 0, W - SIDE * 2, 22, lambda a, e: None if e > 13 + 6 * noise(a * .2, 1, 3) else tone(STRAW, 2.4 + (noise(a * .6, e * .15, 2) - .5) * 3 - e * .05)); catpane(68, 42, 16, 'hill', RED, 1); catpane(316, 42, 16, 'hill', RED, 3)
    # the oven, a dome of brick with a sleeping face
    BRICK = ['4a1e18', '6e3024', '9a4c34', 'bc6c48', 'd8946a', 'f0c094']; face(138, 18, 108, 84, lambda a, e: None if e < 54 and math.hypot((a - 53.5) / 54, (e - 54) / 54) > 1 else rubble(BRICK, 108, 84, 0, 9, 3)(a, e)); [ear(192 + q * 36, 38, 24, 24, SHINGLE['rust'], q) for q in (-1, 1)]; [eye(192 + q * 20, 46, 8, 'amber', 1) for q in (-1, 1)]; nose(192, 55, 1.2); face(166, 62, 52, 40, lambda a, e: None if e < 20 and math.hypot((a - 25.5) / 26, (e - 20) / 20) > 1 else tone(BRICK, .3) if e < 20 and math.hypot((a - 25.5) / 26, (e - 20) / 20) > .88 or a < 3 or a > 48 else tone(['3a1008', '8a2c0c', 'd8601c', 'f8a838', 'ffdc78', 'fff8d0'], .8 + 4.4 * noise(a * .14, e * .2 + 5, 6) * (.4 + e / 44))); timber(134, 100, 116, 7, ROCK, .5, True); r.hard(134, 86, 250, 108); r.light(192, 88, 140, .8); lamp(192, 86, 66)
    boarded(SIDE, W - SIDE, TOP, LOW, PINE, 13, 31, .2)
    low_table(r, 86, 156, 92, 20, LINEN, lambda y: [loaf_(48 + i * 17, y - 1) for i in range(5)]); low_table(r, 298, 156, 92, 20, None, lambda y: (ball(276, y - 3, 13, 5, CREAM, .6), ball(300, y - 2, 8, 4, CREAM, .6), sack(318, y + 1, random.Random(2)), b(258, y - 1, 14, 3, PINE[1])))
    [case(r, x, TOP + 8, 46, 48, ('loaf', 'jar', 'basket'), sd, OAK, 2) for x, sd in ((90, 3), (248, 5))]; rug(192, 158, 96, 58, GOLD, RED, 'sun', True); nest_(r, 46, 190, GOLD, 'sleep'); nest_(r, 98, 194, ORANGE, 'sleep', .9); [sack(330 + i * 16, 190, random.Random(i), 15, 18, CREAM) for i in range(2)]; r.hard(328, 180, 362, 191); r.cat(192, 152, 'sleep'); r.closer(192, 114); r.lanterns(118, 266, reach=112); r.close()
def loaf_(x, g): ball(x, g - 4, 8, 5.4, PINE, .5, .6); [seam([(x + a - 1, g - 7), (x + a + 1, g - 3)], PINE, 5) for a in (-4, 0, 4)]; [kit.d.polygon([(x + q * 5 - 2, g - 7), (x + q * 6, g - 12), (x + q * 5 + 2, g - 7)], fill=tone(PINE, 3)) for q in (-1, 1)]


def tower():
    """The tall house: from every cushion one can see who lies on a lower one."""
    r = Inside('tower'); papered(SIDE, W - SIDE, 0, 62, ['12403c', '1e5a52', '34806e', '5ca488', '94c8a4', 'd0e8c4'], 'leaf', None, 0); wainscot(SIDE, W - SIDE, 60, TOP, OAK); beamed(r); catpane(192, 36, 20, 'hill', GOLD, 5); boarded(SIDE, W - SIDE, TOP, LOW, OAK, 14, 17, .4); rug(192, 164, 130, 60, TEAL, GOLD, 'paw')
    [(timber(x, y, 34, 5, OAK, .9, True), cushion(x + 2, y - 7, 30, 8, c_, .3)) for x, y, c_ in ((112, 28, ROSE), (128, 52, GOLD), (238, 28, BLUE), (222, 52, VIOLET))]; r.cat(129, 23, 'sleep'); r.cat(239, 47, 'sleep'); tree(r, 68, 156); tree(r, 316, 156)
    scratcher(r, 150, 132, 34, TEAL); scratcher(r, 234, 132, 34, RED); timber(172, 108, 40, 5, OAK, .9, True); yarnbasket(r, 44, 192); bowl(330, 192, BLUE); bowl(350, 194, RED, STRAW); r.hard(322, 186, 358, 195); r.cat(192, 176, 'groom'); r.closer(192, 128); r.lanterns(104, 280, reach=128); r.light(192, 140, 150, .4); r.close()


def boxroom():
    """The box. From outside it is a box. From inside it is a house; everything that was missing has been drawn on the wall."""
    r = Inside('box', .50, (.56, .50, .62), frame=CARDB); card = lambda a, e, k=3.4: tone(CARDB, k + (noise(a * .5, e * .06, 3) - .5) * .9 + (.35 if a % 6 == 0 else 0)); face(SIDE, 0, W - SIDE * 2, TOP, lambda a, e: card(a, e, 3.5 - e * .006)); face(SIDE, TOP, W - SIDE * 2, LOW - TOP, lambda a, e: card(e, a, 3.0 + e * .004)); b(188, 0, 9, TOP, 'e8d8a8'); b(188, 0, 1, TOP, 'c8b07c'); b(196, 0, 1, TOP, 'c8b07c'); [b(SIDE, y, W - SIDE * 2, 1, CARDB[1]) for y in (TOP,)]
    CR = lambda pts, c_, w=2: kit.d.line(pts, fill='#' + c_, width=w)
    for x0, c_ in ((40, '4a6ac0'), (256, '4a6ac0')): CR([(x0, 18), (x0 + 64, 17), (x0 + 65, 58), (x0 - 1, 59), (x0, 18)], c_); CR([(x0 + 32, 18), (x0 + 32, 58)], c_); CR([(x0, 38), (x0 + 64, 38)], c_); [kit.d.arc((x0 + 38, 22, x0 + 56, 40), 0, 360, fill='#e8a030', width=2), [CR([(x0 + 47 + math.cos(a) * 11, 31 + math.sin(a) * 11), (x0 + 47 + math.cos(a) * 15, 31 + math.sin(a) * 15)], 'e8a030', 1) for a in (i * .785 for i in range(8))]]; CR([(x0 + 4, 54), (x0 + 12, 46), (x0 + 20, 54), (x0 + 28, 46)], '4a9a5a')
    CR([(132, 72), (132, 34), (150, 20), (168, 34), (168, 72)], 'c84a4a'); CR([(142, 72), (142, 56), (150, 48), (158, 56), (158, 72)], 'e8842c'); CR([(146, 70), (150, 58), (154, 70)], 'e8b02c')      # a fireplace, drawn
    CR([(212, 30), (226, 24), (240, 30), (240, 44), (212, 44), (212, 30)], '8a5ac0'); CR([(214, 28), (212, 18), (220, 25)], '8a5ac0'); CR([(238, 28), (240, 18), (232, 25)], '8a5ac0'); [b(x, 34, 2, 3, '8a5ac0') for x in (220, 231)]; CR([(224, 39), (228, 39)], 'e05a7a', 1); [print_(x, y, 1.2, 'a86a4a') for x, y in ((22, 70), (116, 30), (246, 68), (340, 72))]
    paws(192, 150, 2.0, ORANGE, CREAM); nest_(r, 80, 126, BLUE, 'sleep', 1.1); [(face(x, y, w, h, lambda a, e, w=w, h=h: tone(CARDB, .6) if a in (0, w - 1) or e in (0, h - 1) else card(a, e, 4.1 - e * .03)), b(x + w // 2 - 2, y, 4, h, 'e8d8a8'), r.hard(x, y + h // 2, x + w, y + h + 1)) for x, y, w, h in ((290, 104, 44, 34), (322, 126, 36, 28), (24, 166, 40, 30))]
    [(ear(x + q * 14, 107, 12, 12, CARDB, q)) for x in (312,) for q in (-1, 1)]; print_(312, 120, 1.6, '7a4a24'); print_(340, 142, 1.3, '7a4a24'); bowl(118, 188, RED); ball_(270, 184, 6, '58ac9c'); r.cat(192, 146, 'sit'); r.cat(340, 126, 'sleep')
    seam([(20, 12), (120, 22), (250, 12), (364, 20)], STRAW, 2); [(o(x, y, 3, 3, c_), o(x, y, 2, 2, light(c_, .5)), lamp(x, y, 26), r.light(x, y, 62, .36)) for x, y, c_ in ((52, 18, 'f0a030'), (102, 24, 'e85a5a'), (156, 23, '58b0a0'), (218, 18, 'f0c040'), (280, 17, 'a07ad8'), (334, 20, 'e87a3a'))]; r.light(192, 140, 170, .5); r.closer(150, 96); r.close()


def hull_(name, ramp, wood_, bunk, side_, seed):
    """Under an upturned boat: its ribs are the roof beams, and the sea is only heard."""
    r = Inside(name, .36, frame=wood_); planked(SIDE, 0, W - SIDE * 2, TOP, wood_, 9, .1, True, seed); [kit.d.arc((x - 30, -12, x + 30, 190), 180, 360, fill=tone(DARK, 2.4), width=6) or kit.d.arc((x - 30, -12, x + 30, 190), 180, 360, fill=tone(DARK, 4.2), width=2) for x in range(46, 372, 73)]; timber(SIDE, 0, W - SIDE * 2, 10, DARK, .6, True)
    for x in (119, 265): face(x - 17, 22, 34, 34, lambda a, e: None if math.hypot(a - 16.5, e - 16.5) > 17 else tone(BRASS, 4 - (a + e) / 24) if math.hypot(a - 16.5, e - 16.5) > 13 else tone(SEA, 2.4 + (1.6 if noise(a * .4, e * 1.7, seed) > .6 else -.2)) if e > 19 else tone(MOON, 4.4) if math.hypot(a - 21, e - 10) < 3.4 else tone(NIGHTS, 1.4 + e * .14)); [ear(x + q * 11, 25, 11, 11, BRASS, q) for q in (-1, 1)]; r.light(x, 38, 60, .3)
    boarded(SIDE, W - SIDE, TOP, LOW, wood_, 15, seed + 3, .4); net(140, 12, 244, 12, 22, 'c8a878'); [ball(x, 31 + i % 2 * 5, 3.4, 3.4, (RED, GOLD, TEAL)[i % 3], .4) for i, x in enumerate((164, 180, 194, 210, 224))]; rug(192, 160, 130, 54, ramp, GOLD, 'wave', True)
    # bunks, one above the other
    x0 = 24 if side_ < 0 else 288; [(timber(x0, y, 72, 5, OAK, .8, True), cushion(x0 + 3, y - 9, 66, 11, bunk, .2), cushion(x0 + (6 if side_ < 0 else 48), y - 14, 18, 8, LINEN, .4)) for y in (72, 112)]; [timber(x, 44, 5, 82, OAK, .4, False) for x in (x0 - 2, x0 + 69)]; [ear(x0 + 34 + q * 32, 48, 13, 13, SHINGLE['rust'], q) for q in (-1, 1)]; drape(x0 + 4, 112, 64, 13, bunk, 6, 0, GOLD, 0, 3); r.hard(x0 - 2, 92, x0 + 75, 127); r.cat(x0 + 36, 107, 'sleep'); r.cat(x0 + 36, 67, 'sleep')
    x1 = 320 if side_ < 0 else 64; case(r, x1 - 26, TOP + 10, 52, 50, ('shell', 'rope', 'jar', 'lure'), seed, OAK, 2); low_table(r, x1 - 6, 160, 66, 18, None, lambda y: (bowl(x1 - 22, y, BLUE), wax(x1 - 4, y - 2, random.Random(3)), little_fish(x1 + 12, y - 5, 'd87a3c'), lamp(x1 - 2, y - 12, 30))); r.light(x1, 138, 80, .5); stool(r, x1 - 6, 184, ramp)
    seam([(30 if side_ > 0 else 354, 196), (44 if side_ > 0 else 340, 104)], OAK, 4, 4); nest_(r, 78 if side_ < 0 else 306, 184, ramp, 'groom'); r.closer(x1 - 6, 166); r.lanterns(192, 266 if side_ < 0 else 118, reach=124); r.light(192, 160, 140, .34); r.close()
def hulla(): hull_('hulla', BLUE, REDWOOD, RED, -1, 3)
def hullb(): hull_('hullb', TEAL, OAK, GOLD, 1, 6)


ALL = dict(tally=tally, exchange=exchange, loft=loft, kitchen=kitchen, light=light_, sun=sun, moon=moonroom, garden=garden, wool=wool, bread=bread, tower=tower, box=boxroom, hulla=hulla, hullb=hullb)
SWEETS = ('cup', 'shells', 'ices', 'cake', 'cocoa', 'flan', 'tea', 'pearls')
FLOOR = (SIDE + 5, TOP + 6, W - SIDE - 5, LOW - 2)
# Where a fire burns, and whether its flame is seen: the game sets it in motion.
FIRES = dict(kitchen=(192, 84, 0), sun=(192, 80, 1), bread=(192, 80, 0), cup=(193, 79, 1), cake=(196, 79, 1), cocoa=(192, 79, 1), tea=(192, 79, 1))


def one(name):
    """Its own rooms, and the sweet ones of paw_treats.py."""
    global OUTP
    if name in ALL: random.seed(name); ALL[name]()
    else: import paw_treats; random.seed(name); paw_treats.SWEET[name](); OUTP = paw_treats.OUTP
    im, hard, who, look = OUTP[name]; return name, im.tobytes(), hard, who, look


def rows(name, hard, who, look):
    u = lambda x, y: f'{(x - W / 2) / 24:.2f} {(H / 2 - y) / 24:.2f}'; box = lambda q: f'{u(q[0], q[3])} {(q[2] - q[0]) / 24:.2f} {(q[3] - q[1]) / 24:.2f}'
    return [f'room {name} {box(FLOOR)}'] + [f'hard {box(q)}' for q in hard] + [f'cat {u(x, y)} {how}' for x, y, how in who] + ([f'look {u(*look)}'] if look else []) + ([f'fire {u(*FIRES[name][:2])} {FIRES[name][2]}'] if name in FIRES else [])


if __name__ == '__main__':
    look_ = sys.argv[1:2] == ['look']; names = [n for n in sys.argv[3 if look_ else 1:] if n in ALL or n in SWEETS] or [*ALL, *SWEETS]; done = {}
    with multiprocessing.Pool(5) as pool_:
        for n, raw, *rest in pool_.imap_unordered(one, names, 1): done[n] = (Image.frombytes('RGB', (W, H), raw), *rest)
    if look_:
        n_ = 3; k = 2 if len(names) <= 4 else 1; out = Image.new('RGB', ((W * k + 6) * (2 if k == 2 else 3), (H * k + 6) * math.ceil(len(names) / (2 if k == 2 else 3))), (20, 24, 40)); cols = 2 if k == 2 else 3
        for i, n in enumerate(names):
            im = done[n][0].copy(); d = ImageDraw.Draw(im)
            if os.environ.get('EDGES'): [d.rectangle(q, outline=(255, 60, 60)) for q in done[n][1]]; [d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=(80, 255, 80)) for x, y, _ in done[n][2]]
            out.paste(im.resize((W * k, H * k), 0), (i % cols * (W * k + 6), i // cols * (H * k + 6)))
        out.save(sys.argv[2]); print(out.size)
    else:
        for n in names: done[n][0].quantize(220, method=Image.MAXCOVERAGE, kmeans=1, dither=Image.NONE).convert('RGB').save(os.path.join(kit.OUT, f'Paw_In_{n}.png'), optimize=True)
        with open(os.path.join(kit.OUT, 'PawRooms.txt'), 'w', newline='\n') as f: f.write('\n'.join(q for n in names for q in rows(n, *done[n][1:])) + '\n')
        print(len(names), 'rooms')
