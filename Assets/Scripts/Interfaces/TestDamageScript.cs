using UnityEngine;
/// <summary>
/// This is how you implement the damage system so do whatever you want with it
/// </summary>
public class TestDamageScript : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        IDamageable damage = collision.gameObject.GetComponent<IDamageable>(); //gets IDamageable component
        if (damage != null) //if its not null - take damage
        {
            damage.OnHit(25);
        }
    }
}
