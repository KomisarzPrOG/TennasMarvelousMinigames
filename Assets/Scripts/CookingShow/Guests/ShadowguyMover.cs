using UnityEngine;

public class ShadowguyMover : MonoBehaviour
{
    public float moveSpeed = 0.2f;
    public float despawnBelowX = -1.2f;

    void Update()
    {
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        if (transform.position.x < despawnBelowX)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        ThrownStack projectile = other.GetComponent<ThrownStack>();
        if (projectile == null) return;

        int points = PointsTable.GetThrowPoints(projectile.StackSize);
        GameScore.Instance?.AddScore(points);

        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}