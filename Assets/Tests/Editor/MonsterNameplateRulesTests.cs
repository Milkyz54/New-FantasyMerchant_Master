using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The label under a monster's feet is its name, never its id.
    /// </summary>
    public class MonsterNameplateRulesTests
    {
        private static IReadOnlyDictionary<string, string> RealNames()
        {
            TextAsset csv = Resources.Load<TextAsset>(MonsterNameplateHost.MonsterTypeCsvPath);
            Assert.IsNotNull(csv, "Fixed_Monster_Types is missing.");
            return MonsterNameplateRules.ParseMonsterNames(csv.text);
        }

        [Test]
        public void NamesComeFromTheRealCsv_NotASecondCopyInCode()
        {
            IReadOnlyDictionary<string, string> names = RealNames();

            Assert.AreEqual("Slime", MonsterNameplateRules.ResolveDisplayName("MS001", names));
            Assert.AreEqual("Phantom", MonsterNameplateRules.ResolveDisplayName("MS007", names));
        }

        [Test]
        public void EveryMonsterThatCanSpawn_HasAName()
        {
            IReadOnlyDictionary<string, string> names = RealNames();

            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                foreach (DungeonFloorMonsterLayoutRules.FloorMonsterLine line
                         in DungeonFloorMonsterLayoutRules.GetSpawnLines(floor))
                {
                    Assert.AreNotEqual(
                        MonsterNameplateRules.UnknownName,
                        MonsterNameplateRules.ResolveDisplayName(line.MonsterTypeId, names),
                        $"Floor {floor} spawns {line.MonsterTypeId} with no name in Fixed_Monster_Types.");
                }
            }
        }

        [Test]
        public void TheLabelIsTheNameAlone()
        {
            IReadOnlyDictionary<string, string> names = RealNames();
            Assert.AreEqual("Slime", MonsterNameplateRules.BuildLabel("MS001", names));
            foreach (string id in names.Keys) StringAssert.DoesNotContain(id, MonsterNameplateRules.BuildLabel(id, names));
        }

        [Test]
        public void AnUnnamedId_IsUnknown_NotACode()
        {
            Assert.AreEqual(MonsterNameplateRules.UnknownName, MonsterNameplateRules.BuildLabel("MS099", RealNames()));
        }

        [Test]
        public void MissingOrBrokenCsv_CostsLabelsNotAnException()
        {
            Assert.AreEqual(0, MonsterNameplateRules.ParseMonsterNames(null).Count);
            Assert.AreEqual(0, MonsterNameplateRules.ParseMonsterNames("   ").Count);

            // A header plus one malformed row and one good row: the good row still lands.
            Dictionary<string, string> mixed = MonsterNameplateRules.ParseMonsterNames(
                "MonsterID,Monster Type\nbroken-line-with-no-comma\nMS001,Slime\n,\nMS002,\n");
            Assert.AreEqual(1, mixed.Count);
            Assert.AreEqual("Slime", mixed["MS001"]);
        }

        [Test]
        public void BlankIds_FallBackInsteadOfThrowing()
        {
            IReadOnlyDictionary<string, string> names = RealNames();
            Assert.AreEqual(MonsterNameplateRules.UnknownName, MonsterNameplateRules.ResolveDisplayName(null, names));
            Assert.AreEqual(MonsterNameplateRules.UnknownName, MonsterNameplateRules.BuildLabel("  ", names));
            Assert.AreEqual("Slime", MonsterNameplateRules.ResolveDisplayName(" ms001 ", names));
        }
    }
}
