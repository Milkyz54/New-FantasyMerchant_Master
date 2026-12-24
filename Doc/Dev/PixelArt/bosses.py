"""The boss of every dungeon floor, modelled like the raid bosses, and the scene that opens each fight.

Run from this folder with Pillow installed:  python3 bosses.py
Writes Bosses.png with its list Bosses.txt (the ten figures as they walk about), and Boss/<id>.bytes (close-ups) with Boss/back_<id>.png."""
import math, os, sys
from multiprocessing import Pool
from PIL import Image, ImageDraw
import clay, finish, kit, monsters
from clay import Clay, Turn, fur, noise, _hash
from creatures import CHESTNUT, COAL, CREAM, HORN, INK, PINK, RED, SNOW
from kit import lamp, mix, shade
from monsters import ACTS, BONE, E_top, FLASH, GOLD, LEATHER, STEEL, VIOLET, WOOD, alive, arc, dust, ears, stars

DRAW = {}                                                      # name -> draw(pose), which leaves the figure in kit.im and returns its foot
FLOORS = ('SLIME_KING', 'GOBLIN_CHIEF', 'ALPHA_WOLF', 'SKELETON_LORD', 'ORC_WARLORD', 'ELDER_ELEMENTAL', 'LICH', 'CURSED_ALPHA', 'PHANTOM_KNIGHT', 'ABYSS_LORD')
IRON = ['12141f', '262b3e', '444c64', '6c7890', 'a2b0c0', 'e6eef4']; CRIMSON = ['2a0818', '5c1024', '962032', 'c83c3c', 'ec7050', 'ffb488']; GHOST = ['1c1450', '3a2a9a', '6a4ce0', '9a86ff', 'cfc4ff', 'ffffff']
SOUL = ['0c4a3a', '14885a', '30cc78', '7af49a', 'ccffc4', 'ffffff']; BLUE = ['143a7c', '2464b4', '3a98e0', '66c8f8', 'b0f0ff', 'ffffff']; NIGHT = ['07050f', '100b1e', '1c1432', '2c2050', '443274', '6a50a4']
at = lambda q, k, a=0, e=0: (round(q[0] * k + a), round(q[1] * k + e))


# ---- eyes and mouths: single pixels on the small figure, drawn out in the close-up ---------------------------------------------
def look(c, x, y, pose, s=1.0, iris='ffd83a', far=False, brow=None):
    if c.k == 1 and s < 2.3 or not alive(pose): return _look(c, x, y, pose, s, iris, far, brow)
    n = max(1, round(s)); w, h = (2 if far else 3) * n, 3 * n; mid = c.turn(round(x) + w / 2, round(y) + h / 2); ca, sa = math.cos(c.turn.angle), math.sin(c.turn.angle)

    def paint(d, k):
        cx, cy = mid[0] * k, mid[1] * k; rx, ry = w * k * .66, h * k * .56; dark = '#' + INK; P = lambda u, v: (cx + u * ca - v * sa, cy + u * sa + v * ca)
        def oval(u, v, a, e, col): d.polygon([P(u + a * math.cos(i * math.pi / 12), v + e * math.sin(i * math.pi / 12)) for i in range(24)], fill=col)
        oval(0, 0, rx + k * .5, ry + k * .5, dark); oval(0, 0, rx, ry, '#' + mix(iris, '3a1020', .45)); oval(0, ry * .17, rx * .92, ry * .79, '#' + iris); oval(rx * .05, ry * .48, rx * .55, ry * .38, '#' + mix(iris, 'ffffff', .55)); oval(rx * (.18 if not far else .05), ry * .15, max(.6, rx * .2), ry * .65, dark)
        a, e = (.72, -.02) if not far else (-.02, .72); d.polygon([P(-rx - k * .8, -ry - k * .6), P(rx + k * .8, -ry - k * .6), P(rx + k * .8, -ry * (1 - a if not far else 1 - a)), P(-rx - k * .8, -ry * (1 - e))], fill='#' + (brow or INK))      # the lid lies low towards the nose
        q = max(1, round(k * .5)); u, v = P(-rx * .4, 0); d.rectangle((round(u), round(v), round(u) + q, round(v) + q), fill='#ffffff')
    c.after.append(paint)


def glare(c, x, y, pose, iris, lid):
    """The one eye of a head seen from the side: a slanted almond, high at the ear and low at the nose, with a slit in it."""
    if c.k == 1 or not alive(pose): return _look(c, x, y, pose, 2, iris, False, lid)
    mid = c.turn(x + 3.4, y + 2.6); ca, sa = math.cos(c.turn.angle), math.sin(c.turn.angle)

    def paint(d, k):
        P = lambda u, v: (mid[0] * k + (u * ca - v * sa) * k, mid[1] * k + (u * sa + v * ca) * k)
        def bow(p, q, r): return [P((1 - t) ** 2 * p[0] + 2 * t * (1 - t) * q[0] + t * t * r[0], (1 - t) ** 2 * p[1] + 2 * t * (1 - t) * q[1] + t * t * r[1]) for t in (i / 10 for i in range(11))]
        def almond(g, col): d.polygon(bow((-4.6 - g, -2.6 - g * .5), (.6, -3.4 - g * 1.5), (5 + g * 1.3, 2 + g * .5)) + bow((5 + g * 1.3, 2 + g * .5), (-.6, 4.6 + g * 1.3), (-4.6 - g, -2.6 - g * .5)), fill='#' + col)
        almond(.9, INK); almond(0, mix(iris, '3a1020', .4)); almond(-.7, iris); almond(-1.7, mix(iris, 'ffffff', .5))
        d.polygon([P(.5 + .62 * math.cos(i * math.pi / 8), .5 + 2.1 * math.sin(i * math.pi / 8)) for i in range(16)], fill='#' + INK)
        d.polygon(bow((-6.2, -4.4), (.4, -5.2), (6.4, 1.5)) + bow((6.4, 1.5), (.8, -2.6), (-5.4, -2.6)), fill='#' + lid)                # the brow
        q = max(1, round(k * .5)); u, v = P(-1.5, -.5); d.rectangle((round(u), round(v), round(u) + q, round(v) + q), fill='#ffffff')
    c.after.append(paint)


def mouth(c, L, X, Y, s, pose, a, e, w, tusk=0, grin=True):
    if c.k == 1 or not alive(pose): return _mouth(c, L, X, Y, s, pose, a, e, w, tusk, grin)
    open_ = pose in ('roar', 'strike'); p, q = c.turn(X(a), Y(e + (.8 if open_ else 0))), c.turn(X(a + w), Y(e + (.8 if open_ else 0))); down = c.turn(X(a), Y(e - (4.4 if open_ else .9)))
    jaw(c, p, q, (down[0] - p[0], down[1] - p[1]), open_, max(3, int(w * .7)))
    if tusk: [L(20).limb(BONE, (X(a + i), Y(e - (1.6 if open_ else .6)), .9 * s), (X(a + i + (-.4 if i < 2 else .4)), Y(e + tusk), .45 * s)) for i in (.6, w - .8)]


def jaw(c, p, q, drop, open_=True, teeth=5, tongue='d8506a'):
    """A mouth from corner to corner; drop points to the chin."""
    def paint(d, k):
        P = lambda u, v: ((p[0] + (q[0] - p[0]) * u + drop[0] * v) * k, (p[1] + (q[1] - p[1]) * u + drop[1] * v) * k); lip = [P(-.04, -.1), P(.5, .06), P(1.04, -.1)]; low = [P(1 - i / 8, math.sin(math.pi * i / 8) ** .6 * (1.1 if open_ else .8)) for i in range(9)]
        d.polygon(lip + low, fill='#2c0a1a')
        if open_: d.polygon([P(.5 + .32 * math.cos(math.pi * i / 6), .95 - .42 * math.sin(math.pi * i / 6)) for i in range(7)], fill='#' + tongue); d.polygon([P(.5 + .2 * math.cos(math.pi * i / 6), .84 - .24 * math.sin(math.pi * i / 6)) for i in range(7)], fill='#' + mix(tongue, 'ffffff', .3))
        n = .5 / teeth
        for i in range(teeth): u = (i + .5) / teeth; d.polygon([P(u - n * .8, .02), P(u + n * .8, .02), P(u, (.42 if i in (0, teeth - 1) else .3) if open_ else .62)], fill='#fff6dc')
        if open_: [d.polygon([P(u - n * .7, 1.02), P(u + n * .7, 1.02), P(u, .74)], fill='#ecdcb8') for u in ((i + 1) / teeth for i in range(teeth - 1)) if .2 < u < .8]
    c.after.append(paint)


_look, _mouth, cast_at_home = monsters.look, monsters.mouth, monsters.cast


def turned(c, x, y, a):
    """Holds something at (x, y) in the hand, leaning by a degrees. Give c.turn back afterwards."""
    old = c.turn; base = old(x, y); t = Turn(); t.angle, t.px, t.py = math.radians(a) + old.angle, *base; c.turn = t; return old, base


def flame(c, x, y, r, ramp, z=30, lean=0.0, seed=0):
    q = c.lump(z=z, tex=fur(.7, 86, 6, 2.4, seed)); q.ball(ramp, x, y, r, r * .9)
    for i, (a, h) in enumerate(((-.62, 1.7), (.1, 2.9), (.66, 2.0), (-.2, 2.2))): q.limb(ramp, (x + a * r, y - r * .2, r * .62), (x + a * r * .8 + lean * r, y - r * h * .6, r * .4), (x + a * r * .5 + lean * r * 2, y - r * h, r * .08))
    c.lump(z=z + r).ball([ramp[3], ramp[4], ramp[4], ramp[5], 'ffffff', 'ffffff'], x, y + r * .2, r * .52, r * .5)


