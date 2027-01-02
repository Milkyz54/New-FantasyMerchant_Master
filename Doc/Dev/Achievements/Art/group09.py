"""The Forgotten Debt and The Empty Seat: half a bell, a stamped page, the mask and the scales, a drop of ink, the receipt, four hands and a lantern, the pen, the chair."""
import math
from card import *
import hollow

G = 9
VELLUM, INKY, WAX = ramp('7a5430 a87c48 d4ac74 ecd0a0 fae8c4 fffae4'), ramp('04040e 0c1028 1c2448 344478 6c84b8 c4d4f0'), ramp('30060e 5c0f1c 8c1c28 b83434 dc5c48 f89c78')
DESK = ramp('0c0612 180c1e 28142c 3a1e3a 4e2c4a 6a4460 8c6480')


def desk(cx=32, cy=26, warm=.5):
    """The dark table of the last accounts, and candlelight on it."""
    im = ground(lambda x, y: tone(DESK, .30 + (noise(x / 13, y / 1.4, 5) - .5) * .5 - (.2 if int(y) % 17 == 0 else 0), int(x), int(y))); return shine(im, cx, cy, 40, 'f8b060', warm)


def lines(q, rows, col='8a6848'):
    """Writing nobody can read: short strokes of the pen."""
    r = random.Random(7)
    for x0, x1, y in rows:
        x = x0
        while x < x1: n = r.randint(2, 4); q.mark(x, y + r.randint(0, 1) * 0, col, min(n, x1 - x), 1); x += n + 1


def seal(q, x, y, r, cols=WAX, z=6, flower=True):
    for i in range(10): a = i * math.tau / 10; q.lump(z=z - 1, gloss=.5, soft=1).ball(cols, x + math.cos(a) * r * .8, y + math.sin(a) * r * .8, r * .32)
    q.lump(z=z, gloss=.8, soft=1).ball(cols, x, y, r, rz=2.6); q.lump(z=z + 2, soft=.6).ball(cols[:1] + cols[:4] + [cols[3]], x, y, r * .7, rz=1)
    if flower: [q.lump(z=z + 4, gloss=.6, soft=.6).ball(cols[1:] + [cols[5]], x + math.cos(a) * r * .34, y + math.sin(a) * r * .34, r * .26) for a in (i * math.tau / 5 - math.pi / 2 for i in range(5))]; q.lump(z=z + 6).ball(GOLD, x, y, r * .15)


def i65():
    im = ground(lambda x, y: tone(ramp('06061c 10123a 1e1e58 342e78 5c4c94 9478ac d4b0c8'), .10 + y / 170 + .35 * max(0, 1 - math.hypot(x - 30, y - 34) / 36), int(x), int(y))); stars(im, 16, 3, (5, 5, 58, 40))
    lay(im, flat(lambda: [hollow.blossom(x, y, r) for x, y, r in ((57, 8, 4), (50, 6, 3.4), (58, 17, 3))]), cast=(1, 1)); shine(im, 30, 36, 30, 'fcc860', .35)
    def half(q):
        teeth = [(36, 15), (33, 20), (37, 24), (32, 29), (37, 34), (32, 39), (36, 44), (33, 49), (35, 55)]; cut = lambda u, v: GOLD
        m = q.lump(z=0, gloss=1, soft=3); pts = [(x, y) for x, y in teeth] + [(30 + math.cos(a) * 22, 36 + math.sin(a) * 21) for a in (math.pi * (.5 + i / 14) for i in range(15))]
        m.slab(GOLD, pts, rise=8); q.lump(z=9, gloss=.9, soft=1).limb(GOLD, *[(x, 36 + math.sqrt(max(0, 1 - ((x - 30) / 22) ** 2)) * 3.4, 1.5) for x in (8.6, 14, 20, 26, 32)]); q.lump(z=8, gloss=.5).ball(GOLD[:4] + [GOLD[3]] * 2, 31, 50, 2.6)
        q.line(teeth, 'fffbe0')
    lay(im, model(half), cast=(2, 3)); shine(im, 19, 26, 7, 'ffffff', .8)
    def bow(q):
        for s in (-1, 1): q.lump(z=2, gloss=.5, soft=1).slab(SCARLET, [(30, 15), (30 + s * 9, 7), (30 + s * 18, 6), (30 + s * 18, 18), (30 + s * 9, 19)], rise=3)
        q.lump(z=6, gloss=.7).ball(SCARLET, 30, 14, 4)
    lay(im, model(bow), cast=(1, 2)); lay(im, flat(lambda: [b(x, y, 2, 2, GOLD[n]) or b(x, y, 1, 1, GOLD[5]) for x, y, n in ((43, 27, 3), (47, 38, 2), (42, 45, 3), (51, 50, 2))], INK), cast=(1, 1)); star4(im, 17, 24, 4); star4(im, 48, 30, 2); return im


