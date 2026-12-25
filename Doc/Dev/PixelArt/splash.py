"""The moment a hero steps out of the light (UI/Story/SummonScene): for each of the six a place of their own with their sign in the sky, the
hero one and a half times as large as on the cards and lit from behind, a strip with nothing but the eyes, and what drifts past them in the
air. Zincrae is here too, large. The people are those of heroes.py and seer.py.  Run after pack.py:

    python3 splash.py [sky hero eyes mote] [HR001 ... HR006 zincrae]"""
import math, os, random, sys
from multiprocessing import Pool
from PIL import Image
import couple, heroes, kit, lairs, seer, story, vista as v
from couple import GOLD, OX, OY, Body, curve
from forge import Fine, Light, blend, folds, hide, strands
from lairs import dusk, halo, moon, stars
from story import W, H, begin, bough, keep
from vista import clip, hx, lerp

BIG = .75; CLOSE = 2.5                                                     # drawn pixels to one of the stage: the hero, and the eyes
RIM = {'HR001': 'ffb060', 'HR002': 'd8ff90', 'HR003': '90f0ff', 'HR004': 'ffe8a0', 'HR005': 'ff5078', 'HR006': 'ff9030', 'zincrae': 'ff9ad8'}
def lamp(n): return Light(rim=RIM[n], side=(.86, -.30), strength=1.3, key=.92, amb=.38, brush=.03)


def body(n, shut, k):
    if n == 'zincrae': return couple.coded(heroes.figure(seer.look(), heroes.night, seer.dressed, shut, None, k, lamp(n), seer.after))
    w = heroes.WHO[n]; return couple.coded(heroes.figure(heroes.person(n), w[6], w[7], shut, heroes.braid if n == 'HR002' else None, k, lamp(n), heroes.AFTER.get(n)))


def large(n):
    both = [body(n, shut, BIG * .8 if n == 'zincrae' else BIG).copy() for shut in (False, True)]; w, h = both[0].size; sheet = Image.new('RGBA', (w * 2, h)); [sheet.paste(im, (i * w, 0)) for i, im in enumerate(both)]; couple.grown(sheet).save(os.path.join(heroes.DEST, 'large_' + n + '.png'), optimize=True)


