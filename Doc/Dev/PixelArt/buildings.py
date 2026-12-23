"""Roofs, walls, windows, doors, sign pictures and shopfront props shared by every building in the game."""
from kit import *
import kit

ROOFS = {
 'teal': ['247579', '246b74', '268583', '398881'], 'red': ['b8463f', 'a63c3c', 'c4574a', 'cf6850'],
 'orange': ['d0752f', 'c0662b', 'de8a3b', 'e69a4b'], 'green': ['4f7d43', '456f3e', '5f8f4b', '729f55'],
 'plum': ['86487a', '774070', '98568a', 'a96a98'], 'blue': ['3d6b9c', '37608e', '4b7dac', '5d8fba'],
 'violet': ['5c4c8c', '524480', '6c5c9e', '7d6eae'], 'pink': ['d77a92', 'c96c86', 'e28da2', 'eba1b2'],
 'slate': ['5a6072', '515667', '6a7184', '7b8294'], 'straw': ['c99a45', 'b98a3b', 'd8ac57', 'e5bf6d'],
 'gold': ['b7832b', 'a87526', 'c89438', 'd8a94c'], 'crimson': ['8e2f38', '7f2932', '9e3a40', 'b0484a'],
}


TIMBER = ['2a120e', '4a2016', '6b3420', '8c4a2a', 'b06a3a']
MASON = ['2c2630', '4a4048', '655860', '82747a', 'a0918f', 'c0b0a4']


def tiles(x, y, w, h, colors, slope=0):
    """Rows of rounded clay tiles, bright at the top left and falling into shade to the right. slope is how far each
    seven pixels step out to both sides."""
    tone = [dark(colors[0], .62), dark(colors[0], .38), dark(colors[1], .16), colors[0], colors[2], colors[3], light(colors[3], .3)]; row = 0; yy = y
    while yy < y + h:
        out = slope * (yy - y) / 7; left = x - out; right = x + w + out; xx = left - (0 if row % 2 else 4); hh = min(5, y + h - yy)
        while xx < right:
            a, e = round(max(left, xx)), round(min(right, xx + 7)); f = (a - left) / max(1, right - left); k = max(1, min(5, round(4.4 - 2.2 * f + random.uniform(-1.1, 1.1) - (.8 if row == 0 else 0))))
            if e - a > 0:
                odd = random.random(); co = tone[k] if odd > .035 else tone[0] if odd > .012 else '4f6f35'
                b(a, yy, e - a, hh, co); b(a, yy, e - a - 1, 1, tone[min(6, k + 1)] if odd > .035 else co); b(e - 1, yy, 1, hh, tone[max(0, k - 2)])
                if hh > 4: b(a, yy + 4, e - a, 1, tone[max(0, k - 2)]); b(a, yy + 3, 1, 2, tone[0]); b(e - 1, yy + 3, 1, 2, tone[0])
            xx += 7
        yy += 5; row += 1


def masonry(x, y, w, h, tone, rh=6, least=7, most=13):
    """Uneven blocks, each with a lit top edge."""
    b(x, y, w, h, tone[0]); yy = y
    while yy < y + h:
        xx = x - R(0, 5); hh = min(rh - 1, y + h - yy)
        while xx < x + w:
            n = R(least, most); a, e = max(x, xx), min(x + w, xx + n - 1); k = max(1, min(len(tone) - 2, round(3.2 - 1.3 * (xx - x) / max(1, w) + random.uniform(-1.1, 1.1))))
            if e > a + 1: b(a, yy, e - a, hh, tone[k]); b(a, yy, e - a, 1, tone[k + 1]); b(e - 1, yy + 1, 1, hh - 1, tone[k - 1]); b(min(a + R(1, 4), e - 2), yy + 2, 2, 1, tone[k - 1])
            xx += n
        yy += rh


