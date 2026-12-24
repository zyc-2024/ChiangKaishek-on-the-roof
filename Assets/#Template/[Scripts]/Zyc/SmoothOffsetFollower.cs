using UnityEngine;

/// <summary>
/// 让物体平滑地跟随目标，保持偏移量 (X+30, Y不变, Z+30)。
/// 使用 SmoothDamp，速度会平滑地加速/减速，而不是线性跳变。
/// </summary>
[DisallowMultipleComponent]
public class SmoothOffsetFollower : MonoBehaviour
{
    [Header("目标")]
    [Tooltip("被跟随的目标元素")]
    [SerializeField] private Transform target;

    [Header("偏移")]
    [Tooltip("相对目标的偏移，默认 X+30, Z+30")]
    [SerializeField] private Vector3 offset = new Vector3(30f, 0f, 30f);
    [Tooltip("是否保持自身的 Y 不变（只跟随 X/Z）")]
    [SerializeField] private bool keepOwnY = true;

    [Header("平滑")]
    [Tooltip("到达目标的大致时间（秒）。越小越快，越大越慢越柔")]
    [SerializeField] private float smoothTime = 0.5f;
    [Tooltip("最大速度限制，Infinity 表示不限制")]
    [SerializeField] private float maxSpeed = Mathf.Infinity;
    [Tooltip("小于该距离时直接吸附到目标，避免无限逼近")]
    [SerializeField] private float snapDistance = 0.01f;

    private Vector3 velocity;

    private void LateUpdate()
    {
        if (target == null)
            return;

        // 目标位置 = 目标坐标 + 偏移
        Vector3 desired = target.position + offset;

        // 如果只跟随 X/Z，保留自身 Y
        if (keepOwnY)
            desired.y = transform.position.y;

        // 已经足够近，直接吸附并清零速度，避免抖动
        if (Vector3.Distance(transform.position, desired) <= snapDistance)
        {
            transform.position = desired;
            velocity = Vector3.zero;
            return;
        }

        // SmoothDamp：内部维护 velocity，速度会平滑变化
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desired,
            ref velocity,
            smoothTime,
            maxSpeed,
            Time.deltaTime
        );
    }

    /// <summary>运行时切换目标</summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        velocity = Vector3.zero;
    }

    /// <summary>运行时修改偏移</summary>
    public void SetOffset(Vector3 newOffset)
    {
        offset = newOffset;
    }
}