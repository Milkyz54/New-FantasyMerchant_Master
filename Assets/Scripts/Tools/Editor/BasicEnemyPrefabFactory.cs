#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Builds BasicEnemy prefabs under Assets/Prefabs/Enemies and copies to Assets/Resources/Prefabs/Enemies for runtime loading.
    /// </summary>
    public static class BasicEnemyPrefabFactory
    {
        private const string DisplayFolder = "Assets/Prefabs/Enemies";
        private const string ResourcesFolder = "Assets/Resources/Prefabs/Enemies";

        // Aligns with Fixed_Monster_Types.csv / DungeonItemDropTable (MS001–MS007).
        public const string MonsterIdSlime = "MS001";
        public const string MonsterIdGoblin = "MS002";
        public const string MonsterIdWolf = "MS003";
        public const string MonsterIdSkeleton = "MS004";
        public const string MonsterIdOrc = "MS005";
        public const string MonsterIdElemental = "MS006";
        public const string MonsterIdPhantom = "MS007";

        [MenuItem("FantasyMerchant/Create Basic Enemy Prefabs")]
        public static void CreateAllFromMenu()
        {
            GenerateAll();
        }

        /// <summary>
        /// Entry point for Unity batch: -executeMethod FantasyMerchant.Tools.Editor.BasicEnemyPrefabFactory.GenerateAll
        /// </summary>
        public static void GenerateAll()
        {
            EnsureFolder("Assets/Prefabs");
            EnsureFolder(DisplayFolder);
            EnsureFolder("Assets/Resources");
            EnsureFolder("Assets/Resources/Prefabs");
            EnsureFolder(ResourcesFolder);

            Sprite squareSprite = CreateTransient1x1WhiteSprite();

            GameObject baseRoot = BuildEnemyInstance("BasicEnemy", squareSprite, baseHp: 30f, attackDamage: 5, moveSpeed: 2f, MonsterIdSlime);
            SavePrefabPair(baseRoot, $"{DisplayFolder}/BasicEnemy.prefab");

            GameObject f1 = BuildEnemyInstance("BasicEnemy_Floor1", squareSprite, 30f, 5, 2f, MonsterIdSlime);
            SavePrefabPair(f1, $"{DisplayFolder}/BasicEnemy_Floor1.prefab");

            GameObject f2 = BuildEnemyInstance("BasicEnemy_Floor2", squareSprite, 200f, 20, 3f, MonsterIdSkeleton);
            SavePrefabPair(f2, $"{DisplayFolder}/BasicEnemy_Floor2.prefab");

            GameObject f3 = BuildEnemyInstance("BasicEnemy_Floor3", squareSprite, 400f, 30, 4f, MonsterIdElemental);
            SavePrefabPair(f3, $"{DisplayFolder}/BasicEnemy_Floor3.prefab");

            GameObject goblin = BuildEnemyInstance("BasicEnemy_Goblin_MS002", squareSprite, 100f, 10, 2.5f, MonsterIdGoblin);
            SavePrefabPair(goblin, $"{DisplayFolder}/BasicEnemy_Goblin_MS002.prefab");

            GameObject wolf = BuildEnemyInstance("BasicEnemy_Wolf_MS003", squareSprite, 150f, 15, 3.5f, MonsterIdWolf);
            SavePrefabPair(wolf, $"{DisplayFolder}/BasicEnemy_Wolf_MS003.prefab");

            GameObject orc = BuildEnemyInstance("BasicEnemy_Orc_MS005", squareSprite, 300f, 25, 2f, MonsterIdOrc);
            SavePrefabPair(orc, $"{DisplayFolder}/BasicEnemy_Orc_MS005.prefab");

            GameObject phantom = BuildEnemyInstance("BasicEnemy_Phantom_MS007", squareSprite, 500f, 40, 3f, MonsterIdPhantom);
            SavePrefabPair(phantom, $"{DisplayFolder}/BasicEnemy_Phantom_MS007.prefab");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void SavePrefabPair(GameObject instance, string displayPath)
        {
            PrefabUtility.SaveAsPrefabAsset(instance, displayPath);
            Object.DestroyImmediate(instance);

            string fileName = Path.GetFileName(displayPath);
            string resourcesPath = $"{ResourcesFolder}/{fileName}";
            if (AssetDatabase.LoadAssetAtPath<Object>(resourcesPath) != null)
            {
                AssetDatabase.DeleteAsset(resourcesPath);
            }

            AssetDatabase.CopyAsset(displayPath, resourcesPath);
        }

        private static GameObject BuildEnemyInstance(string objectName, Sprite sprite, float baseHp, int attackDamage, float moveSpeed, string monsterTypeId)
        {
            GameObject root = new GameObject(objectName);
            SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(1f, 0.55f, 0f, 1f);
            sr.sortingOrder = 8;

            BoxCollider2D box = root.AddComponent<BoxCollider2D>();
            box.size = Vector2.one;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.bodyType = RigidbodyType2D.Kinematic;

            SimpleEnemy simpleEnemy = root.AddComponent<SimpleEnemy>();
            FantasyMerchant.Combat.Dungeon.EnemyChaseAI chase = root.AddComponent<FantasyMerchant.Combat.Dungeon.EnemyChaseAI>();

            GameObject hpChild = new GameObject("HPBarCanvas");
            hpChild.transform.SetParent(root.transform, false);
            FantasyMerchant.UI.HPBarUI hpBar = hpChild.AddComponent<FantasyMerchant.UI.HPBarUI>();

            SerializedObject seSo = new SerializedObject(simpleEnemy);
            SerializedProperty hpProp = seSo.FindProperty("baseHp");
            if (hpProp != null)
            {
                hpProp.floatValue = baseHp;
            }

            SerializedProperty atkProp = seSo.FindProperty("attackDamage");
            if (atkProp != null)
            {
                atkProp.intValue = attackDamage;
            }

            SerializedProperty hpUiProp = seSo.FindProperty("hpBarUi");
            if (hpUiProp != null)
            {
                hpUiProp.objectReferenceValue = hpBar;
            }

            SerializedProperty typeProp = seSo.FindProperty("monsterTypeId");
            if (typeProp != null)
            {
                typeProp.stringValue = string.IsNullOrWhiteSpace(monsterTypeId) ? "GENERIC" : monsterTypeId.Trim();
            }

            seSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject chaseSo = new SerializedObject(chase);
            SerializedProperty speedProp = chaseSo.FindProperty("moveSpeed");
            if (speedProp != null)
            {
                speedProp.floatValue = moveSpeed;
            }

            chaseSo.ApplyModifiedPropertiesWithoutUndo();

            return root;
        }

        /// <summary>Transient 1×1 sprite for procedural enemy prefabs; no PNG asset created on disk.</summary>
        private static Sprite CreateTransient1x1WhiteSprite()
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.name = "Enemy1x1White_TransientTex";
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            tex.hideFlags = HideFlags.HideAndDontSave;
            Sprite sprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, 1f, 1f),
                new Vector2(0.5f, 0.5f),
                32f);
            sprite.hideFlags = HideFlags.HideAndDontSave;
            sprite.name = "Enemy1x1White_Transient";
            return sprite;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string leaf = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(leaf))
            {
                AssetDatabase.CreateFolder(parent, leaf);
            }
        }
    }
}
#endif
