using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(SleepPanel))]
    public class SleepPanelSetup : MonoBehaviour
    {
        [SerializeField] private Vector2 panelSize = new Vector2(320f, 180f);
        [SerializeField] private Color panelColor = new Color(0.11764706f, 0.11764706f, 0.23529412f, 0.78431374f);
        [SerializeField] private Color sleepButtonColor = new Color(0f, 1f, 0f, 0.78431374f);
        [SerializeField] private Color closeButtonColor = new Color(1f, 0f, 0f, 0.78431374f);
        [SerializeField] private Color textColor = Color.black;
        [SerializeField] private int fontSize = 24;

        private void Awake()
        {
            EnsureCanvasInputComponents();
            EnsureEventSystemExists();

            Font arial = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
            if (arial == null)
            {
                arial = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            RectTransform root = transform as RectTransform;
            if (root == null)
            {
                return;
            }

            root.sizeDelta = panelSize;

            Image background = EnsureImage(root, "Background");
            if (background != null)
            {
                background.color = panelColor;
                background.raycastTarget = false;
            }

            Button sleepButton = EnsureButton(root, "SleepButton", new Vector2(0f, 6f), new Vector2(180f, 44f), "Sleep", arial, sleepButtonColor);
            Button closeButton = EnsureButton(root, "CloseButton", new Vector2(0f, -50f), new Vector2(180f, 36f), "Close", arial, closeButtonColor);
            Text statusText = EnsureText(root, "StatusText", string.Empty, new Vector2(0f, 58f), new Vector2(280f, 32f), arial);
            if (statusText != null)
            {
                statusText.color = Color.white;
            }

            DisableRaycastOnNonButtonImages(root);
            SleepPanel panel = GetComponent<SleepPanel>();
            panel.ConfigureUi(sleepButton, closeButton, statusText);
        }

        private Image EnsureImage(RectTransform parent, string name)
        {
            RectTransform rect = EnsureChildRect(parent, name);
            if (rect == null)
            {
                return null;
            }

            Stretch(rect);
            Image image = rect.GetComponent<Image>();
            if (image == null)
            {
                image = rect.gameObject.AddComponent<Image>();
            }

            return image;
        }

        private Button EnsureButton(RectTransform parent, string name, Vector2 anchoredPosition, Vector2 size, string label, Font font, Color backgroundColor)
        {
            RectTransform rect = EnsureChildRect(parent, name);
            if (rect == null)
            {
                return null;
            }

            Center(rect, anchoredPosition, size);
            Image image = rect.GetComponent<Image>();
            if (image == null)
            {
                image = rect.gameObject.AddComponent<Image>();
            }

            image.color = backgroundColor;
            image.raycastTarget = true;
            Button button = rect.GetComponent<Button>();
            if (button == null)
            {
                button = rect.gameObject.AddComponent<Button>();
            }

            button.interactable = true;

            Text text = EnsureText(rect, "Text", label, Vector2.zero, Vector2.zero, font);
            if (text != null)
            {
                text.alignment = TextAnchor.MiddleCenter;
                text.color = textColor;
            }

            return button;
        }

        private static void DisableRaycastOnNonButtonImages(RectTransform root)
        {
            Image[] images = root.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < images.Length; i++)
            {
                Image image = images[i];
                if (image == null)
                {
                    continue;
                }

                bool belongsToButton = image.GetComponent<Button>() != null;
                image.raycastTarget = belongsToButton;
            }
        }

        private void EnsureCanvasInputComponents()
        {
            Canvas canvas = transform.root.GetComponentInChildren<Canvas>(true);
            if (canvas != null && canvas.GetComponent<GraphicRaycaster>() == null)
            {
                canvas.gameObject.AddComponent<GraphicRaycaster>();
            }
        }

        private static void EnsureEventSystemExists()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject existing = GameObject.Find("EventSystem");
            EventSystem eventSystem = existing != null ? existing.GetComponent<EventSystem>() : null;
            if (eventSystem == null)
            {
                GameObject esGo = existing ?? new GameObject("EventSystem");
                eventSystem = esGo.GetComponent<EventSystem>();
                if (eventSystem == null)
                {
                    esGo.AddComponent<EventSystem>();
                }

                if (esGo.GetComponent<StandaloneInputModule>() == null)
                {
                    esGo.AddComponent<StandaloneInputModule>();
                }
            }
        }

        private Text EnsureText(RectTransform parent, string name, string value, Vector2 anchoredPosition, Vector2 size, Font font)
        {
            RectTransform rect = EnsureChildRect(parent, name);
            if (rect == null)
            {
                return null;
            }

            if (size == Vector2.zero)
            {
                Stretch(rect);
            }
            else
            {
                Center(rect, anchoredPosition, size);
            }

            Text text = rect.GetComponent<Text>();
            if (text == null)
            {
                text = rect.gameObject.AddComponent<Text>();
            }

            text.font = font;
            text.fontSize = fontSize;
            text.color = textColor;
            text.alignment = TextAnchor.MiddleCenter;
            text.text = value;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform EnsureChildRect(RectTransform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                return existing as RectTransform;
            }

            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
        }

        private static void Center(RectTransform rect, Vector2 anchoredPosition, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }
    }
}
