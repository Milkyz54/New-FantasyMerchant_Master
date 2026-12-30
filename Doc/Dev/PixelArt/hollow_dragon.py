"""The dragon of paper and silk that dances round the great lantern: a head with antlers and a mane of flames, a body of many small drums that follow
one another closely, a tail, and the pearl it runs after. Lit from inside.
    python3 hollow_dragon.py        a look at it (hollow_dragon.png)"""
import math, os, random
import kit
from kit import b, begin, keep, l, lamp, mix, o, poly
from forge import Fine, Light, plates, strands
from deepfish import S, blush, curve, spots
from hollow import DARKWOOD, GILT, GLOW, JADE, RED, WHITE, hexa, put

SUN = Light(rim='ffe2b0', side=(.8, -.35), strength=.9, key=.86, amb=.40, ink=.46)
SKIN = S('2fa37e', '0c2a4a', 'd8ffd8'); GOLD = S('f2b63a', '7a2c20', 'fff6c4'); FIRE = S('e8452e', '5a1030', 'ffd08a'); SNOW = S('f6ead2', '8a5a6a', 'ffffff'); PINK = S('f08a8a', '7a2446'); HORN = S('f7dc9a', '7a4030', 'ffffff')


def face(q, X, Y, jaw):
    """Looks to the right; X, Y is where its picture of 76 dots begins."""
    P = lambda *p: [(x + X, y + Y, *r) for x, y, *r in p]
    for i, (a, n, c) in enumerate(((196, 46, FIRE), (174, 50, GOLD), (152, 49, FIRE), (130, 42, GOLD), (218, 42, GOLD), (240, 36, FIRE), (185, 38, SNOW), (163, 40, FIRE), (141, 38, SNOW), (207, 36, SNOW), (229, 31, GOLD), (118, 32, FIRE), (174, 29, GOLD), (152, 30, GOLD), (196, 27, FIRE))):
        t = math.radians(a); u, v = math.cos(t), -math.sin(t); ox, oy = X + 24, Y + 31; w = 6.4 if i < 6 else 5.2; s = 1 if i % 2 else -1
        q.lump(z=1 + i * .35, tex=strands(.8, 3, 12)).limb(c, *curve((ox, oy, w), (ox + u * n * .5 - v * 5 * s, oy + v * n * .5 + u * 5 * s, w), (ox + u * n * .82 - v * 3 * s, oy + v * n * .82 + u * 3 * s, w * .6), (ox + u * n, oy + v * n - 3, .5), n=5))
    g = q.lump(z=7, gloss=.5, tex=plates(.5, 4.4, 4)); g.ball(SKIN, X + 27, Y + 27, 14, 13.4); g.limb(SKIN, *P((24, 34, 10), (29, 40, 8)))
    j = jaw
    q.lump(z=8).slab(S('8a1c34', '2a0820'), P((28, 34), (52, 32), (53, 40 + j), (30, 47 + j)), rise=.6)
    q.lump(z=9).limb(PINK, *curve(*P((32, 43 + j, 3), (42, 42 + j, 2.8), (51, 39 + j, 1.4)), n=4))
    d = q.lump(z=10, gloss=.5, tex=plates(.4, 4, 3.6)); d.limb(SKIN, *P((22, 42 + j * .5, 6.4), (36, 49 + j, 5), (47, 47 + j, 3.4))); q.lump(z=11).limb(GOLD, *P((26, 41 + j * .6, 1.3), (37, 45 + j, 1.4), (50, 43.4 + j, 1.5)))
    u = q.lump(z=12, gloss=.6, tex=plates(.45, 4, 3.6)); u.limb(SKIN, *P((28, 29, 9.4), (39, 28.6, 7.8), (47, 28.6, 6.8))); q.lump(z=13, gloss=.8).ball(SKIN, X + 51, Y + 25.4, 6.2, 5.6); q.lump(z=13.6, gloss=.8).ball(GOLD, X + 51.6, Y + 21.4, 3.6, 2.4)
    q.lump(z=14).limb(GOLD, *curve(*P((26, 37, 1.6), (38, 35.6, 1.7), (48, 34.6, 1.7), (56, 31, 1.3)), n=4))
    for x, h in ((34, 4), (40, 4.6), (46, 5), (52, 6)): q.lump(z=13.4).slab(SNOW, P((x - 1.7, 35), (x + 1.7, 35), (x + .3, 35 + h)), rise=1)
    for x, h in ((36, 4), (43, 4.4), (49, 4)): q.lump(z=11.4).slab(SNOW, P((x - 1.5, 45 + j - (x - 36) * .1), (x + 1.5, 45 + j - (x - 36) * .1), (x + .2, 45 + j - h)), rise=1)
    for x0, y0 in ((21, 16), (32, 14)):                                            # antlers
        q.lump(z=7 if x0 > 22 else 16, gloss=.6).limb(HORN, *curve(*P((x0, y0, 2.8), (x0 - 3, y0 - 9, 2.4), (x0 - 12, y0 - 18, .8)), n=4)).limb(HORN, *curve(*P((x0 - 3, y0 - 8, 2), (x0 - 1, y0 - 15, 1.6), (x0 + 5, y0 - 22, .7)), n=4)).limb(HORN, *curve(*P((x0 - 6, y0 - 12, 1.5), (x0 - 12, y0 - 11, 1.2), (x0 - 17, y0 - 13, .6)), n=3))
    q.lump(z=15).slab(SKIN, P((17, 21), (7, 12), (0, 13), (5, 23), (15, 28)), rise=2); q.lump(z=16).slab(PINK, P((14, 21), (7, 15), (4, 16), (8, 22)), rise=1)
    q.lump(z=17, gloss=.7).limb(GOLD, *curve(*P((22, 22, 2.2), (30, 13.4, 3.2), (39, 14.6, 2.8), (46, 21, 1.4)), n=5)); q.lump(z=18, gloss=.8).ball(FIRE, X + 29, Y + 10.6, 3, 2.8)
    for i, (x, y) in enumerate(((20, 48), (25, 52), (31, 55), (37, 56))): q.lump(z=9 + i * .2, tex=strands(.6, 2, 8)).limb(SNOW if i % 2 else GOLD, *curve(*P((x + 2, y - 2 + j, 3), (x, y + 5 + j, 2.4), (x - 5, y + 11 + j, .5)), n=4))
    q.line(P((55, 26), (62, 19), (70, 21), (74, 12)), 'ffe9a0', 1.2); q.line(P((54, 31), (62, 34), (68, 30), (72, 35)), 'ffe9a0', 1.2); spots(q, X + 55, Y + 26, 1.6, 1.3, lambda *a: '0c2a4a')
    eye_(q, X + 35, Y + 22, 6.2); blush(q, X + 24, Y + 34, 4, 2.6, 'ff7a6a', .6)


