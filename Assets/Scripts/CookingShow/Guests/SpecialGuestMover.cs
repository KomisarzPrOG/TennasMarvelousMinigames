using UnityEngine;

public class SpecialGuestMover : MonoBehaviour
{
    public float moveSpeed = 0.4f;
    public float minX = -0.68f;
    public float maxX = 0.69f;
    public float activeDuration = 10f;

    private int direction = 1;

    void Start()
    {
        Destroy(gameObject, activeDuration);
    }

    void Update()
    {
        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

        if (transform.position.x > maxX) direction = -1;
        else if (transform.position.x < minX) direction = 1;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        ThrownStack projectile = other.GetComponent<ThrownStack>();
        if (projectile == null) return;

        int points = PointsTable.GetBonusPoints(projectile.StackSize);
        GameScore.Instance?.AddScore(points);

        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}