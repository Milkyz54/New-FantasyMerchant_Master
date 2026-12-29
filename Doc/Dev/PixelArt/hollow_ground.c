/* The ground of Plumhollow, dot by dot, behind hollow_ground.py: streets of long slabs, a plum blossom of coloured stone, marble, moss, meadows, beds
   of soil, and a river between dressed walls. The layout comes from PlumMap.cs. Colours are 0..255, light falls from the top left. */
#include <math.h>
#include <stdlib.h>

typedef struct { float x0, y0, x1, y1, h; } Seg;
typedef struct { float x, y, w; } House;
typedef struct { float r, g, b; } Col;
typedef struct {
    float X0, Y1, ppu; int W, H; float ring[6]; float lake[5]; float square[4]; float court[4]; float garden[4]; float pagoda[3];
    const Seg *street; int streets; const Seg *brook; int brooks; const float *pool; int pools; const Seg *bed; int beds; const House *house; int houses; const float *tree; int trees; const Seg *deck; int decks;
    const float *planter; int planters; float mist; int open;
} Map;

static float hash(float i, float j, float s) { float v = sinf(i * 127.1f + j * 311.7f + s * 74.7f) * 43758.5453f; return v - floorf(v); }
static float noise(float x, float y, float s) {
    float i = floorf(x), j = floorf(y), u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
    float a = hash(i, j, s), b = hash(i + 1, j, s), c = hash(i, j + 1, s), d = hash(i + 1, j + 1, s); return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
}
static float fbm(float x, float y, float s) { return noise(x, y, s) * .55f + noise(x * 2.1f, y * 2.1f, s + 3) * .3f + noise(x * 4.3f, y * 4.3f, s + 7) * .15f; }
static float clampf(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
static float minf(float a, float b) { return a < b ? a : b; }
static float maxf(float a, float b) { return a > b ? a : b; }
static Col hex(unsigned v) { Col c = {(float)(v >> 16 & 255), (float)(v >> 8 & 255), (float)(v & 255)}; return c; }
static Col mix(Col a, Col b, float t) { t = clampf(t, 0, 1); Col c = {a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t}; return c; }
static Col pick(const unsigned *ramp, int n, float t) { int i = (int)clampf(floorf(t), 0, n - 1); return hex(ramp[i]); }

/* Seven tones each, dark to light. */
static const unsigned FLAG[7] = {0x4b4356, 0x766a72, 0x9c8f8c, 0xb9ab9e, 0xd0c3b0, 0xe3d8c3, 0xf4ecd9};       /* warm slabs of the streets */
static const unsigned MARB[7] = {0x5c5a74, 0x9694a6, 0xbcb9bd, 0xd6d2cb, 0xe8e4d8, 0xf4f0e4, 0xfffcf2};       /* the way to the governor */
static const unsigned BRICK[7] = {0x4c4256, 0x71626c, 0x8d7e7a, 0xa59587, 0xb8a897, 0xcbbca8, 0xdfd2bd};      /* the ground of the market island */
static const unsigned ROSE[7] = {0x54334a, 0x84525c, 0xa86e6a, 0xc58a7a, 0xdba68e, 0xecc3a8, 0xf8dec6};       /* the promenade */
static const unsigned COB[7] = {0x443a50, 0x67596a, 0x877878, 0xa59488, 0xbfae9c, 0xd6c7b0, 0xeadfca};        /* round stones of the lanes */
static const unsigned GRASS[8] = {0x24483f, 0x346043, 0x4a7846, 0x658f4a, 0x83a552, 0xa2ba5e, 0xc2cd72, 0xe2e094};
static const unsigned MOSS[7] = {0x22443c, 0x32603f, 0x477a43, 0x62944a, 0x82ac52, 0xa6c260, 0xccd878};
static const unsigned SOIL[7] = {0x2c1c30, 0x46293a, 0x623a40, 0x7e5046, 0x99694e, 0xb5865e, 0xd0a878};
static const unsigned WATER[8] = {0x103a56, 0x145068, 0x1a667c, 0x237c8c, 0x3695a0, 0x58b0b4, 0x90d0c4, 0xd2eede};
static const unsigned WALLS[7] = {0x2c2c48, 0x48485e, 0x676676, 0x86838b, 0xa5a09f, 0xc4bdb2, 0xe6dfcf};
static const unsigned SAND[7] = {0x8a8290, 0xa8a0a4, 0xc4bcb6, 0xd8d0c4, 0xe6dfd0, 0xf1ebdc, 0xfaf6ea};       /* raked gravel of the garden */

static float seg(float x, float y, const Seg *s) { float wx = s->x1 - s->x0, wy = s->y1 - s->y0, k = clampf(((x - s->x0) * wx + (y - s->y0) * wy) / (wx * wx + wy * wy), 0, 1); return hypotf(x - s->x0 - wx * k, y - s->y0 - wy * k) - s->h; }
static float rounded(float x, float y, float hx, float hy, float c) { float qx = fabsf(x) - hx + c, qy = fabsf(y) - hy + c; return hypotf(maxf(qx, 0), maxf(qy, 0)) + minf(maxf(qx, qy), 0) - c; }
static float ring(const Map *m, float x, float y) { return rounded(x - m->ring[0], y - m->ring[1], m->ring[2], m->ring[3], m->ring[4]); }
static float built(float x, float y) { float a = clampf((fabsf(x) - 14.6f) * .8f, 0, 1), b = clampf((fabsf(y + 8.f) - 2.4f) * .8f, 0, 1), c = y < 0 ? clampf((fabsf(x) - 4.2f) * .8f, 0, 1) : 1; return minf(y > 6 ? a : b, c); }      /* 0 where it is dressed stone */
static float river(const Map *m, float x, float y) { float q = ring(m, x, y), wave = q > 0 ? built(x, y) * (.62f * (noise(x * .36f, y * .36f, 63) - .42f) + .34f * (noise(x * 1.1f, y * 1.1f, 64) - .5f)) : 0; return minf(fabsf(q) - m->ring[5] + wave, rounded(x - m->lake[0], y - m->lake[1], m->lake[2], m->lake[3], m->lake[4])); }
static float wild(const Map *m, float x, float y) {
    float best = 99; for (int i = 0; i < m->brooks; i++) best = minf(best, seg(x + .5f * (noise(x * .7f, y * .7f, 61) - .5f), y, m->brook + i));
    for (int i = 0; i < m->pools; i++) { const float *p = m->pool + i * 4; best = minf(best, (hypotf((x - p[0]) / p[2], (y - p[1]) / p[3]) - 1) * p[3] + .5f * (noise(x * 1.1f, y * 1.1f, 62) - .5f)); }
    return best;
}
static float street(const Map *m, float x, float y, int *which) {
    float best = 99, broad = 99; int wide = -1; *which = -1; for (int i = 0; i < m->streets; i++) { const Seg *s = m->street + i; float d = seg(x, y, s); if (d < best) { best = d; *which = i; } if (s->h >= 1.2f && d < broad) { broad = d; wide = i; } }
    if (broad < .02f) { *which = wide; return broad; }                          /* a lane ends where a street begins */
    return best;
}

/* Slabs in rows: tone 0..6 of the stone at a dot; joints are dark, their upper left edge is light. */
static float slabs(int i, int j, int w, int h, float s, float rough, float *own) {
    int row = (int)floorf(j / (float)h), v = j - row * h, shift = (int)(hash(row, 1, s) * w), u0 = i + shift, c = (int)floorf(u0 / (float)w), u = u0 - c * w; *own = hash(c, row, s + 1);
    float t = 3.9f + (*own - .5f) * 1.5f + (noise(i * .23f, j * .23f, s) - .5f) * 1.1f + (hash(i, j, s + 5) - .5f) * .5f; if (hash(c, row, s + 9) < rough && noise(u * .5f + c, v * .5f + row, s) > .62f) t -= 1.0f;
    if (u == 0 || v == 0) return t - 2.3f; if (u == 1 || v == 1) return t + .9f; if (u == w - 1 || v == h - 1) return t - .7f; return t;
}
static float cobble(float x, float y, float s, float *own) {
    float i = floorf(x), j = floorf(y), best = 9, next = 9, bx = 0, by = 0;
    for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) { float cx = i + a + .15f + .7f * hash(i + a, j + b, s), cy = j + b + .15f + .7f * hash(i + a, j + b, s + 1), d = hypotf(x - cx, y - cy); if (d < best) { next = best; best = d; bx = x - cx; by = y - cy; *own = hash(i + a, j + b, s + 2); } else if (d < next) next = d; }
    float gap = next - best; if (gap < .16f) return .6f; return 3.4f + (*own - .5f) * 2.2f - (bx + by) * 1.7f - (gap < .30f ? .7f : 0);
}
/* Blades and clover: a few small strokes in every cell. */
static float tuft(int i, int j, float s) {
    static const signed char blade[7][3] = {{0, 0, 1}, {0, -1, 1}, {-2, 0, 1}, {-3, -1, 1}, {2, 0, 1}, {3, -1, 1}, {0, 1, -1}}; float add = 0;
    int ci = (int)floorf(i / 11.f), cj = (int)floorf(j / 8.f); for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) { float q = hash(ci + a, cj + b, s); if (q > .46f) continue; int ox = (ci + a) * 11 + (int)(hash(ci + a, cj + b, s + 1) * 11), oy = (cj + b) * 8 + (int)(hash(ci + a, cj + b, s + 2) * 8); for (int k = 0; k < 7; k++) if (i == ox + blade[k][0] && j == oy + blade[k][1]) add += blade[k][2] * (q < .2f ? 1.5f : 1.0f); }
    return add;
}
static Col grass(int i, int j, float x, float y, float dry) {
    float ox = 2.2f * (noise(x * .31f, y * .29f, 17) - .5f) + .9f * noise(x * 1.1f + y * .4f, y * 1.2f, 18), oy = 2.2f * (noise(x * .27f + 5, y * .33f, 19) - .5f) + .9f * noise(x * 1.2f, y * 1.1f - x * .4f, 20);
    float t = 3.5f + (fbm((x * .8f + y * .6f + ox) * .30f, (y * .8f - x * .6f + oy) * .30f, 11) - .5f) * 3.6f + (noise(x * 2.3f, y * 2.9f, 12) - .5f) * 1.0f + (hash(i / 2, j, 13) - .5f) * .55f + tuft(i, j, 14); Col c = pick(GRASS, 8, t);
    { float q = fbm((x * .6f - y * .8f + oy) * .24f + 9, (y * .6f + x * .8f + ox) * .24f, 15); if (q > .56f) c = mix(c, pick(MOSS, 7, t - .4f), clampf((q - .56f) * 9, 0, .75f)); } if (dry > 0) c = mix(c, pick(SAND, 7, t - .8f), dry); float p = hash(floorf(i / 3.f), floorf(j / 2.f), 16); if (p > .9975f) c = (j & 1) ? hex(0x8a8894) : hex(0xcfc8bc); return c;
}

