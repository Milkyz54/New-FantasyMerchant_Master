using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonItemPickupFloorChangeCleanupBridgeTests
    {
        private readonly System.Collections.Generic.List<GameObject> _created = new System.Collections.Generic.List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                {
                    Object.DestroyImmediate(_created[i]);
                }
            }

            _created.Clear();
        }

        [Test]
        public void ClearPickupsOnFloorTransition_DestroysAllDungeonItemPickups()
        {
            _created.Add(CreatePickup("Drop_A"));
            _created.Add(CreatePickup("Drop_B"));

            DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();

            Assert.AreEqual(0, Object.FindObjectsByType<DungeonItemPickup>(FindObjectsSortMode.None).Length);
        }

        private GameObject CreatePickup(string name)
        {
            GameObject go = new GameObject(name);
            go.AddComponent<DungeonItemPickup>();
            return go;
        }
    }
}
