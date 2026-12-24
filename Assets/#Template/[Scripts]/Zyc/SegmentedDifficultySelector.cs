using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SegmentedDifficultySelector : MonoBehaviour
{
    [System.Serializable]
    public class DifficultyConfig
    {
        public string displayName = "难度";
        public GameObject[] objectsToShow;
    }

    [Header("四个难度按钮（按 1→4 顺序）")]
    public Button[] difficultyButtons;

    [Header("选中指示器（包裹选中项的矩形 SelBox）")]
    public RectTransform indicator;

    [Header("指示器四周比按钮大出的像素")]
    public float indicatorPadding = 8f;

    [Header("滑块/颜色动画时长")]
    public float moveDuration = 0.15f;

    [Header("各难度对应的显示物体")]
    public DifficultyConfig[] difficulties;

    [Header("1~4 对应的颜色")]
    public Color[] difficultyColors = new Color[]
    {
        new Color32(0x51, 0xAF, 0x44, 255), // 1 #51AF44
        new Color32(0x31, 0x73, 0xB3, 255), // 2 #3173B3
        new Color32(0xBE, 0x2D, 0x23, 255), // 3 #BE2D23
        new Color32(0x3A, 0x36, 0x37, 255), // 4 #3A3637
    };

    [Header("选中项文字颜色")]
    public Color selectedTextColor = Color.white;

    [Header("是否同时改变按钮自身背景色（默认只改 SelBox）")]
    public bool colorButtonBackground = false;

    private Image indicatorImage;
    private Image[] buttonImages;

    // 每个按钮下可能有 1 个或多个 Text（比如两行文字）
    private Text[][] buttonTexts;
    private Color[][] defaultTextColors;

    private const string DifficultyKey = "SelectedDifficulty";
    private int currentDifficulty;
    private Coroutine moveRoutine;

    void Start()
    {
        EnsureColorDefaults();

        if (indicator != null)
            indicatorImage = indicator.GetComponent<Image>();

        int count = difficultyButtons.Length;
        buttonImages = new Image[count];
        buttonTexts = new Text[count][];
        defaultTextColors = new Color[count][];

        for (int i = 0; i < count; i++)
        {
            Button btn = difficultyButtons[i];
            if (btn == null) continue;

            buttonImages[i] = btn.GetComponent<Image>();

            // 收集该按钮下全部 Text（包括两行文字，包括未激活的）
            Text[] texts = btn.GetComponentsInChildren<Text>(true);
            buttonTexts[i] = texts;
            defaultTextColors[i] = new Color[texts.Length];

            for (int j = 0; j < texts.Length; j++)
            {
                defaultTextColors[i][j] = texts[j].color;
            }

            int idx = i;
            btn.onClick.AddListener(() => Select(idx, true));
        }

        // 同步指示器锚点与第一个按钮一致
        if (indicator != null && count > 0 && difficultyButtons[0] != null)
        {
            RectTransform btn0 = difficultyButtons[0].GetComponent<RectTransform>();
            indicator.anchorMin = btn0.anchorMin;
            indicator.anchorMax = btn0.anchorMax;
            indicator.pivot    = btn0.pivot;
        }

        int saved = PlayerPrefs.GetInt(DifficultyKey, 0);
        saved = Mathf.Clamp(saved, 0, Mathf.Max(0, count - 1));

        Canvas.ForceUpdateCanvases();
        Select(saved, false);
    }

    void EnsureColorDefaults()
    {
        Color[] fallback = new Color[]
        {
            new Color32(0x51, 0xAF, 0x44, 255),
            new Color32(0x31, 0x73, 0xB3, 255),
            new Color32(0xBE, 0x2D, 0x23, 255),
            new Color32(0x3A, 0x36, 0x37, 255),
        };

        if (difficultyColors == null || difficultyColors.Length < 4)
        {
            difficultyColors = fallback;
            return;
        }

        bool allTransparent = true;
        for (int i = 0; i < 4; i++)
        {
            if (difficultyColors[i].a > 0.01f) { allTransparent = false; break; }
        }
        if (allTransparent) difficultyColors = fallback;
    }

    Color GetColorForIndex(int index)
    {
        if (difficultyColors != null && index >= 0 && index < difficultyColors.Length)
            return difficultyColors[index];
        return Color.white;
    }

    public void Select(int index, bool save)
    {
        if (index < 0 || index >= difficultyButtons.Length) return;
        currentDifficulty = index;

        ApplyObjects(index);
        ApplyColorAndText(index);
        MoveIndicator(index, save);

        if (save)
        {
            PlayerPrefs.SetInt(DifficultyKey, index);
            PlayerPrefs.Save();
        }
    }

    void ApplyObjects(int index)
    {
        if (difficulties == null) return;
        for (int i = 0; i < difficulties.Length; i++)
        {
            bool active = (i == index);
            var arr = difficulties[i].objectsToShow;
            if (arr == null) continue;
            foreach (var go in arr)
                if (go != null) go.SetActive(active);
        }
    }

    void ApplyColorAndText(int selectedIndex)
    {
        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            bool isSelected = (i == selectedIndex);

            // 该按钮下的所有 Text（两行文字）统一处理
            Text[] texts = buttonTexts != null && i < buttonTexts.Length ? buttonTexts[i] : null;
            Color[] defaults = defaultTextColors != null && i < defaultTextColors.Length ? defaultTextColors[i] : null;

            if (texts != null)
            {
                for (int j = 0; j < texts.Length; j++)
                {
                    if (texts[j] == null) continue;
                    Color c = isSelected
                        ? selectedTextColor
                        : (defaults != null && j < defaults.Length ? defaults[j] : texts[j].color);
                    texts[j].color = c;
                }
            }

            // 可选：改按钮自身背景色
            if (colorButtonBackground && buttonImages[i] != null)
            {
                Color c = isSelected ? GetColorForIndex(i) : Color.white;
                c.a = buttonImages[i].color.a;
                buttonImages[i].color = c;
            }
        }
    }

    void MoveIndicator(int index, bool animate)
    {
        if (indicator == null) return;

        RectTransform btnRect = difficultyButtons[index].GetComponent<RectTransform>();
        Vector2 targetSize = btnRect.rect.size + Vector2.one * (indicatorPadding * 2f);
        Vector2 targetPos  = btnRect.anchoredPosition;
        Color targetColor  = GetColorForIndex(index);

        if (moveRoutine != null) StopCoroutine(moveRoutine);

        if (animate)
        {
            moveRoutine = StartCoroutine(MoveIndicatorRoutine(targetPos, targetSize, targetColor));
        }
        else
        {
            indicator.anchoredPosition = targetPos;
            indicator.sizeDelta        = targetSize;
            if (indicatorImage != null)
                indicatorImage.color = targetColor;
        }
    }

    IEnumerator MoveIndicatorRoutine(Vector2 targetPos, Vector2 targetSize, Color targetColor)
    {
        Vector2 startPos   = indicator.anchoredPosition;
        Vector2 startSize  = indicator.sizeDelta;
        Color   startColor = indicatorImage != null ? indicatorImage.color : targetColor;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(moveDuration, 0.0001f);
            float e = Mathf.SmoothStep(0f, 1f, t);

            indicator.anchoredPosition = Vector2.Lerp(startPos, targetPos, e);
            indicator.sizeDelta        = Vector2.Lerp(startSize, targetSize, e);

            if (indicatorImage != null)
                indicatorImage.color = Color.Lerp(startColor, targetColor, e);

            yield return null;
        }

        indicator.anchoredPosition = targetPos;
        indicator.sizeDelta        = targetSize;
        if (indicatorImage != null)
            indicatorImage.color = targetColor;
    }
}