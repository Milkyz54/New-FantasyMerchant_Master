using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Found by the §16.3 simulation on 2026-12-20: floors 4 and 7 were easier than floor 3 because two monsters never
    /// got the strength their table gives them, and 33 gear recipes asked for a steel bar that nothing in the game gave.
    /// </summary>
    public sealed class DungeonMatchesItsTablesV9Tests
    {
        // Slime is left out: the table says 50 HP, the prefab 30, and the owner has played and passed it at 30.
        [TestCase("BasicEnemy_Goblin_MS002", "MS002")]
        [TestCase("BasicEnemy_Wolf_MS003", "MS003")]
        [TestCase("BasicEnemy_Floor2", "MS004")]
        [TestCase("BasicEnemy_Orc_MS005", "MS005")]
        [TestCase("BasicEnemy_Floor3", "MS006")]
        [TestCase("BasicEnemy_Phantom_MS007", "MS007")]
        public void AMonster_IsAsStrongAsItsTableSays(string prefab, string monsterId)
        {
            string[] row = null;
            foreach (string line in Resources.Load<TextAsset>("Data/Fixed_Monster_Types").text.Split('\n'))
            {
                if (line.StartsWith(monsterId + ","))
                {
                    row = line.Split(',');
                }
            }

            Assert.IsNotNull(row, monsterId);
            SimpleEnemy enemy = Resources.Load<GameObject>("Prefabs/Enemies/" + prefab).GetComponent<SimpleEnemy>();
            Assert.AreEqual(monsterId, enemy.MonsterTypeId);
            Assert.AreEqual(float.Parse(row[3]), (float)Field("baseHp").GetValue(enemy), row[1] + " HP");
            Assert.AreEqual(int.Parse(row[4]), (int)Field("attackDamage").GetValue(enemy), row[1] + " attack");
        }

        [Test]
        public void EveryPieceOfGear_IsMadeOfThingsTheGameGives()
        {
            var found = new HashSet<string>();
            foreach (string line in Resources.Load<TextAsset>("Data/DungeonItemDropTable").text.Split('\n'))
            {
                string[] row = line.Split(',');
                if (row.Length > 1)
                {
                    found.Add(row[1].Trim());
                }
            }

            foreach (FarmGatherKind kind in System.Enum.GetValues(typeof(FarmGatherKind)))
            {
                found.Add(FarmGatherRules.GetSpec(kind).OutputItemId);
            }

            var missing = new List<string>();
            foreach (string id in WeaponCraftByHeroCatalog.GetRecipeIds())
            {
                WeaponCraftByHeroCatalog.TryGetRecipe(id, out WeaponCraftByHeroRecipeJson recipe);
                foreach (WeaponCraftByHeroInputJson input in recipe.inputs)
                {
                    if (!found.Contains(input.itemId) && ItemDatabase.GetNpcBuyPrice(input.itemId) <= 0)
                    {
                        missing.Add(recipe.outputItemId + " needs " + input.itemId);
                    }
                }
            }

            Assert.AreEqual(0, missing.Count, string.Join(", ", missing));
        }

        private static FieldInfo Field(string name) =>
            typeof(SimpleEnemy).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
    }
}
