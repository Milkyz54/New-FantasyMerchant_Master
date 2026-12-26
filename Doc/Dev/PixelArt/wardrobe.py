"""The wardrobe window: the walnut wardrobe that stands in the house, with its doors open. On the left, in red velvet, what is kept there; on
the right the hero's bag with its stitched pockets; below them the drawer with a slip for the thing that is looked at. Packed into
Wardrobe.png; Wardrobe.txt: name x y width height. UI/Wardrobe/WardrobePictures reads both. Shown at two screen pixels a dot, like ui.py.
WardrobePage.cs uses the same places as the numbers below.
Run:  python3 wardrobe.py
"""
import math
from PIL import Image, ImageDraw
import kit, honours as hh
from kit import b, o
from clay import Clay, noise, _hash
from leaves import ramp
from honours import W, H, GOLD, SCARLET, IRON, start, hold, tone, dot
from store import beam, planks
from ui import PAPER, BRASS, WALNUT

VELVET = ramp('16040a 2a0810 420e18 5e1420 7e1e2a a02e36 c44a46')
SADDLE = ramp('1a0d08 301a0e 4c2b16 6c4022 8f5a30 b57c46 d8a468 f0cc94')
CLOTH = ramp('120c0a 1f1612 30231a 443325 5c4733 786044 9a7f5c')

KEPT, BAG = (40, 72, 322, 260), (374, 72, 322, 260)          # what is kept and what the hero carries: left, top, width, height of the lists
ROW, CELL, STAND = 80, 78, 54                                # a row of four places; how far down in a row the board is
DRAWER, NICHE, SLIP = (40, 338, 656, 82), (50, 341, 76, 76), (134, 344, 402, 70)


def diamond(u, v, s=1.0, line=.8):
    """The mark that is inlaid in the doors of this wardrobe: a small diamond with an open middle."""
    d = abs(u) * 4 / 3 + abs(v); return abs(d - 4 * s) < line


def velvet(p, x0, y0, w, h, light, cols=VELVET, seed=1, close=(26, 26)):
    """Red velvet with the diamond woven into it, and the soft folds of cloth that is stretched over a board."""
    P, Q = close
    for y in range(h):
        for x in range(w):
            r = y // (Q // 2); u, v = (x + (r % 2) * (P // 2)) % P - P // 2, y % (Q // 2) - Q // 4; k = .34 + (noise(x * .05, y * .035, seed) - .5) * .14 + (noise(x * .6, y * .9, seed + 4) - .5) * .10
            if diamond(u, v, 1.0, .72) or (u == 0 and v == 0): k += .13
            dot(p, x0 + x, y0 + y, tone(cols, max(0, min(1, k + light(x, y))), x, y, .7))


def gilt(p, x, y, w, h, along='x', base=.5):
    """A thin rod or moulding of gold."""
    n = h if along == 'x' else w
    for e in range(h):
        for i in range(w):
            v, u = (e, i) if along == 'x' else (i, e); k = base + .42 * math.cos((v + .5) / n * math.pi * .92) + (noise(u * .08, v, 3) - .5) * .14; dot(p, x + i, y + e, tone(GOLD, max(.05, min(1, k)), x + i, y + e, .4))


def pilaster(p, x, y0, y1, seed):
    """An upright with three flutes and a gilt foot and head."""
    for y in range(y0, y1):
        for i in range(12):
            k = .30 + .34 * math.cos((i / 11 * 1.7 - .35) * 1.35) + (noise(i * .8, y * .05, seed) - .5) * .26 - (.24 if i in (3, 6, 9) else 0) + (.10 if i in (4, 7, 10) else 0) - (.3 if i in (0, 11) else 0); dot(p, x + i, y, tone(WALNUT, max(.02, min(1, k)), x + i, y, .6))
    for y in (y0, y1 - 9):
        for e in range(9):
            for i in range(12): k = (.30, .85, .62, .30, .70, .50, .28, .78, .22)[e] + .22 * math.cos(i / 11 * math.pi) - (.3 if i in (0, 11) else 0); dot(p, x + i, y + e, tone(GOLD, max(.04, min(1, k)), x + i, y + e, .4))


