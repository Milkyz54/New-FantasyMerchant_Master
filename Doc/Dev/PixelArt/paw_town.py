"""The houses of Pawprint Harbor: round, pastel, with ears. Eyes for windows, a mouth for a door, and shingles where the fur would be. Light from the top
left, warm windows, one thin line of blue ink as round its cats. 24 pixels are one unit.
    python3 paw_town.py [out.png]     a look at them
What stands about in the streets is in paw_things.py; paw_pack.py writes the sheets."""
import math, random, sys
from PIL import Image, ImageDraw, ImageFilter
import kit
from kit import b, begin, dark, keep, l, lamp, light, mix, o, poly
from clay import noise
from tudor import tone
import paw_cats as cats

INK = '22233b'
def ramp(base): return [mix(base, '2e2a58', .66), mix(base, '3a3466', .46), mix(base, '4a4274', .26), mix(base, '6a5a8a', .10), base, mix(base, 'fff6de', .34), mix(base, 'fffbee', .68)]
WALL = {k: ramp(v) for k, v in dict(pink='f0b2ae', mint='aed8c8', yellow='f8d99c', lilac='cdbbe6', blue='acc9ea', cream='f1e2cb', peach='f3c6a2', white='ebe6ee').items()}
ROOF = {k: ramp(v) for k, v in dict(pink='d9808c', mint='68a89c', yellow='e0a45c', lilac='8f78c2', blue='6c92cc', plum='7a62a8', teal='4c8c92', rose='c46a80').items()}
WOOD = ramp('b98a68'); BOARD = ramp('d0a884'); STONE = ramp('b0aabc'); CARD = ramp('d4a878'); ROPE = ramp('d9c49a'); IRON = ramp('5c5a7c')
GLOW = ['7c3a2a', 'b4602c', 'e0923a', 'f8c056', 'ffe08a', 'fff4c4']; LEAFY = ['24404c', '34605a', '4c8464', '74ac70', 'a4cc84', 'd4e8a4']


# ---- forms ------------------------------------------------------------------------------------------------------------------------------------------
def shape(draw):
    """A mask of the picture's size."""
    m = Image.new('L', kit.im.size); draw(ImageDraw.Draw(m)); return m


def solid(mask, colours, rise=9, tex=None, base=3.7, side=.95, cast=0):
    """Fills a mask as something round-edged: `rise` pixels from its border it is flat. tex(x, y) adds to the tone; a tuple from it changes the ramp."""
    box = mask.getbbox()
    if not box: return
    x0, y0, x1, y1 = box; m = mask.point(lambda v: 255 if v > 127 else 0); pad = Image.new('L', (kit.im.width + 4, kit.im.height + 4)); pad.paste(m, (2, 2)); high = [[0] * (x1 - x0 + 2) for _ in range(y1 - y0 + 2)]; now = pad
    for i in range(rise):
        p = now.load(); any_ = False
        for y in range(y0 - 1, y1 + 1):
            for x in range(x0 - 1, x1 + 1):
                if p[x + 2, y + 2] > 127: high[y - y0 + 1][x - x0 + 1] = i + 1; any_ = True
        if not any_: break
        now = now.filter(ImageFilter.MinFilter(3)) if i % 2 else _cross(now)
    f = lambda h: math.sqrt(max(0, 1 - (1 - min(1, h / rise)) ** 2)) * rise; px = kit.im.load(); g = [[f(v) for v in row] for row in high]
    for y in range(y0, y1):
        for x in range(x0, x1):
            j, i = y - y0 + 1, x - x0 + 1
            if not high[j][i]: continue
            a = lambda q, w: g[max(0, min(len(g) - 1, w))][max(0, min(len(g[0]) - 1, q))]; nx = a(i + 1, j) - a(i - 1, j); ny = a(i, j + 1) - a(i, j - 1); k = base + side * (nx * .55 + ny * .75) / math.sqrt(1 + (nx * nx + ny * ny) / 4) - (y - y0) / max(1, y1 - y0) * .5; R = colours
            if tex:
                t = tex(x, y)
                if isinstance(t, tuple): R, t = t
                k += t
            px[x, y] = tone(R, max(.4, k))


def _cross(im):
    w = Image.new('L', im.size)
    from PIL import ImageChops
    out = im
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)): out = ImageChops.darker(out, ImageChops.offset(im, dx, dy))
    return out