def i66():
    im = desk(30, 24, .5)
    def book(q):
        q.lump(z=0, soft=1, gloss=.4).slab(WAX, [(4, 14), (60, 14), (61, 56), (3, 56)], rise=2); q.lump(z=2, gloss=.9).limb(GOLD, (5, 15, 1), (59, 15, 1), (60, 55, 1), (4, 55, 1), (5, 15, 1))
        for s in (-1, 1): [q.lump(z=3 + i, soft=1).slab(VELLUM, [(32, 15 - i * .4), (32 + s * (25 - i), 12 - i * .4), (32 + s * (26 - i), 51), (32, 54 - i * .3)], rise=1.4) for i in range(3)]
        q.lump(z=7, soft=2).limb(VELLUM[:1] + VELLUM[:4] + [VELLUM[3]], (32, 15, 1), (32, 53, 1)); lines(q, [(10, 29, y) for y in (19, 23, 27, 31, 35)] + [(36, 54, y) for y in (18, 22, 26)]); lines(q, [(10, 22, 41)], 'b83434'); q.mark(36, 15, 'b83434', 19, 1); seal(q, 45.4, 39, 9.6, WAX, 8)
    lay(im, model(book), cast=(2, 3))
    def ribbon(q): q.lump(z=0, gloss=.4, soft=1).slab(SCARLET, [(26, 10), (30, 10), (30, 21), (28, 19), (26, 21)], rise=1)
    lay(im, model(ribbon), cast=(1, 1)); star4(im, 42, 35, 4); return im


def i67():
    im = ground(lambda x, y: tone(ramp('06061a 0e1036 1c1c54 34306e 54488c 8870a8 c8a8c8'), .62 - math.hypot(x - 32, y - 28) / 62, int(x), int(y)))
    def scale(q):
        q.lump(z=-6, gloss=.8).limb(GOLD, (32, 8, 1.8), (32, 58, 2)); q.lump(z=-5, gloss=1).limb(GOLD, (8, 17, 1.3), (32, 11, 2), (56, 17, 1.3)); q.lump(z=-5, gloss=1).ball(GOLD, 32, 9, 3); q.lump(z=-5, gloss=.8).ball(GOLD, 32, 59, 12, 2.6)
        for x in (9.6, 54.4): [q.lump(z=-5).limb(GOLD[:5] + [GOLD[4]], (x, 17, .6), (x + k * 5, 42, .6)) for k in (-1, 1)]; q.lump(z=-4, gloss=.9).slab(GOLD, [(x - 6.4, 42), (x + 6.4, 42), (x + 3, 47), (x - 3, 47)], rise=2)
    lay(im, model(scale), cast=(2, 2))
    def mask(q):                                                              # the fox mask of the masked merchant
        W = ramp('6c6488 a8a0bc dcd4dc f8f0e8 fffcf4 ffffff')
        for s in (-1, 1): q.lump(z=0, gloss=.3, soft=1).slab(W, [(32 + s * 5, 23), (32 + s * 16, 8), (32 + s * 18, 30)], rise=3); q.lump(z=4, soft=1).slab(SCARLET, [(32 + s * 9, 22), (32 + s * 14.6, 14), (32 + s * 15.4, 26)], rise=1)
        q.lump(z=2, gloss=.4, soft=4).slab(W, [(15, 28), (20, 21), (32, 19), (44, 21), (49, 28), (47, 40), (40, 48), (35, 55), (29, 55), (24, 48), (17, 40)], rise=8)
        for s in (-1, 1): q.line([(32 + s * 13, 30), (32 + s * 9, 33), (32 + s * 4, 36)], '1a1020', 3); q.line([(32 + s * 13, 28), (32 + s * 8, 30)], 'b83434'); q.mark(32 + s * 8.6 - .5, 33, 'f8cc60', 1, 1); [q.line([(32 + s * 9, 42 + i * 3), (32 + s * 14, 40 + i * 3.4)], 'dc5c48') for i in range(2)]
        q.lump(z=14, gloss=.5).ball(SCARLET, 32, 48, 2.6, 1.9); q.line([(32, 50), (32, 52)], '8c1c28'); [q.lump(z=14, gloss=.5, soft=.6).ball(SCARLET, 32 + math.cos(a) * 2.9, 25.6 + math.sin(a) * 2.9, 2) for a in (i * math.tau / 5 - math.pi / 2 for i in range(5))]; q.lump(z=17).ball(GOLD, 32, 25.6, 1.3)
    lay(im, model(mask), cast=(3, 3)); star4(im, 20, 21, 3); return im


