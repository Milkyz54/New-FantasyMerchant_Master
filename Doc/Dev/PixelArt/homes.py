"""Where the townsfolk live: ten family homes for the market's hillside, and what stands in their yards."""
from kit import *
from buildings import icon
from tudor import *
from wilds import bloom
import kit

PETALS = dict(red=['e2503c', 'ff8f6a', 'ffffff'], pink=['ffb4c4', 'f27c9c', 'ffffff'], sun=['ffd24d', 'ff9c4a', 'fff2a0'], blue=['8fa8f2', 'd2dcff', 'b77fd8'], white=['ffffff', 'ffe9a0', 'ffd2d8'])


def flowerpot(x, y, co): b(x - 3, y - 5, 7, 5, '6b2f1c'); b(x - 3, y - 5, 7, 1, 'c87848'); b(x - 2, y - 4, 2, 4, 'a4552f'); o(x, y - 8, 4, 3, '2f5a2c'); [b(x + a, y - 9 + e, 2, 2, co) for a, e in ((-3, 0), (1, -1), (-1, 1), (2, 1))]


def border(x0, x1, y, colours):
    """A strip of low flowers along the wall."""
    for x in range(round(x0), round(x1), 3):
        h = R(3, 6); b(x, y - h, 1, h, '3c6a30'); b(x + 1, y - 2, 1, 2, '2b4f26'); b(x - 1, y - h - 1, 2, 2, pick(colours))


def logs_by(x, y):
    for r in range(3):
        for i in range(4 - r): a, e = x + i * 6 + r * 3, y - 3 - r * 5; o(a, e, 3, 3, OAK[0]); o(a, e, 2, 2, 'c98d58'); b(a, e, 1, 1, OAK[2])


def homes():
    H = lambda n, *a, **k: lodge(f'home{n}', *a, lamps_=k.pop('lamps_', True), **k)

    def yard(colours, *more):
        def paint(q, m):
            g = q.ground + 3; border(q.x0 + 2, m - 13, g, PETALS[colours]); border(m + 13, q.x1 - 1, g, PETALS[colours]); [f(q, m, g) for f in more]
        return paint

    vine = lambda side, h, w=8: lambda q, m, g: ivy(q.x0 + 5 if side < 0 else q.x1 - 5, q.foot, h, w)
    pots = lambda *co: lambda q, m, g: [flowerpot(x, g + 1, c) for x, c in zip((m - 15, m + 15), co)]
    wood = lambda q, m, g: logs_by(q.x1 - 18, g)
    cask = lambda co: lambda q, m, g: barrel(q.x0 + 1, g, co)
    H(0, 104, 1, -1, 'cream', None, 'thatch', 42, depth=20, blooms=True, dormers=(.38,), col='5b7a34', seed=201, extra=yard('pink', vine(1, 26), pots('ff9db0', 'ffd24d')))
    H(1, 112, 2, 1, 'white', 'stone', 'red', 38, depth=20, dormers=(.5,), shutters='3f6b4c', blooms=['ffffff', 'f27c9c'], col='3f6b4c', seed=203, storey=28, extra=yard('red', vine(-1, 34)))
    H(2, 104, 1, 1, 'mint', None, 'brown', 46, depth=20, kind='front', col='8c4a2c', seed=205, blooms=True, extra=yard('sun', cask('ffd756')))
    H(3, 116, 2, -1, 'rose', None, 'teal', 38, depth=20, gable=(.48, 1, 36), dormers=(.2,), blooms=['ffffff', 'ffd24d'], col='2f6f72', seed=207, storey=28, extra=yard('white', pots('ffffff', 'ffb4c4')))
    H(4, 106, 1, 1, 'log', 'log', 'green', 42, depth=20, dormers=(.55,), col='a8622c', seed=209, extra=yard('sun', wood))
    H(5, 110, 2, 1, 'cream', 'brick', 'blue', 40, depth=20, kind='front', shutters='3f6488', blooms=['ffd24d', 'ff8f6a'], col='3f6488', seed=211, storey=28, extra=yard('blue', vine(-1, 40, 9)))
    H(6, 108, 1, -1, 'sky', 'stone', 'plum', 42, depth=20, gable=(0, .52, 34), blooms=True, col='6a3a6c', seed=213, extra=yard('pink', cask('c89ac0')))
    H(7, 114, 2, -1, 'grey', 'stone', 'rust', 40, depth=20, dormers=(.28, .7), col='7a3a24', blooms=['ffffff', 'e2503c'], seed=215, storey=28, extra=yard('red', wood))
    H(8, 104, 1, 1, 'white', 'brick', 'gold', 44, depth=20, dormers=(.36,), col='4f7a4a', shutters='4f7a4a', blooms=True, seed=217, extra=yard('white', pots('ff8a3a', 'ff8a3a'), vine(-1, 24)))
    H(9, 118, 2, 1, 'cream', 'stone', 'crimson', 42, depth=22, gable=(.04, .5, 38), dormers=(.76,), col='7a2a34', blooms=['ffb4c4', 'ffffff'], seed=219, storey=28, extra=yard('blue', vine(1, 30, 7)))


