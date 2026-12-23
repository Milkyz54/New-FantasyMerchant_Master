"""The lake shore: coconut palms, beach things, boats, the lighthouse and the animals."""
from kit import *
from clay import Clay, scales
from leaves import LEAF, ramp, sprigs, boulder
import kit, tudor

PALM_BARK = ramp('24110f 45241a 6d4023 95602f ba8547 dcb272')
NUT = ramp('2a1210 4d2616 7a4422 a86a34 d29a58')


PALM_LEAF = (ramp('0c2822 164330 22643a 379048 66b550 a6d65c e2f286'), ramp('0b2a2a 14473a 1f6a46 2f9152 57b45a 93d066 d6ee8a'))


def frond(x, y, angle, length, tone, cols, wind=0.0, wide=1.0):
    """One feathered leaf: a rib that rises, bends over and hangs, with a fringe of small leaves falling from both sides of it."""
    ca, sa = math.cos(angle), math.sin(angle); n = int(length); pts = []; fall = length * (.40 + .34 * max(0, -sa))
    for i in range(n + 1): t = i / n; pts.append((x + ca * length * t * (1.04 - .12 * t) + wind * t * t, y + sa * length * .86 * t + fall * t ** 2.5))
    top = len(cols) - 1; ink_ = {}
    def put(a, e, k): ink_[round(a), round(e)] = k
    for under in (True, False):                                        # the hanging fringe first, then the one that catches the light
        for i in range(2, n + 1):
            t = i / n; px, py = pts[i]; qx, qy = pts[max(0, i - 2)]; dx, dy = px - qx, py - qy; m = math.hypot(dx, dy) or 1; dx, dy = dx / m, dy / m
            w = wide * (2 + 11.5 * math.sin(math.pi * min(1, .07 + .90 * t)) ** .8) * length / 52
            side = 1 if (dx >= 0) == under else -1; nx, ny = -dy * side, dx * side
            if under: ux, uy = dx * .75 + nx * .75, dy * .75 + ny * .75 + .30; k0 = tone - .8
            else: ux, uy = dx * .95 + nx * .55, dy * .95 + ny * .55 + .12 * t; w *= .78; k0 = tone + .8
            m = math.hypot(ux, uy); ux, uy = ux / m, uy / m; band = (i // 2) % 3; w *= (1.12, .96, .66)[band] * random.uniform(.94, 1.06); lift = (.55, 0, -1.25)[band]
            for s in range(int(w) + 1):
                f = s / max(1, w); put(px + ux * s, py + uy * s + f * f * 2.0, k0 + lift - (1.0 * f if under else .2 * f))
    for i, (px, py) in enumerate(pts): put(px, py, tone + 2.0 - 1.2 * i / n)
    for (a, e) in ink_:                                                # the shade it throws on what hangs below it
        if (a, e + 2) not in ink_ and 0 <= a < kit.im.width and 0 <= e + 2 < kit.im.height and kit.im.getpixel((a, e + 2))[3] > 200: b(a, e + 1, 1, 2, cols[0])
    for (a, e), k in ink_.items(): b(a, e, 1, 1, cols[max(0, min(top, int(k + random.random() * .5)))])


def palm(name, W, H, lean, seed, size=1.0, frames=4, tall=1.0, dry=False, nuts=4):
    """A coconut palm in the manner of the other trees: small lit leaves over their own shade, a ringed trunk and no outline."""
    cols = PALM_LEAF[seed % 2]; back = [mix(q, '0b2a34', .38) for q in cols]
    for f in range(frames):
        random.seed(seed); begin(W, H); g = H - 6; bx = W / 2 - lean * .55; tx = W / 2 + lean * .45; ty = 46 * size; n = round((g - ty)); wind = 2.4 * math.sin(f * math.tau / frames); shade(bx + 5, g + 1, 20, 4)
        for i in range(n):                                             # ring over ring, bending more towards the top
            t = i / n; x = bx + (tx - bx) * t ** 1.8 + wind * .30 * t * t; y = g - i; w = (5.0 - 2.1 * t) * (1 + .12 * (i % 6 == 5)) + 3.4 * max(0, 1 - i / 7) ** 1.5; a, e = round(x - w), round(x + w)
            for q in range(a, e + 1):
                u = (q - a) / max(1, e - a); k = 4.9 - 4.6 * u ** .9 + (-1.5 if i % 6 == 0 else .55 if i % 6 == 5 else 0) + (random.random() - .5) * .8 - (1.7 if i > n - 10 else 0); b(q, y, 1, 1, PALM_BARK[max(0, min(5, int(k)))])
        cx, cy = tx + wind * .30, ty; R0 = 57 * size
        for a, q in ((-2.62, .90), (-.50, .90), (-2.05, .82), (-1.08, .84), (-1.56, .72)): frond(cx, cy + 1, a, R0 * q, 2.0, back, wind * .7, .9)
        for a, q in ((2.70, .80), (.46, .80), (2.25, .62), (.92, .62)): frond(cx, cy + 2, a, R0 * q, 2.3, cols, wind * .5, .8)
        spots = [(-5, 6), (5, 7), (0, 9), (8, 3), (-8, 3)][:nuts]
        for a, e in spots:
            for j in range(-4, 5):
                for i in range(-4, 5):
                    if i * i + j * j <= 14: b(cx + a + i, cy + e + j, 1, 1, NUT[max(0, min(4, int(2.4 - i * .42 - j * .5)))])
        for a, q in ((-3.10, 1.0), (-.04, 1.0), (-2.68, 1.0), (-.46, 1.0), (-2.24, .84), (-.90, .86), (-1.82, .60), (-1.28, .56)):
            use = LEAF['gold'] if dry and a == -.04 else cols; frond(cx, cy, a + random.uniform(-.07, .07), R0 * q, 3.7 - .6 * (math.cos(a) > 0), use, wind)
        for i in range(6): b(cx - 3 + i, cy - 1 - (i % 2), 1, 2, cols[5])
        sprigs(bx, g + 2, 13, 13); keep(f'{name}-{f}', round(bx), g + 1)


def low_growth():
    for i, (leaf, petal) in enumerate((('2f8f4f', 'f2557a'), ('2f8f4f', 'ffb03a'), ('2c7f5c', 'fff4e2'))):       # hibiscus
        random.seed(50 + i); begin(46, 36); g = 32
        for x, y, r in ((14, 20, 10), (31, 20, 10), (23, 15, 12)): o(x, y, r, r * .85, dark(leaf, .3)); o(x - 1, y - 2, r - 2, r * .65, leaf); o(x - 3, y - 4, r * .5, r * .3, light(leaf, .3))
        for _ in range(40): x, y = R(6, 38), R(8, 28); kit.im.getpixel((x, y))[3] and l([(x, y), (x + R(-3, 3), y + 3)], pick([dark(leaf, .2), light(leaf, .35), leaf]))
        for x, y in ((11, 17), (22, 10), (33, 16), (18, 23), (29, 25)):
            for a in range(5): t = a * 1.257 - 1.57; o(x + 2.6 * math.cos(t), y + 2.4 * math.sin(t), 1.8, 1.8, petal)
            b(x, y, 1, 1, dark(petal, .5)); b(x, y - 1, 1, 1, 'ffe36a')
        outline(); shade(23, g, 18, 3); keep(f'hibiscus{i}', 23, g)
    for i in range(3):                                                                                      # dune grass
        random.seed(70 + i); begin(34, 26)
        for _ in range(22): x = R(9, 25); l([(x, 23), (x + R(-9, 9), R(2, 14))], pick(['5d9a45', '8fbf52', 'b8d36a', '4a8040', 'd8dd8a']))
        shade(17, 23, 11, 2); keep(f'dunegrass{i}', 17, 23)
    for i in range(3):                                                                                      # shore boulders
        random.seed(80 + i); W = (52, 38, 64)[i]; begin(W, 36); g = 32
        for x, r in ((W * .36, W * .3), (W * .7, W * .22)):
            y = g - r * .62; o(x, y, r, r * .68, '6b6478'); o(x - 1, y - 2, r - 2, r * .52, '8f8794'); o(x - r * .2, y - r * .3, r * .55, r * .22, 'b9b0b2'); o(x - r * .3, y - r * .38, r * .3, r * .1, 'ddd4c8')
            for _ in range(5): q = x + R(-int(r * .6), int(r * .6)); l([(q, y), (q + R(-3, 3), y + R(3, 7))], '4f495f')
        for _ in range(5): x = R(8, W - 10); o(x, g - 2, 3, 1.5, '4b8b5a')
        outline(); shade(W / 2, g, W * .42, 3); keep(f'boulder{i}', W // 2, g)


def beach_things():
    for i, (a, z) in enumerate((('e8574f', 'fff4e2'), ('2f9fb8', 'ffe9a8'), ('f0a030', 'fff4e2'))):               # parasol over a towel
        begin(78, 78); g = 70
        poly([(14, g - 4), (48, g - 10), (62, g - 1), (26, g + 6)], ink); poly([(16, g - 4), (48, g - 9), (59, g - 1), (27, g + 4)], a)
        for k in range(3): t = .2 + k * .28; poly([(16 + 32 * t, g - 4 - 5 * t), (20 + 32 * t, g - 5 - 5 * t), (31 + 32 * t, g + 4 - 5 * t), (27 + 32 * t, g + 4 - 5 * t)], z)
        o(24, g - 3, 5, 2.6, ink); o(24, g - 3.6, 4, 2, light(z, .3))
        l([(40, g - 4), (44, 12)], ink, 4); l([(40, g - 4), (44, 12)], 'f6efe0', 2)
        rim = [(44 + 33 * math.cos(math.pi + k * math.pi / 8), 34 + 4 * math.sin(k * math.pi / 8)) for k in range(9)]
        dome = lambda x: 34 - 26 * math.sqrt(max(0, 1 - ((x - 44) / 33) ** 2))
        for x in range(12, 77):
            t = math.acos(max(-1, min(1, (44 - x) / 33))) * 8 / math.pi; k = min(7, int(t)); low = 34 + 4 * math.sin(t * math.pi / 8) - 3 * math.sin((t - k) * math.pi)
            for y in range(round(dome(x)), round(low) + 1):
                f = (y - 7) / 30; q = 4 + (t - 4) / max(.35, f) if f < 1 else t; col = a if int(max(0, min(7, q))) % 2 else z
                b(x, y, 1, 1, light(col, .35) if x < 34 and f < .5 else dark(col, .18) if x > 62 or y > low - 2 else col)
        b(43, 4, 3, 5, z); outline(); shade(46, g + 2, 24, 4); keep(f'parasol{i}', 40, g)
    begin(46, 34); g = 30; sand, sl, sd = 'e3b872', 'f7dc9f', 'b98a50'                                          # sandcastle
    for x, w, h in ((6, 9, 15), (31, 9, 15), (17, 12, 23)):
        b(x, g - h, w, h, sand); b(x, g - h, 3, h, sl); b(x + w - 2, g - h, 2, h, sd)
        for k in range(x, x + w, 4): b(k, g - h - 3, 2, 3, sl)
    b(10, g - 9, 26, 9, sand); b(10, g - 9, 26, 1, sl); o(23, g - 1, 3, 5, '7a5534'); b(20, g, 7, 3, sand); l([(23, g - 26), (23, g - 33)], wood); poly([(24, 0), (31, 2), (24, 5)], 'e8574f')
    for x in (13, 32): o(x, g - 5, 1.6, 1.4, 'ffb3a0')
    outline('7a5534'); shade(23, g, 21, 3); keep('sandcastle', 23, g)
    begin(68, 24); l([(6, 17), (30, 14), (60, 16)], '8a6a52', 8); l([(6, 15), (30, 12), (60, 14)], 'b69778', 4); l([(8, 14), (30, 11), (50, 12)], 'dcc4a4', 1); l([(24, 12), (18, 4)], '8a6a52', 4); l([(46, 13), (54, 5)], '8a6a52', 3); o(7, 16, 3, 4, 'c9ab88'); o(7, 16, 1.5, 2, '8a6a52'); outline(); shade(34, 20, 28, 3); keep('driftwood', 34, 20)
    begin(92, 46); g = 40                                                                                    # rowing boat pulled up on the sand
    poly([(3, 14), (88, 10), (76, 38), (18, 40)], '9c4a34'); poly([(5, 15), (86, 11), (83, 18), (9, 22)], 'f6efe0'); poly([(8, 22), (84, 18), (81, 25), (12, 29)], '2f8fa8'); poly([(10, 16), (82, 13), (74, 19), (18, 21)], '6b3f2a')
    for x in (28, 50, 68): b(x, 15, 6, 5, 'd9a066'); b(x, 15, 6, 1, 'f1c98d')
    for y in (31, 35): l([(16, y), (77, y - 3)], '7d3827')
    l([(34, 18), (60, 2)], 'c08a50', 3); o(62, 2, 5, 2.4, 'c08a50'); outline(); shade(48, g, 36, 4); keep('rowboat', 48, g)
    begin(58, 56); g = 51                                                                                    # drying nets
    for x in (6, 49): b(x, 6, 4, g - 6, oak); b(x, 6, 1, g - 6, hi)
    b(3, 8, 53, 3, oak); b(3, 8, 53, 1, hi)
    for x in range(9, 50, 4): l([(x, 11), (x + 3, 38 + 5 * math.sin(x * .3))], 'e9dcc0')
    for y in range(15, 40, 5): l([(9, y), (28, y + 4), (50, y)], 'cdbd9a')
    for x, col in ((12, 'e8574f'), (24, 'ffb03a'), (38, 'e8574f'), (46, '2f9fb8')): o(x, 41, 3, 3, col); b(x - 1, 39, 1, 1, 'ffffff')
    outline(); shade(29, g, 25, 3); keep('fishnets', 29, g)
    begin(48, 62); g = 57                                                                                    # surfboards against a rail
    for x, col, st in ((10, 'ffcf4a', 'e8574f'), (24, '3fb0c4', 'fff4e2'), (38, 'f58ab0', 'fff4e2')): o(x, 30, 6, 26, col); b(x - 1, 6, 2, 48, st); o(x - 2, 20, 1.6, 9, light(col, .6))
    b(2, 40, 44, 4, oak); b(2, 40, 44, 1, hi); outline(); shade(24, g - 1, 21, 3); keep('surfboards', 24, g)
    begin(26, 22); o(12, 12, 10, 8, 'fff4e2'); [poly([(12, 12), (12 + 10 * math.cos(k * 1.047), 12 + 8 * math.sin(k * 1.047)), (12 + 10 * math.cos(k * 1.047 + .52), 12 + 8 * math.sin(k * 1.047 + .52))], q) for k, q in enumerate(('e8574f', '3fb0c4', 'ffcf4a', 'e8574f', '3fb0c4', 'ffcf4a'))]; o(9, 8, 2.5, 1.6, 'ffffff'); outline(); shade(13, 20, 8, 1.6); keep('beachball', 13, 20)
    begin(40, 22); o(20, 12, 17, 8, 'b98a50'); o(20, 11.5, 15, 6.4, '6fd0d2'); o(18, 10, 10, 3, 'b4efe6'); o(28, 13, 2.4, 1.6, 'f2557a'); b(12, 12, 3, 2, 'ffb03a')
    for x, y in ((5, 12), (12, 5), (28, 5), (35, 11), (30, 18), (12, 18)): o(x, y, 3.6, 2.8, '8f8794'); b(x - 2, y - 2, 3, 1, 'ddd4c8')
    keep('tidepool', 20, 18)
    for i, t in enumerate((-.35, .4)):                                                                       # seashells and starfish pieces, flat
        begin(18, 12); o(6, 6, 4, 3, ['f6c9b0', 'fff0dc'][i]); [l([(6, 9), (6 + k * 2, 4)], ['d98d78', 'd9b48c'][i]) for k in (-1, 0, 1)]; o(13, 8, 2, 1.6, 'fff4e2'); keep(f'shells{i}', 9, 9)


def at_sea():
    for f in range(2):                                                                                       # lighthouse on its rocks
        begin(104, 178); g = 168; m = 52
        random.seed(5)
        for x, y, r in ((22, g - 6, 17), (82, g - 6, 17), (36, g - 15, 18), (68, g - 15, 18), (52, g - 7, 24)): o(x, y, r, r * .62, '5a5468'); o(x - 1, y - 2, r - 2, r * .46, '837b8a'); o(x - r * .2, y - r * .26, r * .5, r * .16, 'b9b0b2')
        for i in range(94):
            t = i / 94; y = g - 22 - i; w = 17 - 6 * t; col = 'e8574f' if (i // 19) % 2 else 'fff6e8'
            b(m - w, y, w * 2, 1, col); b(m - w, y, 4, 1, light(col, .5)); b(m + w - 6, y, 6, 1, dark(col, .22))
        door(m, g - 21, 11, 17, '2f6f8a') if False else (o(m, g - 34, 6, 7, ink), b(m - 6, g - 34, 12, 13, ink), o(m, g - 34, 5, 6, '2f6f8a'), b(m - 5, g - 34, 10, 12, '2f6f8a'), b(m + 2, g - 29, 2, 2, 'ffd24d'))
        for y in (g - 66, g - 92): b(m - 4, y, 8, 10, ink); b(m - 3, y + 1, 6, 8, 'ffdf80')
        y = g - 117; b(m - 16, y, 32, 5, '3a4a5c'); b(m - 16, y, 32, 1, '7d93a8')
        for x in range(m - 15, m + 16, 5): b(x, y - 6, 1, 6, '3a4a5c')
        b(m - 16, y - 7, 32, 1, '7d93a8'); b(m - 9, y - 19, 18, 19, '3a4a5c'); b(m - 7, y - 18, 14, 17, ['ffe98a', 'fffbe0'][f]); o(m, y - 9, 4, 5, 'ffffff'); b(m - 1, y - 18, 1, 17, '3a4a5c')
        poly([(m - 13, y - 19), (m, y - 33), (m + 13, y - 19)], 'c7433e'); poly([(m - 9, y - 20), (m, y - 31), (m - 2, y - 20)], 'f07a6a'); b(m - 1, y - 38, 2, 6, '3a4a5c'); outline()
        for k in range(18): x = 6 + k * 5.4; o(x, g + 1 + (k + f) % 2 * 2, 5, 2, ['ffffff', 'cdeff5'][(k + f) % 2])
        keep(f'lighthouse-{f}', m, g)
    for f in range(2):                                                                                       # little sailing boat
        begin(66, 80); y = 70 + f; poly([(6, y - 12), (60, y - 12), (50, y), (15, y)], 'a8512f'); poly([(6, y - 12), (60, y - 12), (58, y - 9), (8, y - 9)], 'f6efe0'); b(32, 6 + f, 3, y - 17, oak)
        poly([(37, 8 + f), (37, y - 16), (60, y - 16)], 'fff6e8'); poly([(37, 30 + f), (37, y - 16), (60, y - 16), (52, y - 28)], 'f2557a'); poly([(30, 14 + f), (30, y - 16), (12, y - 16)], 'ffe9a8'); poly([(33, 1 + f), (43, 4 + f), (33, 7 + f)], 'e8574f'); outline()
        for k in range(9): o(8 + k * 6, y + 1 + (k + f) % 2, 5, 2, ['ffffff', 'bfeaf0'][(k + f) % 2])
        keep(f'sailboat-{f}', 33, 72)
        begin(22, 30); y = 24 + f; o(11, y - 5, 8, 6, 'e8574f'); b(4, y - 7, 14, 3, 'fff6e8'); poly([(7, y - 10), (11, y - 22), (15, y - 10)], 'e8574f'); o(11, y - 22, 2, 2, 'ffe98a'); outline(); [o(3 + k * 4, y + 1 + (k + f) % 2, 3, 1.6, 'e8fafc') for k in range(5)]; keep(f'buoy-{f}', 11, 25)
    begin(120, 60); random.seed(9)                                                                           # sandy islet for a palm to stand on
    o(60, 34, 56, 21, 'cdeff5'); o(60, 33, 52, 18, 'd9b583'); o(59, 31, 48, 15, 'f0d39b'); o(54, 28, 32, 8, 'fbe8b8'); [b(R(20, 98), R(22, 42), R(2, 4), 1, pick(['d9b583', 'fff4d0'])) for _ in range(40)]; keep('islet', 60, 32)
    for i in range(2):                                                                                       # rocks awash
        random.seed(30 + i); begin(46, 30)
        for x, r in ((16, 11), (31, 8)): o(x, 20 - r * .4, r, r * .75, '5a5468'); o(x - 1, 18 - r * .4, r - 2, r * .52, '837b8a'); o(x - 2, 16 - r * .5, r * .5, r * .2, 'b9b0b2')
        outline(); [o(4 + k * 5, 23 + (k + i) % 2, 4, 2, ['ffffff', 'cdeff5'][k % 2]) for k in range(9)]; keep(f'searock{i}', 23, 24)
    for i, col in enumerate(('f2708a', 'ff9d5c', 'b77fd8')):                                                     # coral under the shallows
        random.seed(40 + i); begin(34, 28)
        for _ in range(9): x = R(12, 22); l([(17, 25), (x, 16), (x + R(-9, 9), R(4, 12))], mix(col, '4cc3cf', .32), 3)
        for _ in range(9): o(R(5, 29), R(5, 14), 2, 2, mix(light(col, .3), '7fe0d6', .25))
        keep(f'coral{i}', 17, 25)


GILT = ['7a3a10', 'c06c18', 'ee9c28', 'fcc84c', 'ffe88a', 'fffbd0']; FOAM = ['5a8ab0', '92c0d4', 'c4e6ea', 'e8faf6', 'ffffff', 'ffffff']; SEAFISH = ['143a6a', '1f64a0', '2f92cc', '54bce6', '9ce2f8', 'e8fdff']


def shore_life():
    q = Clay(30, 18); t = q.lump(z=-1); t.slab(GILT, [(7, 9), (1, 3), (3, 9), (1, 15)]); t.slab(GILT, [(11, 5), (17, 1), (19, 6)]); f_ = q.lump(gloss=1, tex=scales(.5, 4, 2), paint=lambda x, y: FOAM if y > 10.6 else None); f_.ball(SEAFISH, 15, 9, 9.4, 4.8); f_.limb(SEAFISH, (9, 9, 2.6), (5, 9, 1)); q.mark(20, 7, '1c1226', 2, 2); q.mark(20, 7, 'ffffff'); q.fire(); keep('leapfish', 14, 9)
    for f in range(4):
        begin(36, 22); r = 5 + f * 3; kit.d.ellipse((18 - r, 15 - r * .32, 18 + r, 15 + r * .32), outline=c('ffffff'), width=2 - f // 2)
        for k in range(5): t = -2.6 + k * .5; q = 4 + f * 3; f < 3 and o(18 + q * math.cos(t), 15 + q * 1.1 * math.sin(t) + f * f * .7, 1.6, 1.6, ['ffffff', 'dff7fb'][k % 2])
        keep(f'splash-{f}', 18, 15)
    # rollers out at sea and the foam that slides up the sand
    for f in range(4):
        begin(66, 12); n = [16, 26, 30, 20][f]; h = [1, 3, 3, 2][f]
        for x in range(-n, n + 1): y = 7 - h * math.cos(x / n * 1.5) - math.sin(x * .3); b(33 + x, y, 1, 2 if abs(x) < n * .7 else 1, 'ffffff'); b(33 + x, y + 2, 1, 1, 'a9ecf0')
        keep(f'roller-{f}', 33, 7)
    for f in range(4):
        begin(82, 26); q = [2, 6, 9, 5][f]; col = ['ffffff', 'ffffff', 'f2fdfd', 'dff7f8'][f]
        for x in range(82):
            e = min(1, x / 12, (81 - x) / 12); y = 13 - q * e + 1.6 * math.sin(x * .23 + 1) + 1.1 * math.sin(x * .61)
            for k in range(3 if f < 3 else 2): b(x, y + k, 1, 1, col)
            if (x + f * 3) % 7 < 3: b(x, y + 5 + (x // 7) % 3, 1, 1, 'ffffff')
            if (x + f) % 11 < 4: b(x, y + 9, 1, 1, 'd4f5f5')
        keep(f'surf-{f}', 41, 13)


def noland():
    """The fishmonger by the lake, in the manner of the town's houses: plank walls, a sea-green roof, nets and catch outside."""
    def extra(q, m):
        y = q.eave - 25; o(m, y, 9, 9, tudor.OAK[0]); o(m, y, 8, 8, 'f2ead8'); [poly([(m, y), (m + 9 * math.cos(t - .3), y + 9 * math.sin(t - .3)), (m + 9 * math.cos(t + .3), y + 9 * math.sin(t + .3))], 'd8483c') for t in (.785, 2.356, 3.927, 5.498)]; o(m, y, 4, 4, tudor.OAK[0]); o(m, y, 3, 3, '2c4a58')
        x = q.x0 + 8                                                                 # a net drying over the roof
        for a in range(0, 41, 5): l([(x + a, q.eave - 39), (x + a - 6, q.eave - 7 + round(4 * math.sin(a * .078)))], 'd8c08a')
        for e in range(0, 5): l([(x - e * 1.4 + a, q.eave - 37 + e * 7 + round((3 + e * .4) * math.sin(a * .078))) for a in range(0, 41, 4)], 'b89a60')
        for a in (0, 14, 27, 40): o(x + a, q.eave - 39, 2, 2, 'e8743c')
    def props(x0, x1, g):
        barrel(x0 + 12, g); o(x0 + 12, g - 15, 5, 3, '3d93ae'); poly([(x0 + 14, g - 16), (x0 + 20, g - 22), (x0 + 20, g - 13)], '6cc3d0')
        crate(x0 + 24, g, 17, 10, ['6cc3d0', 'a8dce4', '3d93ae']); crate(x1 - 38, g, 17, 10, ['e8834a', 'f0a878']); barrel(x1 - 12, g)
        for a, t, co in ((x1 - 16, x1 - 4, 'dca052'), (x1 - 10, x1 + 3, 'b8743c')): l([(a, g - 8), (t, g - 62)], tudor.OAK[0], 3); l([(a, g - 8), (t, g - 62)], co, 1); l([(t, g - 62), (t + 1, g - 40)], 'e8eef0')
    tudor.lodge('shop_Noland', 232, 1, 1, 'plank', 'plank', 'teal', 62, depth=26, label='NOLAND', sym='fish', goods=['6cc3d0', 'e8834a', 'f4d060'], cloth='c8463c', dormers=(.16, .84), gable=(.36, .69, 52), opening=None, double=True, extra=extra, props=props, seed=97, room=2, scale=1)


def make_beach():
    palm('palm0', 136, 136, 20, 11); palm('palm1', 130, 122, -24, 12, .94, dry=True); palm('palm2', 128, 158, 6, 13, 1.0, nuts=5); palm('palm3', 104, 92, 12, 14, .74, nuts=2)
    low_growth(); beach_things(); at_sea(); shore_life(); noland()
