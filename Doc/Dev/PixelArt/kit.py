"""Drawing kit for the FantasyMerchant pixel art. 24 pixels = 1 Unity unit, light from the top left."""
import os, random, math
from PIL import Image, ImageDraw

OUT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/PixelArt'))
random.seed(426)
R = random.randint
pick = random.choice

ink = '382b3b'; wood = '5c2c1e'; oak = '9a5630'; hi = 'dca052'; cream = 'fff0b8'; jade = '24665b'
stone = ['4a4353', '756a75', 'a5a4a0', 'd5cbab']
ACCENTS = ['be5046', '237e7d', 'd88630', '668349', 'a85879', '725998', '4777a5']

parts = {}   # id -> (image, pivot x, pivot y, is tile)
lamps = {}   # id -> [(x, y, radius, kind)], pixels from the pivot, y up
_lit = []


def begin(w, h):
    global im, d
    _lit.clear()
    im = Image.new('RGBA', (w, h))
    d = ImageDraw.Draw(im)


def keep(name, px=None, py=None, tile=False):
    """Pivot is in pixels from the top left; the default is the bottom centre."""
    parts[name] = (im, im.width / 2 if px is None else px, im.height if py is None else py, tile); q = parts[name]
    lit = _lit[:]
    while len(lit) > 9: lit = lit[::2]                       # a tall house needs no light for every pane
    lamps[name] = [(round(x - q[1]), round(q[2] - y), round(r), k) for x, y, r, k in lit]


def lamp(x, y, r=40, kind='l'):
    """A light in the picture; the game adds its glow. l lamp or window, f fire, c crystal, v magic, g green, w white."""
    _lit.append((x, y, r, kind))


def c(a):
    return '#' + a


def b(x, y, w, h, col):
    x, y, w, h = round(x), round(y), round(w), round(h)
    if w > 0 and h > 0:
        d.rectangle((x, y, x + w - 1, y + h - 1), fill=c(col))


def o(x, y, w, h, col):
    d.ellipse((x - w, y - h, x + w, y + h), fill=c(col))


def l(pts, col, w=1):
    d.line(pts, fill=c(col), width=w)


def poly(pts, col):
    d.polygon(pts, fill=c(col))


def shade(x, y, w, h):
    """Soft ground shadow. Blended, so it can sit over art that is already there."""
    global im, d
    layer = Image.new('RGBA', im.size)
    ImageDraw.Draw(layer).ellipse((x - w, y - h, x + w, y + h), fill='#30213550')
    layer.alpha_composite(im)
    im.paste(layer, (0, 0))


def glaze(x, y, w, h, col):
    """Translucent rectangle blended over the picture (shadows under eaves, glass)."""
    layer = Image.new('RGBA', im.size)
    ImageDraw.Draw(layer).rectangle((x, y, x + w - 1, y + h - 1), fill=c(col))
    im.alpha_composite(layer)


def outline(col=ink, grow=1):
    """Draws a one-pixel line round everything drawn so far."""
    global im, d
    a = im.getchannel('A').point(lambda v: 255 if v > 127 else 0); edge = Image.new('L', im.size)
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)): edge.paste(255, (dx * grow, dy * grow), a)
    base = Image.new('RGBA', im.size); base.paste(c(col), (0, 0), edge); base.alpha_composite(im); im = base; d = ImageDraw.Draw(im)


def mix(a, z, t):
    p = [int(a[i:i + 2], 16) for i in (0, 2, 4)]
    q = [int(z[i:i + 2], 16) for i in (0, 2, 4)]
    return ''.join('%02x' % round(p[i] + (q[i] - p[i]) * t) for i in range(3))


def dark(a, t=.35):
    return mix(a, '2b2038', t)


def light(a, t=.35):
    return mix(a, 'fff3c4', t)


