using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlumVisitTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        private static T Of<T>(string field) => (T)typeof(FarlightScene).GetField(field, Any).GetValue(null);

        [Test]
        public void TheTownIsInTheBuildSoTheWagonFindsIt() => Assert.True(PlayerPositionSaveBridge.IsSceneInBuildSettings(PlumTown.Scene));

        [Test]
        public void StorySpotsStandOnOpenGround()
        {
            foreach (string spot in new[] { "NoticeAt", "LanternAt", "RecordsAt" })
                Assert.True(PlumLand.Own.Open(Of<Vector2>(spot)), spot);
        }

        [Test]
        public void EveryCounterHasItsKeeperInTheTown()
        {
            foreach (string name in Of<string[]>("People"))
                Assert.AreEqual(1, PlumFolk.All.Count(one => PlumWords.Name(one.Id) == name), name);
        }
    }
}
