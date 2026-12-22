using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — full black screen + hide world cameras/HUD during entry flow.</summary>
    [DefaultExecutionOrder(1000)]
    [DisallowMultipleComponent]
    public sealed class OnboardingEntryWorldBackdropBridge : MonoBehaviour
    {
        private const string HostObjectName = "__OnboardingEntryWorldBackdropBridge";
        private const int BackdropSortingOrder = 32000;

        private static OnboardingEntryWorldBackdropBridge s_instance;

        private Canvas backdropCanvas;
        private GameObject backdropRoot;
        private Camera entryBlackCamera;
        private readonly Dictionary<int, bool> cameraRestoreStates = new Dictionary<int, bool>();
        private bool worldHidden;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<OnboardingEntryWorldBackdropBridge>();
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
            BuildBackdrop();
            BuildEntryBlackCamera();
            backdropRoot.SetActive(false);
            entryBlackCamera.enabled = false;
        }

        private void OnDestroy()
        {
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void LateUpdate()
        {
            if (OnboardingEntryWorldBackdropRules.ShouldHideWorld)
            {
                ShowBackdrop();
                HideWorldCamerasAndHud();
                worldHidden = true;
                return;
            }

            if (worldHidden)
            {
                RestoreWorldCameras();
                SetHudRootActive<HeroSitRestStatusHudBridge>(true);
#if UNITY_EDITOR
                SetHudRootActive<RuntimeEconomyHudStrip>(true);
#endif
                SetHudRootActive<SeasonWeatherHUD>(true);
                SetHudRootActive<InteractionHintUI>(true);
                worldHidden = false;
            }

            EnsureWorldHudVisibleWhenEntryComplete();
            HideBackdrop();
        }

        private static void EnsureWorldHudVisibleWhenEntryComplete()
        {
            SetHudRootActive<SeasonWeatherHUD>(true);
            SetHudRootActive<InteractionHintUI>(true);
        }

        private void BuildBackdrop()
        {
            GameObject canvasGo = new GameObject("EntryWorldBackdropCanvas");
            canvasGo.transform.SetParent(transform, false);
            backdropCanvas = canvasGo.AddComponent<Canvas>();
            backdropCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            backdropCanvas.sortingOrder = BackdropSortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            backdropRoot = new GameObject("Backdrop");
            backdropRoot.transform.SetParent(canvasGo.transform, false);
            RectTransform rt = backdropRoot.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = backdropRoot.AddComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = false;
        }

        private void ShowBackdrop()
        {
            if (entryBlackCamera != null)
            {
                entryBlackCamera.enabled = true;
            }

            if (backdropRoot != null)
            {
                backdropRoot.SetActive(true);
            }

            if (backdropCanvas != null)
            {
                backdropCanvas.enabled = true;
            }
        }

        private void HideBackdrop()
        {
            if (entryBlackCamera != null)
            {
                entryBlackCamera.enabled = false;
            }

            if (backdropRoot != null)
            {
                backdropRoot.SetActive(false);
            }

            if (backdropCanvas != null)
            {
                backdropCanvas.enabled = false;
            }
        }

        private void BuildEntryBlackCamera()
        {
            GameObject camGo = new GameObject("EntryBlackCamera");
            camGo.transform.SetParent(transform, false);
            entryBlackCamera = camGo.AddComponent<Camera>();
            entryBlackCamera.clearFlags = CameraClearFlags.SolidColor;
            entryBlackCamera.backgroundColor = Color.black;
            entryBlackCamera.cullingMask = 0;
            entryBlackCamera.depth = -1000;
            entryBlackCamera.orthographic = true;
            entryBlackCamera.orthographicSize = 1f;
        }

        private void HideWorldCamerasAndHud()
        {
            Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < cameras.Length; i++)
            {
                Camera cam = cameras[i];
                if (cam == null || cam == entryBlackCamera || cam.transform.IsChildOf(transform))
                {
                    continue;
                }

                int id = cam.GetInstanceID();
                if (!cameraRestoreStates.ContainsKey(id))
                {
                    cameraRestoreStates[id] = cam.enabled;
                }

                cam.enabled = false;
            }

            SetHudRootActive<PlayerHpHUD>(false);
            SetHudRootActive<StaminaHUD>(false);
            SetHudRootActive<HeroExpBar>(false);
            SetHudRootActive<SeasonWeatherHUD>(false);
#if UNITY_EDITOR
            SetHudRootActive<RuntimeEconomyHudStrip>(false);
#endif
            SetHudRootActive<InteractionHintUI>(false);
            SetHudRootActive<HeroSitRestStatusHudBridge>(false);
        }

        private void RestoreWorldCameras()
        {
            if (cameraRestoreStates.Count == 0)
            {
                return;
            }

            Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < cameras.Length; i++)
            {
                Camera cam = cameras[i];
                if (cam == null)
                {
                    continue;
                }

                if (cameraRestoreStates.TryGetValue(cam.GetInstanceID(), out bool wasEnabled))
                {
                    cam.enabled = wasEnabled;
                }
            }

            cameraRestoreStates.Clear();
        }

        private static void SetHudRootActive<T>(bool active) where T : MonoBehaviour
        {
            T hud = Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
            if (hud != null && hud.gameObject.activeSelf != active)
            {
                hud.gameObject.SetActive(active);
            }
        }
    }
}
