using FantasyMerchant.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    public static class BootstrapReferenceValidator
    {
        [MenuItem("Tools/FantasyMerchant/Validate/Validate Main Bootstrap References")]
        public static void ValidateMainBootstrapReferences()
        {
            const string mainScenePath = "Assets/Scenes/Main.unity";
            if (!System.IO.File.Exists(mainScenePath))
            {
                Debug.LogError("[Validate] Main scene does not exist. Run setup first.");
                return;
            }

            EditorSceneManager.OpenScene(mainScenePath, OpenSceneMode.Single);
            GameBootstrapper bootstrapper = ResolveBootstrapperFromScene();
            if (bootstrapper == null)
            {
                PrototypeImplementationTool.RebuildMainSceneObjects();
                bootstrapper = ResolveBootstrapperFromScene();
                if (bootstrapper == null)
                {
                    Debug.LogError("[Validate] GameBootstrapper missing in Main scene.");
                    return;
                }
            }

            SerializedObject so = new SerializedObject(bootstrapper);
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
                "delinquencySystem",
                "passiveIncome",
                "market",
                "priceVolatility",
                "itemSink",
                "saveSystem"
            };

            bool ok = true;
            foreach (string field in requiredFields)
            {
                SerializedProperty prop = so.FindProperty(field);
                if (prop == null || prop.objectReferenceValue == null)
                {
                    ok = false;
                    Debug.LogError($"[Validate] Missing bootstrap reference: {field}");
                }
            }

            Debug.Log(ok ? "[Validate] Main bootstrap references PASS" : "[Validate] Main bootstrap references FAIL");
        }

        private static GameBootstrapper ResolveBootstrapperFromScene()
        {
            GameObject systemsRoot = GameObject.Find("Systems");
            if (systemsRoot == null)
            {
                return null;
            }

            Transform bootstrapTransform = systemsRoot.transform.Find("GameBootstrapper");
            if (bootstrapTransform == null)
            {
                return null;
            }

            return bootstrapTransform.GetComponent<GameBootstrapper>();
        }
    }
}
