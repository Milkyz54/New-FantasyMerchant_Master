"""The ground of Pearlmere and the room of its two chairs. Reads the places, houses and streets from Assets/Scripts/Pearlmere/PearlMap.cs.

python3 pearl_ground.py          writes Ground_Pearl.png (2304 x 1464) and Pearl_Hall.png        python3 pearl_ground.py look   a small one to look at"""
import math, os, random, re, sys
from PIL import Image
import kit, pearl, vista as v
from clay import noise
from kit import b, l, mix, o
from vista import clip, hx, lerp

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(os.path.join(HERE, '../../..')); OUT = os.path.join(ROOT, 'Assets/Resources/PixelArt')
CODE = open(os.path.join(ROOT, 'Assets/Scripts/Pearlmere/PearlMap.cs'), encoding='utf-8').read()
num = r'(-?[\d.]+)f?'
HOUSES = [(a, float(x), float(y), float(w)) for a, x, y, w in re.findall(r'new\("(\w+)", ' + num + ', ' + num + ', ' + num + r', [\d.]+f\)', CODE) if a[0] == 'h' or a.startswith('shop')]
STREETS = [tuple(map(float, q)) for q in re.findall(r'new\[\] \{ ' + ', '.join([num] * 5) + r' \}', CODE)]
def spot(name): return tuple(map(float, re.search(r'\b' + name + r' = new\(' + num + ', ' + num + r'\)', CODE).groups()))
SQUARE, AIR, POOL, GATE = spot('Square'), spot('Air'), spot('Pool'), spot('Gate')
X0, Y1, WIDE, HIGH = -48.0, 30.5, 96.0, 61.0
SAND = v.ramp('24506c 3c6c80 5a8890 86a498 b4b894 dccc9c f4e4b4 fff4d4'); MOSS = v.ramp('144458 1c5c62 2c786a 489470 78b47c b0d094'); PINK = v.ramp('5a3a5c 8a5470 b87684 dc9c94 f4c4a8 ffe4c8')
RIM = v.ramp('08182c 10283e 1a3c54 28546c 3c7084 5c909c'); BED = v.ramp('081626 0e2236 16304a 20405a 2e546c 44707e'); DEEP = v.ramp('061426 08203a 0c2c4c 103a5e 164a72 1f5c84')


def inside(x, y): return 1 - (abs(x) / 44.5) ** 2.3 - (abs(y - 6) / 23.8) ** 2.3


def street(x, y):
    best = math.hypot((x - SQUARE[0]) / 1.25, y - SQUARE[1]) - 6.6
    for a, e, c, g, half in STREETS:
        q = (c - a) ** 2 + (g - e) ** 2; k = max(0, min(1, ((x - a) * (c - a) + (y - e) * (g - e)) / q)); d = math.hypot(x - a - (c - a) * k, y - e - (g - e) * k) - half
        if d < best: best = d
    return best


def whale(x, y):
    """What of the sleeper shows beside the city: the tail in the east, one fin in the north."""
    e = abs(y - 7); root = 5.6 - (x - 36) * .34
    if x > 36 and e < root: return 1 - e / root
    if x > 42.4: low, high = (x - 44.5) * 1.5, 2.6 + (x - 42.4) * 2.5; q = min(e - low, high - e); return q / 4 if q > 0 else 0
    if y > 20 and -47 < x < -16: q = min((x + 47) * .55 - (30.5 - y) * .9 + 2.4, (30.5 - y) * 1.2 + (-16 - x) * .16 + .4); return q / 5 if q > 0 else 0
    return 0


def slab(w, h, tones, seed, size): kit.begin(w, h); v.wall(0, w, 0, h, tones, seed, size, wide=1.7, worn=.28); return kit.im.load()


