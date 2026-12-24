using System.Linq;
using FantasyMerchant.House;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Furniture is as large as in life (owner 2026-12-24): the list, the pictures and the ground it takes up belong together.</summary>
    public class HouseFurnitureSizesTests
    {
        private static string[] Ids()
        {
            string text = Resources.Load<TextAsset>("Data/HouseFurnitureData").text;
            return System.Text.RegularExpressions.Regex.Matches(text, "\"([A-Z]+_\\d\\d)\"").Select(m => m.Groups[1].Value).Distinct().ToArray();
        }

        [Test]
        public void EveryPieceOfTheShop_HasItsTrueSize_AndAPictureToMatch()
        {
            string[] all = Ids();
            Assert.Greater(all.Length, 150);
            foreach (string id in all)
            {
                Sprite picture = WorldArt.Get("furn_" + id);
                Assert.IsNotNull(picture, id);
                if (HouseFurnitureSizes.IsSurface(id)) continue;
                Assert.IsTrue(HouseFurnitureSizes.TryGet(id, out Vector3 metres), id + " has no size");
                float width = metres.x * HouseFurnitureSizes.UnitsPerMetre * WorldArt.PixelsPerUnit;
                Assert.GreaterOrEqual(picture.rect.width, width * .8f - 2f, id);
                Assert.LessOrEqual(picture.rect.width, width * 1.25f + 14f, id);
            }
        }

        [Test]
        public void LargeThings_AreLargerThanSmallOnes()
        {
            float High(string id) => WorldArt.Get("furn_" + id).rect.height;
            float hero = WorldArt.Get("hero_HR000-0").rect.height;
            Assert.Less(High("FRIDGE_01"), hero * .8f, "a mini fridge comes to the hero's chest");
            Assert.Greater(High("FRIDGE_05"), hero, "a two-door fridge is taller than the hero");
            Assert.Greater(High("XMAS_08"), High("XMAS_01") * 2f);
            Assert.Greater(HouseFurnitureSizes.Footprint("SOFA_02", Vector2.zero).width, HouseFurnitureSizes.Footprint("SOFA_03", Vector2.zero).width * 1.5f);
            Assert.Greater(HouseFurnitureSizes.Footprint("BED_08", Vector2.zero).width, HouseFurnitureSizes.Footprint("BED_01", Vector2.zero).width);
        }

        [Test]
        public void APieceStands_WhereItsFootIsDrawn()
        {
            Rect foot = HouseFurnitureSizes.Footprint("WARD_05", new Vector2(2f, 420f));
            Assert.AreEqual(419.5f, foot.yMin, 1e-3f);
            Assert.AreEqual(2f, foot.center.x, 1e-3f);
            Assert.AreEqual(3.25f, foot.width, 1e-3f);
            Assert.AreEqual(.9f, HouseFurnitureSizes.Footprint("FLOOR_01", Vector2.zero).width, 1e-3f);
            Assert.AreEqual(.9f, HouseFurnitureSizes.Footprint("NOT_KNOWN", Vector2.zero).width, 1e-3f);
        }

        [Test]
        public void PiecesDoNotStandInEachOther_ButFloorsAndLampsShareTheSpot()
        {
            Vector2 here = Vector2.zero, beside = Vector2.right;
            Assert.IsTrue(HouseFurnitureSizes.Collide("WARD_05", here, "BED_01", beside));
            Assert.IsFalse(HouseFurnitureSizes.Collide("WARD_05", here, "BED_01", Vector2.right * 3f));
            Assert.IsFalse(HouseFurnitureSizes.Collide("DCHAIR_01", here, "DCHAIR_03", beside), "chairs stand side by side");
            Assert.IsFalse(HouseFurnitureSizes.Collide("FLOOR_01", here, "BED_01", here));
            Assert.IsFalse(HouseFurnitureSizes.Collide("CLAMP_02", here, "DTABLE_02", here));
            Assert.IsTrue(HouseFurnitureSizes.Collide("FLOOR_01", here, "FLOOR_02", here));
            Assert.IsFalse(HouseFurnitureSizes.Collide("FLOOR_01", here, "FLOOR_02", beside));
            Assert.IsTrue(HouseFurnitureSizes.Collide("WIN_01", here, "WIN_02", here));
        }

        [Test]
        public void SmallThings_StandOnTables()
        {
            Assert.IsTrue(HouseFurnitureSizes.StandsOn("TV_02", Vector2.zero, "TVTABLE_01", Vector2.zero));
            Assert.IsFalse(HouseFurnitureSizes.Collide("TV_02", Vector2.zero, "TVTABLE_01", Vector2.zero));
            Assert.IsFalse(HouseFurnitureSizes.StandsOn("TV_03", Vector2.zero, "TVTABLE_06", Vector2.zero), "too wide for a small table");
            Assert.IsTrue(HouseFurnitureSizes.Collide("TV_03", Vector2.zero, "TVTABLE_06", Vector2.zero));
            Assert.IsFalse(HouseFurnitureSizes.StandsOn("BED_01", Vector2.zero, "DTABLE_08", Vector2.zero));
            Assert.Greater(HouseFurnitureSizes.TableHeight("DTABLE_01"), HouseFurnitureSizes.TableHeight("TVTABLE_03"));
        }

        [Test]
        public void ARaisedPicture_KeepsItsPlaceOnTheGround()
        {
            string high = WorldArt.Raised("furn_CLAMP_02", 1.9f);
            Sprite flat = WorldArt.Get("furn_CLAMP_02"), up = WorldArt.Get(high);
            Assert.AreEqual(flat.bounds.min.y + 46f / 24f, up.bounds.min.y, 1e-3f);
            Assert.AreEqual(flat.rect, up.rect);
            Assert.AreEqual(WorldArt.Lamps("furn_CLAMP_02").Count, WorldArt.Lamps(high).Count);
            Assert.IsFalse(WorldShade.Casts(high));
            Assert.AreEqual("furn_CLAMP_02", WorldArt.Raised("furn_CLAMP_02", 0f));
        }

        [Test]
        public void WhatHangsOrLiesFlat_IsNotInTheWay()
        {
            foreach (string id in new[] { "FLOOR_01", "WALL_03", "WIN_02", "CLAMP_01", "FEST_02", "PLANT_08" })
                Assert.IsFalse(HouseInteriorFurnitureSolidRules.ShouldBlock("Placed_" + id), id);
            foreach (string id in new[] { "BED_01", "PLANT_02", "TV_04", "WARD_01" })
                Assert.IsTrue(HouseInteriorFurnitureSolidRules.ShouldBlock("Placed_" + id), id);
        }
    }
}
