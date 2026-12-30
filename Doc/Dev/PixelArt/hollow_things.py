"""What stands, hangs, floats and flies in Plumhollow: lamps, trees with paper blossoms, boats, the dragon, sky lanterns.
    python3 hollow_things.py [names]     a look at them (hollow_things.png)"""
import math, os, random, sys
import kit
from kit import b, begin, dark, keep, l, lamp, light, mix, o, poly
from clay import noise
from tudor import tone
import hollow as z, hollow_dragon
from hollow import (AMBER, BLUE, DARKWOOD, GILT, GLOW, GREY, JADE, LEAF, MARBLE, PLUM, RED, ROSE, STONE, WHITE, blossom, column, hexa, lantern, put, rail, roof, stamp)
from hollow_town import bamboo, bush, coins, dumplings, fruit, gourd, jar, knoll, lion, look, pad, pine, silk, smoke, toad, GOLDEN, INK


def new(w, h): begin(w, h)


# ---- lamps -----------------------------------------------------------------------------------------------------------------------------------------
def t_lamps():
    new(44, 92); g = 88; b(11, g - 6, 14, 6, STONE[3]); b(11, g - 6, 14, 1, STONE[6]); b(13, g - 10, 10, 4, STONE[4]); z.column(18, g - 74, g - 9, 5, RED); l([(18, g - 73), (30, g - 77), (34, g - 72)], DARKWOOD[1], 3); l([(18, g - 74), (30, g - 78), (34, g - 73)], RED[4], 1); o(18, g - 77, 3, 3, GILT[3]); put(17, g - 79, GILT[5]); lantern(33, g - 72, 8, RED); keep('p_lamp', 18, g)
    new(70, 96); g = 92; b(26, g - 7, 18, 7, STONE[3]); b(26, g - 7, 18, 1, STONE[6]); z.column(35, g - 76, g - 7, 6, RED)
    for s in (-1, 1): l([(35, g - 74), (35 + s * 16, g - 80), (35 + s * 22, g - 74)], DARKWOOD[1], 3); l([(35, g - 75), (35 + s * 16, g - 81), (35 + s * 22, g - 75)], RED[4], 1); lantern(35 + s * 21, g - 74, 7, (AMBER, RED)[s > 0])
    stamp(35, g - 76, ['..g..', '.gyg.', 'gyyyg', '.gyg.', '..g..'], dict(g=GILT[4], y=GILT[5])); keep('p_lamp2', 35, g)
    new(40, 60); g = 56; stonelamp(20, g); keep('p_stonelamp', 20, g)
    new(150, 184); g = 178; farlight(75, g); keep('p_farlight', 75, g)
    new(76, 134); g = 128; last(34, g); keep('p_last', 34, g)
    new(76, 134); g = 128; last(34, g, False); keep('p_last_dark', 34, g)
    for w, n in ((236, 9), (332, 13)):                                             # a rope of lanterns across a street
        new(w + 20, 132); g = 128
        for x in (10, w + 10): z.column(x, 22, g - 4, 5, RED); b(x - 6, g - 5, 12, 5, STONE[3]); b(x - 6, g - 5, 12, 1, STONE[6]); o(x, 20, 3, 3, GILT[4])
        P = lambda t: (10 + w * t, 24 + math.sin(math.pi * t) * 24); l([P(i / 60) for i in range(61)], '3a2a3c')
        for i in range(1, n): x, y = P(i / n); lantern(x, y, 5 + (i % 2), (RED, AMBER, PLUM, JADE)[i % 4], string=2)
        keep(f'p_string{w}', w / 2 + 10, g)
    for f in range(4):
        new(56, 78); g = 74; b(18, g - 4, 20, 4, STONE[2]); b(18, g - 4, 20, 1, STONE[5]); [l([(28, g - 4), (28 + q, g - 26)], GILT[1], 3) or l([(27, g - 4), (27 + q, g - 26)], GILT[3], 1) for q in (-9, 0, 9)]
        b(14, g - 34, 28, 9, GILT[1]); b(14, g - 34, 28, 2, GILT[4]); [b(16 + i * 4, g - 31, 2, 5, GLOW[3]) for i in range(6)]; r = random.Random(f * 5 + 1)
        for i in range(26): h = r.random(); x = 28 + r.uniform(-11, 11) * (1 - h * .8) + 3 * math.sin(f * 1.6 + h * 4) * h; q = 6.5 * (1 - h) + 1; o(x, g - 36 - h * 30, q, q * 1.2, (RED[4], GLOW[2], GLOW[3])[min(2, int((1 - h) * 3))])
        for i in range(10): h = r.random() * .6; o(28 + r.uniform(-5, 5), g - 37 - h * 22, 3.4 * (1 - h), 4 * (1 - h), GLOW[(4, 5)[i % 2]])
        lamp(28, g - 46, 74, 'f'); keep(f'p_brazier-{f}', 28, g)


def stonelamp(x, g):
    b(x - 9, g - 5, 18, 5, STONE[3]); b(x - 9, g - 5, 18, 1, STONE[6]); b(x - 4, g - 20, 8, 15, STONE[3]); b(x - 4, g - 20, 3, 15, STONE[5]); b(x - 10, g - 25, 20, 5, STONE[4]); b(x - 10, g - 25, 20, 1, STONE[6]); b(x - 8, g - 38, 16, 13, STONE[2]); z.paper(round(x - 6), round(g - 37), 12, 11); b(x - 1, g - 38, 2, 13, STONE[2])
    poly([(x - 15, g - 37), (x - 11, g - 41), (x - 4, g - 47), (x + 4, g - 47), (x + 11, g - 41), (x + 15, g - 37)], STONE[2]); poly([(x - 14, g - 38), (x - 10, g - 42), (x - 4, g - 47), (x + 2, g - 47), (x + 2, g - 39)], STONE[4]); o(x, g - 49, 3, 3, STONE[4]); put(x - 1, g - 51, STONE[6]); pad(x - 4, g - 46, 6, 2.4, LEAF, 3); lamp(x, g - 31, 36)


