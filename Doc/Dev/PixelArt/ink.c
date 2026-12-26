/* The bosses' close-ups, drawn with a pen: forge.c models them, and here they are laid on in six strong tones of a colour, with strokes
   that follow the form, a black line round every part and black in the deep places between. Built by ink.py. */
#include "forge.c"
#ifdef _MSC_VER
#pragma comment(linker, "/EXPORT:model")
#pragma comment(linker, "/EXPORT:inked")
#pragma comment(linker, "/EXPORT:penned")
#endif
#define LINE -2

/* What the pen adds to the light on a skin, and in cut how much of a line lies there. u runs across a limb, s along it. */
static float skin(const Group *G, const Cell *c, float x, float y, float *cut) {
    float a = asinf(clampf(c->u, -1, 1)) * .6366f, w = G->wide, l = G->lng, s = c->s, e = G->seed;
    switch (G->tex) {
        case 21: { float n = noise(a * w + e * 7, s / l, e), m = noise(a * w * 2.4f + 3, s / (l * .55f), e + 5), r = fabsf(n - .5f); if (r < .07f) *cut = (1 - r / .07f) * G->amp; return ((n - .5f) * 1.5f + (m - .5f) * .9f) * G->amp; }                              /* sinew */
        case 22: { float q = (s + w * (1 - a * a)) / l, f = q - floorf(q); if (f < .13f) *cut = 1; return (f < .32f ? 1.0f : f > .72f ? -1.1f * (f - .72f) / .28f : 0) * G->amp + (noise(x / 1.6f, y / 1.6f, e) - .5f) * .5f * G->amp; }                                     /* one plate over the next */
        case 23: { float h = l, q = s / h; int row = (int)floorf(q); float p = a * w + (row & 1) * .5f, fx = (p - floorf(p) - .5f) * 2, fy = q - row, d = fx * fx * .62f + (1 - fy) * (1 - fy) * .82f; if (d > .80f) { *cut = .9f; return -.5f * G->amp; } return (fy < .55f ? .9f - fy : -.25f) * G->amp * 1.4f - .2f * fabsf(fx) * G->amp; }  /* scales along a limb */
        case 24: { float r = fabsf(noise(x / l + e, y / l, e + 2) - .5f), v = noise(x / w, y / w, e) - .5f, p = hash((int)(x / 1.5f), (int)(y / 1.5f), e + 9); if (r < .022f) *cut = .85f * G->amp; return (v * 1.6f + (p > .90f ? -.9f : p < .07f ? .8f : 0)) * G->amp; }          /* bone and old stone: cracks and pits */
        case 25: { float ca = cosf(G->angle), sa = sinf(G->angle), p = (x - G->cx) * ca + (y - G->cy) * sa, q = (y - G->cy) * ca - (x - G->cx) * sa, n = noise(p / l, q / w, e), m = noise(p / l * 2.2f, q / w * 2.1f, e + 4), r = fabsf(n - .5f); if (r < .05f) *cut = .7f * G->amp * (1 - r / .05f); return ((n - .5f) * 1.7f + (m - .5f) * .8f) * G->amp; } /* strokes one way: cloth, fur */
    }
    return 0;
}