# ---- what stands between the houses ---------------------------------------------------------------
def plank_edge(x0, y0, x1, y1): b(x0, y0, x1 - x0, y1 - y0, OAK[1]); b(x0 + 1, y0 + 1, x1 - x0 - 2, 2, OAK[4]); b(x0 + 1, y1 - 5, x1 - x0 - 2, 4, OAK[3]); b(x0 + 1, y1 - 5, x1 - x0 - 2, 1, OAK[5]); [b(x, y1 - 5, 1, 4, OAK[1]) for x in range(x0 + 9, x1 - 3, 11)]


def vegetables(name, kinds):
    """A raised bed with two rows of kitchen greens."""
    begin(56, 36); shade(28, 33, 26, 3); plank_edge(3, 9, 53, 33); b(5, 12, 46, 15, '3a2216'); [b(R(5, 50), R(12, 26), 2, 1, pick(['5a3820', '7c5029'])) for _ in range(50)]
    for row, y in enumerate((18, 27)):
        for i in range(5):
            x = 10 + i * 9; k = kinds[row % len(kinds)]
            if k == 'cabbage': o(x, y - 3, 4, 3, '1f4a2a'); o(x, y - 4, 3.4, 2.6, '6fa04a'); o(x, y - 5, 2, 1.6, 'c0d88a'); l([(x - 3, y - 4), (x, y - 2), (x + 3, y - 4)], '3f7a3a')
            elif k == 'carrot': [l([(x, y - 1), (x + a, y - 9 + abs(a))], c) for a, c in ((-3, '2f6a34'), (0, '6fae4a'), (3, '3f8a3e'))]; b(x - 1, y - 2, 3, 2, 'f0762f')
            elif k == 'tomato': b(x, y - 13, 1, 13, OAK[3]); [o(x + a, y + e, 3, 2.4, c) for a, e, c in ((-2, -5, '2f6130'), (2, -8, '447a35'), (0, -11, '5f913b'))]; [b(x + a, y + e, 2, 2, 'e2503c') for a, e in ((-3, -5), (2, -7), (0, -10))]
            else: o(x, y - 4, 4, 3, '20492a'); o(x - 1, y - 5, 3, 2, '447a35'); b(x - 2, y - 4, 3, 3, 'f0902f'); b(x - 1, y - 4, 1, 1, 'ffd08a')
    keep(name, 28, 33)


def laundry(n, clothes):
    begin(74, 44); shade(37, 41, 32, 2)
    for x in (5, 68): b(x - 1, 6, 4, 36, OAK[0]); b(x, 6, 2, 35, OAK[3]); b(x, 6, 1, 35, OAK[5]); b(x - 3, 8, 8, 2, OAK[2])
    rope = lambda x: 10 + 4 * (1 - ((x - 37) / 31) ** 2)
    l([(x, round(rope(x))) for x in range(6, 69)], 'e8dcc6')
    x = 11
    for kind, co in clothes:
        y = round(rope(x + 4)); dk, lt = dark(co, .72), light(co, .4)
        if kind == 'shirt': poly([(x, y), (x + 11, y), (x + 14, y + 5), (x + 11, y + 6), (x + 11, y + 15), (x, y + 15), (x, y + 6), (x - 3, y + 5)], co); l([(x + 5, y + 2), (x + 5, y + 14)], dk); l([(x, y + 1), (x, y + 14)], lt); x += 17
        elif kind == 'sheet': poly([(x, y), (x + 14, y + 1), (x + 13, y + 20), (x + 9, y + 18), (x + 5, y + 21), (x, y + 19)], co); [l([(x + a, y + 2), (x + a, y + 18)], dk) for a in (4, 10)]; l([(x + 1, y + 1), (x + 1, y + 18)], lt); x += 17
        elif kind == 'trousers': poly([(x, y), (x + 9, y), (x + 10, y + 17), (x + 6, y + 17), (x + 5, y + 6), (x + 3, y + 17), (x - 1, y + 17)], co); l([(x + 1, y + 1), (x, y + 16)], lt); x += 13
        else: b(x, y, 4, 8, co); b(x + 3, y + 6, 3, 3, co); b(x, y, 1, 8, lt); x += 9
        b(x - 7, y - 1, 1, 3, OAK[4])
    keep(f'laundry{n}', 37, 41)


