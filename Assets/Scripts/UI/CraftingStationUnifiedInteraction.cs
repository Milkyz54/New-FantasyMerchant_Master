using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>H near CraftingStation toggles <see cref="NpcCraftUnifiedPanel"/> (§HS9).</summary>
    [DisallowMultipleComponent]
    public sealed class CraftingStationUnifiedInteraction : MonoBehaviour
    {
        [SerializeField] private KeyCode interactKey = KeyCode.H;
        [SerializeField] private string playerTag = "Player";

        private bool playerNearby;

        public static bool IsUnifiedCraftActive { get; private set; }

        private void OnEnable()
        {
            IsUnifiedCraftActive = true;
        }

        private void OnDisable()
        {
            if (IsUnifiedCraftActive)
            {
                IsUnifiedCraftActive = false;
            }
        }

        private void Update()
        {
            bool near = playerNearby || CraftingStationProximityRules.IsPlayerNearCraftingStation();
            if (!near || !ShortcutKeys.Down(interactKey))
            {
                return;
            }

            NpcCraftWorkstationPanel panel = NpcCraftWorkstationPanel.EnsureInstance();
            if (panel == null)
            {
                return;
            }

            panel.Toggle();
            WindowReach.Keep(CraftingStationProximityRules.Station, () => panel != null && panel.IsVisible, () => panel.SetVisible(false));
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = true;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = false;
            }
        }
    }
}
