using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using FreeLife.World;
using UnityEngine.SceneManagement;

namespace FreeLife.UI
{
    public sealed class MobileHud : MonoBehaviour
    {
        public static Vector2 MoveInput { get; private set; }
        public static bool BrakeHeld { get; private set; }

        private Text statusText;
        private FreeLife.Player.PlayerController player;
        private GameObject brakeButton;
        private GameObject pausePanel;
        private bool arabic;
        private bool paused;

        public static void SetMoveInput(Vector2 value) => MoveInput = value;
        public static void SetBrake(bool value) => BrakeHeld = value;

        public void Initialize(FreeLife.Player.PlayerController playerController)
        {
            player = playerController;
            arabic = PlayerPrefs.GetInt("language_arabic", 1) == 1;
            MoveInput = Vector2.zero;
            BrakeHeld = false;
            CreateInterface();
        }

        private void CreateInterface()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                DontDestroyOnLoad(eventSystem);
            }

            GameObject canvasObject = new GameObject("Gameplay HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            statusText = CreateText(canvas.transform, "Player status", new Vector2(0f, 1f), new Vector2(0.02f, -0.035f), new Vector2(470f, 90f), 25, TextAnchor.UpperLeft);
            statusText.text = arabic ? "حياة حرة في مصر  |  E: دخول / خروج" : "FREE LIFE IN EGYPT  |  E: Enter / Exit";

            GameObject stickObject = CreatePanel(canvas.transform, "Move stick", new Vector2(0f, 0f), new Vector2(0.08f, 0.12f), new Vector2(175f, 175f), new Color(0.05f, 0.07f, 0.1f, 0.42f));
            VirtualStick stick = stickObject.AddComponent<VirtualStick>();
            stick.Initialize(stickObject.GetComponent<RectTransform>());
            CreateActionButton(canvas.transform, arabic ? "ركض" : "RUN", new Vector2(1f, 0f), new Vector2(-270f, 105f), () => player.SetRunning(true), () => player.SetRunning(false), true);
            CreateActionButton(canvas.transform, arabic ? "قفز" : "JUMP", new Vector2(1f, 0f), new Vector2(-130f, 105f), () => player.RequestJump(), null, false);
            CreateActionButton(canvas.transform, arabic ? "دخول / خروج" : "ENTER / EXIT", new Vector2(1f, 0f), new Vector2(-200f, 250f), () =>
            {
                if (CityWorldBuilder.Instance != null)
                    CityWorldBuilder.Instance.ToggleVehicle();
            }, null, false);

            brakeButton = CreateActionButton(canvas.transform, arabic ? "فرامل" : "BRAKE", new Vector2(1f, 0f), new Vector2(-390f, 105f), () => SetBrake(true), () => SetBrake(false), true);
            brakeButton.SetActive(false);
            CreateActionButton(canvas.transform, arabic ? "إيقاف" : "PAUSE", new Vector2(1f, 1f), new Vector2(-82f, -82f), TogglePause, null, false);
            CreatePausePanel(canvas);
        }

        private void Update()
        {
            if (statusText == null)
                return;

            if (Input.GetKeyDown(KeyCode.Escape))
                TogglePause();

            string cash = CityWorldBuilder.Instance != null ? CityWorldBuilder.Instance.CurrentCash.ToString("0") : "0";
            bool driving = CityWorldBuilder.Instance != null && CityWorldBuilder.Instance.IsDriving;
            if (brakeButton != null && brakeButton.activeSelf != driving)
                brakeButton.SetActive(driving);
            statusText.text = (arabic ? (driving ? "تقود السيارة" : "سيراً على الأقدام") : (driving ? "DRIVING" : "ON FOOT")) +
                (arabic ? "  |  الرصيد: " : "  |  Cash: E£") + cash +
                (arabic ? "  |  E: دخول / خروج" : "  |  E: Enter / Exit");
        }