def door(p, right):
    """A door that stands open: seen from its edge it is a narrow slanting board, nearer to us at its outer side."""
    n = 27
    for i in range(n):
        t = i / (n - 1); X = W - 1 - (27 - i) if right else 27 - i; top, foot = 52 - 9 * t, 336 + 11 * t; side = -.05 if right else .06
        for y in range(round(top), round(foot)):
            e = min(y - top, foot - 1 - y); v = (y - top) / (foot - top); edge = i >= n - 3
            if e < 1 or i == n - 1: dot(p, X, y, WALNUT[0]); continue
            if edge: dot(p, X, y, tone(WALNUT, .74 - .12 * v, X, y, .5)); continue
            k = .40 + side + (noise(i * .5, y * .05, 9) - .5) * .30 + (.22 if e < 2 else 0) - (.16 if i == 0 else 0); inside = 5 <= i <= 19 and 15 < e
            if inside:
                m = min(i - 5, 19 - i, e - 16)
                if m == 0: dot(p, X, y, GOLD[3] if (i == 5) != right else GOLD[2]); continue
                if m == 1: dot(p, X, y, GOLD[1]); continue
                u, w_ = abs(i - 12), abs(y - (top + foot) / 2); k = .42 + side - .16 * v + (noise(i * .9, y * .06, 5) - .5) * .30
                if w_ < 34 and abs(u - (5 - w_ * 5 / 34)) < .6 or w_ < 15 and abs(u - (2 - w_ * 2 / 15)) < .55 or u < 1 and int(w_) in (40, 41, 45): dot(p, X, y, GOLD[4] if y < (top + foot) / 2 else GOLD[3]); continue
                dot(p, X, y, tone(VELVET, max(0, k), X, y, .7)); continue
            dot(p, X, y, tone(WALNUT, max(.03, min(1, k)), X, y, .6))
    for y in (82, 300):                                                  # hinges
        for i in range(-3, 6): X = W - 1 - (27 - i) if right else 27 - i; [dot(p, X, y + e, tone(GOLD, (.2, .9, .6, .45, .25, .1)[e], X, y, .3)) for e in range(6)]


