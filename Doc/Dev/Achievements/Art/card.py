"""One achievement picture: 64 x 64 dots, lit from the top left like everything in the game. A card has a ground in the colour of its group, what is painted
on it, and the group's frame on top; the same frame stands round all eight of a group. The locked picture is made from the finished one, and a
hidden one stands behind a curtain, so that nothing of its story is told. No letters anywhere.
"""
import math, os, random
from PIL import Image, ImageDraw
import studio  # noqa: F401  (finds the game's tools)
import kit
from kit import b, c, l, mix, o, poly
from clay import Clay, noise
from leaves import ramp

N, EDGE = 64, 4
GOLD, SILVER, BRONZE, IRON = ramp('3e1c0a 74400f b06c1c de9c30 f8cc60 fff0ae'), ramp('1e2434 424e66 74859c a6b6c6 d4e0e8 ffffff'), ramp('2a0f0c 56241a 8a4226 b8683a dc9a60 f8d0a0'), ramp('14121c 2a2834 454452 646474 8a8a98 b8b8c4')
SCARLET, LEAFY, WOOD = ramp('30060e 5c0f1c 8c1c28 b83434 dc5c48 f89c78'), ramp('0e2a1a 1a4a28 2e7034 54983e 8cc04e ccea84'), ramp('2c1610 4c2a1a 74452a 9c6a3e c49458 e4c08a')
BLUE, TEAL, PLUM, PINK = ramp('10163a 1c2c66 2c50a0 4a80cc 82b4ec d0ecff'), ramp('08262e 10464a 1e6e6c 36a094 74d0b4 c8f6e0'), ramp('1e0c30 3a184e 5c2a74 844498 b06cb8 dca8dc'), ramp('4a1030 8c2450 c84a78 ec80a0 fcb4c4 ffe4e8')
WHITE, STONE, PAPER = ramp('5a5478 8c88a8 bcb8d0 dedcea f4f4fa ffffff'), ramp('241a2a 3c2c3c 5c4652 846970 ae9490 d6c2b0'), ramp('6a4630 9a7048 c8a070 e8cc98 f8e8c4 fffbea')
SKIN, CORN, FIRE, ROSE = ramp('6a2c22 a04e36 d08058 f0ac80 fccca4 ffe8cc'), ramp('5a2c0c 8c5414 c48820 ecb83c fcdc70 fff6b8'), ramp('5c1010 a82818 e0541c f8943c fcd060 fff6b4'), ramp('4a1a24 7c3440 b45c5c dc8c80 f4bca8 ffe6d8')
LEATHER, NIGHT, VIOLET, AQUA = ramp('24100c 4a2416 74401f a0622c c88c48 ecc078'), ramp('0a0a20 161838 28305a 445084 7080b0 a8b8dc'), ramp('180c34 342060 543c94 7c64c4 ac98e8 e0d4ff'), ramp('0a2440 14486c 2478a0 44acc8 88d8e4 dcfaf8')
INK = '1a1020'