/* The great blossom of the square: five petals of coloured stone with threads of gold, a key pattern round it. u, v are -1..1. */
static Col blossom(float u, float v, int i, int j, float base, float own) {
    float q = hypotf(u, v), a = atan2f(u, v), five = a / 6.2831853f * 5, w = fabsf(five - floorf(five + .5f)) * 2, petal = .30f + .34f * powf(maxf(0, cosf(w * 1.30f)), .60f); Col stone = pick(FLAG, 7, base), gold = ((i + j) % 9 < 2) ? hex(0xfff0b4) : hex(0xd9a53e), deep = hex(0xa3692a);
    if (q > .985f) return stone; if (q > .955f) return gold; if (q > .86f) { float k = a / 6.2831853f * 60, f = k - floorf(k), z = (q - .86f) / .095f; int on = z < .16f || z > .84f || (f < .16f) || (f > .36f && f < .52f && z > .32f) || (f >= .36f && f < .84f && z > .32f && z < .48f); return on ? pick(FLAG, 7, base + 1.4f) : mix(hex(0x8e3340), hex(0x6a2036), own); }
    if (q > .835f) return gold;
    if (q < .085f) return q > .07f ? deep : gold; float line = .017f;
    if (q < .155f) { float k = a / 6.2831853f * 15; k -= floorf(k); return k < .36f ? gold : pick(ROSE, 7, base + 1.7f); }
    if (fabsf(q - petal) < line) return gold; if (q < petal) { if (fabsf(w) > .955f && q > .16f) return deep; float t = 1.7f + q * 4.6f + (own - .5f) * 1.1f + (base - 3.9f) * .8f; if (w < .05f && q < petal * .74f) return deep; static const unsigned PETAL[7] = {0x7c2440, 0xa53a52, 0xc85a68, 0xe08284, 0xf0aba2, 0xf9cfc0, 0xfff0e4}; return pick(PETAL, 7, t); }
    { float b2 = five + .5f, w2 = fabsf(b2 - floorf(b2 + .5f)) * 2, leaf = .40f + .30f * powf(maxf(0, cosf(w2 * 2.7f)), .8f); if (w2 < .58f && fabsf(q - leaf) < line) return deep; if (w2 < .58f && q < leaf) { static const unsigned LEAF[7] = {0x174a48, 0x23665a, 0x35826a, 0x529c7c, 0x7ab694, 0xa4ceac, 0xd0e6c8}; return pick(LEAF, 7, base + (own - .5f)); } }
    return pick(MARB, 7, base - .4f);
}

