"""Trade: the first coin, a shop sign, purses, piles and chests of gold, a broken chain, and a pair of scales."""
import math
from card import *

G = 1


def coin(q, x, y, r, z=0, thick=3, star=True, tilt=1.0):
    """The gold coin of the game's first sale: a raised rim, and a star with four points struck into it."""
    e = q.lump(z=z - 2, gloss=.5, soft=1); e.ball(GOLD, x + thick * .8, y + thick, r, r * tilt, rz=3)
    e = q.lump(z=z, gloss=.7, soft=.8); e.ball(GOLD, x, y, r, r * tilt, rz=3.4)
    d = q.lump(z=z + 3.2, soft=.6, tex=lambda u, v: -.95); d.ball(GOLD, x, y, r * .76, r * .76 * tilt, rz=1.1)
    if star:
        s, t = r * .58, r * .17; pts = [(x + math.sin(i * math.pi / 4) * (s if i % 2 == 0 else t * 1.25), y - math.cos(i * math.pi / 4) * (s if i % 2 == 0 else t * 1.25) * tilt) for i in range(8)]
        q.lump(z=z + 5, gloss=1.2, soft=.5, tex=lambda u, v: .7).slab(GOLD, pts, rise=2.4)


def heap(q, x, y, n, rx=8, ry=3.4, step=3.3, z=0, seed=0):
    """A pile of coins seen from a little above."""
    for i in range(n):
        dx = (noise(i * 1.7, seed) - .5) * 2.4; yy = y - i * step; q.lump(z=z + i * .9, gloss=.3, soft=.5, tex=lambda u, v: -1.0 if round(u) % 3 == 0 else 0).ball(GOLD, x + dx, yy + 1.8, rx, ry, rz=1.2); q.lump(z=z + i * .9 + .6, gloss=.9, soft=.5).ball(GOLD, x + dx, yy, rx, ry, rz=1.6)
    q.lump(z=z + n + 1, soft=.4).ball(GOLD[:5] + [GOLD[4]], x + dx, yy, rx * .62, ry * .58, rz=.6)


def purse(q, x, y, s=1.0, cloth=LEATHER, z=0, tied=SCARLET):
    """A full bag of coins, tied at the neck."""
    X = lambda a: x + a * s; Y = lambda a: y + a * s; m = q.lump(z=z, soft=3, tex=lambda u, v: (noise((u - x) / 2.6, (v - y) / 9, 3) - .5) * 1.1)
    m.ball(cloth, X(0), Y(4), 16.5 * s, 13.5 * s, rz=12 * s); m.ball(cloth, X(0), Y(-4), 11 * s, 9 * s, rz=9 * s)
    t = q.lump(z=z + 4, soft=1.2, tex=lambda u, v: -1.1 if round(u - x) % 4 == 0 else .2); t.slab(cloth, [(X(-6), Y(-12)), (X(-10), Y(-20)), (X(-4), Y(-18)), (X(0), Y(-21)), (X(4), Y(-18)), (X(10), Y(-20)), (X(6), Y(-12))], rise=2.4 * s)
    r = q.lump(z=z + 9, gloss=.5, soft=1); r.limb(tied, (X(-7), Y(-12), 2 * s), (X(0), Y(-10.6), 2.2 * s), (X(7), Y(-12), 2 * s)); r.limb(tied, (X(5), Y(-11), 1.8 * s), (X(10), Y(-5), 1.5 * s), (X(9), Y(1), 1.1 * s)); r.limb(tied, (X(5), Y(-11), 1.8 * s), (X(13), Y(-9), 1.4 * s), (X(15), Y(-5), 1.0 * s)); q.lump(z=z + 11, gloss=.8).ball(tied, X(5), Y(-11), 2.8 * s)


