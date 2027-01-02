using System;
using System.IO;
using System.Linq;
using FantasyMerchant.Sounds;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The music of Plumhollow and of the last night, and the spoon that could not be heard.</summary>
    public sealed class ForgottenDebtSoundsTests
    {
        private static string Plays(string place, float hour) => SoundRules.Tune(new SoundScene { Name = place, Hour = hour });

        [TestCase(6f, "plum_day")]
        [TestCase(18.9f, "plum_day")]
        [TestCase(19f, "plum_night")]
        [TestCase(2f, "plum_night")]
        public void PlumhollowHasTunesOfItsOwn(float hour, string tune)
        {
            Assert.AreEqual(tune, Plays("Plumhollow", hour));
            Assert.AreEqual(SoundKind.Tune, SoundTable.Find(tune).Kind);
            StringAssert.StartsWith("market_", Plays("CityIndoor", hour), "the market keeps its own");
        }

        [Test]
        public void DuskIsSlowInPlumhollow_ButAnotherTownIsNot()
        {
            Assert.AreEqual(SoundTurn.Between("pearl_day", "pearl_night").Out, SoundTurn.Between("plum_day", "plum_night").Out);
            Assert.AreEqual(SoundTurn.Between("home_day", "home_night").Out, SoundTurn.Between("plum_night", "plum_day").Out);
            Assert.Less(SoundTurn.Between("plum_night", "pearl_night").Out, 1f, "two towns that begin with the same letter");
            Assert.IsTrue(SoundTurn.GoesOn("plum_day"));
        }

        [TestCase("last_song1")]
        [TestCase("last_song2")]
        [TestCase("last_song3")]
        [TestCase("last_dawn")]
        public void EveryEndingHasItsPiece(string id)
        {
            var row = SoundTable.Find(id);
            Assert.IsNotNull(row, id);
            Assert.AreEqual(SoundKind.Piece, row.Kind);
            Assert.That(row.Seconds, Is.InRange(30f, 60f));
            Assert.IsTrue(SoundTable.Clip(row), id);
        }

        [Test]
        public void TheSpoonIsAsLoudAsWhatIsHeardBesideIt()
        {
            float spoon = Loudness("debt_spoon");
            foreach (string other in new[] { "debt_bell", "debt_water", "plum_eaves", "plum_gong" })
                Assert.That(spoon / Loudness(other), Is.InRange(.3f, 3f), other);
        }

        // The loudest tenth of a second as it is played, read from the file itself.
        private static float Loudness(string id)
        {
            byte[] file = File.ReadAllBytes($"Assets/Resources/Sound/Noises/{id}.wav");
            int ears = BitConverter.ToInt16(file, 22), rate = BitConverter.ToInt32(file, 24), at = 12;
            while (BitConverter.ToInt32(file, at) != 0x61746164) at += 8 + BitConverter.ToInt32(file, at + 4);   // "data"
            int many = BitConverter.ToInt32(file, at + 4) / 2, window = rate * ears / 10;
            var wave = Enumerable.Range(0, many).Select(i => BitConverter.ToInt16(file, at + 8 + 2 * i) / 32768f).ToArray();
            float most = 0f;
            for (int i = 0; i + window <= many; i += window) most = Math.Max(most, wave.Skip(i).Take(window).Average(x => x * x));
            return (float)Math.Sqrt(most) * SoundTable.Find(id).Loud;
        }
    }
}