def cornice(p):
    """The moulded head of the wardrobe: it stands out over the doors, with a row of small teeth under it."""
    for e, (inn, k) in enumerate(((3, .92), (2, .70), (2, .58), (3, .48), (4, .40), (6, .62), (6, .46), (7, .34), (8, .78), (8, .56), (9, .44), (10, .34), (11, .26), (12, .52), (12, .40), (13, .30), (14, .20), (15, .06))):
        for x in range(8 + inn, W - 8 - inn):
            y = 30 + e
            if e in (8, 9): dot(p, x, y, tone(GOLD, (.95 if e == 8 else .42) - .12 * (x / W), x, y, .4)); continue
            if e in (13, 14, 15) and (x // 4) % 2: dot(p, x, y, WALNUT[0]); continue
            dot(p, x, y, tone(WALNUT, max(.02, k + (noise(x * .05, e * .9, 4) - .5) * .26 - .06 * x / W), x, y, .5))


def crest():
    """The carved gable: two necks that rise to the middle, gilt leaves on dark wood under them, a shell, and the velvet plate of the title."""
    w, h = 460, 52; q = Clay(w, h); mid = (w - 1) / 2; neck = ((229, 44, 1.6), (216, 42, 2.6), (200, 37, 3.4), (185, 29, 3.9), (172, 20, 4.2), (160, 13.6, 4.4), (150, 13, 4.4))
    for s in (-1, 1):
        X = lambda v: mid + s * v; under = q.lump(z=-6, tex=lambda x, y: (noise(x * .09, y * .9, 5) - .5) * 1.4); under.slab(WALNUT[:5] + WALNUT[3:4], [(X(228), 47)] + [(X(a), e) for a, e, _ in neck] + [(X(140), 14), (X(140), 47)], rise=.6)
        n = q.lump(gloss=.5, soft=1.6); n.limb(WALNUT, *[(X(a), e, r) for a, e, r in neck]); g = q.lump(z=4, gloss=1); g.limb(GOLD, *[(X(a - .6), e + r * .35, .9) for a, e, r in neck[1:]])
        stem = [(214, 46.4), (199, 43.6), (184, 38), (171, 30.4), (162, 25)]; v = q.lump(z=-2, gloss=1); v.limb(GOLD, *[(X(a), e, 1.0) for a, e in stem])
        for (a, e), turn, long in zip(((205, 45.6), (195, 43), (186, 40), (177, 35.4), (169, 30.4)), (6, 14, 26, 38, 50), (4.4, 5.4, 6.2, 6.0, 5.0)): f = q.lump(z=-1, gloss=.9); f.ball(GOLD, X(a - 5.4), e + 3.0, long, 1.9, rz=1.8, a=s * turn * -.5)
        for i in range(6): r_ = math.radians(i * 60 + 30); q.lump(z=5 + i * .1, gloss=.9).ball(GOLD, X(150) + math.cos(r_) * 5.4, 13 + math.sin(r_) * 5.4, 4.0, 3.2, rz=2.4, a=i * 60 + 30)
        q.lump(z=9, gloss=1.2).ball(SCARLET, X(150), 13, 3.4, rz=2.8)
    for i in range(9):                                                   # the shell
        a = math.radians(-90 + (i - 4) * 21); f = q.lump(z=2 + (4 - abs(i - 4)) * .5, gloss=1); f.limb(GOLD, (mid + math.cos(a) * 4, 21 + math.sin(a) * 4, 1.2), (mid + math.cos(a) * 17, 20 + math.sin(a) * 16, 2.8))
    q.lump(z=9, gloss=1.2).ball(SCARLET, mid, 18, 4.4, 3.6, rz=3); q.fire(); im = kit.im; p = im.load(); x0, y0, pw, ph = round(mid) - 141, 17, 283, 32
    for y in range(ph):
        for x in range(pw):
            e = min(x, pw - 1 - x, y, ph - 1 - y); cut = min(x, pw - 1 - x) + min(y, ph - 1 - y)
            if cut < 5: continue
            X, Y = x0 + x, y0 + y
            if e == 0 or cut < 6: dot(p, X, Y, '120608'); continue
            if e < 3 or cut < 9: dot(p, X, Y, tone(GOLD, (.95 if e == 1 else .60) - (.36 if y > ph / 2 else 0) - .1 * x / pw, X, Y, .3)); continue
            if e == 3 or cut < 11: dot(p, X, Y, GOLD[0]); continue
            u, v = abs(x - pw / 2) - 122, y - ph / 2 + .5; k = .46 - .012 * abs(y - 9) + .12 * max(0, 1 - abs(x - pw / 2) / 130) + (noise(x * .05, y * .1, 3) - .5) * .16 - (.12 if y < 6 else 0)
            if diamond(u, v, 1.4, .8): dot(p, X, Y, GOLD[4]); continue
            dot(p, X, Y, tone(VELVET, k, X, Y, .7))
    return im


def head_kept(p):
    """The board over the velvet: walnut with a gilt line, on which the count is written."""
    x0, y0, w, h = KEPT[0], 48, KEPT[2], 24
    for y in range(h):
        for x in range(w):
            e = min(x - 4, w - 5 - x, y - 4, h - 6 - y); k = .44 + (noise(x * .04, y * .8, 12) - .5) * .32 + (noise(x * .3, y * 1.7, 2) - .5) * .12 - .05 * x / w
            if e == 0: dot(p, x0 + x, y0 + y, GOLD[3] if y < h / 2 else GOLD[2]); continue
            if e > 0: k -= .20
            k += .2 if y == 0 else -.34 if y == h - 1 else -.2 if y == h - 2 else 0; dot(p, x0 + x, y0 + y, tone(WALNUT, max(.02, k), x, y, .6))


def head_bag(p):
    """The flap of the bag: saddle leather, stitched along its edge, with a buckle in the middle."""
    x0, y0, w, h = BAG[0], 48, BAG[2], 24
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y); k = .46 + (noise(x * .09, y * .16, 6) - .5) * .26 + (noise(x * .7, y * .7, 8) - .5) * .16 + (.22 if y == 0 else 0) - (.40 if y == h - 1 else .22 if y == h - 2 else 0) - .05 * x / w
            if 3 < e < 5 and (x if y in (4, h - 5) else y) % 5 < 3: dot(p, x0 + x, y0 + y, SADDLE[7]); continue
            if e == 5: k -= .14
            dot(p, x0 + x, y0 + y, tone(SADDLE, max(.02, min(1, k)), x, y, .6))


