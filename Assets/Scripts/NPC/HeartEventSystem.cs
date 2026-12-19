using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Detects when a player crosses a heart milestone with an NPC (2/4/6/8/10
    /// red hearts) and queues the corresponding heart event so it plays on the
    /// player's next <c>TalkInteraction</c>. Mirrors the bridge pattern used by
    /// <c>NPCRelationshipDailyResetBridge</c> / <c>MarriageDailyGiftBridge</c>:
    /// it only reads from <see cref="NPCRelationshipSystem"/> and subscribes to
    /// <see cref="NPCRelationshipSystem.OnRelationshipChanged"/>, never
    /// mutating the existing system or its enum.
    ///
    /// Persists triggered + pending milestones to its own PlayerPrefs key
    /// (<c>FantasyMerchant.HeartEventSave.v1</c>) so progress survives Play
    /// Mode restarts and game quits.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HeartEventSystem : MonoBehaviour
    {
        public sealed class HeartEventInfo
        {
            public int Milestone;
            public string[] Lines;
        }

        private const string HostObjectName = "__HeartEventSystemHost";
        private const string ResourcesPath = "Data/HeartEventData";
        private const string PlayerPrefsKey = "FantasyMerchant.HeartEventSave.v1";

        private static readonly int[] Milestones = new[] { 2, 4, 6, 8, 10 };

        // Same probe list used by RelationshipPanel / MarriageSystem so we can
        // enumerate without touching NPCRelationshipSystem.
        private static readonly string[] KnownNpcIds = new[]
        {
            "niko", "puri", "marisa", "marin", "namisa",
            "ayumi", "astra", "rawin", "set", "mawinie"
        };

        private static HeartEventSystem _instance;
        public static HeartEventSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = UnityEngine.Object.FindFirstObjectByType<HeartEventSystem>(FindObjectsInactive.Include);
                }
                return _instance;
            }
            private set { _instance = value; }
        }

        // ===== JSON DTOs =====

        [Serializable]
        private class JsonRoot
        {
            public int version;
            public JsonNpc[] npcs;
        }

        [Serializable]
        private class JsonNpc
        {
            public string id;
            public JsonEvent[] events;
        }

        [Serializable]
        private class JsonEvent
        {
            public int milestone;
            public string[] lines;
        }

        [Serializable]
        private class SaveRoot
        {
            public int version = 1;
            public SaveEntry[] entries;
        }

        [Serializable]
        private class SaveEntry
        {
            public string npcId;
            public int[] triggered;
            public int[] pending;
        }

        // ===== Internal state =====

        // npcId → (milestone → lines)
        private readonly Dictionary<string, Dictionary<int, string[]>> eventsByNpc =
            new Dictionary<string, Dictionary<int, string[]>>(StringComparer.OrdinalIgnoreCase);

        // npcId → set of milestones already shown (persisted)
        private readonly Dictionary<string, HashSet<int>> triggeredByNpc =
            new Dictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase);

        // npcId → queue of milestones waiting to be consumed (persisted)
        private readonly Dictionary<string, Queue<int>> pendingByNpc =
            new Dictionary<string, Queue<int>>(StringComparer.OrdinalIgnoreCase);

        private bool dataLoaded;
        private bool saveLoaded;
        private bool subscribed;
        private NPCRelationshipSystem trackedSystem;

        // ===== Bootstrap =====

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntimeHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<HeartEventSystem>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;

            LoadDataFromResources();
        }

        private void OnDisable()
        {
            if (trackedSystem != null)
            {
                trackedSystem.OnRelationshipChanged -= HandleRelationshipChanged;
                trackedSystem = null;
            }
            subscribed = false;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                SaveToPrefs();
            }
        }

        private void OnApplicationQuit()
        {
            SaveToPrefs();
        }

        private void Update()
        {
            // Subscribe lazily — NPCRelationshipSystem.Instance may not exist
            // on the first frame depending on bootstrap order.
            if (!subscribed)
            {
                TrySubscribe();
            }

            // Load PlayerPrefs only after the relationship system is up so we
            // can safely re-evaluate pending milestones against current state.
            if (subscribed && !saveLoaded)
            {
                LoadFromPrefs();
                saveLoaded = true;

                // Rescan current state — covers the case where the player
                // already crossed a milestone in a previous session before this
                // bridge was alive.
                RescanAllNpcs();
            }
        }

        // ===== Public API =====

        /// <summary>
        /// Pops the next queued heart event for <paramref name="npcId"/>, marks
        /// it triggered, persists, and returns true. Returns false when no
        /// event is queued. Callers MUST display the returned event before the
        /// next call.
        /// </summary>
        public bool TryConsumePendingEvent(string npcId, out HeartEventInfo info)
        {
            info = null;
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return false;
            }

            string key = npcId.Trim();
            if (!pendingByNpc.TryGetValue(key, out Queue<int> queue) || queue == null || queue.Count == 0)
            {
                return false;
            }

            int milestone = queue.Dequeue();

            if (!triggeredByNpc.TryGetValue(key, out HashSet<int> done) || done == null)
            {
                done = new HashSet<int>();
                triggeredByNpc[key] = done;
            }
            done.Add(milestone);

            string[] lines = ResolveEventLines(key, milestone);
            info = new HeartEventInfo { Milestone = milestone, Lines = lines };

            SaveToPrefs();
            return true;
        }

        public bool HasPendingEvent(string npcId)
        {
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return false;
            }

            return pendingByNpc.TryGetValue(npcId.Trim(), out Queue<int> q) && q != null && q.Count > 0;
        }

        // ===== Subscription + scanning =====

        private void TrySubscribe()
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            rel.OnRelationshipChanged += HandleRelationshipChanged;
            trackedSystem = rel;
            subscribed = true;
        }

        private void HandleRelationshipChanged(string npcId)
        {
            EvaluateMilestonesFor(npcId);
        }

        private void RescanAllNpcs()
        {
            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                EvaluateMilestonesFor(KnownNpcIds[i]);
            }
        }

        /// <summary>
        /// Idempotent milestone check. For every milestone the NPC has crossed,
        /// ensures it is either already triggered or queued. Never re-queues a
        /// milestone that was already shown to the player.
        /// </summary>
        private void EvaluateMilestonesFor(string npcId)
        {
            // Lazy-load guard: EditMode tests sometimes skip Awake when adding
            // this component, so dataLoaded would remain false and the entire
            // milestone scan would no-op. Mirroring the EnsureInitialized
            // pattern used by NPCRelationshipSystem keeps the test-only path
            // robust without changing runtime behavior (LoadDataFromResources
            // is a no-op once dataLoaded is true).
            if (!dataLoaded)
            {
                LoadDataFromResources();
            }

            if (!dataLoaded || string.IsNullOrWhiteSpace(npcId))
            {
                return;
            }

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            string key = npcId.Trim();
            int red = Mathf.Clamp(rel.GetRedHearts(key), 0, 10);

            // Heart milestone count is based on red hearts (the design doc lists
            // events at 2/4/6/8/10 ❤, with 10 being the proposal unlock).
            if (red <= 0)
            {
                return;
            }

            HashSet<int> triggered = GetOrCreateTriggeredSet(key);
            Queue<int> pending = GetOrCreatePendingQueue(key);

            for (int m = 0; m < Milestones.Length; m++)
            {
                int milestone = Milestones[m];
                if (red < milestone)
                {
                    continue;
                }

                if (triggered.Contains(milestone))
                {
                    continue;
                }

                if (QueueContains(pending, milestone))
                {
                    continue;
                }

                pending.Enqueue(milestone);
                SaveToPrefs();

                Debug.Log("[HeartEventSystem] Queued event '" + key + "' milestone " + milestone + ".");
            }
        }

        private HashSet<int> GetOrCreateTriggeredSet(string key)
        {
            if (!triggeredByNpc.TryGetValue(key, out HashSet<int> set) || set == null)
            {
                set = new HashSet<int>();
                triggeredByNpc[key] = set;
            }
            return set;
        }

        private Queue<int> GetOrCreatePendingQueue(string key)
        {
            if (!pendingByNpc.TryGetValue(key, out Queue<int> q) || q == null)
            {
                q = new Queue<int>();
                pendingByNpc[key] = q;
            }
            return q;
        }

        private static bool QueueContains(Queue<int> queue, int value)
        {
            if (queue == null)
            {
                return false;
            }
            foreach (int v in queue)
            {
                if (v == value)
                {
                    return true;
                }
            }
            return false;
        }

        // ===== Data load =====

        private void LoadDataFromResources()
        {
            if (dataLoaded)
            {
                return;
            }

            TextAsset asset = Resources.Load<TextAsset>(ResourcesPath);
            if (asset == null)
            {
                Debug.LogWarning("[HeartEventSystem] Could not load Resources/" + ResourcesPath
                    + " — heart events will be empty.");
                dataLoaded = false;
                return;
            }

            JsonRoot root;
            try
            {
                root = JsonUtility.FromJson<JsonRoot>(asset.text);
            }
            catch (Exception ex)
            {
                Debug.LogError("[HeartEventSystem] JSON parse failed: " + ex.Message);
                return;
            }

            if (root == null || root.npcs == null)
            {
                Debug.LogWarning("[HeartEventSystem] HeartEventData missing or empty.");
                return;
            }

            for (int i = 0; i < root.npcs.Length; i++)
            {
                JsonNpc n = root.npcs[i];
                if (n == null || string.IsNullOrWhiteSpace(n.id) || n.events == null)
                {
                    continue;
                }

                Dictionary<int, string[]> map = new Dictionary<int, string[]>();
                for (int e = 0; e < n.events.Length; e++)
                {
                    JsonEvent je = n.events[e];
                    if (je == null || je.lines == null || je.lines.Length == 0)
                    {
                        continue;
                    }
                    map[je.milestone] = je.lines;
                }

                if (map.Count > 0)
                {
                    eventsByNpc[n.id.Trim()] = map;
                }
            }

            dataLoaded = eventsByNpc.Count > 0;
            Debug.Log("[HeartEventSystem] Loaded heart events for " + eventsByNpc.Count + " NPCs.");
        }

        private string[] ResolveEventLines(string npcId, int milestone)
        {
            if (eventsByNpc.TryGetValue(npcId, out Dictionary<int, string[]> map)
                && map != null
                && map.TryGetValue(milestone, out string[] lines)
                && lines != null
                && lines.Length > 0)
            {
                return lines;
            }

            return new[] { "(Heart event " + milestone + " — no text defined.)" };
        }

        // ===== Persistence =====

        private void LoadFromPrefs()
        {
            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                return;
            }

            string json = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            SaveRoot root;
            try
            {
                root = JsonUtility.FromJson<SaveRoot>(json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[HeartEventSystem] Save parse failed: " + ex.Message);
                return;
            }

            if (root == null || root.entries == null)
            {
                return;
            }

            int restored = 0;
            for (int i = 0; i < root.entries.Length; i++)
            {
                SaveEntry e = root.entries[i];
                if (e == null || string.IsNullOrWhiteSpace(e.npcId))
                {
                    continue;
                }

                string key = e.npcId.Trim();
                if (e.triggered != null)
                {
                    HashSet<int> set = GetOrCreateTriggeredSet(key);
                    for (int t = 0; t < e.triggered.Length; t++)
                    {
                        set.Add(e.triggered[t]);
                    }
                }

                if (e.pending != null)
                {
                    Queue<int> q = GetOrCreatePendingQueue(key);
                    for (int t = 0; t < e.pending.Length; t++)
                    {
                        if (!QueueContains(q, e.pending[t]))
                        {
                            q.Enqueue(e.pending[t]);
                        }
                    }
                }
                restored++;
            }

            Debug.Log("[HeartEventSystem] Restored " + restored + " NPC heart-event entries.");
        }

        private void SaveToPrefs()
        {
            List<SaveEntry> entries = new List<SaveEntry>();
            HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string k in triggeredByNpc.Keys)
            {
                ids.Add(k);
            }
            foreach (string k in pendingByNpc.Keys)
            {
                ids.Add(k);
            }

            foreach (string id in ids)
            {
                int[] triggered = triggeredByNpc.TryGetValue(id, out HashSet<int> set) && set != null
                    ? ToArray(set)
                    : Array.Empty<int>();
                int[] pending = pendingByNpc.TryGetValue(id, out Queue<int> q) && q != null
                    ? q.ToArray()
                    : Array.Empty<int>();

                entries.Add(new SaveEntry
                {
                    npcId = id,
                    triggered = triggered,
                    pending = pending,
                });
            }

            SaveRoot root = new SaveRoot { version = 1, entries = entries.ToArray() };
            string json = JsonUtility.ToJson(root);
            PlayerPrefs.SetString(PlayerPrefsKey, json);
            PlayerPrefs.Save();
        }

        private static int[] ToArray(HashSet<int> set)
        {
            int[] arr = new int[set.Count];
            int i = 0;
            foreach (int v in set)
            {
                arr[i++] = v;
            }
            return arr;
        }

        // ===== Debug helpers =====

        [ContextMenu("Reset Heart Event Save")]
        private void DebugResetSave()
        {
            ClearSavedAndLiveState();
            Debug.Log("[HeartEventSystem] Reset all heart-event state. Restart Play Mode for fresh evaluation.");
        }

        /// <summary>The body above, callable by New Game: events seen in the last run would never play again.</summary>
        public void ClearSavedAndLiveState()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();
            triggeredByNpc.Clear();
            pendingByNpc.Clear();
        }

        /// <summary>
        /// Forces a milestone evaluation for every known NPC. Useful for
        /// debug paths that mutate <c>state.redHearts</c> directly (e.g.
        /// <c>MarriageSystem.Setup Test Scenario</c>) and therefore bypass
        /// the <see cref="NPCRelationshipSystem.OnRelationshipChanged"/>
        /// event hook this system normally subscribes to.
        /// </summary>
        [ContextMenu("Force Evaluate All Milestones")]
        private void DebugForceEvaluateAll()
        {
            if (!dataLoaded)
            {
                LoadDataFromResources();
            }
            if (!saveLoaded)
            {
                LoadFromPrefs();
            }

            int queued = 0;
            int before;
            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                string id = KnownNpcIds[i];
                before = pendingByNpc.TryGetValue(id, out Queue<int> q) && q != null ? q.Count : 0;
                EvaluateMilestonesFor(id);
                int after = pendingByNpc.TryGetValue(id, out q) && q != null ? q.Count : 0;
                queued += Mathf.Max(0, after - before);
            }
            Debug.Log("[HeartEventSystem] Force-evaluated all NPCs. New milestones queued this run: " + queued
                + ". Use 'Diagnose Heart Event Status' for full state.");
        }

        [ContextMenu("Diagnose Heart Event Status")]
        private void DebugDiagnose()
        {
            Debug.Log("[HeartEventSystem] === Diagnose === dataLoaded=" + dataLoaded
                + " saveLoaded=" + saveLoaded
                + " subscribed=" + subscribed
                + " eventsByNpc=" + eventsByNpc.Count);
            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                string id = KnownNpcIds[i];
                int red = NPCRelationshipSystem.Instance != null
                    ? NPCRelationshipSystem.Instance.GetRedHearts(id)
                    : -1;
                string trig = triggeredByNpc.TryGetValue(id, out HashSet<int> t) && t != null
                    ? string.Join(",", t)
                    : "-";
                string pend = pendingByNpc.TryGetValue(id, out Queue<int> q) && q != null
                    ? string.Join(",", q)
                    : "-";
                Debug.Log("[HeartEventSystem] " + id + " red=" + red + " triggered={" + trig + "} pending={" + pend + "}");
            }
        }
    }
}
