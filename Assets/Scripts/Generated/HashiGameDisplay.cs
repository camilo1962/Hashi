using UnityEngine;
using UnityEngine.UI;

// Solo organiza la presentación de la partida automática; no modifica ni guarda el tablero.
// Se ejecuta después de GameMain y HashiVictoryUI, que también ajustan la interfaz al girar.
[DefaultExecutionOrder(500)]
public sealed class HashiGameDisplay : MonoBehaviour
{
    [Header("Referencias (las asigna el instalador)")]
    public RectTransform board;
    public RectTransform boardArea;
    public RectTransform top;
    public RectTransform topButtons;
    public Text title;
    public Text streak;
    public RectTransform victoryButtons;

    [Header("Vertical: ajustes visuales")]
    [Range(1f, 3f)] public float portraitButtonScale = 2.2f;
    [Range(1f, 2f)] public float portraitTitleScale = 1.5f;
    [Range(24, 90)] public int portraitStreakSize = 55;
    [Min(0f)] public float portraitTopPadding = 24f;
    [Min(0f)] public float portraitTitleGap = 110f;
    [Min(0f)] public float portraitBoardGap = 20f;

    [Header("Tablero: márgenes en unidades del Canvas")]
    [Min(0f)] public float landscapeTopMargin = 165f;
    [Min(75f)] public float landscapePlayingBottomMargin = 85f;
    [Min(0f)] public float bottomMarginWithVictory = 150f;
    [Min(0f)] public float portraitBottomMargin = 150f;
    [Min(0f)] public float sideMargin = 30f;
    [Min(.1f)] public float maximumBoardScale = 3f;

    private Canvas canvas;
    private HorizontalLayoutGroup rowLayout;
    private TextAnchor originalAlignment;
    private Vector2 rowAnchorMin, rowAnchorMax, rowPosition;
    private Vector3 rowScale;
    private Vector2 titleAnchorMin, titleAnchorMax, titlePosition, titleSize;
    private Vector3 titleScale;
    private int streakFontSize, streakMinSize, streakMaxSize;
    private bool streakBestFit, ready, inPortrait;

