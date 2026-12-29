"""Nerissa at Amberlake, on the wet evenings of The Forgotten Debt: the mermaid of Mermaid Shoal (merfolk.py), sitting on the end of the pier with
her tail in the water. Owner 2026-12-29: "make her our style, ours is prettier".

    debtSinger0..2   what ThirdVisitor shows. The point it stands on is on the boards beside her, 23 pixels in from the edge she sits on.
    thirdLake        the picture in the journal, 192 x 120

The names are those of third_page.py. WorldArt reads this sheet after that one, so these are the pictures one sees.

python3 lakesinger.py        writes LakeSinger.png and .txt          python3 lakesinger.py look   shows them"""
import math, os, random, sys
from PIL import Image, ImageDraw, ImageOps
import folk, kit, longblue, merfolk as mf, vista as v
from clay import noise
from folk import E, P, SKIN, tones
from kit import b, l, mix, o
from merfolk import dot, run, shape, wave
from vista import clip, hx, lerp

W, H, SEAT, EDGE, WET = 84, 92, 44, 5, 59                # SEAT: the boards she sits on; EDGE: where they end; WET: the water, all in the coordinates of folk.py
HAIR, TIPS, TOP, TAIL, END, FIN, RIM = '3a9ad8', 'a0ecf0', 'f6fbff', '3a7ae0', '5cc8e8', '5cc4f0', 'd4fbf4'


def ring(x, y, r, front, alpha):
    """Half a ring on the water: the far half lies behind the tail, the near half in front of it."""
    px = kit.im.load()
    for a in range(-r, r + 1):
        e = round(r * .30 * math.sqrt(max(0, 1 - (a / (r + .5)) ** 2))) * (1 if front else -1); X, Y = round(x + a) + mf.OX, round(y + e) + mf.OY
        if 0 <= X < W and 0 <= Y < H and (a + r) % 7 != 3: px[X, Y] = hx('dcfaf8') + (alpha,)


FAN = ('...LlLlL...', '.lPlPlPlPl.', 'LPpPpPpPpPL', 'lPpPpPpPpPl', '.PpPpPpPpP.', '.dPpPpPpPd.', '..dPpPpPd..', '...dPpPd...', '..DddddDD..', '..DdD.DdD..')


def shell(x, y, dy):
    """The shell she holds out: one can hear something in it."""
    for j, row in enumerate(FAN):
        for i, k in enumerate(row):
            if k != '.': dot(x - 5 + i, y - 6 + j + dy, {'L': 'fffaf0', 'l': 'ffe2d4', 'P': 'ffbcae', 'p': 'f08c90', 'd': 'd4687e', 'D': 'b04a68'}[k])


