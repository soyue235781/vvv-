using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class AugmentSelectionController : MonoBehaviour
{
    [SerializeField] private PlayerProgression progression;
    [SerializeField] private AugmentOfferGenerator offerGenerator;
    [SerializeField] private AugmentManager augmentManager;

    private readonly Queue<int> queuedLevels = new Queue<int>();
    private List<AugmentDefinition> currentOffers = new List<AugmentDefinition>();
    private GUIStyle titleStyle;
    private GUIStyle choiceStyle;
    private GUIStyle hintStyle;
    private float previousTimeScale = 1f;
    private int selectionLevel;
    private PlayerProgression subscribedProgression;

    public bool IsSelecting { get; private set; }

    private void Awake()
    {
        ResolveReferences();
    }

    private void OnEnable()
    {
        ResolveReferences();
        SubscribeToProgression();
    }

    private void Start()
    {
        ResolveReferences();
        SubscribeToProgression();
    }

    private void OnDisable()
    {
        if (subscribedProgression != null)
        {
            subscribedProgression.OnLevelUp -= HandleLevelUp;
            subscribedProgression = null;
        }

        if (IsSelecting)
        {
            Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
            IsSelecting = false;
        }
    }

    private void Update()
    {
        if (!IsSelecting)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            Choose(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            Choose(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            Choose(2);
        }
    }

    private void OnGUI()
    {
        if (!IsSelecting)
        {
            return;
        }

        EnsureStyles();

        Color previousColor = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.78f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previousColor;

        float panelWidth = Mathf.Min(1120f, Screen.width * 0.9f);
        float panelHeight = Mathf.Min(560f, Screen.height * 0.78f);
        Rect panel = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight);

        GUI.color = new Color(0.055f, 0.065f, 0.08f, 0.98f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = previousColor;

        GUI.Label(
            new Rect(panel.x + 24f, panel.y + 18f, panel.width - 48f, 52f),
            $"레벨 {selectionLevel}  -  증강 선택",
            titleStyle);

        int count = currentOffers.Count;
        float gap = 18f;
        float choiceWidth = (panel.width - 48f - gap * Mathf.Max(0, count - 1)) / Mathf.Max(1, count);
        float choiceTop = panel.y + 86f;
        float choiceHeight = panel.height - 138f;

        for (int i = 0; i < count; i++)
        {
            Rect choiceRect = new Rect(panel.x + 24f + i * (choiceWidth + gap), choiceTop, choiceWidth, choiceHeight);
            if (GUI.Button(choiceRect, BuildChoiceText(currentOffers[i], i), choiceStyle))
            {
                Choose(i);
            }
        }

        GUI.Label(
            new Rect(panel.x + 24f, panel.yMax - 42f, panel.width - 48f, 24f),
            "1, 2, 3 키를 눌러 선택",
            hintStyle);
    }

    private void HandleLevelUp(int newLevel)
    {
        if (IsSelecting)
        {
            queuedLevels.Enqueue(newLevel);
            return;
        }

        BeginSelection(newLevel);
    }

    private void BeginSelection(int level)
    {
        ResolveReferences();
        currentOffers = offerGenerator != null
            ? offerGenerator.GenerateOffers(3)
            : new List<AugmentDefinition>();

        if (currentOffers.Count == 0)
        {
            UnityEngine.Debug.LogWarning("No augments are available for level-up selection.");
            return;
        }

        selectionLevel = level;
        if (!IsSelecting)
        {
            previousTimeScale = Time.timeScale;
        }

        IsSelecting = true;
        Time.timeScale = 0f;
    }

    private void Choose(int index)
    {
        if (!IsSelecting || index < 0 || index >= currentOffers.Count)
        {
            return;
        }

        augmentManager?.AddAugment(currentOffers[index]);

        if (queuedLevels.Count > 0)
        {
            BeginSelection(queuedLevels.Dequeue());
            return;
        }

        IsSelecting = false;
        currentOffers.Clear();
        Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
    }

    private void ResolveReferences()
    {
        progression ??= FindFirstObjectByType<PlayerProgression>();
        offerGenerator ??= FindFirstObjectByType<AugmentOfferGenerator>();
        augmentManager ??= FindFirstObjectByType<AugmentManager>();
    }

    private void SubscribeToProgression()
    {
        if (progression == null || subscribedProgression == progression)
        {
            return;
        }

        if (subscribedProgression != null)
        {
            subscribedProgression.OnLevelUp -= HandleLevelUp;
        }

        subscribedProgression = progression;
        subscribedProgression.OnLevelUp += HandleLevelUp;
    }

    private void EnsureStyles()
    {
        int baseFontSize = Mathf.Clamp(Screen.height / 55, 15, 26);

        titleStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        titleStyle.fontSize = baseFontSize + 8;
        titleStyle.normal.textColor = new Color(1f, 0.88f, 0.35f);

        choiceStyle ??= new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.UpperLeft,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            padding = new RectOffset(18, 18, 18, 18)
        };
        choiceStyle.fontSize = baseFontSize;
        choiceStyle.normal.textColor = Color.white;
        choiceStyle.hover.textColor = new Color(1f, 0.9f, 0.45f);

        hintStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter
        };
        hintStyle.fontSize = Mathf.Max(14, baseFontSize - 2);
        hintStyle.normal.textColor = new Color(0.72f, 0.78f, 0.86f);
    }

    private string BuildChoiceText(AugmentDefinition augment, int index)
    {
        if (augment == null)
        {
            return $"{index + 1}. 비어 있음";
        }

        StringBuilder tags = new StringBuilder();
        foreach (CombatTag tag in augment.PrimaryTags)
        {
            if (tags.Length > 0)
            {
                tags.Append(" / ");
            }

            tags.Append(GetTagName(tag));
        }

        return $"{index + 1}. {augment.DisplayName}\n" +
               $"{GetCategoryName(augment.Category)}  |  {GetRarityName(augment.Rarity)}\n\n" +
               $"{augment.Description}\n\n" +
               $"태그: {tags}";
    }

    private string GetCategoryName(AugmentCategory category)
    {
        return category switch
        {
            AugmentCategory.Core => "핵심",
            AugmentCategory.Synergy => "시너지",
            AugmentCategory.Bridge => "연계",
            AugmentCategory.Utility => "유틸리티",
            AugmentCategory.Constraint => "제약",
            _ => category.ToString()
        };
    }

    private string GetRarityName(AugmentRarity rarity)
    {
        return rarity switch
        {
            AugmentRarity.Common => "일반",
            AugmentRarity.Rare => "희귀",
            AugmentRarity.Epic => "영웅",
            AugmentRarity.Legendary => "전설",
            _ => rarity.ToString()
        };
    }

    private string GetTagName(CombatTag tag)
    {
        return tag switch
        {
            CombatTag.BasicAttack => "기본 공격",
            CombatTag.Combo => "콤보",
            CombatTag.Dash => "대시",
            CombatTag.Parry => "패링",
            CombatTag.Counter => "반격",
            CombatTag.Shock => "감전",
            CombatTag.Survival => "생존",
            CombatTag.LowHP => "저체력",
            CombatTag.Control => "제어",
            _ => tag.ToString()
        };
    }
}
