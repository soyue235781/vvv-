using UnityEngine;

public class CombatHealthHUD : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerProgression playerProgression;
    [SerializeField] private EnemyStats trackedEnemy;
    [SerializeField] private float enemyRefreshInterval = 0.2f;

    private StatusEffectController trackedEnemyStatus;
    private GUIStyle healthStyle;
    private GUIStyle statusStyle;
    private float nextEnemyRefreshTime;

    private void Awake()
    {
        playerStats ??= FindFirstObjectByType<PlayerStats>();
        playerProgression ??= FindFirstObjectByType<PlayerProgression>();
        RefreshTrackedEnemy();
    }

    private void Update()
    {
        if (Time.unscaledTime >= nextEnemyRefreshTime || trackedEnemy == null || trackedEnemy.IsDead)
        {
            RefreshTrackedEnemy();
        }
    }

    private void OnGUI()
    {
        if (playerStats == null)
        {
            return;
        }

        EnsureStyles();

        float width = Mathf.Min(430f, Screen.width * 0.38f);
        float height = Mathf.Clamp(Screen.height * 0.035f, 28f, 44f);
        float margin = Mathf.Clamp(Screen.width * 0.018f, 18f, 34f);
        float top = Mathf.Clamp(Screen.height * 0.025f, 18f, 36f);

        Rect playerRect = new Rect(margin, top, width, height);
        DrawHealthBar(playerRect, "PLAYER", playerStats.CurrentHealth, playerStats.MaxHealth, new Color(0.2f, 0.82f, 0.95f));

        if (playerProgression != null)
        {
            Rect experienceRect = new Rect(playerRect.x, playerRect.yMax + 7f, playerRect.width, Mathf.Max(18f, height * 0.58f));
            DrawHealthBar(
                experienceRect,
                $"LEVEL {playerProgression.CurrentLevel}",
                playerProgression.CurrentExperience,
                playerProgression.ExperienceToNextLevel,
                new Color(1f, 0.72f, 0.18f));
        }

        Rect enemyRect = new Rect(Screen.width - margin - width, top, width, height);
        if (trackedEnemy != null && !trackedEnemy.IsDead)
        {
            DrawHealthBar(enemyRect, "ENEMY", trackedEnemy.CurrentHealth, trackedEnemy.MaxHealth, new Color(0.95f, 0.24f, 0.2f));

            int shockStacks = trackedEnemyStatus != null ? trackedEnemyStatus.GetStacks(StatusEffectType.Shock) : 0;
            if (shockStacks > 0)
            {
                GUI.Label(
                    new Rect(enemyRect.x, enemyRect.yMax + 5f, enemyRect.width, 24f),
                    $"SHOCK x{shockStacks}",
                    statusStyle);
            }
        }
        else
        {
            DrawHealthBar(enemyRect, "ENEMY --", 0f, 1f, new Color(0.35f, 0.35f, 0.35f));
        }
    }

    private void RefreshTrackedEnemy()
    {
        nextEnemyRefreshTime = Time.unscaledTime + enemyRefreshInterval;

        EnemyStats[] enemies = FindObjectsByType<EnemyStats>(FindObjectsSortMode.None);
        EnemyStats nearest = null;
        float nearestSqrDistance = float.MaxValue;
        Vector3 playerPosition = playerStats != null ? playerStats.transform.position : Vector3.zero;

        foreach (EnemyStats enemy in enemies)
        {
            if (enemy == null || enemy.IsDead)
            {
                continue;
            }

            float sqrDistance = (enemy.transform.position - playerPosition).sqrMagnitude;
            if (sqrDistance < nearestSqrDistance)
            {
                nearest = enemy;
                nearestSqrDistance = sqrDistance;
            }
        }

        trackedEnemy = nearest;
        trackedEnemyStatus = trackedEnemy != null ? trackedEnemy.GetComponent<StatusEffectController>() : null;
    }

    private void EnsureStyles()
    {
        int fontSize = Mathf.Clamp(Screen.height / 52, 16, 28);

        healthStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        healthStyle.fontSize = fontSize;
        healthStyle.normal.textColor = Color.white;

        statusStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleRight,
            fontStyle = FontStyle.Bold
        };
        statusStyle.fontSize = Mathf.Max(14, fontSize - 2);
        statusStyle.normal.textColor = new Color(1f, 0.9f, 0.15f);
    }

    private void DrawHealthBar(Rect rect, string label, float current, float maximum, Color fillColor)
    {
        Color previousColor = GUI.color;

        GUI.color = new Color(0f, 0f, 0f, 0.85f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);

        Rect inner = new Rect(rect.x + 3f, rect.y + 3f, rect.width - 6f, rect.height - 6f);
        GUI.color = new Color(0.12f, 0.13f, 0.15f, 1f);
        GUI.DrawTexture(inner, Texture2D.whiteTexture);

        float ratio = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
        Rect fill = new Rect(inner.x, inner.y, inner.width * ratio, inner.height);
        GUI.color = fillColor;
        GUI.DrawTexture(fill, Texture2D.whiteTexture);

        GUI.color = Color.white;
        string healthText = $"{label}  {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(maximum)}";
        GUI.Label(rect, healthText, healthStyle);
        GUI.color = previousColor;
    }
}
