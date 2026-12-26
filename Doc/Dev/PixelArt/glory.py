"""Draws the sixth sheet, Assets/Resources/PixelArt/LevelUp.png with its list: the light a hero stands in when a level goes up (owner 2026-12-26).
World/LevelUp/LevelUpShow.cs puts the parts together and moves them; how long everything takes is written in LevelUpRules.cs.

Every hero has the colours of their own blows (skills.py), farming is green and fishing is blue.

Run from this folder with Pillow installed:  python3 glory.py            writes the sheet
                                             python3 glory.py look.png   lays the parts side by side to look at them
"""
import math, os, sys
from PIL import Image
import kit, pack
from clay import noise
from skills import GOLD, BLAZE, GALE, ARCANE, HOLY, SHADE, ease

DRAKE = ['38061c', '7a1030', 'c0223a', 'f0503a', 'ffa650', 'fff0b8']; LEAF = ['1e3c14', '3c6c1e', '6aa42a', 'a2d648', 'def08a', 'fbffe0']; WATER = ['0c2a4c', '16548e', '2c8aca', '62c2f0', 'b4eeff', 'f8ffff']
#        colours of the light, and of the lamp the game hangs into it
DYES = {'HR000': (GOLD, 'l'), 'HR001': (BLAZE, 'f'), 'HR002': (GALE, 'g'), 'HR003': (ARCANE, 'v'), 'HR004': (HOLY, 'w'), 'HR005': (SHADE, 'v'), 'HR006': (DRAKE, 'f'), 'farm': (LEAF, 'g'), 'fish': (WATER, 'c')}
INK = '3a1420'
rgb = lambda c, a=255: tuple(bytes.fromhex(c)) + (a,)


def heat(w, h, fn):
    """fn(x, y) gives how hot a dot is, 0 to 1, and how thick the light is there, 0 to 255; or nothing."""
    out = {}
    for y in range(h):
        for x in range(w):
            v = fn(x + .5, y + .5)
            if v and v[0] > 0 and v[1] > 0: out[x, y] = (min(5, int(v[0] * 6)), int(min(255, v[1])))
    return w, h, out


def dye(what, ramp):
    w, h, dots = what; im = Image.new('RGBA', (w, h)); p = im.load()
    for (x, y), (i, a) in dots.items(): p[x, y] = rgb(ramp[i], a)
    return im


def cut(im, px, py):
    """Only what is painted; the pivot moves along."""
    x0, y0, x1, y1 = im.getbbox() or (0, 0, 1, 1); return im.crop((x0, y0, x1, y1)), px - x0, py - y0, False


# ---- the light -------------------------------------------------------------------------------------------------------------------------

FLAT = .38
SEAL, PILLAR, WAVE, BURST = 30, 16, 16, 20                                        # pictures of each, sixty for a second


def seal(k):
    """Lies under the hero's feet: the milled edge of a coin with a compass rose in it, turning against each other."""
    w, h = 78, 32; cx, cy = w / 2, h / 2; rim, rose = math.radians(30 * k / SEAL), math.radians(-45 * k / SEAL)
    def fn(x, y):
        X, Y = x - cx, (y - cy) / FLAT; r = math.hypot(X, Y); a = math.atan2(Y, X)
        if r > 37.5: return None
        if r > 34.6: return .98 if r < 36.6 else .7, 255
        if r > 30.4:
            q = ((a - rim) / math.tau * 24) % 1; return (.82, 235) if q < .5 else (.42, 120)
        if r > 28.2: return .74, 235
        d = ((a - rose) / math.tau * 8) % 1; e = abs(d - .5) * 2                   # 1 on a point of the rose, 0 between two of them
        edge = 9.5 + 15.5 * max(0, e - .12) ** 2.1 / .76
        if r < edge: return (.94 if d > .5 else .62, 235) if r > 5 else (1, 255)
        return .5 if noise(x * .25, y * .5, 3) > .4 else .42, 74
    return heat(w, h, fn), cx, cy


