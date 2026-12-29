using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Persists every <see cref="NPCRelationshipState"/> (and marriage flag) to
    /// <see cref="PlayerPrefs"/> so relationship + marriage progress survives
    /// Play Mode restarts and game-quit cycles.
    ///
    /// Lives in its own file so neither <see cref="NPCRelationshipSystem"/> nor
    /// <see cref="MarriageSystem"/> needs to know about persistence:
    ///   • Load — populated lazily on first frame where NPCData is loaded.
    ///   • Save — fires on every <c>OnRelationshipChanged</c> / <c>OnMarriageOccurred</c>
    ///            plus <c>OnApplicationPause(true)</c> and <c>OnApplicationQuit</c>.
    ///   • Marriage rehydration — restoring <c>state.married = true</c> lets
    ///     <see cref="MarriageSystem.GetMarriedNpcId"/> auto-resolve its spouse on
    ///     next access (no MarriageSystem field touched).
    /// Stores under a separate PlayerPrefs key from the main SaveSystem, so this
    /// integration does not modify <see cref="FantasyMerchant.Core.SaveSystem"/>
    /// or <see cref="FantasyMerchant.Core.GameSaveFile"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NPCRelationshipSaveBridge : MonoBehaviour
    {
        private const string HostObjectName = "__NPCRelationshipSaveBridge";
        private const string PlayerPrefsKey = "FantasyMerchant.NPCRelationshipSave.v1";

        // Mirrors RelationshipPanel + MarriageSystem since NPCRelationshipSystem
        // exposes no enumeration API. Probing each id via TryGetRelationshipState
        // is enough to round-trip the full design list of 10 NPCs.
        private static readonly string[] KnownNpcIds = new[]
        {
            "niko", "puri", "marisa", "marin", "namisa",
            "ayumi", "astra", "rawin", "set", "mawinie", "plum_lian", "plum_jun", "plum_yushan"
        };

        [Serializable]
        private class SaveRoot
        {
            public int version = 1;
            public StateRecord[] states;
        }

        [Serializable]
        private class StateRecord
        {
            public string npcId;
            public int redHearts;
            public int pinkHearts;
            public int giftsTowardNextHeart;
            public bool giftGivenToday;
            public bool talkedToday;
            public bool married;
            public int spouseGiftDay;
        }

        private bool loaded;
        private bool subscribed;
        private NPCRelationshipSystem trackedSystem;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<NPCRelationshipSaveBridge>();
        }

        private void Update()
        {
            if (!loaded)
            {
                TryLoad();
            }

            if (loaded && !subscribed)
            {
                TrySubscribe();
            }
        }

        private void OnDisable()
        {
            if (trackedSystem != null)
            {
                trackedSystem.OnRelationshipChanged -= HandleRelationshipChanged;
                trackedSystem.OnDailyStateChanged -= Save;
            }

            trackedSystem = null;
            subscribed = false;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                Save();
            }
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        private void TryLoad()
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            // Confirm NPCData.json finished loading before we apply (otherwise
            // TryGetRelationshipState() refuses because the id isn't in the dict).
            if (!rel.TryGetNPCData(KnownNpcIds[0], out _))
            {
                return;
            }

            // Mark loaded BEFORE applying to guard against accidental re-entry.
            loaded = true;

            if (!PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                Debug.Log("[NPCRelationshipSaveBridge] No save key found — fresh start.");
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
                Debug.LogWarning("[NPCRelationshipSaveBridge] Save parse failed: " + ex.Message);
                return;
            }

            if (root == null || root.states == null)
            {
                return;
            }

            int applied = 0;
            for (int i = 0; i < root.states.Length; i++)
            {
                StateRecord r = root.states[i];
                if (r == null || string.IsNullOrWhiteSpace(r.npcId))
                {
                    continue;
                }

                if (!rel.TryGetRelationshipState(r.npcId, out NPCRelationshipState state) || state == null)
                {
                    continue;
                }

                state.redHearts = Mathf.Clamp(r.redHearts, 0, 10);
                bool dateable = rel.TryGetNPCData(r.npcId, out var data) && data.dateable;
                state.pinkHearts = dateable ? Mathf.Clamp(r.pinkHearts, 0, 10) : 0;
                state.giftsTowardNextHeart = Mathf.Clamp(r.giftsTowardNextHeart, 0, 9);
                state.giftGivenToday = r.giftGivenToday;
                state.talkedToday = r.talkedToday;
                state.married = dateable && r.married;
                state.spouseGiftDay = Mathf.Max(0, r.spouseGiftDay);
                applied++;
            }

            Debug.Log("[NPCRelationshipSaveBridge] Restored " + applied + " NPC relationship states from save.");
        }

        private void TrySubscribe()
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            rel.OnRelationshipChanged += HandleRelationshipChanged;
            rel.OnDailyStateChanged += Save;
            trackedSystem = rel;
            subscribed = true;
        }

        private void HandleRelationshipChanged(string _)
        {
            Save();
        }

        internal static void FlushRelationships()
        {
            var bridge=FindFirstObjectByType<NPCRelationshipSaveBridge>();
            if(bridge)bridge.Save();
        }

        private void Save()
        {
            if (!loaded) return; // Never overwrite a profile before the first load.
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            List<StateRecord> records = new List<StateRecord>(KnownNpcIds.Length);
            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                string id = KnownNpcIds[i];
                if (!rel.TryGetRelationshipState(id, out NPCRelationshipState state) || state == null)
                {
                    continue;
                }

                records.Add(new StateRecord
                {
                    npcId = id,
                    redHearts = state.redHearts,
                    pinkHearts = state.pinkHearts,
                    giftsTowardNextHeart = state.giftsTowardNextHeart,
                    giftGivenToday = state.giftGivenToday,
                    talkedToday = state.talkedToday,
                    married = state.married,
                    spouseGiftDay = state.spouseGiftDay,
                });
            }

            SaveRoot root = new SaveRoot { version = 1, states = records.ToArray() };
            string json = JsonUtility.ToJson(root);
            PlayerPrefs.SetString(PlayerPrefsKey, json);
            PlayerPrefs.Save();
        }

        // Editor / debugging helper.
        //
        // Wiping only PlayerPrefs is insufficient because the live
        // NPCRelationshipSystem still holds Married/heart data in memory; on
        // Play Mode stop the auto-save in OnApplicationQuit would re-persist
        // that stale data. So in addition to deleting the key we zero out the
        // mutable fields of every known NPCRelationshipState the bridge owns.
        [ContextMenu("Clear NPC Relationship Save")]
        private void DebugClearSave()
        {
            ClearSavedAndLiveState();
        }

        /// <summary>
        /// The body above, callable by New Game. A fresh profile that keeps <c>married = true</c>
        /// lets MarriageSystem.GetMarriedNpcId resolve the last run's spouse, and the day-1
        /// conclusion then reports a daily gift from someone the player never met.
        /// </summary>
        public static void ClearSavedAndLiveState()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsKey);
            PlayerPrefs.Save();

            int reset = 0;
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel != null)
            {
                for (int i = 0; i < KnownNpcIds.Length; i++)
                {
                    string id = KnownNpcIds[i];
                    if (!rel.TryGetRelationshipState(id, out NPCRelationshipState state) || state == null)
                    {
                        continue;
                    }

                    state.redHearts = 0;
                    state.pinkHearts = 0;
                    state.giftsTowardNextHeart = 0;
                    state.giftGivenToday = false;
                    state.talkedToday = false;
                    state.married = false;
                    state.spouseGiftDay = 0;
                    reset++;
                }
            }

            Debug.Log("[NPCRelationshipSaveBridge] Save key cleared + reset " + reset
                + " NPC in-memory states. Spouse will be resolved from current relationship state.");
        }

        [ContextMenu("Force Save Now")]
        private void DebugForceSave()
        {
            Save();
            Debug.Log("[NPCRelationshipSaveBridge] Force-saved current state.");
        }
    }
}
