using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// A chest of the floor map. E opens it once a day; what was inside lands beside it and is picked up like any other loot.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DungeonTreasureChest : MonoBehaviour
    {
        // Below loot on the ground (90), so what fell out is picked up first.
        private const int InteractPriority = 80;

        private int floor, index;
        private bool playerNearby;

        public bool IsOpen { get; private set; }

        public void Place(int onFloor, int number)
        {
            floor = onFloor;
            index = number;
            IsOpen = DungeonChestSaveBridge.IsOpened(DungeonChestSaveBridge.Today, floor, index);
        }

        private void OnDisable()
        {
            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            playerNearby = true;
            UIManager.Instance?.ShowPrompt(IsOpen ? DungeonChestRules.EmptyPrompt : DungeonChestRules.OpenPrompt);
            if (!IsOpen) InteractionManager.Instance?.RegisterCandidate(this, transform, CanOpen, () => TryOpen(), InteractPriority);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool CanOpen() => playerNearby && !IsOpen && isActiveAndEnabled;

        public bool TryOpen()
        {
            if (IsOpen || DungeonSystem.Instance == null || !DungeonSystem.Instance.TryDropChestLoot(floor, transform.position)) return false;
            IsOpen = true;
            Sounds.SoundDeeds.Chest(transform.position);
            DungeonChestSaveBridge.MarkOpened(DungeonChestSaveBridge.Today, floor, index);
            InteractionManager.Instance?.UnregisterCandidate(this);
            Farm.HeroWork.ByHand(transform.position);
            return true;
        }
    }
}
