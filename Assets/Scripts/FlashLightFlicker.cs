using UnityEngine;

public class FlashLightFlicker : MonoBehaviour
{
    public Light targetLight;
    public float minIntensity = 2f;
    public float maxIntensity = 3.5f;
    public float flickerSpeed = 0.1f;

    private float timer;

    void Start()
    {
        if (targetLight == null)
        {
            targetLight = GetComponent<Light>();
        }
    }

    void Update()
    {
        if (targetLight == null)
        {
            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            targetLight.intensity = Random.Range(minIntensity, maxIntensity);
            timer = flickerSpeed;
        }
    }
}