# A ground (seven tones), a frame (six) and the stone in its corners (six) for each of the ten groups.
GROUPS = {
    1: ('trade', ramp('1c0a0c 361610 582814 84441c b46c2a dc9c44 f8d078'), GOLD, SCARLET),
    2: ('farm', ramp('08201c 0e3626 185232 2a7440 549a50 92c46c d6ec9c'), LEAFY, CORN),
    3: ('town', ramp('0e1430 18244a 263c68 3c5c8a 5e86ac 94b4c8 d4e4dc'), ramp('340f0a 6a2814 a4481e d8743a f4a468 ffdcb0'), TEAL),
    4: ('fight', ramp('120818 241028 3e1638 602046 8a3450 b8585c e49474'), ramp('240408 4c0a12 7a141c aa2828 d45040 f49078'), IRON),
    5: ('heart', ramp('2a0c26 4a163a 742a54 a44a70 d07890 eeaab0 fedcd0'), ramp('4e1c20 86383c c06a5c e8a088 fccab0 fff0e0'), PINK),
    6: ('plum', ramp('0a0a26 14163e 222a5e 384684 5a6ca8 8ca0c8 c8d4e0'), ramp('400a0a 7c1812 b82e1c e4542e f88c4c ffd088'), GOLD),
    7: ('pearl', ramp('061430 0c2650 144478 2068a0 3c96c0 78c8d8 ccf2ec'), ramp('2c4a70 5c84ac 94bcd4 c4e0ea e8f6f6 ffffff'), ramp('7a6c90 a89cb8 d0c8dc ece6f0 faf8fc ffffff')),
    8: ('paw', ramp('1a1230 2c2048 463468 685290 9078b4 bca8d4 e8dcf0'), ramp('34205c 5c4490 8a70c0 b49ce0 d8c8f6 f6eeff'), ramp('4a2a10 8a5620 c88c3c f0bc64 fce09c fff8d8')),
    9: ('debt', ramp('06081a 0c1230 162048 263466 42508a 7480ac b4bccc'), ramp('04081e 0c1638 182a5a 2c4680 4c70ac 88a8d4'), GOLD),
    10: ('odd', ramp('160a2e 281248 421e68 64308c 9050ae c284c8 f0c4e0'), GOLD, VIOLET),
}
BAYER = (0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5)


def rgb(col, a=255): return tuple(bytes.fromhex(col)) + (a,)
def tone(cols, v, x, y, soft=.75): v = v * (len(cols) - 1) + ((BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16 - .5) * soft; return cols[max(0, min(len(cols) - 1, round(v)))]


# ---- grounds ----------------------------------------------------------------------------------------------------------------------------

def ground(f):
    """A picture from f(x, y) -> colour."""
    im = Image.new('RGBA', (N, N)); p = im.load()
    for y in range(N):
        for x in range(N): p[x, y] = rgb(f(x + .5, y + .5))
    return im


def glow(group, cx=32, cy=32, high=.92, low=.10, reach=46, rays=12, turn=.13, deep=.10, cols=None):
    """Light behind the thing in the middle, and rays that turn round it, as on the stage of the achievements page."""
    cols = cols or GROUPS[group][1]
    def f(x, y):
        d = math.hypot(x - cx, y - cy); a = math.atan2(y - cy, x - cx) / math.tau + turn; ray = (a * rays) % 1 < .5 if rays else False
        return tone(cols, low + (high - low) * max(0, 1 - d / reach) ** 1.25 + (deep if ray else -deep * .4) * min(1, d / 12) * (1 if rays else 0), int(x), int(y))
    return ground(f)


def sky(cols, top=0.0, low=1.0, horizon=64, bend=1.0):
    """From the first colours above to the last ones at the horizon."""
    return ground(lambda x, y: tone(cols, top + (low - top) * min(1, y / horizon) ** bend, int(x), int(y), .9))


def stars(im, n, seed=1, box=(5, 5, 58, 40), cols=('fff6cc', 'a8b4e0', 'ffffff')):
    r = random.Random(seed); p = im.load()
    for i in range(n):
        x, y = r.randint(box[0], box[2]), r.randint(box[1], box[3]); p[x, y] = rgb(cols[i % len(cols)])
        if i % 5 == 0: [p.__setitem__((min(N - 1, max(0, x + a)), min(N - 1, max(0, y + e))), rgb(mix(cols[i % len(cols)], '30406c', .45))) for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))]
    return im


SHEET = {}


def game(sheet, name):
    """A picture out of the game's own sheets, as it is today: the same people as in the game, never redrawn."""
    path = os.path.join(studio.SHEETS, sheet)
    if sheet not in SHEET:
        SHEET[sheet] = Image.open(path + '.png').convert('RGBA'), {q[0]: q[1:5] for q in map(str.split, open(path + '.txt', encoding='utf-8')) if len(q) > 4}
    im, where = SHEET[sheet]; x, y, w, h = (int(float(v)) for v in where[name]); return im.crop((x, y, x + w, y + h))


def line_round(im, col=INK):
    """A dark line round a picture, one dot."""
    out = Image.new('RGBA', (im.width + 2, im.height + 2)); a = im.getchannel('A').point(lambda v: 255 if v > 127 else 0)
    for dx, dy in ((0, 1), (2, 1), (1, 0), (1, 2)): out.paste(rgb(col), (dx, dy), a)
    out.alpha_composite(im, (1, 1)); return out