def head(jaw):
    """On a pole, for the dance."""
    q = Fine(112, 112, 1); X, Y = 36, 14; q.lump(z=0).limb(S('8a4a2c', '2a1020'), (X + 24, Y + 50, 2), (X + 24, 109, 2)); face(q, X, Y, jaw); q.fire(SUN); keep('d_head-%d' % (1 if jaw else 0), X + 24, 110)


def prow():
    """Neck and head for the bow of a boat; it begins at the lower left."""
    q = Fine(148, 156, 1); neck = ((4, 138, 17), (30, 140, 19), (54, 124, 18), (62, 98, 15), (58, 74, 13))
    q.lump(z=-9, gloss=.5, tex=plates(.5, 5.4, 5)).limb(SKIN, *curve(*neck, n=8)); q.lump(z=2, gloss=.5, tex=plates(.35, 3, 30)).limb(GOLD, *curve((12, 150, 6), (40, 150, 8), (64, 134, 8), (73, 106, 6.4), (68, 82, 4.4), n=8))
    for i, (x, y) in enumerate(((20, 121), (34, 116), (43, 104), (47, 91), (45, 78))): q.lump(z=-10 + i * .1).slab((FIRE, GOLD)[i % 2], [(x - 6, y + 6), (x + 7, y + 3), (x - 9, y - 12)], rise=2)
    face(q, 34, 16, 0); q.fire(SUN); return kit.im.copy()


