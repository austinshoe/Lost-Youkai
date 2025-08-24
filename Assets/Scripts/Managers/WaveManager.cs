using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaveManager : MonoBehaviour
{
    // makes the Instance read-only for other classes
    public static WaveManager Instance { get; private set; }

    public WaveSpawner.Environment CurrentEnvironment { get; private set; } // stores which environment this wave is in
    public int CurrentWave { get; private set; } // stores which wave we're on
    public int DisplayWave { get; private set; } // shows how many waves have elapsed for UI purposes
    [SerializeField] private float enemyDelay = 1.5f; // the amount of time, in seconds, the enemies stand still
    [SerializeField] private int minLoopWave = 5; // when we loop, we'll jump to this wave
    Scene prevScene;
    // represents how fast the fade happens
    [SerializeField] private float proportionFadePerSecond = 2f;
    // represents how often we trigger a frame step
    // higher numbers mean less often and less smooth
    [SerializeField] private float fadeStep = 0.02f;

    private void Awake()
    {
        // singleton code
        // if the current instance hasn't been assigned, that means this object is the first instance of this class.
        if (Instance == null)
        {
            // Set the instance to this object.
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        CurrentWave = 0;
        CurrentEnvironment = WaveSpawner.Environment.NoEnvironment; // this forces our environment to change in the first load
    }

    public void StartNewWave()
    {
        IncrementWave();
        UIManager.instance.changeUI();
        StartCoroutine(HandleWaveStart());
        
    }

    private void IncrementWave()
    {
        CurrentWave++;
        DisplayWave++;
        if (CurrentWave > WaveStorage.GetMaxWaves())
        {
            CurrentWave = minLoopWave;
        }
    }

    IEnumerator HandleWaveStart()
    {
        PoolManager.instance.ReturnAllItems();
        // prevent the player from moving
        GameObject player = GameObject.Find("Player");
        player.GetComponent<PlayerController>().SetLock(true);

        // play an animation to exit
        bool done = false;
        while (!done)
        {
            done = UIManager.instance.FadeOut(proportionFadePerSecond * fadeStep);
            yield return new WaitForSeconds(fadeStep);
        }

        // Pick an environment to use
        WaveSpawner.Environment newEnvironment = (WaveSpawner.Environment)Random.Range(0, 5);
        Debug.Log("Current Environment:" + CurrentEnvironment.ToString());
        Debug.Log("New Environment:" + newEnvironment.ToString());

        // if they're different, we need to switch
        if (newEnvironment != CurrentEnvironment)
        {
            CurrentEnvironment = newEnvironment;
            Debug.Log("Changed Environment:" + CurrentEnvironment.ToString());

            //updates the background music
            SoundManager.Instance.PlayBG(CurrentEnvironment);

            //Remove previous scene if it is valid
            if (prevScene.IsValid() && prevScene.isLoaded)
            {
                AsyncOperation unloadScene = SceneManager.UnloadSceneAsync(prevScene);
                Debug.Log("Scucess");


                yield return new WaitUntil(() => unloadScene.isDone); //Unload scene before doing anything else to avoid having scenes overlapp
            }

            // this function handles switching variables to match the new scene
            SwitchEnvironment();
        }

        // Spawn in the player
        player.GetComponent<PlayerDeathScript>().ResetPosition();
        player.GetComponent<PlayerController>().canTakeDamage = false;

        // Spawn in the enemies
        WaveSpawner.Instance.SpawnNewWave(CurrentWave);

        // play an animation to enter
        done = false;
        while (!done)
        {
            done = UIManager.instance.FadeIn(proportionFadePerSecond * fadeStep);
            yield return new WaitForSeconds(fadeStep);
        }

        // Unlock the player    
        player.GetComponent<PlayerController>().SetLock(false);

        yield return new WaitForSeconds(enemyDelay);
        GameObject.Find("Player").GetComponent<PlayerController>().canTakeDamage = true;

        // just in case we're still flashing, turn that off
        player.GetComponent<DamageFlash>().ForceEndFlash();
        SpriteRenderer renderer = player.GetComponent<SpriteRenderer>();
        Color color = renderer.color; // just in case run this again
        color.a = 1f; // turn the opacity back to full
        renderer.color = color;

        yield return null;
    }

    public void ResetWave()
    {
        StartCoroutine(HandleWaveReset());
    }

    IEnumerator HandleWaveReset()
    {
        PoolManager.instance.ReturnAllItems();
        // get the player
        GameObject player = GameObject.Find("Player");
        // lock them so they don't continue playing
        player.GetComponent<PlayerController>().SetLock(true);

        // freeze the enemies to play animations
        WaveSpawner.Instance.LockEnemies();

        // play the death animation
        player.GetComponent<PlayerDeathScript>().StartDeathAnim();

        // get the player's sprite renderer so we can wait for it to be disappeared
        SpriteRenderer renderer = player.GetComponent<SpriteRenderer>();
        yield return new WaitUntil(() => !renderer.enabled);

        // fade to black
        bool done = false;
        while (!done)
        {
            done = UIManager.instance.FadeOut(proportionFadePerSecond * fadeStep);
            yield return new WaitForSeconds(fadeStep);
        }

        // bring the player back in
        renderer.enabled = true;
        Color color = renderer.color;
        color.a = 1f; // turn the opacity back to full
        renderer.color = color;

        // bring the player back to 0,0
        player.GetComponent<PlayerDeathScript>().ResetPosition();

        // bring the enemies back to their positions
        WaveSpawner.Instance.RestartWave();

        // fade back in
        done = false;
        while (!done)
        {
            done = UIManager.instance.FadeIn(proportionFadePerSecond * fadeStep);
            yield return new WaitForSeconds(fadeStep);
        }

        // UNLOCK PLAYER
        player.GetComponent<PlayerController>().SetLock(false);

        // just in case we're still flashing, turn that off
        player.GetComponent<DamageFlash>().ForceEndFlash();
        color = renderer.color; // just in case run this again
        color.a = 1f; // turn the opacity back to full
        renderer.color = color;

        yield return null;
    }

    public void WaveEnd()
    {
        WaveSpawner.Instance.ClearStragglers();
        StartNewWave();
    }

    public float GetEnemyDelay()
    {
        return enemyDelay;
    }

    public void SwitchEnvironment()
    {
        // Adjust the playing area to match the new environment
        switch (CurrentEnvironment)
        {
            case (WaveSpawner.Environment.CherryBlossom):
                SceneManager.LoadScene("AddForestScene", LoadSceneMode.Additive);
                prevScene = SceneManager.GetSceneByName("AddForestScene");

                GameManager.instance.setAreaHeight(20);
                GameManager.instance.setAreaWidth(43);
                break;
            case (WaveSpawner.Environment.Urban):
                SceneManager.LoadScene("AddUrbanScene", LoadSceneMode.Additive);
                prevScene = SceneManager.GetSceneByName("AddUrbanScene");

                GameManager.instance.setAreaHeight(25);
                GameManager.instance.setAreaWidth(36);
                break;
            case (WaveSpawner.Environment.Seaside):
                SceneManager.LoadScene("AddSeasideScene", LoadSceneMode.Additive);
                prevScene = SceneManager.GetSceneByName("AddSeasideScene");

                GameManager.instance.setAreaHeight(25);
                GameManager.instance.setAreaWidth(36);
                break;
            case (WaveSpawner.Environment.water):
                SceneManager.LoadScene("AddWaterScene", LoadSceneMode.Additive);
                prevScene = SceneManager.GetSceneByName("AddWaterScene");

                GameManager.instance.setAreaHeight(20);
                GameManager.instance.setAreaWidth(36);
                break;
            case (WaveSpawner.Environment.graveyard):
                SceneManager.LoadScene("AddGraveyardScene", LoadSceneMode.Additive);
                prevScene = SceneManager.GetSceneByName("AddGraveyardScene");

                GameManager.instance.setAreaHeight(20);
                GameManager.instance.setAreaWidth(36);
                break;
        }

        // Recompile the spawning areas
        float width = GameManager.instance.GetPlayAreaWidth();
        float height = GameManager.instance.GetPlayAreaHeight();
        float safeSpace = GameManager.instance.GetSafeSpawnRadius();
        WaveStorage.InitiateSpawnPositions(width, height, safeSpace);
    }
}
