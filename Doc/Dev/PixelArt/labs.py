"""What the builder sells and nobody had painted yet: the three houses of learning (a glasshouse that brews fertiliser, the heroes' registry and a
smelter that burns without smoke), the livestock pen as it is sold, and a plot of tilled earth. Joinery and stone come from tudor.py.

They live on the Extras sheet because World.png is full; extras.py calls make_labs()."""
import math, random
from kit import *
from clay import noise
from buildings import icon, medallion
from tudor import *
import barnyard, creatures, kit, ruin

PANE = ['16343c', '265058', '40787a', '6ca8a0', 'a6d8c8', 'e6fbf0']
LEAF = ['12301c', '1f4a26', '33702f', '56963c', '8cc452', 'd0ee8c']
BREW = ['0c3a26', '14603a', '26944e', '4ccc62', '9cf27c', 'e8ffc4']
COPPER = ['34120c', '682816', '9a4824', 'c87038', 'eea45e', 'ffe0b0']
MOLTEN = ['6a140c', 'b4300f', 'ee6a18', 'ffa62e', 'ffdc6a', 'fffbd0']


def panes(w, h, dim=0.0, seed=0, grown=.5, step=9):
    """Clear glass in oak ribs with green things growing up behind it."""
    def at(a, e):
        rib = a % step
        if rib < 1.6 or e % 13 < 1.2: return tone(OAK, 3.4 - dim - (rib >= .8 and rib < 1.6) * 1.6)
        top = h * (1 - grown) + (noise(a * .16, 1.7, seed) - .5) * h * .55
        if e > top:
            k = 1.1 + noise(a * .55, e * .55, seed + 3) * 3.6 - (e - top) / h * .8 - dim * .7
            return tone(['4c1434', '86244c', 'c44a68', 'ee8a8e', 'ffc8b4', 'ffffff'], 3.4) if noise(a * .9, e * .9, seed + 9) > .84 else tone(LEAF, k)
        k = 3.1 - e / h * .9 - dim + (noise(a * .12, e * .12, seed) - .5) * 1.1
        return tone(PANE, k + 1.5 if (a + e * .7) % 27 < 3.5 else k)
    return at


