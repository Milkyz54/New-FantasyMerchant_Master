using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class CoachMarkPlantAdvanceRulesTests
    {
        [Test]
        public void ShouldFinalize_OnSaveSteps4Through6()
        {
            Assert.IsTrue(CoachMarkPlantAdvanceRules.ShouldFinalizePlantAdvance(4));
            Assert.IsTrue(CoachMarkPlantAdvanceRules.ShouldFinalizePlantAdvance(5));
            Assert.IsTrue(CoachMarkPlantAdvanceRules.ShouldFinalizePlantAdvance(6));
        }

        [Test]
        public void ShouldFinalize_NotOnStep3Or7()
        {
            Assert.IsFalse(CoachMarkPlantAdvanceRules.ShouldFinalizePlantAdvance(3));
            Assert.IsFalse(CoachMarkPlantAdvanceRules.ShouldFinalizePlantAdvance(7));
        }
    }
}
