using System;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Closing the window saves the game, step for step as Save &amp; Quit does. Plan §11.5: a save after every night and when the game is
    /// closed, never in the middle of a dungeon or a raid. It hears the X of the window, Alt+F4, Cmd+Q and the quitting after Save &amp; Quit.
    /// A game that breaks off goes back to its last save as before.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SaveOnClose : MonoBehaviour
    {
        /// <summary>After the title page the hero is still on the way back to their place. Until then nothing has been played.</summary>
        public const float SettleSeconds = 3f;

        /// <summary>Between two places, or on the way to bed, the window stays until the hero has arrived. But not for ever.</summary>
        public const float LongestWait = 12f;

        private const int SettleFrames = 60;
        private static SaveOnClose live;

        // What ends the game. The editor does not close, so a test listens here.
        private static Action leave = Application.Quit;

        private float played, waited, failed = float.NegativeInfinity;
        private int frames;
        private bool waits;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (live) return;
            live = new GameObject("__SaveOnClose").AddComponent<SaveOnClose>();
            DontDestroyOnLoad(live.gameObject);
            Application.wantsToQuit -= MayClose;
            Application.wantsToQuit += MayClose;
        }

        private void Update()
        {
            if (InPlay)
            {
                if (HeroConditionSaveBridge.Pending && !Nowhere) HeroConditionSaveBridge.Resume();
                played += Time.unscaledDeltaTime;
                frames++;
            }
            else
            {
                played = 0f;
                frames = 0;
            }
            if (!waits) return;
            waited += Mathf.Min(Time.unscaledDeltaTime, .1f);
            if ((Nowhere || Nodding) && waited < LongestWait) return;
            waits = false;
            leave();        // asks MayClose once more
        }

        /// <summary>Whether the window may close now. Whatever is worth keeping has been written by then.</summary>
        public static bool MayClose()
        {
            if (!live || live.played < SettleSeconds || live.frames < SettleFrames || InFight) return true;
            if ((Nowhere || Nodding) && live.waited < LongestWait)
            {
                if (!live.waits) UIManager.Instance?.ShowGlobalStatus("Saving...");
                live.waits = true;
                if (Sinking) PearlStage.Turn();         // the picture ends as with Esc, and they arrive
                return false;
            }
            live.waits = false;
            live.waited = 0f;
            return Nowhere || live.Write();
        }

        /// <summary>A game is being played: the title page, the making of the hero and the opening story are over. Before that the old game stays as it is.</summary>
        private static bool InPlay => OnboardingSaveBridge.IsEntryFlowComplete() && !OnboardingSaveBridge.IsTitleSelectionPending && !OnboardingSaveBridge.IsForcedHeroSelectionForSession &&
            !OnboardingSaveBridge.IsEntryStoryPending && !StudioLogoScene.IsVisible && !OnboardingTitleScreenModal.IsVisible && !OnboardingHeroCreateModal.IsVisible &&
            !OnboardingCharacterCreateModal.IsVisible && !IntroStoryModal.IsVisible;

        /// <summary>A fight is not over while the hero lies on the ground and has not paid for the way home.</summary>
        private static bool InFight => SeaNow.Danger || DeathPenaltyHandler.IsDeathFlowActive || SceneManager.GetActiveScene().name == "Dungeon";

        /// <summary>One scene is going and the other is not there yet, so the hero stands in neither.</summary>
        private static bool Nowhere => SceneCurtain.Covers || SeaCrossing.Busy || SeaDock.CastingOff || Sinking;

        /// <summary>The mermaid has her shells and is taking the hero down to Pearlmere.</summary>
        private static bool Sinking => PearlStage.Scene is "dive" or "down";

        /// <summary>The night is passing. Once its summary is open the new morning has begun, and the player may read as long as they like.</summary>
        private static bool Nodding
        {
            get
            {
                if (StaminaDepletionHandler.Instance && StaminaDepletionHandler.Instance.Busy) return true;
                var bed = FindFirstObjectByType<SleepPanel>(FindObjectsInactive.Include);
                return (SleepSequence.IsRunning || bed && bed.IsEndingTheDay) && !FindFirstObjectByType<DailySummaryPanel>();
            }
        }

        private bool Write()
        {
            var save = FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            if (!save) return true;
            SaveLedgerWireBridge.EnsureSaveSystemWired(save);
            GameSaveHeroEquipmentWireBridge.CaptureBeforeMainSave();
            PlayerPositionQuitPersistBridge.CaptureForSaveQuit();
            GameClockSaveBridge.CaptureAndSave();
            Utilities.UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            if (SaveSystemErrorNotifyBridge.TrySaveGame(save))
            {
                OnboardingEntrySaveSlotBridge.SyncActiveSlotAfterSave();
                return true;
            }
            // Nothing was written, and the window that says so is open. Whoever closes the game once more after reading it means it.
            bool again = Time.unscaledTime - failed is > 1f and < 60f;
            failed = Time.unscaledTime;
            return again;
        }
    }
}