STRANDS = [(math.cos(math.radians(a)), noise(i, 1.7, 5) * 48, 13 + 17 * noise(i, 3.1, 6), 1 if i % 3 else 2, .74 + .26 * noise(i, 9.4, 2)) for i, a in enumerate(range(6, 175, 11))]


def pillar(k):
    """A tube of light, thicker at its sides, with threads that run up in it. Whoever stands in it can be seen."""
    w, h = 50, 128; cx, g, R = 25, 118, 21
    def fn(x, y):
        u = (x - cx) / R
        if abs(u) >= 1: return None
        round_ = math.sqrt(1 - u * u); low = g + 7.4 * round_
        if y > low: return None
        up = (low - y) / low; thin = min(1, (1 - up) * 1.55) ** 1.3; wall = min(1, .30 / max(.12, round_)); hot, thick = .52 + .3 * wall, 34 + 104 * wall ** 1.5
        for at, start, long, wide, how in STRANDS:
            if abs(x - cx - at * R * .97) > wide * .5 + .02: continue
            q = (y + 3 * k + start) % 48
            if q < long: v = 1 - q / long; hot, thick = max(hot, .55 + .45 * v * how), max(thick, 70 + 165 * v * how)
        if y > low - 2.2: hot, thick = .97, 215
        if noise(x * .6, y * .16 + .5, 8) > .30 + thin * 1.1: return None
        return hot, thick * thin
    return heat(w, h, fn), cx, g


def wave(k):
    """Runs out over the ground when the light bursts. White: the game gives it the colour."""
    t = (k + .5) / WAVE; R = 26 + 46 * ease(t); w, h = 150, 60; cx, cy = w / 2, h / 2; thick = 3.2 * (1 - t) ** .8 + .7
    def fn(x, y):
        d = R - math.hypot(x - cx, (y - cy) / FLAT); return None if d < 0 or d > thick * 2.4 else (1, 255 * (1 - t) ** .7) if d < thick else (1, 90 * (1 - t))
    return heat(w, h, fn), cx, cy


def burst(k):
    """The flash over the hero's head."""
    t = (k + .5) / BURST; c = 46; grow = math.sin(min(1, t * 1.45) * math.pi * .5) if t < .69 else 1; late = max(0, (t - .34) / .66); core = 27 * grow * (1 - late) ** 1.25; turn = t * .5
    def fn(x, y):
        dx, dy = x - c, y - c; r = math.hypot(dx, dy); a = math.atan2(dy, dx)
        spike = core * (.36 + 1.3 * abs(math.cos(a * 2)) ** 26 + .74 * abs(math.cos(a * 2 + math.pi / 2)) ** 20 + .32 * abs(math.cos(a * 4 + math.pi / 2 + turn)) ** 9)
        if spike > .8 and r < spike: return 1.16 - .86 * r / spike, 255
        halo = 12 + 30 * ease(t); d = halo - r
        if 0 < d < 2.6 * (1 - t) + .5 and noise(a * 3 + 9, t * 2, 4) > late * .9 - .1: return .78 - .5 * late, 255 * (1 - late * .7)
    return heat(c * 2, c * 2, fn), c, c


def ray(i):
    """One thread of light on its way up, hottest where it goes first."""
    long, wide = ((58, 3), (44, 3), (74, 3), (34, 1), (50, 1))[i]
    def fn(x, y):
        v = 1 - y / long; side = abs(x - wide / 2) > .6
        if side and (v < .5 or y < 2): return None
        return (.3 + .62 * v * v if side else .42 + .6 * v), (120 if side else 235) * min(1, v * 2.2)
    return heat(wide, long, fn), wide / 2, 0


def glint(size, hot=5):
    """A four-pointed one; small ones are only a dot or a cross."""
    n = size * 2 + 1
    def fn(x, y):
        X, Y = abs(x - n / 2), abs(y - n / 2)
        if min(X, Y) > .6 and (X > 1.6 or Y > 1.6 or size < 3): return None
        d = max(X, Y); return max(.18, (hot - round(d * 3 / max(1, size)) + .5) / 6), 255
    return heat(n, n, fn), n / 2, n / 2


