using System.IO;
using System.Linq;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The painted stage of The Forgotten Debt: scenes, the night market, the journal and the things that lie in it.</summary>
    public sealed class DebtScenesTests
    {
        private static readonly string[] Scenes =
        {
            "lastLake0", "lastLake1", "lastLake2", "lastLake3", "lastClerk1", "lastClerk2", "lastClerk3", "lastVow3", "lastVow4", "lastVow7", "lastEnd1", "lastEnd2", "lastEnd3",
            "lastFace0", "lastFace1", "lastFace2", "lastFace3", "lastMask", "lastIn", "lastOut", "lastInk", "lastCurtain", "lastDawn", "lastSlip",
            "lesson1", "lesson2", "lesson3", "lesson4", "lesson5", "lesson6", "sealDoor", "sealCellar", "sealFile", "sealMirror", "sealReply",
            "thirdPot", "thirdCuff", "thirdCity", "thirdLetter", "thirdBell", "thirdHalf", "memory0", "memory1", "memory2", "memory3", "memory4", "memory5",
            "mirror1_0", "mirror1_1", "mirror1_2", "mirror2_0", "mirror2_1", "mirror2_2", "mirror3_0", "mirror3_1", "mirror3_2", "mirror4_1", "mirror4_2", "cart", "market", "weigh", "lastCrown", "collector"
        };

        private static readonly TownArt Journal = new(() => 0f, null, ("j_", "PixelArt/Journal")), Market = new(() => 0f, null, ("m_", "PixelArt/NightMarket"));

        [Test]
        public void EverySceneFillsTheStageWithSharpDots()
        {
            foreach (string id in Scenes)
            {
                var one = TaleArt.Get(id);
                Assert.IsTrue(one, id);
                Assert.AreEqual(new Vector2(480f, 270f), one.rect.size, id);
                Assert.AreEqual(FilterMode.Point, one.texture.filterMode, id);
                Assert.IsTrue(TaleArt.Whole(id), id);
            }
        }

        [Test]
        public void NoTwoScenesAreTheSamePicture()
        {
            var seen = new System.Collections.Generic.Dictionary<string, string>();
            foreach (string id in Scenes.Concat(Enumerable.Range(0, 12).Select(n => "heartScene" + n)))
            {
                string print = System.Convert.ToBase64String(System.Security.Cryptography.MD5.Create().ComputeHash(File.ReadAllBytes("Assets/Resources/PixelArt/Tales/" + id + ".png")));
                Assert.IsFalse(seen.ContainsKey(print), id + " is " + (seen.TryGetValue(print, out var other) ? other : ""));
                seen[print] = id;
            }
        }

        [Test]
        public void SmallPicturesKeepTheirPlaceOnThePage()
        {
            for (int n = 0; n < 12; n++) Assert.AreEqual(new Vector2(251f, 102f), TaleArt.Get("heartScene" + n).rect.size);
            for (int n = 0; n < 3; n++) Assert.AreEqual(new Vector2(215f, 79f), TaleArt.Get("mirror5_" + n).rect.size);
            Assert.AreEqual(new Vector2(173f, 80f), TaleArt.Get("trail").rect.size);
            foreach (string bit in new[] { "petal", "glow", "bubble", "dust" })
                for (int n = 0; n < 2; n++) Assert.IsTrue(TaleArt.Get("air_" + bit + n), bit + n);
        }

        [Test]
        public void WhoeverMayBeAWitnessCanStandOnTheStage()
        {
            var who = new[] { "niko", "puri", "marisa", "marin", "namisa", "ayumi", "astra", "rawin", "set", "mawinie", "merchant" }.Concat(Enumerable.Range(0, 8).Select(n => "plum" + n));
            foreach (string id in who)
            {
                var one = TaleArt.Get("who_" + id);
                Assert.IsTrue(one, id);
                Assert.AreEqual(new Vector2(96f, 120f), one.rect.size, id);
                Assert.AreEqual(6f, one.pivot.y, .01f, id + " stands on their feet");
            }
            foreach (string id in new[] { "niko", "namisa", "astra", "rawin", "set", "marisa" }) Assert.AreEqual(new Vector2(84f, 56f), TaleArt.Get("bust_" + id).rect.size, id);
        }

        [Test]
        public void NerissaStaysInHerOwnLake()
        {
            Assert.IsFalse(TaleArt.Whole("thirdLake"));
            Assert.AreEqual("LakeSinger", TaleArt.Any("thirdLake").texture.name);
        }

        [Test]
        public void FindsAreShownAsTheyLieInTheJournal()
        {
            foreach (var (key, find) in new[] { ("postMinute", 4), ("postInk", 6), ("postTrader", 7), ("postStamp", 9), ("postCuff", 10), ("postDue", 11) })
                {
                Assert.AreEqual("Journal", TaleArt.Any(key).texture.name, key);
                Assert.AreEqual(Journal.Get("j_find" + find).rect, TaleArt.Any(key).rect, key);
            }
        }

        [Test]
        public void BothTownsHaveAJournalOfTheirOwn()
        {
            foreach (string town in new[] { "amber", "plum" })
            {
                Assert.AreEqual(new Vector2(640f, 360f), Journal.Get("j_" + town).rect.size, town);
                Assert.IsTrue(Journal.Get("j_say_" + town), town);
                Assert.IsTrue(Journal.Get("j_name_" + town), town);
                for (int page = 0; page < 5; page++)
                    foreach (string state in new[] { "-0", "-1" }) Assert.IsTrue(Journal.Get("j_" + town + page + state), town + page + state);
            }
        }

        [Test]
        public void EveryTraderHasAStallThatMoves()
        {
            for (int who = 0; who < 9; who++)
                for (int frame = 0; frame < 4; frame++) Assert.IsTrue(Market.Get("m_stall" + who + "-" + frame), who + "-" + frame);
            foreach (string stage in new[] { "street", "talk", "desk", "table" }) Assert.AreEqual(new Vector2(640f, 360f), Market.Get("m_" + stage).rect.size, stage);
            foreach (string part in new[] { "sign", "eaves", "scales", "balance", "lane-0", "lane-1", "weigh-0", "weigh-1", "hand", "small", "knock", "mask", "caspian" })
                Assert.IsTrue(Market.Get("m_" + part), part);
        }
    }
}