/* Beds with a rim of white stone, cut like the four petals of a crab apple blossom, wherever something green stands on the tiles: how far a dot is outside. */
static float planter(const Map *m, float x, float y) {
    float best = 9; for (int k = 0; k < m->planters; k++) { const float *p = m->planter + k * 3; float r = p[2], u = fabsf(x - p[0]) / r, v = fabsf(y - p[1]) * 1.32f / r; if (u > 1.5f || v > 1.6f) continue; best = minf(best, (minf(hypotf(u - .44f, v), hypotf(u, v - .44f)) - .56f) * r); } return best;
}

/* A strip of carved marble: rows of cloud heads. */
static float clouds(int i, int j) { float x = (i % 26) - 13, y = ((j % 20) + 20) % 20 - 10; float a = hypotf(x + 6, y * 1.2f), b = hypotf(x - 6, y * 1.2f + 2), c = fabsf(y - 7); float t = 0; if (fabsf(a - 5) < .8f || fabsf(b - 5) < .8f || a < 1.5f || b < 1.5f || (c < .8f && fabsf(x) < 11)) t = 1; return t; }

static Col water(int i, int j, float x, float y, float d, float far) {
    float t = 3.3f - clampf(d, 0, 1.7f) * 1.05f + (fbm(x * .30f, y * .46f, 21) - .5f) * 1.9f; float band = noise(x * 1.05f + 3 * noise(x * .4f, y * .9f, 22), y * 5.2f, 23); if (band > .72f) t += 1.0f; if (band > .82f) t += .9f; if (band < .18f) t -= .8f;
    Col c = pick(WATER, 8, t); float sky = fbm(x * .20f, y * .75f, 24); if (sky > .60f && ((j / 2 + (int)(noise(x * .8f, y, 25) * 4)) % 3)) c = mix(c, hex(0xf0b8a0), clampf((sky - .60f) * 3.2f, 0, .42f)); if (far > 0) c = mix(c, hex(0xe8f6ee), far); return c;
}

