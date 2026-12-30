/* The fine modelling behind forge.py: round shapes with true normals, one light with soft shadows, hair that shines along its strands,
   and tones that lie in clean clusters. Built by forge.py with the system's C compiler. */
#include <math.h>
#include <stdlib.h>
#include <string.h>

typedef struct { int kind, ramp, chain, poly, count; float a[14]; } Prim;
/* tex: 0 none 1 fur 2 strands 3 folds 4 hide 5 scales 6 petals 7 cloth 8 rock */
typedef struct { int first, count, tex; float z, soft, gloss, amp, angle, lng, wide, seed, cx, cy, shine, matte, gain; } Group;
typedef struct { float lx, ly, lz, key, amb, rimx, rimy, rim, K, ink, brush, back, contact, shadow; int tones; } Light;

static float hash(int i, int j, float s) { float v = sinf(i * 127.1f + j * 311.7f + s * 74.7f) * 43758.5453f; return v - floorf(v); }
static float noise(float x, float y, float s) {
    int i = (int)floorf(x), j = (int)floorf(y); float u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
    float a = hash(i, j, s), b = hash(i + 1, j, s), c = hash(i, j + 1, s), d = hash(i + 1, j + 1, s); return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
}
static float clampf(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
static float fbm(float x, float y, float s) { return noise(x, y, s) * .55f + noise(x * 2.1f, y * 2.1f, s + 3) * .3f + noise(x * 4.3f, y * 4.3f, s + 7) * .15f; }

typedef struct { float h, nx, ny, nz, u, s, tx, ty, tz; int ramp; } Cell;
#define FAR -1e9f

static int ellipsoid(const Prim *p, float x, float y, Cell *c) {
    const float *a = p->a; float dx = x - a[0], dy = y - a[1], u = (dx * a[6] + dy * a[7]) / a[3], v = (dy * a[6] - dx * a[7]) / a[4], m = 1 - u * u - v * v; if (m < 0) return 0;
    m = sqrtf(m); float gx = u / a[3], gy = v / a[4], rz = a[5]; c->h = a[2] + rz * m; c->nx = (gx * a[6] - gy * a[7]) * rz; c->ny = (gx * a[7] + gy * a[6]) * rz; c->nz = m + .02f;
    float q = 1 / sqrtf(c->nx * c->nx + c->ny * c->ny + c->nz * c->nz); c->nx *= q; c->ny *= q; c->nz *= q; c->u = v; c->s = dx * a[6] + dy * a[7]; c->tx = a[6]; c->ty = a[7]; c->tz = 0; c->ramp = p->ramp; return 1;
}

static int cone(const Prim *p, float x, float y, Cell *c) {
    const float *a = p->a; float dx = a[4] - a[0], dy = a[5] - a[1], dz = a[6] - a[2], dr = a[7] - a[3], L = dx * dx + dy * dy, t = L > 1e-6f ? ((x - a[0]) * dx + (y - a[1]) * dy) / L : 0, flat = a[10], best = FAR; static const float off[7] = {0, .1f, -.1f, .28f, -.28f, .6f, -.6f};
    for (int i = 0; i < 7; i++) {
        float k = clampf(t + off[i], 0, 1), r = a[3] + dr * k, ex = x - a[0] - dx * k, ey = y - a[1] - dy * k, m = r * r - ex * ex - ey * ey; if (m < 0) continue;
        m = sqrtf(m); float h = a[2] + dz * k + flat * m; if (h <= best) continue; best = h; c->h = h; c->nx = flat * ex; c->ny = flat * ey; c->nz = m + .03f * r; float w = 1 / sqrtf(L + 1e-6f); c->u = (ey * dx - ex * dy) * w / r; c->s = a[8] + (a[9] - a[8]) * k;
    }
    if (best <= FAR) return 0;
    float q = 1 / sqrtf(c->nx * c->nx + c->ny * c->ny + c->nz * c->nz); c->nx *= q; c->ny *= q; c->nz *= q; q = 1 / sqrtf(L + dz * dz + 1e-6f); c->tx = dx * q; c->ty = dy * q; c->tz = dz * q; c->ramp = p->ramp; return 1;
}

static int slab(const Prim *p, const float *pts, float x, float y, Cell *c) {
    int in = 0, n = p->count; float near = 1e9f, gx = 0, gy = 0; pts += p->poly * 2;
    for (int i = 0; i < n; i++) {
        float ax = pts[i * 2], ay = pts[i * 2 + 1]; int j = (i + 1) % n; float bx = pts[j * 2], by = pts[j * 2 + 1]; if ((ay > y) != (by > y) && x < (bx - ax) * (y - ay) / (by - ay) + ax) in = !in;
        float L = (bx - ax) * (bx - ax) + (by - ay) * (by - ay), t = L > 0 ? clampf(((x - ax) * (bx - ax) + (y - ay) * (by - ay)) / L, 0, 1) : 0, ex = ax + t * (bx - ax) - x, ey = ay + t * (by - ay) - y, d = sqrtf(ex * ex + ey * ey); if (d < near) { near = d; gx = ex; gy = ey; }
    }
    if (!in && near > .5f) return 0;
    if (!in) near = 0;
    float rise = p->a[1], wide = p->a[2], q = clampf(near / wide, 0, 1), e = 1 - q, m = sqrtf(1 - e * e * .98f), d = near > .01f ? near : 1, belly = p->a[3], bw = p->a[4], b = bw > 0 ? 1 - clampf(near / bw, 0, 1) : 0;
    c->h = p->a[0] + rise * m + belly * (1 - b * b); c->nx = gx / d * (e * rise / wide * 1.1f + b * belly * 2 / (bw > 0 ? bw : 1)) + p->a[5]; c->ny = gy / d * (e * rise / wide * 1.1f + b * belly * 2 / (bw > 0 ? bw : 1)) + p->a[6]; c->nz = m * .9f + .1f;
    float w = 1 / sqrtf(c->nx * c->nx + c->ny * c->ny + c->nz * c->nz); c->nx *= w; c->ny *= w; c->nz *= w; c->u = q; c->s = 0; c->tx = 1; c->ty = c->tz = 0; c->ramp = p->ramp; return 1;
}

static void join(Cell *a, const Cell *b, float k) {
    if (a->h <= FAR) { *a = *b; return; }
    float d = b->h - a->h, g = k > 0 ? k - fabsf(d) : 0;
    if (g <= 0) { if (d > 0) *a = *b; return; }
    float w = .5f + .5f * d / k, h = (d > 0 ? b->h : a->h) + g * g / (4 * k), nx = a->nx + (b->nx - a->nx) * w, ny = a->ny + (b->ny - a->ny) * w, nz = a->nz + (b->nz - a->nz) * w, q = 1 / sqrtf(nx * nx + ny * ny + nz * nz + 1e-9f); if (d > 0) *a = *b;
    a->h = h; a->nx = nx * q; a->ny = ny * q; a->nz = nz * q;
}

static void bounds(const Prim *p, const float *pts, int W, int H, int *b) {
    const float *a = p->a; float x0, y0, x1, y1;
    if (p->kind == 0) { float ex = hypotf(a[3] * a[6], a[4] * a[7]), ey = hypotf(a[3] * a[7], a[4] * a[6]); x0 = a[0] - ex; x1 = a[0] + ex; y0 = a[1] - ey; y1 = a[1] + ey; }
    else if (p->kind == 1) { x0 = fminf(a[0] - a[3], a[4] - a[7]); x1 = fmaxf(a[0] + a[3], a[4] + a[7]); y0 = fminf(a[1] - a[3], a[5] - a[7]); y1 = fmaxf(a[1] + a[3], a[5] + a[7]); }
    else { x0 = y0 = 1e9f; x1 = y1 = -1e9f; for (int i = 0; i < p->count; i++) { float x = pts[(p->poly + i) * 2], y = pts[(p->poly + i) * 2 + 1]; x0 = fminf(x0, x); x1 = fmaxf(x1, x); y0 = fminf(y0, y); y1 = fmaxf(y1, y); } }
    b[0] = (int)fmaxf(0, floorf(x0) - 1); b[1] = (int)fmaxf(0, floorf(y0) - 1); b[2] = (int)fminf(W - 1, ceilf(x1) + 1); b[3] = (int)fminf(H - 1, ceilf(y1) + 1);
}

/* Puts every group on the picture. The arrays tell what is on top at each pixel. */
void model(int W, int H, const Group *gs, int ng, const Prim *ps, const float *pts, Cell *top, int *who) {
    int N = W * H; for (int i = 0; i < N; i++) { top[i].h = FAR; who[i] = -1; }
    Cell *g = malloc(sizeof(Cell) * N), *ch = malloc(sizeof(Cell) * N); for (int i = 0; i < N; i++) g[i].h = ch[i].h = FAR;
    for (int n = 0; n < ng; n++) {
        const Group *G = gs + n; int B[4] = {W, H, -1, -1};
        for (int i = G->first; i < G->first + G->count;) {
            int e = i + 1, C[4] = {W, H, -1, -1}; while (e < G->first + G->count && ps[e].chain && ps[e].chain == ps[i].chain) e++;
            for (int k = i; k < e; k++) {
                int b[4]; bounds(ps + k, pts, W, H, b); if (b[0] < C[0]) C[0] = b[0]; if (b[1] < C[1]) C[1] = b[1]; if (b[2] > C[2]) C[2] = b[2]; if (b[3] > C[3]) C[3] = b[3];
                for (int y = b[1]; y <= b[3]; y++) for (int x = b[0]; x <= b[2]; x++) { Cell c; int hit = ps[k].kind == 0 ? ellipsoid(ps + k, x + .5f, y + .5f, &c) : ps[k].kind == 1 ? cone(ps + k, x + .5f, y + .5f, &c) : slab(ps + k, pts, x + .5f, y + .5f, &c); if (hit && c.h > ch[y * W + x].h) ch[y * W + x] = c; }
            }
            for (int y = C[1]; y <= C[3]; y++) for (int x = C[0]; x <= C[2]; x++) { Cell *c = ch + y * W + x; if (c->h > FAR) { join(g + y * W + x, c, G->soft); c->h = FAR; } }
            if (C[0] < B[0]) B[0] = C[0]; if (C[1] < B[1]) B[1] = C[1]; if (C[2] > B[2]) B[2] = C[2]; if (C[3] > B[3]) B[3] = C[3]; i = e;
        }
        for (int y = B[1]; y <= B[3]; y++) for (int x = B[0]; x <= B[2]; x++) { Cell *c = g + y * W + x; if (c->h > FAR) { c->h += G->z; if (c->h > top[y * W + x].h) { top[y * W + x] = *c; who[y * W + x] = n; } c->h = FAR; } }
    }
    free(g); free(ch);
}

static void tilt(Cell *c, float dx, float dy) { c->nx -= dx; c->ny -= dy; float q = 1 / sqrtf(c->nx * c->nx + c->ny * c->ny + c->nz * c->nz); c->nx *= q; c->ny *= q; c->nz *= q; }

/* A skin's own relief, as a height; the light finds its slopes. */
static float relief(const Group *G, float x, float y) {
    float ca = cosf(G->angle), sa = sinf(G->angle), p = (x - G->cx) * ca + (y - G->cy) * sa, q = (y - G->cy) * ca - (x - G->cx) * sa;
    switch (G->tex) {
        case 3: return (sinf(q / G->wide * 6.283f + 2.2f * noise(p / G->lng, q / G->wide * .5f, G->seed)) * .5f + .5f) * G->wide * .34f;
        case 4: { float v = fbm(x / G->wide, y / G->wide, G->seed), w = fabsf(noise(x / G->lng + 9, y / G->lng, G->seed + 5) - .5f); return (v * .8f - .5f * fmaxf(0, .10f - w) * 10) * G->wide * .5f; }
        case 5: { float w = G->wide, h = G->lng; int row = (int)floorf(q / h); float a = p / w + (row & 1) * .5f, fx = a - floorf(a) - .5f, fy = q / h - row, d = sqrtf(fx * fx * 1.5f + (fy - .1f) * (fy - .1f) * .8f); return (d < .78f ? sqrtf(1 - d * d * 1.5f > 0 ? 1 - d * d * 1.5f : 0) : 0) * w * .30f + fy * h * .16f; }
        case 6: { float m = hypotf(x - G->cx, y - G->cy), a = atan2f(y - G->cy, x - G->cx); return (.5f + .5f * sinf(m / G->wide * 6.283f + a * 2 + G->seed)) * G->wide * .3f; }
        case 8: { float v = fbm(x / G->wide, y / G->wide, G->seed), r = fabsf(noise(x / G->lng, y / G->lng, G->seed + 2) - .5f); return (floorf(v * 5) / 5 * .7f + v * .3f - fmaxf(0, .05f - r) * 9) * G->wide * .55f; }
    }
    return 0;
}

/* Laid on flat, the way pixel art is: a few steps of light in clean patches with clear borders. id tells the colours apart; v is how light it is, 0..1. */
static int step(float v, int T) { static const float at[6] = {.15f, .31f, .49f, .70f, .92f, 9}; static const int to[6] = {1, 3, 5, 7, 9, 11}; int k = 0; while (v > at[k]) k++; return to[k] * T / 12; }
void lay(int W, int H, const int *id, const char *rough, float *v, int T, float wide, int *tone) {     /* rough: a surface whose grain must stay */
    int N = W * H, R = (int)ceilf(wide * 2); float *t = malloc(sizeof(float) * N), *w = malloc(sizeof(float) * (R + 1)); for (int k = 0; k <= R; k++) w[k] = expf(-.5f * k * k / (wide * wide));
    for (int way = 0; way < 2; way++) { for (int i = 0; i < N; i++) { if (id[i] < 0) continue; int x = i % W, y = i / W; float sum = v[i], q = 1; for (int s = -1; s <= 1; s += 2) for (int k = 1; k <= R; k++) { int px = way ? x : x + s * k, py = way ? y + s * k : y; if (px < 0 || py < 0 || px >= W || py >= H || id[py * W + px] != id[i]) break; sum += v[py * W + px] * w[k]; q += w[k]; } t[i] = sum / q; } for (int i = 0; i < N; i++) if (id[i] >= 0 && !(rough && rough[i])) v[i] = t[i]; }
    for (int i = 0; i < N; i++) tone[i] = id[i] < 0 ? -1 : step(v[i], T); int *o = malloc(sizeof(int) * N);
    for (int pass = 0; pass < 3; pass++) { memcpy(o, tone, sizeof(int) * N); for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) { int i = y * W + x; if (id[i] < 0 || (pass && rough && rough[i])) continue; int n[24] = {0}, best = o[i]; for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) { int j = i + b * W + a; if (id[j] == id[i]) n[o[j]] += a || b ? 1 : 2; } for (int k = 0; k < T; k++) if (n[k] > n[best]) best = k; if (rough && rough[i] && n[o[i]] > 3) best = o[i]; tone[i] = best; } }
    free(t); free(w); free(o);
}

