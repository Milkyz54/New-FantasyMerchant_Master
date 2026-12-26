using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>Zincrae greeting, gift feedback, and max-friendship cutscene (§HS10).</summary>
    public sealed class ZincraeDialogController : MonoBehaviour
    {
        private static ZincraeDialogController _instance;
        private ZincraeFriendshipSystem _friendship;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(ZincraeDialogController));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<ZincraeDialogController>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            BindFriendship();
        }

        private void OnEnable()
        {
            ZincraeFriendshipSystem.OnFriendshipMaxed += HandleFriendshipMaxed;
            BindFriendship();
        }

        private void OnDisable()
        {
            ZincraeFriendshipSystem.OnFriendshipMaxed -= HandleFriendshipMaxed;
        }

        private void Update()
        {
            ZincraeGiftUiBridge.TickEscapeClose();
        }

        private void BindFriendship()
        {
            _friendship = ZincraeFriendshipSystem.Instance;
        }

        public static void ShowGreeting()
        {
            ZincraeFriendshipSystem sys = ZincraeFriendshipSystem.Instance;
            int hearts = sys != null ? sys.CurrentHearts : 0;
            bool full = sys != null && sys.CanOfferBossHeart;
            bool cutscene = sys != null && sys.FriendshipMaxCutscenePlayed;
            var stage = hearts >= 7 ? DialogueCatalog.Stage.CloseFriend :
                hearts >= 3 ? DialogueCatalog.Stage.Friend : DialogueCatalog.Stage.Stranger;
            string line = full ? ZincraeDialogStateRules.ResolveGreeting(hearts, true, cutscene)
                : DialogueCatalog.Instance.GetLine("zincrae", stage);
            if (string.IsNullOrWhiteSpace(line)) line = ZincraeDialogStateRules.ResolveGreeting(hearts, full, cutscene);
            if (sys != null)
            {
                line += "  [" + hearts + "/" + ZincraeFriendshipRules.GetMaxHearts() + " ❤ · "
                    + ZincraeFriendshipRules.ResolveTierLabel(hearts) + "]";
            }

            ShowLine(line);
        }

        public static void ShowGiftSuccessFeedback(string itemId, int heartsAfter, int heartsBefore)
        {
            int delta = heartsAfter - heartsBefore;
            ShowLine("Zincrae accepts the " + FantasyMerchant.Economy.ItemDatabase.GetItemDisplayName(itemId) + ". +" + delta + " ❤ (now " + heartsAfter + ").");
        }

        public static void ShowGiftFailureFeedback(string itemId, string systemMessage)
        {
            ZincraeFriendshipSystem sys = ZincraeFriendshipSystem.Instance;
            if (sys != null && sys.HasGiftedThisVisit
                && !string.IsNullOrWhiteSpace(systemMessage)
                && systemMessage.IndexOf("already", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ShowLine(ZincraeDialogStateRules.ResolveGiftRejectedAlreadyGifted());
                return;
            }

            if (ZincraeFriendshipRules.IsRejectedGift(itemId)
                && ZincraeFriendshipRules.TryGetHeartsForMushroom(itemId, out int h)
                && h < 0)
            {
                ShowLine(ZincraeDialogStateRules.ResolveGiftRejectedPoison());
                return;
            }

            if (!ZincraeFriendshipRules.TryGetHeartsForMushroom(itemId, out _))
            {
                ShowLine(ZincraeDialogStateRules.ResolveGiftRejectedNotMushroom());
                return;
            }

            ShowLine(string.IsNullOrWhiteSpace(systemMessage) ? "Gift refused." : systemMessage);
        }

        public static void ShowFeedbackLine(string message)
        {
            ShowLine(message);
        }

        private static void ShowLine(string message)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowPrompt(message);
            }
            else
            {
                Debug.Log("[ZincraeDialog] " + message);
            }
        }

        private void HandleFriendshipMaxed()
        {
            PlayFriendshipMaxCutsceneOnce();
        }

        public static void PlayFriendshipMaxCutsceneOnce()
        {
            ZincraeFriendshipSystem sys = ZincraeFriendshipSystem.Instance;
            if (sys == null || !sys.CanOfferBossHeart || sys.FriendshipMaxCutscenePlayed)
            {
                return;
            }

            const string cutscene =
                "Zincrae's eyes shine.\n\"Ten hearts… I trust you now.\"\nYou may offer a Boss Heart for a new hero.";
            ShowLine(cutscene);
            sys.MarkFriendshipMaxCutscenePlayed();
        }
    }
}