def drawer(p):
    """The drawer that is pulled out: a niche in which the thing is seen, and the slip that says what it is."""
    x0, y0, w, h = DRAWER
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y); k = .40 + (noise(x * .022, y * .32, 15) - .5) * .42 + (noise(x * .2, y * 1.3, 7) - .5) * .12 + .10 * max(0, 1 - y / 30) - .06 * x / w
            if e == 0: dot(p, x0 + x, y0 + y, WALNUT[0]); continue
            k += .26 if y == 1 else .12 if x == 1 else -.24 if y == h - 2 or x == w - 2 else 0; dot(p, x0 + x, y0 + y, tone(WALNUT, max(.02, min(1, k)), x, y, .6))
    X, Y, w_, h_ = NICHE; b(X - 4, Y - 1, w_ + 8, h_ + 2, WALNUT[0])
    for y in range(-1, h_ + 1):                                          # a gilt frame, velvet behind it, light from above
        for x in range(-4, w_ + 4):
            e = min(x + 4, w_ + 3 - x, y + 1, h_ - y)
            if e < 3: dot(p, X + x, Y + y, tone(GOLD, (.55, .95, .40)[e] - (.30 if x > w_ / 2 and (x + 4) - w_ + 8 > min(y + 1, h_ - y) or y > h_ - 4 else 0), x, y, .3)); continue
            if e == 3: dot(p, X + x, Y + y, '0c0306'); continue
            u, v = x - w_ / 2 + .5, y; cone = max(0, 1 - abs(u) / (14 + v * .46)); k = .06 + .40 * cone * (1 - v / h_ * .4) + .36 * max(0, 1 - math.hypot(u, v - 40) / 40); dot(p, X + x, Y + y, tone(VELVET, min(1, k), x, y, .9))
    X, Y, w_, h_ = SLIP
    for y in range(-3, h_ + 3):
        for x in range(-3, w_ + 3):
            e = min(x + 3, w_ + 2 - x, y + 3, h_ + 2 - y)
            if e < 3: dot(p, X + x, Y + y, tone(GOLD, (.10, .88 if y < 0 or x < 0 else .42, .30)[e], x, y, .3)); continue
            e -= 3; k = .64 + (noise(x * .035, y * .06, 3) - .5) * .46 + (noise(x * .4, y * .4, 6) - .5) * .14 - (.34 if e == 0 else .16 if e == 1 else .08 * max(0, 1 - e / 10)); dot(p, X + x, Y + y, tone(PAPER, max(0, min(1, k)), x, y, .8))
    for x in range(X + 10, X + w_ - 10):                                 # a ruled line under the name
        if x % 5 != 4: dot(p, x, Y + 24, 'b08a58')


def foot(p):
    """The base with its two round feet."""
    for e in range(9):
        inn = (0, 0, 1, 1, 0, -2, -2, -1, 0)[e]
        for x in range(28 + inn, W - 28 - inn): dot(p, x, 420 + e, tone(WALNUT, (.70, .50, .36, .26, .62, .52, .42, .30, .08)[e] + (noise(x * .04, e * .8, 6) - .5) * .22 - .05 * x / W, x, e, .5))
    q = Clay(36, 14); g = q.lump(gloss=.5); g.ball(WALNUT, 18, 5, 15, 8, rz=8); q.lump(z=5, gloss=1).ball(GOLD, 18, 1.4, 12, 2, rz=2); q.fire(); return kit.im


