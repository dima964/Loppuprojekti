using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class FrequencyRuler : MonoBehaviour
{
    [SerializeField] private Slider frequencySlider;
    [SerializeField] private TMP_Text frequencyText;

    private RectTransform needle;

    private Color green = new Color32(101, 255, 133, 255);
    private Color darkGreen = new Color32(47, 112, 65, 255);
    private Color orange = new Color32(255, 179, 78, 255);

    private void Start()
    {
        CreateRuler();
    }

    private void Update()
    {
        if (needle == null)
            return;

        float frequency = frequencySlider != null
            ? frequencySlider.value
            : 92f;

        float position = Mathf.InverseLerp(
            88f, 108f, frequency
        );

        needle.anchorMin = new Vector2(position, 0.5f);
        needle.anchorMax = new Vector2(position, 0.5f);
        needle.anchoredPosition = new Vector2(0, 30);
    }

    private void CreateRuler()
    {
        for (int i = 0; i <= 40; i++)
        {
            float position = i / 40f;
            bool major = i % 10 == 0;
            float height = major ? 70f : 40f;

            CreateLine(
                "Tick_" + i,
                major ? green : darkGreen,
                2.5f,
                height,
                position,
                height / 2f - 10f
            );

            if (major)
            {
                CreateLabel(
                    (88 + i / 2).ToString(),
                    position
                );
            }
        }

        needle = CreateLine(
            "TuningNeedle",
            orange,
            8f,
            110f,
            0.2f,
            30f
        );

        needle.SetAsLastSibling();
    }

    private RectTransform CreateLine(
        string objectName,
        Color color,
        float width,
        float height,
        float position,
        float y)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(UnityEngine.UI.Image)
        );

        obj.transform.SetParent(transform, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(position, 0.5f);
        rect.anchorMax = new Vector2(position, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(0, y);

        UnityEngine.UI.Image image = obj.GetComponent<UnityEngine.UI.Image>();
        image.color = color;
        image.raycastTarget = false;

        return rect;
    }

    private void CreateLabel(string label, float position)
    {
        GameObject obj = new GameObject(
            "Label_" + label,
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        obj.transform.SetParent(transform, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(position, 0.5f);
        rect.anchorMax = new Vector2(position, 0.5f);
        rect.sizeDelta = new Vector2(80, 35);
        rect.anchoredPosition = new Vector2(0, -45);

        TextMeshProUGUI text =
            obj.GetComponent<TextMeshProUGUI>();

        if (frequencyText != null)
            text.font = frequencyText.font;

        text.text = label;
        text.fontSize = 26;
        text.color = green;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
    }
}