GLYPHS = {
 'A': '01110 10001 10001 11111 10001 10001 10001', 'B': '11110 10001 10001 11110 10001 10001 11110',
 'C': '01111 10000 10000 10000 10000 10000 01111', 'D': '11110 10001 10001 10001 10001 10001 11110',
 'E': '11111 10000 10000 11110 10000 10000 11111', 'F': '11111 10000 10000 11110 10000 10000 10000',
 'G': '01111 10000 10000 10011 10001 10001 01111', 'H': '10001 10001 10001 11111 10001 10001 10001',
 'I': '11111 00100 00100 00100 00100 00100 11111', 'J': '00111 00010 00010 00010 00010 10010 01100',
 'K': '10001 10010 10100 11000 10100 10010 10001', 'L': '10000 10000 10000 10000 10000 10000 11111',
 'M': '10001 11011 10101 10101 10001 10001 10001', 'N': '10001 11001 11001 10101 10011 10011 10001',
 'O': '01110 10001 10001 10001 10001 10001 01110', 'P': '11110 10001 10001 11110 10000 10000 10000',
 'Q': '01110 10001 10001 10001 10101 10010 01101', 'R': '11110 10001 10001 11110 10100 10010 10001',
 'S': '01111 10000 10000 01110 00001 00001 11110', 'T': '11111 00100 00100 00100 00100 00100 00100',
 'U': '10001 10001 10001 10001 10001 10001 01110', 'V': '10001 10001 10001 10001 10001 01010 00100',
 'W': '10001 10001 10001 10101 10101 11011 10001', 'X': '10001 10001 01010 00100 01010 10001 10001',
 'Y': '10001 10001 01010 00100 00100 00100 00100', 'Z': '11111 00001 00010 00100 01000 10000 11111',
 '&': '01100 10010 10100 01000 10101 10010 01101', ' ': '000 000 000 000 000 000 000',
 '.': '0 0 0 0 0 0 1', '-': '000 000 000 111 000 000 000', '1': '010 110 010 010 010 010 111',
 '2': '1110 0001 0001 0110 1000 1000 1111', '3': '1110 0001 0001 0110 0001 0001 1110',
}
# Thin 3x5 letters for signs on buildings that are only three units wide.
SMALL = {
 'A': '010 101 111 101 101', 'B': '110 101 110 101 110', 'C': '011 100 100 100 011', 'D': '110 101 101 101 110',
 'E': '111 100 110 100 111', 'F': '111 100 110 100 100', 'G': '011 100 101 101 011', 'H': '101 101 111 101 101',
 'I': '111 010 010 010 111', 'J': '001 001 001 101 010', 'K': '101 110 100 110 101', 'L': '100 100 100 100 111',
 'M': '10001 11011 10101 10001 10001', 'N': '1001 1101 1011 1001 1001', 'O': '010 101 101 101 010',
 'P': '110 101 110 100 100', 'Q': '010 101 101 110 011', 'R': '110 101 110 101 101', 'S': '011 100 010 001 110',
 'T': '111 010 010 010 010', 'U': '101 101 101 101 111', 'V': '101 101 101 101 010', 'W': '10001 10001 10101 11011 10001',
 'X': '101 101 010 101 101', 'Y': '101 101 010 010 010', 'Z': '111 001 010 100 111', ' ': '00 00 00 00 00',
 '&': '010 101 010 101 011', '-': '000 000 111 000 000', '.': '0 0 0 0 1',
}


def text_width(s, scale=1, small=False):
    font = SMALL if small else GLYPHS
    return sum((len(font[ch].split()[0]) + 1) * scale for ch in s) - scale


def text(x, y, s, col, scale=1, small=False):
    font = SMALL if small else GLYPHS
    for ch in s:
        rows = font[ch].split()
        for j, row in enumerate(rows):
            for k, v in enumerate(row):
                if v == '1':
                    b(x + k * scale, y + j * scale, scale, scale, col)
        x += (len(rows[0]) + 1) * scale


