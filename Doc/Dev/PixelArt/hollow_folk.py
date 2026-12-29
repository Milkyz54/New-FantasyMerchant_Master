"""The people of Plumhollow: Burrowfolk, two thirds as tall as a traveller, grown-up, red-cheeked, with large round ears, in the silk of a town that
has been rich for a very long time. The line is that of the town's people in folk.py, no outlines.
    python3 hollow_folk.py look [names]     a look at them (hollow_folk.png)
    python3 hollow_folk.py pack             writes HollowFolk.png/.txt
Pictures: hf_<name>-0 (stands), -1, -2 (steps)."""
import math, os, random, sys
import kit, folk
from kit import b
from kit import dark, l, light, mix, o
from folk import E, P, Q, GOLD, SKIN, move, shape, strand, tones

W, H, OX, OY, FOOT, MID = 48, 60, 7, 13, 43, 17
S = lambda pix, ramp, *a, **k: shape(move(pix, OX, OY), ramp, *a, **k)
D = lambda x, y, col, w=1, h=1: kit.b(x + OX, y + OY, w, h, col)
L = lambda pts, col, w=1: kit.l([(x + OX, y + OY) for x, y in pts], col, w)
WHITE = 'f3ead8'; fold = lambda x, y: .8 * math.sin(x * 1.25 + 1)


# ---- hats and hair ornaments ---------------------------------------------------------------------------------------------------------------------
def on_head(kind, col, trim, dy):
    m = lambda q: move(q, 0, dy); g = tones(GOLD)
    if kind == 'melon': S(m(E(15, 12.5, 10.6, 8) - Q(-4, 15, 50, 20)), col, 3.1, 1.5, 1.2, lambda x, y: .8 if (x - OX) % 5 == 0 else 0); S(m(Q(5, 13, 21, 3)), dark(col, .3), 3.2, 1.4, 0); S(m(E(15, 4, 2.4, 2.2)), 'd8402f', 3.6); D(16, 13 + dy, g[4], 4, 3); D(17, 14 + dy, '5fb68c', 2, 1)
    elif kind == 'dou': S(m(P((-5, 16), (13, 2), (17, 2), (34, 14), (30, 17), (15, 19), (0, 18))), 'dcae58', 3.3, 1.3, .7, lambda x, y: .7 * ((x + 2 * y) % 4 < 2) - .9 * (abs(y - OY - dy - 16 + abs(x - OX - 15) * .05) < 1)); S(m(E(15, 2.6, 2.6, 1.8)), col, 3.4); L([(4, 18 + dy), (9, 27 + dy)], col); L([(26, 18 + dy), (24, 28 + dy)], col)
    elif kind == 'futou': S(m(Q(-6, 9, 12, 3) | E(-6, 10.5, 2, 2.2)), col, 2.8, .8, .8); S(m(Q(25, 8, 12, 3) | E(36, 9.5, 2, 2.2)), col, 2.3, .8, .8); S(m(E(15, 13, 10.6, 7.6) - Q(-4, 16, 50, 20)), col, 2.9, 1.5, 1.2); S(m(E(14, 6, 7.6, 5.4)), col, 3.2, 1.4, 1.2); S(m(Q(5, 13, 21, 3)), trim, 3.3, 1.4, 0); D(16, 9 + dy, g[4], 3, 3); D(17, 10 + dy, 'd8402f')
    elif kind == 'scholar': S(m(P((6, 14), (7, 3), (23, 3), (25, 14))), col, 3.0, 1.5, .9, lambda x, y: .8 if (x - OX) in (15,) else 0); S(m(Q(4, 12, 23, 3)), dark(col, .25), 3.2, 1.4, 0); S(m(P((4, 13), (0, 22), (3, 24), (7, 15))), trim, 2.9); S(m(P((6, 14), (4, 25), (7, 26), (9, 16))), trim, 3.4); D(15, 6 + dy, tones(trim)[4], 2, 4)
    elif kind == 'guard': S(m(P((0, 15), (12, 6), (18, 6), (31, 14), (27, 17), (4, 17))), col, 3.2, 1.3, .8, lambda x, y: .6 * ((x + y) % 2)); [S(m(P((15, 4), (x, 12), (x + 2, 12), (16, 4))), 'd8402f', 3.4 - abs(x - 14) * .08) for x in (5, 9, 13, 17, 21)]; S(m(E(15, 3.6, 2, 2)), GOLD, 3.7)
    elif kind == 'scarf': S(m((E(15, 13.5, 11.4, 9.6) - Q(-4, 17, 50, 20)) | P((4, 15), (-1, 21), (3, 24), (7, 17))), col, 3.2, 1.3, 1.1, lambda x, y: .7 * math.sin((x - y) * .8)); [D(x, y + dy, tones(trim)[4], 2, 2) for x, y in ((9, 9), (15, 7), (21, 10), (12, 13), (18, 13))]
    elif kind == 'hood': S(m((E(14.5, 17, 12.6, 12) | P((3, 20), (10, 28), (6, 31), (2, 27))) - E(18, 22.5, 8.6, 7.6)), col, 3.0, 1.2, 1.1, lambda x, y: .6 * math.sin((x - y) * .7))
    elif kind == 'band': S(m(Q(5, 14, 21, 2)), col, 3.3, 1.4, 0); S(m(P((5, 14), (0, 19), (2, 21), (6, 16))), col, 2.8); D(16, 13 + dy, g[4], 3, 3)
    elif kind == 'pin': S(m(Q(6, 7, 18, 1)), GOLD, 3.8, .8, 0); D(5, 6 + dy, g[5], 2, 2); D(24, 6 + dy, 'd8402f', 2, 2)
    elif kind == 'governor':
        S(m(Q(9, 10, 13, 4) | P((9, 10), (10, 5), (13, 9), (15.5, 3), (18, 9), (21, 5), (22, 10))), GOLD, 3.5, 1.1, .8); D(15, 9 + dy, 'd8402f', 2, 3); D(15, 9 + dy, 'ff9a80'); L([(20, 9 + dy), (27, 4 + dy), (31, 5 + dy)], '5a3424'); [blossom(x, y + dy) for x, y in ((25, 4), (30, 5), (28, 1))]
    elif kind == 'plum': [blossom(x, y + dy) for x, y in ((22, 11), (26, 14))]
    elif kind == 'phoenix': [S(m(P((13 + i * 2.6, 9), (11 + i * 3.4, 1 - (i == 2) * 2 + abs(i - 2)), (14 + i * 3.2, 2 + abs(i - 2)))), GOLD, 3.7) for i in range(5)]; D(17, 8 + dy, 'd8402f', 3, 2); [D(27, 13 + i * 3 + dy, g[4], 1, 2) for i in range(4)]
    elif kind == 'beads': [D(24 + (i % 2), 11 + i * 2 + dy, (g[4], 'd8402f')[i % 2], 2, 2) for i in range(5)]; S(m(Q(4, 8, 6, 1)), GOLD, 3.7); D(3, 7 + dy, '5fb68c', 2, 3)
    elif kind == 'goggles': S(m(Q(5, 13, 21, 2)), '5a3424', 3.0, 1.2, 0); [S(m(E(x, 13.5, 3, 2.8)), GOLD, 3.5) or D(x - 1, 12 + dy, '9adfe8', 3, 3) for x in (13, 21)]
    elif kind == 'spectacles': [(kit.d.ellipse((x + OX - 4, 23 + OY + dy - 4, x + OX + 3, 23 + OY + dy + 3), outline='#' + g[3])) for x in (15, 23)]; D(18, 22 + dy, g[3], 2, 1)