# ---- 1 the Slime King: a hill of jelly under a crown, with everything it swallowed still inside ------------------------------------
def slime_king():
    JELLY = ['0a3e3c', '14704a', '2cae4e', '62d858', 'b4f67c', 'f4ffd2']; DEEP = ['0a3e3c', '105a42', '1c8a48', '34ac50', '58c858', '84e068']; inner = lambda ramp: [mix(a, b_, .52) for a, b_ in zip(ramp, ['105a42', '1c8a48', '2cae4e', '48c052', '6cd45c', '9cec74'])]
    def draw(pose):
        f = int(pose) if pose.isdigit() else 0; down = pose == 'down'; w, h = (124, 60) if down else (160, 100) if pose == 'strike' else (116, 104) if pose in ACTS else (108, 88)
        c = Clay(w, h); g = h - 4; m = 58 if down else 54; ry, rx = {'0': (27, 35), '1': (25, 37), '2': (30, 32), '3': (24.4, 38), 'hurt': (28, 32), 'down': (9, 50), 'soul': (27, 34), 'roar': (34, 31), 'ready': (21, 41), 'strike': (24, 37)}[pose]; hop = {'2': 4}.get(pose, 0); shade(m, g, rx + 2 - hop, 4); lean = {'hurt': -5, 'strike': 12, 'ready': -4}.get(pose, 0); foot = g + 1 - hop; top = foot - ry * 2
        wob = lambda x, v: .5 * math.sin(v * .5 + x * .12) + (.8 if v > g - 9 - hop else 0)
        b_ = c.lump(gloss=1.7, tex=wob); b_.ball(JELLY, m + lean, foot - ry, rx * .94, ry, rz=26); b_.ball(JELLY, m, foot - 8.6, rx * 1.05, 8.8, rz=20); b_.ball(JELLY, m + lean * .4, foot - ry * .7, rx, ry * .72, rz=24)
        for i, (a, r) in enumerate(((-1.02, 6), (-.7, 5), (.72, 5.4), (1.03, 6.4), (.3, 4))): b_.ball(JELLY, m + a * rx, foot - r * .72, r, r * .74, rz=9)
        if not down:                                                     # a sword, a skull and coins hang in the jelly
            sx, sy = m + 19 + lean, foot - ry * .84; q = c.lump(z=25.4, soft=.4); q.slab(inner(STEEL), [(sx + 1, sy + 9), (sx + 9, sy - 9), (sx + 12.4, sy - 8), (sx + 4.4, sy + 10.4)], rise=1.6); q = c.lump(z=26); q.limb(inner(GOLD), (sx - 1.6, sy + 7, 1.2), (sx + 7, sy + 11, 1.2)); q.limb(inner(LEATHER), (sx + 2, sy + 10, 1.1), (sx, sy + 14, 1.1))
            kx, ky = m - 23 + lean * .7, foot - ry * .56; q = c.lump(z=25.6); q.ball(inner(BONE), kx, ky, 5.4, 4.8); q.ball(inner(BONE), kx + .6, ky + 4, 3.6, 2.4); [c.mark(round(kx + a), round(ky - 1), '14704a', 2, 3) for a in (-3, 1)]
            [c.lump(z=26).ball(inner(GOLD), m + a, foot - e, 2.4, 2.2) for a, e in ((-10, 9), (-4, 6), (24, 8), (7, 7.6))]
        for a, e, r in ((-26, .62, 3), (-19, .84, 2), (27, .36, 2), (12, .9, 2), (-30, .3, 1.6), (4, .2, 1.4), (22, .74, 1.4), (-8, .3, 1.6)): x, v = m + a * rx / 36 + lean * e, foot - ry * 2 * e; q = c.lump(z=26, soft=.3); q.ball(DEEP, x, v, r, r, rz=1); c.mark(round(x - r * .5), round(v - r * .5), 'eaffc8', max(1, round(r * .5)), max(1, round(r * .5)))
        ey = foot - ry * (1.24 if not down else 1.2); ex = m + 3 + lean; gap = 9
        if down: _look(c, ex - 11, ey - 3, pose, 2); _look(c, ex + 7, ey - 3, pose, 2, far=True); c.mark(round(ex - 4), round(ey + 3), '0a3e3c', 8, 2)
        else:
            look(c, ex - gap - 5, ey - 4, pose, 2.6, 'ffe45a', brow='0a3e3c'); look(c, ex + gap - 1, ey - 4, pose, 2.6, 'ffe45a', True, brow='0a3e3c'); [c.mark(round(ex + a), round(ey + 6), 'ff9a8a', 5, 2) for a in (-gap - 9, gap + 5)]
            if pose in ('roar', 'strike', 'ready') or c.k > 1: tall = 12 if pose in ('roar', 'strike') else 4; p, q = c.turn(ex - 10, ey + 7), c.turn(ex + 11, ey + 7); (jaw(c, p, q, (0, tall), tall > 6, 6, 'e86078') if c.k > 1 else [c.mark(round(ex - 9), round(ey + 7), '0a2e2c', 20, tall), c.mark(round(ex - 5), round(ey + 7 + tall * .62), 'e86078', 12, max(1, round(tall * .3)))] + [c.mark(round(ex - 8 + i * 4), round(ey + 7), 'fff6dc', 2, 3) for i in range(5)])
            elif pose == 'hurt': c.mark(round(ex - 3), round(ey + 7), '0a2e2c', 7, 7); c.mark(round(ex - 2), round(ey + 11), 'e86078', 5, 2)
            else: c.mark(round(ex - 8), round(ey + 7), '0a2e2c', 18, 2); [c.mark(round(ex + a), round(ey + 8), 'fff6dc', 2, 2) for a in (-6, 7)]
        cx, cy, tilt = (m + 40, g - 8, 78) if down else (m + lean + (2 if pose != 'hurt' else -6), top + 6, {'hurt': -20, 'ready': -8, 'strike': 14, '2': 4, '3': -3}.get(pose, 0)); old, (cx, cy) = turned(c, cx, cy, tilt)
        q = c.lump(z=28, tex=lambda x, v: .5 * math.sin(x * .9)); q.ball(RED, cx, cy - 4, 12, 8, rz=6); q = c.lump(z=33, tex=lambda x, v: .4 * math.sin(x)); q.slab(GOLD, [(cx - 14, cy + 2), (cx - 18, cy - 14), (cx - 10, cy - 7), (cx - 6, cy - 18), (cx, cy - 8), (cx + 6, cy - 18), (cx + 10, cy - 7), (cx + 18, cy - 14), (cx + 14, cy + 2)], rise=2.6); q.limb(GOLD, (cx - 14, cy + 1, 2.2), (cx, cy + 3, 2.2), (cx + 14, cy + 1, 2.2), z=2.4)
        [c.lump(z=39, gloss=1.4).ball(r, cx + a, cy + e, 2.2, 2.2) for a, e, r in ((-8.6, 1.6, BLUE), (0, 2.6, RED), (8.6, 1.6, BLUE))]; [c.lump(z=38).ball(GOLD, cx + a, cy + e, 1.9, 1.9) for a, e in ((-18, -14.6), (-6, -18.6), (6, -18.6), (18, -14.6))]; c.turn = old
        if pose == 'hurt': stars(c, m + 38, 16, 2); [c.dots.append((x, v, '62d858', 3, 3)) for x, v in ((8, 30), (14, 18), (4, 52), (100, 50))]
        if pose == 'roar': [c.lump(z=8, gloss=1).ball(JELLY, m + a, foot - e, r, r) for a, e, r in ((-44, 34, 3), (-39, 52, 2), (44, 40, 3), (49, 24, 2), (38, 62, 1.8))]
        if pose == 'strike':
            wv = c.lump(z=34, gloss=1.4, tex=fur(.6, 60, 7, 3)); wv.limb(JELLY, (m + 34, g - 7, 8), (m + 58, g - 14, 9), (m + 76, g - 26, 7), (m + 87, g - 23, 3)); wv.limb(JELLY, (m + 40, g - 4, 5), (m + 82, g - 5, 6), (m + 97, g - 3, 2)); [c.lump(z=40, gloss=1).ball(JELLY, m + a, g - e, r, r) for a, e, r in ((68, 42, 3), (82, 40, 2), (92, 32, 2.4), (58, 34, 2))]
        c.fire(); return m, g + 1
    DRAW['boss_SLIME_KING'] = draw


# ---- 2 the Goblin Chief: feathers, war paint, a trophy skull on the shoulder and a jawbone axe --------------------------------------
HIDE = ['1c2c22', '34502c', '587a2e', '88a63a', 'c0cc58', 'eeec92']; PLUME = (CRIMSON, ['4a2410', '8a4414', 'd07a20', 'f8b03c', 'ffdc70', 'fff6c0'], ['0e3a44', '146a70', '22a096', '56d0b0', 'a4f0cc', 'eafff0'])


def chief():
    def garb(c, X, Y, s, L, pose):
        k = L(5, tex=lambda x, v: .7 * math.sin(x * 1.1)); k.slab(LEATHER, [(X(-9), Y(11)), (X(9.6), Y(11)), (X(10), Y(4.6)), (X(5), Y(6)), (X(1), Y(1.6)), (X(-4), Y(5)), (X(-10), Y(3.6))], rise=2.4 * s); L(8).limb(WOOD, (X(-9.6), Y(10.8), 1.4 * s), (X(0), Y(9.4), 1.4 * s), (X(9.8), Y(10.8), 1.4 * s)); [L(9).slab(PLUME[i % 3], [(X(a - 1.4), Y(9.6)), (X(a + 1.4), Y(9.6)), (X(a + .4), Y(2.4 - i % 2))], rise=1.2 * s) for i, a in enumerate((-6.4, -3, 4, 7))]
        for i, a in enumerate((-6.6, -3.8, -.8, 2.2, 5.2, 7.8)): e = 20.6 - 3 * math.cos((a - .6) * .2); L(13).limb(BONE, (X(a), Y(e), 1.1 * s), (X(a + .2), Y(e - 3 - (i in (2, 3)) * 1), .4 * s))
        L(12).limb(LEATHER, (X(-8.4), Y(21.4), .7 * s), (X(0), Y(18.6), .7 * s), (X(8.6), Y(21.4), .7 * s)); [c.mark(round(X(a)), round(Y(15.4 - abs(a) * .2)), 'c83c3c', max(1, round(s)), round(3 * s)) for a in (-3.4, .8, 5)]
        p_ = L(16, tex=fur(.9, 70, 4, 1.8)); p_.ball(CHESTNUT, X(-10), Y(22.4), 5 * s, 3.4 * s); q = L(19); q.ball(BONE, X(-10.4), Y(24.6), 3.2 * s, 2.8 * s); q.ball(BONE, X(-9.4), Y(22.8), 2.2 * s, 1.5 * s); [c.mark(round(X(-11.6 + a)), round(Y(25)), INK, max(1, round(s * .9)), max(1, round(1.4 * s))) for a in (0, 2)]
    def face(c, X, Y, s, L, pose, ha, he, H):
        H.ball(HIDE, X(ha + 1.4), Y(he - 3.8), 7.2 * s, 4.4 * s); ears(L, X, Y, s, HIDE, ha, he, 8.8, 12, 5.4, 3 if pose in ('hurt', 'down', 'soul') else 0); [L(20).ball(GOLD, X(ha + a), Y(he - 1.2), 1.1 * s, 1.1 * s) for a in (-11,) if alive(pose)]
        for i in range(7): t = math.radians(158 - i * 21); n = (12 + 4 * math.sin(math.radians(30 + i * 20))) ; r0 = 6.4; q = L(4 + i * .3, tex=lambda x, v: .5 * math.sin((x + v) * 1.4)); x0, y0 = ha + math.cos(t) * r0, he + 2 + math.sin(t) * r0 * .8; x1, y1 = ha + math.cos(t) * (r0 + n), he + 2 + math.sin(t) * (r0 + n) * .95; nx, ny = -math.sin(t) * 1.9, math.cos(t) * 1.9; q.slab(PLUME[i % 3], [(X(x0), Y(y0)), (X((x0 + x1) / 2 + nx), Y((y0 + y1) / 2 + ny)), (X(x1), Y(y1)), (X((x0 + x1) / 2 - nx), Y((y0 + y1) / 2 - ny))], rise=1.3 * s)
        L(19).limb(LEATHER, (X(ha - 8), Y(he + 4.6), 1.5 * s), (X(ha + .6), Y(he + 6), 1.5 * s), (X(ha + 8.4), Y(he + 4.6), 1.5 * s)); L(22, gloss=1.4).ball(BLUE, X(ha + 1.6), Y(he + 6), 1.7 * s, 1.7 * s)
        n = L(22); n.limb(HIDE, (X(ha + 3.4), Y(he - .2), 1.8 * s), (X(ha + 7.8), Y(he - 2.6), 1.6 * s)); [c.mark(round(X(ha + a)), round(Y(he - .8 - i)), 'e8e2d0', round(3 * s), max(1, round(.8 * s))) for a in (-5.6,) for i in (0, 2)]
        look(c, X(ha - 2.4), Y(he + 2.6), pose, s, 'ffb02a', brow='1c2c22'); look(c, X(ha + 5), Y(he + 2.6), pose, s, 'ffb02a', True, brow='1c2c22'); mouth(c, L, X, Y, s, pose, ha - 1.6, he - 4.8, 8)
    def axe(c, x, y, s, L, a):
        old, (x, y) = turned(c, x, y, a + 8); L(3, tex=fur(.7, 88, 6, 1.6)).limb(WOOD, (x, y + 9 * s, 1.2 * s), (x, y - 17 * s, 1.3 * s)); q = L(6); q.limb(BONE, (x - 1 * s, y - 16 * s, 2.4 * s), (x + 5 * s, y - 15 * s, 2.8 * s), (x + 9 * s, y - 10 * s, 2.2 * s), (x + 9.6 * s, y - 5.4 * s, 1.2 * s)); [q.limb(BONE, (x + e * s, y - v * s, 1.1 * s), (x + (e - .4) * s, y - (v - 4) * s, .4 * s)) for e, v in ((2.4, 12.6), (5, 11.4), (7, 8.6))]; [L(8).limb(CRIMSON, (x - 1.8 * s, y - v * s, .9 * s), (x + 1.8 * s, y - (v + 1) * s, .9 * s)) for v in (12, 14, 18)]; L(5).slab(PLUME[1], [(x - 1 * s, y - 13 * s), (x - 6 * s, y - 9 * s), (x - 4 * s, y - 6 * s), (x, y - 11 * s)], rise=1 * s); c.turn = old
    monsters.brute('boss_GOBLIN_CHIEF', 1.62, HIDE, (1.2, 28, 9, 7.4), (8.4, 8, 15.6), 8, 2.7, garb, face, axe, iris='ffb02a', tex=fur(.25, 30, 7, 4), room=9)


