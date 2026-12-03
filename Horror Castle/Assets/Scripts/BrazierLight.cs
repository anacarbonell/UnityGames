using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BrazierLight : MonoBehaviour
{
    [SerializeField]
    private float baseIntensity = 1.2f;

    [SerializeField]
    private float flickerAmount = 0.3f;

    [SerializeField]
    private float flickerSpeed = 4f;

    private Light2D brazierLight;
    private float noiseOffset;

    private void Awake()
    {
        brazierLight = GetComponent<Light2D>();
        noiseOffset = Random.Range(0f, 100f);
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(noiseOffset, Time.time * flickerSpeed);
        brazierLight.intensity = baseIntensity + (noise - 0.5f) * 2f * flickerAmount;
    }
}
