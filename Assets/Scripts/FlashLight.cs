
using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [Header("Flashlight")]
    public Light flashlightLight;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    private bool isOn = false;

    void Start()
    {
        // Flashlight starts turned off
        if (flashlightLight != null)
        {
            flashlightLight.enabled = false;
        }
    }

    void Update()
    {
        // Don't allow flashlight input when paused
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.IsPlaying == false)
            {
                return;
            }
        }

        if (Keyboard.current == null)
        {
            return;
        }

        // Press F to toggle flashlight
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            ToggleFlashlight();
        }
    }

    void ToggleFlashlight()
    {
        if (flashlightLight == null)
        {
            return;
        }

        // Turn flashlight on or off
        if (isOn == false)
        {
            isOn = true;
            flashlightLight.enabled = true;

            Debug.Log("Flashlight ON");
        }
        else
        {
            isOn = false;
            flashlightLight.enabled = false;

            Debug.Log("Flashlight OFF");
        }

        // Play the flashlight click sound
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}