def ground(px_per=24):
    W, H = round(WIDE * px_per), round(HIGH * px_per); S = 24 / px_per; T = 576
    lane, broad, old = slab(T, T, pearl.STONE, 5, 15), slab(T, T, pearl.MARBLE, 9, 19), slab(T, T, pearl.SUNK, 7, 14); im = Image.new('RGB', (W, H)); px = im.load(); pick = lambda ramp, t: ramp[int(clip(t, 0, .999) * len(ramp))]
    roofs = [(x, y, w) for _, x, y, w in HOUSES]; terr = (5.4, -15.6, 13.8, -9.2)
    for j in range(H):
        y = Y1 - (j + .5) / px_per; J = int(j * S) % T; near = [r for r in roofs if -3.0 < y - r[1] < 2.6]
        for i in range(W):
            x = X0 + (i + .5) / px_per; I = int(i * S) % T; n1 = noise(x * .55, y * .55, 3); n2 = noise(x * 2.6, y * 3.2, 5); k = inside(x, y) + (n1 - .5) * .03; c = None
            if k > 0:
                bend, sway = noise(x * .5, y * .5, 50) * 1.1 + noise(x * 1.9, y * 1.9, 52) * .3, noise(x * .5, y * .5, 51) * 1.1 + noise(x * 1.9, y * 1.9, 53) * .3; n3 = noise(x * .19 + bend, y * .23 + sway, 11); t = .66 + (n1 - .5) * .34 + (n2 - .5) * .22 + (noise(x * 9, y * 11, 8) - .5) * .16; c = pick(SAND, t)
                if n3 > .60: c = lerp(c, pick(MOSS, t + (n2 - .5) * .3), clip((n3 - .60) * 9))
                n4 = noise(x * .28 + 40 + bend, y * .32 + sway, 21)
                if n4 > .68: c = lerp(c, pick(PINK, t), clip((n4 - .68) * 8) * .8)
                if k < .055: c = lerp(c, (70, 118, 132), .55) if k > .02 else (150, 190, 190)
                soft = 0 if abs(x) < 5 else 1.2; d = street(x + (noise(x * .16, y * .16, 41) - .5) * soft, y + (noise(x * .16, y * .16, 42) - .5) * soft) + (noise(x * 1.7, y * 1.7, 4) - .5) * .5
                if d < 0:
                    q = math.hypot((x - SQUARE[0]) / 1.25, y - SQUARE[1]); main = q < 6.9 or abs(x) < 4.4 and y > -17.4
                    c = (broad if main else lane)[I, J][:3]
                    if d > -.16: c = lerp(c, (52, 66, 96), .55)
                    if q < 6.3:                                                                                            # the square is one great shell in stone
                        a = math.atan2(y - SQUARE[1], (x - SQUARE[0]) / 1.25); rib = abs(math.sin(a * 11))
                        if 5.75 < q < 6.05: c = hx('dfae4a') if (I + J) % 9 else hx('fff4c0')
                        elif q < 5.75: c = lerp(c, hx('f2b8a8') if rib > .5 else hx('9ad4d0'), .42 if rib > .12 else 0); c = c if rib > .12 else lerp(c, hx('b98030'), .75)
                        if 3.9 < q < 4.05: c = hx('dfae4a')
                    elif main and (abs(abs(x) - (3.2 if y > 3 else 1.9)) < .09): c = hx('dfae4a')
                elif d < .28: c = lerp(c, (44, 62, 92), .42)
                if terr[0] < x < terr[2] and terr[1] < y < terr[3] and k > .03 and d > .35:                                   # soil in steps, a low wall under each
                    u = (y - terr[1]) % 1.55; c = pick(v.ramp('10283a 183a48 23504e 34685a 4c8064'), .55 + (n2 - .5) * .7 + (.25 if u > 1.2 else 0) - (.3 if .16 < u < .34 else 0)) if u > .16 else lane[I, J][:3]
                p = math.hypot((x - POOL[0]) / 1.62, y - POOL[1])
                if p < 3.35:
                    c = lane[I, J][:3] if p > 2.86 else pick(v.ramp('062a30 0c4440 16645a 2a8870 58b48c 9ce0b0'), .30 + p * .12 + (noise(x * 1.2, y * 3, 9) - .5) * .5)
                    if 2.80 < p < 2.92: c = (8, 40, 48)
                for a, e, w in near:                                                                                         # what the houses throw on the ground
                    g = ((x - a - .5) / (w * .62)) ** 2 + ((y - e + .15) / 1.25) ** 2
                    if g < 1: c = lerp(c, (20, 38, 66), .46 if g < .7 else .28)
                light = abs(noise(x * .62 + noise(x * .3, y * .3, 2) * 2.4, y * .8, 31) - .5)                                    # what the waves far above draw with light
                if light < .022: c = lerp(c, (255, 252, 226), .30)
                elif light < .045: c = lerp(c, (255, 252, 226), .12)
            else:
                up = inside(x, y + 2.9) + (n1 - .5) * .03; bed = y < -15.4 - abs(x) * .02 + (n1 - .5) * 1.4
                if up > 0 and y < 6:                                                                                          # the flank of the whale
                    t = .62 - (noise(x * 1.6, y * .35, 5) - .5) * .9 - (inside(x, y + .5) < 0) * .16 + (noise(x * 6, y * 5, 6) > .74) * .5; c = pick(RIM, t)
                elif whale(x, y) > 0:
                    k = whale(x, y); t = .28 + min(k, .5) * .8 - (noise(x * .7, y * 1.5, 5) - .5) * .5 + (noise(x * 4, y * 4, 6) > .78) * .4 - (abs((y - 7) * 1.4) % 1.5 < .16) * .22 * (x > 36); c = pick(RIM, t)
                elif bed:
                    t = .50 + (n1 - .5) * .7 + (n2 - .5) * .4 + (noise(x * .2, y * .3, 14) - .5) * .5; c = pick(BED, t); d = abs(y + 25.3) - 1.9 + (noise(x * 1.7, y * 1.7, 4) - .5) * .5
                    if d < 0: c = old[I, J][:3]; c = c if d < -.16 else lerp(c, (10, 20, 36), .5)
                    for a, e, w in near:
                        g = ((x - a - .5) / (w * .60)) ** 2 + ((y - e + .1) / 1.2) ** 2
                        if g < 1: c = lerp(c, (4, 10, 22), .5)
                else:
                    t = .34 + (y + 14) / 90 + (noise(x * .05, y * .22, 3) - .5) * .5 + (noise(x * .3, y * 1.4, 7) - .5) * .14; c = pick(DEEP, t)
                    if up > -.10 and y < 6: c = lerp(c, (3, 10, 22), .5)
                if abs(x) < 2.6 and -23.6 < y < -16.8:                                                                       # the way up to the gate
                    s = (y + 40) % .62; c = lerp(old[I, J][:3], (150, 176, 184), .30 if s > .42 else 0) if s > .1 else (14, 26, 44)
                    if abs(x) > 2.3: c = (74, 102, 124)
            px[i, j] = tuple(int(q) for q in c)
    return im


