using UnityEngine;
using UnityEngine.UI;

namespace DancingLineFanmade.Level
{
    [DisallowMultipleComponent]
    public class PlayerProgressText : MonoBehaviour
    {
        [Header("目标文本")]
        [Tooltip("显示游玩百分比的 UI Text，可拖到场景/Canvas 中的 Text 对象")]
        [SerializeField] private Text targetText;

        [Header("显示格式")]
        [Tooltip("{0} 会被替换为进度数值，例如 {0:F1}% 显示一位小数")]
        [SerializeField] private string format = "{0:F1}%";
        [Tooltip("是否把进度限制在 0~100 之间")]
        [SerializeField] private bool clampTo100 = true;

        private Player player;

        private void Awake()
        {
            // 脚本挂在 Player 上，优先从自身获取
            player = GetComponent<Player>();
            if (player == null)
                player = Player.Instance;

            // 未手动指定时，尝试在子物体中找 Text
            if (targetText == null)
                targetText = GetComponentInChildren<Text>();
        }

        private void LateUpdate()
        {
            if (player == null || targetText == null)
                return;

            float progress = player.SoundTrackProgress;
            if (clampTo100)
                progress = Mathf.Clamp(progress, 0f, 100f);

            string text = string.Format(format, progress);
            if (targetText.text != text)
                targetText.text = text;
        }
    }
}