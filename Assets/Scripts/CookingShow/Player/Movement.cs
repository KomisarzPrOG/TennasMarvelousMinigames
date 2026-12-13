using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerStack))]
public class Movement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1f;
    public float minX = -4f;
    public float maxX = 4f;

    [Header("Jump")]
    public float baseJumpDuration = 0.4f;
    public float jumpHeight = 0.15f;
    public float diagonalJumpDistance = 0.2f;
    public bool IsJumping { get; private set; } = false;

    [Header("Input Keys")]
    public List<KeyCode> leftInput = new List<KeyCode> { KeyCode.LeftArrow, KeyCode.A };
    public List<KeyCode> rightInput = new List<KeyCode> { KeyCode.RightArrow, KeyCode.D };
    public List<KeyCode> jumpInput = new List<KeyCode> { KeyCode.LeftShift, KeyCode.RightShift, KeyCode.X };
    public List<KeyCode> throwInput = new List<KeyCode> { KeyCode.KeypadEnter, KeyCode.Z };

    private Rigidbody2D rb;
    private PlayerStack playerStack;
    private int moveDirection = 0;
    private float baseY;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerStack = GetComponent<PlayerStack>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        baseY = rb.position.y;
    }

    void Update()
    {
        if (AnyKeyHeld(leftInput))
            moveDirection = -1;
        else if (AnyKeyHeld(rightInput))
            moveDirection = 1;
        else
            moveDirection = 0;

        if (AnyKeyDown(jumpInput) && !IsJumping)
            StartCoroutine(JumpRoutine(moveDirection));

        if (AnyKeyDown(throwInput))
            playerStack.Throw();
    }

    void FixedUpdate()
    {
        if (IsJumping) return;

        Vector2 newPosition = rb.position + Vector2.right * moveDirection * moveSpeed * Time.fixedDeltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        rb.MovePosition(newPosition);
    }

    private IEnumerator JumpRoutine(int directionAtJumpStart)
    {
        IsJumping = true;

        float duration = baseJumpDuration * (1f + playerStack.stackCount * 0.05f);
        float startX = rb.position.x;
        float targetX = Mathf.Clamp(startX + directionAtJumpStart * diagonalJumpDistance, minX, maxX);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float arc = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            float x = Mathf.Lerp(startX, targetX, t);

            rb.MovePosition(new Vector2(x, baseY + arc));
            yield return null;
        }

        rb.MovePosition(new Vector2(targetX, baseY));
        IsJumping = false;
    }

    private bool AnyKeyHeld(List<KeyCode> keys)
    {
        foreach (var key in keys)
            if (Input.GetKey(key)) return true;
        return false;
    }

    private bool AnyKeyDown(List<KeyCode> keys)
    {
        foreach (var key in keys)
            if (Input.GetKeyDown(key)) return true;
        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 minPoint = new Vector3(minX, transform.position.y, 0);
        Vector3 maxPoint = new Vector3(maxX, transform.position.y, 0);
        Gizmos.DrawLine(minPoint + Vector3.up, minPoint + Vector3.down);
        Gizmos.DrawLine(maxPoint + Vector3.up, maxPoint + Vector3.down);
        Gizmos.DrawLine(minPoint, maxPoint);
    }
}