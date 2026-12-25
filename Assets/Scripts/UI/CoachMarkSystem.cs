using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A slice 2 — step-by-step CoachMark guide after ENTRY / Welcome.</summary>
    [DisallowMultipleComponent]
    public sealed class CoachMarkSystem : MonoBehaviour
    {
        private const string HostObjectName = "__CoachMarkSystemHost";

        private static CoachMarkSystem s_instance;

        private HighlightOverlay highlightOverlay;
        private int activeStep;

        public static bool IsRunning => s_instance != null && s_instance.activeStep > 0;
        public static bool IsVisible => s_instance != null && s_instance.highlightOverlay != null && s_instance.highlightOverlay.IsVisible;

        public static void ShowOrResume()
        {
            if (!Application.isPlaying || !OnboardingCoachMarkFlowRules.ShouldScheduleCoachMark)
            {
                return;
            }

            EnsureInstance();
            s_instance.BeginAtStep(OnboardingSaveBridge.GetActiveCoachMarkStep());
        }

        public static void AdvanceFromGameplay(int expectedStep)
        {
            if (s_instance == null)
            {
                return;
            }

            if (OnboardingSaveBridge.GetActiveCoachMarkStep() != expectedStep)
            {
                return;
            }

            if (s_instance.activeStep != expectedStep)
            {
                s_instance.activeStep = expectedStep;
            }

            s_instance.CompleteStepAndContinue();
        }

        /// <summary>The player turned the hints on or off on the settings page.</summary>
        public static void Refresh()
        {
            if (s_instance != null && s_instance.activeStep > 0 && OnboardingSaveBridge.GetActiveCoachMarkStep() > 0)
            {
                s_instance.PresentActiveStep();
            }
        }

        private static void EnsureInstance()
        {
            if (s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<CoachMarkSystem>();
        }

        private void Awake()
        {
            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_instance = this;
            DontDestroyOnLoad(gameObject);
            highlightOverlay = gameObject.AddComponent<HighlightOverlay>();
            highlightOverlay.EnsureBuilt(transform);
        }

        private void OnDestroy()
        {
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void Update()
        {
            if (activeStep <= 0)
            {
                return;
            }

            CoachMarkAdvanceBridge.PollRuntimeSignals();
        }

        private void BeginAtStep(int step)
        {
            activeStep = Mathf.Clamp(step, 1, OnboardingCoachMarkStepRules.StepCount);
            if (activeStep <= 0)
            {
                highlightOverlay.HideImmediate();
                return;
            }

            PresentActiveStep();
        }

        private void PresentActiveStep()
        {
            if (!CoachMarkHintRules.HintsWanted)
            {
                highlightOverlay.HideImmediate();
                if (CoachMarkHintRules.DoneOnceRead(activeStep))
                {
                    CompleteStepAndContinue();
                }

                return;
            }

            string message = OnboardingCoachMarkCopyRules.GetMessage(activeStep);
            string label = OnboardingCoachMarkCopyRules.GetDismissLabel(activeStep);
            bool showSpotlight = OnboardingCoachMarkStepRules.ShouldShowSpotlight(activeStep);
            Vector2? screenPoint = null;
            Camera cam = Camera.main;
            if (cam != null && CoachMarkTargetResolveRules.TryGetScreenPointForStep(activeStep, cam, out Vector2 point))
            {
                screenPoint = point;
            }

            bool dismissOnly = OnboardingCoachMarkStepRules.IsDismissOnlyStep(activeStep);
            highlightOverlay.Present(
                message,
                label,
                showSpotlight,
                screenPoint,
                dismissOnly ? OnDismissClicked : null,
                dismissOnly,
                OnSkipClicked,
                CoachMarkHintRules.Seconds(message),
                OnHintRead);
        }

        /// <summary>The time of the hint is over: the box is gone, the step still waits for what the player does.</summary>
        private void OnHintRead()
        {
            if (CoachMarkHintRules.DoneOnceRead(activeStep))
            {
                CompleteStepAndContinue();
            }
        }

        private void OnSkipClicked()
        {
            CoachMarkHintRules.TurnOff();
            PresentActiveStep();
        }

        private void OnDismissClicked()
        {
            CompleteStepAndContinue();
        }

        private void CompleteStepAndContinue()
        {
            OnboardingSaveBridge.MarkCoachMarkStepCompleted(activeStep);
            int next = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (next <= 0)
            {
                activeStep = 0;
                highlightOverlay.HideImmediate();
                OnboardingSaveBridge.MarkCoachMarkComplete();
                return;
            }

            activeStep = next;
            PresentActiveStep();
        }
    }
}