def eyes(n):
    """Straight into their eyes: a strip as wide as the stage."""
    im = body(n, False, CLOSE); x, y = round((OX + 84) * CLOSE), round((OY + 74.6) * CLOSE); back = Image.new('RGBA', (W // 2, 46), tuple(bytes.fromhex('0a0818')) + (255,)); px = back.load(); tone = [hx(q) for q in ('0a0818', blend('0a0818', RIM[n], .16), blend('0a0818', RIM[n], .34))]; dice = random.Random(3)
    for _ in range(34):
        e, a, long = dice.randrange(46), dice.randrange(-30, W // 2), dice.randrange(20, 110); [px.__setitem__((i, e), tone[1 + (i - a) * 2 // long % 2] + (255,)) for i in range(max(0, a), min(W // 2, a + long))]
    back.alpha_composite(im.crop((x - W // 4, y - 23, x + W // 4, y + 23))); couple.grown(back.convert('RGB')).save(os.path.join(kit.OUT, 'Story', f'summon_eyes_{n}.png'), optimize=True)


# ---- signs in the sky ----------------------------------------------------------------------------------------------------------------------
def shaped(paint, light, w=W, h=H):
    """Something modelled, on a picture of its own."""
    held = kit.im, kit.d; f = Fine(w, h, 1); g = Body(f, 0, 0); paint(f, g); f.fire(light); got = kit.im; kit.im, kit.d = held; return got


def lay(im, mul=(1, 1, 1), fade=1.0, x=0, y=0):
    if mul != (1, 1, 1) or fade < 1: px = im.load(); [px.__setitem__((a, e), tuple(min(255, round(c * m)) for c, m in zip(px[a, e], mul)) + (round(px[a, e][3] * fade),)) for e in range(im.height) for a in range(im.width) if px[a, e][3]]
    kit.im.alpha_composite(im, (x, y)) if x >= 0 and y >= 0 else kit.im.alpha_composite(im.crop((max(0, -x), max(0, -y), im.width, im.height)), (max(0, x), max(0, y)))


def beams(x, y, n, col, strong, seed=0, wide=.42, far=330):
    """Light that streams out from one point, in flat steps."""
    px = kit.im.load(); c = hx(col)
    for e in range(H):
        for a in range(W):
            d = math.hypot(a - x, e - y); t = (math.atan2(e - y, a - x) / math.tau * n + seed) % 1; k = clip((wide * .5 - abs(t - .5)) * 12, 0, 1) * clip(1 - d / far, 0, 1); k = math.ceil(k * 5) / 5 * strong
            if k > 0: px[a, e] = lerp(px[a, e][:3], c, k) + (255,)


def ring(x, y, r, wide, col, strong=.9):
    px = kit.im.load(); c = hx(col)
    for e in range(max(0, int(y - r - wide)), min(H, int(y + r + wide) + 1)):
        for a in range(max(0, int(x - r - wide)), min(W, int(x + r + wide) + 1)):
            k = 1 - abs(math.hypot(a - x, e - y) - r) / wide
            if k > 0: px[a, e] = lerp(px[a, e][:3], c, math.ceil(k * 3) / 3 * strong) + (255,)


def swords():
    """A red dawn; a fan of blades behind the one who carries the largest."""
    begin(W, H, 3); v.heaven('16061c 360a24 6c1226 a82424 e04c24 fc8c3c ffcc7c', 5, 232); v.orb(240, 132, 58, 'fff4c8', 'ffb050', 3, 1.5); v.cumulus([(60, 200, 150, 60), (420, 206, 160, 66), (240, 226, 300, 40)], 'ffc070 e8683c a83430 641c34 3a1030', 8, wrap=False, sun=(.6, -.6)); beams(240, 122, 18, 'ffe0a0', .34)
    def fan(f, g):
        for i in range(11):
            t = i / 10 * 2 - 1; a = math.radians(-90 + t * 92); r0, r1 = 74, 172 - 26 * abs(t); p = lambda r: (240 + math.cos(a) * r, 142 + math.sin(a) * r)
            z = 40 - abs(t) * 20; heroes.grip(g, *p(r0 - 26), *p(r0), 11, z, heroes.EMBER); heroes.blade(g, *p(r0), *p(r1), 6.6, z - 1, tip=13)
    lay(shaped(fan, Light(rim='ff9040', side=(0, 1), strength=1.4, key=.84, amb=.40)), (1.0, .78, .70)); v.cliffs([(0, 214, 130), (480, 210, 140)], '3a1030 2a0a28 1c0620', 4, H, '3a1030') if 0 else None
    dusk('ffd0b0', [(240, 120, 210, 'ffb060', .42), (240, 230, 230, 'ff7038', .28)], .55, 3, .5); keep('summon_sky_HR001')


def grove():
    """A glade full of morning; leaves go round and round it."""
    begin(W, H, 5); v.heaven('0a3a34 14604a 2c8a56 62b460 a8d874 e4f4a0 fffcd4', 9, 220); v.orb(240, 104, 46, 'fffff0', 'f4ffb0', 3, 1.6)
    for depth, (y, r, tones, seed) in enumerate(((176, 44, '8cc868 5ca858 3c8850 2a6c48', 3), (206, 60, '4c9a4c 2c7444 1a5438 0e3a30', 5))): v.crowns([(x + (depth * 23), y - 26 * abs(x - 240) / 240 - 6 * math.sin(x), r) for x in range(-20, 520, 46) if abs(x - 240) > (56, 96)[depth]], tones, seed, sun=(.3, -1))
    v.meadow(lambda x: 196 + 4 * math.sin(x * .03), '0e3a30 1a5438 2c7a44 4ca050 84c860', 6, H); beams(240, 96, 22, 'fffcc0', .30, .2)
    def leaves(f, g):
        dice = random.Random(4)
        for i in range(120):
            a = i * 2.39996; r = 70 + 74 * (i / 120) + dice.uniform(-6, 6); x, y = 240 + math.cos(a) * r * 1.22, 112 + math.sin(a) * r * .86; t = a + math.pi / 2 + dice.uniform(-.5, .5); n = dice.uniform(5, 10); g.g(10 + i % 7, tex=strands(.6, 4, 9, i), flat=.6, gloss=.2).limb((heroes.LEAF, GOLD, heroes.LEAF, heroes.EMERALD)[i % 4], (x - math.cos(t) * n, y - math.sin(t) * n, .5), (x, y, n * .42), (x + math.cos(t) * n, y + math.sin(t) * n, .5))
    lay(shaped(leaves, Light(rim='fffcb0', side=(0, -1), strength=1.4, key=.9, amb=.42))); bough(7, lambda x: 10 + 40 * (abs(x - 240) / 240) ** 2.2, '06241c 0c3a2a 145038 1e6a44 2c8450', 15)
    dusk('d8ffd8', [(240, 104, 230, 'f0ffa0', .42)], .60, 5, .46); keep('summon_sky_HR002')


def heavens():
    """The deep of the night, with the great seal of the art standing in it."""
    begin(W, H, 7); v.heaven('06041a 0e0a38 1c1260 341c8c 5a2cb0 8c44cc c47ce4', 12, 300, .9); px = kit.im.load()
    for y in range(H):                                                     # two clouds of stars
        for x in range(W):
            n = couple.noise(x * .012 + y * .006, y * .022, 4) * .6 + couple.noise(x * .04, y * .05, 9) * .4; k = math.ceil(clip((n - .52) * 5, 0, 1) * 5) / 5; m = math.ceil(clip((.42 - n) * 5, 0, 1) * 4) / 4
            if k > 0: px[x, y] = lerp(px[x, y][:3], hx('d060e8'), k * .42) + (255,)
            elif m > 0: px[x, y] = lerp(px[x, y][:3], hx('2060d8'), m * .40) + (255,)
    stars(240, H, 3, ('ffffff', 'c8d8ff', 'ffd8ff')); dice = random.Random(6); d = kit.ImageDraw.Draw(kit.im); [seer.star(d, dice.randrange(W), dice.randrange(210), dice.choice((2, 3, 4)), hx('fff0ff') + (255,), 1) for _ in range(26)]
    v.orb(62, 66, 24, 'ffb8a0', 'e070a0', 2, 1.4); v.orb(414, 52, 13, 'a0f0ff', '50a0f0', 2, 1.5); [px.__setitem__((62 + round(math.cos(t) * 40), 66 + round(math.sin(t) * 9 - math.cos(t) * 8)), hx('ffe4c0') + (255,)) for t in (i / 300 * math.tau for i in range(300)) if math.sin(t) > -.25]
    import summon
    cx, cy, R = 240, 108, 122; c1, c2 = hx('ffe08a'), hx('8cf4ff')
    for y in range(H):
        for x in range(W):
            u, q = (x + .5 - cx) / R, (y + .5 - cy) / R; r = math.hypot(u, q)
            if r > 1.24: continue
            a = math.atan2(q, u); k = 0; c = c1
            for at, wide in ((1.0, .014), (.965, .006), (.76, .010), (.52, .008)): k = max(k, 1 - abs(r - at) / wide)
            t = a / math.tau * 12; n = math.floor(t + .5); s = (t - n) * math.tau / 12 * .865 / .075
            if abs(s) < 1.2 and abs(r - .865) < .085 and summon.sign(n, s, (.865 - r) / .066): k, c = max(k, 1), c2
            for j in range(12):
                p, z = j * math.tau / 12, (j + 5) * math.tau / 12; x0, y0, x1, y1 = math.cos(p) * .75, math.sin(p) * .75, math.cos(z) * .75, math.sin(z) * .75; L = math.hypot(x1 - x0, y1 - y0); s_ = ((u - x0) * (x1 - x0) + (q - y0) * (y1 - y0)) / L
                if 0 <= s_ <= L: e = 1 - abs((u - x0) * (y1 - y0) - (q - y0) * (x1 - x0)) / L / .008; k = max(k, e * .8)
            t = (a / math.tau * 24) % 1; k = max(k, 1 - abs(r - (1.03 + .10 * (1 - abs(t - .5) * 2))) / .010); glow = .26 * clip(1 - abs(r - .86) / .34, 0, 1); k = math.ceil(clip(max(k, 0), 0, 1) * 3) / 3
            px[x, y] = lerp(lerp(px[x, y][:3], c2, math.ceil(glow * 12) / 12), c, k * .95) + (255,)
    dusk('d8d0ff', [(240, 108, 200, 'a0c0ff', .40)], .62, 7, .5); keep('summon_sky_HR003')


def wings():
    """Above the clouds, where the light comes from; two wings of it."""
    begin(W, H, 9); v.heaven('123c8c 1f5cb8 3c86dc 78b4f0 b8dcfc f4f0e0 fff0b8', 14, 236); v.orb(240, 92, 40, 'fffbe0', 'ffe890', 3, 1.6); beams(240, 92, 20, 'fff4c0', .40, .1); v.cumulus([(40, 226, 190, 74), (440, 226, 190, 78), (240, 244, 320, 54)], 'ffffff e8f0ff c0d4f4 90acdc 6c88c4', 4, wrap=False, sun=(.4, -1))
    def pair(f, g):
        for s_ in (-1, 1):
            for row, (n, long, wide, z) in enumerate(((11, 150, 9.6, 4), (10, 104, 9.0, 14), (9, 62, 8.0, 22))):
                for i in range(n):
                    t = i / (n - 1); a = math.radians(-74 + t * (92 + row * 6)); L = long * (1 - .42 * t ** 1.4); x0, y0 = 240 + s_ * (34 + t * 6), 118 + t * 22; bend = math.radians(16 * (1 - t)); p = lambda r, extra=0: (x0 + s_ * math.cos(a + extra) * r, y0 + math.sin(a + extra) * r)
                    g.g(z + t * 3, tex=strands(.7, 5, 26, i + row * 20, .3), flat=.6, soft=3, gloss=.2).limb(('8a5a2c d09a48 f8d488 fff0c4 fffbe8 ffffff', '5c68b4 90a4e0 c0d0f8 e4ecff fbfcff ffffff', '7480c8 a8b8ec d4e0fc f0f4ff ffffff ffffff')[row].split(), *curve((*p(6), 3.4), (*p(L * .45, -bend * .3), wide), (*p(L * .8, bend * .2), wide * .9), (*p(L, bend * .5), 1.0)))
    lay(shaped(pair, Light(rim='ffe890', side=(0, -1), strength=1.1, key=.74, amb=.30))); ring(240, 34, 34, 2.6, 'fff4b0') if 0 else None
    dusk('fff8f0', [(240, 100, 220, 'fff0b0', .22)], .62, 9, .55); keep('summon_sky_HR004')


def red_moon():
    """Roofs under a moon the colour of blood; something has just cut the air."""
    begin(W, H, 11); v.heaven('05040e 0c0818 1c0a22 38102c 641830 94243a', 16, 250); stars(90, 130, 5, ('ff90a0', 'ffd0d0', 'b05070')); moon(240, 102, 84, 'f04050', 'c02040', 'c02840', 6, 1.28); halo(240, 102, 88, 'ffb0a0', .20, 3); v.wisps(10, '3a1030 4c1434 280a26', 13, 40, 190, (60, 200)); px = kit.im.load(); dice = random.Random(8)
    for depth, (base, col, lit) in enumerate(((186, '1e0a22', '5c1830'), (214, '0a0612', '38102a'))):          # roofs with turned-up eaves
        x = -20
        while x < W + 20:
            w = dice.randint(44, 78); top = base - dice.randint(14, 44) - (28 if dice.random() < .3 else 0) + (18 if 150 < x + w / 2 < 330 else 0)
            for y in range(top, H):
                for a in range(int(x), int(x + w)):
                    u = (a - x - w / 2) / (w / 2); eave = top + 15 - 17 * max(0, 1 - abs(u)) ** .62 - (5 * max(0, abs(u) - .82) / .18)
                    if 0 <= a < W and (y >= eave and y < top + 17 or y >= top + 15 and abs(u) < .76): px[a, y] = (hx(lit) if y < eave + 1.4 else hx(col)) + (255,)
            x += w * dice.uniform(.62, .9)
    for x, y, s in ((92, 60, 6), (118, 46, 4), (366, 74, 6), (392, 52, 5), (344, 40, 4), (70, 88, 4)):          # crows
        for i in range(-s, s + 1): [px.__setitem__((x + i, y - round(abs(math.sin(abs(i) / s * 2.2)) * s * .6) + j), hx('08050e') + (255,)) for j in range(2 if abs(i) < s * .7 else 1)]
    for cx, cy, r, a0, a1, wide in ((150, 250, 250, -82, -18, 9), (330, 262, 262, -158, -98, 7)):           # the cuts
        for i in range(2600):
            t = i / 2600; a = math.radians(a0 + (a1 - a0) * t); w = wide * math.sin(t * math.pi) ** 1.5
            for j in range(-round(w), round(w * .35) + 1):
                x, y = round(cx + math.cos(a) * (r + j)), round(cy + math.sin(a) * (r + j))
                if 0 <= x < W and 0 <= y < H: px[x, y] = hx('fff0f0' if j > -w * .3 else 'ff7080' if j > -w * .65 else 'c02848') + (255,)
    dusk('ffc8d0', [(240, 104, 170, 'ff8080', .34)], .60, 11, .55); keep('summon_sky_HR005')


def dragon_fire():
    """The mountain burns, and the dragon itself has come."""
    begin(W, H, 13); v.heaven('14040e 3c0a14 7c1812 c03a14 f07420 fcb040 ffe48c', 18, 262, .9); beams(240, 120, 16, 'ffd070', .30, .3); v.orb(240, 112, 60, 'fff0a0', 'ff9030', 3, 1.45); px = kit.im.load()
    held = kit.im, kit.d; clay, first = story.Clay, story.begin; story.Clay = lambda w, h: Fine(w, h, 1.72); story.begin = lambda *a: None
    try: story.dragon(0)
    finally: story.Clay, story.begin = clay, first
    beast = kit.im; kit.im, kit.d = held; lay(beast, (1.06, .92, .86), 1, round(240 - 127 * 1.72), -6)
    for depth, (base, amp, col, lit) in enumerate(((196, 40, '4c1018', 'b03418'), (220, 26, '20060e', '7c1c14'))):
        for x in range(W):
            top = base - amp * (abs(x - 240) / 240) ** .8 * (.55 + .9 * couple.noise(x * .035, depth * 7, 3)) - 5 * couple.noise(x * .2, depth, 4)
            for y in range(max(0, int(top)), H): px[x, y] = hx(lit if y < top + 1.5 or couple.noise(x * .09 + y * .05, y * .16, depth + 5) > .80 and depth else col) + (255,)
    dusk('ffd8b8', [(240, 116, 220, 'ffb050', .42), (240, 262, 260, 'ff5020', .50)], .56, 13, .5); keep('summon_sky_HR006')


SKY = {'HR001': swords, 'HR002': grove, 'HR003': heavens, 'HR004': wings, 'HR005': red_moon, 'HR006': dragon_fire}


# ---- in the air ----------------------------------------------------------------------------------------------------------------------------
def mote(n):
    """Four pictures of what drifts past: sparks, leaves, stars, feathers, petals, flames."""
    sheet = Image.new('RGBA', (64, 16)); light = Light(rim=RIM[n], side=(.6, -.6), strength=1, key=.95, amb=.46, brush=0)
    for i in range(4):
        a = (i * 45 + 20) * math.pi / 180; u, w = math.cos(a), math.sin(a); f = Fine(16, 16, 1); q = f.lump(flat=.6, gloss=.3, lit=.6); line = lambda ramp, r, L, bend=0: q.limb(ramp, *curve((8 - u * L, 8 - w * L, .5), (8 - w * bend, 8 + u * bend, r), (8 + u * L, 8 + w * L, .5)))
        if n in ('HR001', 'HR006'): r = (2.2, 3.0, 2.5, 1.7)[i] * (1.35 if n == 'HR006' else 1); q.limb(heroes.EMBER, (8, 11, r), (8 + (i % 2 - .5), 7, r * .7), (8 + (i % 3 - 1), 8 - r * 2.3, .4))
        elif n == 'HR002': line(heroes.LEAF, (3.2, 2.2, 1.4, 2.6)[i], 6)
        elif n == 'HR004': line(heroes.SNOW, (2.6, 2.0, 1.2, 2.2)[i], 7, 2)
        elif n == 'HR005': line(heroes.BLOOD, (3.4, 2.4, 1.5, 2.9)[i], 4.6, 1)
        if n == 'HR003' or n == 'zincrae': kit.begin(16, 16); seer.star(kit.ImageDraw.Draw(kit.im), 7, 7, (3, 5, 7, 5)[i], hx('a8fff4' if n == 'HR003' else 'ffd0f4') + (255,), 1); seer.star(kit.ImageDraw.Draw(kit.im), 7, 7, (1, 2, 3, 2)[i], (255, 255, 255, 255), 1)
        else: f.fire(light)
        sheet.paste(kit.im, (i * 16, 0))
    sheet.save(os.path.join(kit.OUT, 'Story', f'summon_mote_{n}.png'), optimize=True)


KINDS = {'sky': lambda n: SKY[n]() if n in SKY else None, 'hero': large, 'eyes': lambda n: eyes(n) if n in SKY else None, 'mote': mote}
def one(job): KINDS[job[0]](job[1]); return '_'.join(job)


if __name__ == '__main__':
    kinds = [a for a in sys.argv[1:] if a in KINDS] or list(KINDS); who = [a for a in sys.argv[1:] if a not in KINDS] or [*SKY, 'zincrae']
    with Pool(int(os.environ.get('HANDS', 4))) as pool: print(pool.map(one, [(k, n) for k in kinds for n in who], chunksize=1))
