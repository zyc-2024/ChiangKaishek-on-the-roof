using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class AudioSyncController : MonoBehaviour
{
    public static AudioSyncController Instance { get; private set; }

    [Header("UI 引用")]
    [SerializeField] private Slider syncSlider;
    [SerializeField] private InputField syncInputField;

    [Header("范围（单位：毫秒 ms）")]
    [SerializeField] private int minOffsetMs = -500;
    [SerializeField] private int maxOffsetMs = 500;
    [SerializeField] private int stepMs = 1;
    [SerializeField] private int defaultOffsetMs = 0;

    [Header("存档 Key")]
    [SerializeField] private string prefsKey = "AudioVideoSyncOffsetMs";

    /// <summary>当前音画同步偏移（毫秒）。具体正负含义由你项目里应用偏移的逻辑决定。</summary>
    public static float OffsetMs { get; private set; }

    /// <summary>秒单位，方便直接应用到 AudioSource / DSP 时间。</summary>
    public static float OffsetSeconds => OffsetMs / 1000f;

    /// <summary>偏移变化时触发，参数为毫秒值。</summary>
    public static event Action<float> OnOffsetChanged;

    private bool isUpdatingUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // 提前读档，保证其他脚本在 Start 中能拿到正确值
        int saved = PlayerPrefs.GetInt(prefsKey, defaultOffsetMs);
        saved = ClampAndSnap(saved);
        OffsetMs = saved;
    }

    private void OnEnable()
    {
        if (syncSlider != null)
        {
            syncSlider.minValue = minOffsetMs;
            syncSlider.maxValue = maxOffsetMs;
            syncSlider.wholeNumbers = true;
            syncSlider.onValueChanged.AddListener(HandleSliderChanged);
        }

        if (syncInputField != null)
        {
            syncInputField.contentType = InputField.ContentType.IntegerNumber;
            syncInputField.onEndEdit.AddListener(HandleInputEndEdit);
        }
    }

    private void OnDisable()
    {
        if (syncSlider != null)
            syncSlider.onValueChanged.RemoveListener(HandleSliderChanged);

        if (syncInputField != null)
            syncInputField.onEndEdit.RemoveListener(HandleInputEndEdit);
    }

    private void Start()
    {
        ApplyOffset((int)OffsetMs, save: false, notify: false, updateSlider: true, updateInput: true);
    }

    private void HandleSliderChanged(float value)
    {
        if (isUpdatingUI) return;

        int v = ClampAndSnap(Mathf.RoundToInt(value));
        ApplyOffset(v, save: true, notify: true, updateSlider: true, updateInput: true);
    }

    private void HandleInputEndEdit(string text)
    {
        if (isUpdatingUI) return;

        if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
        {
            int v = ClampAndSnap(parsed);
            ApplyOffset(v, save: true, notify: true, updateSlider: true, updateInput: true);
        }
        else
        {
            // 输入非法，恢复当前值
            UpdateUI((int)OffsetMs);
        }
    }

    private void ApplyOffset(int valueMs, bool save, bool notify, bool updateSlider, bool updateInput)
    {
        valueMs = ClampAndSnap(valueMs);
        OffsetMs = valueMs;

        if (save)
        {
            PlayerPrefs.SetInt(prefsKey, valueMs);
            PlayerPrefs.Save();
        }

        if (updateSlider || updateInput)
            UpdateUI(valueMs);

        if (notify)
            OnOffsetChanged?.Invoke(valueMs);
    }

    private void UpdateUI(int valueMs)
    {
        isUpdatingUI = true;

        if (syncSlider != null)
            syncSlider.SetValueWithoutNotify(valueMs);

        if (syncInputField != null)
            syncInputField.SetTextWithoutNotify(valueMs.ToString(CultureInfo.InvariantCulture));

        isUpdatingUI = false;
    }

    private int ClampAndSnap(int valueMs)
    {
        valueMs = Mathf.Clamp(valueMs, minOffsetMs, maxOffsetMs);

        if (stepMs > 1)
            valueMs = Mathf.RoundToInt((float)valueMs / stepMs) * stepMs;

        return valueMs;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}