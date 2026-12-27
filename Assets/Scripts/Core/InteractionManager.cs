using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    public class InteractionManager : MonoBehaviour
    {
        private class Candidate
        {
            public MonoBehaviour owner;
            public Transform point;
            public Func<bool> canInteract;
            public Action onInteract;
            public int priority;
        }

        public static InteractionManager Instance { get; private set; }

        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private string playerTag = "Player";

        private readonly List<Candidate> candidates = new List<Candidate>();
        private Transform playerTransform;
        private static bool s_sceneHooked;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!s_sceneHooked)
            {
                s_sceneHooked = true;
                SceneManager.sceneLoaded += OnAnySceneLoaded;
            }

            InteractionManager[] existing = UnityEngine.Object.FindObjectsByType<InteractionManager>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            if (existing != null && existing.Length > 0)
            {
                return;
            }

            GameObject host = new GameObject(nameof(InteractionManager));
            host.AddComponent<InteractionManager>();
        }

        private static void OnAnySceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (Instance != null)
            {
                Instance.playerTransform = null;
            }
        }

        public void RegisterCandidate(
            MonoBehaviour owner,
            Transform point,
            Func<bool> canInteract,
            Action onInteract,
            int priority = 0)
        {
            RegisterCandidate(owner, point, canInteract, onInteract, priority, null, null);
        }

        public void RegisterCandidate(
            MonoBehaviour owner,
            Transform point,
            Func<bool> canInteract,
            Action onInteract,
            int priority,
            string hintInteractKey,
            string hintLabel)
        {
            if (owner == null || point == null || onInteract == null)
            {
                return;
            }

            for (int i = 0; i < candidates.Count; i++)
            {
                Candidate c = candidates[i];
                if (c.owner == owner)
                {
                    c.point = point;
                    c.canInteract = canInteract;
                    c.onInteract = onInteract;
                    c.priority = priority;
                    InteractionHintRegistry.Register(owner, point, canInteract, priority, hintInteractKey, hintLabel);
                    return;
                }
            }

            candidates.Add(new Candidate
            {
                owner = owner,
                point = point,
                canInteract = canInteract,
                onInteract = onInteract,
                priority = priority
            });
            InteractionHintRegistry.Register(owner, point, canInteract, priority, hintInteractKey, hintLabel);
        }

        public void UnregisterCandidate(MonoBehaviour owner)
        {
            if (owner == null)
            {
                return;
            }

            for (int i = candidates.Count - 1; i >= 0; i--)
            {
                if (candidates[i].owner == owner)
                {
                    candidates.RemoveAt(i);
                }
            }

            InteractionHintRegistry.Unregister(owner);
        }

        private void Update()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return;
            }

            if (!FantasyMerchant.UI.ShortcutKeys.Down(interactKey))
            {
                return;
            }

            Transform player = ResolvePlayerTransform();
            if (player == null)
            {
                return;
            }

            Candidate active = PickClosest(player.position);
            active?.onInteract?.Invoke();
            if (active?.owner != null)
            {
                CoachMarkAdvanceBridge.NotifyInteractInvoked(active.owner);
            }
        }

        private Candidate PickClosest(Vector3 playerPos)
        {
            Candidate best = null;
            float bestDist = float.MaxValue;
            int bestPriority = int.MinValue;

            for (int i = candidates.Count - 1; i >= 0; i--)
            {
                Candidate c = candidates[i];
                if (c == null || c.owner == null || c.point == null || !c.owner.isActiveAndEnabled)
                {
                    candidates.RemoveAt(i);
                    continue;
                }

                if (c.canInteract != null && !c.canInteract.Invoke())
                {
                    continue;
                }

                float dist = Vector3.Distance(playerPos, c.point.position);
                bool higherPriority = c.priority > bestPriority;
                bool samePriorityCloser = c.priority == bestPriority && dist < bestDist;
                if (higherPriority || samePriorityCloser)
                {
                    bestPriority = c.priority;
                    bestDist = dist;
                    best = c;
                }
            }

            return best;
        }

        private Transform ResolvePlayerTransform()
        {
            PlayerStats stats = PlayerStats.Instance ??
                UnityEngine.Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats != null)
            {
                playerTransform = stats.transform;
                return playerTransform;
            }

            if (playerTransform != null)
            {
                return playerTransform;
            }

            GameObject player = GameObject.FindGameObjectWithTag(playerTag);
            if (player != null)
            {
                playerTransform = player.transform;
                return playerTransform;
            }

            playerTransform = null;
            return null;
        }
    }
}

