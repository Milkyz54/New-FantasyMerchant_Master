"""Nightpaw, a round kitten as large as a pony, and the lantern coach it pulls: glazed blue roof with two ears on it, red lacquer, a moon window, paper lanterns
that look like cats. The same names as before, so nothing in the game has to know (the look of 2026 is still in nightpaw.py).
    python3 lantern_coach.py [out.png]     a look at them
    python3 lantern_coach.py pack          writes Nightpaw.png/.txt
n_cat-0..7 sits and waits, -8 is -5 with its eyes shut; n_run-0..7 gallops to the left; n_wagon stands, n_wagonbody without its wheels, n_wheel-0..3;
n_ride-0..7 cat and coach on the way together, n_rail the board in front of the seat."""
import math, os, random, sys
from PIL import Image
import kit
from kit import b, begin, keep, l, lamp, mix, o, poly
from clay import noise
from forge import Fine, Light, hide, strands
from deepfish import S, blush, curve, hexed, spots
from hollow import AMBER, BLUE, DARKWOOD, GILT, GLOW, JADE, LEAF, PLUM, RED, WHITE, beam, blossom, column, hexa, lattice, moon, paper, put, roof, stamp

NIGHT = Light(rim='c9ccff', side=(.8, -.35), strength=.85, key=.98, amb=.46, ink=.34)
FUR = S('474a94', '0e0a2c', 'b4bcf6'); FACE = S('4e52a0', '120e34', 'bcc4fa'); SOCK = S('fbf3ea', '9284ac', 'ffffff'); EAR = S('ff9fae', '8a3458', 'ffe0dc'); BAND = S('e2433a', '5c1230', 'ffb49a'); GOLD = S('ffc83e', '8a3a1c', 'fffbd6')
INK = '1c1440'


def eye(x, y, shut=False, happy=False, side=0):
    """A large wet eye, dot by dot; x, y is its middle."""
    x, y = round(x), round(y)
    if shut or happy:
        for i, dy in enumerate((0, 2, 3, 4, 4, 4, 4, 4, 4, 3, 2, 0) if not happy else (3, 1, 0, -1, -2, -2, -2, -2, -1, 0, 1, 3)): b(x - 6 + i, y + dy, 1, 2, INK)
        return
    half = (3, 5, 6, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 6, 5, 3); n = len(half)
    for j, w in enumerate(half):
        yy = y - n // 2 + j; b(x - w, yy, w * 2, 1, INK)
        if 1 < j < n - 1: b(x - w + 1, yy, w * 2 - 2, 1, 'b2541c' if j < 4 else 'de8420' if j < 7 else 'f7b330' if j < 10 else 'ffd65c' if j < 13 else 'fff0a4')
    for j, w in enumerate((2, 3, 4, 4, 4, 4, 4, 4, 3, 2)): b(x - w + side, y - 6 + j, w * 2, 1, INK)
    for j, (a, w) in enumerate(((1, 3), (0, 5), (0, 5), (0, 5), (1, 3))): b(x - 6 + a + side, y - 6 + j, w, 1, 'ffffff')
    b(x + 2 + side, y + 2, 3, 2, 'ffffff'); b(x + 2 + side, y + 1, 2, 1, 'fff6cc'); b(x - 3 + side, y + 5, 2, 1, 'fffbe0')


def muzzle(x, y, smile=True):
    x, y = round(x), round(y); b(x - 2, y, 4, 1, 'ff8fa4'); b(x - 2, y + 1, 4, 1, 'f4708c'); b(x - 1, y + 2, 2, 1, 'd8506e'); b(x - 1, y, 1, 1, 'ffd2d6')
    for s in (-1, 1): a = x - 1 if s < 0 else x; b(a, y + 3, 1, 2, INK); b(a + s, y + 5, 1, 1, INK); b(a + (2 * s if s > 0 else -3), y + 5, 2, 1, INK); b(a + s * 4, y + 4, 1, 1, INK); b(a + s * 5, y + 3, 1, 1, INK)
    if smile: b(x - 1, y + 5, 2, 1, INK); b(x - 1, y + 6, 2, 2, 'e0566e'); b(x - 1, y + 8, 2, 1, 'b83a56')


def crescent(x, y):
    """The sign of the night between its ears."""
    for j, (a, w) in enumerate(((3, 3), (1, 4), (0, 4), (0, 3), (0, 3), (0, 3), (0, 4), (1, 5), (3, 3))): b(x - 4 + a, y - 4 + j, w, 1, 'fff0a0' if j < 4 else 'ffd95e' if j < 7 else 'f2ae38')


