"""Farm and water: the first sprout, a basket of turnips, a glove with corn, four leaves round a seed, a chick, a pen with a heart, the rod, the golden fish."""
import math
from card import *

G = 2
SOIL, TURNIP, CHICK = ramp('1e100c 3a2016 5c3422 80502e a87444 cc9c64'), ramp('5a1c48 90305e c85a84 f09cb0 fcd4d4 ffffff'), ramp('8a4a10 c47c18 f0b42c fcd858 fff09c ffffe0')


def earth(q, y=50, z=0, x0=3, x1=61, seed=1): q.lump(z=z, soft=2, tex=lambda u, v: (noise(u / 3, v / 2, seed) - .5) * 1.8).ball(SOIL, (x0 + x1) / 2, y + 12, (x1 - x0) / 2, 13, rz=8)
def leaf(q, x, y, long, wide, a, cols=LEAFY, z=8, rib=True):
    """One leaf from its stalk at x, y outwards."""
    c_, s_ = math.cos(math.radians(a)), math.sin(math.radians(a)); R = lambda u, v: (x + u * c_ - v * s_, y + u * s_ + v * c_); q.lump(z=z, gloss=.4, soft=1).slab(cols, [R(0, 0), R(long * .22, -wide * .8), R(long * .5, -wide), R(long * .8, -wide * .55), R(long, 0), R(long * .8, wide * .55), R(long * .5, wide), R(long * .22, wide * .8)], rise=2.6)
    if rib: q.line([R(long * .1, 0), R(long * .78, 0)], cols[1])


def i9():
    im = glow(G, 32, 24, .98, .14, 42, 12)
    def f(q):
        earth(q); q.lump(z=5, soft=1).limb(LEAFY, (32, 53, 2.2), (31.4, 42, 2), (32, 31, 1.7)); leaf(q, 31.4, 33, 21, 7.4, -148); leaf(q, 32.4, 32, 22, 7.8, -30); q.lump(z=3, soft=1.5, tex=lambda u, v: (noise(u / 2, v / 2, 8) - .5) * 1.6).ball(SOIL, 27, 52, 6, 3.6).ball(SOIL, 38, 53, 7, 3.4)
        for x, y, r in ((14, 54, 1.8), (51, 55, 2.2), (45, 58, 1.4)): q.lump(z=12, gloss=.3).ball(STONE, x, y, r, r * .8)
    lay(im, model(f), cast=(2, 2)); [b(x, y, 2, 2, 'c8f6ff') or b(x, y, 1, 1, 'ffffff') for x, y in ()]; lay(im, flat(lambda: [(o(x, y, 1.6, 1.8, '8ce0ec'), b(round(x) - 1, round(y) - 1, 1, 1, 'ffffff')) for x, y in ((18, 23), (47, 24))]), cast=(1, 1)); star4(im, 32, 13, 4, 'ffffff', 'fff6b8'); return im


def turnip(q, x, y, r, a=0, z=0, top=True):
    c_, s_ = math.cos(math.radians(a)), math.sin(math.radians(a)); R = lambda u, v: (x + u * c_ - v * s_, y + u * s_ + v * c_)
    g = q.lump(z=z, gloss=.6, soft=2, paint=lambda u, v: TURNIP if (u - x) * -s_ + (v - y) * c_ < -r * .18 + math.sin(u * 1.3) * .5 else WHITE); g.ball(WHITE, x, y, r, r * .92, rz=r * .8); g.limb(WHITE, (*R(0, r * .7), r * .4), (*R(1, r * 1.5), .6))
    if top: [leaf(q, *R(0, -r * .8), r * 1.9, r * .42, -90 + a + e, z=z + 1 + i * .3, rib=False) for i, e in enumerate((-34, 32, -2))]


def i10():
    im = glow(G, 32, 28, .84, .10, 42, 12)
    def f(q):
        q.lump(z=0, soft=1, tex=lambda u, v: -.9 if round(u + v) % 4 == 0 else .3).limb(WOOD, *[(32 - math.cos(t * math.pi / 14) * 23, 38 - math.sin(t * math.pi / 14) * 29, 2) for t in range(15)])
        turnip(q, 18, 32, 8, -24, 4); turnip(q, 46, 32, 8, 26, 4); turnip(q, 32, 29, 9.6, 2, 7)
        q.lump(z=16, soft=2, tex=lambda u, v: (.9 if (math.floor(u / 4) + math.floor(v / 3)) % 2 else -.7) - (.8 if round(v) % 3 == 0 else 0)).slab(CORN[:1] + WOOD[1:], [(7, 37), (57, 37), (54, 52), (49, 58), (15, 58), (10, 52)], rise=4); q.lump(z=20, soft=1, gloss=.3, tex=lambda u, v: -.9 if round(u - v) % 4 == 0 else .3).limb(WOOD, (7, 38, 2.5), (32, 40, 2.7), (57, 38, 2.5))
    lay(im, model(f), cast=(3, 2)); star4(im, 50, 20, 3); return im


