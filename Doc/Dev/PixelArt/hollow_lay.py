"""Sets lamps, trees, rails and goods into the streets of Plumhollow and writes them into the list Laid of PlumMap.cs: what has its own place first, then
what grows by itself wherever there is room. python3 hollow_lay.py"""
import math, os, random, re, sys
import hollow_ground as G

THINGS = [('p_farlight', 0, -9.6), ('p_drum', -9.9, -12.6), ('p_bell', 10, -12.6), ('p_notice', -7.8, -15), ('p_lion0', -3.5, -3.2), ('p_lion1', 3.5, -3.2),
          ('p_chess', 9.6, -15.2), ('p_table', -12.6, -13.7), ('p_parasols', -13.6, -11.6), ('p_silks', 12.6, -13.6), ('p_jars', 24.6, -11.8), ('p_trays', 20.6, -11.8), ('p_rock1', 29, -12.6), ('p_sacks', -18.4, -11.5), ('p_crates', -24.2, -11.8), ('p_rock3', 17.8, -15.4),
          ('p_stove', -15, -14.4), ('p_jars', -5.2, 5.6), ('p_bench', -9.4, 6.2), ('p_bench', 9.4, 6.2), ('p_bench', -20, 6.2), ('p_bench', 20, 6.2),
          ('p_crates', -19, -31.3), ('p_sacks', 17.4, -31.2), ('p_mooring', -3.9, -29.2), ('p_mooring', 3.9, -29.2), ('p_mooring', -20.6, -29.4), ('p_mooring', 20.6, -29.4), ('p_bench', -22.6, -31), ('p_bench', 22.6, -31), ('p_carp', -7, -29.6), ('p_carp', 12.4, -29.7),
          ('p_lion0', -3.8, 8.35), ('p_lion1', 3.8, 8.35), ('p_brazier', -6.6, 14.6), ('p_brazier', 6.6, 14.6), ('p_plum1', -10.2, 15), ('p_plum1', 10.2, 15),
          ('p_plum0', -16.6, 26.4), ('p_rock0', -21.4, 27.6), ('p_rock2', -18.6, 28.8), ('p_bench', -20.4, 25.4), ('p_stonelamp', -15.2, 25.2), ('p_bamboo0', -23.4, 26.2), ('p_bamboo0', -14.6, 29.2), ('p_pine1', -23, 29.4),
          ('p_bamboo0', 14.9, 26.6), ('p_bamboo1', 23.2, 26.2), ('p_table', 21.4, 21.2), ('p_rock1', 15.4, 20.8), ('p_pine0', 19.6, 29.2), ('p_lamp', 39.4, -6.1), ('p_lamp', 41.9, -6.1), ('p_last', 44.4, -6.2), ('p_stonelamp', 39.4, -10.2), ('p_stonelamp', 42.8, -10.2),
          ('p_trays', -39.6, -16.0), ('p_jars', -39.6, -24.6), ('p_mooring', -35.9, -18.4), ('p_rock1', 31.2, -15), ('p_pine1', 31.4, -12.7), ('p_willow', 40.6, 3.4), ('p_willow', 40.6, -15.4), ('p_willow', -26.4, -29.6), ('p_willow', 27.2, -29.6), ('p_willow', -40.4, 12.6), ('p_willow', 29.2, 5.6),
          ('p_plum1', 23.6, -33.9), ('p_plum1', -23.4, -33.9), ('p_plum1', -10, -16.2), ('p_plum1', 14.4, -16.4), ('p_plum0', 42.6, 8.4), ('p_plum1', -46, -26.4), ('p_carp', -47, -2.2),
          ('p_lamp2', -4.4, -30.6), ('p_lamp2', 12.1, -30.9), ('p_teafront0', 16.9, -20.7), ('p_teafront1', 18.8, -23.5),
          ('p_ting', -20.4, 18.4), ('p_ting', 42.2, 13.4), ('p_pine1', -15.4, 18.9), ('p_rock1', -23.6, 18.8), ('p_stonelamp', -16.6, 17.9),
          ('p_pine0', -9.4, 25.2), ('p_pine0', 9.6, 25.5), ('p_pine1', -6.0, 27.9), ('p_pine1', 6.4, 28.1), ('p_bamboo0', -11.6, 26.8), ('p_bamboo0', 11.6, 27.1), ('p_rock2', -8.4, 28.9), ('p_rock0', 9.2, 28.8), ('p_bamboo1', -3.6, 28.9), ('p_bamboo1', 3.8, 28.9),
          ('p_pine1', 22.4, 18.5), ('p_stonelamp', 14.8, 18.2), ('p_bamboo0', 23.4, 20.6), ('p_trays', 18.4, 20.3), ('p_pine1', -29.4, 19.4), ('p_rock3', -27.6, 18.8), ('p_bamboo0', -32.0, 18.6), ('p_stonelamp', -27.0, 14.2), ('p_pine1', 28.4, 19.7), ('p_bamboo0', 26.8, 18.3), ('p_rock2', 32.2, 19.1),
          ('p_pine0', -46.2, 23.4), ('p_pine1', -37.4, 26.8), ('p_rock0', -46.8, 13.2), ('p_pine0', 45.6, 18.4), ('p_stonelamp', 39.8, 11.4), ('p_rock1', 46.4, 13.6)]
