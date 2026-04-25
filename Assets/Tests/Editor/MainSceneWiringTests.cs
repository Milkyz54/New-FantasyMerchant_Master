using FantasyMerchant.Core;
using FantasyMerchant.Tools.Editor;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class MainSceneWiringTests
    {
        [Test]
        public void MainScene_HasGameBootstrapperObject()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            PrototypeImplementationTool.RebuildMainSceneObjects();
            var bootstrapper = Object.FindAnyObjectByType<GameBootstrapper>();
            Assert.IsNotNull(bootstrapper, "Main scene must contain GameBootstrapper.");
        }

        [Test]
        public void MainScene_BootstrapperRequiredReferences_AreAssigned()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            PrototypeImplementationTool.RebuildMainSceneObjects();
            var bootstrapper = Object.FindAnyObjectByType<GameBootstrapper>();
            Assert.IsNotNull(bootstrapper, "GameBootstrapper missing.");

            var so = new UnityEditor.SerializedObject(bootstrapper);
            string[] requiredFields =
            {
                "csvLib",
                "ledger",
                "inventory",
                "time",
                "dailyCycle",
                "seasonSystem",
                "weatherSystem",
                "zoneManager",
                "tilemapLoader",
                "farmSystem",
                "fatigue",
                "heroRoster",
                "heroSpecializationBalance",
                "heroGradeExchange",
                "bossHeart",
                "bossRaid",
                "dungeonSystem",
                "city",
                "cityFinance",
                "passiveIncome",
                "market",
                "priceVolatility",
                "itemSink",
                "saveSystem"
            };

            foreach (string field in requiredFields)
            {
                var prop = so.FindProperty(field);
                Assert.IsNotNull(prop, $"Serialized field '{field}' not found.");
                Assert.IsNotNull(prop.objectReferenceValue, $"Field '{field}' is not assigned.");
            }
        }

        [Test]
        public void MainScene_BuildingInfoPanelPreviewReferences_AreAssigned()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            PrototypeImplementationTool.RebuildMainSceneObjects();
            var panel = Object.FindAnyObjectByType<BuildingInfoPanel>();
            Assert.IsNotNull(panel, "BuildingInfoPanel missing.");

            var so = new UnityEditor.SerializedObject(panel);
            string[] requiredFields =
            {
                "buildingIdText",
                "requiredHeartText",
                "upgradePreviewText",
                "repairPreviewText",
                "statusText",
                "citySystem"
            };

            foreach (string field in requiredFields)
            {
                var prop = so.FindProperty(field);
                Assert.IsNotNull(prop, $"Serialized field '{field}' not found.");
                Assert.IsNotNull(prop.objectReferenceValue, $"Field '{field}' is not assigned.");
            }
        }

        [Test]
        public void MainScene_UIManagerGlobalStatusText_IsAssigned()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            PrototypeImplementationTool.RebuildMainSceneObjects();
            var uiManager = Object.FindAnyObjectByType<UIManager>();
            Assert.IsNotNull(uiManager, "UIManager missing.");

            var so = new UnityEditor.SerializedObject(uiManager);
            var statusProp = so.FindProperty("globalStatusText");
            var clearButtonProp = so.FindProperty("clearStatusButton");
            Assert.IsNotNull(statusProp, "Serialized field 'globalStatusText' not found.");
            Assert.IsNotNull(clearButtonProp, "Serialized field 'clearStatusButton' not found.");
            Assert.IsNotNull(statusProp.objectReferenceValue, "Field 'globalStatusText' is not assigned.");
            Assert.IsNotNull(clearButtonProp.objectReferenceValue, "Field 'clearStatusButton' is not assigned.");
        }
    }
}
