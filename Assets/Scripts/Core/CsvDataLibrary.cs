using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace FantasyMerchant.Core
{
    public class CsvDataLibrary : MonoBehaviour
    {
        [SerializeField] private List<TextAsset> dataFiles = new List<TextAsset>();
        [SerializeField] private TextAsset staminaCostTable;
        [SerializeField] private TextAsset bossEventTable;
        [SerializeField] private TextAsset bossHeartDropTable;
        [SerializeField] private TextAsset priceVolatilityTable;
        [SerializeField] private TextAsset heroSpecializationTable;
        [SerializeField] private TextAsset buildingBuffsTable;
        [SerializeField] private TextAsset buildingUpgradeCostsTable;
        [SerializeField] private TextAsset buildingMaintenanceCostsTable;
        [SerializeField] private TextAsset buildingRepairCostsTable;
        [SerializeField] private TextAsset loanPlansTable;
        [SerializeField] private TextAsset dungeonItemDropTable;
        [SerializeField] private TextAsset cropDataTable;

        public IReadOnlyList<TextAsset> DataFiles => dataFiles;
        public TextAsset StaminaCostTable => staminaCostTable;
        public TextAsset BossEventTable => bossEventTable;
        public TextAsset BossHeartDropTable => bossHeartDropTable;
        public TextAsset PriceVolatilityTable => priceVolatilityTable;
        public TextAsset HeroSpecializationTable => heroSpecializationTable;
        public TextAsset BuildingBuffsTable => buildingBuffsTable;
        public TextAsset BuildingUpgradeCostsTable => buildingUpgradeCostsTable;
        public TextAsset BuildingMaintenanceCostsTable => buildingMaintenanceCostsTable;
        public TextAsset BuildingRepairCostsTable => buildingRepairCostsTable;
        public TextAsset LoanPlansTable => loanPlansTable;
        public TextAsset DungeonItemDropTable => dungeonItemDropTable;
        public TextAsset CropDataTable => cropDataTable;

        public void Initialize()
        {
            staminaCostTable = ResolveAsset(staminaCostTable, "Data/StaminaCost");
            bossEventTable = ResolveAsset(bossEventTable, "Data/BossEventTable");
            bossHeartDropTable = ResolveAsset(bossHeartDropTable, "Data/BossHeartDropTable");
            priceVolatilityTable = ResolveAsset(priceVolatilityTable, "Data/PriceVolatility");
            heroSpecializationTable = ResolveAsset(heroSpecializationTable, "Data/HeroSpecialization");
            buildingBuffsTable = ResolveAsset(buildingBuffsTable, "Data/BuildingBuffs");
            buildingUpgradeCostsTable = ResolveAsset(buildingUpgradeCostsTable, "Data/BuildingUpgradeCosts");
            buildingMaintenanceCostsTable = ResolveAsset(buildingMaintenanceCostsTable, "Data/BuildingMaintenanceCosts");
            buildingRepairCostsTable = ResolveAsset(buildingRepairCostsTable, "Data/BuildingRepairCosts");
            loanPlansTable = ResolveAsset(loanPlansTable, "Data/LoanPlans");
            dungeonItemDropTable = ResolveAsset(dungeonItemDropTable, "Data/DungeonItemDropTable");
            cropDataTable = ResolveAsset(cropDataTable, "Data/CropData");

            if (dataFiles == null)
            {
                dataFiles = new List<TextAsset>();
            }

            dataFiles.Clear();
            AddIfExists(staminaCostTable);
            AddIfExists(bossEventTable);
            AddIfExists(bossHeartDropTable);
            AddIfExists(priceVolatilityTable);
            AddIfExists(heroSpecializationTable);
            AddIfExists(buildingBuffsTable);
            AddIfExists(buildingUpgradeCostsTable);
            AddIfExists(buildingMaintenanceCostsTable);
            AddIfExists(buildingRepairCostsTable);
            AddIfExists(loanPlansTable);
            AddIfExists(dungeonItemDropTable);
            AddIfExists(cropDataTable);

            // Include other runtime CSV/TextAssets under Data/ (skip Fixed_* — design backup only, different schemas).
            TextAsset[] allDataTables = Resources.LoadAll<TextAsset>("Data");
            for (int i = 0; i < allDataTables.Length; i++)
            {
                TextAsset ta = allDataTables[i];
                if (ta == null || ta.name.StartsWith("Fixed_", StringComparison.Ordinal))
                {
                    continue;
                }

                AddIfExists(ta);
            }
        }

        public bool HasTable(string fileNameWithoutExtension)
        {
            if (string.IsNullOrWhiteSpace(fileNameWithoutExtension))
            {
                return false;
            }

            string expected = fileNameWithoutExtension.Trim();
            return dataFiles.Any(file => file != null && file.name == expected);
        }

        private TextAsset ResolveAsset(TextAsset assigned, string resourcesPath)
        {
            return assigned != null ? assigned : Resources.Load<TextAsset>(resourcesPath);
        }

        private void AddIfExists(TextAsset asset)
        {
            if (asset != null && !dataFiles.Contains(asset))
            {
                dataFiles.Add(asset);
            }
        }
    }
}
