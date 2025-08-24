using UnityEngine;

public class TankMaker : AbstractEntity
{
    [SerializeField] GameObject tank;
    public override void Attack()
    {
        if (WaveSpawner.Instance != null)
        {
            SoundManager.Instance.playWarningBeep();
            WaveSpawner.Instance.SpawnEnemy(tank, transform.position);
            WaveSpawner.Instance.SpawnEnemy(tank, transform.position);
        }
        else
        {
            Instantiate(tank, transform.position, Quaternion.Euler(0, 0, 0));
        }
    }
}
