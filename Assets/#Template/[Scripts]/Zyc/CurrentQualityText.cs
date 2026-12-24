using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Text))]
public class CurrentQualityText : MonoBehaviour
{
    [Header("显示文本组件（留空自动获取）")]
    [SerializeField] private Text targetText;

    [Header("前后缀（例如 “画质等级: ”；不需要前缀就留空）")]
    [SerializeField] private string prefix = "（画质等级: ";
    [SerializeField] private string suffix = "）";

    [Header("自定义画质名称（按 QualitySettings 0→N 顺序）")]
    [SerializeField] private bool useCustomNames = true;
    [SerializeField] private string[] qualityNames = new string[]
    {
        "低",
        "中",
        "高",
        "极高"
    };

    [Header("是否在游戏过程中自动监听画质变化")]
    [SerializeField] private bool autoRefresh = true;

    private int lastLevel = -1;

    private void Awake()
    {
        if (targetText == null)
            targetText = GetComponent<Text>();
    }

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        if (!autoRefresh) return;

        int current = QualitySettings.GetQualityLevel();
        if (current != lastLevel)
            Refresh();
    }

    /// <summary>强制刷新显示；外部调用 QualitySettings.SetQualityLevel 后也可手动调用</summary>
    public void Refresh()
    {
        if (targetText == null) return;

        int level = QualitySettings.GetQualityLevel();
        lastLevel = level;

        string name = GetQualityName(level);
        targetText.text = string.IsNullOrEmpty(prefix) ? name : $"{prefix}{name}{suffix}";
    }

    private string GetQualityName(int level)
    {
        // 优先使用脚本里配置的“低/中/高/极高”
        if (useCustomNames && qualityNames != null && level >= 0 && level < qualityNames.Length)
            return qualityNames[level];

        // 回退到 Unity Project Settings > Quality 里配置的名称
        string[] unityNames = QualitySettings.names;
        if (unityNames != null && level >= 0 && level < unityNames.Length)
            return unityNames[level];

        return level.ToString();
    }
}