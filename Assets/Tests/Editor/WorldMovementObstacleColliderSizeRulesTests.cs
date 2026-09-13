using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC-TAG STEP 2 — obstacle solid colliders must hug the sprite. The first NC pass capped them at
    /// 0.6 local units, which left the hero walking through most of every building's visual footprint.
    /// </summary>
    public class WorldMovementObstacleColliderSizeRulesTests
    {
        [Test]
        public void ResolveSolidLocalSize_UnitSprite_HugsSprite()
        {
            Vector2 size = WorldMovementObstacleColliderSizeRules.ResolveSolidLocalSize("House", Vector2.one);

            Assert.AreEqual(WorldMovementObstacleColliderSizeRules.SpriteFitRatio, size.x, 0.0001f);
            Assert.AreEqual(WorldMovementObstacleColliderSizeRules.SpriteFitRatio, size.y, 0.0001f);
        }

        [Test]
        public void ResolveSolidLocalSize_LargeSprite_IsNotCappedAtLegacyCore()
        {
            Vector2 size = WorldMovementObstacleColliderSizeRules.ResolveSolidLocalSize(
                "Warehouse", new Vector2(3f, 2f));

            Assert.Greater(size.x, WorldMovementObstacleColliderSizeRules.WalkableCoreMaxLocalSize,
                "A 3-unit sprite must block more than the legacy 0.6 core.");
            Assert.AreEqual(2f * WorldMovementObstacleColliderSizeRules.SpriteFitRatio, size.y, 0.0001f);
        }

        [Test]
        public void ResolveSolidLocalSize_TinySprite_KeepsMinimum()
        {
            Vector2 size = WorldMovementObstacleColliderSizeRules.ResolveSolidLocalSize(
                "Well", new Vector2(0.05f, 0.05f));

            Assert.AreEqual(WorldMovementObstacleColliderSizeRules.MinSolidLocalSize, size.x, 0.0001f);
            Assert.AreEqual(WorldMovementObstacleColliderSizeRules.MinSolidLocalSize, size.y, 0.0001f);
        }

        [Test]
        public void ResolveSolidLocalSize_FarmZoneSprite_KeepsWalkableCore()
        {
            Assert.IsTrue(WorldMovementObstacleColliderSizeRules.KeepsWalkableCoreSize("FarmZone_Sprite"));

            Vector2 size = WorldMovementObstacleColliderSizeRules.ResolveSolidLocalSize(
                "FarmZone_Sprite", new Vector2(2f, 2f));

            Assert.AreEqual(WorldMovementObstacleColliderSizeRules.WalkableCoreMaxLocalSize, size.x, 0.0001f,
                "Farm ground must stay walkable for till/plant/water/harvest.");
            Assert.AreEqual(WorldMovementObstacleColliderSizeRules.WalkableCoreMaxLocalSize, size.y, 0.0001f);
        }

        [Test]
        public void ResolveMinInteractTriggerLocalSize_ReachesPastSolid()
        {
            Vector2 solid = new Vector2(0.9f, 0.9f);
            Vector2 trigger = WorldMovementObstacleColliderSizeRules.ResolveMinInteractTriggerLocalSize(
                solid, Vector2.one);

            Assert.Greater(trigger.x, solid.x, "Interact trigger must extend past the solid block.");
            Assert.GreaterOrEqual(
                trigger.x,
                WorldMovementObstacleColliderSizeRules.LegacyMinInteractWorldSize,
                "Never shrink below the size the first NC pass guaranteed.");
        }

        [Test]
        public void ResolveMinInteractTriggerLocalSize_ScaledObject_CompensatesScale()
        {
            Vector2 solid = new Vector2(0.9f, 0.9f);
            Vector2 atUnitScale = WorldMovementObstacleColliderSizeRules.ResolveMinInteractTriggerLocalSize(
                solid, Vector2.one);
            Vector2 atDoubleScale = WorldMovementObstacleColliderSizeRules.ResolveMinInteractTriggerLocalSize(
                solid, new Vector2(2f, 2f));

            Assert.Less(atDoubleScale.x, atUnitScale.x,
                "Local size must shrink as transform scale grows so the world reach stays constant.");
        }
    }
}