def i1():
    im = glow(G, 31, 31, 1.0, .12, 44, 12); lay(im, model(lambda q: coin(q, 30, 31, 20.5)), cast=(3, 3)); shine(im, 23, 20, 9, 'fffbe0', .5); star4(im, 46, 15, 7); star4(im, 14, 47, 3); return im


def i2():
    im = ground(lambda x, y: tone(GROUPS[G][1], .44 + .16 * math.exp(-((x - 32) ** 2 + (y - 36) ** 2) / 420) - (.16 if int(y) % 9 == 0 else 0) - (.16 if (int(x) + (int(y) // 9 % 2) * 8) % 16 == 0 else 0) + (noise(x / 5, y / 5, 2) - .5) * .12, int(x), int(y)))
    def awning():
        for i in range(8):
            x0 = 6 + i * 6.5; col = ('b83434', 'dc5c48', '8c1c28') if i % 2 == 0 else ('f6e6c0', 'fffbe6', 'c8a474'); poly([(x0 + 2, 5), (x0 + 8, 5), (x0 + 6.5, 15), (x0, 15)], col[0]); b(x0 + 1, 6, 2, 8, col[1]); o(x0 + 3, 15.4, 3, 3, col[0]); b(x0 + 1, 17, 4, 1, col[2])
        b(4, 4, 56, 2, GOLD[3]); b(4, 4, 56, 1, GOLD[5])
    lay(im, flat(awning, INK), cast=(0, 3), dark=.5)
    def ropes(): [l([(x, 18), (a, 30)], '2c1610', 3) or l([(x, 18), (a, 30)], 'c49458', 1) for x, a in ((20, 15), (43, 48))]
    lay(im, flat(ropes), cast=(1, 1))
    def sign(q):
        q.pose(-3, 32, 40); q.lump(soft=1, gloss=.2, tex=lambda u, v: (noise(u / 11, v / 1.3, 4) - .5) * 1.5).slab(WOOD, [(10, 30), (54, 30), (56, 33), (56, 50), (54, 53), (10, 53), (8, 50), (8, 33)], rise=2.6)
        q.lump(z=2.2, gloss=.8).limb(GOLD, (11, 33, .9), (53, 33, .9), (53, 50, .9), (11, 50, .9), (11, 33, .9)); pass
        for s in (-1, 1): q.lump(z=5, gloss=.6).ball(LEAFY, 32 + s * 13, 42, 4.6, 2.2, a=s * 28); q.lump(z=6, gloss=.6).ball(LEAFY, 32 + s * 15, 38.6, 3.6, 1.8, a=-s * 40)
        for x in (14, 50): q.lump(z=4, gloss=1).ball(GOLD, x, 31.8, 1.8)
    lay(im, model(sign), cast=(2, 3)); bits(im, (32, 41, 7, 7, 1, 0)); star4(im, 32, 41, 3, 'fff6cc', 'fff0ae'); star4(im, 50, 27, 4); return im


def i3():
    im = glow(G, 32, 34, .86, .10, 42, 10); lay(im, model(lambda q: purse(q, 31, 36, 1.06)), cast=(3, 3))
    bits(im, (51, 53, 6, 3, 2, 0), (49, 50, 6, 3, 1, 0), (12, 51, 5, 5, 1, 1), (20, 55, 5, 2, 1, 0)); star4(im, 46, 14, 4); star4(im, 15, 26, 2); return im


def i4():
    im = glow(G, 32, 30, .88, .10, 44, 10)
    def f(q): heap(q, 32, 51, 11, 9.6, 4, 3.5, 0, 1); heap(q, 15, 53, 6, 8.4, 3.6, 3.4, 8, 5); heap(q, 48.5, 53, 8, 8.4, 3.6, 3.4, 9, 9)
    lay(im, model(f), cast=(3, 2)); bits(im, (32, 16, 9, 4, 1, 1), (14, 36, 8, 3, 1, 0), (48, 29, 8, 3, 1, 0), cast=None, line='74400f'); star4(im, 27, 12, 5); star4(im, 53, 24, 3); star4(im, 10, 31, 2); return im


def i5():
    im = glow(G, 32, 27, 1.0, .06, 40, 14, .04, .16)
    def back(q):
        q.lump(z=0, soft=1, tex=lambda u, v: (noise(u / 10, v / 1.4, 2) - .5) * 1.2 - (1.3 if round(v) in (13, 19) else 0)).slab(WOOD, [(8, 27), (9, 15), (14, 9), (50, 9), (55, 15), (56, 27)], rise=2.5)
        g = q.lump(z=2, gloss=.7, soft=1); g.limb(GOLD, (8, 27, 1.6), (9, 15, 1.6), (14, 9, 1.6), (50, 9, 1.6), (55, 15, 1.6), (56, 27, 1.6)); [q.lump(z=3, gloss=.7, soft=1).limb(GOLD, (x, 9, 1.8), (x, 27, 1.8)) for x in (20, 44)]
    lay(im, model(back), cast=(2, 2)); shine(im, 32, 28, 27, 'fff2b0', .95); r = random.Random(11); bits(im, *[(round(x), round(y), 5, 3, 1, 0) for y, x in sorted((34 - 9 * math.sin((x - 8) / 48 * math.pi) * r.random() ** .6, x) for x in [11 + r.random() * 42 for _ in range(24)])], cast=None, line='6a3a10')
    def front(q):
        q.lump(z=10, soft=1, tex=lambda u, v: (noise(u / 10, v / 1.4, 7) - .5) * 1.3 - (1.3 if round(v) in (43, 50) else 0)).slab(WOOD, [(7, 35), (57, 35), (55, 57), (9, 57)], rise=2.5)
        g = q.lump(z=12, gloss=.8, soft=1); g.limb(GOLD, (7, 36, 1.9), (57, 36, 1.9)); g.limb(GOLD, (9, 56, 1.7), (55, 56, 1.7)); [q.lump(z=12.5, gloss=.8, soft=1).limb(GOLD, (x, 37, 1.9), (x, 56, 1.9)) for x in (18, 46)]
        q.lump(z=16, gloss=1).slab(GOLD, [(26, 34), (38, 34), (38, 44), (32, 48), (26, 44)], rise=2); q.mark(31, 38, '2a1408', 2, 3); q.mark(31, 41, '2a1408', 2, 2)
    lay(im, model(front), cast=(2, 2)); star4(im, 23, 24, 3); star4(im, 42, 21, 5); star4(im, 31, 15, 3); return im


def i6():
    im = glow(G, 32, 30, 1.0, .10, 46, 16, .03, .13)
    def f(q):
        purse(q, 32, 44, .96, SCARLET, 0, GOLD); pass
    lay(im, model(f), cast=(3, 2)); bits(im, (31, 47, 6, 6, 1, 1), (11, 55, 5, 3, 2, 0), (12, 52, 5, 3, 1, 0), (53, 55, 5, 3, 2, 0), (52, 52, 5, 3, 1, 0), (53, 49, 5, 3, 1, 0))
    def crown(q):
        k = q.lump(gloss=1, soft=1); k.slab(GOLD, [(18, 25), (14, 13), (23, 18), (32, 9), (41, 18), (50, 13), (46, 25)], rise=2.8); k = q.lump(z=3, gloss=1); k.limb(GOLD, (18, 25.6, 2.4), (32, 27, 2.6), (46, 25.6, 2.4))
        for x, y in ((14, 12.6), (32, 9.4), (50, 12.6)): q.lump(z=4, gloss=1).ball(GOLD, x, y, 2.5)
        for x, y, col in ((23, 21.4, BLUE), (32, 20, SCARLET), (41, 21.4, LEAFY)): q.lump(z=5, gloss=1.5).ball(col, x, y, 2.6, 3)
    lay(im, model(crown), cast=(1, 3)); star4(im, 52, 20, 4); star4(im, 21, 14, 3); return im


def i7():
    im = glow(G, 33, 31, .84, .10, 42, 10); lay(im, model(lambda q: coin(q, 31, 31, 16.5, thick=2.6)), cast=(3, 3))
    def chain(q):
        def link(x, y, a, flat_, z):
            c_, s_ = math.cos(math.radians(a)), math.sin(math.radians(a)); R = lambda u, v: (x + u * c_ - v * s_, y + u * s_ + v * c_)
            if flat_: q.lump(z=z, gloss=.9, soft=.8).limb(IRON, (*R(-4.6, 0), 1.9), (*R(4.6, 0), 1.9))
            else: q.lump(z=z, gloss=.9, soft=.8).limb(IRON, *[(*R(math.cos(t * math.tau / 12) * 5.2, math.sin(t * math.tau / 12) * 3.2), 1.5) for t in range(13)])
        for i in range(6): link(8 + i * 6.6, 50 - i * 5.0 - (i == 5) * 1.5, -37, i % 2, 10 + i % 2)
        for i in range(3): link(57 - i * 6.0, 9 + i * 4.8, 141, i % 2, 10 + i % 2)
    lay(im, model(chain), cast=(2, 3))
    def burst(): [l([(44 + math.cos(a) * 3, 22 + math.sin(a) * 3), (44 + math.cos(a) * r, 22 + math.sin(a) * r)], col, 1) for a, r, col in ((-2.2, 9, 'fff6cc'), (-.2, 10, 'fff6cc'), (.9, 9, 'f8cc60'), (2.4, 6, 'f8cc60'), (-1.2, 7, 'ffffff'))]
    lay(im, flat(burst), cast=None); star4(im, 44, 22, 4); return im


def i8():
    im = glow(G, 27, 32, .86, .10, 44, 10)
    def f(q):
        q.lump(z=0, gloss=.8).limb(GOLD, (32, 15, 2.2), (32, 50, 2.6)); q.lump(z=1, gloss=.8).ball(GOLD, 32, 53, 12, 3.6, rz=4).ball(GOLD, 32, 49.6, 6.4, 2.8, rz=4)
        q.lump(z=4, gloss=1).limb(GOLD, (15, 23, 1.5), (24, 19, 1.9), (32, 15.8, 2.2), (40, 13, 1.9), (49, 10.6, 1.5)); q.lump(z=7, gloss=1).ball(GOLD, 32, 14.6, 4.2); q.lump(z=10, gloss=1.4).ball(SCARLET, 32, 14.4, 2.2)
        for x, y, h in ((15, 23, 17), (49, 10.6, 17)): [q.lump(z=3, soft=.5).limb(GOLD[:5] + [GOLD[4]], (x, y, .7), (x + s * 7.4, y + h, .7)) for s in (-1, 1)]
        for x, y in ((15.4, 41), (48.6, 28.6)): q.lump(z=9, gloss=.7).slab(GOLD, [(x - 9, y), (x + 9, y), (x + 6, y + 4.6), (x, y + 6), (x - 6, y + 4.6)], rise=2.4); q.lump(z=11, gloss=.8).limb(GOLD, (x - 9, y, 1.1), (x + 9, y, 1.1))
        q.lump(z=7, soft=.8, tex=lambda u, v: (noise(u / 2, v / 2, 3) - .5)).ball(LEAFY, 48.8, 25.4, 3.8, 3.2, rz=3); q.mark(49, 21, '1a4a28', 1, 2)
    lay(im, model(f), cast=(3, 2)); bits(im, (13, 38, 4, 2, 2, 0), (19, 38, 4, 2, 2, 0), (13, 35, 4, 2, 1, 0), (18, 35, 4, 2, 1, 0), (16, 32, 4, 2, 1, 0), cast=None); star4(im, 20, 28, 4); star4(im, 44, 44, 2); return im
