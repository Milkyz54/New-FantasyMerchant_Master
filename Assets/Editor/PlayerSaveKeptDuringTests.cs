using System;
using System.Collections.Generic;
using System.IO;
#if UNITY_EDITOR_OSX
using System.Runtime.InteropServices;
#else
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
#endif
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
        public string profile;
        public string[] textNames;
        public string[] texts;
        public string[] numberNames;
        public int[] numbers;
        public string[] floatNames;
        public float[] floats;
    }

    public void Setup()
    {
        // A copy still lying here is from a run that never finished; it is the older, real save.
        if (File.Exists(CopyPath))
        {
            ReadSnapshot(File.ReadAllText(CopyPath));
            return;
        }

        // The tests have a save file of their own (SaveFileOnDisk.Folder). What the last run left there is nobody's.
        if (Directory.Exists(FantasyMerchant.Core.SaveFileOnDisk.FolderOfTests)) Directory.Delete(FantasyMerchant.Core.SaveFileOnDisk.FolderOfTests, true);

        string snapshot = Copy();
        string temp = CopyPath + ".tmp";
        File.WriteAllText(temp, snapshot);
        ReadSnapshot(File.ReadAllText(temp));
        File.Move(temp, CopyPath);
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

        string json = File.ReadAllText(CopyPath);
        int changed = PutBack(json);
        File.Delete(CopyPath);
        Debug.Log("[PlayerSaveKeptDuringTests] The player's save is as it was before the tests ("
            + changed + " value(s) put back).");
    }

    private static string Profile => Application.platform + "/" + PlayerSettings.companyName + "/" + PlayerSettings.productName;

    private static Stored ReadSnapshot(string json)
    {
        Stored saved = JsonUtility.FromJson<Stored>(json);
        if (saved == null) throw new InvalidDataException("Unreadable PlayerPrefs snapshot.");
        if (saved.profile != Profile || saved.textNames == null || saved.texts == null
            || saved.numberNames == null || saved.numbers == null || saved.floatNames == null || saved.floats == null
            || saved.textNames.Length != saved.texts.Length || saved.numberNames.Length != saved.numbers.Length
            || saved.floatNames.Length != saved.floats.Length)
            throw new InvalidDataException("Unverified PlayerPrefs backup. Original file retained. Check Library/PlayerSaveBeforeTests.json before running tests.");

        var unique = new HashSet<string>(StringComparer.Ordinal);
        foreach (var group in new[] { saved.textNames, saved.numberNames, saved.floatNames })
            foreach (string key in group)
                if (string.IsNullOrEmpty(key) || IsReserved(key) || !unique.Add(key))
                    throw new InvalidDataException("Invalid or duplicate PlayerPrefs key in backup.");
        return saved;
    }

    private enum Kind { Text, Number, Float }

    // Two distinct defaults distinguish missing/wrong-type keys from empty strings and zero.
    private static Kind ValueKind(string key)
    {
        if (PlayerPrefs.GetString(key, "A") == PlayerPrefs.GetString(key, "B")) return Kind.Text;
        if (PlayerPrefs.GetInt(key, 1) == PlayerPrefs.GetInt(key, 2)) return Kind.Number;
        if (PlayerPrefs.GetFloat(key, 1f).Equals(PlayerPrefs.GetFloat(key, 2f))) return Kind.Float;
        throw new InvalidDataException("Unknown PlayerPrefs type; refusing an incomplete snapshot.");
    }

    private static string Copy()
    {
        var textNames = new List<string>();
        var texts = new List<string>();
        var numberNames = new List<string>();
        var numbers = new List<int>();
        var floatNames = new List<string>();
        var floats = new List<float>();
        foreach (var entry in StoredNames())
        {
            switch (entry.Value)
            {
                case Kind.Text:
                    textNames.Add(entry.Key);
                    texts.Add(PlayerPrefs.GetString(entry.Key));
                    break;
                case Kind.Number:
                    numberNames.Add(entry.Key);
                    numbers.Add(PlayerPrefs.GetInt(entry.Key));
                    break;
                case Kind.Float:
                    floatNames.Add(entry.Key);
                    floats.Add(PlayerPrefs.GetFloat(entry.Key));
                    break;
            }
        }
        return JsonUtility.ToJson(new Stored
        {
            profile = Profile, textNames = textNames.ToArray(), texts = texts.ToArray(),
            numberNames = numberNames.ToArray(), numbers = numbers.ToArray(),
            floatNames = floatNames.ToArray(), floats = floats.ToArray()
        });
    }

    private static int PutBack(string copy)
    {
        Stored stored = ReadSnapshot(copy);
        var current = StoredNames();
        var kept = new HashSet<string>(stored.textNames);
        kept.UnionWith(stored.numberNames);
        kept.UnionWith(stored.floatNames);
        int changed = 0;
        void Restore<T>(string[] keys, T[] values, Kind type, Func<string, T> read, Action<string, T> write)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                string key = keys[i];
                if (current.TryGetValue(key, out var actual) && actual == type
                    && EqualityComparer<T>.Default.Equals(read(key), values[i])) continue;
                write(key, values[i]);
                changed++;
            }
        }

        Restore(stored.textNames, stored.texts, Kind.Text, PlayerPrefs.GetString, PlayerPrefs.SetString);
        Restore(stored.numberNames, stored.numbers, Kind.Number, PlayerPrefs.GetInt, PlayerPrefs.SetInt);
        Restore(stored.floatNames, stored.floats, Kind.Float, PlayerPrefs.GetFloat, PlayerPrefs.SetFloat);
        foreach (string name in current.Keys)
        {
            if (kept.Contains(name)) continue;
            PlayerPrefs.DeleteKey(name);
            changed++;
        }
        PlayerPrefs.Save();
        var restored = StoredNames();
        void Verify<T>(string[] keys, T[] values, Kind type, Func<string, T> read)
        {
            for (int i = 0; i < keys.Length; i++)
                if (!restored.TryGetValue(keys[i], out var actual) || actual != type
                    || !EqualityComparer<T>.Default.Equals(read(keys[i]), values[i]))
                    throw new IOException("PlayerPrefs restore failed verification. Backup retained.");
        }
        Verify(stored.textNames, stored.texts, Kind.Text, PlayerPrefs.GetString);
        Verify(stored.numberNames, stored.numbers, Kind.Number, PlayerPrefs.GetInt);
        Verify(stored.floatNames, stored.floats, Kind.Float, PlayerPrefs.GetFloat);
        if (restored.Count != kept.Count) throw new IOException("Unexpected PlayerPrefs after restore. Backup retained.");
        return changed;
    }

    private static bool IsReserved(string name) =>
        Array.Exists(NotTheGames, own => name.StartsWith(own, StringComparison.OrdinalIgnoreCase));

    private static Dictionary<string, Kind> StoredNames()
    {
        PlayerPrefs.Save();
        var names = new Dictionary<string, Kind>(StringComparer.Ordinal);
        foreach (string name in PlatformKeys())
            if (!IsReserved(name) && PlayerPrefs.HasKey(name)) names[name] = ValueKind(name);
        return names;
    }

    private static IEnumerable<string> PlatformKeys()
    {
#if UNITY_EDITOR_WIN
        string path = @"Software\Unity\UnityEditor\" + PlayerSettings.companyName + @"\" + PlayerSettings.productName;
        using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(path))
        {
            if (key == null) yield break;
            foreach (string raw in key.GetValueNames())
            {
                string name = Regex.Replace(raw, @"_h\d+$", string.Empty);
                string decoded = FromAnsiRegistryName(name);
                yield return decoded != name && PlayerPrefs.HasKey(decoded) ? decoded : name;
            }
        }