/* tone in 0..tones-1, rim in 0..2; extra is what the painter added by hand, in steps of a six-tone ramp */
void shade(int W, int H, Cell *top, const int *who, const Group *gs, const float *extra, const Light *L, int *tone, int *rim) {
    int N = W * H; float K = L->K, flat = hypotf(L->lx, L->ly), ux = L->lx / flat, uy = L->ly / flat, slope = L->lz / flat, hx = L->lx, hy = L->ly, hz = L->lz + 1, hn = 1 / sqrtf(hx * hx + hy * hy + hz * hz); hx *= hn; hy *= hn; hz *= hn;
    float *z = malloc(sizeof(float) * N), *val = malloc(sizeof(float) * N); for (int i = 0; i < N; i++) z[i] = top[i].h;
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
        int i = y * W + x; if (who[i] < 0) { tone[i] = -1; rim[i] = 0; continue; }
        Cell c = top[i]; const Group *G = gs + who[i]; float fx = x + .5f, fy = y + .5f, add = 0, shine = 0;
        if (G->tex >= 3 && G->tex != 7) { float r = relief(G, fx, fy); tilt(&c, (relief(G, fx + 1, fy) - r) * G->amp, (relief(G, fx, fy + 1) - r) * G->amp); }
        if (G->tex == 1 || G->tex == 7) { float ca = cosf(G->angle), sa = sinf(G->angle), p = (fx - G->cx) * ca + (fy - G->cy) * sa, q = (fy - G->cy) * ca - (fx - G->cx) * sa; q += 2.4f * G->wide * (noise(p / G->lng * .4f, q / G->wide * .15f, G->seed + 8) - .5f); add = ((noise(p / G->lng, q / G->wide, G->seed) - .5f) * 1.2f + (noise(p / G->lng * 1.7f, q / G->wide * 2.3f, G->seed + 4) - .5f) * .8f) * G->amp; }
        if (G->tex == 2) {
            float strand = noise(c.u * G->wide + G->seed * 7, c.s / G->lng, G->seed), fine = .5f; add = ((strand - .5f) * 1.25f + (fine - .5f) * .75f) * G->amp - .20f * G->amp * fmaxf(0, fabsf(c.u) - .72f) * 3.5f;
            float th = c.tx * hx + c.ty * hy + c.tz * hz + (strand - .5f) * .26f, sn = sqrtf(fmaxf(0, 1 - th * th)); shine = powf(sn, 60) * G->shine * clampf(c.nx * L->lx + c.ny * L->ly + c.nz * L->lz + .25f, 0, 1);
        }
        float dark = 0, ao = 0, reach = (34 + L->back) * K;
        for (float d = 1.5f; d < reach; d *= 1.16f) { d += .5f; int px = (int)(fx + ux * d), py = (int)(fy + uy * d); if (px < 0 || py < 0 || px >= W || py >= H) break; float up = z[py * W + px] - c.h - d * slope - .5f * K; if (up > 0) { float s = up / (.7f * K + d * .16f); if (s > dark) dark = s; if (dark >= 1) { dark = 1; break; } } }
        static const float dir[12][2] = {{1,0},{.866f,.5f},{.5f,.866f},{0,1},{-.5f,.866f},{-.866f,.5f},{-1,0},{-.866f,-.5f},{-.5f,-.866f},{0,-1},{.5f,-.866f},{.866f,-.5f}}; static const float rad[3] = {1.6f, 4.0f, 9.0f}, wt[3] = {.42f, .36f, .22f};
        for (int r = 0; r < 3; r++) for (int a = 0; a < 12; a++) { float R = rad[r] * K; int px = (int)(fx + dir[a][0] * R), py = (int)(fy + dir[a][1] * R); if (px < 0 || py < 0 || px >= W || py >= H || who[py * W + px] < 0) continue; ao += wt[r] / 12 * clampf((z[py * W + px] - c.h) / R - .15f, 0, 1.2f); }
        ao = clampf(ao * 1.9f, 0, 1); dark *= L->shadow;
        float nl = c.nx * L->lx + c.ny * L->ly + c.nz * L->lz, wrap = clampf((nl + .22f) / 1.22f, 0, 1), key = wrap * (1 - dark * .86f), v = L->amb * (.72f - .30f * c.ny) * (1 - .75f * ao) + L->key * key * (1 - .30f * ao) + .10f * clampf(c.ny, 0, 1) * (1 - ao);
        if (G->gloss > 0) { float s = powf(clampf(c.nx * hx + c.ny * hy + c.nz * hz, 0, 1), 28); v += G->gloss * s * .62f * (1 - dark); }
        v += shine * (1 - dark * .8f) + (add + extra[i]) * .155f + L->brush * (fbm(fx / (7 * K), fy / (4.5f * K), 77) - .5f) * (1 - G->matte);
        v *= G->gain; v += G->matte * (.80f - v) * (v < .80f ? 1 : .5f);
        val[i] = v; float edge = powf(clampf(1 - c.nz, 0, 1), 1.5f) * clampf(c.nx * L->rimx + c.ny * L->rimy, 0, 1) * L->rim * (1 - .7f * ao); rim[i] = edge > .52f ? 2 : edge > .27f ? 1 : 0;
    }
    int T = L->tones, *id = malloc(sizeof(int) * N); char *rough = malloc(N); for (int i = 0; i < N; i++) { id[i] = who[i] < 0 ? -1 : who[i] * 64 + top[i].ramp; rough[i] = who[i] >= 0 && gs[who[i]].tex > 0; } lay(W, H, id, rough, val, T, .85f * K, tone); free(rough);
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {                                          /* a line where one thing lies on another, and round the outside, in the colour's own dark */
        int i = y * W + x; if (who[i] < 0) continue; int out = 0; float over = 0; static const int near[4][2] = {{1,0},{-1,0},{0,1},{0,-1}};
        for (int k = 0; k < 4; k++) { int px = x + near[k][0], py = y + near[k][1]; if (px < 0 || py < 0 || px >= W || py >= H) continue; int j = py * W + px; if (who[j] < 0) out = 1; else if (who[j] != who[i]) over = fmaxf(over, z[j] - z[i]); }
        if (over > .9f * K) tone[i] = step(clampf(val[i] - .26f, 0, 1), T); if (out && rim[i] < 1) tone[i] = step(val[i] * (1 - L->ink), T);
    }
    for (int pass = 0; pass < 2; pass++) for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) { int i = y * W + x, same = 0; if (!rim[i]) continue; for (int k = 0; k < 4; k++) { static const int o[4][2] = {{1,0},{-1,0},{0,1},{0,-1}}; if (rim[i + o[k][0] + o[k][1] * W]) same++; } if (same < 2) rim[i] = 0; else rim[i] = 1; }
    free(id);
    free(z); free(val);
}

