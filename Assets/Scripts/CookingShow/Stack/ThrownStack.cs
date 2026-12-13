using UnityEngine;

public class ThrownStack : MonoBehaviour
{
    public int StackSize { get; private set; }
    public float travelSpeed = 1.2f;

    public void Initialize(int stackSize)
    {
        StackSize = stackSize;
    }

    void Update()
    {
        transform.Translate(Vector3.up * travelSpeed * Time.deltaTime);
    }

    public void OnHitTarget()
    {
        Destroy(gameObject); // TODO: add effect to dissapearing 
    }
}