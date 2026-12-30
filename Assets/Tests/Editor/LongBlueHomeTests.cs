using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.House;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>What is left of The Long Blue at home and for whoever sails on: Noland's pieces for the house, the sails of the evening, a tail, a song and an ear.</summary>
    public sealed class LongBlueHomeTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        [TearDown]
        public void Cleanup() => SeaArt.Forget();

        private static IEnumerable<SeaMakings.Piece> ForTheHouse => SeaMakings.All.Where(one => one.Id != SeaMakings.Sails);

        // ---- what Noland builds -------------------------------------------------------------------------------------------------------------

        [Test]
        public void TenPieces_AreInTheHousesList_WithASizeAndAPicture_AndNoShopSellsThem()
        {
            var store = new GameObject("House").AddComponent<HouseDecorationSystem>();
            try
            {
                Assert.AreEqual(10, ForTheHouse.Count());
                CollectionAssert.AllItemsAreUnique(SeaMakings.All.Select(one => one.Id));
                CollectionAssert.AllItemsAreUnique(SeaMakings.All.Select(one => one.Name));
                string sizes = Resources.Load<TextAsset>("Data/HouseFurnitureSizes").text;
                foreach (var piece in ForTheHouse)
                {
                    Assert.IsTrue(store.TryGetDefinition(piece.Id, out var known), piece.Id);
                    Assert.AreEqual((piece.Name, SeaMakings.Kind, 0), (known.nameEn, known.category, known.price), piece.Id);
                    Assert.IsTrue(WorldArt.Has("furn_" + piece.Id), "no picture of " + piece.Id);
                    StringAssert.Contains("\n" + piece.Id + ",", sizes.Replace("\r", ""));
                }
                // A lamp that switches itself is not drawn at all while it is off; these shine by themselves when it grows dark.
                foreach (string id in ForTheHouse.Select(one => one.Id).Append("MER_03"))
                    Assert.IsTrue(store.TryGetDefinition(id, out var piece) && !piece.autoLamp, id + " would vanish by day");
                CollectionAssert.AreEquivalent(ForTheHouse.Select(one => one.Id), store.GetDefinitionsInCategory(SeaMakings.Kind).Select(one => one.id), "a piece in the list that nobody builds");

                // The shop in the town has every kind on its list but this one.
                typeof(HouseDecorationSystem).GetProperty("Instance", Any)!.SetValue(null, store);
                var panel = store.gameObject.AddComponent<DecorationShopPanel>();
                var strip = new GameObject("Strip", typeof(RectTransform)).GetComponent<RectTransform>();
                strip.SetParent(store.transform, false);
                typeof(DecorationShopPanel).GetField("categoryStrip", Any)!.SetValue(panel, strip);
                typeof(DecorationShopPanel).GetMethod("RebuildCategoryButtons", Any)!.Invoke(panel, null);
                var kinds = strip.Cast<Transform>().Select(one => one.name).ToArray();
                Assert.Greater(kinds.Length, 3);
                CollectionAssert.DoesNotContain(kinds, "Cat_" + SeaMakings.Kind);
            }
            finally { Object.DestroyImmediate(store.gameObject); }
        }

        [Test]
        public void EachPiece_IsOfFishThatSwimOutThere_AndTheirPagesSayWhatFor()
        {
            var used = new HashSet<SeaFish>();
            foreach (var piece in SeaMakings.All)
            {
                Assert.That(piece.Needs.Length, Is.InRange(1, 2), piece.Id);
                foreach (var (fish, count) in piece.Needs)
                {
                    Assert.IsNotNull(fish, piece.Id);
                    Assert.AreNotEqual(SeaTier.Trash, fish.Tier, piece.Id);
                    Assert.That(count, Is.InRange(1, 3), piece.Id);
                    Assert.IsTrue(used.Add(fish), $"{fish.Name} goes into two pieces, and its page knows only one");
                    StringAssert.Contains(piece.Name, SeaMakings.Line(fish));
                    StringAssert.Contains(fish.Name, piece.Price);
                }
                // The rarer the creature, the fewer of it.
                if (piece.Needs.Any(need => need.Fish.Tier >= SeaTier.Rare)) Assert.IsTrue(piece.Needs.All(need => need.Count == 1), piece.Id);
            }
            foreach (var fish in SeaFish.All.Where(one => !used.Contains(one))) Assert.IsNull(SeaMakings.Line(fish), fish.Name);
            // The other three special ones have something else to do: one is read, one is looked into, and one is a king.
            CollectionAssert.AreEquivalent(new[] { "manta", "sailfish", "dragon" }, used.Where(one => one.Tier == SeaTier.Special).Select(one => one.Art));
        }

        [Test]
        public void TheRug_IsWalkedOn_AndTheMapHangsOnTheWall_AndTheRestStandsInTheWay()
        {
            foreach (var piece in ForTheHouse)
            {
                bool rug = piece.Id == "TIDE_03", wall = piece.Id is "TIDE_08" or "TIDE_09";
                Assert.AreEqual(rug, HouseFurnitureSizes.IsRug(piece.Id), piece.Id);
                Assert.AreEqual(wall, HouseFurnitureSizes.Hangs(piece.Id), piece.Id);
                Assert.IsFalse(HouseFurnitureSizes.IsSurface(piece.Id), piece.Id);
            }
            Assert.IsFalse(HouseFurnitureSizes.IsRug("FLOOR_01"));
        }

        [Test]
        public void TheSails_AreSewnForBothSides_AndTheSaveKeepsThem()
        {
            foreach (string part in new[] { "lb_sunsail_r", "lb_sunsail_l", "lb_sunrig_r", "lb_sunrig_l" })
            {
                var evening = SeaArt.Frames(part);
                var own = WorldArt.Frames(part.Replace("sun", ""));
                Assert.Greater(own.Length, 0, part);
                Assert.AreEqual(own.Length, evening.Length, part);
                for (int i = 0; i < own.Length; i++) Assert.AreEqual((own[i].rect.size, own[i].pivot), (evening[i].rect.size, evening[i].pivot), $"{part}: the new sails hang somewhere else");
            }
            Assert.IsTrue(WorldArt.Has("i_" + SeaMakings.Sails));
            var log = SeaLog.Start(5);
            Assert.IsFalse(log.sunSails);
            log.sunSails = true;
            Assert.IsTrue(JsonUtility.FromJson<SeaLog>(JsonUtility.ToJson(log.Copy())).sunSails);
            Assert.IsFalse(JsonUtility.FromJson<SeaLog>("{\"version\":1,\"seed\":5,\"trips\":4}").sunSails, "an old save");
        }

        // ---- on the water ---------------------------------------------------------------------------------------------------------------------

        [Test]
        public void HerTail_AndTheEarOfTheIsland_HaveTheirPictures()
        {
            var beats = (float[])typeof(SeaLife).GetField("TailBeats", Any)!.GetValue(null);
            Assert.AreEqual(beats.Length, SeaArt.Frames("lb_tail").Length);
            Assert.That(beats.Sum(), Is.InRange(3f, 5f), "she waves once, and one has the time to see it");
            Assert.Greater(SeaArt.Frames("lb_tail").Max(one => one.rect.width) / 24f, 8f, "as wide as a street");
            Assert.AreEqual(3, SeaArt.Frames("lb_ear").Length);
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, ((int[])typeof(SeaLife).GetField("Flicks", Any)!.GetValue(null)).Distinct());
        }

        [Test]
        public void HerTail_ComesUpInDeepWater_AndWhollyInThePicture_NearlyEverywhereOnHerRoad()
        {
            // At rest in a wide window and in one of the old shape, and at the wheel under full sail to either side; as the camera lies to the boat then.
            foreach (var (view, way) in new[]
            {
                (new Rect(-12.8f, -6.4f, 28.4f, 16f), 0f), (new Rect(-9.2f, -6.4f, 21.3f, 16f), 0f), (new Rect(-20.2f, -11.3f, 48f, 27f), 7f), (new Rect(-27.7f, -11.3f, 48f, 27f), -7f),
            })
            {
                int all = 0, none = 0;
                for (float x = -30f; x <= 30f; x += 1.5f)
                    for (float y = -9f; y <= 9f; y += 1.5f)
                    {
                        var boat = SeaMap.WhaleRoad + new Vector2(x, y);
                        if (SeaShores.Touches(boat, true)) continue;
                        all++;
                        if (SeaLife.Beside(boat, new Vector2(way, 0f), way < 0f ? -1f : 1f, view) is not { } at)
                        {
                            none++;
                            continue;
                        }
                        Assert.That(at.x - boat.x, Is.InRange(view.xMin + 4.2f, view.xMax - 4.2f), $"cut off by the edge of the picture beside {boat}");
                        Assert.IsTrue(SeaShores.Open(at, 4.2f, 1.8f, true), $"at the beach, beside {boat}");
                    }
                Assert.Greater(all, 400);
                Assert.Less(none / (float)all, .1f, "too many places where she does not come up");
            }
        }

        [Test]
        public void WhoLooksOverTheRail_NamesHerOnlyToWhoeverHasSeenHer()
        {
            string Heard(string at, int ending)
            {
                var said = new HashSet<string>();
                for (int seed = 0; seed < 40; seed++)
                    for (int day = 12; day < 40; day++) said.Add(SeaGuests.Greets(new SeaLog { seed = seed, pearl = new PearlLog { at = at, ending = ending } }, day));
                Assert.AreEqual(SeaWords.Guests.Length, said.Count, "one of their lines is never heard");
                return said.Single(line => line == SeaWords.FathomTurned || line == SeaWords.FathomCameBy || line == SeaWords.FloorSighed);
            }
            Assert.AreEqual(SeaWords.FloorSighed, Heard(PearlStory.Listen, 0));
            Assert.AreEqual(SeaWords.FloorSighed, Heard("r3_door", 0));
            Assert.AreEqual(SeaWords.FathomTurned, Heard("r4_brine", 0));
            Assert.AreEqual(SeaWords.FathomCameBy, Heard("r5_waking", 1));
            Assert.AreEqual(SeaWords.FathomTurned, Heard("r5_waking", 2));
        }

        [Test]
        public void TheCaptain_HasAWordForEverySpecialFish_WithoutWakingUp()
        {
            var words = SeaFish.All.Where(one => one.Tier == SeaTier.Special).Select(one => SeaWords.Shown(one.Art)).ToArray();
            CollectionAssert.AllItemsAreUnique(words);
            foreach (string line in words) Assert.IsTrue(line.StartsWith("Zzz…", StringComparison.Ordinal), line);
        }

        // ---- the words ------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void EveryLineAboutThem_IsWholeInTheOtherLanguages()
        {
            var said = new List<string>();
            foreach (var piece in SeaMakings.All)
            {
                said.AddRange(new[] { piece.Name, piece.Price, string.Format(SeaWords.Built, piece.Name) });
                said.AddRange(piece.Needs.Select(need => SeaMakings.Line(need.Fish)));
            }
            said.AddRange(SeaFish.All.Select(one => SeaWords.Shown(one.Art)));
            said.AddRange(new[] { SeaWords.FathomTurned, SeaWords.FathomCameBy, SeaWords.FloorSighed, "Category: " + char.ToUpperInvariant(SeaMakings.Kind[0]) + SeaMakings.Kind[1..], "Category: Pearl" });
            foreach (var tongue in GameLanguage.All.Skip(1))
            {
                var book = LanguageBook.Read(tongue.Code);
                foreach (string line in said.Distinct()) Assert.AreNotEqual(line, book.Say(line), $"{tongue.Code}: {line}");
                CollectionAssert.IsEmpty(book.Missing, tongue.Code);
            }
        }
    }
}
