/* The instruments of the game. Everything that is heard is made here out of plain waves, plucked strings and noise: nothing is recorded
   and nothing is taken from anywhere. chip.py hands over the notes and the shapes; this file only fills buffers with sound. */
#include <math.h>
#include <stdint.h>
#include <stdlib.h>
#include <string.h>

#ifdef _WIN32
#define API __declspec(dllexport)
#else
#define API
#endif

#define SR 44100.0
#define TAU 6.283185307179586476925
#define STEP 32                                     /* envelopes and tremors are worked out this often and drawn straight in between */

static double clamp(double x, double a, double b) { return x < a ? a : x > b ? b : x; }
static double hz(double midi) { return 440.0 * pow(2.0, (midi - 69.0) / 12.0); }

typedef struct { uint32_t s; } Dice;
static double roll(Dice *d) { d->s ^= d->s << 13; d->s ^= d->s >> 17; d->s ^= d->s << 5; return d->s * (2.0 / 4294967296.0) - 1.0; }
static Dice dice(uint32_t seed) { Dice d = { seed * 2654435761u + 0x9E3779B9u }; if (!d.s) d.s = 1; for (int i = 0; i < 4; i++) roll(&d); return d; }

/* ---- a filter that keeps its head when its corner is moved while it runs ------------------------------------------------------- */
typedef struct { double a, b; } Sieve;
typedef struct { double low, band, high; } Sieved;
static Sieved sift(Sieve *f, double x, double g, double k)
{
    double a1 = 1.0 / (1.0 + g * (g + k)), v3 = x - f->b, v1 = a1 * f->a + g * a1 * v3, v2 = f->b + g * v1;
    f->a = 2.0 * v1 - f->a; f->b = 2.0 * v2 - f->b;
    Sieved r = { v2, v1, x - k * v1 - v2 };
    return r;
}
static double corner(double f) { return tan(3.14159265358979 * clamp(f, 12.0, SR * .46) / SR); }

/* ---- waves without the hiss of folded overtones ------------------------------------------------------------------------------- */
static double soften(double t, double dt)
{
    if (t < dt) { t /= dt; return t + t - t * t - 1.0; }
    if (t > 1.0 - dt) { t = (t - 1.0) / dt; return t * t + t + t + 1.0; }
    return 0.0;
}
static double pulse(double p, double dt, double duty)
{
    double v = (p < duty ? 1.0 : -1.0) + soften(p, dt), q = p - duty;
    if (q < 0.0) q += 1.0;
    return v - soften(q, dt) - (2.0 * duty - 1.0);
}
static double saw(double p, double dt) { return 2.0 * p - 1.0 - soften(p, dt); }
static double tri(double p) { return p < .25 ? 4.0 * p : p < .75 ? 2.0 - 4.0 * p : 4.0 * p - 4.0; }

/* ---- notes -------------------------------------------------------------------------------------------------------------------- */
enum { WAVES, BELL, PLUCK, DRUM, SUNG };

typedef struct
{
    double start, length, pitch, from, glide, loud, pan;
    int32_t voice, seed;
} Note;

typedef struct
{
    double kind, sine, tri, pulse, saw, duty, sway, detune, sub, breath;         /* what it is made of; sway moves the duty */
    double attack, decay, sustain, release;
    double cut, open, shut, bite;                                                /* corner of the filter, how far it opens at first (in octaves), how fast it closes, how sharp */
    double tremor, depth, after;                                                 /* vibrato: how often, how many cents, how late */
    double ratio[4], part[4], fade[4];                                           /* bells and bars: overtones, how strong, how long they ring */
    double damp, bright;                                                         /* strings: how long they ring, how sharp the nail is */
    double steps, gain, hall, echo, wide;                                        /* steps: how coarse the wave is, as on a handheld */
} Patch;

typedef struct { float *l, *r, *hl, *hr, *el, *er; int n; } Desk;

static void drop(Desk *d, int i, double l, double r, const Patch *p)
{
    if (i < 0 || i >= d->n) return;
    d->l[i] += (float)l; d->r[i] += (float)r;
    d->hl[i] += (float)(l * p->hall); d->hr[i] += (float)(r * p->hall);
    d->el[i] += (float)(l * p->echo); d->er[i] += (float)(r * p->echo);
}

static double coarse(double x, double steps) { return steps > 0.0 ? floor(x * steps + .5) / steps : x; }

static double shape_env(const Patch *p, double t, double length, double *let)
{
    double e;
    if (t < p->attack) e = p->attack > 0.0 ? sin(t / p->attack * 1.5707963) : 1.0;
    else e = p->sustain + (1.0 - p->sustain) * exp(-(t - p->attack) / fmax(.001, p->decay));
    if (t > length)
    {
        if (*let < 0.0) *let = e;
        e = *let * exp(-(t - length) / fmax(.001, p->release * .4));
    }
    return e;
}

