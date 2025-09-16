using UnityEngine;

public class RocketPowerDown : MonoBehaviour
{
    public int rocketChange = -2;

    private void OnTriggerEnter(Collider other)
    {
        var spawner = other.GetComponent<RocketSpawner>();
        if (spawner != null)
        {
            spawner.ChangeRocketCount(rocketChange);
            Destroy(gameObject); 
        }
    }
}