/* The floor of the market: large tiles laid cornerwise, light and dark in turn, a small one of rose stone where four of them meet. */
static Col tiles(int I, int J, int i, int j) {
    int a = I + 2 * J, e = I - 2 * J + 32000, p = a / 40, q = e / 40, u = a % 40, v = e % 40, du = u < 20 ? u : u - 40, dv = v < 20 ? v : v - 40; float own = hash(p, q, 45), worn = noise(i * .045f, j * .06f, 46) - .5f;
    if (abs(du) < 7 && abs(dv) < 7) { int edge = abs(du) > 4 || abs(dv) > 4; return edge ? pick(BRICK, 7, 2.1f) : pick(ROSE, 7, 3.0f + worn * 1.4f + (du + dv < -3) * .9f + (hash(i, j, 50) - .5f) * .5f); }
    float t = 3.55f + ((p + q) & 1 ? .62f : -.10f) + (own - .5f) * .8f + worn * 1.5f + (noise(i * .31f, j * .42f, 47) - .5f) * .9f + (hash(i, j, 48) - .5f) * .35f;
    if (u < 2 || v < 2) t -= 1.35f; else if (u < 4 || v < 4) t += .30f;
    if (own > .93f && fabsf(noise(i * .16f + p, j * .22f + q, 49) - .5f) < .025f) t -= 1.2f;                /* a crack here and there */
    return pick(BRICK, 7, t);
}

