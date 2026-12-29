"""The Long Blue: Captain Wake's boat Maybe Tuesday, what moves on the water, and the islands nobody lands on.

Writes Assets/Resources/PixelArt/LongBlue.png/.txt (boat, captain, foam), LongBlueIsles.png/.txt (painted ground of the islands and
of the Amberlake coast), LongBlueSunset.png/.txt (the evening over the rail; the heroes in it are made from their own pictures, so paint
it again when a hero changes), Sea_LongBlue.png (how far every point of the open sea is from a beach, for WorldSea.shader) and
LongBlueShores.txt (what stops the boat, for SeaShores).
The islands' places are read from Assets/Scripts/Sea/SeaMap.cs, so the painting and the game can not drift apart.
Run from this folder with Pillow installed:  python3 longblue.py [boat|isles|sea|sunset|shores]
"""
import math, os, random, re, sys
from PIL import Image, ImageDraw
import folk, kit
from clay import noise
from kit import b, l, mix, o, poly
from vista import clip, hx, ramp

OUT = kit.OUT
WOOD = ramp('1c0f12 3a2018 5e3826 875534 b07c4c dcae74')
DECK = ramp('3a2018 5e3826 7c4c30 9c683e b98450 d4a368')
CREAM = ramp('6e5648 a08670 cdb492 e6d2ac f4e4c4 fff6de')
AMBER = ramp('6a2a20 a04a2c cc6a34 e58a4a f2aa68 fcc88c')
# the cloth Noland sews from a Sunset Sailfish: yesterday's evening, from the first dark down to the water
DUSK = [ramp(q) for q in ('2a1c58 44307e 6a4aa4 8e6cc4 b498e0 dccaf6', '4a1e62 74348a a452ac cc78c4 e8a4dc fbd4f2', '641c54 9c3270 d0508a ee7ca0 ffa8b8 ffd8dc', '7a2438 b43c44 e65e50 f88668 ffb08c ffdcc0', '8a3a1c c8602c f0883c ffa84e ffc874 ffe6ac', '8c4e1a c47e2a f0b040 ffce5c ffe388 fff4c0', '8c4e1a c47e2a f4b844 ffd664 ffe994 fff8cc')]
SUN = ramp('d88a34 f4b850 ffdc80 fff0b0 fffad8 ffffff')
WAKE = dict(skin=0, hair='b8b4a8', style='short', eyes='4a7ac0', top='2c4468', legs='4a3a34', kind='coat', trim='dfae4a', beard='d8d4c8', hat='cap', hatc='2c4468')
LONG, TALL = 344, 300                                       # the boat's picture; the mast stands in the middle of it
FOOT = 226                                                  # where the mast stands on the deck
STERN, BOW, SHEET = 14, 326, 172


def tone(rows, t): return rows[int(clip(t, 0, .999) * len(rows))] + (255,)