# ---- what stands on them ----------------------------------------------------------------------------------------------------------------

def model(make, line=INK, size=(N, N)):
    """make(q) builds something in clay; it is fired and, if wished, drawn round with a dark line."""
    q = Clay(*size); made = make(q); q.fire()
    if line: kit.outline(line)
    return kit.im


def flat(make, line=None, size=(N, N)):
    """make() draws with b, o, l and poly."""
    kit.begin(*size); make()
    if line: kit.outline(line)
    return kit.im


def lay(base, top, at=(0, 0), cast=(2, 2), dark=.42):
    """Puts top on base; it throws its shadow to the lower right."""
    if cast:
        a = top.getchannel('A').point(lambda v: round(255 * dark) if v > 127 else 0); s = Image.new('RGBA', top.size, rgb('0a0414')); s.putalpha(a); base.alpha_composite(*clipped(base, s, at[0] + cast[0], at[1] + cast[1]))
    base.alpha_composite(*clipped(base, top, *at)); return base


def clipped(base, im, x, y):
    x0, y0 = max(0, -x), max(0, -y); return im.crop((x0, y0, min(im.width, base.width - x), min(im.height, base.height - y))), (x + x0, y + y0)


def shine(im, x, y, r, col, most=.6):
    """Light that lies over the picture, in steps."""
    p = im.load(); q = tuple(bytes.fromhex(col))
    for yy in range(max(0, int(y - r)), min(N, int(y + r) + 1)):
        for xx in range(max(0, int(x - r)), min(N, int(x + r) + 1)):
            k = max(0, 1 - math.hypot(xx - x, yy - y) / r) ** 1.6 * most; k = math.floor(k * 9 + (BAYER[(yy & 3) * 4 + (xx & 3)] + .5) / 16) / 9
            if k > 0: v = p[xx, yy]; p[xx, yy] = tuple(min(255, round(v[i] + (q[i] - v[i]) * k)) for i in range(3)) + (v[3],)
    return im


def star4(im, x, y, r, col='ffffff', soft='ffe9a0'):
    """A star with four points; the picture of a glint."""
    p = im.load(); put = lambda a, e, q: p.__setitem__((a, e), rgb(q)) if 0 <= a < N and 0 <= e < N else None
    for i in range(1, r + 1):
        q = col if i <= r * .55 else soft
        for a, e in ((i, 0), (-i, 0), (0, i), (0, -i)): put(x + a, y + e, q)
    if r > 2:
        for a, e in ((1, 1), (-1, 1), (1, -1), (-1, -1)): put(x + a, y + e, col if r > 4 else soft)
    if r > 5:
        for a, e in ((2, 1), (-2, 1), (2, -1), (-2, -1), (1, 2), (-1, 2), (1, -2), (-1, -2)): put(x + a, y + e, soft)
    put(x, y, 'ffffff'); return im


def bits(im, *coins, cols=None, cast=(1, 1), line='2a1408'):
    """Small coins, dot by dot: (x, y, rx, ry, how thick, 1 for a star on it). Later ones lie in front."""
    g = cols or GOLD
    for x, y, rx, ry, t, mark in coins:
        def f():
            for i in range(t, -1, -1): o(x, y + i, rx, ry, g[1] if i % 2 else g[2])
            if t: b(x - rx, y, 1, t + 1, g[3]); b(x - rx + 1, y + ry * .6, 1, t, g[4])
            o(x, y, rx, ry, g[3]); d = kit.d; d.arc((x - rx, y - ry, x + rx, y + ry), 150, 300, fill=c(g[5])); d.arc((x - rx, y - ry, x + rx, y + ry), 300, 350, fill=c(g[4])); d.arc((x - rx, y - ry, x + rx, y + ry), 110, 150, fill=c(g[4]))
            o(x, y, max(.5, rx - 2), max(.5, ry - 1.5), g[2]); o(x + .5, y + .5, max(.4, rx - 2.4), max(.4, ry - 1.9), g[4])
            if mark: b(x - 1, y, 3, 1, g[5]); b(x, y - 1, 1, 3, g[5])
        lay(im, flat(f, line), cast=cast)
    return im


