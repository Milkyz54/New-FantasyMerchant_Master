"""The trophy hall: the second leaf of the achievements page. The same walnut, brass, damask and velvet as the first one (Doc/Dev/PixelArt/honours.py, whose
wall, frame, corners and ribbon are used as they are), and on the wall lit niches for the trophies, a list of the groups and a large plaque for the chosen
one. And the plaques that come down when a trophy is earned. Writes TrophyHall.png/.txt; TrophyPage.cs and TrophyToast.cs use the same places.
    trophy_hall.py
"""
import math, os, random, sys
from PIL import Image, ImageDraw
import card
from card import GOLD, SCARLET, IRON, TEAL, BLUE, INK, model, rgb
import studio, kit, honours as H
from honours import WALL, VELVET, WALNUT, tone, dot, W
from clay import noise
from kit import b, o
from leaves import ramp

HIGH = H.H
LIST, HEAD, FILTERS, VIEW, PLAQUE = (26, 58, 142, 31, 32.4), (174, 58, 334, 46), (174, 108, 334, 18), (174, 130, 334, 280), (514, 58, 198, 352)
TILE, PITCH, NICHE = (81, 136), (81, 138), (74, 88)
pieces = {}


def hold(name, im): pieces[name] = im; return im
def blank(w, h): return Image.new('RGBA', (w, h))
WOODS = ('1a0d17', '241320', '2c1826', '36202c', '442a34')


def panel(im, x0, y0, w, h, tint=None, cut=6, far=(.5, .2), strong=.3, line=(GOLD[3], GOLD[2], GOLD[1]), seed=4, light=1.0):
    """A panel of dark wood in a gilt line with cut corners, as the shelves of the first leaf; far: where the light falls."""
    p = im.load()
    for y in range(y0, y0 + h):
        for x in range(x0, x0 + w):
            ex, ey = min(x - x0, x0 + w - 1 - x), min(y - y0, y0 + h - 1 - y); e = min(ex, ey); k = ex + ey
            if k < cut: continue
            if e == 0 or k < cut + 2: dot(p, x, y, '0a0510'); continue
            if e == 1 or k < cut + 4: dot(p, x, y, line[0] if y < y0 + h * .5 else line[1]); continue
            if e == 2 or k < cut + 6: dot(p, x, y, line[2]); continue
            if e == 3: dot(p, x, y, '12080e'); continue
            g = .5 + (noise(x * .05, y * .8, seed) - .5) * .5; near = max(0, 1 - math.hypot((x - x0 - w * far[0]) / (w * .8), (y - y0 - h * far[1]) / (h * .9)))
            base = tone(WOODS, (g * .5 + near * .45 - (y - y0) / h * .12) * light, x, y); dot(p, x, y, kit.mix(base, tint, strong * near + .08) if tint else base)


