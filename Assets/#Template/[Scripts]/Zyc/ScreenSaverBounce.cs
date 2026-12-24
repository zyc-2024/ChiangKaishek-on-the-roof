using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 让 UI 元素在指定 RectTransform 边界内做匀速移动并反弹（DVD 屏保效果）。
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class ScreenSaverBounce : MonoBehaviour
{
    // 这很扎啤
    [Header("移动速度（Canvas 单位/秒）")]
    [Tooltip("初始速度向量。若勾选 randomizeDirection，只取它的模长作为速度大小。")]
    public Vector2 initialVelocity = new Vector2(300f, 200f);

    [Header("边界")]
    [Tooltip("留空则自动使用父 RectTransform；父为空则使用 Canvas 的 RectTransform。")]
    public RectTransform bounds;

    [Header("初始化")]
    public bool randomizeDirection = true;
    public bool randomizeStartPosition = true;

    [Header("事件")]
    [Tooltip("每撞到一次边（X 或 Y 反弹）时触发")]
    public UnityEvent onBounce;
    [Tooltip("同时撞到 X 和 Y 边（角落）时触发")]
    public UnityEvent onCornerHit;

    [Header("运行开关")]
    public bool isRunning = true;

    RectTransform rt;
    Vector2 velocity;

    void Awake()
    {
        rt = GetComponent<RectTransform>();

        // 统一锚点，让 anchoredPosition 直接表示相对父 Rect 中心的偏移
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);

        if (randomizeDirection)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = initialVelocity.magnitude;
            velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
        }
        else
        {
            velocity = initialVelocity;
        }
    }

    void Start()
    {
        if (bounds == null)
        {
            bounds = transform.parent as RectTransform;
            if (bounds == null)
            {
                var canvas = GetComponentInParent<Canvas>();
                if (canvas != null) bounds = canvas.GetComponent<RectTransform>();
            }
        }

        if (randomizeStartPosition && bounds != null)
            PlaceRandomly();
    }

    void Update()
    {
        if (!isRunning || bounds == null) return;

        Rect b = bounds.rect;
        float halfW = b.width * 0.5f;
        float halfH = b.height * 0.5f;

        // 元素视觉尺寸（考虑自身缩放）
        Vector2 size = Vector2.Scale(rt.rect.size, rt.localScale);

        // 元素中心相对父中心可达的最大偏移
        float limitX = Mathf.Max(0f, halfW - size.x * 0.5f);
        float limitY = Mathf.Max(0f, halfH - size.y * 0.5f);

        Vector2 pos = rt.anchoredPosition;
        pos += velocity * Time.deltaTime;

        bool bouncedX = false;
        bool bouncedY = false;

        if (pos.x < -limitX)
        {
            pos.x = -limitX;
            velocity.x = Mathf.Abs(velocity.x);
            bouncedX = true;
        }
        else if (pos.x > limitX)
        {
            pos.x = limitX;
            velocity.x = -Mathf.Abs(velocity.x);
            bouncedX = true;
        }

        if (pos.y < -limitY)
        {
            pos.y = -limitY;
            velocity.y = Mathf.Abs(velocity.y);
            bouncedY = true;
        }
        else if (pos.y > limitY)
        {
            pos.y = limitY;
            velocity.y = -Mathf.Abs(velocity.y);
            bouncedY = true;
        }

        rt.anchoredPosition = pos;

        if (bouncedX && bouncedY)
            onCornerHit?.Invoke();
        else if (bouncedX || bouncedY)
            onBounce?.Invoke();
    }

    void PlaceRandomly()
    {
        Rect b = bounds.rect;
        float halfW = b.width * 0.5f;
        float halfH = b.height * 0.5f;

        Vector2 size = Vector2.Scale(rt.rect.size, rt.localScale);
        float limitX = Mathf.Max(0f, halfW - size.x * 0.5f);
        float limitY = Mathf.Max(0f, halfH - size.y * 0.5f);

        rt.anchoredPosition = new Vector2(
            Random.Range(-limitX, limitX),
            Random.Range(-limitY, limitY));
    }
}