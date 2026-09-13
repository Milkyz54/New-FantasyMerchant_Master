using FantasyMerchant.City;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WorldEventNotificationRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void BloodMoonTrigger_MapsToBloodMoonNotificationType()
        {
            bool mapped = WorldEventNotificationRules.TryMapNightEvent(
                NightEventType.BloodMoon,
                out WorldEventNotificationType type);

            Assert.IsTrue(mapped);
            Assert.AreEqual(WorldEventNotificationType.BloodMoon, type);
        }

        [Test]
        public void BloodMoonTrigger_FormatsTitleAndDungeonBuffHints()
        {
            string message = WorldEventNotificationRules.FormatMessage(WorldEventNotificationType.BloodMoon);

            Assert.IsTrue(message.Contains("Blood Moon"));
            Assert.IsTrue(message.Contains("+30%"));
            Assert.IsTrue(message.Contains("\u00D71.5"));
            Assert.AreEqual(ToastQueueStyle.Neutral, WorldEventNotificationRules.ResolveToastStyle(WorldEventNotificationType.BloodMoon));
        }

        [Test]
        public void CarbonCrisisTrigger_DetectsCrisisBandAndWarningIcon()
        {
            Assert.IsTrue(WorldEventNotificationRules.IsCarbonCrisis(115));
            Assert.IsFalse(WorldEventNotificationRules.IsCarbonCrisis(100));
            Assert.IsTrue(WorldEventNotificationRules.RequiresWarningIcon(WorldEventNotificationType.CarbonCrisis));
        }

        [Test]
        public void CarbonCrisisTrigger_FormatsWarningMessageWithNetCarbon()
        {
            string message = WorldEventNotificationRules.FormatMessage(WorldEventNotificationType.CarbonCrisis, 115);

            Assert.IsTrue(message.Contains("\u26A0"));
            Assert.IsTrue(message.Contains("115"));
            Assert.AreEqual(ToastQueueStyle.Failure, WorldEventNotificationRules.ResolveToastStyle(WorldEventNotificationType.CarbonCrisis));
            Assert.AreEqual(ToastQueuePriority.P1_High, WorldEventNotificationRules.ResolvePriority(WorldEventNotificationType.CarbonCrisis));
        }

        [Test]
        public void NightFestivalTrigger_MapsToFestivalNotificationType()
        {
            bool mapped = WorldEventNotificationRules.TryMapNightEvent(
                NightEventType.NightFestival,
                out WorldEventNotificationType type);

            Assert.IsTrue(mapped);
            Assert.AreEqual(WorldEventNotificationType.Festival, type);
            Assert.AreEqual(ToastQueueStyle.Success, WorldEventNotificationRules.ResolveToastStyle(type));
        }
    }
}