# ---- 3 and 8 the great wolves -----------------------------------------------------------------------------------------------------
def beast(name, PELT, PALE, eye, cursed=False):
    up_ = 12 if cursed else 0
    def draw(pose):
        down, hurt = pose == 'down', pose == 'hurt'; f = int(pose) if pose.isdigit() else 0; w, h = (132, 62) if down else (170, 100 + up_) if pose == 'strike' else (132, 112 + up_) if pose in ACTS else (126, 98 + up_); c = Clay(w, h); g = h - 4; m = 52; low = {'ready': 7, 'down': 24}.get(pose, 0) + f % 2 * 1; Y = lambda v: g - 88 + v + low; shade(m, g, 38, 4)
        far = [mix(a, NIGHT[1], .34) for a in PELT]; stride = {2: 6, 3: -6}.get(f, 0); coat = lambda amp=.75, a=16, n=8, t=2.4, sd=0: fur(amp, a, n, t, sd)
        def leg(x, top, near, back, foot=None):
            r = PELT if near else far; z = 8 if near else -10; d = stride * (1 if near else -1) * (1 if back else -1); fx, fy = foot or (x + (2 if back else 1) + d, g - (3.4 if d > 0 else 1.4)); kx, ky = ((x + fx) / 2 + (-4.6 if back else 2.6), (top + fy) / 2 + (2 if back else -1)); q = c.lump(z=z, tex=coat(.5, 84, 7, 2.2)); q.limb(r, (x, top, 8.6 if back else 7), (kx, ky, 4.6), (fx - 1, fy - 5, 3.3), (fx + 1, fy - 1.6, 3.6)); p_ = c.lump(z=z + 2); p_.ball(r, fx + 3, fy - 1.6, 5.4, 2.8); [p_.limb(BONE if not cursed else HORN, (fx + 5 + i * 2, fy - .8, 1), (fx + 7.4 + i * 2, fy + .8, .4)) for i in (-1, 0, 1)]
        if down: [c.lump(z=zz, tex=coat(.5, 10)).limb(r, (x, g - 14, 7), (x + d, g - 6, 4.4), (x + d * 1.9, g - 3, 3.4)) for x, d, zz, r in ((30, -10, 9, PELT), (40, -8, -4, far), (70, 12, 9, PELT), (80, 13, -4, far))]
        elif pose == 'strike': c.pose(-9, 34, g, 3, -2); leg(38, Y(56), 0, True, (28, g)); leg(30, Y(56), 1, True, (20, g + 2)); leg(76, Y(52), 0, False, (104, Y(52))); leg(70, Y(54), 1, False, (102, Y(64)))
        elif hurt: c.pose(-10, 34, g, -2, 0); leg(38, Y(56), 0, True); leg(30, Y(56), 1, True); leg(74, Y(52), 0, False, (88, Y(76))); leg(68, Y(54), 1, False, (82, Y(82)))
        else: leg(40, Y(56), 0, True); leg(76, Y(54), 0, False); leg(30, Y(56), 1, True); leg(68, Y(56), 1, False)
        wag = {'roar': -5, 'ready': 5}.get(pose, f % 2 * 2); t = c.lump(z=-3, tex=coat(1.1, -120, 9, 2.2)); tip = [(24, Y(48), 5), (13, Y(47), 7.4), (6, Y(38) + wag * .5, 8), (3, Y(26) + wag, 5.6), (7, Y(16) + wag, 1)] if not down else [(24, g - 14, 5), (13, g - 9, 6), (4, g - 5, 4), (-3, g - 3, 1)]; t.limb(PELT, *tip)
        if not down: c.lump(z=0, tex=coat(.8, -110, 7, 2)).limb(PALE, (5, Y(28) + wag, 3.6), (6, Y(19) + wag, 1))
        b_ = c.lump(tex=coat(.95, 14, 10, 2.6), paint=lambda x, e: PALE if e > Y(61) + 2 * math.sin(x * .7) else None); b_.ball(PELT, 32, Y(50), 14.6, 13); b_.ball(PELT, 47, Y(51), 17, 11.4); b_.ball(PELT, 65, Y(47), 15.6, 16)
        hx, hy = {'roar': (87, Y(20)), 'ready': (92, Y(42)), 'strike': (94, Y(34)), 'hurt': (84, Y(26)), 'down': (96, g - 13)}.get(pose, (90, Y(28)))
        nk = c.lump(z=5, tex=coat(1.1, 36, 8, 2.2)); nk.limb(PELT, (68, Y(42), 13), ((68 + hx) / 2, (Y(38) + hy) / 2 + 2, 12), (hx - 5, hy + 1, 9.6)); mane = c.lump(z=8, tex=coat(1.2, 60, 9, 2.4, 3), paint=lambda x, e: PALE if noise(x / 3, e / 7, 5) > .72 else None); mx, my = (70 + hx) / 2 - 5, (Y(42) + hy) / 2 + 2
        if not down:
            ux, uy = hx - 5 - 66, hy + 2 - Y(44); n_ = math.hypot(ux, uy); ux, uy = ux / n_, uy / n_                     # rows of locks from the shoulders up to the ears, falling back and down
            for i in range(6):
                for q in range(7): v = (q - 3) / 3; e = 8 + i * (n_ - 4) / 5; wide = 17 - i * 1.5; mane.tuft(PELT, 64 + ux * e - uy * v * wide, Y(44) + uy * e + ux * v * wide, 11 + 5 * _hash(q, i), 152 - v * 50 + 12 * _hash(i, q, 2), 4.6 - i * .2, z=i * 1.5 - abs(v) * 5)
            rf = c.lump(z=14, tex=coat(1.2, 84, 8, 2)); [rf.tuft(PALE, 76 + i * 2.6, Y(44) + abs(i - 2) * -1.4 + (hy - Y(28)) * .3, 15 - abs(i - 2) * 2, 104 - i * 9, 3.2) for i in range(5)]
        turn = {'roar': -46, 'ready': 10, 'strike': -6, 'hurt': -28, 'down': 8}.get(pose, 0); base = c.turn; o_, (hx, hy) = turned(c, hx, hy, turn); gape = {'roar': 9, 'strike': 10, 'hurt': 5, 'ready': 4}.get(pose, 1.6 if not down else .6)
        for d, z in ((5, 3), (-4, 16)): e = c.lump(z=z, tex=coat(.6, 80, 6, 2)); back = 6 if pose in ('ready', 'hurt', 'down', 'strike') else 0; e.slab(PELT, [(hx - 5 + d, hy - 5), (hx - 6 + d - back, hy - 21 + back * 1.1), (hx + 4 + d, hy - 8)], rise=3); c.lump(z=z + 2.4).slab(PINK if not cursed else VIOLET, [(hx - 3 + d, hy - 7), (hx - 4.6 + d - back * .8, hy - 16 + back), (hx + 1.6 + d, hy - 8.4)], rise=1)
        j = c.lump(z=11, tex=coat(.4, 0)); j.limb(PALE, (hx + 3, hy + 7, 5), (hx + 19, hy + 7.6 + gape, 2.7)); inside = c.lump(z=10.6); inside.limb(['3a0a18', '6a1428', 'a8304a', 'd8506a', 'f08a94', 'ffc0c0'], (hx + 5, hy + 5 + gape * .4, 1 + gape * .34), (hx + 18, hy + 5 + gape * .5, .6 + gape * .4)); [c.lump(z=17).limb(BONE, (hx + a, hy + 7 + gape * (a / 19) - .6, .9), (hx + a + .5, hy + 4 + gape * (a / 19) - .6, .35)) for a in (8, 12, 17)] if gape > 2 else None
        q = c.lump(z=14, tex=coat(.7, 24, 7, 2), paint=lambda x, e: PALE if e > hy + 3.4 else None); q.ball(PELT, hx, hy, 11, 9.6); q.limb(PELT, (hx + 5, hy + 1.6, 6.4), (hx + 14, hy + 3, 4.6), (hx + 20, hy + 3.4, 3.8)); q.tuft(PELT, hx - 6, hy + 5, 9, 150, 3.4); q.tuft(PELT, hx - 3, hy + 8, 8, 128, 3); [c.lump(z=20).limb(BONE, (hx + a, hy + 6.6, 1.1), (hx + a + .5, hy + 11 + (a > 15) * 1.4, .4)) for a in (9, 13, 18)]
        c.lump(z=21, gloss=1).ball(COAL, hx + 23, hy + 1.2, 2.6, 2.2); [c.lump(z=22 + i).limb(['5a1428', '8a2438', 'b84a50', 'd87870', 'f0a8a0', 'ffd8d0'], (hx + 1 + i * 3, hy - 9.4, .6), (hx + 5 + i * 3, hy + 1.4, .5)) for i in (0, 1) if not cursed and i == 0]
        glare(c, hx + 5, hy - 4, pose, eye, PELT[1])
        if cursed:                                                       # thorns grow out of it, and what it breathes is not air
            for d, z in ((4, 4), (-3, 17)): th = c.lump(z=z, tex=fur(.8, 70, 6, 2)); up = 0 if not down else 1; pts = [(hx - 3 + d, hy - 7, 2.6), (hx - 10 + d, hy - 18, 2.3), (hx - 8 + d, hy - 29 + up * 8, 1.6), (hx - 2 + d, hy - 37 + up * 12, .5)]; th.limb(HORN, *pts); [th.limb(HORN, (hx + a + d, hy + b_, 1.5), (hx + a2 + d, hy + b2, .4)) for a, b_, a2, b2 in ((-10, -18, -20, -24), (-8.4, -27, -16, -35), (-9, -22, 0, -27))]
        c.turn = base
        if cursed and not down:
            for x, v, n, t in ((30, 40, 13, -28), (40, 40, 16, -16), (51, 40, 15, -10), (61, 34, 17, -4)): c.lump(z=7, tex=fur(.6, 80, 5, 2)).limb(HORN, (x, Y(v + 4), 2.6), (x + math.sin(math.radians(t)) * n * .6 - 1, Y(v - n * .5), 1.7), (x + math.sin(math.radians(t)) * n - 4, Y(v - n), .4))
            [c.line([(x, Y(v)), (x + a, Y(v + 4)), (x + a - 2, Y(v + 8)), (x + a + 2, Y(v + 12))], 'd05aff', 1) for x, v, a in ((30, 46, 3), (48, 47, -3), (62, 44, 3))]; [c.lump(z=26, tex=fur(.5)).ball(GHOST, x, Y(v), r, r * .8) for x, v, r in ((44, 34, 2.4), (24, 30, 2), (58, 22, 1.8), (14, 10, 1.6))]; lamp(48, Y(48), 50, 'v')
        if not cursed and not down: c.line([(54, Y(44)), (60, Y(54))], PALE[4], 1); c.line([(58, Y(43)), (64, Y(53))], PALE[4], 1)
        if hurt: c.pose(0, 0, 0); stars(c, 112, 14, 2)
        if pose == 'strike': c.pose(0, 0, 0); ramp = FLASH if not cursed else ['7a1a8a', 'b02ab8', 'e84ae0', 'ff86f0', 'ffc4fa', 'ffffff']; [(arc(c, 96 + i * 10, Y(46), 52, 52, -42, 5, ramp, 60 + i), arc(c, 96 + i * 10, Y(46), 51, 34, -34, 2, ['ffffff'] * 6, 70)) for i in range(3)]; dust(c, 112, g - 2, 16, 1.4)
        if pose == 'roar': [arc(c, hx + 12, hy - 18, 14 + i * 8, 86, 14, 2.2, ['8ac8f0', 'a8dcfa', 'c4ecff', 'e0f8ff', 'ffffff', 'ffffff'] if not cursed else GHOST, 40) for i in range(3)]
        c.fire(); return m, g + 1
    DRAW[name] = draw


