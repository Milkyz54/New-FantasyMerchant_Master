"""The window that shows one thing from near by: a jeweller's case lined with buttoned green velvet, where the thing stands on a plinth in the
light of its grade; its name on a gilt plate, and below it a sheet of paper as long as there is something to say. Packed into ItemCard.png;
ItemCard.txt: name x y width height. UI/ItemCard/ItemCardPictures reads both. Shown at two screen pixels a dot, like ui.py. ItemCardPage.cs
uses the same places as the numbers below.
Run:  python3 showcase.py
"""
import math, random
from PIL import Image, ImageDraw
import kit, honours as hh
from kit import b, o, l, poly, c, mix
from clay import Clay, noise, _hash
from leaves import ramp
from honours import GOLD, SCARLET, LEAFY, start, hold, tone, dot, BAYER
from ui import PAPER, WALNUT, grain

W, TOP, MID, FOOT = 256, 150, 48, 22                          # the case above, a stretch of paper that is repeated, and the foot
CREST = 15                                                    # the frame begins below the ornament that carries the gem
CASE = (17, 28, 222, 114)                                     # the inside of the case: left, top, width, height
MIDDLE, STAND = W // 2, 119                                   # where the thing stands
BEAM = 14                                                     # how wide the timbers are
VELVET = ramp('04100e 081d19 0e2f28 164539 22604e 348066 56a688 96d2b2')
STONE = ramp('1a1418 2e2428 4c3e40 74625e a08c80 ccbaa4 f0e2c8')
GRADES = {                                                    # the gem, and the light behind the thing
    0: (ramp('3a1c08 74440f b0741c dea234 f8d068 fff2b8'), None),
    1: (ramp('27303c 485866 7690a0 a8c0ca d8e8ec ffffff'), ('9ab4bc', 'd6e6e6')),
    2: (ramp('08301a 125430 1f8246 44b45c 8ce088 dcfcc0'), ('4cc070', 'b8f4a4')),
    3: (ramp('0a1c50 143a88 2062c4 3c94ec 84c8fc dcf4ff'), ('4a9cf4', 'b0e0ff')),
    4: (ramp('2a0a4c 501888 8230c0 b45ce4 dc9cfc f8e0ff'), ('b064ec', 'eebcff')),
    5: (ramp('581c06 a04408 e07c10 fcb42c ffe078 fffbd8'), ('fcac3c', 'fff0a8')),
}



def timber(p, x0, y0, w, h, along, seed, base=.40, wrap=0):
    """Polished walnut, a little round. wrap: the grain meets itself after so many dots, for a piece that is repeated."""
    for y in range(h):
        for x in range(w):
            u, v, n = (x, y, h) if along == 'x' else (y, x, w)
            if wrap: a = u * math.tau / wrap; g = noise(3 * math.cos(a) + 9, 3 * math.sin(a) + v * .8 + 40, seed) * .6 + noise(9 * math.cos(a) + 30, 9 * math.sin(a) + v * 1.7, seed + 3) * .4
            else: g = noise(u * .055, v * .75, seed) * .6 + noise(u * .26, v * 1.7, seed + 3) * .4
            k = base + (g - .5) * .52 + .20 * math.sin((v + .6) / n * math.pi) - .20 * (v / n) + (.22 if v == 0 else -.16 if v == n - 1 else 0); dot(p, x0 + x, y0 + y, tone(WALNUT, max(0, min(1, k)), x0 + x, y0 + y, .6))


def gilt(p, x, y, n, along, cols=(GOLD[4], GOLD[2], GOLD[0])):
    """A gold thread: its light, its body and its shadow."""
    for i in range(n):
        for j, col in enumerate(cols): dot(p, x + (i if along == 'x' else j), y + (j if along == 'x' else i), col)


def stud(p, x, y):
    for dx, dy, col in ((-1, -2, GOLD[0]), (0, -2, GOLD[0]), (-2, -1, GOLD[0]), (-2, 0, GOLD[0]), (1, -1, GOLD[0]), (1, 0, GOLD[0]), (-1, 1, GOLD[0]), (0, 1, GOLD[0]), (-1, -1, GOLD[5]), (0, -1, GOLD[4]), (-1, 0, GOLD[3]), (0, 0, GOLD[2])): dot(p, x + dx, y + dy, col)


