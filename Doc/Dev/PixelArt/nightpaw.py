"""Nightpaw, a cat as large as a pony, and the wooden wagon with the lanterns. Nobody else goes in and out of Plumhollow.
    python3 nightpaw.py             a look at them (nightpaw.png)
    python3 nightpaw.py pack        writes Nightpaw.png/.txt
The sheet in the game is now painted by lantern_coach.py, with the same names; packing here would bring the old wagon back.
n_cat-0..7 sits and waits, the tail goes from side to side, -8 is -5 with its eyes shut; n_run-0..5 runs to the right; n_wagon stands; n_wheel-0..3 for the way."""
import math, os, random, sys
import kit
from kit import b, begin, keep, l, lamp, mix, o, poly
from clay import noise
from forge import Fine, Light, hide, strands
from deepfish import S, blush, curve, hexed, spots
from hollow import AMBER, DARKWOOD, GILT, GLOW, RED, WHITE, hexa, lantern, put

NIGHT = Light(rim='c8c4ff', side=(.8, -.35), strength=.8, key=.92, amb=.42, ink=.40)
FUR = S('3a3460', '0a0616', 'a8a2e0'); FACE = S('40396a', '0c0818', 'b4aeea'); LIP = S('5c5688', '1c1434', 'd8d4fa'); SOCK = S('f3e6d2', '8a6a80', 'ffffff'); EAR = S('e08a98', '5a2440'); BAND = S('d8402f', '4a1020', 'ffc0a0'); GOLD = S('f2b63a', '7a2c20', 'fff6c4')
CLOTH = '1c1c4a 28286a 383a8c 4c55ae 6a7ccc 94aae4 c8d8fa'.split(); WOOD = '2c1624 4a2430 6c3634 8e4c3a b06a46 d08e5a ecba80'.split()


def look(q, x, y, r, side=0.0, shut=False):
    """An eye of gold, the pupil wide as it is at night."""
    if shut: q.line([(x - r + 2 * r * t / 10, y - 1 + r * .55 * math.sin(math.pi * t / 10)) for t in range(11)], 'ffd98a', 1.4); return
    def shade(u, v, old):
        m = math.hypot(u, v)
        if m > .90: return '0a0616'
        if math.hypot(u + .34, v + .44) < .26 or math.hypot(u - .30, v - .46) < .13: return 'ffffff'
        if abs(u - side) < .44 * max(0, 1 - v * v * 1.1) ** .5: return '1a0e20'
        return 'fff0a0' if v > .42 else 'ffd048' if v > -.25 else 'ee9a2c'
    spots(q, x, y, r, r * 1.06, shade)


def head(q, x, y, z=20, shut=False, turn=0.0):
    """The round head from the front; x, y is its middle."""
    P = lambda *p: [(x + a, y + e, *r) for a, e, *r in p]
    for s in (-1, 1):
        q.lump(z=z).slab(FUR, P((s * 21, -4), (s * 25, -28), (s * 19, -25), (s * 4, -14)), rise=3); q.lump(z=z + 6).slab(EAR, P((s * 18.6, -11), (s * 21.6, -23), (s * 10, -15)), rise=1)
        for i in range(3): q.lump(z=z + 2 + i * .2, tex=strands(.5, 2, 6)).limb(FACE, *curve(*P((s * (20 - i * 3), 5 + i * 3.4, 5), (s * (24 - i * 3.4), 10 + i * 3, 3), (s * (27 - i * 5), 13 + i * 2.6, .5)), n=4))
    q.lump(z=z + 3, gloss=.3).ball(FACE, x, y, 23, 17.6)
    k = z + 20; q.lump(z=k, tex=strands(.5, 2, 6)).limb(FACE, *curve(*P((-4, -15, 3), (-1, -20, 2), (4, -22.6, .5)), n=4)).limb(FACE, *curve(*P((3, -14, 2.8), (7, -18.6, 1.7), (11, -19, .5)), n=4))
    q.lump(z=k, gloss=.3).ball(LIP, x - 4.4 + turn, y + 9.4, 6.4, 4.4).ball(LIP, x + 4.4 + turn, y + 9.4, 6.4, 4.4); q.lump(z=k + 9, gloss=1.0).ball(EAR, x + turn, y + 5.8, 2.8, 2)
    q.line(P((turn, 7.6), (turn, 9.6)), '140c22', 1); [q.line(P((turn, 9.6), (turn + s * 2.4, 11.6), (turn + s * 5.2, 10.8)), '140c22', 1) for s in (-1, 1)]
    look(q, x - 10.4 + turn, y + .4, 6.9, .10, shut); look(q, x + 10.4 + turn, y + .4, 6.9, -.10, shut); blush(q, x - 17, y + 8.6, 3.4, 2, 'e8709a', .55); blush(q, x + 17, y + 8.6, 3.4, 2, 'e8709a', .55)
    for s in (-1, 1):
        for i in range(2): q.line(P((s * 13, 9.6 + i * 2.6), (s * 29, 7 + i * 5)), 'b8b2e0', 1)


