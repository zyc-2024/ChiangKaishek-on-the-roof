using DancingLineFanmade.Level;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

namespace DancingLineFanmade.UI
{
    [DisallowMultipleComponent]
    public class SetQuality : MonoBehaviour
    {
        private PostProcessVolume post;

        private int id = 0;
        private const int MAX_QUALITY_LEVEL = 3;
        private const int MIN_QUALITY_LEVEL = 0;
        private const int DEFAULT_QUALITY_LEVEL = 1;

        private const string QualityPrefKey = "roof_cks.quality";
        private const string FpsPrefKey = "roof_cks.max_frame_rate";
        private const string ResolutionPrefKey = "roof_cks.resolution_index";

        private static readonly int[] FpsOptions = { 30, 60, 90, 120, 144, 240, 1200 };
        private static readonly float[] ResolutionScales = { 0.5f, 0.75f, 1f };
        private const int DEFAULT_FPS_INDEX = 1;
        private const int DEFAULT_RESOLUTION_INDEX = 0;

        private int fpsIndex = DEFAULT_FPS_INDEX;
        private int resolutionIndex = DEFAULT_RESOLUTION_INDEX;
        private int displayWidth = 1920;
        private int displayHeight = 1080;
        private int targetWidth = 960;
        private int targetHeight = 540;
        private Text fpsLabel;
        private Text resolutionLabel;
        private bool optionsBuilt = false;

        private void Awake()
        {
            RefreshDisplaySize();
            LoadSettings();
            UpdateTargetResolution();
            post = FindObjectOfType<PostProcessVolume>();
        }

        private void Start()
        {
            QualitySettings.SetQualityLevel(id);
            ApplyQualitySettings();
            RefreshActiveByQuality();
            ApplyFrameRateLimit();
            ApplyResolution();
            BuildExtraOptions();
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
            PlayerPrefs.SetInt(QualityPrefKey, id);
            PlayerPrefs.Save();
        }

        public void CycleMaxFrameRate()
        {
            fpsIndex = (fpsIndex + 1) % FpsOptions.Length;
            ApplyFrameRateLimit();
            SaveOptions();
            RefreshOptionLabels();
        }

        public void CycleResolution()
        {
            resolutionIndex = (resolutionIndex + 1) % ResolutionScales.Length;
            UpdateTargetResolution();
            ApplyResolution();
            SaveOptions();
            RefreshOptionLabels();
        }

        private void LoadSettings()
        {
            id = Mathf.Clamp(PlayerPrefs.GetInt(QualityPrefKey, DEFAULT_QUALITY_LEVEL), MIN_QUALITY_LEVEL, MAX_QUALITY_LEVEL);

            // The FPS preference stores the actual frame-rate value, not its index.
            int savedFps = PlayerPrefs.GetInt(FpsPrefKey, FpsOptions[DEFAULT_FPS_INDEX]);
            fpsIndex = DEFAULT_FPS_INDEX;
            for (int i = 0; i < FpsOptions.Length; i++)
            {
                if (FpsOptions[i] == savedFps)
                {
                    fpsIndex = i;
                    break;
                }
            }

            resolutionIndex = Mathf.Clamp(PlayerPrefs.GetInt(ResolutionPrefKey, DEFAULT_RESOLUTION_INDEX), 0, ResolutionScales.Length - 1);
        }

        private void SaveOptions()
        {
            PlayerPrefs.SetInt(QualityPrefKey, id);
            PlayerPrefs.SetInt(FpsPrefKey, FpsOptions[fpsIndex]);
            PlayerPrefs.SetInt(ResolutionPrefKey, resolutionIndex);
            PlayerPrefs.Save();
        }

        private void RefreshDisplaySize()
        {
            displayWidth = Screen.currentResolution.width;
            displayHeight = Screen.currentResolution.height;
            if (displayWidth < 640 || displayHeight < 480)
            {
                displayWidth = Screen.width;
                displayHeight = Screen.height;
            }
            if (displayWidth < 640) displayWidth = 1920;
            if (displayHeight < 480) displayHeight = 1080;
        }

