using FantasyMerchant.City;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HeroBuildingUnlockBridgeTests
    {
        [Test]
        public void MeetsDualGate_Am006_Hero14_Fails()
        {
            var def = new BuildingEntryJson { id = "AM006", unlockLevel = 10, heroUnlockLevel = 15 };
            Assert.IsFalse(HeroBuildingUnlockBridge.MeetsDualGate(def, 10, 14));
        }

        [Test]
        public void MeetsDualGate_Am006_Hero15_Passes()
        {
            var def = new BuildingEntryJson { id = "AM006", unlockLevel = 10, heroUnlockLevel = 15 };
            Assert.IsTrue(HeroBuildingUnlockBridge.MeetsDualGate(def, 10, 15));
        }

        [Test]
        public void MeetsDualGate_Am006_Merchant9_FailsEvenWithHero15()
        {
            var def = new BuildingEntryJson { id = "AM006", unlockLevel = 10, heroUnlockLevel = 15 };
            Assert.IsFalse(HeroBuildingUnlockBridge.MeetsDualGate(def, 9, 15));
        }

        [Test]
        public void MeetsDualGate_Am001_Hero1_Passes()
        {
            var def = new BuildingEntryJson { id = "AM001", unlockLevel = 2, heroUnlockLevel = 1 };
            Assert.IsTrue(HeroBuildingUnlockBridge.MeetsDualGate(def, 2, 1));
        }

        [Test]
        public void BuildGateHint_Am006_Hero14_MentionsHeroLevel()
        {
            var def = new BuildingEntryJson { id = "AM006", unlockLevel = 10, heroUnlockLevel = 15 };
            string hint = HeroBuildingUnlockBridge.BuildGateHintEnglish(def, 10, 14);
            Assert.IsTrue(hint.Contains("Hero Lv.15"));
        }
    }
}