# ---- 4 the Skeleton Lord: black plate, a crowned helm and a sword as long as he is -------------------------------------------------
def skeleton_lord():
    fold = lambda x, v: .9 * math.sin(x * .55 + v * .05)
    def cape(c, X, Y, s, L, pose): L(-9, tex=fold).slab(CRIMSON, [(X(-8), Y(26)), (X(9), Y(26)), (X(15), Y(9)), (X(13), Y(2)), (X(9), Y(6)), (X(5), Y(.6)), (X(1), Y(5)), (X(-4), Y(0)), (X(-8), Y(4.6)), (X(-13), Y(1)), (X(-16), Y(8))], rise=3 * s)
    def plate(c, X, Y, s, L, pose):
        b_ = L(3); b_.ball(IRON, X(.4), Y(20), 8.4 * s, 6.4 * s); [L(6, soft=.3).ball(BONE, X(.8), Y(13.6 - i * 2.2), (6 - i * .9) * s, 1.05 * s) for i in range(2)]; L(6).slab(IRON, [(X(-7), Y(25)), (X(9), Y(25)), (X(9.4), Y(18)), (X(1), Y(13.6)), (X(-7.6), Y(18))], rise=3 * s); L(9).limb(GOLD, (X(-7.6), Y(18), .9 * s), (X(1), Y(13.8), .9 * s), (X(9.4), Y(18), .9 * s)); L(11, gloss=1.4).ball(SOUL, X(1), Y(20), 2.2 * s, 2.6 * s); L(10).limb(GOLD, (X(1), Y(24.6), .7 * s), (X(1), Y(17), .7 * s))
        k = L(5, tex=fold); k.slab(CRIMSON, [(X(-8), Y(10.6)), (X(8.6), Y(10.6)), (X(9), Y(4)), (X(5), Y(5.4)), (X(1), Y(1)), (X(-4), Y(5)), (X(-9), Y(3.6))], rise=2 * s); L(8).limb(IRON, (X(-8.6), Y(10.8), 1.6 * s), (X(9), Y(10.8), 1.6 * s)); L(11).ball(GOLD, X(1), Y(10.6), 2 * s, 1.8 * s)
        for a, z in ((-10.6, 17), (10.6, 1)): p_ = L(z); p_.ball(IRON, X(a), Y(24), 5.2 * s, 4 * s); p_.limb(GOLD, (X(a - 4.6), Y(21.6), .9 * s), (X(a), Y(20.4), .9 * s), (X(a + 4.6), Y(21.6), .9 * s), z=3 * s); [L(z + 2).limb(IRON, (X(a + d), Y(26.4), 1.4 * s), (X(a + d * 2.2), Y(31.4), .4 * s)) for d in (-2, .4, 2.4)]
    def skull(c, X, Y, s, L, pose, ha, he, H):
        gape = 2.4 if pose in ('roar', 'strike') else 1 if pose == 'hurt' else 0; j = L(12); j.ball(BONE, X(ha + 2), Y(he - 5.6 - gape), 5 * s, 2.6 * s); H = L(15, tex=lambda x, v: 1.1); H.ball(BONE, X(ha), Y(he), 8.9 * s, 7.7 * s); H.ball(BONE, X(ha + 1.6), Y(he - 2.6), 6.8 * s, 4.6 * s)
        for x, w in ((ha - 3.4, 4.2), (ha + 4, 3.6)): q = L(26); q.ball([INK] * 6, X(x), Y(he - .2), w * .62 * s, 2.7 * s, rz=.5)
        for x in (ha - 3.2, ha + 4):
            if alive(pose): L(29, gloss=1).ball(SOUL, X(x + .2), Y(he - .4), 1.4 * s, 1.3 * s); lamp(X(x), Y(he), 26, 'g')
            elif pose != 'soul': look(c, X(x - 1), Y(he + 1), pose, s * .8)
        L(26).ball([INK] * 6, X(ha + 1.2), Y(he - 3.6), .9 * s, 1.1 * s, rz=.4); [c.mark(round(X(ha - 2.6 + i * 1.9)), round(Y(he - 5.2 - gape * .3)), '5c4650', max(1, round(.5 * s)), round((1.8 + gape * .7) * s)) for i in range(6)]
        hm = L(16); hm.slab(IRON, [(X(ha + a / s), Y(he + 1.6 + e / s)) for a, e in ((x, -y) for x, y in E_top(0, 0, 9.4 * s, 8.4 * s))], rise=4 * s); hm.slab(IRON, [(X(ha - 9.4), Y(he + 2)), (X(ha - 6.4), Y(he + 2)), (X(ha - 6), Y(he - 6)), (X(ha - 9), Y(he - 4.4))], rise=2 * s); q = L(20); q.limb(GOLD, (X(ha - 9), Y(he + 2.4), 1.2 * s), (X(ha + .6), Y(he + 3.4), 1.2 * s), (X(ha + 9), Y(he + 2.4), 1.2 * s)); [q.slab(GOLD, [(X(ha + a - 1.7), Y(he + 3)), (X(ha + a * 1.16), Y(he + 9 + (a == 0) * 3.4)), (X(ha + a + 1.7), Y(he + 3))], rise=1.4 * s) for a in (-7, -3.6, 0, 3.8, 7.4)]; L(23, gloss=1.4).ball(CRIMSON, X(ha + .4), Y(he + 4.2), 1.5 * s, 1.6 * s); [L(14 if d < 0 else 9).limb(HORN, (X(ha + d * 8.6), Y(he + 5), 1.9 * s), (X(ha + d * 14), Y(he + 8), 1.6 * s), (X(ha + d * 14.6), Y(he + 15), .5 * s)) for d in (-1, 1)]
    def sword(c, x, y, s, L, a):
        old, (x, y) = turned(c, x, y, a + 12); L(6, tex=lambda u, v: .9 if u < x - .2 * s else -.8).slab(STEEL, [(x - 2 * s, y - 4 * s), (x + 2 * s, y - 4 * s), (x + 2.4 * s, y - 26 * s), (x, y - 32 * s), (x - 2.4 * s, y - 26 * s)], rise=1.6 * s); L(9, gloss=1).limb(SOUL, (x, y - 6 * s, .5 * s), (x, y - 24 * s, .5 * s)); q = L(8); q.limb(GOLD, (x - 5.4 * s, y - 2.4 * s, 1.2 * s), (x, y - 3.6 * s, 1.5 * s), (x + 5.4 * s, y - 2.4 * s, 1.2 * s)); q.limb(LEATHER, (x, y - 2 * s, 1.1 * s), (x, y + 6 * s, 1.1 * s)); q.ball(CRIMSON, x, y + 7 * s, 1.7 * s, 1.7 * s); c.turn = old
    monsters.brute('boss_SKELETON_LORD', 1.72, BONE, (.8, 32.6, 9, 7.8), (7, 7.6, 18), 11, 1.9, plate, skull, sword, cape, boots=IRON, room=6)


# ---- 5 the Orc Warlord: iron from neck to knee, a banner on his back and an axe with two blades --------------------------------------
def warlord():
    ORC = ['1c241e', '38482a', '5e7432', '8c9e3e', 'bcc45a', 'eaea98']
    def banner(c, X, Y, s, L, pose):
        L(-12).limb(WOOD, (X(-7), Y(12), 1.1 * s), (X(-11), Y(47), 1 * s)); L(-11).limb(GOLD, (X(-11), Y(47), 1.3 * s), (X(-11.2), Y(50), .3 * s)); L(-11).limb(WOOD, (X(-19), Y(44.6), .8 * s), (X(-4.4), Y(46.6), .8 * s)); sway = {'roar': 2, 'strike': -3, 'ready': 1}.get(pose, 0); L(-10, tex=lambda x, v: .9 * math.sin(x * .5)).slab(CRIMSON, [(X(-18.6), Y(44.4)), (X(-5), Y(46)), (X(-6 + sway * .3), Y(31)), (X(-9.4 + sway), Y(34)), (X(-12.6 + sway), Y(28)), (X(-16 + sway), Y(33)), (X(-20 + sway), Y(29.6))], rise=2 * s); q = L(-7); q.ball(BONE, X(-12.2), Y(40.4), 2.9 * s, 2.6 * s); q.ball(BONE, X(-12), Y(38.2), 1.9 * s, 1.4 * s); [c.mark(round(X(-13.4 + a)), round(Y(41)), INK, max(1, round(s * .8)), max(1, round(s))) for a in (0, 1.9)]
    def armour(c, X, Y, s, L, pose):
        L(5).slab(IRON, [(X(-9.4), Y(25)), (X(10), Y(25)), (X(11), Y(16)), (X(6), Y(11.6)), (X(-5.6), Y(11.6)), (X(-10.6), Y(16))], rise=3.4 * s); L(9).limb(GOLD, (X(-9.6), Y(20.6), .8 * s), (X(.6), Y(18.4), .8 * s), (X(10.6), Y(20.6), .8 * s)); [L(9).ball(GOLD, X(a), Y(14.6), .8 * s, .8 * s) for a in (-6, -2, 2.6, 6.6)]
        for i, (a, n) in enumerate(((-8.4, 6), (-3, 7.6), (2.6, 7.8), (8, 6))): L(6 + (i % 2)).slab(IRON, [(X(a - 3), Y(10.4)), (X(a + 3), Y(10.4)), (X(a + 2.4), Y(10.4 - n)), (X(a), Y(8.6 - n)), (X(a - 2.4), Y(10.4 - n))], rise=1.8 * s)
        L(10).limb(LEATHER, (X(-10), Y(10.8), 1.7 * s), (X(10.4), Y(10.8), 1.7 * s)); q = L(13); q.ball(GOLD, X(1), Y(10.6), 2.9 * s, 2.7 * s); c.mark(round(X(0)), round(Y(11.4)), '5c1024', round(1.8 * s), round(1.4 * s))
        for a, z in ((-12, 18), (12, 2)): p_ = L(z); p_.ball(IRON, X(a), Y(24.6), 6.4 * s, 5 * s); p_.limb(GOLD, (X(a - 5.6), Y(21.8), 1 * s), (X(a), Y(20.2), 1 * s), (X(a + 5.6), Y(21.8), 1 * s), z=3.6 * s); [L(z + 3).limb(BONE, (X(a + d), Y(27.6), 1.6 * s), (X(a + d * 1.9), Y(34.6), .5 * s)) for d in (-3.4, .4, 3.8)]
    def face(c, X, Y, s, L, pose, ha, he, H):
        H.ball(ORC, X(ha + 1.8), Y(he - 3.8), 8.4 * s, 5 * s); ears(L, X, Y, s, ORC, ha, he, 7.8, 7, 2.6, 2 if pose in ('hurt', 'down') else 0); k = L(17, tex=fur(1, 80, 6, 1.4)); [k.tuft(CRIMSON, X(ha + 1.6 - i * 1.6), Y(he + 6.4 - i * .4), (11 + i * 1.4) * s, -112 - i * 15, 2.3 * s) for i in range(6)]; L(20).ball(GOLD, X(ha - .6), Y(he + 7.4), 2.4 * s, 1.3 * s); L(18).limb(IRON, (X(ha - 7.6), Y(he + 4.4), 1.3 * s), (X(ha + .8), Y(he + 5.4), 1.4 * s), (X(ha + 8), Y(he + 4.4), 1.3 * s))
        n = L(22); n.ball(ORC, X(ha + 3.6), Y(he - .8), 2.6 * s, 1.9 * s); n.limb(GOLD, (X(ha + 2.6), Y(he - 3), .5 * s), (X(ha + 3.6), Y(he - 3.8), .5 * s), (X(ha + 4.6), Y(he - 3), .5 * s)); [c.mark(round(X(ha + a)), round(Y(he - 1.4)), 'c83c3c', max(1, round(1.2 * s)), round(3.6 * s)) for a in (-5.4, -3)]; look(c, X(ha - 2.8), Y(he + 2.6), pose, s, 'ff5a2a', brow='1c241e'); look(c, X(ha + 5), Y(he + 2.6), pose, s, 'ff5a2a', True, brow='1c241e'); mouth(c, L, X, Y, s, pose, ha - 2.4, he - 4.6, 9.6, 5)
    def twin(c, x, y, s, L, a):
        old, (x, y) = turned(c, x, y, a + 10); L(3).limb(WOOD, (x, y + 12 * s, 1.3 * s), (x, y - 22 * s, 1.4 * s)); [L(4).limb(LEATHER, (x - 1.2 * s, y - v * s, .8 * s), (x + 1.2 * s, y - (v + 1) * s, .8 * s)) for v in (-6, -3, 3, 6)]
        for d in (-1, 1): q = L(6, tex=lambda u, v, d=d: .8 if abs(u - x) > 7.4 * s else -.3); q.slab(STEEL, [(x + d * 1.2 * s, y - 20 * s), (x + d * 6 * s, y - 25.4 * s), (x + d * 10 * s, y - 23 * s), (x + d * 11.4 * s, y - 16 * s), (x + d * 10 * s, y - 9 * s), (x + d * 6 * s, y - 6.6 * s), (x + d * 1.2 * s, y - 12 * s)], rise=2.2 * s)
        L(9).ball(GOLD, x, y - 16 * s, 2.7 * s, 3.4 * s); L(12, gloss=1.4).ball(CRIMSON, x, y - 16 * s, 1.3 * s, 1.6 * s); L(5).limb(STEEL, (x, y - 22 * s, 1.5 * s), (x, y - 28 * s, .3 * s)); c.turn = old
    monsters.brute('boss_ORC_WARLORD', 1.72, ORC, (1.8, 30, 8.4, 7.2), (10.6, 9, 17.6), 9, 3.5, armour, face, twin, banner, iris='ff5a2a', boots=IRON, tex=fur(.25, 30, 7, 4), room=5)