        private void TogglePause()
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
            SetMoveInput(Vector2.zero);
            SetBrake(false);
            if (player != null)
                player.SetRunning(false);
            if (pausePanel != null)
                pausePanel.SetActive(paused);
        }

        private void CreatePausePanel(Canvas canvas)
        {
            pausePanel = CreatePanel(canvas.transform, "Pause panel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 560f), new Color(0.03f, 0.05f, 0.08f, 0.96f));
            RectTransform panelRect = pausePanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);

            Text title = CreateText(pausePanel.transform, "Pause title", new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(560f, 90f), 38, TextAnchor.MiddleCenter);
            title.text = arabic ? "تم الإيقاف مؤقتاً" : "GAME PAUSED";

            CreateActionButton(pausePanel.transform, arabic ? "استكمال" : "RESUME", new Vector2(0.5f, 0.55f), Vector2.zero, TogglePause, null, false);
            CreateActionButton(pausePanel.transform, arabic ? "حفظ والعودة للقائمة" : "SAVE & MAIN MENU", new Vector2(0.5f, 0.32f), Vector2.zero, () =>
            {
                if (CityWorldBuilder.Instance != null)
                    CityWorldBuilder.Instance.SaveProgress();
                Time.timeScale = 1f;
                SceneManager.LoadScene("MainMenu");
            }, null, false);
            pausePanel.SetActive(false);
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = offset;
            rect.sizeDelta = size;
            Image image = panel.GetComponent<Image>();
            image.color = color;
            return panel;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = offset;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static GameObject CreateActionButton(Transform parent, string label, Vector2 anchor, Vector2 offset, System.Action down, System.Action up, bool hold)
        {
            GameObject buttonObject = CreatePanel(parent, label + " button", anchor, offset, new Vector2(124f, 94f), new Color(0.08f, 0.14f, 0.2f, 0.75f));
            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = buttonObject.GetComponent<Image>();
            Text text = CreateText(buttonObject.transform, label, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(124f, 94f), 19, TextAnchor.MiddleCenter);
            text.text = label;

            if (hold)
            {
                HoldAction action = buttonObject.AddComponent<HoldAction>();
                action.Configure(down, up);
            }
            else
            {
                button.onClick.AddListener(() => down?.Invoke());
            }
            return buttonObject;
        }
    }

    public sealed class HoldAction : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private System.Action onDown;
        private System.Action onUp;
        private bool held;

        public void Configure(System.Action down, System.Action up)
        {
            onDown = down;
            onUp = up;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (held)
                return;
            held = true;
            onDown?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData) => Release();
        public void OnPointerExit(PointerEventData eventData) => Release();

        private void OnDisable() => Release();

        private void Release()
        {
            if (!held)
                return;
            held = false;
            onUp?.Invoke();
        }
    }

    public sealed class VirtualStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private RectTransform baseRect;
        private RectTransform knob;
        private Vector2 input;

        public void Initialize(RectTransform rect)
        {
            baseRect = rect;
            GameObject knobObject = new GameObject("Stick knob", typeof(RectTransform), typeof(Image));
            knobObject.transform.SetParent(transform, false);
            knob = knobObject.GetComponent<RectTransform>();
            knob.anchorMin = new Vector2(0.5f, 0.5f);
            knob.anchorMax = new Vector2(0.5f, 0.5f);
            knob.sizeDelta = new Vector2(76f, 76f);
            knobObject.GetComponent<Image>().color = new Color(0.85f, 0.85f, 0.85f, 0.68f);
        }

        public void OnPointerDown(PointerEventData eventData) => UpdateStick(eventData);
        public void OnDrag(PointerEventData eventData) => UpdateStick(eventData);

        public void OnPointerUp(PointerEventData eventData)
        {
            input = Vector2.zero;
            knob.anchoredPosition = Vector2.zero;
            MobileHud.SetMoveInput(input);
        }

        private void UpdateStick(PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                Vector2 radius = baseRect.sizeDelta * 0.5f;
                input = Vector2.ClampMagnitude(new Vector2(localPoint.x / radius.x, localPoint.y / radius.y), 1f);
                knob.anchoredPosition = input * (baseRect.sizeDelta * 0.32f);
                MobileHud.SetMoveInput(input);
            }
        }
    }
}
