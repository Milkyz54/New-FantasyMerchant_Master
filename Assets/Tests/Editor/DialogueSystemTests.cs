using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Integration checkpoint CP1 — verifies the dialogue + heart-event data
    /// pipeline without touching any existing system file. Mirrors the same
    /// SetUp/TearDown reset pattern used by <see cref="NPCRelationshipSystemTests"/>
    /// so these tests stay isolated from real Play Mode state.
    /// </summary>
    public class DialogueSystemTests
    {
        private GameObject relGo;
        private NPCRelationshipSystem rel;

        [SetUp]
        public void SetUp()
        {
            DestroyAllRootsWithComponent<NPCRelationshipSystem>();
            DestroyAllRootsWithComponent<HeartEventSystem>();
            ResetStaticSingletonProperty(typeof(NPCRelationshipSystem), "Instance");
            ResetStaticSingletonProperty(typeof(HeartEventSystem), "Instance");

            relGo = new GameObject("NPCRelationshipSystemHost");
            rel = relGo.AddComponent<NPCRelationshipSystem>();
            Assert.IsNotNull(NPCRelationshipSystem.Instance,
                "NPCRelationshipSystem must claim Instance for these tests.");
        }

        [TearDown]
        public void TearDown()
        {
            if (relGo != null)
            {
                Object.DestroyImmediate(relGo);
            }

            DestroyAllRootsWithComponent<NPCRelationshipSystem>();
            DestroyAllRootsWithComponent<HeartEventSystem>();
            ResetStaticSingletonProperty(typeof(NPCRelationshipSystem), "Instance");
            ResetStaticSingletonProperty(typeof(HeartEventSystem), "Instance");

            // Reset DialogueCatalog so each test starts from a fresh load + fresh
            // anti-repeat history.
            ResetStaticSingletonProperty(typeof(DialogueCatalog), "Instance",
                useBackingField: true, backingFieldName: "_instance");
        }

        // ===== DialogueCatalog tests =====

        [Test]
        public void DialogueCatalog_LoadsAllTenNpcs_FromResources()
        {
            DialogueCatalog cat = DialogueCatalog.Instance;
            Assert.IsTrue(cat.IsLoaded, "Catalog should report loaded.");
            Assert.AreEqual(DialogueDataCoverageRules.ExtendedNpcCount, cat.NpcCount,
                "Expected original 10 + P5-A extended NPC dialogue entries.");
            Assert.IsTrue(cat.HasNpc("puri"));
            Assert.IsTrue(cat.HasNpc("Niko"));
            Assert.IsTrue(cat.HasNpc("mawinie"));
            Assert.IsTrue(cat.HasNpc("ape"));
        }

        [Test]
        public void DialogueCatalog_StageFromHearts_MapsToDesignDocBuckets()
        {
            Assert.AreEqual(DialogueCatalog.Stage.Stranger,
                DialogueCatalog.StageFromHearts(0, 0, false));
            Assert.AreEqual(DialogueCatalog.Stage.Stranger,
                DialogueCatalog.StageFromHearts(2, 0, false));
            Assert.AreEqual(DialogueCatalog.Stage.Friend,
                DialogueCatalog.StageFromHearts(3, 0, false));
            Assert.AreEqual(DialogueCatalog.Stage.Friend,
                DialogueCatalog.StageFromHearts(5, 0, false));
            Assert.AreEqual(DialogueCatalog.Stage.CloseFriend,
                DialogueCatalog.StageFromHearts(6, 0, false));
            Assert.AreEqual(DialogueCatalog.Stage.CloseFriend,
                DialogueCatalog.StageFromHearts(8, 0, false));
            Assert.AreEqual(DialogueCatalog.Stage.Romantic,
                DialogueCatalog.StageFromHearts(9, 0, false));
            Assert.AreEqual(DialogueCatalog.Stage.Romantic,
                DialogueCatalog.StageFromHearts(10, 5, false));
            Assert.AreEqual(DialogueCatalog.Stage.Married,
                DialogueCatalog.StageFromHearts(10, 10, true));
        }

        [Test]
        public void DialogueCatalog_GetLine_ReturnsLineFromRequestedStage()
        {
            DialogueCatalog cat = DialogueCatalog.Instance;

            string line = cat.GetLine("puri", DialogueCatalog.Stage.Stranger);
            Assert.IsFalse(string.IsNullOrWhiteSpace(line));
            // Sample assertion: at least one of the doc lines for Puri-Stranger
            // contains "Puri" or "pharmacy" — flexible to avoid full-line equality.
            Assert.IsTrue(IsKnownPuriStrangerLine(line),
                "Returned line should come from Puri's Stranger pool. Got: " + line);
        }

        [Test]
        public void DialogueCatalog_GetLineWithRng_DoesNotRepeatConsecutively()
        {
            DialogueCatalog cat = DialogueCatalog.Instance;

            // Seeded RNG so this assertion is deterministic across machines.
            System.Random rng = new System.Random(12345);

            string prev = null;
            for (int i = 0; i < 20; i++)
            {
                string line = cat.GetLineWithRng("puri",
                    DialogueCatalog.Stage.Stranger, rng);
                Assert.IsFalse(string.IsNullOrWhiteSpace(line),
                    "Catalog should always return a non-empty line.");
                Assert.AreNotEqual(prev, line,
                    "Catalog must not repeat the same line two calls in a row.");
                prev = line;
            }
        }

        // ===== HeartEventSystem tests =====

        [Test]
        public void HeartEventSystem_QueuesMilestonesAtOrBelowCurrentRedHearts()
        {
            HeartEventSystem he = MakeHeartEventSystemAndSubscribe();

            // Push Puri up to 6 red hearts so milestones 2, 4, 6 should all queue.
            SetRedHearts("puri", 6);
            InvokePrivate(he, "EvaluateMilestonesFor", new object[] { "puri" });

            HeartEventSystem.HeartEventInfo evt1;
            Assert.IsTrue(he.TryConsumePendingEvent("puri", out evt1));
            Assert.AreEqual(2, evt1.Milestone);

            HeartEventSystem.HeartEventInfo evt2;
            Assert.IsTrue(he.TryConsumePendingEvent("puri", out evt2));
            Assert.AreEqual(4, evt2.Milestone);

            HeartEventSystem.HeartEventInfo evt3;
            Assert.IsTrue(he.TryConsumePendingEvent("puri", out evt3));
            Assert.AreEqual(6, evt3.Milestone);

            HeartEventSystem.HeartEventInfo evt4;
            Assert.IsFalse(he.TryConsumePendingEvent("puri", out evt4),
                "After consuming all queued milestones the queue should be empty.");
        }

        [Test]
        public void HeartEventSystem_FiresOnce_PerMilestone()
        {
            HeartEventSystem he = MakeHeartEventSystemAndSubscribe();

            SetRedHearts("puri", 2);
            InvokePrivate(he, "EvaluateMilestonesFor", new object[] { "puri" });

            HeartEventSystem.HeartEventInfo evt;
            Assert.IsTrue(he.TryConsumePendingEvent("puri", out evt));
            Assert.AreEqual(2, evt.Milestone);

            // Re-evaluating with the same red hearts must NOT re-queue.
            InvokePrivate(he, "EvaluateMilestonesFor", new object[] { "puri" });
            Assert.IsFalse(he.HasPendingEvent("puri"),
                "Milestone 2 has already fired; it must not re-queue on re-evaluation.");
        }

        // ===== Helpers =====

        private static bool IsKnownPuriStrangerLine(string line)
        {
            // Mirror a few snippets from the design doc / DialogueData.json — the
            // exact text is brittle so we just check for any identifying substring.
            string[] markers =
            {
                "pharmacy",
                "Dad mentioned you",
                "Don't die in the dungeon",
                "Ape's after you",
            };
            for (int i = 0; i < markers.Length; i++)
            {
                if (line.Contains(markers[i]))
                {
                    return true;
                }
            }
            return false;
        }

        private HeartEventSystem MakeHeartEventSystemAndSubscribe()
        {
            GameObject go = new GameObject("HeartEventSystemHost");
            HeartEventSystem he = go.AddComponent<HeartEventSystem>();
            // Manually subscribe + mark dataLoaded — RuntimeInitializeOnLoadMethod
            // does not fire in EditMode tests, and Update is not pumped here.
            InvokePrivate(he, "TrySubscribe", System.Array.Empty<object>());
            return he;
        }

        private void SetRedHearts(string npcId, int red)
        {
            Assert.IsTrue(rel.TryGetRelationshipState(npcId, out NPCRelationshipState state));
            state.redHearts = red;
        }

        private static void InvokePrivate(object target, string methodName, object[] args)
        {
            MethodInfo method = target.GetType().GetMethod(methodName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, "Could not find method " + methodName);
            method.Invoke(target, args);
        }

        // ===== Static singleton + scene cleanup helpers =====

        private static void DestroyAllRootsWithComponent<T>() where T : Component
        {
            T[] all = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (T c in all)
            {
                if (c == null)
                {
                    continue;
                }
                Object.DestroyImmediate(c.gameObject);
            }
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName,
            bool useBackingField = false, string backingFieldName = null)
        {
            if (useBackingField && !string.IsNullOrEmpty(backingFieldName))
            {
                FieldInfo field = type.GetField(backingFieldName,
                    BindingFlags.Static | BindingFlags.NonPublic);
                if (field != null)
                {
                    field.SetValue(null, null);
                    return;
                }
            }

            // First try a private static backing field _instance / s_instance,
            // then fall back to setting the property's setter if it exists.
            string[] candidates = { "_instance", "s_instance", "instance" };
            foreach (string c in candidates)
            {
                FieldInfo f = type.GetField(c, BindingFlags.Static | BindingFlags.NonPublic);
                if (f != null)
                {
                    f.SetValue(null, null);
                    return;
                }
            }

            PropertyInfo prop = type.GetProperty(propertyName,
                BindingFlags.Static | BindingFlags.Public);
            if (prop != null && prop.CanWrite)
            {
                prop.SetValue(null, null);
            }
        }
    }
}
