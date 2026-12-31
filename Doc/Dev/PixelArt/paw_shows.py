"""What the cats of Pawprint Harbor play with in the evening on the plaza of the fish: balls to walk on, a hoop, things to throw, two jars and a puff of sugar,
and the sheet of the shadow play with its puppets. Pawprint/PawShow.cs moves them.

    python3 paw_shows.py [out.png]     a look at them
"""
import math, random, sys
import kit
from paw_sweets import *
from paw_cakes import plain, staves
from paw_sweets import LINE, CREAM, PINKC, MINT, CHOCO, CARAMEL, CUSTARD, BERRY, SKY, LEMON

ROLL, R, STAGE = 6, 13, 30                                                        # pictures until a ball looks the same again; half its height


def balls():
    """A lolly as large as a cat. It has six stripes of two colours, so a third of a turn is enough."""
    for n, (one, two) in enumerate(((PINKC, CREAM), (MINT, LEMON))):
        for f in range(ROLL):
            begin(2 * R + 4, 2 * R + 4); m = R + 2; o(m, m, R + 1, R + 1, LINE)
            for j in range(-R, R + 1):
                for i in range(-R, R + 1):
                    r = math.hypot(i, j)
                    if r > R: continue
                    a = (math.atan2(j, i) + r * .11 - f / ROLL * math.tau / 3) / math.tau * 6 % 6; dot(m + i, m + j, (one, two)[int(a) % 2], 2.2 + 3.2 * lit_(i / R, j / R, math.sqrt(max(0, 1 - (r / R) ** 2))) - (1.2 if a % 1 < .10 else 0))
            o(m - 5, m - 6, 2.4, 1.8, 'ffffff'); keep(f'pw_show_ball{n}-{f}', m, 2 * R + 3)


def hoop():
    """A ring of icing on a stick of rock. One jumps through it, so there is one half to go behind and one to go before."""
    for n in (0, 1):
        begin(44, 82); m, y, g = 22, 34, 78
        if n == 0: cane(m, y + 27, m, g, 4, BERRY); turned(m, g - 5, g + 1, lambda q: 11, staves(MINT, 10, CREAM))
        for t in range(0, 720):
            a = t / 720 * math.tau
            if (math.cos(a) > 0) != (n == 1): continue
            x0, y0 = m + math.cos(a) * 13, y + math.sin(a) * 27; o(x0, y0, 4, 4, LINE)
        for t in range(0, 720):
            a = t / 720 * math.tau
            if (math.cos(a) > 0) != (n == 1): continue
            x0, y0 = m + math.cos(a) * 13, y + math.sin(a) * 27; ramp = (PINKC, CREAM)[int(t / 720 * 20) % 2]
            for j in range(-3, 4):
                for i in range(-3, 4):
                    if i * i + j * j < 9.6: dot(x0 + i, y0 + j, ramp, 4.2 - i * .42 - j * .45)
        for q in range(12):
            a = q / 12 * math.tau + .1
            if (math.cos(a) > 0) == (n == 1): b(round(m + math.cos(a) * 13) - 1, round(y + math.sin(a) * 27) - 1, 2, 2, SPRINKLE[q % 6])
        if n == 1: lamp(m, y, 44)
        keep(f'pw_show_hoop{n}', m, g)