def farlight(x, g):
    """The great lantern in the middle of the square. It was meant to be seen from the road."""
    for i, (w, h) in enumerate(((124, 9), (102, 9), (80, 9))): y = g - i * 9; b(x - w / 2, y - h, w, h, MARBLE[3]); b(x - w / 2, y - h, w, 1, MARBLE[6]); b(x - w / 2, y - h + 1, w, 1, MARBLE[5]); b(x - w / 2, y - 1, w, 1, MARBLE[1]); b(x + w / 2 - 3, y - h + 2, 3, h - 3, MARBLE[2])
    y = g - 27
    for i in range(9): xx = x - 32 + i * 8; o(xx, y - 5, 5.4, 7, MARBLE[2]); o(xx - 1, y - 6, 4.4, 6, MARBLE[5]); put(xx - 1, y - 9, GILT[4])
    b(x - 24, y - 16, 48, 8, MARBLE[3]); b(x - 24, y - 16, 48, 1, MARBLE[6]); b(x - 11, y - 38, 22, 22, MARBLE[3]); b(x - 11, y - 38, 7, 22, MARBLE[5]); b(x + 6, y - 38, 5, 22, MARBLE[2]); blossom(x, y - 27, 7, (GILT[2], GILT[4]))
    for i in range(7): xx = x - 27 + i * 9; o(xx, y - 41, 6, 6, MARBLE[2]); o(xx - 1, y - 42, 5, 5, MARBLE[5])
    b(x - 30, y - 48, 60, 5, MARBLE[4]); b(x - 30, y - 48, 60, 1, MARBLE[6]); b(x - 24, y - 82, 48, 34, RED[1]); z.paper(round(x - 21), round(y - 81), 42, 33); [z.column(x + q, y - 82, y - 48, 4, RED, False) for q in (-23, -8, 8, 23)]; [b(x - 22, y - 70 + i * 11, 44, 1, RED[2]) for i in range(2)]
    z.brackets(x - 28, x + 28, y - 91, 14, 9); roof(x, y - 91, 104, 28, 'jade', .34, 13, crest='gourd', beasts=2, tails=False); lamp(x, y - 64, 92); lamp(x, y - 64, 46)


def last(x, g, lit=True):
    """The last lantern. Behind it the road is not there."""
    b(x - 14, g - 6, 28, 6, STONE[2]); b(x - 14, g - 6, 28, 1, STONE[5]); b(x - 10, g - 12, 20, 6, STONE[3]); b(x - 10, g - 12, 20, 1, STONE[6]); z.column(x, g - 116, g - 11, 7, RED); l([(x, g - 112), (x + 20, g - 118), (x + 28, g - 110)], DARKWOOD[1], 4); l([(x, g - 113), (x + 20, g - 119), (x + 28, g - 111)], GILT[4], 1); o(x, g - 118, 4, 4, GILT[3]); o(x - 1, g - 119, 2, 2, GILT[5])
    lantern(x + 26, g - 110, 13, AMBER if lit else GREY, lit=lit, string=5); b(x - 5, g - 74, 10, 24, WHITE[5]); b(x - 5, g - 74, 10, 1, RED[3]); b(x - 5, g - 51, 10, 1, RED[3]); o(x, g - 62, 3, 3, INK)


# ---- trees -------------------------------------------------------------------------------------------------------------------------------------------------
def boughs(x, g, h, seed, spread=1.0, thick=11, depth=5):
    """A gnarled old tree without a leaf; returns the ends of its twigs."""
    r = random.Random(seed); ends = []; lines = []
    def grow(x, y, a, L, w, n):
        for i in range(3): a += r.uniform(-.30, .30); x2, y2 = x + math.sin(a) * L / 3, y - math.cos(a) * L / 3; lines.append((x, y, x2, y2, w * (1 - i * .10))); x, y = x2, y2; n < depth - 1 and r.random() < .5 and ends.append((x, y))
        if n == 0: ends.append((x, y)); return
        for s in (-1, 1): grow(x, y, a * .55 + s * r.uniform(.42, .85) * spread, L * r.uniform(.66, .84), w * .62, n - 1)
        if n > 2 and r.random() < .6: grow(x, y, a * .3, L * .7, w * .55, n - 1)
    grow(x, g, r.uniform(-.15, .15), h * .30, thick, depth)
    for q in lines: l([(q[0], q[1]), (q[2], q[3])], DARKWOOD[1], max(1, round(q[4] + 1)))
    for q in lines: q[4] > 1.6 and l([(q[0] - q[4] * .22, q[1]), (q[2] - q[4] * .22, q[3])], DARKWOOD[3], max(1, round(q[4] * .5)))
    for q in lines: q[4] > 4 and l([(q[0] - q[4] * .34, q[1]), (q[2] - q[4] * .34, q[3])], DARKWOOD[5], 1)
    for i in range(-3, 4): l([(x + i * 1.6, g - thick * .9), (x + i * thick * .42, g + (abs(i) < 3))], DARKWOOD[(3, 3, 2, 2, 1, 1, 1)[i + 3]], max(2, round(thick / 4.5)))
    return ends


def flower(x, y, c, e, r=1): b(x - r, y, r * 2 + 1, 1, c); b(x, y - r, 1, r * 2 + 1, c); b(x - r, y - r, r + 1, r + 1, e); put(x, y, GILT[4])


