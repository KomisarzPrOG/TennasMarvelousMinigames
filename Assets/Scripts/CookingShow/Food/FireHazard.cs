using UnityEngine;

public class FireHazard : MonoBehaviour
{
    public float lifetime = 1f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Player"))
            return;

        Movement movement = other.GetComponent<Movement>();
        PlayerStack stack = other.GetComponent<PlayerStack>();

        if (movement != null && movement.IsJumping)
        {
            // TODO: make so it detects if player jumped over the hazard 
            GameScore.Instance?.AddScore(PointsTable.JumpOverFirePoints);
        }
        else if (stack != null)
        {
            stack.HitByFire();
        }

        Destroy(gameObject);
    }
}