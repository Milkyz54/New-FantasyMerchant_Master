using System;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The white soul that leaves a fallen body. A monster's body and soul stay for three seconds and fade together; a hero's soul
    /// floats over them until they are taken home. Only pictures: nothing here can be hit, walked into or counted.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldSoul : MonoBehaviour
    {
        public const float Linger = 3f;
        public const float FadeSeconds = 1f;
        private const float Reel = .14f;
        private const float RiseSeconds = 1.8f;
        private const float Height = 1.25f;

        private SpriteRenderer body, soul;
        private Sprite[] wisps;
        private Sprite down;
        private Func<bool> held;
        private Vector3 rest;
        private float age, leaving;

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
    }
}
