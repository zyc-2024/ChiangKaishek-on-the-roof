using UnityEngine;
using UnityEngine.UI;

public class SubtitleTriggerSpawner : MonoBehaviour
{
    [Header("引用（与 SubtitleTrigger 保持一致）")]
    public Text subtitleText;                 // 场景中的 Legacy Text
    public TextAsset subtitleFile;            // Assets/subtitles.txt

    [Header("生成设置")]
    [Tooltip("生成位置参考点；留空则使用本物体")]
    public Transform spawnPoint;
    [Tooltip("相对 spawnPoint 的偏移（沿其本地前方/上方）")]
    public Vector3 spawnOffset = new Vector3(0, 0, 2);
    [Tooltip("触发器碰撞体尺寸")]
    public Vector3 colliderSize = new Vector3(2, 2, 2);
    [Tooltip("触发生成的按键")]
    public KeyCode spawnKey = KeyCode.S;

    [Header("行为")]
    [Tooltip("序号超过字幕行数时，是否从头循环")]
    public bool loopIndex = true;

    private int nextIndex = 0;
    private int lineCount = 0;

    void Start()
    {
        if (subtitleFile != null)
        {
            lineCount = subtitleFile.text.Split(
                new string[] { "\r\n", "\n", "\r" },
                System.StringSplitOptions.RemoveEmptyEntries
            ).Length;
        }

        Debug.Log($"[Spawner] 字幕行数：{lineCount}，按 [{spawnKey}] 生成触发器");
    }

    void Update()
    {
        if (GetSpawnKeyDown())
        {
            SpawnSubtitleTrigger();
        }
    }

    // 兼容旧 Input Manager / 新 Input System
    private bool GetSpawnKeyDown()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null) return false;
        // 目前只映射 S；若要映射别的键，可自行扩展
        return spawnKey == KeyCode.S && kb.sKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(spawnKey);
#endif
    }

    private void SpawnSubtitleTrigger()
    {
        if (subtitleText == null || subtitleFile == null)
        {
            Debug.LogError("[Spawner] 未指定 subtitleText 或 subtitleFile");
            return;
        }

        if (lineCount <= 0)
        {
            Debug.LogWarning("[Spawner] 字幕文件为空，无法生成");
            return;
        }

        // 计算本次要显示的序号
        int index = nextIndex;
        if (index >= lineCount)
        {
            if (loopIndex)
            {
                index = index % lineCount;
            }
            else
            {
                Debug.LogWarning("[Spawner] 序号已用完，停止生成");
                return;
            }
        }

        // 计算世界坐标
        Transform origin = spawnPoint != null ? spawnPoint : transform;
        Vector3 pos = origin.position + origin.TransformDirection(spawnOffset);

        // 1) 先创建并禁用，防止 Awake 在赋值前执行
        GameObject go = new GameObject($"SubtitleTrigger_{index}");
        go.transform.position = pos;
        go.transform.rotation = origin.rotation;
        go.SetActive(false);

        // 2) 添加碰撞体
        BoxCollider col = go.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = colliderSize;

        // 3) 挂脚本并填字段
        SubtitleTrigger st = go.AddComponent<SubtitleTrigger>();
        st.subtitleText = subtitleText;
        st.subtitleFile = subtitleFile;
        st.showNextOnTrigger = false;   // 固定行模式
        st.fixedLineIndex = index;      // 正确序号

        // 4) 激活 → 此时 Awake 执行，字段已就绪
        go.SetActive(true);

        Debug.Log($"[Spawner] 已生成 SubtitleTrigger_{index}（固定显示第 {index} 行），位置 {pos}");

        // 序号推进
        nextIndex++;
        if (nextIndex >= lineCount && loopIndex)
        {
            nextIndex = 0;
        }
    }
}