static void waves(const Note *n, const Patch *p, Desk *d)
{
    int first = (int)(n->start * SR), count = (int)((n->length + p->release * 2.4 + .01) * SR), sung = (int)p->kind == SUNG;
    Dice rng = dice((uint32_t)n->seed);
    double phase[3] = { .5 + .5 * roll(&rng), .5 + .5 * roll(&rng), .5 + .5 * roll(&rng) }, low = .5 + .5 * roll(&rng), let = -1.0;
    if (p->detune <= 0.0) phase[0] = 0.0;
    Sieve fl = { 0 }, fr = { 0 }, air = { 0 }, mouth[6] = { { 0 } };
    double env = 0.0, envto = 0.0, g = corner(p->cut), gto = g, f = 0.0, fto = 0.0, duty = p->duty, dutyto = p->duty;
    double panl = cos((n->pan + 1.0) * .7853981634), panr = sin((n->pan + 1.0) * .7853981634), wide = p->wide;
    double k = 1.0 / fmax(.5, p->bite), shift = roll(&rng) * 3.14;
    for (int i = 0; i < count; i++)
    {
        if (i % STEP == 0)
        {
            double t = (i + STEP) / SR, cents = 0.0, pitch = n->pitch;
            env = i ? envto : 0.0; g = gto; f = i ? fto : 0.0; duty = dutyto;
            envto = shape_env(p, t, n->length, &let);
            if (n->glide > 0.0 && t < n->glide) pitch = n->from + (n->pitch - n->from) * sin(t / n->glide * 1.5707963);
            if (p->depth > 0.0 && t > p->after) cents = p->depth * clamp((t - p->after) / .35, 0.0, 1.0) * sin(TAU * p->tremor * t + shift);
            fto = hz(pitch + cents / 100.0) / SR;
            if (!i) f = hz(n->glide > 0.0 ? n->from : pitch) / SR;
            double wideopen = p->cut * pow(2.0, p->open * exp(-t / fmax(.005, p->shut)) + (n->pitch - 64.0) / 12.0 * .35);
            gto = corner(wideopen * (.75 + .25 * n->loud));
            if (!i) g = gto;
            dutyto = clamp(p->duty + p->sway * sin(TAU * .31 * (n->start + t)), .08, .92);
        }
        double u = (double)(i % STEP) / STEP, e = env + (envto - env) * u, dt = f + (fto - f) * u, gg = g + (gto - g) * u, dy = duty + (dutyto - duty) * u;
        double l = 0.0, r = 0.0;
        int twins = p->detune > 0.0 ? (p->saw > 0.0 ? 3 : 2) : 1;
        for (int j = 0; j < twins; j++)
        {
            double off = twins == 1 ? 0.0 : twins == 2 ? (j ? 1.0 : -1.0) : j - 1.0, step = dt * (1.0 + off * p->detune * .000577789), v = 0.0;
            double q = phase[j];
            if (p->sine > 0.0) v += p->sine * sin(TAU * q);
            if (p->tri > 0.0) v += p->tri * coarse(tri(q), p->steps);
            if (p->pulse > 0.0) v += p->pulse * .7 * pulse(q, step, dy);
            if (p->saw > 0.0) v += p->saw * .6 * saw(q, step);
            phase[j] = q + step; if (phase[j] >= 1.0) phase[j] -= 1.0;
            double lean = off * wide;
            l += v * (1.0 - lean) / twins; r += v * (1.0 + lean) / twins;
        }
        if (p->sub > 0.0) { double v = p->sub * sin(TAU * low); low += dt * .5; if (low >= 1.0) low -= 1.0; l += v; r += v; }
        if (p->breath > 0.0) { double v = sift(&air, roll(&rng), corner(dt * SR * 2.0), .5).band * p->breath; l += v; r += v; }
        if (sung)
        {   /* a throat: three places where the sound gathers */
            static const double where[3] = { 620.0, 1080.0, 2500.0 }, strong[3] = { 1.0, .55, .16 };
            double sl = 0.0, sr = 0.0;
            for (int j = 0; j < 3; j++) { double c = corner(where[j]); sl += sift(&mouth[j], l, c, .16).band * strong[j] * .5; sr += sift(&mouth[j + 3], r, c, .16).band * strong[j] * .5; }
            l = sl; r = sr;
        }
        l = sift(&fl, l, gg, k).low; r = sift(&fr, r, gg, k).low;
        double a = e * n->loud * p->gain;
        drop(d, first + i, l * a * panl * 1.41421356, r * a * panr * 1.41421356, p);
    }
}

