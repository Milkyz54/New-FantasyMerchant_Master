/* What grows on the ground of Plumhollow, behind hollow_meadow.py: where there is grass, and how the shade of houses and trees and the mist in the east
   lie over what was painted there. The layout and every distance are the ground's own (hollow_ground.c). */
#include "hollow_ground.c"

/* 0 nothing grows here, 1 meadow, 2 other dry ground that blades may hang over, 3 a bed among the tiles, 4 the same in the shade of its rim. */
void cover(const Map *m, unsigned char *out) {
    for (int j = 0; j < m->H; j++) for (int i = 0; i < m->W; i++) {
        unsigned char *o = out + j * m->W + i; float x = m->X0 + (i + .5f) / m->ppu, y = m->Y1 - (j + .5f) / m->ppu, r = river(m, x, y), w = wild(m, x, y), sd = minf(r, w), rq = ring(m, x, y), px = 1 / m->ppu; int stone = r <= w && (rq < 0 || built(x, y) < .5f), which; *o = 0;
        if (sd < 0 || (stone && sd < .20f)) continue;
        if (rq < 0) { if (planter(m, x, y) < -3.2f * px && street(m, x, y, &which) >= 0) *o = planter(m, x - 2 * px, y + 4 * px) > -3.2f * px ? 4 : 3; continue; }
        if (!stone && sd < .34f && noise(x * 3.1f, y * 3.1f, 78) > .40f) { *o = 2; continue; }
        float rub = (noise(x * 1.7f, y * 1.7f, 4) - .5f) * .10f, sq = hypotf((x - m->square[0]) / m->square[2], (y - m->square[1]) / m->square[3]) - 1, court = maxf(fabsf(x - m->court[0]) - m->court[2], fabsf(y - m->court[1]) - m->court[3]);
        if (sq < .035f || court < 0 || street(m, x, y, &which) + rub < 0) { *o = 2; continue; }
        if (maxf(fabsf(x - m->garden[0]) - m->garden[2], fabsf(y - m->garden[1]) - m->garden[3]) < 0) { float a = hypotf((x - m->garden[0] + 2.1f) / 1.5f, y - m->garden[1] - .4f), b = hypotf((x - m->garden[0] - 2.6f) / 1.3f, y - m->garden[1] + .8f); if (minf(a - 1.05f, b - .8f) < 0) *o = 1; continue; }
        if (hypotf((x - m->pagoda[0]) / 1.25f, y - m->pagoda[1]) - m->pagoda[2] < 0) { *o = 2; continue; }
        int bed = 0; for (int k = 0; k < m->beds; k++) { const Seg *b = m->bed + k; if (x >= b->x0 && x <= b->x1 && y >= b->y0 && y <= b->y1) bed = 1; }
        if (!bed) *o = 1;
    }
}

/* Lays shade and mist over the dots that were painted anew (touched), exactly as the ground itself has them. */
void dress(const Map *m, unsigned char *pic, const unsigned char *touched) {
    for (int j = 0; j < m->H; j++) for (int i = 0; i < m->W; i++) {
        if (!touched[j * m->W + i]) continue; unsigned char *p = pic + (j * m->W + i) * 3; float x = m->X0 + (i + .5f) / m->ppu, y = m->Y1 - (j + .5f) / m->ppu, shade = 0; Col c = {p[0], p[1], p[2]};
        for (int k = 0; k < m->houses; k++) { const House *h = m->house + k; float u = (x - h->x - .45f) / (h->w * .54f), v = (y - h->y + .10f) / 1.15f, g = u * u * u * u + v * v; if (g < 1) shade = maxf(shade, g < .62f ? .46f : .27f); }
        for (int k = 0; k < m->trees; k++) { const float *h = m->tree + k * 3; float u = (x - h[0] - h[2] * .16f) / h[2], v = (y - h[1] + h[2] * .06f) / (h[2] * .42f), g = u * u + v * v; if (g < 1 && noise(x * 2.4f, y * 3.0f, 81) > .26f + g * .30f) shade = maxf(shade, .30f); }
        if (shade > 0) c = mix(c, hex(0x1c1a42), shade); if (x > m->mist) c = away(m, i, j, x, y, c);
        p[0] = (unsigned char)clampf(c.r, 0, 255); p[1] = (unsigned char)clampf(c.g, 0, 255); p[2] = (unsigned char)clampf(c.b, 0, 255);
    }
}
