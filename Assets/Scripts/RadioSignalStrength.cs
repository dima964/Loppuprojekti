using UnityEngine;
using UnityEngine.UI;

public class RadioSignalStrength : MonoBehaviour
{
    [SerializeField] private Slider frequencySlider;
    [SerializeField] private Slider signalStrengthSlider;

    private const float TargetFrequency = 98.7f;

    private void Update()
    {
        if (frequencySlider == null ||
            signalStrengthSlider == null)
            return;

        float distance = Mathf.Abs(
            frequencySlider.value - TargetFrequency
        );

        float strength = 1f - Mathf.InverseLerp(
            0.05f, 3f, distance
        );

        signalStrengthSlider.value = strength;
    }
}