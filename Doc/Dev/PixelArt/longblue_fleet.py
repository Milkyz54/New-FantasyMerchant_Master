"""The Overdue Fleet: a tax office that floats, on three hulls with red sails, and what it throws.

    lf_<ship>_back_<side>, _front_<side>, _sail_<side>-0..3, _foam_<side>-0..3     <ship> is big (Final Notice) or small (First and Second Reminder: _front1_, _front2_)
    lf_ring-0..11   where a ball will land: the inner ring closes in one second and two tenths
    lf_ball-0..3, lf_shade, lf_puff-0..6, lf_spout-0..8, lf_bill-0..3, lf_glint-0..3 (the light of Lantern Rock on the water)

Shapes are mirrored for <side> l, light is not: it always falls from the upper left. No outlines.
Run from this folder with Pillow installed:  python3 longblue_fleet.py          writes LongBlueFleet.png and .txt
"""
import math, os, random, sys, tempfile
from PIL import Image
import kit, longblue as lb
from clay import noise
from kit import b, l, mix, o
from vista import clip, hx, ramp

HULL = ramp('160a14 2c1224 4a1c32 6c2c40 924650 bc7464')
PLANK = ramp('2c1618 4a2822 6c402e 8c5a3c b07c50 d4a670')
RED = ramp('4e0c1c 7c1626 aa2832 d2443e ec7054 ffae88')
DEEP = ramp('3c0a1a 5e1022 841c2c a83036 ca5046 e88a6a')
CREAM, GOLDEN = ramp('7a5a50 b09078 dcc09c f0dcb8 fff0d0 fffaec'), ramp('6a3a14 9c6420 cc9030 eebc4c ffe08a fff6cc')
PANE = ('ffb84a', 'ffdc84', 'fff6cc')


def tone(rows, t): return rows[int(clip(t, 0, .999) * len(rows))] + (255,)


