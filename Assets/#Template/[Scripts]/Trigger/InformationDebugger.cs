using System.Collections.Generic;
using UnityEngine;

namespace DancingLineFanmade.Level
{
    [DisallowMultipleComponent]
    public class InformationDebugger : MonoBehaviour
    {
#if UNITY_EDITOR
        public enum DebugInformation
        {
            GameState,
            Progress,
            PlayerPosition,
            PlayerLocalPosition,
            PlayerRotation,
            PlayerLocalRotation,
            PlayerSpeed,
            BlockCount,
            HeartCheckpointCount,
            CrownCheckpointCount,
            Gravity,
            CameraFollowerOffset,
            CameraFollowerRotation,
            CameraFollowerScale,
            CameraPosition,
            CameraLocalPosition,
            CameraRotation,
            CameraLocalRotation,
            CameraFov,
            FogMode,
            FogStart,
            FogEnd,
            FogDensity,
            LightRotation,
            LightLocalRotation,
            LightIntensity,
            LightShadowStrength,
            AmbientLightingType,
            AmbientIntensity,
            QualityLevel
        }

        [SerializeField] private bool display = true;
        [SerializeField] private KeyCode key = KeyCode.D;
        [SerializeField] private int size = 25;
        [SerializeField] private float space = 5;
        [SerializeField] private Font font;
        [SerializeField] private Rect rect = new Rect(10, 10, 640, 30);

        [SerializeField]
        private List<DebugInformation> information = new()
        {
            DebugInformation.Progress,
            DebugInformation.GameState,
            DebugInformation.PlayerPosition,
            DebugInformation.PlayerRotation,
            DebugInformation.BlockCount,
            DebugInformation.CrownCheckpointCount,
            DebugInformation.HeartCheckpointCount,
            DebugInformation.CameraFollowerOffset,
            DebugInformation.CameraFollowerRotation,
            DebugInformation.CameraFollowerScale,
            DebugInformation.CameraFov,
            DebugInformation.QualityLevel
        };

        private Player player;
        private Camera sceneCamera;
        private Light sceneLight;
        private bool show;
        
        private readonly string[] qualityNames = new string[]
        {
            "低",
            "中",
            "高",
            "极高"
        };

        private void Start()
        {
            player = Player.Instance;
            sceneCamera = Player.Instance.sceneCamera;
            sceneLight = Player.Instance.sceneLight;
            show = display;
        }

        private void Update()
        {
            if (Input.GetKeyDown(key))
                show = !show;
        }

        private string GetInformation(DebugInformation type)
        {
            return type switch
            {
                DebugInformation.GameState => $"游戏状态: {LevelManager.GameState}",
                DebugInformation.Progress => $"关卡进度: {player.SoundTrackProgress}%",
                DebugInformation.PlayerPosition => $"玩家坐标: {player.transform.position}",
                DebugInformation.PlayerLocalPosition => $"玩家局部坐标: {player.transform.localPosition}",
                DebugInformation.PlayerRotation => $"玩家角度: {player.transform.eulerAngles}",
                DebugInformation.PlayerLocalRotation => $"玩家局部角度: {player.transform.localEulerAngles}",
                DebugInformation.PlayerSpeed => $"玩家速度: {player.Speed}",
                DebugInformation.BlockCount => $"获取钻石数量: {player.BlockCount}/{player.levelData.BlockLimit}",
                DebugInformation.HeartCheckpointCount => $"爱心检查点数量: {player.Checkpoints.Count}",
                DebugInformation.CrownCheckpointCount => $"皇冠检查点数量: {player.CrownCount}",
                DebugInformation.Gravity => $"重力设置: {Physics.gravity}",
                DebugInformation.CameraFollowerOffset => $"相机跟随偏移: {CameraFollower.Instance.rotator.localPosition}",
                DebugInformation.CameraFollowerRotation => $"相机跟随角度: {CameraFollower.Instance.rotator.localEulerAngles}",
                DebugInformation.CameraFollowerScale => $"相机跟随缩放: {CameraFollower.Instance.scale.localScale}",
                DebugInformation.CameraPosition => $"相机坐标: {sceneCamera.transform.position}",
                DebugInformation.CameraLocalPosition => $"相机局部坐标: {sceneCamera.transform.localPosition}",
                DebugInformation.CameraRotation => $"相机角度: {sceneCamera.transform.eulerAngles}",
                DebugInformation.CameraLocalRotation => $"相机局部角度: {sceneCamera.transform.localEulerAngles}",
                DebugInformation.CameraFov => $"相机视野: {sceneCamera.fieldOfView}",
                DebugInformation.FogMode => $"雾效模式: {RenderSettings.fogMode}",
                DebugInformation.FogStart => $"雾效起始距离: {RenderSettings.fogStartDistance}",
                DebugInformation.FogEnd => $"雾效结束距离: {RenderSettings.fogEndDistance}",
                DebugInformation.FogDensity => $"雾效密度: {RenderSettings.fogDensity}",
                DebugInformation.LightRotation => $"光源角度: {sceneLight.transform.eulerAngles}",
                DebugInformation.LightLocalRotation => $"光源局部角度: {sceneLight.transform.localEulerAngles}",
                DebugInformation.LightIntensity => $"光源强度: {sceneLight.intensity}",
                DebugInformation.LightShadowStrength => $"阴影强度: {sceneLight.shadowStrength}",
                DebugInformation.AmbientLightingType => $"环境光类型: {RenderSettings.ambientMode}",
                DebugInformation.AmbientIntensity => $"环境光强度: {RenderSettings.ambientIntensity}",
                DebugInformation.QualityLevel => $"画质等级: {qualityNames[QualitySettings.GetQualityLevel()]}",
                _ => string.Empty
            };
        }

        private void OnGUI()
        {
            var style = new GUIStyle
            {
                font = font,
                fontSize = size,
                normal =
                {
                    textColor = LevelManager.GetColorByContent(sceneCamera.backgroundColor)
                }
            };
            if (!show)
                return;
            for (var i = 0; i < information.Count; i++)
            {
                GUI.Label(new Rect(rect.x, rect.y + i * (size + space), rect.width, rect.height),
                    GetInformation(information[i]), style);
            }
        }
#endif
    }
}