def t_plums():
    """Plum trees in a town that sold its spring: every flower is of paper and hangs from a thread."""
    pinks = (('d85a86', 'ffb8cc'), ('f29ab2', 'ffe0e8'), ('e8dce4', 'ffffff'), ('c0466e', 'f08aa8'))
    for name, w, h, sd, sp, th in (('p_plum0', 250, 226, 5, 1.0, 15), ('p_plum1', 170, 160, 8, 1.05, 10), ('p_plum2', 130, 124, 12, 1.1, 8)):
        new(w, h); g = h - 6; ends = boughs(w / 2, g, h * .82, sd, sp, th); r = random.Random(sd)
        for i, (x, y) in enumerate(ends):
            c, e = pinks[i % 4]
            if i % 3 == 0: n = r.randint(5, 14); b(x, y, 1, n, 'd86a6a'); flower(x, y + n + 1, c, e, 2)
            else: flower(x + r.randint(-2, 2), y + r.randint(-2, 2), c, e, r.choice((1, 2)))
        for i in range(len(ends) // 14): x, y = ends[(i * 13 + 4) % len(ends)]; lantern(x, y, 4, (RED, AMBER)[i % 2], string=5)
        keep(name, w / 2, g)
        new(w, h); ends = boughs(w / 2, g, h * .82, sd, sp, th); r = random.Random(sd + 1)          # and the same tree in the spring that came back
        for x, y in sorted(ends, key=lambda p: p[1]): pad(x, y, r.uniform(8, 13), r.uniform(6, 9), 'a03a64 c8527e e27a9c f4a4bc fdc8d6 ffe6ec fff8f8'.split(), int(x) + sd)
        for x, y in ends[::2]: flower(x + r.randint(-6, 6), y + r.randint(-5, 5), 'fff0f4', 'ffffff', 1)
        keep(name + 'r', w / 2, g)
    for f in range(4):
        new(196, 182); g = 176; r = random.Random(3); ends = boughs(92, g, 122, 21, 1.05, 11, 4)
        for i, (x, y) in enumerate(sorted(ends)):
            for j in range(3):
                n = r.randint(26, 58) + int((y < 84) * 18); xx = x + r.uniform(-7, 7); ph = r.uniform(0, 6); T = LEAF if j else JADE
                for k in range(0, n, 2): q = xx + math.sin(ph + f * 1.57 + k / 16) * k / 22; b(q, y - 4 + k, 2, 2, T[min(6, 3 + (k % 6 == 0) + (j == 1) - (k > n - 8))]); k % 4 == 0 and b(q + 1, y - 3 + k, 1, 2, T[2])
        for x, y in sorted(ends, key=lambda p: p[1]): pad(x, y - 3, 15, 8, JADE[:1] + LEAF[1:], int(x) + 5)
        keep(f'p_willow-{f}', 92, g)
    for i, (w, h, n) in enumerate(((78, 118, 8), (56, 94, 5))): new(w, h); bamboo(w / 2, h - 4, h - 10, n, 31 + i, 17); [bush(w / 2 + q, h - 3, 6, i + int(q) + 9) for q in (-12, 0, 11)]; keep(f'p_bamboo{i}', w / 2, h - 4)
    for i, (w, h, s) in enumerate(((220, 134, 5), (170, 104, 11))): new(w, h); pine(w / 2, h - 6, h - 14, s, .15 * (-1) ** i, None, True); [bush(w / 2 + q, h - 4, 5, i + int(q) + 20) for q in (-9, 8)]; keep(f'p_pine{i}', w / 2, h - 6)
    for i, r_ in enumerate((9, 13, 17)): new(r_ * 2 + 12, r_ * 2 + 8); bush(r_ + 6, r_ * 2 + 4, r_, i + 3); r = random.Random(i); [b(r_ + 6 + r.uniform(-r_, r_) * .7, r_ * 1.1 + r.uniform(-r_, r_) * .5, 2, 1, LEAF[6]) for j in range(5)] if i == 1 else None; keep(f'p_bush{i}', r_ + 6, r_ * 2 + 3)


def scholar(x, g, w, h, seed, ramp=STONE):
    """A stone of the kind that rich houses collect: thin, tall, full of holes."""
    px = kit.im.load(); W, H = kit.im.size; r = random.Random(seed); holes = [(x + r.uniform(-.28, .28) * w, g - h * r.uniform(.25, .85), r.uniform(2.4, 5.4)) for _ in range(5)]
    for y in range(max(0, int(g - h)), g):
        t = (g - y) / h; c = x + w * .16 * math.sin(t * 5 + seed); q = w * (.20 + .30 * noise(t * 5, 1, seed) + .16 * (1 - t))
        for xx in range(int(c - q), int(c + q) + 1):
            if not 0 <= xx < W or any(math.hypot(xx - a, (y - e) * .8) < s for a, e, s in holes): continue
            u = (xx - c) / q; ring = any(math.hypot(xx - a, (y - e) * .8) < s + 1.6 and y > e for a, e, s in holes); n = noise(xx / 2.2 + y / 9, y / 8, seed + 2); px[xx, y] = tone(ramp, 3.7 - 1.5 * u - .5 * (1 - t) + (n - .5) * 1.5 - (1.5 if n < .24 else 0) + (1.2 if ring else 0) - (1 if t < .06 else 0))


def t_stones():
    for i, (w, h) in enumerate(((52, 86), (40, 60), (64, 46), (30, 38))): new(w + 26, h + 12); g = h + 8; scholar((w + 26) / 2, g, w, h, 7 + i * 4); [bush((w + 26) / 2 + q, g + 1, 5 + i % 2, i + int(q) + 40) for q in (-w * .34, w * .3)]; keep(f'p_rock{i}', (w + 26) / 2, g)
    for s, n in ((1, 'p_lion0'), (-1, 'p_lion1')): new(30, 40); lion(15, 37, s); keep(n, 15, 37)


# ---- goods and furniture of the street --------------------------------------------------------------------------------------------------------------------------
def t_goods():
    new(74, 44); g = 40; [jar(x, g - d, r, c, lid) for x, r, c, d, lid in ((16, 12, BLUE, 2, DARKWOOD[4]), (56, 11, ROSE, 2, DARKWOOD[4]), (36, 9, JADE, 0, None), (24, 6, AMBER, -2, None), (48, 6, WHITE, -2, BLUE[3]))]; keep('p_jars', 36, g)
    new(70, 52); g = 48
    for x, y, w, h in ((4, g, 30, 24), (35, g, 28, 20), (12, g - 24, 26, 18)): b(x, y - h, w, h, DARKWOOD[4]); b(x, y - h, w, 3, DARKWOOD[6]); [b(x, y - h + 3 + i * 5, w, 1, DARKWOOD[2]) for i in range(h // 5)]; b(x, y - h, 2, h, DARKWOOD[5]); b(x + w - 2, y - h, 2, h, DARKWOOD[2]); blossom(x + w / 2, y - h / 2 + 1, 5, (RED[2], RED[4]))
    keep('p_crates', 34, g)
    new(92, 58); g = 54; b(20, g - 24, 52, 5, DARKWOOD[4]); b(20, g - 24, 52, 1, DARKWOOD[6]); b(24, g - 19, 5, 19, DARKWOOD[2]); b(63, g - 19, 5, 19, DARKWOOD[2]); b(24, g - 12, 44, 2, DARKWOOD[2]); o(46, g - 29, 7, 6, JADE[2]); o(45, g - 30, 6, 5, JADE[4]); b(51, g - 32, 5, 2, JADE[3]); b(43, g - 36, 5, 2, GILT[4]); [b(30 + i * 24, g - 28, 6, 4, WHITE[5]) or b(30 + i * 24, g - 28, 6, 1, BLUE[3]) for i in range(2)]
    for x in (8, 84): o(x, g - 9, 7, 9, BLUE[1]); o(x - 1, g - 9, 6, 8, BLUE[3]); o(x, g - 16, 7, 3, WHITE[4]); b(x - 5, g - 9, 10, 1, WHITE[5])
    keep('p_table', 46, g)
    new(70, 46); g = 42; b(14, g - 22, 42, 5, STONE[4]); b(14, g - 22, 42, 1, STONE[6]); b(28, g - 17, 14, 17, STONE[2]); b(28, g - 17, 5, 17, STONE[4]); b(18, g - 27, 34, 5, 'dcb068'); b(18, g - 27, 34, 1, 'f4d898'); [b(20 + i * 5, g - 27, 1, 4, 'a8783c') for i in range(7)]; [b(21 + (i * 7) % 29, g - 28, 3, 2, (INK, 'fffaf0')[i % 2]) for i in range(8)]; [(o(x, g - 6, 6, 6, STONE[2]), o(x - 1, g - 7, 5, 5, STONE[4])) for x in (6, 64)]; keep('p_chess', 35, g)
    new(104, 76); g = 72; [b(x, g - 64, 4, 64, DARKWOOD[2]) or b(x, g - 64, 1, 64, DARKWOOD[5]) for x in (6, 94)]; b(4, g - 66, 96, 4, DARKWOOD[4]); b(4, g - 66, 96, 1, DARKWOOD[6]); [silk(12 + i * 16, g - 62, 14, 44 + (i * 7) % 12, c, i) for i, c in enumerate((PLUM, AMBER, JADE, ROSE, BLUE))]; keep('p_silks', 52, g)
    new(66, 84); g = 80; [l([(33 + s * 24, g), (33 + s * 18, g - 60)], DARKWOOD[1], 5) or l([(32 + s * 24, g), (32 + s * 18, g - 60)], DARKWOOD[4], 2) for s in (-1, 1)]; b(8, g - 64, 50, 6, RED[2]); b(8, g - 64, 50, 1, RED[4]); [o(8 + i * 50, g - 62, 4, 4, GILT[3]) for i in (0, 1)]; o(33, g - 34, 21, 21, RED[1]); o(33, g - 34, 20, 20, RED[3]); o(33, g - 34, 16, 16, 'd8c8b0'); o(32, g - 35, 15, 15, 'f6ead2'); blossom(33, g - 34, 9, (RED[2], RED[3])); [put(33 + math.cos(i * .52) * 18, g - 34 + math.sin(i * .52) * 18, GILT[4]) for i in range(12)]; keep('p_drum', 33, g)
    new(76, 94); g = 90; [z.column(38 + s * 30, g - 72, g - 3, 6, RED) for s in (-1, 1)]; z.beam(4, 72, g - 80, 8); roof(38, g - 80, 74, 14, 'jade', .6, 7, crest=None, tails=False, beasts=0, col=5, bells=False); b(37, g - 72, 2, 8, DARKWOOD[1])
    for i in range(38): w = 11 + 8 * (i / 38) ** 2 * 1.1 + (2 if i > 34 else 0); [put(38 + x, g - 64 + i, hexa(GILT, 2.6 - 1.5 * x / w + .5 * math.sin(i * .8) * (12 < i < 20))) for x in range(int(-w), int(w) + 1)]
    [o(38 + x, g - 40, 1.4, 1.4, GILT[5]) for x in (-10, -4, 2, 8)]; keep('p_bell', 38, g)
    new(74, 70); g = 66; [b(x, g - 50, 5, 50, DARKWOOD[2]) or b(x, g - 50, 2, 50, DARKWOOD[5]) for x in (10, 59)]; b(8, g - 46, 58, 32, DARKWOOD[4]); b(8, g - 46, 58, 1, DARKWOOD[6]); b(11, g - 43, 52, 26, DARKWOOD[2]); [(b(14 + i * 16, g - 41 + i % 2 * 3, 14, 18, WHITE[5 - i % 2]), [b(16 + i * 16, g - 38 + i % 2 * 3 + j * 4, 10 - j * 2, 1, INK) for j in range(3)], b(25 + i * 16, g - 28 + i % 2 * 3, 3, 3, RED[3])) for i in range(3)]; roof(37, g - 49, 74, 13, 'rose', .6, 6, crest=None, tails=False, beasts=0, col=5, bells=False); keep('p_notice', 37, g)
    for f in range(4):                                                             # carp of silk that swim in the wind; the only fish anybody here has seen
        new(118, 128); g = 124; z.column(12, 6, g - 4, 5, RED); b(6, g - 5, 13, 5, STONE[3]); b(6, g - 5, 13, 1, STONE[6]); o(12, 5, 4, 4, GILT[4])
        for j, (y, n, c) in enumerate(((22, 84, RED), (48, 70, BLUE), (72, 56, AMBER))):
            for i in range(n):
                t = i / n; yy = y + math.sin(t * 5.2 - f * 1.57 + j) * 5 * t; h = 9 * (1 - t) ** .55 * (.8 + .4 * math.sin(math.pi * min(1, t * 1.6))) + 1.5
                if t > .86: h = 3 + (t - .86) * 52
                for q in range(int(-h), int(h) + 1): put(15 + i, yy + q, hexa(c, 3.6 - 1.6 * q / max(1, h) + (1.1 if .16 < t < .82 and (i + (q % 4 > 1) * 3) % 6 == 0 else 0) - (1.2 if t < .04 else 0)))
            o(24, y + math.sin(.5 - f * 1.57 + j) * .6 - 2, 3, 3, WHITE[6]); put(24, y - 2, INK); put(25, y - 2, INK); b(13, y - 7, 3, 14, GILT[4])
        keep(f'p_carp-{f}', 12, g)
    new(84, 60); g = 56; b(6, g - 18, 72, 18, DARKWOOD[2]); b(6, g - 20, 72, 3, DARKWOOD[5]); b(6, g - 20, 72, 1, DARKWOOD[6])          # little trees in trays
    for x, c, s in ((20, BLUE, 3), (43, WHITE, 6), (64, JADE, 9)): b(x - 10, g - 25, 20, 6, c[2]); b(x - 10, g - 25, 20, 1, c[5]); pine(x, g - 25, 26, s, .4 * (-1) ** s)
    keep('p_trays', 42, g)
    new(66, 30); g = 26; b(4, g - 12, 58, 5, STONE[4]); b(4, g - 12, 58, 1, STONE[6]); [b(x, g - 7, 9, 7, STONE[2]) or b(x, g - 7, 3, 7, STONE[4]) for x in (9, 48)]; keep('p_bench', 33, g)
    new(66, 56); g = 52; [(o(12 + i * 14, g - 9, 9, 9, 'a4804a'), o(11 + i * 14, g - 10, 8, 8, 'cfae6c'), b(6 + i * 14, g - 19, 13, 3, 'e6cf92'), poly([(6 + i * 14, g - 18), (12 + i * 14, g - 27), (18 + i * 14, g - 18)], c), l([(7 + i * 14, g - 19), (12 + i * 14, g - 26)], light(c, .4))) for i, c in enumerate(('d8402f', 'e0a030', '7a9a3a', '8a3a5a'))]; keep('p_sacks', 33, g)
    new(112, 104); g = 98; b(14, g - 13, 84, 13, DARKWOOD[2]); b(14, g - 13, 84, 2, DARKWOOD[6]); b(14, g - 11, 84, 1, DARKWOOD[1]); [b(x, g - 10, 1, 10, DARKWOOD[1]) for x in range(24, 98, 12)]; b(12, g - 15, 88, 3, RED[3]); b(12, g - 15, 88, 1, RED[5]); [poly([(x, g - 12), (x + 5, g - 8), (x + 10, g - 12)], RED[2 + (x // 11) % 2]) for x in range(13, 98, 11)]
    for x, y, r in ((56, 92, 0), (30, 58, 0), (83, 62, 0)): l([(x, g - 14), (x, g - y + 12)], DARKWOOD[1], 3); l([(x - 1, g - 14), (x - 1, g - y + 12)], DARKWOOD[5], 1)
    brolly(56, g - 64, 27, AMBER, 1); brolly(30, g - 38, 23, ROSE, 2); brolly(83, g - 42, 22, BLUE, 3)
    for i, c in enumerate((JADE, PLUM, RED)): x = 48 + i * 8; poly([(x - 2, g - 15), (x + 2, g - 15), (x + 3, g - 28), (x, g - 33), (x - 3, g - 28)], c[2]); l([(x - 1, g - 16), (x - 1, g - 29)], c[5], 1); b(x, g - 36, 1, 4, GILT[4])
    keep('p_parasols', 56, g)
    new(60, 58); g = 54; b(8, g - 24, 44, 24, STONE[2]); b(8, g - 24, 44, 1, STONE[5]); b(8, g - 24, 14, 24, STONE[3]); b(22, g - 14, 16, 12, GLOW[1]); o(30, g - 6, 7, 5, GLOW[3]); o(30, g - 5, 4, 3, GLOW[5]); lamp(30, g - 7, 34, 'f'); b(12, g - 38, 36, 14, 'b98a4a'); b(12, g - 38, 36, 2, 'ecc886'); b(12, g - 31, 36, 1, '7a5228'); smoke(30, g - 42, 3, 4); keep('p_stove', 30, g)
    for n, R, step in (('p_rail', MARBLE, 17), ('p_railred', RED, 13)): new(100, 26); rail(2, 98, 23, 13, step, R); keep(n, 50, 23)
    new(30, 48); g = 44; o(15, g - 6, 13, 6, STONE[2]); o(15, g - 7, 12, 5, STONE[4]); b(11, g - 32, 8, 26, DARKWOOD[2]); b(11, g - 32, 3, 26, DARKWOOD[5]); b(9, g - 35, 12, 4, GILT[3]); b(9, g - 35, 12, 1, GILT[5]); [b(10, g - 18 + i * 3, 10, 2, 'd8c090') for i in range(3)]; keep('p_mooring', 15, g)
    new(20, 24); o(10, 12, 9, 9, INK); o(9, 11, 7, 7, '3a3c5c'); poly([(6, 8), (13, 8), (13, 10), (9, 10), (9, 12), (13, 12), (13, 16), (6, 16), (6, 14), (10, 14), (10, 13), (6, 13)], '8a8cb0'); keep('p_seal', 10, 12)      # the seal of the black book


# ---- on the water ------------------------------------------------------------------------------------------------------------------------------------------------
def leaf(x, y, r, seed):
    px = kit.im.load(); W, H = kit.im.size; a0 = random.Random(seed).uniform(0, 6)
    for yy in range(int(y - r * .6), int(y + r * .6) + 1):
        for xx in range(int(x - r), int(x + r) + 1):
            u, v = (xx - x) / r, (yy - y) / (r * .6); q = math.hypot(u, v); a = (math.atan2(v, u) - a0) % 6.283
            if q < 1 and a > .5 and 0 <= xx < W and 0 <= yy < H: px[xx, yy] = tone(JADE[:2] + LEAF[2:], 3.4 - u * .8 - v * .8 + (.9 if q > .84 else 0) + (.7 if int(a * 3.2) % 2 == 0 and q > .2 else 0))
    b(x - r * .8, y + r * .6, r * 1.6, 1, '1c4a5c')


def paperlotus(x, y, c=('e27a9c', 'ffd0dc', 'fff4f0')):
    o(x, y + 1, 9, 3, '1c4a5c'); [poly([(x + q * 3 - 3, y), (x + q * 5, y - 8 + abs(q) * 2), (x + q * 3 + 3, y)], c[0]) or poly([(x + q * 3 - 2, y), (x + q * 4.6, y - 6 + abs(q) * 2), (x + q * 3 + 2, y)], c[1]) for q in (-2, 2, -1, 1, 0)]; o(x, y - 4, 2.4, 3, GLOW[4]); put(x, y - 6, GLOW[5]); lamp(x, y - 4, 24)


def t_water():
    for i, spots in enumerate((((20, 14, 14), (46, 20, 17), (34, 30, 10)), ((18, 12, 12), (40, 14, 15)), ((24, 16, 18), (50, 26, 12), (16, 30, 9), (62, 12, 10)), ((14, 10, 10),))):
        w = max(a + r for a, _, r in spots) + 5; h = max(int(e + r * .6) for _, e, r in spots) + 5; new(w, h); [leaf(a, e, r, i * 5 + j) for j, (a, e, r) in enumerate(spots)]; keep(f'w_pads{i}', w / 2, h / 2)
    for i, c in enumerate((('e27a9c', 'ffd0dc', 'fff4f0'), ('e0a040', 'ffe08a', 'fff8dc'), ('8a6ac0', 'd8c0f0', 'f8f0ff'))): new(26, 18); paperlotus(13, 13, c); keep(f'w_lotus{i}', 13, 13)
    for f in range(4):
        new(60, 16); [b(30 - w / 2 + s * (4 + f * 5), 4 + i * 4, w, 1, c) for i, (w, c) in enumerate(((16 - f * 3, 'cfeaf0'), (24 - f * 4, 'a4d4e4'), (12 - f * 2, 'cfeaf0'))) for s in (-1, 1)]; keep(f'w_ripple-{f}', 30, 8)


def hull(cx, g, w, h, R=DARKWOOD, up=18, trim=RED):
    """A boat from the side: planks that bend up at both ends. g is the line of the water."""
    px = kit.im.load(); W, H = kit.im.size; hw = w / 2
    top = lambda u: g - h - up * abs(u) ** 2.6; low = lambda u: g + 3 - (h + up) * .92 * max(0, abs(u) - .55) ** 1.5 * 2.3
    for x in range(int(cx - hw), int(cx + hw) + 1):
        u = (x + .5 - cx) / hw; t, e = top(u), low(u)
        for y in range(int(t), int(e) + 1):
            if not (0 <= x < W and 0 <= y < H): continue
            v = (y - t) / max(1, e - t); px[x, y] = tone(R, 4.2 - 2.4 * v - .7 * u - (1.3 if int(v * 4.0 + 40) != int((y - 1 - t) / max(1, e - t) * 4.0 + 40) else 0) + (noise(x / 9, y / 2, 3) - .5) * .8)
        b(x, t - 1, 1, 2, trim[4]); b(x, t + 1, 1, 1, trim[1]); put(x, t - 1, GILT[4] if x % 7 < 3 else trim[4])
        if e >= g: b(x, g + 3, 1, 1, 'cfeaf0'); x % 5 and b(x, g + 4, 1, 1, '6fb0c8')
    return top


def cargo(kind, cx, y, half):
    """What a merchant has on the boat; y is the deck."""
    if kind == 'fruit': fruit(cx + 4, y); b(cx - 40, y - 1, 88, 5, 'b8803a'); b(cx - 40, y - 1, 88, 1, 'e8bc78')
    elif kind == 'lantern': [b(cx + x, y - 46, 3, 46, DARKWOOD[4]) for x in (-34, 38)]; b(cx - 38, y - 48, 84, 3, DARKWOOD[5]); [lantern(cx - 28 + i * 12, y - 46, (5, 6, 5, 6, 5, 6)[i], (RED, AMBER, PLUM, JADE, ROSE, AMBER)[i]) for i in range(6)]; [lantern(cx - 20 + i * 18, y - 22, 6, (BLUE, RED, AMBER)[i], False, string=0) for i in range(3)]
    elif kind == 'silk':
        for i, c in enumerate((ROSE, BLUE, AMBER, JADE, PLUM)): x = cx - 34 + i * 15; b(x, y - 34 + i % 2 * 5, 12, 34 - i % 2 * 5, c[3]); b(x, y - 34 + i % 2 * 5, 3, 34 - i % 2 * 5, c[5]); b(x + 9, y - 34 + i % 2 * 5, 3, 34 - i % 2 * 5, c[1]); o(x + 5.5, y - 34 + i % 2 * 5, 6, 3, c[4]); o(x + 5.5, y - 34 + i % 2 * 5, 2, 1, c[1])
        silk(cx + 34, y - 26, 16, 30, WHITE, 3)
    elif kind == 'dumpling': dumplings(cx + 2, y); smoke(cx + 2, y - 28, 4, 3); smoke(cx + 30, y - 34, 3, 5)
    elif kind == 'tea':                                                            # a cabin of matting
        px = kit.im.load()
        for x in range(-36, 41):
            t = (x - 2) / 38.5; h = 36 * max(0, 1 - t * t) ** .5
            for j in range(int(h)): put(cx + x, y - j, hexa(AMBER, 3.2 - t * 1.3 + (.8 if (x + j) % 4 < 2 else -.4) + (.9 if j > h - 3 else 0) - (1.6 if x % 19 == 0 else 0)))
        b(cx - 14, y - 22, 30, 22, DARKWOOD[0]); z.paper(round(cx - 12), round(y - 20), 26, 20); o(cx + 1, y - 7, 6, 5, JADE[3]); o(cx, y - 8, 3, 2, JADE[5]); b(cx - 1, y - 14, 4, 2, GILT[4]); lamp(cx + 1, y - 12, 34); [b(cx + 42, y - 6 - i * 6, 10, 5, (DARKWOOD, RED)[i % 2][3]) for i in range(3)]
    elif kind == 'spice': [(o(cx - 32 + i * 17, y - 7, 9, 8, 'a4804a'), o(cx - 33 + i * 17, y - 8, 8, 7, 'cfae6c'), poly([(cx - 39 + i * 17, y - 13), (cx - 32 + i * 17, y - 25), (cx - 25 + i * 17, y - 13)], c), l([(cx - 38 + i * 17, y - 14), (cx - 32 + i * 17, y - 24)], light(c, .4)), b(cx - 40 + i * 17, y - 14, 16, 3, 'e6cf92')) for i, c in enumerate(('d8402f', 'e0a030', 'b4561c', '7a9a3a', 'e8d8a8'))]
    else: [jar(cx - 32 + i * 17, y + 1 - i % 2 * 2, (9, 7, 10, 7, 9)[i], (BLUE, WHITE, JADE, ROSE, BLUE)[i], (DARKWOOD[4], None, RED[3], None, DARKWOOD[4])[i]) for i in range(5)]


BOATS = ('fruit', 'lantern', 'silk', 'dumpling', 'tea', 'spice', 'jars')


def t_boats():
    paint = dict(fruit=(DARKWOOD, RED), lantern=(RED, AMBER), silk=(PLUM, ROSE), dumpling=(DARKWOOD, BLUE), tea=(JADE, AMBER), spice=(DARKWOOD, AMBER), jars=(BLUE, RED))
    for k in BOATS:
        R, T = paint[k]; new(172, 104); g = 88; cx = 86; hull(cx, g, 160, 15, R, 17, T); cargo(k, cx + 10, g - 13, 40); top = hull_front(cx, g, 160, 15, R, 17, T); lantern(cx + 73, g - 46, 5, AMBER, string=2); keep(f'b_{k}', cx, g)
        new(70, 134); long_hull(35, 8, 108, R, T); cargo_long(k, 35, 34); keep(f'b_{k}_long', 35, 72)
    for f in range(4):                                                             # the long oar at the stern
        new(64, 60); a = (-.50, -.28, -.06, -.28)[f]; x0, y0 = 40, 12; x1, y1 = x0 - 34 + f % 2 * 3, y0 + 40 + (f == 1) * 3 - (f == 3) * 5; l([(x0 + 6, y0 - 7), (x1, y1)], DARKWOOD[1], 4); l([(x0 + 5, y0 - 8), (x1 - 1, y1 - 1)], DARKWOOD[5], 1); poly([(x1 - 4, y1 - 4), (x1 + 4, y1 - 6), (x1 - 2, y1 + 8), (x1 - 8, y1 + 7)], DARKWOOD[4]); keep(f'b_oar-{f}', x0, y0)
    for f in range(4):
        new(190, 22); r = random.Random(f)
        for s in (-1, 1):
            for i in range(9): x = 95 + s * (60 + i * 3.4 + f * 1.4); b(x, 8 + i % 3 * 3 + (i > 5) * 2, r.randint(4, 11), 1, ('eafaf8', 'a4d4e4')[i % 2])
        [b(95 + r.uniform(-60, 60), 12 + r.randint(0, 6), r.randint(5, 14), 1, 'a4d4e4') for _ in range(8)]; keep(f'b_wake-{f}', 95, 8)
    barge()


def hull_front(cx, g, w, h, R, up, T):
    """The near side of the boat again, over the goods that stand in it."""
    keep_ = kit.im.copy(); kit.im.paste((0, 0, 0, 0), (0, 0, *kit.im.size)); hull(cx, g, w, h, R, up, T); near = kit.im.copy(); kit.im.paste(keep_, (0, 0)); kit.im.alpha_composite(near); kit.d = kit.ImageDraw.Draw(kit.im)


def long_hull(cx, y0, h, R, T):
    """The same boat on its way up or down the picture."""
    px = kit.im.load(); W, H = kit.im.size; wide = lambda t: 23 * max(0, 1 - abs(t * 2 - 1) ** 3.2) ** .5
    for y in range(y0, y0 + h):
        t = (y - y0) / h; w = wide(t)
        for x in range(int(cx - w), int(cx + w) + 1):
            u = (x + .5 - cx) / max(1, w); rim = abs(u) > .84 or t < .035; px[x, y] = tone(T, 4.4 - 1.5 * u) if rim else tone(R, 1.9 - .5 * u + (.8 if (y - y0) % 7 == 0 else 0) + (noise(x / 2, y / 6, 3) - .5))
    for y in range(int(y0 + h * .66), y0 + h + 9):                                 # its near end, seen from outside
        t = (y - 9 - y0) / h; w = wide(min(.999, max(0, t)))
        for x in range(int(cx - w), int(cx + w) + 1):
            tt = (y - y0) / h
            if tt >= 1 or abs(x + .5 - cx) > wide(tt): px[x, y] = tone(R, 3.6 - 1.4 * (x - cx) / max(1, w) - (1.2 if (y - y0) % 4 == 0 else 0))
    for x in range(cx - 14, cx + 15): x % 4 and put(x, y0 + h + 8 - abs(x - cx) // 5, 'cfeaf0')


def cargo_long(kind, cx, y):
    if kind in ('fruit', 'spice'):
        for j in range(3):
            for i in range(2): x, yy = cx - 9 + i * 18, y + 12 + j * 19; c = (('d8402f', 'e0a030'), ('b4561c', '7a9a3a'), ('a8c050', 'b04a7a'))[j][i]; o(x, yy, 9, 6, '8a5a2a'); o(x, yy - 1, 8, 5, 'cfae6c'); o(x, yy - 3, 7, 5, dark(c, .25)); o(x - 1, yy - 4, 5, 3.4, c); o(x - 2, yy - 6, 2, 1.4, light(c, .5))
    elif kind == 'lantern': [lantern(cx - 9 + (i % 2) * 18, y - 2 + i // 2 * 18, 7, (RED, AMBER, PLUM, JADE, ROSE, BLUE)[i], string=2) for i in range(6)]
    elif kind == 'silk': [(b(cx - 17, y + 2 + i * 11, 34, 9, c[3]), b(cx - 17, y + 2 + i * 11, 34, 3, c[5]), b(cx - 17, y + 9 + i * 11, 34, 2, c[1]), o(cx - 17, y + 6 + i * 11, 2, 4, c[1])) for i, c in enumerate((ROSE, BLUE, AMBER, JADE, PLUM))]
    elif kind == 'dumpling': [(o(cx + (i % 2) * 18 - 9, y + 14 + i // 2 * 20, 9, 5, '7a5228'), b(cx + (i % 2) * 18 - 18, y + 6 + i // 2 * 20, 18, 8, 'b98a4a'), o(cx + (i % 2) * 18 - 9, y + 6 + i // 2 * 20, 9, 5, 'ecc886'), [o(cx + (i % 2) * 18 - 13 + j * 4, y + 5 + i // 2 * 20, 2.4, 2, 'fffaf0') for j in range(3)]) for i in range(6)]
    elif kind == 'tea':
        for j in range(52): t = j / 52; [put(cx + x, y + j + 4 - (20 - abs(x)) * .5, hexa(AMBER, 3.4 - x / 14 + (.8 if (x + j) % 4 < 2 else -.4) - (1.4 if j % 17 == 0 else 0))) for x in range(-19, 20)]
        b(cx - 9, y + 46, 19, 12, DARKWOOD[0]); z.paper(cx - 7, y + 47, 15, 11); lamp(cx, y + 52, 28)
    else: [jar(cx - 9 + (i % 2) * 18, y + 18 + i // 2 * 19, 9 - i % 2, (BLUE, JADE, WHITE, ROSE, BLUE, AMBER)[i], (DARKWOOD[4], None)[i % 2]) for i in range(6)]


def barge():
    """The governor's barge: a dragon with a hall on its back."""
    bow, tail = hollow_dragon.prow(), hollow_dragon.stern(); new(282, 214); g = 196; cx = 132; kit.im.alpha_composite(tail, (cx - 126, g - 122)); hull(cx, g, 208, 22, RED, 14, GILT[:1] + GILT)
    for i in range(20): x = cx - 80 + i * 8.3; o(x, g - 9 + i % 2 * 5, 5, 4, GILT[2]); o(x - .6, g - 10 + i % 2 * 5, 4, 3, GILT[3]); put(x - 1, g - 12 + i % 2 * 5, GILT[5])
    y = g - 22; b(cx - 66, y - 6, 128, 6, DARKWOOD[4]); b(cx - 66, y - 6, 128, 1, DARKWOOD[6]); rail(cx - 70, cx + 62, y, 11, 12, RED); f = y - 5
    z.lattice(cx - 50, f - 40, 24, 34, 'ice'); z.lattice(cx + 22, f - 40, 24, 34, 'ice'); z.paper(cx - 22, f - 44, 40, 42); lamp(cx - 2, f - 22, 60); [column(cx + q, f - 48, f, 5) for q in (-54, -24, 20, 50)]; z.beam(cx - 58, cx + 54, f - 55, 8); z.brackets(cx - 58, cx + 54, f - 65, 15, 10)
    t = roof(cx - 2, f - 65, 158, 28, 'amber', .5, 13, crest=None, beasts=2); b(cx - 24, t - 6, 44, 18, RED[1]); [(b(cx - 21 + i * 14, t + 1, 10, 8, GILT[2]), b(cx - 20 + i * 14, t + 2, 8, 7, GLOW[4]), b(cx - 17 + i * 14, t + 2, 1, 7, GILT[2]), b(cx - 20 + i * 14, t + 5, 8, 1, GILT[2])) for i in range(3)]; z.brackets(cx - 26, cx + 22, t - 6, 14, 6); roof(cx - 2, t - 6, 80, 24, 'amber', .4, 11, crest='pearl', beasts=1); rail(cx - 70, cx + 62, y + 2, 11, 12, RED)
    [lantern(cx + q, f - 54, 6, (RED, AMBER)[i % 2]) for i, q in enumerate((-72, -38, 34, 68))]; kit.im.alpha_composite(bow, (cx + 46, g - 158)); hull_front(cx, g, 208, 22, RED, 14, GILT[:1] + GILT); [(o(x, g - 9 + i % 2 * 5, 5, 4, GILT[2]), o(x - .6, g - 10 + i % 2 * 5, 4, 3, GILT[3]), put(x - 1, g - 12 + i % 2 * 5, GILT[5])) for i in range(20) for x in [cx - 80 + i * 8.3]]
    rail(cx - 70, cx + 62, y + 2, 11, 12, RED); keep('b_barge', cx, g - 12)


def brolly(cx, y, r, c, seed=1):
    """An open parasol of oiled paper seen from the front; y is the lower edge of its middle."""
    h = r * .72
    for i in range(-r, r + 1):
        a = math.asin(max(-1, min(1, i / (r + .5)))); rib = (a / math.pi + .5) * 7; fold = rib - math.floor(rib); top = h * math.cos(a) ** .8; low = 3.2 * math.sin(math.pi * fold) - 3
        for j in range(int(-top), int(-low) + 1):
            q = -j / max(1, h); d = math.hypot(i / r, (j + 2) / h); t = 3.7 - 1.25 * i / r + .55 * q - (1.5 if fold < .10 else 0) + (.7 if .10 <= fold < .22 else 0) + (.35 if int(rib) % 2 else -.15); band = .60 < d < .70 or d > .93
            put(cx + i, y + j, hexa(GILT if band else c, t + (.2 if band else 0)))
    r_ = random.Random(seed)
    for k in range(5): u = (k - 2) * .36; x = cx + math.sin(u) * r * .82; yy = y - h * (.50 + .12 * math.cos(u * 2)); blossom(x, yy, 3, (WHITE[4], WHITE[6]) if k % 2 == 0 else (ROSE[5], WHITE[6]))
    b(cx - 2, y - h - 3, 4, 4, GILT[3]); b(cx - 2, y - h - 3, 2, 3, GILT[5]); b(cx - 1, y - h - 6, 2, 3, RED[3])


def ting(x, g):
    """A pavilion for looking at the moon: five steps up, a bench round it, and a table with one cup too many."""
    z.terrace(x - 58, g, 116, 14); b(x - 54, g - 17, 108, 4, MARBLE[4]); b(x - 54, g - 17, 108, 1, MARBLE[6]); f = g - 16
    [b(x - 42, f - 50 + i, 84, 1, mix('24405a', '6aa0a0', i / 46)) for i in range(46)]; bamboo(x - 24, f - 4, 42, 4, 3, 10); bamboo(x + 26, f - 4, 38, 3, 8, 9)
    b(x - 44, f - 14, 88, 3, RED[4]); b(x - 44, f - 14, 88, 1, RED[6]); [b(x - 42 + i * 7, f - 11, 2, 8, RED[2]) for i in range(13)]; b(x - 44, f - 4, 88, 3, RED[2])
    o(x, f - 8, 13, 5, STONE[3]); o(x - 1, f - 9, 12, 4, STONE[5]); b(x - 3, f - 7, 6, 7, STONE[2]); o(x - 3, f - 13, 4, 3, JADE[4]); b(x + 4, f - 13, 4, 3, WHITE[5]); b(x + 4, f - 13, 4, 1, BLUE[3])
    [z.column(x + q, f - 56, f + 1, w, RED) for q, w in ((-46, 7), (46, 7), (-22, 5), (22, 5))]; z.beam(x - 50, x + 50, f - 64, 8); z.brackets(x - 50, x + 50, f - 74, 14, 10)
    t = roof(x, f - 74, 142, 30, 'jade', .30, 15, crest='gourd', beasts=2); [lantern(x + q, f - 62, 6, (RED, AMBER)[abs(q) < 40]) for q in (-58, -33, 33, 58)]; lantern(x, f - 63, 8, AMBER, string=5); lamp(x, f - 48, 70)
    [b(x - 15, f + 2 + i * 4, 30, 4, MARBLE[5 - i]) or b(x - 15, f + 2 + i * 4, 30, 1, MARBLE[6]) for i in range(3)]


def t_garden():
    new(174, 164); ting(87, 158); keep('p_ting', 87, 158)
    for n, w, lamps_ in (('p_teafront0', 46, ()), ('p_teafront1', 302, (3, 9, 15, 21))):   # the rails in front of the bridge to the teahouse
        new(w + 12, 46); g = 42; rail(6, w + 6, g, 13, 14, RED); step = w / max(1, round(w / 14))
        for i in lamps_: x = round(6 + i * step); b(x - 1, g - 28, 3, 16, DARKWOOD[4]); b(x - 1, g - 28, 1, 16, DARKWOOD[6]); lantern(x, g - 36, 5, (RED, AMBER)[i % 2], string=1); b(x - 3, g - 29, 7, 1, GILT[4])
        keep(n, 6, g)


# ---- the dragon that dances, and what flies ----------------------------------------------------------------------------------------------------------------------
def t_dance():
    import hollow_dragon; hollow_dragon.paint()
    for i, c in enumerate((AMBER, ROSE, PLUM)): new(26, 34); poly([(5, 4), (21, 4), (24, 24), (2, 24)], c[3]); poly([(6, 5), (14, 5), (13, 23), (4, 23)], c[5]); o(13, 22, 9, 4, GLOW[4]); o(13, 23, 6, 3, GLOW[5]); b(4, 25, 18, 1, c[1]); b(11, 26, 5, 3, GLOW[3]); lamp(13, 16, 34); keep(f's_sky{i}', 13, 28)
    for i, c in enumerate((RED, BLUE, AMBER)): new(44, 74); poly([(22, 4), (38, 22), (22, 44), (6, 22)], c[2]); poly([(22, 6), (35, 22), (22, 22), (9, 22)], c[4]); l([(22, 5), (22, 43)], GILT[4]); l([(7, 22), (37, 22)], GILT[4]); blossom(22, 22, 5, (GILT[3], GILT[5])); [b(20 + math.sin(j * .9) * 4, 45 + j * 3, 5, 2, c[4 + j % 2]) for j in range(8)]; keep(f's_kite{i}', 22, 22)
    for i, c in enumerate((GLOW, ROSE, JADE, PLUM)):
        for f in range(6):
            new(104, 104); r = random.Random(i * 9 + 2); q = (6, 20, 32, 41, 47, 50)[f]
            for j in range(30):
                a = j / 30 * 6.283 + r.uniform(-.08, .08); d = q * r.uniform(.72, 1.0); x, y = 52 + math.cos(a) * d, 52 + math.sin(a) * d + f * f * .35; k = min(5, 5 - f // 2 + r.randint(0, 1))
                if f < 4 or j % (f - 2) == 0: b(x, y, 2 if f < 4 else 1, 2 if f < 4 else 1, c[min(len(c) - 1, k)]); f in (1, 2, 3) and l([(52 + math.cos(a) * d * .6, 52 + math.sin(a) * d * .6), (x, y)], c[max(1, k - 1)])
            f == 0 and o(52, 52, 5, 5, 'fffbe4'); lamp(52, 52, 60 if f < 4 else 24); keep(f's_fire{i}-{f}', 52, 52)
    for f in range(3): new(12, 12); c = (('f29ab2', 'ffd8e2'), ('f8b8c8', 'fff0f4'), ('e27a9c', 'ffc4d4'))[f]; poly([(2, 6), (6, 2), (10, 5), (6, 9)], c[0]); poly([(3, 6), (6, 3), (8, 5), (6, 7)], c[1]); keep(f's_petal{f}', 6, 6)


THINGS = dict(lamps=t_lamps, plums=t_plums, stones=t_stones, goods=t_goods, water=t_water, boats=t_boats, garden=t_garden, dance=t_dance)

if __name__ == '__main__':
    a = sys.argv[1:]; look([n for n in a if n in THINGS] or list(THINGS), THINGS, os.environ.get('LOOK', 'hollow_things.png'), 1600, '#7f9a94')
