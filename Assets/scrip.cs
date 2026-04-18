using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] prefabs; // Array of objects to spawn
    public float spawnInterval = 2f; // Time between spawns
    public float spawnDistance = 10f; // Distance in front of the player

    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        InvokeRepeating("SpawnObject", 0f, spawnInterval);
    }

    void SpawnObject()
    {
        // Randomly select a prefab
        GameObject obj = prefabs[Random.Range(0, prefabs.Length)];
        // Spawn the object in front of the player
        Vector3 spawnPosition = new Vector3(player.position.x + spawnDistance, 0, 0);
        Instantiate(obj, spawnPosition, Quaternion.identity);
    }
}