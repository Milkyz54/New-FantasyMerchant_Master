"""The hall of heroes: the window in which the player chooses who goes out. A stage for the hero who is looked at, in the light of their
grade, and a card for each of the seven, with an eighth for Zincrae, who calls them. Made of the same wood, brass and velvet as the
achievements (honours.py). Packed into Muster.png; Muster.txt: name x y width height. UI/Heroes/MusterPictures reads both.
HeroActiveSwapPanel.cs uses the same places as the numbers below.
Run:  python3 muster.py
"""
import math
from PIL import Image, ImageDraw
import kit, honours as hh
from kit import b, c, mix
from clay import Clay, noise
from leaves import ramp
from honours import W, H, GOLD, SILVER, BRONZE, IRON, SCARLET, LEAFY, WALNUT, BEAM, start, hold, tone, dot
from ui import WALNUT

ARCH = (40, 54, 212, 244)                                   # the opening of the stage
PLATE = (26, 310, 240, 110)
CARD, WINDOW = (102, 174), (6, 6, 90, 104)                  # a card, and the place of the portrait on it
CARDS = (290, 60, 107, 180)                                 # the first card, and the steps to the next
LIGHTS = [ramp('0c121c 162030 22384c 34566c 527c90 7aa6b4 a8cccc d6e6d8 f4f6e6 ffffff'), ramp('0a1026 10183c 16265c 1e3c84 2a5cae 3e86d0 66b0e8 9cd4f4 d0f0fc ffffff'),
          ramp('160a28 22103c 361858 542480 7c36a8 a850c4 d078d0 eca4dc fcd4ec ffffff'), BEAM, ramp('0a0c24 141238 241e58 3c2e80 5a48a4 7c70c4 a4a4dc c8d0ee e8f0fc ffffff')]
VIOLET, STEEL, NIGHT = ramp('1e0a30 3c1658 6a2a90 a04cc4 d08ae8 f8d8ff'), ramp('0c1a34 1c3660 2e5c94 4c8cc4 8cc4e8 e8f8ff'), ramp('0e0c26 221e4a 3e3678 6458a8 9c94d4 e4e0ff')
METALS = [BRONZE, STEEL, VIOLET, GOLD, NIGHT]
GEMS = [SILVER, ramp('0a1834 143058 1e5080 2e7cac 58b0d0 a8e4ec'), ramp('2a0c40 541a78 8430b0 b45cdc dc9cf4 fce4ff'), SCARLET, ramp('0a2430 14485c 1e7c88 40b4b4 88e4d4 e4fff4')]


