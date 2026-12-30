"""Walls of rock for pictures made with forge.py: pillars of jointed stone, moss on the ledges, niches with a carved border.

    w = Wall(); w.pillar(x, half, top, foot, z, deep); w.niche(x, half, top, foot); w.fall(x, half, top)
    w.into(f)      raises it behind the lumps of the Fine picture f, so that the light and the shadows are shared
"""
import ctypes
from forge import _Cell, _load

C = _load('crag.c')
OCHRE = '221a36 382b4e 54415f 77606c 9d8174 c1a57f dcc697 f5e8bd'.split()          # the foot of the mountain
ROSE = '20193a 352c50 50456a 736279 9a8387 bda794 d9c9a6 f0e6c2'.split()
JADE = '10203a 183650 20555f 2f776c 4f9a7a 82b98a b7d49c e8edbe'.split()           # malachite, as painters of rich houses laid it on
AZURE = '141a44 1d2c66 274784 3a689c 5b8cb0 88afbf b6cdc6 e6ecd2'.split()          # azurite, for what stands farther back
WET = '0f1532 172445 23385c 345275 4c7189 6f93a0 9bb6b7 d2e2d6'.split()
MOSS = '132a2c 1c4236 2c5f3b 4a7f42 74a04a a4bf57 cfd873 f2efa0'.split()
SHADE = '0e2030 143234 1f4a3c 336444 52804a 7a9d55 a5b966 d2d58a'.split()
DRESSED = '2a2340 443b58 625870 837887 a3979a c1b4a6 dccdb0 f3e5c2'.split()       # where the chisel has been
BACK = '1c1734 2b2444 3f3558 584c6c 74677d 94868c b3a59a d3c6ab'.split()
GOLD = '4a2a1c 74451f a36a26 cc9434 e8bb56 f6da86 fff2bd fffbe4'.split()
RAMPS = [OCHRE, ROSE, JADE, AZURE, WET, MOSS, SHADE, DRESSED, BACK, GOLD]


class Wall:
    def __init__(s, foot=(560, 90), gold=.62, ramps=None): s.pillars, s.niches, s.falls, s.level, s.gold, s.ramps = [], [], [], foot, gold, ramps or RAMPS
    def pillar(s, x, half, top, foot, z=0, deep=24, lean=0, seed=0, green=0.0, block=34): s.pillars.append((x, half, top, foot, z, deep, lean, seed or x * .37 + half, green, block)); return s
    def niche(s, x, half, top, foot, back=-90, lip=16, front=10): s.niches.append((x, half, top, foot, back, lip, front, x * .13)); return s
    def fall(s, x, half, top): s.falls.append((x, half, top)); return s

    def into(s, f):
        s.group = len(f.lumps); f.lump(); flat = lambda rows: (ctypes.c_float * max(1, sum(map(len, rows))))(*(float(v) for r in rows for v in r))

        def raise_(W, H, top, who, of):
            its = (ctypes.c_int * len(s.ramps))(*map(of, s.ramps))
            C.crag(W, H, top, who, s.group, its, flat(s.pillars), len(s.pillars), flat(s.niches), len(s.niches), flat(s.falls), len(s.falls), ctypes.c_float(s.gold), ctypes.c_float(s.level[0]), ctypes.c_float(s.level[1]))
        f.wall = raise_