#elif UNITY_EDITOR_OSX
        // Unity Editor uses unity.<company>.<product>, unlike macOS standalone builds.
        string domain = "unity." + PlayerSettings.companyName + "." + PlayerSettings.productName;
        IntPtr app = CFStringCreateWithCString(IntPtr.Zero, domain, Utf8);
        if (app == IntPtr.Zero) throw new IOException("Cannot resolve the Unity Editor preferences domain.");
        IntPtr keys = IntPtr.Zero;
        try
        {
            IntPtr user = PreferenceConstant("kCFPreferencesCurrentUser");
            IntPtr host = PreferenceConstant("kCFPreferencesAnyHost");
            if (!CFPreferencesSynchronize(app, user, host))
                throw new IOException("Cannot synchronize Unity Editor preferences.");
            keys = CFPreferencesCopyKeyList(app, user, host);
            if (keys == IntPtr.Zero) yield break;
            long count = CFArrayGetCount(keys);
            for (long i = 0; i < count; i++)
            {
                IntPtr key = CFArrayGetValueAtIndex(keys, i);
                int length = checked((int)CFStringGetLength(key));
                var chars = new char[length];
                CFStringGetCharacters(key, new Range64(0, length), chars);
                yield return new string(chars);
            }
        }
        finally
        {
            if (keys != IntPtr.Zero) CFRelease(keys);
            CFRelease(app);
        }
