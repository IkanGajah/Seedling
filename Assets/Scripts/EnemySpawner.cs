using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour 
{
    [SerializeField] private GameObject[] enemyPrefab;
    [SerializeField] private Transform treeTarget; 
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField]private float spawnInterval = 2f;

    private void Start() {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine() {
        while (true) {
            if (GameManager.Instance.IsFinalWave()) 
                yield return new WaitForSeconds(spawnInterval / 2);
            else
                yield return new WaitForSeconds(spawnInterval);
            SpawnEnemy();
        }
    }

    private void SpawnEnemy() {
        if (enemyPrefab == null || treeTarget == null) return;

        int randomSpawnPoint = Random.Range(0, spawnPoints.Length);
        Vector3 spawnPosition = spawnPoints[randomSpawnPoint].position;
        GameObject spawnedEnemy;

        if (randomSpawnPoint == 0 || randomSpawnPoint == 3)
        {
            spawnedEnemy = Instantiate(enemyPrefab[2], spawnPosition, Quaternion.identity);
        }
        else
        {
            int randomEnemy = Random.Range(0, enemyPrefab.Length - 1);
            spawnedEnemy = Instantiate(enemyPrefab[randomEnemy], spawnPosition, Quaternion.identity);
        }

        EnemyMovement movement = spawnedEnemy.GetComponent<EnemyMovement>();
        if (movement != null) {
            movement.SetTarget(treeTarget);
        }
    }
}