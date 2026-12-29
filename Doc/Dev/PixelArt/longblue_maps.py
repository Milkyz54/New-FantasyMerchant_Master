"""The small maps of The Long Blue for the corner of the screen, and the marks that lie on them.

Map_Sea.png is an old sea chart in small: every island where Assets/Scripts/Sea/SeaMap.cs puts it, drawn larger than it is so that it can be told
from the others. Run from this folder with Pillow:  python3 longblue_maps.py
"""
import math, os, random, re, sys
from PIL import Image
import kit
from kit import b, l, o, poly

OUT = kit.OUT
WIDE, HIGH = 162, 103                                             # dots; one dot is 176 / 162 units of sea
rgb = lambda s: tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))
mix = lambda a, c, t: tuple(round(x + (y - x) * t) for x, y in zip(a, c))
SEA = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Scripts/Sea/SeaMap.cs'), encoding='utf-8').read()
ISLES = {n: tuple(map(float, q)) for n, *q in re.findall(r'new\("(\w+)", "[^"]*", (-?[\d.]+)f, (-?[\d.]+)f, ([\d.]+)f, ([\d.]+)f\)', SEA)}
spot = lambda x, y: ((x + 88) * WIDE / 176, (56 - y) * HIGH / 112)


class Chart:
    def __init__(s): s.im = Image.new('RGB', (WIDE, HIGH)); s.p = s.im.load(); s.dice = random.Random(4)

    def px(s, x, y, c):
        if 0 <= x < WIDE and 0 <= y < HIGH: s.p[int(x), int(y)] = rgb(c) if isinstance(c, str) else c

    def rows(s, x, y, rows, paints):
        """Rows of letters, the middle of the lowest row stands at x, y."""
        for j, row in enumerate(rows):
            for i, q in enumerate(row):
                if q != '.': s.px(round(x) - len(row) // 2 + i, round(y) - len(rows) + 1 + j, paints[q])

    def water(s):
        """Deep blue that grows light around the land, with the small strokes a chart maker puts on waves."""
        deep, open_, shoal, bright = map(rgb, ('0f3a68', '1c5c8c', '2f8fb0', '5cc0c8'))
        for y in range(HIGH):
            for x in range(WIDE):
                near = 9.0
                for n, (a, e, w, h) in ISLES.items():
                    i, j = spot(a, e); u, v = (x - i) / (w * .92 + 1.5), (y - j) / (h * .92 + 1.5); far = (abs(u) ** 3 + abs(v) ** 3) ** (1 / 3) if n in ('north', 'south') else math.hypot(u, v); near = min(near, far)
                base = mix(deep, open_, .5 + .5 * math.sin(x * .045 + 1.2) * math.cos(y * .06 - .4)); c = mix(shoal, base, max(0, min(1, (near - 1.15) / .55))) if near > 1.12 else bright if near > 1.0 else shoal
                s.px(x, y, c)
        for _ in range(230):                                        # waves
            x, y = s.dice.randrange(2, WIDE - 6), s.dice.randrange(3, HIGH - 3)
            if all(s.p[x + i, y] [2] < 160 for i in range(-1, 5)): c = mix(s.p[x, y], (255, 255, 255), .20); [s.px(x + i, y - (i in (1, 2)), c) for i in range(4)]

    def waters_with_names(s):
        x0, y0 = spot(60 - 17, -24 + 12); x1, y1 = spot(60 + 17, -24 - 12)                                   # the Red Margin
        for y in range(int(y0), int(y1) + 1):
            for x in range(int(x0), min(WIDE, int(x1) + 1)):
                u, v = (x - (x0 + x1) / 2) / ((x1 - x0) / 2), (y - (y0 + y1) / 2) / ((y1 - y0) / 2); r = (u ** 4 + v ** 4) ** .25
                if r < 1: s.p[x, y] = mix(s.p[x, y], rgb('a02c48'), .42 if (x + y) % 2 else .30)
                if .93 < r < 1.03 and (x + y) % 4 < 2: s.px(x, y, 'e0607a')
        a, e = spot(-10, -39)                                                                              # the Whale Road
        for t in range(-34, 35): t % 5 < 3 and s.px(a + t, e + 1.8 * math.sin(t * .17), 'a8d8e8')
        s.rows(a + 1, e - 2, ['ab.....ba', 'aab...baa', '.aab.baa.', '..aabaa..', '...aaa...', '...aa....'], dict(a='7ea6c8', b='d0e8f4'))
        [s.px(a - 5 + i, e + 0, 'e8f8ff') for i in (0, 1, 9, 10)]

    def tree(s, x, y, kind):
        lo, mid, hi, top = dict(green=('164030', '2a6a3c', '4c9a48', '94cc60'), fir=('10342c', '1c5040', '2f7850', '68ac68'), pink=('7a2c50', 'c05c88', 'f090b0', 'ffd0dc'))[kind]
        rows = ['.d..', 'cb..', 'dcb.', 'cbba', '.a..'] if kind == 'fir' else ['.dc.', 'dccb', 'cbba', '.a..']; s.rows(x, y, rows, dict(a=lo, b=mid, c=hi, d=top))

    def isle(s, name, w, h, grass=True, cliff=2):
        """A round of grass with sand below it, light from the upper left; w and h are half its size in dots."""
        x0, y0 = spot(*ISLES[name][:2]); r = random.Random(len(name) * 7 + int(x0)); wob = [r.uniform(-.07, .07) for _ in range(24)]
        for y in range(-h - 1, h + cliff + 3):
            for x in range(-w - 2, w + 3):
                a = math.atan2(y / h, x / w); k = 1 + wob[int((a + math.pi) / math.tau * 23.99)]; q = math.hypot(x / w, y / h) / k; q2 = math.hypot(x / w, (y - cliff) / h) / k; q3 = math.hypot(x / (w + 1.6), (y - cliff) / (h + 1.3)) / k; lit = -x / w * .5 - y / h * .8
                if q <= .92 and grass: c = '9cd05c' if lit > .55 else '6cb04c' if lit > .02 else '468a42' if lit > -.45 else '2f6a3c'
                elif q <= .92 or q3 <= 1 and (not grass or q2 > 1): c = 'ffeebc' if lit > .3 else 'f0d08c' if lit > -.3 else 'd0a464'
                elif q2 <= 1: c = 'a8805c' if x < 0 else '7c5844'
                else: continue
                s.px(x0 + x, y0 + y - 1, c)
        return round(x0), round(y0) - 1

    def coast(s):
        """Amberlake's own land in the west, with The Narrows between its two halves."""
        for name in ('north', 'south'):
            a, e, w, h = ISLES[name]; x0, y0 = spot(a, e); w, h = w * .92, h * .92
            for y in range(HIGH):
                for x in range(0, 24):
                    r = ((abs(x - x0) / w) ** 5 + (abs(y - y0) / h) ** 5) ** .2 + .05 * math.sin(y * .9) + .03 * math.sin(y * 2.1 + x)
                    if r < 1.02: s.px(x, y, '8cc858' if r < .55 and (x * 3 + y * 5) % 7 < 2 else '5ca048' if r < .88 else 'f4d898' if r < .97 else 'd0a464')
        for x, y in ((3, 50), (8, 46), (5, 57), (11, 52), (3, 88), (8, 84), (4, 97), (10, 93), (12, 87)): s.tree(x, y, 'fir' if (x + y) % 3 else 'green')
        x, y = spot(*(-79, -8)); s.rows(x, y + 1, ['..r..', '.rrr.', 'rrrrr', '.www.', '.wdw.'], dict(r='c8503c', w='f4e0b0', d='5c2c1e'))

    def land(s):
        x, y = s.isle('lantern', 11, 6, cliff=3); [s.tree(x + a, y + e, 'green') for a, e in ((-7, 1), (7, 0), (-4, 4), (5, 4))]
        s.rows(x, y + 1, ['.yyy.', 'yywyy', '.kkk.', '..w..', '.ww..', '.rrs.', '.wws.', '.rrs.', '.wws.'], dict(y='ffd860', w='fff8e4', k='4a3444', r='e0503c', s='b4a898'))
        x, y = s.isle('blossom', 13, 6); [s.tree(x + a, y + e, k) for a, e, k in ((-9, 0, 'pink'), (-5, -2, 'pink'), (0, -3, 'pink'), (5, -2, 'pink'), (9, 0, 'pink'), (-6, 4, 'pink'), (-1, 2, 'pink'), (4, 4, 'pink'), (9, 4, 'green'))]
        x, y = s.isle('teapot', 11, 6)
        s.rows(x - 1, y + 3, ['......k......', '....hhhtt....', '...hhtttts.kk', '.kkhtttttsk..', 'k..httttss...', 'k..tttttss...', '.kktttsss....', '....tssss....'], dict(h='ffe6a0', t='f0b85c', s='b87838', k='7a4420')); [s.px(x + a, y + e, 'ffffff') for a, e in ((6, -8), (7, -10), (6, -12), (-1, -9))]; s.tree(x - 8, y + 2, 'green'); s.tree(x + 9, y + 3, 'green')
        x, y = s.isle('cat', 13, 6)
        s.rows(x, y + 2, ['..c........c...', '.ccc......ccc..', '.cpccccccccpcd.', 'cccccccccccccdd', 'cckkcccccckkcdd', 'cccccckkcccccdd', '.ccccccccccddd.'], dict(c='c8b8a0', d='907c74', k='3a2630', p='f0a0a8'))
        x, y = spot(*ISLES['coral'][:2]); x, y = round(x), round(y)                                      # a ring of sand with a lagoon and red coral
        for j in range(-8, 9):
            for i in range(-13, 14):
                r = math.hypot(i / 12.0, j / 6.6)
                if .70 < r < 1.02 and not (3 < i < 8 and j > 2): s.px(x + i, y + j, 'ffeebc' if i + j < -3 else 'f0d08c' if i + j < 7 else 'd0a464')
                elif r <= .70: s.px(x + i, y + j, '7ce0d8' if (i * 3 + j * 5) % 9 else 'd8fff4')
        for a, e in ((-9, -1), (-6, -5), (0, -6), (6, -5), (10, -1), (-7, 5), (0, 6), (10, 4)): s.rows(x + a, y + e, ['h.h.h', '.hch.', '.hcc.', '..c..'], dict(c='d84858', h='ff94a0'))
        x, y = spot(*ISLES['shoal'][:2]); x, y = round(x), round(y)                                      # sandbanks, a harp's worth of rocks
        for a, e, w, h in ((-6, -1, 7, 3), (7, -3, 4, 2), (4, 4, 6, 2)):
            for j in range(-h, h + 1):
                for i in range(-w, w + 1):
                    r = math.hypot(i / (w + .4), j / (h + .4)); r <= 1 and s.px(x + a + i, y + e + j, 'fff0c4' if i + j * 2 < -2 else 'f0d08c' if i + j * 2 < 5 else 'd0a464')
        s.tree(x - 9, y - 1, 'green'); s.rows(x - 3, y + 0, ['ab...ab', 'aab.abb', '.aabbb.', '..abb..', '..abb..', '...ab..', '...abb.'], dict(a='8cf0e0', b='30a8a8'))
        x, y = s.isle('ruin', 10, 5, cliff=3); s.rows(x, y + 2, ['kkkkkkkkk', 'ggggggggs', '.gs.gs.gs', '.gs.gs.gs', '.gs.gs.gs', '.gs....gs'], dict(k='f4ecdc', g='d8ccc0', s='908498')); s.tree(x - 8, y + 2, 'green')
        x, y = s.isle('pine', 11, 6, cliff=3); [s.tree(x + a, y + e, 'fir') for a, e in ((-7, -1), (-3, -3), (1, -4), (5, -2), (8, 1), (-5, 3), (-1, 1), (3, 3), (7, 5), (-8, 4))]

    def rose(s):
        """A compass, where nothing else lies."""
        x, y = 143, 89
        for i in range(-8, 9):
            for j in range(-8, 9): r = math.hypot(i, j); 6.6 < r < 7.5 and s.px(x + i, y + j, 'd8b070')
        for i, j, c, d in ((0, -1, 'e0503c', 'a02c30'), (0, 1, 'f4e4c4', 'b09878'), (-1, 0, 'f4e4c4', 'b09878'), (1, 0, 'f4e4c4', 'b09878')):
            for t in range(1, 10): w = max(0, 2 - t // 3) if t < 9 else 0; [s.px(x + i * t + k * (j != 0), y + j * t + k * (i != 0), c if k <= 0 else d) for k in range(-w, w + 1)]
        s.px(x, y, 'fff8e4')

    def edge(s):
        for y in range(HIGH):
            for x in range(WIDE): e = min(x, WIDE - 1 - x, y, HIGH - 1 - y); e < 3 and s.px(x, y, mix(s.p[x, y], (8, 20, 44), (.52, .32, .14)[e]))


def sea():
    s = Chart(); s.water(); s.waters_with_names(); s.coast(); s.land(); s.rose(); s.edge(); im = s.im.quantize(120, method=Image.MAXCOVERAGE, kmeans=2, dither=Image.NONE).convert('RGB'); im.save(os.path.join(OUT, 'Map_Sea.png'), optimize=True); return im


def rim(name):
    """A dark edge of one dot, as every mark of the small map has, so that it reads on any ground."""
    im = kit.im; p = im.load(); near = [(x, y) for x in range(im.width) for y in range(im.height) if not p[x, y][3] and any(0 <= x + i < im.width and 0 <= y + j < im.height and p[x + i, y + j][3] and p[x + i, y + j][:3] != (22, 14, 24) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
    for q in near: p[q] = (22, 14, 24, 255)
    kit.keep(name, im.width / 2, im.height / 2)


def marks():
    kit.begin(15, 15); b(7, 1, 1, 10, '8a5a38'); poly([(6, 2), (2, 9), (6, 9)], 'f4e4c4'); poly([(8, 2), (12, 5), (12, 9), (8, 9)], 'fff6de'); b(8, 4, 5, 1, 'e58a4a'); b(8, 7, 5, 1, 'e58a4a'); b(2, 10, 11, 1, 'dcae74'); b(2, 11, 11, 1, '875534'); b(3, 12, 9, 1, '5e3826'); rim('map_boat')
    kit.begin(13, 13); [b(x, y, w, 1, c) for x, y, w, c in ((2, 2, 2, '8cf0e0'), (9, 2, 2, '30a8a8'), (2, 3, 3, '8cf0e0'), (8, 3, 3, '30a8a8'), (3, 4, 3, '5cd0c8'), (7, 4, 3, '30a8a8'), (4, 5, 5, '5cd0c8'), (5, 6, 3, '30a8a8'), (5, 7, 3, '5cd0c8'), (5, 8, 3, '30a8a8'), (6, 9, 3, '2088a0'), (7, 10, 3, '2088a0'))]; rim('map_mermaid')
    kit.begin(13, 9); b(3, 3, 6, 3, 'f8d048'); b(4, 2, 4, 1, 'ffe890'); b(4, 6, 4, 1, 'c89030'); b(9, 4, 1, 1, 'f8d048'); b(10, 2, 2, 2, 'f8d048'); b(10, 5, 2, 2, 'c89030'); b(4, 4, 1, 1, '3c2010'); rim('map_fish')
    kit.begin(15, 15); poly([(7, 1), (9, 5), (13, 5.5), (10, 8.5), (11, 13), (7, 10.6), (3, 13), (4, 8.5), (1, 5.5), (5, 5)], 'f8c83c'); poly([(7, 2), (8, 6), (7, 9), (4, 11), (5, 8), (3, 6), (6, 6)], 'fff0a0'); b(6, 5, 1, 2, 'fffbe0'); rim('map_star')
    kit.begin(11, 15); [b(x, y, w, h, c) for x, y, w, h, c in ((3, 11, 5, 2, 'fff6de'), (4, 11, 3, 1, 'ffffff'), (4, 7, 3, 3, 'a8f4f0'), (4, 7, 1, 1, 'ffffff'), (6, 4, 2, 2, 'a8f4f0'), (6, 4, 1, 1, 'ffffff'), (3, 2, 2, 2, 'd8fcf8'))]; rim('map_air')
    kit.begin(15, 13); [b(x, y, w, h, c) for x, y, w, h, c in ((5, 2, 5, 1, 'ffd8c8'), (3, 3, 9, 1, 'ffb8a4'), (2, 4, 11, 3, 'f48c80'), (3, 7, 9, 1, 'e87074'), (4, 8, 7, 1, 'd45c6c'), (5, 9, 5, 1, 'fff0dc'), (7, 2, 1, 7, 'fff0dc'), (4, 4, 1, 3, 'fff0dc'), (10, 4, 1, 3, 'fff0dc'))]; rim('map_shell')
    kit.begin(15, 13); [b(x, y, w, h, c) for x, y, w, h, c in ((2, 6, 11, 1, 'fff4dc'), (2, 7, 11, 1, '4cc0b8'), (3, 8, 9, 1, '38a0a4'), (4, 9, 7, 1, '2c8090'), (5, 10, 5, 1, 'e8d8b8'), (4, 5, 7, 1, 'f8d070'), (5, 2, 1, 2, 'f4fcfc'), (8, 1, 1, 3, 'f4fcfc'), (11, 2, 1, 2, 'd8ecf0'))]; rim('map_bowl')
    # who else is about: a red sail with a bill's figures on it, the dragon-horse's head with its coral antlers, and the light in which nobody is overdue
    kit.begin(15, 15); b(7, 1, 1, 11, '5e3826'); poly([(6, 2), (1, 9), (6, 9)], 'e85048'); poly([(8, 2), (13, 5), (13, 9), (8, 9)], 'c03040'); b(2, 8, 5, 1, 'a02438'); b(9, 5, 1, 1, 'fff0d8'); b(11, 7, 1, 1, 'fff0d8'); b(10, 6, 1, 1, 'fff0d8'); b(1, 10, 13, 1, '7a4a30'); b(2, 11, 11, 1, '4a2830'); b(3, 12, 9, 1, '321a28'); rim('map_pirate')
    kit.begin(15, 15); [b(x, y, w, h, c) for x, y, w, h, c in ((5, 1, 1, 3, 'ff8c88'), (3, 2, 2, 1, 'ff8c88'), (9, 1, 1, 3, 'e85e70'), (10, 2, 2, 1, 'e85e70'), (5, 4, 6, 3, '2a4878'), (4, 5, 2, 7, '2ea8a0'), (3, 7, 1, 5, '58d0bc'), (6, 4, 2, 2, '4c74a8'), (6, 7, 7, 3, '213c68'), (6, 7, 4, 1, '3a5f8c'), (10, 8, 3, 2, '18305a'), (6, 10, 4, 3, '1a3258'), (9, 6, 1, 1, 'ffe89c'))]; rim('map_ink')
    kit.begin(15, 15); [b(x, y, w, h, c) for x, y, w, h, c in ((6, 5, 3, 2, 'ffe070'), (5, 4, 5, 1, 'e0503c'), (6, 3, 3, 1, 'f47860'), (6, 7, 3, 6, 'fff4e0'), (6, 8, 3, 1, 'e0503c'), (6, 11, 3, 1, 'e0503c'), (5, 13, 5, 1, 'a89078'), (1, 5, 4, 2, 'fff0a0'), (0, 4, 2, 4, 'ffe070'), (10, 5, 4, 2, 'fff0a0'), (13, 4, 2, 4, 'ffe070'))]; rim('map_light')
    # Ink's Favour, for the strip at the wheel and beside the fishing board
    kit.begin(24, 24); poly([(12, 1), (15, 8), (22, 12), (15, 16), (12, 23), (9, 16), (2, 12), (9, 8)], '9cecd4'); poly([(12, 4), (14, 9), (19, 12), (14, 15), (12, 20), (10, 15), (5, 12), (10, 9)], 'e4fff0'); [b(x, y, w, h, c) for x, y, w, h, c in ((8, 8, 3, 8, '152040'), (13, 8, 3, 8, '0d142a'), (9, 7, 6, 3, '213459'), (9, 16, 2, 1, '0d142a'), (13, 16, 2, 1, '0d142a'), (8, 8, 1, 5, '3a5f8c'), (10, 7, 3, 1, '3a5f8c'))]; kit.keep('lb_favour', 12, 12)


def pearl_city():
    """Pearlmere: its own ground seen from far above, with every house drawn again in small so that it can be told from the next."""
    import pearl, pearl_ground, vista as v; from story import small; at = lambda x, y: ((x + 48) * WIDE / 96, (30.5 - y) * HIGH / 61); s = Chart(); wide = Image.open(os.path.join(OUT, 'Ground_Pearl.png')).convert('RGB').resize((WIDE, HIGH), Image.BOX); s.im.paste(wide); s.p = s.im.load()
    for y in range(HIGH):
        for x in range(WIDE):
            c = s.p[x, y]; m = sum(c) / 3; s.p[x, y] = tuple(int(max(0, min(255, (q - 128) * 1.16 + 134 + (q - m) * .28))) for q in c)
    kit.parts.clear(); [q() for q in pearl.HOUSES.values()]; pearl.THINGS['fountain'](); art = {n: q[0] for n, q in kit.parts.items()}; im = s.im.convert('RGBA')
    def put(n, x, y, z, asleep=False):
        a, e = at(x, y); q = small(art[n], z); q = v.mood(q, (.52, .66, .82), (2, 8, 22), False) if asleep else q; im.alpha_composite(q, (max(0, round(a - q.width / 2)), max(0, round(e - q.height + 1))))
    for n, x, y, _ in sorted(pearl_ground.HOUSES, key=lambda h: -h[2]):
        put(n, x, y, .078 if n == 'h_palace' else .094, n[0] == 'o')
    put('p_fountain-0', 0, 1.4, .075); put('h_gate', 0, -17, .06); s.im = im.convert('RGB'); s.p = s.im.load(); X, Y = at(36.5, 4.6)
    for r, c in ((3.4, 'eae8d8'), (2.4, '58b4c0'), (1.4, 'dcfaec')): [s.px(X + i, Y + j, c) for i in range(-4, 5) for j in range(-3, 4) if math.hypot(i, j * 1.4) <= r]
    [s.px(X + (k % 2) * 2 - 1, Y - 3 - k * 2, 'bcf0ec') for k in range(6)]; X, Y = at(-36.5, 4.2); [s.px(X + i, Y + (abs(i) > 3) * -1 + 1, '0a2c3a') for i in range(-4, 5)]
    s.edge(); im = s.im.quantize(140, method=Image.MAXCOVERAGE, kmeans=2, dither=Image.NONE).convert('RGB'); im.save(os.path.join(OUT, 'Map_Pearl.png'), optimize=True); return im


HOLLOW = (-57.0, -36.0, 114.0, 72.5)                                # what of Plumhollow the scroll shows, in units; the same in MiniMapRules.cs


def hollow_town_():
    """Plumhollow on a scroll of silk: the river round the market, every house in small, and above all of it the five faces."""
    import hollow_ground as G, hollow_town as T, hollow_things as H, vista as v; from story import small
    X0, Y0, W, H_ = HOLLOW; K = WIDE / W; at = lambda x, y: ((x - X0) * K, (Y0 + H_ - y) * HIGH / H_); s = Chart(); ground = Image.open(os.path.join(OUT, 'Ground_Hollow.png')).convert('RGB').crop((0, 0, 2304, 1608))
    a, e = at(-48, 31); c, g = at(48, -36); wide = ground.resize((round(c - a), round(g - e)), Image.BOX); im = Image.new('RGB', (WIDE, HIGH), '#2a1226'); im.paste(wide, (round(a), round(e))); s.im = im; s.p = im.load()
    for y in range(HIGH):
        for x in range(WIDE): q = s.p[x, y]; m = sum(q) / 3; s.p[x, y] = tuple(int(max(0, min(255, (k - 128) * 1.14 + 136 + (k - m) * .30))) for k in q)
    # the rock with its five faces, one a hand's breadth from the next
    top = round(e); stone = 'c9b48c b08f6c 8a6a5c 60485a 3c2c48'.split()
    for x in range(round(a), round(c)):
        for y in range(3, top + 2): n = random.Random(x // 3 * 7 + y // 2 * 131).random(); s.px(x, y, stone[1 if n > .62 else 2 if n > .24 else 3])
        s.px(x, top + 2, 'b8402f'); s.px(x, top + 3, '5a1c2c')
    for x in (-32.5, -16.25, 0, 16.25, 32.5):
        i = round(at(x, 0)[0]); s.rows(i, top + 1, ['.dddddd.', 'dcbbbbcd', 'cbaaaabc', 'bbeabebc', 'cbaabaac', 'cbabbbac', '.cbaabc.', '..cccc..'], dict(a='ecd9b0', b=stone[0], c=stone[2], d=stone[3], e='4a3448'))
    for x in (-46, -24.4, 24.4, 46): i = round(at(x, 0)[0]); [s.px(i + k, y, ('e8f8f8', 'a8d8e4')[(y + k) % 2]) for y in range(3, top + 5) for k in (0, 1)]
    kit.parts.clear(); [q() for q in T.HOUSES.values()]; H.t_lamps(); art = {n: q[0] for n, q in kit.parts.items()}; im = s.im.convert('RGBA')
    size = dict(h_mansion=.062, h_cha=.070, h_pagoda=.066, h_paifang=.066, h_theatre=.076, h_dou=.078, h_yushan=.074)
    for n, x, y in sorted(G.standing(r'h_\w+') + [('p_farlight', 0, -9.6)], key=lambda q: -q[2]):
        q = small(art[n], size.get(n, .080)); i, j = at(x, y); im.alpha_composite(q, (max(0, round(i - q.width / 2)), max(0, round(j - q.height + 1))))
    s.im = im.convert('RGB'); s.p = s.im.load()
    for x, y in ((44.4, -6.2),): i, j = map(round, at(x, y)); s.rows(i, j, ['.aa.', 'abba', 'abba', '.aa.', '.c..', '.c..'], dict(a='f0902c', b='fff2b0', c='7a2c2c'))
    # silk at both ends, rolled round red rods
    for x in list(range(0, 13)) + list(range(WIDE - 13, WIDE)):
        u = x if x < 13 else WIDE - 1 - x
        for y in range(HIGH):
            k = (x + y) % 8, (x - y) % 8; c = 'e0ad42' if u == 12 else '8a5a2c' if u == 11 else ('b8405a' if k[0] in (0, 1) or k[1] in (0, 1) else '8a2446') if u > 4 else ('5a1028', 'a82c34', 'e0604a', 'b8342f', '6a1428')[u]
            if u > 4 and k == (4, 4): c = 'f2c65c'
            s.px(x, y, c)
        for y in (0, 1, HIGH - 2, HIGH - 1): u < 5 and s.px(x, y, ('b88434', 'f8d877')[u in (1, 2)])
    for x in range(13, WIDE - 13): s.px(x, 0, '8a5a2c'); s.px(x, 1, 'e0ad42'); s.px(x, 2, '5a2430'); s.px(x, HIGH - 1, '8a5a2c'); s.px(x, HIGH - 2, 'e0ad42'); s.px(x, HIGH - 3, '5a2430')
    im = s.im.quantize(150, method=Image.MAXCOVERAGE, kmeans=2, dither=Image.NONE).convert('RGB'); im.save(os.path.join(OUT, 'Map_Hollow.png'), optimize=True); return im


if __name__ == '__main__':
    if 'hollow' in sys.argv: hollow_town_(); print('Map_Hollow', WIDE, HIGH); sys.exit()
    if 'pearl' in sys.argv: pearl_city(); print('Map_Pearl', WIDE, HIGH); sys.exit()
    sea(); print('Map_Sea', WIDE, HIGH)
