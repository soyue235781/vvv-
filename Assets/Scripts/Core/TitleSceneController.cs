using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class TitleSceneController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";

    private GUIStyle titleStyle;
    private GUIStyle subtitleStyle;
    private GUIStyle buttonStyle;
    private bool isLoading;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            StartGame();
        }
    }

    private void OnGUI()
    {
        EnsureStyles();

        Color previousColor = GUI.color;
        GUI.color = new Color(0.035f, 0.045f, 0.06f, 1f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previousColor;

        float width = Mathf.Min(560f, Screen.width * 0.82f);
        float left = (Screen.width - width) * 0.5f;
        float centerY = Screen.height * 0.44f;

        GUI.Label(new Rect(left, centerY - 150f, width, 100f), "VVV-", titleStyle);
        GUI.Label(new Rect(left, centerY - 55f, width, 44f), "ROGUE SWORD", subtitleStyle);

        GUI.enabled = !isLoading;
        if (GUI.Button(new Rect(left, centerY + 35f, width, 64f), "START GAME", buttonStyle))
        {
            StartGame();
        }

        if (GUI.Button(new Rect(left, centerY + 115f, width, 52f), "QUIT", buttonStyle))
        {
            Application.Quit();
        }

        GUI.enabled = true;
    }

    public void StartGame()
    {
        if (isLoading || string.IsNullOrWhiteSpace(gameSceneName))
        {
            return;
        }

        isLoading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    private void EnsureStyles()
    {
        int baseSize = Mathf.Clamp(Screen.height / 38, 18, 36);

        titleStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        titleStyle.fontSize = baseSize + 28;
        titleStyle.normal.textColor = new Color(0.95f, 0.96f, 1f);

        subtitleStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        subtitleStyle.fontSize = baseSize;
        subtitleStyle.normal.textColor = new Color(0.9f, 0.28f, 0.25f);

        buttonStyle ??= new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        buttonStyle.fontSize = Mathf.Max(18, baseSize - 2);
    }
}
