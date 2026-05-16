
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    //Singleton
    public static SpawnManager Instance { get; private set; }

    [Header("Spawn")]
    public List<GameObject> obstaclePrefabs;
    public float startDelay = 2f;
    public float spawnInterval = 1.7f;
    public Transform spawnPoint;
    
    [Header("Game Over")]
    public bool IsGameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InvokeRepeating(nameof(SpawnObstacle), startDelay , spawnInterval);
    }

    private void Update()
    {
        if (IsGameOver)
        {
            CancelInvoke(nameof(SpawnObstacle));
        }        
    }

    void SpawnObstacle()
    {
        if(!IsGameOver && obstaclePrefabs.Count > 0)
        {
            //Escolher um obstáculo aleatório
            int index = Random.Range(0, obstaclePrefabs.Count);
            GameObject obstacleEscolhido = obstaclePrefabs[index];

            //Spawnar
            Instantiate(obstacleEscolhido, spawnPoint.position, spawnPoint.rotation);
        }
    }

}