def picket():
    begin(48, 26); shade(24, 23, 22, 2)
    for y in (10, 17): b(0, y, 48, 3, 'a08c78'); b(0, y, 48, 1, 'fff8e6')
    for x in range(1, 48, 6): poly([(x, 22), (x, 7), (x + 2, 4), (x + 4, 7), (x + 4, 22)], '8a7464'); poly([(x, 21), (x, 7), (x + 1, 5), (x + 3, 7), (x + 3, 21)], 'f2e6cf'); b(x, 7, 1, 14, 'ffffff')
    for x in range(3, 46, 4): bloom(pick(['daisy', 'tulip', 'lavender', 'bell']), x, 24) if R(0, 2) else None
    keep('picket', 24, 23)


def mailbox():
    begin(16, 30); shade(8, 27, 6, 2); b(6, 12, 4, 16, OAK[0]); b(7, 12, 2, 15, OAK[4]); b(2, 5, 13, 9, OAK[0]); b(3, 5, 11, 8, 'c4503c'); b(3, 5, 11, 2, 'ee8a6a'); b(5, 8, 5, 2, '5a1c1c'); b(13, 3, 1, 6, 'ffd24d'); b(13, 2, 3, 3, 'ffd24d'); keep('mailbox', 8, 27)


def handcart():
    begin(56, 40); shade(28, 36, 24, 3); poly([(6, 14), (46, 14), (42, 27), (11, 27)], OAK[0]); poly([(8, 15), (44, 15), (41, 25), (12, 25)], OAK[3]); [l([(x, 16), (x + 1, 25)], OAK[1]) for x in range(15, 42, 7)]; l([(8, 15), (44, 15)], OAK[5]); l([(43, 18), (54, 13)], OAK[2], 2)
    for i in range(12): x = 12 + (i * 11) % 30; y = 13 - (i % 3) * 3; o(x, y, 3.4, 3, ink); o(x, y, 2.6, 2.4, pick(['f0762f', 'e2503c', 'ffd24d', '82ba5a'])); b(x - 1, y - 2, 1, 1, 'fff2c0')
    for x in (16, 36): o(x, 29, 7, 7, OAK[0]); o(x, 29, 5.6, 5.6, OAK[4]); o(x, 29, 4, 4, OAK[1]); l([(x - 5, 29), (x + 5, 29)], OAK[4]); l([(x, 24), (x, 34)], OAK[4]); o(x, 29, 1.4, 1.4, 'e8c46c')
    keep('handcart', 28, 36)


