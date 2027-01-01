"""Ah Pae for two pictures: the same model as in his letter (Doc/Dev/PixelArt/letter.py: face, beard, cap, robe), posed anew. Once he has hit the wrong
house and his own hammer hangs in the air, once he has made a trade of it.
"""
import math
import studio
studio.forge_ready()
import couple, heroes, kit, letter
from clay import noise
from couple import Body, Brush, GOLD, Head, curve, hand
from forge import Fine, hide
from heroes import DAY, OX, OY, arm, cap, fist, neck, trunk
from leaves import ramp

INKY = '1a0c1c'; letter.MOODS['shock'] = (2.6, -1.2, -7.4); letter.MOODS['proud'] = (.8, .6, -3.4)


def put(x, y, rows, ink):
    px = kit.im.load(); W, H = kit.im.size
    for j, row in enumerate(rows):
        for i, k in enumerate(row):
            if k != '.' and 0 <= x + i < W and 0 <= y + j < H: px[x + i, y + j] = tuple(bytes.fromhex(ink[k])) + (255,)


def bust(mood, K=.5, arms=None, face=None, nod=0, roll=-1, turn=None):
    """The whole man without his eyes and his mouth; face(h, brush, k) paints those."""
    f = Fine(couple.SW, couple.SH, K); g = Body(f, OX, OY); q = letter.look(); arms(f, g, q); f.pose(0, 0, 0)
    h = Head(f, OX, OY, couple.TURN if turn is None else turn, nod, roll, eyes=1, smile=0); h.skin = q.skin; was, couple.hair = couple.hair, lambda *_: None
    try: neck(f, q, h); on = couple.head(f, q, h, garland=False)
    finally: couple.hair = was
    letter.whiskers(h, 1 if mood == 'shock' else .6); letter.topping(h, mood); f.fire(DAY); couple.swept_clean(f); face(h, Brush(h, on), K); return kit.im


def robe(f, g, q):
    """What his letter's dress() does before the arms: the robe, the sash and the clasps."""
    was = letter.arm, letter.fist, letter.hand
    class Nothing:                                                            # the arms and what they hold are made here instead
        def __getattr__(s, _): return lambda *a, **k: s
    class Half:
        def __init__(s): s.n = 0
        def g(s, z, **k): s.n += 1; return g.g(z, **k) if s.n <= 12 else Nothing()
    letter.arm = letter.fist = letter.hand = lambda *a, **k: None
    try: letter.dress(f, Half(), q, 'sweet')
    finally: letter.arm, letter.fist, letter.hand = was


def hammer(K=.5, metal=None, bands=None, lean=-64, size=1.0, wood=None):
    """His hammer alone, as in the letter, the middle of its head in the middle of the picture."""
    metal, bands, wood = metal or letter.IRON, bands or GOLD, wood or letter.WOOD_; f = Fine(190, 190, K); g = Body(f, 0, 0); a = math.radians(lean); u, v = math.cos(a), math.sin(a); X, Y = 95, 95; p = lambda t, s_: (X + (u * t - v * s_) * size, Y + (v * t + u * s_) * size)
    g.g(0, tex=hide(.5, 4, 14), flat=.9).limb(wood, (*p(-74, 0), 4.2 * size), (*p(-30, 0), 3.8 * size), (*p(0, 0), 3.6 * size)); g.g(4, gloss=.7).limb(bands, (*p(-68, 0), 4.9 * size), (*p(-74, 0), 5.2 * size))
    g.g(8, gloss=.6, flat=.75, soft=2, tex=hide(.4, 5, 7)).slab(metal, [p(-14, -25), p(-14, 25), p(17, 25), p(17, -25)], rise=8 * size, wide=12 * size); [g.g(15, gloss=1, flat=.7).limb(bands, (*p(-14, s_), 2.4 * size), (*p(17, s_), 2.4 * size)) for s_ in (-19, 19)]
    g.g(18, gloss=1).ball(bands, *p(2, 0), 6.0 * size); g.g(22, gloss=.5).ball([bands[i] for i in (0, 1, 2, 2, 3, 3)], *p(2, 0), 3 * size); f.fire(DAY); return kit.im


