using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Falling water that pours without a break.</summary>
    public static class WorldFlow
    {
        private static Shader shader;

        /// <summary>
        /// Sets a painted fall in motion. <paramref name="speed"/> is how fast it leaves the lip and <paramref name="pull"/> how much
        /// it gathers, in pixels; <paramref name="foam"/> how high it boils at the foot. Without the shader the still picture stays.
        /// </summary>
        public static SpriteRenderer Pour(SpriteRenderer picture, float speed, float pull, float foam)
        {
            if (!picture || !picture.sprite) return picture;
            if (!shader) shader = Resources.Load<Shader>("PixelArt/WorldFlow");
            if (!shader || !shader.isSupported) return picture;
            Rect place = picture.sprite.rect;
            var water = new Material(shader) { name = "WorldFlow" };
            water.SetVector("_Place", new Vector4(place.x, place.y, place.width, place.height));
            water.SetVector("_Fall", new Vector4(speed, pull, foam));
            picture.sharedMaterial = water;
            return picture;
        }
    }
}
