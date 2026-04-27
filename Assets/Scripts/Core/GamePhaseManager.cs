using System;
using UnityEngine;

namespace FantasyMerchant.Core
{
    public enum GamePhase
    {
        Phase1 = 1,
        Phase2 = 2,
        Phase3 = 3
    }

    public class GamePhaseManager : MonoBehaviour
    {
        public static GamePhaseManager Instance { get; private set; }
        public static GamePhase Current { get; private set; } = GamePhase.Phase1;
        public static event Action<GamePhase> OnPhaseChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Current = GamePhase.Phase1;
        }

        public void TryAdvance(GamePhase next)
        {
            if (next <= Current)
            {
                return;
            }

            Current = next;
            OnPhaseChanged?.Invoke(next);
        }
    }
}