void inked(int W, int H, Cell *top, const int *who, const Group *gs, const float *extra, const Light *L, int *tone, int *rim) {
    static const float at[5] = {.13f, .29f, .47f, .67f, .88f}, bayer[4][4] = {{-.47f, .03f, -.34f, .16f}, {.28f, -.22f, .41f, -.09f}, {-.28f, .22f, -.41f, .09f}, {.47f, -.03f, .34f, -.16f}}; static const int to[6] = {0, 2, 4, 7, 9, 11}, o4[4][2] = {{1,0},{-1,0},{0,1},{0,-1}};
    int N = W * H; float K = L->K, flat = hypotf(L->lx, L->ly), ux = L->lx / flat, uy = L->ly / flat, slope = L->lz / flat, hx = L->lx, hy = L->ly, hz = L->lz + 1, hn = 1 / sqrtf(hx * hx + hy * hy + hz * hz); hx *= hn; hy *= hn; hz *= hn;
    float *z = malloc(sizeof(float) * N); int *k6 = malloc(sizeof(int) * N), *was = malloc(sizeof(int) * N); char *loose = calloc(N, 1); for (int i = 0; i < N; i++) z[i] = top[i].h;
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
        int i = y * W + x; rim[i] = 0; k6[i] = -1; if (who[i] < 0) continue;
        Cell c = top[i]; const Group *G = gs + who[i]; float fx = x + .5f, fy = y + .5f, add = 0, cut = 0, shine = 0;
        if (c.u == 0 && c.s == 0 && c.tx == 1) { c.nx = -c.nx; c.ny = -c.ny; }                              /* the outermost pixels of a slab look the wrong way */
        if (G->tex >= 3 && G->tex < 20 && G->tex != 7) { float r = relief(G, fx, fy); tilt(&c, (relief(G, fx + 1, fy) - r) * G->amp, (relief(G, fx, fy + 1) - r) * G->amp); }
        if (G->tex == 1 || G->tex == 7) { float ca = cosf(G->angle), sa = sinf(G->angle), p = (fx - G->cx) * ca + (fy - G->cy) * sa, q = (fy - G->cy) * ca - (fx - G->cx) * sa; add = ((noise(p / G->lng, q / G->wide, G->seed) - .5f) * 1.2f + (noise(p / G->lng * 1.7f, q / G->wide * 2.3f, G->seed + 4) - .5f) * .8f) * G->amp; }
        if (G->tex == 2) { float strand = noise(c.u * G->wide + G->seed * 7, c.s / G->lng, G->seed); add = (strand - .5f) * 1.6f * G->amp; if (fabsf(strand - .5f) < .05f) cut = .6f; }
        if (G->tex >= 20) add = skin(G, &c, fx, fy, &cut);
        float dark = 0, ao = 0, reach = 30 * K;
        for (float d = 1.5f; d < reach; d *= 1.16f) { d += .5f; int px = (int)(fx + ux * d), py = (int)(fy + uy * d); if (px < 0 || py < 0 || px >= W || py >= H) break; float up = z[py * W + px] - c.h - d * slope - .5f * K; if (up > 0) { float s = up / (.7f * K + d * .16f); if (s > dark) dark = s; if (dark >= 1) { dark = 1; break; } } }
        static const float dir[12][2] = {{1,0},{.866f,.5f},{.5f,.866f},{0,1},{-.5f,.866f},{-.866f,.5f},{-1,0},{-.866f,-.5f},{-.5f,-.866f},{0,-1},{.5f,-.866f},{.866f,-.5f}}; static const float rad[3] = {1.6f, 4.0f, 9.0f}, wt[3] = {.42f, .36f, .22f};
        for (int r = 0; r < 3; r++) for (int a = 0; a < 12; a++) { float R = rad[r] * K; int px = (int)(fx + dir[a][0] * R), py = (int)(fy + dir[a][1] * R); if (px < 0 || py < 0 || px >= W || py >= H || who[py * W + px] < 0) continue; ao += wt[r] / 12 * clampf((z[py * W + px] - c.h) / R - .15f, 0, 1.2f); }
        ao = clampf(ao * 2.0f, 0, 1); dark *= L->shadow;
        float nl = c.nx * L->lx + c.ny * L->ly + c.nz * L->lz, key = clampf((nl + .10f) / 1.10f, 0, 1) * (1 - dark * .92f), v = L->amb * (.62f - .34f * c.ny) * (1 - .92f * ao) + L->key * key * (1 - .42f * ao);
        if (G->gloss > 0) { float sp = powf(clampf(c.nx * hx + c.ny * hy + c.nz * hz, 0, 1), 22), low = clampf(c.nx * .55f + c.ny * .70f - .25f, 0, 1); shine = G->gloss * (sp * .95f * (1 - dark) + low * .34f * (1 - ao)) - G->gloss * .16f * clampf(1 - fabsf(nl - .28f) * 3.2f, 0, 1); }
        v = (v + shine + (add + extra[i]) * .15f) * G->gain; v = .46f + (v - .46f) * 1.24f; v *= 1 - .72f * clampf(cut, 0, 1); if (G->matte > 1) v = (G->matte - 1) * (.08f + 1.02f * powf(clampf(c.nz, 0, 1), 1.6f)) + add * .15f; else v += G->matte * (.84f - v) * (v < .84f ? 1 : .4f);   /* over 1 it burns: brightest where it is thickest */
        float soft = G->tex >= 20 ? G->shine : 0; if (soft > 0) { v += bayer[y & 3][x & 3] * .19f * soft; loose[i] = 1; } else v += (hash(x >> 1, y, 31) - .5f) * L->brush * .5f;
        int k = 0; while (k < 5 && v > at[k]) k++; k6[i] = k;
        float edge = powf(clampf(1 - c.nz, 0, 1), 1.3f) * clampf(c.nx * L->rimx + c.ny * L->rimy, 0, 1) * L->rim * (1 - .8f * ao); if (edge > .40f && G->matte < .5f) rim[i] = 1;
    }
    for (int pass = 0; pass < 2; pass++) {                                                              /* no lone specks: the pen works in clusters */
        memcpy(was, k6, sizeof(int) * N);
        for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) { int i = y * W + x, same = 0, n[6] = {0}, all = 0; if (was[i] < 0 || loose[i]) continue; for (int q = 0; q < 4; q++) { int j = i + o4[q][0] + o4[q][1] * W; if (was[j] < 0 || who[j] != who[i]) continue; all++; n[was[j]]++; if (was[j] == was[i]) same++; } if (same || all < 3) continue; int best = 0; for (int q = 1; q < 6; q++) if (n[q] > n[best]) best = q; k6[i] = best; }
    }
    for (int i = 0; i < N; i++) tone[i] = k6[i] < 0 ? -1 : to[k6[i]];
    for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) {
        int i = y * W + x; if (who[i] < 0) { int by = 0; for (int q = 0; q < 4; q++) if (who[i + o4[q][0] + o4[q][1] * W] >= 0) by = 1; if (by || who[i - 1 - W] >= 0) tone[i] = LINE; continue; }
        float over = 0, in = 0; for (int q = 0; q < 4; q++) { int j = i + o4[q][0] + o4[q][1] * W; if (who[j] < 0) continue; float d = z[j] - z[i]; if (who[j] != who[i]) over = fmaxf(over, d); else in = fmaxf(in, d); }
        if (over > .7f * K || in > 3.4f * K) { tone[i] = LINE; rim[i] = 0; }
    }
    for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) { int i = y * W + x, n = 0; if (!rim[i]) continue; for (int q = 0; q < 4; q++) if (rim[i + o4[q][0] + o4[q][1] * W]) n++; if (!n) rim[i] = 0; }
    free(z); free(k6); free(was); free(loose);
}

/* table as for colour() in forge.c, with the ink itself as one colour more at its end */
void penned(int N, const Cell *top, const int *who, const int *tone, const int *rim, const unsigned char *table, int tones, const unsigned char *ink, unsigned char *out) {
    memset(out, 0, N * 4); for (int i = 0; i < N; i++) { if (tone[i] == LINE) memcpy(out + i * 4, ink, 4); else if (who[i] >= 0) memcpy(out + i * 4, table + ((top[i].ramp * 3 + rim[i]) * tones + tone[i]) * 4, 4); }
}