#else
        throw new PlatformNotSupportedException("PlayerPrefs test backup requires macOS or Windows Editor.");
#endif
    }

#if UNITY_EDITOR_WIN
    // Seen on Windows (Thai, code page 874) on 2026-12-21: Unity writes a PlayerPrefs name's UTF-8 bytes through the
    // ANSI registry API, so "fm.probe.เงิน_🌿" is stored as "fm.probe.เน€เธ..._h1559716972" and PlayerPrefs.HasKey
    // never matches the name the registry gives back. Turning the name into ANSI bytes again recovers the key.
    [DllImport("kernel32.dll")]
    private static extern int WideCharToMultiByte(uint codePage, uint flags, [MarshalAs(UnmanagedType.LPWStr)] string wide,
        int wideLength, byte[] bytes, int byteCount, IntPtr defaultChar, IntPtr usedDefaultChar);

    private static string FromAnsiRegistryName(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return raw;
        int length = WideCharToMultiByte(0 /* CP_ACP */, 0, raw, raw.Length, null, 0, IntPtr.Zero, IntPtr.Zero);
        if (length <= 0) return raw;
        var bytes = new byte[length];
        WideCharToMultiByte(0, 0, raw, raw.Length, bytes, length, IntPtr.Zero, IntPtr.Zero);
        try { return new UTF8Encoding(false, true).GetString(bytes); }
        catch (DecoderFallbackException) { return raw; }
    }
#endif

#if UNITY_EDITOR_OSX
    private const string CF = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
    private const uint Utf8 = 0x08000100;
    [StructLayout(LayoutKind.Sequential)]
    private struct Range64
    {
        public long start, length;
        public Range64(long s, long n) { start = s; length = n; }
    }

    private static IntPtr PreferenceConstant(string symbol)
    {
        IntPtr location = dlsym(new IntPtr(-2), symbol); // RTLD_DEFAULT on macOS
        if (location == IntPtr.Zero) throw new IOException("CoreFoundation constant unavailable: " + symbol);
        return Marshal.ReadIntPtr(location);
    }

    [DllImport("/usr/lib/libSystem.B.dylib")] private static extern IntPtr dlsym(IntPtr handle, string symbol);
    [DllImport(CF)] private static extern IntPtr CFStringCreateWithCString(IntPtr allocator, string value, uint encoding);
    [DllImport(CF)] [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool CFPreferencesSynchronize(IntPtr app, IntPtr user, IntPtr host);
    [DllImport(CF)] private static extern IntPtr CFPreferencesCopyKeyList(IntPtr app, IntPtr user, IntPtr host);
    [DllImport(CF)] private static extern long CFArrayGetCount(IntPtr array);
    [DllImport(CF)] private static extern IntPtr CFArrayGetValueAtIndex(IntPtr array, long index);
    [DllImport(CF)] private static extern long CFStringGetLength(IntPtr value);
    [DllImport(CF, CharSet = CharSet.Unicode)] private static extern void CFStringGetCharacters(IntPtr value, Range64 range, [Out] char[] buffer);
    [DllImport(CF)] private static extern void CFRelease(IntPtr value);
#endif

    /// <summary>Keeps the reference the test runner looks for when it collects the attributes above.</summary>
    private static readonly Type RunnerReference = typeof(TestRunnerApi);
}
