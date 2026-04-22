using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    public GameObject rootPanel;
    public TMP_InputField displayNameInput;
    public TMP_InputField pinInput;
    public TMP_Dropdown profilesDropdown;
    public Button loginButton;
    public Button newProfileButton;
    public TextMeshProUGUI statusText;

    void Start()
    {
        if (loginButton != null) loginButton.onClick.AddListener(HandleLogin);
        if (newProfileButton != null) newProfileButton.onClick.AddListener(HandleRegister);
        if (profilesDropdown != null) profilesDropdown.onValueChanged.AddListener(HandleProfileSelected);
        RefreshProfiles();
        Show();
    }

    void OnDestroy()
    {
        if (loginButton != null) loginButton.onClick.RemoveListener(HandleLogin);
        if (newProfileButton != null) newProfileButton.onClick.RemoveListener(HandleRegister);
        if (profilesDropdown != null) profilesDropdown.onValueChanged.RemoveListener(HandleProfileSelected);
    }

    public void Show()
    {
        if (rootPanel != null) rootPanel.SetActive(true);
    }

    public void Hide()
    {
        if (rootPanel != null) rootPanel.SetActive(false);
    }

    void RefreshProfiles()
    {
        if (profilesDropdown == null || LoginManager.Instance == null) return;
        profilesDropdown.ClearOptions();
        var options = new System.Collections.Generic.List<string>();
        foreach (var p in LoginManager.Instance.Profiles)
            options.Add(p.displayName);
        if (options.Count == 0) options.Add("(No profiles)");
        profilesDropdown.AddOptions(options);
    }

    void HandleProfileSelected(int index)
    {
        if (LoginManager.Instance == null || displayNameInput == null) return;
        var profiles = LoginManager.Instance.Profiles;
        if (index < 0 || index >= profiles.Count) return;
        displayNameInput.text = profiles[index].displayName;
    }

    void HandleLogin()
    {
        if (LoginManager.Instance == null) return;
        string name = displayNameInput != null ? displayNameInput.text : string.Empty;
        string pin = pinInput != null ? pinInput.text : string.Empty;
        bool ok = LoginManager.Instance.Login(name, pin);
        if (!ok)
        {
            SetStatus("Login failed");
            return;
        }

        Hide();
        GameSessionManager.Instance?.InitializeSession();
        SetStatus("Logged in");
    }

    void HandleRegister()
    {
        if (LoginManager.Instance == null) return;
        string name = displayNameInput != null ? displayNameInput.text : string.Empty;
        string pin = pinInput != null ? pinInput.text : string.Empty;
        bool ok = LoginManager.Instance.RegisterProfile(name, pin);
        RefreshProfiles();
        SetStatus(ok ? "Profile created" : "Create profile failed");
        if (ok)
        {
            Hide();
            GameSessionManager.Instance?.InitializeSession();
        }
    }

    void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }
}
