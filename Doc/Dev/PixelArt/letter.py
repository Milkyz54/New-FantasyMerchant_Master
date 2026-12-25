"""The money lender's letter: Ah Pae himself, large, in four moods with his mouth shut and open, the paper he nails up, its stamps, the
row of hammers that counts the days, and the board on which he walks into town. The face is made like the heroes' (couple.py, heroes.py),
two dots to a drawn one. Packed into ApeLetter.png; ApeLetter.txt: name x y width height. UI/Ape/ApePictures reads both.
Run:  python3 letter.py
"""
import math, os, random, sys
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont
import couple, heroes, kit
from clay import Clay, noise
from collector import IRON, ROBE, SASH, SKIN
from couple import Body, Brush, GOLD, Head, Look, curve, dotted, hand
from forge import Fine, folds, hide, strands
from heroes import DAY, OX, OY, arm, band, cap, fist, neck, ring_, trunk
from kit import b, o, l, poly, mix
from leaves import ramp

SNOW_ = '6a6484 9890ac c4bcca e6e0e2 f8f4ee ffffff'.split(); WOOD_ = '2c1610 4c2a1a 74452a 9c6a3e c49458 e4c08a'.split(); JADE = '0e3a30 1c6450 34946c 6cc494 b4ecc4 f0fff4'.split()
MOODS = {'sweet': (1.2, .2, -2.4), 'cross': (-.2, 4.2, 1.2), 'hammer': (.2, 4.0, .6), 'laugh': (1.0, 0, -2.8)}                  # how the brows slope, how far they sink inwards


def look():
    q = Look(1, 'f0eee8', 'none', '6a3a1c', '9c2f34', 0); q.skin = couple.soft(SKIN); q.flush = couple.flush(SKIN, .30); q.glow = couple.flush(SKIN, .55); q.blush = 'f08a70'; q.hair = SNOW_; q.brow = 'f8f4ee'; q.line = '5a2020'; return q


