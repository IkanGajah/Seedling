using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour 
{
    private enum EnemyType {
        Normal = 0,
        Tanky = 1,
        Flying = 2,
        Human = 3
    }

    [SerializeField] private GameObject[] enemyPrefab;
    [SerializeField] private Transform treeTarget; 
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField] private bool allowNormal = true;
    [SerializeField] private bool allowTanky = true;
    [SerializeField] private bool allowFlying = false;
    [SerializeField] private bool allowHuman = false;

    [SerializeField] private bool spawnHumanAsFinalBoss = false; // Scene 2 ajah
    [SerializeField] private int maxSpawns = 0;                  // 0 = unlimited
    [SerializeField] private bool winWhenHumansAreDefeated = false;
    private int aliveHumans = 0;
    private bool humanSpawned = false;
    private int spawnCount = 0;

    private int[] flyingSpawnPointIndices = new int[] { 0, 3 };

    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private bool isFirstSpawn = true;

    private void Start() {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine() {
        while (true) {
            if (maxSpawns > 0 && spawnCount >= maxSpawns) yield break;
            if (GameManager.Instance.IsFinalWave()) 
                yield return new WaitForSeconds(spawnInterval / 2);
            else
                yield return new WaitForSeconds(spawnInterval);
            while (TutorialManager.HoldEnemySpawns) yield return null;
            SpawnEnemy();
            isFirstSpawn = false;
        }
    }

    private void SpawnEnemy() {
        if (enemyPrefab == null || enemyPrefab.Length == 0 || treeTarget == null || spawnPoints == null || spawnPoints.Length == 0) return;
        
        EnemyType? chosenType = ChooseEnemyType();
        if (!chosenType.HasValue) return;

        if (!TryGetPrefab(chosenType.Value, out GameObject prefabToSpawn)) return;

        int spawnPointIndex = GetRandomSpawnPointIndex(chosenType.Value);
        if (spawnPointIndex == -1) return;

        Vector3 spawnPosition = spawnPoints[spawnPointIndex].position;
        GameObject spawnedEnemy = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

        spawnCount++;

        if (chosenType.Value == EnemyType.Human && spawnHumanAsFinalBoss)
            humanSpawned = true;

        if (chosenType.Value == EnemyType.Human)    
        {
            aliveHumans++;
            EnemyHealth health = spawnedEnemy.GetComponentInChildren<EnemyHealth>();
            if (health != null)
                health.OnEnemyDied += Health_OnEnemyDied;
            else
                Debug.LogWarning("EnemySpawner: the Human prefab has no EnemyHealth, so its death can't end the game.", spawnedEnemy);
        }

        EnemyMovement movement = spawnedEnemy.GetComponent<EnemyMovement>();
        if (movement != null) {
            movement.SetTarget(treeTarget);
        }
    }

    private void Health_OnEnemyDied(object sender, System.EventArgs e)
    {
        EnemyHealth health = (EnemyHealth)sender;
        health.OnEnemyDied -= Health_OnEnemyDied;
        aliveHumans--;

        bool spawnsFinished = spawnHumanAsFinalBoss || maxSpawns <= 0 || spawnCount >= maxSpawns;
        if (!winWhenHumansAreDefeated || aliveHumans > 0 || !spawnsFinished) return;
        GameManager.Instance.Win();
    }

    private EnemyType? ChooseEnemyType() {
        if (spawnHumanAsFinalBoss)
        {
            if (!humanSpawned && GameManager.Instance.IsFinalWave() && HasPrefab(EnemyType.Human))
                return EnemyType.Human;

            if (humanSpawned || GameManager.Instance.IsFinalWave())
                return null; // pas bos muncul, mob lain ga spawn
        }

        List<EnemyType> candidates = new List<EnemyType>();

        if (allowNormal && HasPrefab(EnemyType.Normal))
            candidates.Add(EnemyType.Normal);

        if (allowTanky && !isFirstSpawn && HasPrefab(EnemyType.Tanky))
            candidates.Add(EnemyType.Tanky);

        if (allowFlying && HasPrefab(EnemyType.Flying))
            candidates.Add(EnemyType.Flying);
        
        if (allowHuman && HasPrefab(EnemyType.Human))
            candidates.Add(EnemyType.Human);

        if (candidates.Count == 0) return null;

        return candidates[Random.Range(0, candidates.Count)];
    }

    private int GetRandomSpawnPointIndex(EnemyType type) {
        List<int> validIndices = new List<int>();

        for (int i = 0; i < spawnPoints.Length; i++) {
            bool isFlyingPoint = IsFlyingSpawnPoint(i);

            if (type == EnemyType.Flying) {
                if (isFlyingPoint) validIndices.Add(i);
            } else {
                if (!isFlyingPoint) validIndices.Add(i);
            }
        }

        if (validIndices.Count == 0) return -1;

        return validIndices[Random.Range(0, validIndices.Count)];
    }

    private bool IsFlyingSpawnPoint(int spawnPointIndex) {
        if (flyingSpawnPointIndices == null) return false;

        for (int i = 0; i < flyingSpawnPointIndices.Length; i++) {
            if (flyingSpawnPointIndices[i] == spawnPointIndex) return true;
        }

        return false;
    }

    private bool HasPrefab(EnemyType type) {
        int index = (int)type;
        return enemyPrefab != null && index < enemyPrefab.Length && enemyPrefab[index] != null; 
    }

    private bool TryGetPrefab(EnemyType type, out GameObject prefab) {
        if (HasPrefab(type)) {
            prefab = enemyPrefab[(int)type];
            return true;
        }

        prefab = null;
        return false;
    }
}
