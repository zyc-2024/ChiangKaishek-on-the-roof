using UnityEngine;
using UnityEngine.UI;

public class SubtitleTrigger : MonoBehaviour
{
    [Header("UI 引用")]
    [Tooltip("拖入场景中 Legacy Text 组件的引用")]
    public Text subtitleText;           // 旧版 UI.Text

    [Header("字幕文件")]
    [Tooltip("拖入 Assets/subtitles.txt")]
    public TextAsset subtitleFile;      // 字幕文本资源

    [Header("触发设置")]
    [Tooltip("勾选后，每次触发自动显示下一条；取消则显示下方指定的固定行")]
    public bool showNextOnTrigger = true;

    [Tooltip("当 showNextOnTrigger 取消时，固定显示的行号（从 0 开始）")]
    public int fixedLineIndex = 0;

    private string[] subtitleLines;     // 存放每一行字幕
    private int currentIndex = 0;       // 当前下一条的索引

    void Awake()
    {
        if (subtitleFile == null)
        {
            Debug.LogError("SubtitleTrigger: 未指定 subtitleFile，请在 Inspector 中拖入 subtitles.txt");
            return;
        }

        if (subtitleText == null)
        {
            Debug.LogError("SubtitleTrigger: 未指定 subtitleText，请在 Inspector 中拖入 UI Text 组件");
            return;
        }

        // 按换行符分割，同时兼容 Windows(\r\n) 和 Unix(\n)，并移除空行
        subtitleLines = subtitleFile.text.Split(
            new string[] { "\r\n", "\n", "\r" },
            System.StringSplitOptions.RemoveEmptyEntries
        );

        if (subtitleLines.Length == 0)
        {
            Debug.LogWarning("SubtitleTrigger: 字幕文件为空或分割后没有有效行");
            return;
        }

        // 初始化当前索引（如果选择固定行模式，直接锁定到 fixedLineIndex）
        if (!showNextOnTrigger)
        {
            currentIndex = Mathf.Clamp(fixedLineIndex, 0, subtitleLines.Length - 1);
        }
        else
        {
            currentIndex = 0;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // 只响应玩家触发，避免被其他物体意外触发
        if (!other.CompareTag("Player")) return;

        if (subtitleLines == null || subtitleLines.Length == 0) return;

        // 显示当前行
        subtitleText.text = subtitleLines[currentIndex];

        // 如果是“逐条推进”模式，索引前进（到达末尾后循环回 0）
        if (showNextOnTrigger)
        {
            currentIndex = (currentIndex + 1) % subtitleLines.Length;
        }
    }
}