def thrown():
    """A fish of biscuit, a macaron, a cake and a star."""
    begin(20, 14); poly([(6, 7), (0, 2), (1, 7), (0, 12)], LINE); o(11, 7, 7.4, 5, LINE); poly([(6, 7), (2, 4), (3, 7), (2, 10)], CARAMEL[3]); [dot(11 + i, 7 + j, CARAMEL, 4.6 - i * .1 - j * .4 - (1.4 if i % 4 == 0 and abs(j) < 3 and i < 2 else 0)) for j in range(-4, 5) for i in range(-6, 7) if (i / 6.4) ** 2 + (j / 4.1) ** 2 < 1]; b(14, 5, 2, 2, LINE); keep('pw_show_toss0', 10, 7)
    begin(16, 14); o(8, 7, 7, 6, LINE); [dot(8 + i, 7 + j, CREAM if abs(j) < 2 else LILAC, 4.6 - i * .14 - j * .22 - (1.6 if j == 2 else 0)) for j in range(-5, 6) for i in range(-6, 7) if (i / 6.2) ** 2 + (j / 5.2) ** 2 < 1]; b(5, 3, 2, 1, 'ffffff'); keep('pw_show_toss1', 8, 7)
    begin(16, 18); poly([(2, 8), (13, 8), (11, 16), (4, 16)], LINE); [b(3 + i + (q >= 5), 8 + q, 1, 1, MINT[4 if i % 3 else 2]) for q in range(8) for i in range(0, 10 - 2 * (q >= 5))]; ball(8, 7, 5.4, PINKC, 4); ball(8, 3, 2, BERRY); keep('pw_show_toss2', 8, 9)
    begin(16, 16); pts = lambda r, k: [(8 + math.sin(q * math.pi / 5) * (r if q % 2 == 0 else r * k), 8 - math.cos(q * math.pi / 5) * (r if q % 2 == 0 else r * k)) for q in range(10)]; poly(pts(7.6, .56), LINE); poly(pts(6, .56), LEMON[4]); poly(pts(3.4, .56), LEMON[5]); b(6, 7, 1, 2, LINE); b(9, 7, 1, 2, LINE); keep('pw_show_toss3', 8, 8)


def jars():
    """Two jars with a cat's face on them, of the kind one keeps biscuits in. What goes into the one comes out of the other."""
    for n, (body, trim) in enumerate(((SKY, PINKC), (PINKC, SKY))):
        begin(56, 58); m = 28; g = 54; half = lambda y: 18.5 + 5.5 * math.sin(min(1, max(0, (y - 12) / 36)) * math.pi) - (3 if y > g - 4 else 0)
        o(m, 12, 20, 5.4, LINE); [dot(m + i, 12 + j, CHOCO, .6 + (j + 4) * .16) for j in range(-4, 5) for i in range(-18, 19) if (i / 18.4) ** 2 + (j / 4.4) ** 2 < 1]
        turned(m, 13, g, half, plain(body, 0)); turned(m, 12, 17, lambda y: 20, staves(trim, 16, CREAM)); turned(m, 42, 47, lambda y: half(y) + .6, staves(CREAM, 18, trim)); turned(m, g - 3, g + 1, lambda y: 17, plain(MOON, 0))
        for s in (-1, 1): soft_ear(m + s * 21, 17, 9, 11, body, s, trim, thick=2); o(m + s * 8, 28, 2.2, 3, LINE); b(m + s * 8 - 1, 26, 1, 1, 'ffffff'); o(m + s * 13, 33, 2.6, 1.6, 'f8b0bc')
        nose(m, 32, .8); [kit.d.arc((m + a * 4 - 4, 33, m + a * 4 + 4, 39), 20, 160, fill='#' + LINE) for a in (-1, 1)]; outline(); keep(f'pw_show_jar{n}', m, g + 1)


def puff():
    """Sugar in the air, with a few stars in it."""
    r = random.Random(8); lumps = [(r.uniform(-1, 1), r.uniform(-1, .7), r.uniform(.5, 1)) for _ in range(20)] + [(0, 0, 1), (.2, -.3, .9), (-.3, .1, .9)]
    for f in range(5):
        begin(64, 60); m = 32; k = (.35, .7, .95, 1.1, 1.2)[f]; thin = (0, 0, .15, .45, .72)[f]; soft = (PINKC, CREAM, LILAC)
        for i, (x, y, s) in enumerate(lumps):
            q = s * 10 * (.6 + k * .5) * (1 - thin * .7)
            if q > 1.5: ball(m + x * 22 * k, m + y * 18 * k - f * 1.5, q, soft[i % 3], more=.5, line=False)
        for i in range(9): a = i / 9 * math.tau + f * .3; x, y = m + math.cos(a) * 29 * min(1, k), m + math.sin(a) * 25 * min(1, k); c_ = SPRINKLE[i % 6]; b(x, y, 2, 2, c_); f < 4 and (b(x - 1, y, 4, 1, c_), b(x, y - 1, 1, 4, c_))
        keep(f'pw_show_puff-{f}', m, m + 14)