def dust(im, n, seed, cols, box=(6, 6, 57, 57)):
    r = random.Random(seed); p = im.load()
    for i in range(n): p[r.randint(box[0], box[2]), r.randint(box[1], box[3])] = rgb(cols[i % len(cols)])
    return im


# ---- the frames -------------------------------------------------------------------------------------------------------------------------
# The corner of every group: a shape of its own, so that the groups can be told apart without their colours. m is the metal, s its stone.
CORNERS = {
    1: ('.mmmm..', 'mMMMMm.', 'mMssSm.', 'mMsSSm.', 'mMSSdm.', '.mmmmd.', '.......'),                        # a coin
    2: ('mMMMMmm', 'MssMm..', 'MsMssm.', 'MMsSm..', 'mmsm...', 'm.m....', 'm......'),                        # leaves
    3: ('MMMMMMm', 'MmmmmmD', 'MmssdDD', 'MmsSdD.', 'MmddDD.', 'MmDDD..', 'mDD....'),                        # a plate with a rivet
    4: ('mMm....', 'MMMm...', 'mMMMm..', '.mMsSm.', '..mSdm.', '...mmm.', '.......'),                        # a thorn
    5: ('.ss.ss.', 'sSSsSSd', 'sSSSSSd', 'sSSSSdd', '.sSSdd.', '..sdd..', '...d...'),                        # a heart
    6: ('sssssss', 's.....s', 's.sss.s', 's.s.s.s', 's.s...s', 's.sssss', 's......'),                        # a fret
    7: ('.sSs...', 'sSSsd..', 'SSssd..', 'sssdd..', '.ddd...', '.......', '.......'),                        # a pearl
    8: ('.s.s...', 's.s.s..', '.sss...', 'sSSSs..', 'sSSSd..', '.sdd...', '.......'),                        # a paw
    9: ('ssssss.', 's....s.', 's.ss.s.', 's.s..s.', 's.ssss.', 's......', 'ssss...'),                        # a page turned over
    10: ('...s...', '..sSs..', 'sssSsss', '.sSSSd.', '..sSd..', '.sd.dd.', '.......'),                       # a star
}


def frame(group):
    """Four dots all round: a dark line, two of metal, and the shadow it throws inwards."""
    _, gr, me, st = GROUPS[group]; im = Image.new('RGBA', (N, N)); p = im.load(); last = N - 1; rim = GOLD if group in (6, 9) else me
    for y in range(N):
        for x in range(N):
            e = min(x, y, last - x, last - y)
            if e > EDGE: continue
            lit = (x if e == x else y if e == y else -1) >= 0 and (e == x or e == y)
            run = (x + y) if lit else (2 * last - x - y)
            if e == 0: p[x, y] = rgb(mix(me[0], '05030a', .45))
            elif e == 1: p[x, y] = rgb(rim[5] if lit and run % 17 in (4, 5, 6) else rim[4] if lit else rim[2])
            elif e == 2: p[x, y] = rgb(me[3] if lit else me[1]) if group not in (6, 9) else rgb(me[3] if lit else me[2])
            elif e == 3: p[x, y] = rgb(me[1] if lit else me[3]) if group not in (6, 9) else rgb(rim[2] if lit else rim[3])
            else: p[x, y] = (8, 4, 14, 150 if lit else 70)
    for cx in (0, 1):
        for cy in (0, 1):
            for j, row in enumerate(CORNERS[group]):
                for i, ch in enumerate(row):
                    if ch == '.': continue
                    x, y = (last - 1 - i if cx else 1 + i), (last - 1 - j if cy else 1 + j); low = cx + cy
                    col = {'m': me[3], 'M': me[5 - low], 'D': me[1], 's': st[4 - (low > 1)], 'S': st[5 if not low else 3], 'd': st[2]}[ch]; p[x, y] = rgb(col)
    im2 = Image.new('RGBA', (N, N)); q = im2.load()                             # a dark line round the corner shapes, inside the card
    for y in range(N):
        for x in range(N):
            if p[x, y][3] == 255: q[x, y] = p[x, y]; continue
            if any(0 <= x + a < N and 0 <= y + e < N and p[x + a, y + e][3] == 255 and min(x + a, y + e, last - x - a, last - y - e) > 3 for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))): q[x, y] = rgb(mix(gr[0], '05030a', .5))
            else: q[x, y] = p[x, y]
    return im2


