using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// EditMode tests: after <see cref="SimpleEnemy"/> is added, move the host into the active loaded scene so
    /// <see cref="Object.FindObjectsByType{T}"/> sees it — call <b>after</b> <c>AddComponent&lt;SimpleEnemy&gt;()</c> so Awake runs and HP is initialized.
    /// </summary>
    internal static class CombatEditModeTestUtil
    {
        /// <summary>
        /// Some EditMode scene moves can leave non-serialized HP fields at default zero without re-running <c>Awake</c>.
        /// Tests only: align <see cref="SimpleEnemy.RemainingHp"/> with serialized <c>baseHp</c> when needed (Play Mode no-op).
        /// </summary>
        internal static void EnsureSimpleEnemyHpForEditModeTest(SimpleEnemy enemy)
        {
            if (enemy == null || Application.isPlaying)
            {
                return;
            }

            if (enemy.RemainingHp > 0.01f)
            {
                return;
            }

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            System.Type t = typeof(SimpleEnemy);
            FieldInfo baseHpField = t.GetField("baseHp", flags);
            FieldInfo maxHpField = t.GetField("maxHp", flags);
            FieldInfo currentHpField = t.GetField("currentHp", flags);
            MethodInfo updateHpBar = t.GetMethod("UpdateHPBar", flags);

            float baseHp = 30f;
            if (baseHpField?.GetValue(enemy) is float bf)
            {
                baseHp = bf;
            }

            float maxHp = Mathf.Max(1f, baseHp);
            maxHpField?.SetValue(enemy, maxHp);
            currentHpField?.SetValue(enemy, maxHp);
            updateHpBar?.Invoke(enemy, null);
        }

        internal static void EnsureInActiveLoadedScene(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            Scene scene = ResolveHostScene();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return;
            }

            if (go.scene.handle == scene.handle)
            {
                return;
            }

            SceneManager.MoveGameObjectToScene(go, scene);
        }

        private static Scene ResolveHostScene()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Scene editorScene = EditorSceneManager.GetActiveScene();
                if (editorScene.IsValid() && editorScene.isLoaded)
                {
                    return editorScene;
                }
            }
#endif
            return SceneManager.GetActiveScene();
        }
    }
}
