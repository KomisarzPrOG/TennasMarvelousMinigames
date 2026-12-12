using System;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1f;
    public float minX = -0.68f;
    public float maxX = 0.69f;

    [Header("Input Keys")]
    public List<KeyCode> leftInput = new List<KeyCode> { KeyCode.LeftArrow, KeyCode.A};
    public List<KeyCode> rightInput = new List<KeyCode> { KeyCode.RightArrow, KeyCode.D};
    public List<KeyCode> jumpInput = new List<KeyCode> { KeyCode.LeftShift, KeyCode.RightShift, KeyCode.X };
    public List<KeyCode> throwInput = new List<KeyCode> { KeyCode.KeypadEnter, KeyCode.Z };

    private Rigidbody2D rb;
    private int moveDirection = 0;
    private bool throwing = false;
    private bool jumping = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
    }

    void Update()
    {
        if (AnyKeyHeld(leftInput))
            moveDirection = -1;
        else if (AnyKeyHeld(rightInput))
            moveDirection = 1;
        else
            moveDirection = 0;

        if (AnyKeyDown(jumpInput))
            Jump();

        if (AnyKeyDown(throwInput))
            Throw();
    }

    void FixedUpdate()
    {
        Vector2 newPosition = rb.position + Vector2.right * moveDirection * moveSpeed * Time.fixedDeltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        rb.MovePosition(newPosition);
    }

    void Jump()
    {
        throw new NotImplementedException();
    }
    void Throw()
    {
        throw new NotImplementedException();
    }

    bool AnyKeyHeld(List<KeyCode> keys)
    {
        foreach(KeyCode key in keys)
        {
            if (Input.GetKey(key))
                return true;
        }
        return false;
    }

    bool AnyKeyDown(List<KeyCode> keys)
    {
        foreach(KeyCode key in keys)
        {
            if (Input.GetKeyDown(key))
                return true;
        }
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