def i68():
    im = desk(32, 24, .6)
    def sheet_(q): q.pose(5, 32, 32); q.lump(soft=1, tex=lambda u, v: (noise(u / 3, v / 3, 4) - .5) * .8).slab(VELLUM, [(9, 8), (55, 8), (56, 57), (8, 57)], rise=1.4); lines(q, [(14, 48, y) for y in (14, 18, 22)]); q.mark(14, 52, '8a6848', 24, 1)
    lay(im, model(sheet_), cast=(3, 3))
    def blot(q): m = q.lump(z=0, gloss=1.1, soft=2); m.ball(INKY, 32, 44, 11.6, 6.4, rz=3).ball(INKY, 23, 47, 4, 2.6, rz=2).ball(INKY, 42, 47, 4.6, 2.6, rz=2); [q.lump(z=0, gloss=1).ball(INKY, x, y, r, rz=1.4) for x, y, r in ((17, 41, 1.5), (47, 40, 1.8), (51, 45, 1.1), (14, 49, 1.2), (36, 53, 1.6))]
    lay(im, model(blot, '0c1028'), cast=None)
    def drop(q): q.lump(z=0, gloss=1.4, soft=4).ball(INKY, 32, 28, 7.4, 7.4).limb(INKY, (32, 24, 6), (32, 17, 3), (32, 10, .7))
    lay(im, model(drop, '04040e'), cast=(3, 3)); shine(im, 29, 26, 5, 'c4d4f0', .7); star4(im, 30, 25, 2); star4(im, 26, 42, 2, 'ffffff', '6c84b8'); return im


def i69():
    im = desk(32, 28, .55)
    def slip(q):
        q.pose(-4, 32, 30); q.lump(soft=1, tex=lambda u, v: (noise(u / 3, v / 3, 9) - .5) * .7).slab(VELLUM, [(14, 5), (50, 5), (50, 57), (47, 55), (44, 58), (41, 55), (38, 58), (35, 55), (32, 58), (29, 55), (26, 58), (23, 55), (20, 58), (17, 55), (14, 57)], rise=1.4); q.mark(18, 9, '8c1c28', 28, 3); lines(q, [(18, 34, y) for y in (16, 20, 24, 28)]); lines(q, [(40, 46, y) for y in (16, 20, 24, 28)], 'b83434'); q.mark(18, 32, '8a6848', 28, 1)
        q.pose(0, 0, 0)
        for s in (-1, 1): q.lump(z=3, gloss=.4, soft=1).slab(SCARLET, [(37 + s * 1, 46), (37 + s * 9, 44), (37 + s * 10, 61), (37 + s * 6, 58), (37 + s * 2, 61)], rise=1.6)
        seal(q, 37, 42, 10.6, GOLD, 8)
    lay(im, model(slip), cast=(3, 3)); star4(im, 31, 36, 5); star4(im, 51, 14, 2); return im


