using UnityEngine;

public class FoodItem : MonoBehaviour
{
    public float fallSpeed = 0.3f;
    public float missBelowY = -0.5f;
    public GameObject firePrefab;

    [Header("Push   ")]
    public float pushSpeed = 0.4f;

    private bool pushed = false;
    private int pushDirection = 1;

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (pushed)
        {
            transform.Translate(Vector3.right * pushDirection * pushSpeed * Time.deltaTime);
        }

        if (transform.position.y < missBelowY)
        {
            SpawnFireAndDestroy();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("CatchZone"))
        {
            PlayerStack stack = other.GetComponentInParent<PlayerStack>();
            Movement movement = other.GetComponentInParent<Movement>();

            if (stack == null) return;

            if (movement != null && movement.IsJumping)
            {
                GameScore.Instance?.AddScore(PointsTable.JumpCatchPoints);
                // TODO: pop-up ("CATCH!"
            }

            enabled = false;
            stack.AttachToStack(gameObject);
            return;
        }

        if (other.CompareTag("PlayerBody") && !pushed)
        {
            pushed = true;
            pushDirection = transform.position.x >= other.transform.position.x ? 1 : -1;
        }
    }

    private void SpawnFireAndDestroy()
    {
        if (firePrefab != null)
        {
            Instantiate(firePrefab, new Vector3(transform.position.x, missBelowY, 0f), Quaternion.identity);
        }
        Destroy(gameObject);
    }
}