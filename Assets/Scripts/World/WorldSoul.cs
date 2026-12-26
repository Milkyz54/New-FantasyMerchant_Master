using System;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The white soul that leaves a fallen body. A monster's body and soul stay for three seconds and fade together; a hero's soul
    /// floats over them until they are taken home. A boss's soul is seen off: it swells out of the body, drifts high over the roofs
    /// in a cloud of motes and thins away slowly. Only pictures: nothing here can be hit, walked into or counted.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldSoul : MonoBehaviour
    {
        public const float Linger = 3f;
        public const float FadeSeconds = 1f;
        private const float Reel = .14f;
        private const float RiseSeconds = 1.8f;
        private const float Height = 1.25f;

        /// <summary>How long a boss's soul is plain to see, and how long it then takes to vanish.</summary>
        public const float BossLinger = 3.5f, BossFadeSeconds = 4.5f;
        private const float BossRiseSeconds = 7.5f, BossHeight = 4.2f;
        private const int Motes = 14;

        private SpriteRenderer body, soul;
        private Sprite[] wisps;
        private Sprite down;
        private Func<bool> held;
        private Vector3 rest;
        private float age, leaving;
        private bool great;
        private SpriteRenderer[] motes = Array.Empty<SpriteRenderer>();
        private Sprite[] sparks;

        public SpriteRenderer Soul => soul;
        public SpriteRenderer Body => body;

        /// <summary>Leaves the picture of a defeated monster lying where it stood. Call it just before the monster is destroyed.</summary>
        public static WorldSoul Leave(GameObject fallen)
        {
            WorldArtSkin skin = WorldArtSkin.Of(fallen);
            if (!Application.isPlaying || !skin || !WorldArt.Has(skin.Id + "_down")) return null;
            var remains = new GameObject("Remains").AddComponent<WorldSoul>();
            remains.transform.position = skin.transform.position;
            remains.body = Picture(remains.transform, "Body", skin.Picture, WorldArt.Standing);
            remains.body.sprite = WorldArt.Get(skin.Id + "_hurt");
            remains.down = WorldArt.Get(skin.Id + "_down");
            remains.Rise(skin);
            Sounds.SoundDeeds.Beaten(skin.Id, remains.transform.position);
            return remains;
        }

        /// <summary>The soul of a hero, over the body, for as long as the hero lies there.</summary>
        public static WorldSoul Above(WorldArtSkin hero, Func<bool> held)
        {
            if (!Application.isPlaying || !hero || !WorldArt.Has(hero.Id + "_soul")) return null;
            var ghost = new GameObject("HeroSoul").AddComponent<WorldSoul>();
            ghost.transform.position = hero.transform.position;
            ghost.held = held;
            ghost.Rise(hero);
            return ghost;
        }

        private void Rise(WorldArtSkin skin)
        {
            soul = Picture(transform, "Soul", skin.Picture, WorldArt.Standing + 6);
            wisps = WorldArt.Frames(skin.Id + "_soul");
            soul.sprite = wisps.Length > 0 ? wisps[0] : null;
            soul.color = new Color(1f, 1f, 1f, 0f);
            WorldGlow.On(soul, skin.Id + "_soul");
            great = held == null && skin.Id.StartsWith("boss_", StringComparison.Ordinal);
            sparks = great ? WorldArt.Frames("soul_mote") : null;
            if (sparks == null || sparks.Length == 0) return;
            motes = new SpriteRenderer[Motes];
            for (int i = 0; i < Motes; i++)
            {
                motes[i] = Picture(transform, "Mote", skin.Picture, WorldArt.Standing + 7);
                motes[i].enabled = false;
            }
        }

        private static SpriteRenderer Picture(Transform parent, string objectName, SpriteRenderer like, int order)
        {
            var sr = new GameObject(objectName).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(parent, false);
            sr.flipX = like.flipX;
            sr.sortingLayerID = like.sortingLayerID;
            sr.sortingOrder = order;
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            return sr;
        }

        private void Update()
        {
            age += Time.deltaTime;
            if (great)
            {
                SeeOff();
                return;
            }
            if (body && age >= Reel)
            {
                body.sprite = down;
                // The body lands with one small bounce.
                float fall = Mathf.Clamp01((age - Reel) / .22f);
                body.transform.localPosition = Vector3.up * (.22f * Mathf.Sin(fall * Mathf.PI) * (1f - fall));
            }
            bool stays = held != null ? held() : age < Linger;
            if (!stays) leaving += Time.deltaTime;
            float left = 1f - Mathf.Clamp01(leaving / (held != null ? .2f : FadeSeconds));
            float up = Mathf.Clamp01((age - Reel) / RiseSeconds);
            up = 1f - (1f - up) * (1f - up);
            soul.transform.localPosition = new Vector3(Mathf.Sin(age * 1.7f) * .12f, .35f + Height * up + Mathf.Sin(age * 2.3f) * .07f + (1f - left) * .5f, 0f);
            soul.color = new Color(1f, 1f, 1f, Mathf.Clamp01((age - Reel) / .5f) * .92f * left);
            if (wisps.Length > 1) soul.sprite = wisps[(int)(age * 4f) % wisps.Length];
            if (body) body.color = new Color(1f, 1f, 1f, left);
            if (left <= 0f) Destroy(gameObject);
        }

        private void SeeOff()
        {
            if (body && age >= Reel)
            {
                body.sprite = down;
                float fall = Mathf.Clamp01((age - Reel) / .3f);
                body.transform.localPosition = Vector3.up * (.3f * Mathf.Sin(fall * Mathf.PI) * (1f - fall));
                body.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((age - Linger) / FadeSeconds));
            }
            float since = Mathf.Max(0f, age - Reel - .35f);
            float left = 1f - Mathf.SmoothStep(0f, 1f, (since - BossLinger) / BossFadeSeconds);
            float up = Mathf.Clamp01(since / BossRiseSeconds);
            up = 1f - (1f - up) * (1f - up);
            soul.transform.localPosition = new Vector3(Mathf.Sin(since * 1.15f) * .38f * Mathf.Clamp01(since), .3f + BossHeight * up + Mathf.Sin(since * 2.1f) * .09f, 0f);
            soul.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(since * 1.15f + 1.2f) * 3.5f);
            soul.transform.localScale = Vector3.one * Mathf.Lerp(.55f, 1.12f, Mathf.SmoothStep(0f, 1f, since / 1.6f));
            soul.color = new Color(1f, 1f, 1f, Mathf.Clamp01(since / .6f) * .95f * left);
            if (wisps.Length > 1) soul.sprite = wisps[(int)(age * 3.4f) % wisps.Length];
            for (int i = 0; i < motes.Length; i++)
            {
                // Each mote leaves the body in its turn, circles the soul as it climbs and goes out.
                float t = Mathf.Repeat(since * .36f + i / (float)motes.Length, 1f), turn = i * 2.4f + since * .9f;
                bool on = since > .2f && t < Mathf.Clamp01(since * .5f);
                motes[i].enabled = on;
                if (!on) continue;
                motes[i].sprite = sparks[(int)(age * 6f + i) % sparks.Length];
                float wide = Mathf.Lerp(.5f, 1.9f, t);
                motes[i].transform.localPosition = new Vector3(Mathf.Cos(turn) * wide, .4f + t * (BossHeight * up + 3f) + Mathf.Sin(turn) * .25f, 0f);
                motes[i].color = new Color(1f, 1f, 1f, Mathf.Sin(t * Mathf.PI) * left);
            }
            if (left <= 0f) Destroy(gameObject);
        }
    }
}
