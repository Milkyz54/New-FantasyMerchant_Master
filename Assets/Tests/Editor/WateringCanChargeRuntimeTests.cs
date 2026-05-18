using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WateringCanChargeRuntimeTests
    {
        [TearDown]
        public void TearDown()
        {
            WateringCanChargeRuntime.SetCharge(WateringCanChargeRuntime.MaxCharge);
        }

        [Test]
        public void RefillToMax_FromEmpty_SetsMaxCharge()
        {
            WateringCanChargeRuntime.SetCharge(0);
            WateringCanChargeRuntime.RefillToMax();
            Assert.AreEqual(WateringCanChargeRuntime.MaxCharge, WateringCanChargeRuntime.CurrentCharge);
        }

        [Test]
        public void TryConsumeOne_DecrementsCharge()
        {
            WateringCanChargeRuntime.SetCharge(2);
            Assert.IsTrue(WateringCanChargeRuntime.TryConsumeOne(out int remaining));
            Assert.AreEqual(1, remaining);
        }

        [Test]
        public void RefillMissingToMax_FromPartial_AddsOnlyMissingUnits()
        {
            WateringCanChargeRuntime.SetCharge(1);
            int added = WateringCanChargeRuntime.RefillMissingToMax();
            Assert.AreEqual(4, added);
            Assert.AreEqual(WateringCanChargeRuntime.MaxCharge, WateringCanChargeRuntime.CurrentCharge);
        }

        [Test]
        public void RefillMissingToMax_WhenFull_AddsZero()
        {
            WateringCanChargeRuntime.SetCharge(WateringCanChargeRuntime.MaxCharge);
            Assert.AreEqual(0, WateringCanChargeRuntime.RefillMissingToMax());
        }
    }
}
