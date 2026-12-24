using DancingLineFanmade.Level;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

namespace DancingLineFanmade.UI
{
    [DisallowMultipleComponent]
    public class SetQuality : MonoBehaviour
    {
        PostProcessVolume post;

        private int id = 0;
        private const int MAX_QUALITY_LEVEL = 3;
        private const int MIN_QUALITY_LEVEL = 0;
        private const int DEFAULT_QUALITY_LEVEL = 3;

        private void Start()
        {
            id = DEFAULT_QUALITY_LEVEL;
            QualitySettings.SetQualityLevel(id);
            ApplyQualitySettings();
            RefreshActiveByQuality();
        }

        public void SetLevel(bool add)
        {
            if (add)
                id = id == MAX_QUALITY_LEVEL ? MIN_QUALITY_LEVEL : id + 1;
            else
                id = id == MIN_QUALITY_LEVEL ? MAX_QUALITY_LEVEL : id - 1;

            QualitySettings.SetQualityLevel(id);
            ApplyQualitySettings();
            RefreshActiveByQuality();
        }

        private void ApplyQualitySettings()
        {
            post = FindObjectOfType<PostProcessVolume>();
            LevelManager.SetFPSLimit(int.MaxValue);
            
            if (id == 0)
                QualitySettings.shadows = ShadowQuality.Disable;
            else if (id == 1)
                QualitySettings.shadows = ShadowQuality.HardOnly;
            else
                QualitySettings.shadows = ShadowQuality.All;
            
            bool enablePostProcessing = id == 3;
            if (post != null)
                post.enabled = enablePostProcessing;
        }

        private void RefreshActiveByQuality()
        {
            foreach (ActiveByQuality a in FindObjectsOfType<ActiveByQuality>(true))
            {
                if (a != null)
                    a.OnEnable();
            }
        }
    }
}