def blossom(x, y, c=('d85a86', 'ffc4d4')):
    D(x - 1, y - 2, c[0], 3, 5); D(x - 2, y - 1, c[0], 5, 3); D(x - 1, y - 1, c[1], 3, 2); D(x, y, 'f9d56c')


def hair_on(style, hair, dy, sway):
    """Knots that sit on top of the head; the rest of the hair is folk.py's."""
    m = lambda q: move(q, 0, dy); s = strand(15 + OX, 6 + OY, 5, 3)
    if style == 'topknot': S(m(E(15, 6.4, 4.4, 4)), hair, 3.2, 1.2, 1.2, s)
    if style == 'highbun': S(m(E(13, 5, 7.4, 6)), hair, 3.2, 1.3, 1.2, strand(13 + OX, 5 + OY, 6, 4)); S(m(Q(8, 9, 12, 1)), GOLD, 3.5, .8, 0)
    if style == 'twobuns': [S(m(E(x, 8, 4.6, 4.4)), hair, h, 1.2, 1.2, strand(x + OX, 8 + OY, 5, 3)) or D(x - 3, 11 + dy, 'd8402f', 6, 1) for x, h in ((5, 3.3), (25, 2.9))]
    if style == 'loops': [S(m(E(x, 7.4, 5.2, 4.8) - E(x + .3, 7.6, 1.7, 1.5)), hair, h, 1.2, 1.2) for x, h in ((7, 3.4), (22, 3.0))]; S(m(Q(11, 8, 8, 1)), GOLD, 3.6, .8, 0); D(14, 6 + dy, 'd8402f', 2, 2)