def dress(f, g, q, mood):
    trunk(g, ROBE); g.g(-2, soft=6, flat=.6, tex=folds(.6, 80, 7, 30, 1)).ball(ROBE, 60, 122, 19, 17).ball(ROBE, 104, 122, 19, 17)
    g.g(8, flat=.6, tex=folds(.4, 88, 5, 26)).slab(SASH, [(84, 104), (92, 104), (97, 224), (85, 224)], rise=2.2, wide=5); [band(g, 13, [(x, 104), (x + 1, 150), (x + 3, 224)], GOLD, .8) for x in (84.4, 92.6)]
    for i in range(4): g.g(16, gloss=.9).ball(GOLD, 79 - i * .3, 126 + i * 13, 2.1); g.g(15, flat=.5).limb(SASH, (72, 126 + i * 13, 1.1), (79, 126 + i * 13, 1.1))
    g.g(12, flat=.7, tex=folds(.5, 6, 4, 20)).limb(ROBE, *curve((66, 101, 5), (76, 107, 5.4), (90, 107, 5.4), (100, 101, 5))); band(g, 17, [(66, 105), (76, 111), (90, 111), (100, 105)], GOLD, 1.0)
    if mood == 'hammer':                                                  # over the shoulder, the head of it beside his ear
        g.g(20, tex=hide(.5, 4, 14), flat=.9).limb(WOOD_, (88, 176, 3.8), (116, 112, 3.6), (141, 56, 3.6)); a = math.radians(-64.5); u, v = math.cos(a), math.sin(a); p = lambda t, s_: (141 + u * t - v * s_, 58 + v * t + u * s_)
        g.g(26, gloss=.6, flat=.75, soft=2, tex=hide(.4, 5, 7)).slab(IRON, [p(-13, -25), p(-13, 25), p(17, 25), p(17, -25)], rise=8, wide=12); [g.g(33, gloss=1, flat=.7).limb(GOLD, (*p(-13, s_), 2.3), (*p(17, s_), 2.3)) for s_ in (-19, 19)]; g.g(36, gloss=1).ball(GOLD, *p(2, 0), 6.0); g.g(40, gloss=.5).ball(ramp('5a2410 9a5414 cc8428'), *p(2, 0), 3)
        arm(g, ROBE, (106, 118), (113, 124), 24, up=(16, 15), r=(11, 9, 7)); g.g(30, gloss=.4).limb(SASH, (106, 116, 2.4), (118, 128, 2.4)); fist(g, q.skin, 111, 127, 50, -64, 1.08); arm(g, ROBE, (58, 120), (66, 150), 20, up=(23, 22), r=(12, 10, 8)); fist(g, q.skin, 72, 154, 40, 0, 1.0)
    elif mood == 'cross':                                                 # the bill in one hand, the other points at it
        g.g(36, flat=.5).slab(ramp('8a6038 b88c58 dcbc88 f0dcb0 fcf0d0 ffffff'), [(112, 112), (146, 106), (152, 150), (118, 157)], rise=1.4, wide=3); arm(g, ROBE, (104, 118), (124, 148), 26, up=(25, 24), r=(12, 10, 7.6)); g.g(33, gloss=.4).limb(SASH, (119, 151, 2.2), (129, 145, 2.2)); fist(g, q.skin, 130, 154, 48, 0, .95)
        arm(g, ROBE, (58, 120), (88, 143), 30, up=(25, 24), r=(12, 10, 7.6)); g.g(37, gloss=.4).limb(SASH, (86, 138, 2.2), (90, 149, 2.2)); g.g(42, soft=3, flat=.7, lit=.4).ball(q.skin, 97, 142, 7.4, 6.6); g.g(46, soft=1.6, flat=.8, lit=.38).limb(q.skin, (100, 139, 2.9), (108, 136.4, 2.7), (116, 134, 2.1)); [g.g(45 - i, soft=1.4, flat=.8, lit=.36).limb(q.skin, (102, 142 + i * 3, 2.3), (105, 143 + i * 3, 2.2)) for i in range(3)]
    else:                                                                 # an abacus on his arm, a coin between his fingers
        g.g(26, flat=.8, tex=hide(.5, 6, 10)).limb(WOOD_, (56, 150, 2.6), (102, 142, 2.6), (106, 164, 2.6), (60, 172, 2.6), (56, 150, 2.6))
        for i in range(4):
            x, y = 66 + i * 10.6, 150.6 - i * 1.8; g.g(25, flat=.7).limb(IRON, (x, y, .8), (x + 3.4, y + 19, .8)); [g.g(29, gloss=.8, soft=1).ball((GOLD, heroes.CRIMSON)[(i + j) % 2], x + 1 + t * 3, y + 3 + t * 14, 3.7, 2.9) for j, t in enumerate((.02, .48, .98))]
        arm(g, ROBE, (58, 120), (66, 158), 18, up=(24, 23), r=(12, 10, 8)); fist(g, q.skin, 60, 163, 40, 80, .95)
        arm(g, ROBE, (105, 118), (120, 138), 26, up=(24, 23), r=(12, 10, 7.4)); g.g(34, gloss=.4).limb(SASH, (114, 138, 2.2), (126, 137, 2.2)); hand(g, q.skin, 123, 130, -72, z=42, bend=.6, thumb=1); g.g(56, gloss=1.2).ball(GOLD, 128, 117, 7.6); g.g(60, gloss=.6).ball(GOLD[:4], 128, 117, 4.6)


