using System.Collections;
using UnityEngine;

public class CombatEncounterController : MonoBehaviour
{
    [SerializeField] private PlayerProgression progression;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float respawnDelay = 1.1f;

    private void Awake()
    {
        progression ??= FindFirstObjectByType<PlayerProgression>();
    }

    private void OnEnable()
    {
        EnemyStats.OnAnyEnemyDied += HandleEnemyDied;
    }

    private void OnDisable()
    {
        EnemyStats.OnAnyEnemyDied -= HandleEnemyDied;
    }

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(0.15f);

        if (FindFirstObjectByType<EnemyStats>() == null)
        {
            SpawnEnemy();
        }
    }

    private void HandleEnemyDied(EnemyStats enemy)
    {
        if (enemy == null)
        {
            return;
        }

        progression?.AddExperience(enemy.ExperienceReward);
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSecondsRealtime(respawnDelay);
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            UnityEngine.Debug.LogWarning("CombatEncounterController has no enemy prefab.");
            return;
        }

        Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;
        Instantiate(enemyPrefab, position, Quaternion.identity);
    }
}