static void bell(const Note *n, const Patch *p, Desk *d)
{
    double longest = 0.0, f = hz(n->pitch);
    for (int j = 0; j < 4; j++) if (p->part[j] > 0.0) longest = fmax(longest, p->fade[j]);
    double key = pow(2.0, (72.0 - n->pitch) / 24.0);                             /* low bars ring longer than high ones */
    int first = (int)(n->start * SR), count = (int)(longest * key * 5.0 * SR);
    double panl = cos((n->pan + 1.0) * .7853981634) * 1.41421356, panr = sin((n->pan + 1.0) * .7853981634) * 1.41421356, ph[4] = { 0 };
    Dice rng = dice((uint32_t)n->seed); Sieve s = { 0 };
    double knock = corner(fmin(6000.0, f * 5.0));
    for (int i = 0; i < count; i++)
    {
        double t = i / SR, v = 0.0, on = clamp(t / fmax(.0005, p->attack), 0.0, 1.0);
        for (int j = 0; j < 4; j++)
        {
            if (p->part[j] <= 0.0 || f * p->ratio[j] > SR * .42) continue;
            v += p->part[j] * (j ? .6 + .4 * n->loud : 1.0) * sin(TAU * ph[j]) * exp(-t / (p->fade[j] * key));
            ph[j] += f * p->ratio[j] / SR; if (ph[j] >= 1.0) ph[j] -= 1.0;
        }
        if (p->breath > 0.0 && t < .03) v += sift(&s, roll(&rng), knock, 1.2).band * p->breath * exp(-t / .006);
        double let = t > n->length + 1.2 ? exp(-(t - n->length - 1.2) / .25) : 1.0;
        if (p->release < 1.0 && t > n->length) let = exp(-(t - n->length) / fmax(.01, p->release * .4));
        v *= on * let * n->loud * p->gain;
        drop(d, first + i, v * panl, v * panr, p);
    }
}

static void pluck(const Note *n, const Patch *p, Desk *d)
{
    double f = hz(n->pitch), period = SR / f;
    int size = (int)period + 4, first = (int)(n->start * SR), count = (int)((p->release < 1.0 ? n->length + p->release : p->damp * 2.2) * SR);
    float *line = (float *)calloc((size_t)size, sizeof(float));
    Dice rng = dice((uint32_t)n->seed); Sieve s = { 0 }, body = { 0 }, out = { 0 };
    double c = corner(fmin(9000.0, f * (2.0 + 10.0 * p->bright * (.5 + .5 * n->loud)))), sum = 0.0;
    int wave = (int)period;
    for (int i = 0; i < wave; i++) { double at = (double)i / wave, v = roll(&rng) * .55 + (at < .22 ? at / .22 : 1.0 - (at - .22) / .78) * 1.1 - .55; line[i] = (float)sift(&s, v, c, 1.3).low; sum += line[i]; }
    for (int i = 0; i < wave; i++) line[i] -= (float)(sum / wave);
    double fade = pow(.001, 1.0 / (f * fmax(.05, p->damp * pow(2.0, (60.0 - n->pitch) / 30.0)))), hold = 0.5 * (1.0 - .72 * p->bright), last = 0.0, lag = period - hold;   /* the averaging below holds the wave back a little */
    int put = wave % size, whole = (int)lag; double part = lag - whole;
    double panl = cos((n->pan + 1.0) * .7853981634) * 1.41421356, panr = sin((n->pan + 1.0) * .7853981634) * 1.41421356, wood = corner(210.0), roof = corner(p->cut);
    for (int i = 0; i < count; i++)
    {
        double t = i / SR, v;
        if (i < wave) v = line[i];
        else
        {
            int a = put - whole, b; while (a < 0) a += size; b = a - 1; if (b < 0) b += size;
            double got = line[a] * (1.0 - part) + line[b] * part;
            v = (got * (1.0 - hold) + last * hold) * fade; last = got;
            line[put] = (float)v; put = (put + 1) % size;
        }
        double w = v + sift(&body, v, wood, .7).band * .35;
        w = sift(&out, w, roof, 1.2).low;
        double on = clamp(t / .0015, 0.0, 1.0), let = p->release < 1.0 && t > n->length ? exp(-(t - n->length) / (p->release * .3)) : 1.0, a = on * let * n->loud * p->gain;
        drop(d, first + i, w * a * panl, w * a * panr, p);
    }
    free(line);
}