LATE = []                                                    # what comes over the dark line round everything: whiskers


def head(q, x, y, z=20, shut=False, happy=False, turn=0.0, tilt=0.0, ears=0.0, smile=False):
    """The round head; x, y is its middle, turn looks aside (to the left below nought). ears: how far they lie back."""
    q.pose(tilt, x, y); P = lambda *p: [(x + a, y + e, *r) for a, e, *r in p]
    for s in (-1, 1):
        q.lump(z=z).slab(FUR, P((s * 26, -2), (s * 28 + ears, -15), (s * 26.4 + ears * 1.6, -25), (s * 23.4 + ears * 1.6, -27.4), (s * 19 + ears * 1.3, -25.6), (s * 5, -15)), rise=3.6)
        q.lump(z=z + 6).slab(EAR, P((s * 21.6, -9), (s * 24.2 + ears, -17), (s * 23.2 + ears * 1.5, -22.4), (s * 16.4 + ears * .7, -19.4), (s * 11.4, -14)), rise=1)
    g = q.lump(z=z + 3, gloss=.25, soft=6).ball(FACE, x, y - 1, 27, 20.6, rz=17)
    for s in (-1, 1): g.ball(FACE, x + s * 14, y + 6, 15.4, 12.6, rz=15.4); q.lump(z=z + 2).limb(FACE, *curve(*P((s * 22, 8, 4.6), (s * 28, 11.4, 2.6), (s * 31.4, 11.6, .6)), n=4)).limb(FACE, *curve(*P((s * 20, 12, 4), (s * 25.6, 16, 2), (s * 28, 16.8, .6)), n=4))
    for a, e in ((-3.4, -21.8), (1.4, -24.4), (6, -21)): q.lump(z=z + 12).limb(FACE, *curve(*P((a * .5, -16, 3), (a * .8, -19.4, 2.3), (a * 1.2, e, .6)), n=4))
    k = z + 20; q.lump(z=k, gloss=.2).ball(SOCK, x - 4.4 + turn, y + 11.6, 7, 5.2).ball(SOCK, x + 4.4 + turn, y + 11.6, 7, 5.2).ball(SOCK, x + turn, y + 14.8, 5.6, 4)
    q.pose(0, 0, 0); turned = clayturn(tilt, x, y); at = lambda a, e: turned(x + a, y + e); q0 = Dots()
    def face(d, K):
        for s in (-1, 1):
            X, Y = at(s * 14 + turn * 1.1, 2.6); eye(X, Y, shut, happy, round(max(-1, min(1, turn * .2)))); X, Y = at(s * 22.6 + turn * .8, 11.6)
            for j, (a, w) in enumerate(((1, 5), (0, 7), (0, 7), (1, 5))): b(round(X) - 3 + a, round(Y) - 2 + j, w, 1, 'e87aa4' if j in (0, 3) else 'f78fae')
        X, Y = at(turn, 7.6); muzzle(X, Y, smile); X, Y = at(turn * .7, -10); crescent(round(X), round(Y))
    q.after.append(face)
    for s in (-1, 1):
        for i in range(2): LATE.append((at(s * 27 + turn * .6, 7.6 + i * 4), at(s * 36 + turn * .4, 5.6 + i * 7)))


class Dots: k = 1


def whiskers():
    for a, e in LATE: l([a, e], 'e4e8ff', 1)
    LATE.clear()


def clayturn(tilt, px, py):
    a = math.radians(tilt); ca, sa = math.cos(a), math.sin(a); return lambda x, y: (px + (x - px) * ca - (y - py) * sa, py + (x - px) * sa + (y - py) * ca)


def bow(q, x, y, z=34, s=1.0):
    """A red bow and on it a round bell."""
    for e in (-1, 1): q.lump(z=z, gloss=.35).slab(BAND, [(x, y), (x + e * 7 * s, y - 4.6 * s), (x + e * 10.6 * s, y - 3 * s), (x + e * 10.6 * s, y + 3.4 * s), (x + e * 7 * s, y + 4.6 * s)], rise=2.2); q.lump(z=z - .5).slab(BAND, [(x + e * 1, y + 1), (x + e * 6.4 * s, y + 8 * s), (x + e * 2.6 * s, y + 9 * s)], rise=1.4)
    q.lump(z=z + 3, gloss=1.1).ball(GOLD, x, y + 2.2, 4.8 * s, 4.8 * s); q.after.append(lambda d, K: (b(round(x) - 3, round(y + 3), 6, 1, '8a3a1c'), b(round(x) - 1, round(y + 4), 2, 2, '5c2414')))


