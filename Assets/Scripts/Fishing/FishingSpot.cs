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
        private Transform angler;

        // All four historical triggers overlap. Only one may offer F at the player's feet.
        public bool OwnsCastAt(Vector3 point)
        {
            if (gameObject.scene.name != FantasyMerchant.Map.LakeNavContext.LakeSceneName) return true;
            if (!FantasyMerchant.World.LakeBridgeWalkableRules.IsOnBridgeAtWorld(point)) return false;
            float x = transform.root.InverseTransformPoint(point).x;
            if (x < 5.4f) return false;
            string selected = x < 12f ? LakeFishingBridgeCastRules.BridgeCastSpotName :
                x < 17f ? "FishingSpot_Common" : x < 19.4f ? "FishingSpot_Rare" : "FishingSpot_Legendary";
            return name == selected;
        }

        public FishRarity ZoneRarity => zoneRarity;

        /// <summary>While player overlaps this trigger — use for prompt HUD (manual L4.4–L4.5).</summary>
        public bool ShouldShowFishingPrompt => playerInZone && angler && OwnsCastAt(angler.position);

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

            angler = other.transform;
            playerInZone = true;
            SeasonType season = FishingSpotWinterHintRules.ResolveCurrentSeason();
            string hint = FishingSpotWinterHintRules.ResolveCastHintLabel(zoneRarity, season);
            InteractionHintRegistry.Register(this, transform, () => ShouldShowFishingPrompt, 12, "F", hint);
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
            angler = null;
            playerInZone = false;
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
