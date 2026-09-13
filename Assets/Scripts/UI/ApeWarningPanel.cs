using System;
using System.Collections.Generic;
using System.Collections;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class ApeWarningPanel : MonoBehaviour
    {
        [Serializable]
        private struct WarningRow
        {
            public int overdueDays;
            public string message;
        }

        [SerializeField] private DelinquencySystem delinquencySystem;
        [SerializeField] private CityFinanceSystem cityFinanceSystem;
        [SerializeField] private CityDefenseSystem cityDefenseSystem;
        [SerializeField] private GameObject sabotageTargetBuilding;
        [SerializeField] private DailySummaryPanel dailySummaryPanel;
        [SerializeField] private TextMeshProUGUI warningText;
        [SerializeField] private Button repayButton;
        [SerializeField] private Button acknowledgeButton;
        [SerializeField] private string warningMessagesCsvPath = "Data/ApeWarningMessages";
        [SerializeField] private float sabotageWalkSpeed = 3f;
        [SerializeField] private float sabotageMaxDurationSeconds = 8f;
        [SerializeField] private bool useRandomTargetIfUnassigned = true;
        [SerializeField] private List<GameObject> sabotageCandidateBuildings = new List<GameObject>();
        [SerializeField] private float sabotageImpactPauseSeconds = 1.2f;
        [SerializeField] private float sabotageExitX = -10f;
        [SerializeField] private Color sabotageHitFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
        [SerializeField] private float sabotageHitFlashSeconds = 0.2f;

        private readonly List<WarningRow> warningRows = new List<WarningRow>();
        private Action onRepayComplete;
        private Action onAcknowledgeComplete;
        private bool sabotageInProgress;

        private void Awake()
        {
            ResolveSystemsIfNeeded();
            EnsureUi();
            LoadWarnings();
            BindButtons();
            gameObject.SetActive(false);
        }

        public bool TryShowBeforeSummary(Action repayComplete, Action acknowledgeComplete)
        {
            ResolveSystemsIfNeeded();
            onRepayComplete = repayComplete;
            onAcknowledgeComplete = acknowledgeComplete;
            if (delinquencySystem == null || !delinquencySystem.HasActiveLoan || delinquencySystem.OverdueDays < 3)
            {
                gameObject.SetActive(false);
                return false;
            }

            int overdueDays = delinquencySystem.OverdueDays;
            int debtAmount = cityFinanceSystem != null ? cityFinanceSystem.OutstandingLoanDebt : 0;
            string message = ResolveMessage(overdueDays);
            if (warningText != null)
            {
                warningText.text =
                    $"Overdue: {overdueDays} day(s)\n" +
                    $"Debt: {Mathf.Max(0, debtAmount)} Gold\n" +
                    $"{message}";
            }

            sabotageInProgress = false;
            SetPanelUiVisible(true);
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
            return true;
        }

        private void ResolveSystemsIfNeeded()
        {
            if (delinquencySystem == null)
                delinquencySystem = UnityEngine.Object.FindFirstObjectByType<DelinquencySystem>();
            if (cityFinanceSystem == null)
                cityFinanceSystem = UnityEngine.Object.FindFirstObjectByType<CityFinanceSystem>();
            if (cityDefenseSystem == null)
                cityDefenseSystem = UnityEngine.Object.FindFirstObjectByType<CityDefenseSystem>();
        }

        private void HandleRepay()
        {
            if (delinquencySystem == null || !delinquencySystem.HasActiveLoan)
            {
                CloseAndInvokeRepay();
                return;
            }

            if (cityFinanceSystem == null)
            {
                ResolveSystemsIfNeeded();
            }

            int debtAmount = cityFinanceSystem != null ? cityFinanceSystem.OutstandingLoanDebt : 0;
            bool repaid = cityFinanceSystem != null && debtAmount > 0 && cityFinanceSystem.TryRepayOutstandingDebt(debtAmount);
            if (!repaid)
            {
                if (warningText != null)
                {
                    warningText.text = "Not enough gold to repay";
                }

                return;
            }

            delinquencySystem.RecordPayment();
            CloseAndInvokeRepay();
        }

        private void HandleAcknowledge()
        {
            if (sabotageInProgress)
            {
                Debug.Log("[ApeWarningPanel] Acknowledge ignored because sabotage is already in progress.");
                return;
            }

            ResolveSystemsIfNeeded();
            Debug.Log("[ApeWarningPanel] Acknowledge clicked. Starting sabotage walk-in.");
            sabotageInProgress = true;
            SetPanelUiVisible(false);
            StartCoroutine(PlayApeSabotageWalkIn());
        }

        private void CloseAndInvokeRepay()
        {
            gameObject.SetActive(false);
            Action callback = onRepayComplete;
            onRepayComplete = null;
            onAcknowledgeComplete = null;
            callback?.Invoke();
        }

        private void BindButtons()
        {
            if (repayButton != null)
            {
                repayButton.onClick.RemoveListener(HandleRepay);
                repayButton.onClick.AddListener(HandleRepay);
                repayButton.interactable = true;
            }

            if (acknowledgeButton != null)
            {
                acknowledgeButton.onClick.RemoveListener(HandleAcknowledge);
                acknowledgeButton.onClick.AddListener(HandleAcknowledge);
                acknowledgeButton.interactable = true;
            }
        }

        private void LoadWarnings()
        {
            warningRows.Clear();
            TextAsset csv = Resources.Load<TextAsset>(warningMessagesCsvPath);
            if (csv == null || string.IsNullOrWhiteSpace(csv.text))
            {
                return;
            }

            string[] lines = csv.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length < 2)
            {
                return;
            }

            for (int i = 1; i < lines.Length; i++)
            {
                string[] cols = lines[i].Split(',');
                if (cols.Length < 2)
                {
                    continue;
                }

                if (!int.TryParse(cols[0].Trim(), out int overdueDays))
                {
                    continue;
                }

                warningRows.Add(new WarningRow
                {
                    overdueDays = Mathf.Max(0, overdueDays),
                    message = cols[1].Trim()
                });
            }

            warningRows.Sort((a, b) => a.overdueDays.CompareTo(b.overdueDays));
        }

        private void EnsureUi()
        {
            RectTransform rootRect = transform as RectTransform;
            if (rootRect == null)
            {
                return;
            }

            rootRect.anchorMin = new Vector2(0.5f, 0.5f);
            rootRect.anchorMax = new Vector2(0.5f, 0.5f);
            rootRect.pivot = new Vector2(0.5f, 0.5f);
            rootRect.anchoredPosition = Vector2.zero;
            rootRect.sizeDelta = new Vector2(460f, 260f);

            Image bg = GetComponent<Image>();
            if (bg == null)
            {
                bg = gameObject.AddComponent<Image>();
            }

            bg.color = new Color(0.15f, 0.08f, 0.08f, 0.92f);
            bg.raycastTarget = true;

            if (warningText == null)
            {
                GameObject textGo = new GameObject("WarningText", typeof(RectTransform), typeof(TextMeshProUGUI));
                textGo.transform.SetParent(transform, false);
                RectTransform textRect = textGo.GetComponent<RectTransform>();
                textRect.anchorMin = new Vector2(0.5f, 0.5f);
                textRect.anchorMax = new Vector2(0.5f, 0.5f);
                textRect.pivot = new Vector2(0.5f, 0.5f);
                textRect.anchoredPosition = new Vector2(0f, 35f);
                textRect.sizeDelta = new Vector2(410f, 150f);
                warningText = textGo.GetComponent<TextMeshProUGUI>();
                warningText.alignment = TextAlignmentOptions.Center;
                warningText.fontSize = 26f;
                warningText.color = Color.white;
                warningText.text = "Ape warning...";
            }

            if (repayButton == null)
            {
                repayButton = CreateButton("RepayButton", new Vector2(-100f, -85f), "Repay");
            }

            if (acknowledgeButton == null)
            {
                acknowledgeButton = CreateButton("AcknowledgeButton", new Vector2(100f, -85f), "Acknowledge");
            }
        }

        private Button CreateButton(string name, Vector2 anchoredPos, string label)
        {
            GameObject buttonGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonGo.transform.SetParent(transform, false);
            RectTransform rect = buttonGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(160f, 44f);

            Image img = buttonGo.GetComponent<Image>();
            img.color = new Color(0.55f, 0.2f, 0.2f, 1f);

            GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(buttonGo.transform, false);
            RectTransform textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            TextMeshProUGUI text = textGo.GetComponent<TextMeshProUGUI>();
            text.text = label;
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 24f;
            text.color = Color.white;

            return buttonGo.GetComponent<Button>();
        }

        private string ResolveMessage(int overdueDays)
        {
            string resolved = string.Empty;
            for (int i = 0; i < warningRows.Count; i++)
            {
                WarningRow row = warningRows[i];
                if (overdueDays >= row.overdueDays)
                {
                    resolved = row.message;
                }
            }

            return resolved;
        }

        private IEnumerator PlayApeSabotageWalkIn()
        {
            GameObject targetBuilding = ResolveSabotageTarget();
            GameObject ape = new GameObject("LoanSharkApe_Sabotage");
            Transform target = targetBuilding != null ? targetBuilding.transform : null;
            float startY = target != null ? target.position.y : 0f;
            ape.transform.position = new Vector3(-8f, startY, 0f);
            ape.transform.localScale = Vector3.one;

            SpriteRenderer renderer = ape.AddComponent<SpriteRenderer>();
            renderer.color = new Color(0.4f, 0.2f, 0f, 1f);
            renderer.sprite = CreatePlaceholderSprite();
            renderer.sortingOrder = 5000;

            Vector3 destination = target != null ? target.position : new Vector3(8f, startY, 0f);
            if (target == null)
            {
                Debug.Log("[ApeWarningPanel] sabotageTargetBuilding is null. Using fallback walk path.");
            }
            else
            {
                Debug.Log($"[ApeWarningPanel] Ape spawned at {ape.transform.position}, walking to {destination}.");
            }

            float elapsed = 0f;
            while (ape != null &&
                   Vector3.Distance(ape.transform.position, destination) >= 0.3f &&
                   elapsed < sabotageMaxDurationSeconds)
            {
                ape.transform.position = Vector3.MoveTowards(
                    ape.transform.position,
                    destination,
                    Mathf.Max(0.01f, sabotageWalkSpeed) * Time.deltaTime);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (target != null &&
                delinquencySystem != null &&
                delinquencySystem.HasActiveLoan &&
                !delinquencySystem.SabotageBlocked)
            {
                cityDefenseSystem?.DamageBuilding(targetBuilding);
                yield return StartCoroutine(FlashTargetBuilding(targetBuilding));
            }

            yield return new WaitForSeconds(Mathf.Max(0f, sabotageImpactPauseSeconds));

            elapsed = 0f;
            Vector3 exitDestination = new Vector3(sabotageExitX, ape.transform.position.y, ape.transform.position.z);
            while (ape != null &&
                   Vector3.Distance(ape.transform.position, exitDestination) >= 0.3f &&
                   elapsed < sabotageMaxDurationSeconds)
            {
                ape.transform.position = Vector3.MoveTowards(
                    ape.transform.position,
                    exitDestination,
                    Mathf.Max(0.01f, sabotageWalkSpeed) * Time.deltaTime);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (ape != null)
            {
                Destroy(ape);
            }

            sabotageInProgress = false;
            SetPanelUiVisible(true);
            gameObject.SetActive(false);
            Action callback = onAcknowledgeComplete;
            onAcknowledgeComplete = null;
            onRepayComplete = null;
            callback?.Invoke();
        }

        private GameObject ResolveSabotageTarget()
        {
            if (sabotageTargetBuilding != null && IsEligibleSabotageTarget(sabotageTargetBuilding))
            {
                return sabotageTargetBuilding;
            }

            if (!useRandomTargetIfUnassigned)
            {
                return null;
            }

            List<GameObject> eligibleTargets = new List<GameObject>();
            for (int i = 0; i < sabotageCandidateBuildings.Count; i++)
            {
                GameObject candidate = sabotageCandidateBuildings[i];
                if (candidate != null && IsEligibleSabotageTarget(candidate))
                {
                    eligibleTargets.Add(candidate);
                }
            }

            if (eligibleTargets.Count == 0)
            {
                AutoPopulateCandidateTargets(eligibleTargets);
            }

            if (eligibleTargets.Count == 0)
            {
                return null;
            }

            int index = UnityEngine.Random.Range(0, eligibleTargets.Count);
            return eligibleTargets[index];
        }

        private static bool IsEligibleSabotageTarget(GameObject target)
        {
            if (target == null)
            {
                return false;
            }

            string lowerName = target.name.ToLowerInvariant();
            if (lowerName.Contains("house") || lowerName.Contains("home") || lowerName.Contains("farm") || lowerName.Contains("plot") || lowerName.Contains("vegetable"))
            {
                return false;
            }

            bool isBuilding = lowerName.Contains("building");
            bool isAmusement = lowerName.Contains("amusement") || lowerName.Contains("park");
            return isBuilding || isAmusement;
        }

        private void AutoPopulateCandidateTargets(List<GameObject> output)
        {
            Transform[] transforms = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None);
            for (int i = 0; i < transforms.Length; i++)
            {
                Transform t = transforms[i];
                if (t == null || t.parent != null)
                {
                    continue;
                }

                GameObject go = t.gameObject;
                if (IsEligibleSabotageTarget(go))
                {
                    output.Add(go);
                }
            }
        }

        private static Sprite CreatePlaceholderSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }

        private IEnumerator FlashTargetBuilding(GameObject targetBuilding)
        {
            if (targetBuilding == null)
            {
                yield break;
            }

            SpriteRenderer[] renderers = targetBuilding.GetComponentsInChildren<SpriteRenderer>(true);
            if (renderers == null || renderers.Length == 0)
            {
                yield break;
            }

            Color[] originalColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null)
                {
                    continue;
                }

                originalColors[i] = sr.color;
                sr.color = sabotageHitFlashColor;
            }

            yield return new WaitForSeconds(Mathf.Max(0.01f, sabotageHitFlashSeconds));

            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null)
                {
                    continue;
                }

                sr.color = originalColors[i];
            }
        }

        private void SetPanelUiVisible(bool visible)
        {
            Image bg = GetComponent<Image>();
            if (bg != null)
            {
                bg.enabled = visible;
                bg.raycastTarget = visible;
            }

            if (warningText != null)
            {
                warningText.gameObject.SetActive(visible);
            }

            if (repayButton != null)
            {
                repayButton.gameObject.SetActive(visible);
                repayButton.interactable = visible;
                Image repayImage = repayButton.GetComponent<Image>();
                if (repayImage != null)
                {
                    repayImage.raycastTarget = visible;
                }
            }

            if (acknowledgeButton != null)
            {
                acknowledgeButton.gameObject.SetActive(visible);
                acknowledgeButton.interactable = visible;
                Image ackImage = acknowledgeButton.GetComponent<Image>();
                if (ackImage != null)
                {
                    ackImage.raycastTarget = visible;
                }
            }
        }
    }
}