def bead(i):
    """The ribbons that wind up round the hero are strings of these, the first one the largest."""
    size, hot, thick = ((7, 5, 255), (5, 5, 255), (4, 4, 245), (3, 4, 235), (3, 3, 215), (2, 3, 200), (2, 2, 170), (1, 2, 150))[i]; c = size / 2
    def fn(x, y): r = math.hypot(x - c, y - c); return None if r > c + .15 else ((hot + .5 - (1.6 if size > 4 and r > c * .7 else 0)) / 6, thick)
    return heat(size, size, fn), c, c


# ---- what the hero holds up, and what flies about ----------------------------------------------------------------------------------------

def around(im, col, corners=False):
    """A line of one dot round everything painted."""
    w, h = im.size; big = Image.new('RGBA', (w + 2, h + 2)); a = im.load(); p = big.load()
    for y in range(-1, h + 1):
        for x in range(-1, w + 1):
            own = 0 <= x < w and 0 <= y < h and a[x, y][3] > 120
            if own: p[x + 1, y + 1] = a[x, y]; continue
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)) + (((1, 1), (-1, 1), (1, -1), (-1, -1)) if corners else ()):
                if 0 <= x + dx < w and 0 <= y + dy < h and a[x + dx, y + dy][3] > 120: p[x + 1, y + 1] = rgb(col); break
    return big


def star(ramp):
    """Five points, each folded down its middle, as a jeweller cuts it."""
    n = 21; c, cy = n / 2, n / 2 + 1; im = Image.new('RGBA', (n, n)); p = im.load()
    for y in range(n):
        for x in range(n):
            dx, dy = x + .5 - c, y + .5 - cy; r = math.hypot(dx, dy); a = (math.atan2(dx, -dy) / math.tau * 5) % 1; e = min(a, 1 - a) * 2     # 0 on a point, 1 between two
            th = e * math.pi / 5; edge = 10.6 * 5.0 * math.sin(math.pi / 5) / (10.6 * math.sin(th) + 5.0 * math.sin(math.pi / 5 - th))
            if r > edge: continue
            left = a > .5; hot = (4 if left else 3) - (dy > 2.5) + (r < 3.4) + (dy < -4 and left); p[x, y] = rgb(ramp[max(1, min(5, hot))])
    for x, y in ((8, 6), (8, 7), (7, 8)): p[x, y] = rgb(ramp[5])
    return around(im, INK)


def purse_coin():
    """What the merchant holds up: a fat gold piece with a crown on it."""
    n = 19; c = n / 2; im = Image.new('RGBA', (n, n)); p = im.load()
    for y in range(n):
        for x in range(n):
            dx, dy = x + .5 - c, y + .5 - c; r = math.hypot(dx, dy)
            if r > 9.4: continue
            lit = -(dx + dy) / 13.3
            i = (4 if lit > .1 else 2) if r > 7.7 else 1 if r > 6.9 else 3 if lit > -.35 else 2; p[x, y] = rgb(GOLD[i])
    crown = ('#...#...#', '##.###.##', '#########', '#########', '#########', '.........', '#########'); on = lambda i, j: 0 <= j < 7 and 0 <= i < 9 and crown[j][i] == '#'
    for j in range(8):
        for i in range(10):
            if on(i, j): p[5 + i, 5 + j] = rgb(GOLD[5 if j < 2 or i < 2 else 4])
            elif on(i - 1, j) or on(i, j - 1): p[5 + i, 5 + j] = rgb(GOLD[1])               # it is struck into the metal
    for x, y in ((3, 4), (4, 3), (3, 5)): p[x, y] = rgb(GOLD[5])
    return around(im, INK)


