"""Secrets and mishaps: fast asleep, the bag that will not close, Ah Pae's new trade, the fly in the purse, not today, meant to do that, one more day, and the first coin again."""
import math
from card import *
import hero, night
from group01 import coin

G = 10


def i73():
    im = ground(lambda x, y: tone(ramp('0c0a28 181644 2c2868 484890 7478b8 b0b4e0 e8e8fc'), .18 + .34 * max(0, 1 - math.hypot(x - 14, y - 12) / 34) + y / 400, int(x), int(y))); stars(im, 10, 4, (5, 5, 58, 24))
    def moon(q): q.lump(gloss=.6, soft=2).slab(CORN, [(18, 5), (11, 7), (8, 13), (10, 20), (17, 23), (13, 18), (12.6, 11)], rise=3)
    lay(im, model(moon), cast=None)
    def pillow(q): q.lump(z=0, soft=5, gloss=.2, tex=lambda u, v: -.4 if round(u * .7 + v * .7) % 7 == 0 else .1).slab(ramp('545c94 8c94c4 c4cce8 e8ecfa ffffff ffffff'), [(1, 41), (10, 34), (54, 33), (63, 40), (63, 66), (1, 66)], rise=9)
    lay(im, model(pillow), cast=(1, 1))
    man = hero.portrait().crop((18, 34, 78, 88)); p = man.load()                # his own face, with the eyes shut and the mouth open
    X, Y = 18, 34; skin = ('fbd0a4', 'edb587')
    def face():
        kit.im.alpha_composite(man)
        for x0, cols in ((41, ('fbd0a4',) * 8), (54, ('fbd0a4', 'fbd0a4') + ('edb587',) * 6)):
            for i, col in enumerate(cols): b(x0 - X + i, 68 - Y, 1, 9, col)
            b(x0 - X, 67 - Y, 8, 1, '7b3a24'); [b(x0 - X + i, 72 - Y + d, 1, 1, '401c17') for i, d in enumerate((0, 1, 2, 2, 2, 2, 1, 0))]; [b(x0 - X + i, 75 - Y, 1, 1, '552a2e') for i in (1, 6)]
        b(50 - X, 78 - Y, 7, 5, 'edb587'); b(51 - X, 79 - Y, 5, 4, '5a1420'); b(50 - X, 80 - Y, 7, 2, '5a1420'); b(51 - X, 82 - Y, 5, 1, 'd8606c'); b(51 - X, 79 - Y, 5, 1, '9d4b35')
    lay(im, line_round(flat(face, size=man.size), '2a1420'), (1, 1), (2, 2))
    def drool(): b(34, 50, 2, 6, '8cdcf0'); b(34, 50, 1, 4, 'e8fcff'); b(33, 55, 4, 2, '8cdcf0'); b(33, 55, 1, 1, 'e8fcff'); o(29.5, 46.5, 3.6, 3.6, '9ce4f4'); o(30, 47, 2.5, 2.5, '74c4e4'); b(27, 44, 2, 2, 'ffffff')
    lay(im, flat(drool, '2c5484'), cast=None); return im