def shocked(K=.5):
    def arms(f, g, q):
        robe(f, g, q)
        for a, w, x, y, n, t in (((57, 122), (45, 112), 45, 99, -72, -1), ((107, 121), (122, 109), 122, 96, -106, 1)): arm(g, letter.ROBE, a, w, 26, up=(19, 18), r=(12, 10, 8)); g.g(34, gloss=.4).limb(letter.SASH, (w[0] - 7, w[1] - 3, 2.2), (w[0] + 7, w[1] - 3, 2.2)); hand(g, q.skin, x, y, n, z=44, spread=.9, thumb=t, size=1.22)
    def face(h, b_, k):
        for s, rows in ((-1, ('..KKKK..', '.KwwwwK.', 'KwwwwwwK', 'KwwPPwwK', 'KwwPpwwK', 'KwwwwwwK', '.KwwwwK.', '..ssss..')), (1, ('..KKK..', '.KwwwK.', 'KwwwwwK', 'KwPPwwK', 'KwPpwwK', 'KwwwwwK', '.KwwwK.', '..sss..'))):
            x, y = b_.points([(21 * s, 7.4)])[0]; put(round(x) - 4 + (s > 0), round(y) - 4, rows, dict(K='3a1a24', w='ffffff', P=INKY, p='5c3a30', s='c4705c'))
        x, y = b_.points([(1, 23.6)], 31.4)[0]; put(round(x) - 4, round(y) - 2, ('..KKKK..', '.KdddgK.', 'KddddddK', 'KddddddK', 'KdrrrrdK', '.KrrrrK.', '..KKKK..'), dict(K='5a1a24', d='2c0814', g='ffc83c', r='d04e58'))
        x, y = b_.points([(-38, -8)], 33)[0]; put(round(x) - 1, round(y) - 3, ('.w.', '.b.', 'wbb', 'bbB', '.B.'), dict(w='ffffff', b='9ce4f4', B='4aa4cc'))
    return bust('shock', K, arms, face, nod=-3, roll=-5)


def proud(K=.5):
    metal = ramp('4a1c08 8a4c10 cc8418 f4b82c ffe070 fffbd0')
    def arms(f, g, q):
        robe(f, g, q); g.g(18, tex=hide(.5, 4, 14), flat=.9).limb(letter.WOOD_, (84, 186, 3.8), (115, 112, 3.6), (136, 54, 3.6)); a = math.radians(-70); u, v = math.cos(a), math.sin(a); p = lambda t, s_: (136 + u * t - v * s_, 52 + v * t + u * s_)
        g.g(24, gloss=1, flat=.75, soft=2).slab(metal, [p(-14, -26), p(-14, 26), p(18, 26), p(18, -26)], rise=8, wide=12); [g.g(31, gloss=1, flat=.7).limb(letter.ROBE, (*p(-14, s_), 2.5), (*p(18, s_), 2.5)) for s_ in (-19, 19)]; g.g(34, gloss=1).ball(letter.ROBE, *p(2, 0), 6.0); g.g(38, gloss=1.3).ball(letter.JADE, *p(2, 0), 3.4)
        arm(g, letter.ROBE, (106, 118), (112, 124), 24, up=(16, 15), r=(11, 9, 7)); g.g(30, gloss=.4).limb(letter.SASH, (105, 116, 2.4), (117, 128, 2.4)); fist(g, q.skin, 110, 126, 50, -68, 1.1)
        arm(g, letter.ROBE, (58, 120), (74, 150), 20, up=(25, 24), r=(12, 10, 8)); g.g(36, gloss=.4).limb(letter.SASH, (68, 144, 2.2), (72, 155, 2.2)); fist(g, q.skin, 80, 150, 40, 0, 1.0)
    def face(h, b_, k):
        x0, y0 = b_.points([(-21, 8.4)])[0]; x1, y1 = b_.points([(21, 8.4)])[0]; y = round((y0 + y1) / 2) - 3; a, e = round(x0) - 5, round(x1) + 4
        near = ('KKKKKKKKKKK', 'KBBwwBBBBBK', 'KBwwBBBBBBK', 'KBBBBBBBsBK', '.KBBBBBsBK.', '..KKKKKKK..'); far = ('KKKKKKKKKK', 'KBBwwBBBBK', 'KBwwBBBBBK', 'KBBBBBBsBK', '.KBBBBsBK.', '..KKKKKK..'); ink = dict(K='0c0814', B='1e1a2e', w='a4b8e8', s='3e3a5c')
        put(a, y, near, ink); put(e - 9 + 1, y, far, ink); [put(i, y + 1, ('K',), ink) for i in range(a + 11, e - 8)]; [put(a - i, y, ('K',), ink) for i in range(1, 5)]; [put(e + i, y, ('K',), ink) for i in range(1, 3)]
        x, y = b_.points([(1, 23.0)], 31.4)[0]; put(round(x) - 5, round(y) - 1, ('KKKKKKKKKK', '.wwwwwgww.', '.KKwwwwKK.', '..KrrrrK..', '...KKKK...'), dict(K='4a1420', w='fff8e8', g='ffc83c', r='d04e58'))
    return bust('proud', K, arms, face, nod=-4, roll=2)


if __name__ == '__main__':
    import sys
    from PIL import Image
    L = [shocked(), proud(), proud(.45), hammer()]; o = Image.new('RGB', (sum(i.width for i in L) * 5, max(i.height for i in L) * 5), (92, 104, 112)); x = 0
    for i in L: i = i.resize((i.width * 5, i.height * 5), 0); o.paste(i, (x, 0), i); x += i.width
    o.save(sys.argv[1]); print(o.size)