static Col land(const Map *m, int i, int j, float x, float y, float wet) {
    int which; float d = street(m, x, y, &which), rg = ring(m, x, y), own; int island = rg < 0; Col c; float bx = (x - m->square[0]) / m->square[2], by = (y - m->square[1]) / m->square[3], sq = hypotf(bx, by) - 1, qx = fabsf(x - m->court[0]) - m->court[2], qy = fabsf(y - m->court[1]) - m->court[3], court = maxf(qx, qy);
    float n1 = noise(x * .55f, y * .55f, 3), rub = (noise(x * 1.7f, y * 1.7f, 4) - .5f) * .10f; int I = i + 4000, J = j + 4000;
    int axis = fabsf(x) < 2.75f && y > -29.f && y < 14.f; float lineA = fabsf(fabsf(x) - 2.35f);
    if (sq < 0) { float base = slabs(I, J, 24, 12, 31, .1f, &own); return blossom(bx, by, i, j, base, own); }
    if (sq < .035f) return hex(0x5a5068);
    if (court < 0) { int u = (i % 28 + 28) % 28 - 14, v = (j % 28 + 28) % 28 - 14; float t = slabs(I, J, 28, 28, 33, .05f, &own) + .5f; c = pick(MARB, 7, t); if (abs(u) + abs(v) > 23) c = hex((abs(u) + abs(v) == 24) ? 0x5c7f8c : 0x86aab0); if (court > -.34f) { c = pick(ROSE, 7, t - .3f); if (court > -.06f || (court < -.28f)) c = hex(0xd9a53e); } if (fabsf(x) < 2.05f) { float k = clouds(I, J); c = pick(MARB, 7, 3.6f + k * 1.8f - (hash(I / 26, J / 20, 5) - .5f)); if (fabsf(x) > 1.9f) c = hex((j % 9) < 2 ? 0xfff0b4 : 0xd9a53e); if (fabsf(x) < 1.f) c = fabsf(x) > .88f ? hex((j % 9) < 2 ? 0xf8d877 : 0xe0ad42) : k > 0 ? hex(0xd8744f) : hex(0xad332f); } return c; }
    if (axis && d < 0) {
        float t = slabs(I, J, 34, 17, 35, .06f, &own); c = pick(MARB, 7, t - .2f); if (lineA < .05f) c = hex((j % 9) < 2 ? 0xfff0b4 : 0xd9a53e); else if (fabsf(x) > 2.4f) c = pick(ROSE, 7, slabs(J, I, 12, 6, 36, .1f, &own));
        if (fabsf(x) < 1.02f) { c = pick(MARB, 7, 3.2f + clouds(I + 13, J) * 1.9f - (hash((I + 13) / 26, J / 20, 5) - .5f)); if (fabsf(x) > .90f) c = hex(0xb88434); } return c;
    }
    if (d + rub < 0) {
        const Seg *s = m->street + which; int flat = fabsf(s->y1 - s->y0) < .01f, prom = flat && s->h > 1.2f && s->h < 1.3f, wide = s->h >= 1.4f || prom; float in = -d;
        if (wide && !prom) { float t = slabs(I, J, 27, 13, 37, .16f, &own); c = pick(FLAG, 7, t); if (in < .30f) { c = pick(COB, 7, cobble(x * 4.6f, y * 4.6f, 38, &own) + .4f); if (in < .06f) c = hex(0x5a5068); } else if (in < .36f) c = hex(0x766a72); return c; }
        if (prom) { int p = I + J, q = I - J + 8000, up = (p / 10 + q / 10) & 1, u = p % 10, v = q % 10; own = hash(p / 10 + (up ? 0 : 0), q / 10, 39); float t = 3.9f + (own - .5f) * 1.7f + (noise(i * .23f, j * .23f, 40) - .5f) - (u == 0 || v == 0 ? 2.2f : 0) + (u == 1 || v == 1 ? .8f : 0) + (up ? .5f : -.2f); c = pick(ROSE, 7, t); if (in < .16f) c = pick(FLAG, 7, slabs(I, J, 18, 40, 41, .1f, &own) + 1); if (in > .30f && in < .36f) c = hex(0xb88434); return c; }
        c = pick(COB, 7, cobble(x * 3.5f, y * 3.9f, 42, &own) * .82f + (island ? .9f : 1.1f)); if (in < .14f && !island) { Col g = grass(i, j, x, y, 0); if (noise(x * 5, y * 5, 43) > .45f) c = g; } return c;
    }
    float kerb = d + rub; if (island) {                                          /* the town itself: tiles, with moss where nobody walks */
        c = tiles(I, J, i, j); float q = planter(m, x, y), px = 1 / m->ppu;
        if (q < -3.2f * px) {                                                      /* moss and clover, dark where the rim keeps the sun away */
            float t = 3.0f + (n1 - .5f) * 2.4f + (noise(x * 3.1f, y * 3.7f, 47) - .5f) * 1.6f + tuft(i, j, 48) + (hash(i, j, 49) - .5f) * .7f; if (planter(m, x - 2 * px, y + 4 * px) > -3.2f * px) t = minf(t - 1.7f, 1.9f); c = pick(MOSS, 7, t);
        } else if (q < 0) { int joint = ((int)floorf((x + y * .6f) * m->ppu + 9000) % 13) == 0; float t = 5.3f - (q < -2.2f * px ? 2.4f : 0) + (planter(m, x + px, y - px) > 0 ? -.9f : 0) + (hash(floorf(x * 1.8f), floorf(y * 1.8f), 50) - .5f) * .9f - (joint ? 1.4f : 0); c = pick(MARB, 7, t); }
        else if (planter(m, x, y + 5 * px) < 0) { float low = planter(m, x, y + 4 * px); c = pick(WALLS, 7, low < 0 ? 3.7f + (noise(x * 4.3f, y * 6, 51) - .5f) * 1.6f - x * 0 : 1.0f); }
        else if (planter(m, x - 3 * px, y + 8 * px) < 0) c = mix(c, hex(0x2c2440), .36f);
        if (kerb < .12f) c = mix(c, hex(0x2c2440), .42f); return c;
    }
    { float gx = fabsf(x - m->garden[0]) - m->garden[2], gy = fabsf(y - m->garden[1]) - m->garden[3], in = -maxf(gx, gy); if (in > 0) {        /* the raked garden of the governors */
        float a = hypotf((x - m->garden[0] + 2.1f) / 1.5f, y - m->garden[1] - .4f), b = hypotf((x - m->garden[0] - 2.6f) / 1.3f, y - m->garden[1] + .8f), e = minf(a - 1.05f, b - .8f); if (e < 0) return grass(i, j, x, y, 0); float w = e < 1.0f ? e * 24 : (y * 24 + 3 * sinf(x * 1.3f)); float r = fmodf(fabsf(w), 5.f); return pick(SAND, 7, 3.6f + (r < 1 ? -1.3f : r < 2 ? 1.0f : 0) + (hash(i, j, 51) - .5f) * .8f); } }
    { float q = hypotf((x - m->pagoda[0]) / 1.25f, y - m->pagoda[1]) - m->pagoda[2]; if (q < 0) { float t = slabs(I, J, 22, 11, 52, .1f, &own); c = pick(FLAG, 7, t); if (q > -.2f) c = pick(COB, 7, cobble(x * 4.6f, y * 4.6f, 53, &own)); return c; } }
    for (int k = 0; k < m->beds; k++) {
        const Seg *b = m->bed + k; if (x < b->x0 || x > b->x1 || y < b->y0 || y > b->y1) continue;                      /* two rows of soil on every step, a green shoot at every hand's breadth */
        int U = (int)((x - b->x0) * m->ppu), V = (int)((b->y1 - y) * m->ppu), step = (int)(1.32f * m->ppu), row = V / step, v = V % step; if (v >= step - 7) { float t = slabs(I, J, 17, 7, 54, .2f, &own); return pick(WALLS, 7, v == step - 7 ? 6 : v == step - 1 ? 1 : t - .2f); }
        int line = v / 12, f = v % 12, cell = (U + (row * 2 + line) % 2 * 7) / 15, px = (U + (row * 2 + line) % 2 * 7) % 15 - 7; float q = hash(cell, row * 2 + line, 56); static const char *shoot[2][8] = {{"...a...a...", ".aab..baa..", "..bbc.cbb..", "...bccb....", "....cc.....", "....c......", "...ddd.....", "..........."}, {"....aa.....", "...abba....", "..ab.bba...", "...bccb....", "....cb.....", "....c......", "...ddd.....", "..........."}};
        if (px >= -5 && px <= 5 && f >= 1 && f < 9 && x > b->x0 + .2f && x < b->x1 - .2f && q > .06f) { char ch = shoot[q > .5f][f - 1][px + 5]; if (ch == 'a') return hex(q > .7f ? 0xcfe07a : 0xb2d068); if (ch == 'b') return hex(0x7fb052); if (ch == 'c') return hex(0x4c8648); if (ch == 'd') return hex(0x38202c); }
        float t = 2.6f + (f < 2 ? -1.4f : f < 4 ? -.4f : f < 8 ? 1.0f : .2f) + (noise(x * 4.1f, y * 4.3f, 55) - .5f) * 1.9f + (hash(i / 2, j, 58) - .5f) * .7f; return pick(SOIL, 7, t);
    }
    float dry = clampf(.55f - kerb * 1.6f, 0, .5f) * (noise(x * 3, y * 3, 57) > .5f); c = grass(i, j, x, y, dry); if (wet < .45f) c = mix(c, pick(GRASS, 8, 1.2f + n1 * 2), .35f); return c;
}