# ---- 6 the Elder Elemental: old crystal around a burning heart, with fire, frost and leaf turning about it --------------------------
def elder():
    ICE = ['163a80', '2660b8', '3a94e0', '66c6f8', 'b0f0ff', 'ffffff']; DEEP = ['1a1c5a', '2c3490', '4456c4', '6a86e8', '9cbcfc', 'dcecff']; EMBER = ['8a2410', 'd0481c', 'f88a2c', 'ffc04a', 'ffec9a', 'ffffff']; LEAF = ['14502c', '24883a', '4cc04a', '92e868', 'd4ffa4', 'ffffff']
    def gem(c, x, y, w, h, z=0, a=0, ramp=ICE):
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a)); R_ = lambda u, v: (x + u * ca - v * sa, y + u * sa + v * ca); q = [R_(0, -h), R_(w, -h * .4), R_(w * .82, h * .5), R_(0, h), R_(-w * .82, h * .5), R_(-w, -h * .4)]; mid = R_(-w * .12, -h * .26)
        for i in range(6): c.lump(z=z, tex=(lambda t: lambda u, v: t + (noise(u / 3, v / 5, 2) - .5) * .7)((.9, -.9, -1.5, -.7, .5, 1.5)[i])).slab(ramp, [q[i], q[(i + 1) % 6], mid], rise=.8)
    def draw(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = int(pose) if pose.isdigit() else 0; w, h = (128, 62) if down else (166, 118) if pose == 'strike' else (136, 124) if pose in ACTS else (124, 112); c = Clay(w, h); g = h - 4; m = 62; k = (0, 1.6, 2.6, .8)[f]; Y = lambda v: g - 106 + v + k; shade(m, g, 26 if not down else 46, 4)
        if down:
            for i, (x, y, a, b_, t) in enumerate(((16, 44, 7, 14, 74), (30, 40, 9, 16, -58), (52, 40, 11, 19, 32), (76, 42, 10, 16, 64), (96, 45, 8, 13, -78), (112, 49, 5, 8, 86), (40, 50, 5, 9, 88), (66, 50, 6, 10, -84), (6, 52, 3, 6, 40))): gem(c, x, g - 58 + y, a, b_, i % 4 * 3, t, DEEP if i % 3 == 0 else ICE)
            _look(c, 46, g - 24, pose, 2); _look(c, 57, g - 23, pose, 2, far=True); c.fire(); return m, g + 1
        lean = {'hurt': -10, 'ready': -7, 'strike': 9, 'roar': -3}.get(pose, 0); c.pose(lean, m, Y(96)); burst = {'roar': 1.2, 'hurt': 1.12}.get(pose, 1)
        for x, y, a, b_, t, rm in ((0, 13, 6.4, 15, 0, ICE), (-13, 18, 5.4, 13, -22, DEEP), (13, 18, 5.4, 13, 22, DEEP), (-24, 28, 4.4, 11, -44, ICE), (24, 28, 4.4, 11, 44, ICE)): gem(c, m + x * burst, Y(y) - (burst - 1) * 24, a, b_, -6 + (x == 0) * 3, t, rm)
        for x, y, a, b_, t, rm in ((-17, 76, 6, 14, 14, DEEP), (17, 76, 6, 14, -14, DEEP), (0, 82, 8, 19, 0, ICE), (-9, 82, 5, 13, 8, ICE), (9, 82, 5, 13, -8, ICE)): gem(c, m + x, Y(y), a, b_, -2 + (x == 0) * 4, t, rm)
        gem(c, m, Y(52), 25, 31, 0, 0); gem(c, m - 17, Y(57), 9, 17, 9, 14, DEEP); gem(c, m + 18, Y(57), 8.6, 16, 9, -14, DEEP); gem(c, m, Y(68), 11, 15, 12)
        for d, z in ((1, -4), (-1, 15)):                               # shoulders and loose hands
            gem(c, m + d * 29, Y(44), 9, 13, z + 2, d * 24, DEEP); hx, hy = {'roar': (d * 48, 24), 'ready': (d * 40, 16), 'strike': (62 if d > 0 else 50, 60 if d > 0 else 76), 'hurt': (d * 50, 38)}.get(pose, (d * (43 + f % 2), 68 + d * (f % 2) * 2)); hx += m; hy = Y(hy); [gem(c, hx + a * d, hy + e, a2, e2, z + 8 + i, t * d, ICE if i else DEEP) for i, (a, e, a2, e2, t) in enumerate(((0, 0, 7.6, 9, 10), (5.4, 7, 2.8, 6.6, -20), (0, 10, 2.8, 7, 0), (-5.4, 7, 2.6, 6, 20)))]
        ht = c.lump(z=31, gloss=1.6); ht.ball(EMBER, m, Y(70), 4.8, 5.8); lamp(m, Y(68), 60, 'f')
        fx, fy = m, Y(45); fc = c.lump(z=17); fc.slab(['0e2050', '16306c', '1e4488', '2c5ca8', '3c74c0', '4c8cd4'], [(fx - 16, fy - 7), (fx, fy - 11), (fx + 16, fy - 7), (fx + 13, fy + 8), (fx, fy + 15), (fx - 13, fy + 8)], rise=2)
        if alive(pose): look(c, fx - 10, fy - 4, pose, 2.4, 'fff0a0', brow='0e2050'); look(c, fx + 5, fy - 4, pose, 2.4, 'fff0a0', True, brow='0e2050')
        else: _look(c, fx - 9, fy - 3, pose, 2); _look(c, fx + 5, fy - 3, pose, 2, far=True)
        for i, a in enumerate((-9, -4.6, 0, 4.6, 9)): gem(c, fx + a, fy + 17 - abs(a) * .3 + (3 if pose in ('roar', 'strike') else 0), 2.8, 9 - abs(a) * .4, 22, a * -1.4, ICE if i % 2 else DEEP)          # a beard of crystal
        if pose in ('roar', 'strike'): p, q = c.turn(fx - 7, fy + 7), c.turn(fx + 7, fy + 7); (jaw(c, p, q, (0, 7), True, 4, '66c6f8') if c.k > 1 else c.mark(round(fx - 6), round(fy + 6), '0a1434', 12, 5))
        c.turn = Turn()
        if not soul:
            for i, rm in enumerate((EMBER, LEAF, ['5a7ae0', '86a8f8', 'b0d0ff', 'd4eaff', 'f0faff', 'ffffff'])): t = math.radians(i * 120 + {'1': 14, '2': 28, '3': 42, 'roar': 60, 'ready': 80, 'strike': 100}.get(pose, 0) - 60); x, y = m + math.cos(t) * 52, Y(50) + math.sin(t) * 17; z = 40 if math.sin(t) > 0 else -14; q = c.lump(z=z, gloss=1.4); q.ball(rm, x, y, 4.6, 4.6); [q.ball(rm, m + math.cos(t - j * .13) * 52, Y(50) + math.sin(t - j * .13) * 17, 3.6 - j * .7, 3.2 - j * .7) for j in range(1, 5)]; lamp(x, y, 34, 'fgc'[i])
        if hurt: stars(c, 108, 14, 2); [gem(c, x, y, 2.4, 4, 30, t) for x, y, t in ((10, 20, 30), (18, 8, 70), (112, 40, 20))]
        if pose == 'strike': hit = m + 80; dust(c, hit, g - 3, 20, 1.6); [gem(c, hit + a, g - n * .7, n * .24, n, 44 + i, t, ICE if i % 2 else DEEP) for i, (a, n, t) in enumerate(((-20, 12, -20), (-9, 22, -9), (3, 28, 2), (14, 20, 12), (23, 11, 24)))]; lamp(hit, g - 14, 110, 'c')
        c.fire(); lamp(m, Y(44), 80, 'c'); return m, g + 1
    DRAW['boss_ELDER_ELEMENTAL'] = draw


# ---- 7 the Lich: a dead king in a mage's robe, his staff alight with what he took -------------------------------------------------
def lich():
    ROBE = ['0e1030', '1c2256', '303a84', '4c5cae', '7c90d4', 'c0d0f4']; TRIM = GOLD
    def draw(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = int(pose) if pose.isdigit() else 0; w, h = (128, 60) if down else (166, 126) if pose == 'strike' else (124, 132) if pose in ACTS else (112, 116); c = Clay(w, h); g = h - 4; m = 50 if not down else 60; k = (0, 1.6, 2.4, .6)[f]; Y = lambda v: g - 106 + v + k; shade(m, g, 24 if not down else 46, 4); fold = lambda x, v: 1.1 * math.sin((x - m) * .46 + v * .03)
        if down:
            b_ = c.lump(tex=lambda x, v: math.sin(x * .3)); b_.ball(ROBE, 48, g - 8, 38, 9); b_.ball(ROBE, 70, g - 11, 22, 11); b_.ball(ROBE, 20, g - 6, 15, 6); c.lump(z=6).limb(TRIM, (12, g - 3, 1.2), (56, g - 2, 1.2), (88, g - 5, 1.2)); q = c.lump(z=16); q.ball(BONE, 94, g - 10, 10, 9); q.ball(BONE, 102, g - 5, 6, 4.4); _look(c, 89, g - 13, pose, 2); _look(c, 98, g - 12, pose, 2, far=True); cr = c.lump(z=18); cr.slab(TRIM, [(108, g - 2), (112, g - 16), (117, g - 9), (122, g - 15), (122, g - 2)], rise=2); c.lump(z=20).limb(WOOD, (6, g - 2, 1.6), (60, g - 4, 1.6)); c.fire(); return m, g + 1
        lean = {'hurt': -11, 'ready': -6, 'strike': 10, 'roar': -3}.get(pose, 0); c.pose(lean, m, Y(94))
        hem = [(m + 27 - i * 5.4, g - (6 if (i + f) % 2 else 0) - k * .4) for i in range(11)]; back = c.lump(z=-10, tex=fold); back.slab(NIGHT, [(m - 14, Y(36)), (m + 14, Y(36)), (m + 27, Y(76)), (m + 31, g - 3), (m + 18, g - 7), (m, g - 2), (m - 18, g - 7), (m - 32, g - 3), (m - 28, Y(76))], rise=5)
        t = c.lump(tex=fold); t.slab(ROBE, [(m - 12, Y(40)), (m + 13, Y(40)), (m + 16, Y(66)), (m + 27, g - 5), *hem, (m - 27, g - 5), (m - 16, Y(66))], rise=9); t.ball(ROBE, m, Y(48), 14, 11); t.ball(ROBE, m, Y(92), 20, 12); st = c.lump(z=13, tex=fold); st.slab(CRIMSON, [(m - 4, Y(46)), (m + 7, Y(46)), (m + 8.6, g - 8), (m + 2, g - 3), (m - 6, g - 8)], rise=2.4); [c.lump(z=15).limb(TRIM, (m + a, Y(46), .9), (m + b_, g - 8, .9)) for a, b_ in ((-4.4, -6.4), (7.4, 9))]; [c.lump(z=17, gloss=1).ball(SOUL, m + 1.6, Y(v), 1.8, 2) for v in (62, 74, 86)]; belt = c.lump(z=17); belt.limb(TRIM, (m - 14, Y(57), 1.7), (m + 1, Y(59.6), 1.9), (m + 15, Y(57), 1.7)); c.lump(z=20).ball(BONE, m + 1.4, Y(59.4), 3.2, 3)
        near = {'roar': (-33, 34), 'ready': (-25, 42), 'strike': (-22, 66), 'hurt': (-31, 40)}.get(pose, (-25 - f % 2, 66)); fr = {'roar': (33, 40), 'ready': (26, 30), 'strike': (40, 50), 'hurt': (32, 48)}.get(pose, (29, 58))
        def sleeve(z, d, end): x, y = m + end[0], Y(end[1]); q = c.lump(z=z, tex=fold); q.limb(ROBE, (m + d * 12, Y(45), 6.4), ((m + d * 12 + x) / 2 + d * 3, (Y(45) + y) / 2 + 3, 6.6), (x - d * 3, y, 7.6)); q.limb(TRIM, (x - d * 1 - 3, y - 7, 1.1), (x + d * 1 + 1, y + 7.4, 1.1), z=5); n = c.lump(z=z + 6); n.ball(BONE, x + d * 3, y, 3.6, 3.2); [n.limb(BONE, (x + d * 4, y - 2 + i * 2, 1.1), (x + d * 9, y - 3.4 + i * 3.2, .6)) for i in range(3)]; return x + d * 3, y
        sx, sy = sleeve(-3, 1, fr)
        if not soul:                                                    # the staff stands on the ground, or points at you
            tilt = {'strike': 62, 'ready': -16, 'hurt': 14, 'roar': 6}.get(pose, 3); old, (x, y) = turned(c, sx + 3, sy, tilt); foot = 40 if pose != 'strike' else 26; c.lump(z=1, tex=fur(.8, 88, 7, 1.8)).limb(WOOD, (x, y + foot, 1.5), (x, y - 26, 1.8)); q = c.lump(z=3); [q.limb(TRIM, (x, y - 25, 1.6), (x + d * 7, y - 31, 1.6), (x + d * 6.4, y - 40, 1), (x + d * 2, y - 44, .5)) for d in (-1, 1)]; flame(c, x, y - 34, 4.6 if pose not in ('ready', 'strike') else 6.4, SOUL, 7, .1 * f % 2); fx, fy = c.turn(x, y - 35); c.turn = old; lamp(fx, fy, 70, 'g')
        sleeve(14, -1, near)
        cl = c.lump(z=6, tex=fur(.4, 80, 6, 2)); [cl.slab(ROBE, [(m + d * 3, Y(43)), (m + d * 15, Y(41)), (m + d * 23, Y(19)), (m + d * 12, Y(27))], rise=3) for d in (-1, 1)]; [c.lump(z=9).limb(TRIM, (m + d * 15, Y(41), 1), (m + d * 23, Y(19), 1), (m + d * 12, Y(27), 1)) for d in (-1, 1)]
        for d, z in ((-1, 18), (1, 3)): p_ = c.lump(z=z); p_.ball(BONE, m + d * 17, Y(41), 6, 5); [c.mark(round(m + d * 17 - 3 + i * 4), round(Y(40)), INK, 2, 3) for i in (0, 1)]; [c.lump(z=z + 1).limb(HORN, (m + d * (18 + i * 3), Y(37), 1.6), (m + d * (22 + i * 5), Y(29 + i * 3), .4)) for i in (0, 1)]
        hx, hy = m + 2, Y(27); gape = 4 if pose in ('roar', 'strike') else 2 if hurt else 0; j = c.lump(z=16); j.ball(BONE, hx + 2, hy + 9 + gape, 6.6, 4); q = c.lump(z=18, tex=lambda x, v: 1.1); q.ball(BONE, hx, hy, 11.4, 10); q.ball(BONE, hx + 2, hy + 6, 8.6, 5)
        for x, r in ((hx - 5, 3.5), (hx + 6, 3)): c.lump(z=31).ball([INK] * 6, x, hy + 1, r, 3.9, rz=.6)
        for x in (hx - 4.6, hx + 6.4): (c.lump(z=34, gloss=1).ball(SOUL, x, hy + 1.4, 2, 1.9), lamp(x, hy + 1, 30, 'g')) if alive(pose) else _look(c, x - 3, hy - 2, pose, 2) if not soul else None
        c.lump(z=31).ball([INK] * 6, hx + 1.6, hy + 6, 1.3, 1.8, rz=.4); [c.mark(round(hx - 4 + i * 2.6), round(hy + 9 + gape * .3), '5c4650', 1, round(3 + gape)) for i in range(6)]; bd = c.lump(z=15, tex=fur(1, 86, 7, 1.6)); [bd.tuft(SNOW, hx + a, hy + 11 + gape, 13 - abs(a) * .9, 92 - a * 2, 2.2) for a in (-5, -2, 1, 4, 7)]
        q = c.lump(z=27, tex=lambda x, v: .4 * math.sin(x)); q.slab(TRIM, [(hx - 11, hy - 4), (hx - 14, hy - 17), (hx - 7, hy - 11), (hx - 4, hy - 22), (hx + 1, hy - 12), (hx + 6, hy - 22), (hx + 8, hy - 11), (hx + 15, hy - 17), (hx + 11, hy - 4)], rise=2.2); q.limb(TRIM, (hx - 11, hy - 5, 1.8), (hx, hy - 3.6, 1.8), (hx + 11, hy - 5, 1.8), z=2); [c.lump(z=33, gloss=1.4).ball(SOUL, hx + a, hy - 5 + (a == 0), 1.8, 1.8) for a in (-6.4, 0, 6.4)]
        c.turn = Turn()
        if not soul and not hurt: bx, by = m - 38, Y(74 + math.sin(f * 1.6) * 2) if pose not in ('roar', 'ready') else Y(58); bk = c.lump(z=22); bk.slab(CRIMSON, [(bx - 13, by - 3), (bx, by), (bx + 13, by - 3), (bx + 13, by + 7), (bx, by + 10), (bx - 13, by + 7)], rise=1.6); [c.lump(z=24).slab(['8a7a5a', 'b8a880', 'dccca0', 'f4e8c4', 'fffbe6', 'ffffff'], [(bx, by - 1), (bx + d * 6, by - 5), (bx + d * 12, by - 4), (bx + d * 12, by + 4), (bx + d * 6, by + 3), (bx, by + 7)], rise=1) for d in (-1, 1)]; [c.dots.append((round(bx + a), round(by + e), '5a5a90', 5, 1)) for a in (-9, 3) for e in (-1, 1, 3)]; flame(c, bx, by - 14, 3.4, SOUL, 26); lamp(bx, by - 14, 44, 'g')        # an open book hangs beside him
        if hurt: stars(c, 98, 14, 2)
        if pose == 'roar': [flame(c, m + a, Y(e), 3.4, SOUL, 34, seed=a) for a, e in ((-46, 26), (52, 22), (-40, 6), (44, 2))]
        if pose == 'strike': x, y = m + 78, Y(70); [flame(c, x + a, y + e, r, SOUL, 44 + a * .1, .5) for a, e, r in ((0, 0, 11), (16, 6, 7), (-14, 6, 6), (22, -10, 4))]; lamp(x, y, 120, 'g')
        c.fire(); return m, g + 1
    DRAW['boss_LICH'] = draw


# ---- 9 the Phantom Knight: armour that walks with nobody in it ----------------------------------------------------------------------
def phantom_knight():
    PLATE = ['14142c', '2a2c54', '4a4e84', '7a82b4', 'b4bede', 'f4f8ff']; fold = lambda x, v: 1.0 * math.sin(x * .5 + v * .06)
    def cape(c, X, Y, s, L, pose):
        L(-10, tex=fold).slab(VIOLET, [(X(-8), Y(27)), (X(9), Y(27)), (X(13), Y(12)), (X(18), Y(4)), (X(12), Y(6)), (X(8), Y(.4)), (X(3), Y(5)), (X(-3), Y(-.6)), (X(-8), Y(4)), (X(-15), Y(1)), (X(-13), Y(6)), (X(-20), Y(6)), (X(-14), Y(14))], rise=3 * s); [L(-3, tex=fur(.6, 80, 6, 3)).ball(GHOST, X(a), Y(e), r * s, r * .7 * s) for a, e, r in ((-9, 2.4, 3.4), (-3, 1.6, 3.6), (4, 2.2, 3.8), (10, 2, 3))]
    def mail(c, X, Y, s, L, pose):
        b_ = L(3); b_.ball(PLATE, X(.4), Y(19.6), 8.8 * s, 7 * s); L(6).slab(PLATE, [(X(-7.6), Y(25.6)), (X(9), Y(25.6)), (X(9.6), Y(17)), (X(1), Y(12.4)), (X(-8), Y(17))], rise=3.2 * s); L(10).limb(GOLD, (X(1), Y(25), .7 * s), (X(1), Y(13), .7 * s)); L(10).limb(GOLD, (X(-7.4), Y(20), .7 * s), (X(1), Y(17.6), .7 * s), (X(9.2), Y(20), .7 * s)); L(13, gloss=1.4).ball(GHOST, X(1), Y(18.6), 2.3 * s, 2.7 * s); lamp(X(1), Y(18.6), 40, 'v')
        k = L(7, tex=fold); k.slab(VIOLET, [(X(-9), Y(11.6)), (X(9.4), Y(11.6)), (X(11), Y(4)), (X(12), Y(-.6)), (X(8), Y(2.4)), (X(5), Y(-1)), (X(1), Y(2.6)), (X(-3), Y(-1)), (X(-7), Y(2)), (X(-11), Y(-.6)), (X(-10.4), Y(4))], rise=3 * s); [L(9 + i % 2).slab(PLATE, [(X(a - 2.8), Y(12)), (X(a + 2.8), Y(12)), (X(a + 2.2), Y(5.6)), (X(a), Y(3.8)), (X(a - 2.2), Y(5.6))], rise=1.6 * s) for i, a in enumerate((-7, -1.6, 3.6, 8.4))]; L(13).limb(GOLD, (X(-9), Y(11.8), 1.1 * s), (X(9.6), Y(11.8), 1.1 * s))
        for a, z in ((-11, 18), (11, 1)): p_ = L(z); p_.ball(PLATE, X(a), Y(24.4), 5.8 * s, 4.6 * s); p_.limb(GOLD, (X(a - 5), Y(22), .9 * s), (X(a), Y(20.4), .9 * s), (X(a + 5), Y(22), .9 * s), z=3.4 * s); d = -1 if a < 0 else 1; L(z + 1).slab(PLATE, [(X(a - 3), Y(26.6)), (X(a + d * 7), Y(33.6)), (X(a + 3), Y(27))], rise=1.6 * s)
    def helm(c, X, Y, s, L, pose, ha, he, H):
        H.ball(PLATE, X(ha + 1), Y(he - 3.4), 7.4 * s, 5.4 * s); h_ = L(16); h_.ball(PLATE, X(ha), Y(he + .6), 8.4 * s, 8 * s); h_.slab(PLATE, [(X(ha - 6.6), Y(he - 2)), (X(ha + 9), Y(he - 1)), (X(ha + 5.4), Y(he - 9.4)), (X(ha + 1), Y(he - 11)), (X(ha - 4.6), Y(he - 8))], rise=2.4 * s, z=3 * s); v_ = L(27); v_.slab([INK] * 6, [(X(ha - 5), Y(he + 2.4)), (X(ha + 8.4), Y(he + 2)), (X(ha + 8), Y(he - 1)), (X(ha + 3.4), Y(he - 1.6)), (X(ha + 2.6), Y(he - 7.4)), (X(ha + 1), Y(he - 7.4)), (X(ha + .6), Y(he - 1.6)), (X(ha - 4.6), Y(he - .8))], rise=.6 * s)
        for x, r in ((ha - 2.2, 1.7), (ha + 5.2, 1.4)):
            if alive(pose): L(31, gloss=1).ball(GHOST, X(x), Y(he + .6), r * 1.15 * s, 1.2 * s); lamp(X(x), Y(he + .5), 30, 'v')
            elif pose != 'soul': c.mark(round(X(x - 1)), round(Y(he + .6)), '7e52cc', round(2 * s), max(1, round(.6 * s)))
        L(25).limb(GOLD, (X(ha - 7.6), Y(he + 3.6), 1 * s), (X(ha + 1), Y(he + 4.6), 1 * s), (X(ha + 9), Y(he + 3.4), 1 * s)); [L(14 if d < 0 else 9).slab(PLATE, [(X(ha + d * 7), Y(he + 6)), (X(ha + d * 15), Y(he + 15)), (X(ha + d * 13), Y(he + 8)), (X(ha + d * 14), Y(he + 4)), (X(ha + d * 8), Y(he + 1))], rise=1.8 * s) for d in (-1, 1)]
        if pose != 'soul': p_ = L(13, tex=fur(.9, 100, 7, 2.4)); sway = {'strike': -4, 'hurt': 3, '1': 1, '3': -1}.get(pose, 0); p_.limb(GHOST, (X(ha + 1), Y(he + 8), 2.8 * s), (X(ha - 1 + sway * .4), Y(he + 14), 3.4 * s), (X(ha - 7 + sway), Y(he + 18), 2.8 * s), (X(ha - 14 + sway), Y(he + 17), 1.6 * s), (X(ha - 19 + sway), Y(he + 13), .3 * s)); p_.limb(GHOST, (X(ha), Y(he + 9), 2 * s), (X(ha + 1 + sway * .5), Y(he + 18), 1.6 * s), (X(ha - 2 + sway), Y(he + 23), .3 * s)); lamp(X(ha - 3), Y(he + 15), 56, 'v')
    def lance(c, x, y, s, L, a):
        old, (x, y) = turned(c, x, y, a + 12); L(4).limb(PLATE, (x, y + 13 * s, 1 * s), (x, y - 4 * s, 1.4 * s)); q = L(6, tex=lambda u, v: .9 if u < x - .3 * s else -.7); q.slab(PLATE, [(x - 3.4 * s, y - 5 * s), (x + 3.4 * s, y - 5 * s), (x + 4 * s, y - 14 * s), (x + 1.8 * s, y - 18 * s), (x + 3 * s, y - 24 * s), (x, y - 36 * s), (x - 3 * s, y - 24 * s), (x - 1.8 * s, y - 18 * s), (x - 4 * s, y - 14 * s)], rise=1.8 * s); L(9, gloss=1).limb(GHOST, (x, y - 7 * s, .7 * s), (x, y - 30 * s, .4 * s)); g_ = L(10); g_.limb(GOLD, (x - 6 * s, y - 5 * s, .8 * s), (x, y - 3.4 * s, 1.6 * s), (x + 6 * s, y - 5 * s, .8 * s)); g_.ball(GHOST, x, y - 4 * s, 1.6 * s, 1.6 * s, z=2 * s); lx, ly = c.turn(x, y - 20 * s); c.turn = old; lamp(lx, ly, 50, 'v')
    monsters.brute('boss_PHANTOM_KNIGHT', 1.84, PLATE, (.8, 33, 7.4, 7), (7.6, 8, 18.6), 9, 2.8, mail, helm, lance, cape, boots=PLATE, room=16)


# ---- 10 the Abyss Lord: what waits at the bottom, before an eclipse of its own --------------------------------------------------------
def abyss_lord():
    SHELL = ['0c0814', '1c1226', '34203c', '563454', '86546e', 'c88c94']; FLESH = ['1a0a24', '361444', '5a2468', '863c88', 'b868ac', 'e8a8cc']; RIM = ['6a0c1c', 'b41c24', 'f0482a', 'ff8a3c', 'ffcc6a', 'fff4c0']
    def draw(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = int(pose) if pose.isdigit() else 0; w, h = (158, 70) if down else (200, 138) if pose == 'strike' else (168, 156) if pose in ACTS else (152, 142); c = Clay(w, h); g = h - 4; m = 76; k = (0, 1.4, 2.4, .8)[f]; Y = lambda v: g - 124 + v + k; shade(m, g, 44 if not down else 64, 5); fold = lambda x, v: 1.1 * math.sin((x - m) * .34 + v * .04)
        def arm(z, *pts, ramp=FLESH): c.lump(z=z, tex=fur(.7, 20, 6, 3), paint=lambda x, v: SHELL if noise(x / 6, v / 5, 7) > .66 else None).limb(ramp, *pts)
        if down:
            for i in range(7): x = 14 + i * 21; arm(-2 + i % 3 * 5, (m, g - 14, 7), ((m + x) / 2, g - 18 + i % 3 * 6, 5), (x, g - 5, 3.4), (x + (8 if x > m else -8), g - 9, .8))
            q = c.lump(z=8, tex=fold); q.ball(SHELL, m - 6, g - 13, 32, 14); q.ball(SHELL, m + 22, g - 15, 18, 14); hx, hy = m + 34, g - 17; base = Turn(); c.pose(64, hx, hy)
        else:
            if not soul:                                                # the eclipse behind its head
                r = 40 if pose != 'roar' else 44; cx, cy = m + 2, Y(40); q = c.lump(z=-40, tex=fur(.5, 30, 6, 4)); [q.limb(RIM, (cx + math.cos(a) * r, cy + math.sin(a) * r, 2.3 + .9 * math.sin(a * 5 + f)), (cx + math.cos(a + .14) * r, cy + math.sin(a + .14) * r, 2.3 + .9 * math.sin(a * 5 + .7 + f))) for a in (i * .1257 for i in range(50))]
                for i in range(12): a = i * math.pi / 6 + f * .13 + .2; n = 8 + 5 * (i % 2) + (4 if pose == 'roar' else 0); c.lump(z=-41).limb(RIM, (cx + math.cos(a) * (r + 1), cy + math.sin(a) * (r + 1), 2.2), (cx + math.cos(a + .1) * (r + n), cy + math.sin(a + .1) * (r + n), .3))
                lamp(cx, cy, 80, 'f')
            for i in range(8):                                          # it stands on a knot of arms
                d = -1 if i % 2 else 1; n = i // 2; wv = math.sin(f * 1.6 + i * 1.3) * 2.4; x0, r0 = m + d * (4 + n * 5), 8.6 - n * .7; x1 = m + d * (13 + n * 12.5); low = g - 5 - (3 - n) * .6; z = 16 - n * 7 + (d < 0) * 2
                pts = [(x0, Y(90), r0), (m + d * (10 + n * 10), Y(103), r0 * .86), (x1, low, r0 * .66), (x1 + d * 8, low + 1, r0 * .48), (x1 + d * 13, low - 5 + wv, r0 * .36), (x1 + d * 10, low - 11 + wv, r0 * .26), (x1 + d * 6, low - 8 + wv, .7)]; arm(z, *pts)
                [c.lump(z=z + r0 * .8, soft=.3).ball(['b868ac', 'e8a8cc', 'e8a8cc', 'fcd8e8', 'ffffff', 'ffffff'], x0 + (x1 - x0) * t + d * 1.4, Y(90) + (low - Y(90)) * t ** 1.3 + 2, 1.6 - t * .5, 1.3 - t * .4) for t in (.34, .52, .7, .86)]
            lean = {'hurt': -8, 'ready': -6, 'strike': 9}.get(pose, 0); c.pose(lean, m, Y(100)); base = c.turn
            r_ = c.lump(z=0, tex=fold); r_.slab(NIGHT, [(m - 15, Y(62)), (m + 16, Y(62)), (m + 27, Y(92)), (m + 33, Y(112)), (m + 20, Y(107)), (m + 10, Y(116)), (m, Y(108)), (m - 11, Y(116)), (m - 20, Y(107)), (m - 34, Y(112)), (m - 28, Y(92))], rise=9); [c.lump(z=11).slab(SHELL, [(m + a - 6, Y(74)), (m + a + 6, Y(74)), (m + a * 1.3 + 5, Y(92)), (m + a * 1.4, Y(98)), (m + a * 1.3 - 5, Y(92))], rise=2.6) for a in (-13, 1, 15)]
            hands = {'roar': ((52, 28), (-50, 26)), 'ready': ((40, 12), (-44, 40)), 'strike': ((66, 82), (-34, 88)), 'hurt': ((54, 56), (-52, 50))}.get(pose, ((44, 84 + f % 2 * 2), (-43, 84 - f % 2 * 2)))
            for (hx, hy), d, z in ((hands[0], 1, -8), (hands[1], -1, 18)):
                ex, ey = d * 38, (46 if hy < 60 else 66); arm(z, (m + d * 21, Y(52), 9), (m + ex, Y(ey), 7), (m + hx, Y(hy), 6)); q = c.lump(z=z + 3); q.limb(SHELL, (m + (ex + hx) / 2 - d, Y((ey + hy) / 2), 8), (m + hx, Y(hy), 7.4)); [c.lump(z=z + 2).limb(HORN, (m + (ex + hx) / 2 + d * 4, Y((ey + hy) / 2 + i * 6 - 3), 1.8), (m + (ex + hx) / 2 + d * 13, Y((ey + hy) / 2 + i * 6 - 9), .4)) for i in (0, 1)]
                n = c.lump(z=z + 8); n.ball(SHELL, m + hx, Y(hy) + 4, 7.6, 6.6); up = -1 if hy < 50 else 1; [n.limb(SHELL, (m + hx + a, Y(hy) + 4 + up * 4, 2.6), (m + hx + a * 1.7 + d, Y(hy) + 4 + up * 11, 1.9)) or c.lump(z=z + 10).limb(BONE, (m + hx + a * 1.7 + d, Y(hy) + 4 + up * 11, 1.7), (m + hx + a * 1.6 + d * 2, Y(hy) + 4 + up * 18, .4)) for a in (-5, 0, 5)]
            b_ = c.lump(z=4, tex=fur(.4, 40, 8, 4)); b_.ball(SHELL, m, Y(56), 23, 16); b_.ball(SHELL, m + 1, Y(70), 15, 11); [c.lump(z=16 + i).slab(SHELL, [(m - 14 + i * 2, Y(48 + i * 8)), (m + 1, Y(52 + i * 8)), (m + 16 - i * 2, Y(48 + i * 8)), (m + 13 - i * 2, Y(56 + i * 8)), (m + 1, Y(61 + i * 8)), (m - 11 + i * 2, Y(56 + i * 8))], rise=2.4) for i in range(3)]
            q = c.lump(z=28, gloss=1.6); q.slab(RIM, [(m + 1, Y(47)), (m + 8, Y(56)), (m + 1, Y(67)), (m - 6, Y(56))], rise=4); lamp(m + 1, Y(56), 34, 'f'); [c.line([(m + 1, Y(57)), (m + a, Y(e)), (m + a * 1.5, Y(e + 6))], 'f0482a', 1) for a, e in ((-11, 50), (13, 50), (-10, 68), (12, 68))]
            for d, z in ((-1, 22), (1, 0)): p_ = c.lump(z=z); p_.ball(SHELL, m + d * 23, Y(46), 12, 9); p_.limb(GOLD, (m + d * 13, Y(51), 1.2), (m + d * 24, Y(55), 1.2), (m + d * 34, Y(49), 1.2), z=7); [c.lump(z=z + 2).limb(HORN, (m + d * (18 + i * 7), Y(40), 3 - i * .4), (m + d * (24 + i * 9), Y(30 + i * 3), 2), (m + d * (24 + i * 11), Y(20 + i * 5), .4)) for i in range(3)]
            hx, hy = m + 2, Y(33); c.turn = base
        # a horned mask of bone with six burning eyes
        for d, z in ((-1, 34), (1, 24)): c.lump(z=z, tex=fur(.8, 60, 5, 1.6)).limb(HORN, (hx + d * 9, hy - 8, 4), (hx + d * 20, hy - 13, 3.8), (hx + d * 27, hy - 23, 3), (hx + d * 25, hy - 35, 2), (hx + d * 18, hy - 43, .5)); c.lump(z=z - 1).limb(HORN, (hx + d * 11, hy - 1, 2.6), (hx + d * 19, hy + 1, 2), (hx + d * 23, hy - 5, .5))
        gape = 6 if pose in ('roar', 'strike') else 2 if hurt else 0; j = c.lump(z=26); j.ball(SHELL, hx + 1, hy + 12 + gape, 9, 6.4); [c.lump(z=33).limb(BONE, (hx + 1 + a, hy + 11 + gape, 1.3), (hx + 1 + a * 1.1, hy + 6 + gape, .4)) for a in (-6, -3, 0, 3, 6)]; mk = c.lump(z=30, tex=fur(.4, 80, 9, 3)); mk.ball(BONE, hx, hy - 3, 13, 11.4); mk.slab(BONE, [(hx - 12, hy - 2), (hx + 13, hy - 2), (hx + 9, hy + 9), (hx + 4, hy + 13), (hx + 1.4, hy + 16), (hx - 2, hy + 13), (hx - 8, hy + 9)], z=5, rise=4); [c.line([(hx + a, hy - 13), (hx + a * .6 + 1, hy - 7), (hx + a * .8, hy - 3)], '5c4650', 1) for a in (-4, 6)]; c.lump(z=46, gloss=1.5).slab(RIM, [(hx + 1, hy - 16), (hx + 4, hy - 11), (hx + 1, hy - 5), (hx - 2, hy - 11)], rise=2)
        for a, e, s_ in ((-9, 0, 2.4), (6, 0, 2.2), (-10, -6, 1.3), (9, -6, 1.2), (-6, 7, 1.2), (6, 7, 1.1)): (look(c, hx + a, hy + e - 2, pose, s_, 'ff5a2a', a > 0, brow='34203c' if s_ > 2 else None) if alive(pose) else (_look(c, hx + a, hy + e - 2, pose, 2, far=a > 0) if s_ > 2 else None))
        lamp(hx, hy, 22, 'f') if not down else None; q = c.lump(z=22, tex=fur(1, 84, 9, 2)); [q.tuft(FLESH, hx + a, hy + 6, 15 - abs(a) * .3, 90 - a * 3, 2.6) for a in (-12, -9, 10, 13)]
        c.turn = Turn()
        if hurt: stars(c, 132, 16, 2)
        if pose == 'ready': x, y = c.turn(m + 40, Y(12)); flame(c, x + 1, y - 8, 7, RIM, 50); lamp(x, y - 8, 90, 'f')
        if pose == 'strike': c.pose(0, 0, 0); [(arc(c, m + 34 + i * 9, Y(66 + i * 8), 66, 58, -22, 6, RIM, 70 + i), arc(c, m + 34 + i * 9, Y(66 + i * 8), 65, 40, -16, 2.4, ['ffffff'] * 6, 84)) for i in range(3)]; dust(c, m + 92, g - 3, 24, 2); [flame(c, m + 92 + a, g - 9, r, RIM, 66, .2, a) for a, r in ((-18, 4), (0, 6), (18, 4.4))]; lamp(m + 92, g - 20, 130, 'f')
        c.fire(); return m, g + 1
    DRAW['boss_ABYSS_LORD'] = draw


def gather():
    """Fills DRAW with the raid bosses and the floor bosses; nothing is drawn yet."""
    monsters.cast, monsters.look, monsters.mouth = DRAW.__setitem__, look, mouth
    monsters.bosses(); slime_king(); chief(); skeleton_lord(); warlord(); elder(); lich(); phantom_knight(); abyss_lord()
    beast('boss_ALPHA_WOLF', ['1c2040', '38406a', '5e6c98', '8c9cc0', 'c0d0e6', 'f4faff'], ['5a6488', '8c98b4', 'bcc8d8', 'dfe8f0', 'f6fbff', 'ffffff'], '58d8ff'); beast('boss_CURSED_ALPHA', ['140e28', '2a1f4e', '463678', '66509e', '8f76c8', 'c0a6ee'], ['140c22', '2a1840', '46285e', '683c80', '9058a4', 'c088cc'], 'ff4a5a', True)


gather()

CLOSE = ('0', '1', '2', '3', 'ready', 'roar')                 # what the opening scene shows, side by side in this order


def small(name):
    """One floor boss as it walks about, in every pose, with its lamps."""
    clay.SCALE = 1; kit.parts.clear(); kit.lamps.clear(); cast_at_home(name, DRAW[name]); return finish.all_of(kit.parts), dict(kit.lamps)


def close(name):
    """The same model built again so large that it fills the stage: frames of one size, all standing on the same point."""
    global shade
    def frames(k):
        out = []
        for pose in CLOSE: clay.SCALE = k; x, foot = DRAW[name](pose); im = finish.finish(kit.im.convert('RGBA'), name); box = im.getbbox(); out.append((im.crop(box), round(x * k) - box[0], round(foot * k) - box[1]))
        return out
    old = monsters.shade, shade; monsters.shade = shade = lambda *q: None; first = frames(1); size = min(2.7, 218 / max(im.height for im, _, _ in first), 400 / max(im.width for im, _, _ in first)); got = frames(size); monsters.shade, shade = old
    left, right, up, low = max(x for _, x, _ in got), max(im.width - x for im, x, _ in got), max(y for _, _, y in got), max(im.height - y for im, _, y in got); w, h = left + right, up + low; sheet = Image.new('RGBA', (w * len(CLOSE), h))
    for i, (im, x, y) in enumerate(got): sheet.alpha_composite(im, (i * w + left - x, up - y))
    return name[5:], sheet, (w, h, left, up), size


def back(name):
    import lairs
    clay.SCALE = 1; return name, lairs.PLACES[name]()


def wave():
    """The roar runs over the ground: six rings, one under the other, each wider and thinner than the last."""
    im = Image.new('RGBA', (480, 120 * 6)); px = im.load()
    for f in range(6):
        rx, ry, thick = 52 + f * 40, 12 + f * 8.6, .17 - f * .018; strong = 1 - f / 6.5
        for y in range(120):
            for x in range(480):
                d = math.hypot((x - 239.5) / rx, (y - 59.5) / ry); a = max(0, 1 - abs(d - 1) / thick) * strong
                if a > ((0, 8, 2, 10), (12, 4, 14, 6), (3, 11, 1, 9), (15, 7, 13, 5))[y % 4][x % 4] / 16 * .8 + .1: px[x, y + 120 * f] = (255, 246, 220, 235 if a > .55 else 140)
    return im


def shadow():
    im = Image.new('RGBA', (240, 26)); px = im.load()
    for y in range(26):
        for x in range(240):
            d = math.hypot((x - 119.5) / 120, (y - 12.5) / 13)
            if d < 1: px[x, y] = (6, 3, 14, 190 if d < .72 else 110 if d < .88 or (x + y) % 2 else 40)
    return im


def write():
    import pack
    folder = os.path.join(kit.OUT, 'Boss'); os.makedirs(folder, exist_ok=True); parts, lamps = {}, {}; ids = [n[5:] for n in DRAW]
    with Pool(4) as pool:
        figures, rooms, scenes = pool.map_async(small, ['boss_' + n for n in FLOORS], 1), pool.map_async(close, list(DRAW), 1), pool.map_async(back, ids, 1)
        for own, lit in figures.get(): parts.update(own); lamps.update(lit)
        lines = []
        for name, sheet, box, size in rooms.get():
            sheet.save(os.path.join(folder, name + '.bytes'), 'PNG', optimize=True); lines.append(f'{name} {" ".join(map(str, box))}'); print(name, sheet.size, box, round(size, 2))
        for name, im in scenes.get(): im.quantize(255, dither=0).save(os.path.join(folder, f'back_{name}.png'), optimize=True)
    wave().save(os.path.join(folder, 'wave.png'), optimize=True); shadow().save(os.path.join(folder, 'shade.png'), optimize=True)
    with open(os.path.join(folder, 'Boss.txt'), 'w') as f: f.write('\n'.join(sorted(lines)) + '\n')          # name, frame width, frame height, foot from the left, foot from the top
    kit.lamps.clear(); kit.lamps.update(lamps); atlas, lines, used = pack.pack(parts); atlas.save(os.path.join(kit.OUT, 'Bosses.png'), optimize=True)
    with open(os.path.join(kit.OUT, 'Bosses.txt'), 'w') as f: f.write('\n'.join(lines) + '\n')
    print(len(parts), 'pictures,', used, 'of', atlas.height, 'rows used')


if __name__ == '__main__': write()
