"""The new pictures of The Empty Seat, the chapter that joins the towns: what somebody left free beside them. Stages of 480 x 270 dots like the opening
and the journal, 640 x 360 for the city under the sea. Nothing is written on any of them; the words stand in the game's own boxes.
    python3 empty_seat.py sheet out.png [names]    a look at them
    python3 empty_seat.py pack [names]             writes them where the game loads them"""
import math, os, random, sys
from PIL import Image, ImageDraw
import kit, story, vista as v
from clay import Clay, noise, fur
from kit import b, l, o, poly
from story import TIMBER, barrel, ivy, put, small, world
from vista import clip, hx, lerp, mood

W, H = 480, 270
HOME = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/PixelArt')
DUST = '2a1c28 46303a 6a4a48 927058 b8946c d8b888'


def begin(w=W, h=H, seed=1): kit.begin(w, h); random.seed(seed)
def take(): return kit.im
def spread(pts, col, a):
    """A see-through shape."""
    x = Image.new('RGBA', kit.im.size); ImageDraw.Draw(x).polygon([(round(p), round(q)) for p, q in pts], fill=hx(col) + (a,)); kit.im.alpha_composite(x)


def wheel(cx, cy, r, squash=1.0, gone=(), tones=TIMBER, light=(-.6, -.8), iron=('14101c', '3a3448', '7c7488', 'c4b8bc'), turn=.0):
    """A cartwheel seen from the front: an iron tyre, a felloe of six pieces, twelve spokes and a hub. gone = the spokes that are missing."""
    px = kit.im.load(); T = v.ramp(tones); n = len(T); I = v.ramp(' '.join(iron)); W_, H_ = kit.im.size
    for y in range(int(cy - r) - 1, int(cy + r) + 2):
        for x in range(int(cx - r * squash) - 1, int(cx + r * squash) + 2):
            if not (0 <= x < W_ and 0 <= y < H_): continue
            u, w = (x - cx) / squash, y - cy; d = math.hypot(u, w); a = math.atan2(w, u) - turn; face = (u * light[0] + w * light[1]) / max(1, d)
            if d > r: continue
            if d > r - 2.4: k = clip(.42 + face * .42 + (noise(a * 9, 1, 3) - .5) * .3, 0, .999); px[x, y] = I[int(k * 4)] + (255,); continue
            if d > r * .80:                                              # the felloe, with its joints and the shadow of its inner edge
                part = (a / math.tau * 6) % 1; inner = d < r * .80 + 1.4; k = .50 + face * (.16 if not inner else -.30) + (noise(a * 20, d * .8, 5) - .5) * .30 - (.34 if part < .025 else 0) - (.10 if d > r - 3.6 else 0); px[x, y] = T[int(clip(k, 0, .999) * n)] + (255,); continue
            if d < r * .20:                                              # the hub: a ring of iron round turned wood
                k = .55 + face * .32 if d > r * .13 else .30 + face * .2; px[x, y] = (I[int(clip(k, 0, .999) * 4)] if d > r * .155 else T[int(clip(k + .1, 0, .999) * n)]) + (255,); continue
            s = (a / math.tau * 12) % 12; near = round(s) % 12; off = (s - round(s)) / 12 * math.tau * d; half = r * .052 + (d / r) * .5
            if abs(off) <= half:
                if near in gone and r * .27 + 3 * noise(off, near, 2) < d < r * .72 + 4 * noise(off * 1.3, near, 8): continue
                k = .52 - off / max(1, half) * .24 * (1 if math.cos(a) * light[1] - math.sin(a) * light[0] > 0 else -1) + (noise(d * .25, near * 3.1, 6) - .5) * .3; px[x, y] = T[int(clip(k, 0, .999) * n)] + (255,)


