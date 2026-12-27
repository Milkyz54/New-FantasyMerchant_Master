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

        private const float HintAbove = .6f;                         // the hint hangs over the head of whoever stands here, not over the middle of the water
        private static readonly System.Collections.Generic.List<FishingSpot> visited = new System.Collections.Generic.List<FishingSpot>();

        private bool playerInZone;
        private Transform angler;
        private Transform hint;

        /// <summary>The hero stands where F casts a line; the key is for nothing else there.</summary>
        public static bool Offered => visited.Exists(spot => spot != null && spot.ShouldShowFishingPrompt);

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
            if (!visited.Contains(this)) visited.Add(this);
            if (hint == null)
            {
                hint = new GameObject("CastHint").transform;
                hint.SetParent(transform, false);
            }
            hint.position = angler.position + Vector3.up * HintAbove;
            SeasonType season = FishingSpotWinterHintRules.ResolveCurrentSeason();
            string label = FishingSpotWinterHintRules.ResolveCastHintLabel(zoneRarity, season);
            InteractionHintRegistry.Register(this, hint, () => ShouldShowFishingPrompt && !FishingLakePlaySession.IsActive, 12, "F", label);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerInZone = false;
            visited.Remove(this);
            InteractionHintRegistry.Unregister(this);
        }

        private void OnDisable()
        {
            angler = null;
            playerInZone = false;
            visited.Remove(this);
            InteractionHintRegistry.Unregister(this);
        }

        private void Update()
        {
            if (!playerInZone)
            {
                return;
            }

            if (angler && hint) hint.position = angler.position + Vector3.up * HintAbove;
            if (FantasyMerchant.UI.ShortcutKeys.Down(fishingInteractKey))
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