def shingles(size=7, high=6, seed=0):
    """Scales of a roof, row over row."""
    def t(x, y):
        row = y // high; q = x + (row % 2) * size // 2 + 1000 * size; e = y % high; c = q % size; edge = abs(c - (size - 1) / 2) / (size / 2)
        return (.35 if e == 0 else 0) - (1.0 if e == high - 1 - (1 if edge > .7 else 0) else .5 if c == 0 else 0) + (kit_hash(q // size, row, seed) - .5) * .7
    return t


def kit_hash(i, j=0, s=0): v = math.sin(i * 127.1 + j * 311.7 + s * 74.7) * 43758.5453; return v - math.floor(v)
def plaster(seed=0): return lambda x, y: (noise(x / 7, y / 5, seed) - .5) * .8
def boards(high=6, seed=0, up=False):
    def t(x, y):
        a, e = (x, y) if up else (y, x); return (-1.0 if a % high == 0 else .3 if a % high == 1 else 0) + (kit_hash(a // high, 0, seed) - .5) * .8 + (noise(e / 11, a / 2, seed) - .5) * .6
    return t


def ear(m, x, y, s, w=15, h=20):
    """One ear of a roof, standing on (x, y); s -1 left, 1 right."""
    m.polygon([(x - w, y + 6), (x + s * 7 - 1, y - h), (x + s * 7 + 1, y - h), (x + w, y + 6)], fill=255)


def ears(cx, y, half, colours, inner='f0a8a8', w=15, h=20, tex=None):
    for s in (-1, 1): solid(shape(lambda m: ear(m, cx + s * half, y, s, w, h)), colours, 6, tex); poly([(cx + s * half - w * .42, y + 3), (cx + s * (half + 5.4), y - h * .58), (cx + s * half + w * .42, y + 3)], inner); poly([(cx + s * half - w * .42, y + 3), (cx + s * (half + 5.4), y - h * .58), (cx + s * half - w * .12, y + 3)], mix(inner, 'ffffff', .3))


def eye(x, y, r, shut=0, glow=True):
    """A round window with the slit of a cat's eye. shut: 0 open, 1 half, 2 closed."""
    o(x, y, r + 2, r + 2, INK)
    if shut == 2: o(x, y, r, r, 'c9b8d8'); o(x, y - 1, r - 1, r - 1, 'dccfe6'); kit.d.arc((x - r + 1, y - r * .7, x + r - 1, y + r * .7), 15, 165, fill='#' + INK, width=2); return
    for i, c in enumerate(GLOW[2:]): o(x - i * .3, y - i * .5, r - i * r * .2, r - i * r * .2, c)
    o(x, y, max(1.4, r * .24), r * .78, INK); b(x - r * .55, y - r * .6, 2, 2, 'ffffff'); lamp(x, y, r * 4.4)
    if shut == 1: kit.d.pieslice((x - r, y - r, x + r, y + r), 180, 360, fill='#c9b8d8'); b(x - r, y, r * 2 + 1, 1, INK)


def whiskers(cx, y, near, far):
    for s in (-1, 1): l([(cx + s * near, y), (cx + s * far, y - 4)], INK); l([(cx + s * near, y + 5), (cx + s * far, y + 6)], INK)


def nose(x, y, r=4): poly([(x - r, y), (x + r, y), (x, y + r)], 'd8737e'); poly([(x - r + 1, y), (x + 1, y), (x - 1, y + 2)], 'f4a0a4')


def door(cx, g, w, h, wood=WOOD, light_=False):
    """A round-headed door: with a small round pane, or open and lit."""
    q = w / 2; arch = lambda m, e=0: (m.ellipse((cx - q - e, g - h - e, cx + q + e, g - h + w + e), fill=255), m.rectangle((cx - q - e, g - h + q, cx + q + e, g), fill=255)); solid(shape(lambda m: arch(m, 3)), STONE, 3)
    if light_: solid(shape(arch), GLOW, 12, base=2.6); lamp(cx, g - h * .4, w * 1.6)
    else:
        solid(shape(arch), wood, 4, boards(5, 3, True)); o(cx, g - h + q + 2, 3.4, 3.4, INK); o(cx, g - h + q + 2, 2.4, 2.4, GLOW[4]); b(cx + q - 5, g - h * .38, 2, 2, 'ffe08a'); lamp(cx, g - h + q + 2, 14)


def steps(cx, g, w, n=2):
    for i in range(n): b(cx - w / 2 - i * 3, g - 3 * (n - i), w + i * 6, 3, STONE[4]); b(cx - w / 2 - i * 3, g - 3 * (n - i), w + i * 6, 1, STONE[6]); b(cx - w / 2 - i * 3, g - 3 * (n - i) + 2, w + i * 6, 1, STONE[1])


def base(x0, x1, g, h=6, seed=1):
    """A foot of round stones."""
    x = x0; r = random.Random(seed)
    while x < x1: w = min(x1 - x, r.randint(6, 10)); solid(shape(lambda m: m.rounded_rectangle((x, g - h, x + w - 1, g - 1), 2, fill=255)), STONE, 3, base=3.3 + r.random() * .7); x += w


def lantern(x, y, r=4):
    b(x, y - r - 4, 1, 4, INK); o(x, y, r, r, GLOW[1]); o(x, y, r - 1, r - 1, GLOW[3]); o(x - 1, y - 1, r - 2.4, r - 2.4, GLOW[5]); lamp(x, y, 26)


def flowers(x, g, w, seed=1, tint=('9a86d6', 'b9a8ec', 'd8cdf8')):
    """A round bush of hydrangeas."""
    r = random.Random(seed)
    for _ in range(int(w * 1.3)): a = r.uniform(-1, 1); y = g - 2 - r.random() * w * .5 * (1 - a * a) ** .5; o(x + a * w * .5, y, 2.4, 1.8, LEAFY[r.choice((1, 2, 3))])
    for _ in range(int(w * .34)): a = r.uniform(-.86, .86); y = g - 5 - r.random() * w * .44 * (1 - a * a) ** .5; o(x + a * w * .5, y, 3, 2.6, tint[0]); o(x + a * w * .5 - .6, y - .6, 2.2, 1.8, tint[1]); b(x + a * w * .5 - 1, y - 2, 2, 1, tint[2])


def vine(x0, x1, y, seed=1, long=16):
    """Wisteria along an eave."""
    r = random.Random(seed)
    for x in range(int(x0), int(x1), 3): o(x, y + math.sin(x / 7) * 1.4, 2.6, 2.2, LEAFY[r.choice((2, 3, 4))])
    for x in range(int(x0) + 2, int(x1), 7):
        n = r.randint(int(long * .4), long)
        for i in range(n): w = max(0, 2 - i * 2.4 / n); b(x - w + math.sin(i / 3 + x) * .5, y + 2 + i, w * 2 + 1, 1, ('c9b6f2', 'a48ce0', 'e6daff', '8a72cc')[(i + r.randint(0, 1)) % 4])


def plate(cx, y, picture, w=26, h=16):
    """A board with a picture instead of words, hanging under two ears."""
    for s in (-1, 1): poly([(cx + s * w * .34 - 5, y + 1), (cx + s * w * .40, y - 7), (cx + s * w * .34 + 5, y + 1)], WOOD[2])
    solid(shape(lambda m: m.rounded_rectangle((cx - w / 2, y, cx + w / 2, y + h), 4, fill=255)), BOARD, 3); picture(cx, y + h / 2)


def fish(x, y, s=1, col=('d87a3c', 'f8a85c', 'ffd89a'), k=1.0):
    o(x, y, 5 * k, 3 * k, col[0]); o(x - s * .4, y - .6 * k, 4 * k, 2.2 * k, col[1]); b(x - 2 * k, y - 2 * k, 3 * k, 1, col[2]); poly([(x - s * 4 * k, y), (x - s * 8 * k, y - 3 * k), (x - s * 8 * k, y + 3 * k)], col[0]); b(x + s * 2.6 * k, y - 1, 1, 1, INK)


def guest(paint, x, y):
    """Puts a cat into the picture, by the middle of its foot. The cats are painted with the same brush, so the picture is laid aside meanwhile."""
    im, d, lit = kit.im, kit.d, kit._lit[:]; q = paint().convert('RGBA'); q = q.crop(q.getbbox()); kit.im, kit.d = im, d; kit._lit[:] = lit; im.alpha_composite(q, (round(x - q.width / 2), round(y - q.height)))


# ---- where they live ---------------------------------------------------------------------------------------------------------------------------------
def face(n, wall, roof, high=96, wide=78, shut=0, hat=None):
    """A house that looks back."""
    begin(wide + 60, high + 40); g = high + 32; cx = (wide + 60) // 2; h2 = wide // 2; top = g - high
    ears(cx, top + 13, h2 - 15, ROOF[roof], w=17, h=25, tex=shingles())
    body = shape(lambda m: (m.rounded_rectangle((cx - h2, top, cx + h2, g), 27, fill=255), m.rectangle((cx - h2, g - 40, cx + h2, g), fill=255))); solid(body, WALL[wall], 12, plaster(n))
    cap = shape(lambda m: (m.rounded_rectangle((cx - h2 - 1, top - 1, cx + h2 + 1, g), 28, fill=255))); q = ImageDraw.Draw(cap); q.rectangle((0, top + 25, 999, 999), fill=0)
    for i in range(-5, 6): q.ellipse((cx + i * 8 - 4, top + 20, cx + i * 8 + 4, top + 29), fill=255 if abs(i * 8) < h2 - 1 else 0)
    solid(cap, ROOF[roof], 9, shingles(8, 6, n)); base(cx - h2 + 1, cx + h2, g, 6, n); y = top + 45
    for s in (-1, 1): eye(cx + s * 17, y, 8, shut)
    nose(cx, y + 11); whiskers(cx, y + 13, 9, h2 - 4); door(cx, g, 21, 28); steps(cx, g + 3, 24, 1); keep('ph_face%d-%d' % (n, shut), cx, g)


def loaf(f=0):
    """The house of somebody who only wanted to lie down: a whole loaf of cat, with its tail for a chimney."""
    begin(176, 112); g = 104; cx = 82; R = WALL['peach']; tail = shape(lambda m: [m.ellipse((cx + 50 + 9 * math.sin(i / 9) - 7, g - 40 - i * 1.3 - 7, cx + 50 + 9 * math.sin(i / 9) + 7, g - 40 - i * 1.3 + 7), fill=255) for i in range(38)]); stripe = lambda x, y: (ROOF['yellow'], .1) if (y + x // 5) % 16 < 5 else 0
    solid(tail, R, 6, stripe); o(cx + 42, g - 90, 4, 2, INK); solid(shape(lambda m: m.rounded_rectangle((cx - 40, g - 66, cx + 64, g), 32, fill=255)), R, 20, lambda x, y: (ROOF['yellow'], .2) if y < g - 34 - abs((x - cx) % 22 - 11) and (x - cx) % 22 < 9 and x > cx + 8 else (noise(x / 5, y / 4, 4) - .5) * .7)
    ears(cx - 34, g - 72, 16, R, w=13, h=17); solid(shape(lambda m: m.ellipse((cx - 72, g - 82, cx + 4, g - 20), fill=255)), R, 16, plaster(2)); solid(shape(lambda m: m.rectangle((cx - 60, g - 44, cx - 8, g), fill=255)), R, 6, plaster(2), base=3.3)
    for s in (-1, 1): eye(cx - 34 + s * 15, g - 54, 7, f)
    nose(cx - 34, g - 44); whiskers(cx - 34, g - 42, 8, 33); door(cx - 34, g, 20, 25); [eye(cx + 14 + i * 24, g - 25, 6, f) for i in (0, 1)]; base(cx + 2, cx + 54, g, 6, 5); keep('ph_loaf-%d' % f, 78, g)


def condo(f=0):
    """Three floors of scratching post, with ledges to jump from. f: how many of them look out."""
    begin(112, 168); g = 162; cx = 52
    for i, (w, h, col) in enumerate(((66, 50, 'mint'), (58, 46, 'blue'), (50, 44, 'pink'))):
        y = g - sum((50, 46, 44)[:i]) - i * 2; solid(shape(lambda m: m.rounded_rectangle((cx - w // 2, y - h, cx + w // 2, y), 9, fill=255)), WALL[col], 9, plaster(i)); solid(shape(lambda m: m.rounded_rectangle((cx - w // 2 - 7, y - h - 4, cx + w // 2 + 7, y - h + 3), 3, fill=255)), BOARD, 3, boards(4, i))
        for s in (-1, 1): solid(shape(lambda m: m.rectangle((cx + s * (w // 2 - 2) - 4, y - h + 4, cx + s * (w // 2 - 2) + 4, y), fill=255)), ROPE, 3, lambda x, yy: -1.1 if (yy + (x // 3)) % 4 == 0 else 0)
        if i: o(cx, y - h * .48, 12, 12, INK); o(cx, y - h * .48, 10, 10, GLOW[2] if f < i else GLOW[3]); o(cx - 1, y - h * .48 - 1, 7, 7, GLOW[3 if f < i else 4]); lamp(cx, y - h * .48, 40)
        if i and f >= i:
            guest(lambda: cats.peek(cats.CATS[('s1', 's8')[i - 1]]), cx, y - h * .48 + 12)
    door(cx, g, 22, 30); y = g - 146
    ears(cx, y + 4, 14, ROOF['mint'], w=12, h=15); solid(shape(lambda m: m.rounded_rectangle((cx - 28, y - 4, cx + 28, y + 8), 6, fill=255)), ROOF['mint'], 5, shingles(7, 5))
    for x, yy in ((cx + 41, g - 22), (cx + 37, g - 74)): solid(shape(lambda m: m.rounded_rectangle((x - 9, yy, x + 9, yy + 5), 2, fill=255)), BOARD, 2); b(x - 1, yy + 5, 2, 9, WOOD[1])
    base(cx - 33, cx + 34, g, 5, 4); keep('ph_condo-%d' % f, cx, g)


def box(f=0):
    """Boxes on boxes, and the windows were cut out with a claw."""
    begin(128, 128); g = 122; cx = 60; tape = lambda cx_: lambda x, y: (ROPE, .3) if abs(x - cx_) < 5 else (noise(x / 14, y / 2, 3) - .5) * .8
    solid(shape(lambda m: m.rectangle((cx - 42, g - 48, cx + 42, g), fill=255)), CARD, 4, tape(cx + 26)); solid(shape(lambda m: m.rectangle((cx - 30, g - 86, cx + 30, g - 49), fill=255)), CARD, 4, tape(cx - 12), base=3.9)
    for a, e, col in ((-1, 0, 3), (1, 0, 2)): poly([(cx + a * 42, g - 48), (cx + a * 31, g - 48), (cx + a * 38, g - 40 + 2), (cx + a * 50, g - 38)], CARD[col])
    if f: poly([(cx - 30, g - 86), (cx - 44, g - 106), (cx - 6, g - 108), (cx, g - 86)], CARD[5]); poly([(cx + 30, g - 86), (cx + 46, g - 104), (cx + 8, g - 108), (cx, g - 86)], CARD[2]); guest(lambda: cats.peek(cats.CATS['s6']), cx, g - 84); b(cx - 30, g - 87, 61, 4, CARD[2])
    else: poly([(cx - 34, g - 88), (cx + 34, g - 88), (cx + 30, g - 83), (cx - 30, g - 83)], CARD[5]); b(cx - 34, g - 89, 69, 2, CARD[6]); b(cx - 1, g - 88, 2, 5, CARD[1])
    poly([(cx - 20, g - 76), (cx - 6, g - 78), (cx - 7, g - 62), (cx - 18, g - 60)], INK); poly([(cx - 18, g - 74), (cx - 8, g - 76), (cx - 9, g - 64), (cx - 17, g - 62)], GLOW[4]); poly([(cx + 8, g - 74), (cx + 22, g - 72), (cx + 20, g - 59), (cx + 7, g - 62)], INK); poly([(cx + 10, g - 72), (cx + 20, g - 70), (cx + 18, g - 61), (cx + 9, g - 64)], GLOW[3]); lamp(cx - 13, g - 69, 34); lamp(cx + 14, g - 66, 34)
    door(cx - 12, g, 22, 30, light_=True); [l([(cx + 14 + i * 5, g - 32), (cx + 11 + i * 5, g - 18)], CARD[1], 2) for i in range(3)]; keep('ph_box-%d' % f, cx, g)


def boat(n, wall, roof, f=0):
    """A boat that was tired of the water and turned over. It has grown ears."""
    begin(112, 82); g = 76; cx = 56; up = f; top = g - 48 - up
    ears(cx, top + 10, 20, ROOF[roof], w=12, h=16); hull = shape(lambda m: m.polygon([(cx - 42, g - 8), (cx - 39, g - 28 - up), (cx - 27, top + 6), (cx - 12, top), (cx + 12, top), (cx + 27, top + 6), (cx + 39, g - 28 - up), (cx + 42, g - 8), (cx + 40, g), (cx - 40, g)], fill=255)); solid(hull, WALL[wall], 12, boards(7, n))
    solid(shape(lambda m: m.polygon([(cx - 5, top - 4), (cx + 5, top - 4), (cx + 4, top + 7), (cx - 4, top + 7)], fill=255)), ROOF[roof], 3); solid(shape(lambda m: m.rounded_rectangle((cx - 45, g - 11, cx + 45, g - 5), 3, fill=255)), ROOF[roof], 3)
    for s in (-1, 1): eye(cx + s * 22, g - 29 - up * .5, 5, 2 if n % 2 else 0)
    whiskers(cx, g - 21, 14, 37); door(cx, g, 19, 27); keep('ph_boat%d-%d' % (n, f), cx, g)


# ---- where they work ---------------------------------------------------------------------------------------------------------------------------------
def tally():
    """The house of the harbor master. It is the only one in town that counts."""
    begin(220, 190); g = 182; cx = 110
    for s in (-1, 1):
        x = cx + s * 58; solid(shape(lambda m: m.rectangle((x - 24, g - 62, x + 24, g), fill=255)), WALL['cream'], 8, plaster(3)); solid(shape(lambda m: m.polygon([(x - 32, g - 58), (x - 22, g - 86), (x + 22, g - 86), (x + 32, g - 58)], fill=255)), ROOF['plum'], 7, shingles(8, 6, 1)); eye(x, g - 34, 9)
        for q in (-20, 20): solid(shape(lambda m: m.rectangle((x + q - 2, g - 60, x + q + 2, g), fill=255)), WOOD, 2)
    solid(shape(lambda m: m.rectangle((cx - 40, g - 108, cx + 40, g), fill=255)), WALL['cream'], 10, plaster(2)); ears(cx, g - 126, 34, ROOF['plum'], w=18, h=27, tex=shingles(8, 6, 2))
    solid(shape(lambda m: m.polygon([(cx - 54, g - 98), (cx - 42, g - 134), (cx + 42, g - 134), (cx + 54, g - 98)], fill=255)), ROOF['plum'], 9, shingles(8, 6, 3)); b(cx - 54, g - 98, 109, 3, WOOD[1]); b(cx - 54, g - 98, 109, 1, WOOD[5])
    for q in (-38, 38): solid(shape(lambda m: m.rectangle((cx + q - 3, g - 96, cx + q + 3, g), fill=255)), WOOD, 3, boards(9, 2))
    o(cx, g - 74, 17, 17, INK); solid(shape(lambda m: m.ellipse((cx - 15, g - 89, cx + 15, g - 59), fill=255)), WALL['yellow'], 6); o(cx, g - 70, 6, 5, 'a8604c'); [o(cx + a, g - 78 + e, 2.4, 2.8, 'a8604c') for a, e in ((-7, 3), (-3, -1), (3, -1), (7, 3))]; lamp(cx, g - 74, 60)
    door(cx, g, 30, 42); steps(cx, g + 4, 40, 2); [lantern(cx + s * 26, g - 40) for s in (-1, 1)]; base(cx - 82, cx - 20, g, 6, 1); base(cx + 20, cx + 83, g, 6, 2); vine(cx - 84, cx - 34, g - 57, 3); vine(cx + 34, cx + 84, g - 57, 4); keep('ph_tally', cx, g)


def exchange():
    """Fish on one side of the scale, nothing but trust on the other."""
    begin(170, 150); g = 142; cx = 84
    solid(shape(lambda m: m.rectangle((cx - 58, g - 80, cx + 58, g), fill=255)), WALL['blue'], 9, boards(8, 4)); ears(cx, g - 104, 42, ROOF['teal'], w=17, h=24, tex=shingles(8, 6, 1)); solid(shape(lambda m: m.polygon([(cx - 70, g - 74), (cx - 54, g - 112), (cx + 54, g - 112), (cx + 70, g - 74)], fill=255)), ROOF['teal'], 9, shingles(8, 6, 2))
    b(cx - 48, g - 62, 96, 40, INK); [b(cx - 46, g - 60 + i, 92, 1, tone_hex(GLOW, 3.4 - i / 14)) for i in range(38)]; lamp(cx - 24, g - 40, 60); lamp(cx + 24, g - 40, 60)
    for i in range(5): fish(cx - 34 + i * 17, g - 48 + (i % 2) * 2, 1, (('5c88b4', '88b4d8', 'c8e4f4'), ('d87a3c', 'f8a85c', 'ffd89a'))[i % 2]); b(cx - 34 + i * 17, g - 60, 1, 10, WOOD[1])
    for i in range(12): poly([(cx - 60 + i * 10, g - 70), (cx - 50 + i * 10, g - 70), (cx - 50 + i * 10, g - 56), (cx - 55 + i * 10, g - 53), (cx - 60 + i * 10, g - 56)], ('f4ead8', '68a89c')[i % 2]); b(cx - 60 + i * 10, g - 70, 10, 2, ('fffaf0', '90ccbc')[i % 2])
    solid(shape(lambda m: m.rounded_rectangle((cx - 54, g - 26, cx + 54, g - 17), 2, fill=255)), BOARD, 3); solid(shape(lambda m: m.rectangle((cx - 50, g - 17, cx + 50, g), fill=255)), WOOD, 3, boards(6, 1, True))
    b(cx - 1, g - 44, 2, 17, 'b98a3c'); l([(cx - 15, g - 41), (cx + 15, g - 44)], 'e8b850', 2); [(l([(cx + s * 15, g - 42 - (s > 0) * 2), (cx + s * 15 - 5, g - 32), (cx + s * 15 + 5, g - 32), (cx + s * 15, g - 42 - (s > 0) * 2)], 'b98a3c'), b(cx + s * 15 - 6, g - 32, 13, 3, 'f0c868')) for s in (-1, 1)]; fish(cx - 15, g - 35, k=.8)
    plate(cx, g - 100, lambda x, y: (b(x - 9, y - 3, 18, 1, INK), b(x, y - 5, 1, 9, INK), [b(x + s * 8 - 2, y + 1, 5, 2, INK) for s in (-1, 1)])); keep('ph_exchange', cx, g)


def tone_hex(R, k): return '%02x%02x%02x' % tone(R, k)[:3]


def loft():
    """Three floors of nets, and all of them have the same hole."""
    begin(170, 180); g = 172; cx = 84
    solid(shape(lambda m: m.rectangle((cx - 48, g - 104, cx + 48, g), fill=255)), WALL['lilac'], 9, boards(8, 6, True)); ears(cx, g - 130, 34, ROOF['rose'], w=18, h=26, tex=shingles(8, 6, 2)); solid(shape(lambda m: m.polygon([(cx - 62, g - 98), (cx - 44, g - 140), (cx + 44, g - 140), (cx + 62, g - 98)], fill=255)), ROOF['rose'], 9, shingles(8, 6, 5))
    b(cx - 62, g - 98, 125, 3, WOOD[1]); [eye(cx + s * 24, g - 76, 9) for s in (-1, 1)]; nose(cx, g - 66); solid(shape(lambda m: m.rectangle((cx - 52, g - 52, cx + 52, g - 47), fill=255)), WOOD, 2)
    for i in range(17):                                                             # the great net over the front, tied up at the door
        for j in range(8):
            x = cx - 50 + i * 6; y = g - 47 + j * 5 + 5 * math.sin((x - cx) / 50 * 1.5) ** 2 * (j / 8)
            if abs(x - cx) > 13 + j * .9 and x < cx + 50 and not (30 < x - cx < 42 and 2 < j < 6): l([(x, y), (x + 3, y + 5)], ROPE[4]); l([(x + 3, y), (x, y + 5)], ROPE[2])
    door(cx, g, 24, 34, light_=True); base(cx - 48, cx - 15, g, 5, 1); base(cx + 15, cx + 49, g, 5, 3); solid(shape(lambda m: m.rectangle((cx - 4, g - 156, cx + 34, g - 151), fill=255)), WOOD, 2); b(cx + 30, g - 151, 1, 22, ROPE[2]); [o(cx + 30, g - 126, 5, 5, c) if i == 0 else o(cx + 29, g - 127, 3.6, 3.6, c) for i, c in enumerate(('c0444c', 'ee7a74'))]
    plate(cx, g - 122, lambda x, y: [o(x, y, 5, 5, 'c0444c'), o(x - 1, y - 1, 3.6, 3.6, 'ee7a74'), kit.d.arc((x - 5, y - 3, x + 5, y + 6), 200, 330, fill='#ffd0c0'), l([(x + 4, y + 4), (x + 10, y + 5)], 'c0444c')]); keep('ph_loft', cx, g)


def kitchen(f=0):
    """A kettle of a house: it boils, and one is expected to sit down. f: its stove is out."""
    begin(180, 170); g = 162; cx = 88
    solid(shape(lambda m: m.polygon([(cx + 50, g - 60), (cx + 74, g - 84), (cx + 82, g - 78), (cx + 60, g - 36)], fill=255)), WALL['pink'], 6); solid(shape(lambda m: (m.ellipse((cx - 62, g - 112, cx + 62, g + 8), fill=255), m.rectangle((cx - 58, g - 46, cx + 58, g), fill=255))), WALL['pink'], 22, plaster(4)); begin_cut(g)
    ears(cx, g - 98, 34, ROOF['pink'], w=16, h=23, tex=shingles(8, 6, 2)); solid(shape(lambda m: (m.pieslice((cx - 46, g - 122, cx + 46, g - 66), 180, 360, fill=255))), ROOF['pink'], 9, shingles(8, 6, 3)); o(cx, g - 124, 6, 5, ROOF['pink'][2]); o(cx - 1, g - 125, 4, 3.4, ROOF['pink'][5]); b(cx - 47, g - 95, 95, 3, ROOF['pink'][1])
    b(cx - 50, g - 66, 100, 38, INK); [b(cx - 48, g - 64 + i, 96, 1, tone_hex(GLOW, 3.7 - i / 13) if not f else tone_hex(STONE, 1.8 - i / 40)) for i in range(35)]
    if not f: lamp(cx - 24, g - 46, 70); lamp(cx + 24, g - 46, 70)
    for i, (x, w, h, c) in enumerate(((-32, 11, 16, IRON), (0, 15, 20, ROOF['blue']), (32, 11, 14, ROOF['yellow']))): solid(shape(lambda m: m.rounded_rectangle((cx + x - w, g - 31 - h, cx + x + w, g - 31), 5, fill=255)), c, 5); b(cx + x - w - 1, g - 31 - h, w * 2 + 3, 2, c[5])
    for i in range(11): x = cx - 55 + i * 10; poly([(x, g - 76), (x + 10, g - 76), (x + 10, g - 62), (x + 5, g - 58), (x, g - 62)], ('fdf2e2', 'd9808c')[i % 2]); b(x, g - 76, 10, 2, ('ffffff', 'f4b0b0')[i % 2])
    solid(shape(lambda m: m.rounded_rectangle((cx - 58, g - 31, cx + 58, g - 22), 2, fill=255)), BOARD, 3); solid(shape(lambda m: m.rectangle((cx - 54, g - 22, cx + 54, g), fill=255)), WALL['pink'], 4, boards(7, 1, True), base=3.2); [lantern(cx + s * 60, g - 50) for s in (-1, 1)]
    plate(cx, g - 98, lambda x, y: (kit.d.chord((x - 8, y - 6, x + 8, y + 7), 0, 180, fill='#4a5c9a'), b(x - 8, y, 17, 1, '8ca4dc'), b(x - 10, y, 2, 3, '4a5c9a'), [b(x - 4 + i * 4, y - 5, 1, 3, 'c8a890') for i in range(3)])); keep('ph_kitchen-%d' % f, cx, g)


def begin_cut(g): kit.im.paste((0, 0, 0, 0), (0, g + 1, kit.im.width, kit.im.height))


def lighthouse():
    """It was built for ships. No ship ever came, and then somebody found the round cushion where the lamp should be."""
    begin(120, 200); g = 192; cx = 60; stripe = lambda x, y: (ROOF['lilac'], .1) if ((g - y) + (x - cx) * .22) % 44 < 20 else (noise(x / 6, y / 4, 2) - .5) * .7
    solid(shape(lambda m: m.polygon([(cx - 31, g), (cx - 21, g - 106), (cx + 21, g - 106), (cx + 31, g)], fill=255)), WALL['white'], 14, stripe); solid(shape(lambda m: m.rounded_rectangle((cx - 29, g - 112, cx + 29, g - 104), 3, fill=255)), WOOD, 3)
    ears(cx, g - 156, 15, ROOF['plum'], w=11, h=17); solid(shape(lambda m: m.rectangle((cx - 19, g - 148, cx + 19, g - 112), fill=255)), IRON, 4, base=2.0)
    solid(shape(lambda m: m.polygon([(cx - 27, g - 144), (cx - 15, g - 162), (cx + 15, g - 162), (cx + 27, g - 144)], fill=255)), ROOF['plum'], 6, shingles(7, 5, 2)); [b(cx + q, g - 143, 2, 31, WOOD[2]) for q in (-20, 18)]
    for q in range(-28, 29, 8): b(cx + q, g - 122, 2, 11, WOOD[3])
    b(cx - 29, g - 123, 59, 2, WOOD[5]); solid(shape(lambda m: m.ellipse((cx - 16, g - 122, cx + 16, g - 113), fill=255)), ROOF['rose'], 4); [eye(cx, y, 6, 2) for y in (g - 84, g - 54)]; door(cx, g, 21, 28); base(cx - 32, cx - 12, g, 6, 1); base(cx + 13, cx + 33, g, 6, 2); keep('ph_light', cx, g)


FACES = ((0, 'pink', 'pink', 96, 80), (1, 'mint', 'mint', 112, 82), (2, 'yellow', 'yellow', 94, 76), (3, 'lilac', 'lilac', 104, 78)); BOATS = ((0, 'blue', 'blue'), (1, 'pink', 'rose'), (2, 'mint', 'teal'), (3, 'yellow', 'yellow'))


def everything():
    """Paints all of them into kit.parts."""
    for n, a, e, h, w in FACES: [face(n, a, e, h, w, q) for q in range(3)]
    for q in (0, 1, 2): loaf(q)
    for q in (0, 1, 2): condo(q)
    for q in (0, 1): box(q); [boat(n, a, e, q) for n, a, e in BOATS]; kitchen(q)
    tally(); exchange(); loft(); lighthouse()
    for n, (im, px, py, tile) in list(kit.parts.items()):
        if n.startswith('ph_') and not getattr(im, 'inked', False): edge(n)


def edge(n):
    im, px, py, tile = kit.parts[n]; wide = Image.new('RGBA', (im.width + 2, im.height + 2)); wide.paste(im, (1, 1)); kit.im = wide; kit.d = ImageDraw.Draw(wide); kit.outline(INK); kit.im.inked = True; kit.parts[n] = (kit.im, px + 1, py + 1, tile)


def look(path, names=None, wide=1500, back='#6f7fae'):
    pics = [(n, p) for n, p in kit.parts.items() if names is None or n in names]; x = y = 10; row = 0; at = []
    for n, p in pics:
        if x + p[0].width > wide: x = 10; y += row + 8; row = 0
        at.append((p[0], x, y)); x += p[0].width + 6; row = max(row, p[0].height)
    out = Image.new('RGBA', (wide, y + row + 10), back); [out.alpha_composite(im, (x, y)) for im, x, y in at]; out.convert('RGB').save(path)


if __name__ == '__main__': everything(); look(sys.argv[1] if len(sys.argv) > 1 else 'paw_town.png', [n for n in kit.parts if not n.endswith('-1')])