/* East of the last lantern the country ends. The slabs of the road lie farther and farther apart, and between them there is nothing but mist. Once the
   road is open again (open = 1), it runs on as it was built, and only the meadows to both sides of it stay away. */
static const unsigned MIST[7] = {0x6a6590, 0x857fa6, 0xa09aba, 0xb8b0ca, 0xccc3d5, 0xdfd5df, 0xeee6e9};
static float dither(int i, int j) { static const int B[4][4] = {{0, 8, 2, 10}, {12, 4, 14, 6}, {3, 11, 1, 9}, {15, 7, 13, 5}}; return (B[j & 3][i & 3] + .5f) / 16 - .5f; }
static int gone(const Map *m, int I, int J, float x) { float own; slabs(I, J, 27, 13, 37, .16f, &own); return own < (x - m->mist - 1.2f) / 9.5f; }
static Col away(const Map *m, int i, int j, float x, float y, Col c) {
    float in = x - m->mist, dy = fabsf(y + 8.f), wisp = fbm(x * .17f, y * .46f, 91), thick = in / 8.0f + (wisp - .5f) * 1.5f - .42f * expf(-dy * dy * .20f); thick *= clampf(in * .45f, 0, 1); int I = i + 4000, J = j + 4000;
    Col fog = pick(MIST, 7, 3.4f + (fbm(x * .23f, y * .80f, 92) - .5f) * 5.2f + clampf(in * .10f, 0, 1.2f) + dither(i, j) * .9f);
    if (m->open) thick = minf(thick, clampf(in * .30f, 0, 1) * ((dy - 5.4f) * .26f + (wisp - .5f) * 1.2f));
    else if (dy < 1.62f && gone(m, I, J, x)) {
        int edge = 9; for (int k = 1; k <= 5; k++) if (!gone(m, I, J - k, x)) { edge = k; break; }
        c = edge <= 4 && dy < 1.56f ? pick(WALLS, 7, edge == 1 ? 3.1f : 1.9f - edge * .2f) : mix(fog, hex(0x3c3866), .30f);
    }
    return mix(c, fog, floorf(clampf(thick, 0, 1) * 6 + .5f + dither(i, j) * .95f) / 6);
}