/* The model as a picture: table holds red, green, blue, alpha for ramp, rim and tone. */
void colour(int N, const Cell *top, const int *who, const int *tone, const int *rim, const unsigned char *table, int tones, unsigned char *out) {
    memset(out, 0, N * 4); for (int i = 0; i < N; i++) if (who[i] >= 0) memcpy(out + i * 4, table + ((top[i].ramp * 3 + rim[i]) * tones + tone[i]) * 4, 4);
}

/* ---- hands: bones with joints under one smooth skin, found by walking along the eye's ray (hands.py) --------------------------------- */
typedef struct { float a[3], d[3], inv, r, g; int chain; } Bone;                                            /* chain 0 is the palm */
typedef struct { float a[3], d[3], u[3], v[3], len, r, g, scallop, frill, folds, thick; int mat; } Cloth;
typedef struct { float at[3], r; int mat; } Bead;
typedef struct { float at[3], d[3], up[3], side[3], stone[3]; } Band;
typedef struct { float a[3], d[3], up[3], side[3], len, r; } Nail;
typedef struct { float at[3], d[3]; } Knuckle;
typedef struct { const Bone *bones; const Cloth *cloth; const Bead *beads; const Band *bands; const Nail *nails; const Knuckle *knuckles; int nb, nc, nd, nr, nn, nk; float light[3], girth, wire; } Hand;
enum { SKIN, NAIL, PEARL, CUFF, GOLD, STONE, LACE, DRESS, COAT, RIBBON };
#define DOT(a, b) ((a)[0] * (b)[0] + (a)[1] * (b)[1] + (a)[2] * (b)[2])

