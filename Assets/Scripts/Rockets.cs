using UnityEngine;

public class Rockets : MonoBehaviour
{
    public float shootSpeed = 8f;
    public float lifetime = 3f;

    [HideInInspector] public Vector3 direction;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += direction.normalized * shootSpeed * Time.deltaTime;
    }
}