THINGS += [('p_plum2', s * 4.4, y) for s in (-1, 1) for y in (-1.2, 2.8)] + [('p_stonelamp', s * 3.4, y) for s in (-1, 1) for y in (.8, 4.8)] + [('p_lamp2', s * x, y) for s in (-1, 1) for x, y in ((7.6, -12.4), (25.2, -10.8), (11.9, 13.9), (8.6, 13.9))]
THINGS += [('p_lamp', s * x, 8.3) for s in (-1, 1) for x in (6.4, 12, 18, 24)] + [('p_string236', s * 16, -10.7) for s in (-1, 1)] + [('p_lamp', x, y) for x, y in ((-34.9, 15.4), (33.8, 16), (-16, 21.2), (16.4, 21.2), (-28, 21.2), (28, 21.2), (-39.4, -10.2), (-42.6, -10.2), (-24.8, -30.8), (24.8, -30.8), (-33.4, -29.6), (33.4, -29.6), (38.9, -20.4), (38.9, 8.6), (-29.6, -14), (-29.6, -19), (17.3, -12.2), (17.3, -17.6))]
RAILS = [('p_rail', s * (6.5 + i * 4.2), 8.66) for s in (-1, 1) for i in range(5)] + [('p_rail', s * (5.4 + i * 4.2), 13.35) for s in (-1, 1) for i in range(2)] + [('p_rail', -17.1 - i * 4.2, -24.05) for i in range(3)] + [('p_railred', x, 31.5) for x in [s * q for s in (-1, 1) for q in (1.96, 5.88, 9.8, 16.4, 20.5, 24.6, 28.7, 32.8, 36.9)]]
FIRE = [('p_brazier', x + s * 4.7, 33) for x in (-32.5, -16.25, 0, 16.25, 32.5) for s in (-1, 1)]
WATER = [('w_pads0', 20.6, -17.4), ('w_pads2', 29.6, -17.8), ('w_pads1', 22.8, -15.4), ('w_pads3', 19.4, -24.6), ('w_pads0', 31.4, -20.6), ('w_pads2', 27.4, -15), ('w_pads1', -31.4, 4.2), ('w_pads3', -32.6, -20.6), ('w_pads1', 31.4, 1.6), ('w_pads3', -27.6, 11.2), ('w_pads1', 22.4, 11.4),
         ('w_lotus0', 21.4, -16.2), ('w_lotus1', 28.6, -16.6), ('w_lotus2', 30.4, -18.8), ('w_lotus0', 25, -14.6), ('w_lotus1', 18.6, -18.6), ('w_lotus1', -31.8, 5.2), ('w_lotus0', 31.9, 2.8), ('w_lotus2', -12, 11.8), ('w_lotus1', 12.6, 10.2), ('w_lotus0', -22.6, -26), ('w_lotus2', 5.4, -27.8)]


def seg(x, y, q): wx, wy = q[2] - q[0], q[3] - q[1]; k = max(0, min(1, ((x - q[0]) * wx + (y - q[1]) * wy) / (wx * wx + wy * wy))); return math.hypot(x - q[0] - wx * k, y - q[1] - wy * k) - q[4]
def rounded(x, y, hx, hy, c): qx, qy = abs(x) - hx + c, abs(y) - hy + c; return math.hypot(max(qx, 0), max(qy, 0)) + min(max(qx, qy), 0) - c
RIV, HALF, LAKE, LHALF = G.spot('River'), G.spot('RiverHalf'), G.spot('Lake'), G.spot('LakeHalf')
def ring(x, y): return rounded(x - RIV[0], y - RIV[1], *HALF, G.one('RiverCorner'))
def water(x, y): return min([abs(ring(x, y)) - 2.25, rounded(x - LAKE[0], y - LAKE[1], *LHALF, G.one('LakeCorner'))] + [seg(x, y, q) for q in G.BROOKS] + [(math.hypot((x - q[0]) / q[2], (y - q[1]) / q[3]) - 1) * q[3] for q in G.POOLS])
def street(x, y): return min([seg(x, y, q) for q in G.STREETS] + [(math.hypot(x / 8.4, (y + 9) / 5.2) - 1) * 5, max(abs(x) - 13.2, abs(y - 16) - 3)])
SIZE = dict(p_pine0=(5.2, 5.2), p_pine1=(4, 4.2), p_bamboo0=(2.6, 4.7), p_bamboo1=(1.9, 3.7), p_bush0=(1.0, .8), p_bush1=(1.4, 1.1), p_bush2=(1.8, 1.4), p_rock0=(2.6, 3.7), p_rock1=(2, 2.6), p_rock2=(3, 2), p_rock3=(1.6, 1.7), p_willow=(6, 5), p_ting=(6.4, 6))


