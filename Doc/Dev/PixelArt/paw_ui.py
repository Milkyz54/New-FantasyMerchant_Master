"""The windows of Pawprint Harbor: a biscuit with icing that has ears, two paws and a tail; a fish for the title, and buttons that are small cats made of
macaron. Packed into PawUi.png; Pawprint/PawSkin lays the corners as they are and repeats the edges and the middle. Two screen pixels a dot, like Ui.png.
PawUi.txt: name x y width height and the border that is not repeated, at the sides and above and below. Run from this folder:  python3 paw_ui.py [look OUT.png]
"""
import math, os, random, sys
from PIL import Image
import kit
from kit import b, l, mix, o, poly

LINE, BISCUIT, ICING = '4a2430', '8a4e2c b87440 d8985a eab878 f8d8a0 fff0cc'.split(), 'c4688c e08cac f6b0c8 fcd0de fff0f4'.split()
FACE, PRINT, SPRINKLES = 'fff8ee', 'fbeadd', ('78c4e8', 'f8d468', '9ad48c', 'c49ae8')
kinds, order = {}, []


def hx(c): return tuple(int(c[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
def start(name, w, h, edge=0, tall=None): kit.begin(w, h); random.seed(name); order.append(name); kinds[name] = (kit.im, edge, edge if tall is None else tall)
def mark(x, y, s=1.0):
    """How far this dot belongs to a print: pad and four toes."""
    if (x / (4.4 * s)) ** 2 + ((y - 2.2 * s) / (3.4 * s)) ** 2 < 1: return True
    return any(((x - a * s) / (1.7 * s)) ** 2 + ((y - e * s) / (2.1 * s)) ** 2 < 1 for a, e in ((-5, -1.4), (-1.9, -4.4), (1.9, -4.4), (5, -1.4)))
def paw(cx, cy, s, c, edge=None):
    px = kit.im.load(); W, H = kit.im.size
    for y in range(int(cy - 9 * s), int(cy + 9 * s)):
        for x in range(int(cx - 9 * s), int(cx + 9 * s)):
            if not (0 <= x < W and 0 <= y < H): continue
            if mark(x - cx, y - cy, s): px[x, y] = hx(c)
            elif edge and any(mark(x + i - cx, y + j - cy, s) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))): px[x, y] = hx(edge)


def rim(x, y, w, h, R):
    """How deep a dot lies in a round rectangle, and how far along its edge."""
    i, j = min(x, w - 1 - x), min(y, h - 1 - y)
    if i < R and j < R: return R - math.hypot(R - i - .5, R - j - .5), (i - j) * .8
    return (j + .5, x) if j < i else (i + .5, y)


def window():
    n, m = 144, 40; start('window', n, n, m); px = kit.im.load(); dice = random.Random(4)
    for y in range(n):
        for x in range(n):
            d, a = rim(x, y, n, n, 22)
            if d < 0: continue
            k = (a - m) % 16; corner = min(x, n - 1 - x) < 22 and min(y, n - 1 - y) < 22; wave = 16.5 + (1.6 if corner else 2.6 * math.cos((k - 8) / 8 * math.pi)); lit = (x + y < n)
            if d < 1.2: c = LINE
            elif d < 9: t = 3.1 + (1.2 if d < 2.6 else 0) + (.5 if lit else -.7) + (dice.random() - .5) * .7 - (1.2 if d > 8 else 0); c = BISCUIT[max(0, min(5, int(t)))]
            elif d < 10: c = BISCUIT[0]
            elif d < wave: c = ICING[4 if 11 < d < 12.4 and lit else 3 if d < 13.4 else 2]
            elif d < wave + 1.1: c = ICING[0] if not lit else ICING[1]
            elif d < wave + 2.3: c = 'f0d8d0'
            else: c = PRINT if mark((x - m) % 64 - (16 if (y - m) % 64 < 32 else 48), (y - m) % 32 - 16, 1.0) else FACE
            px[x, y] = hx(c)
    for a in range(m, n - m, 16):                                          # holes in the biscuit and sprinkles on the icing
        for x, y, u in ((a + 8, 5, 0), (a + 8, n - 6, 0), (5, a + 8, 1), (n - 6, a + 8, 1)): b(x - 1, y - 1, 2, 2, BISCUIT[0]); b(x - 1, y + 1, 2, 1, BISCUIT[5])
        q = SPRINKLES[(a - m) // 16 % 4]
        for x, y, w, h in ((a + 1, 13, 4, 2), (a + 3, n - 15, 4, 2), (13, a + 1, 2, 4), (n - 15, a + 3, 2, 4)): b(x, y, w, h, q); b(x, y, 1, 1, 'ffffff')


def ear(name, s):
    """Stands on the upper rim of the window, near its corner: s = 1 on the left, -1 on the right."""
    W, H = 58, 48; start(name, W, H); px = kit.im.load(); X = (lambda x: x) if s > 0 else (lambda x: W - 1 - x); dice = random.Random(3)
    def side(x, y, tip, low, high):
        """Inside of an ear whose tip is at tip and that stands from low to high at the foot."""
        t = (y - tip[1]) / (H - tip[1])
        if t < 0: return -1
        l_, r_ = tip[0] + (low - tip[0]) * t ** .86, tip[0] + (high - tip[0]) * t ** .92; return min(x - l_, r_ - x, (y - tip[1]) * .8 + .3)
    for y in range(H):
        for x in range(W):
            d = side(x, y, (15, 1), 2, 56)
            if d < 0: continue
            e = side(x, y, (17.5, 11), 11, 44)
            if d < 1.3: c = LINE
            elif e > 1: c = ICING[max(0, min(3, int(2.6 - e * .12 + (dice.random() - .5) * .5)))]
            elif e > 0: c = ICING[0]
            else: c = BISCUIT[max(0, min(5, int(3.4 + (1.2 if d < 2.8 and x < 18 else 0) - x * .018 + (dice.random() - .5) * .8)))]
            px[X(x), y] = hx(c)
    # a drop of icing over the tip
    for y in range(0, 15):
        for x in range(W):
            d = side(x, y, (15, 1), 2, 56)
            if d >= 1.3 and y < 8 + 3.4 * math.cos((x - 15) * .8): px[X(x), y] = hx(ICING[4 if x < 15 and y > 3 else 3])
            elif d >= 1.3 and y < 9 + 3.4 * math.cos((x - 15) * .8): px[X(x), y] = hx(ICING[1])


def hold():
    """One of the two feet the window stands on."""
    W, H = 44, 27; start('paw', W, H); px = kit.im.load(); c_, r_ = (W - 1) / 2, (H - 1) / 2
    for y in range(H):
        for x in range(W):
            d = 1 - (abs((x - c_) / (c_ + .4)) ** 2.4 + abs((y - r_) / (r_ + .4)) ** 2.4)
            if d >= 0: px[x, y] = hx(LINE if d < .13 else 'ffffff' if y < 7 else 'fff4e4' if y < 15 else 'f8e0d0' if y < 21 else 'e8c0ac')
    for x in (15, 28): b(x, 16, 1, 9, 'b88470'); b(x + 1, 17, 1, 7, 'fff4e4')


def tail():
    """Curls up beside the window."""
    W, H = 62, 104; start('tail', W, H); px = kit.im.load(); way = []
    for i in range(200): t = i / 199; x = 2 + 30 * math.sin(min(1, t * 1.5) * math.pi / 2) + 14 * math.sin(max(0, t - .45) * 5.2); y = 94 - 82 * t ** .92; way.append((x, y, 8.4 - 1.6 * t if t < .92 else 8.4 - 1.6 * t - (t - .92) * 14, t))
    for y in range(H):
        for x in range(W):
            best = min(((math.hypot(x - a, y - e) - r, t, x - a) for a, e, r, t in way), key=lambda q: q[0]); d, t, u = best
            if d > 0: continue
            stripe = int(t * 9.4) % 2; tip = t > .86; c = LINE if d > -1.4 else ('fff0f4' if u < 0 else ICING[3]) if tip else BISCUIT[max(0, min(5, (1 if stripe else 3) + (1 if u < -2 else -1 if u > 4 else 0)))]; px[x, y] = hx(c)


def plate():
    """The title lies on a fish: its head on the left, its tail on the right."""
    n, h, m = 144, 40, 56; start('plate', n, h, m, 14); px = kit.im.load(); mid = (h - 1) / 2; tones = 'fcc4a8 f4a08c e47c78 cc5a6c b04460 943450'.split()
    def half(x):
        if x < 28: return 18.4 * math.sqrt(max(0, 1 - ((28 - x) / 27) ** 2))
        if x < n - m: return 18.4
        if x < n - 22: t = (x - (n - m)) / (m - 22); return 18.4 - 12.4 * t * t * (3 - 2 * t)
        t = (x - (n - 22)) / 21; return 6 + 12.6 * math.sin(min(1, t * 1.15) * math.pi / 2)
    for x in range(n):
        for y in range(h):
            r = abs(y - mid); H_ = half(x); notch = x > n - 9 and r < (x - (n - 9)) * .9
            if r > H_ or notch: continue
            fin = x >= n - 22; edge = r > H_ - 1.4 or x < 2 or (x > n - 10 and r < (x - (n - 9)) * .9 + 1.6) or x > n - 2
            t = (y - mid) / 18.4 * 2.2 + 2.9
            if edge: c = LINE
            elif r > H_ - 3: c = 'f8d078'
            elif fin: c = tones[max(0, min(5, int(t - (.9 if (y * 3 + x) % 9 < 3 else 0))))]
            elif x < 30: c = tones[max(0, min(5, int(t - 1.2)))]
            else:
                s = ((x - m) % 8 - 4 + (4 if y // 5 % 2 else 0)) % 8 - 4; c = tones[max(0, min(5, int(t + .8 + (.7 if (y % 5) > 3 - abs(s) * .5 else 0) * (.45 if m <= x < n - m else 1))))]
            px[x, y] = hx(c)
    l([(31, 4), (35, 12), (36, 20), (35, 28), (31, 36)], tones[5], 2)            # gill, eye and a small smile
    o(17, 15, 5.4, 5.4, LINE); o(17, 15, 4.2, 4.2, 'fffaf0'); o(18, 15.4, 2.6, 2.8, '3c1c30'); b(16, 13, 2, 2, 'ffffff'); l([(5, 24), (9, 27), (14, 27)], LINE, 1); o(24, 25, 2.6, 1.8, 'fcc4a8')


def slab(name, line, inner, top, low, prints=None, R=7):
    n, m = 64, 16; start(name, n, n, m); px = kit.im.load()
    for y in range(n):
        for x in range(n):
            d, _ = rim(x, y, n, n, R)
            if d < 0: continue
            px[x, y] = hx(line if d < 1.2 else (top if y < n / 2 else low) if d < 2.4 else prints if prints and mark((x - m) % 32 - 16, (y - m) % 32 - 16, .9) else inner)


def night():
    """For talk and for what is said in passing: the evening over the harbor, with a paw in every corner."""
    n, m = 96, 24; start('night', n, n, m); px = kit.im.load()
    for y in range(n):
        for x in range(n):
            d, _ = rim(x, y, n, n, 11)
            if d < 0: continue
            px[x, y] = hx('1c1230' if d < 1.2 else 'f6b0c8' if d < 3 else '8a5a94' if d < 4 else '1c1230' if d < 5 else '35265c' if y < n / 2 and d < 6.4 else '2a1e4a')
    for x, y, c in ((31, 34, 'b8a4e0'), (55, 41, '6a5a9c'), (43, 58, '8a78bc'), (63, 63, 'b8a4e0'), (36, 66, '5a4a88')): b(x, y, 1, 1, c)
    for sx in (0, 1):
        for sy in (0, 1): paw((9, n - 10)[sx], (10, n - 10)[sy], 1.15, 'f8c4d4', '1c1230')


def button(name, cols):
    """A small cat of macaron: two ears, a shell, the filling, and the other shell."""
    q = cols.split(); n, h, m, top = 56, 38, 20, 7; start(name, n, h, m, 14); px = kit.im.load()
    for y in range(top, h):
        for x in range(n):
            d, _ = rim(x, y - top, n, h - top, 9)
            if d < 0: continue
            fill = h - 8 <= y < h - 5; wave = y == h - 8 and x % 4 < 2
            c = q[0] if d < 1.2 else 'fff4e0' if fill and not wave else q[1] if y >= h - 5 else q[2] if y == h - 9 else q[5] if y == top + 2 and 10 < x < n - 11 else q[4] if d < 2.6 and y < 18 or y < top + 5 else q[3]
            px[x, y] = hx(c)
    for s in (0, 1):
        X = (lambda x: n - 1 - x) if s else (lambda x: x)
        poly([(X(4), 14), (X(6), 0), (X(8), 0), (X(18), 8), (X(18), 10)], q[0]); poly([(X(6), 12), (X(7), 2), (X(16), 9), (X(14), 11)], q[4]); poly([(X(8), 10), (X(8), 5), (X(13), 9)], 'f8b4c4')
        b(X(7), 11, 9 if not s else 1, 1, q[4]) if not s else b(X(15), 11, 9, 1, q[4])


def bars():
    n, h, m = 28, 18, 8; start('groove', n, h, m); px = kit.im.load()
    for y in range(h):
        for x in range(n):
            d, _ = rim(x, y, n, h, 8)
            if d >= 0: px[x, y] = hx(LINE if d < 1.2 else 'f8d8a0' if d < 2.4 else '3c2448')
    n, h, m = 20, 10, 5; start('fill', n, h, m, 4); px = kit.im.load()
    for y in range(h):
        for x in range(n):
            d, _ = rim(x, y, n, h, 5)
            if d >= 0: px[x, y] = hx(ICING[4 if y < 2 else 3 if y < 4 else 2 if y < 7 else 1])


def everything():
    window(); ear('ear_l', 1); ear('ear_r', -1); hold(); tail(); plate(); night(); bars()
    slab('card', 'd8a888', 'fffdf8', 'ffffff', 'f4e0d0'); slab('card_on', 'c87830', 'fff2cc', 'fffbe8', 'f4cc80'); slab('well', 'd4bcb0', 'f4e6da', 'e8d4c8', 'fbf2ea'); slab('leaf', 'b89478', 'fdf3dc', 'fffbf0', 'ead8b4', None, 4)
    slab('slot', LINE, '4a3a78', '6a58a0', 'f6b0c8', None, 9)
    button('green', '24402c 4c8450 68a860 88c878 b4e4a0 f0ffe0'); button('red', '501c2c a83c54 cc5468 ec7c88 fcacb0 fff0f0'); button('wood', '43241c 8c5230 b07040 d09458 ecbc84 fff0d4'); button('gold', '5a3410 b87820 d89c30 f0c050 fce08c fffbe0')
    button('blue', '1c3054 3c68a0 5488c0 78acdc a8d4f4 f0fbff'); button('plum', '341c50 6c4494 8c60b4 ac84d0 d0b0ec faf0ff'); button('grey', '6c6470 948c98 a8a0ac c0b8c4 d8d2dc f4f0f6')


def pack():
    W = 512; x = y = tall = 0; at = {}
    for n in sorted(order, key=lambda k: -kinds[k][0].height):
        w, h = kinds[n][0].size
        if x + w + 2 > W: x, y, tall = 0, y + tall + 2, 0
        at[n] = (x, y); x += w + 2; tall = max(tall, h)
    H = 512; print('used', y + tall, 'of', H); assert y + tall <= H; out = Image.new('RGBA', (W, H))
    for n, place in at.items(): out.paste(kinds[n][0], place)
    out.save(os.path.join(kit.OUT, 'PawUi.png'), optimize=True)
    with open(os.path.join(kit.OUT, 'PawUi.txt'), 'w', newline='\n') as f: f.writelines('%s %d %d %d %d %d %d\n' % (n, *at[n], *kinds[n][0].size, *kinds[n][1:]) for n in order)


def laid(on, name, x, y, w, h):
    """The part as the game lays it, for looking at."""
    im, m, t = kinds[name]; W, H = im.size
    def spans(size, whole, edge):
        out = []; i = 0
        while i < size:
            if i < edge: out.append((i, i)); i += 1
            elif i >= size - edge: out.append((i, whole - (size - i))); i += 1
            else: out.append((i, edge + (i - edge) % max(1, whole - 2 * edge))); i += 1
        return out
    for i, u in spans(w, W, m):
        for j, v in spans(h, H, t):
            c = im.getpixel((u, v))
            if c[3]: on.putpixel((x + i, y + j), c)


def look(out):
    im = Image.new('RGBA', (560, 330), (52, 70, 84, 255)); wx, wy, w, h = 70, 60, 400, 230
    laid(im, 'window', wx, wy, w, h); put = lambda n, x, y: im.alpha_composite(kinds[n][0], (x, y)); put('ear_l', wx + 12, wy - 44); put('ear_r', wx + w - 70, wy - 44); put('tail', wx + w - 6, wy + h - 118); put('paw', wx + 50, wy + h - 14); put('paw', wx + w - 94, wy + h - 14)
    laid(im, 'plate', wx + 90, wy - 20, 220, 40); laid(im, 'slot', wx + 26, wy + 34, 64, 64); laid(im, 'card', wx + 100, wy + 34, 130, 40); laid(im, 'card_on', wx + 236, wy + 34, 130, 40); laid(im, 'well', wx + 100, wy + 80, 130, 40); laid(im, 'leaf', wx + 236, wy + 80, 130, 60)
    for i, n in enumerate(('green', 'red', 'wood', 'gold', 'blue', 'plum', 'grey')): laid(im, n, wx + 26 + i % 4 * 88, wy + 146 + i // 4 * 38, 82, 34)
    laid(im, 'night', 2, 290, 200, 38); laid(im, 'groove', 220, 300, 90, 18); laid(im, 'fill', 224, 304, 50, 10); im.resize((1680, 990), 0).convert('RGB').save(out)


if __name__ == '__main__': everything(); look(sys.argv[2]) if sys.argv[1:2] == ['look'] else pack()
