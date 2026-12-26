"""Frames, buttons, slots and trimmings for every window of the game, packed into Ui.png. UI/Style/PixelUi cuts them into corners, edges
and middles, so one small picture fits a window of any size. Shown at two screen pixels a dot, like the letters of font.py.
Ui.txt: name x y width height and the border that is not stretched. Run:  python3 ui.py
"""
import math, os, random
from PIL import Image
import kit
from kit import OUT, b, o, l, poly, c, mix
from clay import noise
from leaves import ramp

WALNUT = ramp('1c0e10 33191a 4e2a20 6e3f29 925a35 b87e48 dca868')
BRASS = ramp('4a2410 86501c c08430 ecb84c ffe08a fff8d0')
LEATHER = ramp('1e0a12 3a121e 581c2a 762a38 94404a b8645e dc9a80')
PAPER = ramp('b89464 d2b07c e6cb98 f2ddb0 faebc8 fff8e2')
kinds, order = {}, []


def start(name, w, h, edge):
    kit.begin(w, h); random.seed(7); order.append(name); kinds[name] = (kit.im, edge)


def rim(x, y, w, h, light, dark, t=1):
    b(x, y, w, t, light); b(x, y, t, h, light); b(x, y + h - t, w, t, dark); b(x + w - t, y, t, h, dark)
def bare(w, h, n=1):
    for x, y in ((0, 0), (w - n, 0), (0, h - n), (w - n, h - n)): b(x, y, n, n, '00000000') if False else kit.im.paste((0, 0, 0, 0), (x, y, x + n, y + n))
def grain(x, y, w, h, cols, along='x', seed=1):
    for e in range(h):
        for i in range(w):
            u, v = (i, e) if along == 'x' else (e, i); t = .5 + (noise(u * .10, v * .9, seed) - .5) * .8 + (noise(u * .5, v * 1.7, seed + 4) - .5) * .3; b(x + i, y + e, 1, 1, cols[max(0, min(len(cols) - 1, int(t * len(cols))))])
def paper(x, y, w, h, cols=PAPER[3:5], k=.5, wrap=48):
    for e in range(h):
        for i in range(w):                                               # the grain meets itself at the seam
            t = (noise(6 * math.cos(i * math.tau / wrap) + 20, 6 * math.sin(e * math.tau / wrap) + 9, 3) + noise(5 * math.sin(i * math.tau / wrap) + 4, 5 * math.cos(e * math.tau / wrap) + 30, 5)) / 2; b(x + i, y + e, 1, 1, cols[1 if t > k else 0])


def window(name, inside, WALNUT=WALNUT):
    """A walnut frame with a brass line and brass corners; in other colours it is the cover of a book."""
    n = 80; m = 16; start(name, n, n, m); b(0, 0, n, n, WALNUT[0])
    for t, (s, along, x, y, w, h) in enumerate((('top', 'x', 1, 1, n - 2, 8), ('foot', 'x', 1, n - 9, n - 2, 8), ('left', 'y', 1, 1, 8, n - 2), ('right', 'y', n - 9, 1, 8, n - 2))): grain(x, y, w, h, WALNUT[3:5] if s in ('top', 'left') else WALNUT[2:4], along, t + 3)
    b(1, 1, n - 2, 1, WALNUT[6]); b(1, 1, 1, n - 2, WALNUT[5]); b(1, n - 2, n - 2, 1, WALNUT[1]); b(n - 2, 1, 1, n - 2, WALNUT[1]); b(2, 2, n - 4, 1, WALNUT[5])
    rim(8, 8, n - 16, n - 16, WALNUT[0], WALNUT[0]); rim(9, 9, n - 18, n - 18, BRASS[2], BRASS[3]); rim(10, 10, n - 20, n - 20, WALNUT[0], WALNUT[1]); inside(11, 11, n - 22, n - 22)
    for sx, sy in ((0, 0), (1, 0), (0, 1), (1, 1)):                      # brass corner plates
        X = lambda v, w=1: n - v - w if sx else v; Y = lambda v, h=1: n - v - h if sy else v
        for x, y, w, h, co in ((0, 0, 14, 4, BRASS[0]), (0, 0, 4, 14, BRASS[0]), (1, 1, 12, 2, BRASS[3]), (1, 1, 2, 12, BRASS[3]), (4, 4, 6, 6, BRASS[0]), (4, 4, 5, 5, BRASS[2]), (5, 5, 3, 3, BRASS[4]), (13, 1, 1, 2, BRASS[1]), (1, 13, 2, 1, BRASS[1])): b(X(x, w), Y(y, h), w, h, co)
        b(X(1, 5), Y(1), 5, 1, BRASS[4]); b(X(5), Y(5), 1, 1, BRASS[5]); b(X(7), Y(7), 1, 1, BRASS[1])
    bare(n, n)