def stern():
    """The tail over the other end, with flames; it ends at the lower right."""
    q = Fine(92, 120, 1); q.lump(z=5, gloss=.5, tex=plates(.5, 4.8, 4.4)).limb(SKIN, *curve((88, 108, 15), (64, 106, 13), (44, 90, 10), (42, 68, 8), (52, 52, 6.4), (50, 38, 5), n=8))
    for i, (x, y) in enumerate(((52, 92), (37, 80), (33, 66), (40, 52))): q.lump(z=3 + i * .1).slab((GOLD, FIRE)[i % 2], [(x + 5, y + 6), (x + 6, y - 6), (x - 11, y - 5)], rise=2)
    for i, (a, n, c) in enumerate(((96, 33, FIRE), (74, 30, GOLD), (118, 30, GOLD), (52, 25, FIRE), (140, 25, FIRE), (92, 23, SNOW))):
        t = math.radians(a); u, v = math.cos(t), -math.sin(t); q.lump(z=8 + i, tex=strands(.8, 3, 12)).limb(c, *curve((50, 38, 5), (50 + u * n * .5 + 3, 38 + v * n * .5, 4.4), (50 + u * n * .85 - 1, 38 + v * n * .85, 2.4), (50 + u * n - 3, 38 + v * n, .5), n=5))
    q.fire(SUN); return kit.im.copy()


def eye_(q, x, y, r):
    def shade(u, v, old):
        m = math.hypot(u, v)
        if m > .86: return '3a0c20'
        if math.hypot(u + .10, v + .46) < .26: return 'ffffff'
        n = math.hypot(u - .22, v + .02)
        return '1c0a18' if n < .34 else ('ffd23c' if v < .2 else 'ff9a2a') if n < .62 else 'fffdf4' if v < .3 else 'e8d8d0'
    spots(q, x, y, r, r, shade)


