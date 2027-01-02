using System.Linq;
using FantasyMerchant.Sounds;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The open sea has tunes of its own, and the boat is heard.</summary>
    public sealed class OpenSeaSoundsTests
    {
        private static string Plays(string place, float hour, string part = null) => SoundRules.Tune(new SoundScene { Name = place, Hour = hour, Part = part });

        [TestCase(8f, "sea_day")]
        [TestCase(18.9f, "sea_day")]
        [TestCase(19f, "sea_night")]
        [TestCase(21.9f, "sea_night")]
        public void TheSeaHasTunesOfItsOwn(float hour, string tune)
        {
            Assert.AreEqual(tune, Plays("OpenSea", hour));
            Assert.AreEqual("lake", Plays("LakeZone", hour), "the lake keeps its own");
            Assert.AreEqual("fleet", Plays("OpenSea", hour, "fleet"), "the Overdue Fleet comes first");
            Assert.AreEqual(SoundKind.Tune, SoundTable.Find(tune).Kind);
            Assert.IsTrue(SoundTable.Clip(SoundTable.Find(tune)), tune);
        }

        [Test]
        public void DuskIsSlowAtSea_AndTheFleetIsNot()
        {
            Assert.AreEqual(SoundTurn.Between("home_day", "home_night").Out, SoundTurn.Between("sea_day", "sea_night").Out);
            Assert.Less(SoundTurn.Between("sea_day", "fleet").Out, 1f);
            Assert.Less(SoundTurn.Between("sea_night", "lake").Out, 1f);
            Assert.IsTrue(SoundTurn.GoesOn("sea_day"), "after the fleet it goes on where it was");
        }

        [Test]
        public void TheWakeIsHeardAsFastAsTheBoatRuns_AndNowhereElse()
        {
            CollectionAssert.Contains(SoundRules.Airs, "boat_wake");
            Assert.AreEqual(SoundKind.Air, SoundTable.Find("boat_wake").Kind);
            var sea = new SoundScene { Name = "OpenSea", Hour = 12f };
            Assert.AreEqual(0f, SoundRules.Air("boat_wake", sea, new SoundAround { Swell = 4 }), "at anchor");
            Assert.AreEqual(.5f, SoundRules.Air("boat_wake", sea, new SoundAround { Way = .5f }));
            Assert.AreEqual(1f, SoundRules.Air("boat_wake", sea, new SoundAround { Way = 1f }));
            foreach (string place in new[] { "LakeZone", "Main", "Pearlmere", "PawprintHarbor", "Dungeon" })
                Assert.AreEqual(0f, SoundRules.Air("boat_wake", new SoundScene { Name = place, Hour = 12f }, new SoundAround { Way = 1f }), place);
        }

        [Test]
        public void EverythingTheBoatDoesHasItsNoise()
        {
            foreach (string id in new[] { "boat_sails_up", "boat_sails_down", "boat_anchor", "boat_about", "boat_creak", "boat_rope" })
            {
                var row = SoundTable.Find(id);
                Assert.IsNotNull(row, id);
                Assert.AreEqual(SoundKind.Noise, row.Kind, id);
                Assert.That(row.Seconds, Is.InRange(.5f, 2.5f), id);
                Assert.IsTrue(SoundTable.Clip(row), id);
            }
            Assert.AreEqual(SoundTable.All.Count, SoundTable.All.Keys.Distinct().Count());
        }
    }
}