/* pitch chooses the drum */
static void drum(const Note *n, const Patch *p, Desk *d)
{
    int first = (int)(n->start * SR), kind = (int)n->pitch;
    Dice rng = dice((uint32_t)n->seed); Sieve a = { 0 }, b = { 0 };
    double panl = cos((n->pan + 1.0) * .7853981634) * 1.41421356, panr = sin((n->pan + 1.0) * .7853981634) * 1.41421356, ph = 0.0, ph2 = 0.0, ph3 = 0.0;
    static const double lasts[] = { .34, .22, .07, .30, .13, .10, .75, .34, 1.9, 1.5, .20, .55, .16, 2.6 };
    int count = (int)(lasts[kind] * SR);
    for (int i = 0; i < count; i++)
    {
        double t = i / SR, v = 0.0, w = roll(&rng);
        switch (kind)
        {
            case 0: ph += (46.0 + 74.0 * exp(-t / .028)) / SR; v = sin(TAU * ph) * exp(-t / .085) + sift(&a, w, corner(1500.0), 1.4).low * .16 * exp(-t / .006); break;                      /* soft kick */
            case 1: ph += 186.0 / SR; v = sift(&a, w, corner(1900.0), .9).band * .8 * exp(-t / .055) + sin(TAU * ph) * .34 * exp(-t / .035); break;                                         /* snare with brushes */
            case 2: v = sift(&a, w, corner(7600.0), 1.0).high * .5 * exp(-t / .014); break;                                                                                                 /* closed hat */
            case 3: v = sift(&a, w, corner(7000.0), 1.0).high * .42 * exp(-t / .085); break;                                                                                                /* open hat */
            case 4: v = sift(&a, w, corner(5200.0), .8).band * .7 * (t < .028 ? t / .028 : exp(-(t - .028) / .024)); break;                                                                 /* shaker */
            case 5: ph += 1180.0 / SR; ph2 += 1910.0 / SR; v = (sin(TAU * ph) + .45 * sin(TAU * ph2)) * .6 * exp(-t / .017); break;                                                         /* wood block */
            case 6: ph += (62.0 + 40.0 * exp(-t / .045)) / SR; v = sin(TAU * ph) * exp(-t / .19) + sift(&a, w, corner(420.0), 1.0).low * .5 * exp(-t / .05); break;                          /* big skin drum */
            case 7: ph += (196.0 + 60.0 * exp(-t / .02)) / SR; v = sin(TAU * ph) * .8 * exp(-t / .075) + sift(&a, w, corner(900.0), .8).band * .16 * exp(-t / .015); break;                  /* hand drum, high */
            case 8: v = sift(&a, w, corner(5200.0), .9).high * .36 * (t < .9 ? pow(t / .9, 2.2) : exp(-(t - .9) / .30)); break;                                                             /* cymbal that swells */
            case 9: ph += 4186.0 / SR; ph2 += 6271.0 / SR; ph3 += 9400.0 / SR; v = (sin(TAU * ph) * .5 + sin(TAU * ph2) * .3 + sin(TAU * ph3) * .12) * .5 * exp(-t / .38); break;            /* little triangle */
            case 10: v = (sift(&a, w, corner(8200.0), 2.2).band * .5 + sift(&b, w, corner(5600.0), 2.0).band * .25) * exp(-t / .05); break;                                                 /* bells on a ring */
            case 11: ph += (118.0 + 44.0 * exp(-t / .03)) / SR; v = sin(TAU * ph) * .9 * exp(-t / .12) + sift(&a, w, corner(700.0), .9).low * .18 * exp(-t / .02); break;                    /* hand drum, low */
            case 12: v = sift(&a, w, corner(1300.0), .55).band * .9 * (exp(-t / .03) + .5 * (t > .011 ? exp(-(t - .011) / .02) : 0.0)); break;                                                /* clap */
            case 13: v = sift(&a, w, corner(4300.0), .8).high * .30 * exp(-t / .62) + sift(&b, w, corner(2600.0), .7).band * .10 * exp(-t / .22); break;                                     /* cymbal, struck softly */
        }
        double on = clamp(t / .0008, 0.0, 1.0), off = clamp((lasts[kind] - t) / .02, 0.0, 1.0), g = on * off * n->loud * p->gain;
        drop(d, first + i, v * g * panl, v * g * panr, p);
    }
}

API void play(const Note *notes, int count, const Patch *patches, float *l, float *r, float *hl, float *hr, float *el, float *er, int n)
{
    Desk d = { l, r, hl, hr, el, er, n };
    for (int i = 0; i < count; i++)
    {
        const Patch *p = &patches[notes[i].voice];
        switch ((int)p->kind)
        {
            case BELL: bell(&notes[i], p, &d); break;
            case PLUCK: pluck(&notes[i], p, &d); break;
            case DRUM: drum(&notes[i], p, &d); break;
            default: waves(&notes[i], p, &d);
        }
    }
}

