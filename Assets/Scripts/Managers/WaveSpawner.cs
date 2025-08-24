using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using EntityType = WaveStorage.EntityType;
using Vector2 = UnityEngine.Vector2;

/// <summary>
/// Provides a public function to spawn a new wave and internal logic handling the creation of the enemy objects.
/// This manager does not need to persist across scenes.
/// </summary>
public class WaveSpawner : MonoBehaviour
{
    // makes the Instance read-only for other classes
    public static WaveSpawner Instance { get; private set; }

    // the different prefabs our waves will spawn
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private GameObject ghostBusterPrefab;
    [SerializeField] private GameObject dronePrefab;
    [SerializeField] private GameObject droneMakerPrefab;
    [SerializeField] private GameObject tankPrefab;
    [SerializeField] private GameObject tankMakerPrefab;
    [SerializeField] private GameObject soldierPrefab;

    public int EnemiesRemaining; // stores the amount of MANDATORY enemies remaining
    public Environment CurrentEnvironment { get; private set; } // stores which environment this wave is in

    // each wave, we set this to a new copy of all spawn positions, and then remove positions as we spawn
    private HashSet<UnityEngine.Vector2> spawnPositions;
    private HashSet<GameObject> entities = new HashSet<GameObject>();

    public enum Environment
    {
        CherryBlossom,
        Seaside,
        Urban,
        water,
        graveyard,
        NoEnvironment
    }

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
    }

    /// <summary>
    /// Spawns entities around the screen for a specific wave. 
    /// </summary>
    /// <param name="waveNum">What wave to spawn. WaveManager does not keep tally of which wave we're on.</param>
    public void SpawnNewWave(int waveNum)
    {
        // Get the list of things we need to spawn
        Dictionary<EntityType, int> wave = WaveStorage.GetWave(waveNum);

        // Get the positions we can spawn them in
        spawnPositions = WaveStorage.GetSpawnPositions();

        // call SpawnEntityType on each of the different entity types
        // the order determines priority for finding spots
        SpawnEntityType(ghostPrefab, wave[EntityType.Ghost]);
        SpawnEntityType(obstaclePrefab, wave[EntityType.Obstacle]);
        SpawnEntityType(ghostBusterPrefab, wave[EntityType.GhostBuster]);
        SpawnEntityType(dronePrefab, wave[EntityType.Drone]);
        SpawnEntityType(droneMakerPrefab, wave[EntityType.DroneMaker]);
        SpawnEntityType(tankPrefab, wave[EntityType.Tank]);
        SpawnEntityType(tankMakerPrefab, wave[EntityType.TankMaker]);
        SpawnEntityType(soldierPrefab, wave[EntityType.Soldier]);
    }

    public void RestartWave()
    {
        // Convert the set of enemies we have to an array
        GameObject[] entityArray = entities.ToArray();

        // get the set of valid positions
        spawnPositions = WaveStorage.GetSpawnPositions();

        // iterate through the array and handle each entity
        foreach (GameObject entity in entityArray)
        {
            // lock the entity
            entity.GetComponent<AbstractEntity>().Lock();

            // get a position to teleport them to
            // the bool is whether we allow the position to be near the player
            Vector2 newPos = GetRandomPosition(entity.CompareTag("Ghost"));

            // teleport them to the new random location
            entity.transform.position = newPos;
        }
    }

    /// <summary>
    /// Spawns a number of a type of entity at random locations
    /// </summary>
    /// <param name="type">What type of entity to spawn.</param>
    /// <param name="num">How many of that entity to spawn.</param>
    private void SpawnEntityType(GameObject type, int num)
    {
        for (int i = 0; i < num; i++)
        {
            // pick a location and create an entity there
            // the location is guarenteed to be safe to spawn in because GetRandomPosition only returns safe spawns
            UnityEngine.Vector3 position = GetRandomPosition(type == ghostPrefab); // the type == ghostprefab only lets ghost spawn near player

            // if we're out of locations, break and throw an error
            // we put this inbetween the getPos and the spawn so that if an entity used up all the spawn locations
            // then we know and it won't create the entity
            if (spawnPositions.Count == 0)
            {
                Debug.Log("entity failed to spawn due to a lack of positions");
                return;
            }

            // create the enemy
            GameObject newEntity = SpawnEnemy(type, position);
            newEntity.GetComponent<AbstractEntity>().Lock(); //disable entity movement until later
        }
    }

    /// <summary>
    /// Spawns one enemy at the specified position. Important for keeping the enemy count consistent.
    /// </summary>
    /// <param name="entity">What type of entity to spawn.</param>
    /// <param name="position">Where to spawn the entity.</param>
    public GameObject SpawnEnemy(GameObject entity, UnityEngine.Vector3 position)
    {
        GameObject newEntity = Instantiate(entity, position, new UnityEngine.Quaternion());
        entities.Add(newEntity);

        // confirm that the entity isn't one of the three that don't increase enemy count
        // then increase the enemy count
        if (!(entity.Equals(ghostPrefab) || entity.Equals(obstaclePrefab) || entity.Equals(ghostBusterPrefab)))
        {
            EnemiesRemaining++;
        }

        return newEntity;
    }

    /// <summary>
    /// Picks a random valid location to spawn in
    /// </summary>
    /// <returns>Returns the randomly selected location</returns>
    private UnityEngine.Vector3 GetRandomPosition(bool allowNearPlayer)
    {
        float protectedRadius = GameManager.instance.GetPlayerSpawnProtectionRadius();
        UnityEngine.Vector2 pos;
        do
        {
            // get the amount of positions
            int count = spawnPositions.Count;

            // if we're out of positions, then we break
            // the code that spawns the entity will know we are out of positions and act accordingly
            if (count == 0)
            {
                pos = UnityEngine.Vector2.zero;
                break;
            }

            // pick a random position from the hashSet
            int index = Random.Range(0, count);
            pos = spawnPositions.ElementAt(index);

            // we don't want to let anyone else spawn here
            // I'm allowed to do this because of a clever little thing where ghosts, the only entity allowed to spawn
            // in places near the player, are first to be created
            // therefore, we can remove a position near the player, even if we're not going to use it
            // because all the entities who would use it have already been created
            spawnPositions.Remove(pos);
        }
        // If the distance between the pos we selected and 0,0 (where the player spawns)
        // is less than the radius the player gets for protection
        // and we're not allowed to be near the player
        // then pick a new position
        while (UnityEngine.Vector2.Distance(pos, UnityEngine.Vector2.zero) < protectedRadius && !allowNearPlayer);

        return pos;
    }

    public void DestroyEntity(GameObject entity, float delay, bool increaseScore)
    {
        // we move the if check here so that I can finish deleting the entity before calling the wave over stuff
        bool isMandatory = entity.CompareTag("MandatoryEnemy");

        if (increaseScore)
        {
            GameManager.instance.AddScore(entity.GetComponent<AbstractEntity>().GetScore());
        }
        entities.Remove(entity);
        entity.GetComponent<AbstractEntity>().Die(delay);

        // if the entity is mandatory (not one of these three) then we subtract it from the list of remaining enemies
        if (isMandatory)
        {
            EnemiesRemaining--;
            if (WaveOver())
            {
                // call the WaveManager to let it know and clean things up
                WaveManager.Instance.WaveEnd();
            }
        }
    }

    public void DestroyEntity(GameObject entity, float delay)
    {
        DestroyEntity(entity, delay, true);
    }

    public void DestroyEntity(GameObject entity)
    {
        DestroyEntity(entity, 0f, true);
    }

    public bool WaveOver()
    {
        return EnemiesRemaining == 0;
    }


    [SerializeField] private float spawnCubeDisplaySize = 0.2f; // how big of a cube to draw to represent each space  
    // draws the spawn areas
    private void OnDrawGizmos()
    {
        if (GameManager.instance == null)
        {
            return;
        }
        // get the game manager stats
        float width = GameManager.instance.GetPlayAreaWidth();
        float height = GameManager.instance.GetPlayAreaHeight();
        float spawnR = GameManager.instance.GetSafeSpawnRadius();

        // set a color
        Gizmos.color = Color.blue;

        // draw the positions
        spawnPositions ??= WaveStorage.GetSpawnPositions();
        UnityEngine.Vector3 size = new UnityEngine.Vector3(spawnR, spawnR, 1);

        // loop through and draw g  izmos
        foreach (UnityEngine.Vector2 pos in spawnPositions)
        {
            Gizmos.DrawCube(pos, size * spawnCubeDisplaySize);
        }
    }

    public void ClearStragglers()
    {
        GameObject[] stragglers = entities.ToArray();

        foreach (GameObject entity in stragglers)
        {
            Destroy(entity, 0.1f);
        }

        entities.Clear();
    }

    public void LockEnemies()
    {
        // Convert the set of enemies we have to an array
        GameObject[] entityArray = entities.ToArray();

        // iterate through the array and lock each entity
        foreach (GameObject entity in entityArray)
        {
            // lock the entity
            // this will lock the entity until they get sent a temp lock request
            entity.GetComponent<AbstractEntity>().PermanentLock(); 
        }
    }
}