def bed(im, x, y, w, h, caps=True):
    """The brass bed of a bar."""
    d = ImageDraw.Draw(im); r = lambda x0, y0, ww, hh, col: d.rectangle((x0, y0, x0 + ww - 1, y0 + hh - 1), fill=rgb(col))
    r(x - 3, y - 3, w + 6, h + 6, '0a0510'); r(x - 2, y - 2, w + 4, h + 4, GOLD[2]); r(x - 2, y - 2, w + 4, 1, GOLD[4]); r(x - 2, y + h + 1, w + 4, 1, GOLD[1]); r(x - 1, y - 1, w + 2, h + 2, '0a0510'); r(x, y, w, h, '22141e'); r(x, y, w, max(1, h // 3), '150a13'); r(x, y + h - 1, w, 1, '34222c')
    if caps:
        for x_ in (x - 5, x + w + 1): d.ellipse((x_, y - 2, x_ + 4, y + h + 1), fill=rgb('0a0510')); d.ellipse((x_, y - 1, x_ + 3, y + h), fill=rgb(GOLD[2])); d.line((x_ + 1, y, x_ + 1, y + h // 2), fill=rgb(GOLD[4]))


def flow(name, w, h, cols):
    im = blank(w, h); p = im.load()
    for x in range(w):
        for y in range(h): dot(p, x, y, tone(cols, .78 - .5 * abs((y + .5) / h - .32) * 1.5 + .05 * math.sin(x * .35 + y), x, y, .5))
        dot(p, x, 0, cols[-1] if x % 7 else cols[-2])
    hold(name, im)


# ---- the leaf ------------------------------------------------------------------------------------------------------------------------------

def leaf():
    kit.begin(W, HIGH); random.seed(11); H.frame(); im = kit.im; H.wall(im.load(), 20, 38, W - 20, HIGH - 20); p = im.load()
    for cx, cy, r, k in ((98, 210, 170, .05), (341, 150, 230, .09), (613, 130, 180, .11)):                                                                    # warm lamps over each part
        for y in range(38, HIGH - 20):
            for x in range(20, W - 20):
                near = max(0, 1 - math.hypot((x - cx) / r, (y - cy) / (r * 1.1))) ** 1.5 * k * 5
                if near > .03 and (H.BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16 < near * 1.6: q = p[x, y]; p[x, y] = tuple(min(255, int(q[i] + (22, 11, 8)[i] * near * 1.4)) for i in range(3)) + (255,)
    x, y, w, h = VIEW; panel(im, x - 4, y - 4, w + 8, h + 8, '4a2440', 6, (.45, .1), .25, light=.55)                                                                      # the cabinet the niches stand in
    x, y, w, h = HEAD; panel(im, x - 4, y - 2, w + 8, h, '7a4a20', 6, (.1, .3), .32); bed(im, x + 42, y + 29, 280, 8)
    plaque(im, *PLAQUE)
    parts = H.corners(); [im.alpha_composite(part, at) for part, at in zip(parts, ((2, 20), (W - 48, 20), (2, HIGH - 48), (W - 48, HIGH - 48)))]; im.alpha_composite(H.crest(), (W // 2 - 160, 0)); hold('leaf', im)


def plaque(im, x0, y0, w, h):
    """The large plaque of the chosen trophy: a velvet niche in a carved gilt frame, room for the words, and a little brass rail at the bottom."""
    panel(im, x0, y0, w, h, '6a2c4c', 8, (.5, .22), .42, seed=9); p = im.load(); cx, cy = x0 + w // 2, y0 + 78; r = 72
    for y in range(cy - r, cy + r):
        for x in range(cx - r, cx + r):
            e = min(x - cx + r, cx + r - 1 - x, y - cy + r, cy + r - 1 - y); up = (x - cx) + (y - cy) < 0
            if e == 0: dot(p, x, y, '0a0510')
            elif e < 6: t = (e + .5) / 6; k = .32 + .5 * math.sin(t * math.pi) + (.16 if up else -.14) + (.10 if (x + y) % 9 < 3 and 2 <= e <= 4 else 0); dot(p, x, y, tone(GOLD, k, x, y, .4))
            elif e == 6: dot(p, x, y, '0a0510')
            else: d = math.hypot(x - cx, (y - cy + 20)) / 92; fold = math.sin((x - cx) * .30) * .05; dot(p, x, y, tone(VELVET, .58 - .44 * d + fold, x, y, .8))
    for sx in (-1, 1):
        for sy in (-1, 1): gem = model(lambda q: (q.lump(gloss=1).ball(GOLD, 7, 7, 6, rz=4), q.lump(z=5, gloss=1.4).ball(SCARLET, 7, 7, 3.4, rz=3), q.mark(5, 5, 'ffd8c0', 1, 1)), size=(14, 14)); im.alpha_composite(gem, (cx + sx * (r - 4) - 7, cy + sy * (r - 4) - 7))
    for x in range(x0 + 20, x0 + w - 20): k = 1 - abs(x - cx) / (w / 2 - 20); (k > .05) and (dot(p, x, y0 + 219, GOLD[3] if k > .35 else GOLD[2]), dot(p, x, y0 + 220, GOLD[1]))                          # a thread with a gem under the name
    im.alpha_composite(model(lambda q: (q.lump(gloss=1).ball(GOLD, 6, 6, 5, rz=3), q.lump(z=4, gloss=1.4).ball(SCARLET, 6, 6, 2.8, rz=2)), size=(12, 12)), (cx - 6, y0 + 214))
    d = ImageDraw.Draw(im); d.rectangle((x0 + 10, y0 + h - 44, x0 + w - 11, y0 + h - 10), fill=rgb('12080e')); d.rectangle((x0 + 10, y0 + h - 44, x0 + w - 11, y0 + h - 44), fill=rgb(GOLD[1])); d.rectangle((x0 + 10, y0 + h - 10, x0 + w - 11, y0 + h - 10), fill=rgb(GOLD[1]))


def tabs():
    """Two velvet pennants that stand up behind the frame: the chosen one is red and higher, the other dark."""
    for on in (True, False):
        w, h = 92, 28; im = blank(w, h); p = im.load(); cols = VELVET if on else ramp('120a12 1c101a 281824 342030 42283a 543448 6c465c'); top = 0 if on else 4
        for y in range(top, h):
            for x in range(w):
                e = min(x, w - 1 - x, y - top); k = min(x, w - 1 - x) + (y - top)
                if k < 5: continue
                if e == 0 or k < 7: dot(p, x, y, '0a0510'); continue
                if e == 1 or k < 9: dot(p, x, y, GOLD[4 if on else 2]); continue
                if e == 2: dot(p, x, y, GOLD[1 if on else 0]); continue
                dot(p, x, y, tone(cols, (.62 if on else .5) - .3 * (y - top) / h + .08 * math.sin(x * .5), x, y, .7))
        hold('tab-on' if on else 'tab-off', im)


def rows():
    """A line in the list of groups."""
    _, _, w, h, _ = LIST
    for name, tint, strong, line, light in (('row-off', '30203c', .15, (GOLD[1], GOLD[1], GOLD[0]), .62), ('row-over', '5a3a50', .35, (GOLD[2], GOLD[2], GOLD[1]), .95), ('row-on', 'a83040', .72, (GOLD[5], GOLD[3], GOLD[2]), 1.25)):
        im = blank(w, h); panel(im, 0, 0, w, h, tint, 5, (.15, .4), strong, line, 7, light); hold(name, im)
    for name, on in (('chip-off', False), ('chip-on', True)):
        im = blank(108, 18); panel(im, 0, 0, 108, 18, 'd08830' if on else '30203c', 4, (.5, .2), .75 if on else .12, (GOLD[5], GOLD[3], GOLD[2]) if on else (GOLD[1], GOLD[1], GOLD[0]), 5, 1.2 if on else .6); hold(name, im)


def niches():
    """The niche of one trophy: lit when it is earned, dusky when not, and the plate under it."""
    w, h = NICHE; r = w / 2
    for name, lit in (('niche-on', 1), ('niche-off', 0)):
        im = blank(w, h); p = im.load(); cols = ramp('1a0a12 361322 5a2034 86343c b45c40 dc9450 fcd484') if lit else ramp('0c0812 14101e 1c162a 261e36 322844 403454 504266')
        for y in range(h - 8):
            for x in range(w):
                u, v = x - r + .5, y + .5; arch = 9 * (abs(u) / r) ** 2.2; e = min(x, w - 1 - x, v - arch)
                if e < 0: continue
                if e < 1: dot(p, x, y, '0a0510'); continue
                if e < 2: dot(p, x, y, GOLD[4 if u < 0 else 3] if lit else GOLD[1]); continue
                if e < 3: dot(p, x, y, GOLD[1] if lit else GOLD[0]); continue
                cone = max(0, 1 - abs(u) / (12 + y * .7)); dot(p, x, y, tone(cols, .10 + (.72 if lit else .5) * cone * (1 - y / h * .7) + .1 * max(0, 1 - y / 14), x, y, .9))
        for x in range(w):                                                                                                                                       # the ledge
            for y in range(h - 9, h): j = y - h + 9; dot(p, x, y, '0a0510' if x in (0, w - 1) or j == 8 else tone(GOLD if lit else ramp('2a1418 3e2020 543028 6c4430 88603c a88050'), (.95, .8, .62, .5, .4, .3, .22, .14)[j], x, y, .3))
        hold(name, im)
    for name, line in (('plate-on', GOLD), ('plate-off', ramp('2a1418 3e2020 543028 6c4430 88603c a88050'))):
        im = blank(78, 40); panel(im, 0, 0, 78, 40, '5a3020' if name == 'plate-on' else None, 4, (.5, .1), .5, (line[3], line[2], line[1]), 3, .9); hold(name, im)
    w, h = 78, 88                                                                                                                                                    # the light round the chosen one, four breaths
    for f in range(4):
        im = blank(w, h); p = im.load(); a = (1, .82, .62, .82)[f]
        for y in range(h):
            for x in range(w):
                e = min(x, w - 1 - x, y, h - 1 - y); k = min(x, w - 1 - x) + min(y, h - 1 - y)
                if k < 3: continue
                corner = min(x, w - 1 - x) < 16 and min(y, h - 1 - y) < 16
                if e < 2: dot(p, x, y, GOLD[5] if corner else GOLD[4], int(255 * (1 if corner else a * .85)))
                elif e == 2: dot(p, x, y, GOLD[2], int(210 * a))
        hold(f'chosen-{f}', im)
    im = blank(66, 7); bed(im, 3, 3, 60, 1, False); hold('thin-bed', im.crop((0, 0, 66, 7))); im = blank(62, 7); d = ImageDraw.Draw(im); d.rectangle((0, 0, 61, 6), fill=rgb('0a0510')); d.rectangle((1, 1, 60, 5), fill=rgb(GOLD[1])); d.rectangle((2, 2, 59, 4), fill=rgb('1a0e16')); hold('thin-bed', im); im = blank(168, 14); bed(im, 5, 3, 158, 8); hold('wide-bed', im)


def small():
    flow('flow-gold', 280, 8, ramp('7c3c10 b8691c e49c34 fcd060 fff2b0')); flow('flow-thin', 58, 3, ramp('7c3c10 b8691c e49c34 fcd060 fff2b0')); flow('flow-green', 158, 8, ramp('124028 1e6c38 3c9c48 7ccc58 d4f48c'))
    im = blank(8, 272); d = ImageDraw.Draw(im); d.rectangle((1, 0, 6, 271), fill=rgb('0a0510')); d.rectangle((2, 1, 5, 270), fill=rgb(GOLD[1])); d.rectangle((3, 2, 4, 269), fill=rgb('1a0e16')); hold('rail', im)
    hold('knob', model(lambda q: (q.lump(gloss=.9, soft=1).limb(GOLD, (6, 6, 5), (6, 30, 5)), q.lump(z=5, gloss=1.4).ball(SCARLET, 6, 18, 3.2, 4.2, rz=3), [q.mark(3, y, GOLD[1], 7, 1) for y in (9, 11, 25, 27)]), size=(13, 37)))
    hold('tick', model(lambda q: q.lump(gloss=.8, soft=1).limb(ramp('0e3a1c 1c6430 34943c 6cc44c b4ec78 ecffc0'), (3, 8, 2), (7, 12, 2.2), (14, 3, 2)), size=(17, 16)))
    hold('lock', H.kinds['lock'] if 'lock' in H.kinds else blank(14, 15)); hold('star', model(lambda q: q.lump(gloss=1, soft=1).slab(GOLD, [(8 + math.sin(i * math.pi / 5) * (7 if i % 2 == 0 else 3.1), 8.4 - math.cos(i * math.pi / 5) * (7 if i % 2 == 0 else 3.1)) for i in range(10)], rise=2.4), size=(16, 16)))
    for f in range(4):                                                                                                                                              # a spark that opens and goes out
        n = (1, 3, 6, 4)[f]; im = blank(15, 15); d = ImageDraw.Draw(im); d.line((7 - n, 7, 7 + n, 7), fill=rgb('ffe89c' if f < 3 else 'f0a848')); d.line((7, 7 - n, 7, 7 + n), fill=rgb('ffe89c' if f < 3 else 'f0a848')); d.rectangle((6, 6, 8, 8), fill=rgb('fffbe4')) if 0 < f < 3 else None; hold(f'spark-{f}', im)
    for f, (rx, face) in enumerate(((7, 1), (5.4, 1), (2.4, 1), (1, 0), (2.4, 0), (5.4, 0))):                                                                                   # a gold coin that turns
        def one(q, rx=rx, face=face):
            q.lump(gloss=1, soft=1).ball(GOLD, 8, 8, max(1.4, rx), 7, rz=2.4)
            if rx > 4: q.lump(z=3, gloss=1).slab(GOLD[1:] + GOLD[5:], [(8 + math.sin(i * math.pi / 4) * (rx * .62 if i % 2 == 0 else rx * .22), 8 - math.cos(i * math.pi / 4) * (4.4 if i % 2 == 0 else 1.5)) for i in range(8)], rise=1)
        hold(f'coin-{f}', model(one, size=(16, 16)))
    for i, cols in enumerate(('dc5c48 8c1c28', 'f8cc60 b06c1c', '74d0b4 1e6e6c', 'ac98e8 543c94', 'fcb4c4 c84a78', '82b4ec 2c50a0')):                                                    # paper that flutters down
        a, e = cols.split()
        for f in range(3): im = blank(5, 5); d = ImageDraw.Draw(im); d.rectangle(((0, 1, 4, 3), (1, 1, 3, 3), (1, 0, 3, 4))[f], fill=rgb(a)); d.line(((0, 3, 4, 3), (3, 1, 3, 3), (1, 4, 3, 4))[f], fill=rgb(e)); hold(f'paper-{i}-{f}', im)


# ---- when one is earned -----------------------------------------------------------------------------------------------------------------

def rays(name, size, cols, n, frames, reach):
    """Soft rays round a trophy; they turn by half a ray from the first picture to the last, so the round is endless."""
    for f in range(frames):
        im = blank(size, size); p = im.load(); m = size / 2 - .5
        for y in range(size):
            for x in range(size):
                d = math.hypot(x - m, y - m) / (size / 2)
                if d >= reach: continue
                a = (math.atan2(y - m, x - m) / math.tau * n + f / frames) % 1; k = (1 - d / reach) ** 1.2 * (1 if a < .5 else .42); col = tone(cols, k, x, y, .6); q = k * 1.5 - (H.BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16 * .6
                if q > .12: dot(p, x, y, col, 255 if q > .5 else 190 if q > .3 else 110)
        hold(f'{name}-{f}', im)


def boards():
    """plain: a walnut board with a gilt edge; loud: red velvet with a crown; last: the great one, for the trophy of all trophies."""
    im = blank(300, 84); panel(im, 0, 0, 300, 84, 'a8642c', 7, (.14, .4), .5, (GOLD[5], GOLD[3], GOLD[1]), 6, 1.15); hold('board-plain', im)
    w, h = 324, 112; im = blank(w, h); q = blank(w, 96); panel(q, 0, 0, w, 96, 'c03040', 9, (.16, .4), .75, (GOLD[5], GOLD[4], GOLD[2]), 6, 1.3); im.alpha_composite(q, (0, 16)); d = ImageDraw.Draw(im)
    for k, col in ((5, GOLD[2]), (6, GOLD[4])): d.rectangle((k, 16 + k, w - 1 - k, h - 1 - k), outline=rgb(col))
    for x in range(20, w - 12, 20): o_ = (x, h - 4); d.ellipse((o_[0] - 2, o_[1] - 2, o_[0] + 1, o_[1] + 1), fill=rgb(GOLD[4]))
    crown = H.crest().crop((128, 0, 192, 23)); im.alpha_composite(crown, (w // 2 - 32, 0)); hold('board-loud', im)
    w, h = 420, 236; im = blank(w, h); q = blank(w - 20, h - 40); panel(q, 0, 0, w - 20, h - 40, '5a3494', 12, (.5, .3), .8, (GOLD[5], GOLD[4], GOLD[2]), 6, 1.35); im.alpha_composite(q, (10, 34)); d = ImageDraw.Draw(im)
    for k, col in ((6, GOLD[1]), (7, GOLD[4]), (9, GOLD[2])): d.rectangle((10 + k, 34 + k, w - 11 - k, h - 7 - k), outline=rgb(col))
    for part, at in zip(H.corners(), ((6, 30), (w - 52, 30), (6, h - 48), (w - 52, h - 48))): im.alpha_composite(part, at)
    im.alpha_composite(H.crest(), (w // 2 - 160, 0)); hold('board-last', im)
    for name, cols in (('ray', ramp('7a3c14 b46820 e8a038 fcd068 fff2b4')), ('royal', ramp('4a2a7c 7c4cb0 c07ccc f4b4c8 fff4d8'))): rays(name, 120 if name == 'ray' else 200, cols, 12 if name == 'ray' else 16, 6, 1)
    im = blank(60, 112); p = im.load()                                          # a slanting band of light in three steps, and a thin one after it
    for y in range(112):
        for x in range(60):
            at = x - (111 - y) // 3; k = 64 if 8 <= at < 13 else 40 if 5 <= at < 16 else 20 if 2 <= at < 19 else 30 if 21 <= at < 23 else 0
            if k: dot(p, x, y, 'fff6d0', k)
    hold('glint', im)


def pack():
    wide = 1024; x = y = tall = 0; at = {}
    for n in sorted(pieces, key=lambda k: (-pieces[k].height, -pieces[k].width)):
        w, h = pieces[n].size
        if x + w + 2 > wide: x, y, tall = 0, y + tall + 2, 0
        at[n] = (x, y); x += w + 2; tall = max(tall, h)
    out = blank(wide, (y + tall + 4) // 4 * 4); [out.paste(pieces[n], q) for n, q in at.items()]; here = os.path.join(studio.ROOT, 'Assets', 'Achievements', 'Resources', 'Achievements'); out.save(os.path.join(here, 'TrophyHall.png'), optimize=True)
    open(os.path.join(here, 'TrophyHall.txt'), 'w', encoding='utf-8', newline='\n').writelines('%s %d %d %d %d\n' % (n, *at[n], *pieces[n].size) for n in pieces); print(len(pieces), 'pictures', out.size)


def main(): H.badge(False); H.icons() if 'lock' not in H.kinds else None; leaf(); tabs(); rows(); niches(); small(); boards(); pack()


if __name__ == '__main__': main()
