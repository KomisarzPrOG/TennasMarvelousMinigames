using UnityEngine;

public class PopularityMeter : MonoBehaviour
{
    [Header("Meter config - approx values")]
    public float startRequirement = -200f;
    public float earlyRatePerSecond = 1.5f;  // 0.05/frame * 30fps
    public float lateRatePerSecond = 4.5f;   // 0.15/frame * 30fps
    public float rampDuration = 50f;

    [Header("Bar")]
    public float maxBarRange = 400f; // how many points for a full bar

    private float elapsed = 0f;

    public float CurrentRequirement { get; private set; }
    public float NormalizedValue { get; private set; }

    void Update()
    {
        elapsed += Time.deltaTime;
        CurrentRequirement = CalculateRequirement(elapsed);

        float diff = (GameScore.Instance != null ? GameScore.Instance.CurrentScore : 0) - CurrentRequirement;
        NormalizedValue = Mathf.Clamp01(diff / maxBarRange);
    }

    private float CalculateRequirement(float t)
    {
        if (t <= rampDuration)
        {
            float rate = Mathf.Lerp(earlyRatePerSecond, lateRatePerSecond, t / rampDuration);
            return startRequirement + (earlyRatePerSecond + rate) / 2f * t;
        }
        else
        {
            float atRamp = startRequirement + (earlyRatePerSecond + lateRatePerSecond) / 2f * rampDuration;
            return atRamp + lateRatePerSecond * (t - rampDuration);
        }
    }

    public bool IsEmpty()
    {
        return NormalizedValue <= 0f;
    }
}