SHEET = (132, 76)
def sheet():
    """The cloth of the shadow play between two sticks of rock, with a lamp behind it."""
    w, h = SHEET; begin(w + 24, h + 36); m = (w + 24) // 2; top, g = 26, 26 + h; pale = ['a8683c', 'cc8c4c', 'e8b468', 'f8d48c', 'fee8b0', 'fff6d8', 'ffffff']
    b(m - w // 2 - 1, top - 1, w + 2, h + 2, LINE)
    for y in range(top, g):
        for x in range(m - w // 2, m + w // 2):
            u, v = (x + .5 - m) / (w / 2), (y - top - h * .45) / (h * .6); fold = .35 * math.sin((x - m) * .19 + math.sin(y * .05)) + .2 * math.sin(x * .07); dot(x, y, pale, 5.6 - 2.3 * min(1.4, math.hypot(u, v)) ** 1.7 + fold * .7 + (BAYER4[y & 3][x & 3] / 16 - .47) * .8 - (1.6 if y > g - 4 else 0))
    for s in (-1, 1): cane(m + s * (w // 2 + 3), top - 6, m + s * (w // 2 + 3), g + 5, 5, BERRY); ball(m + s * (w // 2 + 3), top - 9, 5, LEMON)
    b(m - w // 2 - 2, top - 4, w + 4, 6, LINE); [b(x, top - 3, 1, 4, (PINKC if (x - y_) // 5 % 2 else CREAM)[4]) for y_ in (0,) for x in range(m - w // 2 - 1, m + w // 2 + 1)]
    for i in range(11):                                                             # a row of scallops hangs over the top
        x = m - w // 2 + 6 + i * 12; [b(x - q, top + 1 + j, 2 * q + 1, 1, (MINT, PINKC, LILAC)[i % 3][5 if j < 2 else 4 if j < 5 else 3]) for j, q in enumerate((6, 6, 6, 5, 4, 3, 1))]
    print_(m, 13, 3.2, PINKC[3]); outline(); lamp(m, top + h * .45, 78); lamp(m - 40, top + h * .5, 44); lamp(m + 40, top + h * .5, 44); keep('pw_show_sheet', m, g + 2)


def puppets():
    """Cut from card: a moon with its stick, a boat, a fish and three waves. The game darkens the cats that play with them."""
    ink = '3c1c40'; pale = '6a3a58'
    def stick(x, y, long): b(x, y, 1, long, pale)
    begin(3, 24); stick(1, 0, 24); keep('pw_show_stick', 1, 24)
    begin(30, 30); [b(x, y, 1, 1, ink) for x in range(30) for y in range(28) if (x - 14) ** 2 + (y - 14) ** 2 <= 150 and (x - 19) ** 2 + (y - 10) ** 2 > 88]; b(6, 15, 2, 1, 'f8d48c'); keep('pw_show_moon', 14, 14)
    begin(48, 40); poly([(3, 25), (45, 25), (37, 35), (11, 35)], ink); b(23, 4, 2, 21, ink); poly([(26, 5), (41, 21), (26, 21)], ink); poly([(21, 8), (10, 21), (21, 21)], ink); poly([(3, 25), (1, 19), (8, 25)], ink); poly([(45, 25), (47, 17), (39, 25)], ink); keep('pw_show_boat', 24, 34)
    begin(26, 20); o(15, 8, 9, 5.6, ink); poly([(8, 8), (0, 2), (2, 8), (0, 14)], ink); b(19, 6, 2, 2, 'f8d48c'); keep('pw_show_fish', 13, 8)
    begin(134, 16); [b(x, 6 + round(3.4 * math.sin(x * .19) + 1.4 * math.sin(x * .41)), 1, 16, ink) for x in range(1, 133)]; keep('pw_show_waves', 67, 15)


def everything(): balls(); hoop(); thrown(); jars(); puff(); sheet(); puppets()


if __name__ == '__main__':
    from paw_houses import look
    everything(); look(sys.argv[1] if len(sys.argv) > 1 else 'paw_shows.png', sys.argv[2:])