static float smin(float a, float b, float k) { float h = k - fabsf(a - b), m = a < b ? a : b; return h > 0 ? m - h * h / (4 * k) : m; }
static float bone(const Bone *p, float x, float y, float z) { x -= p->a[0]; y -= p->a[1]; z -= p->a[2]; float t = clampf((x * p->d[0] + y * p->d[1] + z * p->d[2]) * p->inv, 0, 1); x -= p->d[0] * t; y -= p->d[1] * t; z -= p->d[2] * t; return sqrtf(x * x + y * y + z * z) - p->r - p->g * t; }
static float cloth(const Cloth *c, float x, float y, float z, float *tt, float *aa) {
    float p[3] = {x - c->a[0], y - c->a[1], z - c->a[2]}, t = DOT(p, c->d), u = DOT(p, c->u), v = DOT(p, c->v), m = hypotf(u, v), a = atan2f(v, u); *tt = t; *aa = a; if (m - c->r - c->g * t > 14 || t < -18) return fmaxf(m - c->r - c->g * t - 5, -t - 6);
    float r = c->r + c->g * t; if (c->frill) r += c->frill * sinf(a * 13 + .8f * sinf(t * .4f)) * fmaxf(0, 1 - t / 16); if (c->folds) r += c->folds * (sinf(t * .115f + 1.3f * sinf(a * 2 + t * .02f)) + .35f * sinf(t * .21f + a * 3)) * fminf(1, t / 20);
    float edge = -t - c->scallop * fabsf(sinf(a * 6.5f)), wall = m - r, k = 3, h = k - fabsf(wall - edge), d = fmaxf(wall, edge) + (h > 0 ? h * h / (4 * k) : 0); return fmaxf(fmaxf(d, r - c->thick - m), t - c->len) * .8f;
}
static float band(const Band *b, float girth, float wire, float x, float y, float z, int *mat) {
    float p[3] = {x - b->at[0], y - b->at[1], z - b->at[2]}, t = DOT(p, b->d), m = hypotf(DOT(p, b->up), DOT(p, b->side)), d = hypotf(m - girth, t / 1.25f) - wire, q[3] = {x - b->stone[0], y - b->stone[1], z - b->stone[2]}, u = fabsf(DOT(q, b->d)), v = DOT(q, b->up), w = fabsf(DOT(q, b->side)), r = 6.4f;
    float e = fmaxf(fmaxf(fmaxf(u * .92f + w * .38f - r, w * .92f + u * .38f - r), fmaxf((u + w) * .707f - r, v - 2.2f)), fmaxf((fmaxf(u, w) + fmaxf(0, -v) * 1.25f) * .72f - r * .78f, (fmaxf(u, w) + v * 1.1f) * .70f - r * .80f)), c1 = sqrtf((u - 4.8f) * (u - 4.8f) + (v - .4f) * (v - .4f) + (w - 3.6f) * (w - 3.6f)), c2 = sqrtf((u - 2.4f) * (u - 2.4f) + (v + 3) * (v + 3) + (w - 1.8f) * (w - 1.8f)), claw = fminf(c1, c2) - 1.15f; float g = fminf(d, claw); *mat = e < g ? STONE : GOLD; return fminf(e, g);
}