def hall():
    """The room of the two chairs: 26 x 18 units, pillars of white shell, a window of coloured glass and the carpet between."""
    W, H = 640, 432; pearl.new(W, H, 3); v.wall(0, W, 0, 214, '1c2c50 30446c 4c6490 7088b0 98b0c8 c4d4dc', 3, 17, worn=.2)
    fl = v.path; fl(lambda y: 0, lambda y: W, 200, H, '24365c 3c5480 5c78a0 88a4bc b4c8d0 dce8e0', 5, 20, 9, worn=.16)
    for y in range(200, H): w = 62 + (y - 200) * .34; b(320 - w, y, w * 2, 1, 'a8344e'); b(320 - w, y, 5, 1, 'f6d67c'); b(320 + w - 5, y, 5, 1, 'b98030'); (y // 9) % 2 == 0 and b(320 - w + 9, y, w * 2 - 18, 1, 'b8425a')
    pearl.scallop(320, 150, 176, 138, pearl.ROOF['rose'], 17, 3); pearl.scallop(320, 150, 112, 92, 'cf6a74 eb9a90 fcd0b4 fff0dc fffaf0', 13, 5, False); b(0, 146, W, 7, 'c9b888'); b(0, 146, W, 2, 'fff4d0')
    o(320, 84, 40, 40, 'b98030'); o(320, 84, 36, 36, '463070')
    for i in range(12): a = i * math.pi / 6; o(320 + math.cos(a) * 24, 84 + math.sin(a) * 24, 8, 8, ('ffd27a', 'f6a0b0', '9ae0e8', 'c8b0f0')[i % 4]); b(318 + math.cos(a) * 24, 80 + math.sin(a) * 24, 3, 3, 'fffbe0')
    o(320, 84, 12, 12, 'fff6cc')
    for x in (44, 136, 504, 596):
        b(x - 17, 30, 34, 214, 'a8b8cc'); b(x - 17, 30, 11, 214, 'fffaea'); b(x + 9, 30, 8, 214, '6a80a8'); [b(x - 17, 30 + q * 22, 34, 2, 'c4ccd8') for q in range(10)]; b(x - 24, 22, 48, 12, 'eae8d8'); b(x - 24, 22, 48, 3, 'ffffff'); b(x - 24, 238, 48, 12, 'ccd6d8'); b(x - 24, 238, 48, 3, 'ffffff'); pearl.scallop(x, 26, 22, 20, pearl.ROOF['gold'], 7, 2, False); pearl.jelly(x, 84, 11)
    for x in (90, 550): b(x - 13, 48, 26, 104, 'a84460'); b(x - 13, 48, 6, 104, 'eb9a90'); pearl.scallop(x, 96, 11, 11, pearl.ROOF['gold'], 5, 1, False); b(x - 17, 44, 34, 5, 'dfae4a')
    for i in range(5): y = 214 + i * 5; b(214 - i * 9, y, 212 + i * 18, 5, ('eae8d8', 'a8b8cc')[i % 2]); b(214 - i * 9, y, 212 + i * 18, 1, 'ffffff')
    for x, c, dust in ((282, 'rose', 0), (358, 'aqua', 1)):                                                                   # one chair is used, the other is only dusted
        pearl.scallop(x, 184, 30, 46, pearl.ROOF[c], 9, 4); b(x - 24, 184, 48, 9, 'b98030'); b(x - 24, 184, 48, 2, 'fff4c0'); b(x - 21, 193, 42, 18, 'dfae4a'); b(x - 21, 193, 10, 18, 'f6d67c'); b(x + 13, 193, 8, 18, 'b98030'); pearl.pearl(x - 26, 180, 5); pearl.pearl(x + 26, 180, 5)
    for x in (24, 616): random.seed(x); [pearl.branch(x, 250, 20, a, 'e2647c' if x < 99 else '9070bc', 4, 5) for a in (1.0, 1.6, 2.2)]
    return kit.im.convert('RGB')


if __name__ == '__main__':
    if 'look' in sys.argv: ground(8).save(os.path.join(os.environ['S'], 'p/ground.png')); hall().save(os.path.join(os.environ['S'], 'p/hall.png'))
    else: hall().save(os.path.join(OUT, 'Pearl_Hall.png'), optimize=True); ground().save(os.path.join(OUT, 'Ground_Pearl.png'), optimize=True); print('written')
