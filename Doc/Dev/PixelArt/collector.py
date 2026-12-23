"""Ah Pae, the money lender, when a debt is overdue: sleeves rolled up and a sledgehammer over the shoulder. Built like the raid
bosses, so he walks, shouts, winds up and strikes. Also the bill he nails to the wall."""
from kit import *
from clay import *
from creatures import SNOW, INK
from monsters import GOLD, STEEL, WOOD, BONE, LEATHER, brute, look, alive
import kit

SKIN = ['5a2a2a', '94523e', 'cf8a62', 'f2bd8c', 'ffdcb2', 'fff2d8']; ROBE = ['24081a', '4a1222', '741c2a', '9c2f34', 'c24c44', 'ea8464']; SASH = ['3a1a0c', '7a4210', 'bc7a1c', 'eab03a', 'ffdc78', 'fff6c4']; IRON = ['14182a', '2c3448', '4c5870', '76869a', 'aab8c2', 'e8f0f0']


def make_collector():
    fold = lambda x, v: .8 * math.sin(x * .5 + v * .06)

    def robe(c, X, Y, s, L, pose):
        L(2, tex=fold).slab(ROBE, [(X(-10.4), Y(27)), (X(10), Y(27)), (X(10.8), Y(14)), (X(12.4), Y(5.6)), (X(6), Y(4)), (X(1), Y(6)), (X(-5), Y(3.6)), (X(-12.4), Y(5)), (X(-11), Y(14))], rise=5.4 * s)
        L(6, tex=fold).slab(SASH, [(X(1.6), Y(25)), (X(4), Y(25)), (X(4.6), Y(5)), (X(1.4), Y(5.6))], rise=1.4 * s)             # the front edge
        L(8).limb(SASH, (X(-11), Y(12.4), 1.5 * s), (X(0), Y(11), 1.6 * s), (X(11), Y(12.4), 1.5 * s)); L(10).ball(GOLD, X(2.6), Y(11.2), 2.3 * s, 2 * s); c.mark(round(X(2)), round(Y(11.8)), '5a2410', round(1.2 * s), round(1.2 * s))
        for a, z in ((-10.4, 18), (9.6, 1)):                                                                                    # sleeves rolled to the elbow
            q = L(z, tex=fold); q.ball(ROBE, X(a), Y(23), 5.4 * s, 4.8 * s); q.limb(SASH, (X(a - 4.4), Y(20), 1 * s), (X(a), Y(18.9), 1.1 * s), (X(a + 4.4), Y(20), 1 * s), z=2.6 * s)
        k = L(15); k.slab(WOOD, [(X(-10), Y(10.4)), (X(-3.4), Y(10)), (X(-3.8), Y(4.6)), (X(-10.6), Y(5)),], rise=1.4 * s)       # the abacus at his belt
        for i in range(3):
            for j in range(2): c.mark(round(X(-9.4 + i * 2)), round(Y(9 - j * 2.2)), ('f8c03c', 'c03428')[(i + j) % 2], round(1.1 * s), round(1.2 * s))

    def face(c, X, Y, s, L, pose, ha, he, H):
        H.ball(SKIN, X(ha + 1.4), Y(he - 2.6), 7.6 * s, 5.6 * s); [L(z).ball(SKIN, X(ha + a), Y(he - .6), 2.2 * s, 2.8 * s) for a, z in ((-8.4, 15), (9, 6))]
        cap = L(17, tex=lambda x, v: .5 if int(x) % 9 == 0 else 0); cap.ball(ROBE, X(ha), Y(he + 5.6), 9.2 * s, 5.8 * s); L(20).limb(GOLD, (X(ha - 8.8), Y(he + 3.6), 1.3 * s), (X(ha), Y(he + 2.8), 1.5 * s), (X(ha + 8.8), Y(he + 3.6), 1.3 * s)); L(22).ball(GOLD, X(ha + .4), Y(he + 11.4), 1.7 * s, 1.7 * s)
        look(c, X(ha - 2.6), Y(he + .6), pose, s, 'f8f0d8'); look(c, X(ha + 5), Y(he + .6), pose, s, 'f8f0d8', True)
        drop = 1.6 if pose in ('ready', 'strike', 'roar') else .8                                                                # white brows that meet when he is angry
        L(26, tex=fur(.6, 10)).limb(SNOW, (X(ha - 5.4), Y(he + 3.4), 1.3 * s), (X(ha + .6), Y(he + 2.6 - drop), 1.2 * s)); L(26, tex=fur(.6, 170)).limb(SNOW, (X(ha + 3.6), Y(he + 2.6 - drop), 1.2 * s), (X(ha + 8.2), Y(he + 3.2), 1.1 * s))
        L(27).ball(SKIN, X(ha + 2.6), Y(he - 1.4), 2.3 * s, 1.9 * s); shout = pose in ('roar', 'strike')
        if shout: c.mark(round(X(ha - .6)), round(Y(he - 4.2)), '3a101c', round(6.4 * s), round(4.2 * s)); c.mark(round(X(ha + .6)), round(Y(he - 6.2)), 'd0506a', round(4 * s), round(1.6 * s)); c.mark(round(X(ha - .2)), round(Y(he - 4.2)), 'fff6dc', round(5.6 * s), max(1, round(.9 * s)))
        m = L(28, tex=fur(1, 96, 5, 1.5)); wide = 1.5 if shout else 0                                                             # moustache, and a beard down to the belt
        m.limb(SNOW, (X(ha + 2.2), Y(he - 3), 1.4 * s), (X(ha - 3.4 - wide), Y(he - 4.4), 1.3 * s), (X(ha - 6.6 - wide), Y(he - 7.4), .6 * s)); m.limb(SNOW, (X(ha + 3.2), Y(he - 3), 1.4 * s), (X(ha + 7.6 + wide * .6), Y(he - 4.4), 1.2 * s), (X(ha + 9.6 + wide), Y(he - 7.2), .6 * s))
        sway = {'2': -1.4, '3': 1.4, 'roar': 3, 'ready': -2.6, 'strike': 5}.get(pose, 0); g = L(23, tex=fur(1, 94, 6, 1.5)); low = -6.4 if not shout else -9
        g.limb(SNOW, (X(ha - 4.6), Y(he + low), 3 * s), (X(ha - 2.4 + sway * .4), Y(he + low - 6), 3.4 * s), (X(ha + .6 + sway), Y(he + low - 13), 1 * s)); g.limb(SNOW, (X(ha + 6), Y(he + low), 3 * s), (X(ha + 4.4 + sway * .4), Y(he + low - 6), 3.4 * s), (X(ha + 1.6 + sway), Y(he + low - 15), .9 * s)); g.ball(SNOW, X(ha + 1), Y(he + low - 1.4), 5.4 * s, 3 * s)

    def hammer(c, x, y, s, L, a):
        c0 = c.turn; base = c0(x, y); t = Turn(); t.angle, t.px, t.py = math.radians(a + 8) + c0.angle, *base; c.turn = t; x, y = base
        L(3, tex=fur(.8, 88, 7, 1.8)).limb(WOOD, (x, y + 9 * s, 1.3 * s), (x, y - 22 * s, 1.4 * s)); [L(5).limb(LEATHER, (x - 1.3 * s, y + (e + .6) * s, .8 * s), (x + 1.3 * s, y + e * s, .8 * s)) for e in (3, 5, 7)]
        q = L(8, tex=fur(.35, 20, 6, 3)); q.slab(IRON, [(x - 9.4 * s, y - 29 * s), (x + 9.4 * s, y - 29 * s), (x + 10 * s, y - 18.4 * s), (x - 10 * s, y - 18.4 * s)], rise=4.6 * s); [L(11).limb(GOLD, (x + d * 8.6 * s, y - 28.6 * s, 1.2 * s), (x + d * 9 * s, y - 18.8 * s, 1.2 * s), z=2 * s) for d in (-1, 1)]
        L(14).ball(GOLD, x, y - 23.6 * s, 3.4 * s, 3.4 * s); c.mark(round(c0(x, y)[0]) if False else round(x), round(y - 25 * s), '9a5414', max(1, round(.9 * s)), max(2, round(3 * s))); c.turn = c0
    brute('ape_wreck', 1.55, SKIN, (1.2, 30.4, 8.6, 7.6), (9.4, 8.8, 17.6), 7, 2.9, robe, face, hammer, tex=fur(.12, 30, 7, 4), boots=['120a12', '241420', '3c2430', '5a3a44', '80565c', 'b08a88'])

    begin(20, 26)                                                                                                                # the bill, nailed on
    b(2, 3, 16, 21, '6a4a34'); b(1, 2, 16, 21, 'f2e2b8'); b(1, 2, 16, 1, 'fff8dc'); b(15, 4, 2, 19, 'd2b482'); b(1, 21, 16, 2, 'd2b482'); poly([(17, 23), (12, 23), (17, 18)], 'b08a58')
    b(3, 5, 11, 4, 'b8302c'); [b(4 + i * 2, 6, 1, 2, 'ffe8c8') for i in range(5)]; [b(3, y, w, 1, '6a4a3a') for y, w in ((11, 10), (13, 8), (15, 11))]; o(12, 18, 2.6, 2.6, 'b8302c'); o(12, 18, 1, 1, 'f2e2b8'); b(8, 0, 3, 3, '3a4256'); b(8, 0, 2, 1, 'c2ccd6'); keep('ape_bill', 9, 38)      # hangs a little over a unit above the point it belongs to, so it sorts with the wall
