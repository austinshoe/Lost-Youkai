using UnityEngine;

public class Tank : AbstractEntity
{
    [SerializeField] string projKey;
    [SerializeField] float fireForce;
    [SerializeField] Transform firePoint1;
    [SerializeField] Transform firePoint2;
    Transform firePoint;

    protected override void Start()
    {
        base.Start();

        firePoint = firePoint1;
    }
    public override void Attack()
    {
        Debug.Log(PoolManager.instance == null);
        GameObject proj = PoolManager.instance.GetItem(projKey);
        proj.transform.position = transform.position; //sets position

        Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
        proj.transform.position = firePoint.position;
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

    protected override void OnSpriteFlip(bool isRight)
    {
        if (isRight)
        {
            firePoint = firePoint2;
        }
        else
        {
            firePoint = firePoint1;
        }
    }
}
