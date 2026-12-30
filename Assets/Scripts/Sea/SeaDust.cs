using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>A clean spot on the back wall of Noland's shop. The game says what shape it has, and nothing else.</summary>
    public sealed class SeaDust : MonoBehaviour
    {
        public const string Scene = "ShopInterior_Fishing";
        /// <summary>From the foot of the back wall's middle.</summary>
        private static readonly Vector2 OnWall = new(2.1f, .62f);
        private float next;

        private void Update()
        {
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + .3f;
            foreach (var wall in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (wall.name != "BackWall" || wall.gameObject.scene != gameObject.scene) continue;
                Vector2 foot = wall.transform.position;
                SeaArt.Put(transform, "Dust", WorldArt.Get("wall_dust"), foot + OnWall, WorldArt.Flat + 2);
                // Weightier than the gift for whoever keeps the shop, but only right before the wall; the prompt hangs under the hero's feet, or it would cover what there is to see.
                SeaSpot.Put(transform, "LookAtTheWall", new Vector2(foot.x + OnWall.x, foot.y - .6f), SeaWords.LookWall, 1f, 51, null, () => SeaTalk.Caption("", SeaWords.Dust, 3.6f), -3.4f);
                enabled = false;
                return;
            }
        }
    }
}
