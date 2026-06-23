using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Match AF001 overworld proxies and barn animals to the active hero visual footprint.</summary>
    public static class LivestockPenHeroFootprintRules
    {
        public const float DefaultWorldSizeUnits = 1f;

        public static float ResolveWorldFootprintUnits()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return DefaultWorldSizeUnits;
            }

            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                Vector2 size = sr.bounds.size;
                return Mathf.Max(Mathf.Max(size.x, size.y), 0.35f);
            }

            CapsuleCollider2D cap = player.GetComponent<CapsuleCollider2D>();
            if (cap != null)
            {
                float scale = Mathf.Max(
                    Mathf.Abs(player.transform.lossyScale.x),
                    Mathf.Abs(player.transform.lossyScale.y));
                Vector2 sz = cap.size * scale;
                return Mathf.Max(Mathf.Max(sz.x, sz.y), DefaultWorldSizeUnits);
            }

            return DefaultWorldSizeUnits;
        }
    }
}
