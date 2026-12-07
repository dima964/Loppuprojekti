using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RadioTuningMinigame : MonoBehaviour
{
    [Header("Tuning UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider frequencySlider;
    [SerializeField] private TMP_Text frequencyText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text warningText;

    [Header("Radio Audio")]
    [SerializeField] private AudioSource staticSource;
    [SerializeField] private AudioSource voiceSource;
    [SerializeField] private AudioClip warningClip;

    [Header("Player Controls")]
    [SerializeField] private Behaviour playerController;

    [Header("Tuning Settings")]
    [SerializeField] private float frequencyStep = 0.1f;
    [SerializeField] private float repeatInterval = 0.1f;

    private const int RadioQuestIndex = 2;
    private const float TargetFrequency = 98.7f;
    private const float FrequencyTolerance = 0.05f;
    private const float HoldDuration = 2f;

    private const string Warning =
        "Don't hurt it. It remembers.";

    private bool isOpen;
    private bool isPlayingWarning;
    private bool playerWasEnabled;
    private bool cursorWasVisible;

    private CursorLockMode previousCursorLock;
    private Coroutine warningRoutine;

    private float heldTime;
    private float nextTuneTime;
    private int previousDirection;

    public void Open()
    {
        if (isOpen)
            return;

        if (panel == null ||
            frequencySlider == null ||
            frequencyText == null ||
            statusText == null)
        {
            UnityEngine.Debug.LogError(
                "Radio minigame UI references are missing!"
            );
            return;
        }

        isOpen = true;
        heldTime = 0f;
        nextTuneTime = 0f;
        previousDirection = 0;

        previousCursorLock = Cursor.lockState;
        cursorWasVisible = Cursor.visible;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Disable player movement.
        if (playerController != null)
        {
            playerWasEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        // Configure frequency slider.
        frequencySlider.minValue = 88f;
        frequencySlider.maxValue = 108f;
        frequencySlider.wholeNumbers = false;
        frequencySlider.SetValueWithoutNotify(92f);
        frequencySlider.interactable = false;

        // Clear the warning before opening.
        if (warningText != null)
            warningText.text = "";

        panel.SetActive(true);

        // Start radio static.
        if (staticSource != null)
        {
            staticSource.loop = true;
            staticSource.Play();
        }

        UpdateTuning();
    }

    private void Update()
    {
        if (!isOpen)
            return;

        // Allow the player to leave the minigame.
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame &&
            !isPlayingWarning)
        {
            Close();
            return;
        }

        if (isPlayingWarning)
            return;

        HandleTuningInput();
        UpdateTuning();
    }

    private void HandleTuningInput()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        int direction = 0;

        // A decreases frequency.
        if (keyboard.aKey.isPressed)
            direction--;

        // D increases frequency.
        if (keyboard.dKey.isPressed)
            direction++;

        if (direction == 0)
        {
            previousDirection = 0;
            return;
        }

        bool directionChanged =
            direction != previousDirection;

        if (directionChanged ||
            Time.unscaledTime >= nextTuneTime)
        {
            float frequency =
                frequencySlider.value +
                direction * frequencyStep;

            // Round frequency to one decimal place.
            frequency = Mathf.Round(frequency * 10f) / 10f;

            frequencySlider.value = Mathf.Clamp(
                frequency,
                frequencySlider.minValue,
                frequencySlider.maxValue
            );

            nextTuneTime =
                Time.unscaledTime +
                Mathf.Max(0.01f, repeatInterval);
        }

        previousDirection = direction;
    }

    private void UpdateTuning()
    {
        float frequency = frequencySlider.value;

        float distance = Mathf.Abs(
            frequency - TargetFrequency
        );

        // Update the displayed frequency.
        frequencyText.text = $"{frequency:F1} MHz";

        // Reduce static as the correct frequency gets closer.
        if (staticSource != null)
        {
            staticSource.volume = Mathf.InverseLerp(
                FrequencyTolerance,
                3f,
                distance
            );
        }

        // Incorrect frequency.
        if (distance > FrequencyTolerance)
        {
            heldTime = 0f;

            statusText.text =
                "Hold A / D to tune until the static clears.";

            return;
        }

        // Correct frequency.
        heldTime += Time.unscaledDeltaTime;

        statusText.text =
            $"Signal found. Hold " +
            $"({Mathf.Min(heldTime, HoldDuration):F1}/" +
            $"{HoldDuration:F1}s)";

        // Frequency successfully locked.
        if (heldTime >= HoldDuration)
        {
            isPlayingWarning = true;

            warningRoutine =
                StartCoroutine(PlayWarning());
        }
    }

    private IEnumerator PlayWarning()
    {
        // Stop the radio static.
        if (staticSource != null)
            staticSource.Stop();

        statusText.text = "SIGNAL ESTABLISHED";

        // Display the separate red warning.
        if (warningText != null)
        {
            warningText.text = Warning;
        }
        else
        {
            statusText.text = Warning;
        }

        // Play the researcher's voice.
        if (voiceSource != null && warningClip != null)
        {
            voiceSource.clip = warningClip;
            voiceSource.loop = false;
            voiceSource.Play();

            while (voiceSource.isPlaying)
                yield return null;
        }
        else
        {
            // Display the warning without audio.
            yield return new WaitForSecondsRealtime(3f);
        }

        warningRoutine = null;

        Close();

        // Complete Day 3.
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.CompleteQuest(
                RadioQuestIndex
            );
        }
    }

    public void Close()
    {
        if (!isOpen)
            return;

        if (warningRoutine != null)
        {
            StopCoroutine(warningRoutine);
            warningRoutine = null;
        }

        if (staticSource != null)
            staticSource.Stop();

        if (voiceSource != null)
            voiceSource.Stop();

        panel.SetActive(false);

        // Restore the cursor.
        Cursor.lockState = previousCursorLock;
        Cursor.visible = cursorWasVisible;

        // Restore player movement.
        if (playerController != null)
        {
            playerController.enabled = playerWasEnabled;
        }

        heldTime = 0f;
        isOpen = false;
        isPlayingWarning = false;
    }
}