def case():
    """The wardrobe itself with everything on it that does not move."""
    start('case', W, H); p = kit.im.load(); door(p, False); door(p, True)
    for y in range(46, 424):                                             # its inside, dark until the shelves are laid over it
        for x in range(28, W - 28): dot(p, x, y, '0c0508')
    [pilaster(p, x, 48, 422, s) for x, s in ((28, 1), (362, 2), (W - 40, 3))]; b(40, 332, 656, 6, WALNUT[0]); beam(p, 40, 332, 656, 6, 'x', WALNUT, 9, .46)
    head_kept(p); head_bag(p); drawer(p); cornice(p); im = kit.im; ball = foot(p); [im.alpha_composite(ball, (x, 427)) for x in (34, W // 2 - 18, W - 70)]; p = im.load(); im.alpha_composite(crest(), (W // 2 - 230, 0)); hh.kinds['case'] = im


def lights(x, y, most):
    """One soft light behind each of the four places."""
    c = (x - 1) % CELL - CELL / 2 + .5 if 1 <= x <= CELL * 4 else 99; return most * max(0, 1 - math.hypot(c / 34, (y - 30) / 32)) ** 1.2


def row_kept(n):
    """A shelf of the wardrobe: velvet behind, a rod along the top for the hangers, a walnut board with a gilt edge in front."""
    w = KEPT[2]; start(f'kept-{n}', w, ROW); p = kit.im.load(); velvet(p, 0, 0, w, STAND + 2, lambda x, y: lights(x, y, .30) - .26 * max(0, 1 - y / 9) - .16 * max(0, 1 - min(x, w - 1 - x) / 10), VELVET, 3 + n); gilt(p, 0, 4, w, 3)
    for x in range(w): q = p[x, 7]; p[x, 7] = tuple(v // 3 for v in q[:3]) + (255,); q = p[x, 8]; p[x, 8] = tuple(v * 2 // 3 for v in q[:3]) + (255,)
    for i in (0, 1, 2, 3, 4):                                            # rings that carry the rod
        x = min(w - 5, max(0, i * CELL - 2)); [dot(p, x + a, e, tone(GOLD, .75 - .08 * e + (.2 if a == 1 else -.2 if a == 4 else 0), x + a, e, .3)) for a in range(5) for e in range(9)]
    for x in range(w):
        for y in range(STAND, ROW):
            j = y - STAND
            if j < 2: k = (.66, .80)[j] + (noise(x * .05, j * .9, n) - .5) * .2
            elif j == 2: dot(p, x, y, tone(GOLD, .92 - .1 * x / w, x, y, .3)); continue
            elif j == 3: dot(p, x, y, GOLD[1]); continue
            else: k = .42 + (noise(x * .045, y * .7, 5 + n) - .5) * .32 + (noise(x * .28, y * 1.8, n) - .5) * .12 - (.30 if j == ROW - STAND - 1 else .14 if j == ROW - STAND - 2 else 0) + (.06 if j == 4 else 0)
            dot(p, x, y, tone(WALNUT, max(.02, min(1, k)), x, y, .6))


def row_bag(n):
    """A row of the bag: saddle leather with four pockets of cloth, stitched round, and the strap on which the papers hang."""
    w = BAG[2]; start(f'bag-{n}', w, ROW); p = kit.im.load()
    for y in range(ROW):
        for x in range(w):
            c = (x - 1) % CELL if 1 <= x <= CELL * 4 else -1; e = min(c - 4, CELL - 5 - c, y - 3, STAND + 1 - y) if c >= 0 else -9; cut = min(c - 4, CELL - 5 - c) + min(y - 3, STAND + 1 - y) if c >= 0 else -9
            if e >= 0 and cut >= 4:                                      # inside the pocket
                k = .30 + (((x + y) % 3 == 0) * .06) + (noise(x * .08, y * .08, 4 + n) - .5) * .2 + lights(x, y, .36) - (.30 if e == 0 or cut == 4 else .16 if e == 1 else 0) - .14 * max(0, 1 - (y - 3) / 8); dot(p, x, y, tone(CLOTH, max(0, min(1, k)), x, y, .7)); continue
            k = .44 + (noise(x * .09, y * .13, 9 + n) - .5) * .26 + (noise(x * .7, y * .7, 3) - .5) * .16
            if -2 <= e < 0 or e >= 0 and cut < 4: k += .16 if y < STAND / 2 else -.02
            if y > STAND + 1: k += .05 + (.20 if y == STAND + 2 else -.34 if y == ROW - 1 else -.16 if y == ROW - 2 else 0)
            dot(p, x, y, tone(SADDLE, max(.02, min(1, k)), x, y, .6))
    for i in range(4):                                                   # the thread round every pocket
        x0 = 1 + i * CELL
        for x in range(8, CELL - 8):
            if x % 5 < 3: dot(p, x0 + x, 1, SADDLE[7])
        for y in range(6, STAND):
            if y % 5 < 3: [dot(p, x0 + a, y, SADDLE[6]) for a in (2, CELL - 3)]


def small():
    w, h = 72, 21; start('label', w, h); p = kit.im.load()               # the paper with the name
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y); cut = min(x, w - 1 - x) + min(y, h - 1 - y)
            if cut < 2: continue
            k = .72 + (noise(x * .12, y * .2, 3) - .5) * .28 - (.10 if e == 1 else 0); dot(p, x, y, tone(PAPER, max(0, k), x, y, .7) if e else WALNUT[1])
    w, h = CELL, ROW - 1; start('pick', w, h); p = kit.im.load()         # the light round the place that is looked at
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y); cut = min(x, w - 1 - x) + min(y, h - 1 - y)
            if cut < 3: continue
            if e == 0 or cut < 5: dot(p, x, y, WALNUT[0]); continue
            if e < 3 or cut < 7: dot(p, x, y, BRASS[5] if e == 1 and (x + y) < w * .7 else BRASS[4] if e == 1 else BRASS[3]); continue
            if e == 3: dot(p, x, y, BRASS[1]); continue
            k = max(0, 1 - (e - 3) / 9)
            if k > (hh.BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16: dot(p, x, y, BRASS[4], 70)
    start('count', 24, 13); b(1, 0, 22, 13, WALNUT[0]); b(0, 1, 24, 11, WALNUT[0]); b(1, 1, 22, 11, BRASS[2]); b(1, 1, 22, 1, BRASS[4]); b(2, 2, 20, 9, '1c1012'); b(2, 2, 20, 1, '0c0608')
    start('tier', 24, 13); b(1, 0, 22, 13, WALNUT[0]); b(0, 1, 24, 11, WALNUT[0]); b(1, 1, 22, 11, GOLD[3]); b(1, 1, 22, 1, GOLD[5]); b(1, 11, 22, 1, GOLD[1]); b(2, 2, 20, 9, VELVET[4]); b(2, 2, 20, 1, VELVET[2])
    start('under', 44, 7); p = kit.im.load()
    for y in range(7):
        for x in range(44):
            k = 1 - math.hypot((x - 21.5) / 22, (y - 3) / 3.6)
            if k > 0: dot(p, x, y, '0a0508', 170 if k > .45 else 100 if (x + y) % 2 or k > .25 else 50)
    start('fade', 4, 14); p = kit.im.load()
    for y in range(14):
        for x in range(4): dot(p, x, y, '080306', round(205 * (1 - y / 14) ** 1.5))


def stands():
    """What the things rest on: a hanger for armour, a stand for hats, two pegs for weapons, a cushion for rings."""
    q = Clay(64, 26); g = q.lump(gloss=.8); g.limb(GOLD, (32, 14, 1.3), (32, 9, 1.3), (35.4, 6.4, 1.3), (34.6, 2.6, 1.3), (31, 1.6, 1.2), (28.8, 3.6, 1.0)); r = q.lump(z=3, gloss=.6, soft=1); r.limb(WALNUT[1:], (32, 13, 2.6), (18, 17, 2.4), (6, 22, 2.2)); r.limb(WALNUT[1:], (32, 13, 2.6), (46, 17, 2.4), (58, 22, 2.2)); q.fire(); hold('hanger')
    q = Clay(44, 14); c_ = q.lump(gloss=.5, soft=2); c_.ball(SCARLET, 22, 8, 20, 5.4, rz=5); t = q.lump(z=4, gloss=1); [t.ball(GOLD, x, 9, 2, rz=1.6) for x in (3, 41)]; q.fire(); hold('cushion')
    q = Clay(36, 12); f = q.lump(gloss=.6); f.ball(WALNUT[1:], 18, 9.4, 14, 2.6, rz=3); s = q.lump(z=3, gloss=.6); s.limb(WALNUT[1:], (18, 0, 3), (18, 8, 2.2)); q.lump(z=5, gloss=1).ball(GOLD, 18, 7, 3.6, 1.6, rz=2); q.fire(); hold('block')
    q = Clay(52, 12); [q.lump(gloss=1).ball(GOLD, x, 6, 3.6, rz=3.4) or q.lump(z=4, gloss=1).ball(GOLD, x, 5.4, 1.8, rz=1.6) for x in (8, 44)]; q.fire(); hold('pegs')


def main(): case(); [f(n) for f in (row_kept, row_bag) for n in (0, 1)]; small(); stands(); hh.pack('Wardrobe')


if __name__ == '__main__': main()
