/* Rock seen from the front, behind crag.py: pillars of jointed stone with their beds, ledges and cracks, moss that hangs from the ledges,
   and niches cut into the wall. It fills the same cells as forge.c does, so that carved figures and the rock round them share one light. */
#include <math.h>
#include <stdlib.h>

typedef struct { float h, nx, ny, nz, u, s, tx, ty, tz; int ramp; } Cell;
typedef struct { float x, half, top, foot, z, deep, lean, seed, green, block; } Pillar;
typedef struct { float x, half, top, foot, back, lip, front, seed; } Niche;
#define FAR -1e9f

static float hash(float i, float j, float s) { float v = sinf(i * 127.1f + j * 311.7f + s * 74.7f) * 43758.5453f; return v - floorf(v); }
static float noise(float x, float y, float s) {
    float i = floorf(x), j = floorf(y), u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
    float a = hash(i, j, s), b = hash(i + 1, j, s), c = hash(i, j + 1, s), d = hash(i + 1, j + 1, s); return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
}
static float fbm(float x, float y, float s) { return noise(x, y, s) * .55f + noise(x * 2.1f, y * 2.1f, s + 3) * .3f + noise(x * 4.3f, y * 4.3f, s + 7) * .15f; }
static float clampf(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
static float ease(float a, float b, float v) { v = clampf((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }

typedef struct { float z, green, moss; int wet; } Spot;

/* The face of the stone: tall flat faces of all sizes, each turned a little its own way, with a crack where they meet. */
static float facets(float x, float y, float wide, float high, float s, float *id) {
    float px = x / wide, py = y / high, i = floorf(px), j = floorf(py), best = 9, next = 9, z = 0;
    for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) {
        float ci = i + a, cj = j + b, cx = ci + .12f + .76f * hash(ci, cj, s), cy = cj + .10f + .80f * hash(ci, cj, s + 1), dx = px - cx, dy = py - cy, d = fabsf(dx) * .62f + fabsf(dy) * .62f + sqrtf(dx * dx + dy * dy) * .5f;
        if (d < best) { next = best; best = d; *id = hash(ci, cj, s + 2); z = (hash(ci, cj, s + 3) - .56f) * dx * wide * .95f + (hash(ci, cj, s + 4) - .36f) * dy * high * .36f + (*id - .5f) * wide * .34f; } else if (d < next) next = d;
    }
    float gap = next - best; return z - fmaxf(0, .09f - gap) * wide * .80f;
}

/* One pillar at one place; returns 0 beside it. */
static int pillar(const Pillar *p, float x, float y, Spot *out) {
    float s = p->seed, wx = x + 26 * (fbm(x / 70, y / 60, s) - .5f), wy = y + 26 * (fbm(x / 64, y / 80, s + 11) - .5f), B = p->block;
    float cx = p->x + p->lean * (y - p->top) / 100 + p->half * (.34f * (noise(y / 95, 0, s + 1) - .5f) + .18f * (noise(y / 31, 0, s + 2) - .5f));
    float hw = p->half * (.70f + .30f * ease(0, 170, y - p->top) + .20f * (noise(y / 41, 1, s + 3) - .5f)), u = (wx - cx) / hw, a = fabsf(u); if (a >= 1) return 0;
    float edge = p->top + 30 * (noise(x / 27, 2, s) - .5f) + 6 * floorf(noise(x / 10, 3, s) * 3) + a * a * p->half * .62f, t = y - edge; if (t < 0 || y > p->foot) return 0;
    float round = t < 60 ? sqrtf(1 - (1 - t / 60) * (1 - t / 60)) : 1, side = sqrtf(1 - a * a * a);
    /* great beds, each a little farther out or back than the one above it */
    float line = wy + 46 * (noise(x / 74, 4, s) - .5f) + 14 * (noise(x / 19, 5, s) - .5f), g = line / B + .36f * sinf(line / (B * 1.31f) + s), k = floorf(g), f = g - k, tall = 1 / (1 / B + .36f / (B * 1.31f) * cosf(line / (B * 1.31f) + s));
    float w = wx / (B * .92f) + hash(k, 2, s) * 9, wa = wx / (B * .92f) + hash(k - 1, 2, s) * 9, off = noise(w * 1.6f, k, s + 5) - .5f, above = noise(wa * 1.6f, k - 1, s + 5) - .5f, down = f * tall, up = (1 - f) * tall, ledge = clampf((off - above) * 2.4f + .10f, 0, 1), id;
    float z = p->z + p->deep * side * (.40f + .60f * round) + off * B * .34f - (1 - clampf(down / 9, 0, 1)) * 15 * ledge - (1 - clampf(up / 5, 0, 1)) * 7;
    z += facets(wx, wy, B * .36f, B * .74f, s + 20, &id) * (.62f + .3f * noise(x / 80, y / 80, s + 9)); z += 2.4f * (fbm(x / 9, y / 16, s + 31) - .5f);
    float cap = 7 + 13 * noise(x / 8, 5, s) + 8 * noise(x / 3.1f, 6, s), hang = ledge * (4 + 24 * powf(noise(x / 8.5f, k * 3.1f, s + 41), 2) + 7 * noise(x / 2.7f, k, s + 42)) * (.15f + 1.35f * noise(x / 70, y / 60, s + 43));
    out->z = z; out->moss = t < cap ? 1 - t / cap : down < hang && ledge > .22f ? 1 - down / hang : 0; if (out->moss > 0) out->z += 2.6f;
    out->green = p->green + .16f * (id - .5f) + .95f * (fbm(x / 120, y / 150, 52) - .5f) + .22f * (noise(x / 17, y / 26, 53) - .5f); out->wet = 0; return 1;
}

/* ramps: 0 ochre, 1 rose, 2 jade, 3 azure, 4 wet, 5 moss, 6 moss in the shade, 7 dressed stone, 8 the back of a niche, 9 gold */
void crag(int W, int H, Cell *top, int *who, int group, const int *is, const Pillar *ps, int np, const Niche *ns, int nn, const float *falls, int nf, float gold, float greenfoot, float greentop) {
    int N = W * H; float *z = malloc(sizeof(float) * N); int *r = malloc(sizeof(int) * N);
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
        int i = y * W + x; float fx = x + .5f, fy = y + .5f; Spot best = {FAR, 0, 0, 0}, one; z[i] = FAR; r[i] = -1;
        for (int n = 0; n < np; n++) { const Pillar *p = ps + n; if (fabsf(fx - p->x) > p->half * 1.5f + 40 + fabsf(p->lean) * 8 || fy < p->top - 40) continue; if (pillar(p, fx, fy, &one) && one.z > best.z) best = one; }
        if (best.z <= FAR) continue;
        float wet = 0; for (int n = 0; n < nf; n++) { float d = fabsf(fx - falls[n * 3]) - falls[n * 3 + 1]; float in = fy - falls[n * 3 + 2]; if (in > -8) wet = fmaxf(wet, 1 - clampf(d / 26 + .8f * (noise(fx / 14, fy / 19, 9) - .5f) + fmaxf(0, 1 - in / 46) * fmaxf(0, d / 7 + 1.2f), 0, 1)); }
        float green = best.green + 1.0f - ease(greentop, greenfoot, fy) * 1.15f; int ramp = wet > .55f ? 4 : green > 1.06f ? 3 : green > .50f ? 2 : green > .40f ? 1 : 0;
        if (best.moss > 0 && wet < .8f) ramp = best.moss > .42f || hash(fx, fy, 3) > .8f ? 5 : 6;
        for (int n = 0; n < nn; n++) {
            const Niche *q = ns + n; float dx = fx - q->x, low = q->top + q->half, d = fy < low ? q->half - hypotf(dx, fy - low) : q->half - fabsf(dx); if (fy > q->foot || d < -q->lip - 9) continue;
            if (d > 0) { float e = clampf(d / 7, 0, 1), c = dx / q->half; best.z = q->front + (q->back - q->front) * e * (2 - e) - 9 * (1 - c * c) + 1.2f * (floorf(fbm(fx / 26, fy / 22, q->seed) * 4) - 1.5f); ramp = 8; }
            else if (d > -q->lip) { float m = -d, w = q->lip, g1 = fabsf(m - 4), g2 = fabsf(m - (w - 4)); best.z = q->front + 5 * clampf(fminf(m, w - m) / 3, 0, 1) - (g1 < 1.6f || g2 < 1.6f ? 2.2f : 0); ramp = (g1 < 1.6f || g2 < 1.6f) && noise(fx / 9, fy / 9, q->seed + 5) < gold ? 9 : 7;
                float along = fy < low ? atan2f(fy - low, dx) * (q->half + w / 2) : fy * 1.0f, cell = along / 23; float cu = (cell - floorf(cell) - .5f) * 23, cv = m - w / 2, ring = fabsf(hypotf(cu, cv) - 5.2f); if (ring < 1.7f || hypotf(cu, cv) < 2) best.z += 2.4f * (1 - ring / 5); }
            else if (best.z < q->front - 3) best.z += (q->front - 3 - best.z) * (1 + (d + q->lip) / 9);
        }
        z[i] = best.z; r[i] = ramp;
    }
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
        int i = y * W + x; if (r[i] < 0 || z[i] <= top[i].h) continue;
        float l = x && r[i - 1] >= 0 ? z[i - 1] : z[i] - 3, R = x < W - 1 && r[i + 1] >= 0 ? z[i + 1] : z[i] - 3, u = y && r[i - W] >= 0 ? z[i - W] : z[i] - 6, d = y < H - 1 && r[i + W] >= 0 ? z[i + W] : z[i];
        float gx = clampf((R - l) * .5f, -4, 4), gy = clampf((d - u) * .5f, -4, 4); if (r[i] == 5 || r[i] == 6) { gx += 1.5f * (noise(x / 2.3f, y / 2.1f, 61) - .5f); gy += .5f + 1.5f * (noise(x / 2.3f, y / 2.1f, 62) - .5f); }
        float q = 1 / sqrtf(gx * gx + gy * gy + 1.9f); Cell *c = top + i; c->h = z[i]; c->nx = -gx * q; c->ny = -gy * q; c->nz = 1.38f * q; c->u = c->s = 0; c->tx = 1; c->ty = c->tz = 0; c->ramp = is[r[i]]; who[i] = group;
    }
    free(z); free(r);
}
