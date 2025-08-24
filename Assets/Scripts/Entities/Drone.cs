using UnityEngine;

public class Drone : AbstractEntity
{
    [SerializeField] string projKey;
    [SerializeField] float fireForce;
    public override void Attack()
    {
        Debug.Log("Drone shoot");
        GameObject proj = PoolManager.instance.GetItem(projKey);
        proj.transform.position = transform.position; //sets position

        Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
        UnityEngine.Vector2 dir;

        if (targetObject != null)
        {
            dir = targetObject.transform.position - transform.position;
        }
        else
        {
            dir = targetPoint - transform.position;
        }

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; //calculates for the rotation
        proj.transform.rotation = UnityEngine.Quaternion.Euler(0, 0, angle);

        proj.SetActive(true);
        projRb.AddForce(dir.normalized * fireForce); //shoots projectile

        SoundManager.Instance.playEnemyFire();
    }
}
