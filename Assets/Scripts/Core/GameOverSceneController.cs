using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class GameOverSceneController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private string titleSceneName = "Title";

    private GUIStyle titleStyle;
    private GUIStyle hintStyle;
    private GUIStyle buttonStyle;
    private bool isLoading;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.R))
        {
            LoadScene(gameSceneName);
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            LoadScene(titleSceneName);
        }
    }

    private void OnGUI()
    {
        EnsureStyles();

        Color previousColor = GUI.color;
        GUI.color = new Color(0.04f, 0.035f, 0.045f, 1f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previousColor;

        float width = Mathf.Min(560f, Screen.width * 0.82f);
        float left = (Screen.width - width) * 0.5f;
        float centerY = Screen.height * 0.44f;

        GUI.Label(new Rect(left, centerY - 130f, width, 90f), "GAME OVER", titleStyle);
        GUI.Label(new Rect(left, centerY - 42f, width, 34f), "The sword falls. The next run awaits.", hintStyle);

        GUI.enabled = !isLoading;
        if (GUI.Button(new Rect(left, centerY + 35f, width, 64f), "RETRY", buttonStyle))
        {
            LoadScene(gameSceneName);
        }

        if (GUI.Button(new Rect(left, centerY + 115f, width, 52f), "TITLE", buttonStyle))
        {
            LoadScene(titleSceneName);
        }

        GUI.enabled = true;
    }

    private void LoadScene(string sceneName)
    {
        if (isLoading || string.IsNullOrWhiteSpace(sceneName))
        {
            return;
        }

        isLoading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private void EnsureStyles()
    {
        int baseSize = Mathf.Clamp(Screen.height / 38, 18, 36);

        titleStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        titleStyle.fontSize = baseSize + 22;
        titleStyle.normal.textColor = new Color(0.96f, 0.24f, 0.22f);

        hintStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter
        };
        hintStyle.fontSize = Mathf.Max(16, baseSize - 4);
        hintStyle.normal.textColor = new Color(0.75f, 0.78f, 0.84f);

        buttonStyle ??= new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        buttonStyle.fontSize = Mathf.Max(18, baseSize - 2);
    }
}
