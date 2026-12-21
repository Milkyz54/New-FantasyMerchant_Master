using System;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>Zincrae Night Market friendship hearts (§HS10).</summary>
    public sealed class ZincraeFriendshipSystem : MonoBehaviour
    {
        public static ZincraeFriendshipSystem Instance { get; private set; }

        public static event Action<int, int> OnHeartsChanged;
        public static event Action OnFriendshipMaxed;

        [SerializeField] private int currentHearts;
        [SerializeField] private int lastGiftDay;
        private bool consuming;
        private static int Today => ZincraeNightMarketVisitSaveBridge.ResolveDayTick() + 1;
        [SerializeField] private bool zincraeFriendshipFull;
        [SerializeField] private bool friendshipMaxCutscenePlayed;

        public int CurrentHearts => currentHearts;
        public bool HasGiftedThisVisit => lastGiftDay > 0 && lastGiftDay == Today;
        public bool ZincraeFriendshipFull => zincraeFriendshipFull;
        public bool CanOfferBossHeart => currentHearts >= ZincraeFriendshipRules.GetMaxHearts();
        public bool FriendshipMaxCutscenePlayed => friendshipMaxCutscenePlayed;

        private void Awake()
        {
            RegisterInstance();
            ZincraeFriendshipSaveBridge.TryApplySaved(this);
        }

        private void OnEnable()
        {
            RegisterInstance();
        }

        private void RegisterInstance()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        public void RegisterInstanceForEditModeTests()
        {
            RegisterInstance();
        }

        public void ApplySavedState(int hearts, bool friendshipFull, bool cutscenePlayed, int giftDay = 0)
        {
            currentHearts = ZincraeFriendshipRules.ClampHearts(hearts);
            zincraeFriendshipFull = friendshipFull || currentHearts >= ZincraeFriendshipRules.GetMaxHearts();
            friendshipMaxCutscenePlayed = cutscenePlayed;
            lastGiftDay = Mathf.Max(0, giftDay);
        }

        public void ResetForTests()
        {
            currentHearts = 0;
            lastGiftDay = 0;
            zincraeFriendshipFull = false;
            friendshipMaxCutscenePlayed = false;
        }

        public void OnVisitEnd()
        {
            // Unloading the market scene must not grant another gift on the same night.
            if (FantasyMerchant.Environment.DailyCycleSystem.Instance == null) lastGiftDay = 0;
        }

        public bool TryGiveMushroomGift(string itemId, out string message)
        {
            message = string.Empty;
            if (currentHearts >= ZincraeFriendshipRules.GetMaxHearts())
            {
                message = "Friendship is already at maximum.";
                return false;
            }
            if (consuming || HasGiftedThisVisit)
            {
                message = "You already gave a gift tonight.";
                return false;
            }

            if (ZincraeFriendshipRules.IsRejectedGift(itemId))
            {
                message = ZincraeFriendshipRules.TryGetHeartsForMushroom(itemId, out _)
                    ? "Zincrae refuses the poisonous mushroom."
                    : "Only mushrooms can be offered to Zincrae.";
                return false;
            }

            if (!ZincraeFriendshipRules.TryGetHeartsForMushroom(itemId, out int hearts) || hearts <= 0)
            {
                message = "This gift cannot be accepted.";
                return false;
            }

            consuming = true;
            try
            {
                if (!ZincraeMushroomItemBridge.TryConsumeOne(itemId))
                {
                    message = "You don't have that mushroom.";
                    return false;
                }
            }
            finally { consuming = false; }

            int before = currentHearts;
            currentHearts = ZincraeFriendshipRules.ClampHearts(currentHearts + hearts);
            lastGiftDay = Today;

            bool justMaxed = currentHearts >= ZincraeFriendshipRules.GetMaxHearts()
                && !zincraeFriendshipFull;
            if (justMaxed)
            {
                zincraeFriendshipFull = true;
                OnFriendshipMaxed?.Invoke();
            }

            ZincraeFriendshipSaveBridge.CaptureAndSave(
                currentHearts,
                zincraeFriendshipFull,
                friendshipMaxCutscenePlayed, lastGiftDay);

            OnHeartsChanged?.Invoke(before, currentHearts);
            message = "Zincrae accepts the gift. Hearts " + before + " → " + currentHearts + ".";
            return true;
        }

        public void MarkFriendshipMaxCutscenePlayed()
        {
            if (friendshipMaxCutscenePlayed)
            {
                return;
            }

            friendshipMaxCutscenePlayed = true;
            ZincraeFriendshipSaveBridge.CaptureAndSave(
                currentHearts,
                zincraeFriendshipFull,
                friendshipMaxCutscenePlayed, lastGiftDay);
        }
    }
}
