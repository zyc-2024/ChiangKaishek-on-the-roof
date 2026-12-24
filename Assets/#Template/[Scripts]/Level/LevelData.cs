using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace DancingLineFanmade.Level
{
    [CreateAssetMenu(menuName = "Dancing Line Fanmade/Level Data", fileName = "Level Data")]
    public class LevelData : ScriptableObject
    {
        public string levelTitle = "LevelTitle";
        public AudioClip soundTrack;
        [SerializeField] public int BlockLimit = 10;
        [MinValue(0f)] public float Speed = 10f;
        [MinValue(0f)] public float TimeScale = 1f;
        public Vector3 gravity = LevelManager.defaultGravity;
        [TableList] public List<SingleColor> colors = new List<SingleColor>();

        internal void SetLevelData()
        {
            Player.Instance.Speed = Speed;
            Time.timeScale = TimeScale;
            Physics.gravity = gravity;
            foreach (SingleColor s in colors) s.SetColor();
        }

        [Button("Get Colors", ButtonSizes.Large), HorizontalGroup("Color")]
        private void GetColors()
        {
            foreach (SingleColor s in colors) s.GetColor();
        }

        [Button("Set Colors", ButtonSizes.Large), HorizontalGroup("Color")]
        private void SetColors()
        {
            foreach (SingleColor s in colors) s.SetColor();
        }
    }

    [Serializable]
    public class SingleColor
    {
        public Material material;
        public Color color = Color.white;
        public Color emissionColor = Color.clear;

        private static readonly int Emission = Shader.PropertyToID("_Emission");

        internal void GetColor()
        {
            color = material.color;
            emissionColor = material.GetColor(Emission);
        }

        internal void SetColor()
        {
            material.color = color;
            material.SetColor(Emission, emissionColor);
        }

        internal void SetColor(float duration, Ease ease)
        {
            material.DOColor(color, duration).SetEase(ease);
            material.DOColor(emissionColor, Emission, duration).SetEase(ease);
        }

        internal void SetColor(float duration, AnimationCurve curve)
        {
            material.DOColor(color, duration).SetEase(curve);
            material.DOColor(emissionColor, Emission, duration).SetEase(curve);
        }

        internal Tween DoColor(float duration, Ease ease)
        {
            var tween = material.DOColor(color, duration).SetEase(ease);
            material.DOColor(emissionColor, Emission, duration).SetEase(ease);
            return tween;
        }

        internal Tween DoColor(float duration, AnimationCurve curve)
        {
            var tween = material.DOColor(color, duration).SetEase(curve);
            material.DOColor(emissionColor, Emission, duration).SetEase(curve);
            return tween;
        }
    }

    [Serializable]
    public class SingleImage
    {
        public Image image;
        public Color color = Color.white;

        private List<Tween> tweens = new List<Tween>();

        internal void GetColor()
        {
            color = image.color;
        }

        internal void SetColor()
        {
            image.color = color;
        }

        internal void SetColor(float duration, Ease ease)
        {
            tweens.Add(image.DOColor(color, duration).SetEase(ease));
        }
    }

    [Serializable]
    public class FogSettings
    {
        public bool useFog = true;
        public Color fogColor = Color.white;
        public float start = 25f;
        public float end = 120f;

        private List<Tween> tweens = new List<Tween>();

        public FogSettings()
        {
        }

        public FogSettings(Color fogColor, float start, float end)
        {
            useFog = true;
            this.fogColor = fogColor;
            this.start = start;
            this.end = end;
        }

        internal FogSettings GetFog()
        {
            FogSettings fog = new FogSettings();
            fog.useFog = RenderSettings.fog;
            fog.fogColor = RenderSettings.fogColor;
            fog.start = RenderSettings.fogStartDistance;
            fog.end = RenderSettings.fogEndDistance;
            return fog;
        }

        internal void SetFog(Camera camera)
        {
            RenderSettings.fog = useFog;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogStartDistance = start;
            RenderSettings.fogEndDistance = end;
            camera.backgroundColor = fogColor;
        }

        internal void SetFog(Camera camera, float duration, Ease ease)
        {
            RenderSettings.fog = useFog;
            tweens.Add(DOTween.To(() => RenderSettings.fogColor, x => RenderSettings.fogColor = x, fogColor, duration).SetEase(ease));
            tweens.Add(DOTween.To(() => RenderSettings.fogStartDistance, x => RenderSettings.fogStartDistance = x, start, duration).SetEase(ease));
            tweens.Add(DOTween.To(() => RenderSettings.fogEndDistance, x => RenderSettings.fogEndDistance = x, end, duration).SetEase(ease));
            tweens.Add(DOTween.To(() => camera.backgroundColor, x => camera.backgroundColor = x, fogColor, duration).SetEase(ease));
        }

        internal Tween DoFog(Camera camera, float duration, Ease ease)
        {
            RenderSettings.fog = useFog;
            Tween tween = DOTween.To(() => RenderSettings.fogColor, x => RenderSettings.fogColor = x, fogColor, duration).SetEase(ease);
            tweens.Add(tween);
            tweens.Add(DOTween.To(() => RenderSettings.fogStartDistance, x => RenderSettings.fogStartDistance = x, start, duration).SetEase(ease));
            tweens.Add(DOTween.To(() => RenderSettings.fogEndDistance, x => RenderSettings.fogEndDistance = x, end, duration).SetEase(ease));
            tweens.Add(DOTween.To(() => camera.backgroundColor, x => camera.backgroundColor = x, fogColor, duration).SetEase(ease));
            return tween;
        }
    }

    [Serializable]
    public class LightSettings
    {
        public Vector3 rotation = Vector3.zero;
        public Color color = Color.white;
        public float intensity = 1f;
        [Range(0f, 1f)] public float shadowStrength = 0.8f;

        private List<Tween> tweens = new List<Tween>();

        internal LightSettings GetLight(Light light)
        {
            LightSettings settings = new LightSettings();
            settings.rotation = light.transform.eulerAngles;
            settings.color = light.color;
            settings.intensity = light.intensity;
            settings.shadowStrength = shadowStrength;
            return settings;
        }

        internal void SetLight(Light light)
        {
            light.transform.eulerAngles = rotation;
            light.color = color;
            light.intensity = intensity;
            light.shadowStrength = shadowStrength;
        }

        internal void SetLight(Light light, float duration, Ease ease)
        {
            tweens.Add(light.transform.DORotate(rotation, duration).SetEase(ease));
            tweens.Add(light.DOColor(color, duration).SetEase(ease));
            tweens.Add(light.DOIntensity(intensity, duration).SetEase(ease));
            tweens.Add(light.DOShadowStrength(shadowStrength, duration).SetEase(ease));
        }
    }

    public enum EnvironmentLightingType
    {
        Skybox,
        Color,
        Gradient
    }

    [Serializable]
    public class AmbientSettings
    {
        [EnumToggleButtons] public EnvironmentLightingType lightingType = EnvironmentLightingType.Color;
        [Range(0f, 8f), ShowIf("@lightingType == EnvironmentLightingType.Skybox")] public float intensity = 1f;
        [ShowIf("@lightingType == EnvironmentLightingType.Color")] public Color ambientColor = new Color(0.67f, 0.67f, 0.67f, 1f);
        [ShowIf("@lightingType == EnvironmentLightingType.Gradient")] public Color skyColor = new Color(0.67f, 0.67f, 0.67f, 1f);
        [ShowIf("@lightingType == EnvironmentLightingType.Gradient")] public Color equatorColor = new Color(0.114f, 0.125f, 0.133f, 1f);
        [ShowIf("@lightingType == EnvironmentLightingType.Gradient")] public Color groundColor = new Color(0.047f, 0.043f, 0.035f, 1f);

        private List<Tween> tweens = new List<Tween>();

        internal AmbientMode GetAmbientMode(EnvironmentLightingType type)
        {
            switch (type)
            {
                case EnvironmentLightingType.Skybox: return AmbientMode.Skybox;
                case EnvironmentLightingType.Color: return AmbientMode.Flat;
                case EnvironmentLightingType.Gradient: return AmbientMode.Trilight;
                default: return AmbientMode.Flat;
            }
        }

        internal EnvironmentLightingType GetEnvironmentLightingType(AmbientMode type)
        {
            switch (type)
            {
                case AmbientMode.Skybox: return EnvironmentLightingType.Skybox;
                case AmbientMode.Flat: return EnvironmentLightingType.Color;
                case AmbientMode.Trilight: return EnvironmentLightingType.Gradient;
                default: return EnvironmentLightingType.Color;
            }
        }

        internal AmbientSettings GetAmbient()
        {
            AmbientSettings ambient = new AmbientSettings();
            ambient.lightingType = GetEnvironmentLightingType(RenderSettings.ambientMode);
            ambient.intensity = RenderSettings.ambientIntensity;
            ambient.ambientColor = RenderSettings.ambientLight;
            ambient.skyColor = RenderSettings.ambientSkyColor;
            ambient.equatorColor = RenderSettings.ambientEquatorColor;
            ambient.groundColor = RenderSettings.ambientGroundColor;
            return ambient;
        }

        internal void SetAmbient()
        {
            RenderSettings.ambientMode = GetAmbientMode(lightingType);
            switch (lightingType)
            {
                case EnvironmentLightingType.Skybox: RenderSettings.ambientIntensity = intensity; break;
                case EnvironmentLightingType.Color: RenderSettings.ambientLight = ambientColor; break;
                case EnvironmentLightingType.Gradient:
                    RenderSettings.ambientSkyColor = skyColor;
                    RenderSettings.ambientEquatorColor = equatorColor;
                    RenderSettings.ambientGroundColor = groundColor;
                    break;
            }
        }

        internal void SetAmbient(float duration, Ease ease)
        {
            RenderSettings.ambientMode = GetAmbientMode(lightingType);
            switch (lightingType)
            {
                case EnvironmentLightingType.Skybox:
                    tweens.Add(DOTween.To(() => RenderSettings.ambientIntensity, x => RenderSettings.ambientIntensity = x, intensity, duration).SetEase(ease));
                    break;
                case EnvironmentLightingType.Color:
                    tweens.Add(DOTween.To(() => RenderSettings.ambientLight, x => RenderSettings.ambientLight = x, ambientColor, duration).SetEase(ease));
                    break;
                case EnvironmentLightingType.Gradient:
                    tweens.Add(DOTween.To(() => RenderSettings.ambientSkyColor, x => RenderSettings.ambientSkyColor = x, skyColor, duration).SetEase(ease));
                    tweens.Add(DOTween.To(() => RenderSettings.ambientEquatorColor, x => RenderSettings.ambientEquatorColor = x, equatorColor, duration).SetEase(ease));
                    tweens.Add(DOTween.To(() => RenderSettings.ambientGroundColor, x => RenderSettings.ambientGroundColor = x, groundColor, duration).SetEase(ease));
                    break;
            }
        }
    }

    public enum Percent
    {
        Ten,
        Twenty,
        Thirty,
        Forty,
        Fifty,
        Sixty,
        Seventy,
        Eighty,
        Ninety,
    }
}