typedef struct { int b[64], c[8], d[64], r[4], nb, nc, nd, nr; } Near;
static float field(const Hand *S, const Near *N, float x, float y, float z, int *mat, float *tt, float *aa) {
    float palm = 99, out; int i = 0; for (; i < N->nb && S->bones[N->b[i]].chain == 0; i++) palm = smin(palm, bone(S->bones + N->b[i], x, y, z), 11);
    out = palm; *mat = SKIN; while (i < N->nb) { int ch = S->bones[N->b[i]].chain; float e = 99; for (; i < N->nb && S->bones[N->b[i]].chain == ch; i++) e = smin(e, bone(S->bones + N->b[i], x, y, z), 2.2f); e = smin(palm, e, ch == 5 ? 15 : 8); if (e < out) out = e; }
    float t, a; int m; for (i = 0; i < N->nc; i++) { float e = cloth(S->cloth + N->c[i], x, y, z, &t, &a); if (e < out) { out = e; *mat = S->cloth[N->c[i]].mat; *tt = t; *aa = a; } }
    for (i = 0; i < N->nd; i++) { const Bead *b = S->beads + N->d[i]; float e = sqrtf((x - b->at[0]) * (x - b->at[0]) + (y - b->at[1]) * (y - b->at[1]) + (z - b->at[2]) * (z - b->at[2])) - b->r; if (e < out) { out = e; *mat = b->mat; } }
    for (i = 0; i < N->nr; i++) { float e = band(S->bands + N->r[i], S->girth, S->wire, x, y, z, &m); if (e < out) { out = e; *mat = m; } }
    return out;
}