def siding(x, y, w, h, kind):
    if kind == 'log':
        for yy in range(y, y + h, 7):
            hh = min(6, y + h - yy); b(x, yy, w, hh, TIMBER[3]); b(x, yy, w, 1, TIMBER[4]); b(x, yy + 3, w, hh - 3, TIMBER[2]); b(x, yy + hh, w, 1, TIMBER[0])
            for _ in range(w // 9): b(x + R(0, max(1, w - 6)), yy + R(1, 4), R(3, 8), 1, pick(TIMBER[1:4]))
    elif kind == 'brick': masonry(x, y, w, h, ['3a1a1a', '66302a', '84402f', 'a05038', 'b8644a', 'd08464'], 4, 6, 9)
    elif kind == 'stone': masonry(x, y, w, h, MASON)
    elif kind == 'plank':
        for xx in range(x, x + w, 6):
            ww = min(6, x + w - xx); co = pick(['8c5630', '9a6236', '7e4a2a']); b(xx, y, ww, h, co); b(xx, y, 1, h, TIMBER[1]); b(xx + 1, y, 1, h, light(co, .22))
            for _ in range(h // 9): b(xx + R(2, 4), y + R(0, h - 4), 1, R(2, 5), dark(co, .25))
    else:  # weathered plaster in a dark timber frame
        base = {'cream': 'd9c090', 'rose': 'd0a08c', 'mint': '9dbb98', 'sky': '98b3bd', 'white': 'ddd2bc'}.get(kind, 'd9c090')
        for i in range(h): b(x, y + i, w, 1, mix(light(base, .12), dark(base, .24), i / h))
        for _ in range(w * h // 34): b(x + R(0, w - 3), y + R(0, h - 1), R(1, 5), 1, pick([dark(base, .14), dark(base, .22), light(base, .14)]))
        for _ in range(max(1, w // 40)):
            a, e = x + R(5, max(6, w - 14)), y + R(h // 2, max(h // 2 + 1, h - 8)); n = R(6, 11); b(a, e, n, 5, dark(base, .4)); [b(a + (j % 2) * 2 + i * 4, e + j * 2, 3, 1, pick(['a05038', '84402f'])) for j in range(2) for i in range(n // 4)]
        for xx in {x, x + w - 4}: b(xx, y, 4, h, TIMBER[1]); b(xx, y, 1, h, TIMBER[3]); b(xx + 1, y, 1, h, TIMBER[2])
        b(x, y + h // 2, w, 3, TIMBER[1]); b(x, y + h // 2, w, 1, TIMBER[3])


def pane(x, y, w, h, lit=True):
    """Glass with a lamp behind it: deep orange at the edges, pale yellow in the middle."""
    for j in range(h):
        for i in range(w):
            u, v = (i + .5) / w * 2 - 1, (j + .5) / h * 2 - .8; q = 1.5 - (u * u * .8 + v * v * .9) + ((i * 3 + j * 5) % 4) * .07
            col = ('b4531f', 'dc7a26', 'f2a23a', 'ffc85c', 'ffe9a0') if lit else ('24485a', '33667a', '47869a', '6aa9b6', 'a6d3d6'); b(x + i, y + j, 1, 1, col[max(0, min(4, int(q * 2.8)))])
    if lit: lamp(x + w / 2, y + h / 2, 12 + max(w, h))


def goods_in(x, y, w, h, goods, n):
    for i in range(n): co = goods[i % len(goods)]; gx = x + (i * 2 + 1) * w // (n * 2); o(gx, y + h - 5, 2, 3, dark(co, .5)); o(gx, y + h - 6, 2, 2, co); b(gx - 1, y + h - 8, 1, 1, cream)
    b(x, y + h - 2, w, 2, TIMBER[1])


def window(x, y, w=22, h=20, goods=None, lit=True):
    b(x - 2, y - 2, w + 4, h + 4, TIMBER[0]); b(x - 1, y - 1, w + 2, h + 2, TIMBER[3]); b(x - 1, y - 1, w + 2, 1, TIMBER[4]); pane(x, y, w, h, lit)
    if goods: goods_in(x, y, w, h, goods, 3 if w >= 18 else 2)
    b(x + w // 2 - 1, y, 2, h, TIMBER[1]); b(x, y + h // 2 - 1, w, 1, TIMBER[1])
    b(x - 4, y + h + 2, w + 8, 3, TIMBER[0]); b(x - 3, y + h + 2, w + 6, 2, TIMBER[2]); b(x - 3, y + h + 2, w + 6, 1, TIMBER[4])


def door(cx, base, w=24, h=34, col='286668'):
    x = cx - w // 2
    o(cx, base - h + w // 2, w // 2 + 2, w // 2 + 2, ink); b(x - 2, base - h + w // 2, w + 5, h - w // 2, ink)
    o(cx, base - h + w // 2, w // 2, w // 2, col); b(x, base - h + w // 2, w + 1, h - w // 2, col)
    for xx in range(x + 3, x + w, 5):
        b(xx, base - h + w // 2 - 2, 1, h - w // 2 + 2, dark(col, .4))
    r = max(4, w // 5)
    o(cx, base - h + w // 2 + 2, r + 1, r + 1, ink); o(cx, base - h + w // 2 + 2, r, r, hi)
    o(cx, base - h + w // 2 + 2, r - 2, r - 2, '8fd2cd')
    o(cx + w // 2 - 4, base - h // 3, 1, 1, 'ffd470')
    for i in range(2):
        b(x - 3 - i * 2, base - 2 + i * 3, w + 7 + i * 4, 3, wood); b(x - 3 - i * 2, base - 2 + i * 3, w + 7 + i * 4, 1, hi)


def awning(x, y, w, col, other=cream, h=8, n=None):
    n = n or max(5, round(w / 10)); n += 1 - n % 2
    for i in range(n):
        a = x + round(i * w / n); e = x + round((i + 1) * w / n)
        co = col if i % 2 == 0 else other
        b(a, y, e - a, h, co); b(a, y, e - a, 1, light(co, .5))
        o((a + e - 1) / 2, y + h - 1, (e - a) / 2 - .5, 3, co)
    glaze(x, y + h - 2, w, 2, '38203018')


# ---- little pictures used on signs -------------------------------------------------------
def icon(kind, x, y):
    """About 15 x 15, centred on x, y."""
    if kind == 'seed':
        l([(x, y + 6), (x, y - 1)], '4b8b3b', 2); o(x - 4, y - 2, 3, 2, '7fbf4d'); o(x + 4, y - 4, 3, 2, 'a7d864'); o(x, y + 6, 5, 2, '7b4a31')
    elif kind == 'cow':
        o(x, y, 6, 6, 'f7ead2'); b(x - 6, y - 5, 4, 5, '59443f'); b(x - 8, y - 4, 3, 2, 'f0b9a2'); b(x + 6, y - 4, 3, 2, 'f0b9a2')
        o(x, y + 4, 4, 2, 'f0a79b'); b(x - 3, y - 1, 2, 2, ink); b(x + 2, y - 1, 2, 2, ink); b(x - 2, y + 4, 1, 1, ink); b(x + 2, y + 4, 1, 1, ink)
    elif kind == 'log':
        for i, (a, e) in enumerate([(-4, 3), (4, 3), (0, -3)]):
            o(x + a, y + e, 4, 4, ink); o(x + a, y + e, 3, 3, hi); o(x + a, y + e, 1, 1, wood)
    elif kind == 'hammer':
        l([(x - 5, y + 6), (x + 3, y - 2)], hi, 3); poly([(x - 3, y - 4), (x + 2, y - 8), (x + 8, y - 1), (x + 4, y + 3)], 'c6ccd0'); l([(x - 2, y - 4), (x + 2, y - 7)], 'ffffff')
    elif kind == 'heart':
        o(x - 3, y - 2, 4, 4, 'e8546d'); o(x + 3, y - 2, 4, 4, 'e8546d'); poly([(x - 7, y), (x + 7, y), (x, y + 7)], 'e8546d'); b(x - 5, y - 4, 2, 2, 'ffd2d8')
    elif kind == 'potion':
        o(x, y + 2, 5, 5, 'dff3ef'); o(x, y + 3, 4, 3, '58bf7a'); b(x - 2, y - 7, 4, 5, 'dff3ef'); b(x - 3, y - 8, 6, 2, oak); b(x - 1, y + 1, 2, 4, 'ffffff'); b(x - 2, y + 2, 4, 2, 'ffffff')
    elif kind == 'cake':
        b(x - 7, y, 14, 6, 'c97b45'); b(x - 7, y - 3, 14, 4, 'ffdfe6'); b(x - 7, y + 2, 14, 1, 'fff0b8')
        for i in range(-6, 7, 4): b(x + i, y + 1, 2, 2, 'ffdfe6')
        o(x, y - 5, 2, 2, 'd93c4b'); b(x - 1, y - 6, 1, 1, 'ffffff')
    elif kind == 'orb':
        o(x, y - 1, 6, 6, '8f6fd1'); o(x - 1, y - 2, 4, 4, 'b79bea'); b(x - 3, y - 4, 2, 2, 'ffffff'); b(x - 5, y + 5, 10, 3, hi); b(x + 1, y, 1, 1, 'fff3c4'); b(x + 3, y - 3, 1, 1, 'fff3c4')
    elif kind == 'paw':
        o(x, y + 3, 4, 3, '7a4a35')
        for a, e in [(-6, -1), (-2, -5), (3, -5), (6, -1)]: o(x + a, y + e, 1.6, 2, '7a4a35')
    elif kind == 'sofa':
        b(x - 7, y - 5, 14, 7, 'c4574a'); b(x - 8, y - 1, 3, 6, 'a63c3c'); b(x + 5, y - 1, 3, 6, 'a63c3c'); b(x - 5, y, 10, 4, 'e0816b'); b(x - 6, y + 5, 2, 2, wood); b(x + 4, y + 5, 2, 2, wood)
    elif kind == 'beer':
        b(x - 5, y - 3, 9, 10, 'e8a52f'); b(x - 5, y - 3, 2, 10, 'ffd05c'); b(x + 4, y - 1, 3, 1, 'dfe7ea'); b(x + 6, y - 1, 1, 6, 'dfe7ea'); b(x + 4, y + 4, 3, 1, 'dfe7ea'); o(x - 3, y - 4, 3, 2, 'ffffff'); o(x + 1, y - 5, 3, 2, 'ffffff')
    elif kind == 'fish':
        poly([(x - 8, y - 4), (x - 8, y + 4), (x - 2, y)], '3d93ae'); o(x + 1, y, 6, 4, '6cc3d0'); b(x - 3, y + 2, 8, 1, cream); b(x + 4, y - 1, 1, 2, ink)
    elif kind == 'orange':
        o(x, y + 1, 6, 6, 'e0762a'); o(x - 1, y, 4, 4, 'f79a3b'); b(x - 3, y - 2, 2, 2, 'ffe0a0'); o(x + 3, y - 6, 3, 1.6, '5da04b'); b(x, y - 6, 1, 2, wood)
    elif kind == 'koi':
        poly([(x - 8, y - 3), (x - 7, y + 4), (x - 2, y)], 'e0562f'); o(x + 1, y, 6, 3, 'fff4e2'); o(x + 3, y - 1, 2, 2, 'e0562f'); o(x - 2, y, 2, 2, 'e0562f'); b(x + 5, y - 1, 1, 1, ink)
    elif kind == 'coin':
        o(x, y, 6, 6, 'a86a1e'); o(x, y, 5, 5, 'f4c23f'); o(x - 1, y - 1, 3, 3, 'ffe389'); b(x - 1, y - 2, 2, 5, 'b57a20')
    elif kind == 'home':
        poly([(x - 8, y), (x, y - 7), (x + 8, y)], 'c4574a'); b(x - 5, y, 10, 6, cream); b(x - 1, y + 2, 3, 4, wood)
    elif kind == 'cup':
        b(x - 5, y - 1, 9, 6, 'ffffff'); b(x + 4, y, 3, 1, 'ffffff'); b(x + 6, y, 1, 3, 'ffffff'); b(x - 4, y, 7, 1, '7b4a31'); b(x - 3, y - 6, 1, 3, 'e8e0d0'); b(x + 1, y - 6, 1, 3, 'e8e0d0')
    elif kind == 'bed':
        b(x - 7, y - 5, 2, 11, wood); b(x - 5, y, 12, 4, '5d8fba'); b(x - 5, y - 2, 4, 3, 'ffffff'); b(x + 6, y + 1, 2, 5, wood)
    elif kind == 'steam':
        o(x, y + 4, 7, 3, '5bbccb')
        for a in (-4, 0, 4): l([(x + a, y), (x + a + 1, y - 3), (x + a, y - 7)], 'ffffff')
    elif kind == 'star':
        poly([(x, y - 7), (x + 2, y - 2), (x + 7, y - 2), (x + 3, y + 1), (x + 5, y + 6), (x, y + 3), (x - 5, y + 6), (x - 3, y + 1), (x - 7, y - 2), (x - 2, y - 2)], 'ffd24d')
    elif kind == 'saw':
        o(x, y, 6, 6, 'c6ccd0')
        for i in range(8):
            t = i * math.pi / 4; b(x + round(6 * math.cos(t)) - 1, y + round(6 * math.sin(t)) - 1, 2, 2, 'eef2f3')
        o(x, y, 2, 2, wood)
    elif kind == 'flask':
        poly([(x - 2, y - 5), (x + 2, y - 5), (x + 6, y + 6), (x - 6, y + 6)], 'dff3ef'); poly([(x - 3, y + 1), (x + 3, y + 1), (x + 5, y + 5), (x - 5, y + 5)], '6fd0e8'); b(x - 2, y - 7, 5, 2, 'dff3ef')
    elif kind == 'bolt':
        poly([(x + 2, y - 8), (x - 5, y + 1), (x - 1, y + 1), (x - 3, y + 8), (x + 5, y - 2), (x + 1, y - 2)], 'ffd24d')
    elif kind == 'recycle':
        o(x, y, 6, 6, '5fae5b'); o(x, y, 3, 3, ink); b(x + 2, y - 7, 4, 4, '8fd37a'); b(x - 6, y + 3, 4, 4, '8fd37a')
    elif kind == 'drop':
        poly([(x, y - 8), (x + 5, y + 1), (x - 5, y + 1)], '4fb2dc'); o(x, y + 2, 5, 5, '4fb2dc'); b(x - 3, y + 1, 2, 3, 'd4f2ff')
    elif kind == 'wheel':
        o(x, y, 7, 7, wood); o(x, y, 5, 5, hi); l([(x - 6, y), (x + 6, y)], wood, 1); l([(x, y - 6), (x, y + 6)], wood, 1); o(x, y, 2, 2, wood)
    elif kind == 'mask':
        o(x, y, 6, 7, 'fff4e2'); b(x - 4, y - 2, 3, 2, ink); b(x + 1, y - 2, 3, 2, ink); l([(x - 3, y + 3), (x, y + 5), (x + 3, y + 3)], 'c4574a')
    elif kind == 'sword':
        l([(x - 5, y + 6), (x + 6, y - 6)], 'dfe7ea', 2); l([(x - 5, y + 1), (x + 1, y + 6)], hi, 2)
    elif kind == 'leaf':
        o(x, y, 6, 4, '5da04b'); l([(x - 7, y + 4), (x + 5, y - 3)], 'c9ec8a')
    elif kind == 'pad':
        b(x - 7, y - 3, 14, 8, '4b4a63'); b(x - 5, y, 5, 1, cream); b(x - 3, y - 2, 1, 5, cream); b(x + 2, y, 2, 2, 'e0562f'); b(x + 4, y - 2, 2, 2, 'ffd24d')


def medallion(kind, x, y, r=11, face='f7e3b2'):
    o(x, y, r + 1, r + 1, ink); o(x, y, r, r, hi); o(x, y, r - 2, r - 2, face)
    icon(kind, x, y)


def shop_props():
    """What stands in front of each shop: a dictionary of painters called with (left, right, ground)."""
    def seed(a, z, y):
        sack(a + 4, y, 'c9a26a', 'f1d06b'); sack(a + 17, y + 2, 'b98a55', '7fbf4d'); crate(z - 18, y, 17, 11, ['e36844', 'f5da64', '82ba5a']); pot(z - 25, y + 2, 'ffd051')
    def livestock(a, z, y):
        b(a - 2, y - 13, 20, 13, ink); b(a - 1, y - 12, 18, 11, 'd8ac57')
        for i in range(26): l([(a + R(0, 15), y - R(2, 11)), (a + R(0, 16), y - R(2, 11))], pick(['f1d480', 'b98a3b', 'e5bf6d']))
        b(z - 20, y - 6, 20, 6, ink); b(z - 19, y - 5, 18, 4, '8d5838'); b(z - 18, y - 5, 16, 2, 'f1d06b')
        b(z - 9, y - 15, 9, 8, ink); b(z - 8, y - 14, 7, 6, 'dfe3e2'); b(z - 7, y - 14, 2, 6, 'ffffff')
    def material(a, z, y):
        for i, (dx, dy) in enumerate([(0, 0), (9, 0), (18, 0), (4, -8), (13, -8)]):
            o(a + 2 + dx, y - 4 + dy, 5, 5, ink); o(a + 2 + dx, y - 4 + dy, 4, 4, hi); o(a + 2 + dx, y - 4 + dy, 2, 2, oak)
        for dx, dy in [(0, 0), (9, 1), (5, -6)]:
            for i, cl in enumerate(stone): o(z - 13 + dx - i, y - 4 + dy - i, 6 - i, 5 - i, cl)
    def builder(a, z, y):
        for i in range(4): b(a - 3 + i, y - 4 - i * 4, 22 - i * 2, 3, ink); b(a - 2 + i, y - 4 - i * 4, 20 - i * 2, 2, pick(['d8a56a', 'e0b078']))
        l([(z - 4, y), (z - 13, y - 30)], wood, 2); l([(z + 1, y), (z - 8, y - 30)], wood, 2)
        for i in range(5): l([(z - 5 - i * 2, y - 4 - i * 6), (z - 1 - i * 2, y - 4 - i * 6)], hi, 2)
    def wedding(a, z, y):
        for x in (a + 5, z - 6):
            pot(x, y, 'ff9db0'); pot(x + (9 if x < 50 else -9), y + 2, 'ffffff')
        cx = (a + z) // 2
        for s in (-1, 1):
            for i in range(9): o(cx + s * (19 - i * .5), y - 4 - i * 4, 2, 2, pick(['ff9db0', 'ffffff', '8fc07a', 'e8546d']))
    def pharmacy(a, z, y):
        crate(a - 2, y, 18, 12, ['6cc36e', '8f6fd1', 'e36844']); pot(a + 21, y + 1, 'b79bea'); pot(z - 21, y + 1, 'fff9ce'); barrel(z - 7, y, '5fae7a')
    def cake(a, z, y):
        b(a - 2, y - 15, 22, 15, ink); b(a - 1, y - 14, 20, 13, 'f4e7cf'); b(a - 1, y - 9, 20, 1, 'c97b45')
        for i in range(3): icon('cake', a + 3 + i * 7, y - 12) if i == 1 else o(a + 3 + i * 7, y - 12, 2, 2, 'd9915a')
        pot(z - 7, y, 'fca288'); pot(z - 18, y + 1, 'fff9ce')
    def fortune(a, z, y):
        for x in (a + 5, z - 6):
            b(x - 5, y - 9, 11, 9, ink); b(x - 4, y - 8, 9, 7, '524480'); o(x, y - 13, 5, 5, '8f6fd1'); o(x - 1, y - 14, 3, 3, 'c8b1f2'); b(x - 2, y - 16, 1, 1, 'ffffff')
    def pet(a, z, y):
        b(a - 2, y - 11, 21, 11, ink); poly([(a - 4, y - 10), (a + 8, y - 20), (a + 21, y - 10)], ink); poly([(a - 1, y - 11), (a + 8, y - 18), (a + 18, y - 11)], 'c4574a')
        b(a - 1, y - 10, 19, 9, 'd0965d'); o(a + 8, y - 4, 5, 5, ink); b(a + 3, y - 4, 11, 4, ink)
        o(z - 8, y - 2, 7, 3, '4777a5'); o(z - 8, y - 3, 5, 1, '7b4a31'); o(z - 21, y - 3, 3, 3, 'be5046'); b(z - 22, y - 5, 2, 1, 'ffb8a0')
    def deco(a, z, y):
        b(a, y - 9, 13, 2, ink); b(a, y - 20, 2, 20, ink); b(a + 1, y - 19, 1, 18, oak); b(a, y - 8, 13, 2, oak); b(a + 1, y - 6, 2, 6, ink); b(a + 11, y - 6, 2, 6, ink); b(a + 2, y - 11, 10, 3, 'c4574a')
        b(z - 14, y - 22, 14, 22, ink); b(z - 13, y - 21, 12, 20, 'b86a39'); b(z - 7, y - 21, 1, 20, wood); b(z - 9, y - 11, 1, 2, hi); b(z - 5, y - 11, 1, 2, hi)
    def brew(a, z, y):
        barrel(a + 4, y, 'f0b73f'); barrel(a + 19, y + 1); barrel(a + 11, y - 13, 'f0b73f'); barrel(z - 5, y); barrel(z - 20, y + 1, 'f0b73f')
    def fishing(a, z, y):
        barrel(a + 4, y, '4aa6bd'); icon('fish', a + 4, y - 18); crate(z - 18, y, 18, 10, ['9ddbd5', '6cc3d0'])
        l([(z - 2, y - 3), (z + 3, y - 42)], wood, 2); l([(z + 3, y - 42), (z + 6, y - 20)], 'dfe7ea'); o(z + 6, y - 18, 1, 2, 'e96247')
    def orange(a, z, y):
        crate(a - 3, y, 20, 11, ['f79a3b', 'e0762a']); crate(a + 1, y - 13, 13, 9, ['f79a3b'])
        for x in (z - 8,):
            b(x - 2, y - 14, 4, 14, wood); leaf_ball(x, y - 22, 11, ['2c5a40', '3f7a48', '5da04b', '86c25a'])
            for p in [(-6, -20), (3, -27), (6, -18), (-2, -15), (-4, -28)]: o(x + p[0], y + p[1], 2, 2, 'f08a2e'); b(x + p[0] - 1, y + p[1] - 1, 1, 1, 'ffe0a0')
    def fishfarm(a, z, y):
        for x0, w in ((a - 3, 22), (z - 21, 23)):
            b(x0, y - 13, w, 13, ink); b(x0 + 1, y - 12, w - 2, 11, '3f9fb8'); b(x0 + 1, y - 12, w - 2, 3, 'a9e3e6')
            icon('koi', x0 + w // 2 + 1, y - 5)
    def ape(a, z, y):
        for x in (a + 3, z - 4):
            b(x - 5, y - 8, 11, 8, ink); b(x - 4, y - 7, 9, 6, 'a8a3a4'); o(x, y - 13, 5, 6, ink); o(x, y - 13, 4, 5, 'c9c3bb'); b(x - 2, y - 14, 1, 2, ink); b(x + 2, y - 14, 1, 2, ink); b(x - 2, y - 10, 5, 1, 'b4483c')
        for i in range(6): o(a + 17 + R(-4, 5), y - R(1, 5), 2, 1, 'f4c23f')
        for i in range(6): o(z - 17 + R(-5, 4), y - R(1, 5), 2, 1, 'f4c23f')
        for x in (a + 14, z - 15): b(x, y - 48, 1, 5, ink); o(x, y - 38, 5, 6, 'a63c3c'); o(x - 1, y - 39, 3, 4, 'e2574c'); b(x - 3, y - 45, 7, 2, hi); b(x - 2, y - 32, 5, 1, hi); b(x, y - 31, 1, 4, 'ffd24d')
    return dict(seed=seed, livestock=livestock, material=material, builder=builder, wedding=wedding, pharmacy=pharmacy, cake=cake, fortune=fortune, pet=pet, deco=deco, brew=brew, fishing=fishing, orange=orange, fishfarm=fishfarm, ape=ape)
