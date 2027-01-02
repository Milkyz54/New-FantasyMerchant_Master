"""Fights: the cave, a practice sword, crossed swords over a horned beast, burning stairs, the tenth floor, the boss's horns, the shield at the gate, a shield of glass."""
import math
from card import *

G = 4
ROCK, BONE, CRYSTAL, HIDE = ramp('14101e 2a2236 443a50 645870 8c7e94 b8acb8'), ramp('4a3428 86644a c49c70 ecd4a4 fbf0cc fffdf0'), ramp('1c0c40 44207c 7c40c0 b070ec dcacff fbe8ff'), ramp('1c0820 3c1038 68204c 983860 c85c78 f09c98')


def blocks(u, v, w=9, h=6): return -1.5 if round(v) % h == 0 or (round(u) + (round(v) // h % 2) * (w // 2)) % w == 0 else (noise(u / 2, v / 2, 3) - .5) * 1.1


def sword(q, x0, y0, x1, y1, z=6, blade=SILVER, grip=LEATHER, guard=GOLD, wide=3.4, gem=SCARLET):
    """From the pommel at x0, y0 to the point at x1, y1."""
    n = math.hypot(x1 - x0, y1 - y0); u, v = (x1 - x0) / n, (y1 - y0) / n; p = lambda t, s=0: (x0 + u * t - v * s, y0 + v * t + u * s)
    q.lump(z=z, gloss=1, soft=.8).slab(blade, [p(12, -wide), p(n - 6, -wide * .9), p(n, 0), p(12, 0)], rise=2).slab([blade[max(0, i - 1)] for i in range(6)], [p(12, 0), p(n, 0), p(n - 6, wide * .9), p(12, wide)], rise=1.4)
    q.lump(z=z + 2, gloss=.3, soft=1, tex=lambda a, e: -.9 if round((a * u + e * v)) % 3 == 0 else .2).limb(grip, (*p(2), 1.9), (*p(11), 1.9)); q.lump(z=z + 4, gloss=.9).limb(guard, (*p(12, -7.4), 1.6), (*p(11, -3), 1.9), (*p(11, 3), 1.9), (*p(12, 7.4), 1.6)); q.lump(z=z + 4, gloss=.9).ball(guard, *p(1), 2.8); q.lump(z=z + 7, gloss=1.4).ball(gem, *p(11.4), 1.9)


def i25():
    im = ground(lambda x, y: tone(ROCK, .34 + (noise(x / 7, y / 5, 3) - .5) * .8 - y / 260 + blocks(x, y, 15, 11) * .05, int(x), int(y)))
    def mouth(): o(32, 34, 17, 22, '0c0618'); b(15, 34, 35, 27, '0c0618')
    lay(im, flat(mouth), cast=None); p = im.load()
    for y in range(12, 62):                                                   # the light from inside
        for x in range(15, 50):
            if (y < 34 and math.hypot((x - 32) / 17, (y - 34) / 22) <= 1) or y >= 34: p[x, y] = rgb(tone(['0c0618', '1a0a34'] + CRYSTAL[1:], max(0, 1.02 - math.hypot((x - 32) * 1.1, (y - 45)) / 29), x, y, .8))
    def steps(): [b(21 - i * 2, 51 + i * 3, 23 + i * 4, 3, c_) or b(21 - i * 2, 51 + i * 3, 23 + i * 4, 1, k) for i, (c_, k) in enumerate((('44207c', 'dcacff'), ('3a2058', 'b070ec'), ('2a2236', '7c40c0')))]
    lay(im, flat(steps), cast=None)
    def arch(q):
        for i in range(11): a = math.pi * (1 + i / 10); x, y = 32 + math.cos(a) * 20, 34 + math.sin(a) * 23; q.lump(z=4, soft=1.4, tex=lambda u, v, i=i: (noise(u / 2, v / 2, i) - .5) * 1.4).ball(ROCK, x, y, 4.9, 4.9, rz=4)
        for s in (-1, 1): [q.lump(z=4, soft=1.4, tex=lambda u, v, j=j, s=s: (noise(u / 2, v / 2, j * 3 + s) - .5) * 1.4).ball(ROCK, 32 + s * 20.4, 41 + j * 8, 5.2, 4.9, rz=4) for j in range(3)]
        for x, y, r, a in ((11, 55, 8, -24), (16, 57, 6, 8), (53, 54, 9, 18), (48, 57, 6, -14)): c_, s_ = math.sin(math.radians(a)), math.cos(math.radians(a)); q.lump(z=12, gloss=1.1, soft=.8).slab(CRYSTAL, [(x - 2.6, y + 3), (x - 2.6 + c_ * r, y - s_ * r), (x + c_ * (r + 5), y - s_ * (r + 5)), (x + 2.6 + c_ * r, y - s_ * r), (x + 2.6, y + 3)], rise=2)
    lay(im, model(arch), cast=(2, 2)); star4(im, 32, 40, 5, 'ffffff', 'dcacff'); star4(im, 22, 30, 2, 'ffffff', 'dcacff'); star4(im, 41, 25, 2, 'ffffff', 'dcacff'); return im


def i26():
    im = glow(G, 36, 26, .95, .10, 44, 12)
    lay(im, model(lambda q: sword(q, 11, 54, 52, 11, blade=ramp('4c2a1a 74452a 9c6a3e c49458 e4c08a f8e0b4'), grip=LEATHER, guard=WOOD, wide=4.4, gem=LEAFY)), cast=(3, 3))
    def grain_(): [l([(x, y), (x + n, y - n * 1.05)], '8a5a34', 1) for x, y, n in ((28, 37, 6), (38, 27, 5), (33, 30, 3), (44, 21, 3))]
    lay(im, flat(grain_), cast=None)
    def swish(): kit.d.arc((2, 4, 58, 60), 292, 352, fill=c('fffbe0'), width=2); kit.d.arc((-2, 0, 62, 64), 300, 345, fill=c('f8c470'), width=1)
    lay(im, flat(swish), cast=None); star4(im, 51, 11, 8, 'ffffff', 'ffe9a0'); star4(im, 15, 22, 2); return im


def i27():
    im = glow(G, 32, 30, .92, .10, 44, 14)
    lay(im, model(lambda q: (sword(q, 8, 57, 55, 8, 4), sword(q, 56, 57, 9, 8, 0))), cast=(2, 3))
    def beast(q):
        for s in (-1, 1): q.lump(z=3, gloss=.5, soft=1, tex=lambda u, v: -.8 if round(u * .7 + v) % 4 == 0 else .2).limb(BONE, (32 + s * 9, 27, 4), (32 + s * 17, 23, 3.3), (32 + s * 20.4, 14.6, 2.2), (32 + s * 17.6, 8.6, .8)); q.lump(z=6, soft=1).slab(HIDE, [(32 + s * 10, 30), (32 + s * 20, 27), (32 + s * 18, 35), (32 + s * 11, 37)], rise=2)
        fur_ = lambda u, v: (noise(u / 1.8, v / 3, 6) - .5) * 1.1
        q.lump(z=8, soft=4, tex=fur_).ball(HIDE, 32, 34, 14, 12.6, rz=11).ball(HIDE, 32, 42, 10.4, 9.6, rz=11); q.lump(z=17, soft=2, tex=fur_).ball(HIDE[1:] + [HIDE[5]], 32, 45, 7.4, 5.4, rz=5)
        for s in (-1, 1): q.lump(z=20, soft=1).limb(HIDE[:1] + HIDE[:5], (32 + s * 10, 27.4, 2), (32 + s * 3.6, 31.4, 1.9)); q.mark(32 + s * 7 - 2, 32, '1a0410', 4, 4); q.mark(32 + s * 7 - 1.5, 33, 'fcd060', 3, 2); q.mark(32 + s * 6.4 - .5, 33, 'fffbe0', 1, 1); q.mark(32 + s * 2.6 - .5, 44, '1a0410', 2, 1); q.lump(z=24, gloss=.5, soft=.6).slab(BONE, [(32 + s * 6.4 - 1.6, 48.4), (32 + s * 6.4 + 1.6, 48.4), (32 + s * 6.4, 54)], rise=1.4)
        q.line([(25, 48.4), (39, 48.4)], '1a0410')
    lay(im, model(beast), cast=(2, 3)); star4(im, 52, 12, 4); star4(im, 12, 12, 4); return im


def torch(im, x, y, s=1.0):
    def f(q):
        q.lump(z=0, soft=1, gloss=.4).slab(IRON, [(x - 3 * s, y), (x + 3 * s, y), (x + 1.6 * s, y + 8 * s), (x - 1.6 * s, y + 8 * s)], rise=1.6)
        q.lump(z=2, soft=2).ball(FIRE[1:] + [FIRE[5]], x, y - 2 * s, 3.8 * s, 3.8 * s).limb(FIRE[1:] + [FIRE[5]], (x, y - 3 * s, 3 * s), (x - 1.4 * s, y - 7 * s, 1.9 * s), (x + .6 * s, y - 11 * s, .6)); q.lump(z=7, soft=2).ball(FIRE[3:] + ['fff6b4', 'fffbe0', 'ffffff'], x, y - 2 * s, 2 * s, 2.4 * s)
    shine(im, x, y - 4 * s, 15 * s, 'f8943c', .62); lay(im, model(f), cast=(1, 1)); return im


def i28():
    im = ground(lambda x, y: tone(ROCK, .26 + blocks(x, y, 13, 8) * .09 - y / 420, int(x), int(y)))
    def gate(): b(17, 8, 30, 30, '080410'); o(32, 14, 15, 9, '080410')
    lay(im, flat(gate), cast=None); p = im.load()
    for y in range(6, 40):
        for x in range(17, 47): p[x, y] = rgb(tone(ramp('080410 200818 4a1018 882018 d04c1c f89838 fcd060'), .74 - math.hypot((x - 32) * .9, y - 36) / 42, x, y)) if p[x, y][:3] == (8, 4, 16) else p[x, y]
    def stairs(q):
        for i in range(5): w = 14 + i * 3.4; y = 34 + i * 5.4; q.lump(z=i * 3, soft=.8, tex=lambda u, v: (noise(u / 2.4, v / 1.6, 5) - .5) * 1.0).slab(STONE, [(32 - w, y), (32 + w, y), (32 + w + 1, y + 7), (32 - w - 1, y + 7)], rise=1.6); q.lump(z=i * 3 + 1, soft=.5).limb(STONE[1:] + [STONE[5]], (32 - w, y + .6, 1), (32 + w, y + .6, 1))
    lay(im, model(stairs), cast=(0, 3)); shine(im, 32, 34, 17, 'f89838', .45); torch(im, 9.6, 27, 1.05); torch(im, 54.4, 27, 1.05); dust(im, 12, 4, ('fcd060', 'f8943c'), (18, 8, 46, 32)); return im


def i29():
    im = ground(lambda x, y: tone(ROCK, .24 + blocks(x, y, 13, 8) * .08, int(x), int(y)))
    def slab_(q): q.lump(soft=1, tex=lambda u, v: (noise(u / 3, v / 3, 8) - .5) * 1.2).slab(STONE, [(13, 8), (51, 8), (54, 11), (54, 57), (10, 57), (10, 11)], rise=3.4); q.lump(z=3.6, gloss=.6).limb(GOLD, (15, 13, .9), (49, 13, .9), (49, 52, .9), (15, 52, .9), (15, 13, .9))
    lay(im, model(slab_), cast=(2, 3))
    def ten():                                                                # the numeral of the floor, cut into the stone: a sign, not a word
        for dx, dy, col in ((1, 1, STONE[5]), (0, 0, '5c1010')): [poly([(x0 + dx, 17 + dy), (x0 + 7 + dx, 17 + dy), (x1 + 7 + dx, 48 + dy), (x1 + dx, 48 + dy)], col) for x0, x1 in ((18, 39), (39, 18))]; b(16 + dx, 16 + dy, 11, 3, col); b(37 + dx, 16 + dy, 11, 3, col); b(16 + dx, 46 + dy, 11, 3, col); b(37 + dx, 46 + dy, 11, 3, col)
        for x0, x1 in ((20, 41), (41, 20)): l([(x0, 18), (x1, 47)], 'e0541c', 3); l([(x0, 18), (x1, 47)], 'fcd060', 1)
    lay(im, flat(ten), cast=None); shine(im, 32, 32, 26, 'f8943c', .42)
    def chips(): [l(p, STONE[0], 1) for p in ([(50, 14), (46, 18), (48, 22)], [(12, 42), (16, 45), (15, 50)], [(28, 9), (30, 13)])]
    lay(im, flat(chips), cast=None); star4(im, 32, 32, 4, 'ffffff', 'fcd060'); dust(im, 8, 6, ('fcd060', 'f8943c'), (18, 14, 46, 50)); return im


def i30():
    im = glow(G, 32, 32, .86, .06, 42, 16, .03, .12, ramp('0c0416 1e0a30 40144c 782050 c03848 f08048 fcd078'))
    def skull(q):
        for s in (-1, 1): q.lump(z=2, gloss=.7, soft=1.2, tex=lambda u, v: -1 if round(u * .5 * s + v) % 5 == 0 else .2).limb(ramp('140a20 2a1838 4a2c58 745080 a884ac dcc4d8'), (32 + s * 8, 27, 6), (32 + s * 18, 24, 5.2), (32 + s * 25, 15, 3.8), (32 + s * 21, 7, 1)); [q.lump(z=6, gloss=1).limb(GOLD, (32 + s * a, e, r), (32 + s * (a + .6), e + 2 * r, r)) for a, e, r in ((15, 21, 2.2), (22.6, 15.6, 1.8))]
        q.lump(z=8, soft=3, gloss=.3).slab(ramp('180c1c 341c34 5c3450 8c5870 bc8c94 ecccbc'), [(19, 24), (26, 19), (38, 19), (45, 24), (45, 35), (40, 46), (35, 54), (29, 54), (24, 46), (19, 35)], rise=7)
        q.lump(z=15, gloss=.9, soft=1).slab(GOLD, [(24, 21), (32, 17.6), (40, 21), (36, 25), (32, 33), (28, 25)], rise=2.4); q.lump(z=18, gloss=1.5).ball(SCARLET, 32, 23.4, 2.8, 3.2)
        for s in (-1, 1): q.line([(32 + s * 11, 29), (32 + s * 4, 34)], '0c0414', 3); q.mark(32 + s * 7.6 - 2, 33, '0c0414', 4, 4); q.mark(32 + s * 7.4 - 1.5, 34, 'ff5c3c', 3, 2); q.mark(32 + s * 7 - .5, 34, 'fff6b4', 1, 1); q.mark(32 + s * 2.4 - .5, 42, '0c0414', 1, 3)
        for i in range(-2, 3): q.lump(z=16, soft=.6).slab(BONE, [(32 + i * 3 - 1.3, 48), (32 + i * 3 + 1.3, 48), (32 + i * 3, 52.6)], rise=1)
    lay(im, model(skull), cast=(2, 3)); shine(im, 24, 35, 6, 'ff5c3c', .4); shine(im, 40, 35, 6, 'ff5c3c', .4); star4(im, 15, 17, 4); star4(im, 49, 20, 3); dust(im, 10, 9, ('fcd078', 'f08048')); return im


def i31():
    im = ground(lambda x, y: tone(ramp('1c1034 402050 7c3058 bc4c50 ec8450 fcc070 fff0b0'), .12 + y / 74 - abs(x - 32) / 190, int(x), int(y)))
    def gate(q):
        for x in (12, 52): q.lump(z=2, soft=1, tex=lambda u, v: blocks(u, v, 7, 5)).slab(STONE, [(x - 8, 20), (x + 8, 20), (x + 8, 62), (x - 8, 62)], rise=3); [q.lump(z=3, soft=.8).slab(STONE, [(x + a - 2.4, 14), (x + a + 2.4, 14), (x + a + 2.4, 21), (x + a - 2.4, 21)], rise=2) for a in (-6, 0, 6)]; q.lump(z=4, soft=.8).limb(STONE[1:] + [STONE[5]], (x - 8.6, 21, 1.5), (x + 8.6, 21, 1.5))
        q.lump(z=0, soft=1, tex=lambda u, v: blocks(u, v, 7, 5)).slab(STONE, [(18, 26), (46, 26), (46, 62), (18, 62)], rise=3); [q.lump(z=1, soft=.8).slab(STONE, [(a - 2.4, 21), (a + 2.4, 21), (a + 2.4, 27), (a - 2.4, 27)], rise=2) for a in (24, 32, 40)]
    lay(im, model(gate), cast=None)
    def flags(): [(b(x, 5, 1, 10, WOOD[1]), poly([(x + 1, 5), (x + 8, 7), (x + 1, 10)], 'b83434'), b(x + 1, 6, 4, 1, 'dc5c48')) for x in (12, 52)]
    lay(im, flat(flags), cast=None)
    def shield(q):
        pts = lambda k: [(32 - 15 * k, 41 - 18 * k), (32, 41 - 21 * k), (32 + 15 * k, 41 - 18 * k), (32 + 15 * k, 41 + 1 * k), (32 + 9.6 * k, 41 + 12 * k), (32, 41 + 18.4 * k), (32 - 9.6 * k, 41 + 12 * k), (32 - 15 * k, 41 + 1 * k)]
        q.lump(z=12, gloss=.9, soft=1).slab(GOLD, pts(1.06), rise=2.4); q.lump(z=15, gloss=.5, soft=2, paint=lambda u, v: BLUE if (u < 32) == (v < 40) else SCARLET).slab(BLUE, pts(.84), rise=3.4)
        st = [(32 + math.sin(i * math.pi / 4) * (9.6 if i % 2 == 0 else 3), 40 - math.cos(i * math.pi / 4) * (9.6 if i % 2 == 0 else 3)) for i in range(8)]; q.lump(z=20, gloss=1.1, soft=.8).slab(GOLD, st, rise=2.4)
    lay(im, model(shield), cast=(2, 3)); star4(im, 21, 25, 5); return im


def i32():
    im = glow(G, 32, 30, .80, .08, 42, 14)
    pts = lambda k, dy=0: [(32 - 20 * k, 31 + dy - 20 * k), (32, 31 + dy - 24 * k), (32 + 20 * k, 31 + dy - 20 * k), (32 + 20 * k, 31 + dy + 1 * k), (32 + 13 * k, 31 + dy + 15 * k), (32, 31 + dy + 24 * k), (32 - 13 * k, 31 + dy + 15 * k), (32 - 20 * k, 31 + dy + 1 * k)]
    def rim(q): q.lump(gloss=1, soft=1).slab(SILVER, pts(1.0), rise=3)
    lay(im, model(rim), cast=(3, 3))
    pane = flat(lambda: poly(pts(.84), 'ffffff')); a = pane.getchannel('A'); q = im.load(); m = a.load()
    for y in range(N):                                                        # clear glass: what lies behind shines through, two bright stripes cross it
        for x in range(N):
            if m[x, y] < 128: continue
            k = (x + y * .9); band = 1 if 46 < k < 54 else .8 if 57 < k < 60 else 0; base = tone(ramp('1c5c8c 2c84b4 54b0d4 8cd4ec bceefa e8fcff'), .78 - (x + y) / 190 + band * .30, x, y); q[x, y] = rgb(base)
    def edge(): l(pts(.84) + [pts(.84)[0]], 'e8fcff', 1); l([pts(.84)[2], pts(.84)[3], pts(.84)[4], pts(.84)[5]], '1c5c8c', 1)
    lay(im, flat(edge), cast=None)
    def heart(q): q.lump(z=0, gloss=1, soft=3).ball(SCARLET, 27.6, 28, 6, 5.8, a=-24).ball(SCARLET, 36.4, 28, 6, 5.8, a=24).ball(SCARLET, 32, 32, 6, 6).ball(SCARLET, 32, 36, 3.4, 4).ball(SCARLET, 32, 39, 1.4, 2.6)
    lay(im, model(heart, '143c60'), cast=(2, 2)); star4(im, 18, 16, 6); star4(im, 47, 45, 4); star4(im, 46, 12, 2); return im
