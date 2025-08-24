using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // stores the height and width of the play area so other classes can access them
    [SerializeField] private float playAreaWidth;
    [SerializeField] private float playAreaHeight;
    [SerializeField] private float safeSpawnRadius = 1; // the distance between each spawning area 
    [SerializeField] private float playerSpawnProtectionRadius = 5; // only ghosts can spawn in this area, not enemies
    private int totalScore;
    public enum State
    {
        Title,
        Tutorial,
        Loading,
        Game,
        Dead,
        TrueDead,
        End
    }

    State state = State.Title;
    // represents how fast the fade happens
    [SerializeField] private float proportionFadePerSecond = 2f;
    [SerializeField] private float fadeStep = 0.02f; 

    private void Awake()
    {
        // if the current instance hasn't been assigned, that means this object is the first instance of this class.
        if (instance == null)
        {
            // Set the instance to this object.
            instance = this;

            // Make this object persistent until the game ends.
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // if the instance already exist and it's not this object
            if (instance != this)
            {
                // destroy this one
                Destroy(gameObject);
            }
        }
    }

    public void Start()
    {
        // instantiate the hashset of positions
        WaveStorage.InitiateSpawnPositions(
            playAreaWidth,
            playAreaHeight,
            safeSpawnRadius);
    }


    // Draw gizmo to show the play area
    void OnDrawGizmos()
    {
        // set a color
        Gizmos.color = Color.grey;

        // draw the play area
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(playAreaWidth, playAreaHeight, 0));

        // draw the player protected space
        Gizmos.DrawWireSphere(Vector3.zero, playerSpawnProtectionRadius);
    }

    //Switching scenes
    public void EnterTitleScene()
    {
        state = State.Title;
        SceneManager.LoadScene("TitleScene");
        SoundManager.Instance.PlayTitleTheme();
    }

    public void EnterTutorial()
    {
        state = State.Tutorial;
        StartCoroutine(HandleTutorial());
    }

    IEnumerator HandleTutorial()
    {
        // play an animation to exit
        bool done = false;
        while (!done)
        {
            done = UIManager.instance.FadeOut(proportionFadePerSecond * fadeStep);
            yield return new WaitForSeconds(fadeStep);
        }

        SceneManager.LoadScene("Tutorial Scene");

        // fade back in
        done = false;
        while (!done)
        {
            done = UIManager.instance.FadeIn(proportionFadePerSecond * fadeStep);
            yield return new WaitForSeconds(fadeStep);
        }

        yield return new WaitUntil(() => SceneManager.GetActiveScene().name.Equals("Tutorial Scene"));

        // Wait for player to read (FIX LATER?) 
        yield return new WaitForSeconds(2f);

        // this calls its own fade out
        EnterGameScene();
    }

    public void EnterGameScene()
    {
        state = State.Game;
        totalScore = 0; // reset score
        StartCoroutine(WaitForGameScene());
    }

    IEnumerator WaitForGameScene()
    {
        // play an animation to exit
        bool done = false;
        while (!done)
        {
            done = UIManager.instance.FadeOut(proportionFadePerSecond * fadeStep);
            yield return new WaitForSeconds(fadeStep);
        }

        SceneManager.LoadScene("GameScene");

        yield return new WaitUntil(() => SceneManager.GetActiveScene().name.Equals("GameScene"));
        WaveManager.Instance.StartNewWave();
    }

    public void EnterWinScene()
    {
        state = State.End;
    }
    public void EnterLoseScene()
    {
        state = State.End;
        StartCoroutine(WaitForLoseScreen());
    }

    IEnumerator WaitForLoseScreen()
    {
        // get the player
        GameObject player = GameObject.Find("Player");
        // lock them so they don't continue playing
        player.GetComponent<PlayerController>().SetLock(true);

        // freeze the enemies to play animations
        WaveSpawner.Instance.LockEnemies();

        // play the death animation
        player.GetComponent<PlayerDeathScript>().StartDeathAnim();

        Debug.Log("wait for renderr");
        // get the player's sprite renderer so we can wait for it to be disappeared
        SpriteRenderer renderer = player.GetComponent<SpriteRenderer>();
        yield return new WaitUntil(() => !renderer.enabled);

        // play an animation to exit
        bool done = false;
        while (!done)
        {
            Debug.Log("Actively trying to fade out");
            done = UIManager.instance.FadeOut(proportionFadePerSecond * fadeStep);
            yield return new WaitForSeconds(fadeStep);
        }

        SceneManager.LoadScene("LoseScene");

        yield return new WaitUntil(() => SceneManager.GetActiveScene().name.Equals("LoseScene"));
        HighScoreManager highScoreManager = GameObject.Find("HighScoreManager").GetComponent<HighScoreManager>();
        highScoreManager.SaveHighScore();
        highScoreManager.UpdateScores();
        SoundManager.Instance.PlayScoreTheme();
    }

    // FUNCTIONS THAT GET VARIABLES
    public float GetPlayAreaHeight()
    {
        return playAreaHeight;
    }

    public float GetPlayAreaWidth()
    {
        return playAreaWidth;
    }

    public float GetSafeSpawnRadius()
    {
        return safeSpawnRadius;
    }
    public void setAreaWidth(float newWidth)
    {
        playAreaWidth = newWidth;
    }
    public void setAreaHeight(float newHeight)
    {
        playAreaHeight = newHeight;
    }

    public float GetPlayerSpawnProtectionRadius()
    {
        return playerSpawnProtectionRadius;
    }

    public void AddScore(int points)
    {
        totalScore += points;
        UIManager.instance.changeUI();
    }

    public int GetScore()
    {
        return totalScore;
    }

    // Returns a float that multiplies the speed of the enemy. This number grows as waves increase
    public float GetEnemySpeed()
    {
        // scrapped feature
        // // we use the display wave because it represents the total number of waves completed
        // return (WaveManager.Instance.DisplayWave * .1f) + 1f;

        return 1f;
    }
}
