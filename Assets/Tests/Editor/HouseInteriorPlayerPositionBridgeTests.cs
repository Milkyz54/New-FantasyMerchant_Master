using FantasyMerchant.House;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HouseInteriorPlayerPositionBridgeTests
    {
        [Test]
        public void SnapPlayerToWorld_SyncsRigidbody2DPosition()
        {
            var go = new GameObject("Player_SnapTest");
            go.tag = "Player";
            var rb = go.AddComponent<Rigidbody2D>();
            PlayerStats stats = go.AddComponent<PlayerStats>();
            go.AddComponent<PlayerController>();
            PlayerStats.SetRuntimeInstance(stats);
            rb.position = new Vector2(-1.5f, -1.8f);

            const float interiorY = 421f;
            HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(new Vector3(0f, interiorY, 0f));

            Assert.AreEqual(interiorY, rb.position.y, 0.001f);
            Assert.AreEqual(interiorY, go.transform.position.y, 0.001f);

            Object.DestroyImmediate(go);
        }
    }
}
