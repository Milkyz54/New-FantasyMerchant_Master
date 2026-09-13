using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>Lake Zone fishing trigger — rarity zone for minigame roll (§L4). Scene <c>LakeZone</c> ใน §L8.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class FishingSpot : MonoBehaviour
    {
        [SerializeField] private FishRarity zoneRarity = FishRarity.Common;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private KeyCode fishingInteractKey = KeyCode.F;

        private bool playerInZone;

        public FishRarity ZoneRarity => zoneRarity;

        /// <summary>While player overlaps this trigger — use for prompt HUD (manual L4.4–L4.5).</summary>
        public bool ShouldShowFishingPrompt => playerInZone;

        public void ConfigureZone(FishRarity rarity)
        {
            zoneRarity = rarity;
        }

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerInZone = true;
            SeasonType season = FishingSpotWinterHintRules.ResolveCurrentSeason();
            string hint = FishingSpotWinterHintRules.ResolveCastHintLabel(zoneRarity, season);
            InteractionHintRegistry.Register(this, transform, () => playerInZone, 12, "F", hint);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerInZone = false;
            InteractionHintRegistry.Unregister(this);
        }

        private void OnDisable()
        {
            InteractionHintRegistry.Unregister(this);
        }

        private void Update()
        {
            if (!playerInZone)
            {
                return;
            }

            if (Input.GetKeyDown(fishingInteractKey))
            {
                // §L4+ — wire to FishingSystem / minigame UI when Lake scene is ready
            }
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