def leaf_corner():
    """Gilt leaves that hold a corner of the frame."""
    q = Clay(34, 34); g = q.lump(soft=1.1, gloss=1); g.limb(GOLD, (4, 4, 3.6), (15, 4.4, 2.5), (25, 5.8, 1.1)); g.limb(GOLD, (4, 4, 3.6), (4.4, 15, 2.5), (5.8, 25, 1.1))
    for s in (0, 1):
        t = lambda x, y, r: (y, x, r) if s else (x, y, r); f = q.lump(z=2, soft=.8, gloss=1); f.limb(GOLD, t(8, 5, 2.4), t(15, 8.6, 1.7), t(19, 6.6, .8)); f.limb(GOLD, t(17, 4.6, 1.6), t(23, 7.6, 1.1), t(26.5, 6.2, .6))
    r = q.lump(z=5, gloss=1.2); r.ball(LEAFY, 6.4, 6.4, 3.4, rz=2.4); q.fire(); part = kit.im
    return [part, part.transpose(Image.FLIP_LEFT_RIGHT), part.transpose(Image.FLIP_TOP_BOTTOM), part.transpose(Image.ROTATE_180)]


def lining(p, x0, y0, w, h):
    """Velvet over padding, held by gilt buttons. The light comes from above the thing and dies away towards the sides."""
    A, E = 15., 11.                                                       # half a cushion: wide, high
    puff = lambda x, y: math.sqrt(max(0, math.sin(math.pi * (((x - MIDDLE + .5) / A + (y - y0) / E) / 2 % 1)) * math.sin(math.pi * (((x - MIDDLE + .5) / A - (y - y0) / E) / 2 % 1))))
    for y in range(y0, y0 + h):
        for x in range(x0, x0 + w):
            u, v = x - MIDDLE + .5, y - y0; cone = max(0, 1 - abs(u) / (30 + v * .55)); lit = .30 + .34 * cone ** .8 - .16 * (v / h) - .20 * max(0, abs(u) / (w / 2) - .35)
            slope = puff(x - 1, y - 1.2) - puff(x + 1, y + 1.2); deep = puff(x, y); k = lit + slope * .42 - (.20 if deep < .16 else .07 if deep < .34 else 0); dot(p, x, y, tone(VELVET, max(0, min(1, k)), x, y, .75))
    n = 0
    for j in range(-1, int(h / E) + 2):
        for i in range(-10, 11):
            if (i + j) % 2: continue
            x, y = round(MIDDLE - .5 + i * A), round(y0 + j * E)
            if x0 + 2 < x < x0 + w - 3 and y0 + 3 < y < y0 + h - 4:
                far = max(0, 1 - abs(x - MIDDLE) / 120) * (1 - (y - y0) / h * .4); q = 1 + round(far * 2)
                for dx, dy, col in ((0, 0, GOLD[q]), (1, 0, GOLD[max(0, q - 1)]), (0, 1, GOLD[max(0, q - 1)]), (1, 1, GOLD[0]), (0, 0, GOLD[min(5, q + 1)])): dot(p, x + dx, y + dy, col)


def shelf(p, x0, y, w, h):
    """The polished floor of the case, with the light of the thing on it."""
    for j in range(h):
        for x in range(x0, x0 + w):
            far = abs(x - MIDDLE) / (w / 2); k = .30 + (noise(x * .05, j * .8, 31) - .5) * .34 + .30 * max(0, 1 - far * 1.5) * (1 - j / h * .5) - .16 * far + (.30 if j == 0 else -.10 if j == 1 else 0); dot(p, x, y + j, tone(WALNUT, max(0, min(1, k)), x, y + j, .6))


