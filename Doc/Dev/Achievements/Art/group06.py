"""Plumhollow: the cat at the door, the coach in the clouds, the gate, the shop, the tea, the lantern in the mist, the chair, three knots of jade."""
import math
from card import *
import hollow
import night
from hollow import AMBER, BLUE as SKYBLUE, DARKWOOD, GILT, JADE, LEAF, RED, MARBLE

G = 6
PAPER_ = GROUPS[G][1]


def mist(im, rows, seed=1, col='c8d4e8'):
    """Long flat clouds: (y, how dense)."""
    p = im.load(); q = tuple(bytes.fromhex(col))
    for y0, k in rows:
        for y in range(y0 - 3, y0 + 4):
            for x in range(N):
                t = k * (1 - abs(y - y0) / 4) * (.45 + .75 * noise(x / 9 + y0, y0, seed)); t = math.floor(t * 6 + (BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16) / 6
                if t > 0 and 0 <= y < N: v = p[x, y]; p[x, y] = tuple(round(v[i] + (q[i] - v[i]) * min(1, t)) for i in range(3)) + (255,)
    return im


def i41():
    im = ground(lambda x, y: tone(ramp('06081e 0e1438 1a2458 2c3c7c 4c60a0 8094c4 b8c8e0'), .12 + y / 130, int(x), int(y)))
    def door():
        b(30, 4, 34, 60, WOOD[1]); b(33, 6, 31, 58, 'f8943c'); [b(33, 6 + i, 31, 1, mix('fcd060', 'd8702c', i / 58)) for i in range(58)]; b(30, 4, 3, 60, WOOD[3]); b(30, 4, 1, 60, WOOD[4]); b(33, 6, 31, 2, WOOD[1]); b(33, 8, 1, 56, 'fff0a4'); b(50, 8, 14, 56, WOOD[2]); [b(x, 8, 1, 56, WOOD[1]) for x in (54, 59)]; b(50, 8, 1, 56, WOOD[4]); o(53, 37, 1.6, 1.6, GOLD[4])
    lay(im, flat(door), cast=None); shine(im, 40, 40, 30, 'fff0b0', .4); stars(im, 10, 3, (5, 5, 28, 26))
    lay(im, night.cat(64, 72, 26, 35, .82, side=1), (0, 0), (2, 2)); return im


def i42():
    im = ground(lambda x, y: tone(ramp('0c1038 1c2464 3c4494 7468b8 b894cc f0c4d0 fff0dc'), .10 + y / 72, int(x), int(y))); stars(im, 14, 8, (5, 5, 58, 26)); lay(im, flat(lambda: (o(50, 14, 8, 8, 'fff6cc'), o(50, 14, 7, 7, 'fffbe8'), o(52, 12, 2, 2, 'f0e4c0'), o(47, 16, 1.4, 1.4, 'f0e4c0'))), cast=None); shine(im, 50, 14, 17, 'fff0c0', .5)
    def coach_():                                                             # the cabin of the lantern coach: blue roof with ears, red walls, a moon window
        b(14, 31, 36, 18, RED[1]); b(15, 32, 34, 17, RED[3]); b(15, 32, 34, 2, RED[1]); b(15, 44, 34, 1, GILT[3]); [b(x, 32, 2, 17, GILT[3]) for x in (14, 48)]; [b(x, 32, 1, 17, GILT[5]) for x in (14, 48)]
        hollow.roof(32, 30, 50, 15, 'blue', .56, 6, 5, None, 0, False, False)
        for s in (-1, 1): poly([(32 + s * 6, 17), (32 + s * 11, 7), (32 + s * 16, 19)], SKYBLUE[1]); poly([(32 + s * 7.4, 17), (32 + s * 11, 9), (32 + s * 14.6, 18)], SKYBLUE[3]); poly([(32 + s * 9, 17), (32 + s * 11, 12), (32 + s * 13, 17)], 'f8a0b0'); b(32 + s * 11, 6, 1, 2, GILT[5])
        o(32, 39, 6.4, 6.4, GILT[1]); o(32, 39, 5.4, 5.4, GILT[4]); o(32, 39, 4, 4, 'fcd060'); o(31.6, 38.6, 2.4, 2.4, 'fff6cc'); [(b(x, 36, 5, 7, DARKWOOD[1]), b(x + 1, 37, 3, 5, 'fcd060'), b(x + 2, 37, 1, 5, DARKWOOD[1])) for x in (18, 41)]
        b(11, 49, 42, 3, DARKWOOD[1]); b(11, 49, 42, 1, GILT[4])
        for x in (18, 46): o(x, 52, 7, 7, DARKWOOD[0]); o(x, 52, 6, 6, GILT[3]); o(x, 52, 4.4, 4.4, '241226'); [l([(x, 52), (x + math.cos(a) * 5, 52 + math.sin(a) * 5)], RED[4], 1) for a in (i * math.tau / 6 + .3 for i in range(6))]; o(x, 52, 1.8, 1.8, GILT[5])
        for x in (8, 56): hollow.lantern(x, 31, 3, string=2, tassel=False)
    lay(im, flat(coach_, '140c24'), (0, 1), (2, 3))
    def clouds(q): [q.lump(z=i, soft=3).ball(WHITE, x, y, r, r * .72, rz=r * .6) for i, (x, y, r) in enumerate(((6, 57, 9), (18, 60, 9), (30, 58, 8), (43, 60, 9), (55, 57, 10), (62, 52, 6), (2, 51, 5)))]
    lay(im, model(clouds, None), cast=None); lay(im, flat(lambda: [b(x, y, n, 1, 'f8ecf4') for x, y, n in ((6, 27, 9), (10, 29, 6), (50, 33, 10), (2, 41, 8))]), cast=None); return im


def i43():
    im = sky(ramp('1c3c78 3460a0 5c94c4 94c4d8 cce4dc fcecc8 fff8e4'), .08, 1, 56); lay(im, flat(lambda: [poly(p, col) for p, col in (([(0, 48), (12, 30), (24, 44), (38, 26), (54, 42), (64, 34), (64, 64), (0, 64)], '5c94a8'), ([(0, 54), (18, 42), (34, 50), (52, 40), (64, 48), (64, 64), (0, 64)], '3c7080'))]), cast=None)
    def gate():
        b(0, 56, 64, 8, hollow.STONE[3]); b(0, 56, 64, 1, hollow.STONE[5]); [b(x, 57, 1, 7, hollow.STONE[2]) for x in range(4, 64, 9)]
        for x in (17, 46): hollow.column(x, 24, 56, 6)
        hollow.beam(10, 54, 33, 5); hollow.beam(13, 51, 27, 4, 3); b(25, 31, 15, 9, GILT[3]); b(26, 32, 13, 7, SKYBLUE[1]); hollow.blossom(32, 35, 3.4)
        hollow.roof(32, 24, 58, 17, 'blue', .52, 8, 5, None, 0, False, False); b(20, 7, 25, 2, GILT[3]); b(20, 7, 25, 1, GILT[5]); [o(x, 7, 2, 2, GILT[4]) for x in (20, 44)]; o(32, 5.6, 2.4, 2.4, JADE[4])
        for x in (26, 39): hollow.lantern(x, 40, 3, string=1, tassel=True)
    lay(im, flat(gate), cast=(1, 2)); [lay(im, flat(lambda: hollow.blossom(x, y, r)), cast=(1, 1)) for x, y, r in ((7, 50, 4), (12, 54, 3.4), (56, 51, 4), (51, 55, 3))]; return im


def i44():
    im = ground(lambda x, y: tone(ramp('160c30 2c1c50 54347c 8c5494 cc8098 f8b898 ffe4bc'), .08 + y / 92, int(x), int(y))); stars(im, 6, 5, (6, 5, 58, 12))
    def shop():
        b(6, 26, 52, 32, RED[1]); b(8, 28, 48, 28, DARKWOOD[1]); hollow.lattice(8, 30, 15, 17, 'square', True, RED, 2); hollow.lattice(42, 30, 15, 17, 'square', True, RED, 2); b(24, 30, 17, 27, 'd8702c'); b(25, 31, 15, 25, 'fcb448'); b(27, 33, 11, 20, 'ffdc7c')
        hollow.column(6, 24, 58, 5); hollow.column(58, 24, 58, 5); hollow.column(24, 28, 58, 3, rings=False); hollow.column(41, 28, 58, 3, rings=False); b(4, 57, 56, 4, hollow.STONE[3]); b(4, 57, 56, 1, hollow.STONE[5]); b(7, 48, 17, 9, DARKWOOD[3]); b(7, 48, 17, 1, GILT[4]); b(41, 48, 17, 9, DARKWOOD[3]); b(41, 48, 17, 1, GILT[4])
        hollow.roof(32, 25, 60, 15, 'rose', .58, 7, 5, None, 0, False, False); b(16, 10, 33, 2, GILT[3]); b(16, 10, 33, 1, GILT[5]); hollow.lantern(14, 29, 4, string=1); hollow.lantern(50, 29, 4, string=1)
    lay(im, flat(shop), cast=None); lay(im, model(lambda q: __import__('group01').coin(q, 31.4, 43, 10.4, thick=2)), cast=(2, 3)); star4(im, 39, 35, 5); return im


def i45():
    im = glow(G, 32, 26, .80, .10, 44, 0, cols=ramp('0c0e28 1a1e48 2e3468 54487c 98688c e0a48c ffe0b0'))
    lay(im, flat(lambda: (b(0, 50, 64, 14, DARKWOOD[2]), b(0, 50, 64, 2, DARKWOOD[4]), [b(x, 54 + x % 3 * 3, 11, 1, DARKWOOD[1]) for x in (5, 21, 37, 52)])), cast=None)
    def cup(q):
        q.lump(z=0, gloss=.8, soft=2).ball(WHITE, 32, 53, 21, 4.4, rz=3); q.lump(z=3, gloss=.6, soft=3, paint=lambda u, v: SKYBLUE[:1] + SKYBLUE[1:4] + SKYBLUE[5:6] + ['ffffff'] if (38.6 < v < 40.6) or 47.4 < v < 48.6 else None).slab(WHITE, [(14, 32), (50, 32), (48, 43), (42, 51), (37, 53), (27, 53), (22, 51), (16, 43)], rise=8)
        q.lump(z=9, gloss=.6, soft=1).ball(WHITE, 32, 32, 18.4, 5, rz=2); q.lump(z=11.6, gloss=.9, soft=1).ball(ramp('4a3008 84580c c08c1c e8bc44 fce08c fff6c8'), 32, 32.4, 15.6, 3.5, rz=1)
    lay(im, model(cup), cast=(2, 2)); lay(im, flat(lambda: hollow.blossom(32, 44, 4)), cast=None); lay(im, flat(lambda: hollow.blossom(37, 32, 2.8)), cast=None)
    def steam(): [l([(x + math.sin(t / 3.2 + k) * 2.6 * (1 - t / 40), 27 - t) for t in range(0, n, 2)], col, w) for x, k, n, w, col in ((24, 0, 17, 2, 'dcd8ec'), (32, 2, 22, 2, 'f4f0fa'), (40, 4, 16, 2, 'dcd8ec'))]
    lay(im, flat(steam), cast=None); star4(im, 50, 14, 3); star4(im, 14, 17, 2); return im


def i46():
    im = ground(lambda x, y: tone(ramp('080a20 10163a 1e2856 34447a 5c709c 94a8c0 c8d4dc'), .10 + .55 * max(0, y - 14) / 60 + .34 * math.exp(-((x - 32) ** 2 + (y - 36) ** 2) / 520), int(x), int(y)))
    def road(): poly([(26, 33), (38, 33), (60, 64), (4, 64)], '4a4a70'); poly([(28, 33), (36, 33), (52, 64), (12, 64)], '6c6c90'); [b(32 - w / 2 + dx, y, w, 1, '8c90ac') for y, w, dx in ((38, 5, -1), (42, 7, 2), (47, 10, -3), (53, 13, 3), (59, 15, -4))]; [(b(x, y0, w, 64 - y0, '0c1030'), [poly([(x + w / 2 - 9 + j, y0 + j * 7 + 3), (x + w / 2, y0 + j * 7 - 8), (x + w / 2 + 9 - j, y0 + j * 7 + 3)], col) for j in range(4)]) for x, y0, w, col in ((9, 18, 2, '16204a'), (54, 15, 2, '16204a'), (2, 26, 2, '10163a'), (61, 27, 2, '10163a'))]
    lay(im, flat(road), cast=None); mist(im, ((31, .8), (37, .55), (58, .5)), 4)
    lay(im, flat(lambda: (b(41, 14, 2, 44, DARKWOOD[1]), b(41, 14, 1, 44, DARKWOOD[3]), b(28, 14, 16, 2, DARKWOOD[1]), b(28, 14, 16, 1, DARKWOOD[4]), b(40, 57, 4, 2, DARKWOOD[1]), hollow.lantern(30, 16, 9, string=3))), cast=(2, 2)); shine(im, 30, 29, 27, 'fcb860', .5); mist(im, ((47, .5), (54, .7)), 9); star4(im, 27, 25, 3, 'ffffff', 'fff6cc'); return im


def i47():
    im = ground(lambda x, y: tone(ramp('0c0820 1c1038 381c50 642c5c a04460 e07c60 fcc890'), .86 - math.hypot(x - 32, y - 18) / 52, int(x), int(y)))
    def floor_(): b(0, 52, 64, 12, DARKWOOD[2]); b(0, 52, 64, 1, DARKWOOD[5]); [b(x, 53, 1, 11, DARKWOOD[1]) for x in (10, 23, 41, 54)]
    lay(im, flat(floor_), cast=None); lay(im, flat(lambda: hollow.lantern(32, 3, 8, string=2)), cast=(1, 2)); shine(im, 32, 18, 26, 'ffb070', .5)
    def chair(q):
        W = ramp('1c0a14 3c1620 682a2c 98463a cc7450 f4b080'); g = q.lump(z=0, gloss=.6, soft=1)
        g.limb(W, (21, 56, 1.9), (21.6, 29, 1.8), (22, 27.6, 1.8)); g.limb(W, (43, 56, 1.9), (42.4, 29, 1.8), (42, 27.6, 1.8)); q.lump(z=2, gloss=.7, soft=1).limb(W, (17, 29, 1.4), (22, 27.4, 2.3), (32, 26, 2.6), (42, 27.4, 2.3), (47, 29, 1.4)); q.lump(z=1, soft=1, gloss=.4).slab(W, [(28.6, 28), (35.4, 28), (36, 43), (28, 43)], rise=2); q.lump(z=3.6, gloss=.8).ball(GOLD, 32, 34.6, 2.4)
        q.lump(z=6, gloss=.5, soft=1).slab(W, [(18, 42), (46, 42), (49, 47), (15, 47)], rise=2.4); q.lump(z=8, gloss=.5, soft=2).ball(SCARLET, 32, 42.4, 12.4, 3.2, rz=2.4); g = q.lump(z=7, gloss=.6, soft=1); g.limb(W, (17, 47, 1.9), (17, 59, 1.7)); g.limb(W, (47, 47, 1.9), (47, 59, 1.7)); q.lump(z=6, soft=1).limb(W, (17, 54, 1.1), (47, 54, 1.1))
    lay(im, model(chair), cast=(3, 2)); [lay(im, flat(lambda: (b(x, y, 2, 1, 'f6b0c4'), b(x + 1, y + 1, 1, 1, 'dc7c9c'))), cast=None) for x, y in ((11, 30), (51, 37), (8, 46), (55, 24), (38, 58))]; return im


def i48():
    im = glow(G, 32, 28, .80, .10, 46, 14)
    def knot(q, x, y, s, z, cord=SCARLET):
        R = lambda u, v: (x + u * s, y + v * s); q.lump(z=z, gloss=.4).limb(cord, (*R(0, -24), 1.1 * s), (*R(0, -12), 1.1 * s))
        for k in (-1, 1): q.lump(z=z + 1, gloss=.5, soft=.6).limb(cord, *[(*R(k * (4.6 + math.cos(t * math.tau / 12) * 3.6), -8 + math.sin(t * math.tau / 12) * 3.0), 1.2 * s) for t in range(13)])
        q.lump(z=z + 3, gloss=.7).ball(GOLD, *R(0, -8.4), 2.4 * s)
        q.lump(z=z + 3, gloss=1.2, soft=1).limb(TEAL, *[(*R(math.cos(t * math.tau / 20) * 6, 1.4 + math.sin(t * math.tau / 20) * 6), 2.7 * s) for t in range(21)]); q.lump(z=z + 2, gloss=.6).ball(cord, *R(0, 9.6), 2.2 * s)
        q.lump(z=z + 2, soft=1, tex=lambda u, v: -1 if round(u) % 2 == 0 else .4).slab(cord, [R(-2, 11), R(2, 11), R(4, 24), R(-4, 24)], rise=2 * s)
    lay(im, model(lambda q: (knot(q, 14.6, 30, 1.0, 0), knot(q, 49.4, 30, 1.0, 0), knot(q, 32, 33, 1.22, 12))), cast=(2, 3)); star4(im, 28, 31, 5); star4(im, 12, 27, 3); star4(im, 53, 27, 3); return im
