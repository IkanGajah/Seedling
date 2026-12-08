using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class WebGLVideoPlayer : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string videoFileName = "Tes2.mp4";
    [SerializeField] private SceneChange sceneChange;
    [SerializeField] private string nextSceneName;
    [SerializeField] private bool isEnding;
    [SerializeField] private GameObject mainMenu;

    [Header("Skip Button")]
    [SerializeField] private string skipLabel = "SKIP";
    [SerializeField] private Vector2 skipButtonSize = new Vector2(180f, 64f);
    [SerializeField] private Vector2 skipButtonMargin = new Vector2(40f, 40f);

    private bool isSkipping;
    private GameObject skipCanvas;

    private void OnEnable()
    {
        if (videoPlayer == null) videoPlayer = GetComponent<VideoPlayer>();
        if (videoPlayer != null) videoPlayer.loopPointReached += OnVideoEnded;
    }

    private void OnDisable()
    {
        if (videoPlayer != null) videoPlayer.loopPointReached -= OnVideoEnded;
    }

    private void Awake()
    {
        if (videoPlayer == null) videoPlayer = GetComponent<VideoPlayer>();

        // Set source menjadi URL
        videoPlayer.source = VideoSource.Url;

        // Path otomatis yang menunjuk ke folder StreamingAssets di browser
        string videoPath = System.IO.Path.Combine(Application.streamingAssetsPath, videoFileName);
        videoPlayer.url = videoPath;

        CreateSkipButton();
    }

    public void PlayVideo()
    {
        videoPlayer.Play();
    }

    // Dipanggil oleh tombol Skip (atau script lain) untuk langsung lanjut.
    public void Skip()
    {
        if (isSkipping) return;
        isSkipping = true;

        if (videoPlayer != null) videoPlayer.Stop();

        GoToNextScene();
    }

    private void OnVideoEnded(VideoPlayer source)
    {
        if (isSkipping) return;
        GoToNextScene();
    }

    private void GoToNextScene()
    {
        if (skipCanvas != null) skipCanvas.SetActive(false);

        if (isEnding)
        {
            GameProgress.CompleteGame();
            if (mainMenu != null) mainMenu.SetActive(true);
            return;
        }

        sceneChange.Load(nextSceneName);
    }

    private void CreateSkipButton()
    {
        // Canvas terpisah supaya tombol selalu tampil di atas video & fade effect.
        skipCanvas = new GameObject(
            "SkipCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = skipCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = skipCanvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GameObject buttonGO = new GameObject(
            "SkipButton",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));

        buttonGO.transform.SetParent(skipCanvas.transform, false);

        RectTransform rect = buttonGO.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = skipButtonMargin;
        rect.sizeDelta = skipButtonSize.x > 0f && skipButtonSize.y > 0f
            ? skipButtonSize
            : new Vector2(180f, 64f);

        Image background = buttonGO.GetComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.55f);

        Button button = buttonGO.GetComponent<Button>();
        button.targetGraphic = background;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(Skip);

        GameObject labelGO = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));

        labelGO.transform.SetParent(buttonGO.transform, false);

        RectTransform labelRect = labelGO.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI label = labelGO.GetComponent<TextMeshProUGUI>();
        label.text = string.IsNullOrEmpty(skipLabel) ? "SKIP" : skipLabel;
        label.fontSize = 30f;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;

        if (TMP_Settings.defaultFontAsset != null)
            label.font = TMP_Settings.defaultFontAsset;
    }
}
