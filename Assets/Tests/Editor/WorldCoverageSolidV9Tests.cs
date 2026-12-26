using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.NPC;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 round 6 A3/A4 — base-only building collider, shop NPC / water / Placed_* solids (sizes only; manual NC-A still needed).</summary>
    public class WorldCoverageSolidV9Tests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in created)
            {
                if (o != null)
                {
                    Object.DestroyImmediate(o);
                }
            }

            created.Clear();
        }

        [Test]
        public void BuildingBase_IsBottom60Percent_Width95Percent()
        {
            var bounds = new Bounds(Vector3.zero, new Vector3(2f, 4f, 0f));
            WorldMovementCoverageSolidRules.ResolveBuildingBase(bounds, Vector2.zero, out Vector2 size, out Vector2 offset);

            Assert.AreEqual(1.9f, size.x, 1e-4f);
            Assert.AreEqual(2.4f, size.y, 1e-4f);
            Assert.AreEqual(0f, offset.x, 1e-4f);
            Assert.AreEqual(-0.8f, offset.y, 1e-4f, "anchored at the sprite bottom: -2 + 1.2");
        }

        [Test]
        public void BuildingBase_IsCappedByFootprint_AndKeepsMinimum()
        {
            var big = new Bounds(Vector3.zero, new Vector3(10f, 10f, 0f));
            WorldMovementCoverageSolidRules.ResolveBuildingBase(big, new Vector2(4f, 3f), out Vector2 capped, out _);
            Assert.AreEqual(3.8f, capped.x, 1e-4f);
            Assert.AreEqual(3f, capped.y, 1e-4f);

            var tiny = new Bounds(Vector3.zero, new Vector3(0.1f, 0.1f, 0f));
            WorldMovementCoverageSolidRules.ResolveBuildingBase(tiny, Vector2.zero, out Vector2 min, out _);
            Assert.AreEqual(WorldMovementObstacleColliderSizeRules.MinSolidLocalSize, min.x, 1e-4f);
            Assert.AreEqual(WorldMovementObstacleColliderSizeRules.MinSolidLocalSize, min.y, 1e-4f);
        }

        [Test]
        public void ExistingSizeRules_AreUnchanged()
        {
            Assert.AreEqual(0.9f, WorldMovementObstacleColliderSizeRules.SpriteFitRatio);
            Assert.AreEqual(0.35f, WorldMovementObstacleColliderSizeRules.MinSolidLocalSize);
            Assert.AreEqual(0.65f, WorldMovementObstacleColliderSizeRules.InteractReachWorld);
        }

        [Test]
        public void EnsureSolidCollider_House_GetsBaseOnly_Well_KeepsFullBox()
        {
            GameObject house = NewSpriteObject("House", 4f, 6f);
            WorldMovementObstacleColliderRules.EnsureSolidCollider(house);
            BoxCollider2D hc = house.GetComponent<BoxCollider2D>();
            Assert.AreEqual(4f * 0.95f, hc.size.x, 1e-3f);
            Assert.AreEqual(6f * 0.6f, hc.size.y, 1e-3f);
            Assert.Less(hc.offset.y, 0f, "base sits at the bottom so the roof is walk-behind");

            GameObject well = NewSpriteObject("Well", 2f, 2f);
            WorldMovementObstacleColliderRules.EnsureSolidCollider(well);
            BoxCollider2D wc = well.GetComponent<BoxCollider2D>();
            Assert.AreEqual(2f * WorldMovementObstacleColliderSizeRules.SpriteFitRatio, wc.size.y, 1e-3f, "props keep SpriteFitRatio");
            Assert.AreEqual(0f, wc.offset.y, 1e-4f);
        }

        [Test]
        public void PlacedFootprint_UsesGridNotSprite_ExcludesFarmPenAndNonSpatial()
        {
            Assert.IsTrue(WorldMovementCoverageSolidRules.TryResolvePlacedFootprintWorld(4, 4, out Vector2 size, out Vector2 offset));
            Assert.AreEqual(3.8f, size.x, 1e-4f);
            Assert.AreEqual(2.4f, size.y, 1e-4f);
            Assert.AreEqual(-0.8f, offset.y, 1e-4f);
            Assert.IsFalse(WorldMovementCoverageSolidRules.TryResolvePlacedFootprintWorld(0, 0, out _, out _), "without a size nothing is solid");
            Assert.IsTrue(WorldMovementCoverageSolidRules.IsPlacedFootprintSolidExcluded("FP001"));
            Assert.IsTrue(WorldMovementCoverageSolidRules.IsPlacedFootprintSolidExcluded("AF001"));
            Assert.IsFalse(WorldMovementCoverageSolidRules.IsPlacedFootprintSolidExcluded("RS001"));
        }

        [Test]
        public void PlacedMarker_GetsFootprintSolidChild()
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("RS001", out BuildingEntryJson def));
            GameObject marker = New("Placed_RS001_abcd1234");
            marker.transform.localScale = new Vector3(2f, 2f, 1f);

            Assert.IsTrue(WorldMovementPlacedFootprintSolidBridge.Apply(marker, def));

            BoxCollider2D box = marker.transform.Find("MovementBlockCollider").GetComponent<BoxCollider2D>();
            Assert.IsFalse(box.isTrigger);
            Assert.AreEqual(def.gridW * 0.95f / 2f, box.size.x, 1e-4f, "world footprint ÷ marker scale");
            Assert.AreEqual(def.gridH * 0.6f / 2f, box.size.y, 1e-4f);
            Assert.AreEqual("Solid", box.gameObject.tag);
        }

        [Test]
        public void ShopNpc_GetsSolidCircle_WorldRadius035()
        {
            GameObject npc = New("NpcShopSeedMerchant");
            npc.AddComponent<BoxCollider2D>().isTrigger = true;
            npc.AddComponent<NpcShopMerchantNpc>();
            npc.transform.localScale = new Vector3(2f, 2f, 1f);

            CircleCollider2D circle = WorldMovementCoverageSolidHost.EnsureShopNpcSolid(npc);

            Assert.IsNotNull(circle);
            Assert.IsFalse(circle.isTrigger);
            Assert.AreEqual(0.35f / 2f, circle.radius, 1e-4f);
            Assert.IsTrue(npc.GetComponent<BoxCollider2D>().isTrigger, "interact trigger untouched");
        }

        [Test]
        public void WaterZone_GetsSolidInset03_FromEdge()
        {
            GameObject water = NewSpriteObject("WaterZone", 1f, 1f);
            water.transform.localScale = new Vector3(10f, 4f, 1f);

            BoxCollider2D box = WorldMovementCoverageSolidHost.EnsureWaterSolid(water);

            Assert.IsNotNull(box);
            Assert.IsFalse(box.isTrigger);
            Assert.AreEqual(1f - 0.6f / 10f, box.size.x, 1e-4f);
            Assert.AreEqual(1f - 0.6f / 4f, box.size.y, 1e-4f);
        }

        /// <summary>Sprite of w×h world units at scale 1 (pivot centre).</summary>
        private GameObject NewSpriteObject(string name, float w, float h)
        {
            GameObject go = New(name);
            int pw = Mathf.Max(1, Mathf.RoundToInt(w * 4f));
            int ph = Mathf.Max(1, Mathf.RoundToInt(h * 4f));
            var tex = new Texture2D(pw, ph);
            created.Add(tex);
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, pw, ph), new Vector2(0.5f, 0.5f), 4f);
            created.Add(sprite);
            go.AddComponent<SpriteRenderer>().sprite = sprite;
            return go;
        }

        private GameObject New(string name)
        {
            var go = new GameObject(name);
            created.Add(go);
            return go;
        }
    }
}
