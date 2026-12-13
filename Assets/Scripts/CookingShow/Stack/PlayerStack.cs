using UnityEngine;

[RequireComponent(typeof(Movement))]
public class PlayerStack : MonoBehaviour
{
    [Header("Stack")]
    public int stackCount = 0;
    public float itemHeight = 0.08f;
    public Transform stackAnchor;

    [Header("Sway")]
    public float swayStartCount = 5f;
    public float swayMaxCount = 7f;
    public float swaySpeed = 4f;
    public float swayMaxAmplitude = 0.03f;

    [Header("Movement Penalty")]
    public float speedPenaltyPerItem = 0.05f;

    [Header("Throw")]
    public GameObject thrownStackColliderPrefab;

    private Movement movement;
    private float baseMoveSpeed;

    void Awake()
    {
        movement = GetComponent<Movement>();
        baseMoveSpeed = movement.moveSpeed;
    }

    public float GetSpeedMultiplier()
    {
        float multiplier = 1f - (stackCount * speedPenaltyPerItem);
        return Mathf.Clamp(multiplier, 0.3f, 1f);
    }

    public void ApplySpeedPenalty()
    {
        movement.moveSpeed = baseMoveSpeed * GetSpeedMultiplier();
    }

    public void AttachToStack(GameObject caughtFood)
    {
        caughtFood.transform.SetParent(stackAnchor, worldPositionStays: false);
        caughtFood.transform.localPosition = new Vector3(0f, stackCount * itemHeight, 0f);

        caughtFood.tag = "CatchZone";

        float swayT = Mathf.InverseLerp(swayStartCount, swayMaxCount, stackCount);
        float amplitude = Mathf.Lerp(0f, swayMaxAmplitude, swayT);

        if (amplitude > 0f)
        {
            StackSegmentSway sway = caughtFood.AddComponent<StackSegmentSway>();
            sway.amplitude = amplitude;
            sway.speed = swaySpeed;
            sway.phaseOffset = stackCount * 0.5f;
        }

        stackCount++;
        ApplySpeedPenalty();
    }

    public void Throw()
    {
        if (stackCount <= 0 || stackAnchor.childCount == 0) return;

        Transform thrownRoot = stackAnchor;
        thrownRoot.SetParent(null);

        ThrownStack thrown = thrownRoot.gameObject.AddComponent<ThrownStack>();
        thrown.Initialize(stackCount);

        if (thrownStackColliderPrefab != null)
        {
            GameObject colliderObj = Instantiate(thrownStackColliderPrefab, thrownRoot);
            colliderObj.transform.localPosition = Vector3.zero;
        }

        GameObject freshAnchor = new GameObject("StackAnchor");
        freshAnchor.transform.SetParent(transform, false);
        freshAnchor.transform.localPosition = thrownRoot.localPosition;
        stackAnchor = freshAnchor.transform;

        ResetStack();
    }

    public void HitByFire()
    {
        int penalty = PointsTable.GetFireHitPenalty(stackCount);
        GameScore.Instance?.AddScore(penalty);

        if (stackAnchor != null)
        {
            foreach (Transform child in stackAnchor)
                Destroy(child.gameObject);
        }

        ResetStack();
    }

    public void ResetStack()
    {
        stackCount = 0;
        ApplySpeedPenalty();
    }
}