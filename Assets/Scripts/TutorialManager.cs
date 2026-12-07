using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static bool IsTutorialActive { get; private set; }
    public static bool HoldEnemySpawns { get; private set; }

    [Header("Tutorial UI")]
    [SerializeField] private GameObject tutorialRoot;
    [SerializeField] private RectTransform spotlightRect;
    [SerializeField] private RectTransform speechBubble;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button nextButton;

    [Header("Scene References")]
    [SerializeField] private Seedling seedling;
    [SerializeField] private RectTransform sprinklerButtonRect;
    [SerializeField] private Button sprinklerButton;
    [SerializeField] private Transform seedlingTransform;
    [Tooltip("The timer UI (the sun). Leave empty to skip the timer step.")]
    [SerializeField] private Transform timerTarget;

    [Header("Timing")]
    [Tooltip("Seconds of normal gameplay before the first popup, so the water bar visibly drops.")]
    [SerializeField] private float firstStepDelay = 3f;

    [Header("Testing")]
    [Tooltip("Always run the tutorial and never save that it was completed. Turn this off before building.")]
    [SerializeField] private bool alwaysShowTutorial = false;

    private const string TutorialDoneKey = "TutorialDone";
    private const float BubbleGap = 24f;

    private const float EnemyStepTimeScale = 0.1f;

    private Canvas rootCanvas;
    private bool nextClicked;
    private bool sprinklerClicked;
    private bool enemyHit;

    public enum BubbleSide { Auto, Above, Below, Left, Right }

    private BubbleSide currentSide = BubbleSide.Auto;
    private Vector2 currentNudge = Vector2.zero;

    private void Start()
    {
        HoldEnemySpawns = false;

        tutorialRoot.SetActive(false);

        Canvas parentCanvas = tutorialRoot.GetComponentInParent<Canvas>(true);
        if (parentCanvas == null)
        {
            Debug.LogError("TutorialManager: tutorialRoot must be inside a Canvas.", this);
            return;
        }
        rootCanvas = parentCanvas.rootCanvas;

        if (!alwaysShowTutorial && PlayerPrefs.GetInt(TutorialDoneKey, 0) == 1)
            return;

        nextButton.onClick.AddListener(() => nextClicked = true);
        HoldEnemySpawns = true;
        StartCoroutine(RunTutorial());
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        IsTutorialActive = false;
        HoldEnemySpawns = false;
    }

    private IEnumerator RunTutorial()
    {
        Debug.Log($"[Tutorial] Waiting {firstStepDelay}s (scene time {Time.timeSinceLevelLoad:F1}s)");
        yield return new WaitForSeconds(firstStepDelay);
        Debug.Log($"[Tutorial] Showing step 1 (scene time {Time.timeSinceLevelLoad:F1}s)");

        sprinklerClicked = false;
        void OnSprinkler() => sprinklerClicked = true;
        sprinklerButton.onClick.AddListener(OnSprinkler);

        ShowStep(
            target: sprinklerButtonRect,
            isUI: true,
            holeSize: new Vector2(180f, 180f),
            message: "Your seedling dries out! Click the watering can to refill.",
            showNextButton: false
        );

        yield return new WaitUntil(() => sprinklerClicked);
        sprinklerButton.onClick.RemoveListener(OnSprinkler);
        HideStep();
        HoldEnemySpawns = false;

        EnemyHealth firstEnemy = null;
        while (firstEnemy == null)
        {
            EnemyHealth found = FindFirstObjectByType<EnemyHealth>();
            if (found != null && Vector3.Distance(found.transform.position, seedlingTransform.position) < 5f)
            {
                firstEnemy = found;
            }
            yield return null;
        }

        enemyHit = false;
        void OnEnemyDamaged(object s, IHasHealth.OnHealthReducedEventArgs e) => enemyHit = true;
        firstEnemy.OnHealthReduced += OnEnemyDamaged;

        Vector2 enemyHole = new Vector2(160f, 160f);
        ShowStep(
            target: firstEnemy.transform,
            isUI: false,
            holeSize: enemyHole,
            message: "Pests will attack your seedling! Click it to fight back.",
            showNextButton: false,
            timeScale: EnemyStepTimeScale
        );

        while (!enemyHit && firstEnemy != null)
        {
            PositionSpotlight(firstEnemy.transform, false, enemyHole);
            yield return null;
        }
        if (firstEnemy != null) firstEnemy.OnHealthReduced -= OnEnemyDamaged;
        HideStep();

        if (timerTarget != null)
        {
            nextClicked = false;
            ShowStep(
                target: timerTarget,
                isUI: timerTarget is RectTransform,
                holeSize: new Vector2(240f, 240f),
                message: "This is the timer. Watch it count down!",
                showNextButton: true,
                bubbleSide: BubbleSide.Left,
                bubbleNudge: new Vector2(0f, 40f)
            );

            yield return new WaitUntil(() => nextClicked);
            HideStep();
        }

        nextClicked = false;
        ShowStep(
            target: seedlingTransform,
            isUI: false,
            holeSize: new Vector2(220f, 220f),
            message: "Keep it watered and safe until time runs out!",
            showNextButton: true
        );

        yield return new WaitUntil(() => nextClicked);
        HideStep();

        if (!alwaysShowTutorial)
        {
            PlayerPrefs.SetInt(TutorialDoneKey, 1);
            PlayerPrefs.Save();
        }
    }

    private void ShowStep(Transform target, bool isUI, Vector2 holeSize, string message, bool showNextButton,
        float timeScale = 0f, BubbleSide bubbleSide = BubbleSide.Auto, Vector2 bubbleNudge = default)
    {
        currentSide = bubbleSide;
        currentNudge = bubbleNudge;

        IsTutorialActive = true;
        Time.timeScale = timeScale;
        tutorialRoot.SetActive(true);

        messageText.text = message;
        nextButton.gameObject.SetActive(showNextButton);
        LayoutRebuilder.ForceRebuildLayoutImmediate(speechBubble);

        PositionSpotlight(target, isUI, holeSize);
    }

    private void PositionSpotlight(Transform target, bool isUI, Vector2 holeSize)
    {
        RectTransform area = (RectTransform)spotlightRect.parent;
        Camera uiCam = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;

        Vector2 holeCenter = Vector2.zero;
        Vector2 shownHole = Vector2.zero;

        if (target != null)
        {
            Vector3 worldPoint = GetVisualCenter(target);
            Vector2 screenPoint = isUI
                ? RectTransformUtility.WorldToScreenPoint(uiCam, worldPoint)
                : (Vector2)Camera.main.WorldToScreenPoint(worldPoint);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPoint, uiCam, out holeCenter);

            spotlightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, holeSize.x);
            spotlightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, holeSize.y);
            shownHole = holeSize;
        }
        else
        {
            spotlightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0f);
            spotlightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
        }

        spotlightRect.localPosition = new Vector3(holeCenter.x, holeCenter.y, 0f);
        PlaceBubble(area, holeCenter, shownHole);
    }

    private static Vector3 GetVisualCenter(Transform target)
    {
        if (target is RectTransform rt)
            return rt.TransformPoint(rt.rect.center);

        Renderer r = target.GetComponentInChildren<Renderer>();
        if (r != null)
            return r.bounds.center;

        return target.position;
    }

    private void PlaceBubble(RectTransform area, Vector2 holeCenter, Vector2 hole)
    {
        if (hole.y <= 0f)
        {
            speechBubble.localPosition = Vector3.zero;
            return;
        }

        Rect bounds = area.rect;
        Vector2 half = speechBubble.rect.size * 0.5f;
        Vector2 halfHole = hole * 0.5f;

        BubbleSide side = currentSide;
        if (side == BubbleSide.Auto)
            side = holeCenter.y < bounds.center.y ? BubbleSide.Above : BubbleSide.Below;

        Vector2 pos = holeCenter;
        switch (side)
        {
            case BubbleSide.Above: pos.y = holeCenter.y + halfHole.y + BubbleGap + half.y; break;
            case BubbleSide.Below: pos.y = holeCenter.y - halfHole.y - BubbleGap - half.y; break;
            case BubbleSide.Left: pos.x = holeCenter.x - halfHole.x - BubbleGap - half.x; break;
            case BubbleSide.Right: pos.x = holeCenter.x + halfHole.x + BubbleGap + half.x; break;
        }

        pos += currentNudge;

        pos.x = Mathf.Clamp(pos.x, bounds.xMin + half.x, bounds.xMax - half.x);
        pos.y = Mathf.Clamp(pos.y, bounds.yMin + half.y, bounds.yMax - half.y);

        speechBubble.localPosition = new Vector3(pos.x, pos.y, 0f);
    }

    private void HideStep()
    {
        tutorialRoot.SetActive(false);
        IsTutorialActive = false;
        Time.timeScale = 1f;
    }
}