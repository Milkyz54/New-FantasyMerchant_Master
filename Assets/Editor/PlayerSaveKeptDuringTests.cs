using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.TestTools;

[assembly: PrebuildSetup(typeof(PlayerSaveKeptDuringTests))]
[assembly: PostBuildCleanup(typeof(PlayerSaveKeptDuringTests))]

/// <summary>
/// Tests save and load through the same PlayerPrefs the game uses, so running them left a day 2 save with
/// Merchant Lv.6, watched heart events and a test's shopping in the bag. This copies every stored value
/// before a run (either mode, before Play starts) and puts them all back after it (after Play has ended).
/// The copy is a file, so a run that crashes is undone the next time the editor opens.
/// </summary>
public sealed class PlayerSaveKeptDuringTests : IPrebuildSetup, IPostBuildCleanup
{
    private const string CopyPath = "Library/PlayerSaveBeforeTests.json";

    /// <summary>Names the engine and packages keep for themselves.</summary>
    private static readonly string[] NotTheGames = { "unity", "PT_" };

    [Serializable]
    private sealed class Stored
    {
        public string[] textNames;
        public string[] texts;
        public string[] numberNames;
        public int[] numbers;
    }

    public void Setup()
    {
        // A copy still lying here is from a run that never finished; it is the older, real save.
        if (!File.Exists(CopyPath))
        {
            File.WriteAllText(CopyPath, Copy());
        }
    }

    public void Cleanup()
    {
        PutBackIfPending();
    }

    [InitializeOnLoadMethod]
    private static void UndoARunThatCrashed()
    {
        // Entering Play reloads scripts too, in the middle of a run.
        if (!EditorApplication.isPlayingOrWillChangePlaymode)
        {
            PutBackIfPending();
        }
    }

    private static void PutBackIfPending()
    {
        if (!File.Exists(CopyPath))
        {
            return;
        }

        int changed = PutBack(File.ReadAllText(CopyPath));
        File.Delete(CopyPath);
        Debug.Log("[PlayerSaveKeptDuringTests] The player's save is as it was before the tests ("
            + changed + " value(s) put back).");
    }

    private static string Copy()
    {
        var textNames = new List<string>();
        var texts = new List<string>();
        var numberNames = new List<string>();
        var numbers = new List<int>();
        foreach (KeyValuePair<string, bool> entry in StoredNames())
        {
            if (entry.Value)
            {
                textNames.Add(entry.Key);
                texts.Add(PlayerPrefs.GetString(entry.Key));
            }
            else
            {
                numberNames.Add(entry.Key);
                numbers.Add(PlayerPrefs.GetInt(entry.Key));
            }
        }

        return JsonUtility.ToJson(new Stored
        {
            textNames = textNames.ToArray(),
            texts = texts.ToArray(),
            numberNames = numberNames.ToArray(),
            numbers = numbers.ToArray()
        });
    }

    /// <summary>Returns how many values differed.</summary>
    private static int PutBack(string copy)
    {
        Stored stored = JsonUtility.FromJson<Stored>(copy);
        var kept = new HashSet<string>(stored.textNames);
        kept.UnionWith(stored.numberNames);

        int changed = 0;
        foreach (string name in StoredNames().Keys)
        {
            if (!kept.Contains(name))
            {
                PlayerPrefs.DeleteKey(name);
                changed++;
            }
        }

        for (int i = 0; i < stored.textNames.Length; i++)
        {
            if (!PlayerPrefs.HasKey(stored.textNames[i])
                || PlayerPrefs.GetString(stored.textNames[i]) != stored.texts[i])
            {
                PlayerPrefs.SetString(stored.textNames[i], stored.texts[i]);
                changed++;
            }
        }

        for (int i = 0; i < stored.numberNames.Length; i++)
        {
            if (!PlayerPrefs.HasKey(stored.numberNames[i])
                || PlayerPrefs.GetInt(stored.numberNames[i]) != stored.numbers[i])
            {
                PlayerPrefs.SetInt(stored.numberNames[i], stored.numbers[i]);
                changed++;
            }
        }

        PlayerPrefs.Save();
        return changed;
    }

    /// <summary>Every stored name, and whether it holds text (the game stores text and whole numbers only).</summary>
    private static Dictionary<string, bool> StoredNames()
    {
        var names = new Dictionary<string, bool>();
#if UNITY_EDITOR_WIN
        // PlayerPrefs cannot list what it holds; on Windows the editor keeps it in the registry.
        PlayerPrefs.Save();
        string path = "Software\\Unity\\UnityEditor\\" + PlayerSettings.companyName + "\\" + PlayerSettings.productName;
        using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(path))
        {
            if (key == null)
            {
                return names;
            }

            foreach (string valueName in key.GetValueNames())
            {
                string name = Regex.Replace(valueName, "_h\\d+$", string.Empty);
                if (Array.Exists(NotTheGames, own => name.StartsWith(own, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                names[name] = key.GetValueKind(valueName) == Microsoft.Win32.RegistryValueKind.Binary;
            }
        }
#endif
        return names;
    }

    /// <summary>Keeps the reference the test runner looks for when it collects the attributes above.</summary>
    private static readonly Type RunnerReference = typeof(TestRunnerApi);
}
