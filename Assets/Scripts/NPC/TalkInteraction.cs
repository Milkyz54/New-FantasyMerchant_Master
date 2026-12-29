using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Press <c>T</c> near a dateable / family NPC → triggers
    /// <see cref="NPCRelationshipSystem.RegisterDailyTalk"/> (+0.1 heart, capped
    /// once per day) and pops the matching dialogue line in
    /// <see cref="DialoguePanel"/>. If <see cref="HeartEventSystem"/> has a
    /// pending milestone event queued for that NPC the panel shows the heart
    /// event banner instead — design choice (A) from plan.
    ///
    /// Discovers NPC GameObjects by scanning live <see cref="GiftInteraction"/>
    /// components in the scene (same reflection trick as
    /// <c>ProposeInteraction</c>) so no Hierarchy wiring is required and the
    /// existing NPC GameObjects stay untouched.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TalkInteraction : MonoBehaviour
    {
        private const string HostObjectName = "__TalkInteractionHost";

        [SerializeField] private KeyCode talkKey = KeyCode.T;
        [SerializeField] private float interactionRange = 2.5f;
        [SerializeField] private float npcResolveIntervalSeconds = 0.5f;

        private Transform playerTransform;
        private readonly Dictionary<string, Transform> npcTransformCache =
            new Dictionary<string, Transform>(System.StringComparer.OrdinalIgnoreCase);
        private float nextResolveTime;

        // GiftInteraction.npcId is a private serialized field — read via reflection
        // (same approach already proven inside ProposeInteraction).
        private static readonly FieldInfo GiftInteractionNpcIdField =
            typeof(GiftInteraction).GetField("npcId",
                BindingFlags.NonPublic | BindingFlags.Instance);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<TalkInteraction>();
        }

        private void Awake()
        {
            TryResolvePlayer();
            // Warm the catalog up early so the first T press is responsive.
            _ = DialogueCatalog.Instance;
        }

        private void Update()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return;
            }

            // Do not steal input while a dialogue or any other modal is up.
            if (DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen)
            {
                return;
            }

            if (playerTransform == null)
            {
                TryResolvePlayer();
            }

            if (Time.time >= nextResolveTime)
            {
                nextResolveTime = Time.time + npcResolveIntervalSeconds;
                ResolveNpcs();
            }

            if (!FantasyMerchant.UI.ShortcutKeys.Down(talkKey))
            {
                return;
            }

            string nearbyId = FindClosestNpcId();
            if (string.IsNullOrEmpty(nearbyId))
            {
                return;
            }

            TryTalkTo(nearbyId);
        }

        // ===== Talk flow =====

        private void TryTalkTo(string npcId)
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                Debug.LogWarning("[TalkInteraction] NPCRelationshipSystem.Instance is null.");
                return;
            }

            // RegisterDailyTalk returns false when the player already talked to
            // this NPC today — surface that to the console so testing is easy.
            bool talked = rel.RegisterDailyTalk(npcId);
            string displayName = ResolveDisplayName(npcId);

            if (!talked)
            {
                Debug.Log("[TalkInteraction] Already talked to " + displayName + " today.");
                // Show last-known dialogue too so the player still gets some feedback.
                ShowRegularDialogueFor(npcId, displayName);
                return;
            }

            // Heart event takes precedence over regular dialogue.
            if (DialoguePanel.Instance != null && HeartEventSystem.Instance != null
                && HeartEventSystem.Instance.TryConsumePendingEvent(npcId, out HeartEventSystem.HeartEventInfo evt)
                && evt != null)
            {
                PauseWanderForNpc(npcId);
                DialoguePanel panel = DialoguePanel.Instance;
                if (panel != null)
                {
                    panel.ShowHeartEvent(displayName, evt.Lines, evt.Milestone);
                    KeepNear(panel, npcId);
                }
                Debug.Log("[TalkInteraction] Heart event fired for " + displayName + " (milestone " + evt.Milestone + ").");
                return;
            }

            ShowRegularDialogueFor(npcId, displayName);
        }

        private void ShowRegularDialogueFor(string npcId, string displayName)
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            int red = rel != null ? rel.GetRedHearts(npcId) : 0;
            int pink = rel != null ? rel.GetPinkHearts(npcId) : 0;
            bool married = false;
            if (rel != null
                && rel.TryGetRelationshipState(npcId, out NPCRelationshipState state)
                && state != null)
            {
                married = state.married;
            }

            DialogueCatalog.Stage stage = DialogueCatalog.StageFromHearts(red, pink, married);
            if (rel != null && rel.TryGetNPCData(npcId, out var data) && !data.dateable
                && (stage == DialogueCatalog.Stage.Romantic || stage == DialogueCatalog.Stage.Married))
                stage = DialogueCatalog.Stage.CloseFriend;
            string line = DialogueCatalog.Instance.GetLine(npcId, stage);
            if (string.IsNullOrWhiteSpace(line))
            {
                line = "...";
            }

            if(npcId=="marisa") line=LanternNews.WithStall(line);
            PauseWanderForNpc(npcId);
            DialoguePanel panel = DialoguePanel.Instance;
            if (panel != null)
            {
                panel.ShowDialogue(displayName, line);
                KeepNear(panel, npcId);
            }
        }

        private void KeepNear(DialoguePanel panel, string npcId)
        {
            if (npcTransformCache.TryGetValue(npcId.Trim(), out Transform npc))
            {
                WindowReach.Keep(npc, () => panel != null && panel.IsOpen, panel.Close);
            }
        }

        private void PauseWanderForNpc(string npcId)
        {
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return;
            }

            if (npcTransformCache.TryGetValue(npcId.Trim(), out Transform npcTransform))
            {
                NpcSocialInteractWanderPauseBridge.OnDialogueOpened(npcTransform);
            }
        }

        // ===== Player + NPC resolve =====

        private void TryResolvePlayer()
        {
            if (PlayerStats.Instance != null)
            {
                playerTransform = PlayerStats.Instance.transform;
                return;
            }

            PlayerStats stats = UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
            if (stats != null)
            {
                playerTransform = stats.transform;
            }
        }

        private void ResolveNpcs()
        {
            if (GiftInteractionNpcIdField == null)
            {
                return;
            }

            GiftInteraction[] gifters = UnityEngine.Object.FindObjectsByType<GiftInteraction>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (gifters == null)
            {
                return;
            }

            for (int g = 0; g < gifters.Length; g++)
            {
                GiftInteraction gi = gifters[g];
                if (gi == null)
                {
                    continue;
                }

                string id = GiftInteractionNpcIdField.GetValue(gi) as string;
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                npcTransformCache[id.Trim()] = gi.transform;
            }
        }

        private string FindClosestNpcId()
        {
            if (playerTransform == null)
            {
                return null;
            }

            string bestId = null;
            float bestDist = float.MaxValue;

            foreach (KeyValuePair<string, Transform> kvp in npcTransformCache)
            {
                Transform t = kvp.Value;
                if (t == null)
                {
                    continue;
                }

                float d = Vector3.Distance(playerTransform.position, t.position);
                if (d > interactionRange)
                {
                    continue;
                }

                if (d < bestDist)
                {
                    bestDist = d;
                    bestId = kvp.Key;
                }
            }

            return bestId;
        }

        private static string ResolveDisplayName(string npcId)
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel != null
                && rel.TryGetNPCData(npcId, out NPCData data)
                && data != null
                && !string.IsNullOrWhiteSpace(data.nameEn))
            {
                return data.nameEn;
            }
            return string.IsNullOrWhiteSpace(npcId) ? "?" : npcId;
        }

        // ===== Debug helpers =====

        [ContextMenu("Diagnose Talk Status")]
        private void DebugDiagnose()
        {
            TryResolvePlayer();
            ResolveNpcs();

            Debug.Log("[TalkInteraction] === Diagnose === player="
                + (playerTransform != null ? playerTransform.position.ToString("F2") : "<null>")
                + " talkKey=" + talkKey
                + " range=" + interactionRange
                + " npcsCached=" + npcTransformCache.Count
                + " panelOpen=" + (DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen));

            foreach (KeyValuePair<string, Transform> kvp in npcTransformCache)
            {
                float d = (kvp.Value != null && playerTransform != null)
                    ? Vector3.Distance(playerTransform.position, kvp.Value.position)
                    : -1f;
                Debug.Log("[TalkInteraction] " + kvp.Key
                    + " transform=" + (kvp.Value != null ? "OK" : "NULL")
                    + " dist=" + d.ToString("F2")
                    + " inRange=" + (d >= 0f && d <= interactionRange));
            }
        }

        /// <summary>
        /// Logs the hidden tenths-of-a-heart progress counter for every NPC.
        /// Useful for verifying CP3 — single Talk adds +0.1 heart which never
        /// shows in the integer-rounded UI until 10 talks accumulate to +1.
        /// </summary>
        [ContextMenu("Diagnose Talk Progress (tenths-of-a-heart)")]
        private void DebugDiagnoseTalkProgress()
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                Debug.Log("[TalkInteraction] NPCRelationshipSystem.Instance is null.");
                return;
            }

            string[] knownIds =
            {
                "niko", "puri", "marisa", "marin", "namisa",
                "ayumi", "astra", "rawin", "set", "mawinie"
            };

            for (int i = 0; i < knownIds.Length; i++)
            {
                string id = knownIds[i];
                if (!rel.TryGetRelationshipState(id, out NPCRelationshipState state) || state == null)
                {
                    continue;
                }

                float fractional = state.giftsTowardNextHeart / 10f;
                DialogueCatalog.Stage stage = DialogueCatalog.StageFromHearts(
                    state.redHearts, state.pinkHearts, state.married);

                Debug.Log("[TalkInteraction] " + id
                    + " red=" + state.redHearts + "/10"
                    + " pink=" + state.pinkHearts + "/10"
                    + " progress=" + state.giftsTowardNextHeart + "/10 (= +" + fractional.ToString("F1") + " heart pending)"
                    + " stage=" + stage
                    + " talkedToday=" + state.talkedToday
                    + " giftToday=" + state.giftGivenToday);
            }
        }

        /// <summary>
        /// Dumps all dialogue lines registered for the requested NPC and the
        /// stage that will be used right now. Helps verify that a Romantic
        /// stage line actually came from the Romantic bucket (e.g. Puri's
        /// tsundere-style lines that read like friendship).
        /// </summary>
        [ContextMenu("Diagnose Dialogue Pool For Puri")]
        private void DebugDumpPuriDialogue()
        {
            DumpDialoguePoolFor("puri");
        }

        private void DumpDialoguePoolFor(string npcId)
        {
            DialogueCatalog catalog = DialogueCatalog.Instance;
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (catalog == null || rel == null)
            {
                Debug.Log("[TalkInteraction] DialogueCatalog or NPCRelationshipSystem not ready.");
                return;
            }
            if (!rel.TryGetRelationshipState(npcId, out NPCRelationshipState state) || state == null)
            {
                Debug.Log("[TalkInteraction] No relationship state for " + npcId);
                return;
            }

            DialogueCatalog.Stage stage = DialogueCatalog.StageFromHearts(
                state.redHearts, state.pinkHearts, state.married);

            string[] pool = catalog.GetLinesForStage(npcId, stage);
            Debug.Log("[TalkInteraction] Dialogue pool for " + npcId
                + " stage=" + stage
                + " (red=" + state.redHearts + " pink=" + state.pinkHearts + " married=" + state.married + ")"
                + " count=" + (pool != null ? pool.Length : 0));
            if (pool == null) return;
            for (int i = 0; i < pool.Length; i++)
            {
                Debug.Log("[TalkInteraction]   [" + (i + 1) + "/" + pool.Length + "] " + pool[i]);
            }
        }
    }
}
