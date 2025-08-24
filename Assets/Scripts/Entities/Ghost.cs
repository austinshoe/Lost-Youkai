using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;

public class Ghost : AbstractEntity
{
    [SerializeField] PlayerController.PowerType powerType = PlayerController.PowerType.none;
    [SerializeField] AnimatorController[] animators;


    protected override void Start()
    {
        base.Start();

        float ghostNum = Random.Range(0, 10.0f);

        anim = GetComponentInChildren<Animator>();

        if (ghostNum <= 6.5f)
        {
            powerType = PlayerController.PowerType.none;
            anim.runtimeAnimatorController = animators[0];
            anim.transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (ghostNum > 6.5f && ghostNum <= 7.5f)
        {
            powerType = PlayerController.PowerType.speed;
            score *= 5;
            anim.runtimeAnimatorController = animators[1];
            anim.transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (ghostNum > 8.5f && ghostNum <= 9.25f)
        {
            powerType = PlayerController.PowerType.fastFireRate;
            score *= 5;
            anim.runtimeAnimatorController = animators[2];
        }
        else if (ghostNum > 9.25f && ghostNum <= 9.75f)
        {
            powerType = PlayerController.PowerType.invincible;
            score *= 3;
            anim.runtimeAnimatorController = animators[3];
        }
        else if (ghostNum > 9.75f)
        {
            powerType = PlayerController.PowerType.tempStun;
            score *= 3;
            anim.runtimeAnimatorController = animators[4];
        }
    }

    protected override void Update()
    {
        base.Update();

        if (rb.linearVelocity.x > 0.75f)
        {
            anim.SetFloat("MoveX", 1);

        }
        else if (rb.linearVelocity.x < -0.75f)
        {
            anim.SetFloat("MoveX", -1);
        }
        else
        {
            anim.SetFloat("MoveX", 0);
        }

        if (rb.linearVelocity.y > 0.75f)
        {
            anim.SetFloat("MoveY", 1);
        }
        else if (rb.linearVelocity.y < -0.75f)
        {
            anim.SetFloat("MoveY", -1);
        }
        else
        {
            anim.SetFloat("MoveY", 0);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject other = collision.gameObject;

        if (other.CompareTag("Player"))
        {
            PlayerController script = other.GetComponent<PlayerController>();

            CheckPowerup(other.GetComponent<PlayerController>());

            WaveSpawner.Instance.DestroyEntity(gameObject, 0f);
        }
    }

    /// <summary>
    /// It just gets the other playercontroller script and turns pType into the ghosts respective power type
    /// </summary>
    /// <param name="other">its the player controller's script that you want to chagne</param>
    private void CheckPowerup(PlayerController other)
    {
        Debug.Log(powerType);

        if (powerType == PlayerController.PowerType.none)
        {
            other.PickUpGhost(powerType, false);
        }
        else
        {
            other.PickUpGhost(powerType, true);
        }
    }

    public override void Attack()
    {

    }

    // allows the ghost buster to pull ghosts into it
    public void Pull(Vector2 force)
    {
        rb.linearVelocity = force;
    }
}