def collar(q, x, y, w, z=24):
    """A red band, and on it a round plate with a groove across: the mark on it is worn."""
    q.lump(z=z, gloss=.4).limb(BAND, *curve((x - w, y - 4, 2.8), (x - w * .55, y + 1.6, 3.1), (x, y + 3, 3.1), (x + w * .55, y + 1.6, 3.1), (x + w, y - 4, 2.8), n=5)); q.lump(z=z + 5, gloss=1.0).ball(GOLD, x, y + 7.6, 5.4, 5.4); q.line([(x - 3.4, y + 8.8), (x + 3.4, y + 6.2)], '8a4a20', 1.4); q.line([(x - 3.4, y + 7.6), (x + 3.4, y + 5)], 'fff2b0', 1)


def sits(no):
    f = 5 if no == 8 else no; q = Fine(100, 104, 1); g = 100; x = 42; sway = math.sin(f / 8 * math.tau); breath = .6 * math.sin(f / 8 * math.tau + 1)
    tail = curve((58, g - 8, 6), (76, g - 7, 6.2), (86 + sway * 2, g - 19, 5.8), (82 + sway * 7, g - 34, 5.2), (88 + sway * 9, g - 45, 3.8), n=7); q.lump(z=0, tex=strands(.5, 4, 14)).limb(FUR, *tail)
    q.lump(z=2).ball(FUR, x, g - 22, 24, 22 + breath); [q.lump(z=9).ball(FUR, x + s * 18, g - 12, 11.4, 11) for s in (-1, 1)]; q.lump(z=6).limb(FUR, (x, g - 46, 15), (x, g - 30, 16))
    for s in (-1, 1): q.lump(z=20, gloss=.2).limb(FUR, (x + s * 7.4, g - 32, 6.4), (x + s * 7.8, g - 9, 5.4)); q.lump(z=25, gloss=.3).ball(SOCK, x + s * 8, g - 4.6, 7.4, 5); [q.line([(x + s * 8 + k, g - 4), (x + s * 8 + k, g - .6)], 'a88a94', 1) for k in (-2.4, 2.4)]; q.lump(z=18, gloss=.3).ball(SOCK, x + s * 21, g - 3.8, 6.4, 4)
    for i, (a, n) in enumerate(((-7, 9), (7, 9), (-3, 13), (3.4, 13), (0, 16))): q.lump(z=24 + i * .3, tex=strands(.7, 2, 8)).limb(SOCK, *curve((x + a * .5, g - 45, 4.4), (x + a, g - 45 + n * .6, 4), (x + a * .7, g - 45 + n, .5), n=4))
    collar(q, x, g - 48, 17, 28); head(q, x, g - 67 + breath, 30, no == 8, .6 * sway); q.fire(NIGHT); keep(f'n_cat-{no}', x, g)


