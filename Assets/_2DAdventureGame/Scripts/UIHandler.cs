using UnityEngine;
using UnityEngine.UIElements;

[DefaultExecutionOrder(-100)]
public class UIHandler : MonoBehaviour
{
    public static UIHandler instance { get; private set; }

    public Sprite fearLow;
    public Sprite fearMedium;
    public Sprite fearHigh;

    public Sprite batteryLow;
    public Sprite batteryMedium;
    public Sprite batteryFull;

    private Label m_WinText;
    private VisualElement m_Fearbar;
    private VisualElement m_Batterybar;
    private VisualElement m_Cellbar;
    private Label m_Level3Text;

    private float m_BatteryValue = 1f;
    private float m_CellValue = 0f;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();

        m_Fearbar = uiDocument.rootVisualElement
            .Q<VisualElement>("FearBarBackground");

        m_Batterybar = uiDocument.rootVisualElement
            .Q<VisualElement>("BatteryBarBackground");

        m_Cellbar = uiDocument.rootVisualElement
            .Q<VisualElement>("BatteryCellBar");

        m_Level3Text = uiDocument.rootVisualElement
            .Q<Label>("Level3Text");

        SetFearValue(0f);
        SetBatteryValue(1f);
        SetCellValue(m_CellValue);

        if (m_Level3Text != null)
            m_Level3Text.style.display = DisplayStyle.None;

        m_WinText = uiDocument.rootVisualElement
        .Q<Label>("WinText");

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
        if (m_Batterybar == null) return;

        if (percentage < 1f / 3f)
            m_Batterybar.style.backgroundImage =
                new StyleBackground(batteryLow);

        else if (percentage < 2f / 3f)
            m_Batterybar.style.backgroundImage =
                new StyleBackground(batteryMedium);

        else
            m_Batterybar.style.backgroundImage =
                new StyleBackground(batteryFull);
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