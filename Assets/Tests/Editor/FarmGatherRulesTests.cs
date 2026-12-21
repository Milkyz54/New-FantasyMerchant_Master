using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>FT-2: tool gathering rules (pure logic — tool → material mapping + gather outcome).</summary>
    public sealed class FarmGatherRulesTests
    {
        [Test]
        public void GetSpec_MapsEachKindToCorrectToolAndMaterial()
        {
            FarmGatherSpec tree = FarmGatherRules.GetSpec(FarmGatherKind.Tree);
            Assert.AreEqual("Axe", tree.RequiredToolId);
            Assert.AreEqual("WoodLog", tree.OutputItemId);

            FarmGatherSpec rock = FarmGatherRules.GetSpec(FarmGatherKind.Rock);
            Assert.AreEqual("Shovel", rock.RequiredToolId);
            Assert.AreEqual("GatherStone", rock.OutputItemId, "FarmEnhancement TL-SH01: a rock gives plain stone (MT-ST01)");

            FarmGatherSpec grass = FarmGatherRules.GetSpec(FarmGatherKind.GrassBush);
            Assert.AreEqual("Sickle", grass.RequiredToolId);
            Assert.AreEqual("WildGrass", grass.OutputItemId);

            FarmGatherSpec clay = FarmGatherRules.GetSpec(FarmGatherKind.ClayDeposit);
            Assert.AreEqual("Hoe", clay.RequiredToolId);
            Assert.AreEqual("Clay", clay.OutputItemId);
        }

        [Test]
        public void GetSpec_AllSpecsAreValidAndYieldPositive()
        {
            foreach (FarmGatherKind kind in System.Enum.GetValues(typeof(FarmGatherKind)))
            {
                FarmGatherSpec spec = FarmGatherRules.GetSpec(kind);
                Assert.IsTrue(spec.IsValid, kind + " spec invalid");
                Assert.Greater(spec.OutputQuantity, 0, kind + " output qty");
                Assert.Greater(spec.DurabilityCost, 0, kind + " durability cost");
                Assert.Greater(spec.RespawnDays, 0, kind + " respawn days");
            }
        }

        [Test]
        public void ResolveOutcome_NoTool_WhenToolCountZero()
        {
            Assert.AreEqual(FarmGatherOutcome.NoTool, FarmGatherRules.ResolveOutcome(0, 100));
        }

        [Test]
        public void ResolveOutcome_ToolBroken_WhenDurabilityZeroButOwned()
        {
            Assert.AreEqual(FarmGatherOutcome.ToolBroken, FarmGatherRules.ResolveOutcome(1, 0));
        }

        [Test]
        public void ResolveOutcome_Success_WhenOwnedAndHasDurability()
        {
            Assert.AreEqual(FarmGatherOutcome.Success, FarmGatherRules.ResolveOutcome(1, 1));
            Assert.AreEqual(FarmGatherOutcome.Success, FarmGatherRules.ResolveOutcome(2, 100));
        }

        [Test]
        public void ResolveOutcome_NoTool_TakesPriorityOverBrokenWhenNoneOwned()
        {
            Assert.AreEqual(FarmGatherOutcome.NoTool, FarmGatherRules.ResolveOutcome(0, 0));
        }

        [Test]
        public void ResolveEquippedOutcome_NoTool_WhenNothingEquipped()
        {
            Assert.AreEqual(FarmGatherOutcome.NoTool,
                FarmGatherRules.ResolveEquippedOutcome("", "Axe", 1, 100));
        }

        [Test]
        public void ResolveEquippedOutcome_WrongTool_WhenEquippedDoesNotMatchRequired()
        {
            // Axe equipped, but the node needs a Shovel — must not gather.
            Assert.AreEqual(FarmGatherOutcome.WrongTool,
                FarmGatherRules.ResolveEquippedOutcome("Axe", "Shovel", 1, 100));
        }

        [Test]
        public void ResolveEquippedOutcome_Success_WhenEquippedMatchesOwnedAndDurable()
        {
            Assert.AreEqual(FarmGatherOutcome.Success,
                FarmGatherRules.ResolveEquippedOutcome("Axe", "Axe", 1, 100));
        }

        [Test]
        public void ResolveEquippedOutcome_IsCaseInsensitiveOnToolId()
        {
            Assert.AreEqual(FarmGatherOutcome.Success,
                FarmGatherRules.ResolveEquippedOutcome("axe", "Axe", 1, 5));
        }

        [Test]
        public void ResolveEquippedOutcome_ToolBroken_WhenMatchedButZeroDurability()
        {
            Assert.AreEqual(FarmGatherOutcome.ToolBroken,
                FarmGatherRules.ResolveEquippedOutcome("Hoe", "Hoe", 1, 0));
        }

        [Test]
        public void ResolveEquippedOutcome_NoTool_WhenMatchedButNoLongerOwned()
        {
            Assert.AreEqual(FarmGatherOutcome.NoTool,
                FarmGatherRules.ResolveEquippedOutcome("Sickle", "Sickle", 0, 100));
        }
    }
}
