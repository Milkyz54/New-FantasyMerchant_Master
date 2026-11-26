using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 §26.4 #3 — warn (and require a second press) before rerolling a grade A/S hero.</summary>
    public class HeroGradeRerollWarningV9Tests
    {
        [TestCase(HeroGrade.C, false)]
        [TestCase(HeroGrade.B, false)]
        [TestCase(HeroGrade.A, true)]
        [TestCase(HeroGrade.S, true)]
        public void ShouldWarn_FromGradeA(HeroGrade grade, bool expected)
        {
            Assert.AreEqual(expected, HeroGradeRerollWarningRules.ShouldWarn(grade));
        }

        [Test]
        public void SecondPress_SameHeroAndHeart_WithinWindow_Confirms()
        {
            Assert.IsTrue(HeroGradeRerollWarningRules.IsConfirmed("HERO_A|HEART_T1", 10f, "HERO_A|HEART_T1", 12f));
            Assert.IsFalse(HeroGradeRerollWarningRules.IsConfirmed("HERO_A|HEART_T1", 10f, "HERO_A|HEART_T1", 16f), "window expired");
            Assert.IsFalse(HeroGradeRerollWarningRules.IsConfirmed("HERO_A|HEART_T1", 10f, "HERO_A|HEART_T2", 11f), "different heart");
            Assert.IsFalse(HeroGradeRerollWarningRules.IsConfirmed(null, 10f, "HERO_A|HEART_T1", 11f));
            StringAssert.Contains("LOWER", HeroGradeRerollWarningRules.BuildWarning("HERO_A", HeroGrade.S));
        }
    }
}
