using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages object pooling by instantiating all necessary pooled objects and supplying them to requesting components.
/// This manager does not need to persist across scenes.
/// </summary>
public class PoolManager : MonoBehaviour
{
    public static PoolManager instance;

    // Check if this object is the only instance in the scene. (Singleton)
    private void Awake() //make it a singleton
    {
        // if the current instance hasn't been assigned, that means this object is the first instance of this class.
        if (instance == null)
        {
            // Set the instance to this object.
            instance = this;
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

    // Projectiles to create and the pools to hold each type of projectile
    [Header("PlayerProjectiles")]
    [SerializeField] GameObject PlayerProjectile;
    [SerializeField] int numOfPlayerProjectiles;
    [Space]
    [Header("Enemy Projectiles")]
    [SerializeField] GameObject tankProjectile;
    [SerializeField] int numOfTankprojetiles;
    [Space]
    [SerializeField] GameObject droneProjectiles;
    [SerializeField] int numOfDroneProjectiles;

    /// im getting all gameobjects from the dictionary
    /// the string is the key that I use to acces it from other scripts
    /// and then the list is the actual object pool which we put all gameobjects
    /// when using it, use this line of code: GameObject obj = PoolManager.instance.GetItem(Key);
    /// only when return something to the pool do you put in the specific GameObject.
    /// (i hope this makes sense)
    Dictionary<string, List<GameObject>> ObjectPoolsDictionary = new Dictionary<string, List<GameObject>>();

    /// <summary>
    /// Initialize the pool
    /// </summary>
    void Start()
    {
        CreateObjectPool("playerProjectile", PlayerProjectile, numOfPlayerProjectiles);//use this line of code in start to make a new pool
        CreateObjectPool("TankProjectile", tankProjectile, numOfTankprojetiles);
        CreateObjectPool("DroneProjectile", droneProjectiles, numOfDroneProjectiles);
    }

    /// <summary>
    /// Creates the object pool by instantiating objects and placing them into the container.
    /// </summary>
    /// <param name="key">What you will use to get object from different scripts.</param>
    /// <param name="obj">The GameObject that you want in that pool.</param>
    /// <param name="count">The number of objects to include in the pool.</param>
    public void CreateObjectPool(string key, GameObject obj, int count)
    {
        ObjectPoolsDictionary.Add(key, new List<GameObject>()); //adds pool to dictionary

        for (int i = 0; i < count; i++) //goes through and instantiates all objects in the pool and adds to List which is in dictionary
        {
            GameObject newObj = Instantiate(obj);
            newObj.SetActive(false);
            ObjectPoolsDictionary[key].Add(newObj);
        }
    }

    /// <summary>
    /// Get a object from the pool if one is available.
    /// </summary>
    /// <returns>Return a bullet if one is available; otherwise, intantiates one.</returns>
    /// MAKE SURE TO SET THE OBJET TO ACTIVE AFTER USING (i keep forgetting to do this)
    public GameObject GetItem(string key)
    {
        foreach (var i in ObjectPoolsDictionary[key]) //checks for any inactive objects, and if so, returns it
        {
            if (!i.activeSelf)
            {
                return (i);
            }
        }

        //If no object can be taken from pool, spawn a new one and add it to the pool
        GameObject toSpawn = ObjectPoolsDictionary[key][0];
        GameObject curObj = Instantiate(toSpawn);
        curObj.SetActive(true);
        ObjectPoolsDictionary[key].Add(curObj);

        return curObj;
    }

    /// <summary>
    /// returns the object to the pool
    /// MAKE SURE TO RESET OBJET BEFORE PUTTING IT BACK INTO POOL - could be reset vel or other variables
    /// </summary>
    /// <param name="obj"> GameObject that you want to return </param>
    public void ReturnItem(GameObject obj)
    {
        obj.SetActive(false);
    }

    public void ReturnAllItems()
    {
        foreach (var var in ObjectPoolsDictionary)
        {
            List<GameObject> list = var.Value;
            foreach (var i in list)
            {
                if (i.activeSelf)
                {
                    i.SetActive(false);
                }
            }
        }
    }
}