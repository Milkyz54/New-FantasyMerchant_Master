using System;
using System.Collections.Generic;
using FantasyMerchant.Runtime;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GamePresentationProfile))]
public class GamePresentationProfileEditor : Editor
{
    SerializedProperty _profileName;
    SerializedProperty _notes;
    SerializedProperty _primary;
    SerializedProperty _secondary;
    SerializedProperty _danger;
    SerializedProperty _playerIdle;
    SerializedProperty _tileset;
    SerializedProperty _shopPanel;
    SerializedProperty _slashVfx;
    SerializedProperty _clickSfx;
    SerializedProperty _bgmTown;
    SerializedProperty _logMissing;

    void OnEnable()
    {
        _profileName = serializedObject.FindProperty("profileName");
        _notes = serializedObject.FindProperty("notes");
        _primary = serializedObject.FindProperty("primaryUiColor");
        _secondary = serializedObject.FindProperty("secondaryUiColor");
        _danger = serializedObject.FindProperty("dangerUiColor");
        _playerIdle = serializedObject.FindProperty("playerIdleSpritePath");
        _tileset = serializedObject.FindProperty("townTilesetPath");
        _shopPanel = serializedObject.FindProperty("shopPanelSpritePath");
        _slashVfx = serializedObject.FindProperty("slashVfxPrefabPath");
        _clickSfx = serializedObject.FindProperty("clickSfxPath");
        _bgmTown = serializedObject.FindProperty("bgmTownPath");
        _logMissing = serializedObject.FindProperty("logMissingPresentationAssets");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Asset Mapping Wizard", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_profileName);
        EditorGUILayout.PropertyField(_notes);
        EditorGUILayout.Space(4);
        EditorGUILayout.PropertyField(_primary);
        EditorGUILayout.PropertyField(_secondary);
        EditorGUILayout.PropertyField(_danger);
        EditorGUILayout.PropertyField(_logMissing);
        EditorGUILayout.Space(8);

        DrawMappingDropdown("Player Idle Sprite", _playerIdle, "Assets/Art/Production/Characters", typeof(Sprite));
        DrawMappingDropdown("Town Tileset", _tileset, "Assets/Art/Production/Tilesets", typeof(Texture2D));
        DrawMappingDropdown("Shop Panel Sprite", _shopPanel, "Assets/Art/Production/UI", typeof(Sprite));
        DrawMappingDropdown("Slash VFX Prefab", _slashVfx, "Assets/Art/Production/VFX", typeof(GameObject));
        DrawMappingDropdown("Click SFX", _clickSfx, "Assets/Art/Production/Audio", typeof(AudioClip));
        DrawMappingDropdown("BGM Town", _bgmTown, "Assets/Art/Production/Audio", typeof(AudioClip));

        EditorGUILayout.Space(8);
        if (GUILayout.Button("Auto Map Best Guesses"))
        {
            if (!GamePresentationProfileAutoMapper.TryAutoMapDefaultProfile(out string msg))
                Debug.LogWarning($"[AssetMappingWizard] {msg}");
            else
                Debug.Log($"[AssetMappingWizard] {msg}");
            serializedObject.Update();
        }

        if (GUILayout.Button("Validate Mapping"))
        {
            serializedObject.ApplyModifiedProperties();
            bool ok = PresentationProfileRuntime.ValidateOptionalAssetPaths(out var report);
            if (ok) Debug.Log(report);
            else Debug.LogWarning(report);
        }

        serializedObject.ApplyModifiedProperties();
    }

    void DrawMappingDropdown(string label, SerializedProperty pathProperty, string root, Type filterType)
    {
        List<string> options = BuildOptions(root, filterType);
        int selected = Mathf.Max(0, options.IndexOf(pathProperty.stringValue));

        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.PrefixLabel(label);
            int next = EditorGUILayout.Popup(selected, options.ConvertAll(TrimAssetPrefix).ToArray());
            if (next >= 0 && next < options.Count)
                pathProperty.stringValue = options[next];
        }

        EditorGUILayout.SelectableLabel(pathProperty.stringValue, EditorStyles.helpBox, GUILayout.Height(16));
    }

    static List<string> BuildOptions(string root, Type type)
    {
        var list = new List<string> { string.Empty };
        if (!AssetDatabase.IsValidFolder(root))
            return list;

        string query = $"t:{type.Name}";
        string[] guids = AssetDatabase.FindAssets(query, new[] { root });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!string.IsNullOrWhiteSpace(path))
                list.Add(path);
        }
        list.Sort(StringComparer.OrdinalIgnoreCase);
        return list;
    }

    static string TrimAssetPrefix(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "(none)";
        return path.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase)
            ? path["Assets/".Length..]
            : path;
    }
}