/* half: 0 all of it, 1 only what lies before the middle, 2 only what lies behind it. mat is -1 where there is nothing. */
void hands(const Hand *S, int W, int H, float left, float top, float K, int half, int tones, int *mat, int *tone) {
    int tile = 16; float *val = malloc(sizeof(float) * W * H), *zs = malloc(sizeof(float) * W * H); for (int i = 0; i < W * H; i++) { mat[i] = -1; zs[i] = -999; } const float *L = S->light;
    for (int ty = 0; ty < H; ty += tile) for (int tx = 0; tx < W; tx += tile) {
        float cx = left + (tx + tile * .5f) / K, cy = top + (ty + tile * .5f) / K, reach = 24 + tile / K; Near N; N.nb = N.nc = N.nd = N.nr = 0;
        for (int i = 0; i < S->nb; i++) { const Bone *p = S->bones + i; float m = p->d[0] * p->d[0] + p->d[1] * p->d[1], t = m > 0 ? clampf(((cx - p->a[0]) * p->d[0] + (cy - p->a[1]) * p->d[1]) / m, 0, 1) : 0; if (hypotf(cx - p->a[0] - p->d[0] * t, cy - p->a[1] - p->d[1] * t) < fmaxf(p->r, p->r + p->g) + reach) N.b[N.nb++] = i; }
        for (int i = 0; i < S->nc; i++) { const Cloth *c = S->cloth + i; if ((cx - c->a[0]) * c->d[0] + (cy - c->a[1]) * c->d[1] > -reach - 12) N.c[N.nc++] = i; }
        for (int i = 0; i < S->nd; i++) if (hypotf(cx - S->beads[i].at[0], cy - S->beads[i].at[1]) < S->beads[i].r + reach) N.d[N.nd++] = i;
        for (int i = 0; i < S->nr; i++) if (hypotf(cx - S->bands[i].at[0], cy - S->bands[i].at[1]) < 26 + reach) N.r[N.nr++] = i;
        if (!(N.nb + N.nc + N.nd + N.nr)) continue;
        for (int py = ty; py < ty + tile && py < H; py++) for (int px = tx; px < tx + tile && px < W; px++) {
            float x = left + (px + .5f) / K, y = top + (py + .5f) / K, z = half == 2 ? 0 : 170, d = 9, t = 0, a = 0; int m = 0, hit = 0; for (int k = 0; k < 110; k++) { d = field(S, &N, x, y, z, &m, &t, &a); if (d < .04f) { hit = 1; break; } z -= fmaxf(.12f, d * .9f); if (z < -170) break; }
            if (!hit || (half == 1 && z < 0)) continue;
            float e = .45f, q[4], n[3], t2, a2; int m2; q[0] = field(S, &N, x + e, y - e, z - e, &m2, &t2, &a2); q[1] = field(S, &N, x - e, y - e, z + e, &m2, &t2, &a2); q[2] = field(S, &N, x - e, y + e, z - e, &m2, &t2, &a2); q[3] = field(S, &N, x + e, y + e, z + e, &m2, &t2, &a2);
            n[0] = q[0] - q[1] - q[2] + q[3]; n[1] = -q[0] - q[1] + q[2] + q[3]; n[2] = -q[0] + q[1] - q[2] + q[3]; float g = 1 / sqrtf(DOT(n, n) + 1e-9f); n[0] *= g; n[1] *= g; n[2] *= g;
            float open = 0; static const float ks[3] = {3, 7, 13}, ws[3] = {.5f, .3f, .2f}; for (int k = 0; k < 3; k++) open += ws[k] * clampf(field(S, &N, x + n[0] * ks[k], y + n[1] * ks[k], z + n[2] * ks[k], &m2, &t2, &a2) / ks[k], 0, 1);
            float shade = 1; for (float s = 2.4f; s < 34;) { float f = field(S, &N, x + L[0] * s + n[0], y + L[1] * s + n[1], z + L[2] * s + n[2], &m2, &t2, &a2); shade = fminf(shade, .5f + 5 * f / s); if (shade < .05f) { shade = 0; break; } s += fmaxf(1.8f, f); }
            float hx = L[0], hy = L[1], hz = L[2] + 1, hn = 1 / sqrtf(hx * hx + hy * hy + hz * hz), spec = powf(clampf((n[0] * hx + n[1] * hy + n[2] * hz) * hn, 0, 1), 26) * clampf(shade, 0, 1), key = clampf((DOT(n, L) + .16f) / 1.16f, 0, 1) * clampf(shade, 0, 1), glow = powf(clampf(1 - n[2], 0, 1), 2.2f) * fmaxf(0, .55f - n[1] * .6f);
            float amb = (.30f + .16f * (.5f - n[1] * .5f)) * (.35f + .65f * open), v = amb + .60f * key + .20f * glow; float P[3] = {x, y, z};
            if (m == SKIN) {
                v = v * .84f - .02f + .07f * spec;
                for (int k = 0; k < S->nn; k++) {
                    const Nail *l = S->nails + k; float r[3] = {P[0] - l->a[0], P[1] - l->a[1], P[2] - l->a[2]}, al = DOT(r, l->d), up = DOT(r, l->up), si = DOT(r, l->side); if (up < l->r * .1f || DOT(n, l->up) < .05f) continue;
                    float u = (al - l->len - l->r * .02f) / (l->r * 1.14f), w = si / (l->r * .80f), s = powf(fabsf(u), 2.6f) + powf(fabsf(w), 2.6f);
                    if (s <= 1) { m = NAIL; v = .34f + .42f * v + (w > -.60f && w < -.16f && u > -.62f && u < .42f ? .26f : 0) + (u > .74f ? .22f : 0) + (u < -.70f ? .10f : 0) - .10f * fmaxf(0, s - .7f) * 3; break; } if (s <= 1.55f && u < .55f) { v -= .15f * (1.55f - s) / .55f + .03f; break; }
                }
                if (m == SKIN) for (int k = 0; k < S->nk; k++) { const Knuckle *j = S->knuckles + k; float r[3] = {P[0] - j->at[0], P[1] - j->at[1], P[2] - j->at[2]}, al = DOT(r, j->d), si = r[1] - r[0] * j->d[1]; if (DOT(r, r) < 170 && n[2] > .25f && fabsf(si) < 5.6f) { float f = 1 - fabsf(si) / 5.6f; v -= .13f * f * (expf(-(al - 1.7f + si * si * .04f) * (al - 1.7f + si * si * .04f) * 5) + expf(-(al + 1.8f - si * si * .04f) * (al + 1.8f - si * si * .04f) * 5) + .5f * expf(-al * al * 6)); break; } }
            } else if (m == LACE) { float c = a * 6.5f / 3.14159f, f = c - floorf(c) - .5f, ed = t + 5 * fabsf(sinf(a * 6.5f)); v = .14f + v * .78f; if (ed < 1.5f) v += .12f; if (hypotf(f * 9, t - 5) < 1.3f || hypotf((fabsf(f) - .27f) * 9, t - 8.4f) < 1.0f || (t > 13 && fabsf(sinf(a * 26) * sinf(t * 1.0f)) < .16f)) v -= .22f; if (fabsf(t - 11.6f) < .7f) v += .1f; }
            else if (m == GOLD) v = v * .74f + spec * .75f; else if (m == STONE) v = .12f + v * .62f + spec * .8f + (hash((int)floorf(n[0] * 3), (int)floorf(n[1] * 3), 3) - .5f) * .34f; else if (m == PEARL) v = .22f + v * .7f + spec * .5f;
            else if (m == RIBBON) v = v * .9f + spec * .22f + .05f * sinf(a * 60); else if (m == DRESS) v = .06f + v * .82f + .06f * spec; else if (m == CUFF) { v = .06f + v * .82f; if (fabsf(t - 3) < .5f) v -= .14f; } else if (m == COAT) { v = v * .80f + .03f * sinf(t * 3 + a * 40); if (t > 1 && t < 5) v += .16f; }
            int i = py * W + px; mat[i] = m; val[i] = v; zs[i] = z;
        }
    }
    static const int o[4][2] = {{1,0},{-1,0},{0,1},{0,-1}}; lay(W, H, mat, 0, val, tones, 1.1f, tone);
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
        int i = y * W + x; if (mat[i] < 0) continue; float v = val[i], over = 0; int out = 0; for (int k = 0; k < 4; k++) { int a = x + o[k][0], b = y + o[k][1]; if (a < 0 || b < 0 || a >= W || b >= H) continue; int j = b * W + a; if (mat[j] < 0) out = 1; else over = fmaxf(over, zs[j] - zs[i]); }
        if (over > 2.5f) v -= .24f; if (out && !half) v *= .45f; if (over > 2.5f || (out && !half) || mat[i] == STONE || mat[i] == GOLD || mat[i] == PEARL) tone[i] = step(clampf(v, 0, 1), tones);
    }
    free(val); free(zs);
}
