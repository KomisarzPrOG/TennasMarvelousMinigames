using UnityEngine;

public class StackSegmentSway : MonoBehaviour
{
    public float amplitude = 0f;
    public float speed = 4f;
    public float phaseOffset = 0f;

    private Vector3 basePosition;

    void Start()
    {
        basePosition = transform.localPosition;
    }

    void Update()
    {
        if (amplitude <= 0f) return;

        Vector3 pos = basePosition;
        pos.x += Mathf.Sin(Time.time * speed + phaseOffset) * amplitude;
        transform.localPosition = pos;
    }
}