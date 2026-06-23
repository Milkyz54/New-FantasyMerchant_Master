using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Clears DDOL UI hosts that can stall <see cref="SleepSaveOrderingTests"/> UnityTests.</summary>
    public static class SleepEditModeTestIsolationRules
    {
        public static void PurgeTransientSleepTestHosts()
        {
            PurgeType<CoachMarkSystem>();
            PurgeType<CoachMarkRuntimeBridge>();
            PurgeType<CoachMarkSceneListenBridge>();
            PurgeType<SleepSequence>();
            ResetSleepSequenceStaticInstance();
            PurgeType<DailySummaryPanel>();
            PurgeType<DailyCycleSystem>();
            PurgeType<ErrorModalController>();
        }

        private static void ResetSleepSequenceStaticInstance()
        {
            FieldInfo field = typeof(SleepSequence).GetField(
                "_instance",
                BindingFlags.Static | BindingFlags.NonPublic);
            field?.SetValue(null, null);
        }

        private static void PurgeType<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && found[i].gameObject != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }
        }
    }
}
