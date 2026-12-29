using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Proposal + marriage flow. Requires the player to hold a Wedding Ring,
    /// the target NPC at max pink hearts (10), the NPC <c>dateable</c>, and the
    /// NPC unmarried. On success: consumes the ring, marks the NPC married via
    /// <see cref="NPCRelationshipSystem"/>, and exposes a daily-gift-from-spouse
    /// hook for an external scheduler bridge.
    /// Self-bootstraps a DontDestroyOnLoad host so no scene wiring is required.
    /// </summary>
    public sealed class MarriageSystem : MonoBehaviour
    {
        private const string HostObjectName = "__MarriageSystemHost";
        private const int RequiredPinkHearts = 10;

        // Small items the spouse may bring as a daily gift. Drawn at random by
        // TryGrantDailyGiftFromSpouse() — bridge file decides when to fire.
        private static readonly string[] SpouseDailyGiftPool = new[]
        {
            "Apple", "RedBean", "ChickenEgg", "Milk",
            "Tomato", "Cucumber", "Chili", "FishMeat"
        };

        // Discovery list (matches RelationshipPanel + NPCData.json). NPCRelationshipSystem
        // exposes no enumeration API, so we probe these ids to rehydrate marriedNpcId.
        private static readonly string[] KnownNpcIds = new[]
        {
            "niko", "puri", "marisa", "marin", "namisa",
            "ayumi", "astra", "rawin", "set", "mawinie", "plum_lian", "plum_jun", "plum_yushan"
        };

        public static MarriageSystem Instance { get; private set; }

        public const string WeddingRingItemId = "WeddingRing";

        public event Action<string> OnProposalAccepted;
        public event Action<string> OnDailyGiftFromSpouse;

        private string marriedNpcId;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntimeHost()
        {
            if (Instance != null)
            {
                return;
            }

            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<MarriageSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                if (Application.isPlaying)
                {
                    Destroy(gameObject);
                }
                return;
            }

            Instance = this;
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }

            EnsureMarriedNpcResolved();
        }

        public bool CanProposeTo(string npcId)
        {
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return false;
            }

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return false;
            }

            if (!rel.TryGetNPCData(npcId, out NPCData data) || data == null || !data.dateable)
            {
                return false;
            }

            if (rel.GetPinkHearts(npcId) < RequiredPinkHearts)
            {
                return false;
            }

            if (rel.TryGetRelationshipState(npcId, out NPCRelationshipState state)
                && state != null
                && state.married)
            {
                return false;
            }

            // Player can only be married to one NPC at a time.
            if (!string.IsNullOrWhiteSpace(GetMarriedNpcId()))
            {
                return false;
            }

            if (!MarriageWeddingRingInventoryBridge.HasWeddingRing(WeddingRingItemId))
            {
                return false;
            }

            return true;
        }

        public bool TryPropose(string npcId)
        {
            if (!CanProposeTo(npcId))
            {
                return false;
            }

            if (!MarriageWeddingRingInventoryBridge.TryConsumeWeddingRing(WeddingRingItemId, out bool ringFromHeroBag))
            {
                return false;
            }

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null || !rel.MarkMarried(npcId))
            {
                // Roll back the consumed ring (to its original source) if the relationship system refused.
                MarriageWeddingRingInventoryBridge.RefundWeddingRing(WeddingRingItemId, ringFromHeroBag);
                return false;
            }

            marriedNpcId = npcId.Trim();
            OnProposalAccepted?.Invoke(marriedNpcId);
            Debug.Log("[Marriage] Proposal accepted by '" + marriedNpcId + "'.");
            return true;
        }

        public string GetMarriedNpcId()
        {
            // A new game can reset relationship states without recreating this host.
            marriedNpcId = null;
            EnsureMarriedNpcResolved();
            return marriedNpcId;
        }

        public bool TryGrantDailyGiftFromSpouse()
        {
            string spouse = GetMarriedNpcId();
            if (string.IsNullOrWhiteSpace(spouse))
            {
                return false;
            }

            var rel = NPCRelationshipSystem.Instance;
            var cycle = FantasyMerchant.Environment.DailyCycleSystem.Instance;
            if (cycle == null || rel == null || !rel.TryGetRelationshipState(spouse, out var state)) return false;
            int day = cycle.TotalDaysElapsed + 1;
            if (state.spouseGiftDay == day) return false;

            // Pick consistently on retries; avoid consuming the combat/loot RNG.
            string giftId = SpouseDailyGiftPool[new System.Random(day).Next(SpouseDailyGiftPool.Length)];
            int previous = state.spouseGiftDay;
            state.spouseGiftDay = day;
            if (!HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(giftId, 1))
            {
                state.spouseGiftDay = previous;
                return false;
            }
            rel.NotifyDailyStateChanged();
            OnDailyGiftFromSpouse?.Invoke(giftId);
            Debug.Log("[Marriage] Spouse '" + spouse + "' gave a daily gift: " + giftId + " x1.");
            return true;
        }

        // ===== Internal helpers =====

        private void EnsureMarriedNpcResolved()
        {
            if (!string.IsNullOrWhiteSpace(marriedNpcId))
            {
                return;
            }

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                string id = KnownNpcIds[i];
                if (rel.TryGetRelationshipState(id, out NPCRelationshipState state)
                    && state != null
                    && state.married)
                {
                    marriedNpcId = id;
                    return;
                }
            }
        }

        // ===== Editor / debugging helpers (ContextMenu in Inspector) =====

        [ContextMenu("Setup Test Scenario (Puri max hearts + WeddingRing)")]
        private void DebugSetupPuriScenario()
        {
            InventorySystem inv = InventorySystem.Instance;
            if (inv != null)
            {
                inv.AddItem(WeddingRingItemId, 1);
            }

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel != null
                && rel.TryGetRelationshipState("puri", out NPCRelationshipState state)
                && state != null)
            {
                state.redHearts = 10;
                state.pinkHearts = 10;
                Debug.Log("[Marriage] DEBUG: Puri primed for proposal (10 red / 10 pink, WeddingRing x1 granted).");
            }
            else
            {
                Debug.LogWarning("[Marriage] DEBUG: could not resolve Puri state.");
            }
        }

        [ContextMenu("Try Propose To Puri")]
        private void DebugProposePuri()
        {
            bool ok = TryPropose("puri");
            Debug.Log("[Marriage] DEBUG: TryPropose(\"puri\") -> " + ok + " (CanProposeTo=" + CanProposeTo("puri") + ").");
        }

        [ContextMenu("Grant Spouse Daily Gift")]
        private void DebugGrantDailyGift()
        {
            bool ok = TryGrantDailyGiftFromSpouse();
            Debug.Log("[Marriage] DEBUG: TryGrantDailyGiftFromSpouse -> " + ok + " (spouse=" + (GetMarriedNpcId() ?? "<none>") + ").");
        }
    }
}