def i11():
    im = glow(G, 34, 26, .9, .10, 44, 12, cols=ramp('1c1c0c 3a3612 625a1c 90822c c0a844 e4cc6c f8ecb0'))
    def ears(q):
        for i, (x, y, a) in enumerate(((20, 13, -14), (32, 9, 0), (44, 13, 15))):
            c_, s_ = math.sin(math.radians(a)), math.cos(math.radians(a)); q.lump(z=i, soft=1).limb(CORN, (32, 52, 1.2), (x + c_ * -14, y + s_ * 18, 1.1), (x, y, .9))
            for j in range(5):
                for s in (-1, 1): X, Y = x - c_ * j * 3.9 + s * 3.1, y + s_ * j * 3.9; q.lump(z=3 + i + j * .2, gloss=.8, soft=.8).ball(CORN, X, Y, 2.1, 3.4, a=s * 26 + a)
            q.lump(z=5 + i, gloss=.8).ball(CORN, x + c_, y - s_ * 3.2, 1.9, 3.3, a=a); [q.line([(x + k * 2 + c_ * 2, y - 2), (x + k * 3.6 + c_ * 7, y - 7)], CORN[4]) for k in (-1, 1)]
    lay(im, model(ears), cast=(3, 2))
    def glove(q):
        hide_ = lambda u, v: (noise(u / 3, v / 3, 6) - .5) * .9
        m = q.lump(z=10, soft=3, tex=hide_); m.ball(LEATHER, 32, 43, 13, 9.4, rz=8)
        for i in range(4): x = 22 + i * 6.6; q.lump(z=14 + i * .2, soft=1.4, tex=hide_).limb(LEATHER, (x, 47, 3.7), (x - .4, 40 - (1, 2.4, 2, .4)[i], 3.5))
        q.lump(z=19, soft=1.4, tex=hide_).limb(LEATHER, (17, 47, 4), (22, 44.6, 3.8), (29, 44.4, 3.2)); q.lump(z=12, soft=1.5).slab(LEATHER, [(21, 50), (43, 50), (47, 60), (17, 60)], rise=3); q.lump(z=17, gloss=.5, soft=1).limb(LEAFY, (20, 52, 2), (32, 53.4, 2.2), (44, 52, 2)); q.lump(z=20, gloss=1).ball(GOLD, 32, 53.4, 2.2)
    lay(im, model(glove), cast=(2, 2)); star4(im, 51, 20, 3); star4(im, 12, 25, 2); return im


def i12():
    im = glow(G, 32, 32, .88, .10, 44, 16, .03)
    kinds = (('3a1838 782a54 c0507c f090a8 fcc8d0 fff0f0', -135), ('143c1c 24682c 48982c 84c83c c0e868 f0ffb0', -45), ('5c1c08 9c3410 d8601c f8943c fcc464 ffeeb0', 45), ('143458 24609c 4494cc 84c8ec c4ecfc ffffff', 135))
    def f(q):
        for i, (cols, a) in enumerate(kinds): C = ramp(cols); r = math.radians(a); leaf(q, 32 + math.cos(r) * 5, 32 + math.sin(r) * 5, 26, 9.4, a, C, 3); [q.line([(32 + math.cos(r) * t + math.cos(r + s) * 0, 32 + math.sin(r) * t), (32 + math.cos(r) * (t + 4) - math.sin(r) * s * 5, 32 + math.sin(r) * (t + 4) + math.cos(r) * s * 5)], C[2]) for t in (11, 16, 21) for s in (-1, 1)]
        q.lump(z=12, gloss=1, soft=1).ball(GOLD, 32, 32, 8.4); q.lump(z=17, gloss=.7, soft=2).ball(WOOD, 32, 33, 4.8, 5.6).ball(WOOD, 32, 29, 2.4, 3.2); q.mark(30, 31, 'e4c08a', 1, 3)
    lay(im, model(f), cast=(2, 3)); star4(im, 32, 9, 3); star4(im, 55, 32, 3); star4(im, 32, 55, 3); star4(im, 9, 32, 3); return im


