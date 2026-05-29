using System.Collections.Generic;
using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class BuildingCityBuffDetailRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void AppendDetailLines_Am007_IncludesTourismPerCopy()
        {
            var lines = new List<string>();
            BuildingCityBuffDetailRules.AppendDetailLines("AM007", lines);
            Assert.IsTrue(ContainsLine(lines, "Tourism +15%"));
            Assert.IsTrue(ContainsLine(lines, "Tourism +30% max"));
        }

        [Test]
        public void AppendDetailLines_Am010_IncludesSpeedAndCooldown()
        {
            var lines = new List<string>();
            BuildingCityBuffDetailRules.AppendDetailLines("AM010", lines);
            Assert.IsTrue(ContainsLine(lines, "Move speed +8%"));
            Assert.IsTrue(ContainsLine(lines, "Hero swap cooldown -5%"));
        }

        [Test]
        public void AppendDetailLines_Ec001_NoLines()
        {
            var lines = new List<string>();
            BuildingCityBuffDetailRules.AppendDetailLines("EC001", lines);
            Assert.AreEqual(0, lines.Count);
        }

        private static bool ContainsLine(List<string> lines, string fragment)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i] != null && lines[i].Contains(fragment))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
