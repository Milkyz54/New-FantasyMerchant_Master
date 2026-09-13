using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Single-scene loads destroy scene-bound <see cref="EventSystem"/>; DDOL UI panels still render but cannot receive clicks.
    /// </summary>
    public static class UiEventSystemEnsure
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallSceneHook()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += (_, __) => EnsureExists();
            EnsureExists();
        }

        public static void EnsureExists()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject eventSystemObject = GameObject.Find("EventSystem");
            EventSystem eventSystem = eventSystemObject != null
                ? eventSystemObject.GetComponent<EventSystem>()
                : null;
            if (eventSystem != null)
            {
                return;
            }

            GameObject target = eventSystemObject ?? new GameObject("EventSystem");
            if (target.GetComponent<EventSystem>() == null)
            {
                target.AddComponent<EventSystem>();
            }

            if (target.GetComponent<StandaloneInputModule>() == null)
            {
                target.AddComponent<StandaloneInputModule>();
            }
        }
    }
}
