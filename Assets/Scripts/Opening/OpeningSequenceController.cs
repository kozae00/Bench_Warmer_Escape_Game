using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BenchWarmerGame.Opening
{
    public class OpeningSequenceController : MonoBehaviour
    {
        private readonly string[] openingLines =
        {
            "Nobody knew your name.",
            "A reserve forward from Korea,\nyou were given one last chance in Europe.",
            "No spotlight. No headlines.\nOnly a contract, a locker, and a dream.",
            "From this moment,\nyour football story begins."
        };

        private Canvas rootCanvas;
        private Image backgroundImage;
        private Image vignetteImage;
        private Text titleText;
        private Text storyText;
        private Text hintText;
        private Image fadeOverlay;

        private bool canAdvance;
        private bool hasFinished;
        private int currentLineIndex;

        private void Awake()
        {
            if (FindObjectsByType<OpeningSequenceController>(FindObjectsSortMode.None).Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            SceneManager.sceneLoaded += HandleSceneLoaded;
            CreateUi();
        }

        private void Start()
        {
            StartCoroutine(PlayOpeningSequence());
        }

        private void Update()
        {
            if (!canAdvance || hasFinished)
            {
                return;
            }

            if (WasAdvancePressed())
            {
                canAdvance = false;
                StartCoroutine(AdvanceStory());
            }
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (rootCanvas == null)
            {
                CreateUi();
            }
        }

        private void CreateUi()
        {
            rootCanvas = new GameObject("OpeningCanvas").AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = 1000;
            rootCanvas.gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            rootCanvas.gameObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
            rootCanvas.gameObject.AddComponent<GraphicRaycaster>();
            DontDestroyOnLoad(rootCanvas.gameObject);

            backgroundImage = CreateImage("Background", rootCanvas.transform, new Color(0.06f, 0.09f, 0.16f));
            vignetteImage = CreateImage("Vignette", rootCanvas.transform, new Color(0f, 0f, 0f, 0.22f));
            titleText = CreateText("Title", rootCanvas.transform, 54, FontStyle.Bold, TextAnchor.UpperCenter);
            storyText = CreateText("Story", rootCanvas.transform, 40, FontStyle.Normal, TextAnchor.MiddleCenter);
            hintText = CreateText("Hint", rootCanvas.transform, 24, FontStyle.Italic, TextAnchor.LowerCenter);
            fadeOverlay = CreateImage("Fade", rootCanvas.transform, Color.black);

            StretchRect(backgroundImage.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            StretchRect(vignetteImage.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            StretchRect(fadeOverlay.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            RectTransform titleRect = titleText.rectTransform;
            titleRect.anchorMin = new Vector2(0.1f, 0.78f);
            titleRect.anchorMax = new Vector2(0.9f, 0.94f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;

            RectTransform storyRect = storyText.rectTransform;
            storyRect.anchorMin = new Vector2(0.16f, 0.28f);
            storyRect.anchorMax = new Vector2(0.84f, 0.66f);
            storyRect.offsetMin = Vector2.zero;
            storyRect.offsetMax = Vector2.zero;

            RectTransform hintRect = hintText.rectTransform;
            hintRect.anchorMin = new Vector2(0.15f, 0.06f);
            hintRect.anchorMax = new Vector2(0.85f, 0.16f);
            hintRect.offsetMin = Vector2.zero;
            hintRect.offsetMax = Vector2.zero;

            titleText.text = "BENCH WARMER";
            titleText.color = new Color(0.92f, 0.94f, 0.98f, 0f);

            storyText.text = string.Empty;
            storyText.color = new Color(1f, 1f, 1f, 0f);
            storyText.lineSpacing = 1.2f;

            hintText.text = string.Empty;
            hintText.color = new Color(0.92f, 0.78f, 0.38f, 0f);

            fadeOverlay.color = Color.black;
        }

        private IEnumerator PlayOpeningSequence()
        {
            yield return FadeImage(fadeOverlay, 1f, 0f, 1.25f);
            yield return FadeText(titleText, 0f, 1f, 1f);
            yield return new WaitForSeconds(0.4f);
            yield return AdvanceStory();
        }

        private IEnumerator AdvanceStory()
        {
            yield return FadeText(storyText, storyText.color.a, 0f, 0.25f);
            yield return FadeText(hintText, hintText.color.a, 0f, 0.15f);

            if (currentLineIndex >= openingLines.Length)
            {
                hasFinished = true;
                yield return FinishOpening();
                yield break;
            }

            storyText.text = openingLines[currentLineIndex];
            currentLineIndex++;

            yield return FadeText(storyText, 0f, 1f, 0.55f);
            hintText.text = "Press Space / Left Click";
            yield return FadeText(hintText, 0f, 1f, 0.45f);

            canAdvance = true;
        }

        private IEnumerator FinishOpening()
        {
            hintText.text = "Opening complete. Next step: Title scene";
            yield return FadeText(hintText, 0f, 1f, 0.4f);
            yield return new WaitForSeconds(1f);
            yield return FadeImage(fadeOverlay, 0f, 1f, 1.1f);
        }

        private static Image CreateImage(string objectName, Transform parent, Color color)
        {
            GameObject imageObject = new(objectName);
            imageObject.transform.SetParent(parent, false);

            Image image = imageObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static Text CreateText(string objectName, Transform parent, int fontSize, FontStyle fontStyle, TextAnchor alignment)
        {
            GameObject textObject = new(objectName);
            textObject.transform.SetParent(parent, false);

            Text text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void StretchRect(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = offsetMin;
            rectTransform.offsetMax = offsetMax;
        }

        private static IEnumerator FadeText(Text target, float from, float to, float duration)
        {
            Color color = target.color;

            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                color.a = Mathf.Lerp(from, to, elapsed / duration);
                target.color = color;
                yield return null;
            }

            color.a = to;
            target.color = color;
        }

        private static IEnumerator FadeImage(Image target, float from, float to, float duration)
        {
            Color color = target.color;

            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                color.a = Mathf.Lerp(from, to, elapsed / duration);
                target.color = color;
                yield return null;
            }

            color.a = to;
            target.color = color;
        }

        private static bool WasAdvancePressed()
        {
            if (Keyboard.current != null &&
                (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
            {
                return true;
            }

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                return true;
            }

            return false;
        }
    }
}