def i13():
    im = glow(G, 32, 30, .95, .12, 42, 12)
    SHELL = ramp('8a7a80 b8a8a4 dcd0c0 f4ecdc fffaf0 ffffff')
    def back(q): earth(q, 53, seed=3); q.lump(z=2, soft=1).slab(SHELL[:1] + SHELL[:4] + [SHELL[3]], [(14, 46), (17, 38), (22, 41), (27, 35), (33, 40), (38, 35), (43, 41), (48, 37), (50, 46)], rise=2)
    lay(im, model(back), cast=(2, 2))
    def chick(q):
        q.lump(z=2, soft=3, tex=lambda u, v: (noise(u / 1.8, v / 2.2, 5) - .5) * .8).ball(CHICK, 32, 42, 14, 12).ball(CHICK, 32, 27, 13.4, 12.4); [q.lump(z=6, soft=1).tuft(CHICK, 32 + a, 15.6, n, -90 + a * 11, 1.8) for a, n in ((-2.4, 5), (0, 7), (2.4, 5))]
        for s in (-1, 1): q.lump(z=8, soft=1, tex=lambda u, v: -.6 if round(v) % 3 == 0 else 0).ball(CHICK, 32 + s * 14.4, 38, 4, 6.4, a=s * -24)
        q.lump(z=14, gloss=.6, soft=.8).slab(FIRE, [(28, 29), (32, 27.4), (36, 29), (32, 34)], rise=2.6); q.line([(28, 30), (36, 30)], 'a82818')
        for s in (-1, 1): X = 32 + s * 7; q.mark(X - 1.5, 23, '24141c', 4, 5); q.mark(X - 1.5 + (0 if s < 0 else 0), 23, 'ffffff', 2, 2); q.mark(X + 1, 26, 'b88c5c', 1, 1); q.mark(X - 2 + s * 3, 29, 'f8946c', 3, 2)
    lay(im, model(chick), cast=(2, 2))
    def front(q): q.lump(z=3, gloss=.4, soft=2, tex=lambda u, v: -.5 if noise(u / 3, v / 3, 4) > .72 else 0).slab(SHELL, [(13, 45), (18, 50), (22, 45), (28, 51), (33, 45), (38, 51), (43, 45), (47, 50), (51, 45), (49, 54), (43, 59), (21, 59), (15, 54)], rise=5)
    lay(im, model(front), cast=(2, 2)); lay(im, model(lambda q: q.lump(gloss=.4).slab(SHELL, [(44, 12), (49, 9), (54, 12), (55, 17), (51, 16), (48, 19), (46, 15)], rise=2)), cast=(2, 2)); star4(im, 14, 17, 3); return im


def i14():
    im = glow(G, 32, 22, .98, .22, 40, 12)
    def grass(): b(0, 44, 64, 20, LEAFY[2]); [b(x, 42 + int(noise(x / 2, 1, 3) * 3), 1, 4, LEAFY[3 if x % 3 else 4]) for x in range(64)]; [b(R_.randint(4, 58), R_.randint(47, 59), 1, 2, LEAFY[R_.choice((1, 3, 3, 4))]) for _ in range(70)]
    R_ = random.Random(5); lay(im, flat(grass), cast=None)
    def heart(q): q.lump(z=0, gloss=.9, soft=3).ball(PINK, 25.6, 19, 8.6, 8, a=-24).ball(PINK, 38.4, 19, 8.6, 8, a=24).ball(PINK, 32, 24, 9, 9).ball(PINK, 32, 29, 5, 6).ball(PINK, 32, 33, 2, 4)
    lay(im, model(heart), cast=(2, 2)); shine(im, 26, 15, 5, 'ffffff', .8)
    def pen(q):
        bark = lambda u, v: (noise(u / 1.4, v / 9, 2) - .5) * 1.5; plank = lambda u, v: (noise(u / 9, v / 1.3, 6) - .5) * 1.5
        for y in (41, 50): q.lump(z=3, soft=1, tex=plank).limb(WOOD, (4, y + .6, 2.5), (60, y - .6, 2.5))
        for x in (11, 25, 39, 53): q.lump(z=6, soft=1, tex=bark).slab(WOOD, [(x - 3.4, 58), (x - 3.4, 35), (x, 30.6), (x + 3.4, 35), (x + 3.4, 58)], rise=2.2); [q.lump(z=9, gloss=1).ball(GOLD, x, y, 1.1) for y in (41, 50)]
    lay(im, model(pen), cast=(2, 2))
    for x, y, col in ((17, 57, 'fcb4c4'), (33, 55, 'fff6b8'), (47, 57, 'fcb4c4')): lay(im, flat(lambda: [b(x + a, y + e, 1, 1, col) for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))] + [b(x, y, 1, 1, 'f8943c')]), cast=None)
    star4(im, 48, 14, 4); star4(im, 15, 21, 2); return im