# ---- things in their hands ---------------------------------------------------------------------------------------------------------------------------
def hold(kind, dy, sw):
    m = lambda q: move(q, 0, dy); g = tones(GOLD)
    if kind == 'abacus': D(-3, 30 + dy, g[2], 13, 9); D(-2, 31 + dy, '34182a', 11, 7); D(-3, 30 + dy, g[4], 13, 1); [D(-1 + i * 3, 31 + dy + (i % 3), '5fb68c', 2, 2) or D(-1 + i * 3, 35 + dy, 'a6dcab', 2, 2) for i in range(4)]
    elif kind == 'ladle': L([(5, 36 + dy), (0, 22 + dy)], '9c5744', 2); S(m(E(-1, 21, 3.4, 2.8)), 'a5b2c2', 3.6); D(-2, 19 + dy, 'd8402f', 3, 2)
    elif kind == 'gourd': S(m(E(4, 38, 4, 3.8)), 'c8882c', 3.4); S(m(E(4.6, 33, 2.4, 2.4)), 'c8882c', 3.4); D(4, 29 + dy, '6a7a24', 2, 2); D(2, 35 + dy, 'd8402f', 5, 1)
    elif kind == 'rod': L([(6, 38 + dy), (-5, 6 + dy)], '5a3424', 2); L([(6, 37 + dy), (-5, 5 + dy)], 'e0b45c'); L([(-5, 6 + dy), (-5, 27 + dy)], 'e8e4ee'); D(-6, 27 + dy, 'd8402f', 3, 3); D(-6, 27 + dy, 'fffaf0', 3, 1)
    elif kind == 'cup': S(m(P((0, 32), (11, 32), (9, 38), (2, 38))), WHITE, 3.7, 1.2, .8); D(0, 32 + dy, g[4], 11, 1); D(2, 35 + dy, '3b70b4', 7, 1)
    elif kind == 'lantern': L([(6, 35 + dy), (-1, 27 + dy)], '5a3424', 2); S(m(E(-1, 34, 4.6, 5)), 'ee8f3a', 3.8, 1.0, .8); D(-3, 29 + dy, g[4], 5, 1); D(-3, 39 + dy, g[3], 5, 1); D(-2, 32 + dy, 'fff6cc', 2, 4); D(-1, 40 + dy, 'd8402f', 1, 3); kit.lamp(-1 + OX, 34 + OY + dy, 26)
    elif kind == 'pole': L([(5, 42 + dy), (5, -8 + dy)], '5a3424', 2); L([(5, 41 + dy), (5, -8 + dy)], '9c5744'); L([(5, -8 + dy), (-1, -6 + dy)], '5a3424'); S(m(E(-2, 0, 4, 4.4)), 'ee6a3a', 3.8, 1, .8); D(-3, -2 + dy, 'fff6cc', 2, 4); D(-4, -5 + dy, g[4], 5, 1); D(-4, 4 + dy, g[3], 5, 1); kit.lamp(-2 + OX, OY + dy, 26)
    elif kind == 'keys': [L([(8 + i, 34 + dy), (6 + i * 2, 38 + dy)], g[2]) or D(5 + i * 2, 38 + dy, ('fffaf0', 'd8402f', 'e8b040')[i], 3, 4) or D(6 + i * 2, 39 + dy, '22233b') for i in range(3)]
    elif kind == 'teapot': S(m(E(3, 35, 5, 4)), '2f8c74', 3.4); L([(-2, 35 + dy), (-6, 31 + dy)], '5fb68c', 2); D(1, 30 + dy, 'a6dcab', 4, 1); D(2, 29 + dy, g[4], 2, 1); D(0, 33 + dy, 'dcf3cf', 3, 1)
    elif kind == 'papers': S(m(P((-3, 30), (9, 28), (11, 37), (-1, 39))), 'f3ead8', 3.8, .8, .5); [L([(-1, 32 + i * 2 + dy), (7, 31 + i * 2 + dy)], '5a5870') for i in range(3)]
    elif kind == 'spear': L([(5, 42 + dy), (5, -4 + dy)], '3a1c12', 3); L([(5, 41 + dy), (5, -4 + dy)], 'ad332f'); S(m(P((2, -4), (5, -13), (8, -4), (5, -2))), folk.STEEL, 3.8); S(m(P((2, -3), (8, -3), (9, 2), (5, 4), (1, 2))), 'd8402f', 3.4)
    elif kind == 'kite': S(m(P((-2, 18), (6, 27), (-2, 38), (-8, 27))), '3b70b4', 3.6, 1, .6); L([(-2, 18 + dy), (-2, 38 + dy)], g[4]); L([(-7, 27 + dy), (6, 27 + dy)], g[4]); [D(-3 + (i % 2) * 2, 38 + i * 2 + dy, ('d8402f', 'e8b040')[i % 2], 2, 2) for i in range(3)]
    elif kind == 'fan': S(m(P((6, 37), (-4, 32), (-5, 26), (0, 22), (6, 22))), 'f3ead8', 3.7, .8, .6, lambda x, y: .8 * ((x + y) % 3 == 0)); L([(6, 37 + dy), (0, 24 + dy)], g[3]); blossom(0, 27 + dy)
    elif kind == 'drum': S(m(E(3, 34, 6, 5.4)), 'c0392b', 3.3); S(m(E(1.6, 34, 4, 4.2)), 'f3ead8', 3.8); [D(6 + (i % 2), 30 + i * 2 + dy, g[4]) for i in range(5)]; L([(9, 30 + dy), (0, 26 + dy)], '9c5744')
    elif kind == 'book': S(m(P((-2, 30), (8, 29), (9, 38), (-1, 39))), '25478f', 3.3); D(0, 32 + dy, g[4], 6, 1); D(8, 30 + dy, 'f3ead8', 1, 8)
    elif kind == 'basket': S(m(P((-4, 33), (10, 33), (8, 41), (-2, 41))), 'b8803a', 3.3, 1.2, .8, lambda x, y: (x + y) % 2 * .9); [S(m(E(-1 + i * 4, 32, 2.6, 2.4)), c, 3.7) for i, c in enumerate(('e2574c', 'f4a43c', 'a8c050'))]
    elif kind == 'steamer': S(m(Q(-5, 34, 15, 5)), 'c89a58', 3.3, 1.2, .4, lambda x, y: .8 * (x % 3 == 0)); S(m(Q(-5, 30, 15, 4)), 'd8ac68', 3.4, 1.2, .4, lambda x, y: .8 * (x % 3 == 0)); [S(m(E(-1 + i * 5, 29, 2.6, 2)), 'fffaf0', 4.0) for i in range(3)]
    elif kind == 'puppet': L([(5, 36 + dy), (-2, 24 + dy)], '5a3424'); S(m(P((-5, 30), (-3, 21), (0, 21), (2, 30))), '4a1c1c', 3); S(m(E(-1.5, 18.6, 2.6, 2.6)), '4a1c1c', 3); D(2, 24 + dy, '4a1c1c', 4, 1); D(5, 25 + dy, 'ee8f3a', 2, 3)
    elif kind == 'mallet': L([(5, 38 + dy), (1, 22 + dy)], '7a4326', 2); S(m(Q(-4, 17, 10, 6)), GOLD, 3.2, 1.2, .8); D(-4, 19 + dy, g[1], 10, 1)
    elif kind == 'scroll': S(m(P((-1, 28), (9, 28), (9, 38), (-1, 38))), 'f3ead8', 3.8, .8, .5); [S(m(Q(-3, y, 14, 2)), 'c0392b', 3.4) for y in (27, 37)]; L([(1, 31 + dy), (5, 33 + dy), (3, 35 + dy), (7, 34 + dy)], '3b70b4')
    elif kind == 'parasol': L([(5, 40 + dy), (5, 2 + dy)], '5a3424', 2); S(m(P((-13, 4), (-6, -6), (5, -10), (16, -6), (23, 4), (14, 2), (5, 5), (-4, 2))), 'd85a86', 3.4, 1.3, .8, lambda x, y: .9 * ((x + 3 * y // 2) % 6 == 0)); D(4, -12 + dy, g[4], 3, 3)
    elif kind == 'silk': [S(m(P((-4 + i * 2, 29 + i * 3), (10, 28 + i * 3), (11, 32 + i * 3), (-3 + i * 2, 33 + i * 3))), c, 3.4, 1.0, .6) for i, c in enumerate(('8f4486', '3b70b4', 'e0ad42'))]
    elif kind == 'broom': L([(5, 40 + dy), (3, 6 + dy)], '7a4326', 2); S(m(P((1, 36), (8, 36), (11, 45), (-2, 45))), 'c8a050', 3.2, .8, .6, lambda x, y: .9 * (x % 2))


# ---- one of them -------------------------------------------------------------------------------------------------------------------------------------------
def burrow(name, skin=2, hair='2c2230', style='topknot', base='short', eyes='5a3a28', robe='c0392b', cut='robe', trim='e8b040', sash='e8b040', inner=WHITE, hat=None, hatc='2c2230', beard=None, item=None, lady=False,
           ears=1.0, sign=None, shawl=None, apron=None, shoes='2c2230', shadow=True, legs='3a3a52', wide=0, behind=None, frames=(0, 1, 2), long_beard=False, tilt=0):
    skin_ = skin if isinstance(skin, list) else SKIN[skin]
    for f in frames:
        dy = -1 if f else 0; near, far = ((0, 0), (2, -2), (-2, 2))[f]; sw = (0, 1, -1)[f]; m = lambda q: move(q, 0, dy)
        kit.begin(34, 46); folk.back_hair(base, hair, 0, sw); backs = kit.im
        kit.begin(34, 46); folk.face(skin, eyes, 0, hair if isinstance(hair, str) else '402020', None, base == 'bald', None, lady, None); folk.front_hair(base, hair, 0); front = kit.im
        kit.begin(W, H); 
        if shadow: kit.shade(MID + OX, FOOT + OY, 10, 2)
        if behind: behind(dy, sw)
        kit.im.alpha_composite(backs, (OX, OY + dy)); kit.d = kit.ImageDraw.Draw(kit.im)
        if shawl: S(m(P((22, 29), (27, 30), (33 - sw, 38), (30 - sw, 41), (24, 35))), shawl, 2.7, .8, .8, fold)
        for x, d, k in ((19, far, 2.6), (12, near, 3.2)):                          # shoes of black cloth with white soles
            y = FOOT - int(d < 0)
            if cut == 'jacket': S(Q(x + d // 2, 35, 5, 6), legs, k, .8, .5)
            S(P((x + d - 1, y - 4), (x + d + 3, y - 4), (x + d + 5, y - 2), (x + d + 5, y - 1), (x + d - 1, y - 1)), shoes, k + .3, 1, .8); D(x + d - 1, y, 'c9bcae' if x < 15 else 'a3968c', 5, 1); D(x + d + 3, y - 2, tones(trim)[3])
        # far sleeve, body, near sleeve
        S(m(P((22, 29), (25 + wide, 30), (30 + wide - sw, 35), (27 - sw, 38), (22, 36))), robe, 2.3, .8, .8, fold); [D(27 + wide - sw + (i > 1), 35 + i + dy, tones(trim)[2], 2, 1) for i in range(3)]
        w = wide
        if cut == 'jacket': S(m(P((12 - w, 28), (22 + w, 28), (24 + w, 37), (10 - w, 37))), robe, 3.1, 1.2, .8, fold); [D(x, 37 + dy, tones(trim)[3 if x < 17 else 2]) for x in range(10 - w, 25 + w)]
        elif cut == 'dress': S(m(P((13, 28), (21, 28), (23, 32), (11, 32))), robe, 3.2, 1.2, .8, fold); S(m(P((12, 31), (22, 31), (26 + sw, 40), (7 + sw, 40))), inner, 3.2, 1.2, .6, lambda x, y: 1.0 * math.sin(x * 1.6 + 1)); [D(x, 40 + dy, tones(trim)[3 if x < 17 else 2]) for x in range(8 + sw, 26 + sw)]
        else: S(m(P((12 - w, 28), (22 + w, 28), (24 + w, 34), (26 + w + sw, 40), (8 - w + sw, 40), (10 - w, 34))), robe, 3.1, 1.2, .8, fold); [D(x, 39 + dy, tones(trim)[4 if x < 15 else 3 if x < 20 else 2]) for x in range(8 - w + sw, 26 + w + sw)]
        if apron: S(m(P((13, 31), (22, 31), (23, 38), (12, 38))), apron, 3.5, 1.0, .7, fold)
        if cut in ('robe', 'dress'):                                               # the collar: right over left, white below it
            for (a, e), (c, d_) in (((21, 28), (16, 33)), ((13, 28), (19, 33))): L([(a, e + dy), (c, d_ + dy)], tones(inner if cut == 'robe' else WHITE)[4], 3); L([(a + (1 if a > 17 else -1), e + dy), (c + (1 if a > 17 else -1), d_ + dy)], tones(trim)[4 if a < 17 else 3], 1)
            S(m(Q(11 - w, 33, 13 + 2 * w, 2)), sash, 3.4, 1.4, 0); D(16, 33 + dy, tones(sash)[5], 3, 2); D(17, 35 + dy, tones(sash)[4], 1, 4); D(19, 35 + dy, tones(sash)[2], 1, 3)
        else:                                                                      # a standing collar, knots of cord down the front
            S(m(Q(13, 27, 9, 3)), trim if cut == 'gown' else dark(robe, .2), 3.4, 1.2, 0)
            for i, (x, y) in enumerate(((17, 30), (17, 32), (17, 35)) if cut == 'jacket' else ((17, 30), (20, 31), (22, 33))): D(x - 1, y + dy, tones(trim)[4], 4, 1); D(x + (0 if cut == 'jacket' else 1), y + dy, tones(trim)[5])
            if cut == 'gown': S(m(Q(10 - w, 34, 15 + 2 * w, 1)), sash, 3.4, 1.4, 0)
        if sign: x, y = (15, 35) if cut != 'jacket' else (13, 33); kit.d.ellipse((x + OX - 2, y + OY + dy - 1, x + OX + 2, y + OY + dy + 3), outline='#' + tones(sign)[4]); D(x, y + dy + 1, tones(sign)[5])
        if item: hold(item, dy, sw)
        S(m(P((9 - w, 29), (13 - w, 29), (13, 35), (10 + sw, 38), (3 - w + sw, 36), (5 - w, 31))), robe, 3.5, 1.1, .8, fold); [D(4 - w + sw + i, 36 + i // 3 + dy, tones(trim)[4 if i < 3 else 3], 1, 2) for i in range(7)]; S(m(E(7 - w + sw, 38.4, 2.1, 1.6)), skin_, 3.6)
        if shawl: S(m(P((8, 29), (12, 29), (5 + sw, 37), (0 + sw, 43), (-2 + sw, 40), (3, 34))), shawl, 3.6, .8, .8, fold)
        t = [mix(c, 'ff8a70', .12) for c in skin_]
        S(m(E(27.2, 21.6, 3.0 * ears, 4.0 * ears)), t, 3.4, .5, .5); [D(28, 20 + i + dy, mix(skin_[3], 'e07a68', .45)) for i in range(4)]      # the far ear
        kit.im.alpha_composite(front, (OX, OY + dy)); kit.d = kit.ImageDraw.Draw(kit.im)
        S(m(E(6, 22, 4.0 * ears, 4.7 * ears)), t, 4.2, .6, .6); q = mix(skin_[3], 'e07a68', .45); D(5, 20 + dy, q, 3, 5); D(6, 19 + dy, q, 2, 1); D(6, 25 + dy, q, 2, 1); D(7, 21 + dy, mix(skin_[2], 'c05a48', .4), 1, 3); D(3, 19 + dy, skin_[5], 1, 3); D(4, 18 + dy, skin_[5], 2, 1)
        if lady: D(5, 28 + dy, 'f9d56c', 1, 2); D(5, 30 + dy, 'd8402f' if not isinstance(robe, list) else '5fb68c')
        S(m(E(12.6, 27, 2.4, 1.6)), mix(skin_[3], 'ea5a48', .55), 3.4, .4, .4); S(m(E(23.6, 26.6, 1.7, 1.4)), mix(skin_[3], 'ea5a48', .5), 3.2, .4, .4)      # apple cheeks
        if beard:
            q = tones(beard); D(15, 26 + dy, q[4], 4, 1); D(20, 26 + dy, q[3], 4, 1); D(13, 27 + dy, q[4], 2, 2); D(23, 27 + dy, q[3], 2, 2)
            if long_beard: S(m(P((14, 28), (23, 28), (22, 33), (18, 39), (15, 34))), beard, 3.6, 1.0, .7, lambda x, y: .8 * math.sin(x * 1.9))
            else: S(m(P((16, 29), (21, 29), (18.5, 33))), beard, 3.5)
        hair_on(style, hair, dy, sw)
        if hat: on_head(hat, hatc, trim, dy)
        kit.keep(f'hf_{name}-{f}', MID + OX, FOOT + OY + 1)
        if f == 0: im = kit.im; hip = FOOT + OY - 9; low = im.copy(); low.paste((0, 0, 0, 0), (0, 0, im.width, hip)); low.paste(im.crop((0, 0, im.width, hip - 1)), (0, 1)); kit.im = low; kit.keep(f'hf_{name}-3', MID + OX, FOOT + OY + 1)       # drawing breath


JADE, BLUE, PLUM, AMBER, ROSE, INKY, SNOW, TEA = '2f8c74', '3264a8', '7c3a7a', 'd0862c', 'b83238', '343a58', 'e4e0e6', 'b8925a'
KEEPERS = {
 'bao': dict(skin=1, hair='d8d4d8', style='', robe=JADE, cut='gown', trim='e8b040', sash='e8b040', hat='melon', hatc='1c5a4c', beard='e8e4e8', item='abacus', sign='e8b040', wide=2, eyes='4a6a3a'),
 'hua': dict(skin=1, hair='4a2c28', style='', base='bun', robe=ROSE, cut='jacket', trim='f0a83c', hat='scarf', hatc='d8662c', apron='e8b858', item='ladle', lady=True, wide=1, legs='6a2c34', eyes='7a4a28'),
 'dou': dict(skin=1, hair='f0ece8', style='', base='short', robe='6f7a3a', cut='robe', trim='c8b060', sash='8a5a2c', hat='dou', hatc='6a7a24', beard='fbf6ee', long_beard=True, item='gourd', eyes='6a7a3a'),
 'yushan': dict(skin=0, hair='2a3454', style='topknot', base='swept', robe='f0ece2', cut='robe', trim=BLUE, sash=BLUE, inner='6ba1d2', hat='pin', item='rod', sign=BLUE, eyes='2f6ab0'),
 'lian': dict(skin=2, hair='2c2038', style='loops', base='long', robe=PLUM, cut='dress', trim='f0c0d8', sash='f2b0c8', inner='ecdcec', hat='plum', item='lantern', shawl='f4d4e4', lady=True, shadow=False, eyes='7a4a9a'),
 'gu': dict(skin=2, hair='5a5462', style='topknot', base='part', robe='27407a', cut='gown', trim='9ab8e0', sash='c8a050', hat='spectacles', beard='6a6474', item='keys', sign='9ab8e0', eyes='4a5a8a'),
 'cha': dict(skin=2, hair='cfc8d4', style='highbun', base='bun', robe='c87a34', cut='robe', trim='2f8c74', sash='2f8c74', inner='fbeccb', hat='beads', item='teapot', lady=True, shawl='f6e2b8', eyes='4a7a5a'),
 'jun': dict(skin=2, hair='2a2632', style='', base='short', robe='dcdce6', cut='robe', trim='4a5a86', sash='4a5a86', inner='f8f6f0', hat='futou', hatc='2a2a3c', item='papers', eyes='2f8fae'),
 'meian': dict(skin=2, hair='3a2430', style='', base='wavy', robe='b02c3c', cut='robe', trim='f2c64e', sash='f2c64e', inner='fbe6c8', hat='governor', item='fan', sign='f2c64e', shawl='f6b8a0', eyes='8a4a3a'),
}
FOLK = {
 'luo': dict(skin=1, hair='3a2c2c', style='', base='short', robe='a83a30', cut='jacket', trim='e8b040', hat='guard', hatc='8a6a3a', item='spear', wide=2, legs='33334a', beard='3a2c2c'),
 'ruo': dict(skin=0, hair='5a342a', style='twobuns', base='bob', robe='3f86b0', cut='jacket', trim='f0e4c8', apron='f6efe0', item='steamer', lady=True, legs='2c4a6a'),
 'yin': dict(skin=2, hair='e4dfe4', style='highbun', base='bun', robe='5a6fb0', cut='gown', trim='f0c050', sash='f0c050', item='kite', lady=True, sign='f0c050'),
 'shen': dict(skin=1, hair='4a3a30', style='topknot', base='spiky', robe='d8962c', cut='jacket', trim='7a2c2c', hat='band', hatc='c0392b', item='pole', legs='5a3a3a'),
 'shuang': dict(skin=2, hair='241c2c', style='', base='long', robe='4a2c5a', cut='robe', trim='d8a040', sash='c0392b', hat='scholar', hatc='2c2038', item='puppet', eyes='8a5a3a'),
 'ren': dict(skin=1, hair='b8b0b0', style='', base='bald', robe='b8602c', cut='robe', trim='f2c64e', sash='7a2c2c', item='mallet', beard='d8d0d0', wide=1),
 'ming': dict(skin=3, hair='1c1620', style='topknot', base='curly', robe='4f8a6a', cut='gown', trim='f0e4c8', sash='8a5a2c', hat='goggles', item='scroll'),
 'peng': dict(skin=1, hair='6a5a50', style='', base='short', robe='8a6a3a', cut='jacket', trim='e0c890', hat='dou', hatc='b04a2c', beard='8a7a6a', legs='4a4a5a', wide=1),
 'fan': dict(skin=2, hair='3a2430', style='topknot', base='short', robe='d04a2c', cut='jacket', trim='f8d060', hat='band', hatc='f2c64e', item='drum', legs='c03a2c'),
 'fei': dict(skin=2, hair='3a2430', style='twobuns', base='bob', robe='e0a030', cut='jacket', trim='c0392b', hat='band', hatc='c0392b', item=None, legs='c98a24', lady=True),
}
CROWD = {
 'c1': dict(skin=2, hair='2c2230', style='loops', base='long', robe='d85a86', cut='dress', trim='f8d8a0', sash='f8d060', inner='fbe0e8', shawl='fbd0dc', lady=True, item='parasol'),
 'c2': dict(skin=1, hair='4a4450', style='', robe='7a3a2c', cut='gown', trim='e8b040', sash='e8b040', hat='melon', hatc='5a2420', beard='6a6470', sign='e8b040', wide=2),
 'c3': dict(skin=0, hair='6a3a24', style='twobuns', base='bob', robe='5fae7a', cut='jacket', trim='f8e8b0', legs='2f6a5a', lady=True, item='basket'),
 'c4': dict(skin=2, hair='241c28', style='', robe='3a4a7a', cut='robe', trim='b8c8e8', sash='b8c8e8', hat='scholar', hatc='2a3454', item='book'),
 'c5': dict(skin=1, hair='d8d0d4', style='highbun', base='bun', robe='6a4a7a', cut='gown', trim='e0c0e8', sash='e0c0e8', lady=True, item='fan', sign='f0d8a0'),
 'c6': dict(skin=3, hair='1c1418', style='topknot', base='curly', robe='c8662c', cut='robe', trim='f8e0a0', sash='7a3a24', hat='pin'),
 'c7': dict(skin=2, hair='8a4a2c', style='', base='wavy', robe='2f8c9a', cut='dress', trim='f0f0d8', sash='f0c050', inner='d8f0ec', hat='phoenix', shawl='c8ecec', lady=True),
 'c8': dict(skin=0, hair='3a2a24', style='', robe='586a3a', cut='jacket', trim='d8c890', hat='dou', hatc='8a3a2c', legs='4a4a3a', item='broom'),
 'c9': dict(skin=2, hair='2c2432', style='topknot', base='part', robe='8a2c44', cut='gown', trim='f0c878', sash='f0c878', sign='f0c878', item=None),
 'c10': dict(skin=1, hair='5a3028', style='', base='pony', robe='e0b450', cut='jacket', trim='a83a30', legs='8a3a30', lady=True, item='silk'),
 'c11': dict(skin=2, hair='c8c0c8', style='topknot', base='short', robe='4a5a66', cut='robe', trim='d0d8e0', sash='a83a30', beard='e0dce0', long_beard=True, item=None),
 'c12': dict(skin=3, hair='241820', style='loops', base='bob', robe='b04a9a', cut='dress', trim='f8d060', sash='f8d060', inner='f0d0ec', hat='plum', lady=True, item=None),
 'c13': dict(skin=1, hair='3a2c30', style='', robe='2f6a8a', cut='jacket', trim='e8e0c8', hat='hood', hatc='38506a', legs='33404e', wide=1),
 'c14': dict(skin=2, hair='6a4a3a', style='highbun', base='bun', robe='a8403a', cut='robe', trim='f2d080', sash='2f8c74', inner='f8ecd0', hat='beads', lady=True, item='fan'),
 'c15': dict(skin=0, hair='4a3a34', style='topknot', base='swept', robe='7a8a4a', cut='robe', trim='f0e8c0', sash='c8662c', item='basket'),
 'c16': dict(skin=2, hair='30243a', style='', robe='c8c4d4', cut='gown', trim='7a5aa0', sash='7a5aa0', hat='melon', hatc='4a3a6a', sign='7a5aa0'),
}
DANCERS = {
 'd1': dict(skin=1, hair='2c2028', style='topknot', base='short', robe='e0a030', cut='jacket', trim='c0392b', hat='band', hatc='d8402f', item=None, legs='c0392b'),
 'd2': dict(skin=2, hair='3a2430', style='twobuns', base='bob', robe='d8402f', cut='jacket', trim='f2c64e', hat='band', hatc='f2c64e', item=None, legs='e0a030', lady=True),
}
ALL = {**KEEPERS, **FOLK, **CROWD, **DANCERS}


def small(name, rows=((19, 32, 4), (38, 40, 1), (43, 54, 4)), cols=((14, 19, 2), (31, 36, 1))):
    """Two thirds of a traveller: whole rows and columns are left out where a picture has least to lose, never at the eyes, the mouth or the feet. The
    same ones in every step, so nobody jumps."""
    from PIL import Image, ImageChops
    keys = [k for k in kit.parts if k.rsplit('-', 1)[0] == 'hf_' + name]; ims = [kit.parts[k][0] for k in keys]; w, h = ims[0].size

    def lines(turned):
        out = []
        for im in ims: q = im.transpose(Image.TRANSPOSE) if turned else im; out.append([[v if v[3] else (120, 120, 120, 0) for v in list(q.crop((0, y, q.width, y + 1)).getdata())] for y in range(q.height)])
        return out

    def least(zones, turned):
        pix = lines(turned); gone = []
        for a, e, n in zones:
            cost = {}
            for y in range(a, e + 1): cost[y] = sum(abs(p[i] - q[i]) + abs(p[i] - r[i]) for im in pix for p, q, r in zip(im[y], im[y - 1], im[y + 1]) for i in range(4))
            for _ in range(n):
                free = [y for y in cost if all(abs(y - g) > 1 for g in gone)] or list(cost); y = min(free, key=cost.get); gone.append(y); cost.pop(y)
        return sorted(gone)
    ys, xs = least(rows, False), least(cols, True); px, py = kit.parts[keys[0]][1:3]
    nx, ny = px - sum(x < px for x in xs), py - sum(y < py for y in ys)
    for k, im in zip(keys, ims):
        keepx, keepy = [x for x in range(w) if x not in xs], [y for y in range(h) if y not in ys]; out = Image.new('RGBA', (len(keepx), len(keepy))); src, dst = im.load(), out.load()
        for j, y in enumerate(keepy):
            for i, x in enumerate(keepx): dst[i, j] = src[x, y]
        kit.parts[k] = (out, nx, ny, kit.parts[k][3])
        kit.lamps[k] = [(lx + (sum(x < px for x in xs) if lx < 0 else 0), ly - sum(py - ly < y < py for y in ys), r, kind) for lx, ly, r, kind in kit.lamps.get(k, [])]


def make(names=None):
    kit.parts.clear(); kit.lamps.clear(); [(burrow(n, **ALL[n]), small(n)) for n in names or ALL]


if __name__ == '__main__':
    a = sys.argv[1:]
    if 'look' in a:
        from PIL import Image
        names = [n for n in a if n in ALL] or list(ALL); make(names); cols = 9; k = 4; rows = (len(names) + cols - 1) // cols; out = Image.new('RGBA', (W * cols, H * rows), '#a89a86')
        for i, n in enumerate(names): out.alpha_composite(kit.parts[f'hf_{n}-{0}'][0], (i % cols * W, i // cols * H + 8))
        out.resize((out.width * k, out.height * k), 0).convert('RGB').save(os.environ.get('LOOK', 'hollow_folk.png')); print(out.size)
