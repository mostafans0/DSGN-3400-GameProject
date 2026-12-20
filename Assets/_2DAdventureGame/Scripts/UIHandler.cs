using UnityEngine;
using UnityEngine.UIElements;

[DefaultExecutionOrder(-100)]
public class UIHandler : MonoBehaviour
{
    public static UIHandler instance { get; private set; }

    [Header("Battery Colors")]
    public Color batteryNormalColor = new Color32(247, 198, 110, 255); // #F7C66E
    public Color batteryLowColor = new Color32(235, 92, 58, 255);      // Red-orange warning

    private Label m_WinText;
    private VisualElement m_FearFill;
    private VisualElement m_BatteryFill;
    private VisualElement m_Cellbar;
    private Label m_Level3Text;
    private VisualElement m_BatteryWarning;

    private float m_FearValue = 0f;
    private float m_BatteryValue = 1f;
    private float m_CellValue = 0f;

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
        UIDocument uiDocument = GetComponent<UIDocument>();
        VisualElement root = uiDocument.rootVisualElement;

        // Hide previous completion messages & HUD containers
        if (m_WinText != null)
            m_WinText.style.display = DisplayStyle.None;

        if (m_Level3Text != null)
            m_Level3Text.style.display = DisplayStyle.None;

        VisualElement batteryContainer = root.Q<VisualElement>("BatteryContainer");
        if (batteryContainer != null)
            batteryContainer.style.display = DisplayStyle.None;

        VisualElement fearContainer = root.Q<VisualElement>("FearContainer");
        if (fearContainer != null)
            fearContainer.style.display = DisplayStyle.None;

        // Full-screen black wrapper to center the victory panel
        VisualElement overlay = new VisualElement();
        overlay.style.position = Position.Absolute;
        overlay.style.left = 0;
        overlay.style.right = 0;
        overlay.style.top = 0;
        overlay.style.bottom = 0;
        overlay.style.backgroundColor = Color.black;
        overlay.style.alignItems = Align.Center;
        overlay.style.justifyContent = Justify.Center;

        // Create victory panel
        VisualElement panel = new VisualElement();
        panel.style.width = Length.Percent(80);
        panel.style.height = 220;

        panel.style.backgroundColor =
            new Color(23f / 255f, 20f / 255f, 32f / 255f, 1f);

        panel.style.borderTopLeftRadius = 20;
        panel.style.borderTopRightRadius = 20;
        panel.style.borderBottomLeftRadius = 20;
        panel.style.borderBottomRightRadius = 20;

        panel.style.alignItems = Align.Center;
        panel.style.justifyContent = Justify.Center;

        Label title = new Label("YOU'VE RETURNED TO LIFE");
        title.style.fontSize = 40;
        title.style.color = batteryNormalColor;
        title.style.unityFontStyleAndWeight = FontStyle.Bold;

        Label subtitle = new Label("The Mind remembers. The Soul speaks. The Body breathes.");
        subtitle.style.fontSize = 26;
        subtitle.style.color = Color.white;
        subtitle.style.marginTop = 15;

        Label message = new Label("Game Complete");
        message.style.fontSize = 20;
        message.style.color = Color.gray;
        message.style.marginTop = 10;

        panel.Add(title);
        panel.Add(subtitle);
        panel.Add(message);

        overlay.Add(panel);
        root.Add(overlay);
    }
}