/* ---- rooms ---------------------------------------------------------------------------------------------------------------------- */
#define LINES 8
/* What goes in comes back from the walls of a room and is added to l and r. */
API void hall(const float *inl, const float *inr, float *l, float *r, int n, double seconds, double size, double dull, double wet)
{
    static const int base[LINES] = { 1327, 1559, 1789, 2017, 2251, 2503, 2753, 3001 };
    float *line[LINES]; int len[LINES], at[LINES] = { 0 }; double fade[LINES], low[LINES] = { 0 };
    int pre = (int)(.012 * SR * size), pat = 0; float *wait = (float *)calloc((size_t)(pre + 1) * 2, sizeof(float));
    double c = 1.0 - exp(-TAU * dull / SR), hp[2] = { 0 }, hpc = 1.0 - exp(-TAU * 160.0 / SR);
    for (int j = 0; j < LINES; j++)
    {
        len[j] = (int)(base[j] * size); if (len[j] < 32) len[j] = 32;
        line[j] = (float *)calloc((size_t)len[j], sizeof(float));
        fade[j] = pow(.001, len[j] / (seconds * SR));
    }
    float *pass[4]; int passlen[4] = { 229, 337, 113, 521 }, passat[4] = { 0 };
    for (int j = 0; j < 4; j++) pass[j] = (float *)calloc((size_t)passlen[j], sizeof(float));
    for (int i = 0; i < n; i++)
    {
        double x[2] = { wait[pat * 2], wait[pat * 2 + 1] };
        wait[pat * 2] = inl[i]; wait[pat * 2 + 1] = inr[i]; pat = (pat + 1) % (pre + 1);
        for (int j = 0; j < 4; j++)
        {   /* first it is scattered */
            int s = j & 1; double was = pass[j][passat[j]], v = x[s] - was * .6;
            pass[j][passat[j]] = (float)v; passat[j] = (passat[j] + 1) % passlen[j]; x[s] = was + v * .6;
        }
        for (int s = 0; s < 2; s++) { hp[s] += (x[s] - hp[s]) * hpc; x[s] -= hp[s]; }
        double v[LINES], sum = 0.0, ol = 0.0, or = 0.0;
        for (int j = 0; j < LINES; j++) { double got = line[j][at[j]]; low[j] += (got - low[j]) * c; v[j] = low[j] * fade[j]; sum += v[j]; if (j & 1) or += (j & 2 ? -got : got); else ol += (j & 2 ? -got : got); }
        sum *= 2.0 / LINES;
        for (int j = 0; j < LINES; j++) { line[j][at[j]] = (float)(v[j] - sum + (j & 1 ? x[1] : x[0]) * .5 + 1e-20); at[j] = (at[j] + 1) % len[j]; }
        l[i] += (float)(ol * wet); r[i] += (float)(or * wet);
    }
    for (int j = 0; j < LINES; j++) free(line[j]);
    for (int j = 0; j < 4; j++) free(pass[j]);
    free(wait);
}

/* An echo that walks from one ear to the other. */
API void echo(const float *inl, const float *inr, float *l, float *r, int n, double seconds, double back, double dull, double wet)
{
    int len = (int)(seconds * SR), at = 0; if (len < 8) return;
    float *a = (float *)calloc((size_t)len, sizeof(float)), *b = (float *)calloc((size_t)len, sizeof(float));
    double c = 1.0 - exp(-TAU * dull / SR), la = 0.0, lb = 0.0;
    for (int i = 0; i < n; i++)
    {
        double ga = a[at], gb = b[at];
        la += (ga - la) * c; lb += (gb - lb) * c;
        a[at] = (float)((inl[i] + inr[i]) * .5 + lb * back); b[at] = (float)(la * back);
        at = (at + 1) % len;
        l[i] += (float)(la * wet); r[i] += (float)(lb * wet);
    }
    free(a); free(b);
}

/* ---- shapes for noises ----------------------------------------------------------------------------------------------------------- */
/* A line through points: time, value, time, value ... Values above nothing are followed evenly to the ear (as pitch and loudness are) if `even`. */
typedef struct { const double *p; int n, at; } Line;
static double along(Line *l, double t, int even)
{
    if (l->n <= 1) return l->n ? l->p[1] : 0.0;
    while (l->at < l->n - 2 && t >= l->p[l->at * 2 + 2]) l->at++;
    const double *q = l->p + l->at * 2; double u = q[2] > q[0] ? clamp((t - q[0]) / (q[2] - q[0]), 0.0, 1.0) : 1.0;
    if (even && q[1] > 0.0 && q[3] > 0.0) return q[1] * pow(q[3] / q[1], u);
    return q[1] + (q[3] - q[1]) * u;
}

