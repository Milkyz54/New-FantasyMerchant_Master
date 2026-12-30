using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The Long Blue, round 7B: what bites and when, the bar in the waves, Noland's purse, the Sea Book, the chart.</summary>
    public sealed class LongBlueFishingTests
    {
        private static SeaWater Water(SkyKind sky = SkyKind.Sunny, float hour = 10f, SeasonType season = SeasonType.Summer, string place = null, int carbon = 20, bool storm = false, bool rain = false, bool seventh = false) =>
            new() { Sky = sky, Hour = hour, Season = season, Place = place, Carbon = carbon, AfterStorm = storm, RainComes = rain, SeventhDay = seventh };

        private static Dictionary<SeaTier, float> Shares(SeaWater water, float bonus = 0f, int rolls = 40000)
        {
            var dice = new System.Random(77);
            var count = new Dictionary<SeaTier, float>();
            foreach (SeaTier tier in Enum.GetValues(typeof(SeaTier))) count[tier] = 0f;
            for (int i = 0; i < rolls; i++) count[SeaFishRules.Pick(water, bonus, () => (float)dice.NextDouble()).Tier] += 1f / rolls;
            return count;
        }

        [Test]
        public void TwentyFour_AreInTheSea_AndEveryOneIsAnItemWithItsPictures()
        {
            Assert.AreEqual(SeaFish.Kinds, SeaFish.All.Length);
            foreach (var tier in new[] { SeaTier.Common, SeaTier.Uncommon, SeaTier.Rare, SeaTier.Special }) Assert.AreEqual(6, SeaFish.All.Count(one => one.Tier == tier), tier.ToString());
            Assert.AreEqual(3, SeaFish.Litter.Length);
            CollectionAssert.AllItemsAreUnique(SeaFish.All.Concat(SeaFish.Litter).Select(one => one.Id));
            ItemDatabase.EnsureLoaded();
            foreach (var fish in SeaFish.All.Concat(SeaFish.Litter))
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(fish.Id, out ItemDbEntry item), fish.Id);
                Assert.AreEqual(fish.Name, item.nameEn, "one name for one thing");
                Assert.AreEqual(0, item.sellPrice, fish.Id + ": only Noland buys it");
                Assert.AreEqual(0, item.npcBuyPrice, fish.Id);
                Assert.IsTrue(WorldArt.Has("i_" + fish.Id), "no small picture of " + fish.Id);
                Assert.IsTrue(SeaArt.Get("sea_" + fish.Art), "no picture of " + fish.Id);
                if (fish.Tier != SeaTier.Trash) Assert.IsTrue(SeaArt.Get("big_" + fish.Art), "no large picture of " + fish.Id);
                Assert.AreSame(fish, SeaFish.Of(fish.Id));
                Assert.Greater(fish.Most, fish.Least, fish.Id);
            }
            SeaArt.Forget();
            for (int i = 1; i < SeaFish.All.Length; i++) Assert.Greater(SeaFish.All[i].Price, SeaFish.All[i - 1].Price, "the book goes from the cheapest to the dearest");
            Assert.AreEqual(600, SeaFish.All[^1].Price);
        }

        [Test]
        public void EachOfThem_BitesSomewhereSometime_AndNotEverywhereAlways()
        {
            var places = new[] { null, "blossom", "teapot", "cat", "coral", "pine", SeaPlaces.Whale, SeaPlaces.Margin };
            var bites = SeaFish.All.ToDictionary(fish => fish, _ => 0);
            int asked = 0;
            foreach (SkyKind sky in Enum.GetValues(typeof(SkyKind)))
                foreach (SeasonType season in Enum.GetValues(typeof(SeasonType)))
                    foreach (float hour in new[] { 9f, 14f, 18f, 20.5f })
                        foreach (string place in places)
                            foreach (bool odd in new[] { false, true })
                            {
                                asked++;
                                var water = Water(sky, hour, season, place, 20, odd, odd, odd);
                                foreach (var fish in SeaFish.All) if (fish.Bites(water)) bites[fish]++;
                                Assert.IsNotEmpty(SeaFishRules.About(water, SeaTier.Common), "there is always something to catch");
                            }
            foreach (var (fish, n) in bites)
            {
                Assert.Greater(n, 0, fish.Name + " can never be caught");
                if (fish.Art is not ("kelp" or "sardine")) Assert.Less(n, asked, fish.Name + " is always there");
            }
        }

        [Test]
        public void TheSky_TheHourAndTheSeason_DecideWhatIsAbout()
        {
            bool Bites(string art, SeaWater water) => SeaFish.Of("sea_" + art).Bites(water);
            Assert.IsTrue(Bites("sailfish", Water(hour: 18f)));
            Assert.IsFalse(Bites("sailfish", Water(hour: 16.5f)));
            Assert.IsFalse(Bites("sailfish", Water(hour: 18f, season: SeasonType.Winter)));
            Assert.IsTrue(Bites("mirror", Water(SkyKind.ThickFog)));
            Assert.IsFalse(Bites("mirror", Water()));
            Assert.IsTrue(Bites("umbrella", Water(SkyKind.HeavyRain)));
            Assert.IsFalse(Bites("umbrella", Water(SkyKind.Rain)));
            Assert.IsTrue(Bites("squid", Water(SkyKind.Drizzle)));
            Assert.IsTrue(Bites("dragon", Water(SkyKind.Cold, 21f, SeasonType.Winter)));
            Assert.IsFalse(Bites("dragon", Water(SkyKind.Cold, 12f, SeasonType.Winter)));
            Assert.IsTrue(Bites("oyster", Water(SkyKind.Cloudy, season: SeasonType.Rainy, place: "coral", storm: true)));
            Assert.IsFalse(Bites("oyster", Water(SkyKind.Cloudy, season: SeasonType.Rainy, place: "cat", storm: true)));
            Assert.IsTrue(Bites("oarfish", Water(rain: true)), "it comes before the rain");
            Assert.IsTrue(Bites("receipt", Water(seventh: true)));
            Assert.IsFalse(Bites("receipt", Water()));
            Assert.IsFalse(Bites("jelly", Water(SkyKind.Rain, 21f)), "a button comes off in rough water");
        }

        [Test]
        public void TheShares_AreThoseOfTheDesign_InCleanAndInDirtyWater()
        {
            var clear = Shares(Water(hour: 20f, place: "blossom"));            // one of every tier is about
            Assert.AreEqual(.02f, clear[SeaTier.Special], .004f);
            Assert.AreEqual(0f, clear[SeaTier.Trash]);
            Assert.AreEqual(.27f, clear[SeaTier.Uncommon], .13f, "with no rare one about its share goes to these");
            var wet = Shares(Water(SkyKind.HeavyRain, place: "teapot"));
            Assert.AreEqual(.14f + .02f, wet[SeaTier.Rare], .008f, "in a downpour more rare ones, and those of the special share too");
            Assert.AreEqual(0f, wet[SeaTier.Special]);
            var baited = Shares(Water(SkyKind.HeavyRain, place: "teapot"), .10f);
            Assert.Greater(baited[SeaTier.Rare], wet[SeaTier.Rare] + .03f, "bait and rod help");
            Assert.AreEqual(Shares(Water(hour: 20f))[SeaTier.Special], Shares(Water(hour: 20f), .4f)[SeaTier.Special], .003f, "but never with the special ones");
            Assert.AreEqual(.20f, Shares(Water(carbon: 80))[SeaTier.Trash], .01f);
            Assert.AreEqual(.40f, Shares(Water(carbon: 150))[SeaTier.Trash], .01f);
            Assert.Greater(SeaFishRules.SpecialShare(0), SeaFishRules.SpecialShare(30));
            Assert.Greater(SeaFishRules.SpecialShare(30), SeaFishRules.SpecialShare(80));
            Assert.Greater(SeaFishRules.SpecialShare(80), SeaFishRules.SpecialShare(130));
        }

        [Test]
        public void TheWaves_HurryTheBar_AndMoveItsGreenPart()
        {
            Assert.AreEqual(new[] { 1f, 1.05f, 1.12f, 1.20f }, new[] { 1, 2, 3, 4 }.Select(SeaFishRules.BarPace).ToArray());
            foreach (int waves in new[] { 1, 2 }) for (float t = 0f; t < 4f; t += .1f) Assert.AreEqual(.3f, SeaFishRules.Green(.3f, .2f, waves, t), 1e-5f, "quiet water leaves it alone");
            foreach (int waves in new[] { 3, 4 })
            {
                float least = 1f, most = 0f;
                for (float start = 0f; start <= .9f; start += .1f)
                    for (float t = 0f; t < 6f; t += .05f)
                    {
                        float now = SeaFishRules.Green(start, .1f, waves, t);
                        Assert.IsTrue(now >= 0f && now <= .9f + 1e-5f, "the green part stays on the bar");
                        if (Mathf.Abs(start - .5f) < .01f) (least, most) = (Mathf.Min(least, now), Mathf.Max(most, now));
                    }
                Assert.AreEqual(SeaFishRules.BarSway(waves) * 2f, most - least, .01f);
            }
            Assert.Less(SeaFishRules.Wait(SkyKind.HeavyRain), SeaFishRules.Wait(SkyKind.Sunny));
            Assert.Greater(SeaFishRules.Wait(SkyKind.Hot), 1f);
            foreach (SkyKind sky in Enum.GetValues(typeof(SkyKind))) Assert.IsNotEmpty(SeaFishRules.Tells(sky));
        }

        [Test]
        public void Noland_PaysAsLongAsHisPurseLasts_AndOneDearFishAlways()
        {
            Assert.AreEqual(new[] { 450, 600, 750, 900 }, Enumerable.Range(0, 4).Select(SeaMarket.Budget).ToArray());
            var log = SeaLog.Start(3);
            int day = Enumerable.Range(12, 90).First(log.Comes), none = Enumerable.Range(12, 90).First(d => !log.Comes(d));
            Assert.AreEqual(450, SeaMarket.Left(log, day, 0));
            Assert.AreEqual(0, SeaMarket.Left(log, none, 3), "no boat, no tide, no money");
            Assert.IsTrue(SeaMarket.CanPay(log, day, 0, 600), "one dearer than the purse, as the first of the day");
            SeaMarket.Paid(log, day, 0, 600);
            Assert.AreEqual(0, SeaMarket.Left(log, day, 0));
            Assert.IsFalse(SeaMarket.CanPay(log, day, 0, 12));
            log = SeaLog.Start(3);
            SeaMarket.Paid(log, day, 0, 30);
            Assert.AreEqual(420, SeaMarket.Left(log, day, 0));
            Assert.IsFalse(SeaMarket.CanPay(log, day, 0, 440), "not when something was sold before");
            Assert.IsTrue(SeaMarket.CanPay(log, day, 0, 420));
            int next = Enumerable.Range(day + 1, 90).First(log.Comes);
            Assert.AreEqual(450, SeaMarket.Left(log, next, 0), "the next tide fills it again");
        }

        [Test]
        public void TheBook_IsKeptInTheSave_AndOldSavesHaveAnEmptyOne()
        {
            var log = SeaLog.Start(9);
            var manta = SeaFish.Of("sea_manta");
            Assert.IsTrue(log.Fish.Write(manta, 400, 20, out bool record));
            Assert.IsTrue(record);
            Assert.IsFalse(log.Fish.Write(manta, 380, 20, out record));
            Assert.IsFalse(record);
            for (int i = 0; i < 9; i++) log.Fish.Write(SeaFish.Of("sea_receipt"), 30, 21 + i, out _);
            Assert.AreEqual(6, log.Fish.lines, "six lines and no more");
            for (int i = 0; i < 9; i++) log.Fish.Write(SeaFish.Of("sea_isopod"), 30, 21, out _);
            Assert.AreEqual(7, log.Fish.letters, "the eighth is not for everybody");
            Assert.AreEqual(3, log.Fish.Known);
            var copy = log.Copy();
            log.Fish.Write(manta, 500, 22, out _);
            Assert.AreEqual(400, copy.Fish.best[SeaFish.Page("sea_manta")], "a copy is a copy");
            var back = JsonUtility.FromJson<SeaLog>(JsonUtility.ToJson(copy));
            Assert.AreEqual(copy.Fish.caught, back.Fish.Whole().caught);
            Assert.AreEqual(6, back.Fish.lines);
            back.Fish.lastLetter = true;
            back.Fish.Write(SeaFish.Of("sea_isopod"), 30, 23, out _);
            Assert.AreEqual(SeaWords.Letters.Length, back.Fish.letters, "the eighth is for whoever has told the story of the city to its end");
            var old = JsonUtility.FromJson<SeaLog>("{\"version\":1,\"seed\":5,\"trips\":4}");
            Assert.AreEqual(0, old.Copy().Fish.Known);
            Assert.AreEqual(SeaFish.Kinds, old.Copy().Fish.caught.Length);
        }

        [Test]
        public void TheForecast_SaysWhatTheGameWillRoll()
        {
            var host = new GameObject("RealWeather");
            try
            {
                var weather = host.AddComponent<WeatherSystem>();
                var season = host.AddComponent<SeasonSystem>();
                for (int elapsed = 0; elapsed < 140; elapsed++)
                {
                    season.RefreshSeason(elapsed + 1);
                    Assert.AreEqual(season.CurrentSeason, SeaForecast.SeasonOn(elapsed));
                    weather.RollWeather(elapsed + 1, season.CurrentSeason);
                    Assert.AreEqual(WeatherSkyRules.Of(weather.CurrentWeather, elapsed), SeaForecast.On(elapsed), "day " + elapsed);
                }
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void EveryPlace_IsWhereTheChartSaysIt_AndTheSeventhDayComesOnceAWeek()
        {
            foreach (string id in SeaFish.All.Select(fish => fish.Place).Where(place => place != null).Distinct())
            {
                var middle = SeaPlaces.Middle(id);
                Assert.IsTrue(SeaMap.Waters.Contains(middle), id);
                Assert.AreEqual(id, SeaPlaces.At(middle, true), id);
                Assert.IsNotEmpty(SeaPlaces.Name(id));
                Assert.IsTrue(Enumerable.Range(0, 72).Select(i => middle + new Vector2(Mathf.Cos(i * 5f * Mathf.Deg2Rad), Mathf.Sin(i * 5f * Mathf.Deg2Rad)) * 19f)
                    .Any(at => SeaMap.Waters.Contains(at) && SeaMap.Shallows(at, true, out _, out _) <= 0f && SeaPlaces.At(at, true) == id), "the boat gets near enough to " + id);
            }
            Assert.IsNull(SeaPlaces.At(new Vector2(-58f, -20f), true), "off The Narrows there is only open water");
            foreach (int seed in new[] { 1, -50, 70001 }) Assert.AreEqual(20, Enumerable.Range(1, 140).Count(day => SeaFishRules.SeventhDay(seed, day)));
            Assert.IsTrue(MiniMapRules.TryZone(SeaNow.Scene, out var sea));
            var chart = Resources.Load<Texture2D>(sea.Picture);
            Assert.IsNotNull(chart);
            Assert.AreEqual(FilterMode.Point, chart.filterMode);
            Assert.AreEqual(SeaMap.Painted, sea.Land);
            foreach (string mark in new[] { "map_boat", "map_mermaid", "map_fish" }) Assert.IsTrue(WorldArt.Has(mark), mark);
        }

        [Test]
        public void ACatch_TeachesTheAngler_MoreForARareOne()
        {
            ItemDatabase.EnsureLoaded();
            int plain = FishingSkillExpRules.ResolveCatchExp("sea_kelp", 1), rare = FishingSkillExpRules.ResolveCatchExp("sea_angler", 1), best = FishingSkillExpRules.ResolveCatchExp("sea_oyster", 1);
            Assert.Greater(plain, 0);
            Assert.Greater(rare, plain);
            Assert.Greater(best, rare);
        }

        private static FoodCraftRecipeJson[] SeaDishes() =>
            JsonUtility.FromJson<FoodCraftRecipeListJson>(Resources.Load<TextAsset>("Data/FoodCraftRecipes").text).recipes.Where(one => one.id.StartsWith("FD-SEA")).ToArray();

        private static ItemDbEntry Item(string id)
        {
            Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry item), id);
            return item;
        }

        [Test]
        public void TheKitchen_KnowsFourDishesOfSeaFish_ForEatingMoreThanForSelling()
        {
            ItemDatabase.EnsureLoaded();
            var dishes = SeaDishes();
            CollectionAssert.AreEqual(new[] { "sea_sardine", "sea_shrimp", "sea_squid", "sea_crab" }, dishes.Select(one => one.inputs[0].itemId));
            Assert.AreEqual("GrilledFish", dishes[0].outputItemId, "the sardine takes the place of the fish in a dish that was there before");
            foreach (var dish in dishes)
            {
                Assert.IsTrue(NpcCraftFoodCraftRecipeRules.IsFoodRecipeId(dish.id), "on the Food page of the bench");
                var item = Item(dish.outputItemId);
                Assert.IsTrue(HeroFoodHeroBagEatBridge.IsEdibleFood(item.id) && item.hpBonus + item.staminaBonus >= 20, item.id + " does its eater good");
                Assert.IsTrue(WorldArt.Has("i_" + item.id), "no picture of " + item.id);
                int fish = dish.inputs.Sum(part => (SeaFish.Of(part.itemId)?.Price ?? 0) * part.qty), rest = dish.inputs.Sum(part => SeaFish.Of(part.itemId) != null ? 0 : Mathf.Max(Item(part.itemId).sellPrice, Item(part.itemId).npcBuyPrice) * part.qty);
                Assert.Less(item.sellPrice, fish + rest, item.id + ": as long as Noland can pay, the fish itself is worth more");
                Assert.Greater(item.sellPrice, rest, item.id + ": and when he cannot, it is worth the salt");
                CollectionAssert.IsNotEmpty(RecipeBookSources.Of(dish.inputs[0].itemId), "the recipe book says where it bites");
            }
        }

        [Test]
        public void TheRecipeBook_HasAHeadingForTheDishesOfTheSea()
        {
            // The book asks the bench for its recipes, so there has to be one.
            FoodCraftRecipeSystem.ClearInstanceForTests();
            var bench = new GameObject("Recipes");
            bench.AddComponent<FoodCraftRecipeSystem>().RegisterInstanceForEditModeTests();
            RecipeBookRules.ForgetForTests();
            try
            {
                foreach (var dish in SeaDishes())
                {
                    var page = RecipeBookRules.Find(dish.outputItemId);
                    Assert.IsNotNull(page, dish.outputItemId + " is not in the book");
                    Assert.AreEqual(page.ItemId == "GrilledFish" ? "Healing meals" : "From the sea", page.Section, page.ItemId);
                    Assert.IsTrue(page.Ways.Any(way => way.RecipeId == dish.id), "the book tells how it is made of what the sea gives: " + dish.id);
                }
                var headings = RecipeBookRules.Pages(RecipeBookRules.Chapter.Food).Select(page => page.Section).Distinct().ToList();
                Assert.AreEqual(headings.IndexOf("From the sea") + 1, headings.IndexOf("From the wild"), "the sea comes just before the wild");
            }
            finally
            {
                Object.DestroyImmediate(bench);
                FoodCraftRecipeSystem.ClearInstanceForTests();
                RecipeBookRules.ForgetForTests();
                RecipeBookSources.ForgetForTests();
            }
        }

        [Test]
        public void TheSeaAndTheCityBelow_BringLessThanAFifthOfADaysIncome()
        {
            // A day in the town brings about 6,000 G. Somebody who fishes twenty times on every day on which the boat comes, sells the dearest first,
            // cooks what Noland cannot pay, and empties Ottoline's purse with every tide, is the best case.
            ItemDatabase.EnsureLoaded();
            var kitchen = SeaDishes().Select(dish => (Fish: SeaFish.Of(dish.inputs[0].itemId).Price, Of: dish.inputs[0].qty,
                Gain: Item(dish.outputItemId).sellPrice - dish.inputs.Skip(1).Sum(part => Mathf.Max(Item(part.itemId).sellPrice, Item(part.itemId).npcBuyPrice) * part.qty))).ToArray();
            const int Days = 6000, Casts = 20;
            const float Fifth = 1200f;
            var skies = (SkyKind[])Enum.GetValues(typeof(SkyKind));
            var places = new[] { null, "blossom", "teapot", "cat", "coral", "pine", SeaPlaces.Whale, SeaPlaces.Margin };
            foreach (int power in new[] { 0, 3 })
            {
                var dice = new System.Random(5 + power);
                var log = SeaLog.Start(11);
                long gold = 0;
                for (int day = 12; day < 12 + Days; day++)
                {
                    if (!log.Comes(day)) continue;
                    var sky = skies[dice.Next(skies.Length)];
                    var caught = new List<int>();
                    for (int i = 0; i < Casts; i++)
                    {
                        var water = Water(sky, 8f + 14f * i / Casts, (SeasonType)(day / 40 % 4), places[dice.Next(places.Length)], 0, dice.Next(6) == 0, dice.Next(4) == 0, day % 7 == 0);
                        caught.Add(SeaFishRules.Pick(water, .2f, () => (float)dice.NextDouble()).Price);
                    }
                    var left = new List<int>();
                    foreach (int price in caught.OrderByDescending(price => price))
                    {
                        if (!SeaMarket.CanPay(log, day, power, price))
                        {
                            left.Add(price);
                            continue;
                        }
                        SeaMarket.Paid(log, day, power, price);
                        gold += price;
                    }
                    foreach (var dish in kitchen) gold += left.Count(price => price == dish.Fish) / dish.Of * dish.Gain;
                }
                float sea = gold / (float)Days, city = FantasyMerchant.Pearlmere.PearlRules.Purse(power) / (float)FantasyMerchant.Pearlmere.PearlRules.Week;
                TestContext.WriteLine($"power {power}: the sea {sea:0} G, the city {city:0} G a day");
                Assert.Less(sea + city, Fifth, "power " + power);
                Assert.Greater(sea, 200f, "a day at sea has to be worth its fare");
            }
        }

        [Test]
        public void EveryFish_IsNamedInTheOtherLanguages()
        {
            var said = SeaFish.All.Concat(SeaFish.Litter).SelectMany(fish => new[] { fish.Name, fish.About, fish.Where }).Concat(SeaMap.Isles.Where(isle => !isle.IsCoast).Select(isle => isle.Name));
            var known = new HashSet<string>(Resources.LoadAll<TextAsset>(LanguageBook.Folder).SelectMany(table => LanguageBook.Cells(table.text)).Select(row => row[0]));
            CollectionAssert.IsEmpty(said.Where(line => !known.Contains(line)), "not in Doc/Dev/Languages/words");
        }
    }
}