def whiskers(h, open_):
    """Brows apart, everything white on his face: the beard from ear to ear, long in the middle, and two wings over the mouth."""
    c = h.c; low = 3.4 * open_
    for i in range(13):                                                   # the beard, in strands
        a = -78 + i * 13; m = 1 - abs(a) / 90; y0 = 24.5 - 13 * (abs(a) / 78) ** 1.6 + low * m; long = 11 + 25 * m ** 1.3; out = 2.5 + 3 * m
        P = [(*h.on(a, min(24, y0), 31)[:1], y0, h.on(a, min(24, y0), 31)[2], 6.2), (h.on(a, 20, 31)[0] + out, y0 + long * .5, h.on(a, 20, 31)[2] * .8, 6.4), (h.on(a, 20, 31)[0] + out - 3, y0 + long, h.on(a, 20, 31)[2] * .45, 1.4)]
        h.tube(c.lump(z=1 + (i % 2) + 2 * m, soft=2, flat=.72, tex=strands(1.1, 4.6, 26, i, .5)), SNOW_, curve(*P))
    for s_ in (-1, 1): h.tube(c.lump(z=8, soft=2, flat=.75, gloss=.1, tex=strands(1.0, 4, 18, 3 + s_, .5)), SNOW_, curve((33.0, 15.6, s_ * 1.5, 3.6), (32, 16.4, s_ * 9, 4.4), (27, 18.6, s_ * 18, 3.6), (22, 23.4, s_ * 25, 1.2)))
    h.ball(c.lump(z=9, soft=2, flat=.7, lit=.5), h.skin, 34.2, 11.4, 0, 4.4, 3.8, .6)


def topping(h, mood):
    slope, sink, up = MOODS[mood]; c = h.c; cap(h, SNOW_, 25, 8.6, 60, 92, .5, -5, strands(1.0, 4, 20, 2, .5)); cap(h, ROBE, 27, 9.6, 59, 62, 2, -6, folds(.4, 90, 10, 40, 2)); ring_(h, GOLD, 35.6, -13, 2.6, 5, 3); X, Y, Z = h.at(-3, -44, 0); c.lump(z=8, gloss=1).ball(GOLD, X, Y, 4.6); X, Y, Z = h.at(32, -17, 0); c.lump(z=Z * .8 + 6, gloss=.9).ball(GOLD, X, Y, 5.4); c.lump(z=Z * .8 + 10, gloss=1.6).ball(JADE, X, Y, 3.5)
    for s_ in (-1, 1): h.tube(c.lump(z=9, soft=2, flat=.75, tex=strands(1.0, 3.6, 16, 5 + s_, .5)), SNOW_, curve((31.5, 1.2 + sink + up, s_ * 6.5, 2.7), (28.6, -.6 + up - slope, s_ * 15, 3.4), (22, .6 + up - slope * 2.2, s_ * 24, 2.5), (18, 3.8 + up - slope * 2, s_ * 28, .9)))


def mouth(h, q, open_, mood):
    """Below the moustache: a line, or a mouth full of teeth, one of them gold."""
    px = kit.im.load(); k = h.c.k; X, Y, _ = h.at(30, 23.2, 0); x, y = round(X * k), round(Y * k); dot = lambda i, j, col: px.__setitem__((x + i, y + j), tuple(bytes.fromhex(col)) + (255,))
    if not open_: [dot(i, 0 if abs(i) > 1 else 1, 'a04a44') for i in range(-3, 4)] if mood in ('sweet', 'laugh') else [dot(i, 0, '7a2c2c') for i in range(-2, 4)]; return
    for j, (x0, x1) in enumerate(((-4, 5), (-4, 5), (-3, 4), (-2, 3))): [dot(i, j - 1, 'fff6e0' if j == 0 else 'c84a50' if j == 3 else '3a0c18') for i in range(x0, x1)]
    dot(1, -1, 'ffc83c'); dot(2, -1, 'ffc83c'); dot(1, 0, 'e09a20')