        private void UpdateTargetResolution()
        {
            float scale = ResolutionScales[resolutionIndex];
            int width = Mathf.Max(640, Mathf.RoundToInt(displayWidth * scale));
            int height = Mathf.Max(360, Mathf.RoundToInt(displayHeight * scale));
            targetWidth = (width / 2) * 2;
            targetHeight = (height / 2) * 2;
        }

        private void ApplyResolution()
        {
            if (targetWidth <= 0 || targetHeight <= 0)
                UpdateTargetResolution();
            Screen.SetResolution(targetWidth, targetHeight, FullScreenMode.Windowed);
        }

        private void ApplyFrameRateLimit()
        {
            // Keep the limit finite and positive: on macOS the player computes
            // the NSTimer interval as 1 / targetFrameRate, and int.MaxValue
            // rounds the interval down to 0, which crashes CFRunLoop.
            LevelManager.SetFPSLimit(FpsOptions[fpsIndex]);
        }

        private void ApplyQualitySettings()
        {
            if (post == null)
                post = FindObjectOfType<PostProcessVolume>();

            if (id == 0)
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.antiAliasing = 0;
            }
            else if (id == 1)
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.antiAliasing = 0;
            }
            else if (id == 2)
            {
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.antiAliasing = 2;
            }
            else
            {
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.antiAliasing = 4;
            }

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

        private void BuildExtraOptions()
        {
            if (optionsBuilt)
                return;

            Transform setting = transform.Find("Setting");
            if (setting == null)
            {
                Debug.LogWarning("[RoofSettings] Setting panel not found; keeping quality button only.");
                return;
            }

            Transform qualityTransform = setting.Find("Quality");
            Button template = qualityTransform != null ? qualityTransform.GetComponent<Button>() : null;
            if (template == null)
            {
                Debug.LogWarning("[RoofSettings] Quality button template not found; keeping quality button only.");
                return;
            }

            float rowY = ((RectTransform)qualityTransform).anchoredPosition.y;
            fpsLabel = CreateOptionButton(template, "MaxFrameRateOption", new Vector2(-25f, rowY), CycleMaxFrameRate);
            resolutionLabel = CreateOptionButton(template, "ResolutionOption", new Vector2(135f, rowY), CycleResolution);
            optionsBuilt = true;
            RefreshOptionLabels();
            Debug.Log("[RoofSettings] fps=" + FpsOptions[fpsIndex] + " resolution=" + targetWidth + "x" + targetHeight + " quality=" + id);
        }

        private Text CreateOptionButton(Button template, string optionName, Vector2 anchoredPosition, UnityAction onClick)
        {
            GameObject clone = Instantiate(template.gameObject, template.transform.parent);
            clone.name = optionName;

            Text label = null;
            foreach (Text text in clone.GetComponentsInChildren<Text>(true))
            {
                if (text.GetComponent<CurrentQualityText>() == null)
                {
                    label = text;
                    break;
                }
            }

            // The source button has overlapping helper buttons and a second label that
            // tracks quality. Keep only its root button and main label for our option.
            foreach (Button other in clone.GetComponentsInChildren<Button>(true))
            {
                if (other.gameObject != clone)
                {
                    other.gameObject.SetActive(false);
                    Destroy(other.gameObject);
                }
            }
            foreach (CurrentQualityText current in clone.GetComponentsInChildren<CurrentQualityText>(true))
            {
                current.enabled = false;
                current.gameObject.SetActive(false);
                Destroy(current.gameObject);
            }

            RectTransform rect = (RectTransform)clone.transform;
            rect.anchoredPosition = anchoredPosition;

            if (label != null)
            {
                label.fontSize = 36;
                label.text = "";
            }

            Button button = clone.GetComponent<Button>();
            // Replace the whole event; RemoveAllListeners leaves persistent
            // calls copied from the quality button (SetLevel) in place.
            button.onClick = new Button.ButtonClickedEvent();
            button.interactable = true;
            button.onClick.AddListener(onClick);
            return label;
        }

        private void RefreshOptionLabels()
        {
            if (fpsLabel != null)
                fpsLabel.text = "最大帧率：" + FpsOptions[fpsIndex];
            if (resolutionLabel != null)
                resolutionLabel.text = "分辨率：" + targetWidth + "×" + targetHeight;
        }
    }
}
