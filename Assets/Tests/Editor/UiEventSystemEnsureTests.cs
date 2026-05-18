using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UiEventSystemEnsureTests
    {
        [SetUp]
        public void SetUp()
        {
            DestroyAllEventSystems();
        }

        [TearDown]
        public void TearDown()
        {
            DestroyAllEventSystems();
        }

        [Test]
        public void EnsureExists_CreatesEventSystemWhenMissing()
        {
            Assert.IsNull(Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include));
            UiEventSystemEnsure.EnsureExists();
            Assert.IsNotNull(Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include));
        }

        private static void DestroyAllEventSystems()
        {
            EventSystem[] systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] != null)
                {
                    Object.DestroyImmediate(systems[i].gameObject);
                }
            }
        }
    }
}