def bust(job):
    mood, open_ = job; f = Fine(couple.SW, couple.SH, couple.K); g = Body(f, OX, OY); q = look(); dress(f, g, q, mood); f.pose(0, 0, 0)
    h = Head(f, OX, OY, couple.TURN, 1 + (-5 if mood == 'laugh' else 2 if mood in ('cross', 'hammer') else 0), -1, eyes=0 if mood == 'laugh' else 1, smile=0); h.skin = q.skin; couple.hair = lambda *_: None; neck(f, q, h); on = couple.head(f, q, h, garland=False); whiskers(h, open_); topping(h, mood); f.fire(DAY); couple.swept_clean(f)
    b_ = Brush(h, on); [dotted(q, b_, s_, h.eyes) for s_ in (1, -1)]; mouth(h, q, open_, mood); return mood, open_, couple.grown(written(kit.im) if mood == 'cross' else kit.im)


def written(im):
    """The lines on the bill in his hand."""
    px = im.load()
    for y in range(66, 85):
        for x in range(63, 80):
            r_, g_, b_c, a = px[x, y]
            if not a or r_ < 225 or g_ < 205 or b_c < 150: continue
            if (y + (x - 63) // 7) % 3 == 0 and 64 < x < 78: px[x, y] = (184, 48, 44, 255) if y < 70 else (150, 104, 80, 255)
    return im


# ---- what lies round him ---------------------------------------------------------------------------------------------------------------
PAPER = ramp('8a5c34 b08048 cfa468 e4c48c f0daaa f8eac4 fff6dc'); INKY, RED, GREEN_ = '4a2c24', 'b02a28', '2e7a3c'
order, kinds = [], {}; NAIL = 214
def hold(name, im): order.append(name); kinds[name] = im


def tone(cols, v, x, y): v = v * (len(cols) - 1) + ((heroes_bayer[(y & 3) * 4 + (x & 3)] + .5) / 16 - .5) * .8; return tuple(bytes.fromhex(cols[max(0, min(len(cols) - 1, round(v)))])) + (255,)
heroes_bayer = (0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5)


def paper(w=326, h=220):
    """A sheet folded twice, torn along its foot, with the ring of a tea cup, held by one big nail."""
    kit.begin(w, h); im = kit.im; p = im.load(); dice = random.Random(5); foot = []; e = 0
    for x in range(w): e = max(-3, min(3, e + dice.choice((-1, 0, 0, 1)))); foot.append(h - 8 + e - (2 if x % 23 == 0 else 0))
    side = lambda y, k: 3 + round(1.4 * math.sin(y * .11 + k) + .9 * math.sin(y * .37 + k * 2))
    for y in range(8, h):
        for x in range(w):
            x0, x1 = side(y, 0), w - 1 - side(y, 2); top = 9 + (abs(x - w // 2) > w // 2 - 6) * 2
            if x < x0 + 3 and h > y - 3 and x0 + 2 < 0 or not (x0 <= x <= x1 and top <= y <= foot[x]): continue
            edge = min(x - x0, x1 - x, y - top, foot[x] - y); v = .80 + (noise(x / 26, y / 18, 3) - .5) * .20 + (noise(x / 3, y / 2.4, 7) - .5) * .07 - .10 * (y / h)
            for f in (78, 150): d = y - f; v += .10 if d == -1 else -.13 if d == 0 else -.05 if d == 1 else 0           # the folds
            r_ = math.hypot(x - 268, (y - 46)); v -= .13 if 16.5 < r_ < 19 and noise(x / 6, y / 6, 9) > .33 else .04 if r_ <= 16.5 and noise(x / 9, y / 9, 4) > .5 else 0
            v -= .34 if edge == 0 else .16 if edge == 1 else .07 if edge < 4 else 0; p[x, y] = tone(PAPER, v, x, y)
    for x in range(w):                                                    # the shadow under the torn foot
        for y in range(foot[x] + 1, min(h, foot[x] + 4)):
            if 5 < x < w - 5: p[x, y] = (20, 8, 16, 120 - (y - foot[x]) * 28)
    q = Clay(26, 26); n = q.lump(gloss=1.2, soft=1.4); n.ball(IRON, 13, 12, 9, 8.4, rz=6); n = q.lump(z=7, gloss=1.4); n.ball(IRON, 12, 10.6, 5, 4.6, rz=3); q.fire(); sh = Image.new('RGBA', (26, 26)); ImageDraw.Draw(sh).ellipse((6, 7, 25, 24), fill=(40, 16, 20, 110)); im.alpha_composite(sh, (NAIL - 12, 2)); im.alpha_composite(kit.im, (NAIL - 13, 0)); hold('paper', im)


def words(text, size): font = ImageFont.truetype(os.path.join(kit.OUT, 'MerchantPixel.ttf'), size); x0, y0, x1, y1 = font.getbbox(text); im = Image.new('L', (x1 - x0, y1 - y0)); d = ImageDraw.Draw(im); d.fontmode = '1'; d.text((-x0, -y0), text, font=font, fill=255); bold = Image.new('L', (im.width + 1, im.height)); bold.paste(im, (1, 0)); bold.paste(255, (0, 0), im); return bold


def stamp(name, lines, ink, lean=8, seed=1):
    """Pressed on in a hurry: a double border, big letters, and ink missing where the paper was dry."""
    rows = [words(t, 20) for t in lines]; w = max(r.width for r in rows) + 18; h = sum(r.height + 4 for r in rows) + 12; m = Image.new('L', (w, h)); d = ImageDraw.Draw(m); d.rectangle((0, 0, w - 1, h - 1), outline=255, width=2); d.rectangle((4, 4, w - 5, h - 5), outline=255); y = 8
    for r in rows: m.paste(r, ((w - r.width) // 2, y)); y += r.height + 4
    m = m.resize((w * 4, h * 4), 0).rotate(lean, expand=True, resample=Image.NEAREST); m = m.resize((m.width // 4, m.height // 4), Image.BOX); im = Image.new('RGBA', m.size); p, a = im.load(), m.load()
    for y in range(m.height):
        for x in range(m.width):
            if a[x, y] < 112: continue
            dry = noise(x / 7, y / 5, seed) * .7 + noise(x / 1.7, y / 1.7, seed + 4) * .3
            if dry > .86: continue
            p[x, y] = tuple(bytes.fromhex(ink if dry < .58 else mix(ink, 'e8c890', .30))) + (255,)
    hold('stamp-' + name, im)


def hammers():
    """One hammer for each day: asleep, or swung. The fourth is a house that does not like it."""
    for on in (0, 1):
        q = Clay(24, 24); G, I, W_ = (GOLD, IRON, WOOD_) if on else [ramp('8a6a48 a88458 c09c6c ccac7c d8bc8c e4cc9c')] * 3; k = q.lump(gloss=.3 * on); k.limb(W_, (6, 21, 1.8), (14.6, 9, 1.8)); k = q.lump(z=4, gloss=.7 * on); k.slab(I, [(7.4, 4.6), (12.6, .8), (22.4, 11.4), (17.6, 15.6)], rise=2.2); k = q.lump(z=8, gloss=on); k.ball(G, 15, 8, 2.4, rz=1.6); q.fire(); hold(f'day-{on}', kit.im)
        q = Clay(26, 26); C = ramp('6a4a34 946c48 bc9466 dcbc88 f4dcac fff4d4') if on else ramp('8a6a48 a88458 c09c6c ccac7c d8bc8c e4cc9c'); R_ = ROBE if on else C; w = q.lump(); w.slab(C, [(5, 12), (21, 12), (21, 24), (5, 24)], rise=1.4); r_ = q.lump(z=3, gloss=.4 * on); r_.slab(R_, [(13, 1.6), (25, 13), (1, 13)], rise=1.8)
        if on: [q.mark(x, y, '2a0e14', 1, 1) for x, y in ((13, 3), (12, 4), (12, 5), (13, 6), (14, 7), (14, 8), (13, 9), (12, 10), (11, 11), (12, 12), (12, 13), (13, 14), (10, 11), (15, 8), (16, 9))]; q.mark(8, 16, '2a0e14', 2, 3); q.mark(16, 16, '2a0e14', 2, 3); q.mark(10, 21, '2a0e14', 6, 1); q.mark(9, 22, '2a0e14', 1, 1); q.mark(16, 22, '2a0e14', 1, 1)
        else: q.mark(8, 16, 'a88458', 2, 3); q.mark(16, 16, 'a88458', 2, 3); q.mark(11, 20, 'a88458', 4, 1)
        q.fire(); hold(f'smash-{on}', kit.im)


def board(w=276, h=40):
    """A plank on two chains; he walks along its upper edge."""
    kit.begin(w, h); p = kit.im.load()
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y)
            if min(x, w - 1 - x) + min(y, h - 1 - y) < 3: continue
            v = .42 + (noise(x / 34, y / 2.6, 2) - .5) * .44 + (.20 if y in (2, 3) else 0) - (.20 if y > h - 5 else 0); p[x, y] = tuple(bytes.fromhex('1a0c12' if e == 0 else GOLD[3] if e == 1 and y < h // 2 else GOLD[1] if e == 1 else '2a1410' if e == 2 else '000000')) + (255,) if e < 3 else tone(WOOD_[:5], v, x, y)
    for x in (9, w - 10): o(x, h // 2, 3, 3, '1a0c12'); o(x, h // 2, 2, 2, GOLD[3]); b(x - 1, h // 2 - 1, 1, 1, GOLD[5])
    hold('board', kit.im)


def poofs():
    for f in range(4):
        q = Clay(64, 40); r_ = (4, 7, 6, 3)[f]; far = (8, 16, 23, 27)[f]
        for i in range(9): a = math.radians(i * 40 + 8); q.lump(z=i % 3, soft=2).ball(ramp('a08468 c4a884 e0c8a0 f4e4c4 fffaec ffffff'), 32 + math.cos(a) * far, 20 + math.sin(a) * far * .52, r_ * (1 - .18 * (i % 3)), rz=r_)
        q.fire(); hold(f'poof-{f}', kit.im)


def pack(sheet='ApeLetter'):
    wide = 1024; x = y = tall = 0; at = {}
    for n in sorted(order, key=lambda k: (-kinds[k].height, -kinds[k].width)):
        w, h = kinds[n].size
        if x + w + 2 > wide: x, y, tall = 0, y + tall + 2, 0
        at[n] = (x, y); x += w + 2; tall = max(tall, h)
    high = (y + tall + 4) // 4 * 4; out = Image.new('RGBA', (wide, high)); [out.paste(kinds[n], q) for n, q in at.items()]; out.save(os.path.join(kit.OUT, sheet + '.png'), optimize=True)
    with open(os.path.join(kit.OUT, sheet + '.txt'), 'w') as f: f.writelines('%s %d %d %d %d\n' % (n, *at[n], *kinds[n].size) for n in order)
    print(len(order), 'pictures,', wide, 'x', high)


def main():
    with Pool(4) as pool: done = pool.map(bust, [(m, k) for m in MOODS for k in (0, 1)])
    [hold(f'ape-{m}-{k}', im) for m, k, im in done]; paper()
    for n, lines, ink in (('tiny', ['TINY', 'REMINDER'], RED), ('waiting', ['STILL', 'WAITING'], RED), ('last', ['LAST CALL'], RED), ('hammer', ['HAMMER', 'DAY'], RED), ('smash', ['TOMORROW:', 'SMASH'], RED), ('paid', ['PAID'], GREEN_), ('nogold', ['NO GOLD?'], RED)): stamp(n, lines, ink, -8 if n in ('waiting', 'smash') else 9, len(n))
    hammers(); board(); poofs(); pack()


if __name__ == '__main__': main()
