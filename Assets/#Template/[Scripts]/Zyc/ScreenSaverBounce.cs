using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(RectTransform))]
public class ScreenSaverBounce : MonoBehaviour
{
    [Header("移动速度（Canvas 单位/秒）")]
    public Vector2 initialVelocity = new Vector2(300f, 200f);

    [Header("边界")]
    public RectTransform bounds;

    [Header("初始化")]
    public bool randomizeDirection = true;
    public bool randomizeStartPosition = true;

    [Header("事件")]
    public UnityEvent onBounce;
    public UnityEvent onCornerHit;

    [Header("运行开关")]
    public bool isRunning = true;

    RectTransform rt;
    Vector2 velocity;
    bool hasPlaced;   // 是否成功完成过一次随机摆放

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        EnsureBounds();
    }

    void OnEnable()
    {
        // 每次启用都重新随机方向和位置
        RandomizeVelocity();
        hasPlaced = false;
    }

    void Start()
    {
        if (randomizeStartPosition && !hasPlaced)
            PlaceRandomly();
    }

    void Update()
    {
        // 如果 OnEnable 时 Rect 尺寸还没算好（比如 Image 还没有尺寸），这里补一次随机
        if (randomizeStartPosition && !hasPlaced && bounds != null
            && bounds.rect.width > 0f && bounds.rect.height > 0f)
        {
            PlaceRandomly();
        }

        if (!isRunning || bounds == null) return;

        Rect b = bounds.rect;
        float halfW = b.width * 0.5f;
        float halfH = b.height * 0.5f;

        Vector2 size = Vector2.Scale(rt.rect.size, rt.localScale);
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

    /// <summary>外部调用：立即回到一个新的随机位置并重新随机方向。</summary>
    public void Restart()
    {
        RandomizeVelocity();
        hasPlaced = false;
        PlaceRandomly();
        isRunning = true;
    }

    /// <summary>只重新随机位置，不改变方向。</summary>
    public void RandomizePosition()
    {
        hasPlaced = false;
        PlaceRandomly();
    }

    void EnsureBounds()
    {
        if (bounds != null) return;

        bounds = transform.parent as RectTransform;
        if (bounds == null)
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null) bounds = canvas.GetComponent<RectTransform>();
        }
    }

    void RandomizeVelocity()
    {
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

    void PlaceRandomly()
    {
        if (bounds == null) return;
        if (bounds.rect.width <= 0f || bounds.rect.height <= 0f) return;

        float halfW = bounds.rect.width * 0.5f;
        float halfH = bounds.rect.height * 0.5f;

        Vector2 size = Vector2.Scale(rt.rect.size, rt.localScale);
        float limitX = Mathf.Max(0f, halfW - size.x * 0.5f);
        float limitY = Mathf.Max(0f, halfH - size.y * 0.5f);

        rt.anchoredPosition = new Vector2(
            Random.Range(-limitX, limitX),
            Random.Range(-limitY, limitY));

        hasPlaced = true;
    }
}