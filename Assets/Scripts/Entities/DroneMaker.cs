using UnityEngine;

public class DroneMaker : AbstractEntity
{
    [SerializeField] GameObject drone;
    public override void Attack()
    {
        if (WaveSpawner.Instance != null)
        {
            WaveSpawner.Instance.SpawnEnemy(drone, transform.position);
            WaveSpawner.Instance.SpawnEnemy(drone, transform.position);
        }
        else
        {
            Instantiate(drone, transform.position, Quaternion.Euler(0, 0, 0));
        }
    }
}