void ground(const Map *m, unsigned char *out, int j0, int j1) {
    for (int j = j0; j < j1; j++) for (int i = 0; i < m->W; i++) {
        float x = m->X0 + (i + .5f) / m->ppu, y = m->Y1 - (j + .5f) / m->ppu, r = river(m, x, y), w = wild(m, x, y), sd = minf(r, w); float rq = ring(m, x, y); int stone = r <= w && (rq < 0 || built(x, y) < .5f); Col c; float own;
        if (sd < 0) {
            int far = r <= w && rq > 0 && !stone, tall = stone ? 21 : far ? 12 : 9, up = 99; for (int k = 1; k <= tall + 3; k++) { float v = y + k / m->ppu; if (minf(river(m, x, v), wild(m, x, v)) >= 0) { up = k; break; } }
            if (up <= tall) {                                                    /* the wall under the shore on the far side */
                if (stone) { float t = slabs(i + 4000, up + 4000, 17, 7, 71, .25f, &own) - up * .055f; c = pick(WALLS, 7, up <= 2 ? 6 : up == 3 ? 1 : t); if (up > tall - 5 && noise(x * 2.6f, y, 72) > .45f) c = mix(c, hex(0x2f6a5a), .55f); if (up == tall) c = hex(0x24344e); }
                else c = pick(WALLS, 7, 3.4f + (noise(x * 2.4f, y * 3.2f, 73) - .5f) * 4 - up * .16f);
            } else { float d = -sd; c = water(i, j, x, y, d, 0); if (up <= tall + 2) c = up == tall + 1 ? mix(c, hex(0xd6f0e4), noise(x * 1.9f, 1, 74) > .4f ? .75f : .2f) : mix(c, hex(0x0c2a46), .45f); else { float dn = minf(river(m, x, y - .14f), wild(m, x, y - .14f)); if (dn >= 0) c = mix(c, hex(0x0c2440), .55f); else if (d < .10f) c = mix(c, hex(0xbfe4d6), noise(x * 2.2f, y * 2.2f, 75) > .45f ? .5f : 0); }
                if (w < r && noise(x * 1.2f, y * 2.6f, 76) > .66f) c = mix(c, hex(0xe8f8f2), .5f); }
        } else {
            c = land(m, i, j, x, y, sd);
            if (stone && sd < .20f) { int k = ((int)floorf((fabsf(x) + fabsf(y)) * 24) % 19) == 0; c = pick(WALLS, 7, sd < .045f ? 4.2f : k ? 3.2f : 5.4f + (hash(floorf((x + 99) * 1.27f), floorf((y + 99) * 1.27f), 77) - .5f) * 1.3f); if (sd > .165f) c = hex(0x6d6880); }
            else if (!stone && sd < .34f && noise(x * 3.1f, y * 3.1f, 78) > .40f) { float t = cobble(x * 2.2f, y * 2.4f, 79, &own); c = pick(WALLS, 7, t + 1); }
        }
        float shade = 0; for (int k = 0; k < m->houses; k++) { const House *h = m->house + k; float u = (x - h->x - .45f) / (h->w * .54f), v = (y - h->y + .10f) / 1.15f; float g = u * u * u * u + v * v; if (g < 1) shade = maxf(shade, g < .62f ? .46f : .27f); }
        for (int k = 0; k < m->trees; k++) { const float *h = m->tree + k * 3; float u = (x - h[0] - h[2] * .16f) / h[2], v = (y - h[1] + h[2] * .06f) / (h[2] * .42f), g = u * u + v * v; if (g < 1 && noise(x * 2.4f, y * 3.0f, 81) > .26f + g * .30f) shade = maxf(shade, .26f); }
        if (shade > 0 && !(sd < 0 && !stone)) c = mix(c, hex(0x1c1a42), shade);
        if (x > m->mist) c = away(m, i, j, x, y, c);
        unsigned char *p = out + ((j - j0) * m->W + i) * 3; p[0] = (unsigned char)clampf(c.r, 0, 255); p[1] = (unsigned char)clampf(c.g, 0, 255); p[2] = (unsigned char)clampf(c.b, 0, 255);
    }
}
