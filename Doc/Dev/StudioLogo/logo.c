/* The slow parts of logo.py: ways through the picture, watersheds, filling in, blurring and slopes. */
#include <math.h>
#include <stdlib.h>
#include <string.h>

typedef struct { float key; int at; } Node;
static Node *heap; static int held;
static void push(float k, int at) { int i = held++; while (i && heap[(i - 1) / 2].key > k) { heap[i] = heap[(i - 1) / 2]; i = (i - 1) / 2; } heap[i].key = k; heap[i].at = at; }
static Node pop(void) {
    Node top = heap[0], last = heap[--held]; int i = 0;
    for (;;) { int c = i * 2 + 1; if (c >= held) break; if (c + 1 < held && heap[c + 1].key < heap[c].key) c++; if (heap[c].key >= last.key) break; heap[i] = heap[c]; i = c; }
    heap[i] = last; return top;
}
static const int DX[8] = {1, -1, 0, 0, 1, 1, -1, -1}, DY[8] = {0, 0, 1, -1, 1, -1, 1, -1};

/* The shortest way from the seeds (d = 0 where seed) when each point costs `cost` to cross; <= 0 cannot be crossed. */
void ways(int w, int h, const float *cost, const unsigned char *seed, float *d) {
    heap = malloc(sizeof(Node) * (size_t)w * h * 9); held = 0;
    for (int i = 0; i < w * h; i++) { d[i] = seed[i] ? 0 : 1e9f; if (seed[i]) push(0, i); }
    while (held) {
        Node n = pop(); if (n.key > d[n.at]) continue; int x = n.at % w, y = n.at / w;
        for (int k = 0; k < 8; k++) { int a = x + DX[k], b = y + DY[k]; if (a < 0 || b < 0 || a >= w || b >= h) continue; int j = b * w + a; if (cost[j] <= 0) continue;
            float e = n.key + cost[j] * (k < 4 ? 1.f : 1.41421f); if (e < d[j]) { d[j] = e; push(e, j); } }
    }
    free(heap);
}

/* Grows every seeded kind (label > 0) until they meet where the picture changes most. Only where `open`. */
void shed(int w, int h, const float *slope, const unsigned char *open, unsigned char *label) {
    heap = malloc(sizeof(Node) * (size_t)w * h * 9); held = 0;
    for (int i = 0; i < w * h; i++) if (label[i]) push(0, i);
    while (held) {
        Node n = pop(); int x = n.at % w, y = n.at / w;
        for (int k = 0; k < 4; k++) { int a = x + DX[k], b = y + DY[k]; if (a < 0 || b < 0 || a >= w || b >= h) continue; int j = b * w + a; if (label[j] || !open[j]) continue;
            label[j] = label[n.at]; push(fmaxf(n.key, slope[j]) + 1e-4f, j); }
    }
    free(heap);
}

/* Fills the masked points smoothly from what lies round them. v has `c` values to a point. */
void fill(int w, int h, int c, float *v, const unsigned char *mask, int rounds) {
    for (int r = 0; r < rounds; r++)
        for (int y = 1; y < h - 1; y++) for (int s = 1; s < w - 1; s++) { int x = r & 1 ? w - 1 - s : s, i = y * w + x; if (!mask[i]) continue;
            for (int k = 0; k < c; k++) { float to = (v[(i - 1) * c + k] + v[(i + 1) * c + k] + v[(i - w) * c + k] + v[(i + w) * c + k]) * .25f; v[i * c + k] += (to - v[i * c + k]) * 1.8f; } }
}

/* Three box blurs: close enough to a round one. */
void blur(int w, int h, float *v, int r) {
    float *t = malloc(sizeof(float) * (size_t)(w > h ? w : h));
    for (int go = 0; go < 3; go++) {
        for (int y = 0; y < h; y++) { float *p = v + y * w, s = 0; for (int x = -r; x <= r; x++) s += p[x < 0 ? 0 : x >= w ? w - 1 : x];
            for (int x = 0; x < w; x++) { t[x] = s / (2 * r + 1); int a = x - r, b = x + r + 1; s += p[b >= w ? w - 1 : b] - p[a < 0 ? 0 : a]; } memcpy(p, t, sizeof(float) * w); }
        for (int x = 0; x < w; x++) { float s = 0; for (int y = -r; y <= r; y++) s += v[(y < 0 ? 0 : y >= h ? h - 1 : y) * w + x];
            for (int y = 0; y < h; y++) { t[y] = s / (2 * r + 1); int a = y - r, b = y + r + 1; s += v[(b >= h ? h - 1 : b) * w + x] - v[(a < 0 ? 0 : a) * w + x]; } for (int y = 0; y < h; y++) v[y * w + x] = t[y]; }
    }
    free(t);
}

/* How steeply the value changes. */
void slope(int w, int h, const float *v, float *gx, float *gy) {
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int a = x ? x - 1 : 0, b = x < w - 1 ? x + 1 : x, c = y ? y - 1 : 0, d = y < h - 1 ? y + 1 : y;
        gx[y * w + x] = (v[y * w + b] - v[y * w + a]) * .5f; gy[y * w + x] = (v[d * w + x] - v[c * w + x]) * .5f; }
}
