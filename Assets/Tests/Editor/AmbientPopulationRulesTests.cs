using FantasyMerchant.Ambient;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class AmbientPopulationRulesTests
    {
        [Test]
        public void BasePedestrianCount_IsPositive()
        {
            Assert.AreEqual(12, PedestrianPopulationRules.BasePedestrianCount);
        }
    }
}