def done(im, group, off=False):
    im = im.copy(); rim = frame(group)
    if off:                                                                   # the frame sleeps too, but keeps a breath of its colour
        p = rim.load()
        for y in range(N):
            for x in range(N):
                r, g, b_, a = p[x, y]
                if a == 255: v = (.3 * r + .59 * g + .11 * b_) * .62; p[x, y] = (round(r * .22 + v * .62), round(g * .22 + v * .62), round(b_ * .22 + v * .68 + 6), 255)
    im.alpha_composite(rim); return im


# ---- what is not earned yet -------------------------------------------------------------------------------------------------------------
SLEEP = ramp('0e0c18 1c1a2a 2e2b3e 434055 5c596e 7b788a 9f9caa')


def padlock():
    """The little lock of the achievements page, a size larger."""
    def f(q):
        q.lump(z=0, gloss=.6).limb(SILVER, (5, 9, 1.5), (5, 5.4, 1.5), (7.4, 2.8, 1.5), (10, 2.4, 1.5), (12.6, 2.8, 1.5), (15, 5.4, 1.5), (15, 9, 1.5))
        q.lump(z=3, gloss=.7, soft=1).slab(GOLD, [(2, 8), (18, 8), (18.4, 18), (16, 20), (4, 20), (1.6, 18)], rise=2.6); q.mark(8, 11, '2a1408', 4, 3); q.mark(9, 10, '2a1408', 2, 1); q.mark(9, 14, '2a1408', 2, 3)
    return model(f, INK, (21, 23))


def asleep(im, group):
    """The picture of one that is known but not earned: without its colours, dimmer, and with a lock on it."""
    out = Image.new('RGBA', (N, N)); p, q = im.load(), out.load()
    for y in range(N):
        for x in range(N):
            r, g, b_, _ = p[x, y]; v = (.30 * r + .59 * g + .11 * b_) / 255; k = .05 + .84 * v ** .92; q[x, y] = rgb(tone(SLEEP, k, x, y, .55))
    lay(out, padlock(), (40, 38), (1, 1), .6); return out


def veiled(group):
    """A hidden one: the curtain of the stage is drawn, and there is a lock on it. All of a group look the same."""
    _, gr, me, st = GROUPS[group]; cloth = ramp('120a18 1e1226 2e1c38 42294c 593a62 73507a 90709a'); cloth = [mix(a, e, .34) for a, e in zip(cloth, gr)]
    def f(x, y):
        u = (x - 4) / 56 * 7; i = int(u); v = u - i; k = .20 + .52 * max(0, math.sin(v * math.pi)) ** .8 - .18 * (y / 64) + .06 * math.sin(y * .22 + i); k -= .25 if abs(x - 32) < .9 else 0; return tone(cloth, k, int(x), int(y), .7)
    im = ground(f); p = im.load()
    for x in range(4, 60):                                                     # the valance with its fringe
        t = (x - 4) / 56 * 4; v = t - int(t); deep = 9 + round(5 * math.sin(v * math.pi))
        for y in range(4, deep + 5):
            j = deep - y; p[x, y] = rgb(mix(me[3], '241830', .35)) if j == 0 else rgb(mix(me[1], '241830', .35)) if j in (-1, -2, -3) and (x + j) % 2 else rgb(tone(cloth, .80 - .5 * abs(v - .5) - .25 * y / deep, x, y)) if j > 0 else p[x, y]
    shine(im, 32, 36, 24, mix(gr[5], 'ffffff', .1), .30); big = padlock().resize((21, 23)); lay(im, big, (21, 24), (2, 2), .6); return im