def board(cx, y, s, face='573643', ink_col=cream, scale=1, small=False, rim=hi, pad=4):
    """A framed name board centred on cx."""
    w = text_width(s, scale, small) + pad * 2
    h = (5 if small else 7) * scale + pad * 2
    x = int(cx - w / 2)
    b(x - 3, y - 3, w + 6, h + 6, ink)
    b(x - 2, y - 2, w + 4, h + 4, rim)
    b(x - 2, y + h + 1, w + 4, 1, oak)
    b(x, y, w, h, face)
    b(x, y, w, 1, dark(face, .4))
    text(x + pad, y + pad, s, ink_col, scale, small)
    return x - 3, w + 6, h + 6


def flowers(x, y, n=6, w=5, h=4):
    for _ in range(n):
        a = x + R(-w, w); t = y + R(-h, h)
        b(a, t, 2, 4, '426842')
        b(a, t, 2, 2, pick(['fff9ce', 'ef7a54', 'ffd051', 'fca288', 'd98bd0']))
        b(a, t, 1, 1, cream)


def lantern(x, y):
    lamp(x, y, 40)
    b(x - 4, y - 7, 9, 13, ink); b(x - 3, y - 5, 7, 10, 'd17b31'); b(x - 2, y - 4, 5, 8, 'ffca52')
    b(x - 1, y - 3, 3, 5, 'fff8bb'); b(x - 2, y - 8, 5, 2, wood); b(x, y - 10, 1, 3, ink)


def barrel(x, y, top=None):
    """Sits on the ground line y."""
    y -= 8
    b(x - 7, y - 7, 15, 15, ink)
    for i in range(-6, 7):
        b(x + i, y - 6, 1, 13, oak if i % 4 else wood)
    for a in (-4, 3):
        b(x - 7, y + a, 15, 2, '4a4c52'); b(x - 5, y + a, 7, 1, '98a29a')
    o(x, y - 7, 7, 2, wood); o(x, y - 7, 6, 1, top or '69343a')


def crate(x, y, w=16, h=12, fill=None):
    y -= h
    b(x, y, w, h, ink); b(x + 1, y + 1, w - 2, h - 2, oak)
    b(x + 1, y + 1, w - 2, 1, hi); b(x + 1, y + h // 2, w - 2, 1, wood); b(x + 1, y + 1, 2, h - 2, 'cf8447')
    b(x + w - 3, y + 1, 2, h - 2, wood)
    if fill:
        for i in range(x + 3, x + w - 1, 4):
            co = pick(fill)
            o(i, y, 2, 2, dark(co, .3)); o(i, y - 1, 1, 1, co); b(i - 1, y - 2, 1, 1, cream)


def sack(x, y, col='c9a26a', spill=None):
    o(x, y - 5, 6, 5, ink); o(x, y - 5, 5, 4, col); o(x - 1, y - 6, 3, 2, light(col))
    b(x - 2, y - 11, 5, 3, ink); b(x - 1, y - 11, 3, 2, col); b(x - 2, y - 9, 5, 1, 'b4483c')
    if spill:
        for i in range(4):
            b(x - 5 + i * 3, y - 1, 2, 1, spill)


def pot(x, y, bloom='ef7a54'):
    b(x - 4, y - 6, 9, 6, ink); b(x - 3, y - 5, 7, 4, 'c4643f'); b(x - 4, y - 7, 9, 2, 'dd8453')
    for i in range(7):
        a = x + R(-4, 4); t = y - R(8, 14)
        l([(x, y - 7), (a, t)], '3f7a48'); b(a, t, 2, 2, bloom)
    b(x - 1, y - 12, 1, 1, cream)


def leaf_ball(x, y, r, colors):
    for n, cl in enumerate(colors):
        o(x - n * .4, y - n * 1.6 + 1, max(1, r - n), max(1, r - n * 1.7), cl)
