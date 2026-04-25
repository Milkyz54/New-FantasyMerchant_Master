using TMPro;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class LoginUI : MonoBehaviour
    {
        public GameObject rootPanel;
        public TMP_InputField displayNameInput;
        public TMP_InputField pinInput;
        public TMP_Dropdown profilesDropdown;
        public Button loginButton;
        public Button newProfileButton;
        public TextMeshProUGUI statusText;
        [SerializeField] private List<string> localProfiles = new List<string>();

        private void Start()
        {
            if (loginButton != null) loginButton.onClick.AddListener(HandleLogin);
            if (newProfileButton != null) newProfileButton.onClick.AddListener(HandleRegister);
            if (profilesDropdown != null) profilesDropdown.onValueChanged.AddListener(HandleProfileSelected);
            RefreshProfiles();
            Show();
        }

        private void OnDestroy()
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

        private void RefreshProfiles()
        {
            if (profilesDropdown == null) return;
            profilesDropdown.ClearOptions();
            var options = new List<string>(localProfiles);
            if (options.Count == 0) options.Add("(No profiles)");
            profilesDropdown.AddOptions(options);
        }

        private void HandleProfileSelected(int index)
        {
            if (displayNameInput == null) return;
            if (index < 0 || index >= localProfiles.Count) return;
            displayNameInput.text = localProfiles[index];
        }

        private void HandleLogin()
        {
            string name = displayNameInput != null ? displayNameInput.text : string.Empty;
            bool ok = !string.IsNullOrWhiteSpace(name);
            if (!ok)
            {
                SetStatus("Login failed");
                return;
            }

            Hide();
            SetStatus("Logged in");
        }

        private void HandleRegister()
        {
            string name = displayNameInput != null ? displayNameInput.text : string.Empty;
            bool ok = !string.IsNullOrWhiteSpace(name);
            if (ok && !localProfiles.Contains(name))
            {
                localProfiles.Add(name);
            }

            RefreshProfiles();
            SetStatus(ok ? "Profile created" : "Create profile failed");
            if (ok)
            {
                Hide();
            }
        }

        private void SetStatus(string msg)
        {
            if (statusText != null) statusText.text = msg;
        }
    }
}