def coin(k, n=12):
    """A small one that turns over as it flies."""
    turn = math.cos(k / n * math.pi); wide = max(1.1, abs(turn) * 4.4); im = Image.new('RGBA', (9, 9)); p = im.load()
    for y in range(9):
        for x in range(9):
            dx, dy = (x - 4) / wide, (y - 4) / 4.4; r = math.hypot(dx, dy)
            if r > 1: continue
            p[x, y] = rgb(GOLD[(4 if dx + dy < 0 else 2) if r > .7 else 5 if dx < -.2 and wide > 2 else 3 if turn > 0 else 4])
    return around(im, GOLD[0])


def leaf(k, n=8):
    """It turns over as it is carried up."""
    a = k / n * math.tau; im = Image.new('RGBA', (11, 11)); p = im.load(); ux, uy = math.cos(.7), -math.sin(.7); wide = .5 + 2.1 * abs(math.cos(a))
    for y in range(11):
        for x in range(11):
            dx, dy = x - 5, y - 5; u = dx * ux + dy * uy; v = -dx * uy + dy * ux
            if abs(u) > 5 or abs(v) > wide * math.sin(math.pi * (u + 5) / 10) ** .7 + .2: continue
            p[x, y] = rgb(LEAF[2 if abs(v) < .55 and wide > 1.2 else 4 if (v < 0) == (math.cos(a) > 0) else 3])
    return around(im, LEAF[0])


def drop(k, n=8):
    """A bubble that wobbles."""
    a = k / n * math.tau; rx, ry = 4 + .5 * math.sin(a), 4 - .5 * math.sin(a); im = Image.new('RGBA', (11, 11)); p = im.load()
    for y in range(11):
        for x in range(11):
            dx, dy = (x - 5) / rx, (y - 5) / ry; r = math.hypot(dx, dy)
            if r > 1.05: continue
            p[x, y] = rgb(WATER[4], 240) if r > .74 else rgb(WATER[5]) if math.hypot(dx + .36, dy + .4) < .3 else rgb(WATER[3], 110)
    return im


# ---- the words ---------------------------------------------------------------------------------------------------------------------------

BIG = {
 'L': ('#####....', '.###.....', '.###.....', '.###.....', '.###.....', '.###.....', '.###.....', '.###.....', '.###...##', '.###..###', '#########', '#########'),
 'E': ('#########', '#########', '.###..###', '.###...##', '.###.#...', '.#####...', '.#####...', '.###.#...', '.###...##', '.###..###', '#########', '#########'),
 'V': ('#####.####', '#####.####', '.###...##.', '.###...##.', '.####.##..', '..###.##..', '..###.##..', '..######..', '...####...', '...####...', '....##....', '....##....'),
 'U': ('#####.####', '#####.####', '.###...##.', '.###...##.', '.###...##.', '.###...##.', '.###...##.', '.###...##.', '.###...##.', '.####.###.', '..#######.', '...#####..'),
 'P': ('########..', '#########.', '.###..####', '.###...###', '.###...###', '.###..####', '.########.', '.#######..', '.###......', '.###......', '#####.....', '#####.....'),
 '!': ('.###.', '#####', '#####', '#####', '.###.', '.###.', '.###.', '..#..', '.....', '.###.', '#####', '.###.'),
}
NARROW = {
 'A': '01110 10001 10001 11111 10001 10001 10001', 'C': '01111 10000 10000 10000 10000 10000 01111', 'E': '11111 10000 10000 11110 10000 10000 11111', 'F': '11111 10000 10000 11110 10000 10000 10000',
 'G': '01111 10000 10000 10011 10001 10001 01110', 'H': '10001 10001 10001 11111 10001 10001 10001', 'I': '111 010 010 010 010 010 111', 'L': '1000 1000 1000 1000 1000 1000 1111',
 'M': '10001 11011 10101 10101 10001 10001 10001', 'N': '10001 11001 11001 10101 10011 10011 10001', 'R': '11110 10001 10001 11110 10100 10010 10001', 'S': '01111 10000 10000 01110 00001 00001 11110',
 'T': '11111 00100 00100 00100 00100 00100 00100', 'V': '10001 10001 10001 10001 10001 01010 00100', 'X': '10001 10001 01010 00100 01010 10001 10001', 'dot': '00 00 00 00 00 11 11',
 '0': '01110 10001 10011 10101 11001 10001 01110', '1': '0010 0110 0010 0010 0010 0010 0111', '2': '01110 10001 00001 00110 01000 10000 11111', '3': '11110 00001 00001 01110 00001 00001 11110',
 '4': '00010 00110 01010 10010 11111 00010 00010', '5': '11111 10000 11110 00001 00001 10001 01110', '6': '00110 01000 10000 11110 10001 10001 01110', '7': '11111 00001 00010 00100 00100 01000 01000',
 '8': '01110 10001 10001 01110 10001 10001 01110', '9': '01110 10001 10001 01111 00001 00010 01100',
}
SHINE = ['fffce8', 'fff8cc', 'fff0a4', 'ffe67e', 'ffda5c', 'ffcc42', 'ffbc30', 'fcaa26', 'f69a20', 'ee8a1c', 'e67c1a', 'de7018']