def sits(no):
    f = 5 if no == 8 else no; q = Fine(108, 100, 1); g = 96; x = 46; w = f / 8 * math.tau; sway = math.sin(w); breath = .7 * math.sin(w + 1)
    tail = curve((x + 14, g - 8, 6.4), (x + 32, g - 7, 7), (x + 42 + sway * 2, g - 18, 7), (x + 39 + sway * 6, g - 32, 6.8), (x + 46 + sway * 8, g - 42, 6.2), n=7); q.lump(z=0, tex=strands(.4, 4, 14)).limb(FUR, *tail); tx, ty = tail[-1][:2]; q.lump(z=1, gloss=.2).limb(SOCK, *tail[-6:]).ball(SOCK, tx + .6, ty - 1.6, 6, 6)
    q.lump(z=2).ball(FUR, x, g - 17, 22, 17 + breath * .5); q.lump(z=5).ball(FUR, x, g - 27, 17, 15)
    for s in (-1, 1): q.lump(z=9).ball(FUR, x + s * 17, g - 10, 9.6, 9.4); q.lump(z=17, gloss=.25).ball(SOCK, x + s * 21, g - 4.2, 7, 4.4)
    for s in (-1, 1): q.lump(z=20, gloss=.15).limb(FUR, (x + s * 6.6, g - 24, 6), (x + s * 7, g - 9, 5.4)); q.lump(z=25, gloss=.25).ball(SOCK, x + s * 7.4, g - 5, 7.4, 5.4)
    q.after.append(lambda d, K: [b(round(x + s * 7.4 + a), g - 4, 1, 3, 'a894b4') for s in (-1, 1) for a in (-3, 2)] + [b(round(x + s * 21 + a), g - 3, 1, 2, 'a894b4') for s in (-1, 1) for a in (-3, 2)])
    for i, (a, n) in enumerate(((-8, 8), (8, 8), (-4, 13), (4, 13), (0, 16))): q.lump(z=26 + i * .3).limb(SOCK, *curve((x + a * .5, g - 37, 5), (x + a, g - 37 + n * .5, 4.6), (x + a * .7, g - 37 + n, .8), n=4))
    bow(q, x, g - 34 + breath * .5, 50); head(q, x, g - 55 + breath, 30, no == 8, tilt=1.6 * sway); q.fire(NIGHT); kit.outline(INK); whiskers(); keep(f'n_cat-{no}', x, g + 1)