def sit(t, mood=None):
    """She sits sideways: her lap lies on the boards, the tail goes over their edge and ends in the water."""
    s = SKIN[0]; dy = round(.6 * wave(t)); m = lambda q: folk.move(q, 0, dy); sw = wave(t, .8); a, c = wave(t, .6), wave(t, 1.6)
    kit.begin(W, H); px = kit.im.load()
    for x, y in E(17, SEAT, 12, 2.2):
        if x > EDGE: px[x + mf.OX, y + mf.OY] = (12, 20, 40, 110)
    mf.drift(t, HAIR, dy, -1, TIPS)
    # ---- the tail: what is under the water lets the water through
    x1 = -3.6 + 1.0 * c; whole = kit.im; kit.im = Image.new('RGBA', (W, H)); kit.d = ImageDraw.Draw(kit.im); ray = lambda a_, e: 1.0 if int(math.degrees(math.atan2(a_ - x1, e - WET + 4)) + 180) % 17 < 6 else -.3
    for way in (-1, 1):
        wing = folk.move(P(*[(12 + x1 + way * e + c * d / 7, WET - 2 + d * .92) for d, e in ((-1, -1), (-1, 1.6), (2, 4.2), (5.4, 8.2), (8.6, 12), (11.6, 13.4), (13.4, 12.6), (13.6, 9.4), (12.4, 5.8), (10, 2.8), (7.4, .6), (4, -1))]), -12, 0); shape(wing, FIN, 3.2 if way > 0 else 2.7, .5, .7, ray)
        shape({(x, y) for x, y in wing if y > WET + 1 and (x, y + 2) not in wing}, RIM, 3.9, .4, .4, ray)
    pix = run((17, 36, 6.0), (13.5, 38.6, 5.8), (7.6, 39.6, 5.2), (2.2, 42.2, 4.6), (-1.6, 47, 3.7 + .1 * a), (-3.0 + .4 * a, 52, 2.8), (x1, 57, 2.0), (x1 + .2 * c, 60.5, 1.4)); glint = lambda x, y: 1.15 if (x + (y // 2 % 2) * 2) % 4 == 0 and y % 2 == 0 and x < 12 else -.25
    shape(pix, TAIL, 3.2, 1.0, .5, glint); shape({(x, y) for x, y in pix if y > 47 + (1 if x % 4 < 2 else 0)}, END, 3.2, .8, .4, glint); part = kit.im; q = part.load()
    for y in range(WET + mf.OY, H):
        for x in range(W):
            if q[x, y][3]: q[x, y] = tuple(int(i) for i in lerp(q[x, y][:3], hx('1f5c98'), .34)) + (190,)
    kit.im = whole; kit.d = ImageDraw.Draw(whole); f = round(t * 3) % 3; ring(x1, WET, 7 + f * 3, False, 210 - f * 50); whole.alpha_composite(part); ring(x1, WET, 7 + f * 3, True, 235 - f * 50); ring(x1, WET, 4, True, 255)
    # ---- the rest of her, as in merfolk.mer
    shape(m(run((23.4, 30, 2.3), (26.8, 33.4, 2.1), (30.4, 32.6 + .4 * sw, 1.9))), s, 2.6); mf.shift(dy, lambda: mf.frill(t, FIN, RIM)); fold = lambda x, y: .7 * math.sin(x * 1.45 + 1)
    shape(m(P((12, 28), (22, 28), (22.5, 34), (11.5, 34))), TOP, 3.3, 1.2, .8, fold); shell(33, 28 + round(.4 * sw), dy); shape(m(E(31.6, 33 + .4 * sw, 2.3, 1.9)), s, 3.3)
    shape(m(run((10.8, 30.4, 2.3), (8.6, 34.6, 2.1), (9.6, 39.4, 2.0))), s, 3.4); shape(m(E(10, 40.4, 2.5, 1.9)), s, 3.5); shape(m(E(11, 30, 3.2, 2.5)), TOP, 3.7); shape(m(E(23, 30, 2.6, 2.3)), TOP, 2.8); dot(8, 37 + dy, 'fffaf4'); dot(10, 37 + dy, 'fffaf4')
    mf.chain(13, 21, 28, dy, 1.4); mf.scallop(17, 31.2, 1.9, 'ffb8c0', None, dy); folk.face(s, '2f8fd8', dy, HAIR, None, False, mood, True, None); folk.front_hair('long', HAIR, dy)
    shape(m(run((6, 24, 2.4), (5.4 + sw * .4, 30, 2.3), (4.6 + sw * .8, 36, 1.4))), TIPS, 3.2, .8, .6, lambda x, y: .6 * math.sin(x * 1.9)); mf.ear(FIN, RIM, dy); mf.tiara(dy)
    return kit.im


def singer():
    """The three pictures of the pier. She looks at whoever comes along the boards, so they are turned round."""
    mf.OX, mf.OY = 28, 8
    for f in range(3): kit.im = ImageOps.mirror(sit(f / 3)); kit.lamp(W - 1 - (33 + mf.OX), 28 + mf.OY, 24, 'w'); kit.keep(f'debtSinger{f}', W - 1 - (EDGE + mf.OX) - 23, SEAT + mf.OY)


def lake():
    """The evening itself: a full moon, mist on the water, the lantern of the pier, and somebody who looks at you."""
    w, h, far = 192, 120, 62; kit.begin(w, h); v.heaven('0c1440 121f52 1c2f66 2c457c 456494 6c8aa8 a4b4b8', 5, far + 4, .8); im = kit.im; q = random.Random(12)
    for i in range(46): x, y = q.uniform(3, w - 3), q.uniform(3, 44); b(x, y, 1, 1, q.choice(('fff8dc', 'a8b4e0', '7c90c8')))
    import pearl_scenes as ps; ps.full_moon(50, 27, 14, 'fff6dc', 'c8d0f0'); px = im.load()
    for y0, x0, x1, c in ((20, 20, 66, 'c4cce4'), (24, 34, 92, '8ea2c8'), (35, 8, 58, '9cb0d0'), (14, 96, 158, '3a5288'), (17, 112, 180, '32487c')):      # thin clouds that lie across the light
        for x in range(x0, x1):
            u = (x - x0) / (x1 - x0); n = noise(x * .11, y0, 3); [px.__setitem__((x, y0 + j), tuple(int(i) for i in lerp(px[x, y0 + j][:3], hx(c), .62)) + (255,)) for j in range(1 + round(2.2 * math.sin(math.pi * u) * n))]
    for tone, base, tall, seed, k in ((v.ramp('2a4470 34507e 3e5c88'), 52, 17, 3, .020), (v.ramp('16294e 1d345c 26416c'), 58, 14, 9, .034)):               # the hills on the other shore
        for x in range(w):
            top = base - tall * noise(x * k, 2, seed) - 4 * noise(x * .16, 5, seed)
            for y in range(int(top), far + 1): px[x, y] = tone[int(clip(.9 - (y - top) / 16 + (noise(x * .3, y * .5, seed) - .5) * .5, 0, .999) * 3)] + (255,)
    for i, y in enumerate(range(43, 60)): b(20 - i // 6, y, 4 + i // 5, 1, ('d8d4d0', 'b05a5c')[(i // 4) % 2]); b(20 - i // 6, y, 1, 1, ('f4f0e4', 'd07c70')[(i // 4) % 2])      # the lighthouse
    b(18, 41, 8, 2, '1c2c50'); b(20, 37, 4, 4, 'ffe89a'); b(19, 36, 6, 1, '1c2c50'); b(21, 35, 2, 1, '1c2c50'); v.orb(22, 39, 2, 'fffbe0', 'ffd890', 3, 1.6)
    t_ = v.ramp('0c1c40 13294f 1b3a64 28507a 44749a 86acbc e4ecdc')
    for y in range(far, h):
        for x in range(w):
            d = (y - far) / (h - far); k = noise(x / (3 + d * 9), y * (1.5 - d * .7), 7); t = .50 - d * .28 + (k - .5) * .55; g = abs(x - 50 + 2 * math.sin(y * .5)) / (5 + d * 17); t += .55 * (1 - g * .5) if g < 1 and k > .40 + .16 * g else 0
            g = math.hypot((x - 166) / (9 + d * 6), 0); t += .16 if g < 1 and k > .5 else 0; px[x, y] = t_[int(clip(t, 0, .999) * 7)] + (255,)
    for y in range(far, h):
        for x in range(150, 184):
            k = noise(x / 6, y * 1.2, 4)
            if k > .60 and abs(x - 167) < 4 + (y - far) * .16: px[x, y] = tuple(int(i) for i in lerp(px[x, y][:3], hx('ffb860'), .5)) + (255,)               # the lantern in the water
    for y0, x0, x1, a in ((60, 0, 120, .34), (63, 40, 192, .26), (68, 0, 74, .22), (73, 84, 150, .16)):                                                     # mist
        for x in range(x0, x1):
            u = (x - x0) / (x1 - x0); tall = 3.4 * math.sin(math.pi * u) * (.5 + noise(x * .06, y0, 8))
            for j in range(-round(tall), round(tall) + 1): px[x, y0 + j] = tuple(int(i) for i in lerp(px[x, y0 + j][:3], hx('c8dce4'), a)) + (255,)
    # ---- the end of the pier: she sits at x 119, the boards end at 107
    seat, at = 80, 119; deck = at + EDGE - 17; wood = ('2c1712', '4c2c1c', '74472c', '9c6638', 'c48e50', 'e8c07c')
    for x in (deck + 5, deck + 45, deck + 80):
        for y in range(seat + 8, 112): [b(x + i, y, 1, 1, mix(wood[4 - i * 4 // 6], '17304c', .0 if y < 102 else .55)) for i in range(5)]
        [b(x - 3 + i, 111 + (0 < i < 10), 1, 1, 'cfeef0') for i in range(11)]
    for y in range(seat - 3, seat + 5):
        for x in range(deck + (seat + 4 - y) // 3, w): r = (y - seat + 3) // 4; k = 3 + (noise(x * .16, r * 5 + y * .3, 2) > .55) - ((y - seat + 3) % 4 == 3) * 2 + (x < deck + 4); b(x, y, 1, 1, wood[int(clip(k, 0, 5))])
    b(deck, seat + 5, w - deck, 6, wood[1]); b(deck, seat + 5, w - deck, 1, wood[4]); b(deck, seat + 10, w - deck, 1, wood[0]); [b(x, seat + 6, 1, 4, wood[0]) for x in range(deck + 19, w, 27)]
    for y in range(44, seat + 2): [b(164 + i, y, 1, 1, wood[4 - i]) for i in range(4)]
    b(160, 28, 13, 2, '2a2530'); b(162, 26, 9, 2, '2a2530'); b(161, 30, 11, 13, 'ffb848'); b(163, 31, 7, 11, 'ffe08a'); b(165, 33, 3, 6, 'fffbe6'); [b(x, 30, 1, 13, '2a2530') for x in (160, 172)]; b(160, 43, 13, 2, '2a2530'); b(165, 23, 3, 3, '3a3546')
    # its light, in flat rings, on everything that is there already and on her
    mf.OX, mf.OY = 28, 8; her = sit(0); base = kit.im = im; kit.d = ImageDraw.Draw(im); im.alpha_composite(her, (at - 17 - mf.OX, seat - SEAT - mf.OY)); px = im.load()
    for y in range(h):
        for x in range(w):
            r = math.hypot(x - 166, (y - 36) * 1.1)
            if 9 < r < 62: k = (.34, .24, .15, .08)[min(3, int((r - 9) / 13.5))]; c = px[x, y][:3]; px[x, y] = tuple(min(255, int(i + j * k * (.35 + i / 255 * .65))) for i, j in zip(c, (255, 176, 84))) + (255,)
    for x, y in ((84, 70), (92, 88), (76, 97), (128, 38), (100, 104), (66, 82), (140, 50), (88, 46), (112, 30)): b(x, y, 1, 1, 'e8fffa'); [px.__setitem__((x + i, y + j), tuple(int(n) for n in lerp(px[x + i, y + j][:3], hx('8ff0ea'), .55)) + (255,)) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))]
    for x0, n, s in ((4, 7, 1), (178, 5, 4)):                                                                                                                # reeds close to us
        for i in range(n):
            x, tall = x0 + i * 3 + (i * 5) % 3, 20 + (i * 11 + s) % 17
            for j in range(tall): b(x + 3.2 * math.sin(j / tall * 1.3 + i) * (j / tall), h - j, 2 if j < tall * .5 else 1, 1, mix('0a1428', '1f3f58', j / tall))
            if i % 2 == 0: X = x + 3.2 * math.sin(1.3 + i); b(X - 1, h - tall - 5, 3, 7, '3c2a34'); b(X - 1, h - tall - 5, 1, 6, '6c4a48')
    for i, c in enumerate(('241831', 'ffba51', '241831')): kit.d.rectangle((i, i, w - 1 - i, h - 1 - i), outline='#' + c)
    kit.im = im; kit.keep('thirdLake', w / 2, h)


if __name__ == '__main__':
    kit.parts.clear(); kit.lamps.clear(); singer(); lake()
    if 'look' in sys.argv:
        Z = 5; out = Image.new('RGBA', (192 * Z + W * Z, 120 * Z), '#1f4a78'); out.alpha_composite(kit.parts['thirdLake'][0].resize((192 * Z, 120 * Z), 0)); out.alpha_composite(kit.parts['debtSinger0'][0].resize((W * Z, H * Z), 0), (192 * Z, 40)); path = os.path.join(os.environ.get('S', '.'), 'p/lakesinger.png'); out.save(path); print(path, out.size)
    else: longblue.pack(longblue.crop(kit.parts), 'LakeSinger', 512)