def i74():
    im = glow(G, 32, 24, .92, .12, 44, 14)
    def veg(q):
        for x, y, a, n in ((21, 17, -20, 1.0), (43, 18, 24, .9)):                 # carrots
            c_, s_ = math.sin(math.radians(a)), math.cos(math.radians(a)); q.lump(z=0, gloss=.5, soft=1, tex=lambda u, v: -.6 if round(v) % 4 == 0 else .1).limb(FIRE, (x - c_ * 18, y + s_ * 18, 5), (x, y, 4.4)); [q.lump(z=-1, soft=1).limb(LEAFY, (x, y, 1.4), (x + c_ * 10 + k * 4, y - s_ * 10 + abs(k) * 2, .8)) for k in (-1, 0, 1)]
        q.lump(z=4, gloss=.6, soft=2, tex=lambda u, v: (noise(u / 1.6, v / 1.6, 3) - .5) * 1.4).ball(LEAFY, 32, 22, 9.4, 8.6); q.lump(z=9, gloss=.9, soft=2).ball(SCARLET, 22, 28, 6.4, 6); q.lump(z=12).slab(LEAFY, [(19, 23), (22, 25), (25, 23), (22, 21)], rise=1); q.lump(z=9, gloss=.7, soft=2).ball(ramp('1c0c34 3c1c5c 64348c 9058b4 c494dc f0dcfc'), 42, 28, 6, 7.4, a=24); q.lump(z=12).ball(LEAFY, 45, 21.6, 3, 2)
        for i in range(4): q.lump(z=10, gloss=.9, soft=.8).ball(CORN, 31 + (i % 2) * 3.4, 29 + (i // 2) * 3.4, 2)
    lay(im, model(veg), cast=(2, 2))
    def bag(q):
        hide_ = lambda u, v: (noise(u / 3, v / 3, 6) - .5) * .9; q.lump(z=0, soft=5, tex=hide_).ball(LEATHER, 32, 46, 22, 14.6, rz=12); q.lump(z=8, soft=2, tex=hide_).slab(LEATHER, [(12, 35), (20, 32), (32, 34), (44, 32), (52, 35), (52, 41), (40, 39), (24, 39), (12, 41)], rise=3); [q.lump(z=12, soft=1).limb(LEATHER[1:] + [LEATHER[5]], (x, 37, 2.2), (x, 59, 2)) for x in (20, 44)]; [q.lump(z=15, gloss=1).slab(GOLD, [(x - 3, 46), (x + 3, 46), (x + 3, 52), (x - 3, 52)], rise=1.4) for x in (20, 44)]; [q.mark(x - 1, 48, '4a2416', 2, 2) for x in (20, 44)]
        [q.line([(x, 44 + i * 3), (x + 4, 43 + i * 3)], 'ecc078') for i in range(4) for x in (30,)]; q.line([(32, 41), (31, 46), (33, 50), (32, 56)], '24100c')
    lay(im, model(bag), cast=(2, 3)); lay(im, flat(lambda: [(l([(x, y), (x + a, y + e)], 'fffbe0', 1)) for x, y, a, e in ((9, 30, -3, -4), (14, 24, -3, -5), (55, 30, 3, -4), (51, 23, 3, -5))]), cast=None); bits(im, (55, 14, 3, 3, 0, 0)); return im


def i75():
    import lender
    im = glow(G, 32, 28, 1.0, .10, 48, 16, .03, .13, ramp('1c0a30 3c1450 6c2468 a84468 e08050 fcc458 fff4b0'))
    lay(im, line_round(lender.proud(.45), '1a0c1c'), (-13, -5), (2, 3)); star4(im, 50, 13, 7, 'ffffff', 'fff0a0'); star4(im, 23, 30, 3); star4(im, 12, 12, 3); bits(im, (53, 51, 4, 3, 1, 0), (56, 56, 4, 3, 1, 0), (48, 57, 5, 3, 1, 0)); return im


def i76():
    im = ground(lambda x, y: tone(ramp('1c1228 30203c 4c3454 6c4c6c 947088 bc9ca8 e4d0cc'), .74 - math.hypot(x - 32, y - 30) / 60 + (noise(x / 6, y / 6, 2) - .5) * .1, int(x), int(y)))
    def purse_(q):
        hide_ = lambda u, v: (noise(u / 3, v / 3, 6) - .5) * .9; q.lump(z=0, soft=3).ball(ramp('0c0612 1c0e18 2c1620 3c2028 4c2c30 5c3838'), 31, 35, 19, 7, rz=3); q.lump(z=5, soft=4, tex=hide_).slab(LEATHER, [(11, 37), (20, 41), (32, 42.6), (43, 41), (52, 37), (55, 48), (50, 58), (13, 58), (8, 48)], rise=7); q.lump(z=12, gloss=.9).limb(GOLD, (11, 37, 1.9), (20, 41, 1.9), (32, 42.6, 1.9), (43, 41, 1.9), (52, 37, 1.9)); q.lump(z=-3, gloss=.9).limb(GOLD, (11, 36, 1.7), (20, 29, 1.7), (32, 27, 1.7), (43, 29, 1.7), (52, 36, 1.7)); [q.lump(z=14, gloss=1.1).ball(GOLD, x, 44.6, 2.3) for x in (30, 34.6)]
        q.lump(z=14, soft=1, tex=lambda u, v: -.5 if round(u) % 2 == 0 else .2).slab(ramp('3c3c6c 5c64a0 8c94cc b8c0e4 dce0f4 ffffff'), [(39, 48), (47, 47), (48, 54), (40, 55)], rise=1.2); [q.line([(x, y), (x + a, y + e)], 'ecc078') for x, y, a, e in ((38, 50, 2, 0), (38, 53, 2, 0), (47, 49, 2, 0), (48, 52, 2, 0), (42, 47, 0, -2), (45, 55, 0, 2))]
    lay(im, model(purse_), cast=(2, 3))
    def path_(): [b(x, y, 1, 1, 'f4e8dc') for x, y in ((30, 33), (27, 31), (25, 28), (26, 25), (29, 23), (32, 24), (33, 28), (36, 30), (39, 29))]
    lay(im, flat(path_), cast=None)
    lay(im, flat(lambda: [l([(43 + sx * 2, 15 + i * 3), (43 + sx * 7, 13 + i * 4), (43 + sx * 8, 16 + i * 5)], '14101c', 1) for sx in (-1, 1) for i in range(3)]), cast=None)
    def fly(q):
        q.pose(18, 43, 16)
        for s in (-1, 1): q.lump(z=1, gloss=1, soft=1).slab(ramp('7c94b4 a4c0d4 c8e0ec e4f4f8 ffffff ffffff'), [(43 + s * 1.6, 12), (43 + s * 8, 11), (43 + s * 12, 15), (43 + s * 10.6, 20), (43 + s * 6, 19)], rise=1.2)
        q.lump(z=5, gloss=.9, soft=2, tex=lambda u, v: -1.2 if round(v) % 3 == 0 else .2).ball(ramp('0c1014 18242c 284048 40686c 6c9c94 b4dcc8'), 43, 19, 4, 6); q.lump(z=7, gloss=.5, soft=1).ball(ramp('0c1014 1c242c 30383c 4c5860 7c888c c0c8c8'), 43, 12, 3.6, 3); [q.lump(z=10, gloss=1.2).ball(SCARLET, 43 + s * 2.9, 9.4, 2.5, 2.7) for s in (-1, 1)]; [q.line([(43 + s * 8.6, 13), (43 + s * 8, 18)], 'a4c0d4') for s in (-1, 1)]
    lay(im, model(fly), cast=(2, 3)); return im


def i77():
    im = ground(lambda x, y: tone(ramp('0c0a18 1c1628 30243c 483850 645068 887088 b49cb0'), .30 + (noise(x / 6, y / 4, 3) - .5) * .3 - (.18 if (int(y) % 9 == 0 or (int(x) + (int(y) // 9 % 2) * 6) % 12 == 0) and y < 50 else 0) + (.2 if y > 50 else 0), int(x), int(y)))
    def door(): b(3, 10, 24, 42, '0a0614'); o(15, 12, 12, 9, '0a0614'); [b(x, y, 3, 3, 'dc3c34') or b(x, y, 2, 2, 'fcd060') for x, y in ((9, 19), (15, 19), (8, 31), (13, 31))]; l([(9, 25), (11, 24), (13, 26), (15, 24), (17, 25)], 'f0e8e0', 1)
    lay(im, flat(door), cast=None)
    def rim(q): [q.lump(z=2, soft=1.4, tex=lambda u, v: (noise(u / 2, v / 2, 2) - .5) * 1.4).ball(STONE, x, y, 4, 3.8, rz=3) for x, y in ((27, 47), (28, 40), (28, 33), (27, 26), (26, 19), (23, 12), (18, 7), (11, 5), (5, 6))]
    lay(im, model(rim), cast=(2, 2)); shine(im, 58, 30, 34, 'fff0c0', .5)
    run = hero.figure_('run', 3); q = run.load()
    for y in range(42, 46):
        for x in range(34): q[x, y] = (0, 0, 0, 0)                              # without the shadow: he is in the air
    lean = Image.new('RGBA', (44, 46))
    for y in range(46): lean.paste(run.crop((0, y, 34, y + 1)), (round((45 - y) * .16), y))
    lay(im, line_round(lean, '180c14'), (23, 11), (-2, 3))
    def dash(): [(b(x, y, n, 1, 'fff6e0')) for x, y, n in ((17, 28, 7), (14, 36, 9), (18, 44, 8))]; [(o(x, y, r, r * .8, 'd8c4b4'), o(x - .5, y - .5, r * .6, r * .5, 'f4e8dc')) for x, y, r in ((22, 55, 4), (29, 57, 3), (15, 57, 2.6))]; [(o(x, y, 1.5, 1.9, '8cdcf0'), b(round(x) - 1, round(y) - 1, 1, 1, 'ffffff')) for x, y in ((31, 13), (27, 19), (36, 8))]
    lay(im, flat(dash), cast=None); return im


def i78():
    im = ground(lambda x, y: tone(ramp('1c1424 302434 4c3c4c 6c5864 94808c bcaeb0 e4dcd8'), .44 + (noise(x / 3, y / 3, 3) - .5) * .25 - (.24 if (int(y) % 13 == 0 or (int(x) + (int(y) // 13 % 2) * 8) % 16 == 0) else 0), int(x), int(y)))
    lay(im, flat(lambda: [l(p, '140c1a', 1) for p in ([(14, 47), (8, 51), (5, 49)], [(15, 52), (10, 58)], [(25, 53), (28, 59)], [(18, 33), (12, 28), (8, 29)])]), cast=None)
    man = hero.figure_('away'); q = man.load()
    for y in range(42, 46):
        for x in range(34):
            if q[x, y][3] and q[x, y][0] < 110 and sum(q[x, y][:3]) < 300 and q[x, y][2] >= q[x, y][0] - 12: q[x, y] = (0, 0, 0, 0)
    lay(im, line_round(man.transpose(Image.ROTATE_90), '180c14'), (8, 22), (3, 4))
    def bump(q): q.lump(gloss=.8, soft=2).ball(ramp('7c1c2c b43c44 e06c64 f8a090 ffd0bc fff0e4'), 23, 30, 4.4, 5)
    lay(im, model(bump), cast=(1, 1))
    def stars_(q):
        for x, y, r in ((9, 20, 4.6), (21, 11, 5.6), (35, 15, 4.6)): q.lump(gloss=1, soft=1).slab(CORN, [(x + math.sin(i * math.pi / 5) * (r if i % 2 == 0 else r * .45), y - math.cos(i * math.pi / 5) * (r if i % 2 == 0 else r * .45)) for i in range(10)], rise=2)
    lay(im, flat(lambda: kit.d.arc((7, 9, 38, 27), 175, 372, fill=c('f4e8dc'))), cast=None); lay(im, model(stars_), cast=(1, 2))
    def slime(q): q.lump(gloss=.9, soft=3).slab(TEAL, [(43, 19), (45, 11), (51, 7), (57, 11), (60, 19), (56, 21), (47, 21)], rise=6); [q.mark(x, 13, '08262e', 2, 3) for x in (48, 53)]; q.mark(50, 17, '08262e', 3, 1)
    lay(im, model(slime), cast=(2, 2)); return im


def i79():
    im = ground(lambda x, y: tone(ramp('1c1424 3c2434 6c4038 a06840 cc985c ecc88c fff0c8'), .20 + .62 * max(0, 1 - math.hypot(x - 48, y - 14) / 54) if y < 46 else .50 + (noise(x / 11, y / 1.3, 4) - .5) * .4, int(x), int(y)))
    def calendar(q):
        q.pose(-4, 26, 32); q.lump(z=0, soft=1).slab(WOOD, [(6, 10), (47, 10), (47, 55), (6, 55)], rise=2); [q.lump(z=2 + i, soft=1).slab(WHITE, [(8, 12 - i * .4), (45, 12 - i * .4), (45, 53 - i), (8, 53 - i)], rise=1.2) for i in range(3)]; q.lump(z=7, gloss=.5, soft=1).slab(SCARLET, [(8, 11), (45, 11), (45, 21), (8, 21)], rise=1.6); [q.lump(z=10, gloss=1).limb(SILVER, (x, 7, 1.3), (x, 14, 1.3)) for x in (14, 39)]
        sun = [(26.4 + math.sin(i * math.pi / 5) * (3.8 if i % 2 == 0 else 1.7), 16 - math.cos(i * math.pi / 5) * (3.8 if i % 2 == 0 else 1.7)) for i in range(10)]; q.lump(z=10, gloss=.8).slab(CORN, sun, rise=1)
        for j in range(5):
            for i in range(6):
                x, y = 11 + i * 5.7, 25 + j * 5.2; last = j == 4 and i == 3; q.mark(x, y, 'fcdc70' if last else 'dcd6e8', 4, 4)
                if j * 6 + i < 27: q.line([(x, y), (x + 3, y + 3)], 'b83434'); q.line([(x + 3, y), (x, y + 3)], 'b83434')
        q.line([(26, 43.4), (33.6, 43.4), (33.6, 51), (26, 51), (26, 43.4)], 'dc5c48')
    lay(im, model(calendar), cast=(2, 3))
    def mug(q):
        q.lump(z=-1, gloss=.6).limb(TEAL, (55, 42, 1.9), (61, 43, 1.9), (61, 50, 1.9), (55, 52, 1.9)); q.lump(z=2, gloss=.6, soft=3).slab(TEAL, [(38, 39), (57, 39), (56, 57), (52, 60), (43, 60), (39, 57)], rise=7); q.lump(z=9, gloss=.7, soft=1).ball(TEAL[1:] + [TEAL[5]], 47.4, 39, 9.8, 3.4, rz=1.4); q.lump(z=11, gloss=.9, soft=1).ball(ramp('1c0c0c 341810 542c1a 7c4828 a8703c d4a468'), 47.4, 39.2, 7.9, 2.3, rz=.8); [q.lump(z=12, gloss=.5, soft=.6).ball(CORN, 47.4 + math.cos(a) * 2.6, 50 + math.sin(a) * 2.6, 1.7) for a in (i * math.tau / 5 for i in range(5))]
    lay(im, model(mug), cast=(2, 3)); lay(im, flat(lambda: [l([(x + math.sin(t / 2.8 + k) * 1.8, 34 - t) for t in range(0, n, 2)], 'fffbf0', w) for x, k, n, w in ((44, 0, 14, 1), (49, 2, 19, 2), (54, 4, 12, 1))]), cast=None); return im


def i80():
    im = glow(G, 32, 30, 1.0, .14, 48, 16, .03, .13, ramp('1c0c3c 381860 6c3484 b05c8c f09c70 fcd470 fff8c4')); cols = night.GOLD
    def things(q, X, Y):                                                      # the crown between the ears, the first coin in both paws
        t = lambda a, e: (X + a, Y + e); q.lump(z=60, gloss=1, soft=1).slab(cols, [t(-10.4, -16), t(-13, -27), t(-6, -21.4), t(0, -29.4), t(6, -21.4), t(13, -27), t(10.4, -16)], rise=2.4); q.lump(z=64, gloss=1).limb(cols, (*t(-10, -16), 2.3), (*t(0, -14.8), 2.5), (*t(10, -16), 2.3))
        for a, e in ((-13, -27), (0, -29.4), (13, -27)): q.lump(z=65, gloss=1).ball(cols, *t(a, e), 2.4)
        for a, e, col in ((-5.6, -19.4, BLUE), (0, -21, SCARLET), (5.6, -19.4, LEAFY)): q.lump(z=66, gloss=1.5).ball(col, *t(a, e), 2.1, 2.6)
        from night import coach
        for s in (-1, 1): q.lump(z=70, gloss=.15).limb(coach.FUR, (*t(s * 24, 32), 6), (*t(s * 19, 27), 5.4)); q.lump(z=82, gloss=.25).ball(coach.SOCK, *t(s * 14.6, 26.6), 6.4, 5.2)
    cat_ = night.cat(64, 76, 32, 29.6, .80, more=things, bow=False, glad=False, moon=False, whisk=True)
    gold = model(lambda q: coin(q, 31.4, 52.6, 11, thick=1.6, star=False), '3e1c0a'); star = flat(lambda: [poly([(31 + math.sin(i * math.pi / 4) * (7.4 if i % 2 == 0 else 2.2) + d, 52 - math.cos(i * math.pi / 4) * (7.4 if i % 2 == 0 else 2.2) + d) for i in range(8)], col) for d, col in ((1, GOLD[1]), (0, GOLD[5]))]); below = cat_.copy(); lay(im, below.crop((0, 0, 64, 64)), cast=(2, 3))
    lay(im, gold, cast=(1, 1)); lay(im, star, cast=None); paws = Image.new('RGBA', (64, 64))
    def mitts(q): [q.lump(gloss=.25, soft=2).ball(ramp('9284ac bcb0cc e0d8e0 fbf3ea ffffff ffffff'), 32 + s * 12, 54, 5, 4.4) for s in (-1, 1)]; [q.mark(32 + s * 12 + a - .5, 54, 'a894b4', 1, 3) for s in (-1, 1) for a in (-2, 1.6)]
    lay(im, model(mitts, night.INK), cast=(1, 1)); star4(im, 39, 45, 4); star4(im, 55, 30, 2); star4(im, 9, 29, 2); return im