def gazebo():
    """The bandstand by the pond."""
    begin(112, 116); g = 108; shade(56, g, 50, 6)
    for i, (w, co) in enumerate(((50, ROCK[1]), (48, ROCK[3]), (45, ROCK[2]), (43, ROCK[4]))): o(56, g - 7 - i * 2, w, 11 - i * .6, co)
    floor = g - 14; o(56, floor, 41, 9, OAK[2]); o(56, floor - 1, 40, 8, OAK[4]); [l([(20 + i * 8, floor - 6), (20 + i * 8, floor + 5)], OAK[3]) for i in range(10)]
    posts = ((19, 0), (38, -7), (74, -7), (93, 0))
    for x, dy in posts[1:3]: b(x - 1, 46, 4, floor + dy - 46, 'b8a48c'); b(x - 1, 46, 1, floor + dy - 46, 'fff4dc')
    for x0, x1 in ((21, 38), (76, 92)): [b(x, floor - 13, 2, 11, 'f2e6cf') for x in range(x0, x1, 4)]; b(x0, floor - 15, x1 - x0, 2, 'fffaf0')
    lantern(56, 58); lamp(56, 60, 46)
    for x, dy in (posts[0], posts[3]): b(x - 2, 44, 6, floor + 3 - 44, '8a7464'); b(x - 1, 44, 4, floor + 2 - 44, 'f2e6cf'); b(x - 1, 44, 1, floor + 2 - 44, 'ffffff')
    for x in (19, 93): [bloom(pick(['tulip', 'daisy', 'lily']), x + a, floor + 8) for a in (-4, 0, 4)]
    top = (56, 6)
    for i, (a, z) in enumerate(((4, 24), (24, 45), (45, 67), (67, 88), (88, 108))):
        low = lambda x: 44 + 5 * (1 - ((x - 56) / 52) ** 2); co = SHINGLE['teal'][(4, 4, 3, 2, 2)[i]]; poly([top, (a, low(a)), ((a + z) / 2, low((a + z) / 2) + 1), (z, low(z))], co)
        for r in range(1, 7): t = r / 7; l([(top[0] + (a - top[0]) * t, top[1] + (low(a) - top[1]) * t), (top[0] + (z - top[0]) * t, top[1] + (low(z) - top[1]) * t + 1)], SHINGLE['teal'][max(0, (3, 3, 2, 1, 1)[i] - 0)])
        l([top, (a, low(a))], SHINGLE['teal'][5 if i < 3 else 1])
    for x in range(5, 107, 9): y = 44 + 5 * (1 - ((x - 56) / 52) ** 2); poly([(x, y), (x + 8, y), (x + 4, y + 6)], pick(['ff9db0', 'ffd24d', 'fff4dc', '8fd3d8']))
    b(54, 0, 4, 8, 'c9973c'); o(56, 3, 3, 3, 'ffd24d'); b(55, 1, 1, 1, 'fffbe0'); keep('gazebo', 56, g)


def ducks():
    for n, turn in enumerate((0, 1)):
        begin(26, 18); body = 'fff6e4'; o(13, 11, 9, 5, '6a5a58'); o(12, 10, 9, 4.6, body); o(10, 11, 6, 3, 'd8c8b8'); poly([(3, 9), (0, 5), (7, 7)], body); o(20, 6 + turn, 4, 4, body); b(21, 5 + turn, 1, 2, ink); b(23, 7 + turn, 3, 2, 'f0902f'); b(4, 14, 18, 1, '8fd8d8'); b(8, 16, 12, 1, '5fb8c0'); keep(f'duck-{n}', 13, 15)


def hours():
    """The folding boards beside the shop doors."""
    for name, word, face, co in (('hours_open', 'OPEN', '2f5a3c', 'fff4c8'), ('hours_closed', 'CLOSED', '6a2430', 'ffe0c8')):
        w = max(26, text_width(word, small=True) + 9); begin(w + 8, 34); m = (w + 8) // 2; shade(m, 31, w // 2 + 1, 3); x = m - w // 2
        for a in (x + 1, x + w - 4): b(a, 8, 4, 23, OAK[0]); b(a + 1, 8, 2, 22, OAK[3])
        b(x - 1, 3, w + 2, 20, OAK[0]); b(x, 4, w, 18, OAK[4]); b(x, 4, w, 1, OAK[6] if len(OAK) > 6 else OAK[5]); b(x, 21, w, 1, OAK[2]); b(x + 2, 6, w - 4, 14, dark(face, .6)); b(x + 3, 7, w - 6, 12, face)
        text(m - text_width(word, small=True) // 2, 10, word, co, small=True); b(x + 5, 17, w - 10, 1, light(face, .3)); keep(name, m, 31)


def make_homes():
    homes(); vegetables('vegbed0', ('cabbage', 'carrot')); vegetables('vegbed1', ('tomato', 'pumpkin'))
    laundry(0, [('shirt', '5d8fba'), ('sheet', 'fff4e2'), ('trousers', '8c5a3c'), ('sock', 'e2503c')]); laundry(1, [('sheet', 'ffc8d2'), ('shirt', '82ba5a'), ('sock', 'ffd24d'), ('shirt', 'f4ead8')])
    picket(); mailbox(); handcart(); gazebo(); ducks(); hours()