def big(sign, white=False):
    """A letter as a goldsmith casts it: light from above, a bright edge at the top left and a dark one at the bottom right."""
    rows = BIG[sign]; w, h = len(rows[0]), len(rows); im = Image.new('RGBA', (w, h)); p = im.load(); on = lambda x, y: 0 <= x < w and 0 <= y < h and rows[y][x] == '#'
    for y in range(h):
        for x in range(w):
            if not on(x, y): continue
            tone = SHINE[y]
            if not on(x, y - 1) or not on(x - 1, y) and y < 8: tone = kit.mix(tone, 'fffff8', .55)
            elif not on(x, y + 1): tone = kit.mix(tone, 'a83c10', .55)
            p[x, y] = rgb('fffef6' if white else tone)
    im = around(im, INK, True); deep = Image.new('RGBA', (im.width, im.height + 2)); under = im.getchannel('A').point(lambda v: 255 if v else 0)       # it is two dots thick
    for i in (2, 1): deep.paste(rgb(INK), (0, i), under)
    deep.alpha_composite(im); return deep


def small(sign, tone='fff3cc', low='f2c878'):
    rows = NARROW[sign].split(); im = Image.new('RGBA', (len(rows[0]), len(rows))); p = im.load()
    for y, row in enumerate(rows):
        for x, v in enumerate(row):
            if v == '1': p[x, y] = rgb(tone if y < 4 else low)
    return around(im, INK, True)


def halo():
    n = 96; im = Image.new('RGBA', (n, n)); p = im.load()
    for y in range(n):
        for x in range(n): d = max(0, 1 - math.hypot(x + .5 - n / 2, y + .5 - n / 2) / (n / 2)); p[x, y] = (255, 255, 255, round(255 * d * d * (.5 + .5 * d)))
    return im


# ---- the sheet -----------------------------------------------------------------------------------------------------------------------------

def draw():
    parts, lamps = {}, {}
    many = [(f'lv_seal_{{}}-{k}', seal(k)) for k in range(SEAL)] + [(f'lv_pillar_{{}}-{k}', pillar(k)) for k in range(PILLAR)] + [(f'lv_burst_{{}}-{k}', burst(k)) for k in range(BURST)] \
        + [(f'lv_ray_{{}}-{i}', ray(i)) for i in range(5)] + [(f'lv_bead_{{}}-{i}', bead(i)) for i in range(8)] + [(f'lv_glint_{{}}-{i}', glint(size, hot)) for i, (size, hot) in enumerate(((3, 5), (2, 5), (1, 5), (0, 4), (1, 4), (2, 5)))]
    for own, (ramp, kind) in DYES.items():
        for name, (dots, px, py) in many: parts[name.format(own)] = cut(dye(dots, ramp), px, py)
        lamps[f'lv_seal_{own}-0'] = [(0, 22, 74, kind)]; im = star(ramp); parts[f'lv_star_{own}'] = im, im.width / 2, im.height, False
    white = ['ffffff'] * 6
    for k in range(WAVE): dots, px, py = wave(k); parts[f'lv_wave-{k}'] = cut(dye(dots, white), px, py)
    im = purse_coin(); parts['lv_purse'] = im, im.width / 2, im.height, False
    for name, make, n in (('coin', coin, 12), ('leaf', leaf, 8), ('drop', drop, 8)):
        for k in range(n): im = make(k); parts[f'lv_{name}-{k}'] = im, im.width / 2, im.height / 2, False
    for sign in BIG:
        own = 'bang' if sign == '!' else sign
        for tail, pale in (('', False), ('_w', True)): im = big(sign, pale); parts[f'lv_big_{own}{tail}'] = im, im.width / 2, im.height, False
    for sign in NARROW: im = small(sign); parts[f'lv_small_{sign}'] = im, im.width / 2, im.height, False
    im = halo(); parts['lv_halo'] = im, im.width / 2, im.height / 2, False
    return parts, lamps