def runs(f):
    """On its way: long strides, the tail behind it like a flag."""
    t = f / 6 * math.tau; up = 2.4 * math.sin(t * 2); q = Fine(148, 100, 1); g = 96; far = S('241e40', '08040f', '6e68a0')
    q.lump(z=0, tex=strands(.5, 4, 14)).limb(FUR, *curve((34, g - 36 - up, 6), (20, g - 40 - up, 6), (11, g - 52 - up * 1.6, 5.4), (5, g - 67 + up, 3.8), n=7))
    def leg(x, a, z, ramp, back):
        s, c = math.sin(a), math.cos(a); hx, hy = x, g - 31 - up; lift = max(0, c) * 9; kx, ky = hx + s * 10 + (4 if back else -2), hy + 13 - lift * .4; fx, fy = hx + s * 21, g - 4.6 - lift
        q.lump(z=z).limb(ramp, (hx, hy, 9.6 if back else 7.4), (kx, ky, 6.2), (fx - 1, fy - 1, 4.6)); q.lump(z=z + 3, gloss=.3).ball(SOCK if ramp is FUR else S('b8a8b0', '4a3a54'), fx + 2, fy, 6, 4)
    leg(44, t + math.pi, 0, far, True); leg(88, t + .5, 0, far, False)
    q.lump(z=6).limb(FUR, *curve((42, g - 38 - up, 16), (60, g - 38 - up, 13.4), (76, g - 39 - up, 13.6), (90, g - 42 - up, 15), n=7)); leg(43, t, 14, FUR, True); leg(86, t + math.pi + .5, 14, FUR, False)
    for i, (a, n) in enumerate(((0, 12), (5, 14), (9, 11))): q.lump(z=26 + i * .3, tex=strands(.7, 2, 8)).limb(SOCK, *curve((96 + a * .6, g - 48 - up, 4.4), (97 + a, g - 41 - up, 4), (93 + a, g - 48 - up + n, .5), n=4))
    collar(q, 102, g - 52 - up, 15, 30); head(q, 107, g - 68 - up * .6, 32, turn=3.4); q.fire(NIGHT); keep(f'n_run-{f}', 72, g)


# ---- the wagon --------------------------------------------------------------------------------------------------------------------------------------
def wheel(x, y, r, turn=0.0):
    o(x, y, r, r, WOOD[0]); o(x - .5, y - .5, r - 1, r - 1, WOOD[3]); o(x - 1, y - 1, r - 1.6, r - 1.6, WOOD[5]); o(x, y, r - 3, r - 3, WOOD[1]); [l([(x, y), (x + math.cos(turn + i * math.pi / 4) * (r - 2.4), y + math.sin(turn + i * math.pi / 4) * (r - 2.4))], WOOD[4], 2) for i in range(8)]; o(x, y, 3.6, 3.6, GILT[2]); o(x - .5, y - .5, 2.6, 2.6, GILT[4])


