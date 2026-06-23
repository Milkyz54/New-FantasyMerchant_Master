using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-5 — dim/bright tint for placed farm path-light decorations.</summary>
    public sealed class FarmPathLightVisual : MonoBehaviour
    {
        private static readonly Color DimColor = new Color(0.22f, 0.22f, 0.26f, 1f);

        private SpriteRenderer spriteRenderer;
        private Color litColor = new Color(0.95f, 0.85f, 0.35f, 1f);
        private bool isLit;

        public bool IsLit => isLit;

        public void Configure(string itemId)
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            litColor = FarmDecorationVisualRules.ResolveTintForItem(itemId);
            ApplyTint();
        }

        public void SetLit(bool lit)
        {
            isLit = lit;
            ApplyTint();
        }

        private void ApplyTint()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            spriteRenderer.color = isLit ? litColor : DimColor;
        }
    }
}