/* wave: 0 sine 1 triangle 2 pulse 3 saw 4 coarse triangle of a handheld */
API void tone(float *o, int n, int wave, const double *f, int nf, const double *a, int na, double duty, double wobble, double often, double phase)
{
    Line lf = { f, nf, 0 }, la = { a, na, 0 }; double p = phase, fa = along(&lf, 0, 1), aa = along(&la, 0, 0), fb = fa, ab = aa;
    for (int i = 0; i < n; i++)
    {
        int k = i % STEP;
        if (!k) { double t = (i + STEP) / SR; fa = fb; aa = ab; fb = along(&lf, t, 1) * pow(2.0, wobble / 1200.0 * sin(TAU * often * t)); ab = along(&la, t, 0); if (!i) fa = fb; }
        double u = (double)k / STEP, dt = clamp((fa + (fb - fa) * u) / SR, 0.0, .45), v;
        switch (wave) { case 0: v = sin(TAU * p); break; case 1: v = tri(p); break; case 2: v = pulse(p, dt, duty) * .7; break; case 3: v = saw(p, dt) * .7; break; default: v = floor(tri(p) * 7.5 + .5) / 7.5; }
        o[i] += (float)(v * (aa + (ab - aa) * u));
        p += dt; if (p >= 1.0) p -= 1.0;
    }
}

/* colour: 0 white 1 pink 2 brown, 3 the rattle of a handheld whose steps come `clock` times a second */
API void hiss(float *o, int n, int colour, const double *a, int na, const double *clock, int nc, int seed)
{
    Line la = { a, na, 0 }, lc = { clock, nc, 0 }; Dice d = dice((uint32_t)seed); double aa = along(&la, 0, 0), ab = aa, b0 = 0, b1 = 0, b2 = 0, run = 0, hold = 0, c = nc ? along(&lc, 0, 1) : 0; uint32_t reg = 0x7fff;
    for (int i = 0; i < n; i++)
    {
        int k = i % STEP;
        if (!k) { double t = (i + STEP) / SR; aa = ab; ab = along(&la, t, 0); if (nc) c = along(&lc, t, 1); }
        double w = roll(&d), v = w;
        if (colour == 1) { b0 = .99765 * b0 + w * .0990460; b1 = .96300 * b1 + w * .2965164; b2 = .57000 * b2 + w * 1.0526913; v = (b0 + b1 + b2 + w * .1848) * .22; }
        else if (colour == 2) { b0 = (b0 + .02 * w) / 1.02; v = b0 * 3.5; }
        else if (colour == 3) { run += c / SR; while (run >= 1.0) { run -= 1.0; uint32_t bit = (reg ^ (reg >> 1)) & 1u; reg = (reg >> 1) | (bit << 14); hold = reg & 1u ? 1.0 : -1.0; } v = hold * .7; }
        o[i] += (float)(v * (aa + (ab - aa) * k / STEP));
    }
}

/* kind: 0 low 1 band 2 high 3 notch */
API void sieve(float *o, int n, int kind, const double *f, int nf, double q)
{
    Line lf = { f, nf, 0 }; Sieve s = { 0 }; double g = corner(along(&lf, 0, 1)), h = g, k = 1.0 / fmax(.3, q);
    for (int i = 0; i < n; i++)
    {
        int m = i % STEP;
        if (!m) { g = h; h = corner(along(&lf, (i + STEP) / SR, 1)); }
        Sieved v = sift(&s, o[i], g + (h - g) * m / STEP, k);
        o[i] = (float)(kind == 0 ? v.low : kind == 1 ? v.band * k : kind == 2 ? v.high : v.low + v.high);
    }
}

API void swell(float *o, int n, const double *a, int na) { Line la = { a, na, 0 }; for (int i = 0; i < n; i++) o[i] *= (float)along(&la, i / SR, 0); }
API void press(float *o, int n, double drive) { double k = 1.0 / tanh(fmax(.01, drive)); for (int i = 0; i < n; i++) o[i] = (float)(tanh(o[i] * drive) * k); }
API void ring(float *o, int n, const double *f, int nf, double deep) { Line lf = { f, nf, 0 }; double p = 0.0; for (int i = 0; i < n; i++) { p += along(&lf, i / SR, 1) / SR; o[i] *= (float)(1.0 - deep + deep * sin(TAU * p)); } }
API void crush(float *o, int n, double rate, double steps) { double run = 1.0, hold = 0.0; for (int i = 0; i < n; i++) { run += rate / SR; if (run >= 1.0) { run -= floor(run); hold = floor(o[i] * steps + .5) / steps; } o[i] = (float)hold; } }

/* A string or a bar that is struck once, for noises. */
API void strum(float *o, int n, double f, double seconds, double bright, double loud, int seed)
{
    Patch p; memset(&p, 0, sizeof p); p.kind = PLUCK; p.damp = seconds; p.bright = bright; p.cut = 9000.0; p.gain = 1.0; p.release = 9.0;
    float *waste = (float *)calloc((size_t)n * 5, sizeof(float));
    Desk d = { o, waste, waste + n, waste + 2 * (size_t)n, waste + 3 * (size_t)n, waste + 4 * (size_t)n, n }; Note m = { 0, n / SR, 69.0 + 12.0 * log2(f / 440.0), 0, 0, loud, 0, 0, seed };
    pluck(&m, &p, &d);
    free(waste);
}