def wagon(wheels=True):
    begin(184, 128); g = 124; x0, x1 = 44, 148; f = g - 21; r = random.Random(4)
    [l([(4, g - 3 - i * 5), (x0 + 4, f - 5 - i * 2)], WOOD[(1, 4)[i]], 3) for i in (1, 0)]; b(1, g - 10, 5, 8, GILT[3])                   # the shafts lie on the ground while the cat sits
    b(x0 - 8, f - 3, x1 - x0 + 14, 6, WOOD[1]); b(x0 - 8, f - 3, x1 - x0 + 14, 2, WOOD[4]); b(x0 + 8, f + 3, x1 - x0 - 16, 4, WOOD[0])
    for y in range(f - 38, f - 3):
        for x in range(x0, x1): k = (y - f + 38) // 6; e = (y - f + 38) % 6; put(x, y, hexa(WOOD, 3.5 + (noise(x / 13, k * 3, 5) - .5) * 1.6 + (noise(x / 3, y, 6) - .5) * .5 - (1.9 if e == 5 else 0) + (.8 if e == 0 else 0) - (x - x0) / 150))
    for x in (x0, x0 + 34, x1 - 38, x1 - 5): b(x, f - 40, 5, 38, WOOD[2]); b(x, f - 40, 2, 38, WOOD[5]); b(x - 1, f - 6, 7, 3, GILT[3]); b(x - 1, f - 6, 7, 1, GILT[5])
    cx = (x0 + x1) // 2                                                           # a round window in the middle, curtains at both sides of it
    o(cx, f - 21, 15, 15, WOOD[1]); o(cx, f - 21, 14, 14, GILT[3]); o(cx - .5, f - 21.5, 13, 13, GILT[5]); o(cx, f - 21, 11.4, 11.4, GLOW[2]); o(cx, f - 19, 9, 8.4, GLOW[4]); o(cx, f - 17, 6, 5, GLOW[5]); b(cx - 11, f - 22, 23, 1, WOOD[2]); b(cx, f - 32, 1, 23, WOOD[2]); lamp(cx, f - 20, 46)
    for x, w in ((x0 + 8, 23), (x1 - 31, 23)):
        b(x, f - 34, w, 25, WOOD[0]); b(x + 1, f - 33, w - 2, 23, GLOW[1]); [b(x + 1 + i, f - 33, 1, 23 - (abs(i - w // 2 + 1) < 5) * 9, CLOTH[2 + (i % 4 < 2) * 2]) for i in range(w - 2)]; b(x - 1, f - 36, w + 2, 2, GILT[3]); b(x - 1, f - 10, w + 2, 3, WOOD[4]); b(x - 1, f - 10, w + 2, 1, WOOD[6])
        for i in range(4): xx = x + 3 + i * 5; o(xx, f - 13, 2.6, 2.4, ('3f7a44', '62944a')[i % 2])
    y0 = f - 40; half = (x1 - x0) / 2 + 9                                        # a roof of night-blue cloth with stars on it
    for x in range(round(cx - half), round(cx + half) + 1):
        t = (x - cx) / half; h = 34 * max(0, 1 - abs(t) ** 2.6) ** .62; bay = ((x - cx + half) / (half / 4)) % 1; fold = abs(bay - .5) * 2
        for y in range(round(y0 - h), y0 + 1): u = (y0 - y) / max(1, h); k = 2.2 + 2.5 * u - 1.2 * t - (1.4 if fold > .94 else 0) + (.7 if .84 < fold < .94 else 0) + (noise(x / 5, y / 3, 9) - .5) * .7; put(x, y, GILT[4 if u < .97 else 5] if fold > .965 else hexa(CLOTH, k))
        low = 5 - 4 * abs((x - cx) % 12 - 6) / 6; [put(x, y0 + 1 + j, GILT[5 if j == 0 else 3] if j in (0, 1) else hexa(RED, 4.2 - j * .4)) for j in range(int(5 + low))]
    for i in range(26):
        a = r.uniform(-.86, .86); u = r.uniform(.15, .9); x = cx + a * half; y = y0 - u * 34 * max(0, 1 - abs(a) ** 2.6) ** .62; b(x, y, 1, 1, 'fff3c0')
        if i % 4 == 0: b(x - 1, y, 3, 1, 'ffe08a'); b(x, y - 1, 1, 3, 'ffe08a')
    o(cx + 20, y0 - 20, 7, 7, 'ffe9a8'); o(cx + 23, y0 - 22, 6, 6, CLOTH[4])              # and the moon
    b(cx - 2, y0 - 38, 5, 5, GILT[3]); o(cx, y0 - 40, 3, 3, GILT[5]); l([(cx + half - 4, y0 - 6), (cx + half + 8, y0 - 16), (cx + half + 13, y0 - 12)], WOOD[2], 2); l([(cx - half + 4, y0 - 6), (cx - half - 8, y0 - 16), (cx - half - 13, y0 - 12)], WOOD[4], 2)
    for x, y, c, q in ((cx + half + 12, y0 - 12, RED, 6), (cx - half - 13, y0 - 12, RED, 6), (cx - 34, y0 + 5, AMBER, 5), (cx + 34, y0 + 5, AMBER, 5)): lantern(x, y, q, c, string=2)
    b(cx - 13, f - 3, 27, 13, WOOD[1]); b(cx - 12, f - 2, 25, 11, WOOD[5]); b(cx - 12, f - 2, 25, 1, WOOD[6]); o(cx, f + 5, 3.4, 2.6, WOOD[1]); [o(cx + a, f + e, 1.4, 1.5, WOOD[1]) for a, e in ((-4.6, 2.6), (-1.7, .4), (1.7, .4), (4.6, 2.6))]     # the sign: a paw
    if wheels: wheel(x0 + 16, g - 13, 13, .2); wheel(x1 - 16, g - 13, 13, .5)
    keep('n_wagon' if wheels else 'n_wagonbody', cx, g)


def paint():
    for n in range(9): sits(n)
    for f in range(6): runs(f)
    wagon(); wagon(False)
    for f in range(4): begin(30, 30); wheel(15, 15, 13, f * math.pi / 16); keep(f'n_wheel-{f}', 15, 15)


if __name__ == '__main__':
    from PIL import Image
    if 'pack' in sys.argv: import longblue; paint(); longblue.pack(longblue.crop(kit.parts), 'Nightpaw', 1024); sys.exit()
    paint(); K = kit.parts; out = Image.new('RGBA', (460, 260), '#7f9a94')
    def at(n, x, y): im, px, py, _ = K[n]; out.alpha_composite(im, (round(x - px), round(y - py)))
    at('n_wagon', 140, 130); at('n_cat-0', 46, 136); at('n_cat-8', 280, 136); [at(f'n_run-{f}', 80 + f % 3 * 150, 246) for f in (0, 1, 2)]; at('n_run-4', 390, 136)
    out.resize((out.width * 4, out.height * 4), 0).convert('RGB').save(os.environ.get('LOOK', 'nightpaw.png')); print(out.size)
