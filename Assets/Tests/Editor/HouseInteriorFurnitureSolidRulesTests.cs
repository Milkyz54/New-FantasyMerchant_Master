using FantasyMerchant.House;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC — house furniture was trigger-only, so the player walked through the bed, the wardrobe and
    /// placed decorations. These lock which objects get a solid and that the solid stays inside the
    /// trigger, so the [E] prompt survives.
    /// </summary>
    public class HouseInteriorFurnitureSolidRulesTests
    {
        [Test]
        public void Furniture_Blocks()
        {
            Assert.IsTrue(HouseInteriorFurnitureSolidRules.ShouldBlock("Bed"));
            Assert.IsTrue(HouseInteriorFurnitureSolidRules.ShouldBlock("HomeWardrobe"));
            Assert.IsTrue(HouseInteriorFurnitureSolidRules.ShouldBlock("Placed_Sofa"));
        }

        [Test]
        public void ExitAndSpawn_StayWalkable()
        {
            Assert.IsFalse(
                HouseInteriorFurnitureSolidRules.ShouldBlock("HouseExit"),
                "Blocking the exit would trap the player in the house.");
            Assert.IsFalse(HouseInteriorFurnitureSolidRules.ShouldBlock("PlayerSpawn"));
            Assert.IsFalse(HouseInteriorFurnitureSolidRules.ShouldBlock("InteriorFloor"));
            Assert.IsFalse(HouseInteriorFurnitureSolidRules.ShouldBlock(string.Empty));
            Assert.IsFalse(HouseInteriorFurnitureSolidRules.ShouldBlock(null));
        }

        [Test]
        public void SolidIsInsetFromTheTrigger_SoThePromptStillFires()
        {
            // HouseInteriorManager builds the bed trigger at 2.2 x 1.4, the wardrobe at 1.8 x 1.2.
            Vector2 bed = HouseInteriorFurnitureSolidRules.ResolveSolidLocalSize(new Vector2(2.2f, 1.4f));
            Assert.AreEqual(1.7f, bed.x, 1e-4f);
            Assert.AreEqual(0.9f, bed.y, 1e-4f);

            Vector2 wardrobe = HouseInteriorFurnitureSolidRules.ResolveSolidLocalSize(new Vector2(1.8f, 1.2f));
            Assert.AreEqual(1.3f, wardrobe.x, 1e-4f);
            Assert.AreEqual(0.7f, wardrobe.y, 1e-4f);

            Assert.IsTrue(HouseInteriorFurnitureSolidRules.SolidStaysInsideTrigger(new Vector2(2.2f, 1.4f)));
            Assert.IsTrue(HouseInteriorFurnitureSolidRules.SolidStaysInsideTrigger(new Vector2(1.8f, 1.2f)));
        }

        [Test]
        public void TinyTrigger_StillGetsAUsableSolid_AndStaysInside()
        {
            Vector2 tiny = HouseInteriorFurnitureSolidRules.ResolveSolidLocalSize(new Vector2(0.2f, 0.2f));

            Assert.AreEqual(HouseInteriorFurnitureSolidRules.MinSolidLocalSize, tiny.x, 1e-4f);
            Assert.AreEqual(HouseInteriorFurnitureSolidRules.MinSolidLocalSize, tiny.y, 1e-4f);
        }
    }
}
