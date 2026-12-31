using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using FreeLife.Core;

namespace FreeLife.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        private bool arabic;
        private Text title;
        private Text subtitle;
        private Text languageButtonText;

        private void Start()
        {
            arabic = PlayerPrefs.GetInt("language_arabic", 1) == 1;
            int savedQuality = PlayerPrefs.GetInt("quality_level", 1);
            QualitySettings.SetQualityLevel(Mathf.Clamp(savedQuality, 0, QualitySettings.names.Length - 1), true);
            CreateBackdrop();
            CreateMenu();
            ApplyLanguage();
        }

        private void CreateBackdrop()
        {
            GameObject cameraObject = new GameObject("Menu Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 3f, -8f);
            cameraObject.transform.rotation = Quaternion.Euler(12f, 0f, 0f);

            GameObject lightObject = new GameObject("Menu Sun", typeof(Light));
            Light sun = lightObject.GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            RenderSettings.ambientLight = new Color(0.52f, 0.48f, 0.4f);
            CreateCube("Menu ground", new Vector3(0f, -0.25f, 2f), new Vector3(18f, 0.5f, 20f), new Color(0.68f, 0.56f, 0.4f));
            CreateCube("Menu building left", new Vector3(-5f, 2f, 7f), new Vector3(3.2f, 4f, 3f), new Color(0.73f, 0.62f, 0.47f));
            CreateCube("Menu building right", new Vector3(5f, 3f, 9f), new Vector3(4f, 6f, 3f), new Color(0.57f, 0.49f, 0.39f));
        }

        private void CreateMenu()
        {
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject canvasObject = new GameObject("Main Menu UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);

            title = CreateText(canvas.transform, new Vector2(0.5f, 0.86f), new Vector2(850f, 155f), 52, TextAnchor.MiddleCenter);
            subtitle = CreateText(canvas.transform, new Vector2(0.5f, 0.78f), new Vector2(850f, 65f), 27, TextAnchor.MiddleCenter);

            CreateButton(canvas.transform, new Vector2(0.5f, 0.65f), "new", StartNewGame);
            CreateButton(canvas.transform, new Vector2(0.5f, 0.56f), "continue", ContinueGame);
            CreateButton(canvas.transform, new Vector2(0.5f, 0.47f), "low", () => SetQuality("Low", 1));
            CreateButton(canvas.transform, new Vector2(0.5f, 0.38f), "medium", () => SetQuality("Medium", 2));
            CreateButton(canvas.transform, new Vector2(0.5f, 0.29f), "high", () => SetQuality("High", 3));
            CreateButton(canvas.transform, new Vector2(0.5f, 0.20f), "ultra", () => SetQuality("Ultra", 5));
            languageButtonText = CreateButton(canvas.transform, new Vector2(0.5f, 0.12f), "language", ToggleLanguage).GetComponentInChildren<Text>();
            CreateButton(canvas.transform, new Vector2(0.5f, 0.05f), "exit", Application.Quit);
        }

        private void ApplyLanguage()
        {
            title.text = arabic ? "حياة حرة في مصر" : "FREE LIFE IN EGYPT";
            subtitle.text = arabic ? "عِش حياتك.. اصنع مستقبلك." : "Live your life. Build your future.";
            languageButtonText.text = arabic ? "اللغة: العربية" : "Language: English";
            SetButtonLabel("new", arabic ? "لعبة جديدة" : "New Game");
            SetButtonLabel("continue", arabic ? "استكمال اللعبة" : "Continue");
            SetButtonLabel("low", arabic ? "جودة منخفضة" : "Low Graphics");
            SetButtonLabel("medium", arabic ? "جودة متوسطة" : "Medium Graphics");
            SetButtonLabel("high", arabic ? "جودة عالية" : "High Graphics");
            SetButtonLabel("ultra", arabic ? "جودة فائقة" : "Ultra Graphics");
            SetButtonLabel("exit", arabic ? "خروج" : "Exit");
        }

        private void ToggleLanguage()
        {
            arabic = !arabic;
            PlayerPrefs.SetInt("language_arabic", arabic ? 1 : 0);
            PlayerPrefs.Save();
            ApplyLanguage();
        }

        private void StartNewGame()
        {
            LocalSave.Save(new LocalSaveData());
            PlayerPrefs.SetInt("save_exists", 1);
            PlayerPrefs.Save();
            SceneManager.LoadScene("City");
        }

        private void ContinueGame()
        {
            if (PlayerPrefs.GetInt("save_exists", 0) == 0)
            {
                StartNewGame();
                return;
            }
            SceneManager.LoadScene("City");
        }

        private static void SetQuality(string requestedName, int fallbackIndex)
        {
            string[] names = QualitySettings.names;
            int level = System.Array.FindIndex(names, name => string.Equals(name, requestedName, System.StringComparison.OrdinalIgnoreCase));
            if (level < 0)
                level = Mathf.Clamp(fallbackIndex, 0, names.Length - 1);
            QualitySettings.SetQualityLevel(level, true);
            PlayerPrefs.SetInt("quality_level", level);
            PlayerPrefs.Save();
        }

        private static Button CreateButton(Transform parent, Vector2 anchor, string id, UnityEngine.Events.UnityAction action)
        {
            GameObject buttonObject = new GameObject(id + " button", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(560f, 100f);
            buttonObject.GetComponent<Image>().color = new Color(0.08f, 0.16f, 0.2f, 0.91f);
            Button button = buttonObject.GetComponent<Button>();
            button.onClick.AddListener(action);

            Text label = CreateText(buttonObject.transform, new Vector2(0.5f, 0.5f), new Vector2(540f, 90f), 28, TextAnchor.MiddleCenter);
            label.name = id + " label";
            label.text = id;
            return button;
        }

        private static Text CreateText(Transform parent, Vector2 anchor, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject textObject = new GameObject("Menu text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            return text;
        }

        private void SetButtonLabel(string id, string value)
        {
            Transform label = FindObjectInChildren(transform, id + " label");
            if (label != null)
            {
                label.GetComponent<Text>().text = value;
                return;
            }
            foreach (Text text in FindObjectsOfType<Text>())
                if (text.name == id + " label")
                    text.text = value;
        }

        private static Transform FindObjectInChildren(Transform root, string objectName)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == objectName)
                    return child;
            return null;
        }

        private static void CreateCube(string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.position = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().material.color = color;
        }
    }
}