def runs(f, frames=8, outline=True):
    """On its way to the left: short legs, long leaps, the tail behind it like a flag. The saddle cloth is that of the town."""
    t = f / frames * math.tau; ext = math.cos(t); up = 5 * max(0, math.sin(t)) + 1.5; q = Fine(140, 112, 1); g = 106; far = S('34377a', '0a0722', '7f88d0'); farsock = S('cfc4d8', '6a5e88', 'f0eaf4'); y = g - 26 - up; lean = 3 * math.sin(t)
    wag = math.sin(t + .6); tail = curve((98, y - 2 + lean, 6.6), (112, y - 6 + lean, 7), (122, y - 17 + wag * 3, 7), (124 + wag * 2, y - 32 + wag * 4, 6.8), (131 + wag * 3, y - 42 + wag * 5, 6.2), n=7); q.lump(z=0).limb(FUR, *tail); q.lump(z=1, gloss=.2).limb(SOCK, *tail[-6:]).ball(SOCK, tail[-1][0] + .6, tail[-1][1] - 1.6, 6, 6)
    def leg(x, a, z, ramp, sock, back):
        """a: from -1 far ahead to 1 far behind"""
        hx, hy = x, y + 9; reach = 17 * a; lift = 7 * (1 - abs(a)) * (1 if math.sin(t) > 0 else .35) + (4 if abs(a) > .75 and up > 3 else 0); fx, fy = hx + reach, min(g - 5, hy + 15 - lift)
        q.lump(z=z).limb(ramp, (hx, hy - 3, 9.6 if back else 7.6), (hx + reach * .5 + (3 if back else 0), (hy + fy) / 2, 6.4), (fx, fy - 1, 5.4)); q.lump(z=z + 3, gloss=.25).ball(sock, fx - 1.6, fy, 7, 5)
    leg(66, -math.cos(t - .55), 1, far, farsock, False); leg(94, math.cos(t - .55), 1, far, farsock, True)
    q.lump(z=6, soft=5).limb(FUR, *curve((58, y - 1 - lean * .4, 16), (74, y - 1, 15.4), (90, y + lean * .4, 16.4), n=6)); leg(62, -ext, 15, FUR, SOCK, False); leg(91, ext, 15, FUR, SOCK, True)
    top, low = y - 17.4, y + 5; cloth = [(68, top + 1), (90, top + 1 + lean * .3), (93, y - 4), (92, low + 2), (67, low + 2), (65, y - 4)]; q.lump(z=26, gloss=.2).slab(BAND, cloth, rise=2.4, belly=3)
    q.after.append(lambda d, K: ([b(round(66 + i * 3.2), round(low + 1), 2, 3, GILT[4] if i % 2 else GILT[3]) for i in range(8)], l([(66, low - 1), (92, low - 1)], GILT[4], 1), l([(66, low - 2), (92, low - 2)], GILT[2], 1), blossom(79, round(y - 7), 6, ('ffd9a0', 'fff6dc'), GILT[3])))
    for i, (a, n) in enumerate(((3, 9), (-3, 13), (0, 15))): q.lump(z=30 + i * .3).limb(SOCK, *curve((46 + a, y - 6, 6), (44 + a, y - 6 + n * .5, 5), (47 + a, y - 6 + n, .8), n=4))
    bow(q, 40, y - 1 - lean * .5, 54); head(q, 38, y - 20 - lean * .8, 34, turn=-4.4, tilt=-3 - 2 * math.sin(t), ears=2.4, smile=True); q.fire(NIGHT)
    if outline: kit.outline(INK); whiskers()
    return y


def run_frames():
    for f in range(8): runs(f); keep(f'n_run-{f}', 72, 107)


# ---- the coach --------------------------------------------------------------------------------------------------------------------------------------
W, H, G = 236, 184, 178                                      # room for the shafts on the left and the carp on the right
X0, X1, F = 62, 186, G - 24; CX = 124                        # the floor and the middle of the body