def i70():
    im = ground(lambda x, y: tone(ramp('080a24 141a44 2c2c64 5c3c70 a8585c ec9850 fcd888'), .92 - math.hypot(x - 32, y - 29) / 44, int(x), int(y)))
    def hands(q):
        for i, (x0, y0, x1, y1, sleeve, skin) in enumerate(((2, 52, 21, 38, SCARLET, SKIN), (62, 52, 43, 38, TEAL, ramp('4a2418 74402c a8683c d49460 f0c090 fce0bc')), (16, 64, 26, 46, VIOLET, ramp('74402c b47850 e0a878 f8d4a4 ffe8c8 fff6e4')), (48, 64, 38, 46, CORN, ramp('381a18 5e3020 8a5644 b47c5c d8a47c f0c8a0')))):
            u, v = (x1 - x0), (y1 - y0); n = math.hypot(u, v); u, v = u / n, v / n; q.lump(z=i * 2, soft=1.6, tex=lambda a, e: -.6 if round(a * .6 + e * .4) % 4 == 0 else .2).limb(sleeve, (x0, y0, 6.4), (x0 + u * n * .5, y0 + v * n * .5, 5.6)); q.lump(z=i * 2 + 3, gloss=.5).limb(GOLD, *[(x0 + u * n * .54 - v * k, y0 + v * n * .54 + u * k, 1.3) for k in (-5, 0, 5)])
            q.lump(z=i * 2 + 2, soft=2).limb(skin, (x0 + u * n * .55, y0 + v * n * .55, 3.9), (x1, y1, 4.6)); [q.lump(z=i * 2 + 5, soft=1).limb(skin, (x1 - v * k, y1 + u * k, 1.9), (x1 + u * 5.4 - v * k * .8, y1 + v * 5.4 + u * k * .8, 1.6)) for k in (-3.6, -.8, 2)]
    lay(im, flat(lambda: hollow.lantern(32, 4, 13, string=2, tassel=False)), cast=(2, 3)); shine(im, 32, 26, 30, 'ffe0a0', .42); lay(im, model(hands), cast=(1, 2)); star4(im, 27, 19, 4, 'ffffff', 'fff6cc'); dust(im, 9, 3, ('fcd888', 'fff6cc'), (8, 6, 56, 34)); return im


def i71():
    im = desk(20, 20, .55)
    lay(im, model(lambda q: (q.pose(-3, 32, 40), q.lump(soft=1, tex=lambda u, v: (noise(u / 3, v / 3, 4) - .5) * .7).slab(VELLUM, [(4, 22), (60, 22), (61, 61), (3, 61)], rise=1.4), lines(q, [(9, 40, y) for y in (28, 32, 36)]), q.mark(9, 52, '8c1c28', 46, 1))), cast=(2, 2))
    def shadow_(): poly([(23, 52), (27, 44), (52, 26), (58, 27), (55, 34), (30, 48)], 'c49c6c'); poly([(23, 52), (27, 46), (48, 31), (54, 30), (51, 35), (30, 48)], 'a87c4c')
    lay(im, flat(shadow_), cast=None)
    def pen(q):
        V = ramp('1c1034 342060 543c94 7c64c4 b4a0ec ece0ff'); barb = lambda u, v: (-.9 if round(u * .8 + v * 1.4) % 4 == 0 else .2) + (noise(u / 2, v / 2, 2) - .5) * .5
        q.lump(z=3, gloss=.4, soft=2, tex=barb).slab(V, [(26, 36), (27, 22), (35, 9), (46, 4), (51, 8), (47, 20), (38, 32), (30, 39)], rise=3.4); q.lump(z=7, gloss=.6).limb(PAPER, (22, 50, .9), (30, 34, 1.1), (47, 8, .6)); q.lump(z=6, gloss=1, soft=.8).slab(GOLD, [(22.6, 43), (27, 45), (20.4, 53)], rise=1.6)
    lay(im, model(pen), cast=None)
    def stroke(): l([(20, 53), (16, 50), (13, 54), (10, 50), (8, 54)], '1c2448', 1); b(19, 52, 2, 2, '0c1028')
    lay(im, flat(stroke), cast=None); star4(im, 46, 10, 3, 'ffffff', 'b4a0ec'); return im