def grow():
    wx, wy = G.spot('Wagon')
    r = random.Random(23); w = G.feet(); out = []; tall = dict(h_pagoda=18, h_mansion=12.6, h_yushan=7.6, h_dou=7, h_records=7.8, h_moonwall=4.6, h_cha=12.6)
    houses = [(x + w[a][1], y, w[a][0], tall.get(a, 10 if 'river' in a else 6)) for a, x, y in G.standing(r'h_\w+') if a in w]
    def clear(n, x, y, far):
        W, H = SIZE[n]; edge = G.ROOM.get(n, 0) + .15 if G.inside(x, y) else W * .24 + .3
        if water(x, y) < W * .22 + .3 or street(x, y) < edge or y > 29.4 or abs(x) > 47.2 or y < -35.6: return False
        for q in range(1, int(H) + 1, 2):
            if street(x, y + q) < .1 and H > 2 and (y < 0 or abs(x) < 30) and n[2:5] not in ('bam',): return False
        for a, e, wide, high in houses:
            if abs(x - a) < wide / 2 + W * .4 and e - H - .6 < y < e + high * .8: return False
        for q in G.BEDS:
            if q[0] - W * .3 < x < q[2] + W * .3 and q[1] - H < y < q[3] + .4: return False
        gx, gy = G.spot('Garden')
        if wx - 2 < x < wx + 7 and y < wy + 2: return False
        if abs(x - gx) < 5 and abs(y - gy) < 3.2: return False
        return all(math.hypot(x - b, (y - c) * 1.25) > far * (.8 if 'bush' in n and 'bush' in a else 1) for a, b, c in THINGS + RAILS + out)
    def scatter(names, n, far, where, tries=6000):
        for _ in range(tries):
            if n <= 0: return
            x, y = r.uniform(-47.4, 47.4), r.uniform(-35.6, 29.6); name = r.choice(names)
            if where(x, y) and clear(name, x, y, far): out.append((name, round(x, 1), round(y, 1))); n -= 1
    outer = lambda x, y: ring(x, y) > 2.4; inner = lambda x, y: ring(x, y) < -2.4 and not -14 < y < -9
    foot = lambda x, y: outer(x, y) and y > 26.4; quiet = lambda x, y: outer(x, y) and not (x > 36 and -12 < y < -3)
    scatter(['p_pine0', 'p_pine1', 'p_pine0'], 12, 4.4, foot); scatter(['p_bamboo0', 'p_bamboo0', 'p_bamboo1'], 22, 2.7, quiet); scatter(['p_pine0', 'p_pine1'], 9, 5, quiet); scatter(['p_rock1', 'p_rock2', 'p_rock3'], 12, 2.6, quiet); scatter(['p_bush2', 'p_bush0', 'p_bush1'], 58, 1.7, quiet); scatter(['p_bush2', 'p_bush0'], 20, 1.8, inner); return out


def main():
    path = os.path.join(G.ROOT, 'Assets/Scripts/Plumhollow/PlumMap.cs'); code = open(path, encoding='utf-8').read(); speed = {'p_brazier': 7, 'p_willow': 2, 'p_carp': 5}
    rows = THINGS + RAILS + FIRE + grow(); f = lambda v: f'{v:.2f}'.rstrip('0').rstrip('.') + 'f'; cells = [f'new("{n}", {f(x)}, {f(y)}' + (f', {speed[n]}f' if n in speed else '') + ')' for n, x, y in rows]; wet = [f'new("{n}", {f(x)}, {f(y)})' for n, x, y in WATER]
    wrap = lambda q: '\n'.join('            ' + ', '.join(q[i:i + 6]) + ',' for i in range(0, len(q), 6))
    text = f'''        /// <summary>What stands in the streets and beside them. Written by Doc/Dev/PixelArt/hollow_lay.py.</summary>
        public static readonly PearlThing[] Laid =
        {{
{wrap(cells)}
        }};

        /// <summary>What lies on the water: leaves without a flower, and flowers of paper with a light in them. Written by hollow_lay.py too.</summary>
        public static readonly PearlThing[] Afloat =
        {{
{wrap(wet)}
        }};
'''
    if 'PearlThing[] Laid' in code: code = re.sub(r'        /// <summary>What stands in the streets and beside them\..*?PearlThing\[\] Afloat =\n        \{.*?\n        \};\n', lambda _: text, code, flags=re.S)
    else: code = code.replace('        /// <summary>x, y of one end, x, y of the other, and half the width.</summary>\n        public static readonly float[][] Streets', text + '\n        /// <summary>x, y of one end, x, y of the other, and half the width.</summary>\n        public static readonly float[][] Streets', 1)
    open(path, 'w', encoding='utf-8', newline='\n').write(code); print(len(rows), 'things', len(wet), 'afloat')


if __name__ == '__main__': main()