def cat_lantern(x, y, r=7, swing=0.0, col=RED, face=True):
    """A paper lantern with two ears. y: where it hangs from, swing: how far it is blown to the right."""
    n = 4 + (r > 6); x1, y1 = x + swing, y + n; l([(x, y), (round(x1), y1)], DARKWOOD[1], 1); X, Y = round(x1), round(y1 + r * .9)
    for s in (-1, 1): poly([(X + s * r * .95, Y - r * .25), (X + s * r * .86, Y - r * 1.25), (X + s * r * .15, Y - r * .75)], col[2]); poly([(X + s * r * .8, Y - r * .5), (X + s * r * .76, Y - r * 1.0), (X + s * r * .4, Y - r * .7)], col[5])
    o(X, Y, r, r * .86, col[2]); o(X - .5, Y - .4, r - 1, r * .86 - 1, col[3]); o(X - .8, Y - .3, r * .72, r * .62, col[4]); o(X - .8, Y, r * .46, r * .44, GLOW[4]); o(X - 1, Y, r * .22, r * .22, GLOW[5])
    if face: [b(X + s * round(r * .42) - (s > 0) * 0, Y - 1, 1, 2, INK) for s in (-1, 1)]; b(X - 1, Y + 2, 1, 1, INK); b(X + 1, Y + 2, 1, 1, INK); b(X, Y + 1, 1, 1, INK)
    yy = round(Y + r * .82); b(X - r // 3, yy, r // 3 * 2 + 1, 2, GILT[3]); b(X - r // 3, yy, r // 3 * 2 + 1, 1, GILT[5]); e = round(swing * .3); b(X, yy + 2, 1, 2, GILT[4]); b(X - 1 + e, yy + 4, 3, 4, col[3]); b(X + e, yy + 4, 1, 6, col[5]); lamp(X, Y, r * 4.4)


def wheel(x, y, r=15, turn=0.0):
    """Gold round red, and the town's blossom for a hub."""
    o(x, y, r, r, DARKWOOD[0]); o(x, y, r - 1, r - 1, GILT[2]); o(x - .6, y - .6, r - 1.8, r - 1.8, GILT[4]); o(x, y, r - 3, r - 3, RED[1]); o(x + .4, y + .4, r - 4, r - 4, '241226')
    for i in range(8): a = turn + i * math.pi / 4; p = (x + math.cos(a) * (r - 3), y + math.sin(a) * (r - 3)); l([(x, y), p], RED[2], 3); l([(x, y), p], RED[4], 1)
    for i in range(8): a = turn + (i + .5) * math.pi / 4; put(round(x + math.cos(a) * (r - 1.6)), round(y + math.sin(a) * (r - 1.6)), GILT[1])
    o(x, y, 5.4, 5.4, GILT[1]); blossom(x, y, 5)


def koi(x, y, wave=0.0, long=34, high=9, R=RED):
    """A carp of cloth that swims in the wind behind the coach."""
    r = random.Random(3); mid = lambda i: y + math.sin(i / long * 5.2 - wave) * 3.2 * (i / long) + i * .10
    for i in range(long):
        t = i / long; h = high * (.62 + .38 * math.sin(min(1, t * 2.4) * math.pi / 2)) * (1 - .55 * t) if t < .80 else high * (.45 + (t - .80) * 4.2); m = mid(i)
        for yy in range(round(m - h), round(m + h) + 1):
            v = (yy - m) / max(1, h); k = 4.2 - 2.0 * v - .5 * math.sin(i * .6 - wave)
            if t >= .80 and abs(v) < (t - .80) * 2.6: continue
            white = .22 < t < .80 and v > .25 or .40 < t < .56
            if t < .08: put(round(x + i), yy, GILT[4]); continue
            if .24 < t < .78 and (i + (yy - round(m)) // 3 * 2) % 5 == 0 and (yy - round(m)) % 3: k -= 1
            put(round(x + i), yy, hexa(WHITE if white else R, k + (.8 if white else 0)))
    X = round(x + long * .15); Y = round(mid(long * .15)) - 2; o(X, Y, 2.4, 2.4, 'ffffff'); b(X - 1, Y - 1, 2, 2, INK)


def ears(cx, y, s=1):
    """Two ears on the ridge, tiled like the rest and lined with rose."""
    for e in (-1, 1):
        a = cx + e * 24; poly([(a - 14, y + 5), (a + e * 5 - 1, y - 23), (a + e * 5 + 1, y - 23), (a + 14, y + 5)], BLUE[1]); poly([(a - 12, y + 5), (a + e * 5, y - 21), (a + 12, y + 5)], BLUE[3]); poly([(a - 12, y + 5), (a + e * 5, y - 21), (a + e * 5 - 4, y + 5)], BLUE[4])
        poly([(a - 7, y + 5), (a + e * 4, y - 13), (a + 7, y + 5)], 'f08aa0'); poly([(a - 7, y + 5), (a + e * 4, y - 13), (a - 1, y + 5)], 'ffb6bc'); l([(a - 14, y + 5), (a + e * 5, y - 23), (a + 14, y + 5)], GILT[4], 1); o(a + e * 5, y - 24, 1.4, 1.4, GILT[5])


def blooms(x, y, w, seed=1):
    """A box of peonies under a window."""
    r = random.Random(seed); b(x, y, w, 5, DARKWOOD[2]); b(x, y, w, 1, GILT[4]); b(x, y + 4, w, 1, DARKWOOD[0])
    for i in range(w // 3 + 1): o(x + 1 + i * 3, y - 1 - (i % 2), 2.6, 2.2, LEAF[2 + i % 3])
    for i in range(w // 5 + 1): X, Y = x + 2 + i * 5, y - 2 - (i % 2) * 2; o(X, Y, 2.6, 2.3, ('c0466e', 'e8607c', 'f6b0c0')[i % 3]); o(X - .5, Y - .5, 1.4, 1.2, ('f29ab2', 'ffc4c8', 'fff0ee')[i % 3])


def moon_window(cx, cy, r=14):
    """The round window has ears as well. Somebody made tea inside."""
    for s in (-1, 1): poly([(cx + s * (r + 3), cy - 5), (cx + s * (r + 1), cy - r - 7), (cx + s * (r - 1), cy - r - 7), (cx + s * 4, cy - r)], GILT[1]); poly([(cx + s * (r + 1), cy - 5), (cx + s * r, cy - r - 5), (cx + s * 5, cy - r)], GILT[4]); poly([(cx + s * (r - 1), cy - 7), (cx + s * (r - 1), cy - r - 1), (cx + s * 7, cy - r + 1)], GLOW[3])
    o(cx, cy, r + 3, r + 3, GILT[1]); o(cx - .4, cy - .4, r + 2, r + 2, GILT[4]); o(cx, cy, r + .6, r + .6, GILT[2]); px = kit.im.load()
    for yy in range(cy - r, cy + r + 1):
        for xx in range(cx - r, cx + r + 1):
            q = math.hypot(xx - cx, yy - cy)
            if q < r: px[xx, yy] = tuple(bytes.fromhex(hexa(GLOW, 4.9 - 2.9 * (q / r) ** 1.6 + .5 * (yy - cy) / r))) + (255,)
    for s in (-1, 1):                                        # curtains, held to the sides
        for j in range(r + 3):
            w = 2 + round(4.5 * (1 - j / (r + 3)) ** 1.5)
            for i in range(w):
                x, y = cx + s * (r - 1 - i), cy - r + 3 + j
                if math.hypot(x - cx, y - cy) < r - .5: put(x, y, PLUM[4 if (i + j // 5) % 3 == 0 else 3])
    b(cx - 5, cy + 5, 11, 1, DARKWOOD[2]); o(cx - 1, cy + 2, 3.4, 2.8, JADE[3]); b(cx - 3, cy - 1, 5, 1, JADE[4]); b(cx - 1, cy - 2, 1, 1, GILT[4]); b(cx + 3, cy + 1, 2, 1, JADE[3]); l([(cx - 5, cy + 1), (cx - 5, cy + 3)], JADE[3], 1); b(cx + 5, cy + 3, 2, 2, WHITE[5]); [put(cx - 1 + (i % 3 == 1), cy - 4 - i, 'fff6dc') for i in range(5)]
    b(cx, cy - r, 1, 4, GILT[3]); lamp(cx, cy, 50)


def coach(swing=0.0, wave=0.0, turn=.2, wheels=True, up=False, dy=0, smoke=0.0):
    """Everything behind the cat. up: the shafts are lifted (somebody is between them), dy: how far a bump has lifted the body."""
    f = F + dy; r = random.Random(4)
    # behind: the pole with the carp, parcels on a shelf
    l([(X1 + 6, f + 2), (X1 + 9, f - 84)], DARKWOOD[1], 3); l([(X1 + 5, f + 2), (X1 + 8, f - 84)], DARKWOOD[4], 1); o(X1 + 9, f - 86, 2.6, 2.6, GILT[4]); koi(X1 + 11, f - 74, wave, 32, 8); koi(X1 + 10, f - 56, wave + 1.2, 25, 6, BLUE)
    b(X1 - 8, f - 1, 24, 4, DARKWOOD[2]); b(X1 - 8, f - 1, 24, 1, GILT[3])
    b(X1 + 1, f - 14, 13, 13, AMBER[2]); b(X1 + 1, f - 14, 13, 1, AMBER[5]); b(X1 + 1, f - 14, 2, 13, AMBER[4]); b(X1 + 6, f - 14, 2, 13, RED[3]); b(X1 + 1, f - 9, 13, 2, RED[3]); o(X1 + 7, f - 8, 2, 2, RED[5]); o(X1 + 5, f - 18, 5, 4.4, JADE[2]); o(X1 + 4, f - 19, 4, 3.4, JADE[4]); b(X1 + 3, f - 24, 4, 2, GILT[4])
    # the floor and the shafts
    if up: l([(X0 + 6, f - 1), (X0 - 26, f - 9), (X0 - 62, f - 13)], DARKWOOD[1], 3); l([(X0 + 6, f - 2), (X0 - 26, f - 10), (X0 - 62, f - 14)], DARKWOOD[3], 1)
    else:
        for i in (1, 0): l([(X0 + 6, f - 1), (X0 - 22, f + 10 - i * 4), (X0 - 50, G - 4 - i * 5)], DARKWOOD[(4, 1)[i]], 3); l([(X0 + 6, f - 2), (X0 - 22, f + 9 - i * 4), (X0 - 50, G - 5 - i * 5)], DARKWOOD[(5, 2)[i]], 1)
        b(X0 - 53, G - 8, 5, 6, GILT[3]); b(X0 - 53, G - 8, 5, 1, GILT[5])
    # the cabin; in front of it the porch with the seat, open to the left
    cab = X0 + 26; top = f - 60; b(X0 + 2, top, cab - X0, 60, '2a1436'); b(X0 + 2, top, cab - X0, 6, '1c0e28'); paper(cab - 12, f - 38, 11, 28, True); b(cab - 12, f - 38, 11, 1, GILT[3]); b(cab - 13, f - 38, 1, 28, GILT[3])
    for y in range(top, f):
        for x in range(cab, X1 - 2): k = 3.3 - (x - cab) / 120 + (noise(x / 9, y / 3, 5) - .5) * .5 - (1.6 if y < top + 5 else 0); put(x, y, hexa(RED, k))
    # below a row of panels, above them the windows
    n = 5; w = (X1 - 2 - cab) / n
    for i in range(n): a = round(cab + i * w); e = round(cab + (i + 1) * w); b(a + 2, f - 13, e - a - 4, 10, RED[1]); b(a + 3, f - 12, e - a - 5, 9, RED[2]); b(a + 2, f - 13, e - a - 4, 1, GILT[3]); b(a + 2, f - 13, 1, 10, GILT[3]); blossom((a + e) // 2, f - 8, 3, (GILT[2], GILT[4]), RED[3])
    m = (cab + X1 - 2) // 2
    for x, w in ((cab + 7, 13), (X1 - 23, 13)): lattice(x, f - 41, w, 21, 'square', True, RED, 2); blooms(x - 2, f - 19, w + 5, x)
    moon_window(m, f - 30, 14)
    column(cab + 1, top, f, 5); column(X1 - 3, top, f, 5); column(X0 + 4, top, f - 1, 4); beam(X0 + 1, X1 + 1, top + 1, 8, 1)
    b(X0 - 6, f - 2, X1 - X0 + 10, 6, DARKWOOD[1]); b(X0 - 6, f - 2, X1 - X0 + 10, 2, GILT[4]); b(X0 - 6, f + 3, X1 - X0 + 10, 1, DARKWOOD[0]); b(X0 + 6, f + 4, X1 - X0 - 14, 4, DARKWOOD[0])
    for i in range(round((X1 - X0) / 9)): stamp(X0 + 2 + i * 9, f + 3, ['.gg..', 'g..g.', '..gg.'], dict(g=GILT[2]))
    # the roof with its ears, and a pipe for the stove
    b(CX + 40, top - 40, 5, 22, '4c4a66'); b(CX + 40, top - 40, 2, 22, '8c8cb0'); b(CX + 38, top - 42, 9, 3, '35334e'); b(CX + 38, top - 42, 9, 1, 'a4a4c8')
    for i in range(4): q = (i + smoke) % 4; X, Y = CX + 43 + q * 4 + math.sin(q * 2) * 2, top - 46 - q * 5; o(X, Y, 2 + q * .8, 1.8 + q * .7, mix('f4ecf4', '9aa0cc', q / 4))
    ears(CX - 2, top - 34); ridge = roof(CX - 2, top - 2, 152, 30, 'blue', .56, 10, 6, None, 2, True, False)
    o(CX - 2, ridge + 3, 6, 6, GILT[1]); o(CX - 2, ridge + 2, 5, 5, GILT[4]); b(CX - 5, ridge + 3, 6, 1, GILT[1]); b(CX - 3, ridge + 4, 2, 3, GILT[0]); o(CX - 4, ridge, 1, 1, GILT[5])
    for x, y, q, c in ((X0 - 8, top - 5, 8, RED), (cab - 9, top + 7, 5, AMBER), (X1 + 5, top - 5, 7, RED)): cat_lantern(x, y, q, swing * (1.2 if q > 6 else .8), c)
    # the sign under the floor: a paw
    b(m - 13, f + 1, 27, 13, GILT[1]); b(m - 12, f + 2, 25, 11, GILT[4]); b(m - 11, f + 3, 23, 9, DARKWOOD[1]); o(m, f + 9, 3.2, 2.2, GILT[5]); [o(m + a, f + e, 1.2, 1.3, GILT[5]) for a, e in ((-4.6, 6.4), (-1.6, 4.6), (1.6, 4.6), (4.6, 6.4))]
    if wheels: [wheel(x, G - 15, 15, turn) for x in (X0 + 24, X1 - 20)]
    return f


def rail(dy=0):
    """The board in front of whoever sits in the porch, painted like the rest."""
    f = F + dy; a, e = X0 + 1, X0 + 25; b(a, f - 18, e - a, 17, RED[2]); b(a, f - 18, e - a, 2, GILT[4]); b(a, f - 18, e - a, 1, GILT[5]); b(a, f - 4, e - a, 2, GILT[2]); b(a, f - 16, 2, 13, RED[4]); b(e - 1, f - 16, 1, 13, RED[1]); b(a + 4, f - 13, e - a - 8, 8, BLUE[2]); b(a + 4, f - 13, e - a - 8, 1, BLUE[4]); blossom((a + e) // 2, f - 9, 4)


def coaches():
    for name, wheels in (('n_wagon', True), ('n_wagonbody', False)): begin(W, H); f = coach(wheels=wheels); rail(); kit.outline(INK); keep(name, CX - 2, G)
    for i in range(4): begin(32, 32); wheel(16, 16, 15, i * math.pi / 16); keep(f'n_wheel-{i}', 16, 16)
    begin(W, H); rail(); keep('n_rail', CX - 2, G)


RW, RH, RG = 372, 214, 200; CATX, COACHX = 8, 106            # both on the way: where the one and the other begin


def rides():
    """Eight frames. The hoops of the harness are gold, the traces red; the coach hops a moment after the cat does."""
    for i in range(8):
        t = i / 8 * math.tau; dy = -round(2.2 * max(0, math.sin(t - .9))); y = runs(i, outline=False); cat = kit.im; late = LATE[:]; LATE.clear()
        begin(W, H); f = coach(4 + 2.4 * math.sin(t - .4), t, i * math.pi / 16, True, True, dy, i / 2); rail(dy); body = kit.im; lit = kit._lit[:]
        begin(RW, RH); kit.im.alpha_composite(body, (COACHX, RG - G)); kit.im.alpha_composite(cat, (CATX, RG - 106)); kit._lit += [(x + COACHX, yy + RG - G, r_, k) for x, yy, r_, k in lit]
        ox, oy = CATX, RG - 106; sx, sy = ox + 79, oy + round(y) + 9; fx, fy = COACHX + X0 + 2, RG - G + F + dy
        l([(fx, fy - 2), (fx - 44, fy - 12), (sx + 2, sy)], DARKWOOD[1], 4); l([(fx, fy - 3), (fx - 44, fy - 13), (sx + 2, sy - 1)], DARKWOOD[4], 2); l([(fx, fy - 4), (fx - 44, fy - 14), (sx + 2, sy - 2)], DARKWOOD[6], 1); b(sx - 3, sy - 4, 7, 6, GILT[2]); b(sx - 3, sy - 4, 7, 2, GILT[5]); b(sx - 3, sy - 2, 5, 2, GILT[4])
        l([(sx - 3, sy - 3), (sx - 20, sy - 9), (sx - 30, sy - 12)], RED[2], 3); l([(sx - 3, sy - 4), (sx - 20, sy - 10), (sx - 30, sy - 13)], RED[4], 1); [o(sx - 9 - k * 9, sy - 5 - k * 3, 2, 2, GILT[4]) for k in range(3)]
        kit.outline(INK); LATE.extend([((a[0] + ox, a[1] + oy), (e[0] + ox, e[1] + oy)) for a, e in late]); whiskers(); keep(f'n_ride-{i}', RW // 2, RG)
        if i == 0: print('the seat', (COACHX + X0 + 13 - RW // 2, RG - (RG - G + F) + 0))


# ---- a look -----------------------------------------------------------------------------------------------------------------------------------------
if __name__ == '__main__':
    for n in range(9): sits(n)
    run_frames(); coaches(); rides()
    if 'pack' in sys.argv: import longblue; longblue.pack(longblue.crop(kit.parts), 'Nightpaw', 2048); sys.exit()
    K = kit.parts; out = Image.new('RGBA', (760, 640), '#5f6a94')
    def at(n, x, y): im, px, py, _ = K[n]; out.alpha_composite(im, (round(x - px), round(y - py)))
    for i in (0, 2, 4, 6): at(f'n_ride-{i}', 190 + i // 2 % 2 * 380, 204 + i // 4 * 215)
    at('n_wagon', 200, 630); at('n_cat-0', 106, 635); at('n_wagonbody', 480, 630); at('n_wheel-1', 700, 600); at('n_cat-8', 640, 635)
    out.resize((out.width * 2, out.height * 2), 0).convert('RGB').save(sys.argv[1] if len(sys.argv) > 1 else 'lantern_coach.png')
