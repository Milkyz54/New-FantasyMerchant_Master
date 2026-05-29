using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class SkillProgressionRulesTests
    {
        [Test]
        public void GetProgress_AtZeroExp_IsLevelOneWithZeroFill()
        {
            int[] thresholds = { 0, 100, 250 };
            SkillProgressionRules.ExpProgress progress = SkillProgressionRules.GetProgress(thresholds, 20, 0);

            Assert.AreEqual(1, progress.level);
            Assert.IsFalse(progress.isMax);
            Assert.AreEqual(0, progress.expInLevel);
            Assert.AreEqual(100, progress.expNeededInLevel);
            Assert.AreEqual(0f, progress.fill01, 0.001f);
        }

        [Test]
        public void GetProgress_MidLevel_HasExpectedFill()
        {
            int[] thresholds = { 0, 100, 250 };
            SkillProgressionRules.ExpProgress progress = SkillProgressionRules.GetProgress(thresholds, 20, 150);

            Assert.AreEqual(2, progress.level);
            Assert.AreEqual(50, progress.expInLevel);
            Assert.AreEqual(150, progress.expNeededInLevel);
            Assert.AreEqual(50f / 150f, progress.fill01, 0.001f);
        }

        [Test]
        public void GetProgress_AtMaxLevel_IsMaxWithFullBar()
        {
            int[] thresholds = { 0, 100, 250 };
            SkillProgressionRules.ExpProgress progress = SkillProgressionRules.GetProgress(thresholds, 2, 500);

            Assert.AreEqual(2, progress.level);
            Assert.IsTrue(progress.isMax);
            Assert.AreEqual(1f, progress.fill01, 0.001f);
        }
    }
}
