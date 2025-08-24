using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour, IDamageable
{
    [Header("Player Properties")]
    [SerializeField] float defaultPlayerSpeed;
    private float playerSpeed;
    [SerializeField] Camera cam;
    private UnityEngine.Vector2 movementDir;
    private Rigidbody2D rb;
    private SpriteRenderer rend;
    private BoxCollider2D col;
    private Animator anim;
    public int maxHealth = 1;
    [HideInInspector] public int Health { get; set; }
    [SerializeField] float damageRecoveryTime;
    [SerializeField] float damageFlashIntervals;
    public bool canTakeDamage = true;
    public UnityEvent died;

    [Header("Projectile")]
    [SerializeField] Sprite[] sprites;

    [Tooltip("Write the KEY of the projectile in the pool (it has to be exact)")]
    [SerializeField] string projectileKey;
    [SerializeField] float defaultLaunchForce;
    private float launchForce;
    [SerializeField] Transform spawnTranform;
    [SerializeField] float DefaultCoolDownTime;
    private float coolDownTime;
    private bool isShooting = false;
    private bool canShoot = true;
    private UnityEngine.Vector3 mousePos;

    [Header("Ghost Powers")]
    [SerializeField] float maxGhostTime;
    private float currentGhostTime;
    private bool isInOneShot = false;
    float GetGhostTimePercent() => currentGhostTime / maxGhostTime;
    Coroutine oneShotCoroutine;
    public enum PowerType
    {
        none = 0,
        speed = 1,
        fastFireRate = 2,
        tempStun = 3,
        invincible = 4
    }
    [SerializeField] List<Color> ghostPowerColors;
    public PowerType pType = PowerType.speed;
    private bool isGhostActive = false;
    [Space]
    [Tooltip("Give a percentage. ex: 1.5 = 1.5 times the default amount")]
    [SerializeField] float speedIncrease;
    [Tooltip("Give a percentage. ex: 1.5 = the default amount divided by 1.5")]
    [SerializeField] float fireRateIncrease;
    [Tooltip("Give a percentage. ex: 1.5 = 1.5 times the default amount")]
    [SerializeField] float projectileSpeedIncrease;
    [Tooltip("Its the max time to stun enemies for - the min is 0")]
    [SerializeField] float maxStunTime = 5;
    [Tooltip("Its the max time to be invincable for - the min is 0")]
    float minStunTime = 1f;
    [SerializeField] float maxInvincibleTime = 5;

    [Header("UI Elements")]
    [SerializeField] GameObject ghostBar;
    private Material barMat;
    [SerializeField] GameObject ghostFill;

    [Header("Misc")]
    [SerializeField] DamageFlash damageFlash;
    public bool IsLocked { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //gets rigidbody
        rend = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        barMat = ghostBar.GetComponent<SpriteRenderer>().material;

        currentGhostTime = 0;

        coolDownTime = DefaultCoolDownTime;
        launchForce = defaultLaunchForce;
        playerSpeed = defaultPlayerSpeed;
        Health = maxHealth;

        SwitchAnim();
        SwitchGhostSliderColor();
    }

    void Update()
    {
        if (isGhostActive && pType != PowerType.none)
        {
            if (!isInOneShot)
            {
                currentGhostTime = Mathf.Clamp(currentGhostTime - Time.deltaTime, 0, maxGhostTime);//clamping the values bc it makes me feel safe
                if (currentGhostTime <= 0 && pType != PowerType.invincible && pType != PowerType.tempStun) //If no more ghost time - then end ghost ability
                {
                    EndGhostAbility();
                }
            }
        }

        barMat.SetFloat("_PercentageFill", GetGhostTimePercent()); //Sets the percent of the slider to fill

        if (rb.linearVelocity.magnitude <= 1)
        {
            anim.SetBool("IsWalking", false);
        }
        else
        {
            anim.SetBool("IsWalking", true);

            if (rb.linearVelocity.x > 5)
            {
                anim.SetFloat("DirectionX", 1);
            }
            else if (rb.linearVelocity.x < -5)
            {
                anim.SetFloat("DirectionX", -1);
            }
            else
            {
                anim.SetFloat("DirectionX", 0);
            }

            if (rb.linearVelocity.y > 5)
            {
                anim.SetFloat("DirectionY", 1);
            }
            else if (rb.linearVelocity.y < -5)
            {
                anim.SetFloat("DirectionY", -1);
            }
            else
            {
                anim.SetFloat("DirectionY", 0);
            }
        }
    }

    void FixedUpdate()
    {
        // If we're locked, don't do movement
        if (IsLocked)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = movementDir * playerSpeed; //sets the velocity of the player in the direction of input
    }

    void OnDisable() //just avoids weird coroutine shananagins
    {
        if (shootingCoroutine != null)
        {
            StopCoroutine(shootingCoroutine);
            shootingCoroutine = null;
        }
    }
    public void OnHit(int damage) //OUCH damage - this method just lets the player take damage
    {
        Debug.Log("OUCH IM HIT");
        if (canTakeDamage)
        {
            SoundManager.Instance.playPlayerHit();
            canTakeDamage = false;
            Health = Mathf.Clamp(Health - damage, 0, maxHealth);//clamp makes me feel safe
            damageFlash.BeginFlash();


            if (Health <= 0)
            {
                died?.Invoke(); //Invoke died unity event
            }

            StartCoroutine(DamageRecievedCooldown(damageRecoveryTime)); //call both coroutines the first one is to do the bool logic and the second one is to get the damage flash
            //StartCoroutine(IFrameVisual(damageFlashIntervals)); // We have a different animation now!
        }
    }

    //Player Actions
    void OnMove(InputValue value) //This is from the player input system and activates when player tries to move
    {
        movementDir = value.Get<UnityEngine.Vector2>();
    }
    private Coroutine shootingCoroutine; //This lil guy is what we use to shoot the bullets
    void OnAttack(InputValue value) //When isShooting is true, the Shoot() method begins shooting
    {
        if (IsLocked)
        {
            return;
        }

        if (value.isPressed)
        {
            if (shootingCoroutine == null)
            {
                isShooting = true;
                shootingCoroutine = StartCoroutine(Shooting());
            }
        }
        else
        {
            isShooting = false;
        }
    }
    void OnGhostAbility(InputValue value) //gets called when player trys to activate ghost mode
    {
        if (value.isPressed) //happens when button is initially pressed
        {
            StartGhostAbility();
        }
        else //for when player releases ability
        {
            if (pType != PowerType.tempStun && pType != PowerType.invincible)
                EndGhostAbility();
        }
    }


    void StartGhostAbility()//Starts the ghost ability with the specific ability type
    {
        isGhostActive = true;
        SwitchAnim();

        switch (pType)
        {
            case PowerType.none:
                return;
            case PowerType.speed:
                SoundManager.Instance.playPowerUp();
                playerSpeed *= speedIncrease;
                col.excludeLayers = LayerMask.GetMask("Obstacle");

                break;
            case PowerType.fastFireRate:
                SoundManager.Instance.playPowerUp();
                coolDownTime /= fireRateIncrease;
                launchForce *= speedIncrease;
                break;
            case PowerType.tempStun:
                if (currentGhostTime == 0 || isInOneShot)
                {
                    return;
                }

                GameObject[] mandEnemies = GameObject.FindGameObjectsWithTag("MandatoryEnemy");
                GameObject[] nonMandEnemies = GameObject.FindGameObjectsWithTag("NonMandatoryEnemy");
                foreach (GameObject obj in mandEnemies)
                {
                    obj.GetComponent<AbstractEntity>().isStunned = true;
                    // some type of enemy anim / indicator that they're stunned
                }
                foreach (GameObject obj in nonMandEnemies)
                {
                    obj.GetComponent<AbstractEntity>().isStunned = true;
                    // some type of enemy anim / indicator that they're stunned
                }
                SoundManager.Instance.playStun();
                oneShotCoroutine = StartCoroutine(DoOneShotGhostAbility(GetGhostTimePercent() * (maxStunTime - minStunTime) + minStunTime));

                currentGhostTime = 0;
                StartCoroutine(ShakeCam());
                break;
            case PowerType.invincible:
                if (currentGhostTime == 0 || isInOneShot)
                {
                    SoundManager.Instance.playPowerUp();
                    return;
                }

                canTakeDamage = false;
                oneShotCoroutine = StartCoroutine(DoOneShotGhostAbility(GetGhostTimePercent() * maxInvincibleTime));
                StartCoroutine(IFrameVisual(damageFlashIntervals));

                currentGhostTime = 0;
                StartCoroutine(ShakeCam());
                break;
        }
    }
    void EndGhostAbility()//Ends ghost ability depending on what abillity the player is using
    {
        switch (pType)
        {
            case PowerType.none:
                break;
            case PowerType.speed:
                playerSpeed = defaultPlayerSpeed;
                col.excludeLayers = LayerMask.GetMask("Nothing");
                break;
            case PowerType.fastFireRate:
                coolDownTime = DefaultCoolDownTime;
                launchForce = defaultLaunchForce;
                break;
            case PowerType.tempStun:
                GameObject[] mandEnemies = GameObject.FindGameObjectsWithTag("MandatoryEnemy");
                GameObject[] nonMandEnemies = GameObject.FindGameObjectsWithTag("NonMandatoryEnemy");
                foreach (GameObject obj in mandEnemies)
                {
                    obj.GetComponent<AbstractEntity>().isStunned = false;
                    // some type of enemy anim / indicator that they're stunned
                }
                foreach (GameObject obj in nonMandEnemies)
                {
                    obj.GetComponent<AbstractEntity>().isStunned = false;
                    // some type of enemy anim / indicator that they're stunned
                }
                break;
            case PowerType.invincible:
                canTakeDamage = true;
                break;
        }

        isGhostActive = false;

        if (oneShotCoroutine != null)
        {
            StopCoroutine(oneShotCoroutine);
            oneShotCoroutine = null;
            isInOneShot = false;
        }

        SwitchAnim();
    }

    /// <summary>
    /// Switches the ghost ability and uses it if the player is in ghost State
    /// I did however make the woopsie of setting pType directly in the other script and not through this script so make sure you do it here
    /// </summary>
    /// <param name="powerType">Its just the power type you want to switch to</param>
    void SwitchGhostAbility(PowerType powerType)
    {
        if (pType == powerType)
            return;

        EndGhostAbility();

        pType = powerType;

        SwitchGhostSliderColor();
    }

    public void PickUpGhost(PowerType powerType, bool updatePower)
    {
        SoundManager.Instance.playGhostCollected();
        if (powerType == PowerType.none)
        {
            currentGhostTime = Mathf.Clamp(currentGhostTime + maxGhostTime / 10, 0, maxGhostTime); //Clamp makes me feel safe (but also this clamp is very important)
        }
        else
        {
            currentGhostTime = Mathf.Clamp(currentGhostTime + maxGhostTime / 4, 0, maxGhostTime);
        }

        if (updatePower)
            SwitchGhostAbility(powerType);
    }

    void SwitchAnim()//All it does it change the animation integer - which is connected to the animationController - to change the animation
    {
        if (!isGhostActive)
        {
            anim.SetInteger("GhostState", (int)PowerType.none);
            return;
        }

        switch (pType)
        {
            case PowerType.none:
                anim.SetInteger("GhostState", (int)PowerType.none);
                break;
            case PowerType.speed:
                anim.SetInteger("GhostState", (int)PowerType.speed);
                break;
            case PowerType.fastFireRate:
                anim.SetInteger("GhostState", (int)PowerType.fastFireRate);
                break;
            case PowerType.tempStun:
                anim.SetInteger("GhostState", (int)PowerType.tempStun);
                break;
            case PowerType.invincible:
                anim.SetInteger("GhostState", (int)PowerType.invincible);
                break;
        }
    }
    void SwitchGhostSliderColor()//Switches color based on what power type the player has
    {
        switch (pType)
        {
            case PowerType.none:
                barMat.color = ghostPowerColors[0];

                break;
            case PowerType.speed:
                barMat.color = ghostPowerColors[1];

                break;
            case PowerType.fastFireRate:
                barMat.color = ghostPowerColors[2];

                break;
            case PowerType.tempStun:
                barMat.color = ghostPowerColors[3];

                break;
            case PowerType.invincible:
                barMat.color = ghostPowerColors[4];

                break;
        }
    }


    /// <summary>
    /// Ok so this is a little weird but the way it works is that it is a normal coroutine that just repeats when being held
    /// and then when its released it waits for the same duration that it would normaly before the player can shoot again
    /// </summary>
    /// <returns></returns>
    IEnumerator Shooting()
    {
        while (isShooting)
        {
            if (canShoot)
            {
                canShoot = false;

                GameObject proj = PoolManager.instance.GetItem(projectileKey); //Gets item from pool
                proj.transform.position = spawnTranform.position; //sets position

                proj.GetComponent<SpriteRenderer>().sprite = sprites[UnityEngine.Random.Range(0, sprites.Length)];

                Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>(); //Gets rigidbody

                mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue()); //Find rotation and direction to shoot
                UnityEngine.Vector2 dir = mousePos - transform.position;

                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; //calculates for the rotation
                proj.transform.rotation = UnityEngine.Quaternion.Euler(0, 0, angle);

                proj.SetActive(true);
                projRb.AddForce(dir.normalized * launchForce); //shoots projectile

                SoundManager.Instance.playGhostAttack();

                yield return new WaitForSeconds(coolDownTime);

                canShoot = true;
            }
            else
            {
                yield return null;
            }
        }
        shootingCoroutine = null;
    }
    IEnumerator DamageRecievedCooldown(float noDamgeTime)//Adds cooldown to not take damage to quickly agains
    {
        yield return new WaitForSeconds(noDamgeTime);

        canTakeDamage = true;
    }
    IEnumerator DoOneShotGhostAbility(float time)
    {
        Debug.Log(time);

        isInOneShot = true;
        yield return new WaitForSeconds(time);

        isInOneShot = false;
        EndGhostAbility();
    }
    IEnumerator IFrameVisual(float time) //It will go back and forth between enabling and disabling the renderer until you can take damage again
    {
        while (!canTakeDamage)
        {
            rend.enabled = true;

            yield return new WaitForSeconds(time);

            rend.enabled = false;

            yield return new WaitForSeconds(time);
        }

        rend.enabled = true; //enable renderer at the end to make sure it is on
    }

    /// <summary>
    /// Ok so this is a little fun thing that I did
    /// </summary>
    /// <param name="duration">This is the total duration of the camera shake</param>
    /// <param name="magnitude">This is the magnitude of the camera shake - the max distance it travels from the center</param>
    /// <param name="shakeInterval"> How long is each shake</param>
    /// <returns></returns>
    IEnumerator ShakeCam(float duration = 0.2f, float magnitude = 0.2f, float shakeInterval = 0.05f)
    {
        GameObject cam = GameObject.FindGameObjectWithTag("MainCamera");
        Vector3 origPos = cam.transform.position;

        float tElapsed = 0;
        Vector3 currentPos = origPos;

        while (tElapsed < duration)//This is for all shakes and stops when its been shaking for the duration of the value of duration
        {
            Vector3 targetPoint = new Vector3(UnityEngine.Random.Range(-1, 1), UnityEngine.Random.Range(-1, 1), 0) + origPos;

            float tempTime = 0;

            while (tempTime < shakeInterval && tElapsed < duration)
            {
                cam.transform.localPosition = Vector3.Lerp(cam.transform.localPosition, targetPoint, tempTime / shakeInterval);

                tempTime += Time.deltaTime;
                tElapsed += Time.deltaTime;
                yield return null;
            }

            currentPos = targetPoint;
        }
        //Lock in and go back to start Pos - this is the final shake to return to the original
        float newTempTime = 0;
        while (newTempTime < shakeInterval)
        {
            cam.transform.localPosition = Vector3.Lerp(cam.transform.localPosition, origPos, newTempTime / shakeInterval);

            newTempTime += Time.deltaTime;
            yield return null;
        }

        cam.transform.localPosition = origPos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // check for collision with an enemy
        if (collision.gameObject.CompareTag("MandatoryEnemy") || collision.gameObject.CompareTag("NonMandatoryEnemy"))
        {
            // make sure they're not locked
            if (collision.gameObject.GetComponent<AbstractEntity>().IsLocked())
            {
                return;
            }
            OnHit(999);
        }
    }

    public void SetLock(bool toLock)
    {
        IsLocked = toLock;
        Debug.Log(IsLocked);
        if (toLock)
        {
            isShooting = false;
        }
    }
}