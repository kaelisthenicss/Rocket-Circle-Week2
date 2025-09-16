using UnityEngine;

public class RocketSpawner : MonoBehaviour
{
    public GameObject prefab;
    public int directions = 4;
    public float degrees = 360f;

    void Start()
    {
        InvokeRepeating(nameof(Fire), 1f, 2f);
    }

    [ContextMenu("Fire Projectile")]
    private void Fire()
    {
        foreach (var angle in GetAngles())
        {
            var projectile = Instantiate(prefab, this.transform.position, Quaternion.identity);

            var actualRadians = angle * Mathf.Deg2Rad;
            projectile.GetComponent<Rockets>().direction =
                new Vector3(Mathf.Cos(actualRadians), Mathf.Sin(actualRadians), 0);

            projectile.name = $"Projectile Angle {angle}";
        }
    }

    public float[] GetAngles()
    {
        var angles = new float[directions];
        angles[0] = 0;
        var currentAngle = 0f;
        var degDrag = degrees / directions;

        for (int i = 1; i < directions; i++)
        {
            currentAngle += degDrag;
            angles[i] = currentAngle;
        }

        return angles;
    }

    public void ChangeRocketCount(int amount)
{
    directions = Mathf.Clamp(directions + amount, 1, 8);
}

}