def brew(x, y, w, h, line=.32):
    """A copper-bound jar of glowing fertiliser; x is its middle, y its foot."""
    a, t = round(x - w / 2), round(y - h); r = 4
    b(a - 1, t + r, w + 2, h - r, OAK[0]); o(x - .5, t + r, w / 2 + 1, r + 2, OAK[0]); px = kit.im.load()
    for j in range(h - 1):
        for i in range(w):
            u = (i + .5) / w * 2 - 1
            if j < r and u * u + ((j - r) / (r + 1)) ** 2 > 1: continue
            k = 3.4 - 1.5 * u * u - .9 * u + (noise(i * .5, j * .3, 4) - .5) * .7; full = j > h * line
            if j - 1 < h * line <= j: k = 5
            px[a + i, t + j] = tone(BREW if full else PANE, 5 if i == 2 and 5 < j < h - 6 else k)
    for q in range(5): b(a + 2 + (q * 7) % (w - 5), round(t + h * line + 4 + (q * 11) % max(1, round(h * (1 - line)) - 8)), 2, 2, BREW[5])
    for y_ in (t + round(h * .58), y - 5): b(a - 1, y_, w + 2, 4, COPPER[0]); b(a - 1, y_, w + 2, 3, COPPER[3]); b(a - 1, y_, w + 2, 1, COPPER[5]); b(a + w - 3, y_, 4, 3, COPPER[2])
    b(a + w // 2 - 5, t - 4, 10, 6, COPPER[0]); b(a + w // 2 - 4, t - 4, 8, 5, COPPER[3]); b(a + w // 2 - 4, t - 4, 8, 1, COPPER[5]); lamp(x, y - h * .4, 34, 'g')


def pipe(pts, w=4):
    """A copper pipe with collars at its bends."""
    l(pts, COPPER[0], w + 2); l(pts, COPPER[3], w); l([(x - 1, y - 1) for x, y in pts], COPPER[5], 1)
    for x, y in pts[1:-1]: b(x - w / 2 - 1, y - w / 2 - 1, w + 3, w + 3, COPPER[0]); b(x - w / 2, y - w / 2, w + 1, w + 1, COPPER[4]); b(x - w / 2, y - w / 2, w + 1, 1, COPPER[5])


def bio_lab():
    """Glass on a stone foot, a jar of green brew beside it and sacks ready to go out to the fields."""
    begin(108, 112); g = 102; m = 48; q = Body(8, 72, g, 1, [38], 18, 1); D = abs(q.dx)
    # low stone wall, then glass all the way up
    b(q.x0 - 1, q.eave, q.x1 - q.x0 + 2, g - q.eave, OAK[0]); Face((q.x0, q.foot - 8), (1, 0), (0, 1)).paint(q.x1 - q.x0, 16, rubble(ROCK, q.x1 - q.x0, 16, 0, 5, 3)); Face((q.x0, q.eave), (1, 0), (0, 1)).paint(q.x1 - q.x0, q.foot - 8 - q.eave, panes(q.x1 - q.x0, q.foot - 8 - q.eave, 0, 5, .52))
    f = q.side(q.eave); f.paint(D, g - q.eave, rubble(ROCK, D, g - q.eave, 1.1, 5, 6)); f.paint(D, q.foot - 9 - q.eave, panes(D, q.foot - 9 - q.eave, 1.0, 8, .5)); beam(q.x0, q.foot - 8, q.x1, q.foot - 8, 3); beam(*f.to(0, q.foot - 8 - q.eave), *f.to(D, q.foot - 8 - q.eave), 3, dim=.8)
    # glass gable on the side and the big glass slope
    h = 30; x0, x1 = q.x0 - 4, q.x1 + 4; W = x1 - x0; ridge = q.eave - h - q.dy / 2; hx = q.dx / 2; e0 = q.eave + 2; F = Face(f.to(0, -h), f.u, f.v); F.paint(D, h + 1, panes(D, h, 1.0, 11, .25), lambda a, e: h - e < h * (1 - abs(a - D / 2) / (D / 2)) + 2)
    top = (q.x1 + 4 + hx, ridge); beam(*top, q.x1 + 4 + q.dx, e0 - q.dy, 4, dim=.5)
    s = Face((x0 + hx, ridge), (1, 0), (-hx / (e0 - ridge), 1)); s.paint(W, e0 - ridge, panes(W, e0 - ridge, -.5, 14, .22, 12)); beam(x0 + hx, ridge, x1 + hx, ridge, 4, up=.8); beam(x0, e0, x1, e0, 4, up=.3); beam(x0 + hx, ridge, x0, e0, 4, up=.7); beam(x1 + hx, ridge, x1, e0, 4)
    p = s.to(W * .30, (e0 - ridge) * .30); r = s.to(W * .52, (e0 - ridge) * .30); poly([p, r, (r[0] - 1, r[1] - 13), (p[0] - 1, p[1] - 13)], OAK[0]); poly([(p[0] + 1, p[1] - 1), (r[0] - 1, r[1] - 1), (r[0] - 2, r[1] - 11), (p[0], p[1] - 11)], PANE[4]); l([(p[0] + 3, p[1] - 3), (p[0] + 9, p[1] - 10)], PANE[5], 2); l([(p[0] + 1, p[1] - 6), (r[0] - 1, r[1] - 6)], OAK[3])          # a skylight stands open
    [pegged(x - 2, q.eave - 1, 4, 5) for x in (q.x0 + 2, q.x1 - 1)]; [beam(x, q.eave + 2, x, q.foot - 8, 3) for x in (q.x0 + 1, q.x1 - 1)]
    door(33, q.foot, 16, 30, '4f7a3c'); steps(33, q.foot, 22); lantern(54, q.foot - 17)
    # the jar, its burner and the pipe that feeds the beds
    pipe([(91, 58), (91, 46), (78, 46), (78, 55)]); b(80, g - 7, 24, 9, ROCK[0]); Face((81, g - 6), (1, 0), (0, 1)).paint(22, 7, rubble(ROCK, 22, 7, 0, 4, 9)); b(80, g - 8, 24, 2, ROCK[5]); brew(91.5, g - 7, 19, 36)
    nameboard(40, q.eave - 5, 'BIO LAB'); sack(8, g + 5, 'c9a26a', '7fbf4d'); sack(62, g + 4, 'd8b67c', '7fbf4d'); pot(48, g + 5, 'ffd051'); medallion('leaf', 91, g - 22, 6, 'eaf8d0'); shade(54, g + 2, 51, 6); keep('b_RD001', m, g + 1)


def portrait(x, y, hair, coat, stars):
    """A hero's sheet on the board: a face, a coat and gold stars."""
    b(x, y, 12, 16, OAK[0]); b(x + 1, y + 1, 10, 14, 'f6e6bc'); b(x + 1, y + 1, 10, 1, 'fffbe6'); b(x + 3, y + 2, 6, 3, hair); b(x + 3, y + 4, 6, 4, 'eebb90'); b(x + 3, y + 4, 1, 3, hair); b(x + 4, y + 5, 1, 1, OAK[0]); b(x + 7, y + 5, 1, 1, OAK[0]); b(x + 2, y + 8, 8, 3, coat); b(x + 2, y + 8, 8, 1, light(coat, .3))
    for i in range(stars): b(x + 2 + i * 3, y + 12, 2, 2, 'e8a020'); b(x + 2 + i * 3, y + 12, 1, 1, 'ffe07a')


def registry():
    """The heroes' registry: a shield over the door, their sheets on the board and a speaking crystal on the roof."""
    def crystal(q, m):
        x, y = round(q.x0 + (q.x1 - q.x0) * .70), round(q.eave - 30); b(x - 7, y + 4, 15, 13, ROCK[0]); Face((x - 6, y + 5), (1, 0), (0, 1)).paint(13, 11, rubble(ROCK, 13, 11, 0, 4, 2)); b(x - 8, y + 2, 17, 3, ROCK[0]); b(x - 7, y + 2, 15, 2, ROCK[5])
        poly([(x - 7, y + 1), (x - 4, y - 3), (x + 5, y - 3), (x + 8, y + 1)], 'a8701c'); b(x - 4, y - 3, 9, 1, 'ffe08a'); poly([(x, y - 24), (x + 7, y - 13), (x + 4, y - 2), (x - 3, y - 2), (x - 6, y - 13)], '14305c'); poly([(x, y - 22), (x + 5, y - 13), (x + 3, y - 3), (x - 2, y - 3), (x - 4, y - 13)], '3a86d8'); poly([(x, y - 22), (x - 4, y - 13), (x - 2, y - 3), (x, y - 3)], '8cd4f8'); l([(x - 1, y - 18), (x - 2, y - 8)], 'ffffff')
        for r, co in ((13, '6cc0f0'), (18, '9cdcff')): kit.d.arc((x - r, y - 13 - r, x + r, y - 13 + r), 205, 245, fill=kit.c(co), width=2); kit.d.arc((x - r, y - 13 - r, x + r, y - 13 + r), 295, 335, fill=kit.c(co), width=2)
        lamp(x, y - 12, 40, 'c')
    def front(q, m):
        x, y = m, q.lines[1] - 20; poly([(x - 10, y - 9), (x + 10, y - 9), (x + 10, y + 3), (x, y + 12), (x - 10, y + 3)], OAK[0]); poly([(x - 9, y - 8), (x + 9, y - 8), (x + 9, y + 2), (x, y + 10), (x - 9, y + 2)], 'e8b03c'); poly([(x - 7, y - 6), (x + 7, y - 6), (x + 7, y + 1), (x, y + 8), (x - 7, y + 1)], '2c4a94'); poly([(x - 7, y - 6), (x, y - 6), (x, y + 8), (x - 7, y + 1)], '4a74c8')
        l([(x - 5, y + 4), (x + 5, y - 5)], 'eef4f8', 2); l([(x + 5, y + 4), (x - 5, y - 5)], 'c4d0dc', 2); b(x - 6, y + 3, 3, 2, 'f0c860'); b(x + 4, y + 3, 3, 2, 'f0c860')
        banner(q.x0 + 2, q.lines[1] + 2, '3a5aa8'); banner(q.x1 - 11, q.lines[1] + 2, '3a5aa8')
        X, Y = q.x1 - 19, q.ground - 27; [b(X + a, Y + 4, 3, 29, OAK[0]) or b(X + a, Y + 4, 2, 28, OAK[3]) for a in (3, 38)]; b(X - 1, Y - 1, 46, 23, OAK[0]); b(X, Y, 44, 21, OAK[2]); b(X, Y, 44, 1, OAK[5]); b(X + 1, Y + 1, 42, 1, OAK[0]); [portrait(X + 2 + i * 14, Y + 3, h, co, s) for i, (h, co, s) in enumerate((('7a3a1c', 'b8443a', 3), ('e8c04a', '3f8a5a', 2), ('3a2a58', '6a4ab0', 3)))]
        poly([(X - 4, Y - 1), (X + 22, Y - 9), (X + 48, Y - 1)], OAK[0]); poly([(X - 2, Y - 2), (X + 22, Y - 8), (X + 46, Y - 2)], SHINGLE['crimson'][3]); l([(X - 2, Y - 2), (X + 22, Y - 8)], SHINGLE['crimson'][5])
    lodge('b_RD002', 112, 2, 1, 'cream', 'stone', 'crimson', 38, storey=32, depth=18, label='HERO CRM', seed=121, dormers=(.26,), chim=False, room=20, col='3f6488', extra=lambda q, m: (crystal(q, m), front(q, m)), lamps_=False)


def smelter():
    """Steel without smoke: the flue goes through a copper scrubber and water before it reaches the air, which leaves green and clean."""
    def stack(q, m):
        x = q.x1 - 9; chimney(x, q.eave + 4, 16, 56, False); t = q.eave + 4 - 56; [l([(x + a, t + 9), (x + a * 1.5, t + 1)], OAK[0], 4) or l([(x + a, t + 8), (x + a * 1.5, t + 1)], COPPER[3], 2) for a in (-8, 8)]
        b(x - 12, t - 25, 25, 27, OAK[0]); o(x, t - 25, 12, 8, OAK[0]); px = kit.im.load()
        for j in range(31):
            for i in range(23):
                u = (i + .5) / 23 * 2 - 1; dome = 7
                if j < dome and u * u + ((j - dome) / dome) ** 2 > 1: continue
                px[round(x) - 11 + i, round(t) - 31 + j] = tone(COPPER, (4.6 if i in (4, 5) else 3.3 - 1.3 * u - .7 * u * u + (noise(i * .5, j * .4, 3) - .5) * .8) - (j % 12 == 9) * 1.8)
        medallion('leaf', x, t - 13, 7, 'eaf8d0'); b(x - 3, t - 40, 7, 10, OAK[0]); b(x - 2, t - 40, 5, 9, COPPER[3]); b(x - 2, t - 40, 2, 9, COPPER[5]); b(x - 5, t - 42, 11, 3, OAK[0]); b(x - 4, t - 42, 9, 2, COPPER[4])
        for i, (a, e) in enumerate(((-6, -50), (3, -56), (-1, -63))): o(x + a, t + e + 4, 3, 2, LEAF[2]); o(x + a, t + e + 3.6, 2, 1, LEAF[4])
    def works(q, m):
        X = m; y = q.foot; b(X - 17, y - 34, 35, 35, ROCK[0]); o(X, y - 34, 17, 12, ROCK[0]); [(o(X, y - 33, 15 - k * 3, 11 - k * 2, co), b(X - 15 + k * 3, y - 33, 31 - k * 6, 33, co)) for k, co in enumerate((ROCK[4], '2a1210'))]
        for k, co in enumerate(MOLTEN[:4]): o(X, y - 22 + k * 3, 11 - k * 2, 9 - k * 2, co)
        # a tilted ladle pours into the mould
        poly([(X - 11, y - 29), (X + 3, y - 31), (X + 6, y - 20), (X - 7, y - 17)], '14121a'); poly([(X - 9, y - 27), (X + 2, y - 29), (X + 4, y - 21), (X - 6, y - 19)], '4c5264'); l([(X - 9, y - 27), (X + 2, y - 29)], 'a6aeba'); l([(X + 3, y - 30), (X + 8, y - 26), (X + 8, y - 7)], MOLTEN[2], 5); l([(X + 3, y - 30), (X + 8, y - 26), (X + 8, y - 7)], MOLTEN[4], 3); l([(X + 8, y - 25), (X + 8, y - 8)], MOLTEN[5])
        b(X - 12, y - 7, 27, 8, '14121a'); b(X - 11, y - 6, 25, 6, '3a3e4e'); b(X - 11, y - 6, 25, 1, '7c8494'); b(X - 9, y - 7, 21, 3, MOLTEN[3]); b(X - 7, y - 7, 16, 1, MOLTEN[5]); lamp(X + 3, y - 14, 60, 'f')
        # a cogwheel on the wall, bars of bright steel, a tub of ferns where the flue water ends
        x, v = q.x0 + 9, q.eave + 17; o(x, v, 9, 9, '14121a'); [b(x - 2 + round(9 * math.cos(i * math.pi / 4)), v - 2 + round(9 * math.sin(i * math.pi / 4)), 4, 4, '14121a') for i in range(8)]; [b(x - 1 + round(8 * math.cos(i * math.pi / 4)), v - 1 + round(8 * math.sin(i * math.pi / 4)), 3, 3, '8a92a2') for i in range(8)]; o(x, v, 7, 7, '6a7284'); o(x - 1, v - 1, 5, 5, 'a6aeba'); o(x, v, 2, 2, '14121a')
        for r, n in enumerate((3, 2, 1)):
            for i in range(n): a = q.x0 - 6 + i * 11 + r * 5; e = q.ground + 3 - r * 5; b(a, e - 5, 11, 6, '14121a'); b(a + 1, e - 4, 9, 4, '98a2b2'); b(a + 1, e - 4, 9, 1, 'f2f8fc'); b(a + 8, e - 3, 2, 3, '5c6476')
        a, e = q.x1 + 4, q.ground + 3; pipe([(a + 3, q.eave + 4), (a + 3, e - 14)], 3); barrel(a - 4, e); [o(a + 3 + dx, e - 16 + dy, 5, 3, LEAF[1]) or o(a + 3 + dx, e - 17 + dy, 4, 2, LEAF[k]) for dx, dy, k in ((-4, 1, 2), (5, 1, 3), (0, -3, 4))]
    lodge('b_RD003', 112, 1, 1, 'grey', 'stone', 'slate', 32, ground=52, depth=18, label='CLEAN STEEL', seed=131, chim=False, before=stack, extra=works, room=72, lamps_=False)


def pen_for_sale():
    """The very barn that is put up in the yard, with somebody already in it."""
    barnyard.make_pen(); yard = parts.pop('pen')[0]; creatures.farm_animals(); creatures.birds(); cow, hen = parts['animal_cow-0'][0], parts['animal_chicken-0'][0]
    for n in [n for n in parts if n.startswith('animal_')]: del parts[n]
    begin(96, 112); g = 105; kit.im.paste(yard.crop((0, 0, 96, 98)), (0, 0)); kit.im.alpha_composite(cow, (33, 53)); kit.im.alpha_composite(hen, (7, 62))
    for y in (g - 14, g - 7): beam(6, y, 90, y, 4, up=.5)
    for x in (6, 34, 62, 90): b(x - 3, g - 20, 7, 21, OAK[0]); b(x - 2, g - 20, 5, 20, OAK[3]); b(x - 2, g - 20, 2, 20, OAK[4]); b(x - 3, g - 21, 7, 2, OAK[5])
    shade(48, g, 46, 4); lamp(26, 59, 26, 'f'); keep('b_AF001', 48, g + 1)


def plot_for_sale():
    """Tilled earth in a wooden frame, with the first green up."""
    begin(56, 48); g = 44; b(2, 8, 52, 36, OAK[0]); px = kit.im.load()
    for y in range(11, 41):
        for x in range(5, 51): f = (y - 11) % 10; px[x, y] = tone(['2a140c', '46240f', '643616', '875024', 'aa6e38', 'cc9456'], (1.0 if f < 2 else 3.6 if f < 4 else 2.7 if f < 7 else 1.9) + (noise(x * .5, y * .7, 3) - .5) * 1.5)
    for x, y, w, h in ((2, 7, 52, 5), (2, 39, 52, 5)): b(x, y, w, h, OAK[0]); b(x + 1, y + 1, w - 2, h - 2, OAK[3]); b(x + 1, y + 1, w - 2, 1, OAK[5])
    for x in (2, 50): b(x, 7, 4, 37, OAK[0]); b(x + 1, 8, 2, 35, OAK[3 if x > 9 else 4])
    for i, x in enumerate((13, 28, 43)):
        for y in (17, 27, 37): b(x, y - 5, 1, 5, LEAF[1]); o(x - 2, y - 6, 2, 1.4, LEAF[3]); o(x + 3, y - 7, 2, 1.4, LEAF[4]); b(x, y - 8, 1, 2, LEAF[5])
    keep('b_FP001', 28, g)


def make_labs(): random.seed(20261226); bio_lab(); registry(); smelter(); pen_for_sale(); plot_for_sale()


def broken(parts, lamps): return ruin.wrecks({n: p for n, p in parts.items() if n.startswith('b_RD')}, lamps)      # the pen and the plot are only pictures in a shop