# ---- Amberlake --------------------------------------------------------------------------------------------------------------------------------------------
def chairs():
    """The wheelwright was the first to close. A wheel that waits for a spoke leans on his door; four clean marks in the dust are what is left of the
    chair one could wait in; the last wagon goes down to the lake."""
    out = {}; GLOOM = dict(mul=(.62, .50, .70), add=(20, 6, 26))
    begin(); v.heaven('1c1a48 2e2460 4c3272 7a4480 b05c7c e0806c f8ac68 fcd48c', 21, 150); v.orb(436, 118, 15, 'fff0c0', 'ffb070', 3, 1.6); dice = random.Random(5); [b(dice.randrange(300, W), dice.randrange(40), 1, 1, 'e8d8f0') for _ in range(22)]; v.wisps(14, 'fcb478 e88c78 fcd49c', 22, 46, 112, (24, 90), False)
    v.cliffs([(346, 84, 60, 1.7), (470, 74, 60, 1.8)], '3e2e62 56406e 74547c 966c84 bc8a88', 23, 132, 'c88480', 436, 1, None, fall=1, blur=.6); v.conifers(lambda x: 132 + 2 * math.sin(x * .06), '2a1e48 3a2a56 503a62 6a4c6c', 24, (9, 18), 5, None, x0=300)
    story.rippled(132, 156, lambda x, y: x > 300, '3a2c60 5a4074 8a5c80 c88078 f4b478', 25, glint=.74); out['chairs_sky'] = take()
    # the lane down to the water: nobody has lit a lamp in it
    begin(); warm = lambda im: mood(im, (.52, .42, .64), (14, 4, 22), False)
    for n, x, g, s, f in (('shop_Pharmacy', 356, 162, .62, False), ('b_RS002', 462, 170, .66, True), ('house', 404, 154, .40, False)):
        im = world(n).copy(); q = im.load()
        for y in range(im.height):
            for x_ in range(im.width):
                p = q[x_, y]
                if p[3] and p[0] > 195 and p[1] > 110 and p[0] - p[2] > 95: q[x_, y] = (54, 42, 78, 255)
        put(warm(im), x, g, s, f)
    rows, y = [], 154
    while y < H: t = 3 + (y - 154) * .10; rows.append((round(y), max(3, round(t)), 300, W)); y += max(3, round(t))
    v.stones(rows, '1a1228 2c2038 44304a 624858 8a6460 b88868 e0b07c', 27, lambda x, y: .30 * math.exp(-((x - 430) / 34) ** 2) - .10, wide=2.4, worn=.4)
    lamp_ = mood(world('lamp'), (.36, .30, .50), (8, 2, 16), False); put(lamp_, 380, 184, .9); out['chairs_lane'] = take()
    for f in range(8):                                                   # grandfather's wagon, small already
        p = os.path.join(HOME, 'Story', f'wagon-{f}.png')
        if not os.path.exists(p): break
        im = small(Image.open(p).convert('RGBA'), .30); begin(im.width + 2, im.height + 2); put(im, im.width / 2 + 1, im.height + 1, mul=(.70, .54, .66), add=(26, 8, 22)); out[f'chairs_wagon-{f}'] = take()
    # ---- his house, near enough to touch: x 0 to 330
    begin(); sun = lambda x, y: .20 * clip((x - 120) / 210) - .10 * clip((90 - y) / 90) - .04; wall_ = '1c1226 38263a 5c4250 866458 b08a68 d0a87c e8cc98'; px = kit.im.load(); T = v.ramp(wall_)
    for y in range(0, 176):
        for x in range(0, 330):
            k = .46 + sun(x, y) + (noise(x * .05, y * .06, 31) - .5) * .30 + (noise(x * .4, y * .4, 32) - .5) * .16 - (.26 if noise(x * .055, y * .05, 33) > .74 else 0); px[x, y] = T[int(clip(k, 0, .999) * 7)] + (255,)
            if noise(x * .055, y * .05, 33) > .74 and (y // 5 + (x + (y // 5 % 2) * 6) // 12) % 1 == 0:          # brick where the plaster fell
                row = y // 6; e = y % 6 == 5 or (x + row % 2 * 7) % 14 == 0; px[x, y] = hx('2a1826') + (255,) if e else v.ramp('5a2c2c 7a3c34 9a5240 bc6c4c')[int(clip(.35 + sun(x, y) + (noise((x + row % 2 * 7) // 14, row, 9) - .5) * .8, 0, .999) * 4)] + (255,)
    v.wall(0, 330, 136, 178, '150f20 2a2030 443446 62505a 86706a b09480 d8bc98', 34, 11, light=lambda x, y: sun(x, y) - .05, worn=.4)
    # the great door: five leaves of boards in a stone frame; the last one stands a hand above the sill
    x0, x1, y0, y1 = 96, 276, 34, 170
    v.stones([(y, 11, x0 - 15, x0) for y in range(y0 - 12, y1, 11)] + [(y, 11, x1, x1 + 15) for y in range(y0 - 12, y1, 11)], '1a1226 40323e 5e4c52 846c64 ac9078 d4b890 f0dcae', 35, sun, wide=1.5)
    v.stones([(y0 - 14, 14, x0 - 15, x1 + 15)], '1a1226 40323e 5e4c52 846c64 ac9078 d4b890', 36, sun, wide=1.9); b(x0, y0, x1 - x0, y1 - y0, '0e0a16')
    boards = '180c18 32181e 52292a 743e30 9a5a3a bc7c4a dca462'; leaf = (x1 - x0) // 5
    for i in range(5):
        a = x0 + i * leaf; low = y1 - (13 if i == 4 else 1); v.planks(a + 1, a + leaf - 1, y0 + 2, low, boards, 40 + i, False, 9, lambda x, y, a=a: sun(x, y) + (.10 if x - a < 3 else -.12 if x - a > leaf - 5 else 0) - .22 * clip((y0 + 12 - y) / 10))
        for yy in (y0 + 14, y0 + 66, y1 - 34): v.beam(a + 2, yy, a + leaf - 2, yy + 6, boards, 50 + i, .10); [b(a + q, yy + 2, 2, 2, 'd8b88c') or b(a + q, yy + 3, 2, 1, '2a1a24') for q in (5, leaf - 8)]
        b(a, y0, 1, y1 - y0, '0e0812')
    a = x0 + 4 * leaf; px = kit.im.load()
    for y in range(y1 - 13, y1):                                         # the lamp somebody forgot inside
        for x in range(a + 1, x1): k = clip(1 - abs(x - a - leaf / 2) / leaf) * .5 + (y - y1 + 13) / 13 * .5; px[x, y] = v.ramp('7a3420 b85a28 ec8c38 fcc060 ffe8a0')[int(clip(k, 0, .999) * 5)] + (255,)
    b(a, y1 - 14, leaf, 2, '1a0c14'); v.beam(x0 - 4, y1, x1 + 5, y1 + 7, '2a1c2c 4a3640 6e5656 96786a bc9c80 e0c49c', 58, .06)
    # iron over the door, and on it a wheel instead of a word
    v.beam(287, 24, 317, 29, TIMBER, 60, .1); l([(289, 40), (297, 29)], '4a2a1f', 2); [l([(x, 29), (x, 36)], '3a3448') for x in (299, 309)]; spread([(296, 40), (316, 38), (318, 60), (300, 62)], '140c24', 90); wheel(304, 47, 11)
    for x in (0, 58): v.beam(x, 0, x + 13, 178, TIMBER, 61 + x, -.10 + x * .001)
    v.beam(0, 8, 330, 21, TIMBER, 63, -.02); poly([(71, 64), (98, 22), (108, 22), (71, 78)], '32181e'); l([(71, 64), (98, 22)], 'a87246', 1)
    # what waits: the wheel with one spoke gone, the spoke that was to be, an anvil nobody could carry
    kit.shade(150, 172, 80, 9); wheel(190, 134, 41, .93, gone=(9, 10), light=(.7, -.6)); px = kit.im.load()
    for i in range(46): x, y = 126 + i * .44, 176 - i * 1.02; b(x, y, 4, 2, ('5a3226', '8f5a36', 'c88e58')[i % 3 if i % 7 == 0 else 1]); b(x + 3, y, 1, 2, 'e0b070')
    room = kit.im; c = Clay(W, H); A = '14101e 2a2436 443e54 6a647a 9a94a0 d8ccc4'.split(); q = c.lump(gloss=.6, tex=fur(.2, 0, 8, 2)); q.slab('2a1418 4a2620 6e3e2a 925a38 b67c4c dca86c'.split(), [(18, 160), (54, 160), (58, 181), (14, 181)]); q = c.lump(z=3, gloss=.7); q.slab(A, [(26, 154), (46, 154), (50, 161), (22, 161)]); q.slab(A, [(8, 141), (58, 141), (58, 149), (48, 155), (26, 155), (18, 148)]); c.fire(); room.alpha_composite(kit.im); kit.im = room; kit.d = ImageDraw.Draw(room)
    # the paving before the shop, and the dust of a summer on it
    rows, y = [], 177
    while y < H: t = 7 + (y - 177) * .10; rows.append((round(y), round(t), 0, 334 if y < 186 else W)); y += round(t)
    v.stones(rows, '1a1228 34263c 503c4c 705660 94766c bc9a7e e4c49a', 65, lambda x, y: min(.16, sun(x, y)) - .06 + .20 * math.exp(-((x - 440) / 40) ** 2), wide=2.2, worn=.5); px = kit.im.load(); D = v.ramp(DUST)
    v.stones([(y, 11, 316, 330) for y in range(21, 178, 11)], '1a1226 40323e 5e4c52 846c64 ac9078 d4b890 f0dcae', 37, lambda x, y: .16, wide=1.5); b(330, 0, 2, 178, '1a1026'); spread([(332, 160), (360, 178), (360, 186), (332, 186)], '140c24', 110); px = kit.im.load()
    free = [(58, 188), (106, 187), (46, 203), (102, 202)]
    for y in range(178, H):
        for x in range(0, W):
            if not px[x, y][3]: continue
            k = noise(x * .03, y * .07, 71) * .55 + noise(x * .16, y * .3, 72) * .30 + noise(x * .9, y * .9, 73) * .15; near = clip(1.35 - math.hypot((x - 82) / 76, (y - 195) / 17)) * .74
            if any(abs(x - a) < 4.2 and abs(y - e) < 2.7 for a, e in free): px[x, y] = lerp(px[x, y][:3], hx('221628'), .72) + (255,); continue
            t = clip((k + near - .54) * 3.2)
            if t > .15: px[x, y] = lerp(px[x, y][:3], D[int(clip(.40 + sun(x, y) + (k - .5) * .8 + near * .4, 0, .999) * 6)], int(t * 4) / 4 * .82) + (255,)
    for a, e in free: b(a - 4, e + 3, 9, 1, 'f0d4a4'); b(a - 5, e - 2, 1, 5, 'b89468')
    for a, e in free[2:]:                                                # and how it was dragged away
        for i in range(30): x, y = a - 7 - i * 1.6, e + 1 + i * .16; q = px[int(clip(x, 0, W - 1)), int(y)]; x > 0 and noise(i * .5, a, 7) > .34 and b(x, y, 2, 1, '%02x%02x%02x' % lerp(q[:3], hx('2c1e30'), .5))
    a = x0 + 4 * leaf
    spread([(a + 2, y1 + 7), (x1 - 2, y1 + 7), (x1 + 26, 214), (a - 4, 214)], 'ffb450', 66); spread([(a + 8, y1 + 7), (x1 - 8, y1 + 7), (x1 + 8, 200), (a + 4, 200)], 'ffdc90', 60)
    v.creep(lambda q_: (q_.choice((q_.uniform(0, 14), q_.uniform(66, 94), q_.uniform(280, 326))), 180), 34, '1e1c30 2c3038 40503c 647044 98984c', 74, 8, 4); ivy(0, 52, 0, 70, 9, '1c1c30 2a3440 3e5444 62784a a0a45a', .5); None
    # leaves of the year on the sill, and the edge of dark
    for i in range(26): q = random.Random(i * 7); x, y = q.uniform(96, 326), q.uniform(176, 206); b(x, y, 2, 1, q.choice(('b06038', 'd88a48', '8a4a3c', 'e8b060'))); b(x + 1, y + 1, 1, 1, '3a2230')
    out['chairs_shop'] = take(); v.shafts(W, H, [(452, 34, -.72), (400, 20, -.60)], 'ffb878', 46); out['chairs_light'] = take(); return out


def sacks(spots, linen='5a4038 86684e b08e66 d4b688 f0dab0 fff4d8'):
    """Sacks of flour, tied with string, each sagging a little to its own side; returns them as a picture of their own."""
    keepim = kit.im; c = Clay(W, H); C = linen.split()
    for i, (x, g, w, h, lean) in enumerate(spots):
        q = c.lump(z=i * 3, tex=fur(.34, 78 + lean, 7, 1.6, i)); q.ball(C, x, g - h * .34, w * .52, h * .36); q.ball(C, x - w * .22, g - h * .22, w * .30, h * .22); q.ball(C, x + w * .24, g - h * .22, w * .28, h * .22); q.ball(C, x + lean * .3, g - h * .62, w * .36, h * .26)
        q.limb(C, (x + lean * .5, g - h * .76, w * .20), (x + lean * .7, g - h * .86, w * .11)); t = c.lump(z=i * 3 + 1.5); t.slab(C, [(x + lean * .7 - w * .20, g - h * 1.02), (x + lean * .7 - w * .06, g - h * .97), (x + lean * .7 + w * .05, g - h * 1.03), (x + lean * .7 + w * .19, g - h * .98), (x + lean * .7 + w * .07, g - h * .84), (x + lean * .7 - w * .07, g - h * .84)])
        n_ = max(3, w * .11); [c.line([(x + lean * .7 - n_, g - h * .86 + e), (x + lean * .7 + n_, g - h * .86 + e)], co, 1) for e, co in ((-1, 'c8885c'), (0, '9a5438'), (1, '5a2c22'))]; c.line([(x + lean * .7 + n_ - 1, g - h * .86 + 1), (x + lean * .7 + n_ + 3, g - h * .86 + 7)], 'b87448', 1)
    c.fire(); out = kit.im; kit.im = keepim; kit.d = ImageDraw.Draw(keepim); return out


def flour():
    """The carter's news: flour that somebody waits for stands on a cart, and the ruts of the road end where the shade of the forest begins."""
    begin(); v.heaven('2c3c74 485890 7480ac a8a4bc d8bcb8 f4d0a4 fce4b0', 81, 128); v.orb(120, 86, 14, 'fffbe0', 'ffe0a0', 3, 1.7); v.cumulus([(60, 92, 120, 26), (210, 104, 130, 24)], 'fff4dc fce0bc f0c0a8 c89cac 9a84b0', 82, 'e8c8b0', False, (.2, -1))
    v.cliffs([(40, 74, 70, 1.8), (170, 88, 60, 1.6)], '5a6490 7480a0 98a0ae c4bcb0 e4d2b0', 83, 126, 'ecd0b0', 120, 1, None, fall=1.1, blur=.7); v.conifers(lambda x: 126 + 3 * math.sin(x * .05), '3c5270 50687c 6c8488 94a08c', 84, (10, 20), 5, hx('e8d0b0'), x1=300)
    lean = lambda x: 124 + 5 * math.sin(x * .018) + 10 * clip((x - 250) / 230); shade = lambda x, y: clip(((x - 300) * .36 - (y - 166) + 5 * math.sin(x * .16) + 9 * (noise(x * .11, 3, 5) - .5)) / 9) * clip((x - 236) / 20); sun = lambda x, y: .16 * math.exp(-((x - 140) / 120) ** 2) - .36 * shade(x, y)
    v.meadow(lean, '0c1a26 14303a 1f4a40 366a44 5c8e48 8eb254 c4cc6c ece69c', 85, None, sun, 1.0)
    # the forest: a wall of old firs, and between them only dark
    px = kit.im.load()
    for x in range(286, W):
        for y in range(0, 150): k = clip((x - 286 - 16 * noise(y * .08, 2, 9)) / 60) * .9; px[x, y] = lerp(px[x, y][:3], hx('0a0c1e'), int(k * 6) / 6) + (255,)
    v.conifers(lambda x: 136 + (x - 280) * .05, '0a1022 10182c 162638 1e3644', 86, (90, 150), 16, None, x0=300, x1=W + 20); v.conifers(lambda x: 146 + (x - 280) * .06, '070a18 0c1424 12202e 1a3038 2a483e', 87, (120, 190), 30, None, x0=336, x1=W + 30)
    # the road: earth, two ruts, and where the shade falls nobody has driven since
    left, right = lambda y: 268 - (y - 134) * 1.18 + 5 * math.sin(y * .12), lambda y: 352 - (y - 134) * .10 + 5 * math.sin(y * .12 + 1); px = kit.im.load(); E = v.ramp('24161e 3c2830 5e4038 86604a b08460 d4aa7c f0d0a0')
    for y in range(134, H):
        a, e = left(y), right(y); near = (y - 134) / (H - 134)
        for x in range(max(0, int(a)), min(W, int(e))):
            u = (x - a) / (e - a); rag = min(u, 1 - u) * (e - a) + (noise(x * .3, y * .5, 6) - .5) * 9
            if rag < 0: continue
            k = .58 + (noise(x * .05 / (.4 + near), y * .16 / (.4 + near), 7) - .5) * .34 + (noise(x * .6, y * .8, 8) - .5) * .20 + sun(x, y) * .9; s = shade(x, y)
            for at in (.30, .66):
                d = (u - at) * (e - a) / (3.4 + near * 9)
                if abs(d) < 1.25 and s < .3 + noise(y * .3, at * 9, 4) * .3: k += -.34 * (1 - abs(d) ** 2 * .6) if d < .55 else .18
            if s > .5 and noise(x * .16, y * .2, 11) > .52: continue           # grass comes back over it
            px[x, y] = E[int(clip(k, 0, .999) * 7)] + (255,)
    v.creep(lambda q: (lambda y: ((left(y) if q.random() < .5 else right(y)) + q.uniform(-3, 3), y))(q.uniform(140, 266)), 130, '0c1a26 14303a 1f4a40 366a44 5c8e48 8eb254', 88, 6, 4)
    for i in range(40): q = random.Random(i * 11); y = q.uniform(150, 262); x = left(y) + q.random() * (right(y) - left(y)); s = shade(x, y); s < .4 and (b(x, y, 3, 2, 'c89c74') or b(x, y + 1, 3, 1, '6a4840'))
    # the cart in front, as one sees it from beside the driver
    wood = '1c1016 3a1e20 5e3228 8a5034 b47848 d8a468 f4d094'; kit.im.alpha_composite(Image.new('RGBA', (1, 1))); spread([(8, 196), (226, 188), (256, 206), (30, 216)], '120a1c', 120)
    v.planks(20, 210, 128, 140, wood, 90, True, 6, lambda x, y: -.16); goods = sacks([(58, 142, 50, 58, -5), (146, 141, 48, 55, 5), (102, 146, 54, 64, 2), (188, 143, 34, 38, 6)]); im = kit.im; q = goods.load()
    sh = Image.new('RGBA', im.size); m = goods.getchannel('A').point(lambda a: a * 100 // 255); sh.paste((18, 8, 26, 255), (4, 3), m); im.alpha_composite(sh); im.alpha_composite(goods)
    v.beam(12, 138, 218, 150, wood, 91, .08); v.beam(12, 150, 218, 162, wood, 92, -.04); [v.beam(x, 112, x + 7, 166, wood, 93 + x, .06) for x in (14, 78, 142, 206)]; v.beam(10, 110, 222, 117, wood, 95, .18); [o(x + 3, y, 1.6, 1.6, 'e8d0b0') for x in (14, 78, 142, 206) for y in (145, 156)]
    v.beam(218, 152, 252, 158, wood, 96, .1); b(250, 150, 4, 10, '3a3448'); b(250, 150, 1, 10, '8a8494')
    wheel(66, 172, 31, .96, light=(-.5, -.8)); wheel(178, 171, 30, .96, light=(-.5, -.8))
    for x, w_ in ((66, 34), (178, 33)): spread([(x - w_, 200), (x + w_, 200), (x + w_ + 14, 206), (x - w_ + 8, 206)], '120a1c', 110)
    for i in range(70):                                                  # one sack has a seam that gives: a little white on the board and the road
        q_ = random.Random(i * 5); x, y = 118 + q_.gauss(0, 7), 137 + abs(q_.gauss(0, 2)); b(x, min(y, 139), 2, 1, q_.choice(('fff8e4', 'f0dcb8'))); i % 3 == 0 and b(120 + q_.gauss(0, 9), 204 + q_.gauss(0, 3), 2, 1, 'f4e4c4')
    v.edges(W, H, '0a0a1e', 90, .74); e_ = kit.im; im.alpha_composite(e_); kit.im = im; return im.convert('RGB')

def framed(col, strength, reach):
    """The finished picture, with the dark gathering in its corners."""
    im = kit.im; v.edges(W, H, col, strength, reach); im.alpha_composite(kit.im); kit.im = im; return im.convert('RGB')


# ---- The Forgotten Debt --------------------------------------------------------------------------------------------------------------------------------
SEAT = '141c44 22336e 34559a 4f7cba 7ca8d4 b4d4ea e4f2f4'                     # the cushion that turns up in every town: blue, piped with gold, one patch sewn on by hand


def seat(x0, x1, y0, y1, tones=SEAT, wet=0, dent=0.0, seed=5, patch=True, deep=9, at=None):
    """A long cushion seen a little from above. y0 and y1: back and front edge of its top, deep: how thick it is, dent: how far somebody has sat it down."""
    T = v.ramp(tones); n = len(T); px = kit.im.load(); G = [hx(c) for c in ('4a2618', 'b47a28', 'f8d877')]; mid = (x0 + x1) / 2
    for x in range(round(x0), round(x1)):
        u = (x - mid) / ((x1 - x0) / 2); end = 1 - max(0, abs(u) - .90) / .10; sink = dent * math.exp(-(u / .46) ** 2) * 5; top = y0 + 3 * (1 - end) + sink * .55; front = y1 - 2.5 * (1 - end) + sink * .5; low = front + deep * (.35 + .65 * end) - sink * .3
        for y in range(math.floor(top), math.ceil(low) + 1):
            if not (0 <= x < kit.im.width and 0 <= y < kit.im.height): continue
            weave = ((x + y) % 4 == 0) * .10 - ((x - y) % 4 == 0) * .08
            if y <= front: q = (y - top) / max(1, front - top); k = .60 + .14 * (1 - q) - .10 * u + weave - (.34 * dent * math.exp(-(u / .40) ** 2 - ((q - .40) / .42) ** 2)) + (.16 if q > .86 else 0) + (noise(x * .06, y * .14, seed) - .5) * .30
            else: q = (y - front) / max(1, low - front); k = .46 - .30 * q - .08 * u + weave + (noise(x * .10, y * .1, seed + 1) - .5) * .22 - (.12 if abs((x - x0) % 23 - 11) < 1 else 0)
            c_ = T[int(clip(k, 0, .999) * n)]
            if wet: m = noise(x * .055, y * .16, seed + 7) * .8 + noise(x * .3, y * .5, 3) * .2; c_ = lerp(c_, (14, 18, 58), .62 if m > .50 else .30 if m > .40 else .08)
            px[x, y] = c_ + (255,)
        f = round(front); 0 <= f < kit.im.height and kit.im.putpixel((x, f), (G[2] if (x // 2) % 3 else G[1]) + (255,)); f + 1 < kit.im.height and kit.im.putpixel((x, f + 1), G[0] + (255,))
    if patch:
        a, e = at or mid + (x1 - x0) * .19, y0 + (y1 - y0) * .30; h_ = max(6, (y1 - y0) * .46); w_ = max(19, h_ * 1.7); q = [(a, e), (a + w_, e - 1), (a + w_ + 2, e + h_), (a + 1, e + h_ + 1)]; poly(q, 'c07a2c'); poly([(a + 1, e + 1), (a + w_ - 1, e), (a + w_ + 1, e + h_ - 2), (a + 2, e + h_ - 1)], 'e8b04a'); [b(a + 3 + i * 5, e + 2 + (i % 2) * 3, 2, 1, 'f8d888') for i in range(3)]
        for i in range(6): t = i / 5; b(a + 2 + t * (w_ - 3), e - 1 - t + (i % 2), 1, 2, 'fff0c8'); b(a + 3 + t * (w_ - 3), e + h_ - 1 + (i % 2), 1, 2, 'fff0c8')


def wicker(cx, g, w, h, lean=0.0, goods=()):
    """A round basket of willow filled to the brim; lean: degrees it has settled to one side. goods = (kind, x, y, size) from the middle of its rim."""
    c = Clay(W, H); c.pose(lean, cx, g); W1 = '2e1420 5a2e26 8a5230 b8803e dcb060 f4dc98'.split(); D1 = '140812 1c0c18 2a141c 3a1c20 5c3428 80502e'.split()
    weave = lambda x, y: (.55 if (int(x // 5) + int(y // 4)) % 2 else -.45) + (.4 if y % 4 < 1 else 0)
    q = c.lump(z=0, tex=lambda x, y: -.2); q.ball(D1, cx, g - h, w * .5, w * .16)
    K = dict(tomato=('4a1024', '86182c', 'c0302e', 'e85a38', 'ff9458', 'ffd0a0'), apple=('5a1a20', '98302a', 'd85a38', 'f08c4c', 'ffc47c', 'fff0c4'), cucumber=('0c2a2c', '164a38', '2a7040', '50984a', '88c060', 'd0e898'), carrot=('5a2018', '9a3c1c', 'd8682a', 'f49440', 'ffc478', 'ffe8b8'), cabbage=('1c4434', '347048', '5c9c54', '94c46c', 'c8e494', 'f0f8cc'), leaf=('0c2a2c', '1a4c38', '2c7040', '549848', '90c45c', 'd4e890'))
    for i, (kind, x, y, r) in enumerate(goods):
        X, Y = cx + x, g - h + y; z = 4 + i * 1.6; R = K[kind]
        if kind in ('tomato', 'apple'): c.lump(z=z, gloss=1.0).ball(R, X, Y, r, r * .9); t = c.lump(z=z + r * .9); [t.tuft(K['leaf'], X, Y - r * .55, r * .62, a, 1.5) for a in (-160, -110, -50, -10, 60, 130)]
        elif kind == 'cucumber': c.lump(z=z, gloss=.7, tex=fur(.5, 70, 6, 2, i)).limb(R, (X - r * 1.6, Y + r * .8, r * .42), (X, Y, r * .56), (X + r * 1.5, Y - r * 1.1, r * .44))
        elif kind == 'carrot':
            c.lump(z=z, tex=fur(.4, 100, 9, 1.4, i)).limb(R, (X, Y + r, r * .50), (X + r * .4, Y - r * .5, r * .56)); t = c.lump(z=z + 2); [t.tuft(K['leaf'], X + r * .5, Y - r * .9, r * 1.7, a, 1.8) for a in (-120, -98, -78, -56, -36)]
        elif kind == 'cabbage':
            c.lump(z=z, tex=fur(.5, 80, 6, 1.6, 3)).ball(R, X, Y, r, r * .92); [c.lump(z=z + 1.5 + abs(a) * .01, tex=fur(.6, 90 + a, 7, 1.8, a)).ball(R, X + math.cos(math.radians(a - 90)) * r * .66, Y + r * .34 + math.sin(math.radians(a - 90)) * r * .34, r * .56, r * .66, a=a) for a in (-74, -34, 30, 72)]
    q = c.lump(z=26, tex=weave); q.slab(W1, [(cx - w * .52, g - h + 1), (cx + w * .52, g - h + 1), (cx + w * .40, g - 1), (cx - w * .40, g - 1)], rise=9)
    q = c.lump(z=33, tex=lambda x, y: .8 if int((x + y * 1.5) // 4) % 2 else -.5); q.limb(W1, *[(cx + math.cos(a) * w * .54, g - h + 2 + math.sin(a) * w * .10, 2.9) for a in (math.pi * i / 14 for i in range(15))]); q.limb(W1, *[(cx - w * .40 + w * .80 * i / 10, g - 2.4 + math.sin(math.pi * i / 10) * 1.4, 2.0) for i in range(11)])
    keepim = kit.im; c.fire(); return kit.im


def under(im, dx=4, dy=3, col=(18, 8, 26), a=110):
    """The shadow something throws on what stands behind and under it."""
    sh = Image.new('RGBA', im.size); sh.paste(col + (255,), (dx, dy), im.getchannel('A').point(lambda q: q * a // 255)); return sh


def cart():
    """The seat of the lantern coach, on the afternoon it first takes a load: the basket fits on the one half; the other stays free, and nobody says for whom."""
    import hollow as h, lantern_coach as lc
    from forge import Fine, strands
    from deepfish import curve
    begin(); v.heaven('3c6cb4 5c90cc 84b4dc b0d0e0 dce4d8 fcecc8', 101, 150); v.cumulus([(30, 96, 110, 34), (452, 88, 100, 30)], 'fffaf0 f4e8e0 dcd0dc b8b4d4 98a0cc', 102, 'c8d8e4', False)
    v.conifers(lambda x: 134 + 4 * math.sin(x * .03), '2c5c60 3c7464 5a946c 88b47c', 103, (12, 24), 5, hx('b0d0cc')); v.meadow(lambda x: 140 + 3 * math.sin(x * .02), '123c38 1c5840 307848 58984c 8cbc58 c4dc78 ecf0a8', 104, None, lambda x, y: .14 - .10 * (x > 400), 1.0)
    for x0, x1, seed in ((0, 70, 1), (412, 480, 2)):                     # the rows of somebody's field
        for r in range(4):
            y = 160 + r * 15; spread([(x0, y), (x1, y - 3), (x1, y + 3), (x0, y + 6)], '4a2c24', 150)
            for x in range(x0 + 3, x1, 9): q = random.Random(x * 7 + r + seed); [b(x + q.uniform(-3, 3), y - q.uniform(0, 7), 2, 2, q.choice(('1c5840', '3c8048', '74ac50', 'b0d468'))) for _ in range(9)]; r % 2 and b(x, y - 4, 2, 2, 'e85a38')
    # the porch: back wall of red lacquer, a lit window in it, the paper door to the cabin
    b(70, 0, 342, 214, '2a1436'); px = kit.im.load(); R = v.ramp(' '.join(h.RED))
    for y in range(24, 150):
        for x in range(74, 408):
            k = .40 + .16 * clip((260 - x) / 260) - .18 * clip((60 - y) / 30) + (noise(x * .02, y * .5, 7) - .5) * .12 - (.10 if (x - 74) % 42 < 2 else 0) - .16 * clip((y - 104) / 40); px[x, y] = R[int(clip(k, 0, .999) * 6)] + (255,)
    h.lattice(196, 48, 88, 54, 'square', True, h.RED, 4); h.moon(118, 74, 19, True, h.GILT); h.moon(362, 74, 19, True, h.GILT)
    for a in (118, 362): h.blossom(a, 74, 8, ('b4561c', 'dc842a'), h.GLOW[5])
    for x in (170, 310): b(x - 1, 34, 2, 100, h.GILT[2]); b(x - 1, 34, 1, 100, h.GILT[4])
    # the back of the seat: carved rail with two ears in the middle of each place
    for x0, x1 in ((92, 232), (248, 388)):
        h.beam(x0, x1, 104, 9, 1); b(x0, 113, x1 - x0, 24, h.RED[2]); b(x0, 113, x1 - x0, 2, h.RED[0]); m = (x0 + x1) // 2
        for i in range(9): a = x0 + 8 + i * 15.4; b(a, 115, 4, 22, h.DARKWOOD[1]); b(a, 115, 2, 22, h.RED[4]); b(a, 115, 1, 22, h.RED[5])
        for s in (-1, 1): poly([(m + s * 6, 105), (m + s * 13, 92), (m + s * 20, 105)], h.GILT[1]); poly([(m + s * 7, 105), (m + s * 13, 94), (m + s * 18, 105)], h.GILT[4]); poly([(m + s * 10, 105), (m + s * 13, 98), (m + s * 16, 105)], 'f08aa0')
    # the seat itself
    wood = '1c0e1d 3a1a26 6a2a2c 963e34 bc5c40 e08a54 f8c080'; v.planks(84, 396, 134, 158, wood, 105, True, 8, lambda x, y: .10 - .14 * clip((142 - y) / 8)); b(84, 157, 312, 3, h.GILT[4]); b(84, 157, 312, 1, h.GILT[5]); b(84, 160, 312, 2, h.GILT[1])
    seat(100, 228, 134, 149, seed=5, patch=False); seat(252, 380, 134, 149, seed=8, dent=.55)
    # the board below, with the town's flower, and the step in front of it
    for y in range(162, 214):
        for x in range(84, 396): k = .46 + .10 * clip((250 - x) / 200) - .30 * clip((y - 188) / 26) - .20 * clip((168 - y) / 6) + (noise(x * .03, y * .6, 9) - .5) * .10; kit.im.putpixel((x, y), R[int(clip(k, 0, .999) * 6)] + (255,))
    for i, (x0, x1) in enumerate(((92, 164), (172, 236), (244, 308), (316, 388))):
        b(x0, 168, x1 - x0, 34, h.GILT[1]); b(x0, 168, x1 - x0 - 1, 33, h.GILT[4]); b(x0 + 2, 170, x1 - x0 - 4, 30, h.BLUE[1 if i % 3 == 0 else 2]); b(x0 + 2, 170, x1 - x0 - 4, 2, h.BLUE[0]); m = (x0 + x1) // 2; h.blossom(m, 185, 9); [h.put(m + a, 185 + e, h.GILT[4]) for a in (-20, 20) for e in (-1, 0, 1)]; [l([(m + s * 14, 185), (m + s * 24, 179)], h.JADE[3], 1) or l([(m + s * 14, 185), (m + s * 24, 191)], h.JADE[4], 1) for s in (-1, 1)]
    spread([(84, 226), (396, 226), (420, 270), (60, 270)], '0c1a26', 150); v.planks(70, 410, 206, 222, wood, 106, True, 8, lambda x, y: .06); b(70, 205, 340, 2, h.GILT[4]); b(70, 222, 340, 3, h.DARKWOOD[1]); b(70, 222, 340, 1, h.GILT[2])
    # the reins of red cord, rolled up on a gold hook between the places
    b(239, 110, 3, 12, h.GILT[3]); b(239, 110, 1, 12, h.GILT[5]); o(240, 110, 3, 3, h.GILT[4])
    for a, e, n_ in ((9, 20, 0), (7, 17, 1), (10, 23, 2)):
        pts = [(240 + (n_ - 1) * 2 + a * math.sin(t / 24 * math.tau), 121 + e - e * math.cos(t / 24 * math.tau)) for t in range(25)]; l(pts, h.RED[0], 4); l([(x - 1, y) for x, y in pts], h.RED[(3, 4, 4)[n_]], 2); [b(x - 1, y - 1, 1, 1, h.RED[6]) for x, y in pts[1::3] if x < 240]
    b(235, 119, 11, 6, h.RED[1]); b(235, 119, 10, 2, h.RED[5]); b(235, 121, 10, 2, h.RED[4]); l([(247, 122), (252, 132), (250, 146)], h.RED[1], 3); l([(246, 122), (251, 132), (249, 146)], h.RED[4], 1); b(247, 146, 6, 3, h.GILT[4]); [b(247 + i * 2, 149, 1, 9 - i % 2 * 2, h.GILT[3 + i % 2]) for i in range(3)]
    # the basket on the near place; it is full and leans a little to the free side
    im = kit.im; g = wicker(158, 150, 92, 40, 3.5, (('leaf', -30, 0, 8), ('cabbage', -22, -9, 17), ('carrot', 34, -4, 10), ('carrot', 26, -2, 10), ('cucumber', 8, -12, 11), ('tomato', 8, -3, 10), ('tomato', 26, 0, 9), ('apple', -4, -1, 9), ('cucumber', -14, 2, 9), ('tomato', -34, 3, 8)))
    im.alpha_composite(under(g, 7, 4)); im.alpha_composite(g); kit.im = im; kit.d = ImageDraw.Draw(im)
    # the frame of the porch in front of all: columns, the painted beam, the eave
    for x in (78, 402): h.column(x, 20, 270, 15); b(x - 9, 30, 19, 4, h.GILT[3]); b(x - 9, 30, 19, 1, h.GILT[5])
    h.beam(60, 420, 16, 15, 0); h.rafters(0, 480, 9, 8); h.roof(240, 9, 640, 60, 'blue', .9, 2, 11, None, 0, False, False)
    # evening is still far: the sun reaches the free place
    spread([(300, 31), (346, 31), (392, 134), (392, 152), (262, 152), (262, 134)], 'ffe0a0', 26); spread([(312, 31), (334, 31), (374, 134), (374, 150), (286, 150), (286, 134)], 'fff0c0', 30)
    # a paper lantern that looks like a cat, and the tail of the one who waits: along the column, away from everything
    lc.cat_lantern(38, 14, 12, 1); lc.cat_lantern(444, 14, 10, 1, h.AMBER); big = kit.im
    q = Fine(W, H, 1); tail = curve((474, 296, 13), (470, 252, 12.5), (450, 218, 12), (438, 184, 11.5), (446, 154, 11), (434, 134, 10), (414, 136, 8.5), n=9); q.lump(z=0, tex=strands(.9, 4, 16)).limb(lc.FUR, *tail); q.lump(z=1, gloss=.2, tex=strands(.5, 4, 12)).limb(lc.SOCK, *tail[-13:]); [q.lump(z=3 + i * .2, tex=strands(.4, 4, 9)).limb(lc.SOCK, (416, 136 + i * 3 - 3, 5), (408 - (i == 1) * 3, 138 + i * 4 - 4, 1.2)) for i in range(3)]; q.fire(lc.NIGHT); kit.outline(lc.INK)
    t = kit.im; big.alpha_composite(under(t, 4, 4, a=80)); big.alpha_composite(t); kit.im = big; kit.d = ImageDraw.Draw(big)
    return framed('140a22', 80, .76)


def hand(c, x, y, k, way, skin, z=20, grip=True, nails='f8d8b8'):
    """A hand from the front, k times as large as that of a grown man. way: 1 its thumb points to the right, -1 to the left. grip: closed round a rein, or
    lying open with the back of it up."""
    q = c.lump(z=z, gloss=.15); s = way
    if grip:
        q.ball(skin, x, y, 11.5 * k, 9.5 * k)
        for i, (a, e, r) in enumerate(((-8.6, 3.2, 3.5), (-3.2, 4.8, 3.9), (2.6, 4.9, 3.9), (8.0, 3.4, 3.5))): f = c.lump(z=z + 7 * k + i * .1, gloss=.2); f.limb(skin, (x - s * a * k, y - 5.5 * k, r * .92 * k), (x - s * a * k, y + e * .4 * k, r * 1.06 * k), (x - s * a * .94 * k, y + (e + 2.6) * k, r * .86 * k))
        t = c.lump(z=z + 11 * k, gloss=.2); t.limb(skin, (x + s * 11 * k, y - 4 * k, 4.4 * k), (x + s * 7 * k, y - 7.5 * k, 4.0 * k), (x - s * 1 * k, y - 8 * k, 3.4 * k)); c.mark(round(x - s * 1.5 * k), round(y - 10 * k), nails, max(1, round(3 * k)), max(1, round(2 * k)))
    else:
        q.ball(skin, x, y, 10 * k, 8 * k)
        for i, (a, n, r) in enumerate(((-7.6, 11, 3.0), (-2.6, 14, 3.3), (2.6, 14, 3.3), (7.4, 12, 3.0))): f = c.lump(z=z + 2 + i * .1, gloss=.2); f.limb(skin, (x - s * a * .8 * k, y + 4 * k, r * k), (x - s * a * k, y + n * .75 * k, r * .96 * k), (x - s * a * 1.04 * k, y + n * k, r * .78 * k)); c.mark(round(x - s * a * 1.04 * k - .5), round(y + n * k), nails, max(1, round(2 * k)), 1)
        f = c.lump(z=z + 1, gloss=.2); f.limb(skin, (x + s * 8 * k, y - 1 * k, 3.6 * k), (x + s * 13 * k, y + 5 * k, 3.0 * k))


def lying(c, x, y, k, skin, z, nails='f8d8b8'):
    """A small hand laid on somebody's arm: its fingers point to the left and curve over the cloth."""
    q = c.lump(z=z, gloss=.15); q.ball(skin, x + 3 * k, y, 9 * k, 8 * k)
    for i, (e, n, r) in enumerate(((-6.6, 11, 2.9), (-2.2, 14, 3.1), (2.4, 14, 3.1), (6.6, 11, 2.8))): f = c.lump(z=z + 2 + i * .1, gloss=.2); f.limb(skin, (x, y + e * .8 * k, r * k), (x - n * .7 * k, y + e * k, r * .96 * k), (x - n * k, y + (e + 2) * k, r * .8 * k)); c.mark(round(x - (n + 1.2) * k), round(y + (e + 1.6) * k), nails, 1, max(1, round(2 * k)))
    f = c.lump(z=z + 1, gloss=.2); f.limb(skin, (x + 4 * k, y - 7 * k, 3.4 * k), (x - 2 * k, y - 12 * k, 2.7 * k))


def bench(rain):
    """The box of grandfather's wagon as it is in the opening, near enough to see hands; whoever looks sees no face. On the first day a child holds the reins;
    on the next it rains, he holds them, and the child still sits where it sat."""
    import clay
    begin(); G = '10262c 16403c 1f5c50 2f7c66 54a080 8cc49c c8e4b8'; wet = 1 if rain else 0
    # the front of the house on wheels: green boards between brown posts, a rail with brass on it
    v.planks(0, W, 0, 100, G, 201, False, 34, lambda x, y: (.10 if not rain else -.10) - .26 * clip((y - 50) / 60) - .10 * clip((x - 300) / 180)); wood = '1c1018 3a2020 60382a 8c5a38 b8804a dcac68 f8dca0'
    v.beam(226, 0, 262, 100, wood, 428, .04 - .12 * wet)
    for x in (24, 456): o(x, 27, 13, 13, '7c4a1e'); o(x, 26, 12, 12, 'b47a28'); o(x - .6, 25, 10.4, 10.4, 'e0ad42'); o(x - 1.6, 24, 7, 7, 'f8d877'); o(x - 4, 20, 2.6, 2.2, 'fff4c0'); o(x + 1, 27, 3, 3, 'b47a28'); o(x, 26, 2, 2, 'fff4c0')
    v.beam(0, 54, W, 70, wood, 207, .06 - .10 * wet)
    # the box: a deep board, the blue cushion on it, the boards below
    v.planks(0, W, 92, 144, wood, 208, True, 13, lambda x, y: -.08 - .08 * wet); seat(8, 472, 96, 128, seed=5, wet=wet, deep=16, at=236); v.beam(0, 144, W, 159, wood, 209, .12 - .12 * wet)
    v.planks(0, W, 159, 234, wood, 210, False, 32, lambda x, y: -.24 - .06 * wet - .10 * clip((180 - y) / 20)); v.beam(0, 232, W, 250, wood, 212, .14 - .10 * wet); v.planks(0, W, 250, 270, wood, 213, True, 15, lambda x, y: -.06 - .08 * wet)
    back = kit.im; clay.SCALE = 1.5; c = Clay(W / 1.5, H / 1.5); ox, oy = 80, 40; c.pose(0, 0, 0, -ox, -oy)
    COAT = '0c2a2c 164438 226048 3a8058 64a470 a0c890'.split(); LEG = '0a1c22 10302e 184640 246250 387e5c 62a072'.split(); SHOE = '140c14 2a181c 4a2a24 70442e 9a6a40 d0a468'.split(); SKIN = '5a2a2c 8c4a3c c07c58 e4a878 f8cc9c ffe8c4'.split(); RED_ = '3a1020 6a1c28 9c3030 cc5038 ec8050 fcb880'.split(); SHORT = '161a38 26305c 3a4c84 5a74ac 88a4cc bcd4e8'.split(); CUFF = '8a7a80 b4a8a4 d4ccc0 ece4d4 f8f4e8 ffffff'.split(); BRASS = '4a2618 7c4a1e b47a28 e0ad42 f8d877 fff4c0'.split()
    fold = lambda a, s, m=.55: fur(m, a, 13, 2.6, s)
    # he: a broad coat and trousers as green as in the opening, both arms forward, boots on the step
    X = 160; q = c.lump(z=0, tex=fold(86, 3)); q.ball(COAT, X, 8, 66, 82); q.ball(COAT, X, 74, 60, 42); q = c.lump(z=40); q.limb(COAT, (X, -8, 2.0), (X + 1, 52, 2.0), (X, 100, 1.8)); [c.lump(z=60, gloss=1).ball(BRASS, X - 7, y, 3.4, 3.4) for y in (50, 74)]
    for s in (-1, 1):
        q = c.lump(z=34, tex=fold(30 * s, 5 + s)); q.limb(LEG, (X + s * 26, 96, 22), (X + s * 34, 122, 21)); q = c.lump(z=30, tex=fold(88, 9 + s)); q.limb(LEG, (X + s * 34, 124, 18), (X + s * 38, 172, 13)); q = c.lump(z=40, gloss=.5); q.limb(SHOE, (X + s * 38, 166, 14), (X + s * 39, 186, 13)); q.ball(SHOE, X + s * 42, 196, 18, 11); c.lump(z=52).limb(SHOE, (X + s * 38 - 13, 164, 3.4), (X + s * 38 + 13, 164, 3.4))
    # the child: a red smock, short breeches, feet that only just reach
    K = 336; q = c.lump(z=0, tex=fold(84, 13)); q.ball(RED_, K, 24, 41, 60); q.ball(RED_, K, 78, 41, 32); [c.lump(z=44, gloss=1).ball(CUFF, K, y, 2.6, 2.6) for y in (50, 66)]
    for s in (-1, 1):
        q = c.lump(z=30, tex=fold(20 * s, 15 + s)); q.limb(SHORT, (K + s * 17, 100, 15), (K + s * 22, 121, 14.5)); c.lump(z=26, gloss=.2).limb(SKIN, (K + s * 22, 126, 10.5), (K + s * 23, 158, 7.6)); q = c.lump(z=32, tex=lambda x, y: .4 if y % 4 < 1.4 else -.1); q.limb(CUFF, (K + s * 23, 156, 8.4), (K + s * 23.5, 170, 7.8)); q = c.lump(z=36, gloss=.5); q.ball(SHOE, K + s * 25, 183, 12, 8.4); c.lump(z=44).limb(SHOE, (K + s * 23.5 - 8, 172, 2.6), (K + s * 23.5 + 8, 172, 2.6))
    # arms and hands
    if rain:
        for s, hx_ in ((-1, X - 22), (1, X + 26)): q = c.lump(z=70, tex=fold(-60 * s, 21 + s)); q.limb(COAT, (X + s * 60, 10, 22), (X + s * 64, 58, 19), (hx_ + s * 16, 82, 14)); c.lump(z=84).limb(CUFF, (hx_ + s * 14, 76, 11), (hx_ + s * 9, 82, 10.4)); hand(c, hx_, 88, 1.05, -s, SKIN, 92)
        q = c.lump(z=62, tex=fold(20, 25)); q.limb(RED_, (K - 38, 20, 15), (K - 54, 50, 13), (K - 80, 57, 10)); c.lump(z=88).limb(CUFF, (K - 80, 56, 7.6), (K - 85, 57, 7.4)); lying(c, K - 97, 58, .84, SKIN, 104)                      # on his sleeve
        q = c.lump(z=62, tex=fold(100, 26)); q.limb(RED_, (K + 38, 20, 15), (K + 47, 60, 13), (K + 33, 92, 9.5)); c.lump(z=70).limb(CUFF, (K + 33, 92, 7.4), (K + 31, 97, 7.2)); hand(c, K + 28, 103, .74, -1, SKIN, 78, False)
        ends = ((X - 22, 96, 60), (X + 26, 96, 236))
    else:
        for s, hx_, hy in ((-1, X - 40, 104), (1, X + 88, 100)): q = c.lump(z=58, tex=fold(-60 * s, 21 + s)); q.limb(COAT, (X + s * 60, 10, 22), (X + s * 70, 62, 19), (hx_ + (-s * 4 if s < 0 else -12), hy - 14, 14)); c.lump(z=70).limb(CUFF, (hx_ + (2 if s < 0 else -9), hy - 12, 11), (hx_ + (1 if s < 0 else -5), hy - 6, 10.4)); hand(c, hx_, hy, 1.05, -s, SKIN, 78, False)
        for s, hx_ in ((-1, K - 18), (1, K + 18)): q = c.lump(z=66, tex=fold(-50 * s, 25 + s)); q.limb(RED_, (K + s * 38, 20, 15), (K + s * 47, 58, 13), (hx_ + s * 11, 75, 9.5)); c.lump(z=80).limb(CUFF, (hx_ + s * 9, 72, 7.4), (hx_ + s * 6, 77, 7.2)); hand(c, hx_, 82, .78, -s, SKIN, 88)
        ends = ((K - 18, 89, 262), (K + 18, 89, 408))
    c.fire(); clay.SCALE = 1; who = kit.im; back.alpha_composite(under(who, 9, 7, a=120)); back.alpha_composite(who); kit.im = back; kit.d = ImageDraw.Draw(back)
    for x, y, e in ends:                                                   # the reins run on to the horse, past the one who looks
        x, y, e = (x - ox) * 1.5, (y - oy) * 1.5, (e - ox) * 1.5; s = 1 if e > x else -1; pts = [(x + (e - x) * (i / 40) ** 1.45 - s * 9 * math.sin(i / 40 * math.pi), y + (278 - y) * i / 40) for i in range(41)]
        for q in (pts, [(x + s * (3 + 9 * math.sin(i / 14 * math.pi)), y - 24 + 11 * math.cos(i / 14 * math.pi) - 8) for i in range(15)]):          # a flat strap of leather, sewn along its middle; its end lies over the thumb
            l([(a + 4, c_ + 5) for a, c_ in q], '1a0c18', 5) if q is pts else None; l(q, '2c1418', 7); l(q, '7a4028', 5); l([(a - 2, c_) for a, c_ in q], 'b87444', 1); [b(a, c_, 1, 2, 'ecc088') for a, c_ in q[1::2]]
    im = kit.im
    if rain:
        im = mood(im, (.66, .72, .92), (4, 8, 26), False); kit.im = im; kit.d = ImageDraw.Draw(im); q = random.Random(8); lay_ = Image.new('RGBA', im.size); d_ = ImageDraw.Draw(lay_)
        for i in range(190): x, y, n = q.uniform(-10, W + 40), q.uniform(-20, H), q.choice((9, 13, 18, 24)); a = 60 + n * 5; d_.line([(x, y), (x - n * .30, y + n)], fill=(196, 216, 244, min(190, a)))
        im.alpha_composite(lay_)
        for i in range(74):                                                # where a drop breaks
            x, y = q.uniform(4, 476), q.choice((q.uniform(97, 126), q.uniform(145, 157), q.uniform(233, 248), q.uniform(98, 126))); b(x, y, 1, 1, 'f0f8ff'); b(x - 2, y + 1, 1, 1, 'a8c0e4'); b(x + 2, y + 1, 1, 1, 'a8c0e4'); i % 3 == 0 and b(x - 1, y - 2, 1, 1, 'd0e0f8')
        for x in range(4, W, 23):                                          # what hangs under the rail, where nobody sits in front of it
            if who.getpixel((x + x % 7, 70))[3] == 0: b(x + x % 7, 70, 2, 2, 'c8dcf4'); b(x + x % 7, 72, 1, 1, 'f4fcff')
        return framed('060a20', 130, .72)
    spread([(120, 0), (210, 0), (48, 270), (-58, 270)], 'ffe8a8', 34); spread([(300, 0), (400, 0), (265, 270), (124, 270)], 'ffe8a8', 38); q = random.Random(4); [b(q.uniform(4, 476), q.uniform(0, 180), 1, 1, 'fff4c8') for _ in range(46)]
    return framed('1a0c20', 60, .80)


def page(cx, cy, w, h, turn, seed, fold=0, lines=(), tones='7a5444 b88a54 d8b078 eccc94 f8e2b4 fdeecb fff6de', shade=120):
    """A sheet of paper lying askew: turn in degrees, fold: how much of its upper left corner somebody has bent over. lines = (row, from, to, kind) in parts of
    the sheet; it is the hurry of a hand that can be seen, never a word or a number."""
    im = kit.im; px = im.load(); T = v.ramp(tones); n = len(T); ca, sa = math.cos(math.radians(turn)), math.sin(math.radians(turn)); R = int(math.hypot(w, h) / 2 + 12)
    def at(x, y): u, q = x - cx, y - cy; return u * ca + q * sa + w / 2, q * ca - u * sa + h / 2
    def inside(u, q):
        e = min(u, w - u) + (noise(3, q / 5, seed) - .5) * 3.4, min(q, h - q) + (noise(u / 5, 7, seed) - .5) * 3.4; d = min(e); return min(d, (u + q - fold) * .7) if fold else d
    for y in range(max(0, int(cy - R)), min(H, int(cy + R + 10))):
        for x in range(max(0, int(cx - R)), min(W, int(cx + R + 10))):
            if inside(*at(x - 6, y - 7)) >= 0 > inside(*at(x, y)): px[x, y] = lerp(px[x, y][:3], (14, 6, 20), shade / 255) + (255,)
    for y in range(max(0, int(cy - R)), min(H, int(cy + R))):
        for x in range(max(0, int(cx - R)), min(W, int(cx + R))):
            u, q = at(x, y); d = inside(u, q)
            if d < 0: continue
            g = noise(u / 3.1, q / 2.3, seed) * .5 + noise(u / 40, q / 30, seed + 4) * .5; t = .84 + (g - .5) * .5 - (.5 if d < 1 else .26 if d < 3 else .10 if d < 8 else 0) * (.6 + g * .7) - (.12 if abs(q - h * .5) < .8 else 0) - .10 * clip((u - w * .6) / w); px[x, y] = T[int(clip(t, 0, .999) * n)] + (255,)
            for row, a, e, kind in lines:
                y0 = row * h; i = u - a * w
                if not (0 <= i <= (e - a) * w): continue
                word = noise(i / 9, row * 31, seed + 1) > .32; wave = 1.5 * math.sin(i * 1.15 + row * 20) + 1.2 * (noise(i / 2.2, row * 17, seed) - .5)
                if kind == 'ink' and word and abs(q - y0 - wave) < .72: px[x, y] = hx('3a2a40') + (255,)
                if kind == 'pencil' and word and abs(q - y0 - wave) < .72 and noise(u * .9, q * .9, 4) > .34: px[x, y] = lerp(px[x, y][:3], hx('5a5058'), .62) + (255,)
                if kind == 'struck' and abs(q - y0 - .10 * i + (e - a) * w * .05) < .9: px[x, y] = hx('8a3a3c') + (255,)
                if kind == 'rule' and abs(q - y0) < .6: px[x, y] = hx('a8805c') + (255,)
    if fold:                                                               # the corner that was bent over lies on the sheet
        o_ = lambda u, q: (cx + (u - w / 2) * ca - (q - h / 2) * sa, cy + (u - w / 2) * sa + (q - h / 2) * ca); A, B, C_ = o_(fold, 1), o_(1, fold), o_(fold * .92, fold * .92); spread([(A[0] + 5, A[1] + 3), (B[0] + 2, B[1] + 5), (C_[0] + 5, C_[1] + 6)], '1c0c20', 110); poly([A, B, C_], tones.split()[2]); l([A, C_, B], tones.split()[1], 1); l([A, B], tones.split()[6], 1); poly([A, ((A[0] + B[0]) / 2, (A[1] + B[1]) / 2), C_], tones.split()[3])
    kit.d = ImageDraw.Draw(im)


def plume(x, y, long, angle, tones='1c1430 32264c 50406e 76659a a698c4 dcd4ec', wide=9.5):
    """A raven's feather cut to write with. (x, y) is its point, angle the way it leans, in degrees from the paper."""
    from hollow import GILT
    T = tones.split(); ca, sa = math.cos(math.radians(angle)), -math.sin(math.radians(angle)); im = kit.im; px = im.load()
    for yy in range(int(y - long - 12), int(y + 4)):
        for xx in range(int(x - 14), int(x + long + 14)):
            if not (0 <= xx < W and 0 <= yy < H): continue
            u = (xx - x) * ca + (yy - y) * sa; q = (yy - y) * ca - (xx - x) * sa; q += 5 * (u / long) ** 2 * 1.2; k = u / long
            if k < 0 or k > 1: continue
            vane = wide * math.sin(clip((k - .24) / .76) * math.pi) ** .62 * (1 if q < 0 else .72) if k > .24 else 0
            if abs(q) < (1.5 if k < .30 else 1.0): px[xx, yy] = hx(GILT[4] if k < .07 else 'f4ecf8' if k < .30 and q < 0 else 'c8bcd4' if q < .3 else '8a7ca0') + (255,); continue
            if abs(q) > vane: continue
            barb = u * .55 + abs(q) * .9; gap = noise(barb * .5, 3, 7) > .80 and abs(q) > vane * .45
            if gap: continue
            t = 2.5 + (1.0 if q < 0 else -.6) - abs(q) / max(1, vane) * 1.1 + (.7 if barb % 3 < 1 else -.2); px[xx, yy] = hx(T[int(clip(t, 0, 5))]) + (255,)


def papers():
    """The end of Count Valerian's lesson: a draft with a bent corner lies behind the bill that has to be paid, and the shadow of the pen between them."""
    import tales as t
    from hollow import AMBER, BLUE, GILT, PLUM, RED, blossom
    t.desk('160a18 2c1424 482034 6a3040 8c4648 b06a54', 9); im = kit.im; q = random.Random(3)
    for x in range(0, W): b(x, 0, 1, 9, h_(PLUM, 1.6 + .5 * math.sin(x * .2))); b(x, 9, 1, 2, GILT[3 if x % 6 < 4 else 1])                     # the hem of the curtain he keeps shut
    # a glass that is not wine
    kit.shade(420, 100, 40, 12); o(410, 96, 20, 7, '2a1022'); o(409, 94, 19, 6.4, 'b8b0cc'); o(409, 93.4, 17, 5, '6a5a80'); b(407, 58, 4, 36, 'd8d0e4'); b(407, 58, 1, 36, 'ffffff')
    for y in range(18, 62):
        e = 19 * math.sqrt(max(0, 1 - ((y - 30) / 32) ** 2)) if y > 30 else 19 - (30 - y) * .22
        for x in range(round(409 - e), round(409 + e) + 1): u = (x - 409) / max(1, e); k = 'e8e0f4' if abs(u) > .93 else None; c_ = k or (('6a1024', 'a01c2c', 'cc3434', 'ec6048')[int(clip(2.2 - u * 1.6, 0, 3))] if y > 30 else None); c_ and b(x, y, 1, 1, c_)
    o(409, 30, 18, 4, 'f08060'); o(407, 29.6, 13, 2.6, 'ffb088'); o(409, 18, 17.6, 3.6, 'e8e0f4'); o(409, 18, 16, 2.6, '4a2038'); [b(396 + i, 26 + i * 3, 2, 7 - i, 'ffffff') for i in range(3)]
    spots = [t.candle(58, 104, 46)]
    page(190, 98, 196, 178, -9, 21, 40, [(r_, .26 if r_ < .2 else .10, e, k) for r_, e, k in ((.18, .62, 'pencil'), (.27, .84, 'pencil'), (.36, .58, 'pencil'), (.46, .80, 'pencil'), (.56, .70, 'pencil'), (.66, .82, 'pencil'))] + [(.36, .08, .62, 'struck'), (.56, .08, .74, 'struck')], '6a4c48 a07a58 c4a078 dcc098 ead4b0 f2e2c4 f8eed8')
    page(282, 122, 188, 206, 4, 33, 0, [(r_, .10, e, 'ink') for r_, e in ((.20, .88), (.28, .74), (.36, .86), (.44, .52))] + [(.12, .10, .90, 'rule'), (.62, .10, .60, 'rule')]); im = kit.im
    t.wax(332, 150, 15); blossom(290, 42, 6, (RED[2], RED[4]), GILT[4])
    # the pen stands still; where its shadow falls the one sheet ends and the other begins
    sh = Image.new('RGBA', im.size); d = ImageDraw.Draw(sh); [d.line([(246 - i * .52, 148 - i * .74), (246 - (i + 1) * .52, 148 - (i + 1) * .74)], fill=(28, 10, 34, 120), width=2 + round(7 * math.sin(clip((i - 26) / 84) * math.pi))) for i in range(112)]; im.alpha_composite(sh); kit.im = im; kit.d = ImageDraw.Draw(im)
    plume(246, 148, 118, 58)
    return t.finish(spots, 100).convert('RGB')


def turned(x, y0, y1, r, tones=TIMBER, rings=(), light=-1):
    """A round leg or post from the lathe; rings = heights at which it swells. light: the side the sun is on."""
    T = v.ramp(tones); px = kit.im.load()
    for y in range(round(y0), round(y1)):
        q = r + round(sum(1.3 * math.exp(-((y - e) / 2.2) ** 2) for e in rings))
        for x_ in range(math.ceil(x - q), math.floor(x + q) + 1):
            u = (x_ - x) / max(.6, q); k = .44 + light * u * .42 - .16 * u * u + (noise(x_ * .7, y * .10, x) - .5) * .28
            if 0 <= x_ < W and 0 <= y < H: px[x_, y] = T[int(clip(k, 0, .999) * len(T))] + (255,)


def morning(foot=150, low=196, seed=4):
    """Amberlake's street on a clear morning, the sun still low behind the roofs."""
    v.heaven('6a94cc 8cb0d8 b0cce0 d4dcdc f4dcc0 fce4b4 fff0c8', 131, foot); v.orb(318, 76, 15, 'fffbe8', 'ffe8b0', 3, 1.8); v.cumulus([(120, 70, 130, 22), (430, 84, 110, 20)], 'fffaf0 f8e8e0 e8d0d0 c8bcd0 a8a8cc', 132, 'f0e0d0', False)
    v.cliffs([(60, 92, 70, 1.8), (424, 88, 80, 1.6)], '7c8cb4 98a4c0 b8bccc d8d0cc f0e0c8', 133, foot - 6, 'f0e0cc', 318, 1, None, fall=1.1, blur=.6); v.conifers(lambda x: foot - 8 + 3 * math.sin(x * .05), '4a6a84 5e8090 7c9c98 a4b89c', 134, (10, 18), 5, hx('ecdcc0'))
    story.rippled(foot - 14, foot + 4, lambda x, y: True, '6a84ac 88a4c0 acc4d0 d4dcd4 fce8c0', 135, glint=.70)
    for n, x, g, s, f in (('b_RS002', 118, foot + 8, .74, False), ('house', 372, foot + 8, .50, True)): put(world(n), x, g, s, f, mul=(1.02, .98, .96), add=(10, 6, 2))
    rows, y = [], foot + 2
    while y < low + 30: t = 3 + (y - foot) * .12; rows.append((round(y), max(3, round(t)), 0, W)); y += max(3, round(t))
    v.stones(rows, '4a4258 6a5e6c 8c7c7c ac988c ccb89c e8d4b0 fcecc8', seed, lambda x, y: .16 + .16 * math.exp(-((x - 318) / 60) ** 2), wide=2.4, worn=.4)


def sunny(beams, col='ffecb8', strength=40, dark='0e0818', edge=90, reach=.80):
    """Slanting light over the finished picture, then the dark of its corners."""
    im = kit.im; v.shafts(W, H, beams, col, strength); im.alpha_composite(kit.im); kit.im = im; return framed(dark, edge, reach)


def goods(x0, x1, y, seed, dim=.42):
    """What stands on a shelf in the shade: jars, round bottles, folded cloth, books."""
    r_ = random.Random(seed); x = x0
    while x < x1 - 8:
        k = r_.randrange(4); c_ = r_.choice(('8a3a3c', '3a6a6c', 'a87a34', '5a4a84', '4a7a4c')); m = kit.mix(c_, '140a18', dim); n = kit.mix(c_, 'ffd8a0', .30 - dim * .5)
        if k == 0: w_ = 8; b(x, y - 20, w_, 20, m); b(x, y - 20, 2, 20, n); b(x + 2, y - 23, 4, 3, m); b(x, y - 13, w_, 5, kit.mix('e8d0a4', '140a18', dim * .6))
        elif k == 1: w_ = 13; o(x + 6, y - 6, 6, 6, m); o(x + 5, y - 7, 4, 4, n); b(x + 4, y - 15, 5, 4, m); b(x + 4, y - 15, 5, 1, 'c8a878')
        elif k == 2: w_ = 15; b(x, y - 6, 14, 6, m); b(x, y - 6, 14, 1, n); b(x + 2, y - 11, 11, 5, kit.mix(m, '8c6444', .5)); b(x + 2, y - 11, 11, 1, 'a8845c')
        else: w_ = 6; b(x, y - 17, 5, 17, m); b(x, y - 17, 1, 17, n); b(x, y - 12, 5, 1, 'c8a050')
        x += w_ + 3


BOARD = '1c0e14 3a1e1e 60342a 8c5638 b88050 dcac6c f8dca0'; SHADE = '120a14 20121c 34201f 4c3028 6a4634 8c6444'


def sign():
    """The first morning after the account was paid. The chair stands before the shop with its back to the reader; the sheet over it has its writing on the
    other side, for whoever comes along the street."""
    begin(); morning()
    # one looks out of the shop: step, posts, lintel, a shelf at each side
    v.stones([(178, 12, 80, 400), (190, 16, 74, 406)], '3a3040 584a54 7c6a68 a08a78 c4ac8c e4d0a8', 141, lambda x, y: .14 - .18 * abs(x - 250) / 170, wide=3.4); v.planks(0, W, 206, 270, SHADE + ' b48858', 142, True, 13, lambda x, y: .02 + .34 * math.exp(-((x - 226) / 120) ** 2) - .10 * clip((y - 220) / 50))
    for x0, x1 in ((0, 84), (396, 480)): v.planks(x0, x1, 0, 206, SHADE, 143 + x0, False, 21, lambda x, y: -.06); b(x0, 204, x1 - x0, 3, '120a14')
    v.beam(84, 0, 100, 208, BOARD, 145, -.12); v.beam(380, 0, 396, 208, BOARD, 146, -.20); v.beam(76, 0, 404, 18, BOARD, 147, -.16); [b(99, y, 1, 1, 'fce4b0') for y in range(20, 206) if y % 5]; [b(380, y, 1, 1, 'fce4b0') for y in range(20, 206) if y % 7]
    for x0 in (8, 404):
        for y in (62, 118): v.beam(x0, y, x0 + 68, y + 6, BOARD, 150 + y + x0, -.22); goods(x0 + 5, x0 + 66, y, x0 + y)
    # the chair; the sun comes through its back, and the light lies on the step in stripes
    cx = 236
    for x in (cx - 43, cx - 22, cx - 1, cx + 20, cx + 41): spread([(x - 3, 184), (x + 3, 184), (x - 14, 270), (x - 26, 270)], '241428', 120)
    spread([(cx - 52, 196), (cx + 46, 196), (cx + 40, 214), (cx - 60, 214)], '241428', 110); spread([(cx - 40, 184), (cx + 36, 184), (cx + 14, 270), (cx - 66, 270)], 'ffe8a8', 26)
    seat(cx - 41, cx + 42, 113, 124, seed=5, patch=False, deep=8); v.beam(cx - 46, 131, cx + 47, 139, BOARD, 160, .06)
    for x in (cx - 34, cx + 35): turned(x, 138, 181, 3.4, BOARD, (148, 166), 1)
    v.beam(cx - 34, 158, cx + 36, 163, BOARD, 161, -.05)
    for x in (cx - 21, cx, cx + 21): turned(x, 52, 128, 3.0, BOARD, (62, 90, 118), 1)
    for x in (cx - 45, cx + 45): turned(x, 32, 188, 4.6, BOARD, (42, 78, 128, 150, 172), 1); o(x, 30, 5.6, 5.4, '60342a'); o(x + .8, 29.4, 4.4, 4.2, 'b88050'); o(x + 2, 28, 2, 2, 'f8dca0')
    v.beam(cx - 47, 42, cx + 48, 56, BOARD, 162, .10); v.beam(cx - 45, 92, cx + 46, 99, BOARD, 163, .02); [b(x, 41, 1, 1, 'fff0c0') for x in range(cx - 46, cx + 47, 2)]
    # the wrapping paper: folded once over the rail, still with the creases of the parcel and a bit of its string
    P = v.ramp('5a3a2c 865c3c b08050 d0a46c e8c48c f8dcac fff0cc'); px = kit.im.load(); a, e = cx - 33, cx + 25
    for y in range(38, 91):
        for x in range(a - 2, e + 3):
            u = (x - a) / (e - a); side = 1.4 * math.sin(y * .13) + (noise(1, y / 6, 3) - .5) * 2; low = 87 + 2.4 * math.sin(x * .16) + (noise(x / 5, 2, 3) - .5) * 3 - 3 * (u > .84)
            if not (a + side <= x <= e + side and y < low): continue
            crease = min(abs(u - .34), abs(u - .70)); k = .60 + .16 * u - .10 * abs(math.sin(x * .16 + .6)) + (noise(x * .35, y * .35, 5) - .5) * .26 - (.24 if crease < .012 else -.10 if crease < .035 else 0) - (.26 if y in (56, 57) else 0) + (.22 if y < 41 else 0) - (.16 if abs(y - 72) < .8 else 0) - (.2 if y > low - 2 else 0) + .05 * (abs(u - .16) < .06 or abs(u - .53) < .05 or abs(u - .90) < .05)
            px[x, y] = P[int(clip(k, 0, .999) * 7)] + (255,)
    l([(a - 1, 48), (a - 7, 58), (a - 5, 68), (a - 10, 76)], '6a2a2c', 2); l([(a - 2, 47), (a - 8, 57), (a - 6, 67), (a - 11, 75)], 'd8604c', 1)
    return sunny([(318, 30, -.52), (362, 18, -.46), (272, 16, -.60)])


def slope(near, far, deep, tones, seed, light=0.0):
    """A board that goes away from the reader. near and far: its left and right corner there; deep: how thick it is there."""
    T = v.ramp(tones); n = len(T); px = kit.im.load(); (a, c_), (d, e) = near, far; along = lambda p, q, t: (p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t); long = int(max(math.dist(a, d), math.dist(c_, e)) * 1.6); wide = int(max(math.dist(a, c_), 6) * 1.7)
    def dot(x, y, k):
        x, y = round(x), round(y)
        if 0 <= x < W and 0 <= y < H: px[x, y] = T[int(clip(k, 0, .999) * n)] + (255,)
    for i in range(long + 1):
        z = i / long; g = z ** 1.25 * 46; P, Q = along(a, d, z), along(c_, e, z); th = deep[0] + (deep[1] - deep[0]) * z
        for j in range(int(th * 1.6) + 1): y = j / 1.6; dot(Q[0], Q[1] + y, .32 + light - .22 * y / max(1, th) + (noise(g, y * .5, seed) - .5) * .34)
        for j in range(wide + 1): s = j / wide; x, y = along(P, Q, s); dot(x, y, .58 + light + (noise(g * .13, s * 15 + 2.2 * noise(g * .10, s * 2, seed), seed) - .5) * .46 + (noise(g * .5, s * 34, seed + 1) - .5) * .22 + (.22 if s > .95 or s < .04 else 0) - (.40 if abs(s - .5) < .014 else 0))
    for i in range(wide * 2 + 1):
        s = i / wide / 2; x, y = along(a, c_, s)
        for j in range(int(deep[0] * 1.6) + 1): q = j / 1.6; ring = noise(math.hypot((s - .5) * 14, (q / deep[0] - .5) * 5) * 1.6, 1, seed); dot(x, y + q, .52 + light - .18 * q / deep[0] + (ring - .5) * .5)


def through():
    """Four people wait and there is one chair; so somebody comes back with a bench, and it goes in by the window. Whose hands they are is not to be seen."""
    begin(); morning(150, 196, 14); im = kit.im; outside = mood(im, (1.0, .97, .94), (6, 2, 4), False); kit.im = outside; kit.d = ImageDraw.Draw(outside)
    # the bench comes in from the upper right; whoever stands in the street holds its far end
    c = Clay(W, H); SKIN = '5a2a2c 8c4a3c c07c58 e4a878 f8cc9c ffe8c4'.split(); OCHRE = '3a1e18 6a3a1e a0642a d0923e ecc068 fce4a0'.split(); LINEN = '6a5a68 948490 bcb0ac dcd4c4 f4ecdc ffffff'.split(); fold = lambda a, s, m=.5: fur(m, a, 13, 3.0, s)
    q = c.lump(z=0, tex=fold(20, 3)); q.limb(OCHRE, (404, 108, 21), (372, 104, 16), (346, 92, 12.5)); c.lump(z=16, tex=lambda x, y: .3 if (x + y) % 5 < 2 else -.1).limb(OCHRE, (347, 90, 13.4), (341, 88, 13)); c.lump(z=12).limb(SKIN, (342, 88, 8.6), (332, 84, 8))
    c.fire(); arm = kit.im; kit.im = outside; kit.d = ImageDraw.Draw(outside); outside.alpha_composite(arm)
    # the wall with the window: plaster over a dado of boards, the frame deep enough to stand flowers on
    room = Image.new('RGBA', (W, H)); kit.im = room; kit.d = ImageDraw.Draw(room); px = room.load(); T = v.ramp('3a2434 5c3c44 86604e ae8662 d0ac7c e8cc9c f8e4bc'); x0, x1, y0, y1 = 118, 384, 20, 132
    for y in range(0, 176):
        for x in range(0, W):
            if x0 <= x < x1 and y0 <= y < y1: continue
            k = .44 + .10 * clip((x - 60) / 300) - .22 * clip((40 - y) / 40) + (noise(x * .05, y * .06, 31) - .5) * .26 + (noise(x * .4, y * .4, 32) - .5) * .12; px[x, y] = T[int(clip(k, 0, .999) * 7)] + (255,)
    v.planks(0, W, 176, 270, BOARD, 171, False, 24, lambda x, y: -.10 - .12 * clip((y - 200) / 60)); v.beam(0, 170, W, 179, BOARD, 172, .08); [v.beam(x, 0, x + 16, 172, BOARD, 173 + x, -.06) for x in (30, 436)]; v.beam(0, 0, W, 12, BOARD, 174, -.12)
    for a in (x0 - 13, x1): v.beam(a, y0 - 12, a + 13, y1 + 4, BOARD, 175 + a, .02)
    v.beam(x0 - 13, y0 - 12, x1 + 13, y0, BOARD, 176, .06); b(x0, y0, 2, y1 - y0, 'fce4b0'); b(x1 - 2, y0, 2, y1 - y0, '3a1e1e'); v.beam(x0 - 20, y1, x1 + 20, y1 + 11, BOARD, 177, .16); b(x0 - 16, y1 + 11, x1 - x0 + 32, 3, '2a1420')
    for s, a in ((-1, x0 - 13), (1, x1 + 13)):                            # the casements stand open against the wall
        w_ = 46; e = a - w_ if s < 0 else a; b(e, y0 - 4, w_, y1 - y0 + 4, '60342a'); b(e, y0 - 4, w_, 2, 'dcac6c'); b(e, y0 - 4, 2, y1 - y0 + 4, 'b88050'); [b(e + 5 + i * 19, y0 + 1 + j * 36, 17, 33, ('8cb0c4', 'a8c4cc', '9cbcc8')[(i + j) % 3]) or l([(e + 7 + i * 19, y0 + 28 + j * 36), (e + 18 + i * 19, y0 + 6 + j * 36)], 'dcecec', 1) for i in range(2) for j in range(3)]; b(e + (w_ - 3 if s < 0 else 0), y0 - 4, 3, y1 - y0 + 4, '3a1e1e')
    outside.alpha_composite(room); kit.im = outside; kit.d = ImageDraw.Draw(outside)
    # flowers that had to make room
    story.pot(150, y1 + 1, 3, [('e86a7c', 'fff0d8'), ('ffb8b0', 'e86a7c')], 7); story.pot(168, y1 + 2, 5, [('f0b040', 'fff4c8'), ('ffe08c', 'b87020')], 6)
    # the bench itself, over the sill; one half is in already
    spread([(214, 143), (392, 143), (300, 172), (120, 196), (70, 190)], '1c0c18', 90); legs = '2a141c 4a2624 744030 a0663e c89058 ecc484 fce8b8'
    turned(150, 160, 230, 5.4, legs, (178,), 1); turned(112, 168, 240, 5.4, legs, (186,), 1); slope(((72, 140), (134, 172)), ((318, 74), (344, 88)), (13, 6), legs, 181, .06)
    turned(330, 92, 130, 3.0, legs, (104,), 1)
    c = Clay(W, H); q = c.lump(z=0, tex=fold(-35, 7)); q.limb(LINEN, (-14, 214, 30), (18, 190, 25), (46, 170, 18)); c.lump(z=18, tex=lambda x, y: .25 if (x - y) % 6 < 2 else -.1).limb(LINEN, (45, 170, 19), (53, 165, 18.4)); c.lump(z=10).limb(SKIN, (54, 164, 12), (66, 157, 11)); hand(c, 78, 150, 1.35, 1, SKIN, 24)
    q = c.lump(z=0); hand(c, 326, 82, .84, -1, SKIN, 20); c.fire(); who = kit.im; outside.alpha_composite(under(who, 5, 6, a=110)); outside.alpha_composite(who); kit.im = outside; kit.d = ImageDraw.Draw(outside)
    return sunny([(330, 34, -.70), (380, 18, -.62), (280, 14, -.76)], 'ffe8b0', 44, '120818', 90, .80)


def shade(n):
    """The morning after somebody signed again. 0: he has sat down and his shadow is still on its feet; 1: now it sits as well; 2: he has moved over, and it has
    the other half of the seat."""
    import grand, tales as t
    begin(); T = v.ramp('2c1c34 4a3044 6e4c50 966e5c bc946c dcb888 f0d8a8 fff0c8'); px = kit.im.load(); left, right = 176, 392
    lit = lambda x, y: left + (y - 20) * .30 < x < right + (y - 20) * .30 and 14 < y < 178
    for y in range(0, 180):
        for x in range(0, W):
            on = lit(x, y); u = (x - left - (y - 20) * .30) / (right - left); bar = on and (abs(u - .5) < .012 or abs(y - 66) < 1.6 or abs(y - 122) < 1.6); k = .30 + (.40 if on and not bar else .05 if bar else 0) - .10 * clip((30 - y) / 30) - .08 * abs(x - 260) / 260 + (noise(x * .05, y * .06, 41) - .5) * .20 + (noise(x * .4, y * .4, 42) - .5) * .10; px[x, y] = T[int(clip(k, 0, .999) * 8)] + (255,)
    # the room: posts, a shelf, a broom, the coat-hooks on which nobody has hung anything yet
    v.beam(0, 0, W, 13, BOARD, 191, -.10); [v.beam(x, 0, x + 17, 180, BOARD, 192 + x, -.10) for x in (26, 440)]; v.beam(0, 172, W, 182, BOARD, 194, .04); v.planks(0, W, 182, 270, BOARD, 195, True, 14, lambda x, y: -.06 + .20 * math.exp(-((x - 330) / 110) ** 2) * (y < 240))
    v.beam(52, 70, 150, 77, BOARD, 196, .02); goods(58, 146, 70, 9, .22); [v.beam(x, 77, x + 5, 86, BOARD, 197 + x, -.1) for x in (62, 134)]; v.beam(52, 118, 150, 125, BOARD, 198, .02); goods(58, 146, 118, 12, .22); [v.beam(x, 125, x + 5, 134, BOARD, 199 + x, -.1) for x in (62, 134)]
    l([(424, 44), (428, 176)], '4a2624', 4); l([(423, 44), (427, 176)], 'b87c4c', 1); poly([(420, 150), (434, 150), (440, 182), (416, 182)], '8a5a2a'); [l([(422 + i * 2, 152), (418 + i * 3.4, 182)], ('d8a450', 'f0c870', 'b47a34')[i % 3], 1) for i in range(7)]; b(420, 152, 14, 2, '6a2a2c')
    # the seat: a low bench along the wall and on it the blue cushion
    im = kit.im; man, mx, my = grand.person('merchant', 'glad' if n == 2 else None); t.on(im); at = (250, 250, 214)[n]
    def dark_of(x, foot, high, lean, cut):
        """His outline on the wall: high as many times as he is, leaning away from the window, and cut off where the seat hides it."""
        q = im.load(); a_ = man.getchannel('A').load(); top = 34; m = {(i, j): a_[i, j] or any(a_[max(0, i - k), j] for k in range(8)) and any(a_[min(man.width - 1, i + k), j] for k in range(8)) for j in range(man.height) for i in range(man.width)}
        for y in range(max(0, int(foot - (my - top) * high)), min(cut, H)):
            for xx in range(max(0, int(x - 90)), min(W, int(x + 90))):
                s = my - (foot - y) / high; r = mx + (xx - x - (foot - y) * lean) / (high * .96)
                if 0 <= s < man.height and 0 <= r < man.width and s < my - 1 and m[int(r), int(s)]: q[xx, y] = tuple(int(a * k + c_) for a, k, c_ in zip(q[xx, y][:3], (.40, .34, .52), (10, 4, 26))) + (255,)
    if n == 0: dark_of(at + 66, 172, 1.40, .10, 172)
    if n == 1: dark_of(at + 64, 164, 1.04, .02, 152)
    if n == 2: dark_of(at + 84, 164, 1.0, 0, 152)
    x0, x1 = 160, 372; spread([(x0 - 6, 183), (x1 + 6, 183), (x1 + 26, 192), (x0 + 12, 192)], '140a1c', 130)
    for x in (x0 + 12, x1 - 12): turned(x, 160, 184, 5, BOARD, (168,), -1)
    v.beam(x0, 158, x1, 166, BOARD, 201, .08); seat(x0 + 4, x1 - 4, 145, 153, seed=5, deep=7, dent=0, at=(x0 + x1) // 2 + 34)
    sh = Image.new('RGBA', im.size); ImageDraw.Draw(sh).ellipse((at - 26, 147, at + 28, 157), fill=(16, 10, 46, 110)); im.alpha_composite(sh); im.alpha_composite(man, (round(at - mx), round(170 - my))); t.on(im)
    return sunny([(150, 40, .30), (206, 30, .30), (268, 24, .30)], 'ffe8b8', 34, '120818', 90, .80)


def lamp():
    """Over the last of the flight, 640 by 360 dots: the town grows quiet, and one house beside the canal, which has nothing to sell, has a light in its window
    for whoever is still on the road. Its door and its other window stay dark."""
    im = Image.new('RGBA', (640, 360)); px = im.load(); hx_, hy = 109, 334
    for y in range(360):
        for x in range(640):
            d = math.hypot((x - hx_) / 1.15, y - hy); near = math.exp(-(d / 30) ** 2); a = 176 - 150 * math.exp(-(d / 62) ** 2); a = round(a / 13) * 13                    # bands, not a smear
            c_ = lerp((14, 10, 40), (255, 176, 84), .85 * near); px[x, y] = c_ + (round(max(a, 96 * near)),)
    d = ImageDraw.Draw(im)
    d.ellipse((hx_ - 6, hy - 6, hx_ + 6, hy + 6), fill=hx('5a2a24') + (255,)); d.ellipse((hx_ - 5, hy - 5, hx_ + 5, hy + 5), fill=hx('f0a23c') + (255,)); d.ellipse((hx_ - 4, hy - 3, hx_ + 3, hy + 4), fill=hx('ffd470') + (255,)); d.ellipse((hx_ - 2, hy - 1, hx_ + 2, hy + 3), fill=hx('fff4c0') + (255,))
    d.line([(hx_, hy - 5), (hx_, hy + 5)], fill=hx('7a3a24') + (255,)); d.line([(hx_ - 5, hy), (hx_ + 5, hy)], fill=hx('7a3a24') + (255,)); d.rectangle((hx_ - 1, hy + 1, hx_ + 1, hy + 3), fill=hx('fffbe0') + (255,))
    for k in range(9): y = hy + 9 + k; w_ = 4 + k * 1.5; [px.__setitem__((x, y), hx('ffc868') + (round(120 - k * 11),)) for x in range(round(hx_ + 1 - w_), round(hx_ + 3 + w_)) if 0 <= x < 640 and y < 360 and noise(x / 3, y, 8) > .34]      # light on the grass
    r_ = random.Random(6)
    for k in range(17): x = 121 + r_.randrange(17); y = 315 + r_.randrange(10); n = r_.randrange(2, 6); [px.__setitem__((x + i, y), hx(r_.choice(('ffd070', 'f4a848', 'fff0b0'))) + (230,)) for i in range(n) if 0 <= y < 360]                               # and on the canal beside it
    return im


def tongue(x, g, h, w, lean, seed, tones='8a2418 c8401c ec6c24 fca038 ffcc58 fff0a8'):
    """A flame, drawn row by row: red at its edge, almost white at its heart."""
    T = [hx(c_) + (255,) for c_ in tones.split()]; px = kit.im.load()
    for i in range(round(h)):
        t = i / h; y = math.floor(g) - i; r = w * (1 - t) ** .75 * (.72 + .55 * math.sin(clip(t * 1.25 + .12) * math.pi)) + .4; m = x + lean * t * t * h * .5 + 2.4 * math.sin(t * 5.5 + seed) * t
        for x_ in range(math.ceil(m - r), math.floor(m + r) + 1):
            k = 1 - abs(x_ - m) / max(.7, r); k = k * 1.15 * (1 - t * .62) + .10 + (noise(x_ * .6, y * .4, seed) - .5) * .22
            if 0 <= x_ < W and 0 <= y < H: px[x_, y] = T[int(clip(k, 0, .999) * 6)]


def hotter():
    """Isolde's pot once more, on a day when the fire under it is stronger than yesterday."""
    import tales as t
    t.SPARE.clear(); t.forest(); begin_ = kit.im; q = random.Random(12)
    for k in range(11): u = k / 10 * 2 - 1; tongue(170 + u * 50, 192 - 7 * u * u, 30 + 26 * abs(u) ** .7 + q.uniform(-5, 7), 7.5, u * .28, k * 1.7)
    t.cauldron(170, 186); [tongue(170 + (k - 4) * 10.5, 194 - ((k - 4) / 4) ** 2 * 6, 13 + q.uniform(0, 9) + abs(k - 4) * 1.6, 5.4, (k - 4) * .06, k * 2.3 + 1) for k in range(9)]
    for x0, y0, x1, y1 in ((118, 188, 162, 197), (222, 188, 176, 198), (140, 199, 204, 195)): l([(x0, y0 + 2), (x1, y1 + 2)], '1c0e14', 6); l([(x0, y0), (x1, y1)], '4a2624', 5); l([(x0, y0 - 1), (x1, y1 - 1)], '7a4630', 2); o(x1, y1, 3, 3, 'b87c4c'); o(x1, y1, 1.4, 1.4, 'e8a45c')
    for k in range(9): a = k / 8 * 2 - 1; o(170 + a * 32, 132 - (1 - a * a) * 5 - k * 7 % 5, 3.4 + k % 3, 2.8 + k % 3 * .9, 'f0ffd8' if k % 2 else '9af07c')                                                             # it boils over, almost
    for k in range(13): b(round(170 + q.uniform(-64, 64)), round(170 - q.uniform(0, 74)), 1 + k % 2, 1 + k % 2, ('ffcc58', 'fca038', 'ec6c24')[k % 3])                                                                  # sparks
    t.actor('isolde', 292, 186, True); x = 96; b(x - 24, 160, 48, 5, t.DARKWOOD[4]); b(x - 24, 160, 48, 1, t.DARKWOOD[6]); [b(x + s * 20 - 2, 165, 4, 22, t.DARKWOOD[2]) for s in (-1, 1)]
    [t.flask(x - 16 + k * 11, 160, c_) for k, c_ in enumerate(('58b8e8', 'e87ab8', 'f8c040', '8ad870'))]; t.crow(376, 126)
    return t.finish(list(t.SPARE) + [t.glow(170, 184, 128, 'ff9a40', .52), t.glow(230, 186, 90, 'ffb060', .26)], 90).convert('RGB')


# ---- Plumhollow --------------------------------------------------------------------------------------------------------------------------------------------
CHINA = '4c5078 7a82a8 a8b4cc ccd6e0 e8ecec f8f6ec fffef8'                    # the cups of the teahouse: white, with a blue band and a plum blossom


def bowl(x, g, r, tall, over=False, tea=None, warm=-1):
    """A small teacup without a handle, seen a little from above. g: where it stands, over: it stands on its rim, warm: the side the lantern is on."""
    from hollow import BLUE
    T = v.ramp(CHINA); B = v.ramp(' '.join(BLUE)); px = kit.im.load(); flat = .30; top, low = g - tall, g
    def wide(k): return r * (.50 + .50 * clip(k) ** .55)                       # k: 0 at the foot, 1 at the rim
    for y in range(round(top - r * flat) - 2, round(low + r * flat) + 3):
        for x_ in range(round(x - r) - 1, round(x + r) + 2):
            if not (0 <= x_ < W and 0 <= y < H): continue
            u = (x_ - x) / r; best = None
            for i in range(round(tall) + 1):                                  # the nearest ring of the wall that covers this dot
                k = i / tall; w_ = wide(k); e = (x_ - x) / w_
                if abs(e) > 1: continue
                cy = (low - i) if not over else (top + i); f = cy + math.sqrt(1 - e * e) * w_ * flat
                if abs(f - y) < .62: best = (k, e); break
            if best:
                k, e = best; t = .60 + warm * e * .34 - .20 * e * e - (.16 if k < .16 else 0) + (noise(x_ * .3, y * .3, 4) - .5) * .06; band = .60 < k < .76; c_ = (B if band else T)[int(clip(t if not band else t * .8, 0, .999) * 7)]
                if .24 < k < .52 and any((e * r - q) ** 2 + ((k - .38) * tall * 1.1) ** 2 < 3.0 for q in (-r * .52, 0, r * .52)): c_ = B[int(clip(t * .7, 0, .999) * 7)]
                px[x_, y] = c_ + (255,)
    if over:                                                               # its foot looks up: a ring, unglazed inside
        w_ = wide(0); o(x, top, w_, w_ * flat + .6, 'ccd6e0'); o(x + warm * .6, top - .6, w_, w_ * flat, 'fffef8'); o(x, top, w_ * .72, w_ * flat * .62, 'a89a94'); o(x, top + .8, w_ * .62, w_ * flat * .46, 'c8b8a8')
    else:
        o(x, top, r, r * flat + .4, 'f8f6ec'); o(x, top, r - 1.4, r * flat - .8, '8a94b8'); o(x, top + 1, r - 1.8, r * flat - 1.6, tea or 'a87030')
        if tea: o(x + warm * r * .28, top + .6, r * .42, r * flat * .34, 'e8c46c'); o(x + warm * r * .36, top + .2, r * .16, r * flat * .16, 'fff4c4')
        l([(x + math.cos(math.radians(a)) * r, top + math.sin(math.radians(a)) * r * flat) for a in (range(150, 236, 8) if warm < 0 else range(304, 390, 8))], 'ffe8a0', 1)


def kept():
    """Madam Cha's table by the window: one cup steams beside a hand, one lies upside down on a folded cloth, and the lantern touches the rim of both."""
    import hollow as z, tales as t
    from hollow import AMBER, BLUE, DARKWOOD, GILT, JADE, RED, WHITE
    begin(); wood = ' '.join(DARKWOOD); im = kit.im; t.on(im)
    # the wall: panels of teal lacquer between red posts, and the round window over the lake at dusk
    J = v.ramp(' '.join(JADE)); px = im.load()
    for y in range(0, 124):
        for x in range(0, W):
            i, j = (x + 4) % 48, (y + 6) % 62; e = min(i, 47 - i, j, 61 - j); inner = e >= 8; edge = e in (5, 6, 7); face = (1 if min(i, j) == e else -1) if edge else 0        # a sunk panel in its frame
            k = (.30 if inner else .40) + face * .12 - .05 * (e == 0) * 3 + .24 * math.exp(-((x - 262) / 130) ** 2 - ((y - 30) / 76) ** 2) - .10 * clip((x - 380) / 100) + (noise(x * .05, y * .02, 301) - .5) * .08 + (noise(x * .7, y * .05, 302) - .5) * .05; px[x, y] = J[int(clip(k, 0, .999) * 7)] + (255,)
            if e == 4: px[x, y] = hx(GILT[3 if face_(i, j) else 1]) + (255,)
            if inner and (i - 23.5) ** 2 / 90 + (j - 30.5) ** 2 / 90 < 1 and ((i - 23.5) ** 2 + (j - 30.5) ** 2) ** .5 > 7.6: px[x, y] = hx(GILT[2]) + (255,)
            if inner and abs(i - 23.5) + abs(j - 30.5) < 4: px[x, y] = hx(RED[3] if abs(i - 23.5) + abs(j - 30.5) > 1.6 else GILT[4]) + (255,)
    cx, cy, r = 344, 58, 66; begin(); v.heaven('2c2454 4c3270 80487c b8687c e8946c fcc47c fce4a8', 302, 82); v.orb(378, 64, 11, 'fff4c8', 'ffc078', 3, 1.7); v.wisps(9, 'f8b080 d88088 fcd0a0', 303, 14, 60, (24, 70), False)
    v.cliffs([(300, 48, 60, 1.7), (400, 56, 56, 1.8)], '3a2c5c 54406c 745478 986c80 c08c84', 304, 86, 'c88884', 378, 1, None, fall=1, blur=.5); story.rippled(84, 130, lambda x, y: True, '2c2858 4a3c70 7a5480 bc7080 f0a878', 305, glint=.8); out = kit.im
    m = Image.new('L', (W * 4, H * 4)); ImageDraw.Draw(m).ellipse(((cx - r) * 4, (cy - r) * 4, (cx + r) * 4, (cy + r) * 4), fill=255); m = m.resize((W, H), Image.BOX).point(lambda q: 255 if q > 127 else 0)
    kit.im = im; kit.d = ImageDraw.Draw(im); [o(cx, cy, r + q, r + q, c_) for q, c_ in ((9, RED[0]), (8, RED[2]), (6, RED[3]), (4, GILT[2]), (3, GILT[4]), (2, DARKWOOD[0]))]; im.paste(out, (0, 0), m); kit.d = ImageDraw.Draw(im)
    px = im.load()
    for a in range(0, 360, 2):                                             # the ring is turned wood and has a lit side
        q = math.radians(a); x, y = cx + math.cos(q) * (r + 7.4), cy + math.sin(q) * (r + 7.4); 0 <= x < W and 0 <= y < H and math.cos(q) < -.2 and b(x, y, 1, 1, RED[4])
    for x in (cx - 30, cx + 30): b(x - 1, cy - 60, 3, 120, DARKWOOD[1]); b(x - 1, cy - 60, 1, 120, DARKWOOD[4])
    b(cx - r, cy - 26, r * 2, 3, DARKWOOD[1]); b(cx - r, cy - 26, r * 2, 1, DARKWOOD[4]); [b(cx - 47 + i * 31, cy - 26, 2, -36 + 66, DARKWOOD[1]) for i in ()]
    for x in (0, 232, 462): z.column(x + 9, 0, 130, 19, RED, False)
    # the table: one broad old board, worn pale where cups are put down
    v.planks(0, W, 121, 270, wood, 311, True, 38, lambda x, y: .02 + .22 * math.exp(-((x - 214) / 150) ** 2 - ((y - 140) / 46) ** 2) - .10 * clip((y - 170) / 90)); b(0, 119, W, 3, DARKWOOD[5]); b(0, 119, W, 1, 'f8d8a0'); b(0, 122, W, 1, DARKWOOD[1])
    for x, y, r_ in ((262, 146, 17), (90, 152, 15)): kit.im.alpha_composite(ring(x, y, r_))
    # a folded cloth under the window, blue with a white hem, and on it the cup nobody drinks from
    poly([(296, 141), (398, 137), (420, 157), (308, 163)], BLUE[1]); poly([(294, 137), (396, 133), (418, 152), (306, 158)], BLUE[3]); poly([(294, 137), (396, 133), (401, 137.6), (297, 142)], BLUE[4]); q = random.Random(5)
    px = kit.im.load()
    for y in range(133, 160):                                              # its weave, and the mark of the fold
        for x in range(292, 420):
            if px[x, y][:3] in (hx(BLUE[3]), hx(BLUE[4])): d = ((x + y) % 4 == 0) * 8 - ((x - y) % 5 == 0) * 10 + (noise(x * .08, y * .12, 6) - .5) * 46; px[x, y] = tuple(int(clip(a + d, 0, 255)) for a in px[x, y][:3]) + (255,)
    l([(306, 158), (418, 152)], WHITE[5], 2); l([(396, 133), (418, 152)], WHITE[4], 1); l([(347, 135), (362, 155)], BLUE[2], 1); l([(348, 135), (363, 155)], BLUE[5], 1); [b(300 + i * 11, 139 - i * .42, 5, 1, WHITE[4]) for i in range(9)]
    spread([(338, 149), (384, 146), (404, 156), (356, 160)], '0c0a28', 90); bowl(356, 147, 25, 27, True)
    # the other one, and the hand that has poured it: an old woman's, out of a sleeve of ochre silk with a green hem
    spread([(172, 158), (226, 156), (258, 166), (196, 170)], '1c0a14', 120); o(196, 158, 34, 9.6, DARKWOOD[1]); o(195, 156, 34, 9.2, DARKWOOD[4]); o(195, 155.4, 32, 8.2, DARKWOOD[3]); l([(195 + math.cos(math.radians(a)) * 34, 156 + math.sin(math.radians(a)) * 9.2) for a in range(180, 270, 9)], 'f0c080', 1); bowl(195, 154, 27, 32, False, 'b87c34', 1)
    import clay; back = kit.im; clay.SCALE = 1.5; c = Clay(W / 1.5, H / 1.5); SILK = '3a1a1c 6a3420 985428 c47c38 e4a858 f8d494'.split(); HEM = JADE[1:7]; SKIN = '5a2a2c 8c4a3c c07c58 e4a878 f8cc9c ffe8c4'.split(); CREAM = '7a6470 b09c94 dcccb0 f4e8cc fcf6e4 ffffff'.split(); fold = lambda a, s: fur(.6, a, 13, 2.6, s)
    q = c.lump(z=0, tex=fold(-14, 3)); q.slab(SILK, [(-20, 44), (30, 60), (64, 76), (67, 96), (65, 114), (24, 118), (-20, 122)], rise=20); q = c.lump(z=24, tex=lambda x, y: .5 if int(y) % 7 < 1 else 0); q.limb(HEM, (60, 77, 3.8), (64.5, 86, 4.6), (66, 96, 4.8), (64.5, 106, 4.6), (61, 114, 3.8))
    q = c.lump(z=-2); q.limb(CREAM, (69, 96.5, 10.6), (73, 97, 9.6)); q = c.lump(z=2, gloss=.1); q.limb(SKIN, (62, 97, 7.4), (76, 98, 8)); q = c.lump(z=8, gloss=.15); q.ball(SKIN, 82, 98, 12, 9.4)
    for i, (e, n, d_, r_) in enumerate(((-6.0, 17, 0, 3.3), (-1.4, 21, 2, 3.5), (3.4, 20, 2, 3.4), (7.6, 15, 1, 3.0))): f = c.lump(z=12 + i * .8, gloss=.25); f.limb(SKIN, (84, 98 + e * .8, r_), (84 + n * .55, 96.4 + e, r_ * 1.02), (84 + n, 98.6 + e + d_, r_ * .82)); c.mark(round(84 + n + 1), round(97.6 + e + d_), 'f8d8b8', 1, 2)
    f = c.lump(z=20, gloss=.25); f.limb(SKIN, (80, 91, 4.2), (90, 86.4, 3.7), (98, 87.4, 2.9)); c.mark(100, 86, 'f8d8b8', 1, 2)
    q = c.lump(z=22, gloss=1); q.limb('0d2230 1c6563 2f8c74 5fb68c a6dcab f4ffe8'.split(), (70, 90, 1.7), (72.5, 98, 2.0), (70, 106, 1.7))          # a ring of jade at her wrist
    c.fire(); clay.SCALE = 1; who = kit.im; back.alpha_composite(under(who, 5, 5, a=120)); back.alpha_composite(who); kit.im = back; kit.d = ImageDraw.Draw(back)
    # the lantern between them
    import extras
    z.lantern(270, -8, 22, AMBER, True, True, 8); im = kit.im; t.on(im)
    glow_ = [t.glow(270, 24, 150, 'ffb860', .40), t.glow(270, 24, 66, 'ffe0a0', .30), t.glow(378, 64, 60, 'ffa868', .20)]
    return t.finish(glow_, 96).convert('RGB')


def face_(i, j): return min(i, j) <= min(47 - i, 61 - j)


def ring(x, y, r):
    """The pale ring a hot cup leaves in the varnish."""
    im = Image.new('RGBA', kit.im.size); d = ImageDraw.Draw(im); d.ellipse((x - r, y - r * .32, x + r, y + r * .32), outline=(248, 214, 160, 74), width=2); return im


def steam(n):
    """What rises from the cup: four times the same breath of steam, each a little later."""
    im = Image.new('RGBA', (W, H)); px = im.load()
    for x0, late, tall, a0 in ((189, 0, 74, 225), (202, 2.1, 58, 185)):
        for i in range(tall):
            k = i / tall; ph = n / 4 * math.tau; x = x0 + math.sin(i * .105 - ph + late) * (2 + 8 * k); w_ = 1.4 + 3.4 * math.sin(k * math.pi) * (.6 + .4 * math.sin(i * .21 - ph + late)); a = a0 * (1 - k) ** .8 * (.55 + .45 * math.sin(i * .16 - ph * 1 + late * 2))
            for q in range(math.floor(x - w_), math.ceil(x + w_) + 1):
                y = 118 - i; e = abs(q - x) / max(.5, w_)
                if e <= 1 and 0 <= y < H and a * (1 - e * .6) > 16: px[q, y] = (255, 244, 224, min(255, round(a * (1 - e * .6) / 22) * 22))
    return im.crop((168, 40, 232, 120))


def paved(mid, half, y0, y1, far, seed, light, across_=6, long=1.5):
    """The pale stones of Plumhollow's road as they lie when one stands on it: they grow towards the feet, and their joints run to where it ends. mid(y) and
    half(y): its middle and how far it reaches to either side, far: the height at which it would be endless."""
    from hollow import STONE
    T = v.ramp(' '.join(STONE)); px = kit.im.load(); way = lambda y: 46 * math.log((y - far) / 4)
    for y in range(round(y0), round(y1)):
        s = way(y); step = way(y + 1) - s; deep = max(long * 4, 1); row = math.floor(s / deep); tall = deep / step; q = (s - row * deep) / deep; m, h = mid(y), half(y)
        for x in range(max(0, round(m - h - 3)), min(W, round(m + h + 3))):
            u = (x - m) / h; edge = 1 + (noise(s * .30, 3 if u > 0 else 9, seed) - .5) * .16
            if abs(u) > edge: continue
            a = (u + 1) / 2 * across_ + (row % 2) * .5 + (noise(row * 3.7, 1, seed) - .5) * .5; i = math.floor(a); e = min(a - i, i + 1 - a) * 2 * h / across_; lift = (noise(i * 7.3, row * 5.1, seed) - .5)
            if e < .55 or (1 - q) * tall < .9: px[x, y] = T[0 if h > 30 else 1] + (255,); continue
            k = .56 + lift * .34 + (.15 if q * tall < 1.2 else .07 if (a - i) * 2 * h / across_ < 1.8 else 0) - (.10 if (1 - q) * tall < 2 and tall > 6 else 0) + (noise(x * .35, y * .5, seed) - .5) * .20 + (noise(x * .05, y * .12, seed + 1) - .5) * .16 + light(x, y); px[x, y] = T[1 + int(clip(k, 0, .999) * 6)] + (255,)


def across():
    """The road has opened, and Jun has put his chair on the other side of it. Whoever looks stands behind its back and sees how far the stones go."""
    import hollow as z, hollow_things as things, tales as t, clay
    from hollow import BLUE, DARKWOOD, GILT, JADE, RED
    begin(); v.heaven('343068 54407c 845488 bc6c84 e8946c fcc484 fff0c0', 321, 74); v.orb(330, 60, 13, 'fff8d8', 'ffc888', 3, 1.8); v.wisps(16, 'fcc090 e498a0 ffe0b0', 323, 10, 52, (30, 90), False)
    v.cliffs([(60, 34, 90, 1.7), (196, 50, 60, 1.6), (452, 40, 70, 1.8)], '40386c 5a4c7c 7c648c a07c90 cc9c90', 324, 96, 'e0a088', 330, 1, None, fall=1.1, blur=.6)
    story.rippled(74, 96, lambda x, y: 232 < x < 480, '54487c 8c6c94 c88c8c f4b880 ffe8b0', 325, glint=.86)                    # the lake Jun has only heard about
    G = '10262c 1c4440 2f6848 4c8c4c 7cb058 b4cc68 ecdc90'; line = lambda x: 86 + 5 * math.sin(x * .021 + 1) + 3 * math.sin(x * .06); v.conifers(lambda x: line(x) + 2, '1c2c48 2c4454 40605c 5c7c60', 326, (8, 16), 6, hx('b08088'), x0=0, x1=236)
    v.meadow(line, G, 327, 270, lambda x, y: .16 * math.exp(-((x - 330) / 110) ** 2 - ((y - 90) / 26) ** 2) + .20 * math.exp(-((x - 120) / 90) ** 2 - ((y - 150) / 34) ** 2) - .12, 1.1, tufts=.9)
    # the road: it bends once and then it goes on, a lantern every so often
    mid = lambda y: 318 - 104 * clip((y - 86) / 84) ** .62 + 10 * math.sin(clip((y - 86) / 60) * math.pi); half = lambda y: 3 + 1.42 * max(0, y - 86) ** 1.03
    paved(mid, half, 89, H, 78, 328, lambda x, y: .06 + .22 * math.exp(-((x - 330) / 60) ** 2 - ((y - 92) / 16) ** 2) + .24 * math.exp(-((x - 150) / 86) ** 2 - ((y - 150) / 26) ** 2) - .10 * clip((y - 170) / 70)); r_ = random.Random(7)
    v.creep(lambda q: (lambda y: (mid(y) + q.choice((-1, 1)) * half(y), y + 3))(q.uniform(96, 262)), 120, G, 329, 6, 4); v.blooms(34, lambda q: (lambda y: (mid(y) + q.choice((-1, 1)) * (half(y) + q.uniform(6, 60)), y))(q.uniform(104, 200)), [('f4a8bc', 'fff0c0'), ('fcf4e8', 'f8c860'), ('e87c94', 'ffe0c0')], 330, 1.1)
    for y, s in ((94, -1), (99, 1), (106, -1), (116, 1)):                    # lanterns, small and smaller
        k = (y - 80) / 46; x = mid(y) + s * (half(y) + 3 + 5 * k); h = 26 * k; l([(x, y), (x, y - h)], RED[1], max(1, round(2 * k))); l([(x, y - h), (x - s * 4 * k, y - h)], DARKWOOD[1], 1); o(x - s * 4 * k, y - h + 3.4 * k, max(1, 3.6 * k), max(1, 3.4 * k), 'f2bd4e'); b(x - s * 4 * k, y - h + 3 * k, 1, 1, 'fff6cc')
    # shadows go away from the last lantern
    for q in ([(206, 160), (214, 160), (330, 180), (316, 184)], [(258, 160), (266, 160), (396, 176), (384, 181)], [(216, 146), (222, 146), (322, 160), (312, 163)], [(252, 146), (258, 146), (366, 158), (356, 162)], [(206, 157), (266, 157), (300, 163), (232, 166)], [(300, 166), (372, 160), (412, 172), (336, 184)]): spread(q, '1a1234', 104)
    things.last(96, 158); im = kit.im; clay.SCALE = 1.5; back = im; c = Clay(W / 1.5, H / 1.5); W_ = 'sc'; RW = '2a0c1c 581828 8c2c34 bc4c40 e07c58 f8b888'.split(); grain = fur(.35, 88, 11, 1.6, 4); X = 157.5
    # ---- the chair from behind: a yoke for the shoulders, one board for the back, and his blue cushion
    for s in (-1, 1):                                                      # what is farther away first: front legs and arms
        c.lump(z=-24, tex=grain).limb(RW, (X + s * 13.5, 70, 2.0), (X + s * 14, 98, 2.0)); c.lump(z=-20, tex=grain).limb(RW, (X + s * 18.5, 53, 2.1), (X + s * 17, 50, 2.1), (X + s * 14, 50.5, 2.2)); c.lump(z=-22, tex=grain).limb(RW, (X + s * 14.6, 51, 1.6), (X + s * 13.8, 70, 1.6))
    c.lump(z=-23, tex=grain).limb(RW, (X - 14, 88, 1.5), (X + 14, 88, 1.5))
    c.fire(); clay.SCALE = 1; back.alpha_composite(kit.im); kit.im = back; kit.d = ImageDraw.Draw(back); cx = X * 1.5; seat(cx - 27, cx + 28, 100, 109, seed=5, deep=6, at=cx + 9); clay.SCALE = 1.5; c = Clay(W / 1.5, H / 1.5)
    q = c.lump(z=0, tex=grain); q.limb(RW, (X, 27, 5.4), (X, 40, 4.9), (X, 56, 5.0), (X, 72, 5.6), )
    for s in (-1, 1): c.lump(z=6, tex=grain).limb(RW, (X + s * 15.6, 23, 2.3), (X + s * 17.6, 46, 2.5), (X + s * 19.4, 74, 2.8), (X + s * 20.4, 106, 2.8))
    q = c.lump(z=10, tex=grain, gloss=.4); q.limb(RW, (X - 24, 21, 2.1), (X - 14, 25, 2.9), (X - 5, 22.6, 3.5), (X, 22, 3.6), (X + 5, 22.6, 3.5), (X + 14, 25, 2.9), (X + 24, 21, 2.1)); c.lump(z=8, tex=grain).limb(RW, (X - 20, 78, 2.4), (X + 20, 78, 2.4)); c.lump(z=8, tex=grain).limb(RW, (X - 20, 95, 1.8), (X + 20, 95, 1.8))
    c.fire(); clay.SCALE = 1; who = kit.im; back.alpha_composite(who); kit.im = back; kit.d = ImageDraw.Draw(back)
    z.blossom(round(cx), 66, 5, (RED[4], GILT[4]), GILT[5]); [b(cx - 38 + s_, 30, 2, 3, GILT[4]) for s_ in (0, 74)]; [b(cx + s * 29 - 2, 155, 5, 3, GILT[3]) or b(cx + s * 29 - 2, 155, 5, 1, GILT[5]) for s in (-1, 1)]
    # petals on the road, and one on the yoke of the chair
    for i in range(44): x, y = r_.uniform(10, 470), 96 + 70 * r_.random() ** .7; b(x, y, 2, 1, r_.choice(('f8c0cc', 'f49cb0', 'fce4e4'))); i % 4 == 0 and b(x + 1, y + 1, 1, 1, 'd87898')
    t.on(kit.im); return t.finish([t.glow(122, 48, 130, 'ffb050', .42), t.glow(122, 48, 50, 'ffe4a0', .36), t.glow(330, 66, 90, 'ffc080', .24)], 90).convert('RGB')


def halt(n):
    """One step before the seam in the stones Jun stands still, both feet side by side. n: how far the wind has lifted the hem of his robe, 0 to 2. Behind the
    seam the road is not there yet: a few stones, and mist."""
    import hollow as z, tales as t, clay
    from hollow import BLUE, DARKWOOD, GILT, STONE, WHITE
    begin(); v.heaven('3a3468 544a80 746490 98809c bc9ca4 dcbcac f0dcc0', 341, 84); G = '10262c 1c4440 2c6044 44804a 6ca454 a0c064 dcd888'
    v.conifers(lambda x: 66 + 4 * math.sin(x * .03), '2c3054 40486a 5c6884 7c8c98', 342, (14, 30), 7, hx('a494a8')); v.meadow(lambda x: 66 + 3 * math.sin(x * .031), G, 343, 104, lambda x, y: .10 * math.exp(-((x - 60) / 90) ** 2) - .10, .8, tufts=.9)
    for x, g, k in ((44, 92, .62), (262, 86, .40)):                        # the foot of a lantern post, and one that is farther away
        z.column(round(x), 0, round(g), round(10 * k) + 2, z.RED); b(x - 12 * k, g - 8 * k, 24 * k, 8 * k, STONE[2]); b(x - 12 * k, g - 8 * k, 24 * k, 1, STONE[5]); b(x - 16 * k, g - 2, 32 * k, 5 * k, STONE[1]); b(x - 16 * k, g - 2, 32 * k, 1, STONE[4])
    # the road from the side: three courses of long stones, and where the last mason stopped a dark joint
    T = v.ramp(' '.join(STONE)); px = kit.im.load(); rows = ((92, 13), (105, 20), (125, 31), (156, 44), (200, 70)); seam = lambda y: 322 + (y - 92) * .30
    glow = lambda x, y: .20 * math.exp(-((x - 120) / 130) ** 2 - ((y - 132) / 46) ** 2) - .12 * clip((x - 250) / 120) - .10 * clip((y - 190) / 60)
    def slab_(x, y, y0, tall, j, off, dim=0.0):
        L = tall * 3.1; a = (x - (y - 92) * .30 - off) / L; i = math.floor(a); e = min(a - i, i + 1 - a) * L; q = y - y0
        if e < .8 or q >= tall - 1: return T[0]
        k = .56 + (noise(i * 5.3, j * 7.1, 344) - .5) * .30 + (.18 if q < 1.4 else .08 if (a - i) * L < 2.4 else 0) - (.14 if tall - q < 3.4 else 0) + (noise(x * .30, y * .5, 345) - .5) * .18 + (noise(x * .04, y * .10, 346) - .5) * .18 + glow(x, y) - dim; return T[1 + int(clip(k, 0, .999) * 6)]
    for j, (y0, tall) in enumerate(rows):
        for y in range(y0, min(H, y0 + tall)):
            for x in range(0, W):
                if x < seam(y) - 1: px[x, y] = slab_(x, y, y0, tall, j, j * 37) + (255,)
                elif x < seam(y) + 2: px[x, y] = (18, 12, 40, 255)
    # past the seam: mist, and stones that have come loose in it
    MIST = v.ramp('4c4a78 686490 8a80a4 ac9cb4 ccb8c0 e6d4cc f6ecdc')
    for y in range(0, H):
        for x in range(260, W):
            s = seam(max(92, y)) + 2; far_ = y < 92; d = clip((x - s + 40 + (noise(x * .030, y * .085, 353) - .5) * 110 + (y - 60) * .35) / 66) if far_ else 1.0 if x >= s else 0
            if d <= 0: continue
            k = .46 + .22 * clip((x - s) / 150) + (noise(x * .011, y * .075, 347) - .5) * .50 + (noise(x * .034, y * .22, 348) - .5) * .20 - .20 * clip((y - 160) / 90) + ((x + y) % 2) * .035; c_ = MIST[int(clip(k, 0, .999) * 7)]
            if d < 1: d = clip(math.floor(d * 5 + ((x + y) % 2) * .5) / 5)
            px[x, y] = lerp(px[x, y][:3], c_, d) + (255,)
    for i, (x, y, w_, h_n, fade) in enumerate(((346, 107, 52, 12, .20), (420, 103, 34, 9, .52), (352, 134, 74, 18, .12), (446, 131, 40, 14, .58), (372, 172, 84, 24, .30))):
        spread([(x + 6, y + h_n + 4), (x + w_ + 2, y + h_n + 4), (x + w_ - 6, y + h_n + 9), (x + 10, y + h_n + 9)], '2c2850', round(90 * (1 - fade))); px = kit.im.load()
        for yy in range(h_n + 5):
            for xx in range(w_):
                X, Y = x + xx + round((yy) * .30), y + yy; edge = xx in (0, w_ - 1) or yy in (h_n - 1, h_n + 4); side = yy >= h_n; k = .60 + (noise(i * 3.3, 7, 349) - .5) * .2 + (.16 if yy < 2 else 0) - (.40 if side else 0) + (noise(X * .3, Y * .5, 350) - .5) * .2 - .06
                if 0 <= X < W and 0 <= Y < H: c_ = T[0] if edge else T[1 + int(clip(k, 0, .999) * 6)]; px[X, Y] = lerp(c_, MIST[4], fade) + (255,)
    v.creep(lambda q: (q.uniform(0, 316), 95), 90, G, 351, 7, 4); v.creep(lambda q: (seam(q.uniform(100, 200)) + q.uniform(-3, 1), q.uniform(100, 200)), 9, G, 352, 5, 3)
    # Jun, from the knees down: a clerk's pale robe with a blue hem, black shoes with thick soles. His feet are side by side; neither is ahead.
    back = kit.im; fx, fy = 196, 146; clay.SCALE = 1.5; c = Clay(W / 1.5, H / 1.5); ROBE = '4a4870 74749c a4a6c4 ccced8 e8e6e6 f8f6f0'.split(); HEM = '10173c 1a2a66 25478f 3b70b4 6ba1d2 abd0e8'.split(); SHOE = '0a0814 1a1626 2e2a40 4a465e 706c84 a09cb0'.split(); SOLE = '6a5a58 9a8878 c8b698 e8dcbc fcf4dc ffffff'.split(); X, Y = fx / 1.5, fy / 1.5; fold = lambda a, s, m=.6: fur(m, a, 12, 2.4, s)
    lift = (0, 1, 1.9)[n]
    for i, (dx, z_) in enumerate(((-11, 0), (10, 6))):
        q = c.lump(z=z_, gloss=.2); q.limb(SOLE, (X + dx - 9, Y + 1.4 + i * 1.6, 3.4), (X + dx + 5, Y + 2 + i * 1.6, 3.6), (X + dx + 16, Y + 1.2 + i * 1.6, 2.8)); q = c.lump(z=z_ + 3, gloss=.5); q.ball(SHOE, X + dx - 3, Y - 5 + i * 1.6, 9, 7); q.limb(SHOE, (X + dx, Y - 4 + i * 1.6, 6.4), (X + dx + 9, Y - 3 + i * 1.6, 5.2), (X + dx + 16, Y - 2.6 + i * 1.6, 3.6)); q = c.lump(z=z_ + 1); q.limb(SOLE, (X + dx - 3, Y - 18, 5.4), (X + dx - 3, Y - 8, 5.6))
    low = [(X - 31 - 9 * lift, Y - 17 - 5.5 * lift), (X - 20 - 5 * lift, Y - 11 - 3.4 * lift), (X - 4 - 2 * lift, Y - 10 - 1.4 * lift), (X + 12 - lift, Y - 9.4 - .4 * lift), (X + 26 - lift, Y - 12 - .3 * lift)]
    q = c.lump(z=16, tex=fold(84 + 5 * lift, 3)); q.slab(ROBE, [(X - 20, -30), (X + 19, -30), (X + 23, 40), low[4], low[3], low[2], low[1], low[0], (X - 24 - 3 * lift, 40)], rise=16)
    for i, (a, w_) in enumerate(((-14, 2.6), (2, 3.0), (15, 2.4))): e = low[min(4, i + 1)]; c.lump(z=30 + i, tex=fold(86, 7 + i, .4)).limb(ROBE, (X + a, -20, w_), (X + a * 1.1 - lift, 44, w_ + .6), (e[0], e[1] - 5, w_ + 1.4))
    q = c.lump(z=40, tex=fold(90, 11, .4)); q.limb(HEM, *[(x, y - 1.6, 2.7) for x, y in low]); c.lump(z=41).limb('b47a28 e0ad42 f8d877 fff4c0 fff4c0 ffffff'.split(), *[(x, y - 5.4, .8) for x, y in low])
    q = c.lump(z=44, tex=fold(88, 13, .5)); q.limb(HEM, (X + 7, -20, 3.4), (X + 8 - lift * .6, 30, 3.6), (X + 8 - lift * 2.6, 58 - lift, 4.0)); c.lump(z=46).ball('4a2618 b47a28 e0ad42 f8d877 fff4c0 ffffff'.split(), X + 8 - lift * 2.8, 63 - lift, 2.6, 2.6); [c.lump(z=45 + k).limb('5a1627 86212f ad332f d05a42 ee8f63 ffc79a'.split(), (X + 8 - lift * 2.8 + k - 1, 65 - lift, 1.3), (X + 7.4 - lift * 3.6 + (k - 1) * 2.2, 74 - lift * 1.6, .9)) for k in range(3)]
    c.fire(); clay.SCALE = 1; who = kit.im; kit.im = back; kit.d = ImageDraw.Draw(back)
    sh = Image.new('RGBA', back.size); d = ImageDraw.Draw(sh); [d.polygon([(fx - 42 + i * 2, fy + 4), (fx + 44 - i * 2, fy + 6), (fx + 150 - i * 10, fy + 34 - i * 2), (fx + 44 + i * 4, fy + 40 - i * 3)], fill=(20, 14, 52, 46 + i * 22)) for i in range(3)]
    q = sh.load(); [q.__setitem__((x, y), (0, 0, 0, 0)) for y in range(92, H) for x in range(round(seam(y)) - 1, W) if q[x, y][3]]; back.alpha_composite(sh); back.alpha_composite(who); kit.im = back; kit.d = ImageDraw.Draw(back)
    r_ = random.Random(9)
    for i in range(20): x, y = r_.uniform(6, 316), r_.uniform(98, 162); (abs(x - fx) > 48) and (b(x, y, 3, 2, r_.choice(('f8c0cc', 'f49cb0', 'fce4e4'))), b(x + 1, y + 2, 2, 1, 'b86480'))
    t.on(kit.im); return t.finish([t.glow(96, 40, 150, 'ffb860', .30), t.glow(96, 118, 90, 'ffd890', .16)], 90).convert('RGB')


def h_(ramp, k):
    from hollow import hexa
    return hexa(ramp, k)


ALL = {'seatStep': (lambda: {f'seatStep{n}': halt(n) for n in range(3)}, 'Tales'), 'seatFar': (across, 'Tales'), 'seatCup': (kept, 'Tales'), 'seatSteam': (lambda: {f'seatSteam{n}': steam(n) for n in range(4)}, 'Tales'),
       'chairs': (chairs, 'Story'), 'seatFlour': (flour, 'Tales'), 'seatCart': (cart, 'Tales'), 'seatSun': (lambda: bench(False), 'Tales'), 'seatRain': (lambda: bench(True), 'Tales'), 'seatPapers': (papers, 'Tales'), 'seatSign': (sign, 'Tales'), 'seatBench': (through, 'Tales'), 'seatLamp': (lamp, 'Tales'), 'seatPot': (hotter, 'Tales'), **{f'seatShade{i}': (lambda i=i: shade(i), 'Tales') for i in range(3)}}


def look(out):
    """The layers of a page on top of each other, as the game shows them."""
    if isinstance(out, Image.Image): return out
    im = Image.new('RGBA', (W, H)); at = {'chairs_wagon-0': (376, 138)}
    for n, p in out.items():
        if '-' in n and not n.endswith('-0'): continue
        x = Image.new('RGBA', im.size); x.paste(p, at.get(n, (0, 0))); im.alpha_composite(x)
    return im


if __name__ == '__main__':
    mode = sys.argv[1]; names = sys.argv[3:] if mode == 'sheet' else sys.argv[2:]; names = names or list(ALL); got = {}
    for n in names: f, home = ALL[n]; got[n] = (f(), home)
    if mode == 'pack':
        for n, (out, home) in got.items():
            for k, p in (out.items() if isinstance(out, dict) else [(n, out)]): (p.convert('RGB') if home == 'Tales' and p.size == (W, H) else p).save(os.path.join(HOME, home, k + '.png'), optimize=True); print(home, k, p.size)
    else:
        ims = [look(x[0]) for x in got.values()]; s = Image.new('RGB', (max(i.width for i in ims) * 2, sum(i.height * 2 + 6 for i in ims))); y = 0
        for i in ims: s.paste(i.convert('RGB').resize((i.width * 2, i.height * 2), 0), (0, y)); y += i.height * 2 + 6
        s.save(sys.argv[2]); print(s.size)
