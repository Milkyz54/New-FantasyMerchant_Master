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
        [SerializeField] private bool hasGiftedThisVisit;
        [SerializeField] private bool zincraeFriendshipFull;
        [SerializeField] private bool friendshipMaxCutscenePlayed;

        public int CurrentHearts => currentHearts;
        public bool HasGiftedThisVisit => hasGiftedThisVisit;
        public bool ZincraeFriendshipFull => zincraeFriendshipFull;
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

        public void ApplySavedState(int hearts, bool friendshipFull, bool cutscenePlayed)
        {
            currentHearts = ZincraeFriendshipRules.ClampHearts(hearts);
            zincraeFriendshipFull = friendshipFull;
            friendshipMaxCutscenePlayed = cutscenePlayed;
            hasGiftedThisVisit = false;
        }

        public void ResetForTests()
        {
            currentHearts = 0;
            hasGiftedThisVisit = false;
            zincraeFriendshipFull = false;
            friendshipMaxCutscenePlayed = false;
        }

        public void OnVisitEnd()
        {
            hasGiftedThisVisit = false;
        }

        public bool TryGiveMushroomGift(string itemId, out string message)
        {
            message = string.Empty;
            if (hasGiftedThisVisit)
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

            if (!ZincraeMushroomItemBridge.TryConsumeOne(itemId))
            {
                message = "You don't have that mushroom in your hero bag (I).";
                return false;
            }

            int before = currentHearts;
            currentHearts = ZincraeFriendshipRules.ClampHearts(currentHearts + hearts);
            hasGiftedThisVisit = true;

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
                friendshipMaxCutscenePlayed);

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
                friendshipMaxCutscenePlayed);
        }
    }
}