    public bool HandlesStreakLayout { get { return ready && isActiveAndEnabled && HashiGeneratedSession.Active && Screen.height > Screen.width; } }

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        if (canvas == null || board == null || boardArea == null || top == null ||
            topButtons == null || title == null || streak == null || victoryButtons == null)
        {
            Debug.LogError("Hashi: faltan referencias de vista Game; ejecuta el instalador.", this);
            enabled = false;
            return;
        }
        rowLayout = topButtons.GetComponent<HorizontalLayoutGroup>();
        if (rowLayout == null)
        {
            Debug.LogError("Hashi: falta Horizontal Layout Group en RightButtons.", this);
            enabled = false;
            return;
        }
        originalAlignment = rowLayout.childAlignment;
        rowAnchorMin = topButtons.anchorMin; rowAnchorMax = topButtons.anchorMax;
        rowPosition = topButtons.anchoredPosition; rowScale = topButtons.localScale;
        var t = title.rectTransform;
        titleAnchorMin = t.anchorMin; titleAnchorMax = t.anchorMax;
        titlePosition = t.anchoredPosition; titleSize = t.sizeDelta; titleScale = t.localScale;
        streakFontSize = streak.fontSize; streakBestFit = streak.resizeTextForBestFit;
        streakMinSize = streak.resizeTextMinSize; streakMaxSize = streak.resizeTextMaxSize;
        ready = true;
    }

    private void LateUpdate()
    {
        if (!ready || !HashiGeneratedSession.Active || Screen.width <= 0 || Screen.height <= 0 || canvas.scaleFactor <= 0f)
            return;

        float f = canvas.scaleFactor;
        Rect safe = Screen.safeArea;
        float left = safe.xMin / f, right = (Screen.width - safe.xMax) / f;
        float bottom = safe.yMin / f, safeTop = (Screen.height - safe.yMax) / f;
        float available = Mathf.Max(1f, Screen.width / f - left - right);
        bool portrait = Screen.height > Screen.width;
        float boardTopMargin;

        top.anchorMin = top.anchorMax = new Vector2(.5f, 1f);
        if (portrait)
        {
            inPortrait = true;
            // Se respeta el tamaño original de cada botón y se amplía el conjunto.
            float rowWidth = Mathf.Max(topButtons.rect.width, LayoutUtility.GetPreferredWidth(topButtons));
            float rowFactor = Mathf.Min(Mathf.Max(1f, portraitButtonScale), Mathf.Max(.1f, (available - 40f) / Mathf.Max(1f, rowWidth)));
            float rowHalfHeight = Mathf.Max(1f, topButtons.rect.height * .5f) * rowFactor;
            float topCenter = Mathf.Max(0f, portraitTopPadding) + rowHalfHeight;
            float titleOffset = rowHalfHeight + Mathf.Max(0f, portraitTitleGap);
            float textFactor = Mathf.Min(Mathf.Max(1f, portraitTitleScale), Mathf.Max(.1f, (available - 40f) / Mathf.Max(1f, titleSize.x)));
            float titleHeight = Mathf.Max(1f, titleSize.y) * Mathf.Abs(titleScale.y) * textFactor;
            float streakHeight = 70f;
            float streakCenter = topCenter + titleOffset + titleHeight * .5f + 18f + streakHeight * .5f;
            boardTopMargin = streakCenter + streakHeight * .5f + Mathf.Max(0f, portraitBoardGap);

            top.localScale = Vector3.one;
            top.anchoredPosition = new Vector2((left - right) * .5f, -safeTop - topCenter);
            rowLayout.childAlignment = TextAnchor.MiddleCenter;
            topButtons.anchorMin = topButtons.anchorMax = new Vector2(.5f, .5f);
            topButtons.anchoredPosition = Vector2.zero;
            topButtons.localScale = new Vector3(rowScale.x * rowFactor, rowScale.y * rowFactor, rowScale.z);

            var tr = title.rectTransform;
            tr.anchorMin = tr.anchorMax = new Vector2(.5f, .5f);
            tr.anchoredPosition = new Vector2(0f, -titleOffset);
            tr.localScale = new Vector3(titleScale.x * textFactor, titleScale.y * textFactor, titleScale.z);
            tr.sizeDelta = new Vector2(Mathf.Min(900f, Mathf.Max(titleSize.x, (available - 40f) / textFactor)), titleSize.y);

            var sr = streak.rectTransform;
            sr.anchorMin = sr.anchorMax = new Vector2(.5f, 1f);
            sr.anchoredPosition = new Vector2((left - right) * .5f, -safeTop - streakCenter);
            sr.sizeDelta = new Vector2(Mathf.Min(1100f, available * .9f), streakHeight);
            streak.fontSize = portraitStreakSize;
            streak.resizeTextForBestFit = true;
            streak.resizeTextMinSize = Mathf.Min(streakMinSize, portraitStreakSize);
            streak.resizeTextMaxSize = portraitStreakSize;
        }
        else
        {
            if (inPortrait) { RestoreHeader(); inPortrait = false; }
            float topScale = Mathf.Min(1f, Mathf.Max(.1f, available / 1920f));
            top.localScale = new Vector3(topScale, topScale, 1f);
            top.anchoredPosition = new Vector2((left - right) * .5f, -safeTop - 55f);
            boardTopMargin = Mathf.Max(0f, landscapeTopMargin);
        }

        // La zona inferior vuelve a su tamaño original al ganar: Next y Salir no se tapan.
        float bottomReserve = portrait ? portraitBottomMargin :
            (HashiGeneratedSession.Current.solved ? bottomMarginWithVictory : Mathf.Max(75f, landscapePlayingBottomMargin));
        Vector2 min = new Vector2(left + Mathf.Max(0f, sideMargin), bottom + Mathf.Max(0f, bottomReserve));
        Vector2 max = new Vector2(-right - Mathf.Max(0f, sideMargin), -safeTop - boardTopMargin);
        bool areaChanged = boardArea.anchorMin != Vector2.zero || boardArea.anchorMax != Vector2.one ||
                           boardArea.offsetMin != min || boardArea.offsetMax != max;
        if (areaChanged)
        {
            boardArea.anchorMin = Vector2.zero; boardArea.anchorMax = Vector2.one;
            boardArea.offsetMin = min; boardArea.offsetMax = max;
            Canvas.ForceUpdateCanvases();
        }
        Vector2 size = board.sizeDelta;
        if (size.x > 0f && size.y > 0f)
        {
            float s = FitScale(boardArea.rect.width, boardArea.rect.height, size.x, size.y, maximumBoardScale);
            board.localScale = new Vector3(s, s, 1f);
        }
        Vector2 buttonSize = victoryButtons.sizeDelta;
        float width = Mathf.Max(1f, boardArea.rect.width);
        if (!Mathf.Approximately(buttonSize.x, width))
        {
            buttonSize.x = width; victoryButtons.sizeDelta = buttonSize;
        }
    }

    public static float FitScale(float width, float height, float boardWidth, float boardHeight, float maximum)
    {
        if (boardWidth <= 0f || boardHeight <= 0f) return 1f;
        return Mathf.Min(Mathf.Max(.1f, maximum), Mathf.Min(Mathf.Max(1f, width) / boardWidth, Mathf.Max(1f, height) / boardHeight));
    }

    private void RestoreHeader()
    {
        rowLayout.childAlignment = originalAlignment;
        topButtons.anchorMin = rowAnchorMin; topButtons.anchorMax = rowAnchorMax;
        topButtons.anchoredPosition = rowPosition; topButtons.localScale = rowScale;
        var tr = title.rectTransform;
        tr.anchorMin = titleAnchorMin; tr.anchorMax = titleAnchorMax;
        tr.anchoredPosition = titlePosition; tr.sizeDelta = titleSize; tr.localScale = titleScale;
        streak.fontSize = streakFontSize; streak.resizeTextForBestFit = streakBestFit;
        streak.resizeTextMinSize = streakMinSize; streak.resizeTextMaxSize = streakMaxSize;
    }
}