/* ---- the last hand --------------------------------------------------------------------------------------------------------------- */
API void finish(float *l, float *r, int n, double floorhz, double roofhz, double gain, double most)
{
    Sieve a = { 0 }, b = { 0 }, c = { 0 }, d = { 0 }; double lo = corner(floorhz), hi = corner(roofhz);
    for (int i = 0; i < n; i++)
    {
        double x = sift(&a, l[i], lo, 1.41421356).high, y = sift(&b, r[i], lo, 1.41421356).high;
        x = sift(&c, x, hi, 1.41421356).low * gain; y = sift(&d, y, hi, 1.41421356).low * gain;
        double knee = most * .7;                                                 /* peaks are bent, never cut */
        if (fabs(x) > knee) x = (x > 0 ? 1 : -1) * (knee + (most - knee) * tanh((fabs(x) - knee) / (most - knee)));
        if (fabs(y) > knee) y = (y > 0 ? 1 : -1) * (knee + (most - knee) * tanh((fabs(y) - knee) / (most - knee)));
        l[i] = (float)x; r[i] = (float)y;
    }
}

/* Lifts (or lowers) everything above f, or below it, gently: a door that is opened a little. */
API void shelf(float *o, int n, double f, double db, int above)
{
    double c = 1.0 - exp(-TAU * f / SR), g = pow(10.0, db / 20.0), low = 0.0;
    for (int i = 0; i < n; i++) { low += (o[i] - low) * c; o[i] = (float)(above ? low + (o[i] - low) * g : low * g + (o[i] - low)); }
}

API double peak(const float *l, int n) { double m = 0.0; for (int i = 0; i < n; i++) if (fabs(l[i]) > m) m = fabs(l[i]); return m; }

/* Loudness as an ear has it (ITU-R BS.1770): the head brightens it, quiet stretches do not count. In LUFS. */
API double loudness(const float *l, const float *r, int n)
{
    double k = tan(3.14159265358979 * 1681.974450955533 / SR), vh = pow(10.0, 3.999843853973347 / 20.0), vb = pow(vh, .4996667741545416), q = .7071752369554196, a0 = 1.0 + k / q + k * k;
    double b0 = (vh + vb * k / q + k * k) / a0, b1 = 2.0 * (k * k - vh) / a0, b2 = (vh - vb * k / q + k * k) / a0, a1 = 2.0 * (k * k - 1.0) / a0, a2 = (1.0 - k / q + k * k) / a0;
    double k2 = tan(3.14159265358979 * 38.13547087602444 / SR), q2 = .5003270373238773, d0 = 1.0 + k2 / q2 + k2 * k2, d1 = 2.0 * (k2 * k2 - 1.0) / d0, d2 = (1.0 - k2 / q2 + k2 * k2) / d0;
    int block = (int)(.4 * SR), hop = block / 4, many = n > block ? (n - block) / hop + 1 : 1; double *z = (double *)calloc((size_t)many, sizeof(double)), *run = (double *)calloc((size_t)n + 1, sizeof(double));
    for (int c = 0; c < 2; c++)
    {
        const float *x = c ? r : l; double x1 = 0, x2 = 0, y1 = 0, y2 = 0, u1 = 0, u2 = 0, w1 = 0, w2 = 0, sum = 0.0;
        for (int i = 0; i < n; i++)
        {
            double y = b0 * x[i] + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x[i]; y2 = y1; y1 = y;
            double w = y - 2.0 * u1 + u2 - d1 * w1 - d2 * w2; u2 = u1; u1 = y; w2 = w1; w1 = w;
            sum += w * w; run[i + 1] += sum;
        }
    }
    for (int j = 0; j < many; j++) { int a = j * hop, b = a + block > n ? n : a + block; z[j] = (run[b] - run[a]) / (b - a > 0 ? b - a : 1); }
    double sum = 0.0; int got = 0;
    for (int j = 0; j < many; j++) if (z[j] > 1.1724653e-7) { sum += z[j]; got++; }          /* -70 LUFS */
    double gate = got ? sum / got * .1 : 0.0; sum = 0.0; got = 0;
    for (int j = 0; j < many; j++) if (z[j] > 1.1724653e-7 && z[j] > gate) { sum += z[j]; got++; }
    free(z); free(run);
    return got ? -.691 + 10.0 * log10(sum / got) : -99.0;
}

