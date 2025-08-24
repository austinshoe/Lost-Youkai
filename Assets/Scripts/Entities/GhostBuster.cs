using System.Numerics;
using NUnit.Framework.Constraints;
using UnityEngine;

public class GhostBuster : AbstractEntity
{
    [SerializeField] private float pullStrength; // represents the strength the ghostbuster pulls

    public override void Attack()
    {
        // later, this should create particles as it sucks up the ghost

        // calculate the direction to the ghost
        UnityEngine.Vector2 dir = (transform.position - targetObject.transform.position);
        dir.Normalize();

        // pull on the ghost to attack it
        targetObject.GetComponent<Ghost>().Pull(dir * pullStrength);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // if we're not moving, don't run collision
        if (IsLocked() || isStunned)
        {
            return;
        }

        // check if ghost
        if (collision.gameObject.CompareTag("Ghost"))
        {
            // destroy ghost
            // TEMP: SHOULD INSTEAD PLAY AN ANIMATION ON THE GHOST THAT KILLS THE GHOST
            SoundManager.Instance.playGhostDeath();
            WaveSpawner.Instance.DestroyEntity(collision.gameObject, 0.2f, false);

            // set new target
            SetTarget();
        }
    }
}
