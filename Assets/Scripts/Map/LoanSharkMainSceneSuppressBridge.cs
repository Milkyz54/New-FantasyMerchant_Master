using FantasyMerchant.City;
using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Keeps the Main-scene Ape NPC hidden after bootstrap re-enables it; commerce Ape lives in CityIndoor only.
    /// </summary>
    public sealed class LoanSharkMainSceneSuppressBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<LoanSharkMainSceneSuppressBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(LoanSharkMainSceneSuppressBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<LoanSharkMainSceneSuppressBridge>();
        }

        private void OnEnable()
        {
            GamePhaseManager.OnPhaseChanged += OnPhaseChanged;
            SceneManager.sceneLoaded += OnSceneLoaded;
            SuppressMainSceneApe();
        }

        private void OnDisable()
        {
            GamePhaseManager.OnPhaseChanged -= OnPhaseChanged;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            SuppressMainSceneApe();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SuppressMainSceneApe(); // at once as well, or the hidden ape bars the way for one step
            SceneDeferredInvoke.NextFrame(SuppressMainSceneApe);
        }

        internal static void SuppressMainSceneApeStatic()
        {
            SuppressMainSceneApe();
        }

        private static void SuppressMainSceneApe()
        {
            Scene main = SceneManager.GetSceneByName(CityNavContext.MainSceneName);
            if (!main.IsValid() || !main.isLoaded)
            {
                return;
            }

            LoanSharkApeNpc[] apes = Object.FindObjectsByType<LoanSharkApeNpc>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < apes.Length; i++)
            {
                LoanSharkApeNpc ape = apes[i];
                if (ape == null || ape.gameObject.scene != main)
                {
                    continue;
                }

                ape.gameObject.SetActive(false);
            }
        }
    }
}
