using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Stores the waves for the WaveManager to use
/// </summary>
[CreateAssetMenu(fileName = "WaveStorage", menuName = "Scriptable Objects/WaveStorage")]
public class WaveStorage : ScriptableObject
{
    // stores the different entity types for use in the dictionary that represents a wave
    public enum EntityType
    {
        Ghost,
        Obstacle,
        GhostBuster,
        Drone,
        DroneMaker,
        Tank,
        TankMaker,
        Soldier
    }

    /// <summary>
    /// Converts a bunch of ints representing differnet spawn amounts into a dictionary representing a wave.
    /// </summary>
    /// <param name="ghosts">How many ghosts to spawn.</param>
    /// <param name="obstacles">How many obstacles to spawn.</param>
    /// <param name="ghostbusters">How many ghostbusters to spawn.</param>
    /// <param name="drones">How many drones to spawn.</param>
    /// <param name="droneMakers">How many droneMakers to spawn.</param>
    /// <param name="tanks">How many tanks to spawn.</param>
    /// <param name="tankMakers">How many tankMakers to spawn.</param>
    /// <param name="soldiers">How many soliders to spawn.</param>
    /// <returns>Returns a dictionary that represents a wave in its entirety.</returns>
    private static Dictionary<EntityType, int> GetWaveDict(
        int ghosts, int obstacles, int ghostbusters, int drones, int droneMakers, int tanks, int tankMakers, int soldiers)
    {
        // create a dictionary to output, then fill it with information
        Dictionary<EntityType, int> output = new Dictionary<EntityType, int>();
        output[EntityType.Ghost] = ghosts;
        output[EntityType.Obstacle] = obstacles;
        output[EntityType.GhostBuster] = ghostbusters;
        output[EntityType.Drone] = drones;
        output[EntityType.DroneMaker] = droneMakers;
        output[EntityType.Tank] = tanks;
        output[EntityType.TankMaker] = tankMakers;
        output[EntityType.Soldier] = soldiers;

        return output;
    }

    // stores the waves
    private static Dictionary<EntityType, int>[] allWaves = new Dictionary<EntityType, int>[]
    {
        GetWaveDict(0, 0, 0, 0, 0, 0, 0, 0), // UNUSED
        GetWaveDict(1, 5, 0, 0, 0, 0, 0, 10), // wave one
        GetWaveDict(3, 5, 10, 0, 0, 0, 0, 15), // wave two
        GetWaveDict(4, 5, 5, 0, 0, 0, 0, 20), // wave three 
        GetWaveDict(2, 5, 3, 0, 2, 0, 0, 20), // wave four
        GetWaveDict(7, 5, 15, 0, 0, 0, 0, 35), // wave five
        GetWaveDict(3, 5, 7, 0, 5, 0, 0, 25), // wave six
        GetWaveDict(5, 5, 10, 0, 3, 0, 0, 35), // wave seven
        GetWaveDict(5, 5, 6, 0, 0, 0, 0, 40), // wave eight
        GetWaveDict(4, 5, 7, 0, 0, 0, 10, 15), // wave nine
        GetWaveDict(5, 5, 10, 0, 5, 0, 5, 20), // wave ten
        GetWaveDict(6, 5, 12, 0, 15, 0, 0, 30), // wave eleven
        GetWaveDict(8, 5, 20, 0, 0, 0, 0, 40), // wave twelve
        GetWaveDict(6, 5, 12, 0, 4, 0, 15, 30), // wave thirteen
        GetWaveDict(3, 5, 6, 15, 7, 15, 7, 25), // wave fourteen
        GetWaveDict(6, 8, 15, 0, 0, 0, 0, 60), // wave fifteens
        GetWaveDict(10, 10, 30, 20, 4, 20, 4, 0), // wave sixteen
        GetWaveDict(5, 5, 10, 10, 10, 10, 10, 20), // wave seventeen
        GetWaveDict(0, 10, 0, 20, 10, 20, 10, 50), // wave eighteen
        GetWaveDict(5, 10, 10, 0, 0, 0, 0, 70), // wave nineteen
        GetWaveDict(6, 5, 12, 8, 15, 8, 15, 40), // wave twenty
        GetWaveDict(10, 5, 20, 0, 20, 0, 20, 10), // wave twenty one
        GetWaveDict(5, 5, 10, 5, 5, 5, 5, 80), // wave twenty two
        GetWaveDict(6, 5, 10, 0, 0, 0, 0, 100), // wave twenty three
        GetWaveDict(7, 5, 15, 50, 10, 50, 10, 50), // wave twenty four
        GetWaveDict(5, 5, 25, 25, 25, 25, 25, 50), // wave twenty five
    };

    /// <summary>
    /// Returns a specific wave from the wave storage.
    /// </summary>
    /// <param name="wave">Which wave to grab.</param>
    /// <returns>Returns the dictionary which represents the given wave.</returns>
    public static Dictionary<EntityType, int> GetWave(int wave)
    {
        return allWaves[wave];
    }

    // hashset representing all the the possible spawning spaces
    private static HashSet<Vector2> spawnPositions = new HashSet<Vector2>();

    /// <summary>
    /// Initiates the hashset which holds all of the spawning positions
    /// </summary>
    /// <param name="width">Width of the playing area.</param>
    /// <param name="height">Height of the playing area.</param>
    /// <param name="safeSpace">Distance between two spawning points.</param>
    public static void InitiateSpawnPositions(float width, float height, float safeSpace)
    {
        // clear old spawns
        spawnPositions.Clear();

        // Calculate the number of rows and columns
        int cols = (int)Math.Floor(width / safeSpace);
        int rows = (int)Math.Floor(height / safeSpace);

        // calculate offset, so that the positions (which start at 0, 0) instead start at the bottom left
        Vector2 offset = new Vector2((-width / 2) + (safeSpace / 2), (-height / 2) + (safeSpace / 2));

        // loop to create all the spawn positions
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // create a vector to be added to the hashset
                Vector2 newSpawnPosition = new Vector2(c * safeSpace, r * safeSpace) + offset;

                // store it
                spawnPositions.Add(newSpawnPosition);
            }
        }
    }

    public static void DebugSpawnLocations()
    {
        foreach (Vector2 pos in spawnPositions)
        {
            Debug.Log("Spawn at x: " + pos.x + ", y: " + pos.y);
        }
    }

    public static HashSet<Vector2> GetSpawnPositions()
    {
        return new HashSet<Vector2>(spawnPositions);
    }

    public static int GetMaxWaves()
    {
        return allWaves.Length - 1;
    }
}
