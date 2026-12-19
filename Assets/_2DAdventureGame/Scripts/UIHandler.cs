using UnityEngine;
using UnityEngine.UIElements;

[DefaultExecutionOrder(-100)]
public class UIHandler : MonoBehaviour
{
    public static UIHandler instance { get; private set; }

    public Sprite fearLow;
    public Sprite fearMedium;
    public Sprite fearHigh;

    [Header("Battery Colors")]
    public Color batteryNormalColor = new Color32(247, 198, 110, 255); // #F7C66E
    public Color batteryLowColor = new Color32(235, 92, 58, 255);      // Red-orange warning

    private Label m_WinText;
    private VisualElement m_Fearbar;
    private VisualElement m_BatteryFill;
    private VisualElement m_Cellbar;
    private Label m_Level3Text;
    private VisualElement m_BatteryWarning;

    private float m_BatteryValue = 1f;
    private float m_CellValue = 0f;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();

        m_Fearbar = uiDocument.rootVisualElement.Q<VisualElement>("FearBarBackground");

        m_BatteryFill = uiDocument.rootVisualElement.Q<VisualElement>("BatteryFill");

        m_Cellbar = uiDocument.rootVisualElement.Q<VisualElement>("BatteryCellBar");

        m_Level3Text = uiDocument.rootVisualElement.Q<Label>("Level3Text");
        m_BatteryWarning = uiDocument.rootVisualElement.Q<VisualElement>("BatteryWarningIcon");

        SetFearValue(0f);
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
        if (percentage < 1f / 3f)
            m_Fearbar.style.backgroundImage =
                new StyleBackground(fearLow);
        else if (percentage < 2f / 3f)
            m_Fearbar.style.backgroundImage =
                new StyleBackground(fearMedium);
        else
            m_Fearbar.style.backgroundImage =
                new StyleBackground(fearHigh);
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
}