/* ---- to look at what cannot be heard here ------------------------------------------------------------------------------------------ */
static void fft(double *re, double *im, int n)
{
    for (int i = 1, j = 0; i < n; i++) { int bit = n >> 1; for (; j & bit; bit >>= 1) j ^= bit; j ^= bit; if (i < j) { double t = re[i]; re[i] = re[j]; re[j] = t; t = im[i]; im[i] = im[j]; im[j] = t; } }
    for (int len = 2; len <= n; len <<= 1)
    {
        double a = -TAU / len, wr = cos(a), wi = sin(a);
        for (int i = 0; i < n; i += len)
        {
            double cr = 1.0, ci = 0.0;
            for (int j = 0; j < len / 2; j++)
            {
                int p = i + j, q = p + len / 2; double tr = re[q] * cr - im[q] * ci, ti = re[q] * ci + im[q] * cr;
                re[q] = re[p] - tr; im[q] = im[p] - ti; re[p] += tr; im[p] += ti;
                double t = cr * wr - ci * wi; ci = cr * wi + ci * wr; cr = t;
            }
        }
    }
}

/* wide pictures of `high` rows, evenly spaced in octaves from `from` to `to` hertz; decibels into out[column * high + row] */
API void look(const float *x, int n, int size, int wide, int high, double from, double to, float *out)
{
    double *re = (double *)malloc(sizeof(double) * (size_t)size), *im = (double *)malloc(sizeof(double) * (size_t)size);
    for (int c = 0; c < wide; c++)
    {
        int64_t mid = (int64_t)n * (2 * c + 1) / (2 * wide), a = mid - size / 2;
        for (int i = 0; i < size; i++) { int64_t j = a + i; re[i] = (j >= 0 && j < n ? x[j] : 0.0) * (.5 - .5 * cos(TAU * i / size)); im[i] = 0.0; }
        fft(re, im, size);
        for (int h = 0; h < high; h++)
        {
            double f0 = from * pow(to / from, (double)h / high), f1 = from * pow(to / from, (double)(h + 1) / high), best = 0.0; int b0 = (int)(f0 * size / SR), b1 = (int)(f1 * size / SR); if (b1 <= b0) b1 = b0 + 1;
            for (int b = b0; b < b1 && b < size / 2; b++) { double m = re[b] * re[b] + im[b] * im[b]; if (m > best) best = m; }
            out[c * high + h] = (float)(10.0 * log10(best / ((double)size * size / 16.0) + 1e-14));
        }
    }
    free(re); free(im);
}

/* The middle of the spectrum in hertz: how bright it is on the whole. */
API double bright(const float *x, int n)
{
    int size = 4096; double *re = (double *)malloc(sizeof(double) * size), *im = (double *)malloc(sizeof(double) * size), up = 0.0, all = 0.0;
    for (int a = 0; a + size <= n; a += size * 2)
    {
        for (int i = 0; i < size; i++) { re[i] = x[a + i] * (.5 - .5 * cos(TAU * i / size)); im[i] = 0.0; }
        fft(re, im, size);
        for (int b = 1; b < size / 2; b++) { double m = sqrt(re[b] * re[b] + im[b] * im[b]); up += m * b * SR / size; all += m; }
    }
    free(re); free(im);
    return all > 0.0 ? up / all : 0.0;
}

/* How much there is in each of ten octaves, from 22-44 Hz up to 11-22 kHz, in decibels. */
API void octaves(const float *x, int n, double *out)
{
    int size = 8192; double *re = (double *)malloc(sizeof(double) * size), *im = (double *)malloc(sizeof(double) * size), sum[10] = { 0 }; int many = 0;
    for (int a = 0; a + size <= n; a += size * 2, many++)
    {
        for (int i = 0; i < size; i++) { re[i] = x[a + i] * (.5 - .5 * cos(TAU * i / size)); im[i] = 0.0; }
        fft(re, im, size);
        for (int b = 1; b < size / 2; b++) { int o = (int)floor(log2(b * SR / size / 22.0)); if (o >= 0 && o < 10) sum[o] += re[b] * re[b] + im[b] * im[b]; }
    }
    for (int o = 0; o < 10; o++) out[o] = 10.0 * log10(sum[o] / fmax(1.0, many) / ((double)size * size) + 1e-14);
    free(re); free(im);
}

/* Every second sample, after all that would fold back has been taken out: the short noises need no more than 22050 a second. */
API void halve(const float *in, int n, float *out)
{
    enum { WING = 48 }; double h[2 * WING + 1], sum = 0.0;
    for (int i = -WING; i <= WING; i++)
    {
        double x = i * .4354, w = .42 + .5 * cos(3.14159265358979 * i / WING) + .08 * cos(TAU * i / WING);      /* 9600 of 22050 */
        h[i + WING] = (i ? sin(3.14159265358979 * x) / (3.14159265358979 * x) : 1.0) * w; sum += h[i + WING];
    }
    for (int k = 0; k < n / 2; k++) { double y = 0.0; for (int i = -WING; i <= WING; i++) { int j = 2 * k + i; if (j >= 0 && j < n) y += in[j] * h[i + WING]; } out[k] = (float)(y / sum); }
}