def hall():
    start('hall', W, H); hh.frame(); p = kit.im.load(); hh.wall(p, 20, 38, W - 20, H - 20); x0, y0, w, h = ARCH; r = w / 2; right = x0 + w + 20
    for y in range(38, y0 + h):
        for x in range(20, right):
            u, v = x - x0 - r + .5, y - y0 - r + .5; d = math.hypot(u, v) if v < 0 else abs(u)
            if d < r: p[x, y] = (0, 0, 0, 0)
            elif d < r + 8: k = (d - r) / 8; n = 0 if v >= 0 else int(math.degrees(math.atan2(v, u)) * 1.6) % 8; dot(p, x, y, GOLD[0] if k < .12 or k > .9 else tone(GOLD, .35 + .5 * math.sin(k * math.pi) + (.12 if n < 4 else -.08) - .18 * (u > 0), x, y, .5))
    im = kit.im; tall = hh.stage(p); cut = 268 - (y0 + h - 66); column = Image.new('RGBA', (24, 268 - cut)); column.paste(tall.crop((0, 0, 24, 116)), (0, 0)); column.paste(tall.crop((0, 116 + cut, 24, 268)), (0, 116))      # a shorter column than next door
    [im.alpha_composite(column, (at, 66)) for at in (x0 - 18, x0 + w - 6)]
    for y in range(y0 + h - 2, 420):                                       # the front of the stage
        for x in range(20, right + 2):
            j = y - (y0 + h - 2)
            if j < 8: dot(p, x, y, tone(GOLD, (.9, .75, .6, .5, .4, .3, .2, .08)[j], x, y, .3)); continue
            e = min(x - 20, right + 1 - x, 419 - y); k = .30 + .22 * noise(x * .5, y * .06, 8) + (.05 if x % 22 else -.25); dot(p, x, y, tone(WALNUT[:5], k, x, y) if e > 1 else WALNUT[0])
    kit.im = im; kit.d = ImageDraw.Draw(im); x, y, w, h = PLATE
    b(x, y, w, h, '0a0510'); b(x + 1, y + 1, w - 2, h - 2, GOLD[3]); b(x + 1, y + 1, w - 2, 1, GOLD[5]); b(x + 2, y + h - 2, w - 3, 1, GOLD[1]); b(x + 2, y + 2, w - 4, h - 4, GOLD[1]); b(x + 3, y + 3, w - 6, h - 6, '12080e')
    for yy in range(y + 4, y + h - 4):
        for xx in range(x + 4, x + w - 4): dot(p, xx, yy, tone(('1c0d16', '28121c', '361824', '46202c'), .9 - (yy - y) / h * .8 + (noise(xx * .06, yy * .7, 5) - .5) * .4, xx, yy))
    b(x + 8, y + 41, w - 16, 1, GOLD[1]); b(x + 8, y + 42, w - 16, 1, '0a0510')
    im.alpha_composite(hh.swag(ARCH[2] + 16), (ARCH[0] - 8, 40)); parts = hh.corners(); [im.alpha_composite(part, at) for part, at in zip(parts, ((2, 20), (W - 48, 20), (2, H - 48), (W - 48, H - 48)))]; im.alpha_composite(hh.crest(), (W // 2 - 160, 0))
    kit.im = im; hold_last('hall')


def hold_last(name): hh.kinds[name] = kit.im


BURSTS = 4
def burst(g, f):
    """The light of a grade: rays that turn, and the boards with their shine on them."""
    _, _, w, h = ARCH; start(f'burst-{g}-{f}', w, h); p = kit.im.load(); cx, cy, floor, cols = w / 2 - .5, 128, 214, LIGHTS[g]
    for y in range(h):
        for x in range(w):
            Y, dim = (y, 1) if y < floor else (floor - (y - floor) * 2.6, .52); d = math.hypot(x - cx, (Y - cy) * .92); a = math.degrees(math.atan2(Y - cy, x - cx)); ray = ((a + f * 30 / BURSTS) % 30) < 15
            k = max(0, 1 - d / 178) ** 1.35 * .80 + (.16 if ray else -.02) * min(1, d / 40) * max(.25, 1 - d / 210); k *= dim
            if y >= floor: k -= .06 * (((y - floor) // 6) % 2) + (.10 if y == floor else 0)
            dot(p, x, y, tone(cols, k, x, y, .7))


def card(g):
    """A card: metal of the grade round a lit niche, a gem on the rule, and a plate for the name."""
    w, h = CARD; name = f'card-{g}'; start(name, w, h); p = kit.im.load(); metal, cols = METALS[g], LIGHTS[g]; wx, wy, ww, wh = WINDOW
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y); cut = min(x, w - 1 - x) + min(y, h - 1 - y)
            if cut < 5: continue
            if e == 0 or cut < 7: dot(p, x, y, '0a0510'); continue
            if e < 5 or cut < 12:                                          # the rim: a bright line, a round bar, a dark line
                j = min(e, cut - 7 if cut < 12 else 9); side = 1 if (x < y * w / h) or y < 5 else 0; k = (.72, .95, .62, .34)[min(3, max(0, j - 1))] - (0 if side and y < h - 5 else .22); dot(p, x, y, tone(metal, k, x, y, .5)); continue
            if y < wy + wh:                                                # the niche with its rays
                cx, cy = w / 2 - .5, wy + 58; d = math.hypot(x - cx, y - cy); a = math.degrees(math.atan2(y - cy, x - cx)); ray = (a % 30) < 15
                k = .62 * max(0, 1 - d / 96) ** 1.2 + (.13 if ray else 0) * min(1, d / 30) * max(.3, 1 - d / 120) - (.10 if e < 8 else 0); dot(p, x, y, tone(cols, k, x, y, .8)); continue
            k = .85 - (y - wy - wh) / 64 * .7 + (noise(x * .07, y * .7, 5 + g) - .5) * .35; dot(p, x, y, mix(tone(('1a0c16', '26121e', '341a28', '432434'), k, x, y), cols[2], .28))
    y = wy + wh; b(5, y, w - 10, 1, '0a0510'); b(5, y + 1, w - 10, 1, metal[4]); b(5, y + 2, w - 10, 1, metal[2]); b(5, y + 3, w - 10, 1, '0a0510'); im = kit.im
    q = Clay(28, 16); s = q.lump(gloss=.8, soft=1); s.slab(metal, [(1, 8), (8, 2.6), (20, 2.6), (27, 8), (20, 13.4), (8, 13.4)], rise=2.2); k = q.lump(z=4, gloss=1.6); k.ball(GEMS[g], 14, 8, 5.4, 4.4, rz=3.4); q.fire(); hold(f'gem-{g}')
    if g == 3:                                                             # the finest has gilt leaves at its corners
        q = Clay(26, 26); m = q.lump(soft=1.2, gloss=1); m.limb(GOLD, (5, 5, 3.4), (13, 4.4, 2.2), (21, 5.4, 1)); m.limb(GOLD, (5, 5, 3.4), (4.4, 13, 2.2), (5.4, 21, 1)); r = q.lump(z=5, gloss=1); r.ball(SCARLET, 6, 6, 3.2, rz=2.4); q.fire(); leaf = kit.im
        for part, at in ((leaf, (0, 0)), (leaf.transpose(Image.FLIP_LEFT_RIGHT), (w - 26, 0)), (leaf.transpose(Image.FLIP_TOP_BOTTOM), (0, h - 26)), (leaf.transpose(Image.ROTATE_180), (w - 26, h - 26))): im.alpha_composite(part, at)
    hh.kinds[name] = im


def pick():
    """The light round the card that is looked at. Laid over it, three dots larger on every side."""
    w, h = CARD[0] + 10, CARD[1] + 10; start('pick', w, h); p = kit.im.load()
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y); cut = min(x, w - 1 - x) + min(y, h - 1 - y); j = min(e, (cut - 8) * .75)
            if j < 0 or j > 7: continue
            if j < 3: dot(p, x, y, 'ffe08a', (40, 90, 160)[int(j)]) if (x + y) % 2 or j >= 1 else None
            elif j < 6: dot(p, x, y, ('fff6c8', 'ffe08a', 'e8a83c')[int(j) - 3])
            else: dot(p, x, y, '3a1a0a')


def small():
    def star(on):
        q = Clay(13, 13); k = q.lump(gloss=1 if on else .3, soft=.4); k.slab(GOLD if on else ramp('0c0a16 1a1626 2a2438 3c344c 544a66 746a88'), [(6.5 + math.cos(math.radians(-90 + i * 36)) * (6.2 if i % 2 == 0 else 2.9), 7 + math.sin(math.radians(-90 + i * 36)) * (6.2 if i % 2 == 0 else 2.9)) for i in range(10)], rise=1.6); q.fire(); hold('star-on' if on else 'star-off')
    star(True); star(False)
    q = Clay(30, 34); k = q.lump(gloss=.8, soft=.8); k.limb(IRON, (8, 17, 2.4), (8, 10, 2.4), (11, 5.4, 2.4), (15, 4, 2.4), (19, 5.4, 2.4), (22, 10, 2.4), (22, 17, 2.4)); k = q.lump(z=4, gloss=.9); k.slab(GOLD, [(3, 15), (27, 15), (27, 32), (3, 32)], rise=2.6); q.mark(13, 20, '2a120c', 4, 4); q.mark(14, 24, '2a120c', 2, 4); q.fire(); hold('lock')
    q = Clay(16, 15); k = q.lump(gloss=1.2, soft=1.4); k.ball(SCARLET, 5, 5.2, 4, rz=3); k.ball(SCARLET, 11, 5.2, 4, rz=3); k.slab(SCARLET, [(1.4, 6.6), (14.6, 6.6), (8, 14)], rise=2.6); q.fire(); hold('hp')
    q = Clay(16, 16); k = q.lump(gloss=1); k.slab(SILVER, [(15, 1), (14.4, 4.4), (6.4, 12), (4, 9.6), (11.6, 1.6)], rise=1.4); k = q.lump(z=3, gloss=.8); k.limb(GOLD, (2.8, 8, 1.2), (8, 13.2, 1.2)); k.limb(BRONZE, (4.6, 11.4, 1.3), (1.8, 14.2, 1.3)); q.fire(); hold('atk')
    for name, cols, w in (('tag-out', LEAFY, 62), ('tag-new', SCARLET, 62)):   # a ribbon over the corner of a card
        q = Clay(w, 20); t = q.lump(z=-3); t.slab(cols[:3] * 2, [(3, 14), (10, 14), (10, 19)], rise=1); m = q.lump(gloss=.3, soft=.8); m.slab(cols, [(3, 2), (w - 2, 2), (w - 7, 8.5), (w - 2, 15), (3, 15)], rise=1.6); q.fire(); p = kit.im.load(); [dot(p, x, y, GOLD[3] if y == 3 else GOLD[1]) for x in range(5, w - 7) for y in (3, 13)]; hold(name)


def main():
    hall(); [burst(g, f) for g in range(4) for f in range(BURSTS)]; [card(g) for g in range(5)]; pick(); small(); hh.pack('Muster')


if __name__ == '__main__': main()
