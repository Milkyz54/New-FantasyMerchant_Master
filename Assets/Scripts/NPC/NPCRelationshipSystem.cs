using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Skeleton singleton that owns NPC relationship state (hearts, daily flags, marriage).
    /// Loads <c>Resources/Data/NPCData</c> and is consumed by <see cref="GiftInteraction"/>,
    /// <see cref="MarriageSystem"/>, and <see cref="FantasyMerchant.UI.RelationshipPanel"/>.
    /// No logic implemented yet — fields, events, and method stubs only.
    /// </summary>
    public sealed class NPCRelationshipSystem : MonoBehaviour
    {
        // Backing field for Instance. Kept separate so the getter can lazy-resolve
        // via FindFirstObjectByType when Awake/OnEnable haven't run yet
        // (e.g., EditMode tests where AddComponent does not always auto-invoke them).
        private static NPCRelationshipSystem _instance;

        public static NPCRelationshipSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = UnityEngine.Object.FindFirstObjectByType<NPCRelationshipSystem>(FindObjectsInactive.Include);
                }
                return _instance;
            }
            private set { _instance = value; }
        }

        public event Action<string> OnRelationshipChanged;
        public event Action<string> OnMarriageOccurred;

        private readonly Dictionary<string, NPCData> npcDataById =
            new Dictionary<string, NPCData>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, NPCRelationshipState> stateByNpcId =
            new Dictionary<string, NPCRelationshipState>(StringComparer.OrdinalIgnoreCase);

        // Marks one-shot init (singleton claim + NPCData.json load). Set on first
        // Awake/OnEnable/public-method call so EditMode tests (which sometimes skip
        // auto-Awake) still get a fully initialized system on demand.
        private bool _initialized;

        // Play Mode bootstrap: guarantees a DontDestroyOnLoad host with this
        // component exists even when no scene object provides one. Mirrors
        // the pattern used by PauseMenuSetup / FoodCraftingInteraction.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntimeHost()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(NPCRelationshipSystem));
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<NPCRelationshipSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                if (Application.isPlaying)
                {
                    Destroy(gameObject);
                }
                return;
            }

            Instance = this;
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }

            EnsureInitialized();
        }

        private void OnEnable()
        {
            // Belt-and-suspenders: EditMode tests that call AddComponent do not
            // always invoke Awake, but OnEnable fires reliably on enabled hosts.
            if (Instance == null || Instance == this)
            {
                Instance = this;
            }

            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;

            if (Instance == null)
            {
                Instance = this;
            }

            npcDataById.Clear();
            TextAsset ta = Resources.Load<TextAsset>("Data/NPCData");
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[NPCRelationshipSystem] Resources.Load<TextAsset>(\"Data/NPCData\") returned null or empty — verify Assets/Resources/Data/NPCData.json is imported.");
                return;
            }

            try
            {
                NPCDataRoot root = JsonUtility.FromJson<NPCDataRoot>(ta.text);
                if (root != null && root.npcs != null)
                {
                    for (int i = 0; i < root.npcs.Length; i++)
                    {
                        NPCData n = root.npcs[i];
                        if (n == null || string.IsNullOrWhiteSpace(n.id))
                        {
                            continue;
                        }

                        npcDataById[n.id.Trim()] = n;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NPCRelationshipSystem] Failed to parse NPCData.json: " + ex.Message);
            }
        }

        public bool TryGetNPCData(string npcId, out NPCData data)
        {
            EnsureInitialized();

            data = null;
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return false;
            }

            return npcDataById.TryGetValue(npcId.Trim(), out data);
        }

        public bool TryGetRelationshipState(string npcId, out NPCRelationshipState state)
        {
            EnsureInitialized();

            state = null;
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return false;
            }

            string key = npcId.Trim();
            if (!npcDataById.ContainsKey(key))
            {
                return false;
            }

            if (!stateByNpcId.TryGetValue(key, out state) || state == null)
            {
                state = new NPCRelationshipState { npcId = key };
                stateByNpcId[key] = state;
            }

            return true;
        }

        public NPCRelationshipStage GetStage(string npcId)
        {
            if (!TryGetRelationshipState(npcId, out NPCRelationshipState state) || state == null)
            {
                return NPCRelationshipStage.Friend;
            }

            if (state.married)
            {
                return NPCRelationshipStage.Married;
            }

            if (state.pinkHearts > 0)
            {
                return NPCRelationshipStage.Romantic;
            }

            if (state.redHearts >= 8)
            {
                return NPCRelationshipStage.CloseFriend;
            }

            return NPCRelationshipStage.Friend;
        }

        public int GetRedHearts(string npcId)
        {
            if (!TryGetRelationshipState(npcId, out NPCRelationshipState state) || state == null)
            {
                return 0;
            }

            return Mathf.Clamp(state.redHearts, 0, 10);
        }

        public int GetPinkHearts(string npcId)
        {
            if (!TryGetRelationshipState(npcId, out NPCRelationshipState state) || state == null)
            {
                return 0;
            }

            return Mathf.Clamp(state.pinkHearts, 0, 10);
        }

        public bool RegisterGiftGiven(string npcId, string itemId)
        {
            if (!TryGetRelationshipState(npcId, out NPCRelationshipState state) || state == null)
            {
                return false;
            }

            if (state.giftGivenToday)
            {
                return false;
            }

            state.giftGivenToday = true;

            // giftsTowardNextHeart holds progress in tenths-of-a-heart (10 = +1 heart).
            // Gift = +2 → 5 gifts × 2 = 10 = +1 heart (matches design "5 gifts = +1 heart").
            state.giftsTowardNextHeart += 2;
            while (state.giftsTowardNextHeart >= 10)
            {
                state.giftsTowardNextHeart -= 10;
                if (state.redHearts < 10)
                {
                    state.redHearts++;
                }
                else if (state.pinkHearts < 10)
                {
                    state.pinkHearts++;
                }
                else
                {
                    state.giftsTowardNextHeart = 0;
                    break;
                }
            }

            OnRelationshipChanged?.Invoke(state.npcId);
            return true;
        }

        public bool RegisterDailyTalk(string npcId)
        {
            if (!TryGetRelationshipState(npcId, out NPCRelationshipState state) || state == null)
            {
                return false;
            }

            if (state.talkedToday)
            {
                return false;
            }

            state.talkedToday = true;

            // giftsTowardNextHeart holds progress in tenths-of-a-heart (10 = +1 heart).
            // Talk = +1 → 0.1 heart per design (max once/day).
            state.giftsTowardNextHeart += 1;
            while (state.giftsTowardNextHeart >= 10)
            {
                state.giftsTowardNextHeart -= 10;
                if (state.redHearts < 10)
                {
                    state.redHearts++;
                }
                else if (state.pinkHearts < 10)
                {
                    state.pinkHearts++;
                }
                else
                {
                    state.giftsTowardNextHeart = 0;
                    break;
                }
            }

            OnRelationshipChanged?.Invoke(state.npcId);
            return true;
        }

        public bool MarkMarried(string npcId)
        {
            if (!TryGetRelationshipState(npcId, out NPCRelationshipState state) || state == null)
            {
                return false;
            }

            if (state.married)
            {
                return false;
            }

            state.married = true;
            OnMarriageOccurred?.Invoke(state.npcId);
            OnRelationshipChanged?.Invoke(state.npcId);
            return true;
        }

        public void ResetDailyFlags()
        {
            foreach (KeyValuePair<string, NPCRelationshipState> pair in stateByNpcId)
            {
                NPCRelationshipState state = pair.Value;
                if (state == null)
                {
                    continue;
                }

                state.giftGivenToday = false;
                state.talkedToday = false;
            }
        }
    }
}
