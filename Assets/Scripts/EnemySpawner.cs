using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]

    public class Wave
    {
        public GameObject[] enemies;
        public int enemyCount;
        public float spawnDelay;
    }

    [SerializeField] Wave[] waves;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] float waveCooldown = 1f;
    [SerializeField] LevelManager levelManager;

    private Wave currentWave;
    private int currentWaveIndex = 0;
    private Transform targetPlayer;
    private bool waveEnded = false;

    // Start is called before the first frame update
    void Start()
    {
        targetPlayer = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(StartNextWave(currentWaveIndex));
    }

    IEnumerator StartNextWave(int index)
    {
        yield return new WaitForSeconds(waveCooldown);
        StartCoroutine(SpawnWave(index));
    }

    IEnumerator SpawnWave(int index)
    {
        currentWave = waves[index];

        for (int i = 0; i < currentWave.enemyCount; i++)
        {
            if (!targetPlayer)
            {
                yield break; // Stops wave spawning if player dies.
            }

            GameObject randomEnemy = currentWave.enemies[Random.Range(0, currentWave.enemies.Length)];
            Transform randomSpot = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject newEnemy = Instantiate(randomEnemy, randomSpot.position, randomSpot.rotation) as GameObject;
            newEnemy.transform.parent = transform;


            if (i == currentWave.enemyCount - 1)
            {
                waveEnded = true;
            }
            else
            {
                waveEnded = false;
            }

            yield return new WaitForSeconds(currentWave.spawnDelay);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (waveEnded == true
            && GameObject.FindGameObjectsWithTag("MeleeEnemy").Length == 0
            && GameObject.FindGameObjectsWithTag("RangedEnemy").Length == 0
            && GameObject.FindGameObjectsWithTag("Boss").Length == 0)
        {
            waveEnded = false;

            if (currentWaveIndex + 1 < waves.Length)
            {
                currentWaveIndex++;
                StartCoroutine(StartNextWave(currentWaveIndex));
            }
            else
            {
                levelManager.Victory();
            }
        }
    }
}