def write():
    parts, lamps = draw(); kit.lamps.clear(); kit.lamps.update(lamps); atlas, lines, used = pack.pack(parts); atlas.save(os.path.join(kit.OUT, 'LevelUp.png'), optimize=True)
    with open(os.path.join(kit.OUT, 'LevelUp.txt'), 'w') as f: f.write('\n'.join(lines) + '\n')
    print(len(parts), 'pictures,', used, 'of', atlas.height, 'rows used')


if __name__ == '__main__':
    if len(sys.argv) < 2: write()
    else:
        parts, _ = draw(); z = 4; out = Image.new('RGBA', (460 * z, 620 * z), (74, 104, 74, 255)); X = Y = tall = 0
        for own in ('HR000', 'HR003'):
            for name in [f'lv_seal_{own}-0', f'lv_seal_{own}-10', f'lv_seal_{own}-20'] + [f'lv_burst_{own}-{k}' for k in (0, 2, 4, 7, 10, 13, 16)] + [f'lv_pillar_{own}-0', f'lv_pillar_{own}-5'] + [f'lv_ray_{own}-{i}' for i in range(5)] + [f'lv_bead_{own}-{i}' for i in range(8)] + [f'lv_glint_{own}-{i}' for i in range(6)] + [f'lv_star_{own}']:
                im = parts[name][0]
                if X + im.width > 455: X, Y, tall = 0, Y + tall + 4, 0
                out.alpha_composite(im.resize((im.width * z, im.height * z), 0), (X * z, Y * z)); X += im.width + 4; tall = max(tall, im.height)
        for name in ['lv_star_' + k for k in DYES] + ['lv_purse'] + [f'lv_coin-{k}' for k in range(12)] + [f'lv_leaf-{k}' for k in range(8)] + [f'lv_drop-{k}' for k in range(8)] + [f'lv_wave-{k}' for k in (0, 5, 10, 15)]:
            im = parts[name][0]
            if X + im.width > 455: X, Y, tall = 0, Y + tall + 4, 0
            out.alpha_composite(im.resize((im.width * z, im.height * z), 0), (X * z, Y * z)); X += im.width + 4; tall = max(tall, im.height)
        X, Y = 0, Y + tall + 6
        for tail in ('', '_w'):
            for ch in 'LEVEL UP!':
                if ch == ' ': X += 6; continue
                im = parts[f'lv_big_{"bang" if ch == "!" else ch}{tail}'][0]; out.alpha_composite(im.resize((im.width * z, im.height * z), 0), (X * z, Y * z)); X += im.width - 2
            X += 12
        X, Y = 0, Y + 22
        for ch in 'MERCHANT LV. 0123456789 MAX FARMING FISHING':
            if ch == ' ': X += 5; continue
            im = parts[f'lv_small_{"dot" if ch == "." else ch}'][0]; out.alpha_composite(im.resize((im.width * z, im.height * z), 0), (X * z, Y * z)); X += im.width - 1
        out.convert('RGB').crop((0, 0, 460 * z, (Y + 16) * z)).save(sys.argv[1]); print(len(parts), 'pictures')