def i72():
    im = sky(ramp('3c3c74 6c5c94 b084a0 e8a890 fccc98 ffe8bc fff8e0'), .10, 1, 46); lay(im, flat(lambda: (o(50, 17, 6, 6, 'fffbe4'), b(0, 47, 64, 17, WOOD[2]), b(0, 47, 64, 1, WOOD[4]), [b(x, 48, 1, 16, WOOD[1]) for x in (9, 25, 40, 55)])), cast=None); shine(im, 50, 17, 22, 'fff6d0', .6)
    def chair(q):
        grain_ = lambda u, v: (noise(u / 1.3, v / 8, 3) - .5) * 1.1
        for x in (18, 46): q.lump(z=0, soft=1, tex=grain_).limb(WOOD, (x, 61, 2.3), (x, 9, 2.1)); q.lump(z=2, gloss=.6).ball(WOOD, x, 7, 3)
        for y in (14, 20): q.lump(z=1, soft=1).limb(WOOD, (18, y, 1.8), (46, y, 1.8))
        q.lump(z=5, soft=2, tex=lambda u, v: 1.1 * math.sin(u * .9 + v * .12) - .2, paint=lambda u, v: BLUE if 19.6 < v < 21.4 else None).slab(VELLUM, [(21, 11), (42, 11), (43, 23), (39, 26), (35, 23.6), (30, 26.4), (26, 24), (20, 25)], rise=1.8)
        for x in (25, 32, 39): q.lump(z=0, soft=1).limb(WOOD, (x, 22, 1.4), (x, 40, 1.4))
        q.lump(z=8, soft=1, tex=lambda u, v: (noise(u / 8, v / 1.3, 3) - .5)).slab(WOOD, [(12, 45), (52, 45), (53, 50), (11, 50)], rise=2); q.lump(z=11, gloss=.5, soft=2, tex=lambda u, v: -.5 if (round(u) + round(v)) % 4 == 0 else .1).slab(BLUE, [(14, 39), (50, 39), (52, 46), (12, 46)], rise=3); [q.lump(z=7, soft=1, tex=grain_).limb(WOOD, (x, 50, 2), (x, 62, 1.9)) for x in (14, 50)]
    lay(im, model(chair), cast=(3, 2))
    def loaves(q):
        CRUST = ramp('5c2c10 944c18 c87c2c ecac50 fcd48c fff0c0')
        for x, a in ((24, -14), (39, 12)):
            q.pose(a, x, 36); q.lump(z=20, gloss=.3, soft=2, tex=lambda u, v: .9 if round(u * .5 + v) % 4 == 0 else -.1).ball(CRUST, x, 29, 5, 7.4); q.lump(z=24, soft=2, tex=lambda u, v: (noise(u / 2, v / 4, 5) - .5) * .9).slab(VELLUM[:5] + [VELLUM[4]], [(x - 6.4, 30), (x + 6.4, 30), (x + 5.6, 42), (x - 5.6, 42)], rise=3); q.lump(z=28).limb(SCARLET, (x - 6, 36, .9), (x + 6, 36, .9)); q.lump(z=28).limb(SCARLET, (x, 31, .8), (x, 42, .8)); q.lump(z=30).ball(SCARLET, x, 36, 1.7)
    lay(im, model(loaves), cast=(2, 2)); lay(im, flat(lambda: [l([(x + math.sin(t / 2.6) * 1.6, 20 - t) for t in range(0, 11, 2)], 'fffbf0', 1) for x in (22, 42)]), cast=None); return im
