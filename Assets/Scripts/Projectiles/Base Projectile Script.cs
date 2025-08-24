using Unity.VisualScripting;
using UnityEngine;

public class BaseProjectileScript : MonoBehaviour
{
    [Header("Projectile Properties")]
    [SerializeField] int damage;

    [Space]

    [SerializeField] int maxNumOfBounces;
    int numOfBounces;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        numOfBounces = maxNumOfBounces;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        IDamageable damageScript = collision.gameObject.GetComponent<IDamageable>();
        if (damageScript != null)
        {
            damageScript.OnHit(damage);
            sendToObjectPool();
        }

        if (numOfBounces <= 0)
        {
            sendToObjectPool();
        }

        else
        {
            SoundManager.Instance.playRichochet();
        }
        numOfBounces--;
    }

    void sendToObjectPool()
    {
        numOfBounces = maxNumOfBounces;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = 0;

        gameObject.SetActive(false);
        PoolManager.instance.ReturnItem(gameObject);
    }
}
