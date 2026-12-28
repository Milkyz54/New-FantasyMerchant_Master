using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WorldArtTests
    {
        [Test]
        public void PresentationProfile_ResolvesItsScriptFromResources()
        {
            var profile = Resources.Load<FantasyMerchant.Runtime.GamePresentationProfile>("Config/GamePresentationProfile");
            Assert.IsTrue(profile, "Check the script reference on GamePresentationProfile.asset.");
        }

        [Test]
        public void Atlas_IsCrispAndEveryPictureLiesInsideIt()
        {
            Assert.IsNotNull(WorldArt.Atlas);
            Assert.AreEqual(FilterMode.Point, WorldArt.Atlas.filterMode);
            var seen = new HashSet<string>();
            string[] lines = Resources.Load<TextAsset>("PixelArt/World").text.Split('\n').Where(l => l.Length > 0).ToArray();
            // Lines that start with @ are the lights in a picture, not pictures; "_vents" names where a broken house smokes.
            foreach (string light in lines.Where(l => l[0] == '@'))
            {
                string picture = light.Split(' ')[1];
                if (picture.EndsWith("_vents")) picture = picture.Substring(0, picture.Length - "_vents".Length);
                Assert.IsTrue(WorldArt.Has(picture), light);
            }
            foreach (string line in lines.Where(l => l[0] != '@'))
            {
                string id = line.Split(' ')[0];
                Assert.IsTrue(seen.Add(id), id + " is listed twice");
                Assert.IsNotNull(WorldArt.Get(id), id);
                Assert.AreEqual(WorldArt.PixelsPerUnit, WorldArt.Get(id).pixelsPerUnit);
            }
            Assert.Greater(seen.Count, 400);
        }

        [Test]
        public void Catalog_NamesOnlyDrawnPictures()
        {
            // The dungeon names stand for a set of ten, one picture for each floor.
            foreach (string id in WorldArtCatalog.FixedPictures()) Assert.IsTrue(WorldArt.Has(DungeonFloorScenery.Pick(id)), id);
            foreach (HomeYardLayoutRules.Spot spot in HomeYardLayoutRules.Spots.Values) Assert.IsTrue(WorldArt.Has(spot.Art), spot.Art);
        }

        [Test]
        public void EveryShop_HasItsBuildingAndARoomOfItsOwn()
        {
            foreach (ShopInteriorDef shop in ShopInteriorRegistry.Interiors)
            {
                Assert.IsTrue(WorldArt.Has("shop_" + shop.DoorName.Substring("Door_".Length)), shop.DoorName);
                string room = InteriorScenery.RoomOf(shop.SceneName);
                Assert.AreEqual(shop.SceneName, "ShopInterior_" + room);
                Furnished(room, 264, 168);
                Assert.IsTrue(InteriorScenery.FittingsOf(room).Any(f => f.Name == "Till" && f.Picture == "r_bar_" + room), room);
                Assert.GreaterOrEqual(InteriorScenery.FittingsOf(room).Count, 5, room);
            }
        }

        [Test]
        public void EveryHouseTier_HasARoomOfItsSizeAndADoorInItsSouthWall()
        {
            for (int tier = 1; tier <= 3; tier++)
            {
                HouseInteriorLayoutEntry e = HouseLayoutResolver.GetLayoutEntry(tier);
                string room = InteriorScenery.HomeFor(e.floorScaleX);
                Assert.AreEqual("Home" + tier, room);
                Furnished(room, (int)(e.floorScaleX * 24), (int)(e.floorScaleY * 24));
                Assert.IsTrue(InteriorScenery.FittingsOf(room).Any(f => f.Picture == "r_flames"), room + " has no fire");
                Assert.AreEqual(0f, e.exitLocalX);
                Assert.Less(Mathf.Abs(e.exitLocalY + e.floorScaleY * .5f), .5f);
                Assert.Greater(e.ArrivalLocal.y, e.exitLocalY + 1f);
                // Nothing the hero puts down can stand on the door.
                Assert.Less(e.exitLocalY + .5f, e.placementMinWorldY - 420f);
            }
        }

        private static void Furnished(string room, int width, int depth)
        {
            foreach (string part in new[] { "wall", "floor", "left", "right", "sill" }) Assert.IsTrue(WorldArt.Has("room_" + room + "_" + part), room + " " + part);
            Assert.AreEqual(new Vector2(width + 2, depth + 2), WorldArt.Get("room_" + room + "_floor").rect.size, room);      // a pixel under every wall
            Assert.Greater(WorldArt.Lamps("room_" + room + "_wall").Count, 1, room + " is unlit");
            foreach (InteriorScenery.Fitting f in InteriorScenery.FittingsOf(room))
            {
                Assert.IsTrue(WorldArt.Has(f.Picture), room + " " + f.Picture);
                Assert.LessOrEqual(Mathf.Abs(f.At.x) + f.Foot.x * .5f, width / 48f + .01f, room + " " + f.Name);
                Assert.That(-f.At.y, Is.InRange(0f, depth / 24f), room + " " + f.Name);
            }
        }

        [Test]
        public void EveryPlaceableBuilding_HasAPicture()
        {
            BuildingDataCatalog.EnsureLoaded();
            foreach (string id in new[] { "RS001", "RS002", "RS003", "EC001", "EC002", "EC003", "SV001", "SV002", "SV003", "SV004",
                "SE001", "SE002", "SE003", "AM001", "AM002", "AM003", "AM004", "AM005", "AM006", "AM007", "AM008", "AM009", "AM010",
                "PR001", "PR002", "PR003", "RD001", "RD002", "RD003", "WT001", "WT002", "WT003", "UT001", "UT002", "UT003", "UT004" })
            {
                Assert.IsTrue(BuildingDataCatalog.TryGetBuilding(id, out _), id + " left BuildingDB");
                Assert.IsTrue(WorldArt.Has("b_" + id), id);
                Assert.AreEqual(id, WorldArtCatalog.PlacedId("Placed_" + id + "_1a2b3c4d"));
            }
            Assert.IsTrue(WorldArt.Has("plot_Empty"));
            Assert.IsTrue(WorldArt.Has("shop_Noland"));
        }

        [Test]
        public void EveryCrop_HasItsOwnLookAtEveryStageAndWhenItIsSick()
        {
            var crops = Resources.Load<TextAsset>("Data/CropData").text.Split('\n').Skip(1).Where(l => l.Trim().Length > 0 && l[0] != '#').Select(l => l.Split(',')[0].Trim()).ToArray();
            Assert.GreaterOrEqual(crops.Length, 11);
            var seen = new Dictionary<string, string>();
            foreach (string crop in crops)
            {
                foreach (WorldFarmTileState state in new[] { WorldFarmTileState.Seeded, WorldFarmTileState.Growing, WorldFarmTileState.Ready })
                    foreach (float grown in new[] { .2f, .8f })
                        foreach (FungusSeverity fungus in System.Enum.GetValues(typeof(FungusSeverity)))
                        {
                            string picture = WorldCrop.Picture(crop, state, grown, false, fungus);
                            StringAssert.StartsWith("crop_" + crop + "_", picture, crop + " borrows the picture of another crop");
                            Assert.IsTrue(WorldArt.Has(picture), picture);
                            string key = Key(Pixels(picture));
                            if (seen.TryGetValue(key, out string twin)) Assert.AreEqual(twin, picture, "Two crops look the same");
                            seen[key] = picture;
                        }
                Assert.IsTrue(WorldArt.Has(WorldCrop.Picture(crop, WorldFarmTileState.Growing, .8f, true, FungusSeverity.None)), crop + " parched");
                Assert.IsNull(WorldCrop.Picture(crop, WorldFarmTileState.Tilled, 0f, false, FungusSeverity.None));
            }
            foreach (WorldFarmTileState state in System.Enum.GetValues(typeof(WorldFarmTileState)))
                foreach (bool wet in new[] { false, true }) Assert.IsTrue(WorldArt.Has(WorldCrop.Soil(state, wet)), state.ToString());
        }

        [Test]
        public void EveryItem_IsDrawnAndMenusShowTheDrawing()
        {
            var seen = new Dictionary<string, string>();
            foreach (ItemDbEntry item in ItemDatabase.GetAllItemEntriesSnapshot())
            {
                Assert.AreEqual("i_" + item.id.Trim(), WorldArtCatalog.Item(item.id), item.id + " has no picture");
                Assert.AreSame(WorldArt.Get("i_" + item.id.Trim()), ShopPlaceholderSprites.GetOrCreate(item.id), item.id + " is still a blob in the menus");
                string key = Key(Pixels("i_" + item.id.Trim()));
                // A sword listed twice under one name may look the same twice.
                if (seen.TryGetValue(key, out string twin)) Assert.AreEqual(twin, item.nameEn, item.id + " looks just like another thing");
                seen[key] = item.nameEn;
            }
            Assert.Greater(seen.Count, 200);
            Assert.AreSame(WorldArt.Get("b_RS001"), ShopPlaceholderSprites.GetOrCreate("RS001"));
            Assert.IsNotNull(ShopPlaceholderSprites.GetOrCreate("nothing by this name"));
        }

        private static Color32[] Pixels(string id)
        {
            Rect r = WorldArt.Get(id).rect;
            var atlas = WorldArt.Get(id).texture;
            var source = atlas == WorldArt.Atlas ? SheetCopy() : OtherSheet(atlas);
            return source.GetPixels((int)r.x, (int)r.y, (int)r.width, (int)r.height).Select(c => (Color32)c).ToArray();
        }

        // The sheet in the game cannot be read back, so the file is opened once more.
        private static Texture2D otherSheet;
        private static Texture2D OtherSheet(Texture2D atlas)
        {
            if (otherSheet && otherSheet.name == atlas.name) return otherSheet;
            otherSheet = new Texture2D(2, 2) { hideFlags = HideFlags.HideAndDontSave, name = atlas.name };
            Assert.True(otherSheet.LoadImage(System.IO.File.ReadAllBytes(UnityEditor.AssetDatabase.GetAssetPath(atlas))));
            return otherSheet;
        }

        private static Texture2D sheetCopy;
        private static Texture2D SheetCopy()
        {
            if (sheetCopy) return sheetCopy;
            sheetCopy = new Texture2D(2, 2) { hideFlags = HideFlags.HideAndDontSave };
            sheetCopy.LoadImage(System.IO.File.ReadAllBytes(UnityEditor.AssetDatabase.GetAssetPath(WorldArt.Atlas)));
            return sheetCopy;
        }

        [Test]
        public void Skin_HidesTheSquareWithoutTouchingIt()
        {
            var host = new GameObject("House", typeof(SpriteRenderer), typeof(BoxCollider2D));
            try
            {
                var square = host.GetComponent<SpriteRenderer>();
                square.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * .5f, 4);
                square.color = Color.red;
                host.transform.localScale = new Vector3(3, 2, 1);
                WorldArtSkin art = WorldArt.Stand(host, "house");
                Assert.IsTrue(square.forceRenderingOff);
                Assert.IsTrue(square.enabled);
                Assert.AreEqual(Color.red, square.color);
                Assert.AreEqual(new Vector3(3, 2, 1), host.transform.localScale);
                Assert.AreEqual(square.bounds.min.y, art.transform.position.y, .001f);
                Assert.AreEqual(1f, art.transform.lossyScale.x, .001f);
                Assert.AreEqual(1f, art.transform.lossyScale.y, .001f);
            }
            finally { Object.DestroyImmediate(host); }
        }

        [Test]
        public void ShopGrid_IsEvenAndHoldsTheLoanShop()
        {
            var spots = new List<Vector2>();
            foreach (ShopInteriorDef shop in ShopInteriorRegistry.Interiors)
            {
                Assert.IsTrue(CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition(shop.DoorName, out Vector3 door), shop.DoorName);
                spots.Add(door);
            }
            Assert.AreEqual(15, spots.Distinct().Count());
            float[] rows = spots.Select(p => p.y).Distinct().OrderBy(y => y).ToArray();
            float[] columns = spots.Select(p => p.x).Distinct().OrderBy(x => x).ToArray();
            Assert.AreEqual(3, rows.Length);
            Assert.AreEqual(5, columns.Length);
            for (int i = 2; i < rows.Length; i++) Assert.AreEqual(rows[1] - rows[0], rows[i] - rows[i - 1], .001f);
            for (int i = 2; i < columns.Length; i++) Assert.AreEqual(columns[1] - columns[0], columns[i] - columns[i - 1], .001f);
            Assert.IsTrue(CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition("Door_ApeLoan", out Vector3 ape));
            Assert.Less(Vector3.Distance((Vector3)LoanSharkShopLayoutRules.ShopLocalOnCommercial + CityIndoorCommercialZoneLayoutRules.ZoneCenter, ape), .001f);
        }

        [Test]
        public void HomeYard_PlacesAreUsableAndKeptClear()
        {
            foreach (var entry in HomeYardLayoutRules.Spots)
            {
                HomeYardLayoutRules.Spot spot = entry.Value;
                var walls = new Rect(spot.Foot - Vector2.right * spot.Solid.x * .5f, spot.Solid);
                if (entry.Key == "House") Assert.IsFalse(walls.Contains(spot.Use), "The hero wakes and leaves on the doorstep");
                Assert.IsTrue(HomeYardLayoutRules.KeepClear(spot.Solid == Vector2.zero ? spot.Use : spot.Foot + Vector2.down * .8f), entry.Key + " has no kept-clear approach");
                foreach (Rect field in HomeYardLayoutRules.PlotClearings) Assert.IsFalse(field.Overlaps(walls), entry.Key);
                foreach (Rect paddock in HomeYardLayoutRules.AnimalClearings) Assert.IsFalse(paddock.Overlaps(walls), entry.Key);
            }
            // The two gates face each other along the road.
            Assert.AreEqual(HomeYardLayoutRules.Spots["ForestZoneGate"].Use.y, HomeYardLayoutRules.Spots["CommerceHubGate"].Use.y);
            Assert.IsTrue(HomeYardLayoutRules.KeepClear(Vector2.zero));

            // The owner asked for the warps to stand well away from the house, each with a path to it.
            foreach (string gate in new[] { "ForestZoneGate", "CommerceHubGate" })
            {
                Vector2 at = HomeYardLayoutRules.Spots[gate].Use;
                Assert.Greater(Vector2.Distance(at, HomeYardLayoutRules.Spots["House"].Use), 40f, gate);
                Assert.IsTrue(HomeYardLayoutRules.Paths[0].Near(at, 0f), gate + " has no road to it");
            }
        }

        [Test]
        public void EveryHero_WearsAFigureOfTheirOwn()
        {
            var figures = new HashSet<string>();
            foreach (string hero in new[] { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" })
            {
                Assert.AreEqual(3, WorldArt.Frames("hero_" + hero).Length, hero + " stands and takes two steps");
                Assert.IsTrue(figures.Add(WorldArtCatalog.Hero(hero)), hero + " looks like someone else");
            }
            Assert.IsTrue(figures.Contains("hero"), "The merchant's own figure takes the hair the player chose");
            Assert.AreEqual("hero", WorldArtCatalog.Hero("nobody"));
        }

        /// <summary>Owner, 2026-12-25: the legs must move smoothly. Townsfolk keep their two steps.</summary>
        [Test]
        public void EveryHero_WalksInEightPicturesOfTheirOwn()
        {
            Assert.IsTrue(MerchantLook.Wear(new MerchantChoice(1, 2, 3, 4, 5, 6, true)));
            var ids = new List<string> { "hero" };
            for (int i = 0; i < 7; i++) ids.Add("hero_HR00" + i);
            foreach (string id in ids)
            {
                Sprite stands = WorldArt.Get(id);
                Sprite[] walk = WorldArt.Frames(id + WorldArtSkin.WalkSuffix);
                Assert.AreEqual(8, walk.Length, id);
                Assert.AreEqual(8, new HashSet<Rect>(System.Linq.Enumerable.Select(walk, s => s.rect)).Count, id + " shows a picture twice");
                foreach (Sprite step in walk)
                {
                    Assert.AreEqual(stands.rect.size, step.rect.size, step.name + " is not as large as the standing hero");
                    Assert.AreEqual(stands.pivot, step.pivot, step.name + " stands somewhere else");
                }
            }
        }

        /// <summary>Owner, 2026-12-25: W shows the hero's back, standing and walking.</summary>
        [Test]
        public void EveryHero_CanBeSeenFromBehind()
        {
            MerchantChoice before = MerchantLook.Current;
            try
            {
                foreach (bool lady in new[] { false, true })
                {
                    Assert.IsTrue(MerchantLook.Wear(new MerchantChoice(2, 6, 1, 3, 2, 0, lady)));
                    foreach (string id in new[] { "hero" }.Concat(Enumerable.Range(0, 7).Select(i => "hero_HR00" + i)))
                    {
                        Sprite stands = WorldArt.Get(id);
                        Sprite[] back = WorldArt.Frames(id + WorldArtSkin.BackSuffix);
                        Assert.AreEqual(9, back.Length, id + " stands and takes eight steps");
                        Assert.AreEqual(9, back.Select(s => s.rect).Distinct().Count(), id + " shows a picture twice");
                        foreach (Sprite picture in back)
                        {
                            Assert.AreEqual(stands.rect.size, picture.rect.size, picture.name);
                            Assert.AreEqual(stands.pivot, picture.pivot, picture.name + " stands somewhere else");
                        }
                    }
                    Assert.Greater(Differ(WorldArt.Get("hero"), WorldArt.Get("hero" + WorldArtSkin.BackSuffix + "-0")), 300, "The merchant's back looks like the front");
                }
            }
            finally { MerchantLook.Wear(before); }
        }

        /// <summary>Owner, 2026-12-25: the monsters of the dungeon walk smoothly, the boss of every floor too.</summary>
        [Test]
        public void EveryDungeonMonster_WalksInEightPicturesOfItsOwn()
        {
            var ids = Enumerable.Range(1, 7).Select(i => "mob_MS00" + i).Concat(Enumerable.Range(1, 10).Select(f => "boss_" + DungeonFloorBosses.For(f).Id));
            foreach (string id in ids)
            {
                Sprite[] walk = WorldArt.Frames(id + WorldArtSkin.WalkSuffix);
                Assert.AreEqual(8, walk.Length, id);
                Assert.AreEqual(8, walk.Select(s => s.rect).Distinct().Count(), id + " shows a picture twice");
            }
        }

        /// <summary>Owner, 2026-12-25: him and her can be told apart at a glance, whatever else they wear.</summary>
        [Test]
        public void HimAndHer_LookClearlyDifferent_WithTheSameHairAndColours()
        {
            MerchantChoice before = MerchantLook.Current;
            try
            {
                for (int hair = 0; hair < MerchantLook.Choices; hair++)
                {
                    Assert.IsTrue(MerchantLook.Wear(new MerchantChoice(0, hair, 0, 0, 0, 0, false)));
                    Color[] him = Look();
                    MerchantLook.Wear(new MerchantChoice(0, hair, 0, 0, 0, 0, true));
                    Color[] her = Look();
                    Assert.Greater(him.Where((p, i) => p != her[i]).Count(), 150, "Hair " + hair);
                }
            }
            finally { MerchantLook.Wear(before); }

            static Color[] Look()
            {
                Sprite s = WorldArt.Get("hero-0");
                return s.texture.GetPixels((int)s.rect.x, (int)s.rect.y, (int)s.rect.width, (int)s.rect.height);
            }
        }

        [Test]
        public void EveryFighter_CanBeStruckFallAndLeaveASoul()
        {
            var ids = new List<string> { "hero" };
            for (int i = 0; i < 7; i++) ids.Add("hero_HR00" + i);
            for (int i = 1; i < 8; i++) ids.Add("mob_MS00" + i);
            for (int i = 1; i < 6; i++) ids.Add("boss_BS00" + i);
            foreach (string id in ids)
            {
                foreach (string pose in new[] { "_hurt", "_down", "_soul" }) Assert.IsTrue(WorldArt.Has(id + pose), id + pose);
                if (id.StartsWith("boss_")) foreach (string pose in new[] { "_roar", "_ready", "_strike" }) Assert.IsTrue(WorldArt.Has(id + pose), id + pose);
                Assert.AreEqual(2, WorldArt.Frames(id + "_soul").Length, id + " has no floating soul");
            }
            for (int i = 1; i < 8; i++) Assert.AreEqual(4, WorldArt.Frames("mob_MS00" + i).Length, "MS00" + i + " breathes and steps");
        }

        [Test]
        public void EveryHero_HasArmsToWorkWith()
        {
            MerchantChoice before = MerchantLook.Current;
            try
            {
                foreach (bool lady in new[] { false, true })
                {
                    Assert.IsTrue(MerchantLook.Wear(new MerchantChoice(2, 6, 1, 3, 2, 0, lady)));
                    foreach (string id in new[] { "hero" }.Concat(Enumerable.Range(0, 7).Select(i => "hero_HR00" + i)))
                    {
                        Sprite[] work = WorldArt.Frames(id + WorldArms.Suffix);
                        Assert.AreEqual(WorldArms.Poses, work.Length, id);
                        Sprite stands = WorldArt.Get(id);
                        foreach (Sprite pose in work)
                        {
                            Assert.AreEqual(stands.rect.size, pose.rect.size, pose.name);
                            Assert.AreEqual(stands.pivot, pose.pivot, pose.name + " stands elsewhere");
                            Assert.Greater(Differ(stands, pose), 40, pose.name + " looks like standing still");
                        }
                        for (int i = 1; i < WorldArms.Poses; i++) Assert.Greater(Differ(work[i - 1], work[i]), 20, work[i].name + " looks like the one before");
                    }
                }
            }
            finally { MerchantLook.Wear(before); }
        }

        // The big sheet itself stays on the graphics card; the test reads its file.
        private static Texture2D sheet;

        private static Texture2D Sheet()
        {
            if (sheet) return sheet;
            sheet = new Texture2D(2, 2) { hideFlags = HideFlags.DontSave };
            Assert.IsTrue(sheet.LoadImage(System.IO.File.ReadAllBytes("Assets/Resources/" + WorldArt.AtlasPath + ".png")));
            return sheet;
        }

        private static int Differ(Sprite one, Sprite other)
        {
            Color[] a = Pixels(one), b = Pixels(other);
            return a.Where((p, i) => p != b[i]).Count();
            static Color[] Pixels(Sprite s) => (s.texture.isReadable ? s.texture : Sheet()).GetPixels((int)s.rect.x, (int)s.rect.y, (int)s.rect.width, (int)s.rect.height);
        }

        [Test]
        public void Merchant_LooksLikeWhatThePlayerChose()
        {
            MerchantChoice before = MerchantLook.Current;
            try
            {
                Assert.IsTrue(MerchantLook.Wear(new MerchantChoice(0, 0, 0, 0, 0, 0, false)), "The merchant's layers are missing or cannot be read");
                Color32[] plain = Face();
                var seen = new HashSet<string> { Key(plain) };
                for (int part = 0; part < 7; part++)
                    for (int n = 1; n < (part == 6 ? 2 : MerchantLook.Choices); n++)
                    {
                        int On(int p) => p == part ? n : 0;
                        MerchantLook.Wear(new MerchantChoice(On(0), On(1), On(2), On(3), On(4), On(5), part == 6));
                        Assert.IsTrue(seen.Add(Key(Face())), $"Choice {n} of part {part} changes nothing");
                    }
            }
            finally { MerchantLook.Wear(before); }
        }

        private static Color32[] Face()
        {
            Sprite s = WorldArt.Get("hero-0");
            Rect r = s.rect;
            return s.texture.GetPixels((int)r.x, (int)r.y, (int)r.width, (int)r.height).Select(c => (Color32)c).ToArray();
        }

        private static string Key(Color32[] picture) => string.Concat(picture.Select(c => $"{c.r:x2}{c.g:x2}{c.b:x2}{c.a:x2}"));

        [Test]
        public void EveryDungeonFloor_HasPicturesOfItsOwn()
        {
            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                foreach (string part in new[] { "t_dungeon", "d_wall", "d_wallb", "d_walltop", "d_light", "d_lava" })
                    Assert.IsTrue(WorldArt.Has(part + "_" + floor), part + "_" + floor);
                for (int i = 0; i < 4; i++) Assert.IsTrue(WorldArt.Has($"d_litter_{floor}_{i}"), $"litter {i} of floor {floor}");
                Assert.IsNotEmpty(WorldArt.Lamps("d_light_" + floor), "Floor " + floor + " is dark");
            }
        }

        [Test]
        public void EveryWeather_LooksLikeItself()
        {
            foreach (SkyKind sky in System.Enum.GetValues(typeof(SkyKind)))
            {
                WorldWeather.Look look = WorldWeather.Of(sky);
                bool wet = sky is SkyKind.Drizzle or SkyKind.Rain or SkyKind.HeavyRain or SkyKind.Storm;
                bool snows = sky is SkyKind.Cold or SkyKind.LightSnow or SkyKind.HeavySnow;
                Assert.AreEqual(wet, look.rain > 0f, sky + " rain");
                Assert.AreEqual(wet, look.wet > 0f, sky + " wet ground");
                Assert.AreEqual(snows, look.snow > 0f && look.white > 0f, sky + " snow");
                Assert.AreEqual(sky == SkyKind.Hot, look.heat > 0f, sky + " heat");
                Assert.AreEqual(sky == SkyKind.Storm, look.storm > 0f, sky + " lightning");
                Assert.Greater(look.tint.grayscale, .4f, sky + " hides the map");
            }
            Assert.Greater(WorldWeather.Of(SkyKind.HeavyRain).rain, WorldWeather.Of(SkyKind.Rain).rain);
            Assert.Greater(WorldWeather.Of(SkyKind.ThickFog).fog, WorldWeather.Of(SkyKind.ThinFog).fog * 2f);
            Assert.Greater(WorldWeather.Of(SkyKind.HeavySnow).snow, WorldWeather.Of(SkyKind.LightSnow).snow * 2f);
            Assert.Greater(WorldWeather.Of(SkyKind.LightSnow).snow, WorldWeather.Of(SkyKind.Cold).snow * 2f);
            foreach (string id in new[] { "w_rain", "w_rainslant", "w_rainblown", "w_splash", "w_flake0", "w_flake1", "w_flake2", "w_leaf0", "w_leaf1", "w_leaf2" }) Assert.IsTrue(WorldArt.Has(id), id);
            foreach (string sheet in new[] { "Fog", "Clouds", "Rays", "Ground_Main", "Ground_Forest", "Ground_Lake", "Ground_City" }) Assert.IsNotNull(Resources.Load<Texture2D>("PixelArt/" + sheet), sheet);
            // Unity rounds sizes to a power of two unless told not to, and the painted paths then miss the real ones.
            foreach (string sheet in new[] { "Fog", "Clouds", "Rays", "Ground_Main", "Ground_Forest", "Ground_Lake", "Ground_City" })
            {
                var picture = Resources.Load<Texture2D>("PixelArt/" + sheet);
                var file = new Texture2D(2, 2);
                Assert.IsTrue(file.LoadImage(System.IO.File.ReadAllBytes(UnityEditor.AssetDatabase.GetAssetPath(picture))));
                Assert.AreEqual(new Vector2(file.width, file.height), new Vector2(picture.width, picture.height), sheet + " is not shown at its own size");
                Object.DestroyImmediate(file);
            }
            foreach (string clear in new[] { "hero", "hero_HR003", "person4", "npc_kappa", "animal_cat", "pool", "d_tree" }) Assert.IsFalse(WorldWeather.Catches(clear), "Snow on " + clear);
            foreach (string roof in new[] { "house", "warehouse", "shop_Seed" }) Assert.IsTrue(WorldWeather.Catches(roof), "No snow on " + roof);
        }
    }
}