def drum(r):
    """One piece of the body: rows of scales with golden rims, a belly of gold, small flames along the back."""
    W = 34; begin(W, 74); cx, cy = W / 2, 22
    for i, h in enumerate((7, 10, 6)): X = cx - 7 + i * 6; poly([(X, cy - r + 5), (X + 1 - 5, cy - r - h + 3), (X + 6, cy - r + 4)], (RED[3], GILT[4], RED[4])[i]); l([(X - 3, cy - r - h + 5), (X + 1, cy - r + 2)], (RED[5], GILT[5], RED[5])[i])
    for j in range(74):
        for i in range(W):
            u, v = (i + .5 - cx) / r, (j + .5 - cy) / r; m = math.hypot(u, v)
            if m > 1: continue
            z = math.sqrt(max(0, 1 - m * m)); lit = max(0, -u * .46 - v * .66 + z * .60); a, e = u * (1.3 - .3 * z) * r, v * (1.3 - .3 * z) * r; belly = v > .52
            row = math.floor((e + 40) / 5); col = (a + 40 + (row % 2) * 3.5) / 7; fx = (col - math.floor(col) - .5) * 7; fy = (e + 40) - row * 5; d = math.hypot(fx, fy * .92 - .4); rim = 3.0 < d <= 4.1 and fy > .6
            if belly: put(i, j, hexa(GILT, 1.4 + lit * 3.6 + (.7 if int((e - .52 * r) // 2) % 2 == 0 else -.4)))
            elif rim: put(i, j, hexa(GILT, 1.8 + lit * 3.4))
            else: put(i, j, hexa(JADE, 1.1 + lit * 4.1 - (.8 if fy < 1.2 else 0) + (.7 if d < 1.4 else 0)))
    for i in range(int(-r + 4), int(r - 3)):                                      # the skirt of silk under it
        y0 = round(cy + math.sqrt(max(0, r * r - i * i)) - 2); h = 6 + (i % 4 < 2) * 2
        for k in range(h): put(round(cx + i), y0 + k, hexa(RED, 3.8 - k * .32 - (i / r) * .9 + (.6 if i % 4 == 0 else 0)) if k < h - 1 else GILT[4])


def paint():
    for jaw in (0, 5): head(jaw)
    drum(13); lamp(17, 22, 34); keep('d_body', 17, 72)
    begin(34, 74); l([(17, 34), (17, 71)], DARKWOOD[2], 3); l([(16, 34), (16, 71)], DARKWOOD[5], 1); keep('d_pole', 17, 72)
    for i, r in ((1, 10.5), (2, 8)): drum(r); keep(f'd_body{i}', 17, 72)
    q = Fine(60, 74, 1)
    for i, (a, n, c) in enumerate(((180, 34, FIRE), (164, 32, GOLD), (196, 30, GOLD), (150, 25, FIRE), (210, 24, FIRE), (180, 22, SNOW))):
        t = math.radians(a); u, v = math.cos(t), -math.sin(t); q.lump(z=i, tex=strands(.8, 3, 12)).limb(c, *curve((46, 22, 5), (46 + u * n * .5 - v * 3, 22 + v * n * .5, 4.4), (46 + u * n * .85, 22 + v * n * .85 - 1, 2.4), (46 + u * n, 22 + v * n - 3, .5), n=5))
    q.lump(z=8, gloss=.5, tex=plates(.5, 4, 3.6)).ball(SKIN, 47, 22, 7.4, 7); q.fire(SUN); keep('d_tail', 47, 72)
    begin(48, 78); l([(24, 26), (24, 74)], RED[2], 3); l([(23, 26), (23, 74)], RED[4], 1)
    for i in range(12): a = i * math.pi / 6; n = 19 if i % 2 == 0 else 15; poly([(24 + math.cos(a - .22) * 11, 20 + math.sin(a - .22) * 11), (24 + math.cos(a) * n, 20 + math.sin(a) * n), (24 + math.cos(a + .22) * 11, 20 + math.sin(a + .22) * 11)], (GILT[4], RED[4])[i % 2])
    for j in range(8, 33):
        for i in range(11, 38):
            u, v = (i + .5 - 24) / 12, (j + .5 - 20) / 12; m = math.hypot(u, v)
            if m <= 1: z = math.sqrt(1 - m * m); lit = max(0, -u * .46 - v * .66 + z * .60); put(i, j, 'ffffff' if lit > .93 else mix(mix('8a4a9a', 'ffc8dc', min(1, lit * 1.4)), 'fff8e0', max(0, lit - .4)))
    lamp(24, 20, 46, 'w'); keep('d_pearl', 24, 76)


if __name__ == '__main__':
    from PIL import Image
    paint(); K = kit.parts; out = Image.new('RGBA', (330, 280), '#8f86a0')
    def at(n, x, y, flip=False):
        im, px, py, _ = K[n]; out.alpha_composite(im.transpose(Image.FLIP_LEFT_RIGHT) if flip else im, (round(x - (im.width - px if flip else px)), round(y - py)))
    P = lambda s: (165 + math.cos(s / 74) * 112, 200 + math.sin(s / 74) * 60)
    todo = [('d_pearl', 30), ('d_head-1', -24)] + [('d_body' if i < 20 else 'd_body1' if i < 23 else 'd_body2', -46 - i * 12 + max(0, i - 20) * 2.6) for i in range(26)] + [('d_tail', -338)]
    for n, s, x, y in sorted(((n, s, *P(s)) for n, s in todo), key=lambda q: q[3]):
        up = round(5 * math.sin(s / 17)); nx = P(s + 3)[0]
        if n == 'd_body' and round((-46 - s) / 13) % 3 == 0: at('d_pole', x, y)
        at(n, x, y + up - 4, nx < x)
    for i, n in enumerate(('d_head-0', 'd_head-1', 'd_body', 'd_body2', 'd_tail', 'd_pearl')): at(n, 50 + i * 50, 112)
    out.resize((out.width * 5, out.height * 5), 0).convert('RGB').save(os.environ.get('LOOK', 'hollow_dragon.png')); print(out.size)
