using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Moving water over a zone's painted ground: swell, surf on the sand and, in winter, ice. It only draws; where the hero may walk
    /// is still decided by the zone's own rules. Without the picture or the shader the painted water below stays as it is.
    /// </summary>
    public static class WorldSea
    {
        private const float MapPixelsPerUnit = WorldArt.PixelsPerUnit * .5f;

        public static SpriteRenderer Lay(Transform parent, string zone, Vector2 middle = default)
        {
            string name = "Sea_" + zone;
            if (parent.Find(name) is { } known) return known.GetComponent<SpriteRenderer>();
            var map = Resources.Load<Texture2D>("PixelArt/" + name);
            var shader = Resources.Load<Shader>("PixelArt/WorldSea");
            if (!map || !shader || !shader.isSupported) return null;
            var sea = new GameObject(name).AddComponent<SpriteRenderer>();
            sea.transform.SetParent(parent, false);
            sea.transform.localPosition = middle;
            sea.sprite = Sprite.Create(map, new Rect(0, 0, map.width, map.height), Vector2.one * .5f, MapPixelsPerUnit, 0, SpriteMeshType.FullRect);
            sea.sortingOrder = WorldArt.Path;
            sea.sharedMaterial = new Material(shader) { name = "WorldSea" };
            sea.sharedMaterial.SetVector("_Size", new Vector4(map.width * 2f, map.height * 2f));
            return sea;
        }
    }
}
