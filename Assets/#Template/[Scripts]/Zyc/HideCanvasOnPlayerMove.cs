using UnityEngine;

public class HideCanvasOnPlayerMove : MonoBehaviour
{
    [Header("要隐藏的 Canvas（留空则自动取当前物体/父级）")]
    public Canvas targetCanvas;

    [Header("玩家坐标 x+y+z 大于该值时隐藏")]
    public float threshold = 0.3f;

    [Header("隐藏方式：true=禁用 Canvas 组件（推荐，可恢复）；false=SetActive(false)")]
    public bool disableCanvasComponentOnly = true;

    [Header("隐藏后是否允许玩家回到原点时重新显示")]
    public bool allowShowAgain = false;

    [Header("输出调试日志")]
    public bool enableLog = false;

    private Transform player;
    private bool hasHidden;

    void Awake()
    {
        if (targetCanvas == null)
            targetCanvas = GetComponent<Canvas>();
        if (targetCanvas == null)
            targetCanvas = GetComponentInParent<Canvas>();
    }

    void Update()
    {
        if (hasHidden && !allowShowAgain) return;

        if (player == null)
        {
            // 按你要求：Tag=Player, Layer=Player, Name=Player
            GameObject go = GameObject.FindWithTag("Player");
            if (go == null) go = GameObject.Find("Player");

            if (go != null)
            {
                // Layer 校验（可选，避免误找同名物体）
                int playerLayer = LayerMask.NameToLayer("Player");
                if (playerLayer == -1 || go.layer == playerLayer)
                {
                    player = go.transform;
                    if (enableLog) Debug.Log($"[HideCanvas] 找到玩家: {go.name}, layer={LayerMask.LayerToName(go.layer)}, pos={go.transform.position}");
                }
            }

            if (player == null) return; // 玩家可能还没生成，下一帧继续找
        }

        Vector3 pos = player.position;
        float sum = pos.x + pos.y + pos.z;

        if (sum > threshold && !hasHidden)
        {
            hasHidden = true;
            HideCanvas();
            if (enableLog) Debug.Log($"[HideCanvas] 玩家坐标和={sum:F3} > {threshold}，隐藏 Canvas");
        }
        else if (allowShowAgain && sum <= threshold && hasHidden)
        {
            hasHidden = false;
            ShowCanvas();
            if (enableLog) Debug.Log($"[HideCanvas] 玩家坐标和={sum:F3} <= {threshold}，重新显示 Canvas");
        }
    }

    void HideCanvas()
    {
        if (targetCanvas == null) return;

        if (disableCanvasComponentOnly)
        {
            targetCanvas.enabled = false; // 保留 GameObject，停止渲染和射线，Update 仍可继续
        }
        else
        {
            targetCanvas.gameObject.SetActive(false); // 隐藏并停用整个物体，Update 会停止
        }
    }

    void ShowCanvas()
    {
        if (targetCanvas == null) return;

        if (disableCanvasComponentOnly)
            targetCanvas.enabled = true;
        else
            targetCanvas.gameObject.SetActive(true);
    }
}