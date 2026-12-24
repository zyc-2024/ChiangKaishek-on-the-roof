using UnityEngine;

/// <summary>
/// 以 Player 当前位置为极坐标原点，随机选一个目标点（θ、r 区间内），
/// 然后平滑移动到该世界坐标点。到达后再选下一个。
/// Y 保持不变，只在 XZ 平面移动。
/// 角度 0 指向 +X，角度增大方向为 +X → +Z（绕 Y 轴逆时针，俯视）。
/// </summary>
[DisallowMultipleComponent]
public class PolarRandomMoverFacingPlayer : MonoBehaviour
{
    [Header("极坐标原点")]
    [Tooltip("极坐标原点默认跟随 Player。若 Player 为空则用 center。")]
    [SerializeField] private Transform player;
    [Tooltip("Player 为空时的备用原点；都为空则用世界原点")]
    [SerializeField] private Transform center;
    [SerializeField] private Transform faceTo;
    [SerializeField] private Vector3 centerOffset = Vector3.zero;

    [Header("角度区间（度）")]
    [SerializeField] private float thetaMin = 0f;
    [SerializeField] private float thetaMax = 360f;

    [Header("半径区间（米）")]
    [SerializeField] private float radiusMin = 5f;
    [SerializeField] private float radiusMax = 15f;

    [Header("运动平滑")]
    [Tooltip("到达目标的大致时间（秒）。越大越慢越柔")]
    [SerializeField] private float smoothTime = 0.6f;
    [Tooltip("速度上限（米/秒），Infinity 表示不限制")]
    [SerializeField] private float maxSpeed = Mathf.Infinity;
    [Tooltip("到达判定距离（XZ 平面）")]
    [SerializeField] private float reachThreshold = 0.05f;
    [Tooltip("到达后停留多久再选下一个目标（秒）")]
    [SerializeField] private float dwellTime = 0f;

    [Header("朝向 Player")]
    [SerializeField] private bool facePlayer = true;
    [Tooltip("模型正面相对 Unity +Z 的修正角。\n" +
             "默认 180 可复现：Player(0,0,0)、物体(1,0,0) 时 rotation.y = 90。\n" +
             "如果模型正面是 +Z，改为 0。")]
    [SerializeField] private float yawOffset = 180f;
    [Tooltip("旋转平滑时间，越小越快")]
    [SerializeField] private float rotationSmoothTime = 0.15f;
    [Tooltip("旋转最大速度，Infinity 表示不限制")]
    [SerializeField] private float rotationMaxSpeed = Mathf.Infinity;

    // 锁定后的目标世界坐标
    private Vector3 targetPosition;
    private bool hasTarget;

    // 位置平滑速度
    private Vector3 velocity;

    // 朝向平滑
    private float currentYaw;
    private float yawVelocity;

    private float dwellTimer;

    private Vector3 Origin
    {
        get
        {
            if (player != null) return player.position + centerOffset;
            if (center != null) return center.position + centerOffset;
            return centerOffset;
        }
    }

    private void Start()
    {
        currentYaw = transform.eulerAngles.y;
        PickNewTarget();
    }

    private void PickNewTarget()
    {
        // 在选目标这一刻采样原点，之后目标点就固定了
        Vector3 origin = Origin;

        float theta = Random.Range(thetaMin, thetaMax) * Mathf.Deg2Rad;
        float r = Random.Range(radiusMin, radiusMax);

        targetPosition = new Vector3(
            origin.x + r * Mathf.Cos(theta),
            transform.position.y,          // Y 保持不变
            origin.z + r * Mathf.Sin(theta)
        );

        velocity = Vector3.zero;           // 新目标，重置平滑速度
        dwellTimer = dwellTime;
        hasTarget = true;
    }

    private void LateUpdate()
    {
        if (!hasTarget)
            return;

        // 1. 平滑移动到锁定的目标点
        if (Vector3.Distance(transform.position, targetPosition) <= reachThreshold)
        {
            transform.position = targetPosition;
            velocity = Vector3.zero;

            if (dwellTimer > 0f)
                dwellTimer -= Time.deltaTime;
            else
                PickNewTarget();
        }
        else
        {
            transform.position = Vector3.SmoothDamp(
                transform.position, targetPosition, ref velocity,
                smoothTime, maxSpeed, Time.deltaTime);
        }

        // 2. 朝向 Player，只改 Y 轴
        if (facePlayer && player != null)
        {
            Vector3 dir = faceTo.position - transform.position;
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.0001f)
            {
                float targetYaw =
                    Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg + yawOffset;

                currentYaw = Mathf.SmoothDampAngle(
                    currentYaw, targetYaw, ref yawVelocity,
                    rotationSmoothTime, rotationMaxSpeed, Time.deltaTime);

                Vector3 euler = transform.eulerAngles;
                euler.y = currentYaw;
                transform.eulerAngles = euler;
            }
        }
    }

    /// <summary>运行时修改角度/半径区间</summary>
    public void SetRange(float thetaMin, float thetaMax,
        float radiusMin, float radiusMax)
    {
        this.thetaMin = thetaMin;
        this.thetaMax = thetaMax;
        this.radiusMin = radiusMin;
        this.radiusMax = radiusMax;
    }

    /// <summary>运行时重新选一个目标</summary>
    public void Reroll() => PickNewTarget();

    /// <summary>运行时切换 Player</summary>
    public void SetPlayer(Transform newPlayer)
    {
        player = newPlayer;
        yawVelocity = 0f;
        PickNewTarget();
    }
}