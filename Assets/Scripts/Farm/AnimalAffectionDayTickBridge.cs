using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 — apply unfed affection decay after AnimalFarmSystem day tick.</summary>
    public sealed class AnimalAffectionDayTickBridge : MonoBehaviour
    {
        private const string HostObjectName = "__AnimalAffectionDayTickBridge";

        private AnimalFarmSystem subscribedFarm;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<AnimalAffectionDayTickBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<AnimalAffectionDayTickBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void Update()
        {
            if (subscribedFarm == null)
            {
                TrySubscribe();
            }
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void TrySubscribe()
        {
            AnimalFarmSystem farm = AnimalFarmSystem.Instance ??
                FindFirstObjectByType<AnimalFarmSystem>(FindObjectsInactive.Include);
            if (farm == null || farm == subscribedFarm)
            {
                return;
            }

            Unsubscribe();
            subscribedFarm = farm;
            subscribedFarm.OnAfterAnimalFarmDayTick += HandleAfterAnimalFarmDayTick;
        }

        private void Unsubscribe()
        {
            if (subscribedFarm != null)
            {
                subscribedFarm.OnAfterAnimalFarmDayTick -= HandleAfterAnimalFarmDayTick;
                subscribedFarm = null;
            }
        }

        private static void HandleAfterAnimalFarmDayTick(int totalDaysElapsed)
        {
            AnimalAffectionSystem.ApplyMorningTick(AnimalFarmSystem.Instance, totalDaysElapsed);
        }
    }
}
