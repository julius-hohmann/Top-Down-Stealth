using System;
using UnityEngine;

public class DayTimeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light sunLight;

    [Header("Cycle Settings")]
    [Tooltip("Full day+night cycle length in seconds")]
    [SerializeField] private float cycleDuration = 300f;

    [Range(0.1f, 0.9f)]
    [Tooltip("Fraction of the cycle that is 'day'. Keep below 0.5 for longer nights.")]
    [SerializeField] private float dayLengthFraction = 0.35f;

    [Header("Light Intensity")]
    [SerializeField] private float minIntensity = 0.05f; // night floor
    [SerializeField] private float maxIntensity = 1.2f;  // midday peak

    [Header("Optional: Sun rotation")]
    [SerializeField] private bool rotateSun = true;
    [SerializeField] private float sunYRotation = 0f;
    [SerializeField] private float rotationOffset = -90f;

    // Normalized 0-1 position in the cycle (0 = start of night, 0.5 = midday-ish depending on offset)
    private float currentTime01;

    // 0 = full night, 1 = full day peak — guards can subscribe to this
    public float CurrentLightFactor { get; private set; }

    public event Action<float> OnLightChanged;

    private void Update()
    {
        currentTime01 += Time.deltaTime / cycleDuration;
        if (currentTime01 >= 1f) currentTime01 -= 1f;

        CurrentLightFactor = CalculateBellIntensity(currentTime01);

        if (sunLight != null)
        {
            sunLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, CurrentLightFactor);

            if (rotateSun)
            {
                float angle = currentTime01 * 360f + rotationOffset;
                sunLight.transform.rotation = Quaternion.Euler(angle, sunYRotation, 0f);
            }
        }

        OnLightChanged?.Invoke(CurrentLightFactor);
    }

    /// <summary>
    /// Raised cosine bell centered on 0.5 (midday).
    /// Returns 0 outside the day window, smoothly rises to 1 at the center.
    /// </summary>
    private float CalculateBellIntensity(float t)
    {
        float dayCenter = 0.5f;
        float halfWidth = dayLengthFraction / 2f;

        float distanceFromCenter = Mathf.Abs(t - dayCenter);

        if (distanceFromCenter >= halfWidth)
            return 0f; // fully night

        float x = distanceFromCenter / halfWidth; // 0 at center, 1 at edge of day window
        return 0.5f * (1f + Mathf.Cos(x * Mathf.PI)); // smooth bell, 1 at center, 0 at edges
    }

    [ContextMenu("Debug: Print Bell Curve")]
    private void DebugPrintBellCurve()
    {
        for (float t = 0f; t <= 1f; t += 0.02f)
        {
            float value = CalculateBellIntensity(t);
            Debug.Log($"t={t:F2}  light={value:F3}");
        }
    }
}