class Ship:
    """x runs from the stern to the bow in dots; way is -1 for a ship that sails left. k is her size: 1 is as long as Captain Wake's boat."""
    def __init__(s, way, k, high):
        s.way, s.k = way, k; s.LONG, s.TALL = round(388 * k), round(high * k); s.STERN, s.BOW, s.FOOT = round(24 * k), round(346 * k), round((high - 92) * k); kit.begin(s.LONG, s.TALL); s.px = kit.im.load()

    def x(s, x): return x if s.way > 0 else s.LONG - 1 - x

    def u(s, x): return (x - s.STERN) / (s.BOW - s.STERN)

    def half(s, x):
        u = s.u(x)
        if u <= 0 or u >= 1: return 0
        return 31 * s.k * (1 if .10 < u < .60 else math.sqrt(1 - ((.10 - u) / .10) ** 2) * .35 + .65 if u <= .10 else (1 - ((u - .60) / .40) ** 2) ** .60)

    def lift(s, x): u = s.u(x); return s.k * (32 * max(0, (u - .58) / .42) ** 1.9 + 20 * max(0, (.30 - u) / .30) ** 1.4)

    def back(s, x): return s.FOOT - s.half(x) - s.lift(x)

    def front(s, x): return s.FOOT + s.half(x) - s.lift(x)

    def keel(s, x): u = s.u(x); return s.FOOT + 74 * s.k - 42 * s.k * abs(2 * u - 1) ** 4.0

    def put(s, x, y, c):
        X, Y = int(s.x(x)), int(y)
        if 0 <= X < s.LONG and 0 <= Y < s.TALL: s.px[X, Y] = c if len(c) == 4 else c + (255,)

    def block(s, x, y, w, h, c):                                                             # w to the bow, h down
        c = hx(c) + (255,) if isinstance(c, str) else c; [s.put(x + i, y + j, c) for i in range(int(w)) for j in range(int(h))]

    def rope(s, a, e, c='3a2028'): l([(s.x(a[0]), a[1]), (s.x(e[0]), e[1])], c, 1)

    def house(s): return s.STERN + round(2 * s.k), s.STERN + round(90 * s.k), round(36 * s.k)     # the office on the stern: from, to, how high

    # ---- behind the crew: far rail, planks, the roof of the office with its far wall
    def deck(s):
        k = s.k; rail = round(16 * k)
        for x in range(s.STERN, s.BOW + 1):
            a, z = s.back(x), s.front(x); X = s.x(x)
            for y in range(int(a) - rail, int(z) + 1):
                if y < a:
                    q = y - (a - rail); post = x % 20 < 3; c = tone(HULL, .98 if q < 2 else .60 if q < 3 else (.64 if x % 20 == (0 if s.way > 0 else 2) else .48 if post else .34 - q * .012 + (noise(X * .08, y * .8, 4) - .5) * .28))
                    if q < 1.2: c = tone(GOLDEN, .60 - X / s.LONG * .2)
                else:
                    row = (y - s.FOOT) // 6; seam = (y - s.FOOT) % 6 == 5; t = .58 + (noise(X * .05, y * .9, 8) - .5) * .42 + (noise(row * 3.1, (x + (row * 37) % 83) // 83, 2) - .5) * .30 - X / s.LONG * .16
                    if y - a < 7: t -= .30 * (1 - (y - a) / 7)
                    t += -.30 if seam else .10 if (y - s.FOOT) % 6 == 0 else 0
                    if (x + (row * 37) % 83) % 83 < 1: t -= .34
                    c = tone(PLANK, t)
                s.put(x, y, c)
        x0, x1, h = s.house()
        for x in range(x0, x1 + 1):                                                          # the office's roof is a deck of its own
            a, z = s.back(x) - h, s.front(x) - 11 * k - h; X = s.x(x)
            for y in range(int(a) - round(9 * k), int(z) + 1):
                if y < a: q = y - (a - round(9 * k)); c = tone(GOLDEN, .7 - X / s.LONG * .3) if q < 1.2 else tone(HULL, .5 if x % 12 < 2 else .2) if x % 12 < 2 or q > 9 * k - 2 else None
                else: row = (y - s.FOOT) // 6; t = .66 + (noise(X * .05, y * .9, 18) - .5) * .36 - X / s.LONG * .14 - (.28 if (y - s.FOOT) % 6 == 5 else 0) - (.2 if y - a < 5 else 0); c = tone(PLANK, t)
                if c: s.put(x, y, c)
        for y in range(int(s.back(x1) - h), int(s.front(x1) + 1)):                            # the wall that looks to the bow, as far as one can see it
            for i in range(round(7 * k)):
                yy = y + i * .3; t = .42 - i * .03 - (.16 if int(yy) % 7 == 6 else 0); s.put(x1 + i, yy, tone(HULL, t))
        s.desk()

    def desk(s):
        """An office desk amidships, with paper, an ink pot, and the great ledger."""
        k = s.k; X0, Y = round(s.STERN + 152 * k), round(s.FOOT - 9 * k); w, h = round(46 * k), round(15 * k)
        s.block(X0 + 2, Y + h, w - 2, round(11 * k), tone(PLANK, .18)); s.block(X0, Y, w, h, tone(PLANK, .70)); s.block(X0, Y, w, 1, tone(PLANK, .97)); s.block(X0, Y + h - 1, w, 2, tone(PLANK, .40)); s.block(X0 + 3, Y + h + 2, round(12 * k), round(8 * k), tone(PLANK, .36)); s.block(X0 + w - round(16 * k), Y + h + 2, round(12 * k), round(8 * k), tone(PLANK, .30))
        for i, (a, hgt) in enumerate(((3, 11), (12, 17), (33, 9))):
            a = round(a * k); hh = round(hgt * k)
            for j in range(hh): s.block(X0 + a + (j * 5 % 3) - 1, Y + round(9 * k) - j, round(9 * k), 1, tone(CREAM, .92 if j % 2 == 0 else .55))
            s.block(X0 + a + 1, Y + round(9 * k) - hh, round(7 * k), 2, tone(CREAM, .98)); s.block(X0 + a + 3, Y + round(9 * k) - hh, 3, 1, hx('d2443e'))
        s.block(X0 + round(22 * k), Y + round(3 * k), round(9 * k), round(6 * k), hx('2c2440')); s.block(X0 + round(24 * k), Y, 4, 4, hx('46709e')); [s.put(X0 + round(26 * k) + i, Y - 1 - i * 2 + j, hx('ffe6d0')) for i in range(round(6 * k)) for j in range(3)]

    # ---- before the crew: the near side with the office's wall, windows, guns and name
    def side(s, title):
        k = s.k; x0, x1, h = s.house(); wall = round(11 * k)
        for x in range(s.STERN - 1, s.BOW + 2):
            q = min(max(x, s.STERN + 1), s.BOW - 1); top, low = s.front(q) - wall, s.keel(q); X = s.x(x); office = x0 <= x <= x1 + round(7 * k)
            if office: top -= h
            for y in range(int(top), int(low) + 1):
                j = y - int(top); w = y - int(s.FOOT + 20 * k - s.lift(q))
                if j < 3: c = tone(GOLDEN, (.86, .62, .34)[j] - X / s.LONG * .14)
                else:
                    row = w // 7; t = .74 - (y - top) / max(1, low - top) * .44 - X / s.LONG * .20 + (noise(X * .07, y * .85, 3) - .5) * .34 - (.24 if w % 7 == 6 else 0) + (.08 if w % 7 == 0 else 0) - (.22 if (x + row * 31) % 74 == 0 else 0) - (.2 if j == 3 else 0)
                    c = tone(HULL, t)
                s.put(x, y, c)
            if s.STERN + 6 < x < s.BOW - 6:
                y = int(s.FOOT + 25 * k - s.lift(q)); s.put(x, y - 6, tone(GOLDEN, .82 - X / s.LONG * .2)); s.put(x, y - 5, tone(GOLDEN, .40)); s.put(x, y + round(19 * k), tone(RED, .62 - X / s.LONG * .2)); s.put(x, y + round(19 * k) + 1, tone(RED, .34))
        for i in range(3):                                                                   # warm windows of an office that never closes
            a = x0 + round((9 + i * 25) * k); y = int(s.front(a) - wall - h + 9 * k); w, hh = round(16 * k), round(19 * k)
            s.block(a - 2, y - 2, w + 4, hh + 4, tone(GOLDEN, .52)); s.block(a - 2, y - 2, w + 4, 1, tone(GOLDEN, .9)); [s.put(a + p, y + r, hx(PANE[2 if p + r < w * .55 else 1 if p + r < w * 1.15 else 0])) for p in range(w) for r in range(hh)]
            s.block(a + w // 2, y, 1, hh, tone(HULL, .36)); s.block(a, y + hh // 2, w, 1, tone(HULL, .36)); s.block(a - 3, y + hh + 2, w + 6, 2, tone(GOLDEN, .7)); kit.lamp(s.x(a + w // 2), y + hh // 2, round(44 * k))
            if i == 1: s.block(a + 2, y + hh - round(8 * k), round(5 * k), round(8 * k), tone(CREAM, .5)); s.block(a + 2, y + hh - round(8 * k), round(5 * k), 1, tone(CREAM, .9))        # paper up to the sill
        for x in range(round(s.STERN + 128 * k), round(s.STERN + 262 * k), round(40 * k)):       # guns behind red lids
            y = int(s.FOOT + 34 * k - s.lift(x)); r = round(6 * k); s.block(x - r - 1, y - r - 1, 2 * r + 3, 2 * r + 2, tone(HULL, .06)); s.block(x - r - 1, y - r - 5, 2 * r + 3, 4, tone(RED, .74)); s.block(x - r - 1, y - r - 5, 2 * r + 3, 1, tone(RED, .95))
            X = s.x(x); R = max(3, round(4.4 * k)); o(X, y, R, R, '9c6420'); o(X - .6, y - .6, R - 1, R - 1, 'eebc4c'); b(X - 2, y - 2, 2, 1, 'fff6cc'); o(X, y, max(1, R - 3), max(1, R - 3), '1a0c14')
        s.stem(); wide = kit.text_width(title, 1, True); X = s.x(round(s.STERN + 196 * k)) - wide // 2; y = round(s.FOOT + 48 * k)
        if k < 1: y = round(s.FOOT + 44 * k)
        kit.text(X, y + 1, title, '1a0812', 1, True); kit.text(X, y, title, 'ffe6a0', 1, True)

    def stem(s):
        """The bow post, a long spar, and the figurehead: a golden hand that points at whoever owes."""
        k = s.k; y0 = int(s.front(s.BOW - 1))
        for j in range(round(52 * k)):
            for i in range(round(7 * k)): s.put(s.BOW - 3 + i - max(0, j - 30 * k) * .35, y0 - round(22 * k) + j, tone(HULL, (.96, .8, .62, .46, .34, .2, .14)[min(6, int((i if s.way > 0 else 6 * k - i) / k))]))
        for i in range(round(44 * k)): [s.put(s.BOW - 14 * k + i, y0 - 16 * k - i * .42 + q, tone(PLANK, (.96, .66, .3)[q])) for q in range(3)]
        X, Y = s.BOW + 5 * k, y0 + 2 * k; hand = [(X + a * k, Y + e * k, r * k) for a, e, r in ((0, 0, 5.4), (3, -1, 6.2), (7, 0, 5.8))]; finger = [(X + a * k, Y - 3 * k + a * .02, 2.5 * k) for a in range(8, 24)]
        blobs = hand + finger + [(X + (8 + i * .4) * k, Y + (4 + i * 1.6) * k, 2.4 * k) for i in range(3)]
        for a, e, r in blobs:
            for y in range(int(e - r), int(e + r) + 2):
                for x in range(int(a - r), int(a + r) + 2):
                    if (x - a) ** 2 + (y - e) ** 2 <= r * r: d = ((x - a) * s.way + (y - e)) / r; s.put(x, y, tone(GOLDEN, .62 - d * .22))
        s.block(X - 5 * k, Y - 6 * k, 3 * k, 12 * k, tone(CREAM, .9)); s.block(X - 6 * k, Y - 7 * k, 1.6 * k, 14 * k, tone(RED, .6))

    # ---- masts, ropes, sails, flags
    def mast(s, x, top, wide):
        for j in range(int(s.FOOT - top)): [s.put(x - wide // 2 + i, s.FOOT - j, tone(PLANK, (.9, .68, .46, .30, .2)[int((i if s.way > 0 else wide - 1 - i) * 5 / wide)])) for i in range(wide)]
        for y in (s.FOOT - 24 * s.k, top + 26 * s.k): s.block(x - wide // 2 - 1, y, wide + 2, 3, tone(GOLDEN, .45)); s.block(x - wide // 2 - 1, y, wide + 2, 1, tone(GOLDEN, .85))

    def sail(s, xm, y0, y1, w0, w1, belly, ph, sign=None):
        """A square sail across the mast that the wind fills to the bow."""
        high = y1 - y0; picture = {}
        for j in range(int(high * 1.06)):
            v = j / high; half = (w0 + (w1 - w0) * v); full = belly * math.sin(math.pi * min(1, v * .96)) ** .8 * (1 + .06 * math.sin(ph))
            for i in range(int(half * 4)):
                u = i / (half * 4) * 2 - 1; hem = high * (1 + .05 * math.cos(u * 3.1) + .012 * math.sin(u * 9 + ph))
                if j > hem: continue
                flap = math.sin(u * 3.4 + v * 4 - ph) * 1.3; X = xm + u * half + full * (1 - .30 * u * u) + flap; Y = y0 + j + 5 * s.k * u * .5 + full * .10 * (1 - abs(2 * v - 1)); a = s.x(int(X)) / s.LONG
                t = .74 - .30 * abs(v - .34) - .24 * math.sin((u + 1) * math.pi * .8 + .4 + flap * .25) + (noise(i * .06, j * .07, 5) - .5) * .20 - (a - .5) * .36
                if abs((u * 3.0) % 1 - .5) > .47: t -= .13
                if j < 3 or j > hem - 2: c = tone(GOLDEN, .66 if j > 3 else .40)
                else: c = tone(DEEP if int((u + 1) * 3.0) % 2 else RED, t)
                if sign and j > 3:
                    m = sign(u * s.way * half / (high * .5), (v - .50) * 2)
                    if m: c = tone(CREAM if m > 0 else HULL, (.90 if m > 0 else .16) + (t - .6) * .5)
                picture[(int(X), int(Y))] = c
        for (x, y) in list(picture):                                                         # no light may shine through where two threads lie apart
            for e in ((x, y + 1), (x + 1, y)):
                if e not in picture and ((e[0], e[1] + 1) in picture or (e[0], e[1] + 2) in picture) and ((e[0] + 1, e[1]) in picture or (e[0] + 2, e[1]) in picture): picture[e] = picture[(x, y)]
        [s.put(x, y, c) for (x, y), c in picture.items()]
        for x in range(int(xm - w0 - 4), int(xm + w0 + 5)): y = y0 + 5 * s.k * (x - xm) / w0 * .5; [s.put(x, y - 2 + q, tone(PLANK, (.92, .6, .3)[q])) for q in range(3)]

    def flag(s, x, y, long, high, ph, sign):
        for i in range(long * 2):
            u = i / 2; wave = math.sin(u * .22 - ph) * (.8 + u * .10); n = high - (0 if u < long - 7 else abs((u - long + 7)) * .0)
            for j in range(int(n * 2)):
                v = j / 2; notch = u > long - 7 and abs(v - high / 2) < (u - long + 7) * .7
                if notch: continue
                m = sign((u - long * .42) / (high * .46), (v - high / 2) / (high * .46)) if sign else 0; t = .34 + math.cos(u * .22 - ph) * .16
                s.put(x - u, y + wave + v, tone(CREAM, .86 + t * .1) if m > 0 else tone(HULL, .05) if m < 0 else tone(ramp('0e0a14 1c1626 2e2640 463c5c 6a5c84'), t))


def skull(u, v):
    """The sign of the house: a skull before two crossed quills. 1 is light, -1 dark, 0 is cloth."""
    v += .06; x, y = u, v; head = (x / .47) ** 2 + ((y + .20) / .42) ** 2 < 1 or abs(x) < .27 and .05 < y < .38
    if head:
        if (abs(x) - .19) ** 2 / .0150 + (y + .12) ** 2 / .0170 < 1: return -1
        if abs(x) < .055 and .04 < y < .13: return -1
        if y > .25 and (abs(x) < .025 or .11 < abs(x) < .16): return -1
        return 1
    if (x / .56) ** 2 + ((y + .20) / .51) ** 2 < 1 or abs(x) < .35 and .05 < y < .45: return 0      # a line of cloth round it
    for d in (-1, 1):                                                                        # a quill from the lower corner to the upper one
        a = (x * d - y) * .7071; e = (x * d + y) * .7071                                     # a runs along it, e across
        if -1.16 < a < 1.24:
            wide = .034 if a < .30 else .19 * math.sin(math.pi * min(1, (a - .24) / 1.0) ** .8)
            if abs(e) < .03: return 1
            if abs(e) < wide and (a * 8 + abs(e) * 7) % 1 > .26: return 1
    return 0


def percent(u, v):
    if (u + .34) ** 2 + (v + .36) ** 2 < .062: return 1 if (u + .34) ** 2 + (v + .36) ** 2 > .012 else 0
    if (u - .34) ** 2 + (v - .36) ** 2 < .062: return 1 if (u - .34) ** 2 + (v - .36) ** 2 > .012 else 0
    return 1 if abs(u * .82 + v * .58) < .085 and abs(v) < .66 else 0


BIG, SMALL = (1.0, 372), (.66, 330)


def big(way):
    n = 'r' if way > 0 else 'l'; pivot = lambda s: (s.LONG / 2, s.FOOT + 36 * s.k)
    s = Ship(way, *BIG); s.deck(); kit.keep(f'lf_big_back_{n}', *pivot(s)); s = Ship(way, *BIG); s.side('FINAL NOTICE'); kit.keep(f'lf_big_front_{n}', *pivot(s))
    for f in range(4):
        s = Ship(way, *BIG); ph = f * math.tau / 4; A, B = s.STERN + 128, s.STERN + 226
        for a, e in (((A, 26), (s.STERN + 14, s.FOOT - 78)), ((B, 38), (s.BOW + 24, s.FOOT - 66)), ((A, 30), (B, 44)), ((A, 70), (A - 52, s.FOOT - 30)), ((B, 80), (B + 58, s.FOOT - 40)), ((A, 70), (A + 46, s.FOOT + 26)), ((B, 80), (B - 40, s.FOOT + 26))): s.rope(a, e)
        s.mast(A, 14, 8); s.sail(A, 48, 104, 40, 50, 10, ph + .6); s.sail(A, 112, 206, 54, 62, 17, ph, skull); s.mast(B, 30, 7) if False else None
        s.flag(A - 3, 14, 46, 24, ph, skull)
        for j in range(int(s.FOOT - 34)): [s.put(B - 3 + i, s.FOOT - j, tone(PLANK, (.9, .7, .5, .36, .26, .2, .18)[i if way > 0 else 6 - i])) for i in range(7)] if False else None
        s.mast(B, 30, 7); s.sail(B, 60, 110, 34, 42, 9, ph + 1.6); s.sail(B, 118, 200, 45, 52, 14, ph + 1.0, percent); s.flag(B - 3, 30, 26, 10, ph + 1, None)
        # a jib between the forward mast and the spar
        for j in range(88):
            w = int(j * .62); [s.put(B + 20 + i * .96 + (88 - j) * .10 + j * .28, 96 + j + i * .18, tone(RED, .78 - i / 60 * .34 - j / 88 * .12 + (noise(i * .1, j * .1, 7) - .5) * .16)) for i in range(max(0, w))] if j > 6 else None
        kit.keep(f'lf_big_sail_{n}-{f}', *pivot(s)); foam(way, BIG, f, f'lf_big_foam_{n}-{f}')


def small(way):
    n = 'r' if way > 0 else 'l'; pivot = lambda s: (s.LONG / 2, s.FOOT + 36 * s.k)
    s = Ship(way, *SMALL); s.deck(); kit.keep(f'lf_small_back_{n}', *pivot(s))
    for i, title in ((1, 'FIRST REMINDER'), (2, 'SECOND REMINDER')): s = Ship(way, *SMALL); s.side(title); kit.keep(f'lf_small_front{i}_{n}', *pivot(s))
    for f in range(4):
        s = Ship(way, *SMALL); ph = f * math.tau / 4; M = s.STERN + round(118)
        for a, e in (((M, 14), (s.STERN + 8, s.FOOT - 48)), ((M, 14), (s.BOW + 14, s.FOOT - 42)), ((M, 50), (M - 40, s.FOOT - 18)), ((M, 50), (M + 40, s.FOOT + 16))): s.rope(a, e)
        s.mast(M, 8, 6); s.sail(M, 34, 142, 44, 54, 15, ph, percent); s.flag(M - 2, 8, 30, 13, ph, None); kit.keep(f'lf_small_sail_{n}-{f}', *pivot(s)); foam(way, SMALL, f, f'lf_small_foam_{n}-{f}')


def foam(way, size, frame, name):
    s = Ship(way, *size); ph = frame * math.tau / 4; k = s.k; q = random.Random(frame * 7 + 3)
    for x in range(s.STERN - 3, s.BOW + 1):
        y = s.keel(x) - 14 * k + 2.0 * math.sin(x * .07 + ph) + 1.2 * math.sin(x * .19 - ph); low = s.keel(x)
        for j in range(int(y), int(low) + 5):
            if j < y + 1.6: s.put(x, j, (238, 250, 246, 255) if noise(x * .2, frame * 3.1, 2) > .22 else (168, 212, 220, 255))
            elif j <= low + 1: s.put(x, j, (92, 168, 188, 214) if noise(x * .12 + frame, j * .5, 6) > .62 else (44, 118, 156, 196))
            elif noise(x * .11, j * .6 + frame * 1.7, 5) > .60: s.put(x, j, (150, 212, 220, 170))
    for _ in range(int(120 * k)):
        u = q.random() ** 1.6; x = s.BOW - 8 * k - u * 90 * k; y = s.keel(min(s.BOW - 9, x)) - 9 * k - (1 - u) ** 2 * 15 * k * q.random() + u * 9 * k + q.random() * 5; [s.put(x + i, y, (255, 255, 255, 255) if u < .55 else (206, 236, 240, 235)) for i in range(q.choice((2, 3, 4)))]
    for i in range(26): x = s.STERN - 12 + i * 2; s.put(x, s.keel(s.STERN + 12) + 3 + (i * 7 + frame * 3) % 9, (236, 250, 250, 235)); s.put(x + 1, s.keel(s.STERN + 12) + 3 + (i * 7 + frame * 3) % 9, (190, 228, 236, 220))
    kit.keep(name, s.LONG / 2, s.FOOT + 36 * k)


# ---- what it throws -----------------------------------------------------------------------------------------------------------------------------
RINGS = 12                                                                                   # twelve pictures in 1.2 seconds
HALF = (70, 38)                                                                              # the ring in dots: whoever is in it when the ball comes down is hit


def ring(f):
    A, B = HALF; kit.begin(A * 2 + 12, B * 2 + 12); px = kit.im.load(); cx, cy = A + 6, B + 6; left = 1 - f / (RINGS - 1)
    def circle(ra, rb, thick, cols, dash=None):
        for i in range(int(ra * 9)):
            a = i / (ra * 9) * math.tau
            if dash and (a * dash / math.tau) % 1 > .62: continue
            for q in range(thick): x, y = int(cx + math.cos(a) * (ra - q)), int(cy + math.sin(a) * (rb - q * .7)); px[x, y] = hx(cols[min(q, len(cols) - 1)]) + (255,)
    for y in range(-B, B + 1):                                                               # a red shade on the water that grows darker
        for x in range(-A, A + 1):
            d = (x / A) ** 2 + (y / B) ** 2
            if d < 1 and (x + y) % 2 == 0: px[cx + x, cy + y] = (226, 40, 60, int(70 + 110 * f / RINGS)) if d > left * left else (226, 40, 60, 46)
    circle(A, B, 4, ('ffd8c8', 'ff5a5a', 'e02a40', 'a01430')); circle(max(9, A * left), max(5, B * left), 3, ('fff0e0', 'ff8a70', 'e02a40'), 14 if f % 2 else 14)
    for d in (-1, 1): [b(cx + d * (4 + i), cy, 1, 2, 'fff0e0') for i in range(5)]; [b(cx, cy + d * (3 + i), 2, 1, 'fff0e0') for i in range(3)]
    kit.keep(f'lf_ring-{f}', cx, cy)


def ball(f):
    kit.begin(26, 26); a = f * math.tau / 4; cx, cy = 13, 13
    for i in range(12): u = i / 11; x = cx - 4 - i * .9; y = cy + math.sin(a + u * 4) * 3 * u; b(x, y - 2, 2, 5, 'fff4dc' if i % 3 else 'd2443e')            # the bill that flies along
    o(cx, cy, 7, 7, '17101e'); o(cx - .8, cy - .8, 5.4, 5.4, '34283e'); o(cx - 2, cy - 2, 3, 3, '5e4e6c'); b(cx - 4, cy - 4, 2, 2, 'e8dcf0'); b(cx + math.cos(a) * 3 - 1, cy + math.sin(a) * 3 - 1, 3, 3, 'd2443e'); kit.keep(f'lf_ball-{f}', cx, cy)


def shade():
    kit.begin(26, 12); px = kit.im.load(); [px.__setitem__((x, y), (10, 26, 48, 130)) for x in range(26) for y in range(12) if ((x - 12.5) / 12) ** 2 + ((y - 5.5) / 5) ** 2 < 1]; kit.keep('lf_shade', 13, 6)


def puff(f):
    kit.begin(72, 64); q = random.Random(4); r0 = (9, 13, 16, 17, 15, 11, 7)[f]
    blobs = sorted((( 36 + math.cos(a) * far * 1.25, 38 + math.sin(a) * far * .75 - f * 2.4, r0 * (.36 + q.random() * .40)) for a, far in ((q.random() * math.tau, (2 + f * 3.1) * (.3 + q.random() * .9)) for _ in range(13))), key=lambda z: -z[1])
    for x, y, r in blobs: o(x + .8, y + 1.2, r, r, 'a890a8')
    for d, c in ((.8, 'cdbccb'), (2.0, 'eae0e4'), (3.6, 'ffffff')):
        for x, y, r in blobs:
            if r - d > .8: o(x - d * .45, y - d * .6, r - d, r - d, c)
    if f < 2: o(36, 38, 11 - f * 4, 10 - f * 4, 'ff8a34'); o(36, 38, 8 - f * 3, 7 - f * 3, 'ffd05c'); o(35, 37, 4 - f * 2, 4 - f * 2, 'fffbe4')
    kit.keep(f'lf_puff-{f}', 36, 38)


def spout(f):
    """The column of water where a ball came down: it shoots up, opens into a crown and falls back in drops."""
    kit.begin(104, 140); g = 122; cx = 52; q = random.Random(9); high = (30, 70, 98, 108, 100, 78, 48, 22, 6)[f]; crown = (.1, .35, .8, 1.2, 1.5, 1.7, 1.6, 1.2, .8)[f]; px = kit.im.load(); t = f / 8
    for x in range(-40, 41):
        lean = noise(x * .22, f * .9, 5); top = high * (.72 + .36 * lean)
        for j in range(int(top)):
            u = j / high; w = 15 * math.exp(-u * 5) + 7 + 2.4 * math.sin(j * .13 + f) + 22 * crown * max(0, u - .62) ** 1.3 * 1.6
            if abs(x) > w: continue
            e = abs(x) / w; n = noise((x + 60) * .30, j * .10 + f * 1.5, 8)
            if e > .72 and n < .46 or f > 4 and n < .11 * (f - 3) or u > .70 and n < .34 + .12 * crown * (u - .6): continue
            c = 'ffffff' if (x < -w * .2 and n > .30) or n > .66 else 'dcf4f6' if x < w * .15 else 'a4d8e4' if n > .42 else '74b8d0'; px[cx + x, g - j] = hx(c) + (255,)
    for i in range(38):                                                                      # drops that fly apart and come down
        a = (q.random() - .5) * 2; v = .55 + q.random() * .75; tt = t + .06; x = cx + a * 62 * tt; y = g - (v * 250 * tt - 215 * tt * tt); r = 2 if i % 3 else 3
        if 2 < y < g: b(x, y, r, r + (i % 2), 'ffffff' if i % 2 else 'c8ecf4')
    for ring_, k in ((0, 1.0), (1, .62)):
        r = (13 + f * 3.6) * k
        for i in range(84):
            a = i / 84 * math.tau; n = noise(i * .34 + ring_ * 9, f * 1.3, 7)
            if n > .26 + f * .045 + ring_ * .1: b(cx + math.cos(a) * r, g + math.sin(a) * r * .38, 3, 2, 'ffffff' if n > .52 else 'b4e0ea')
    kit.keep(f'lf_spout-{f}', cx, g)


def paper(f):
    kit.begin(16, 14); w = (12, 8, 4, 9)[f]; h = (8, 9, 9, 8)[f]; x, y = 8 - w // 2, 3; b(x, y, w, h, 'fff6e0'); b(x + w - 1, y, 1, h, 'd8c4a0'); b(x, y + h - 1, w, 1, 'd8c4a0'); [b(x + 1, y + 1 + i * 2, max(1, w - 3), 1, ('8a7a8c', 'c03a48')[i % 2]) for i in range(3)]; kit.keep(f'lf_bill-{f}', 8, 7)


def glint(f):
    # a lamp mirrored in moving water: four strokes, the widest in the middle, and each of them breathes
    kit.begin(38, 18)
    for k, wide in enumerate((8, 20, 26, 12)):
        w = wide + (0, 4, 0, -4)[(f + k) % 4]; x, y = 19 - w // 2 + (1, 0, -1, 0)[(f + k) % 4], 1 + 4 * k
        b(x, y, w, 2, 'ffe6a0'); b(x + w // 4, y, w // 2, 1, 'fffbe0'); b(x - 2, y + 1, 3, 1, 'f0b85c'); b(x + w - 1, y + 1, 3, 1, 'f0b85c')
    kit.keep(f'lf_glint-{f}', 19, 8)


def everything():
    kit.parts.clear(); kit.lamps.clear()
    for way in (1, -1): big(way); small(way)
    for f in range(RINGS): ring(f)
    for f in range(4): ball(f); paper(f); glint(f)
    for f in range(7): puff(f)
    for f in range(9): spout(f)
    shade()


if __name__ == '__main__':
    everything()
    if 'look' in sys.argv:
        P_ = kit.parts; out = Image.new('RGBA', (1200, 1000), '#2c6a90')
        for n, x, y in (('big_X_r', 300, 380), ('big_X_l', 860, 380), ('small_X_r', 260, 800), ('small_X_l', 760, 800)):
            for q in ('back', 'sail', 'front', 'foam'):
                m = n.replace('X', q) + ('-1' if q in ('sail', 'foam') else ''); m = m if 'small' not in n or q != 'front' else n.replace('X', 'front1' if x < 500 else 'front2'); im, a, e, _ = P_['lf_' + m]; out.alpha_composite(im, (int(x - a), int(y - e)))
        for i in range(0, 12, 3): im, a, e, _ = P_[f'lf_ring-{i}']; out.alpha_composite(im, (20 + i * 52, 900))
        out.save(os.path.join(os.environ.get('S', tempfile.gettempdir()), 'r7c', 'fleet_look.png'))
    else: lb.pack(lb.crop(kit.parts), 'LongBlueFleet')
