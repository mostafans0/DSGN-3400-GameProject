using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class UIHandler : MonoBehaviour
{
    public static UIHandler instance { get; private set; }

    [Header("Battery Colors")]
    public Color batteryNormalColor = new Color32(247, 198, 110, 255); // #F7C66E
    public Color batteryLowColor = new Color32(235, 92, 58, 255);      // Red-orange warning

    [Header("Victory Screen")]
    public Texture2D victoryBackground;
    public string mainMenuScene = "MainMenu";

    private Label m_WinText;
    private VisualElement m_FearFill;
    private VisualElement m_BatteryFill;
    private VisualElement m_Cellbar;
    private Label m_Level3Text;
    private VisualElement m_BatteryWarning;

    private float m_FearValue = 0f;
    private float m_BatteryValue = 1f;
    private float m_CellValue = 0f;
    private bool m_VictoryOpen = false;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();

        m_FearFill = uiDocument.rootVisualElement.Q<VisualElement>("FearFill");
        m_BatteryFill = uiDocument.rootVisualElement.Q<VisualElement>("BatteryFill");
        m_Cellbar = uiDocument.rootVisualElement.Q<VisualElement>("BatteryCellBar");
        m_Level3Text = uiDocument.rootVisualElement.Q<Label>("Level3Text");
        m_BatteryWarning = uiDocument.rootVisualElement.Q<VisualElement>("BatteryWarningIcon");

        SetFearValue(m_FearValue);
        SetBatteryValue(m_BatteryValue);
        SetCellValue(m_CellValue);

        if (m_Level3Text != null)
            m_Level3Text.style.display = DisplayStyle.None;

        m_WinText = uiDocument.rootVisualElement.Q<Label>("WinText");

        if (m_WinText != null)
            m_WinText.style.display = DisplayStyle.None;
    }

    void Update()
    {
        if (!m_VictoryOpen) return;

        bool submitPressed = false;

        // Controller A / Cross button
        if (UnityEngine.InputSystem.Gamepad.current != null &&
            UnityEngine.InputSystem.Gamepad.current.buttonSouth.wasPressedThisFrame)
        {
            submitPressed = true;
        }

        // Keyboard Enter / Space
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            (UnityEngine.InputSystem.Keyboard.current.enterKey.wasPressedThisFrame ||
             UnityEngine.InputSystem.Keyboard.current.numpadEnterKey.wasPressedThisFrame ||
             UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame))
        {
            submitPressed = true;
        }

        if (submitPressed)
        {
            LoadMainMenu();
        }
    }

    void LoadMainMenu()
    {
        m_VictoryOpen = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void ShowWinMessage()
    {
        if (m_WinText != null)
            m_WinText.style.display = DisplayStyle.Flex;
    }

    public void SetFearValue(float percentage)
    {
        m_FearValue = Mathf.Clamp01(percentage);

        if (m_FearFill != null)
            m_FearFill.style.width = Length.Percent(100f * m_FearValue);
    }

    public void SetBatteryValue(float percentage)
    {
        m_BatteryValue = Mathf.Clamp01(percentage);

        bool isLow = m_BatteryValue <= 0.25f;

        if (m_BatteryFill != null)
        {
            m_BatteryFill.style.width = Length.Percent(100f * m_BatteryValue);

            // Switch to warning color when at or below 25%
            m_BatteryFill.style.backgroundColor = isLow
                ? batteryLowColor
                : batteryNormalColor;
        }

        if (m_BatteryWarning != null)
        {
            m_BatteryWarning.style.display = isLow
                ? DisplayStyle.Flex
                : DisplayStyle.None;
        }
    }

    // Update collected battery cells
    public void SetCellValue(float percentage)
    {
        m_CellValue = percentage;

        if (m_Cellbar != null)
            m_Cellbar.style.width =
                Length.Percent(100 * percentage);
    }

    // Display the level completion message
    public void ShowLevel3Message()
    {
        if (m_Level3Text != null)
            m_Level3Text.style.display = DisplayStyle.Flex;
    }

    public void ShowGameComplete()
    {
        UIDocument document = GetComponent<UIDocument>();
        VisualElement root = document.rootVisualElement;

        if (root.Q("VictoryScreen") != null)
            return;

        // Fullscreen background
        VisualElement panel = new VisualElement();
        panel.name = "VictoryScreen";

        panel.style.position = Position.Absolute;
        panel.style.top = 0;
        panel.style.bottom = 0;
        panel.style.left = 0;
        panel.style.right = 0;

        panel.style.backgroundColor = Color.black;
        panel.style.backgroundImage =
            new StyleBackground(victoryBackground);

        panel.style.backgroundSize =
            new BackgroundSize(BackgroundSizeType.Cover);

        // Victory title
        Label title = new Label("YOU'VE RETURNED TO LIFE");

        title.style.position = Position.Absolute;
        title.style.top = Length.Percent(4);
        title.style.left = 0;
        title.style.right = 0;
        title.style.fontSize = 64;
        title.style.color = batteryNormalColor;
        title.style.unityTextAlign = TextAnchor.MiddleCenter;
        title.style.unityFontStyleAndWeight = FontStyle.Bold;

        // Ending message
        Label subtitle = new Label(
            "The Mind remembers. The Soul speaks. The Body breathes.");

        subtitle.style.position = Position.Absolute;
        subtitle.style.top = Length.Percent(13);
        subtitle.style.left = 0;
        subtitle.style.right = 0;
        subtitle.style.fontSize = 28;
        subtitle.style.color = Color.white;
        subtitle.style.unityTextAlign = TextAnchor.MiddleCenter;

        // Main Menu button
        Button menuButton = new Button(LoadMainMenu);

        menuButton.text = "MAIN MENU";
        menuButton.focusable = true;
        menuButton.style.position = Position.Absolute;
        menuButton.style.bottom = Length.Percent(5);
        menuButton.style.left = Length.Percent(40);
        menuButton.style.width = Length.Percent(20);
        menuButton.style.height = Length.Percent(8);

        menuButton.style.fontSize = 32;
        menuButton.style.backgroundColor = batteryNormalColor;
        menuButton.style.color = new Color(0.09f, 0.08f, 0.13f);
        menuButton.style.unityFontStyleAndWeight = FontStyle.Bold;

        menuButton.style.borderTopLeftRadius = 12;
        menuButton.style.borderTopRightRadius = 12;
        menuButton.style.borderBottomLeftRadius = 12;
        menuButton.style.borderBottomRightRadius = 12;

        // Highlight when focused by controller or hovered
        Color normalBg = batteryNormalColor;
        Color focusBg = Color.white;
        menuButton.RegisterCallback<FocusInEvent>(evt => menuButton.style.backgroundColor = focusBg);
        menuButton.RegisterCallback<FocusOutEvent>(evt => menuButton.style.backgroundColor = normalBg);

        panel.Add(title);
        panel.Add(subtitle);
        panel.Add(menuButton);

        root.Add(panel);

        m_VictoryOpen = true;

        // Give the controller focus after the panel is attached to the visual tree
        menuButton.schedule.Execute(() => menuButton.Focus());
    }
}