using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[Serializable]
public class LocalLoginProfile
{
    public string profileID;
    public string displayName;
    public string pinHash;
    public string pinSalt;
    public int pinHashVersion;
    public string createdAt;
    public string lastLoginAt;
    public string saveFileStem;
}

[Serializable]
public class LocalLoginDatabase
{
    public string lastProfileID;
    public List<LocalLoginProfile> profiles = new();
}

public class LoginManager : MonoBehaviour
{
    private const int CurrentPinHashVersion = 2;
    private const int PinHashIterations = 100_000;

    public static LoginManager Instance { get; private set; }

    [Header("Defaults")]
    [SerializeField] private string defaultDisplayName = "Player";
    [SerializeField] private bool autoCreateDefaultProfile = true;

    public LocalLoginProfile CurrentProfile { get; private set; }
    public IReadOnlyList<LocalLoginProfile> Profiles => _database.profiles;
    public bool IsLoggedIn => CurrentProfile != null;
    public string CurrentDisplayName => CurrentProfile?.displayName ?? defaultDisplayName;
    public string CurrentSaveFileStem => CurrentProfile?.saveFileStem ?? "gamesave";

    public event Action<LocalLoginProfile> OnLoggedIn;
    public event Action OnLoggedOut;

    private LocalLoginDatabase _database = new();
    private string DatabasePath => Path.Combine(Application.persistentDataPath, "login_profiles.json");

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadDatabase();
    }

    public bool EnsureAutoLogin()
    {
        if (IsLoggedIn) return true;
        LoadDatabase();

        var preferred = FindProfileById(_database.lastProfileID);
        if (preferred != null)
            return LoginWithProfile(preferred);

        if (_database.profiles.Count > 0)
            return LoginWithProfile(_database.profiles[0]);

        if (!autoCreateDefaultProfile) return false;
        return RegisterProfile(defaultDisplayName);
    }

    public bool RegisterProfile(string displayName, string pin = "")
    {
        displayName = SanitizeDisplayName(displayName);
        if (string.IsNullOrWhiteSpace(displayName)) return false;
        if (_database.profiles.Any(p => string.Equals(p.displayName, displayName, StringComparison.OrdinalIgnoreCase)))
            return Login(displayName, pin);

        var profile = new LocalLoginProfile
        {
            profileID = Guid.NewGuid().ToString("N"),
            displayName = displayName,
            pinSalt = GeneratePinSalt(),
            pinHashVersion = CurrentPinHashVersion,
            createdAt = DateTime.UtcNow.ToString("o"),
            lastLoginAt = DateTime.UtcNow.ToString("o"),
            saveFileStem = BuildSaveFileStem(displayName)
        };
        profile.pinHash = ComputePinHash(pin, profile.pinSalt, profile.pinHashVersion);

        _database.profiles.Add(profile);
        _database.lastProfileID = profile.profileID;
        SaveDatabase();
        CurrentProfile = profile;
        OnLoggedIn?.Invoke(CurrentProfile);
        Debug.Log($"[Login] สร้างโปรไฟล์ใหม่: {CurrentProfile.displayName}");
        return true;
    }

    public bool Login(string displayName, string pin = "")
    {
        displayName = SanitizeDisplayName(displayName);
        var profile = _database.profiles.FirstOrDefault(p =>
            string.Equals(p.displayName, displayName, StringComparison.OrdinalIgnoreCase));
        if (profile == null) return false;
        if (!VerifyPinHash(profile, pin))
            return false;

        // Upgrade old/legacy hashes transparently after a successful login.
        if (profile.pinHashVersion < CurrentPinHashVersion)
        {
            profile.pinSalt = GeneratePinSalt();
            profile.pinHashVersion = CurrentPinHashVersion;
            profile.pinHash = ComputePinHash(pin, profile.pinSalt, profile.pinHashVersion);
            SaveDatabase();
        }

        return LoginWithProfile(profile);
    }

    public void Logout()
    {
        if (!IsLoggedIn) return;
        CurrentProfile = null;
        OnLoggedOut?.Invoke();
        Debug.Log("[Login] ออกจากระบบแล้ว");
    }

    void LoadDatabase()
    {
        if (!File.Exists(DatabasePath))
        {
            _database = new LocalLoginDatabase();
            return;
        }

        try
        {
            _database = JsonUtility.FromJson<LocalLoginDatabase>(File.ReadAllText(DatabasePath)) ?? new LocalLoginDatabase();
            if (_database.profiles == null)
                _database.profiles = new List<LocalLoginProfile>();
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[Login] โหลด profile database ไม่สำเร็จ: {ex.Message}");
            _database = new LocalLoginDatabase();
        }
    }

    void SaveDatabase()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath) ?? Application.persistentDataPath);
            File.WriteAllText(DatabasePath, JsonUtility.ToJson(_database, true));
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Login] บันทึก profile database ไม่สำเร็จ: {ex.Message}");
        }
    }

    bool LoginWithProfile(LocalLoginProfile profile)
    {
        if (profile == null) return false;
        CurrentProfile = profile;
        CurrentProfile.lastLoginAt = DateTime.UtcNow.ToString("o");
        _database.lastProfileID = profile.profileID;
        SaveDatabase();
        OnLoggedIn?.Invoke(CurrentProfile);
        Debug.Log($"[Login] เข้าเกมด้วยโปรไฟล์: {CurrentProfile.displayName}");
        return true;
    }

    LocalLoginProfile FindProfileById(string profileID)
    {
        if (string.IsNullOrWhiteSpace(profileID)) return null;
        return _database.profiles.FirstOrDefault(p => p.profileID == profileID);
    }

    static string SanitizeDisplayName(string displayName)
        => string.IsNullOrWhiteSpace(displayName) ? string.Empty : displayName.Trim();

    static bool VerifyPinHash(LocalLoginProfile profile, string pin)
    {
        if (profile == null) return false;
        string expected = ComputePinHash(pin, profile.pinSalt, profile.pinHashVersion);
        return string.Equals(profile.pinHash, expected, StringComparison.Ordinal);
    }

    static string GeneratePinSalt()
    {
        byte[] salt = new byte[16];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(salt);
        return Convert.ToBase64String(salt);
    }

    static string ComputePinHash(string pin, string saltBase64, int version)
    {
        pin = pin ?? string.Empty;
        if (version >= 2)
        {
            if (string.IsNullOrWhiteSpace(saltBase64))
                saltBase64 = Convert.ToBase64String(new byte[16]);

            byte[] salt;
            try
            {
                salt = Convert.FromBase64String(saltBase64);
            }
            catch
            {
                salt = new byte[16];
            }

            using var pbkdf2 = new Rfc2898DeriveBytes(pin, salt, PinHashIterations, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);
            var builder = new StringBuilder(hash.Length * 2);
            foreach (byte b in hash)
                builder.Append(b.ToString("X2"));
            return builder.ToString();
        }

        // Legacy format compatibility (existing profiles before hash migration).
        using var sha = SHA256.Create();
        byte[] legacyHash = sha.ComputeHash(Encoding.UTF8.GetBytes(pin));
        var legacyBuilder = new StringBuilder(legacyHash.Length * 2);
        foreach (byte b in legacyHash)
            legacyBuilder.Append(b.ToString("X2"));
        return legacyBuilder.ToString();
    }

    static string BuildSaveFileStem(string displayName)
    {
        var cleaned = new string(displayName
            .ToLowerInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '_')
            .ToArray())
            .Trim('_');

        if (string.IsNullOrWhiteSpace(cleaned))
            cleaned = "player";

        return $"gamesave_{cleaned}";
    }
}