def sheet(x, y, w, h):
    paper(x, y, w, h); [rim(x + i, y + i, w - 2 * i, h - 2 * i, PAPER[1 + i], PAPER[2 + i // 2]) for i in range(2)]; b(x, y, w, 1, PAPER[0]); b(x, y, 1, h, PAPER[0])
def dusk(x, y, w, h):
    grain(x, y, w, h, ('2a1a22', '2e1d25'), 'x', 9); rim(x, y, w, h, '180c12', '3c2630')


def cover(x, y, w, h):
    grain(x, y, w, h, LEATHER[1:3], 'x', 12); rim(x, y, w, h, LEATHER[0], LEATHER[0])


def book():
    """The recipe book: its cover, a leaf, the fold between two leaves, and the small pictures for the buttons beside the purse."""
    window('tome', cover, LEATHER)
    n = 48; start('leaf', n, n, 6); b(0, 0, n, n, PAPER[0]); paper(1, 1, n - 2, n - 2, PAPER[3:5], .5, 36); rim(1, 1, n - 2, n - 2, PAPER[4], PAPER[2])
    start('fold', 28, 4, 0); q = kit.im.load()
    for x in range(28):
        k = max(0., 1 - abs(x - 13.5) / 14) ** 1.7; k = math.floor(k * 9) / 9
        for y in range(4): q[x, y] = (74, 38, 22, round(170 * k))
    start('book', 22, 20, 0)
    b(1, 3, 20, 15, LEATHER[0]); b(2, 4, 18, 13, LEATHER[3]); b(2, 4, 18, 1, LEATHER[5]); b(2, 16, 18, 1, LEATHER[1])
    for sx in (0, 1):                                                    # two leaves that bulge towards the fold
        X = lambda v, w=1: 22 - v - w if sx else v
        b(X(3, 8), 2, 8, 13, PAPER[1]); b(X(3, 7), 1, 7, 13, PAPER[5 - sx]); b(X(10), 2, 1, 13, PAPER[2]); b(X(3, 7), 14, 7, 1, PAPER[2])
        for y, w in ((4, 5), (6, 4), (8, 5), (10, 3)): b(X(4, w), y, w, 1, 'b07a50')
    b(10, 2, 2, 14, PAPER[0]); b(14, 1, 2, 7, 'c8323a'); b(14, 8, 1, 1, 'c8323a'); b(15, 8, 1, 1, '962430')
    start('gear', 20, 20, 0)
    for r, col in ((9.6, BRASS[0]), (8.6, BRASS[3])):
        for i in range(8):
            t = i * math.pi / 4; l([(9.5, 9.5), (9.5 + math.cos(t) * r, 9.5 + math.sin(t) * r)], col, 5 if r > 9 else 3)
        o(9.5, 9.5, r - 2.4, r - 2.4, col)
    o(9.5, 9.5, 5.2, 5.2, BRASS[2]); o(9.1, 9.1, 4.6, 4.6, BRASS[4]); o(9.5, 9.5, 3.2, 3.2, BRASS[0]); o(9.5, 9.5, 2.2, 2.2, '2a1a22')


def keys():
    """For the page of the shortcut keys: a raised key, the small keyboard of its button, and a mouse with the part that is meant lit up."""
    button('cap', '4a2c20 a47c54 cfae80 f2e2c0 fbf0d8 ffffff')
    start('keys', 20, 20, 0); b(1, 3, 18, 14, BRASS[0]); b(0, 4, 20, 12, BRASS[0]); b(1, 4, 18, 12, BRASS[2]); b(1, 4, 18, 1, BRASS[4]); b(1, 5, 1, 9, BRASS[3]); b(1, 14, 18, 2, BRASS[1])
    for y in (7, 10):
        for x in (3, 6, 9, 12, 15): b(x, y - 1, 2, 2, 'fff8e2'); b(x, y + 1, 2, 1, BRASS[0])
    for x, w in ((3, 2), (6, 8), (15, 2)): b(x, 12, w, 1, 'fff8e2'); b(x, 13, w, 1, BRASS[0])
    b(15, 6, 2, 2, 'd8553c')
    whole = ('....OOOOO....', '..OOLLORROO..', '.OLLLOWORRRO.', '.OLLLOWORRRO.', 'OLLLLOWORRRRO', 'OLLLLLORRRRRO', 'OLLLLLORRRRRO', 'OOOOOOOOOOOOO', 'OHBBBBBBBBBDO', 'OBBBBBBBBBBDO', 'OBBBBBBBBBBDO', 'OBBBBBBBBBBDO', '.OBBBBBBBBDO.', '.OBBBBBBBDDO.', '..OODDDDDOO..', '....OOOOO....')
    for name, lit in (('left', 'L'), ('right', 'R'), ('wheel', 'W')):
        start('mouse-' + name, 13, 16, 0)
        for y, row in enumerate(whole):
            for x, k in enumerate(row):
                if k != '.': b(x, y, 1, 1, ('f08058' if y < 5 else 'd8553c') if k == lit else {'O': '4a2c20', 'D': 'cfae80', 'W': '8a5c3c', 'H': 'ffffff'}.get(k, 'f2e2c0'))
    b(4, 1, 5, 6, '4a2c20'); b(5, 2, 3, 4, 'd8553c'); b(5, 2, 3, 1, 'f08058'); b(5, 4, 3, 1, '962430')


def button(name, cols):
    """Raised, with a lip below."""
    n = 24; q = ramp(cols); start(name, n, n, 7); b(0, 0, n, n, q[0]); b(1, 1, n - 2, n - 2, q[3]); b(1, 1, n - 2, 1, q[5]); b(1, 2, 1, n - 6, q[4]); b(n - 2, 2, 1, n - 6, q[2]); b(2, 2, n - 4, 1, q[4]); b(2, n - 7, n - 4, 1, mix(q[3], q[2], .5)); b(1, n - 5, n - 2, 4, q[1]); b(1, n - 5, n - 2, 1, q[2]); b(1, n - 2, n - 2, 1, mix(q[1], q[0], .5)); bare(n, n)
    for x in (0, n - 1): b(x, 1, 1, 1, q[0])


def main():
    window('window', sheet); window('night', dusk)
    n = 32; start('plaque', n, n, 7); b(0, 0, n, n, WALNUT[0]); grain(1, 1, n - 2, n - 2, WALNUT[1:3], 'x', 2); rim(1, 1, n - 2, n - 2, WALNUT[4], WALNUT[1]); rim(3, 3, n - 6, n - 6, BRASS[1], BRASS[1]); [b(x, y, 2, 2, BRASS[3]) for x in (3, n - 5) for y in (3, n - 5)]; bare(n, n)
    n = 48; start('ribbon', n, 32, 10); b(0, 0, n, 32, WALNUT[0]); grain(1, 1, n - 2, 30, ('5a2430', '64293a', '6e3040'), 'x', 6); b(1, 1, n - 2, 1, 'b05a60'); b(1, 2, n - 2, 1, '84404c'); b(1, 29, n - 2, 2, '3a1420'); b(1, 26, n - 2, 1, BRASS[2]); b(1, 27, n - 2, 1, BRASS[0]); b(1, 4, n - 2, 1, BRASS[2]); b(1, 5, n - 2, 1, '4a1a28')
    for sx in (0, 1): X = lambda v, w=1: n - v - w if sx else v; poly([(X(5), 11), (X(9), 15.5), (X(5), 20), (X(1), 15.5)], BRASS[0]); poly([(X(5), 12), (X(8), 15.5), (X(5), 19), (X(2), 15.5)], BRASS[3]); b(X(4, 2), 14, 2, 2, BRASS[5])
    n = 28; start('card', n, n, 6); b(0, 0, n, n, 'a8804e'); paper(1, 1, n - 2, n - 2, (PAPER[4], PAPER[5]), .56, 24); b(1, 1, n - 2, 1, 'fffdf2'); b(1, n - 3, n - 2, 2, PAPER[2]); b(1, n - 2, n - 2, 1, PAPER[1]); bare(n, n)
    start('card_on', n, n, 6); b(0, 0, n, n, BRASS[1]); b(1, 1, n - 2, n - 2, BRASS[3]); paper(3, 3, n - 6, n - 6, ('fff0b8', 'fff6cc'), .5, 24); b(1, 1, n - 2, 1, BRASS[5]); b(1, n - 2, n - 2, 1, BRASS[2]); bare(n, n)
    start('well', n, n, 6); b(0, 0, n, n, PAPER[0]); paper(1, 1, n - 2, n - 2, (PAPER[2], mix(PAPER[2], PAPER[3], .5)), .5, 24); b(1, 1, n - 2, 2, PAPER[1]); b(1, 1, 1, n - 2, PAPER[1]); b(1, n - 2, n - 2, 1, PAPER[4]); bare(n, n)
    for name, a, e, r in (('slot', '3a2226', '4c2e2c', WALNUT[5]), ('slot_on', '4a3420', '6a4a28', BRASS[4])):
        n = 28; start(name, n, n, 6); b(0, 0, n, n, WALNUT[0]); rim(1, 1, n - 2, n - 2, r, WALNUT[3] if name == 'slot' else BRASS[2]); b(2, 2, n - 4, n - 4, WALNUT[0]); b(3, 3, n - 6, n - 6, a); b(4, 5, n - 8, n - 9, e); b(3, n - 4, n - 6, 1, mix(e, 'ffffff', .12)); bare(n, n)
        if name == 'slot_on': rim(2, 2, n - 4, n - 4, BRASS[2], BRASS[1])
    start('field', n, n, 6); b(0, 0, n, n, WALNUT[3]); b(1, 1, n - 2, n - 2, 'fffaf0'); b(1, 1, n - 2, 2, PAPER[2]); b(1, 1, 1, n - 2, PAPER[2]); bare(n, n)
    for name, cols in (('green', '12301c 1f5230 2e7a3c 4a9e48 7cc45c c4ec90'), ('red', '3c0f18 6e1c24 a03030 c8483c ea7a58 ffc09a'), ('gold', '4a2410 86501c b87824 e0a038 f8cc60 fff2b0'), ('blue', '14243c 224464 326c8c 4a94ac 7cc4cc c8f0e8'), ('plum', '2c1430 4c2450 703a70 94548c c080ac f0bcd4'), ('wood', '241210 46261c 6e3f29 8e5a38 b88250 e4b87c'), ('grey', '2a2428 463c40 685c5c 847674 a89a90 ccc0b0')): button(name, cols)
    n = 12; start('groove', n, n, 4); b(0, 0, n, n, WALNUT[1]); b(1, 1, n - 2, n - 2, '2a1a1c'); b(1, n - 2, n - 2, 1, '5a3a30'); bare(n, n)
    start('fill', n, n, 3); b(0, 0, n, n, 'ffffff'); b(0, 0, n, 2, 'ffffff'); b(0, 2, n, 5, 'dedede'); b(0, 7, n, 5, 'b4b4b4'); b(0, n - 1, n, 1, '8c8c8c')
    start('knob', n, n, 4); b(0, 0, n, n, WALNUT[0]); b(1, 1, n - 2, n - 2, BRASS[2]); b(1, 1, n - 2, 1, BRASS[4]); b(1, 1, 1, n - 2, BRASS[3]); b(n - 2, 1, 1, n - 2, BRASS[1]); b(1, n - 2, n - 2, 1, BRASS[1]); bare(n, n)
    start('line', 12, 3, 0); b(0, 0, 12, 1, 'c09a66'); b(0, 1, 12, 1, 'a47c4c'); b(0, 2, 12, 1, 'fff4d4')
    start('white', 4, 4, 0); b(0, 0, 4, 4, 'ffffff')
    start('tick', 16, 16, 0); l([(3, 8), (6, 12), (13, 3)], '12301c', 4); l([(3, 8), (6, 11), (13, 3)], '7cc45c', 2)
    for f in range(3):                                                   # a lantern on a hook, three breaths of flame
        start(f'lantern-{f}', 20, 34, 0); l([(10, 0), (10, 5)], WALNUT[0], 2); o(10, 6, 4, 3, WALNUT[0]); o(10, 6.6, 2, 1.4, BRASS[2]); b(5, 9, 10, 3, WALNUT[0]); b(6, 9, 8, 1, BRASS[3]); b(3, 12, 14, 2, WALNUT[0]); b(4, 12, 12, 1, BRASS[2]); b(4, 14, 12, 13, WALNUT[0]); b(5, 14, 10, 13, 'ffb040'); b(6, 15, 8, 11, 'ffd268'); o(10, 21 - f % 2, 2.6, 4 + (f == 1), 'fff6c8'); b(7 + f % 2, 24, 5, 2, 'fff0b0'); b(9, 14, 1, 13, 'a86a20') if False else None; b(3, 27, 14, 2, WALNUT[0]); b(4, 27, 12, 1, BRASS[2]); b(7, 29, 6, 2, WALNUT[0]); b(9, 31, 2, 2, BRASS[1])
    start('glow', 96, 96, 0); q = kit.im.load()
    for y in range(96):
        for x in range(96): k = max(0, 1 - math.hypot(x - 47.5, y - 47.5) / 47) ** 2.2; k = math.floor(k * 16) / 16; q[x, y] = (255, 214, 130, round(200 * k)) if k > 0 else (0, 0, 0, 0)
    start('spark', 9, 9, 0); l([(4, 0), (4, 8)], 'fff6c8'); l([(0, 4), (8, 4)], 'fff6c8'); b(3, 3, 3, 3, 'ffffff')
    coin(); signs(); ghosts(); book(); keys()
    start('rose', 40, 12, 0); poly([(20, 1), (25, 6), (20, 11), (15, 6)], BRASS[0]); poly([(20, 2), (24, 6), (20, 10), (16, 6)], BRASS[3]); b(19, 5, 2, 2, BRASS[5]); [b(a, 5, 13, 2, BRASS[2]) or b(a, 5, 13, 1, BRASS[4]) for a in (0, 27)]; [o(a, 6, 2, 2, BRASS[3]) for a in (3, 37)]
    pack()


def coin():
    start('coin', 14, 14, 0); o(7, 7, 6.5, 6.5, BRASS[0]); o(7, 7, 5.6, 5.6, BRASS[3]); o(6.6, 6.6, 4.6, 4.6, BRASS[2]); o(6.4, 6.4, 3.8, 3.8, BRASS[3]); b(5, 4, 3, 1, BRASS[5]); b(6, 5, 2, 5, BRASS[1]); b(6, 5, 1, 5, BRASS[4])


def signs():
    """The heart and the bolt beside the bars, and the sky for the season board."""
    start('heart', 16, 15, 0); n = ('.xxx...xxx.', 'xxxxx.xxxxx', 'xxxxxxxxxxx', 'xxxxxxxxxxx', 'xxxxxxxxxxx', '.xxxxxxxxx.', '..xxxxxxx..', '...xxxxx...', '....xxx....', '.....x.....')
    for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        for j, r in enumerate(n):
            for i, q in enumerate(r):
                if q == 'x': b(3 + i + dx, 3 + j + dy, 1, 1, '3a1216')
    for j, r in enumerate(n):
        for i, q in enumerate(r):
            if q == 'x': b(3 + i, 3 + j, 1, 1, ('e8484a', 'c8323a', '962430')[min(2, (i + j) // 6)])
    b(5, 4, 2, 1, 'ffc0b0'); b(4, 5, 1, 2, 'ffc0b0')
    start('heart_pale', 16, 15, 0); n = ('.xxx...xxx.', 'xxxxx.xxxxx', 'xxxxxxxxxxx', 'xxxxxxxxxxx', 'xxxxxxxxxxx', '.xxxxxxxxx.', '..xxxxxxx..', '...xxxxx...', '....xxx....', '.....x.....')
    for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        for j, r in enumerate(n):
            for i, q in enumerate(r):
                if q == 'x': b(3 + i + dx, 3 + j + dy, 1, 1, '4a3028')
    for j, r in enumerate(n):
        for i, q in enumerate(r):
            if q == 'x': b(3 + i, 3 + j, 1, 1, ('ffffff', 'e6e2e0', 'c4bcbc')[min(2, (i + j) // 6)])
    b(5, 4, 2, 1, 'ffffff'); b(4, 5, 1, 2, 'ffffff')
    start('bolt', 16, 15, 0); poly([(9, 0), (3, 8), (7, 8), (5, 14), (13, 5), (9, 5), (12, 0)], '16301a'); poly([(9, 1), (5, 7), (8, 7), (7, 11), (11, 6), (8, 6), (10, 1)], '8ed850'); b(8, 2, 1, 4, 'e0f8a0')
    def cloud(x, y, q):
        for ox, oy, rx, ry in ((6, 8, 6, 5), (13, 5, 7, 6), (20, 8, 6, 5), (13, 10, 12, 4)): o(x + ox, y + oy, rx, ry, q[0])
        for ox, oy, rx, ry in ((5.6, 7, 4.6, 3.6), (12.6, 4, 5.6, 4.6), (19.6, 7, 4.4, 3.6), (13, 8.6, 10, 3)): o(x + ox, y + oy, rx, ry, q[1])
        o(x + 11.6, y + 2.8, 3.4, 2.4, q[2])
    WHITE, GREY = ('b0b4c8', 'e8ecf4', 'ffffff'), ('56607a', '8a94a8', 'b0b8c6')
    def sun(x, y, r):
        for q in range(8):
            t = q * math.pi / 4; l([(x + math.cos(t) * (r + 2), y + math.sin(t) * (r + 2)), (x + math.cos(t) * (r + 5), y + math.sin(t) * (r + 5))], 'ffcf5a', 2)
        o(x, y, r, r, 'f0902c'); o(x, y, r - 1, r - 1, 'ffd05c'); o(x - 1, y - 1, r - 3, r - 3, 'fff0a4')
    start('sky-sun', 32, 32, 0); sun(16, 16, 8); start('sky-hot', 32, 32, 0); sun(16, 14, 8); [l([(x, 27), (x + 3, 25), (x + 6, 27), (x + 9, 25)], 'f0783a', 2) for x in (3, 18)]
    start('sky-cloud', 32, 32, 0); sun(11, 11, 6); cloud(4, 13, WHITE)
    for k, drops in (('drizzle', 3), ('rain', 5), ('pour', 8), ('storm', 4)):
        start('sky-' + k, 32, 32, 0); cloud(3, 4, WHITE if k == 'drizzle' else GREY)
        for i in range(drops):
            x = 6 + i * 22 // drops; y = 20 + i * 5 % 7; l([(x + 1, y), (x - 1, y + (3 if k == 'drizzle' else 5))], '74b4e8', 1 if k == 'drizzle' else 2)
        if k == 'storm': poly([(17, 14), (11, 22), (15, 22), (12, 30), (21, 20), (17, 20), (20, 14)], 'ffd84c'); b(16, 16, 1, 5, 'fff6c0')
    start('sky-fog', 32, 32, 0); cloud(3, 2, WHITE); [b(x, y, w, 2, q) for x, y, w, q in ((3, 20, 20, 'c4cad8'), (9, 24, 20, 'aab2c6'), (5, 28, 18, 'c4cad8'))]
    start('sky-wind', 32, 32, 0); [l(p, q, 2) for p, q in (([(3, 11), (20, 11), (24, 8), (22, 4), (18, 6)], 'e4eef8'), ([(5, 17), (26, 17), (29, 20), (26, 24), (22, 22)], 'bcd0e4'), ([(3, 23), (15, 23), (17, 26), (14, 29)], 'e4eef8'))]
    start('sky-snow', 32, 32, 0); cloud(3, 3, WHITE)
    for x, y in ((8, 22), (16, 26), (24, 21), (12, 29), (21, 29)): b(x - 1, y, 3, 1, 'ffffff'); b(x, y - 1, 1, 3, 'ffffff'); b(x, y, 1, 1, 'a8d4f4')
    start('sky-mist', 32, 32, 0); sun(16, 11, 6); [b(x, y, w, 2, q) for x, y, w, q in ((6, 21, 20, 'd8dcea'), (3, 26, 16, 'bcc4d8'), (21, 26, 7, 'bcc4d8'))]
    start('sky-flurry', 32, 32, 0); cloud(3, 5, WHITE)
    for x, y in ((9, 25), (22, 27)): b(x - 1, y, 3, 1, 'ffffff'); b(x, y - 1, 1, 3, 'ffffff'); b(x, y, 1, 1, 'a8d4f4')
    start('sky-cold', 32, 32, 0)
    for q in range(6):
        t = q * math.pi / 3 + math.pi / 6; tip = (16 + math.cos(t) * 13, 16 + math.sin(t) * 13); l([(16, 16), tip], 'bfe4fb', 2)
        for turn in (-.7, .7): l([(16 + math.cos(t) * 8, 16 + math.sin(t) * 8), (16 + math.cos(t) * 8 + math.cos(t + turn) * 4.6, 16 + math.sin(t) * 8 + math.sin(t + turn) * 4.6)], 'eef8ff', 1)
    o(16, 16, 2, 2, 'ffffff')
    start('sky-moon', 32, 32, 0); o(17, 15, 10, 10, 'c8b878'); o(17, 15, 9, 9, 'fff2c0'); q = kit.im.load()
    for y in range(32):
        for x in range(32):
            if (x - 22) ** 2 + (y - 12) ** 2 < 72: q[x, y] = (0, 0, 0, 0)
    b(24, 8, 1, 3, 'ffffff'); b(23, 9, 3, 1, 'ffffff'); b(27, 19, 1, 1, 'fff2c0'); b(20, 14, 1, 1, 'fff2c0')


def ghosts():
    """What belongs in an empty slot, pressed into the dark wood; and a sword and a shield in colour for the numbers."""
    G, L = '6e4a44', '8a6258'
    def sword(a, e, h): l([(4, 19), (17, 4)], a, 4); l([(5, 17), (17, 3)], e, 1); poly([(16, 2), (20, 1), (19, 6)], a); l([(3, 12), (11, 20)], h, 3); l([(2, 21), (6, 17)], h, 3); o(2.5, 20.5, 1.8, 1.8, e)
    def shield(a, e, h): poly([(3, 4), (11, 2), (19, 4), (19, 11), (16, 17), (11, 21), (6, 17), (3, 11)], h); poly([(5, 6), (11, 4), (17, 6), (17, 11), (15, 16), (11, 19), (7, 16), (5, 11)], a); poly([(5, 6), (11, 4), (11, 19), (7, 16), (5, 11)], e)
    start('ghost_weapon', 22, 23, 0); sword(G, L, '5c3a38'); start('ghost_body', 22, 23, 0); poly([(6, 3), (9, 5), (13, 5), (16, 3), (21, 7), (18, 12), (16, 11), (16, 20), (6, 20), (6, 11), (4, 12), (1, 7)], G); l([(6, 3), (1, 7), (4, 11)], L); b(11, 6, 1, 13, '5c3a38'); [b(12, y, 2, 1, L) for y in (8, 11, 14)]
    start('ghost_head', 22, 23, 0); o(11, 11, 8, 8.5, G); b(3, 11, 16, 9, G); b(4, 13, 14, 2, '46292c'); b(10, 13, 2, 7, '46292c'); b(5, 5, 3, 5, L); b(10, 1, 2, 4, G); b(3, 11, 16, 1, L)
    start('ghost_ring', 22, 23, 0); kit.d.ellipse((4, 8, 18, 21), outline=c(G), width=3); poly([(7, 5), (11, 1), (15, 5), (11, 9)], L); poly([(11, 1), (15, 5), (11, 9)], G)
    start('ghost_tool', 22, 23, 0); l([(5, 20), (15, 6)], G, 3); poly([(9, 3), (19, 6), (20, 12), (16, 9), (8, 6)], L)
    start('sword', 22, 23, 0); sword('aab8c8', 'f0f6fa', 'b0702c'); start('shield', 22, 23, 0); shield('326c8c', '4a94ac', BRASS[2])


def pack():
    W = 256; x = y = tall = 0; at = {}
    for n in sorted(order, key=lambda k: -kinds[k][0].height):
        w, h = kinds[n][0].size
        if x + w + 2 > W: x, y, tall = 0, y + tall + 2, 0
        at[n] = (x, y); x += w + 2; tall = max(tall, h)
    H = 512; assert y + tall <= H, (y, tall); out = Image.new('RGBA', (W, H))
    for n, (a, e) in at.items(): out.paste(kinds[n][0], (a, e))
    out.save(os.path.join(OUT, 'Ui.png'), optimize=True)
    with open(os.path.join(OUT, 'Ui.txt'), 'w') as f: f.writelines('%s %d %d %d %d %d\n' % (n, *at[n], *kinds[n][0].size, kinds[n][1]) for n in order)


if __name__ == '__main__': main()
