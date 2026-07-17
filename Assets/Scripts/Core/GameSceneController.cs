using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class GameSceneController : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private string gameOverSceneName = "GameOver";
    [SerializeField, Min(0f)] private float gameOverDelay = 0.9f;

    private Coroutine gameOverRoutine;

    private void Awake()
    {
        Time.timeScale = 1f;
        playerStats ??= FindFirstObjectByType<PlayerStats>();
    }

    private void OnEnable()
    {
        if (playerStats != null)
        {
            playerStats.OnDied += HandlePlayerDied;
        }
    }

    private void OnDisable()
    {
        if (playerStats != null)
        {
            playerStats.OnDied -= HandlePlayerDied;
        }
    }

    private void HandlePlayerDied()
    {
        if (gameOverRoutine == null)
        {
            gameOverRoutine = StartCoroutine(LoadGameOverRoutine());
        }
    }

    private IEnumerator LoadGameOverRoutine()
    {
        yield return new WaitForSecondsRealtime(gameOverDelay);

        Time.timeScale = 1f;
        if (!string.IsNullOrWhiteSpace(gameOverSceneName))
        {
            SceneManager.LoadScene(gameOverSceneName);
        }
    }
}