def curtain(p, side):
    """Velvet drawn aside and held by a cord."""
    x0, y0, w, h = CASE; tie = y0 + 62
    for y in range(y0, y0 + h - 10):
        v = (y - y0) / (tie - y0); wide = 34 - 19 * min(1, v) ** 1.7 if v < 1 else 15 + 9 * min(1, (y - tie) / 16) ** .7
        for i in range(math.ceil(wide)):
            x = x0 + i if side == 0 else x0 + w - 1 - i; t = i / wide; fold = math.sin(t * math.pi * 4.2 + (1 - abs(1 - v)) * .5); k = .40 + .26 * fold - .20 * t - .10 * (y - y0) / h + (.16 if i >= wide - 1.4 else 0) - (.26 if y > tie + 14 and y > y0 + h - 14 else 0)
            dot(p, x, y, tone(SCARLET_CLOTH, max(0, min(1, k)), x, y, .7))
        i = math.ceil(wide)                                               # its shadow on the lining
        for s, dim in ((0, .55), (1, .38), (2, .2)): dot(p, x0 + i + s if side == 0 else x0 + w - 1 - i - s, y, '020605', round(255 * dim))
    for j, (n, cols) in enumerate(((17, (GOLD[4], GOLD[3])), (18, (GOLD[3], GOLD[2])), (18, (GOLD[2], GOLD[1])), (17, (GOLD[1], GOLD[0])))):
        for i in range(n): x = x0 + i if side == 0 else x0 + w - 1 - i; dot(p, x, tie - 2 + j, cols[(i + j) % 3 == 0])
    for y in range(9):                                                    # the tassel
        for i in range(5 if y > 2 else 3):
            x = 14 - (y > 2) + i; x = x0 + x if side == 0 else x0 + w - 1 - x; dot(p, x, tie + 2 + y, GOLD[4] if y < 2 else GOLD[0] if y == 2 else (GOLD[3], GOLD[1], GOLD[2])[(i + y // 5) % 3])


SCARLET_CLOTH = ramp('1e060c 3c0b16 621424 8e2232 b63a40 d8685c f2a488')


def valance(p):
    """The short curtain above, in seven folds with a gold fringe."""
    x0, y0, w, _ = CASE; folds = 7
    for x in range(w):
        t = (x + .5) / w * folds; f = t % 1; deep = 9 + 8 * math.sin(f * math.pi)
        for y in range(int(deep)): k = .50 + .22 * math.sin((y / deep * 2.4 + abs(f - .5) * 2.2) * math.pi) - .20 * abs(f - .5) * 2 - (.24 if y == 0 else .10 if y == 1 else 0) - (.20 if min(f, 1 - f) < .05 else 0); dot(p, x0 + x, y0 + y, tone(SCARLET_CLOTH, max(0, min(1, k)), x0 + x, y0 + y, .7))
        for j in range(5):
            y = int(deep) + j
            if j == 4 and x % 2: continue
            dot(p, x0 + x, y0 + y, GOLD[4] if j == 0 else GOLD[1] if j == 1 else (GOLD[3], GOLD[1], GOLD[2])[x % 3])
        for j in range(3):
            y = y0 + int(deep) + 5 + j
            if p[x0 + x, y][3] == 0: dot(p, x0 + x, y, '020605', (128, 86, 40)[j])


def disc(p, cx, cy, rx, ry, col):
    """An ellipse whose colour is asked for every dot: col(x across -1..1, y -1..1)."""
    for y in range(math.floor(cy - ry), math.ceil(cy + ry) + 1):
        for x in range(math.floor(cx - rx), math.ceil(cx + rx) + 1):
            u, v = (x + .5 - cx) / rx, (y + .5 - cy) / ry
            if u * u + v * v <= 1: dot(p, x, y, col(u, v, x, y))


def drum(p, cx, cy, rx, ry, high, cols, base=.44):
    """The upright side of a round step."""
    for x in range(math.floor(cx - rx), math.ceil(cx + rx) + 1):
        u = (x + .5 - cx) / rx
        if abs(u) > 1: continue
        y0 = cy + ry * math.sqrt(1 - u * u)
        for j in range(high + 1):
            y = round(y0) + j - 1; k = base + .30 * math.cos((u + .42) * 2.2) - .10 * j / high; k += .22 if j == 1 else -.30 if j == high else 0; dot(p, x, y, tone(cols, max(0, min(1, k)), x, y, .6))


def plinth(p):
    """Two round steps, gilt at the rims, with a velvet top on which the thing stands."""
    cx, y = MIDDLE, STAND
    for j in range(-3, 9):                                                # shadow on the floor
        for x in range(cx - 66, cx + 66):
            k = 1 - ((x + .5 - cx) / 64) ** 2 - ((j - 3) / 5.5) ** 2; yy = y + 9 + j
            if k > 0 and (k > .4 or (x + yy) % 2): dot(p, x, yy, '0a0406', 150)
    drum(p, cx, y + 5, 54, 6.4, 5, STONE, .40); disc(p, cx, y + 5, 54, 6.4, lambda u, v, x, y_: tone(GOLD, .74 - .28 * u - .1 * v, x, y_, .6) if u * u + v * v > .90 else tone(STONE, .60 - .22 * u + (noise(x * .2, y_ * .7, 4) - .5) * .3, x, y_, .6))
    drum(p, cx, y, 44, 5.6, 5, STONE, .46); disc(p, cx, y, 44, 5.6, lambda u, v, x, y_: tone(GOLD, .82 - .30 * u - .1 * v, x, y_, .6) if u * u + v * v > .86 else tone(SCARLET_CLOTH, .50 + .22 * max(0, 1 - abs(u) * 1.3) - .14 * u + (noise(x * .5, y_ * 1.4, 7) - .5) * .18, x, y_, .7))


def top():
    start('top', W, TOP); p = kit.im.load(); y0 = CREST; x0, cy, cw, ch = CASE
    b(1, y0, W - 2, TOP - y0, '0c0608'); timber(p, 2, y0 + 1, W - 4, BEAM, 'x', 3, .44); timber(p, 2, y0 + BEAM + 1, BEAM, TOP - y0 - BEAM - 1, 'y', 5, .46); timber(p, W - 2 - BEAM, y0 + BEAM + 1, BEAM, TOP - y0 - BEAM - 1, 'y', 9, .38)
    lining(p, x0, cy, cw, ch - 18); shelf(p, x0, cy + ch - 18, cw, TOP - cy - ch + 18)
    gilt(p, x0 - 2, cy - 3, cw + 4, 'x'); gilt(p, x0 - 3, cy - 3, TOP - cy + 3, 'y'); gilt(p, x0 + cw, cy - 3, TOP - cy + 3, 'y', (GOLD[3], GOLD[1], GOLD[0]))
    for x in list(range(46, MIDDLE - 38, 18)) + list(range(W - 47, MIDDLE + 38, -18)): stud(p, x, y0 + 7)
    for y in range(y0 + 44, TOP - 26, 18): stud(p, 8, y); stud(p, W - 8, y)
    a, e, _, _ = leaf_corner(); im = hh.kinds['top']; im.alpha_composite(a, (0, y0 - 2)); im.alpha_composite(e, (W - 34, y0 - 2))


def front():
    """What hangs and stands before the light: the curtains, the plinth, and the ornament over the frame."""
    start('front', W, TOP); im = kit.im; p = im.load(); [curtain(p, s) for s in (0, 1)]; valance(p); plinth(p); im.alpha_composite(crest(), (MIDDLE - 46, 0)); kit.im = im


def crest():
    """Two gilt scrolls that hold the setting of the gem."""
    q = Clay(92, 34)
    for s in (0, 1):
        X = lambda v: 91 - v if s else v; g = q.lump(soft=1, gloss=1); g.limb(GOLD, (X(36), 20, 5), (X(26), 22, 4.4), (X(16), 21.6, 3.4), (X(8), 19, 2.4), (X(4.4), 15.4, 1.8), (X(7), 12.2, 1.5), (X(10), 14, 1.3))
        f = q.lump(z=2, soft=.8, gloss=1); f.limb(GOLD, (X(33), 13, 3.6), (X(26), 11.6, 2.8), (X(20.6), 13.4, 1.9), (X(18), 11, 1.2)); f.limb(GOLD, (X(27), 24, 2.4), (X(20), 26, 1.7), (X(14.6), 24.8, 1)); q.lump(z=5, gloss=1).ball(GOLD, X(9.4), 15.4, 2.2, rz=2); q.lump(z=5, gloss=1).ball(LEAFY, X(25.4), 18, 2.6, rz=2)
    r = q.lump(z=3, soft=1, gloss=1); r.ball(GOLD, 45.5, 16, 14.6, 14.6, rz=5); q.fire(); p = kit.im.load()
    for y in range(34):                                                   # the hollow in which the gem sits
        for x in range(92):
            d = math.hypot(x - 45.5, y - 15.5)
            if d < 10.8: dot(p, x, y, '1a0c06' if d > 9.6 else '2c1608')
    return kit.im


def gem(g):
    """Cut round, seen from the front: a table, eight facets round it and the girdle."""
    cols, _ = GRADES[g]; start(f'gem-{g}', 21, 21); p = kit.im.load(); R = 10
    for y in range(21):
        for x in range(21):
            u, v = x - 10, y - 10; d = math.hypot(u, v); a = math.atan2(v, u)
            if d > R + .2: continue
            if g == 0:                                                    # no grade: a plain gilt boss with the merchant's mark
                k = .56 - .032 * (u + v) + (.18 if 7 < d < 8.4 and u + v < 0 else -.18 if 7 < d < 8.4 else 0) - (.34 if d > 9.4 else 0); mark = (abs(u) <= 3 and v in (-4, -3)) or (abs(u) <= 1 - (u == 1) and -4 <= v <= 4) ; k = k - .42 if mark else k
                dot(p, x, y, tone(cols, max(0, min(1, k)), x, y, .4)); continue
            part = math.floor(a / (math.pi / 4) + .5) * math.pi / 4; flat = d * math.cos(a - part)                                # distance along the middle of this facet
            if d > 9.4: k = .10
            elif flat < 4.6: k = .62 - .045 * (u + v) + (.14 if u + v < -3 else 0)
            else: k = .46 + .36 * math.cos(part + 2.3) + (.12 if (a - part) > 0 else -.06) - .02 * (flat - 5)
            if abs(flat - 4.6) < .5: k += .20 if u + v < 1 else -.12
            dot(p, x, y, tone(cols, max(0, min(1, k)), x, y, .35))
    if g: [dot(p, x, y, 'ffffff') for x, y in ((6, 5), (7, 5), (6, 6), (5, 7))]


def halo(g, f):
    """The light of the grade behind the thing: soft rays, three breaths of it. Seen through, so that the lining stays."""
    w, h = 150, 92; start(f'halo-{g}-{f}', w, h); p = kit.im.load(); cx, cy = w / 2, 50; near, inner = GRADES[g][1]; power = (0, .42, .62, .74, .84, 1.)[g]
    for y in range(h):
        for x in range(w):
            u, v = x + .5 - cx, y + .5 - cy; d = math.hypot(u, v * 1.08); a = math.degrees(math.atan2(v, u)) + f * 7.5; ray = .5 + .5 * math.cos(math.radians(a * 16)); fall = max(0, 1 - d / 72)
            k = fall ** 1.5 * (.62 + (.38 * ray if g > 1 else 0) * min(1, d / 18)) * power + (max(0, 1 - d / 30) ** 2 * .26 * power); k = math.floor(k * 9 + (BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16) / 9
            if k > 0: dot(p, x, y, mix(near, inner, min(1, k * 1.15)), min(235, round(255 * k * .86)))


def ribbon(g):
    """The sash with the name of the grade, folded over the edge of the case."""
    cols = GRADES[g][0]; w, h = 66, 21; start(f'grade-{g}', w, h); p = kit.im.load()
    for y in range(4, 21):                                                # the end behind, folded back
        for x in range(0, 6):
            if y - 4 >= x * .9 and y < 21 - (x < 2) * 0: dot(p, x, y, cols[0])
    for y in range(17):
        for x in range(w):
            notch = 6 - abs(y - 8) * .75
            if x > w - 1 - notch: continue
            k = .52 - .12 * (y / 16) + (.18 if y == 1 else -.20 if y == 15 else 0) + (noise(x * .3, y * .9, 3) - .5) * .12 - .34 * max(0, 1 - x / 9) + .10 * math.sin(x * .17 + 1.2); dot(p, x, y, cols[0] if y in (0, 16) or x > w - 2 - notch or x == 0 else cols[4] if y in (2, 14) and x % 4 < 2 else tone(cols[1:4], max(0, min(1, k)), x, y, .5))


def count():
    """The tag that says how many there are, on a string."""
    w, h = 44, 22; start('count', w, h); p = kit.im.load(); l([(37, 9), (40, 4), (43, 0)], 'd8b880'); l([(38, 9), (41, 4)], '7a5830')
    for y in range(5, 22):
        for x in range(0, 42):
            cut = max(0, 5 - min(y - 5, 21 - y)) if x > 30 else max(0, 1 - min(y - 5, 21 - y)); far = 41 - x
            if far < cut or (x == 0 and y in (5, 21)): continue
            edge = x == 0 or y in (5, 21) or far <= cut; hole = math.hypot(x - 36, y - 13); k = .74 + (noise(x * .2, y * .3, 5) - .5) * .34 - (.12 if y > 18 else 0); dot(p, x, y, '4a2c14' if edge or 1.2 < hole < 2.4 else '1a0c08' if hole <= 1.2 else tone(PAPER, k, x, y, .6))


def paper(p, x0, y0, w, h, wrap, seed=3, top_=False):
    """Old paper that lies between the timbers: fibres, a stain here and there, darker where it goes under the wood."""
    for y in range(h):
        a = y * math.tau / wrap
        for x in range(w):
            e = min(x, w - 1 - x); k = .67 + (noise(.8 * math.cos(a) + x * .07 + 8, .8 * math.sin(a) + 8, seed) - .5) * .34 + (noise(1.9 * math.cos(a) + x * .21, 1.9 * math.sin(a) + 30, seed + 2) - .5) * .20 + (noise(4.6 * math.cos(a) + x * .55, 4.6 * math.sin(a) + 50, seed + 4) - .5) * .14
            k -= .44 if e == 0 else .26 if e == 1 else .16 * max(0, 1 - e / 11); dot(p, x0 + x, y0 + y, tone(PAPER, max(0, min(1, k)), x, y, .7))


def mid():
    """A stretch of the paper with the timbers at its sides. It is laid one below the other, so its foot goes on in its head."""
    start('mid', W, MID); p = kit.im.load(); x0, _, cw, _ = CASE; b(1, 0, W - 2, MID, '0c0608'); timber(p, 2, 0, BEAM, MID, 'y', 5, .46, MID); timber(p, W - 2 - BEAM, 0, BEAM, MID, 'y', 9, .38, MID)
    gilt(p, x0 - 3, 0, MID, 'y'); gilt(p, x0 + cw, 0, MID, 'y', (GOLD[3], GOLD[1], GOLD[0])); paper(p, x0, 0, cw, MID, MID); stud(p, 8, MID // 2); stud(p, W - 8, MID // 2)


def foot():
    start('foot', W, FOOT); p = kit.im.load(); x0, _, cw, _ = CASE; edge = FOOT - BEAM - 4
    b(1, 0, W - 2, FOOT, '0c0608'); timber(p, 2, 0, BEAM, FOOT - 1, 'y', 5, .46, MID); timber(p, W - 2 - BEAM, 0, BEAM, FOOT - 1, 'y', 9, .38, MID); timber(p, 2, FOOT - BEAM - 1, W - 4, BEAM, 'x', 7, .36)
    paper(p, x0, 0, cw, edge, MID); gilt(p, x0 - 3, 0, edge + 2, 'y'); gilt(p, x0 + cw, 0, edge + 2, 'y', (GOLD[3], GOLD[1], GOLD[0])); gilt(p, x0 - 2, edge, cw + 4, 'x', (GOLD[1], GOLD[3], GOLD[0]))
    for x in range(x0, x0 + cw): dot(p, x, edge - 1, PAPER[0])
    im = kit.im; _, _, a, e = leaf_corner(); im = hh.kinds['foot']; im.alpha_composite(a.crop((0, 34 - FOOT, 34, 34)), (0, 0)); im.alpha_composite(e.crop((0, 34 - FOOT, 34, 34)), (W - 34, 0)); p = im.load()
    for x in range(46, W - 40, 18): stud(p, x, FOOT - 8)
    kit.im = im


def plate():
    """The gilt plate with the name. It lies over the seam between the case and the paper, wider than the frame."""
    w, h = W, 36; start('plate', w, h); p = kit.im.load(); y1, x0, x1 = 28, 13, w - 14
    for y in range(4):                                                    # its shadow on the paper
        for x in range(18, w - 18):
            if y < 3 or (x + y) % 2: dot(p, x, y1 + 2 + y, '2a1608', (130, 84, 44, 24)[y])
    for y in range(1, y1 + 2):
        for x in range(x0, x1 + 1):
            e = min(x - x0, x1 - x, y - 1, y1 + 1 - y); cut = min(x - x0, x1 - x) + min(y - 1, y1 + 1 - y)
            if cut < 4: continue
            if e == 0 or cut < 6: dot(p, x, y, GOLD[0]); continue
            if e < 4 or cut < 11: k = .74 - .52 * (y / y1) + (noise(x * .16, y * .5, 5) - .5) * .20 + (.22 if e == 1 else -.24 if e == 3 else 0); dot(p, x, y, tone(GOLD, max(.08, min(1, k)), x, y, .5)); continue
            if e == 4 or cut < 13: dot(p, x, y, '08100e'); continue
            k = .30 + (noise(x * .05, y * .8, 12) - .5) * .20 + .16 * max(0, 1 - abs(x - w / 2) / 90) - .10 * (y / y1) + (-.12 if e == 5 else 0); dot(p, x, y, tone(VELVET, max(0, k), x, y, .5))
    im = kit.im
    for s in (0, 1):                                                      # gilt leaves that grip the frame
        q = Clay(32, 34); X = lambda v: 31 - v if s else v; g = q.lump(soft=1, gloss=1); g.limb(GOLD, (X(22), 15, 5.2), (X(12), 15, 5), (X(5), 15, 3)); f = q.lump(z=2, soft=.8, gloss=1)
        for d in (-1, 1): f.limb(GOLD, (X(20), 15 + d * 5, 3.2), (X(11), 15 + d * 11, 2.3), (X(4), 15 + d * 11.6, 1.3), (X(3), 15 + d * 8, .9))
        q.lump(z=6, gloss=1.2).ball(LEAFY, X(14.4), 15, 4, rz=3); q.fire(); im.alpha_composite(kit.im, (w - 32 if s else 0, 0))
    kit.im = hh.kinds['plate'] = im


def rule():
    """The line under the kind of thing: an ornament in the middle, thinning out to both sides."""
    w, h = 204, 9; start('rule', w, h); p = kit.im.load(); ink = 'a87c48'
    for x in range(w):
        far = abs(x - (w - 1) / 2)
        if far < 12: continue
        if far < 84 or x % (2 if far < 94 else 3) == 0: dot(p, x, 4, ink); dot(p, x, 5, 'fff4d8', 150)
    for s in (-1, 1):
        for i, r in ((13, 1), (18, 0)): [dot(p, round((w - 1) / 2 + s * i + a), 4 + e, ink) for a in range(-r, r + 1) for e in range(-r, r + 1) if abs(a) + abs(e) <= r]
    for y in range(9):
        for x in range(w):
            d = abs(x - (w - 1) / 2) * .8 + abs(y - 4)
            if d < 4.4: dot(p, x, y, GOLD[1] if d > 3.2 else GOLD[4] if x + y < (w - 1) / 2 + 4 else GOLD[2])


def leader():
    """The dots that lead from a word to its number; the game shows as much of it as there is room."""
    start('leader', 200, 1); p = kit.im.load(); [dot(p, x, 0, 'b48c5c') for x in range(1, 200, 4)]


PALETTE = dict(zip('.kKgGyYwWrRpbBcnNlLuUoOaASsmM', ('', '2a1610', '4a2a18', '7a4a12', 'b87a1c', 'e8ac34', 'fcdc78', 'fff8e0', 'd8ccb8', '8c1c24', 'd0403c', 'f49078', '1c4a8c', '3c8cd4', '9cdcfc', '1c5c30', '48a048',
                                                        'a0dc68', 'd8f8a0', '5c2c84', 'a860d0', '9c5410', 'e8882c', '5a5a68', '8e94a4', 'c4ccd8', 'f0f4f8', '6e3f29', 'a8704a')))
ICONS = {
    'coin': '...kkkkk... ..kgyyygk.. .kgyYYyygk. kgyYkkkyygk kgyyYkyyygk kgyyYkyyygk kgyyYkyygGk kgyyYkyyGGk .kgyyyyGGk. ..kgGGGGk.. ...kkkkk...',
    'hammer': '..kkkkkk... .kAsSSsAk.. kasSSsaAAk. kaAssaakkk. .kkkkMmk... ....kMmk... ....kMmk... ....kMmk... ....kMmk... ....kmmk... .....kk....',
    'shield': '.kkkkkkkkk. kGyyyyyyyGk kyBBBcbbbyk kyBBccbbbyk kyBBBcbbbyk kyBBBcbbbyk .kyBBcbbyk. .kyBBcbbyk. ..kyBbbyk.. ...kyyyk... ....kkk....',
    'plan': 'kkkkkkkkkkk kBBBBBBBBBk kBcBcBcBcBk kBBBBBBBBBk kBcwwwwwcBk kBBwBBBwBBk kBcwBcBwcBk kBBwwwBwBBk kBcBcBcBcBk kBBBBBBBBBk kkkkkkkkkkk',
    'price': '.....kkkkk. ....kwwwwWk ...kwwkkwWk ..kwwwkkwWk .kwwyywwwWk kwwyGGywwWk kwwwyywwWk. .kwyGGywWk. ..kwyywWk.. ...kwwWk... ....kkk....',
    'up': '.....k..... ....kLk.... ...kLlNk... ..kLllNNk.. .kLlllNNNk. kkkkllNkkkk ...kllNk... ...kllNk... ...kllNk... ...kNNNk... ...kkkkk...',
    'down': '...kkkkk... ...kpRRk... ...kpRRk... ...kpRRk... ...kpRRk... kkkkpRRkkkk .kpRRRRrrk. ..kpRRRrk.. ...kpRrk... ....krk.... .....k.....',
    'days': '.kk.....kk. kkakkkkkakk kRRRRRRRRRk krrrrrrrrrk kwwwwwwwwwk kwkwkwkwkWk kwwwwwwwwWk kwkwkwkwkWk kwwwwwwwwWk kWWWWWWWWWk kkkkkkkkkkk',
    'star': '.....k..... ....kyk.... ....kYk.... kkkkYYykkkk kyYYYYyyyGk .kyYYYyyGk. ..kYYyyyk.. ..kYyyyGk.. .kYyyGyyGk. .kyGkkkGGk. .kkk...kkk.',
    'plus': '...kkkkk... ...klLNk... ...kllNk... kkkkllNkkkk kLllllllLNk klllllllNNk kNNNllNNNNk kkkkllNkkkk ...kllNk... ...kNNNk... ...kkkkk...',
    'heart': '.kkk...kkk. kpRRk.kRRrk kpwRRkRRRrk kpRRRRRRRrk kRRRRRRRRrk kRRRRRRRrrk .kRRRRRrrk. ..kRRRrrk.. ...kRrrk... ....krk.... .....k.....',
    'bolt': '......kkkk. .....klLLk. ....klLLk.. ...klLLk... ..klLLkkkk. .kllllLLLk. .kkkklLLk.. ...klLLk... ..klLkk.... .klkk...... .kk........',
    'basket': '...kkkkk... ..kMkkkMk.. .kMk...kMk. .kMwWkwWMk. kkwwWwwwWkk kMMMMMMMMmk kmMmMmMmMmk .kMmMmMmMk. .kmMmMmMmk. ..kmmmmmk.. ...kkkkk...',
    'wheat': '.....kk.... ....kYyk... .kk.kyGk.kk kYykkyGkkYk kyGYkyGkYyk .kGykyGkyGk ..kkYyGykk. ..kYkyGkyk. ...kGyGGk.. ....kNk.... ....kNk....',
    'flag': '.kk........ kMkkkkk.... kMRRRRkkkk. kMRpRRRRRRk kMRRRRRrrk. kMRRRrrrk.. kMkkkrrrrk. kMk..kkkkkk kMk........ kMk........ .k.........',
    'cap': '.....k..... ....kyk.... .kkkkykkkk. kyyyyyyyyyk .k.k.k.k.k. .kk..k..kk. kYk..k..kYk kyyk.k.kyyk kkkk.k.kkkk ...kkkkk... ..kyyyyyk..',
    'note': '.kkkkkkkk.. kwwwwwwwWk. kwkkkkkwwWk kwwwwwwwwWk kwkkkkkkwWk kwwwwwwwwWk kwkkkkkwwWk kwwwwwwwwWk kwkkkkwwwWk kWWWWWWWWWk .kkkkkkkkk.',
    'warn': '.....k..... ....kyk.... ....kYk.... ...kYkyk... ...kYkyk... ..kYykyyk.. ..kYykyyk.. .kYyyyyyGk. .kYyykyyGk. kYyyyyyyGGk kkkkkkkkkkk',
    'sword': '........kkk .......kSsk ......kSsak .....kSsak. ....kSsak.. .kkkSsak... .kykkak.... ..kyyk..... .kMkkyk.... kMmk.kk.... kkk........',
    'boot': '..kkkkk.... ..kmMMk.... ..kmMMk.... .kkmMMk.... kwkmMMk.... kwwkMMkkk.. .kwwkMMMMkk ..kkmMMMMMk ..kmmmmmmmk ..kkkkkkkkk ...........',
}


def icons():
    for name, rows in ICONS.items():
        rows = rows.split(); assert len(rows) == 11 and all(len(r) == 11 for r in rows), (name, [len(r) for r in rows]); start('ic-' + name, 11, 11); p = kit.im.load()
        for y, r in enumerate(rows):
            for x, ch in enumerate(r):
                if ch != '.': dot(p, x, y, PALETTE[ch])
    start('point', 5, 5); p = kit.im.load()
    for y in range(5):
        for x in range(5):
            d = abs(x - 2) + abs(y - 2)
            if d <= 2: dot(p, x, y, GOLD[0] if d == 2 else GOLD[4] if x + y < 4 else GOLD[2])


def twinkle():
    for f, r in enumerate((1, 2, 4, 2)):
        start(f'twinkle-{f}', 9, 9); p = kit.im.load()
        for i in range(-r, r + 1):
            for x, y in ((4 + i, 4), (4, 4 + i)): dot(p, x, y, 'fffbe0' if abs(i) < 2 else 'ffe9a0')
        dot(p, 4, 4, 'ffffff')


def main():
    top(); front(); mid(); foot(); plate(); [gem(g) for g in GRADES]; [halo(g, f) for g in range(1, 6) for f in range(3)]; [ribbon(g) for g in range(1, 6)]; count(); rule(); leader(); icons(); twinkle()
    start('under', 60, 7); p = kit.im.load()
    for y in range(7):
        for x in range(60):
            k = 1 - ((x - 29.5) / 30) ** 2 - ((y - 3) / 3.6) ** 2
            if k > 0 and (k > .45 or (x + y) % 2): dot(p, x, y, '140408', 96)
    pack()


def pack():
    """Every piece lies in a rim of its own colours, so that nothing of its neighbour shines in where a dot is not a whole number of pixels."""
    sheet_w = 512; x = y = tall = 0; at = {}; order = sorted(hh.order, key=lambda k: (-hh.kinds[k].height, -hh.kinds[k].width))
    for n in order:
        w, h = hh.kinds[n].size
        if x + w + 2 > sheet_w: x, y, tall = 0, y + tall, 0
        at[n] = (x + 1, y + 1); x += w + 2; tall = max(tall, h + 2)
    out = Image.new('RGBA', (sheet_w, (y + tall + 3) // 4 * 4))
    for n, (a, e) in at.items():
        im = hh.kinds[n]; w, h = im.size
        for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)): out.paste(im, (a + dx, e + dy))
        if n == 'mid': out.paste(im.crop((0, h - 1, w, h)), (a, e - 1)); out.paste(im.crop((0, 0, w, 1)), (a, e + h))
        out.paste(im, (a, e))
    out.save(kit.OUT + '/ItemCard.png', optimize=True)
    with open(kit.OUT + '/ItemCard.txt', 'w', newline='\n') as f: f.writelines('%s %d %d %d %d\n' % (n, *at[n], *hh.kinds[n].size) for n in hh.order)
    print(out.size, len(at), 'pictures')


if __name__ == '__main__': hh.order.clear(); hh.kinds.clear(); main()