def i15():
    im = ground(lambda x, y: tone(GROUPS[G][1] if y < 43 + math.sin(x * .3) * 1.2 else BLUE[:1] + BLUE, (.95 - abs(x - 20) / 90 - y / 110 if y < 43 + math.sin(x * .3) * 1.2 else .62 - (y - 43) / 60 + (.16 if (int(y) % 4 == 0 and noise(x / 6, y, 2) > .5) else 0)), int(x), int(y)))
    def rod(q):
        q.lump(gloss=1, soft=1, tex=lambda u, v: -.9 if round(u + v) % 9 == 0 else 0).limb(GOLD, (9, 57, 2.6), (20, 43, 2.3), (30, 29, 1.9), (39, 18, 1.5), (47, 12.4, 1.2), (53, 12, .9)); q.lump(z=3, soft=1, tex=lambda u, v: .5 if round(u * 1.4 + v) % 3 else -.9).limb(SCARLET, (8.4, 57.6, 3), (15.6, 48.4, 2.9))
        q.lump(z=5, gloss=1).ball(SILVER, 23.6, 44.6, 5.4, 5.4); q.lump(z=8, gloss=1).ball(GOLD, 23.6, 44.6, 2.6); q.lump(z=9, gloss=1).limb(IRON, (23.6, 44.6, .9), (29, 48.6, .9)); q.lump(z=11).ball(SCARLET, 29.6, 49, 1.9)
    lay(im, model(rod), cast=(2, 2))
    def line(): l([(53, 12), (54, 20), (52, 38)], 'fffbea', 1); o(52, 42, 3, 3.6, 'f4f4fa'); b(49, 42, 7, 3, 'b83434'); b(50, 42, 2, 2, 'dc5c48'); b(52, 37, 1, 2, '1a1020')
    lay(im, flat(line), cast=(1, 1)); lay(im, flat(lambda: [kit.d.arc((52 - r, 46 - r // 3, 52 + r, 46 + r // 3), 0, 180, fill=c('d0ecff')) for r in (5, 9)]), cast=None); star4(im, 37, 17, 5); star4(im, 14, 47, 2); return im


def i16():
    im = glow(G, 32, 26, 1.0, .10, 44, 16, .03, .13)
    RAINBOW = [ramp(t) for t in ('5c1030 a01c40 e04858 fc8c84 ffc8b8 ffffff', '6a2c08 b45c10 f49c24 fcd05c fff0a4 ffffff', '143c1c 2c7434 54b448 98e070 d4fca8 ffffff', '10406c 2078b0 44b4e4 90e0fc d4f8ff ffffff', '2c1660 5430a4 8c64dc c0a0fc e8d8ff ffffff')]
    skin = lambda u, v: RAINBOW[max(0, min(4, int(((u - 12) * .55 + (v - 14) * .8 + math.sin(u * .5) * 1.2) / 8.4)))]
    def fish(q):
        for pts in ([(15, 30), (4, 20), (3, 29), (8, 33), (5, 43), (16, 37)], [(26, 19), (33, 9), (44, 12), (42, 20)], [(28, 41), (32, 49), (39, 46), (38, 40)]): q.lump(z=0, gloss=.5, soft=1, paint=skin, tex=lambda u, v: -.8 if round(u * .8 + v * .5) % 3 == 0 else .2).slab(RAINBOW[0], pts, rise=1.8)
        q.lump(z=3, gloss=.8, soft=3, paint=skin, tex=lambda u, v: (-.55 if (round(u) + (round(v) // 2 % 2) * 2) % 4 == 0 and u < 43 else .1)).ball(RAINBOW[0], 33, 30, 20, 11.6, rz=10, a=-6).ball(RAINBOW[0], 22, 31.4, 11, 7.6, a=-6)
        q.lump(z=12, soft=1, paint=skin).slab(RAINBOW[0], [(32, 32), (24, 37), (28, 31)], rise=1.6); q.line([(42, 22), (40.4, 29), (42, 36)], '3a1838')
        X, Y = 47, 25; q.mark(X - 2, Y - 2, '1a1020', 5, 5); q.mark(X - 1, Y - 2, 'fff6b8', 3, 1); q.mark(X - 2, Y - 1, 'fff6b8', 1, 3); q.mark(X - 1, Y - 1, 'ffffff', 1, 1); q.line([(52, 31), (49, 33)], '5c1030')
    lay(im, model(fish), (3, 0), (2, 3))
    def wave():
        for k, (y, cols) in enumerate(((46, ('2478a0', '88d8e4')), (51, ('14486c', '44acc8')))):
            for x in range(64):
                h = y + 3.2 * math.sin(x * .24 + k * 2.1); b(x, h, 1, 64 - h, cols[0]); b(x, h, 1, 2, cols[1])
                if (x + k * 5) % 13 < 5: b(x, h, 1, 1, 'ffffff')
    lay(im, flat(wave), cast=None); lay(im, flat(lambda: [o(x, y, r, r, 'dcfaf8') or b(x - 1, y - 1, 1, 1, 'ffffff') for x, y, r in ((12, 47, 1.4), (56, 40, 1.4), (53, 45, 1))]), cast=(1, 1)); star4(im, 51, 13, 5); star4(im, 13, 14, 3); return im
