"""Forms and colours for the small things of Pawprint Harbor, in the oak, stone and shingles of the main town. The houses are in paw_houses.py, trees and
gardens in paw_garden.py, what stands about in the streets in paw_things.py; paw_pack.py writes the sheets."""
import math, random, sys
from PIL import Image, ImageDraw, ImageFilter
import kit
from kit import b, begin, dark, keep, l, lamp, light, mix, o, poly
from clay import noise
from tudor import tone
import paw_cats as cats

INK = '1e0f0c'
def ramp(base): return [mix(base, '1a0e12', .82), mix(base, '1f1216', .62), mix(base, '2a1a1e', .38), mix(base, '3a2626', .17), base, mix(base, 'ffefc8', .36), mix(base, 'fffaea', .70)]
WALL = {k: ramp(v) for k, v in dict(pink='e6b49c', mint='b4cca2', yellow='eecb80', lilac='b2a4cc', blue='a8c4d0', cream='ecd09c', peach='e6ae78', white='efe4ce').items()}
ROOF = {k: ramp(v) for k, v in dict(pink='c46c86', mint='3f8a78', yellow='cc9238', lilac='7462ac', blue='4f719c', plum='844c84', teal='2f7272', rose='ae4648').items()}
WOOD = ramp('8a5230'); BOARD = ramp('a8713f'); STONE = ramp('9d9996'); CARD = ramp('c49358'); ROPE = ramp('c8a468'); IRON = ramp('55525e')
GLOW = ['7c3414', 'b4561c', 'dc842a', 'f6b444', 'ffdc7c', 'fff6cc']; LEAFY = ['14382a', '1f5231', '35703a', '57923f', '86b548', 'bfd963']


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
def edge(n):
    im, px, py, tile = kit.parts[n]; wide = Image.new('RGBA', (im.width + 2, im.height + 2)); wide.paste(im, (1, 1)); kit.im = wide; kit.d = ImageDraw.Draw(wide); kit.outline(INK); kit.im.inked = True; kit.parts[n] = (kit.im, px + 1, py + 1, tile)


def look(path, names=None, wide=1500, back='#6f7fae'):
    pics = [(n, p) for n, p in kit.parts.items() if names is None or n in names]; x = y = 10; row = 0; at = []
    for n, p in pics:
        if x + p[0].width > wide: x = 10; y += row + 8; row = 0
        at.append((p[0], x, y)); x += p[0].width + 6; row = max(row, p[0].height)
    out = Image.new('RGBA', (wide, y + row + 10), back); [out.alpha_composite(im, (x, y)) for im, x, y in at]; out.convert('RGB').save(path)


if __name__ == '__main__': everything(); look(sys.argv[1] if len(sys.argv) > 1 else 'paw_town.png', [n for n in kit.parts if not n.endswith('-1')])
