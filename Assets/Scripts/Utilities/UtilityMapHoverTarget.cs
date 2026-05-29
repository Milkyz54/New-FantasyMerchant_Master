using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>World/map hover tooltip for utility pads and placed markers (§U3-16).</summary>
    public sealed class UtilityMapHoverTarget : MonoBehaviour
    {
        /// <summary>§U5: world map uses left-click panel only — pad hover tooltips stay off.</summary>
        public static bool MapHoverEnabled { get; set; }

        [SerializeField] private string buildingCode = "UT001";
        private BoxCollider2D box;
        private bool wasInside;

        public void Configure(string code)
        {
            buildingCode = code?.Trim() ?? string.Empty;
        }

        private void Awake()
        {
            box = GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = gameObject.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(3f, 3f);
            }
        }

        private void Update()
        {
            if (!MapHoverEnabled || box == null || string.IsNullOrWhiteSpace(buildingCode))
            {
                return;
            }

            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            Vector3 world = cam.ScreenToWorldPoint(Input.mousePosition);
            world.z = 0f;
            bool inside = box.OverlapPoint(world);
            if (inside && !wasInside)
            {
                UtilityTooltip.EnsureInstance().RequestShow(buildingCode);
            }
            else if (!inside && wasInside)
            {
                UtilityTooltip.EnsureInstance().HideImmediate();
            }

            wasInside = inside;
        }
    }
}