class Hull:
    """The deck seen from above and the near side below it. x runs from the stern to the bow; way is -1 for a boat that sails left.
    Shapes are mirrored, light is not: it always falls from the upper left."""
    def __init__(s, way): s.way = way; kit.begin(LONG, TALL); s.px = kit.im.load()

    def x(s, x): return x if s.way > 0 else LONG - 1 - x

    def u(s, x): return (x - STERN) / (BOW - STERN)

    def half(s, x):
        u = s.u(x)
        if u <= 0 or u >= 1: return 0
        return 27 * (1 if .13 < u < .62 else math.sqrt(1 - ((.13 - u) / .13) ** 2) * .45 + .55 if u <= .13 else (1 - ((u - .62) / .38) ** 2) ** .62)

    def lift(s, x): u = s.u(x); return 27 * max(0, (u - .60) / .40) ** 1.9 + 9 * max(0, (.2 - u) / .2) ** 1.5

    def back(s, x): return FOOT - 4 - s.half(x) - s.lift(x)

    def front(s, x): return FOOT - 4 + s.half(x) - s.lift(x)

    def keel(s, x): u = s.u(x); return FOOT + 60 - 34 * abs(2 * u - 1) ** 4.2

    def put(s, x, y, c):
        X = int(s.x(x))
        if 0 <= X < LONG and 0 <= y < TALL: s.px[X, int(y)] = c

    def deck(s):
        """Far rail, planks and the shade under the far rail."""
        for x in range(STERN, BOW + 1):
            a, z = s.back(x), s.front(x); X = s.x(x)
            for y in range(int(a) - 15, int(z) + 1):
                if y < a:                                                          # the inside of the far rail
                    k = y - (a - 15); post = x % 22 < 3
                    c = tone(WOOD, .97 if k < 2 else .62 if k < 3 else (.66 if x % 22 == (0 if s.way > 0 else 2) else .50 if post else .40 - k * .012 + (noise(X * .08, y * .8, 4) - .5) * .28))
                else:
                    row = (y - FOOT) // 6; seam = (y - FOOT) % 6 == 5; butt = (x + (row * 37) % 83) % 83 < 1
                    t = .60 + (noise(X * .05, y * .9, 8) - .5) * .42 + (noise(row * 3.1, (x + (row * 37) % 83) // 83, 2) - .5) * .30 - X / LONG * .16
                    if y - a < 7: t -= .30 * (1 - (y - a) / 7)
                    if seam: t -= .30
                    elif (y - FOOT) % 6 == 0: t += .10
                    if butt: t -= .34
                    elif (x + (row * 37) % 83) % 83 in (3, 80) and (y - FOOT) % 6 == 2: t -= .30
                    c = tone(DECK, t)
                s.put(x, y, c)
        for x in range(STERN, BOW + 1):                                            # the bow post and the stern board
            if s.half(x) < 2: [s.put(x, y, tone(WOOD, .5)) for y in range(int(s.back(x)) - 15, int(s.front(x)) + 2)]

    def side(s):
        """The near side with its rail, gold line, ports and name."""
        for x in range(STERN - 1, BOW + 2):
            q = min(max(x, STERN + 1), BOW - 1); top, low = s.front(q) - 11, s.keel(q); X = s.x(x)
            for y in range(int(top), int(low) + 1):
                k = y - int(top); w = y - int(FOOT + 17 - s.lift(q))                     # planks follow the sheer
                if k < 3: t = (.98, .80, .55)[k] - X / LONG * .10
                else:
                    row = w // 7; t = .74 - (y - top) / max(1, low - top) * .46 - X / LONG * .20 + (noise(X * .07, y * .85, 3) - .5) * .34
                    if w % 7 == 6: t -= .24
                    elif w % 7 == 0: t += .08
                    if (x + row * 31) % 74 == 0: t -= .22
                    if k == 3: t -= .20
                s.put(x, y, tone(WOOD, t))
            if STERN + 6 < x < BOW - 6:
                y = int(FOOT + 23 - s.lift(q)); s.put(x, y - 5, hx('f2cc74') + (255,)); s.put(x, y - 4, hx('b07c34') + (255,))
        for x in range(58, 206, 36):                                               # small round ports
            X, y = s.x(x), int(FOOT + 35 - s.lift(x)); o(X, y, 3, 3, '3a2018'); o(X, y, 2, 2, 'dfae4a'); b(X - 1, y - 1, 3, 3, '24405a'); b(X - 1, y - 1, 1, 1, 'ffe8a8')
        for j in range(46):                                                        # the stem, and a short spar over the water
            y = int(s.front(BOW - 1)) - 20 + j
            for i in range(6): s.put(BOW - 3 + i - max(0, j - 26) * .35, y, tone(WOOD, (.95, .78, .62, .46, .34, .2)[i if s.way > 0 else 5 - i] - (.0 if j > 2 else -.1)))
        for i in range(30): [s.put(BOW + 1 + i - 18, int(s.front(BOW - 1)) - 13 - i * .30 + q, tone(WOOD, (.96, .66, .34)[q])) for q in range(3)]
        name = 'MAYBE TUESDAY'; wide = kit.text_width(name, 1, True); X = s.x(240) - wide // 2; kit.text(X, FOOT + 24, name, '2a1512', 1, True); kit.text(X, FOOT + 23, name, 'ffeeb8', 1, True)

    def post(s, x, y, high, wide=3):
        X = s.x(x)
        for j in range(high):
            for i in range(wide): s.px[X + i - wide // 2, y - j] = tone(WOOD, (.86, .62, .36, .24, .2)[min(4, i * 3 // wide + (wide > 3 and i > 3))])


def deck(way): s = Hull(way); s.deck(); kit.keep(name('deck', way), LONG / 2, FOOT - 34)


def name(what, way): return f'lb_{what}_{"r" if way > 0 else "l"}'


def side(way): s = Hull(way); s.side(); kit.keep(name('side', way), LONG / 2, FOOT + 30)


def cloth(s, rows, x0, x1, y0, y1, belly, phase, slant=0.0):
    """A square sail between two spars: x0 is the edge at the mast, belly how far the wind fills it. In the cloth of an evening the sun is going down."""
    for y in range(y0, y1):
        v = (y - y0) / (y1 - y0); full = belly * math.sin(math.pi * min(1, v * 1.04)) ** .8
        for i in range(x1 - x0):
            u = i / (x1 - x0); flap = math.sin(u * 5 + v * 4 - phase) * 1.6 * u; x = x0 + i + full * (.25 + .75 * u) + flap; y_ = y + slant * u * 6 + flap * .4 * (1 - abs(2 * v - 1))
            stripe = SUN if rows is DUSK and ((u - .5) / .27) ** 2 + ((v - .86) / .34) ** 2 < 1 and int(v * 26) % 4 != 3 - (v < .8) * 9 else rows[int(v * 7) % len(rows)]; X = s.x(int(x)) / LONG
            t = .80 - .34 * abs(v - .36) - .20 * math.sin(u * math.pi * 1.6 + .5 + flap * .3) + (noise(i * .10, y * .07, 5) - .5) * .20 - (X - .5) * .5
            if i % 32 == 31: t -= .13
            for e in (0, 1): s.put(x + e, y_, tone(stripe, t)); s.put(x + e, y_ + 1, tone(stripe, t))


def rig(way, frame=None, rows=(CREAM, AMBER), kind=''):
    """Mast, ropes and flag. With a frame the sails are set, without one they are rolled up on their spars."""
    s = Hull(way); M = SHEET; top = 14; rope = '4a3226'; y0, y1 = 34, 134
    for a, e in (((M, top + 6), (STERN + 12, FOOT - 44)), ((M, top + 6), (BOW - 10, FOOT - 46)), ((M, top + 26), (M - 58, FOOT - 42)), ((M, top + 26), (M + 58, FOOT - 42))): l([(s.x(a[0]), a[1]), (s.x(e[0]), e[1])], rope, 1)
    if frame is not None:
        ph = frame * math.tau / 4
        for j in range(92):                                                        # the jib, behind the mast
            wide = int((92 - j) * .72); sag = math.sin(j / 92 * math.pi) * 5 + math.sin(ph + j * .06) * 1.2; edge = M - 8 - (92 - j) * .0
            for i in range(wide * 2):
                i /= 2; x = M - 5 - i; y = 44 + j + i * .28; t = .82 - i / 90 * .28 - j / 92 * .16 + (noise(i * .14, j * .1, 9) - .5) * .18 - (.12 if (j + int(i) // 3) % 17 == 16 else 0); [s.put(x - sag * i / max(1, wide), y + e, tone(rows[min(6, int(j / 92 * 7))] if rows is DUSK else CREAM, t)) for e in (0, 1)]
        cloth(s, rows, M + 3, M + 96, y0, y1, 15, ph)
    else:
        for x0, x1, y in ((M + 2, M + 98, y0 + 1), ):
            for x in range(x0, x1):
                r = 5 + 1.4 * math.sin((x - x0) * .42) - (1.6 if (x - x0) % 16 < 2 else 0)
                for q in range(int(-r), int(r) + 1): s.put(x, y + 6 + q, tone(rows[(x - x0) // 16 % len(rows)] if rows is not DUSK else DUSK[(5, 3, 4, 2, 5, 1)[(x - x0) // 16 % 6]], .74 - (q + r) / (2 * r) * .5 - (.3 if (x - x0) % 16 < 2 else 0)))
        for j in range(60):
            r = 3.2 + math.sin(j * .5) * .6
            for q in range(int(-r), int(r) + 1): s.put(M - 7 + q - j * .02, 58 + j, tone(DUSK[(1, 2, 3, 4, 5)[j // 13]] if rows is DUSK else CREAM, .78 - (q + r) / (2 * r) * .45 - (.3 if j % 13 < 2 else 0)))
    for y in ((y0 - 2, ) if frame is None else (y0 - 2, y1)):
        for x in range(M - 4, M + 102): [s.put(x + (0 if y < 60 else 3), y + q, tone(WOOD, (.86, .56, .30)[q])) for q in range(3)]
    s.post(M, FOOT, FOOT - top, 7); [b(s.x(M) - 4, y, 9, 3, '3a2018') or b(s.x(M) - 4, y, 9, 1, 'dfae4a') for y in (FOOT - 26, y0 + 6)]
    for i in range(30):                                                            # the teal flag
        wave = math.sin(i * .30 - (frame or 0) * math.tau / 4) * (.6 + i * .09); w = 11 - i * .34
        for q in range(int(w)): s.put(M + 4 + i, 14 + wave + q + i * .16, tone(ramp('14504c 1f7a74 2a9c94 5cc4b4 a4e4d0'), .62 - q / 12 * .3 + math.cos(i * .30 - (frame or 0) * math.tau / 4) * .22))
    kit.keep(name(kind + ('rig' if frame is None else 'sail'), way) + ('' if frame is None else f'-{frame}'), LONG / 2, FOOT)


def wheel(frame):
    kit.begin(40, 54); x, y = 20, 20; a0 = frame * math.tau / 32
    b(x - 4, y + 4, 9, 28, '5e3826'); b(x - 4, y + 4, 3, 28, 'b07c4c'); b(x + 3, y + 4, 2, 28, '3a2018'); b(x - 7, y + 30, 15, 3, 'dcae74'); b(x - 7, y + 32, 15, 2, '5e3826')
    for a in range(8): l([(x, y), (x + math.cos(a * math.tau / 8 + a0) * 16, y + math.sin(a * math.tau / 8 + a0) * 16)], '875534', 2); u, v = x + math.cos(a * math.tau / 8 + a0) * 17, y + math.sin(a * math.tau / 8 + a0) * 17; b(u - 1, v - 1, 3, 3, 'dcae74')
    for r, c in ((12.6, '5e3826'), (11.8, 'b07c4c'), (11, 'dcae74')): [b(x + math.cos(q * .05) * r, y + math.sin(q * .05) * r, 1, 1, c if r < 12 or math.sin(q * .05) + math.cos(q * .05) > -.4 else 'dcae74') for q in range(126)]
    o(x, y, 4, 4, '5e3826'); o(x, y, 3, 3, 'dfae4a'); b(x - 1, y - 2, 2, 2, 'fff0b8'); kit.keep(f'lb_wheel-{frame}', 20, 53)


def lamp():
    kit.begin(20, 74); b(9, 16, 3, 56, '5e3826'); b(9, 16, 1, 56, 'b07c4c'); b(6, 70, 9, 3, '3a2018'); b(4, 2, 13, 3, '3a2018'); b(7, 0, 7, 2, 'dfae4a'); b(5, 5, 11, 13, '3a2018'); b(6, 6, 9, 11, 'f0a848'); b(7, 7, 7, 9, 'ffd27a'); b(9, 9, 3, 5, 'fffbe0'); b(4, 17, 13, 2, 'dfae4a'); kit.lamp(10, 11, 62); kit.keep('lb_lamp', 10, 73)


def captain(frame):
    """Captain Wake asleep in his hammock, cap over his brow, rising and sinking with his breath."""
    folk.figure('heroWake', **WAKE); who = kit.parts['heroWake_down'][0].copy(); [kit.parts.pop(k) for k in list(kit.parts) if k.startswith('heroWake')]; [kit.lamps.pop(k) for k in list(kit.lamps) if k.startswith('heroWake')]
    box = who.getbbox(); who = who.crop((box[0], box[1], box[2], box[3] - 4)); px = who.load(); sink = (0, 1, 2, 1)[frame]
    kit.begin(112, 78); g = 74
    for x in (6, 102): b(x, 14, 5, g - 14, '5e3826'); b(x, 14, 2, g - 14, 'b07c4c'); b(x - 1, 12, 7, 3, 'dcae74'); b(x - 1, g - 2, 7, 2, '3a2018')
    line = lambda x: 24 + (27 + sink) * math.sin(math.pi * clip((x - 11) / 90)) ** .62
    bands = ('2a9c94', 'fff0d0', 'e0884a', 'fff0d0'); lay = kit.im
    for x in range(22, 92):                                                        # the far edge of the cloth
        y = line(x) - 9; [b(x, y + j, 1, 1, mix(bands[(x // 7) % 4], '241a30', .42)) for j in range(10)]
    lay.alpha_composite(who, (56 - who.width // 2, int(line(56)) - who.height + 3 - (1 if frame in (0, 3) else 0)))
    for x in range(20, 94):
        y = line(x); deep = 13 * math.sin(math.pi * (x - 20) / 74) ** .5 + 1
        for j in range(int(deep)): t = j / 14; b(x, y + j, 1, 1, mix(mix(bands[(x // 7) % 4], 'fff4d0', .25 * (1 - t)), '3a2440', t * .52 + (.16 if (x + j) % 7 == 0 else 0) + (x - 20) / 74 * .12))
        b(x, y, 1, 1, 'fff6dc')
    for x0, x1 in ((10, 21), (102, 93)): [l([(x0, 18 + q), (x1, line(x1) - 6 + q * 6)], 'e0c490', 1) for q in (0, 1, 2)]
    kit.keep(f'lb_wake-{frame}', 56, g)


def foam(way, frame, fast):
    """White water along the near side, and at the bow when the boat is under way."""
    s = Hull(way); ph = frame * math.tau / 4
    for x in range(STERN - 3, BOW + 1):
        y = s.keel(x) - 13 + 2.0 * math.sin(x * .07 + ph) + 1.2 * math.sin(x * .19 - ph); low = s.keel(x)
        for j in range(int(y), int(low) + 5):
            if j < y + 1.6: s.put(x, j, (238, 250, 246, 255) if noise(x * .2, frame * 3.1, 2) > .22 else (168, 212, 220, 255))
            elif j <= low + 1: k = noise(x * .12 + frame, j * .5, 6); s.put(x, j, (92, 168, 188, 214) if k > .62 else (44, 118, 156, 196))
            elif noise(x * .11, j * .6 + frame * 1.7, 5) > .60: s.put(x, j, (150, 212, 220, 170))
    if fast:
        q = random.Random(frame * 7 + 3)
        for _ in range(110):
            u = q.random() ** 1.6; x = BOW - 8 - u * 84; y = s.keel(min(BOW - 9, x)) - 9 - (1 - u) ** 2 * 13 * q.random() + u * 9 + q.random() * 5
            for i in range(q.choice((2, 3, 4))): s.put(x + i, y, (255, 255, 255, 255) if u < .55 else (206, 236, 240, 235))
        for i in range(26): x = STERN - 12 + i * 2; s.put(x, s.keel(STERN + 12) + 3 + (i * 7 + frame * 3) % 9, (236, 250, 250, 235)); s.put(x + 1, s.keel(STERN + 12) + 3 + (i * 7 + frame * 3) % 9, (190, 228, 236, 220))
    kit.keep(name('run' if fast else 'foam', way) + f'-{frame}', LONG / 2, FOOT + 32)


def small():
    kit.begin(26, 8); [b(x, 3 + ((x // 4) % 2), 3, 1, 'eefaf6' if x % 8 < 5 else 'b8dce4') for x in range(1, 24, 3)]; b(5, 6, 9, 1, 'a8d4dc'); b(12, 1, 8, 1, 'd8f0f0'); kit.keep('lb_trail', 13, 4)
    for f in range(4):                                                             # one great wave, seen from above, that runs along its own crest
        kit.begin(210, 46); q = random.Random(5)
        for x in range(210):
            u = x / 209; high = math.sin(math.pi * u) ** .7; y0 = 30 - 17 * high + 1.6 * math.sin(x * .12 + f * 1.57); px = kit.im.load()
            for j in range(int(26 * high) + 2):
                y = int(y0 + j)
                if not 0 <= y < 46: continue
                t = j / (26 * high + 1); n = noise(x * .10 + f * .8, j * .35, 4)
                c = (250, 255, 253, 255) if j < 2 + 3 * n else (190, 232, 236, 250) if n > .66 - .2 * t else tuple(hx(('4c9cb4', '2c7898', '1c587c', '143f62')[min(3, int(t * 4))])) + (int(245 * (1 - t ** 3)),)
                px[x, y] = c
            if n > .5 and high > .4: px[x, max(0, int(y0) - 3)] = (240, 252, 250, 220)
        kit.keep(f'lb_wave-{f}', 105, 40)


def boat():
    kit.parts.clear(); kit.lamps.clear()
    for way in (1, -1):
        deck(way); side(way); rig(way)
        for f in range(4): rig(way, f); foam(way, f, False); foam(way, f, True)
    for f in range(4): wheel(f); captain(f)
    lamp(); small()


def sails():
    """The Maybe Tuesday in the cloth of an evening. A sheet of its own: it is only read for somebody who has it."""
    kit.parts.clear(); kit.lamps.clear()
    for way in (1, -1): rig(way, None, DUSK, 'sun'); [rig(way, f, DUSK, 'sun') for f in range(4)]


def crop(parts):
    """Cuts the clear border off every picture; its pivot moves along."""
    out = {}
    for n, (im, px, py, tile) in parts.items():
        a, t, z, e = im.getbbox(); out[n] = (im.crop((a, t, z, e)), px - a, py - t, tile)
    return out


def pack(parts, file, size=2048, pad=2):
    """Shelf by shelf, tallest first; the list has the form WorldArt reads."""
    order = sorted(parts, key=lambda n: (-parts[n][0].height, n)); x = y = pad; row = 0; spots = {}
    for n in order:
        im = parts[n][0]
        if x + im.width + pad > size: x = pad; y += row + pad * 2; row = 0
        spots[n] = (x, y); x += im.width + pad * 2; row = max(row, im.height)
    high = next(h for h in (512, 1024, 2048, 4096) if y + row + pad <= h); sheet = Image.new('RGBA', (size, high)); lines = []
    for n in order:
        im, px, py, _ = parts[n]; sheet.paste(im, spots[n]); lines.append(f'{n} {spots[n][0]} {spots[n][1]} {im.width} {im.height} {round(px)} {round(py)}')
        lines += [f'@ {n} {a} {e} {r} {k}' for a, e, r, k in kit.lamps.get(n, ())]
    sheet.save(os.path.join(OUT, file + '.png'), optimize=True); open(os.path.join(OUT, file + '.txt'), 'w', newline='\n').write('\n'.join(sorted(lines)) + '\n'); print(file, sheet.size, len(parts), 'pictures')


if __name__ == '__main__':
    todo = sys.argv[1:] or ['boat', 'sails', 'isles', 'sea', 'sunset']
    if 'boat' in todo: boat(); pack(crop(kit.parts), 'LongBlue')
    if 'sails' in todo: sails(); pack(crop(kit.parts), 'LongBlueSails', 1024)
    if set(todo) & {'isles', 'sea', 'sunset', 'shores'}:
        import longblue_isles as far
        if 'shores' in todo: far.shores()
        if 'isles' in todo: far.isles_()
        if 'sea' in todo: far.sea()
        if 'sunset' in todo: far.sunset()
