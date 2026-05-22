using UnityEngine;

public class CombatDebugController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private BuildTagTracker buildTagTracker;
    [SerializeField] private AugmentManager augmentManager;
    [SerializeField] private AugmentOfferGenerator offerGenerator;

    [Header("Enemy Spawn")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform enemySpawnPoint;

    [Header("Augment Test")]
    [SerializeField] private AugmentDefinition selectedAugment;

    [Header("Keys")]
    [SerializeField] private KeyCode toggleInvulnerableKey = KeyCode.F1;
    [SerializeField] private KeyCode spawnEnemyKey = KeyCode.F2;
    [SerializeField] private KeyCode logTagsKey = KeyCode.F3;
    [SerializeField] private KeyCode giveAugmentKey = KeyCode.F4;
    [SerializeField] private KeyCode logOffersKey = KeyCode.F5;

    private void Awake()
    {
        if (playerStats == null)
        {
            playerStats = FindFirstObjectByType<PlayerStats>();
        }

        if (buildTagTracker == null)
        {
            buildTagTracker = FindFirstObjectByType<BuildTagTracker>();
        }

        if (augmentManager == null)
        {
            augmentManager = FindFirstObjectByType<AugmentManager>();
        }

        if (offerGenerator == null)
        {
            offerGenerator = FindFirstObjectByType<AugmentOfferGenerator>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleInvulnerableKey))
        {
            TogglePlayerInvulnerable();
        }

        if (Input.GetKeyDown(spawnEnemyKey))
        {
            SpawnEnemy();
        }

        if (Input.GetKeyDown(logTagsKey))
        {
            buildTagTracker?.LogCurrentTags();
        }

        if (Input.GetKeyDown(giveAugmentKey))
        {
            GiveSelectedAugment();
        }

        if (Input.GetKeyDown(logOffersKey))
        {
            offerGenerator?.LogDummyOffers();
        }
    }

    [ContextMenu("Toggle Player Invulnerable")]
    public void TogglePlayerInvulnerable()
    {
        if (playerStats == null)
        {
            return;
        }

        playerStats.SetInvulnerable(!playerStats.IsInvulnerable);
        UnityEngine.Debug.Log($"Player invulnerable: {playerStats.IsInvulnerable}");
    }

    [ContextMenu("Spawn Enemy")]
    public void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            UnityEngine.Debug.LogWarning("CombatDebugController has no enemy prefab.");
            return;
        }

        Vector3 position = enemySpawnPoint != null ? enemySpawnPoint.position : transform.position;
        Instantiate(enemyPrefab, position, Quaternion.identity);
    }

    [ContextMenu("Give Selected Augment")]
    public void GiveSelectedAugment()
    {
        if (augmentManager == null || selectedAugment == null)
        {
            UnityEngine.Debug.LogWarning("Assign AugmentManager and selected augment before giving an augment.");
            return;
        }

        augmentManager.AddAugment(selectedAugment);
    }
}
