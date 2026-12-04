using UnityEngine;

/// <summary>
/// Faz uma luz pulsar (alerta de perigo) ou piscar irregular (lâmpada velha).
/// Parte visual do cenário da fábrica: não interfere em nenhuma regra do jogo.
/// </summary>
[RequireComponent(typeof(Light))]
public class IndustrialLightPulse : MonoBehaviour
{
    [SerializeField] private float speed = 1.2f;
    [SerializeField, Range(0f, 1f)] private float depth = 0.6f;
    [SerializeField] private bool flicker = false;

    private Light lightSource;
    private float baseIntensity;
    private float seed;

    private void Awake()
    {
        lightSource = GetComponent<Light>();
        baseIntensity = lightSource.intensity;
        seed = Random.value * 10f;
    }

    private void Update()
    {
        // Seno suave para alerta; ruído de Perlin para lâmpada falhando
        float wave = flicker
            ? Mathf.PerlinNoise(seed, Time.time * speed)
            : 0.5f + 0.5f * Mathf.Sin(Time.time * speed * Mathf.PI * 2f);

        lightSource.intensity = baseIntensity * (1f - depth + depth * wave);
    }
}
