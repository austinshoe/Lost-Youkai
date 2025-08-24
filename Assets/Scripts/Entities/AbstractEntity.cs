using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Provides a base for the rest of the entity scripts to inherit from.
/// </summary>
public abstract class AbstractEntity : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int maxHealth; // health upon spawning in
    [Tooltip("This is just kinda saying if the enemy should use the health system")]
    [SerializeField] bool canDie = true;
    public int Health { get; set; }

    [Header("AI Navigation")]
    protected GameObject targetObject;
    protected Vector3 targetPoint;
    [Tooltip("Closest Distance that the enemy will get to its target")]
    [SerializeField] float closestDistance;
    [Tooltip("Speed")]
    [SerializeField] float Speed;
    [Tooltip("Is the enemy going to attack before reaching its closest point to the target")]
    [SerializeField] bool attackAtDistance;
    [Tooltip("its the distance to check for obstacles that are in the enemy's path")]
    [SerializeField] float avoidDistance;
    [Tooltip("The length between attacks after starting to attack")]
    [SerializeField] float attackDelay;
    Coroutine attackCoroutine;
    [Tooltip("This tells the enemy how strong they should turn to avoid the enemy (This should probably be very high)")]
    [SerializeField] float avoidStrength = 1f;
    [HideInInspector] public bool isStunned = false;
    [SerializeField] LayerMask avoidLayerMask;

    // makes other enemies apply a force to push this entity away (Avoid clumping)
    [SerializeField] private bool shouldAvoidEnemies = true;
    private const float enemyAvoidDist = 2f; // the maximum distance at which enemies will affect each other 
    private const float enemyAvoidForce = 5f; // the force with which enemies push this entity, if enabled
    [SerializeField] protected int score;

    enum targetPointType //Different types of enemy behavior
    {
        player,
        ghost,
        corner,
        random,
        none
    }
    [Tooltip("Changes the kind of enemy behaviour")]
    [SerializeField] targetPointType pointType;

    [Tooltip("Animation")]
    protected Animator anim;

    protected Rigidbody2D rb;
    private Vector2 targetDirection;
    SpriteRenderer rend;
    protected bool isRight = false;
    [SerializeField] private bool isLocked; // locked enemies cannot move

    void Awake()//Sets max health and gets rigidbody component
    {
        Health = maxHealth;

        rb = GetComponent<Rigidbody2D>();

        isLocked = false;
    }

    protected virtual void Start()
    {
        if (attackAtDistance) //if you can attack at a distance, then start the coroutine that lasts until enemy dies
        {
            StartCoroutine(delayStart());
        }

        rend = GetComponent<SpriteRenderer>();

        if (rend == null)
        {
            rend = GetComponentInChildren<SpriteRenderer>();
        }

        anim = GetComponent<Animator>();

        SetTarget();
    }

    public void OnHit(int damage)
    {
        if (!canDie) return;

        // reduce the health of the entity
        Health = Mathf.Clamp(Health - damage, 0, maxHealth);//clamp makes me feel safe
        SoundManager.Instance.playHitEnemy();
        // check for kill
        if (Health <= 0)
        {
            if (WaveSpawner.Instance != null)
            {
                WaveSpawner.Instance.DestroyEntity(gameObject);

            }
            else
            {
                GameManager.instance.AddScore(score);
                Destroy(gameObject);
            }
        }
    }

    protected virtual void Update()
    {
        if (isRight && rb.linearVelocity.x < 0)
        {
            rend.flipX = false;
            isRight = false;
            OnSpriteFlip(false);
        }
        else if (!isRight && rb.linearVelocity.x > 0)
        {
            rend.flipX = true;
            isRight = true;
            OnSpriteFlip(true);
        }
    }
    protected virtual void FixedUpdate()
    {
        if (targetObject != null) //It calls the method which updates the gameObject position - its only for tracking targets not points
        {
            UpdateGameObjectPosition(targetObject);
        }

        UpdateTargetDirection(); //Changes the direction to target
        AvoidObstacles();
        SetVelocity(); //Sets velocity to target
        rb.linearVelocity *= GameManager.instance.GetEnemySpeed(); // increase speed relative to wave count

        //LinearizeMovement();

        if (shouldAvoidEnemies)
        {
            AvoidEnemies();
        }
    }

    /// <summary>
    /// Goes through point types and switches depending on which one
    /// if the pointType is player or ghost it sets the targetObject to what its looking for 
    /// and if its not those then it sets the targetPoint
    /// 
    /// if TargetObject is set it goes through another method in FixedUpdate that calculates for where it is and updates its position every frame
    /// if TargetObject is null then it skipps that FixedUpdate method and only re-sets the targetPoint after reaching the destination
    /// </summary>
    protected void SetTarget()
    {
        switch (pointType)
        {
            case (targetPointType.player):
                targetObject = GameObject.Find("Player");
                break;
            case (targetPointType.corner):
                bool valid = false;
                while (!valid)
                {
                    // pick a random corner
                    float xCorner = GameManager.instance.GetPlayAreaWidth() / 2;
                    float yCorner = GameManager.instance.GetPlayAreaHeight() / 2;
                    int num = UnityEngine.Random.Range(0, 4);
                    switch (num)
                    {
                        case (0):
                            targetPoint = new Vector3(xCorner, yCorner, 0);
                            break;

                        case (1):
                            targetPoint = new Vector3(xCorner, -yCorner, 0);
                            break;

                        case (2):
                            targetPoint = new Vector3(-xCorner, yCorner, 0);
                            break;

                        case (3):
                            targetPoint = new Vector3(-xCorner, -yCorner, 0);
                            break;
                    }

                    // check if that corner is valid
                    valid = Vector2.Distance(transform.position, targetPoint) > closestDistance;
                }
                break;
            case (targetPointType.ghost):
                GameObject[] ghosts = GameObject.FindGameObjectsWithTag("Ghost");
                // if out of ghosts, switch target to random
                if (ghosts.Length == 0)
                {
                    pointType = targetPointType.random;
                    targetPoint = transform.position;
                }
                else
                {
                    targetObject = ghosts[UnityEngine.Random.Range(0, ghosts.Length)];
                }
                break;
            case (targetPointType.random):
                float x = UnityEngine.Random.Range(-GameManager.instance.GetPlayAreaWidth() / 2, GameManager.instance.GetPlayAreaWidth() / 2);
                float y = UnityEngine.Random.Range(-GameManager.instance.GetPlayAreaHeight() / 2, GameManager.instance.GetPlayAreaHeight() / 2);
                targetPoint = new Vector3(x, y, 0);

                break;
        }
    }
    void UpdateGameObjectPosition(GameObject gameObject) //If targetObject is not null - then do this method to calculate its position
    {
        targetPoint = gameObject.transform.position;
    }
    public abstract void Attack(); //Attack method for children

    //Movement
    void UpdateTargetDirection() //Updates the direction to the target
    {
        targetDirection = (targetPoint - transform.position).normalized;
    }
    /// <summary>
    /// Sets the velocity
    /// I decided to make both the player and the enemies move by setting velocity instead of using forces
    /// this is because I feel like it makes the game seem more retro and feel more like Robotron
    /// </summary>
    private void SetVelocity()
    {
        if (pointType == targetPointType.none || isStunned || isLocked)
        {
            rb.linearVelocity = Vector3.zero;
            anim.SetBool("Is Walking", false);

            return;
        }


        if (targetObject != null)
        {
            if (Vector3.Distance(targetObject.transform.position, transform.position) <= closestDistance)
            {
                rb.linearVelocity = Vector2.zero;
                anim.SetBool("Is Walking", false);
                if (!attackAtDistance)
                {
                    attackCoroutine = StartCoroutine(startAttack(true));
                }
            }
            else
            {
                rb.linearVelocity = targetDirection * Speed;
                anim.SetBool("Is Walking", true);
                return;
            }
        }
        else
        {
            rb.linearVelocity = targetDirection * Speed;
            anim.SetBool("Is Walking", true);
            if (Vector3.Distance(targetPoint, transform.position) <= closestDistance)
            {
                if (!attackAtDistance)
                {
                    rb.linearVelocity = Vector2.zero;
                    anim.SetBool("Is Walking", false);
                    attackCoroutine = StartCoroutine(startAttack(true));
                }

                SetTarget();
            }
            else
            {
                if (attackCoroutine != null)
                {
                    StopCoroutine(attackCoroutine);
                    attackCoroutine = null;
                }
            }
        }
    }
    /// <summary>
    /// This was actually more simple than I thought it was going to be
    /// but it does a little circle cast to see if something is in the way
    /// then it get the perpendicular direction to the normal of the hit surface
    /// then it checks to see what direction it should be moving due to the dot product and switches the direction if it needs to
    /// then it changes the target direction through a little Vector2.Lerp to change how much the movmenet of the object changes
    /// although through some testing avoidStrength should be very high because I don't want the enemy walking through walls
    /// and then BOOM DONE
    /// </summary>
    private void AvoidObstacles()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, targetDirection, avoidDistance, avoidLayerMask);

        if (hit.collider != null)
        {
            Vector2 avoidDir = Vector2.Perpendicular(hit.normal).normalized;

            if (Vector2.Dot(avoidDir, rb.linearVelocity) < 0)//check which direction to move (i hate doing math)
            {
                avoidDir = -avoidDir;
            }

            targetDirection = Vector2.Lerp(targetDirection, avoidDir, avoidStrength).normalized; //Changes the direction of
        }
    }

    // applies a force on this entity to push it away from nearby enemies
    private void AvoidEnemies()
    {
        // get all nearby enemies
        GameObject[] nearbyEnemies = GameObject.FindGameObjectsWithTag("MandatoryEnemy");

        // for each enemy, apply a force away from them
        foreach (GameObject enemy in nearbyEnemies)
        {
            // calculate the distance between us and the entity
            Vector2 dist = transform.position - enemy.transform.position;

            // if the enemy is too far away, ignore them
            if (dist.magnitude > enemyAvoidDist)
            {
                continue;
            }

            // creates a value between 0 and 1 that represents how close we are, then multiplies that by the overall force
            float force = (enemyAvoidDist - dist.magnitude) / enemyAvoidDist * enemyAvoidForce;
            dist.Normalize();
            // now apply that force to the entity
            rb.linearVelocity += dist * force;
        }
    }

    private void LinearizeMovement()
    {
        // get velocity
        Vector2 vel = rb.linearVelocity;

        if (Math.Abs(vel.x) >= Math.Abs(vel.y))
        {
            vel.y = 0;
        }
        else
        {
            vel.x = 0;
        }

        rb.linearVelocity = vel;
    }

    protected IEnumerator startAttack(bool doOnce)//Start the tank attacking
    {
        if (doOnce)
        {
            Attack();
        }
        else
        {
            while (true)
            {
                if (!isStunned && !isLocked)
                {
                    Attack();
                }

                yield return new WaitForSeconds(attackDelay);
            }
        }
    }

    IEnumerator delayStart()
    {
        yield return new WaitUntil(() => didStart);

        if (attackAtDistance) //if you can attack at a distance, then start the coroutine that lasts until enemy dies
        {
            attackCoroutine = StartCoroutine(startAttack(false));
        }
    }

    public int GetScore()
    {
        return score;
    }

    // makes the entity unable to move for a known amount of time
    public void Lock()
    {
        StartCoroutine(LockRoutine());
    }

    // locks the entity until they get sent a normal lock request
    public void PermanentLock()
    {
        isLocked = true;
    }

    public bool IsLocked()
    {
        return isLocked;
    }

    IEnumerator LockRoutine()
    {
        isLocked = true;

        yield return new WaitForSeconds(WaveManager.Instance.GetEnemyDelay());

        isLocked = false;

        yield return null;
    }

    protected virtual void OnSpriteFlip(bool isRight)
    {

    }

    public void Die(float delay)
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        Destroy(gameObject, delay);
    }
}
