"""The livestock pen as it stands in the yard: a small red barn at the back, a straw yard with water and hay, and an open gate in front.
The game walks the animals about inside, so the middle stays free. Three and a half units each way (WorldMovementLivestockPenBoundaryRules)."""
import math, random
from kit import *
from joinery import *
from clay import noise
from tudor import SHINGLE, rubble, tone
import kit

ROOF = SHINGLE['red'] if 'red' in SHINGLE else list(SHINGLE.values())[-1]


def box(x, y, w, h, ramp, k): w >= 1 and h >= 1 and kit.d.rectangle((round(x), round(y), round(x) + round(w) - 1, round(y) + round(h) - 1), fill=tone(ramp, k))


def post(x, g, h, ramp=OAK, wide=5):
    tube(x - wide / 2, g - h, wide, h, ramp, .3); b(x - wide / 2, g - h - 1, wide, 2, ramp[5]); b(x - wide / 2, g - h + 1, wide, 1, ramp[1])


def rails(x0, x1, g, step=15):
    for y in (g - 13, g - 7): timber(x0, y, x1 - x0, 4, PINE, .7, True)
    n = max(1, round((x1 - x0) / step)); [post(x0 + (x1 - x0) * i / n, g, 18) for i in range(n + 1)]


def make_pen():
    H = 136; begin(96, H); g = H - 5; y0 = g - 84; dice = random.Random(11); X = 6                         # X: the left edge of the ground it takes up
    # trodden earth under straw, thin at the edges
    edge = lambda a, e: min(a, 83 - a, e, 88 - e) + (noise(a * .22, e * .22, 5) - .5) * 7
    face(X, y0 - 4, 84, 88, lambda a, e: None if edge(a, e) < 0 else tone(['4a3018', '6c4824', '8e6434', 'ae8448', 'c8a05c', 'dcb874'], (1.4 if edge(a, e) < 2 else 2.7) + (noise(a * .12, e * .2, 2) - .5) * 1.8 - (.8 if noise(a * .3, e * .4, 9) > .72 else 0)))
    for _ in range(420):
        a, e = dice.uniform(4, 80), dice.uniform(6, 82)
        if noise(a * .09, e * .09, 7) + dice.uniform(-.25, .25) > .42: w = dice.uniform(-.5, .5); seam([(X + a, y0 + e), (X + a + dice.uniform(2, 5), y0 + e + w * 3)], STRAW, dice.uniform(2.2, 5.2))
    # the fence at the back and down both sides
    rails(X + 44, X + 83, y0 + 6, 13)
    for x in (X, X + 83):
        for y in range(round(y0 + 8), g - 10, 14): b(x - 1, y, 3, 14, PINE[1]); b(x - 1, y, 2, 14, PINE[4]); b(x + 1, y, 1, 14, OAK[1])
        [post(x, y, 15, OAK) for y in range(round(y0 + 20), g - 4, 21)]
    # the little barn
    bx, bw, bg = X - 1, 50, y0 + 26; m = bx + bw / 2; top = bg - 34
    planked(bx + 3, top, bw - 6, 34, REDWOOD, 6, .2); kit.d.polygon([(bx + 3, top + 1), (bx + 10, top - 13), (m, top - 22), (bx + bw - 10, top - 13), (bx + bw - 3, top + 1)], fill=tone(REDWOOD, 2.6))
    [box(x, top - 10 + abs(x - m) * .5, 1, 12 - abs(x - m) * .3, REDWOOD, 1.2) for x in range(round(m) - 16, round(m) + 17, 6)]
    [timber(x, top, 3, 34, WHITEWOOD, .4, False) for x in (bx + 3, bx + bw - 6)]; timber(bx + 3, top - 1, bw - 6, 3, WHITEWOOD, .6, True)
    dw = 24; face(m - dw / 2, bg - 27, dw, 27, lambda a, e: tone(BLACK, .7 + e * .05) if e < 17 + noise(a * .4, 0, 2) * 5 else tone(STRAW, 1.6 + (e - 17) * .22 + (noise(a * .6, e * .6, 3) - .5) * 1.6)); [timber(x, bg - 28, 3, 28, WHITEWOOD, .6, False) for x in (m - dw / 2 - 2, m + dw / 2 - 1)]; timber(m - dw / 2 - 2, bg - 30, dw + 4, 3, WHITEWOOD, .8, True)
    for q, x in ((-1, bx + 5), (1, m + dw / 2 + 2)): planked(x, bg - 27, 8, 27, REDWOOD, 4, .8); seam([(x + 1, bg - 26), (x + 6, bg - 2)], WHITEWOOD, 4); seam([(x + 6, bg - 26), (x + 1, bg - 2)], WHITEWOOD, 3.4)
    face(m - 6, top - 15, 12, 12, lambda a, e: tone(BLACK, .8) if e < 6 else tone(STRAW, 2 + (e - 6) * .4 + (noise(a * .7, e * .7, 3) - .5) * 2)); [b(x, top - 16, 2, 13, WHITEWOOD[4]) for x in (m - 7, m + 5)]; b(m - 7, top - 17, 14, 2, WHITEWOOD[5]); [seam([(m + a, top - 5), (m + a + dice.uniform(-2, 2), top - 1)], STRAW, 4.4) for a in (-4, -1, 2, 4)]
    # its roof, broken once on either side, in warm shingles
    left, right = [(m, top - 27), (bx + 8, top - 15), (bx - 3, top + 4)], [(m, top - 27), (bx + bw - 8, top - 15), (bx + bw + 3, top + 4)]
    for line, lift in ((left, 1.0), (right, -.4)):
        for (ax, ay), (cx, cy) in zip(line, line[1:]):
            n = round(math.hypot(cx - ax, cy - ay) / 1.0)
            for i in range(n + 1): u = i / n; x, y = ax + (cx - ax) * u, ay + (cy - ay) * u; box(x - 2, y - 3, 5, 7, ROOF, .3)
            for i in range(n + 1): u = i / n; x, y = ax + (cx - ax) * u, ay + (cy - ay) * u; k = 2.6 + lift + (.8 if i % 5 == 1 else -1.3 if i % 5 == 0 else 0); box(x - 1, y - 2, 3, 5, ROOF, k); box(x - 1, y - 2, 3, 1, ROOF, k + 1)
    ball(m, top - 28, 3, 2.4, BRASS, .4); seam([(m, top - 30), (m, top - 35)], STEEL, 3); seam([(m - 4, top - 34), (m + 5, top - 34)], STEEL, 4); ball(m, top - 36.4, 2.6, 1.8, BRASS, .8, line=False); b(m + 3, top - 39, 1, 3, BRASS[4]); b(m - 3, top - 38, 2, 2, RED[3])
    leaves(bx + 3, bg - 2, 6, 5, 30, seed=3, blooms=(ROSE, LINEN), size=2.2); leaves(bx + bw - 1, bg, 5, 4, 24, seed=5, blooms=(GOLD,), size=2.2)
    # stone trough, a rack of hay and a bale
    tx, ty = X + 54, y0 + 25; face(tx, ty - 9, 25, 10, rubble(ROCK, 25, 10, .2, 5, 4)); face(tx - 1, ty - 13, 27, 7, lambda a, e: tone(ROCK, 4.6 - e * .1) if a < 2 or a > 24 or e < 1 or e > 5 else tone(BLUE, 2.8 + (1.8 if noise(a * .35, e * 1.3, 3) > .6 else 0) - (e == 1)))
    hx, hy = X + 59, y0 + 60
    [slant_leg(hx + q * 11, hy, hx + q * 8, hy - 9) for q in (-1, 1)]; planked(hx - 13, hy - 12, 27, 7, PINE, 4, .3, True)
    for _ in range(60): a = dice.uniform(-12, 12); y = hy - 12 - dice.uniform(0, 7 * (1 - (a / 14) ** 2)); seam([(hx + a, y), (hx + a + dice.uniform(-3, 3), y - dice.uniform(1, 4))], STRAW, 2 + (hy - y - 11) * .34 + dice.uniform(0, 1.2))
    timber(hx - 14, hy - 13, 29, 3, OAK, 1.0, True)
    by = g - 9; bx2 = X + 7; face(bx2, by - 12, 20, 13, lambda a, e: tone(STRAW, 3.6 - a * .05 - (1.0 if e > 9 else 0) + (.9 if e < 3 else 0) + (noise(a * .5, e * 1.1, 6) - .5) * 1.8)); [box(bx2 + q, by - 12, 1, 13, REDWOOD, 3) for q in (5, 14)]
    tube(bx2 + 22, by - 7, 9, 8, PINE, .2, flare=lambda t: 1.12 - .22 * t); box(bx2 + 22, by - 8, 9, 2, STRAW, 4.4); kit.d.arc((bx2 + 21, by - 14, bx2 + 31, by - 2), 180, 360, fill=tone(STEEL, 3.6))
    # the gate stands open; a lantern on each post
    for q, x in ((1, X + 1), (-1, X + 82)):
        kit.d.polygon([(x + q * 3, g - 19), (x + q * 12, g - 12), (x + q * 12, g + 1), (x + q * 3, g - 4)], fill=tone(OAK, .4)); [seam([(x + q * 4, g - 17 + i * 5), (x + q * 11, g - 11 + i * 5)], PINE, 3.8 - i * .4, 3) for i in range(3)]; seam([(x + q * 4, g - 7), (x + q * 11, g - 11)], PINE, 4.6)
        post(x, g + 1, 27, OAK, 7); b(x - 3, g - 33, 6, 1, STEEL[1]); b(x - 2, g - 32, 5, 5, STEEL[1]); b(x - 1, g - 31, 3, 4, GOLD[5]); b(x - 1, g - 34, 3, 1, STEEL[3]); lamp(x, g - 29, 34, 'l')
    for x, e, s in ((X + 1, g, 4), (X + 82, g + 1, 6), (X + 80, y0 + 40, 7), (X + 2, y0 + 58, 8)): leaves(x, e - 1, 5, 3, 16, seed=s, blooms=(ROSE, GOLD, LINEN) if s < 7 else None, size=2.4)
    lamp(m, bg - 14, 26, 'f'); keep('pen', X + 42, g)


def slant_leg(x0, y0, x1, y1): seam([(x0, y0), (x1, y1)], OAK, .4, 4); seam([(x0, y0 - 1), (x1, y1)], OAK, 3.4, 2)
